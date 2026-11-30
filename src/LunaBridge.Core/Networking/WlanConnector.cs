using System.Diagnostics;
using System.Text;

namespace LunaBridge.Core.Networking;

/// <summary>
/// Joins the camera's Wi-Fi from a saved Windows profile — the step the user otherwise has to do by
/// hand in the Windows WLAN settings.
///
/// Why netsh and not the WLAN API: the project ships without native interop, and everything this
/// needs (join, state, profile list) is a stable netsh command. The trade-off is text parsing, which
/// lives in <see cref="ParseInterfaces"/> and <see cref="ParseProfiles"/> and is covered by tests —
/// against captured output of a German Windows, because netsh speaks the display language and its
/// labels are matched in both languages here.
///
/// One measured detail that shapes the parsing: a redirected netsh writes the console codepage
/// (CP850 here), and the machine reports it as UTF-8. Only <b>ASCII</b> tokens are matched
/// ("Name", "Status"/"State", "SSID", "Profil"/"Profile", "Verbunden"/"connected"), and profile
/// names/SSIDs of the camera AP are ASCII, so the mismatch cannot bite us. Values that are shown to
/// a human come from our own strings, never from raw netsh text.
/// </summary>
public static class WlanConnector
{
    /// <summary>How long a join may take before it counts as failed (camera APs answer in seconds).</summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(20);

    /// <summary>One wireless interface as reported by <c>netsh wlan show interfaces</c>.</summary>
    public sealed record WlanInterfaceState(string Name, string State, string? Ssid, string? Profile)
    {
        /// <summary>
        /// True when the interface has an SSID line. That line only exists while associated, which is
        /// the one statement we trust; the state text is localized ("Verbunden" / "connected").
        /// </summary>
        public bool IsConnected =>
            !string.IsNullOrWhiteSpace(Ssid) ||
            State.Equals("verbunden", StringComparison.OrdinalIgnoreCase) ||
            State.Equals("connected", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>A saved profile ("Profil fuer alle Benutzer") and the interface section it was listed under.</summary>
    public sealed record WlanProfileEntry(string Name, string? InterfaceName);

    public enum WlanConnectReason
    {
        /// <summary>The interface is associated with the target SSID now.</summary>
        Connected,
        /// <summary>It already was — nothing was sent.</summary>
        AlreadyConnected,
        /// <summary>No saved profile for the requested SSID (or profile name).</summary>
        NoProfile,
        /// <summary>The adapter could not be resolved or Windows reports no wireless interface.</summary>
        NoInterface,
        /// <summary>netsh ran but the association did not come up in time.</summary>
        Timeout,
        /// <summary>netsh could not be started or reported an error.</summary>
        Failed,
        /// <summary>No SSID/profile name was given and none could be derived.</summary>
        NoTarget,
    }

    public sealed record WlanConnectResult(
        WlanConnectReason Reason,
        string? InterfaceName,
        string? Ssid,
        string? Profile,
        TimeSpan Elapsed,
        /// <summary>Raw netsh text (or a short explanation) for the log; never shown as a headline.</summary>
        string? Detail = null)
    {
        public bool Ok => Reason is WlanConnectReason.Connected or WlanConnectReason.AlreadyConnected;
    }

    // ---------------------------------------------------------------------------------------------
    // Running netsh
    // ---------------------------------------------------------------------------------------------

    /// <summary>Run netsh with the given arguments and return stdout+stderr (exit code is unreliable).</summary>
    public static async Task<string> RunNetshAsync(string arguments, CancellationToken token = default)
    {
        var psi = new ProcessStartInfo("netsh", arguments)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            // Latin-1 is byte-preserving: whatever codepage netsh used, every byte survives as one
            // char and the ASCII tokens we match stay intact.
            StandardOutputEncoding = Encoding.Latin1,
            StandardErrorEncoding = Encoding.Latin1,
        };

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("netsh konnte nicht gestartet werden.");
        var stdout = await process.StandardOutput.ReadToEndAsync(token).ConfigureAwait(false);
        var stderr = await process.StandardError.ReadToEndAsync(token).ConfigureAwait(false);
        await process.WaitForExitAsync(token).ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(stderr) ? stdout : stdout + stderr;
    }

    // ---------------------------------------------------------------------------------------------
    // Parsers (pure — the part the tests pin down)
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Parse <c>netsh wlan show interfaces</c>. Handles the German and the English label set; a block
    /// starts at every "Name" line, so several adapters are separated correctly.
    /// </summary>
    public static IReadOnlyList<WlanInterfaceState> ParseInterfaces(string netshOutput)
    {
        var list = new List<WlanInterfaceState>();
        string? name = null, state = null, ssid = null, profile = null;

        void Flush()
        {
            if (name is not null) list.Add(new WlanInterfaceState(name, state ?? string.Empty, ssid, profile));
            name = state = ssid = profile = null;
        }

        foreach (var raw in (netshOutput ?? string.Empty).Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            int colon = line.IndexOf(':');
            if (colon < 0) continue;
            string key = line[..colon].Trim();
            string value = line[(colon + 1)..].Trim();

            if (key.Equals("Name", StringComparison.OrdinalIgnoreCase))
            {
                Flush();
                name = value;
            }
            else if (key.Equals("Status", StringComparison.OrdinalIgnoreCase) ||
                     key.Equals("State", StringComparison.OrdinalIgnoreCase))
            {
                state = value;
            }
            else if (key.Equals("SSID", StringComparison.OrdinalIgnoreCase))   // not "BSSID"
            {
                ssid = value;
            }
            else if (key.Equals("Profil", StringComparison.OrdinalIgnoreCase) ||
                     key.Equals("Profile", StringComparison.OrdinalIgnoreCase))
            {
                profile = value;
            }
        }

        Flush();
        return list;
    }

    /// <summary>
    /// Parse <c>netsh wlan show profiles</c>. Profile lines carry the name as the value
    /// ("Profil fuer alle Benutzer : Luna Ultra 9SVKRS.OSC", "All User Profile : RTBNETAX"); the
    /// section header above them names the interface ("... Schnittstelle WLAN 3:"/"... interface Wi-Fi:").
    /// </summary>
    public static IReadOnlyList<WlanProfileEntry> ParseProfiles(string netshOutput)
    {
        var list = new List<WlanProfileEntry>();
        string? currentInterface = null;

        foreach (var raw in (netshOutput ?? string.Empty).Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            int colon = line.IndexOf(':');
            if (colon < 0) continue;
            string key = line[..colon].Trim();
            string value = line[(colon + 1)..].Trim();

            // Section header: "Profile auf Schnittstelle WLAN 3:" / "Profiles on interface Wi-Fi:"
            if (value.Length == 0 &&
                (key.Contains("Schnittstelle", StringComparison.OrdinalIgnoreCase) ||
                 key.Contains("interface", StringComparison.OrdinalIgnoreCase)))
            {
                int at = key.IndexOf("Schnittstelle", StringComparison.OrdinalIgnoreCase);
                if (at >= 0) currentInterface = key[(at + "Schnittstelle".Length)..].Trim();
                else
                {
                    int en = key.IndexOf("interface", StringComparison.OrdinalIgnoreCase);
                    currentInterface = en >= 0 ? key[(en + "interface".Length)..].Trim() : null;
                }
                continue;
            }

            if (value.Length == 0) continue;
            if (value is "<Kein>" or "<None>") continue;
            if (key.Contains("Profil", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("Profile", StringComparison.OrdinalIgnoreCase))
            {
                // The header line "Profile auf Schnittstelle ..." is already handled above
                // (it has no value), so everything reaching here is a real profile.
                list.Add(new WlanProfileEntry(value, currentInterface));
            }
        }

        return list;
    }

    /// <summary>
    /// The profiles that can be joined on <paramref name="interfaceName"/>. netsh lists profiles per
    /// interface section; a profile saved for another adapter cannot be joined here, and trying
    /// anyway costs a full timeout with a misleading message. Entries without a section are kept —
    /// then the adapter cannot be determined.
    /// </summary>
    public static IReadOnlyList<WlanProfileEntry> ProfilesForInterface(
        IEnumerable<WlanProfileEntry> profiles, string? interfaceName)
    {
        if (string.IsNullOrWhiteSpace(interfaceName)) return profiles.ToList();
        return profiles
            .Where(p => p.InterfaceName is null ||
                        string.Equals(p.InterfaceName, interfaceName, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// The saved profile that looks like a Luna camera AP: the SSID the camera broadcasts, or the
    /// name Windows stored for it. Returns null when the choice would be a guess (two cameras in
    /// range look identical) — the caller then reports both instead of joining the wrong one.
    /// </summary>
    public static string? MatchCameraProfile(
        IEnumerable<WlanProfileEntry> profiles, string? interfaceName = null, string pattern = "Luna")
    {
        var candidates = profiles
            .Where(p => interfaceName is null ||
                        string.Equals(p.InterfaceName, interfaceName, StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Name)
            .Where(n => n.Contains(pattern, StringComparison.OrdinalIgnoreCase) ||
                        n.EndsWith(".OSC", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return candidates.Count == 1 ? candidates[0] : null;
    }

    // ---------------------------------------------------------------------------------------------
    // Joining
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// Make sure <paramref name="interfaceName"/> is associated with <paramref name="ssid"/>, joining
    /// the saved <paramref name="profileName"/> profile if needed. Never throws for the expected
    /// outcomes (no profile, wrong adapter, no answer) — those are returned as a reason.
    /// </summary>
    public static async Task<WlanConnectResult> EnsureConnectedAsync(
        string? interfaceName,
        string? ssid,
        string? profileName = null,
        TimeSpan? timeout = null,
        CancellationToken token = default)
    {
        var started = Stopwatch.StartNew();
        var limit = timeout ?? DefaultTimeout;
        profileName = string.IsNullOrWhiteSpace(profileName) ? ssid : profileName;

        if (string.IsNullOrWhiteSpace(profileName))
            return new WlanConnectResult(WlanConnectReason.NoTarget, interfaceName, ssid, null, started.Elapsed);

        string interfaces;
        try
        {
            interfaces = await RunNetshAsync("wlan show interfaces", token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            return new WlanConnectResult(WlanConnectReason.Failed, interfaceName, ssid, profileName,
                                         started.Elapsed, ex.Message);
        }

        var states = ParseInterfaces(interfaces);

        // Resolve the adapter: the service knows its ifIndex and passes the name; without one, a
        // single wireless adapter is unambiguous, anything else is not.
        string? target = interfaceName;
        if (string.IsNullOrWhiteSpace(target))
            target = states.Count == 1 ? states[0].Name : null;

        if (string.IsNullOrWhiteSpace(target))
            return new WlanConnectResult(WlanConnectReason.NoInterface, null, ssid, profileName, started.Elapsed,
                                         states.Count == 0 ? null : string.Join(", ", states.Select(s => s.Name)));

        var current = states.FirstOrDefault(s => string.Equals(s.Name, target, StringComparison.OrdinalIgnoreCase));
        if (current is { IsConnected: true } &&
            string.Equals(current.Ssid, ssid, StringComparison.OrdinalIgnoreCase))
        {
            return new WlanConnectResult(WlanConnectReason.AlreadyConnected, target, current.Ssid,
                                         current.Profile ?? profileName, started.Elapsed);
        }

        // Is there a saved profile at all? Joining an unknown SSID silently fails, so say so up front.
        string profilesText;
        try
        {
            profilesText = await RunNetshAsync("wlan show profiles", token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            return new WlanConnectResult(WlanConnectReason.Failed, target, ssid, profileName, started.Elapsed, ex.Message);
        }

        var profiles = ParseProfiles(profilesText);

        // Only profiles listed ON THIS ADAPTER can be joined here. netsh lists them per interface,
        // and a profile saved for another adapter would run into a silent 20 s timeout - so say
        // what is actually available instead. Entries without a section (never seen in practice)
        // are kept, because then we cannot tell.
        var usable = ProfilesForInterface(profiles, target);
        if (!usable.Any(p => string.Equals(p.Name, profileName, StringComparison.OrdinalIgnoreCase)))
        {
            return new WlanConnectResult(WlanConnectReason.NoProfile, target, ssid, profileName, started.Elapsed,
                                         string.Join(", ", usable.Select(p => p.Name).Distinct().Take(8)));
        }

        string connect;
        try
        {
            string quoted = $"name=\"{profileName}\" ssid=\"{ssid ?? profileName}\" interface=\"{target}\"";
            connect = await RunNetshAsync("wlan connect " + quoted, token).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            return new WlanConnectResult(WlanConnectReason.Failed, target, ssid, profileName, started.Elapsed, ex.Message);
        }

        // netsh reports "request completed" even when the join later fails, so the answer comes from
        // the interface state, not from the exit code. Measure instead of trust.
        var deadline = DateTime.UtcNow + limit;
        var lastState = (string?)null;
        while (DateTime.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromSeconds(1), token).ConfigureAwait(false);
            try
            {
                var now = ParseInterfaces(await RunNetshAsync("wlan show interfaces", token).ConfigureAwait(false))
                    .FirstOrDefault(s => string.Equals(s.Name, target, StringComparison.OrdinalIgnoreCase));
                if (now is null) continue;

                lastState = $"{(now.IsConnected ? "verbunden" : "getrennt")}"
                          + (now.Ssid is null ? "" : $" mit '{now.Ssid}'");
                if (now.IsConnected && string.Equals(now.Ssid, ssid, StringComparison.OrdinalIgnoreCase))
                {
                    return new WlanConnectResult(WlanConnectReason.Connected, target, now.Ssid,
                                                 now.Profile ?? profileName, started.Elapsed);
                }
            }
            catch (Exception ex)
            {
                lastState = ex.Message;
            }
        }

        return new WlanConnectResult(WlanConnectReason.Timeout, target, ssid, profileName, started.Elapsed,
                                     string.IsNullOrWhiteSpace(connect) ? lastState : connect.Trim() + " | " + lastState);
    }
}
