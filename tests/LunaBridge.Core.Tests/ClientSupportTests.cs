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
