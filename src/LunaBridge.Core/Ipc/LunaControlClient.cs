using System.IO.Pipes;
using System.Text.Json;
using LunaBridge.Core.Protocol;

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

    /// <summary>
    /// Die Bildkomposition setzen (<c>cmd 244</c>): die Stelle, an der die Kamera die verfolgte Person
    /// halten soll, als Rechteck auf der Leitung — <paramref name="x"/>/<paramref name="y"/> sind die
    /// linke/obere Kante in <c>0..1</c> (Kamera-Koordinaten), <paramref name="w"/>/<paramref name="h"/>
    /// die Groesse. Die Kamera haelt die Stelle danach mit ihrer eigenen Regelschleife.
    /// </summary>
    public Task<LunaResponse?> SetCompositionAsync(
        double x, double y, double w, double h, bool quiet = false, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.SetComposition, X: x, Y: y, W: w, H: h, Quiet: quiet), ct);

    /// <summary>Die Bildkomposition zuruecklesen (<c>cmd 245</c>).</summary>
    public Task<LunaResponse?> GetCompositionAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.GetComposition), ct);

    /// <summary>
    /// Die Geschwindigkeitsvorgabe der Kamera: <paramref name="upDown"/> = Nickachse, positiv nach oben,
    /// <paramref name="leftRight"/> = Gierachse, positiv nach rechts, beide in <c>-99..99</c>.
    /// Beide Achsen 0 lassen den Stick los, dann steht der Kopf.
    /// </summary>
    /// <remarks>
    /// <paramref name="quiet"/> = true laesst den Dienst den Befehl nicht protokollieren. Fuer die
    /// Pendelfahrt gesetzt: sie schickt 25 Befehle je Sekunde, und ein Protokoll, das man nicht mehr
    /// lesen kann, ist keines. Fehler stehen auch dann im Protokoll.
    /// </remarks>
    public Task<LunaResponse?> SetStickAsync(int upDown, int leftRight, bool quiet = false, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.SetStick, UpDown: upDown, LeftRight: leftRight, Quiet: quiet), ct);

    /// <summary>Set the zoom. <paramref name="live"/> = true skips the service-side read-back while a
    /// slider is being dragged; the release call (live: false) verifies. <paramref name="lens"/> selects
    /// the window the range is checked against ("tele" for the screw-on tele lens, otherwise wide).</summary>
    public Task<LunaResponse?> SetZoomAsync(double zoom, bool live = false, string? lens = null, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.SetZoom, Zoom: zoom, Live: live, Lens: lens), ct);

    public Task<LunaResponse?> BackCenterAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.BackCenter), ct);

    /// <summary>
    /// Send the whole image settings page. <paramref name="live"/> = true skips the service-side
    /// read-back while a control is being dragged; every other call verifies and returns the camera's
    /// own page in <see cref="LunaResponse.Image"/>.
    /// </summary>
    public Task<LunaResponse?> SetImageAsync(ImageSettings image, bool live = false, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.SetImage, Image: image, Live: live), ct);

    /// <summary>Read the image settings page from the camera (cmd 10) - the panel's source of truth.</summary>
    public Task<LunaResponse?> GetImageAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.GetImage), ct);

    public Task<LunaResponse?> WakeHeadAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.WakeHead), ct);

    public Task<LunaResponse?> AcquireLiveAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.AcquireLive), ct);

    public Task<LunaResponse?> ReleasePreviewAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.ReleasePreview), ct);

    public Task<LunaResponse?> RestartLiveAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.RestartLive), ct);

    public Task<LunaResponse?> StopLiveAsync(CancellationToken ct = default) => SendAsync(new LunaRequest(LunaControlCommands.StopLive), ct);

    /// <summary>Send one raw command to the camera (hex body, spaces optional) - the injector.</summary>
    public Task<LunaResponse?> InjectAsync(int code, string? hexBody = null, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.Inject, Code: code, Body: hexBody), ct);

    // ---- recording (cmd 4 / 5 / 15) ----------------------------------------

    /// <summary>
    /// Start a recording on the camera; the live stream keeps running. <paramref name="mode"/> is a
    /// <c>CaptureMode</c> name ("normal", "timeshift", ...), null = normal video. The response's
    /// <see cref="LunaResponse.Capture"/> is the camera's own read-back - check
    /// <c>Capture.Capturing</c>, not <c>Ok</c>.
    /// </summary>
    public Task<LunaResponse?> StartRecordAsync(string? mode = null, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.StartRecord, Mode: mode), ct);

    /// <summary>Stop the recording. On success the response carries the file in
    /// <c>Capture.File</c> and in <see cref="LunaResponse.Detail"/>.</summary>
    public Task<LunaResponse?> StopRecordAsync(string? mode = null, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.StopRecord, Mode: mode), ct);

    /// <summary>Read the capture status back (cmd 15) without changing anything.</summary>
    public Task<LunaResponse?> GetRecordAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.GetRecord), ct);

    // ---- deep tracking (cmd 246 / 231 / 239) -------------------------------

    /// <summary>
    /// Turn the camera's deep tracking on - the counterpart to a single joystick press. The verdict is
    /// <c>Track.Tracking</c> in the response (and the <c>0x85</c> sample counter), not <c>Ok</c>.
    /// </summary>
    public Task<LunaResponse?> StartTrackAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.StartTrack), ct);

    /// <summary>Turn deep tracking off.</summary>
    public Task<LunaResponse?> StopTrackAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.StopTrack), ct);

    /// <summary>Ask the camera for its tracking state (cmd 239).</summary>
    public Task<LunaResponse?> GetTrackAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.GetTrack), ct);

    /// <summary>
    /// Die Aufnahmen auf der Speicherkarte der Kamera (Block B, Punkt 6). Geht durch die Sitzung des
    /// Dienstes, weil die Kamera nur einen Steuerclient zulaesst.
    /// </summary>
    public Task<LunaResponse?> ListClipsAsync(CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.ListClips), ct);

    /// <summary>
    /// Den Instant-Replay-Puffer des Dienstes auf die Platte schreiben (Block C, Punkt 8). Der Puffer
    /// wird <b>nicht</b> geleert — zwei Replays hintereinander sind ein normaler Handgriff, das zweite
    /// darf nicht leer ausgehen. <paramref name="seconds"/> kuerzt auf die letzten N Sekunden (null =
    /// ganzer Puffer), <paramref name="directory"/> uebersteuert den Standardordner des Dienstes. Der
    /// geschriebene Pfad steht in <see cref="LunaResponse.Detail"/>.
    /// </summary>
    public Task<LunaResponse?> SaveReplayAsync(int? seconds = null, string? directory = null, CancellationToken ct = default)
        => SendAsync(new LunaRequest(LunaControlCommands.SaveReplay, Seconds: seconds, Directory: directory), ct);

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync();
        try { await DisposeCoreAsync(); }
        finally { _gate.Release(); }
    }

    /// <summary>
    /// Zerstoert die Verbindung. Nur innerhalb des Gates aufrufen (SendAsync/ConnectAsync).
    /// </summary>
    /// <remarks>
    /// Die Felder werden ZUERST geleert und jeder Dispose einzeln abgefangen. Ein toter Kanal
    /// laesst <see cref="StreamWriter.Dispose"/> beim Flush mit <c>IOException: Pipe is broken</c>
    /// sterben (gemessen 2026-11-30); flog dieser Fehler hier heraus, blieb <c>_pipe</c> gesetzt und
    /// <see cref="IsConnected"/> meldete weiter <c>true</c> — der Tick versuchte dann nie einen
    /// Neuaufbau, das Log wiederholte sekundenlang „Tick error: Pipe is broken" und die Karte fror
    /// auf ihrem alten Text ein. Aufraeumen darf nie werfen.
    /// </remarks>
    private async ValueTask DisposeCoreAsync()
    {
        var reader = _reader;
        var writer = _writer;
        var pipe = _pipe;
        _reader = null;
        _writer = null;
        _pipe = null;

        try { reader?.Dispose(); } catch (Exception ex) { _ = ex; }
        try { writer?.Dispose(); } catch (Exception ex) { _ = ex; }
        if (pipe is not null)
        {
            try { await pipe.DisposeAsync(); } catch (Exception ex) { _ = ex; }
        }
    }
}
