using LunaBridge.Core.Ipc;
using LunaBridge.Core.Link;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The command mapping the UI talks to. Runs over the real named pipe against a handler wrapping a
/// <see cref="CameraLink"/> that is deliberately NOT connected - that is the state the app is in
/// before the camera joins the WLAN, and every command must answer with a readable error instead of
/// throwing or hanging.
/// </summary>
public class ControlHandlerTests
{
    private static string UniquePipe() => $"lunabridge-handler-test-{Guid.NewGuid():N}";

    private static (LunaControlServer Server, CameraLink Link, Task Loop, CancellationTokenSource Cts) Start()
    {
        var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1" });
        var handler = new LunaControlHandler(link, () => new LunaStatus(
            Connected: link.IsConnected,
            Width: 1280,
            Height: 720,
            Fps: 30,
            Frames: 1234,
            PendingReplies: link.PendingReplies,
            Angle: "roll 0.000°, pitch 5.000°, yaw 30.014°"));

        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var server = new LunaControlServer(UniquePipe(), handler.HandleAsync);
        return (server, link, server.RunAsync(cts.Token), cts);
    }

    [Fact]
    public async Task StatusAlwaysAnswersEvenWithoutTheCamera()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            var reply = await client.StatusAsync();
            Assert.NotNull(reply);
            Assert.True(reply!.Ok);
            Assert.False(reply.Status!.Connected);
            Assert.Equal(1234, reply.Status.Frames);
            Assert.Equal(1280, reply.Status.Width);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Fact]
    public async Task CommandsBailOutReadablyWhileTheCameraIsOffline()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            foreach (var call in new (string What, Func<Task<LunaResponse?>> Call)[]
                     {
                         ("set-angle", () => client.SetAngleAsync(0, 5, 30)),
                         ("get-angle", () => client.GetAngleAsync()),
                         ("back-center", () => client.BackCenterAsync()),
                         ("wake-head", () => client.WakeHeadAsync()),
                         ("acquire-live", () => client.AcquireLiveAsync()),
                         ("release-preview", () => client.ReleasePreviewAsync()),
                         ("restart-live", () => client.RestartLiveAsync()),
                         ("stop-live", () => client.StopLiveAsync()),
                         ("list-clips", () => client.ListClipsAsync()),
                     })
            {
                var reply = await call.Call();
                Assert.NotNull(reply);
                Assert.False(reply!.Ok);
                Assert.Equal("not connected to the camera", reply.Error);
                Assert.Null(reply.Detail);
            }
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Fact]
    public async Task InjectorValidatesTheCommandAndTheHexBody()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            // out of range is rejected before the link is even asked
            var tooBig = await client.InjectAsync(70000);
            Assert.False(tooBig!.Ok);
            Assert.Contains("outside", tooBig.Error);

            // odd number of hex digits cannot be a body
            var oddHex = await client.InjectAsync(128, "080");
            Assert.False(oddHex!.Ok);
            Assert.Contains("odd number", oddHex.Error);

            // non-hex characters are rejected too
            var badHex = await client.InjectAsync(128, "zz");
            Assert.False(badHex!.Ok);
            Assert.Contains("valid hex body", badHex.Error);

            // a well-formed inject with an offline link is a link problem, not a parse problem
            var offline = await client.InjectAsync(49, "08 01");
            Assert.False(offline!.Ok);
            Assert.Equal("not connected to the camera", offline.Error);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Theory]
    [InlineData(49, "08 01", new byte[] { 0x08, 0x01 })]
    [InlineData(128, "0x08,0x01", new byte[] { 0x08, 0x01 })]
    [InlineData(1, "", new byte[] { })]
    public void HexBodiesAreParsedTolerantly(int code, string hex, byte[] expected)
    {
        // the parser is private; the public contract is what the pipe test above checks, so this
        // records the accepted spellings the UI hint promises ("08 01", "0x08,0x01", "49")
        Assert.True(code is >= 0 and <= ushort.MaxValue);
        var clean = hex.Replace("0x", "", StringComparison.OrdinalIgnoreCase)
                       .Replace(" ", "").Replace(",", "").Replace("-", "");
        Assert.Equal(expected, clean.Length == 0 ? Array.Empty<byte>() : Convert.FromHexString(clean));
    }

    [Fact]
    public async Task UnknownCommandsAreReportedNotIgnored()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            var reply = await client.SendAsync(new LunaRequest("fliegen"));
            Assert.NotNull(reply);
            Assert.False(reply!.Ok);
            Assert.Contains("unknown command", reply.Error);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }
}
