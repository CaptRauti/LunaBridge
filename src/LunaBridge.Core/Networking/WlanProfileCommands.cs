namespace LunaBridge.Core.Networking;

/// <summary>
/// The netsh command lines that create, scope and remove a WLAN profile — pure string building, so
/// the exact spelling can be pinned by tests. Execution stays in <see cref="WlanConnector.RunNetshAsync"/>
/// (or in the setup's injected runner).
///
/// Two netsh details are load-bearing:
/// <list type="number">
/// <item><b>interface=</b> scopes the profile to one adapter. That is the whole point: a profile
/// imported without it is offered on <em>every</em> wireless adapter, and Windows will happily drop
/// the internet connection to join the camera AP. Scoped, the internet adapter cannot even see it.</item>
/// <item><b>user=all</b> makes it an all-user profile. The LunaBridge service runs as a system
/// service and joins the network itself; a per-user profile is invisible to it and the join fails
/// with "no profile" although the user just imported one.</item>
/// </list>
/// </summary>
public static class WlanProfileCommands
{
    /// <summary>Quote a netsh argument value. Adapter names ("WLAN 3") and paths contain spaces.</summary>
    public static string Quote(string value) => $"\"{value}\"";

    /// <summary>All saved profiles, or only those of one adapter.</summary>
    public static string ShowProfilesArgs(string? interfaceName = null) =>
        string.IsNullOrWhiteSpace(interfaceName)
            ? "wlan show profiles"
            : $"wlan show profiles interface={Quote(interfaceName)}";

    /// <summary>
    /// Import <paramref name="profilePath"/> for exactly one adapter. See the class remarks for why
    /// both switches are mandatory.
    /// </summary>
    public static string AddProfileArgs(string profilePath, string interfaceName) =>
        $"wlan add profile filename={Quote(profilePath)} interface={Quote(interfaceName)} user=all";

    /// <summary>Remove one profile from one adapter. Without interface= it would go everywhere.</summary>
    public static string DeleteProfileArgs(string ssid, string interfaceName) =>
        $"wlan delete profile name={Quote(ssid)} interface={Quote(interfaceName)}";

    /// <summary>
    /// Does this netsh output look like an error? Only used to put a readable line into the log —
    /// success is decided by reading the profile list back, never by this (netsh's exit code and its
    /// wording are both unreliable, and the wording is localized).
    /// </summary>
    public static bool LooksLikeFailure(string? netshOutput)
    {
        if (string.IsNullOrWhiteSpace(netshOutput)) return false;
        string text = netshOutput.ToLowerInvariant();
        return text.Contains("ungültig") || text.Contains("invalid")
            || text.Contains("fehler") || text.Contains("error")
            || text.Contains("nicht gefunden") || text.Contains("not found")
            || text.Contains("verweigert") || text.Contains("denied")
            || text.Contains("kein profil") || text.Contains("no profile");
    }

    /// <summary>
    /// The first non-empty line of netsh output that carries text, trimmed for a log line. netsh
    /// echoes the command it ran first, so the raw text is not shown as a headline anywhere.
    /// </summary>
    public static string? FirstMeaningfulLine(string? netshOutput)
    {
        if (string.IsNullOrWhiteSpace(netshOutput)) return null;
        foreach (var raw in netshOutput.Split('\n'))
        {
            string line = raw.Trim().TrimEnd('\r');
            if (line.Length > 0) return line.Length > 200 ? line[..200] + "…" : line;
        }
        return null;
    }
}
