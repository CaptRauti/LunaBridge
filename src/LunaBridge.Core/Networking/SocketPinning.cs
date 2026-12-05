using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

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

    [DllImport("iphlpapi.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
    private static extern IntPtr if_indextoname(uint ifIndex, StringBuilder name);

    /// <summary>
    /// The native interface name for an ifIndex (<c>wireless_32769</c>, <c>ethernet_32768</c>,
    /// <c>loopback_0</c>), or null when this PC has no such index. Independent of whether the
    /// adapter is connected - unlike the .NET route, which reads the IPv4 properties and answers
    /// nothing for a Wi-Fi card that is currently down.
    /// </summary>
    public static string? NativeNameOfIndex(int index)
    {
        if (index <= 0) return null;
        var buffer = new StringBuilder(256); // IF_NAMESIZE on Windows
        return if_indextoname((uint)index, buffer) == IntPtr.Zero ? null : buffer.ToString();
    }

    /// <summary>Does this PC currently have an adapter with that index?</summary>
    public static bool IndexExists(int index) => NativeNameOfIndex(index) is not null;

    /// <summary>
    /// True when the index belongs to a Wi-Fi adapter. A pin to anything else is never right for a
    /// camera link: measured 2026-12-05, camera 1 was registered with a stale <c>--if-index 19</c>,
    /// which now names <c>ethernet_32768</c> - every connect then died with "Ein ungültiges
    /// Argument" (WSAEINVAL) while the camera adapter sat on 20.
    /// </summary>
    public static bool IsWirelessIndex(int index)
        => NativeNameOfIndex(index)?.StartsWith("wireless_", StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>
    /// Apply the pin to a socket that has not been connected yet. Returns a short
    /// human-readable description for logs, or null when nothing was pinned.
    ///
    /// Refuses an index this PC does not have instead of letting the OS answer "invalid argument":
    /// a stale number is a registration mistake the operator can fix, and the raw WSAEINVAL sends
    /// them hunting for a network fault that is not there.
    /// </summary>
    public static string? Apply(Socket socket, int? interfaceIndex, string? localAddress = null)
    {
        var parts = new List<string>();
        if (interfaceIndex is int idx and > 0)
        {
            if (NativeNameOfIndex(idx) is not { } nativeName)
                throw new InvalidOperationException(
                    $"ifIndex {idx} does not exist on this PC. The service is registered with a stale " +
                    "--if-index; re-register it with --if-guid (Setup/Install -Repair) so the binding " +
                    "survives reboots and re-plugs. Refusing to pin: an unpinned socket would let " +
                    "Windows pick the wrong adapter - and with two cameras both answer on 192.168.42.1.");
            socket.SetSocketOption(SocketOptionLevel.IP, (SocketOptionName)IpUnicastIf,
                                   IPAddress.HostToNetworkOrder(idx));
            parts.Add($"IP_UNICAST_IF={idx}");
            if (!IsWirelessIndex(idx))
                parts.Add($"(WARNING: {nativeName} is not a Wi-Fi adapter)");
        }
        if (!string.IsNullOrWhiteSpace(localAddress))
        {
            socket.Bind(new IPEndPoint(IPAddress.Parse(localAddress), 0));
            parts.Add($"local={localAddress}");
        }
        return parts.Count == 0 ? null : string.Join(" ", parts);
    }
}
