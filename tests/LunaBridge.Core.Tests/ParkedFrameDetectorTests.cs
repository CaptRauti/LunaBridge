using LunaBridge.Core.Link;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Video;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

public class ParkedFrameDetectorTests
{
    private const int W = 128, H = 72;

    [Fact]
    public void FlatFramesTriggerOnceThresholdIsReached()
    {
        var d = new ParkedFrameDetector { Threshold = 5 };
        var parked = ParkedFrameDetector.FlatNv12(W, H);

        for (int i = 0; i < 4; i++)
            Assert.False(d.Feed(parked, W, H));

        Assert.True(d.Feed(parked, W, H));      // 5th flat frame -> parked
        Assert.Equal(1, d.TriggerCount);
        Assert.Equal(0, d.FlatRun);             // run resets so the caller can act
        Assert.False(d.Feed(parked, W, H));     // does not re-fire every frame
    }

    [Fact]
    public void TexturedFramesKeepTheRunAtZero()
    {
        var d = new ParkedFrameDetector { Threshold = 5 };
        var busy = new byte[W * H * 3 / 2];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                busy[y * W + x] = (byte)((x * 3 + y * 2) % 200 + 20);   // ramp => wide luma range

        for (int i = 0; i < 50; i++)
            Assert.False(d.Feed(busy, W, H));
        Assert.Equal(0, d.FlatRun);
        Assert.Equal(0, d.TriggerCount);
    }

    [Fact]
    public void OneBusyFrameResetsTheFlatRun()
    {
        var d = new ParkedFrameDetector { Threshold = 3 };
        var parked = ParkedFrameDetector.FlatNv12(W, H);
        var busy = new byte[W * H * 3 / 2];
        for (int i = 0; i < busy.Length; i++) busy[i] = (byte)(i % 255);

        Assert.False(d.Feed(parked, W, H));
        Assert.False(d.Feed(parked, W, H));
        Assert.False(d.Feed(busy, W, H));       // interleaved texture resets
        Assert.Equal(0, d.FlatRun);
        Assert.False(d.Feed(parked, W, H));
        Assert.False(d.Feed(parked, W, H));
        Assert.True(d.Feed(parked, W, H));      // needs the full threshold run again
    }

    [Fact]
    public void DarkButStructuredFrameIsNotParked()
    {
        // Mirrors the real 21:00 capture: dark overall, but a wide luma spread.
        var d = new ParkedFrameDetector { Threshold = 3 };
        var frame = new byte[W * H * 3 / 2];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                frame[y * W + x] = (byte)(45 + (x * 79) / W);

        for (int i = 0; i < 10; i++)
            Assert.False(d.Feed(frame, W, H));
        Assert.Equal(0, d.TriggerCount);
    }

    [Fact]
    public void PureBlackCountsAsParked()
    {
        var d = new ParkedFrameDetector { Threshold = 2 };
        var black = ParkedFrameDetector.FlatNv12(W, H, luma: 0);
        Assert.False(d.Feed(black, W, H));
        Assert.True(d.Feed(black, W, H));
    }

    [Fact]
    public void HonoursAnExplicitStride()
    {
        var d = new ParkedFrameDetector { Threshold = 1 };
        int stride = W + 16;                     // padded rows, image still flat
        var padded = new byte[stride * H * 3 / 2];
        Assert.True(d.Feed(padded, W, H, stride));
    }
}

public class CameraLinkCleanShutdownTests
{
    /// <summary>The mock parses asynchronously, so assertions must wait, not sleep.</summary>
    private static async Task<bool> WaitUntilAsync(Func<bool> cond, int seconds = 10)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(seconds);
        while (DateTime.UtcNow < deadline)
        {
            if (cond()) return true;
            await Task.Delay(50, CancellationToken.None);
        }
        return cond();
    }

    [Fact]
    public async Task DisposingSendsStopLive()
    {
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(4));
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var run = server.RunAsync(cts.Token);

        bool stopped;
        await using (var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1",
            Port = server.Port,
            ConnectTimeout = TimeSpan.FromSeconds(3),
        }))
        {
            var running = link.RunAsync(cts.Token);

            // wait for the handshake to complete (wake gimbal + start live)
            Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.StartLive) >= 1), "handshake should have started live");
            // The gimbal start pose (cmd 226) is not part of the handshake any more: it is only
            // accepted once the live pipeline runs, so CameraLink sends it after notification 8234.
            Assert.True(server.CountOf(LunaCommands.StartLive) >= 1, "handshake should have started live");
            Assert.Equal(0, server.CountOf(LunaCommands.GimbalControl));

            await link.DisposeAsync();           // must leave a clean stop-live behind
            stopped = await WaitUntilAsync(() => server.CountOf(LunaCommands.StopLive) >= 1, 5);

            cts.Cancel();
            try { await running; } catch (OperationCanceledException) { }
        }

        Assert.True(stopped, "clean shutdown must send cmd 2 (stop live)");
        // We do not fold the head on exit - folding is exactly what parks it.
        Assert.False(server.ReceivedGimbalFold, "shutdown must not send 118 {1:1} (that parks the camera)");

        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
    }

    [Fact]
    public async Task RestartLiveSendsWakeThenStartLiveAgain()
    {
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(4));
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var run = server.RunAsync(cts.Token);

        await using var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1",
            Port = server.Port,
            ConnectTimeout = TimeSpan.FromSeconds(3),
        });
        var running = link.RunAsync(cts.Token);

        Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.StartLive) >= 1), "handshake should have started live");
        int homesBefore = server.CountOf(LunaCommands.GimbalControl);

        Assert.True(await link.RestartLiveAsync(TimeSpan.FromSeconds(3)));   // the parked-gimbal recovery path

        Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.GimbalControl) > homesBefore, 5),
            "re-home must re-send the gimbal start pose (cmd 226)");
        Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.StartLive) >= 2, 5),
            "re-wake must start live again");

        cts.Cancel();
        try { await running; } catch (OperationCanceledException) { }
        try { await run; } catch (OperationCanceledException) { }
    }

    [Fact]
    public async Task CmdTwoStillGoesOutWhenTheTokenWasCancelledFirst()
    {
        // Regression for the order that skipped the exit command on hardware: the pump used
        // to close the socket out of its own cancellation path, so DisposeAsync' cmd 2 never
        // left the machine and the camera stayed in its live/standby state.
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(4));
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        using var linkCts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var run = server.RunAsync(cts.Token);

        var logs = new System.Collections.Concurrent.ConcurrentQueue<string>();
        var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1",
            Port = server.Port,
            ConnectTimeout = TimeSpan.FromSeconds(3),
        });
        link.Log += s => logs.Enqueue(s);
        var running = link.RunAsync(linkCts.Token);
        Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.StartLive) >= 1));

        linkCts.Cancel();                                    // shutdown by request, socket must survive
        try { await running; } catch (OperationCanceledException) { }
        await link.DisposeAsync();

        Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.StopLive) >= 1, 5),
            "cmd 2 must still reach the camera after the run token was cancelled"
            + $" | connected={link.IsConnected}"
            + " | logs: " + string.Join(" ;; ", logs));
        Assert.False(server.ReceivedGimbalFold, "exit must not fold the head");

        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
    }

    [Fact]
    public async Task StopLiveOnExitIsSentAtMostOnce()
    {
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(4));
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var run = server.RunAsync(cts.Token);

        await using var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1",
            Port = server.Port,
            ConnectTimeout = TimeSpan.FromSeconds(3),
        });
        var running = link.RunAsync(cts.Token);
        Assert.True(await WaitUntilAsync(() => server.CountOf(LunaCommands.StartLive) >= 1));

        await link.StopLiveOnExitAsync();                    // e.g. Ctrl+C handler
        await link.StopLiveOnExitAsync();
        await link.DisposeAsync();                           // and again on the way out

        await Task.Delay(300, CancellationToken.None);
        Assert.Equal(1, server.CountOf(LunaCommands.StopLive));

        cts.Cancel();
        try { await running; } catch (OperationCanceledException) { }
        try { await run; } catch (OperationCanceledException) { }
    }
}
