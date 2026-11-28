using System.IO.Pipes;
using System.Text.Json;

namespace LunaBridge.Core.Ipc;

/// <summary>
/// Named-pipe client side of the control channel - what the WPF app uses to drive the running service.
/// One request/response per line; a broken pipe is reported as <c>null</c> (and the connection is
/// dropped so the next call reconnects) rather than an exception the UI would have to catch.
/// </summary>
public sealed class LunaControlClient : IAsyncDisposable
{
    private readonly string _pipeName;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private NamedPipeClientStream? _pipe;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    public LunaControlClient(string pipeName = LunaControlCommands.DefaultPipeName) => _pipeName = pipeName;

    public string PipeName => _pipeName;
    public bool IsConnected => _pipe?.IsConnected == true;

    /// <summary>Connect (or reconnect) to the service. False when no service answers within the timeout.</summary>
    public async Task<bool> ConnectAsync(TimeSpan timeout, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            if (IsConnected) return true;
            await DisposeCoreAsync();

            var pipe = new NamedPipeClientStream(".", _pipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
            try
            {
                await pipe.ConnectAsync((int)timeout.TotalMilliseconds, ct);
            }
            catch (Exception ex) when (ex is TimeoutException or IOException or OperationCanceledException)
            {
                pipe.Dispose();
                return false;
            }

            _pipe = pipe;
            _reader = new StreamReader(pipe, LunaControlJson.Utf8, false, 4096, leaveOpen: true);
            _writer = new StreamWriter(pipe, LunaControlJson.Utf8, 4096, leaveOpen: true) { AutoFlush = true };
            return true;
        }
        finally { _gate.Release(); }
    }

    /// <summary>Send one request. Null means the channel is gone - reconnect and retry.</summary>
    /// <remarks>
    /// Die Aufrufe MUESSEN serialisiert werden: der WPF-Client fragt den Status aus einem Timer-Tick ab,
    /// und ein langsamer Dienst laesst den naechsten Tick starten, bevor der erste fertig ist. Zwei
    /// gleichzeitige Zugriffe auf denselben <see cref="StreamReader"/> lassen den Prozess mit
    /// <c>InvalidOperationException: The stream is currently in use by a previous operation on the stream</c>
    /// sterben (gemessen 2026-11-28, GUI zweimal hintereinander abgestuerzt). Daher dieses Gate.
    /// </remarks>
    public async Task<LunaResponse?> SendAsync(LunaRequest request, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            if (_writer is null || _reader is null || !IsConnected) return null;
            try
            {
                await _writer.WriteLineAsync(JsonSerializer.Serialize(request, LunaControlJson.Options).AsMemory(), ct);
                var line = await _reader.ReadLineAsync(ct);
                if (line is null) { await DisposeCoreAsync(); return null; }
                return JsonSerializer.Deserialize<LunaResponse>(line, LunaControlJson.Options);
            }
            catch (Exception ex) when (ex is IOException or OperationCanceledException or InvalidOperationException)
            {
                await DisposeCoreAsync();
                return null;
            }
        }
        finally { _gate.Release(); }
    }

    /// <summary>Convenience wrappers so callers do not spell command names.</summary>
    public Task<LunaResponse?> StatusAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.Status), ct);

    public Task<LunaResponse?> SetAngleAsync(double roll, double pitch, double yaw, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.SetAngle, roll, pitch, yaw), ct);

    public Task<LunaResponse?> GetAngleAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.GetAngle), ct);

    public Task<LunaResponse?> BackCenterAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.BackCenter), ct);

    public Task<LunaResponse?> WakeHeadAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.WakeHead), ct);

    public Task<LunaResponse?> AcquireLiveAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.AcquireLive), ct);

    public Task<LunaResponse?> ReleasePreviewAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.ReleasePreview), ct);

    public Task<LunaResponse?> RestartLiveAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.RestartLive), ct);

    public Task<LunaResponse?> StopLiveAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.StopLive), ct);

    /// <summary>Send one raw command to the camera (hex body, spaces optional) - the injector.</summary>
    public Task<LunaResponse?> InjectAsync(int code, string? hexBody = null, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.Inject, Code: code, Body: hexBody), ct);

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync();
        try { await DisposeCoreAsync(); }
        finally { _gate.Release(); }
    }

    /// <summary>Zerstoert die Verbindung. Nur innerhalb des Gates aufrufen (SendAsync/ConnectAsync).</summary>
    private async ValueTask DisposeCoreAsync()
    {
        _reader?.Dispose();
        _writer?.Dispose();
        if (_pipe is not null) { await _pipe.DisposeAsync(); }
        _reader = null;
        _writer = null;
        _pipe = null;
    }
}
