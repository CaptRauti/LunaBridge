using LunaBridge.Core.Ipc;
using LunaBridge.Core.Link;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Punkt 6 durchgaengig: Mock-Kamera → <see cref="CameraLink"/> → Steuerrohr → Clip-Browser. Damit
/// ist der ganze Weg geprueft, ohne die echte Kamera anzufassen — wichtig, weil sie nur einen
/// Steuerclient zulaesst und ein zweiter die laufende Live-Sitzung hinauswerfen wuerde.
/// </summary>
public class ClipBrowserTests
{
    private static async Task<(MockCameraServer Camera, CameraLink Link, LunaControlServer Server,
        Task CameraRun, Task LinkRun, CancellationTokenSource Cts)> StartAsync()
    {
        var camera = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(4));
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var cameraRun = camera.RunAsync(cts.Token);

        var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1", Port = camera.Port });
        var linkRun = link.RunAsync(cts.Token);
        for (int i = 0; i < 200 && !link.IsConnected; i++) await Task.Delay(25, cts.Token);
        Assert.True(link.IsConnected, "der Link kam nicht an den Mock");

        var handler = new LunaControlHandler(link, () => new LunaStatus(
            Connected: link.IsConnected, Width: 0, Height: 0, Fps: 0, Frames: 0, PendingReplies: 0, Angle: null));
        var server = new LunaControlServer($"lunabridge-clips-test-{Guid.NewGuid():N}", handler.HandleAsync);
        return (camera, link, server, cameraRun, linkRun, cts);
    }

    private static async Task StopAsync(CameraLink link, Task cameraRun, Task linkRun, CancellationTokenSource cts)
    {
        await cts.CancelAsync();
        try { await linkRun; } catch { /* endet mit dem Abbruch */ }
        try { await cameraRun; } catch (OperationCanceledException) { }
        await link.DisposeAsync();
    }

    [Fact]
    public async Task RecordingsArriveAsOneRowPerClipWithDateAndDuration()
    {
        var (camera, link, server, cameraRun, linkRun, cts) = await StartAsync();
        var loop = server.RunAsync(cts.Token);
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            var reply = await client.ListClipsAsync();

            Assert.NotNull(reply);
            Assert.True(reply!.Ok, reply.Error);
            Assert.Equal(4, reply.ClipTotal);          // die Kamera meldet vier Dateien

            Assert.NotNull(reply.Clips);
            Assert.Equal(2, reply.Clips!.Count);       // ... die zwei Aufnahmen sind
            var newest = reply.Clips[0];
            Assert.Equal("VID_20261204_224452_039.mp4", newest.Name);
            Assert.Equal("/DCIM/Camera01/LRV_20261204_224452_039.lrv", newest.ProxyUri);
            Assert.True(newest.HasProxy);
            Assert.False(newest.CreatedFromName);      // kam ueber cmd 38 von der Kamera
            Assert.Equal(new DateTime(2026, 12, 4, 22, 44, 52), newest.Created!.Value.DateTime);
            Assert.Equal("00:12", LunaBridge.Core.Protocol.LunaClipFiles.FormatDuration(newest.Duration));

            // Der Reader hat beide Karten-Kommandos wirklich gesendet.
            Assert.Equal(1, camera.CountOf(LunaBridge.Core.Protocol.LunaCommands.GetFileList));
            Assert.Equal(1, camera.CountOf(LunaBridge.Core.Protocol.LunaCommands.GetFileInfoList));
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await StopAsync(link, cameraRun, linkRun, cts);
        }
    }

    [Fact]
    public async Task ClipsStillListWithoutTheCameraMetadata()
    {
        // Der gemessene Fall: die echte Kamera beantwortete cmd 13, schwieg aber bei cmd 38.
        var (camera, link, server, cameraRun, linkRun, cts) = await StartAsync();
        camera.AnswerFileInfo = false;
        var loop = server.RunAsync(cts.Token);
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            var reply = await client.ListClipsAsync();

            Assert.True(reply!.Ok, reply.Error);
            Assert.Equal(2, reply.Clips!.Count);
            Assert.All(reply.Clips!, c => Assert.True(c.CreatedFromName));   // Datum aus dem Dateinamen
            Assert.All(reply.Clips!, c => Assert.Equal(0, c.DurationMs));    // Dauer bleibt offen
            Assert.Contains("cmd 38", reply.Detail ?? "");
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await StopAsync(link, cameraRun, linkRun, cts);
        }
    }
}
