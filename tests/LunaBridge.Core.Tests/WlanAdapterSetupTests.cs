using System.Net.NetworkInformation;
using LunaBridge.Core.Networking;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The WLAN adapter setup: profile XML, the netsh command lines, and the sequence that binds the
/// camera profile to one adapter and keeps it off every other one.
///
/// The sequence is driven through an injected runner that simulates netsh (it reads the XML file the
/// production code hands over and keeps a per-adapter profile set), so the test proves the order and
/// the outcome — profile on the chosen adapter, nowhere else — without touching a real adapter. What
/// it cannot prove is that Windows accepts the file; that is the live path and stays a manual check.
/// </summary>
public class WlanAdapterSetupTests
{
    private const string Ssid = "Luna Ultra 9SVKRS.OSC";
    private const string Passphrase = "luna-wlan-2026";

    // ---------------------------------------------------------------------------------------------
    // Profile XML
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void Build_Passphrase_ProducesAProfileWindowsCanImport()
    {
        string xml = WlanProfileXml.Build(Ssid, Passphrase);

        Assert.Contains("<WLANProfile xmlns=\"http://www.microsoft.com/networking/WLAN/profile/v1\">", xml);
        Assert.Contains($"<name>{Ssid}</name>", xml);
        Assert.Contains("<authentication>WPA2PSK</authentication>", xml);
        Assert.Contains("<encryption>AES</encryption>", xml);
        Assert.Contains("<keyType>passPhrase</keyType>", xml);
        Assert.Contains($"<keyMaterial>{Passphrase}</keyMaterial>", xml);
    }

    [Fact]
    public void Build_KeepsWindowsFromLeavingTheCameraForAnotherNetwork()
    {
        // autoSwitch=false is the hotspot protection: while associated with the camera, Windows must
        // not go hunting for another network - that costs frames and, on a weak link, the session.
        string xml = WlanProfileXml.Build(Ssid, Passphrase);

        Assert.Contains("<autoSwitch>false</autoSwitch>", xml);
        Assert.Contains("<connectionMode>auto</connectionMode>", xml);
    }

    [Fact]
    public void Build_SixtyFourHexDigits_IsAKeyNotAPassphrase()
    {
        string key = new string('a', 64);

        string xml = WlanProfileXml.Build(Ssid, key);

        Assert.Contains("<keyType>networkKey</keyType>", xml);
    }

    [Theory]
    [InlineData("aaaa&bbbb")]           // an ampersand is legal on the camera and breaks raw XML
    [InlineData("a<b>c-luna-2026")]
    [InlineData("quote\"inside-2026")]
    [InlineData("apostrophe'inside-2026")]
    public void Build_EscapesSpecialCharacters(string password)
    {
        string xml = WlanProfileXml.Build(Ssid, password);

        Assert.DoesNotContain("<keyMaterial>" + password + "</keyMaterial>", xml);
        Assert.Contains("<keyMaterial>", xml);
        // The escaped form must be what Windows reads back as the original password.
        Assert.Contains(WlanProfileXml.Escape(password), xml);
    }

    [Fact]
    public void Escape_LeavesPlainTextAlone()
    {
        Assert.Equal("Luna Ultra 9SVKRS.OSC", WlanProfileXml.Escape(Ssid));
    }

    [Fact]
    public void Validate_RejectsWhatNetshWouldOnlyFailOnAtJoinTime()
    {
        Assert.False(WlanProfileXml.Validate(null, Passphrase).Ok);
        Assert.False(WlanProfileXml.Validate("   ", Passphrase).Ok);
        Assert.False(WlanProfileXml.Validate(Ssid, null).Ok);
        Assert.False(WlanProfileXml.Validate(Ssid, "short").Ok);                   // under 8 characters
        Assert.False(WlanProfileXml.Validate(Ssid, new string('x', 64)).Ok);       // 64 non-hex chars: neither
        Assert.False(WlanProfileXml.Validate(Ssid, new string('x', 64 + 1)).Ok);
        Assert.True(WlanProfileXml.Validate(Ssid, Passphrase).Ok);
        Assert.True(WlanProfileXml.Validate(Ssid, "12345678").Ok);                 // 8 characters is the floor
        Assert.True(WlanProfileXml.Validate(Ssid, new string('x', 63)).Ok);        // 63 is the longest passphrase
        Assert.True(WlanProfileXml.Validate(Ssid, new string('A', 64)).Ok);        // hex, upper case
    }

    [Fact]
    public void Validate_CountsSsidBytesNotCharacters()
    {
        // 32 ASCII characters are exactly the limit; 33 are not. The SSID is an 802.11 field of
        // 32 bytes, so a non-ASCII SSID hits the limit earlier - counting chars would let it through.
        Assert.True(WlanProfileXml.Validate(new string('a', 32), Passphrase).Ok);
        Assert.False(WlanProfileXml.Validate(new string('a', 33), Passphrase).Ok);
        Assert.False(WlanProfileXml.Validate(new string('ä', 20), Passphrase).Ok);   // 20 chars, 40 bytes
    }

    [Fact]
    public void Build_RefusesAnInvalidProfileInsteadOfHandingItToNetsh()
    {
        Assert.Throws<ArgumentException>(() => WlanProfileXml.Build(Ssid, "short"));
    }

    // ---------------------------------------------------------------------------------------------
    // Command lines
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void AddProfileArgs_ScopesToOneAdapterAndToAllUsers()
    {
        string args = WlanProfileCommands.AddProfileArgs(@"C:\Temp\p.xml", "WLAN 3");

        // interface= keeps the profile off the internet adapter; user=all is what makes it visible to
        // the service, which joins the network as a system service, not as this user.
        Assert.Equal("wlan add profile filename=\"C:\\Temp\\p.xml\" interface=\"WLAN 3\" user=all", args);
    }

    [Fact]
    public void DeleteProfileArgs_ScopesToOneAdapter()
    {
        Assert.Equal($"wlan delete profile name=\"{Ssid}\" interface=\"WLAN 2\"",
                     WlanProfileCommands.DeleteProfileArgs(Ssid, "WLAN 2"));
    }

    [Fact]
    public void ShowProfilesArgs_WithoutAdapter_ListsEverything()
    {
        Assert.Equal("wlan show profiles", WlanProfileCommands.ShowProfilesArgs());
        Assert.Equal("wlan show profiles interface=\"WLAN 3\"", WlanProfileCommands.ShowProfilesArgs("WLAN 3"));
    }

    [Fact]
    public void LooksLikeFailure_RecognizesBothLanguagesButIsOnlyAHint()
    {
        Assert.True(WlanProfileCommands.LooksLikeFailure("Das Profil ist ungültig."));
        Assert.True(WlanProfileCommands.LooksLikeFailure("The profile is invalid."));
        Assert.True(WlanProfileCommands.LooksLikeFailure("Zugriff verweigert."));
        Assert.False(WlanProfileCommands.LooksLikeFailure("Der Vorgang wurde erfolgreich abgeschlossen."));
        Assert.False(WlanProfileCommands.LooksLikeFailure(null));
    }

    // ---------------------------------------------------------------------------------------------
    // The sequence
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public async Task Run_BindsTheProfileToTheChosenAdapterAndCleansTheOthers()
    {
        var netsh = new FakeNetsh("WLAN 2", "WLAN 3");
        netsh.Give("WLAN 2", Ssid);          // a profile left over from an earlier pairing
        netsh.Give("WLAN 2", "RTBNETAX");

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, new[] { "WLAN 2" }), netsh.Run);

        Assert.True(report.Ok);
        Assert.True(report.Bound);

        // The outcome, measured on the simulated Windows: on the camera adapter, off the other one.
        Assert.Contains(Ssid, netsh.ProfilesOf("WLAN 3"));
        Assert.DoesNotContain(Ssid, netsh.ProfilesOf("WLAN 2"));
        Assert.Contains("RTBNETAX", netsh.ProfilesOf("WLAN 2"));   // the internet profile is untouched

        // ... and in the report, including the reason the removal happened.
        Assert.Contains(report.Steps, s => s.Kind == WlanSetupStepKind.OtherAdapter
                                        && s.Outcome == WlanSetupOutcome.Ok);
        Assert.Contains(report.Steps, s => s.Kind == WlanSetupStepKind.Import
                                        && s.Outcome == WlanSetupOutcome.Ok);
        Assert.Equal(2, report.Steps.Count(s => s.Kind == WlanSetupStepKind.Verify
                                             && s.Outcome == WlanSetupOutcome.Ok));
    }

    [Fact]
    public async Task Run_SingleAdapter_DoesNotPretendToHaveCleanedSomething()
    {
        var netsh = new FakeNetsh("WLAN 3");

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, Array.Empty<string>()), netsh.Run);

        Assert.True(report.Ok);
        var step = Assert.Single(report.Steps, s => s.Kind == WlanSetupStepKind.OtherAdapter);
        Assert.Equal(WlanSetupOutcome.Skipped, step.Outcome);
        Assert.DoesNotContain(netsh.Commands, c => c.Contains("delete profile"));
    }

    [Fact]
    public async Task Run_ProfileNotListedAfterImport_ReportsFailureInsteadOfSuccess()
    {
        // netsh answers "request completed" and the profile is not there. The verification step is
        // the only thing that can tell the difference, so it must decide the result.
        var netsh = new FakeNetsh("WLAN 3") { IgnoreImports = true };

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, Array.Empty<string>()), netsh.Run);

        Assert.False(report.Ok);
        Assert.False(report.Bound);
        var verify = Assert.Single(report.Steps, s => s.Kind == WlanSetupStepKind.Verify);
        Assert.Equal(WlanSetupOutcome.Failed, verify.Outcome);
    }

    [Fact]
    public async Task Run_ProfileStillOnAnotherAdapter_IsAFailure()
    {
        // The removal fails (no rights, driver refuses) - then the internet adapter still holds a
        // profile for the camera AP and can auto-join it. That is not a warning, it is the thing
        // this setup exists to prevent.
        var netsh = new FakeNetsh("WLAN 2", "WLAN 3") { IgnoreDeletes = true };
        netsh.Give("WLAN 2", Ssid);

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, new[] { "WLAN 2" }), netsh.Run);

        Assert.False(report.Ok);
        Assert.False(report.Bound);
        Assert.Contains(Ssid, netsh.ProfilesOf("WLAN 2"));
        Assert.Contains(report.Steps, s => s.Kind == WlanSetupStepKind.Verify
                                        && s.Outcome == WlanSetupOutcome.Failed);
    }

    [Fact]
    public async Task Run_ExistingProfile_IsKeptUnlessReplacingWasAskedFor()
    {
        var netsh = new FakeNetsh("WLAN 3");
        netsh.Give("WLAN 3", Ssid);

        var kept = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, Array.Empty<string>()), netsh.Run);

        Assert.True(kept.Ok);
        Assert.DoesNotContain(netsh.Commands, c => c.Contains("delete profile"));
        Assert.DoesNotContain(netsh.Commands, c => c.Contains("add profile"));

        var replaced = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, "a-new-password", Array.Empty<string>(),
                                 ReplaceExisting: true), netsh.Run);

        Assert.True(replaced.Ok);
        Assert.Contains(netsh.Commands, c => c.Contains("delete profile"));
        Assert.Contains(netsh.Commands, c => c.Contains("add profile"));
        Assert.Contains(netsh.LastImportedKeyMaterial, k => k == "a-new-password");
    }

    [Fact]
    public async Task Run_BadCredentials_StopsBeforeTouchingTheAdapters()
    {
        var netsh = new FakeNetsh("WLAN 2", "WLAN 3");

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, "short", new[] { "WLAN 2" }), netsh.Run);

        Assert.False(report.Ok);
        Assert.Equal(WlanSetupStepKind.Preflight, Assert.Single(report.Steps).Kind);
        Assert.Empty(netsh.Commands);
    }

    [Fact]
    public async Task Run_WithoutAnAdapter_SaysSoInsteadOfGuessingOne()
    {
        var netsh = new FakeNetsh("WLAN 3");

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("  ", Ssid, Passphrase, Array.Empty<string>()), netsh.Run);

        Assert.False(report.Ok);
        Assert.Empty(netsh.Commands);
    }

    [Fact]
    public async Task Run_LeavesNoProfileFileBehind()
    {
        // The XML holds the camera password in clear - Windows wants it that way for a generated
        // profile - so the file handed to netsh must be gone once the import returned.
        var netsh = new FakeNetsh("WLAN 3");

        await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, Array.Empty<string>()), netsh.Run);

        string path = Assert.Single(netsh.ProfileFilePaths);
        Assert.False(File.Exists(path), $"{path} was left behind");
    }

    [Fact]
    public async Task Run_NetshThrows_IsReportedAsAFailedStepNotAnException()
    {
        var netsh = new FakeNetsh("WLAN 3") { ThrowOnImport = true };

        var report = await WlanAdapterSetup.RunAsync(
            new WlanSetupRequest("WLAN 3", Ssid, Passphrase, Array.Empty<string>()), netsh.Run);

        Assert.False(report.Ok);
        Assert.Contains(report.Steps, s => s.Kind == WlanSetupStepKind.Import
                                        && s.Outcome == WlanSetupOutcome.Failed && s.Detail is not null);
    }

    [Fact]
    public void ListsProfile_ReadsBothLanguages()
    {
        Assert.True(WlanAdapterSetup.ListsProfile(
            "Profile auf Schnittstelle WLAN 3:\n\nBenutzerprofile\n---\n    Profil für alle Benutzer : " + Ssid,
            Ssid));
        Assert.True(WlanAdapterSetup.ListsProfile(
            "Profiles on interface Wi-Fi:\n\nUser profiles\n---\n    All User Profile : " + Ssid.ToLowerInvariant(),
            Ssid));
        Assert.False(WlanAdapterSetup.ListsProfile("Benutzerprofile\n---\n    Profil für alle Benutzer : RTBNETAX", Ssid));
        Assert.False(WlanAdapterSetup.ListsProfile(null, Ssid));
    }

    // ---------------------------------------------------------------------------------------------
    // Which adapters must not keep the profile
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public void OtherAdapterNames_KeepsEveryOtherWirelessAdapter()
    {
        var tplink = Adapter("tplink-guid", "WLAN 3", wireless: true);
        var others = WlanAdapterSetup.OtherAdapterNames(
            new[]
            {
                Adapter("intel-guid", "WLAN 2", wireless: true),
                tplink,
                Adapter("realtek-guid", "WLAN 4", wireless: true),
                Adapter("eth-guid", "Ethernet", wireless: false),
            },
            tplink);

        // Ethernet faellt raus: ein LAN-Adapter kann kein WLAN-Profil tragen, und ein netsh-Aufruf
        // darauf liefert eine Fehlermeldung, die nach einem echten Problem aussieht.
        Assert.Equal(new[] { "WLAN 2", "WLAN 4" }, others);
    }

    [Fact]
    public void OtherAdapterNames_MatchesTheChosenAdapterByGuidNotByName()
    {
        // Zwei baugleiche USB-Karten: nach dem Umstecken kann die gewaehlte Karte den Namen der
        // anderen tragen. Wer nach Namen ausschliesst, raeumt dann die falsche Karte auf — die
        // Klammern und die Schreibweise duerfen dabei keine Rolle spielen.
        const string tplink = "e076d542-1111-2222-3333-444455556666";
        var others = WlanAdapterSetup.OtherAdapterNames(
            new[]
            {
                // In der Liste mit Klammern und gross geschrieben, die Wahl kommt ohne Klammern an -
                // beide Schreibweisen muessen dieselbe Karte treffen.
                Adapter("{" + tplink.ToUpperInvariant() + "}", "WLAN 4", wireless: true),
                Adapter("aa11bb22-3333-4444-5555-666677778888", "WLAN 3", wireless: true),
            },
            Adapter(tplink, "WLAN 4", wireless: true));

        Assert.Equal(new[] { "WLAN 3" }, others);
    }

    [Fact]
    public void OtherAdapterNames_WithoutAChoiceReturnsEveryWirelessAdapter()
    {
        var list = new[]
        {
            Adapter("a", "WLAN 2", wireless: true),
            Adapter("b", "WLAN 3", wireless: true),
            Adapter("c", "Ethernet", wireless: false),
        };

        Assert.Equal(2, WlanAdapterSetup.OtherAdapterNames(list, null).Count);
        Assert.Equal(2, WlanAdapterSetup.OtherAdapterNames(list, Adapter("", "  ", wireless: true)).Count);
        Assert.Empty(WlanAdapterSetup.OtherAdapterNames(null, Adapter("a", "WLAN 2", wireless: true)));
    }

    [Fact]
    public void OtherAdapterNames_LeavesOutTheWifiDirectVirtualAdapter()
    {
        // Der Virtualadapter von Windows kann kein WLAN-Profil tragen: er darf nicht in der
        // Aufraeumliste stehen, sonst laeuft ein netsh-Aufruf darauf ins Leere.
        var chosen = Adapter("tplink-guid", "WLAN 3", wireless: true);
        var others = WlanAdapterSetup.OtherAdapterNames(
            new[]
            {
                Adapter("intel-guid", "WLAN 2", wireless: true),
                chosen,
                Adapter("wfd-guid", "LAN-Verbindung* 4", wireless: true, isVirtual: true),
            },
            chosen);

        Assert.Equal(new[] { "WLAN 2" }, others);
    }

    private static NetworkAdapterInfo Adapter(string id, string name, bool wireless, bool isVirtual = false) =>
        new(id, name, name + " Testadapter",
            wireless ? NetworkInterfaceType.Wireless80211 : NetworkInterfaceType.Ethernet,
            OperationalStatus.Up, wireless, true, 42, isVirtual);

    // ---------------------------------------------------------------------------------------------
    // A netsh that keeps state, so the sequence can be followed
    // ---------------------------------------------------------------------------------------------

    private sealed class FakeNetsh
    {
        private readonly Dictionary<string, List<string>> _profiles = new(StringComparer.OrdinalIgnoreCase);

        public FakeNetsh(params string[] adapters)
        {
            foreach (string a in adapters) _profiles[a] = new List<string>();
        }

        /// <summary>Every command line the setup ran, in order.</summary>
        public List<string> Commands { get; } = new();

        /// <summary>The XML files the setup handed to netsh (they must not survive the run).</summary>
        public List<string> ProfileFilePaths { get; } = new();

        /// <summary>Key material found in the imported profile files - the password actually written.</summary>
        public List<string> LastImportedKeyMaterial { get; } = new();

        /// <summary>Simulate netsh accepting an import but not saving anything.</summary>
        public bool IgnoreImports { get; init; }

        /// <summary>Simulate a delete that does not take effect.</summary>
        public bool IgnoreDeletes { get; init; }

        public bool ThrowOnImport { get; init; }

        public void Give(string adapter, string profile) => _profiles[adapter].Add(profile);

        public IReadOnlyList<string> ProfilesOf(string adapter) =>
            _profiles.TryGetValue(adapter, out var list) ? list : Array.Empty<string>();

        public Task<string> Run(string arguments, CancellationToken token)
        {
            Commands.Add(arguments);

            if (arguments.StartsWith("wlan show profiles", StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(Render(InterfaceOf(arguments)));

            if (arguments.StartsWith("wlan delete profile", StringComparison.OrdinalIgnoreCase))
            {
                string name = Value(arguments, "name=");
                string adapter = Value(arguments, "interface=");
                if (!IgnoreDeletes && _profiles.TryGetValue(adapter, out var list)) list.RemoveAll(n => n == name);
                return Task.FromResult("Der Vorgang wurde erfolgreich abgeschlossen.\r\n");
            }

            if (arguments.StartsWith("wlan add profile", StringComparison.OrdinalIgnoreCase))
            {
                if (ThrowOnImport) throw new InvalidOperationException("netsh not found");
                string path = Value(arguments, "filename=");
                string adapter = Value(arguments, "interface=");
                ProfileFilePaths.Add(path);
                string xml = File.ReadAllText(path);                       // proves the file was written
                string name = Between(xml, "<name>", "</name>");
                LastImportedKeyMaterial.Add(Between(xml, "<keyMaterial>", "</keyMaterial>"));
                if (!IgnoreImports && _profiles.TryGetValue(adapter, out var list) && !list.Contains(name))
                    list.Add(name);
                return Task.FromResult("Der Vorgang wurde erfolgreich abgeschlossen.\r\n");
            }

            return Task.FromResult(string.Empty);
        }

        private string Render(string? adapter)
        {
            if (adapter is null)
            {
                return string.Join("\n", _profiles.Select(kv => RenderInterface(kv.Key)));
            }
            return RenderInterface(adapter);
        }

        private string RenderInterface(string adapter)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append($"Profile auf Schnittstelle {adapter}:\n\n");
            sb.Append("Benutzerprofile\n---------------\n");
            foreach (string p in ProfilesOf(adapter)) sb.Append($"    Profil für alle Benutzer : {p}\n");
            return sb.ToString();
        }

        private static string? InterfaceOf(string arguments)
        {
            string v = Value(arguments, "interface=");
            return string.IsNullOrEmpty(v) ? null : v;
        }

        private static string Value(string arguments, string key)
        {
            int at = arguments.IndexOf(key, StringComparison.OrdinalIgnoreCase);
            if (at < 0) return string.Empty;
            at += key.Length;
            if (at < arguments.Length && arguments[at] == '"')
            {
                int end = arguments.IndexOf('"', at + 1);
                return end < 0 ? arguments[(at + 1)..] : arguments[(at + 1)..end];
            }
            int space = arguments.IndexOf(' ', at);
            return space < 0 ? arguments[at..] : arguments[at..space];
        }

        private static string Between(string text, string open, string close)
        {
            int a = text.IndexOf(open, StringComparison.Ordinal);
            if (a < 0) return string.Empty;
            a += open.Length;
            int b = text.IndexOf(close, a, StringComparison.Ordinal);
            return b < 0 ? text[a..] : text[a..b];
        }
    }
}
