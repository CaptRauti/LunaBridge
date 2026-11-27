using System.IO.Pipes;
using System.Text.Json;

namespace LunaBridge.Core.Ipc;

/// <summary>
/// Named-pipe server side of the control channel: the service owns the one camera session and answers
/// the UI here. Deliberately a single-instance-at-a-time loop - the desktop app is the only client.
/// </summary>
/// <remarks>
/// The <paramref name="handler"/> is the whole contract: it maps a <see cref="LunaRequest"/> to a
/// <see cref="LunaResponse"/> and is expected not to throw. A throwing handler is turned into
/// <c>Ok = false</c> so a bug in one command cannot kill the channel.
/// </remarks>
public sealed class LunaControlServer
{
    private readonly string _pipeName;
    private readonly Func<LunaRequest, Task<LunaResponse>> _handler;

    public LunaControlServer(string pipeName, Func<LunaRequest, Task<LunaResponse>> handler)
    {
        _pipeName = pipeName;
        _handler = handler;
    }

    public string PipeName => _pipeName;

    /// <summary>Accept and serve clients until <paramref name="ct"/> is cancelled.</summary>
    public async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var pipe = new NamedPipeServerStream(
                _pipeName, PipeDirection.InOut, 4, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
            try
            {
                await pipe.WaitForConnectionAsync(ct);
            }
            catch (OperationCanceledException)
            {
                pipe.Dispose();
                break;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                pipe.Dispose();
                try { await Task.Delay(250, ct); } catch (OperationCanceledException) { break; }
                continue;
            }

            _ = Task.Run(() => ServeAsync(pipe, ct), CancellationToken.None);
        }
    }

    private async Task ServeAsync(NamedPipeServerStream pipe, CancellationToken ct)
    {
        using (pipe)
        using (var reader = new StreamReader(pipe, LunaControlJson.Utf8, false, 4096, leaveOpen: true))
        using (var writer = new StreamWriter(pipe, LunaControlJson.Utf8, 4096, leaveOpen: true) { AutoFlush = true })
        {
            while (pipe.IsConnected && !ct.IsCancellationRequested)
            {
                string? line;
                try { line = await reader.ReadLineAsync(ct); }
                catch (Exception ex) when (ex is IOException or OperationCanceledException) { break; }
                if (line is null) break;
                if (line.Length == 0) continue;

                LunaResponse response;
                try
                {
                    var request = JsonSerializer.Deserialize<LunaRequest>(line, LunaControlJson.Options)
                                  ?? new LunaRequest(string.Empty);
                    response = await _handler(request);
                }
                catch (Exception ex)
                {
                    response = new LunaResponse(false, ex.Message);
                }

                try
                {
                    await writer.WriteLineAsync(
                        JsonSerializer.Serialize(response, LunaControlJson.Options).AsMemory(), ct);
                }
                catch (Exception ex) when (ex is IOException or OperationCanceledException) { break; }
            }
        }
    }

    public static string DefaultPipeName => LunaControlCommands.DefaultPipeName;
}
