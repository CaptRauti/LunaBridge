using LunaBridge.Core.Ipc;
using LunaBridge.Core.Link;
using LunaBridge.Core.Protocol;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Die Bildkomposition (cmd 244 <c>SET_PRESET_COMPOSITION</c>, cmd 245 <c>GET_PRESET_COMPOSITION</c>,
/// notification 8318). Der Fallstrick am Geraet:
/// <list type="number">
/// <item>Die <b>Antwort</b> auf <c>244</c> ist nur ein <c>code=200</c>: sie traegt <b>kein</b> Rechteck.
/// Der Nachweis, dass die Stelle angekommen ist, ist die Meldung der Kamera (<c>8318</c>) - und genau
/// sie muss der Aufrufer abwarten. Ohne Nachweis meldete der Dienst &bdquo;nicht angekommen&ldquo;, und
/// der Regler in der Oberflaeche setzte die Stelle alle 250 ms erneut (jedes Neusetzen ist fuer die
/// Kamera der Anfang einer neuen Regelung - das Bild ruckelte).</item>
/// <item><c>GET_PRESET_COMPOSITION</c> (cmd 245) gehoert nicht in den Setzweg: es ist der Befehl, mit
/// dem die App beim Oeffnen ihres Framing-Rasters den <b>aktuellen</b> Punkt anzeigt. Gebraucht wird
/// er nicht, und nach einem <c>244</c> hat der Dienst danach eine andere Stelle gemeldet als die
/// gesetzte. Deshalb darf nach <c>244</c> nie ein <c>245</c> folgen.</item>
/// <item>Die Groesse im Befehl ist der <b>Marker der App</b> (<c>0.0591 x 0.1051</c>), nicht die
/// Personengroesse: mit <c>w=0.2 h=0.63</c> am Geraet gemessen <b>bewegte die Kamera sich ueberhaupt
/// nicht</b>, mit der Markergroesse richtete sie sofort neu aus. Die Geometrie samt Herkunft steht in
/// <see cref="LunaBridge.Core.Protocol.TrackingComposition"/>.</item>
/// </list>
/// Der Mock <see cref="MockCameraServer"/> bildet beide Eigenheiten nach (Quittung ohne Rechteck,
/// <c>245</c> wuerde die Stelle zurueckwerfen), damit ein Rueckgriff auf ein zurueckgemeldetes
/// Rechteck hier auffaellt statt erst am Geraet. Faellt einer dieser Tests, ist der Fehler im Code -
/// nicht im Test.
/// </remarks>
public class CompositionTests
{
    /// <summary>Verbindet einen <see cref="CameraLink"/> mit einem laufenden Mock, wie die Zoom-Tests.</summary>
    private static async Task<CameraLink> ConnectAsync(MockCameraServer server, CancellationToken ct)
    {
        var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1", Port = server.Port });
        _ = link.RunAsync(ct);
        for (int i = 0; i < 200 && !link.IsConnected; i++) await Task.Delay(25, ct);
        Assert.True(link.IsConnected, "der Link kam nicht an den Mock");
        return link;
    }

    /// <summary>
    /// <c>244</c> mit der App-Geometrie: die Kamera quittiert mit <c>code=200</c> <b>ohne</b>
    /// Rechteck. Der Aufruf gilt damit als abgeschickt und gibt das gesetzte Rechteck zurueck - vorher
    /// kam hier <c>null</c> zurueck, und die Oberflaeche setzte die Stelle im Takt der Schleife erneut.
    /// </summary>
    [Fact]
    public async Task ACommandWithoutARectangleInTheReplyCountsAsSent()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1));
        _ = server.RunAsync(cts.Token);
        await using var link = await ConnectAsync(server, cts.Token);

        var rect = await link.SetCompositionAsync(0.267, 0.224, 0.0591, 0.1051);

        Assert.NotNull(rect);
        Assert.Equal(0.267, rect!.X, 3);
        Assert.Equal(1, server.CompositionSets);
    }

    /// <summary>
    /// Und der Beweis, dass das Ruecklesen draussen ist: <c>245</c> wird nach einem <c>244</c>
    /// <b>nicht</b> geschickt. Ein einziges <c>245</c> wuerde die Stelle wieder auf die Mitte werfen.
    /// </summary>
    [Fact]
    public async Task SettingTheCompositionDoesNotReadItBackWith245()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1));
        _ = server.RunAsync(cts.Token);
        await using var link = await ConnectAsync(server, cts.Token);

        await link.SetCompositionAsync(0.267, 0.224, 0.0591, 0.1051);

        Assert.Equal(0, server.CountOf(LunaTracking.GetPresetComposition));
        Assert.Equal(0.267f, server.CompositionNow().X, 3); // steht noch links, nichts hat sie zurueckgeholt
    }

    /// <summary>
    /// Und die Gegenprobe am Dienst-Rand: die Anfrage traegt den <b>Zielpunkt</b>, auf die Leitung geht
    /// das Marker-Rechteck um diesen Punkt. Genau hier lag die Stelle sonst um einen halben Marker
    /// daneben (x 0.03, y 0.05).
    /// </summary>
    [Fact]
    public async Task TheServicePutsTheMarkerAroundTheRequestedPoint()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1));
        _ = server.RunAsync(cts.Token);
        await using var link = await ConnectAsync(server, cts.Token);

        var handler = new LunaBridge.Core.Ipc.LunaControlHandler(link, () => new LunaStatus(
            Connected: link.IsConnected, Width: 0, Height: 0, Fps: 0, Frames: 0,
            PendingReplies: link.PendingReplies, Angle: null));

        var response = await handler.HandleAsync(new LunaBridge.Core.Ipc.LunaRequest(
            LunaBridge.Core.Ipc.LunaControlCommands.SetComposition, X: 0.267, Y: 0.447));

        Assert.True(response.Ok, response.Detail);
        var (x, y, w, h) = server.CompositionNow();
        Assert.Equal(0.267 - TrackingComposition.MarkerWidth / 2, x, 3);
        Assert.Equal(0.447 - TrackingComposition.MarkerHeight / 2, y, 3);
        Assert.Equal(TrackingComposition.MarkerWidth, w, 3);
        Assert.Equal(TrackingComposition.MarkerHeight, h, 3);
    }

    /// <summary>
    /// Ohne Angabe von <c>w</c>/<c>h</c> nimmt der Dienst den Marker der App - die Personengroesse
    /// waere der Fehler, der am Geraet nichts bewegt.
    /// </summary>
    [Fact]
    public async Task WithoutWidthAndHeightTheServiceUsesTheAppsMarker()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1));
        _ = server.RunAsync(cts.Token);
        await using var link = await ConnectAsync(server, cts.Token);

        var handler = new LunaBridge.Core.Ipc.LunaControlHandler(link, () => new LunaStatus(
            Connected: link.IsConnected, Width: 0, Height: 0, Fps: 0, Frames: 0,
            PendingReplies: link.PendingReplies, Angle: null));

        await handler.HandleAsync(new LunaBridge.Core.Ipc.LunaRequest(
            LunaBridge.Core.Ipc.LunaControlCommands.SetComposition, X: 0.470, Y: 0.447));

        var (_, _, w, h) = server.CompositionNow();
        Assert.Equal(0.0591, w, 3);
        Assert.Equal(0.1051, h, 3);
    }

    /// <summary>
    /// Quittiert die Kamera <b>nicht</b>, gilt der Befehl als nicht abgeschickt: lieber <c>null</c> als
    /// eine Behauptung, die der Aufrufer dann fuer den Zustand der Kamera haelt.
    /// </summary>
    [Fact]
    public async Task WithoutAnAcknowledgmentTheSetIsNotCountedAsSent()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1))
        {
            AcknowledgeCompositionSet = false,
        };
        _ = server.RunAsync(cts.Token);
        await using var link = await ConnectAsync(server, cts.Token);

        var rect = await link.SetCompositionAsync(0.267, 0.224, 0.0591, 0.1051,
                                                  TimeSpan.FromMilliseconds(700));

        Assert.Null(rect);
        Assert.Equal(1, server.CompositionSets); // angekommen ist der Befehl trotzdem - nur nicht quittiert
    }
}
