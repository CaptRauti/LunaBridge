using System.Net.NetworkInformation;
using LunaBridge.Core.Config;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Pairing;
using Xunit;

namespace LunaBridge.Core.Tests;

public class NetworkAdapterServiceTests
{
    [Fact]
    public void ListsRealAdaptersAndExcludesLoopback()
    {
        var all = NetworkAdapterService.ListAdapters();
        Assert.NotNull(all);
        Assert.DoesNotContain(all, a => a.Type == NetworkInterfaceType.Loopback);
        Assert.DoesNotContain(all, a => a.Type == NetworkInterfaceType.Tunnel);
        // Display string is non-empty for every entry.
        Assert.All(all, a => Assert.False(string.IsNullOrWhiteSpace(a.Display)));
    }

    [Fact]
    public void WirelessOnlyFilterReturnsOnlyWireless()
    {
        var wifi = NetworkAdapterService.ListAdapters(wirelessOnly: true);
        Assert.All(wifi, a => Assert.True(a.IsWireless));
    }

    // ---------------------------------------------------------------------------------------------
    // Wi-Fi-Direct-Virtualadapter (gemessen am Dev-PC, 05.12.2026)
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void FlagsTheWifiDirectVirtualAdapterByItsDriverDescription()
    {
        // Genau so steht er in NetworkInterface.GetAllNetworkInterfaces(): als Wireless80211.
        Assert.True(NetworkAdapterService.IsVirtualWireless(
            "LAN-Verbindung* 4", "Microsoft Wi-Fi Direct Virtual Adapter #3",
            NetworkInterfaceType.Wireless80211));
        Assert.True(NetworkAdapterService.IsVirtualWireless(
            "Local Area Connection* 12", "Microsoft Wi-Fi Direct Virtual Adapter #4",
            NetworkInterfaceType.Wireless80211));
        Assert.True(NetworkAdapterService.IsVirtualWireless(
            "WLAN", "Microsoft WiFi Direct Virtual Adapter", NetworkInterfaceType.Wireless80211));
    }

    [Fact]
    public void FlagsItByItsInterfaceNameWhenTheDriverStringIsDifferent()
    {
        // Zweites Signal: der von Windows vergebene Name ist lokalisiert, das Sternchen traegt nur
        // dieser Virtualadapter.
        Assert.True(NetworkAdapterService.IsVirtualWireless(
            "LAN-Verbindung* 5", "irgendein anderer Treibertext",
            NetworkInterfaceType.Wireless80211));
        Assert.True(NetworkAdapterService.IsVirtualWireless(
            "Local Area Connection* 2", null, NetworkInterfaceType.Wireless80211));
    }

    [Theory]
    [InlineData("WLAN 2", "Intel(R) Wi-Fi 6 AX200 160MHz #2", NetworkInterfaceType.Wireless80211)]
    [InlineData("WLAN 3", "TP-Link Wireless USB Adapter", NetworkInterfaceType.Wireless80211)]
    [InlineData("WLAN 4", "Realtek 8812AU Wireless LAN 802.11ac USB NIC", NetworkInterfaceType.Wireless80211)]
    [InlineData("Ethernet 4", "Realtek PCIe GbE Family Controller #2", NetworkInterfaceType.Ethernet)]
    // "LAN-Verbindung* 3" ist ein WAN-Miniport (SSTP), kein WLAN-Adapter - und ohne WLAN-Typ
    // interessiert der Name nicht.
    [InlineData("LAN-Verbindung* 3", "WAN Miniport (SSTP)", NetworkInterfaceType.Tunnel)]
    [InlineData("Ethernet*", "Sternchen ohne LAN-Verbindung", NetworkInterfaceType.Ethernet)]
    [InlineData("LAN-Verbindung 2", "ohne Sternchen", NetworkInterfaceType.Wireless80211)]
    public void DoesNotFlagRealAdapters(string name, string description, NetworkInterfaceType type)
        => Assert.False(NetworkAdapterService.IsVirtualWireless(name, description, type));

    [Fact]
    public void TheChoiceListNeverContainsAVirtualAdapter()
    {
        // Livelauf gegen die echten Karten dieses PCs: die Liste, aus der der Assistent waehlt, darf
        // keinen Virtualadapter enthalten - und wer ihn ausdruecklich anfordert, bekommt ihn auch.
        var chosen = NetworkAdapterService.ListAdapters(wirelessOnly: true);
        Assert.All(chosen, a => Assert.False(a.IsVirtual));

        var withVirtual = NetworkAdapterService.ListAdapters(wirelessOnly: true, includeVirtual: true);
        Assert.True(withVirtual.Count >= chosen.Count);
        Assert.All(withVirtual.Where(a => a.IsVirtual),
            a => Assert.True(NetworkAdapterService.IsVirtualWireless(
                a.Name, a.Description, a.Type)));
    }
}

public class SettingsStoreTests
{
    [Fact]
    public void RoundTripsThroughJson()
    {
        var path = Path.Combine(Path.GetTempPath(), $"lunabridge-settings-{Guid.NewGuid():N}.json");
        try
        {
            var original = new LunaBridgeSettings
            {
                WifiAdapterId = "abc-123",
                WifiAdapterName = "WLAN 2",
                CameraBleName = "Luna Ultra 7A2",
                CameraSsid = "Insta360 Luna Ultra.OSC",
                PairedCameraName = "Luna Ultra",
                PairedCameraSerial = "LN0-0001",
                PreferredWidth = 1280,
                PreferredHeight = 720,
                PreferredFps = 25,
            };
            SettingsStore.Save(original, path);
            var loaded = SettingsStore.Load(path);

            Assert.Equal(original.WifiAdapterId, loaded.WifiAdapterId);
            Assert.Equal(original.CameraSsid, loaded.CameraSsid);
            Assert.Equal(original.PairedCameraSerial, loaded.PairedCameraSerial);
            Assert.Equal(1280, loaded.PreferredWidth);
            Assert.Equal(25, loaded.PreferredFps);
            Assert.True(loaded.HasWifiAdapter);
            Assert.True(loaded.IsPaired);
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    [Fact]
    public void MissingFileYieldsDefaults()
    {
        var path = Path.Combine(Path.GetTempPath(), $"lunabridge-missing-{Guid.NewGuid():N}.json");
        var s = SettingsStore.Load(path);
        Assert.False(s.HasWifiAdapter);
        Assert.False(s.IsPaired);
        Assert.Equal("Insta360 Luna Ultra.OSC", s.CameraSsid);
    }
}

public class MockPairingServiceTests
{
    [Fact]
    public async Task ProducesTheFullSequenceEndingPaired()
    {
        var service = new MockPairingService(stepDelayMs: 1);
        var states = new List<PairingState>();
        await foreach (var progress in service.PairAsync())
            states.Add(progress.State);

        Assert.Contains(PairingState.Scanning, states);
        Assert.Contains(PairingState.AwaitingCameraApproval, states);
        Assert.Contains(PairingState.ReadingWifiCredentials, states);
        Assert.Equal(PairingState.Paired, states[^1]);
        Assert.NotNull(service.PairedCamera);
    }
}
