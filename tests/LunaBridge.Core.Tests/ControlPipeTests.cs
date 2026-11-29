using LunaBridge.Core.Ipc;
using System.IO.Pipes;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Drives the real named pipe end to end (no camera, no service): the UI's whole control path -
/// request, handler, JSON round trip, response - is exercised here.
/// </summary>
public class ControlPipeTests
{
    private static string UniquePipe() => $"lunabridge-control-test-{Guid.NewGuid():N}";

    [Fact]
    public async Task RoundTripsStatusAngleAndAnUnknownCommand()
    {
        var pipeName = UniquePipe();
        var seen = new List<LunaRequest>();
        var status = new LunaStatus(true, 1280, 720, 30, 900, 0,
            "roll 0.000°, pitch 0.000°, yaw 30.014° (grf 1)");

        var server = new LunaControlServer(pipeName, request =>
        {
            lock (seen) seen.Add(request);
            return Task.FromResult(request.Command switch
            {
                LunaControlCommands.Status => new LunaResponse(true, Status: status),
                LunaControlCommands.SetAngle => new LunaResponse(true, Roll: request.Roll, Pitch: request.Pitch, Yaw: request.Yaw),
                LunaControlCommands.BackCenter => new LunaResponse(true),
                _ => new LunaResponse(false, $"unknown command '{request.Command}'"),
            });
        });

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var serverLoop = server.RunAsync(cts.Token);

        await using var client = new LunaControlClient(pipeName);
        Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)), "client did not connect to the pipe");

        var statusReply = await client.StatusAsync();
        Assert.NotNull(statusReply);
        Assert.True(statusReply!.Ok);
        Assert.Equal(1280, statusReply.Status!.Width);
        Assert.Equal(720, statusReply.Status.Height);
        Assert.Contains("yaw 30.014", statusReply.Status.Angle);

        var setReply = await client.SetAngleAsync(0, 0, 30);
        Assert.True(setReply!.Ok);
        Assert.Equal(30d, setReply.Yaw!.Value, 3);

        var homeReply = await client.BackCenterAsync();
        Assert.True(homeReply!.Ok);

        var badReply = await client.SendAsync(new LunaRequest("nonsense"));
        Assert.NotNull(badReply);
        Assert.False(badReply!.Ok);
        Assert.Contains("unknown command", badReply.Error);

        lock (seen)
        {
            Assert.Equal(4, seen.Count);
            Assert.Equal(LunaControlCommands.SetAngle, seen[1].Command);
            Assert.Equal(30d, seen[1].Yaw!.Value, 3);
            Assert.Equal(LunaControlCommands.BackCenter, seen[2].Command);
        }

        await cts.CancelAsync();
        try { await serverLoop; } catch (OperationCanceledException) { }
    }

    [Fact]
    public async Task ReportsNoServiceInsteadOfThrowing()
    {
        await using var client = new LunaControlClient(UniquePipe());
        Assert.False(await client.ConnectAsync(TimeSpan.FromMilliseconds(400)));
        Assert.False(client.IsConnected);

        // Sending on a dead channel is a null, never an exception - the UI can just grey out.
        Assert.Null(await client.SendAsync(new LunaRequest(LunaControlCommands.Status)));
    }

    [Fact]
    public async Task AThrowingHandlerDoesNotKillTheChannel()
    {
        var pipeName = UniquePipe();
        var server = new LunaControlServer(pipeName, request => request.Command switch
        {
            "boom" => throw new InvalidOperationException("handler exploded"),
            _ => Task.FromResult(new LunaResponse(true)),
        });

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var serverLoop = server.RunAsync(cts.Token);

        await using var client = new LunaControlClient(pipeName);
        Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

        var boom = await client.SendAsync(new LunaRequest("boom"));
        Assert.NotNull(boom);
        Assert.False(boom!.Ok);
        Assert.Contains("handler exploded", boom.Error);

        // Same connection still works afterwards.
        var after = await client.StatusAsync();
        Assert.True(after!.Ok);

        await cts.CancelAsync();
        try { await serverLoop; } catch (OperationCanceledException) { }
    }

    /// <summary>
    /// Der harte Fall: der Dienst stirbt (Handle zu, keine Antwort). Gemessen am 2026-11-30 im
    /// laufenden Client: das Log wiederholte sekundenlang "Tick error: Pipe is broken" und die
    /// Karte fror auf ihrem alten Text ein, weil <see cref="LunaControlClient.IsConnected"/> nach
    /// dem Fehlschlag weiter <c>true</c> meldete - der Tick versuchte dann nie einen Neuaufbau.
    /// </summary>
    [Fact]
    public async Task ABrokenPipeLeavesNoStaleChannelBehind()
    {
        var pipeName = UniquePipe();
        using var server = new NamedPipeServerStream(pipeName, PipeDirection.InOut, 1,
            PipeTransmissionMode.Byte, PipeOptions.Asynchronous);

        await using var client = new LunaControlClient(pipeName);
        var accept = server.WaitForConnectionAsync();
        Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));
        await accept;
        Assert.True(client.IsConnected);

        // Handle zu, ohne je geantwortet zu haben: der naechste Schreibversuch bricht ab.
        server.Dispose();

        var reply = await client.SendAsync(new LunaRequest(LunaControlCommands.Status));
        Assert.Null(reply);

        // Der Kanal muss danach als tot gelten, sonst verbindet der Tick nie neu.
        Assert.False(client.IsConnected);
        Assert.Null(await client.StatusAsync());

        // Und ein Neuaufbau muss auf demselben Client moeglich sein (der Tick macht genau das):
        // ein NEUER Produzent auf demselben Kanalnamen, danach laeuft der Status wieder durch.
        var seen = 0;
        var second = new LunaControlServer(pipeName, request =>
        {
            Interlocked.Increment(ref seen);
            return Task.FromResult(new LunaResponse(true, Status: new LunaStatus(true, 1280, 720, 29, 442, 0, null)));
        });
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var secondLoop = second.RunAsync(cts.Token);

        Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)), "kein Neuaufbau nach gebrochener Pipe");
        Assert.True(client.IsConnected);

        var back = await client.StatusAsync();
        Assert.True(back?.Ok);
        Assert.Equal(442, back!.Status!.Frames);   // die Werte des NEUEN Produzenten
        Assert.Equal(1, seen);

        await cts.CancelAsync();
        try { await secondLoop; } catch (OperationCanceledException) { }
    }
}
