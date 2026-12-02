using LunaBridge.Core.Link;
using LunaBridge.Core.Protocol;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Das Ruecklesen der Bildseite. Die Kamera uebernimmt Weissabgleich, Messmethode und Schaerfe
/// verzoegert (gemessen 02.12.2026: Weissabgleich auf einen Wert 1,5-3,5 s, Messmethode 0,3-1,5 s,
/// Schaerfe einmal erst nach ueber 20 s). Ein einzelner Blick direkt nach dem SET zeigt deshalb den
/// alten Stand - und die Oberflaeche fiel darauf zurueck ("Werte werden nicht uebernommen", "zurueck
/// auf Auto funktioniert nicht"). Diese Tests halten fest, dass der Dienst wartet, bis der Wert steht.
/// </summary>
/// <remarks>
/// Der Mock stellt die Verzoegerung mit <see cref="MockCameraServer.ImageLateDelay"/> nach: die
/// uebrigen Felder sitzen sofort, die verzoegerten erst danach - wie an der echten Kamera.
/// </remarks>
public class LunaImageSettleTests
{
    private static async Task<(MockCameraServer Server, CameraLink Link, Task ServerRun, Task LinkRun,
        CancellationTokenSource Cts)> StartAsync()
    {
        var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1));
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        var serverRun = server.RunAsync(cts.Token);

        var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1", Port = server.Port });
        var linkRun = link.RunAsync(cts.Token);
        for (int i = 0; i < 200 && !link.IsConnected; i++) await Task.Delay(25, cts.Token);
        Assert.True(link.IsConnected, "der Link kam nicht an den Mock");
        return (server, link, serverRun, linkRun, cts);
    }

    private static async Task StopAsync(MockCameraServer server, CameraLink link, Task serverRun, Task linkRun,
        CancellationTokenSource cts)
    {
        cts.Cancel();
        try { await linkRun; } catch { }
        try { await serverRun; } catch (OperationCanceledException) { }
        await link.DisposeAsync();
        await server.DisposeAsync();
    }

    /// <summary>
    /// Die Antwortform, die der Mock (und die Kamera) auf ein GET schickt, muss genau das ergeben, was
    /// wir hineingelegt haben - sonst prueft der Test unten etwas anderes als die echte Seite.
    /// </summary>
    [Fact]
    public void TheAnswerShapeRoundTripsThroughTheParser()
    {
        var page = new ImageSettings(
            Program: ExposureProgram.IsoPriority, Iso: 800, ShutterSeconds: 0, IsoCeiling: 0, EvTenths: 7,
            Kelvin: 5600, Filter: 15, FilterStrength: 3, ColorMode: 2, Sharpness: 2, AfMode: 1, Metering: 1);

        Assert.True(LunaImageOptions.TryParse(LunaImageOptions.AnswerBody(page), out var back));
        Assert.Equal(page, back);
    }

    /// <summary>
    /// Der gemeldete Fehler: ein Weissabgleich, den die Kamera erst nach 1,2 s uebernimmt. Das
    /// Ruecklesen des SET muss ihn trotzdem liefern - sonst faellt die Oberflaeche auf Auto zurueck.
    /// </summary>
    [Fact]
    public async Task TheReadBackWaitsForTheLateWhiteBalance()
    {
        var (server, link, serverRun, linkRun, cts) = await StartAsync();
        try
        {
            server.ImageLateDelay = TimeSpan.FromMilliseconds(1200);

            // Vorher steht Auto - das ist der Stand, den ein zu frueher Blick zurueckgibt.
            Assert.Equal(0, server.Image.Kelvin);

            Assert.True(await link.SetImageSettingsAsync(new ImageSettings(Kelvin: 4000)));

            Assert.Equal(4000, server.Image.Kelvin);
            Assert.Equal(4000, link.LastImageSettings?.Kelvin);
        }
        finally { await StopAsync(server, link, serverRun, linkRun, cts); }
    }

    /// <summary>
    /// Gegenprobe: derselbe Ablauf ohne Ruecklesen (so wie beim Reglerziehen) - da ist der erste Blick
    /// noch der alte Stand. Das ist genau die Falle, die die Warteschleife schliesst.
    /// </summary>
    [Fact]
    public async Task ASingleLookRightAfterTheSetStillShowsTheOldPage()
    {
        var (server, link, serverRun, linkRun, cts) = await StartAsync();
        try
        {
            server.ImageLateDelay = TimeSpan.FromMilliseconds(1500);

            Assert.True(await link.SetImageSettingsAsync(new ImageSettings(Kelvin: 4000), readBack: false));

            var immediate = await link.GetImageSettingsAsync();
            Assert.Equal(0, immediate?.Kelvin);            // der alte Stand, wie vorher in der Oberflaeche

            await Task.Delay(2000, cts.Token);
            Assert.Equal(4000, server.Image.Kelvin);        // angekommen ist er trotzdem
        }
        finally { await StopAsync(server, link, serverRun, linkRun, cts); }
    }

    /// <summary>
    /// Ein Wert, den die Kamera nicht uebernimmt, darf das Ruecklesen nicht in die Warteschleife
    /// zwingen: nach dem Deckel kommt der Stand, der wirklich in der Kamera steht.
    /// </summary>
    [Fact]
    public async Task AValueTheCameraKeepsIsReportedAfterTheCap()
    {
        var (server, link, serverRun, linkRun, cts) = await StartAsync();
        try
        {
            // Der Mock laesst den Weissabgleich stehen (Verzoegerung groesser als der Deckel des Dienstes).
            server.ImageLateDelay = TimeSpan.FromMinutes(5);

            var started = DateTime.UtcNow;
            Assert.True(await link.SetImageSettingsAsync(new ImageSettings(Kelvin: 4000)));
            var took = DateTime.UtcNow - started;

            Assert.True(took < TimeSpan.FromSeconds(20), $"das Ruecklesen brauchte {took.TotalSeconds:0.#}s");
            Assert.Equal(0, link.LastImageSettings?.Kelvin);   // was die Kamera wirklich meldet
        }
        finally { await StopAsync(server, link, serverRun, linkRun, cts); }
    }
}
