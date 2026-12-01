using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Link;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Stall escalation of 2026-12-01: the camera can ACK every command on a session whose live pipeline
/// is dead (measured on Luna 2: 41x cmd 1 plus four wake ladders ACKed, 0 video AUs, six minutes), so
/// the watchdog needs a way to force a NEW session - <see cref="CameraLink.RebuildSession"/>.
/// The fake camera below accepts in a loop and never sends a byte, which is exactly that state.
/// </summary>
public class SessionRebuildTests
{
    [Fact]
    public async Task RebuildSessionDropsTheDeadSocketAndComesBackOnAFreshConnection()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var accepted = new List<TcpClient>();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        var acceptLoop = Task.Run(async () =>
        {
            while (!cts.IsCancellationRequested)
            {
                TcpClient client;
                try { client = await listener.AcceptTcpClientAsync(cts.Token); }
                catch { break; }
                lock (accepted) accepted.Add(client);
            }
        });

        await using var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1",
            Port = port,
            StartSequence = Array.Empty<ushort>(),   // the transport is what is under test
            KeepAliveInterval = TimeSpan.Zero,       // keep the fake camera's inbox quiet
            ReconnectDelay = TimeSpan.FromMilliseconds(100),
            ConnectTimeout = TimeSpan.FromSeconds(5),
        });
        var run = link.RunAsync(cts.Token);

        Assert.True(await WaitUntilAsync(() => link.IsConnected, TimeSpan.FromSeconds(5)),
            "the first session must come up");
        Assert.Equal(1, Connections(accepted));

        Assert.True(link.RebuildSession("test"), "a connected link must report the dropped socket");
        Assert.False(link.IsConnected);

        Assert.True(await WaitUntilAsync(() => Connections(accepted) >= 2, TimeSpan.FromSeconds(5)),
            "no second connection - the dead socket was not rebuilt");
        Assert.True(await WaitUntilAsync(() => link.IsConnected, TimeSpan.FromSeconds(5)),
            "the fresh session must report connected again");

        cts.Cancel();
        try { await run; } catch (OperationCanceledException) { }
        try { await acceptLoop; } catch (OperationCanceledException) { }
        lock (accepted) foreach (var client in accepted) client.Dispose();
        listener.Stop();
    }

    [Fact]
    public void RebuildSessionWithoutASessionReportsFalse()
    {
        var link = new CameraLink(new CameraLinkOptions
        {
            Host = "127.0.0.1",
            Port = 1,
            StartSequence = Array.Empty<ushort>(),
        });

        Assert.False(link.RebuildSession("not connected"));
    }

    private static int Connections(List<TcpClient> list)
    {
        lock (list) return list.Count;
    }

    private static async Task<bool> WaitUntilAsync(Func<bool> condition, TimeSpan timeout)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        while (watch.Elapsed < timeout)
        {
            if (condition()) return true;
            await Task.Delay(50);
        }
        return condition();
    }
}
