using System.Net.NetworkInformation;

namespace LunaBridge.Core.Networking;

/// <summary>A host network adapter the user can dedicate to the camera link.</summary>
public sealed record NetworkAdapterInfo(
    string Id,
    string Name,
    string Description,
    NetworkInterfaceType Type,
    OperationalStatus Status,
    bool IsWireless,
    bool IsUp,
    /// <summary>
    /// Windows interface index (ifIndex) — the number that identifies this adapter inside a service
    /// binPath (<c>--if-index</c>) and the only thing that tells two cameras apart: every camera
    /// answers on 192.168.42.1, so "which network is this session on?" is answered by the index, not
    /// by the address. 0 = unknown.
    /// </summary>
    int Index = 0)
{
    public string Display =>
        $"{(IsWireless ? "WLAN" : "LAN")} · {Name} — {Description} [{Status}]";
}

public static class NetworkAdapterService
{
    /// <summary>
    /// Enumerate real (non-loopback, non-tunnel) adapters. Wireless adapters are
    /// listed first because they are the ones that can join the camera AP.
    /// </summary>
    public static IReadOnlyList<NetworkAdapterInfo> ListAdapters(bool wirelessOnly = false)
    {
        var list = new List<NetworkAdapterInfo>();
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                continue;
            bool wifi = ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211;
            if (wirelessOnly && !wifi) continue;
            list.Add(new NetworkAdapterInfo(
                ni.Id, ni.Name, ni.Description, ni.NetworkInterfaceType,
                ni.OperationalStatus, wifi, ni.OperationalStatus == OperationalStatus.Up,
                IndexOf(ni)));
        }
        return list
            .OrderByDescending(a => a.IsWireless)
            .ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// ifIndex of one adapter, or 0 when it has no IPv4 properties (down or IPv6-only). Never throws:
    /// an adapter that cannot be read is "unknown", not an error.
    /// </summary>
    public static int IndexOf(NetworkInterface ni)
    {
        try { return ni.GetIPProperties()?.GetIPv4Properties()?.Index ?? 0; }
        catch { return 0; }
    }

    /// <summary>
    /// Adapter name for an ifIndex ("WLAN 4"), or null when this PC has no such adapter. The client
    /// names the network a <em>service</em> reports with this: the service knows its own index, the
    /// name is a local lookup.
    /// </summary>
    public static string? NameOfIndex(int index)
    {
        if (index <= 0) return null;
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                continue;
            if (IndexOf(ni) == index) return ni.Name;
        }
        return null;
    }

    /// <summary>
    /// ifIndex of the adapter with this interface GUID, or 0 when this PC has no such adapter.
    /// <see cref="NetworkInterface.Id"/> (e.g. <c>{e076d542-…}</c>) is the <em>stable</em> identity of
    /// a network adapter; the ifIndex is not — Windows hands out a new number after a reboot, a
    /// driver reinstall or a USB re-plug, and every service then logs "kein Adapter mit ifIndex n"
    /// while the adapter sits right there. Services therefore bind with <c>--if-guid</c> and keep
    /// <c>--if-index</c> only as the fallback. Comparison ignores case and surrounding braces, so a
    /// binPath may carry either spelling.
    /// </summary>
    public static int IndexOfId(string? id) => ResolveId(id).Index;

    /// <summary>
    /// Like <see cref="IndexOfId"/>, but keeps apart what a bare index cannot: "this PC has no such
    /// adapter" versus "the adapter is right here, its ifIndex is just not readable yet".
    /// <see cref="IndexOf"/> answers 0 in both cases — a Wi-Fi adapter without an active connection
    /// has no IPv4 properties, and a service that starts before its stick enumerates sees exactly
    /// that. A caller reading the 0 as "not found" falls back to a stored <c>--if-index</c>; if that
    /// number is stale, the socket is pinned to a foreign adapter and every connect dies with
    /// "invalid argument" for the life of the process. Measured 2026-12-05: camera 1 held
    /// <c>--if-index 19</c>, its adapter sat on 20, the link never came up until the service was
    /// restarted with the corrected number.
    /// </summary>
    public static (bool Found, int Index) ResolveId(string? id)
    {
        var want = NormalizeId(id);
        if (want.Length == 0) return (false, 0);
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                continue;
            if (string.Equals(NormalizeId(ni.Id), want, StringComparison.OrdinalIgnoreCase))
                return (true, IndexOf(ni));
        }
        return (false, 0);
    }

    /// <summary>
    /// Interface GUID of the adapter that currently has this ifIndex (no braces), or null. The
    /// installer uses the pair to migrate an installation that only recorded <c>--if-index</c>:
    /// while the number still resolves it is turned into the stable GUID.
    /// </summary>
    public static string? IdOfIndex(int index)
    {
        if (index <= 0) return null;
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                continue;
            if (IndexOf(ni) == index) return NormalizeId(ni.Id);
        }
        return null;
    }

    private static string NormalizeId(string? id)
        => (id ?? string.Empty).Trim().Trim('{', '}');

    /// <summary>
    /// "WLAN 4 (ifIndex 46)" — what the UI shows for a session. A removed adapter still shows up as a
    /// bare index: the fact "the service sits on 46" must not silently disappear.
    /// </summary>
    public static string DescribeIndex(int index)
        => NameOfIndex(index) is { } name ? $"{name} (ifIndex {index})" : $"ifIndex {index}";
}
