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
    bool IsUp)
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
                ni.OperationalStatus, wifi, ni.OperationalStatus == OperationalStatus.Up));
        }
        return list
            .OrderByDescending(a => a.IsWireless)
            .ThenBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
