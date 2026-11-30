using LunaBridge.Core.Networking;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The netsh text parsers, pinned against output captured on a German Windows 11 (netsh speaks the
/// display language) plus the English label set. Parsing is the fragile part of the WLAN join, so it
/// is tested without hardware — the join itself is tested live by
/// <see cref="EnsureConnectedAsync_RealProfile_WhenConfigured"/>.
/// </summary>
public class WlanConnectorTests
{
    // Captured on the target machine: three wireless adapters, all associated.
    private const string GermanInterfaces = """
        Es sind 3 Schnittstellen auf dem System vorhanden:

            Name                   : WLAN 2
            Beschreibung            : Intel(R) Wi-Fi 6E AX211 160MHz
            GUID                   : 11111111-2222-3333-4444-555555555555
            Physische Adresse       : 11:22:33:44:55:66
            Status                  : Verbunden
            SSID                   : RTBNETAX
            AP BSSID               : aa:bb:cc:dd:ee:ff
            Signal                 : 71%
            Profil                 : RTBNETAX

            Name                   : WLAN 3
            Beschreibung            : TP-Link Wireless USB Adapter
            GUID                   : 66666666-7777-8888-9999-000000000000
            Physische Adresse       : 22:33:44:55:66:77
            Status                  : Verbunden
            SSID                   : Luna Ultra 9SVKRS.OSC
            Signal                 : 96%
            Profil                 : Luna Ultra 9SVKRS.OSC

            Name                   : WLAN 4
            Beschreibung            : TP-Link Wireless USB Adapter #2
            Status                  : Nicht verbunden
            Signal                 : 0%
        """;

    private const string EnglishInterfaces = """
        There are 2 interfaces on the system:

            Name                   : Wi-Fi
            Description            : Intel(R) Wi-Fi 6E AX211 160MHz
            GUID                   : 11111111-2222-3333-4444-555555555555
            Physical address       : 11:22:33:44:55:66
            State                  : connected
            SSID                   : Luna Ultra 9SVKRS.OSC
            BSSID                  : aa:bb:cc:dd:ee:ff
            Signal                 : 96%
            Profile                : Luna Ultra 9SVKRS.OSC

            Name                   : Wi-Fi 2
            Description            : TP-Link Wireless USB Adapter
            State                  : disconnected
        """;

    private const string GermanProfiles = """
        Profile auf Schnittstelle WLAN 2:

        Gruppenrichtlinienprofile (schreibgeschützt)
        ---------------------------------
            <Kein>

        Benutzerprofile
        ---------------
            Profil für alle Benutzer : RTBNETAX
            Profil für alle Benutzer : Luna Ultra 9SVKRS.OSC

        Profile auf Schnittstelle WLAN 3:

        Benutzerprofile
        ---------------
            Profil für alle Benutzer : RTBNETAX
            Profil für alle Benutzer : Luna Ultra 9SVKRS.OSC
            Profil für alle Benutzer : Luna Ultra XXXXXX.OSC
        """;

    private const string EnglishProfiles = """
        Profiles on interface Wi-Fi:

        Group policy profiles (read only)
        ---------------------------------
            <None>

        User profiles
        -------------
            All User Profile     : RTBNETAX
            All User Profile     : Luna Ultra 9SVKRS.OSC
        """;

    [Fact]
    public void ParseInterfaces_German_ReadsAllAdaptersAndAssociations()
    {
        var states = WlanConnector.ParseInterfaces(GermanInterfaces);

        Assert.Equal(3, states.Count);
        Assert.Equal(new[] { "WLAN 2", "WLAN 3", "WLAN 4" }, states.Select(s => s.Name));

        var luna = states[1];
        Assert.Equal("Verbunden", luna.State);
        Assert.True(luna.IsConnected);
        Assert.Equal("Luna Ultra 9SVKRS.OSC", luna.Ssid);
        Assert.Equal("Luna Ultra 9SVKRS.OSC", luna.Profile);   // trailing space from netsh is trimmed

        var idle = states[2];
        Assert.False(idle.IsConnected);
        Assert.Null(idle.Ssid);
        Assert.Equal("Nicht verbunden", idle.State);            // a space in the value must not split the line
    }

    [Fact]
    public void ParseInterfaces_English_ReadsStateAndSsid()
    {
        var states = WlanConnector.ParseInterfaces(EnglishInterfaces);

        Assert.Equal(2, states.Count);
        Assert.True(states[0].IsConnected);
        Assert.Equal("Luna Ultra 9SVKRS.OSC", states[0].Ssid);
        Assert.False(states[1].IsConnected);
        Assert.Equal("disconnected", states[1].State);
    }

    [Fact]
    public void ParseInterfaces_EmptyOrGarbage_ReturnsNothing()
    {
        Assert.Empty(WlanConnector.ParseInterfaces(""));
        Assert.Empty(WlanConnector.ParseInterfaces("Der Dienst \"WLAN AutoConfig\" wird nicht ausgeführt."));
    }

    [Fact]
    public void ParseProfiles_German_KeepsNamesAndSectionInterface()
    {
        var profiles = WlanConnector.ParseProfiles(GermanProfiles);

        // "<Kein>" (group policy) must not become a profile; every real name is kept once per section.
        Assert.All(profiles, p => Assert.NotEqual("<Kein>", p.Name));
        Assert.Contains(profiles, p => p is { Name: "Luna Ultra 9SVKRS.OSC", InterfaceName: "WLAN 2" });
        Assert.Contains(profiles, p => p is { Name: "Luna Ultra XXXXXX.OSC", InterfaceName: "WLAN 3" });
        Assert.Contains(profiles, p => p is { Name: "RTBNETAX", InterfaceName: "WLAN 3" });
        Assert.Equal(5, profiles.Count);
    }

    [Fact]
    public void ParseProfiles_English_ReadsAllUserProfile()
    {
        var profiles = WlanConnector.ParseProfiles(EnglishProfiles);

        Assert.Equal(2, profiles.Count);
        Assert.Contains(profiles, p => p is { Name: "Luna Ultra 9SVKRS.OSC", InterfaceName: "Wi-Fi" });
        Assert.DoesNotContain(profiles, p => p.Name == "<None>");
    }

    [Fact]
    public void MatchCameraProfile_SingleLunaAp_IsFound()
    {
        var profiles = WlanConnector.ParseProfiles(EnglishProfiles);

        var match = WlanConnector.MatchCameraProfile(profiles);

        Assert.Equal("Luna Ultra 9SVKRS.OSC", match);
    }

    [Fact]
    public void MatchCameraProfile_TwoCameras_IsNotAGuess()
    {
        // Two Luna APs in range: joining either one is a coin flip, so the answer must be "unknown".
        var profiles = WlanConnector.ParseProfiles(GermanProfiles);

        Assert.Null(WlanConnector.MatchCameraProfile(profiles));
    }

    [Fact]
    public void MatchCameraProfile_HonoursTheInterfaceFilter()
    {
        var profiles = WlanConnector.ParseProfiles(GermanProfiles);

        // WLAN 2 only knows one camera; WLAN 3 knows both.
        Assert.Equal("Luna Ultra 9SVKRS.OSC", WlanConnector.MatchCameraProfile(profiles, "WLAN 2"));
        Assert.Null(WlanConnector.MatchCameraProfile(profiles, "WLAN 3"));
    }

    [Fact]
    public void MatchCameraProfile_NoCameraProfile_ReturnsNull()
    {
        var profiles = new[] { new WlanConnector.WlanProfileEntry("RTBNETAX", "WLAN 2") };

        Assert.Null(WlanConnector.MatchCameraProfile(profiles));
    }

    [Fact]
    public void ProfilesForInterface_KeepsOnlyThatAdaptersSection()
    {
        var profiles = WlanConnector.ParseProfiles(GermanProfiles);

        var onWlan2 = WlanConnector.ProfilesForInterface(profiles, "WLAN 2");
        var onWlan3 = WlanConnector.ProfilesForInterface(profiles, "WLAN 3");

        Assert.DoesNotContain(onWlan2, p => p.Name == "Luna Ultra XXXXXX.OSC");   // saved on WLAN 3 only
        Assert.Contains(onWlan3, p => p.Name == "Luna Ultra XXXXXX.OSC");
        Assert.Equal(3, onWlan3.Count);

        // Without an adapter name nothing is filtered - the caller decides, not the parser.
        Assert.Equal(5, WlanConnector.ProfilesForInterface(profiles, null).Count);
    }

    [Fact]
    public void Result_Ok_CoversBothSuccessfulReasonsOnly()
    {
        static WlanConnector.WlanConnectResult Make(WlanConnector.WlanConnectReason reason)
            => new(reason, "WLAN 3", "Luna Ultra 9SVKRS.OSC", "Luna Ultra 9SVKRS.OSC", TimeSpan.Zero);

        Assert.True(Make(WlanConnector.WlanConnectReason.Connected).Ok);
        Assert.True(Make(WlanConnector.WlanConnectReason.AlreadyConnected).Ok);
        foreach (var reason in Enum.GetValues<WlanConnector.WlanConnectReason>()
                     .Where(r => r is not (WlanConnector.WlanConnectReason.Connected
                                        or WlanConnector.WlanConnectReason.AlreadyConnected)))
        {
            Assert.False(Make(reason).Ok);
        }
    }

    [Fact]
    public async Task EnsureConnectedAsync_WithoutTarget_DoesNotTouchTheAdapter()
    {
        var result = await WlanConnector.EnsureConnectedAsync("WLAN 3", ssid: null, profileName: null);

        Assert.Equal(WlanConnector.WlanConnectReason.NoTarget, result.Reason);
        Assert.False(result.Ok);
    }

    /// <summary>
    /// Live check against this PC's real Wi-Fi. Opt in, because it changes the machine's state:
    ///
    ///   LUNABRIDGE_WLAN_TEST_SSID="Luna Ultra 9SVKRS.OSC" dotnet test --filter WlanConnector
    ///
    /// It joins a saved profile and proves the whole path (profile list -> netsh connect ->
    /// association) instead of only the parsers.
    /// </summary>
    [Fact]
    public async Task EnsureConnectedAsync_RealProfile_WhenConfigured()
    {
        var ssid = Environment.GetEnvironmentVariable("LUNABRIDGE_WLAN_TEST_SSID");
        if (string.IsNullOrWhiteSpace(ssid)) return;   // not opted in

        var interfaceName = Environment.GetEnvironmentVariable("LUNABRIDGE_WLAN_TEST_IF");
        var result = await WlanConnector.EnsureConnectedAsync(interfaceName, ssid,
            timeout: TimeSpan.FromSeconds(25));

        Assert.True(result.Ok, $"{result.Reason}: {result.Detail} (Adapter {result.InterfaceName})");
        Assert.Equal(ssid, result.Ssid);
    }
}
