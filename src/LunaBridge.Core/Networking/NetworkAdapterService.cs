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
    /// "WLAN 4 (ifIndex 46)" — what the UI shows for a session. A removed adapter still shows up as a
    /// bare index: the fact "the service sits on 46" must not silently disappear.
    /// </summary>
    public static string DescribeIndex(int index)
        => NameOfIndex(index) is { } name ? $"{name} (ifIndex {index})" : $"ifIndex {index}";
}
