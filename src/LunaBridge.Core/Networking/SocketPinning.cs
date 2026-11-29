using System.Net;
using System.Net.Sockets;

namespace LunaBridge.Core.Networking;

/// <summary>
/// Pins a socket to one network adapter (and optionally to one local address).
///
/// Why this exists: with two Luna cameras joined at the same time the host has two
/// Wi-Fi links whose <em>remote</em> address is identical (both cameras are
/// 192.168.42.1) and whose <em>local</em> address is handed out per camera by that
/// camera's own DHCP server, so it can collide after a reconnect. Neither address can
/// therefore select the link. The adapter can: <c>IP_UNICAST_IF</c> fixes the outgoing
/// interface before the normal route lookup runs.
///
/// Measured on hardware 2026-11-29: ifIndex 39 (WLAN 3) -> camera A, ifIndex 46
/// (WLAN 4) -> camera B; both with the remote address 192.168.42.1.
/// </summary>
public static class SocketPinning
{
    /// <summary>
    /// Windows <c>IP_UNICAST_IF</c>. Not in <see cref="SocketOptionName"/>, hence the cast.
    /// The option value is the interface index in <b>network byte order</b>.
    /// </summary>
    public const int IpUnicastIf = 31;

    /// <summary>
    /// Apply the pin to a socket that has not been connected yet. Returns a short
    /// human-readable description for logs, or null when nothing was pinned.
    /// </summary>
    public static string? Apply(Socket socket, int? interfaceIndex, string? localAddress = null)
    {
        var parts = new List<string>();
        if (interfaceIndex is int idx and > 0)
        {
            socket.SetSocketOption(SocketOptionLevel.IP, (SocketOptionName)IpUnicastIf,
                                   IPAddress.HostToNetworkOrder(idx));
            parts.Add($"IP_UNICAST_IF={idx}");
        }
        if (!string.IsNullOrWhiteSpace(localAddress))
        {
            socket.Bind(new IPEndPoint(IPAddress.Parse(localAddress), 0));
            parts.Add($"local={localAddress}");
        }
        return parts.Count == 0 ? null : string.Join(" ", parts);
    }
}
