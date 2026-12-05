using System.Text;

namespace LunaBridge.Core.Networking;

/// <summary>What one step of the adapter setup did.</summary>
public enum WlanSetupStepKind
{
    /// <summary>Checked the profile on the target adapter before writing.</summary>
    Preflight,
    /// <summary>Removed the camera profile from an adapter that must not have it.</summary>
    OtherAdapter,
    /// <summary>Wrote the profile to the chosen adapter.</summary>
    Import,
    /// <summary>Read the profile lists back — the only step that decides success.</summary>
    Verify,
}

public enum WlanSetupOutcome { Ok, Skipped, Failed }

/// <summary>One line of the setup report. <see cref="Detail"/> carries raw netsh text for the log.</summary>
public sealed record WlanSetupStep(
    WlanSetupStepKind Kind,
    WlanSetupOutcome Outcome,
    string Message,
    string? Detail = null);

public sealed record WlanSetupReport(IReadOnlyList<WlanSetupStep> Steps)
{
    /// <summary>No step failed. A skipped step is not a failure — it means there was nothing to do.</summary>
    public bool Ok => Steps.All(s => s.Outcome != WlanSetupOutcome.Failed);

    /// <summary>True when the profile is on the target adapter and on no other one.</summary>
    public bool Bound =>
        Steps.Any(s => s.Kind == WlanSetupStepKind.Verify && s.Outcome == WlanSetupOutcome.Ok) && Ok;
}

public sealed record WlanSetupRequest(
    /// <summary>netsh name of the adapter that gets the camera ("WLAN 3") — the name, not the GUID:
    /// netsh speaks names, and the profile is scoped by it.</summary>
    string AdapterName,
    string Ssid,
    string Password,
    /// <summary>Every other wireless adapter on this PC. The camera profile is removed from these,
    /// so the internet adapter can never auto-join the camera AP.</summary>
    IReadOnlyList<string> OtherAdapterNames,
    /// <summary>
    /// Replace a profile that is already saved on the target adapter. The password read from the
    /// camera is authoritative: a profile left over from an earlier pairing holds an old key and
    /// fails with "cannot connect" while everything looks set up. The cost is a short disconnect
    /// while the profile is rewritten, which is why the automatic path passes false and only the
    /// explicit setup does it.
    /// </summary>
    bool ReplaceExisting = false);

/// <summary>
/// Binds the camera's WLAN profile to exactly one adapter — the step behind "WLAN einrichten".
///
/// What it does, in order: validate SSID/password, remove the camera profile from every
/// <em>other</em> wireless adapter, write the profile on the chosen one, then read the profile lists
/// back and report what is actually there.
///
/// The last step is the reason this class exists in this shape. <c>netsh wlan add profile</c> prints
/// "the request was completed" whether or not the profile ends up usable, and its exit code is not
/// trustworthy; the only honest answer to "did it work?" is to ask Windows again and look. So the
/// report ends with a verification, and <see cref="WlanSetupReport.Ok"/> is false when the profile
/// is not where it should be — or is somewhere it should not be.
///
/// Execution goes through <c>runner</c> (a netsh command line in, output out), which keeps the whole
/// sequence testable without touching a real WLAN.
/// </summary>
public static class WlanAdapterSetup
{
    /// <summary>netsh command line in, combined stdout/stderr out. Defaults to the real netsh.</summary>
    public delegate Task<string> NetshRunner(string arguments, CancellationToken token);

    public static async Task<WlanSetupReport> RunAsync(
        WlanSetupRequest request,
        NetshRunner? runner = null,
        CancellationToken token = default)
    {
        runner ??= WlanConnector.RunNetshAsync;
        var steps = new List<WlanSetupStep>();
        string ssid = request.Ssid?.Trim() ?? string.Empty;
        string adapter = request.AdapterName?.Trim() ?? string.Empty;

        // --- 1. Validate before touching the system ---------------------------------------------
        if (adapter.Length == 0)
        {
            steps.Add(new WlanSetupStep(WlanSetupStepKind.Preflight, WlanSetupOutcome.Failed,
                "no wireless adapter was chosen"));
            return new WlanSetupReport(steps);
        }

        var check = WlanProfileXml.Validate(ssid, request.Password);
        if (!check.Ok)
        {
            steps.Add(new WlanSetupStep(WlanSetupStepKind.Preflight, WlanSetupOutcome.Failed,
                $"SSID/password not usable: {check.Problem}"));
            return new WlanSetupReport(steps);
        }

        var others = (request.OtherAdapterNames ?? Array.Empty<string>())
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Where(n => !string.Equals(n.Trim(), adapter, StringComparison.OrdinalIgnoreCase))
            .Select(n => n.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        // --- 2. Take the profile off every other adapter ----------------------------------------
        // Not cosmetics: a profile saved without interface= is offered on every wireless adapter, and
        // Windows then prefers the camera AP over the home network whenever it is in range - the
        // internet connection drops mid-session with no visible cause.
        if (others.Count == 0)
        {
            steps.Add(new WlanSetupStep(WlanSetupStepKind.OtherAdapter, WlanSetupOutcome.Skipped,
                "this PC has only one wireless adapter — nothing to keep clean"));
        }

        foreach (string other in others)
        {
            string listing;
            try
            {
                listing = await runner(WlanProfileCommands.ShowProfilesArgs(other), token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                steps.Add(new WlanSetupStep(WlanSetupStepKind.OtherAdapter, WlanSetupOutcome.Failed,
                    $"could not read the profiles of '{other}'", ex.Message));
                continue;
            }

            if (!ListsProfile(listing, ssid))
            {
                steps.Add(new WlanSetupStep(WlanSetupStepKind.OtherAdapter, WlanSetupOutcome.Skipped,
                    $"'{other}' has no profile for {ssid} — nothing to remove"));
                continue;
            }

            try
            {
                string removed = await runner(WlanProfileCommands.DeleteProfileArgs(ssid, other), token)
                    .ConfigureAwait(false);
                steps.Add(new WlanSetupStep(WlanSetupStepKind.OtherAdapter,
                    WlanProfileCommands.LooksLikeFailure(removed) ? WlanSetupOutcome.Failed : WlanSetupOutcome.Ok,
                    $"removed {ssid} from '{other}'", WlanProfileCommands.FirstMeaningfulLine(removed)));
            }
            catch (Exception ex)
            {
                steps.Add(new WlanSetupStep(WlanSetupStepKind.OtherAdapter, WlanSetupOutcome.Failed,
                    $"could not remove {ssid} from '{other}'", ex.Message));
            }
        }

        // --- 3. Write the profile on the chosen adapter ------------------------------------------
        bool alreadyThere = false;
        try
        {
            alreadyThere = ListsProfile(
                await runner(WlanProfileCommands.ShowProfilesArgs(adapter), token).ConfigureAwait(false), ssid);
        }
        catch (Exception ex)
        {
            steps.Add(new WlanSetupStep(WlanSetupStepKind.Preflight, WlanSetupOutcome.Failed,
                $"could not read the profiles of '{adapter}'", ex.Message));
        }

        if (alreadyThere && request.ReplaceExisting)
        {
            try
            {
                string removed = await runner(WlanProfileCommands.DeleteProfileArgs(ssid, adapter), token)
                    .ConfigureAwait(false);
                steps.Add(new WlanSetupStep(WlanSetupStepKind.Preflight,
                    WlanProfileCommands.LooksLikeFailure(removed) ? WlanSetupOutcome.Failed : WlanSetupOutcome.Ok,
                    $"removed the old profile from '{adapter}' to write the key from the camera",
                    WlanProfileCommands.FirstMeaningfulLine(removed)));
            }
            catch (Exception ex)
            {
                steps.Add(new WlanSetupStep(WlanSetupStepKind.Preflight, WlanSetupOutcome.Failed,
                    $"could not replace the profile on '{adapter}'", ex.Message));
            }
        }
        else if (alreadyThere)
        {
            steps.Add(new WlanSetupStep(WlanSetupStepKind.Preflight, WlanSetupOutcome.Skipped,
                $"{ssid} is already saved on '{adapter}'"));
        }

        if (!alreadyThere || request.ReplaceExisting)
        {
            string path = Path.Combine(Path.GetTempPath(),
                $"lunabridge-wlan-{Guid.NewGuid():N}.xml");
            try
            {
                // The key material is in this file in clear (Windows wants it that way for a
                // generated profile). It is written, imported and deleted again inside this block —
                // a profile file left lying around would be a password in a temp folder.
                await File.WriteAllTextAsync(path, WlanProfileXml.Build(ssid, request.Password),
                    new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), token).ConfigureAwait(false);

                string added = await runner(WlanProfileCommands.AddProfileArgs(path, adapter), token)
                    .ConfigureAwait(false);
                steps.Add(new WlanSetupStep(WlanSetupStepKind.Import,
                    WlanProfileCommands.LooksLikeFailure(added) ? WlanSetupOutcome.Failed : WlanSetupOutcome.Ok,
                    $"wrote {ssid} to '{adapter}' (all users, so the service can join it)",
                    WlanProfileCommands.FirstMeaningfulLine(added)));
            }
            catch (Exception ex)
            {
                steps.Add(new WlanSetupStep(WlanSetupStepKind.Import, WlanSetupOutcome.Failed,
                    $"could not write {ssid} to '{adapter}'", ex.Message));
            }
            finally
            {
                try { if (File.Exists(path)) File.Delete(path); } catch { /* temp file, next boot cleans it */ }
            }
        }

        // --- 4. Ask Windows what is actually there ------------------------------------------------
        try
        {
            string listing = await runner(WlanProfileCommands.ShowProfilesArgs(adapter), token).ConfigureAwait(false);
            bool there = ListsProfile(listing, ssid);
            steps.Add(new WlanSetupStep(WlanSetupStepKind.Verify,
                there ? WlanSetupOutcome.Ok : WlanSetupOutcome.Failed,
                there ? $"{ssid} is saved on '{adapter}'"
                      : $"{ssid} is NOT saved on '{adapter}' after the import"));
        }
        catch (Exception ex)
        {
            steps.Add(new WlanSetupStep(WlanSetupStepKind.Verify, WlanSetupOutcome.Failed,
                $"could not verify '{adapter}'", ex.Message));
        }

        foreach (string other in others)
        {
            try
            {
                string listing = await runner(WlanProfileCommands.ShowProfilesArgs(other), token).ConfigureAwait(false);
                bool there = ListsProfile(listing, ssid);
                steps.Add(new WlanSetupStep(WlanSetupStepKind.Verify,
                    there ? WlanSetupOutcome.Failed : WlanSetupOutcome.Ok,
                    there ? $"{ssid} is still saved on '{other}' — it could auto-join there"
                          : $"'{other}' is clean (no profile for {ssid})"));
            }
            catch (Exception ex)
            {
                steps.Add(new WlanSetupStep(WlanSetupStepKind.Verify, WlanSetupOutcome.Failed,
                    $"could not verify '{other}'", ex.Message));
            }
        }

        return new WlanSetupReport(steps);
    }

    /// <summary>
    /// Is there a profile named like the camera in this <c>netsh wlan show profiles</c> output?
    /// Matched case-insensitively; the profile name Windows stores is the SSID.
    /// </summary>
    public static bool ListsProfile(string? netshOutput, string ssid) =>
        WlanConnector.ParseProfiles(netshOutput ?? string.Empty)
            .Any(p => string.Equals(p.Name, ssid, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The adapter names the camera profile must be taken off: every <em>wireless</em> adapter except
    /// the chosen one. Two details that are easy to get wrong:
    ///
    /// LAN adapters are left out. A wired adapter cannot carry a WLAN profile, and a stray Ethernet
    /// name turns into a failed netsh call with a message that reads like a real problem.
    ///
    /// The chosen one is identified by its interface GUID (<see cref="NetworkAdapterInfo.Id"/>), not
    /// by name: two identical USB adapters can swap names after a replug, and then "keep the name"
    /// would clean the wrong card. Names are compared case-insensitively and de-duplicated, because
    /// netsh treats them that way.
    ///
    /// The caller hands over the adapter it actually shows as chosen — not an id from somewhere else.
    /// That is not cosmetic: with an id from settings.json, the previously bound card stayed out of the
    /// list and kept the camera profile, so the camera AP could still be joined by the wrong card while
    /// the wizard reported success (found 2026-12-05 while the same GUID was passed for both cameras).
    /// <paramref name="keep"/> is null when nothing is chosen; then every wireless adapter is returned.
    /// </summary>
    public static IReadOnlyList<string> OtherAdapterNames(
        IEnumerable<NetworkAdapterInfo>? adapters, NetworkAdapterInfo? keep)
    {
        if (adapters is null) return Array.Empty<string>();
        string keepId = (keep?.Id ?? string.Empty).Trim().Trim('{', '}');
        return adapters
            .Where(a => a.IsWireless && !a.IsVirtual)
            .Where(a => keepId.Length == 0
                        || !string.Equals(a.Id.Trim().Trim('{', '}'), keepId, StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Name)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
