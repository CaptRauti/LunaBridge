using System.Net.Sockets;
using LunaBridge.Core.Networking;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Die Adapterbindung des Kamera-Links. Zwei Fehler aus der Praxis halten diese Tests fest:
///
/// 1. Ein <c>--if-index</c> ist nach Reboot/Treiber/Umstecken eine andere Nummer. Kamera 1 stand auf
///    19, ihr Adapter sass auf 20 (gemessen 2026-12-05) — jeder Verbindungsversuch starb mit
///    "Ein ungültiges Argument" (WSAEINVAL), und weil der Pin beim Start einmal gezogen wurde, kam
///    der Link fuer die gesamte Laufzeit des Dienstes nicht zustande.
/// 2. Die Nummer 19 gab es zwar, sie gehoerte aber zu <c>ethernet_32768</c>. Ein Rueckfall auf einen
///    Index, der keinen WLAN-Adapter benennt, ist also auch dann falsch, wenn er existiert.
/// </summary>
public class AdapterPinSocketTests
{
    [Fact]
    public void ResolveIdDistinguishesMissingAdapterFromUnreadableIndex()
    {
        var (found, _) = NetworkAdapterService.ResolveId(null);
        Assert.False(found);
        Assert.Equal(0, NetworkAdapterService.ResolveId("").Index);
        Assert.Equal(0, NetworkAdapterService.ResolveId("   ").Index);
        Assert.Equal(0, NetworkAdapterService.ResolveId("nicht-mal-eine-guid").Index);
        Assert.False(NetworkAdapterService.ResolveId("{00000000-0000-0000-0000-000000000000}").Found);

        foreach (var adapter in NetworkAdapterService.ListAdapters().Where(a => a.Index > 0))
        {
            var (liveFound, liveIndex) = NetworkAdapterService.ResolveId(adapter.Id);
            Assert.True(liveFound, $"Adapter {adapter.Id} sollte gefunden werden");
            Assert.Equal(adapter.Index, liveIndex);
            Assert.Equal(NetworkAdapterService.IndexOfId(adapter.Id), liveIndex);
        }
    }

    [Fact]
    public void NativeNameTellsApartExistingFromMissingIndexes()
    {
        Assert.False(SocketPinning.IndexExists(0));
        Assert.False(SocketPinning.IndexExists(-1));
        Assert.Null(SocketPinning.NativeNameOfIndex(999_999));
        Assert.False(SocketPinning.IsWirelessIndex(999_999));

        // ifIndex 1 ist auf jedem Windows der Loopback - vorhanden, aber kein WLAN.
        if (SocketPinning.IndexExists(1))
        {
            Assert.False(SocketPinning.IsWirelessIndex(1));
            Assert.False(string.IsNullOrWhiteSpace(SocketPinning.NativeNameOfIndex(1)));
        }

        foreach (var adapter in NetworkAdapterService.ListAdapters().Where(a => a.Index > 0 && a.IsWireless))
            Assert.True(SocketPinning.IsWirelessIndex(adapter.Index),
                $"ifIndex {adapter.Index} ({adapter.Name}) sollte als WLAN erkannt werden");
    }

    [Fact]
    public void ApplyRefusesAnIndexWithoutAdapter()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        var ex = Assert.Throws<InvalidOperationException>(() => SocketPinning.Apply(socket, 999_999));
        Assert.Contains("999999", ex.Message);
        Assert.Contains("--if-guid", ex.Message);   // nennt die Reparatur, nicht nur den Fehler
    }

    [Fact]
    public void ApplyWithoutPinDoesNothing()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        Assert.Null(SocketPinning.Apply(socket, null));
        Assert.Null(SocketPinning.Apply(socket, 0));
    }

    [Fact]
    public void ApplyOnAWifiIndexReportsThePinWithoutWarning()
    {
        var adapter = NetworkAdapterService.ListAdapters().FirstOrDefault(a => a.Index > 0 && a.IsWireless);
        if (adapter is null) return;   // Rechner ohne WLAN-Karte

        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        var described = SocketPinning.Apply(socket, adapter.Index);
        Assert.NotNull(described);
        Assert.Contains($"IP_UNICAST_IF={adapter.Index}", described);
        Assert.DoesNotContain("WARNING", described);
    }
}
