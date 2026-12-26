using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Link;
using LunaBridge.Core.Diagnostics;

namespace LunaBridge.Core.Tests;

public class SessionRecoveryTests
{
    [Fact]
    public void SlateHasNeutralChromaAndStopsAtFirstLiveFrame()
    {
        var slate = new OutageSlate(1280, 720, 100);
        Assert.False(slate.Due(3099));
        Assert.True(slate.Due(3100));
        Assert.True(slate.Due(8000));
        slate.Live(8001);
        Assert.False(slate.Due(8002));
        Assert.Equal(1280 * 720 * 3 / 2, slate.Frame.Length);
        Assert.NotEqual(slate.Frame[0], slate.Frame[360 * 1280 + 640]);
        Assert.True(slate.Frame.AsSpan(1280 * 720).IndexOfAnyExcept((byte)128) < 0);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ReconnectOnlyRunsNewHandshake(bool rebuild)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        var ct = stop.Token;
        await using var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1", Port = ((IPEndPoint)listener.LocalEndpoint).Port,
            ReconnectDelay = TimeSpan.FromMilliseconds(50), KeepAliveInterval = TimeSpan.Zero,
            StartSequence = new ushort[] { 1 }
        });
        int starts = 0;
        link.Log += s => { if (s.StartsWith("-> cmd 1 ")) Interlocked.Increment(ref starts); };
        var run = link.RunAsync(ct);
        try
        {
            using var first = await listener.AcceptTcpClientAsync(ct);
            while (!link.IsConnected) await Task.Delay(10, ct);
            if (rebuild) Assert.True(link.RebuildSession("test"));
            else first.Dispose();
            using var next = await listener.AcceptTcpClientAsync(ct);
            Assert.True(await next.GetStream().ReadAsync(new byte[512], ct) > 0);
            await Task.Delay(300, ct);
            Assert.Equal(2, link.SessionNumber);
            Assert.Equal(1, Volatile.Read(ref starts));
            Assert.False(listener.Pending());
            Assert.False(await link.RecoverLiveAsync(1, wake: false));
            Assert.True(await link.RecoverLiveAsync(2, wake: false));
            await link.StopLiveAsync();
            Assert.False(await link.RecoverLiveAsync(2, wake: true));
            Assert.True(link.LiveHeld);
        }
        finally { stop.Cancel(); await run.WaitAsync(TimeSpan.FromSeconds(2)); }
    }
}
