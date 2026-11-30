using LunaBridge.Core.Networking;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Die WLAN-Wiederholung im Betrieb und ihre Protokollzeilen.
///
/// Warum das getestet wird: die Zeilen stehen in der Bedienungsanleitung, und die Schleife darf
/// weder netsh hämmern noch das Log fluten. Beides ist hier ohne Kamera und ohne WLAN pruefbar,
/// weil die Schleife nur Delegate kennt.
/// </summary>
public class WlanAutoRetryTests
{
    private static WlanConnector.WlanConnectResult Result(
        WlanConnector.WlanConnectReason reason,
        string? ssid = "Luna Ultra 123456.OSC",
        string? adapter = "WLAN 4",
        string? profile = "Luna Ultra 123456.OSC",
        string? detail = "keine",
        double seconds = 20)
        => new(reason, adapter, ssid, profile, TimeSpan.FromSeconds(seconds), detail);

    // -----------------------------------------------------------------------------------------
    // Die Zeilen (sie werden in der Anleitung zitiert)
    // -----------------------------------------------------------------------------------------

    [Fact]
    public void Describe_Connected_NenntSsidAdapterDauerUndProfil()
    {
        var text = WlanConnectMessages.Describe(
            Result(WlanConnector.WlanConnectReason.Connected, seconds: 0.8));

        Assert.Contains("Luna Ultra 123456.OSC", text);
        Assert.Contains("WLAN 4", text);
        Assert.Contains("0.8 s", text);
        Assert.Contains("Profil 'Luna Ultra 123456.OSC'", text);
        Assert.DoesNotContain("WARNUNG", text);
    }

    [Fact]
    public void Describe_NoProfile_TraegtWarnungUndHinweisUndGespeicherteProfile()
    {
        var text = WlanConnectMessages.Describe(
            Result(WlanConnector.WlanConnectReason.NoProfile, detail: "Heimnetz, Luna.OSC"));

        Assert.StartsWith("WARNUNG: kein gespeichertes Windows-Profil", text);
        Assert.Contains("Gespeichert sind: Heimnetz, Luna.OSC", text);
        Assert.Contains(WlanConnectMessages.Hint, text);
    }

    [Fact]
    public void Shorten_WiederholtDenHinweisNicht()
    {
        var r = Result(WlanConnector.WlanConnectReason.NoProfile);
        var short_ = WlanConnectMessages.Shorten(r);

        Assert.DoesNotContain("Hinweis:", short_);
        Assert.DoesNotContain("WARNUNG", short_);
        Assert.DoesNotContain("\n", short_);
        Assert.Contains("Luna Ultra 123456.OSC", short_);
        Assert.True(short_.Length < WlanConnectMessages.Describe(r).Length);
    }

    [Fact]
    public void From_Connected_IstOkUndOhneKurzfassung()
    {
        var outcome = WlanJoinOutcome.From(Result(WlanConnector.WlanConnectReason.Connected));

        Assert.True(outcome.Ok);
        Assert.NotEmpty(outcome.Full);
        Assert.Empty(outcome.Short);
    }

    // -----------------------------------------------------------------------------------------
    // Die Schleife
    // -----------------------------------------------------------------------------------------

    /// <summary>Absichtlich kurzes Intervall statt 60 s - geprueft wird das Verhalten, nicht die Uhr.</summary>
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(15);

    [Fact]
    public async Task RunAsync_VersuchtEsImmerWieder_SolangeDerKanalSteht()
    {
        var interval = Tick;
        var attempts = 0;
        var logged = new List<(int Attempt, string Short)>();
        using var cts = new CancellationTokenSource();

        var run = WlanAutoRetry.RunAsync(
            interval,
            _ =>
            {
                var n = Interlocked.Increment(ref attempts);
                if (n >= 3) cts.Cancel();   // nach dem dritten Versuch beenden
                return Task.FromResult(WlanJoinOutcome.From(Result(WlanConnector.WlanConnectReason.NoProfile)));
            },
            () => false,
            (n, o) => logged.Add((n, o.Short)),
            cts.Token);

        await run.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(3, attempts);
        Assert.Equal(new[] { 1, 2, 3 }, logged.Select(l => l.Attempt).ToArray());
        Assert.All(logged, l => Assert.Contains("kein gespeichertes Windows-Profil", l.Short));
    }

    [Fact]
    public async Task RunAsync_RuehrtNichtsAn_WennDerKanalSteht()
    {
        var attempts = 0;
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(120));

        await WlanAutoRetry.RunAsync(
            Tick,
            _ => { Interlocked.Increment(ref attempts); return Task.FromResult(WlanJoinOutcome.Done); },
            () => true,
            (_, _) => Assert.Fail("bei stehender Verbindung darf nichts protokolliert werden"),
            cts.Token).WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(0, attempts);
    }

    [Fact]
    public async Task RunAsync_ZaehltNachEinemErfolgWiederBeiEins()
    {
        // Erst zwei Fehlschlaege, dann klappt es, danach faellt es wieder aus: der Fehlversuch nach
        // dem Erfolg muss wieder die volle Zeile (Nummer 1) bekommen, nicht "Wiederholung #3".
        var step = 0;
        var logged = new List<int>();
        using var cts = new CancellationTokenSource();
        var run = WlanAutoRetry.RunAsync(
            Tick,
            _ => Task.FromResult(Interlocked.Increment(ref step) switch
            {
                3 => WlanJoinOutcome.Done,
                _ => WlanJoinOutcome.From(Result(WlanConnector.WlanConnectReason.Timeout)),
            }),
            () => false,
            (n, _) =>
            {
                logged.Add(n);
                if (logged.Count >= 4) cts.Cancel();
            },
            cts.Token);

        await run.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal(new[] { 1, 2, 1 }, logged.Take(3).ToArray());
    }

    [Fact]
    public async Task RunAsync_IstAus_BeiIntervallNull()
    {
        var attempts = 0;

        await WlanAutoRetry.RunAsync(
            TimeSpan.Zero,
            _ => { Interlocked.Increment(ref attempts); return Task.FromResult(WlanJoinOutcome.Done); },
            () => false,
            (_, _) => { },
            CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal(0, attempts);
    }

    [Fact]
    public async Task RunAsync_EndetMitDemAbbruch()
    {
        using var cts = new CancellationTokenSource();
        var run = WlanAutoRetry.RunAsync(
            TimeSpan.FromMilliseconds(200),
            _ => Task.FromResult(WlanJoinOutcome.Done),
            () => false,
            (_, _) => { },
            cts.Token);

        Assert.False(run.IsCompleted);
        cts.Cancel();
        await run.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.True(run.IsCompleted);
    }

    [Fact]
    public async Task RunAsync_MeldetEineAusnahmeAlsFehlversuch_UndLaeuftWeiter()
    {
        var logged = new List<string>();
        using var cts = new CancellationTokenSource();

        var run = WlanAutoRetry.RunAsync(
            Tick,
            _ => throw new InvalidOperationException("netsh weg"),
            () => false,
            (_, o) =>
            {
                logged.Add(o.Short);
                cts.Cancel();       // nach dem ersten gemeldeten Fehlversuch beenden
            },
            cts.Token);

        await run.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal("netsh weg", Assert.Single(logged));
    }

    [Fact]
    public void DefaultInterval_IsSixtySeconds()
        => Assert.Equal(TimeSpan.FromSeconds(60), WlanAutoRetry.DefaultInterval);
}
