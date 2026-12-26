using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Link;

public sealed class CameraLinkOptions
{
    public string Host { get; init; } = "192.168.42.1";
    public int Port { get; init; } = 6666;

    /// <summary>
    /// Pin the session to one network adapter (Windows interface index). Required as soon as
    /// more than one Luna is connected: every camera answers on the same address (192.168.42.1)
    /// and its DHCP server can even hand out a colliding local address, so the adapter is the
    /// only reliable discriminator. See <see cref="Networking.SocketPinning"/>. Measured
    /// 2026-11-29: ifIndex 39 -> camera A, 46 -> camera B, both at 192.168.42.1.
    /// </summary>
    public int? NetworkInterfaceIndex { get; set; }

    /// <summary>
    /// Re-resolve the adapter index before every connect attempt; wins over
    /// <see cref="NetworkInterfaceIndex"/> when set. The number Windows hands out is not stable —
    /// reboot, driver reinstall or USB re-plug give the same adapter a new one (measured
    /// 2026-12-05: one stick moved 19 -> 20), and a service usually starts before its adapter
    /// enumerates, so a pin taken once at startup goes stale and every retry dies with
    /// "invalid argument" until the process is restarted. With this delegate the retry heals itself.
    /// </summary>
    public Func<int?>? ResolveInterfaceIndex { get; init; }

    /// <summary>
    /// Optional source address to bind to. Only meaningful while the two links' local
    /// addresses differ; <see cref="NetworkInterfaceIndex"/> is the collision-proof form and
    /// takes precedence in practice (both may be set).
    /// </summary>
    public string? LocalAddress { get; init; }

    /// <summary>
    /// cmd 39 auth check. Mandatory on the real camera: without it the camera accepts cmd 1 but
    /// only ever sends empty stream frames (0 video AUs) - measured 2026-11-26 twice. With it the
    /// camera answers <c>code=8302</c> and video flows at ~750-800 KB/s. The old note "no reply on
    /// the real camera" was wrong.
    /// </summary>
    public bool SendAuthCheck { get; init; } = true;
    /// <summary>
    /// cmd 118 {1:5}. Kept for the legacy path only: cmd 118 is **not** a gimbal command
    /// (it is <c>SET_ACCESS_CAMERA_FILE_STATE</c> in the APK) and is not needed to stream.
    /// The old claim that skipping it keeps the camera's own display usable is **wrong** —
    /// measured 2026-11-27: a running stream blacks the device preview out regardless, and the
    /// official app cannot show both either. Use <see cref="SendGimbalBackCenter"/> (cmd 226)
    /// to home the head instead.
    /// </summary>
    public bool WakeGimbal { get; init; } = false;
    public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(8);
    public TimeSpan ReconnectDelay { get; init; } = TimeSpan.FromSeconds(2);
    /// <summary>
    /// The camera drops a client that sends nothing for ~30 s - measured twice at exactly
    /// 30019 ms, even while video was flowing, so "the stream keeps the session alive" is
    /// wrong: the watchdog counts client-&gt;camera traffic only. The app feeds the same
    /// watchdog; nothing command-specific is needed, any message resets it (118, 39, 1 and
    /// 129 all survived past 30 s at an 8 s interval). TimeSpan.Zero disables it.
    /// </summary>
    public TimeSpan KeepAliveInterval { get; init; } = TimeSpan.FromSeconds(10);
    /// <summary>Read-only GET used as the heartbeat: traffic, but no state change.</summary>
    public ushort KeepAliveCommand { get; init; } = LunaCommands.PreviewModeGet;
    /// <summary>
    /// Send cmd 226 <c>BACK_CENTER</c> when the live feed is (re)started. On by default: the user
    /// wants "start the stream" to mean "gimbal to its start pose + feed running". The camera's own
    /// display goes dark with a running stream anyway (measured; the official app does the same),
    /// so homing the head no longer costs the preview button.
    /// </summary>
    public bool SendGimbalBackCenter { get; init; } = true;
    /// <summary>
    /// Send the wake ladder (cmd 248 REQUEST_WAKEUP + cmd 118 {1:5}) once the live pipeline is up and in
    /// <see cref="RestartLiveAsync"/>. ON by default: a fresh session starts with the head PARKED
    /// (<c>8302</c> field 5 <c>sleep = 1</c>) and the video is the grey, colourless standby view.
    ///
    /// Evidence - a controlled A/B on 2026-11-28, one variable changed (a fourth restart, no repeat yet):
    ///   A, ladder off: 39 -> 1 -> 226. 8302 read 2801 (sleep=1) and stayed there while the parked-frame
    ///      detector looped to #7; picture YAVG 66 / YMAX 141 / SATAVG 1.1 (colourless).
    ///   B, ladder on : 39 -> 1 -> 226 + 248 + 118. 8302 read 2801, then flipped to 2800 (sleep=0)
    ///      right after 248/118, and the picture went to YAVG 109 / YMAX 235 / SATAVG 1.9. Detector: 0.
    /// A restart alone does not wake the head (session A). cmd 226 BACK_CENTER alone does not either -
    /// measured 2026-11-28, it fired 22x in a row with sleep pinned at 1.
    ///
    /// Residual caveat: an operator was at the device during session B and its own button is a known
    /// gimbal wake, so one more repetition on a parked head with nobody present is still worth taking.
    /// cmd 118 is SET_ACCESS_CAMERA_FILE_STATE (a file-state command, not a gimbal one) - keep an eye on
    /// it. Full record: skills/insta360-luna-bridge/references/gimbal-control.md
    /// </summary>
    public bool WakeHeadOnStream { get; init; } = true;
    /// <summary>
    /// Codes sent in order, <see cref="StartStepDelayMs"/> apart, right after connect. The default
    /// reproduces the known-good handshake [39 auth, 226 gimbal start pose, 1 start-live]. Override
    /// it to drive the app's full camera-live pipeline step by step, e.g. [39, 221 prepare, 137
    /// camera-live, 1] or to isolate a single command ([221] alone, [137] alone). cmd 1 sends
    /// LiveStartBody(); cmd 226 sends GimbalBackCenterBody(); cmd 118 sends the legacy wake body;
    /// every other code sends an empty body. Empty list = nothing on connect.
    /// </summary>
    public IReadOnlyList<ushort> StartSequence { get; init; } =
        new ushort[] { LunaCommands.AuthCheck, LunaCommands.StartLive };

    /// <summary>
    /// Delay between the camera announcing a running stream (notification 8234) and the gimbal
    /// start-pose command (226 BACK_CENTER). The head only accepts the command once the live
    /// pipeline is up: sent earlier it is ACKed (<c>code=200</c>) but does not move.
    /// </summary>
    public int GimbalHomeDelayMs { get; init; } = 700;
    /// <summary>Gap between two <see cref="StartSequence"/> steps (ms).</summary>
    public int StartStepDelayMs { get; init; } = 400;
    /// <summary>Stop live (cmd 2) before closing the socket, the way the app leaves a session.</summary>
    public bool StopLiveOnExit { get; init; } = true;
    public TimeSpan ExitTimeout { get; init; } = TimeSpan.FromSeconds(2);
}

public sealed record VideoAccessUnit(byte[] Data, long TimestampMs);

/// <summary>
/// Owns the TCP 6666 UCD2 session against a Luna Ultra: connect, handshake
/// (cmd 118, cmd 1), then demux incoming media frames and raise the video
/// access units. Auto-reconnects until the token is cancelled.
/// </summary>
public sealed class CameraLink : IAsyncDisposable
{
    private readonly CameraLinkOptions _opt;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private TcpClient? _client;
    private NetworkStream? _stream;
    private byte _seq;

    /// <summary>
    /// Read the zoom back in steps until two reads agree, instead of once after a fixed delay: the
    /// lens ramps, and how long that takes depends on the jump. Measured 2026-12-02 on the device:
    /// 0.27 s after a SET to 4.0 the camera read 3.652, and 0.35 s after a SET from 1x to 10.3x it
    /// still read 3.99x - so a single read can report a value the lens is only passing through.
    /// <see cref="ZoomSettleMs"/> is the first wait, <see cref="ZoomSettleMaxMs"/> the cap.
    /// </summary>
    private const int ZoomSettleMs = 350;
    private const int ZoomPollMs = 150;
    private const int ZoomSettleMaxMs = 2000;

    /// <summary>
    /// Ruecklesen der Bildseite: die Kamera uebernimmt einzelne Felder verzoegert. Gemessen am 02.12.2026
    /// an der Luna Ultra: Weissabgleich auf einen Wert 1,5-3,5 s (auf Auto dagegen unter 0,3 s),
    /// Messmethode 0,3-1,5 s, Schaerfe einmal erst nach mehr als 20 s. Ein einzelner Blick direkt nach
    /// dem SET zeigt deshalb regelmaessig den alten Stand - und die Oberflaeche sprang darauf zurueck.
    /// Deshalb lesen, bis die verzoegerten Felder passen, mit Deckel.
    /// </summary>
    private const int ImageSettlePollMs = 400;
    private const int ImageSettleMaxMs = 8000;

    /// <summary>Last zoom the camera reported - see <see cref="LastZoom"/>.</summary>
    private double _lastZoom = double.NaN;
    /// <summary>Last image settings page the camera reported - see <see cref="LastImageSettings"/>.</summary>
    private ImageSettings? _lastImageSettings;

    /// <summary>Last capture status the camera reported (8208, 8230, cmd 15) - see <see cref="LastCaptureStatus"/>.</summary>
    private LunaCapture.CaptureStatus? _lastCapture;

    /// <summary>Last deep-track sample from the <c>0x85</c> media frames - see <see cref="LastTrackData"/>.</summary>
    private LunaTracking.TrackRect? _lastComposition;
    private LunaTracking.TrackData? _lastTrack;

    /// <summary>Akkustand der Kamera (8195/8196) - see <see cref="LastBattery"/>.</summary>
    private LunaBatteryInfo? _lastBattery;
    /// <summary>Speicherzustand der Kamera (Antwort auf cmd 166 bzw. 8198) - see <see cref="LastStorage"/>.</summary>
    private LunaStorageState? _lastStorage;
    /// <summary>Temperatur der Kamera (8214) - see <see cref="LastTemperature"/>.</summary>
    private LunaTemperatureInfo? _lastTemperature;
    /// <summary>Restaufnahme laut Kamera (8225) - see <see cref="LastRemain"/>.</summary>
    private LunaRemainInfo? _lastRemain;

    /// <summary>
    /// <c>Environment.TickCount64</c> des letzten Speicherabrufs (cmd 166). Der Speicherzustand
    /// kommt nicht von selbst: 8198 feuert nur beim Wechsel (Karte rein/raus, Formatieren), der
    /// Fuellstand aendert sich aber beim Aufnehmen staendig. Deshalb regelmaessig nachfragen -
    /// hoechstens alle <see cref="TelemetryPollInterval"/>.
    /// </summary>
    private long _lastStoragePollTick;

    /// <summary>
    /// Abstand zwischen zwei Speicherabrufen. 30 s ist bewusst traege: die Abfrage ist reine
    /// Leseabfrage und die Zahl der Restaufnahme muss nicht sekundengenau sein; der Keepalive
    /// (10 s) haelt die Sitzung ohnehin offen.
    /// </summary>
    public TimeSpan TelemetryPollInterval { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>Deep-track samples seen since the session started (the counter that proves tracking runs).</summary>
    private long _trackFrames;

    /// <summary><c>Environment.TickCount64</c> of the last <c>0x85</c> sample - see <see cref="IsTracking"/>.</summary>
    private long _lastTrackTick;

    /// <summary>File the last stop reported ("/DCIM/Camera01/VID_....mp4"), for the UI log. Null until one arrives.</summary>
    private string? _lastRecordFile;
    /// <summary>Armed only while a stop is in flight: the camera names the finished file in a message of
    /// its own, which may arrive after the cmd-5 reply - the stop waits on this instead of guessing.</summary>
    private TaskCompletionSource<string>? _recordFileWait;
    /// <summary>1 when the camera changed an image option on its own and the page must be read back
    /// before it is shown - see <see cref="ImageSettingsStale"/>.</summary>
    private int _imageSettingsStale;
    private uint _nextId = 100; // handshake uses 1..3, control sends start above
    private int _liveStopped;   // cmd 2 is sent at most once per session
    private int _liveHold;      // 1 = leave live off so the camera keeps its own preview
    private int _gimbalHomed;   // 1 once the gimbal start pose was sent for the current live run

    public CameraLink(CameraLinkOptions? opt = null) => _opt = opt ?? new();

    private volatile bool _connected;
    public bool IsConnected { get => _connected; private set => _connected = value; }
    private long _session;
    public long SessionNumber => Interlocked.Read(ref _session);
    public int StreamWidth { get; private set; }
    public int StreamHeight { get; private set; }
    public int StreamFps { get; private set; }
    public long VideoAusReceived { get; private set; }
    public long BytesReceived { get; private set; }

    /// <summary>Commands sent to the camera that are still waiting for their reply (UI: "busy").</summary>
    public int PendingReplies => _pending.Count;

    public event Action<VideoAccessUnit>? VideoFrame;
    public event Action<int, int, int>? StreamGeometry; // width, height, fps
    public event Action<string>? Log;

    /// <summary>
    /// Fires whenever the camera reports a new capture status: its own <c>8208</c>/<c>8230</c>
    /// notifications and every <c>cmd 15</c> read-back. The UI's recording lamp hangs off this.
    /// </summary>
    public event Action<LunaCapture.CaptureStatus>? CaptureChanged;
    /// <summary>
    /// Fires when the camera reported new hardware telemetry (battery, card, temperature) - see
    /// <see cref="LastBattery"/>, <see cref="LastStorage"/>, <see cref="LastTemperature"/>.
    /// Unlike <see cref="CaptureChanged"/> this is rare: a handful of messages per minute.
    /// </summary>
    public event Action? TelemetryChanged;

    /// <summary>
    /// Fires on every <c>0x85</c> deep-track sample - 30 per second while tracking runs, so a
    /// subscriber must be cheap and must not log per frame.
    /// </summary>
    /// <summary>Die Kamera hat ihre Bildkomposition gemeldet (notification 8318) - der Beweis,
    /// dass <c>SET_PRESET_COMPOSITION</c> angekommen ist. Kein <c>code=200</c> noetig.</summary>
    public event Action<LunaTracking.TrackRect>? CompositionChanged;
    public event Action<LunaTracking.TrackData>? TrackDataReceived;

    /// <summary>
    /// Every inbound type-4 message: the camera's notifications (8234 geometry, 8302 gimbal state)
    /// and the <c>code=200</c> replies. The control channel and the UI subscribe here.
    /// </summary>
    public event Action<LunaMessage>? Message;

    /// <summary>Replies we are waiting for, keyed by message id (the camera echoes it on <c>code=200</c>).</summary>
    private readonly ConcurrentDictionary<uint, TaskCompletionSource<byte[]>> _pending = new();

    public async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ConnectAsync(ct);
                // Heartbeats, polling and delayed handshake belong to one socket only.
                using var session = CancellationTokenSource.CreateLinkedTokenSource(ct);
                try { await PumpAsync(session.Token); }
                finally { session.Cancel(); }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                Log?.Invoke($"link error: {ex.Message}");
                IsConnected = false;
                DisposeClient();     // hard failure: the socket is gone anyway
            }

            if (ct.IsCancellationRequested)
            {
                // Shutdown on request: keep the socket open so the exit command can still go
                // out. Tearing it down here is what silently skipped cmd 2 and parked the head.
                Log?.Invoke("run cancelled - socket kept open for the exit command");
                break;
            }
            Log?.Invoke($"reconnecting in {_opt.ReconnectDelay.TotalSeconds:0.#}s ...");
            try { await Task.Delay(_opt.ReconnectDelay, ct); } catch { break; }
        }
    }

    private async Task ConnectAsync(CancellationToken ct)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(_opt.ConnectTimeout);
        var client = new TcpClient(AddressFamily.InterNetwork) { NoDelay = true };
        try { await DialAsync(client, deadline.Token); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            client.Dispose();
            throw new TimeoutException($"connect to {_opt.Host}:{_opt.Port} timed out");
        }
        catch { client.Dispose(); throw; }
        _client = client;
        Interlocked.Increment(ref _session);
        Interlocked.Exchange(ref _gimbalHomed, 0);
        Interlocked.Exchange(ref _liveStopped, 0);
        IsConnected = true;
        Log?.Invoke($"connected to {_opt.Host}:{_opt.Port}" +
                    (client.Client.LocalEndPoint is IPEndPoint lep ? $" via {lep}" : ""));
    }

    private async Task DialAsync(TcpClient client, CancellationToken ct)
    {
        // Pin to the adapter BEFORE connecting - IP_UNICAST_IF is only read on the way out.
        // Fresh lookup per attempt: the index is not stable across reboots/re-plugs and a service
        // usually starts before its adapter enumerates, so a pin taken once at startup can point at
        // a foreign adapter and every retry then fails with "invalid argument" until someone
        // restarts us. Keeping the last known good pin when the lookup comes back empty means a
        // momentary gap cannot silently un-pin the session (Windows would then guess the adapter).
        if (_opt.ResolveInterfaceIndex is { } resolve)
        {
            var fresh = resolve();
            if (fresh is int f and > 0)
            {
                if (_opt.NetworkInterfaceIndex is int was && was != f)
                    Log?.Invoke($"adapter index moved {was} -> {f}, re-pinned");
                _opt.NetworkInterfaceIndex = f;
            }
        }
        var pin = LunaBridge.Core.Networking.SocketPinning.Apply(
            client.Client, _opt.NetworkInterfaceIndex, _opt.LocalAddress);
        if (pin is not null) Log?.Invoke($"socket pinned: {pin}");
        var target = IPAddress.Parse(_opt.Host);
        await client.ConnectAsync(target, _opt.Port, ct);
        _stream = client.GetStream();
    }

    private async Task PumpAsync(CancellationToken ct)
    {
        var parser = new Ucd2StreamParser();
        var buf = new byte[64 * 1024];

        // The camera closes a session that sends nothing for ~30 s (measured: 30019 ms, twice,
        // with video flowing both times). Feed the watchdog with read-only chatter - this runs
        // in every mode, including while live is held, or the session dies under the app's feet.
        _ = Task.Run(async () =>
        {
            var every = _opt.KeepAliveInterval;
            if (every <= TimeSpan.Zero) return;
            int sent = 0;
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(every, ct);
                    if (!IsConnected) continue;
                    if (await TrySendAsync(_opt.KeepAliveCommand, Array.Empty<byte>(),
                                           TimeSpan.FromSeconds(3), quiet: true))
                        sent++;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Log?.Invoke($"keepalive stopped: {ex.Message}"); }
            if (sent > 0) Log?.Invoke($"keepalive ended after {sent} heartbeat(s)");
        }, ct);

        // Hardware-Telemetrie nachfragen. Der Akku kommt von selbst (8195), der Kartenfuellstand
        // nicht: 8198 feuert nur beim Kartenwechsel, waehrend sich der freie Platz beim Aufnehmen
        // laufend aendert. Deshalb regelmaessig cmd 166 - traege, damit es kein Gerede wird.
        _ = Task.Run(async () =>
        {
            var every = TelemetryPollInterval;
            if (every <= TimeSpan.Zero) return;
            var everyMs = (long)every.TotalMilliseconds;
            try
            {
                // Erst kurz warten: direkt nach dem Verbinden ist die Kamera mit dem Startbusy
                // beschaeftigt, und ein Abruf mitten in der Startsequenz stoert nur.
                await Task.Delay(every, ct);
                while (!ct.IsCancellationRequested)
                {
                    if (IsConnected &&
                        Environment.TickCount64 - Volatile.Read(ref _lastStoragePollTick) >= everyMs)
                    {
                        Volatile.Write(ref _lastStoragePollTick, Environment.TickCount64);
                        await TrySendAsync(LunaTelemetry.CommandGetStorage,
                                           LunaTelemetry.BuildGetStorageBody(),
                                           TimeSpan.FromSeconds(3), quiet: true);
                    }
                    await Task.Delay(every, ct);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Log?.Invoke($"telemetry poll stopped: {ex.Message}"); }
        }, ct);

        // handshake: give the camera a moment, then wake + start live
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(600, ct);
                if (Volatile.Read(ref _liveHold) != 0)
                {
                    // Released: stay connected but keep our hands off the pipeline, or the
                    // camera blacks its own preview out again on the next reconnect.
                    Log?.Invoke("live held - the camera keeps its own preview");
                    return;
                }
                if (_opt.StartSequence.Count > 0)
                {
                    uint id = 1;
                    for (int i = 0; i < _opt.StartSequence.Count; i++)
                    {
                        if (LiveHeld) return;
                        var code = _opt.StartSequence[i];
                        var payload = code == LunaCommands.StartLive ? LunaCommands.LiveStartBody()
                                    : code == LunaCommands.GimbalControl ? LunaCommands.GimbalBackCenterBody()
                                    : code == LunaCommands.WakeGimbal ? WakeGimbalBody()
                                    : Array.Empty<byte>();
                        await SendAsync(code, id++, payload, ct);
                        if (i < _opt.StartSequence.Count - 1)
                            await Task.Delay(_opt.StartStepDelayMs, ct);
                    }
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
            catch (Exception ex) { Log?.Invoke($"handshake error: {ex.Message}"); }
        }, ct);

        while (!ct.IsCancellationRequested)
        {
            int n = await _stream!.ReadAsync(buf, ct);
            if (n == 0) throw new IOException("camera closed the connection");
            BytesReceived += n;
            parser.Append(buf.AsSpan(0, n));
            while (parser.TryRead(out var frame) && frame is not null)
            {
                switch (frame.Type)
                {
                    case Ucd2FrameType.Media:
                        if (LunaMediaPayload.TryParse(frame, out var p) && p is not null)
                        {
                            if (p.Subtype == LunaMediaSubtype.Video)
                            {
                                VideoAusReceived++;
                                VideoFrame?.Invoke(new VideoAccessUnit(p.Data, (long)p.TimestampMs));
                            }
                            else if (p.Subtype == LunaMediaSubtype.DeepTrack)
                            {
                                // Deep tracking does not report itself over the control channel while it
                                // runs - it rides in the media stream. Until now these frames were dropped,
                                // which is why "is tracking on?" had no answer (see LunaTracking).
                                HandleTrackFrame(p.Data);
                            }
                        }
                        break;
                    case Ucd2FrameType.Message:
                        if (LunaMessage.TryParse(frame, out var m) && m is not null)
                            HandleMessage(m);
                        break;
                }
            }
        }
    }

    // ---- control commands (usable from outside the pump) -------------------

    private static byte[] WakeGimbalBody() => new byte[] { 0x08, 0x05 };

    private async Task SendAsync(ushort code, uint id, byte[] payload, CancellationToken ct, bool quiet = false)
    {
        var body = LunaCommands.BuildMessageBody(code, id, payload, request: true);
        var frame = Ucd2Codec.Encode(Ucd2FrameType.Message, _seq++, body);
        await _writeLock.WaitAsync(ct);
        try
        {
            var stream = _stream ?? throw new IOException("not connected");
            await stream.WriteAsync(frame, ct);
            await stream.FlushAsync(ct);
        }
        finally { _writeLock.Release(); }
        if (!quiet) Log?.Invoke($"-> cmd {code}" + (payload.Length > 0 ? $" body={Hex(payload)}" : ""));
    }

    /// <summary>Best-effort command send; false when not connected or on I/O error.</summary>
    public async Task<bool> TrySendAsync(ushort code, byte[] payload, TimeSpan timeout, bool quiet = false)
    {
        if (!IsConnected) return false;
        using var cts = new CancellationTokenSource(timeout);
        try
        {
            await SendAsync(code, Interlocked.Increment(ref _nextId), payload, cts.Token, quiet);
            return true;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"cmd {code} failed: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Reverse-engineering aid: send any command and hand the camera's reply payload back verbatim.
    /// Needed because the camera answers <b>every</b> SET with <c>code=200</c> - even one it ignores -
    /// so only the reply body (an echoed option list, a <c>success_types</c> list) tells whether a
    /// write landed. Null when not connected, on timeout or on I/O error.
    /// </summary>
    public async Task<byte[]?> SendRawAsync(ushort code, byte[] payload, TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        if (!IsConnected || _stream is null) return null;

        uint id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            using var sendCts = new CancellationTokenSource(t);
            await SendAsync(code, id, payload, sendCts.Token);
            using var waitCts = new CancellationTokenSource(t);
            return await tcs.Task.WaitAsync(waitCts.Token);
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"cmd {code}: no reply within {t.TotalSeconds:0.#}s");
            return null;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"cmd {code} failed: {ex.Message}");
            return null;
        }
        finally { _pending.TryRemove(id, out _); }
    }

    /// <summary>cmd 2 - tell the camera live is over (mirrors the app leaving the shooting view).
    /// Deliberate: marks the hold so the service's stall watchdog does not take live back a few
    /// seconds later (measured 2026-12-08: stop-live was overridden after 5,7 s by the watchdog).
    /// Cleared again by <see cref="AcquireLiveAsync"/> / <see cref="RestartLiveAsync"/>.</summary>
    public async Task<bool> StopLiveAsync(TimeSpan? timeout = null)
    {
        Interlocked.Exchange(ref _liveHold, 1);
        return await TrySendAsync(LunaCommands.StopLive, Array.Empty<byte>(), timeout ?? _opt.ExitTimeout);
    }

    /// <summary>
    /// Ends the session politely: cmd 2 (stop live) while the socket is still open.
    /// Deliberately NOT gated on <see cref="IsConnected"/> - cancelling the run token must
    /// not be able to skip this, which is exactly how the camera ends up parked.
    /// Idempotent: one session sends it at most once.
    /// </summary>
    public async Task StopLiveOnExitAsync(TimeSpan? timeout = null)
    {
        if (!_opt.StopLiveOnExit) { Log?.Invoke("exit: StopLiveOnExit is disabled in options"); return; }
        // TcpClient.Connected is unreliable - it flips to false after a cancelled read even
        // though the socket is still usable. Gate on the objects we have, then let the write
        // itself decide; otherwise the exit command is silently skipped and the camera parks.
        if (_client is null || _stream is null)
        {
            Log?.Invoke("exit: no socket object to send cmd 2 on (never connected?)");
            return;
        }
        if (Interlocked.Exchange(ref _liveStopped, 1) == 1)
        {
            Log?.Invoke("exit: cmd 2 already consumed for this session");
            return;
        }
        Interlocked.Exchange(ref _liveHold, 1);   // exit is deliberate too: the watchdog must not take live back
        using var cts = new CancellationTokenSource(timeout ?? _opt.ExitTimeout);
        try
        {
            await SendAsync(LunaCommands.StopLive, Interlocked.Increment(ref _nextId),
                Array.Empty<byte>(), cts.Token);
        }
        catch (Exception ex) { Log?.Invoke($"stop live on exit failed: {ex.Message}"); }
    }

    /// <summary>cmd 118 {1:5} - unfold the gimbal; the app sends this on entering live view.</summary>
    public Task<bool> WakeGimbalAsync(TimeSpan? timeout = null)
        => TrySendAsync(LunaCommands.WakeGimbal, WakeGimbalBody(), timeout ?? _opt.ExitTimeout);

    /// <summary>cmd 226 {gimbal_action:2 = BACK_CENTER} - move the head to its start pose.</summary>
    public Task<bool> GimbalBackCenterAsync(TimeSpan? timeout = null)
        => TrySendAsync(LunaCommands.GimbalControl, LunaCommands.GimbalBackCenterBody(),
            timeout ?? _opt.ExitTimeout);

    /// <summary>True while we deliberately leave the live pipeline to the camera.</summary>
    public bool LiveHeld => Volatile.Read(ref _liveHold) != 0;

    /// <summary>
    /// Hand the camera screen back: a connected app blacks it out (the device says so itself -
    /// "App connected, will automatically close the preview to save power"), and cmd 2 is what
    /// releases it. Sticky across reconnects until <see cref="AcquireLiveAsync"/>; unlike the
    /// exit path it may be used repeatedly, so it does not go through the once-only guard.
    /// </summary>
    public async Task<bool> ReleaseForCameraPreviewAsync(TimeSpan? timeout = null)
    {
        Interlocked.Exchange(ref _liveHold, 1);
        Interlocked.Exchange(ref _liveStopped, 1);   // the exit path must not repeat cmd 2
        if (_client is null || _stream is null)
        {
            Log?.Invoke("live held (not connected - nothing to release)");
            return false;
        }
        using var cts = new CancellationTokenSource(timeout ?? _opt.ExitTimeout);
        try
        {
            await SendAsync(LunaCommands.StopLive, Interlocked.Increment(ref _nextId),
                Array.Empty<byte>(), cts.Token);
            Log?.Invoke("live released - the camera owns its preview again");
            return true;
        }
        catch (Exception ex) { Log?.Invoke($"release failed: {ex.Message}"); return false; }
    }

    /// <summary>
    /// Take the live pipeline back after a release (cmd 1). The gimbal wake (cmd 118 {1:5}) is no
    /// longer sent unconditionally: it is unnecessary for the stream - the camera's own preview
    /// button wakes the gimbal - and it blocks the camera's display. Only send it when the caller
    /// explicitly asked for it via <see cref="CameraLinkOptions.WakeGimbal"/>.
    /// </summary>
    public async Task<bool> AcquireLiveAsync(TimeSpan? timeout = null)
    {
        Interlocked.Exchange(ref _liveHold, 0);
        Interlocked.Exchange(ref _liveStopped, 0);
        Interlocked.Exchange(ref _gimbalHomed, 0); // re-home the head on the next live start
        var t = timeout ?? TimeSpan.FromSeconds(3);
        if (_opt.WakeGimbal)
        {
            if (!await WakeGimbalAsync(t)) return false;
            try { await Task.Delay(400); } catch { }
        }
        var ok = await TrySendAsync(LunaCommands.StartLive, LunaCommands.LiveStartBody(), t);
        if (ok) Log?.Invoke("live acquired again");
        return ok;
    }

    /// <summary>
    /// Last-resort recovery: wake the gimbal (cmd 118 {1:5}) and start live again. Only useful when
    /// the gimbal is physically folded and the camera refuses to stream at all - note that this is
    /// the very command that blocks the camera's own display, so it is no longer part of the normal
    /// live start (that is <see cref="AcquireLiveAsync"/>, which works without it).
    /// </summary>
    public Task<bool> RestartLiveAsync(TimeSpan? timeout = null) => RestartCoreAsync(timeout, null);

    // Unlike an explicit AcquireLive, recovery must never clear a user hold.
    public Task<bool> RecoverLiveAsync(long session, bool wake)
    {
        if (LiveHeld || !IsConnected || session != SessionNumber) return Task.FromResult(false);
        if (wake) return RestartCoreAsync(null, session);
        return TrySendAsync(LunaCommands.StartLive, LunaCommands.LiveStartBody(), TimeSpan.FromSeconds(3));
    }

    private async Task<bool> RestartCoreAsync(TimeSpan? timeout, long? session)
    {
        var t = timeout ?? TimeSpan.FromSeconds(3);
        // Unfold FIRST: cmd 226 BACK_CENTER does not wake a parked head. Measured 2026-11-28 - the
        // park recovery fired it 22 times in a row, sleep stayed 1 and the picture stayed flat,
        // while the 248+118 ladder woke the head on the first try.
        if (_opt.WakeHeadOnStream) await WakeHeadAsync(t);
        try { await Task.Delay(400); } catch { }
        if (session.HasValue && (LiveHeld || session != SessionNumber)) return false;
        if (_opt.SendGimbalBackCenter) await GimbalBackCenterAsync(t);
        try { await Task.Delay(400); } catch { }
        if (session.HasValue && (LiveHeld || session != SessionNumber)) return false;
        return await TrySendAsync(LunaCommands.StartLive, LunaCommands.LiveStartBody(), t);
    }

    /// <summary>
    /// Drop the current TCP session so <see cref="RunAsync"/> dials a fresh one. Recovery of last
    /// resort for a camera that keeps ACKing commands on a session that no longer carries video:
    /// only a NEW session rebuilds its live pipeline. Measured 2026-12-01 (Luna 2, WLAN 4): a
    /// six-minute stall in which 41x cmd 1 plus four wake ladders were ACKed (`live acquired again`)
    /// and the camera even reported `8302` field 5 = 0 (awake, so not a parked head) ended within
    /// ~45 s of a second, fresh session from the same adapter. Returns false when there is nothing
    /// to drop (not connected).
    /// </summary>
    public bool RebuildSession(string reason)
    {
        if (_client is null && _stream is null) return false;
        Log?.Invoke($"session rebuild ({reason}) - dropping the socket, dialing a fresh one");
        DisposeClient();          // aborts the pending read -> RunAsync's loop reconnects
        IsConnected = false;
        return true;
    }

    /// <summary>
    /// cmd 226 <see cref="GimbalAction.SetAngle"/> - absolute roll/pitch/yaw in degrees, handle-relative.
    /// Moves an AWAKE head only (a sleeping head ignores it - measured 2026-11-27), and the proof is a
    /// <see cref="GetGimbalAngleAsync"/> read-back, never the <c>code=200</c>.
    /// </summary>
    public Task<bool> SetGimbalAngleAsync(double roll, double pitch, double yaw, TimeSpan? timeout = null)
        => TrySendAsync(LunaCommands.GimbalControl, LunaGimbal.SetAngleBody(roll, pitch, yaw),
            timeout ?? _opt.ExitTimeout);

    /// <summary>
    /// cmd 226 <see cref="GimbalAction.GetAngle"/> with a real reply wait: returns the angle from the
    /// camera's <c>code=200</c> body (<c>GimbalControlResp</c>), or null when it times out or is
    /// unparsable. This read-back is what counts as evidence that the head moved.
    /// </summary>
    public async Task<GimbalAngle?> GetGimbalAngleAsync(TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        if (!IsConnected || _stream is null) return null;

        uint id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            using var sendCts = new CancellationTokenSource(t);
            await SendAsync(LunaCommands.GimbalControl, id, LunaGimbal.GetAngleBody(), sendCts.Token);
            using var waitCts = new CancellationTokenSource(t);
            var payload = await tcs.Task.WaitAsync(waitCts.Token);
            return LunaGimbal.TryParseAngle(payload, out var angle) ? angle : null;
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"GET_ANGLE: no reply within {t.TotalSeconds:0.#}s");
            return null;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"GET_ANGLE failed: {ex.Message}");
            return null;
        }
        finally { _pending.TryRemove(id, out _); }
    }

    /// <summary>
    /// cmd 9 <c>SET_PHOTOGRAPHY_OPTIONS</c> with type <c>[53] ZOOM_SCALE</c> - the exact lever the
    /// official app's zoom bar uses (captured on fw 1.1.15, values 1.0 to <b>15.0</b>). See
    /// <see cref="LunaPhotography"/> for the wire format and the measured limits.
    /// </summary>
    /// <param name="zoom">Target scale. NOT clamped here - an out-of-range value is refused by the
    /// camera and reported as false, which is the honest answer. Use <see cref="LunaPhotography.ClampZoom"/>
    /// at the UI.</param>
    /// <param name="readBack">Wait for the answer's success list and then re-read the scale with cmd 10.
    /// True for a single gesture (the read-back is the evidence), false while a slider is being dragged
    /// (the extra ~0.4 s is latency the operator feels).</param>
    /// <returns>False when the camera did not list type 53 as applied - including the measured case of
    /// a value outside 1..15, which the camera ignores rather than clamps.</returns>
    public async Task<bool> SetZoomAsync(double zoom, bool readBack = true, TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        if (!IsConnected || _stream is null) return false;

        uint id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            using (var sendCts = new CancellationTokenSource(t))
            {
                await SendAsync(LunaCommands.SetPhotographyOptions, id,
                    LunaPhotography.SetZoomBody(zoom), sendCts.Token);
            }

            using var waitCts = new CancellationTokenSource(t);
            var payload = await tcs.Task.WaitAsync(waitCts.Token);
            var accepted = LunaPhotography.ParseAcceptedTypes(payload).Contains(LunaPhotography.ZoomScaleType);
            if (!accepted)
            {
                Log?.Invoke($"ZOOM {zoom:0.##}x: camera did not confirm type 53 " +
                            $"(body {Convert.ToHexString(payload.AsSpan(0, Math.Min(payload.Length, 32)))})");
                return false;
            }

            if (!readBack) return true;

            // Der Ruecklesewert ist der Beweis, aber das Objektiv faehrt weich an: ein einzelner Blick
            // nach fester Wartezeit erwischt es auf halbem Weg (gemessen: 1x -> 10,3x las nach 350 ms
            // noch 3,99x). Deshalb lesen, bis zwei Messungen uebereinstimmen - mit Deckel.
            try { await Task.Delay(ZoomSettleMs); } catch { }
            double? read = null, prev = null;
            var deadline = DateTime.UtcNow.AddMilliseconds(ZoomSettleMaxMs);
            while (true)
            {
                if (await GetZoomAsync(t) is { } v)
                {
                    read = v;
                    if (prev is { } p && Math.Abs(p - v) < 0.01) break;   // steht
                    prev = v;
                }
                if (DateTime.UtcNow >= deadline) break;
                try { await Task.Delay(ZoomPollMs); } catch { break; }
            }
            if (read is { } settled)
            {
                Volatile.Write(ref _lastZoom, settled);
                Log?.Invoke($"ZOOM set {zoom:0.##}x, read back {settled:0.##}x");
            }
            return true;
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"ZOOM: no reply within {t.TotalSeconds:0.#}s");
            return false;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"ZOOM failed: {ex.Message}");
            return false;
        }
        finally { _pending.TryRemove(id, out _); }
    }

    /// <summary>
    /// cmd 10 <c>GET_PHOTOGRAPHY_OPTIONS</c> for type 53 with a real reply wait. This read-back is what
    /// counts as evidence that the zoom is where the operator put it.
    /// </summary>
    public async Task<double?> GetZoomAsync(TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        if (!IsConnected || _stream is null) return null;

        uint id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            using (var sendCts = new CancellationTokenSource(t))
            {
                await SendAsync(LunaCommands.GetPhotographyOptions, id,
                    LunaPhotography.GetZoomBody(), sendCts.Token);
            }
            using var waitCts = new CancellationTokenSource(t);
            var payload = await tcs.Task.WaitAsync(waitCts.Token);
            return LunaPhotography.TryParseZoomScale(payload, out var zoom) ? zoom : null;
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"GET_ZOOM: no reply within {t.TotalSeconds:0.#}s");
            return null;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"GET_ZOOM failed: {ex.Message}");
            return null;
        }
        finally { _pending.TryRemove(id, out _); }
    }

    /// <summary>
    /// SET the image settings page (cmd 9) - exposure program, ISO, shutter, EV, white balance, filter,
    /// colour, sharpness, AF, metering - and, unless <paramref name="readBack"/> is false, read it back
    /// so the caller and the UI show what the camera stored rather than what was asked for.
    /// </summary>
    /// <remarks>
    /// Die Antwort der Kamera nennt die Typen, die sie verarbeitet hat - und zwar alle angeforderten,
    /// auch wenn sie einen Wert nicht uebernimmt (gemessen: Messmethode 2 und Farbmodus 3 werden still
    /// fallengelassen, stehen aber in der Liste). Die Liste ist also kein Beleg dafuer, dass ein Wert
    /// angekommen ist - das ist allein das Ruecklesen. Sie dient hier nur als Netz: nennt die Antwort
    /// keinen unserer Typen, hat die Seite die Kamera gar nicht erreicht.
    /// Siehe <see cref="LunaImageOptions"/> fuer den gemessenen Seitenaufbau und seine Fallen.
    /// </remarks>
    /// <param name="settings">The whole page. <c>new ImageSettings()</c> means "back to Auto".</param>
    /// <param name="readBack">True for a committed change, false while a slider is being dragged (the
    /// extra round trip is latency the operator feels).</param>
    public async Task<bool> SetImageSettingsAsync(ImageSettings settings, bool readBack = true, TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        if (!IsConnected || _stream is null) return false;

        var body = LunaImageOptions.SetBody(settings);
        var sent = LunaImageOptions.TypesFor(settings);

        // Mit festem ISO laesst SetBody die Obergrenze weg (sonst verwirft die Kamera die ganze
        // Belichtung und geht auf Auto) - der Bediener soll sehen, dass sein Wert deshalb nicht mitging.
        if (settings.Iso > 0 && settings.IsoCeiling > 0)
            Log?.Invoke($"IMAGE: ISO ceiling {settings.IsoCeiling} dropped - with a fixed ISO the camera would otherwise discard the whole exposure");

        uint id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            using (var sendCts = new CancellationTokenSource(t))
            {
                await SendAsync(LunaCommands.SetPhotographyOptions, id, body, sendCts.Token);
            }

            using var waitCts = new CancellationTokenSource(t);
            var payload = await tcs.Task.WaitAsync(waitCts.Token);
            var accepted = LunaPhotography.ParseAcceptedTypes(payload);
            if (accepted.Count == 0 || !accepted.Exists(sent.Contains))
            {
                Log?.Invoke($"IMAGE {settings.ExposureSummary()}: camera did not confirm any of it " +
                            $"(body {Convert.ToHexString(payload.AsSpan(0, Math.Min(payload.Length, 32)))})");
                return false;
            }

            if (!readBack)
            {
                Log?.Invoke($"IMAGE set: {settings.ExposureSummary()} (confirmed [{string.Join(",", accepted)}])");
                return true;
            }

            if (await SettleImageAsync(settings, t).ConfigureAwait(false) is { } settled)
            {
                Log?.Invoke($"IMAGE set and read back: {settled.ExposureSummary()}");
            }
            else
            {
                Log?.Invoke($"IMAGE set ({settings.ExposureSummary()}), read back returned nothing");
            }
            return true;
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"IMAGE: no reply within {t.TotalSeconds:0.#}s");
            return false;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"IMAGE failed: {ex.Message}");
            return false;
        }
        finally { _pending.TryRemove(id, out _); }
    }

    /// <summary>
    /// Liest die Bildseite zurueck, bis die verzoegerten Felder die angeforderten Werte zeigen - oder
    /// bis <see cref="ImageSettleMaxMs"/> erreicht ist.
    /// </summary>
    /// <remarks>
    /// Passt die Seite nicht, ist das Ergebnis trotzdem die Wahrheit: die Kamera laesst ungueltige Werte
    /// einfach stehen (etwa einen Filter in Dolby Vision oder eine Messmethode, die sie nicht kennt), und
    /// dann hilft Warten nicht. Nur frueh aufgeben darf man nicht - sonst liest man den alten Stand und
    /// die Oberflaeche faellt auf ihn zurueck.
    /// </remarks>
    private async Task<ImageSettings?> SettleImageAsync(ImageSettings wanted, TimeSpan t)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(ImageSettleMaxMs);
        ImageSettings? read = null;
        while (true)
        {
            if (await GetImageSettingsAsync(t).ConfigureAwait(false) is { } v)
            {
                read = v;
                if (ShowsLateOptions(wanted, v)) break;
            }
            if (DateTime.UtcNow >= deadline) break;
            try { await Task.Delay(ImageSettlePollMs); } catch { break; }
        }
        return read;
    }

    /// <summary>
    /// Die Felder, die die Kamera verzoegert uebernimmt (Weissabgleich, Messmethode, Schaerfe) - nur sie
    /// entscheiden, ob weiter gelesen wird. Die uebrigen Felder stehen sofort.
    /// </summary>
    private static bool ShowsLateOptions(ImageSettings wanted, ImageSettings read)
        => read.Kelvin == wanted.Kelvin
           && read.Metering == wanted.Metering
           && read.Sharpness == wanted.Sharpness;

    /// <summary>
    /// cmd 10 <c>GET_PHOTOGRAPHY_OPTIONS</c> for the whole image settings page. Null when the camera did
    /// not answer in time or the body did not parse - never a made-up default.
    /// </summary>
    public async Task<ImageSettings?> GetImageSettingsAsync(TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        if (!IsConnected || _stream is null) return null;

        uint id = Interlocked.Increment(ref _nextId);
        var tcs = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            using (var sendCts = new CancellationTokenSource(t))
            {
                await SendAsync(LunaCommands.GetPhotographyOptions, id, LunaImageOptions.GetBody(), sendCts.Token);
            }
            using var waitCts = new CancellationTokenSource(t);
            var payload = await tcs.Task.WaitAsync(waitCts.Token);
            if (LunaImageOptions.TryParse(payload, out var s))
            {
                Volatile.Write(ref _lastImageSettings, s);
                Volatile.Write(ref _imageSettingsStale, 0);
                return s;
            }
            Log?.Invoke("GET_IMAGE: body not readable " +
                        $"(body {Convert.ToHexString(payload.AsSpan(0, Math.Min(payload.Length, 32)))})");
            return null;
        }
        catch (OperationCanceledException)
        {
            Log?.Invoke($"GET_IMAGE: no reply within {t.TotalSeconds:0.#}s");
            return null;
        }
        catch (Exception ex)
        {
            Log?.Invoke($"GET_IMAGE failed: {ex.Message}");
            return null;
        }
        finally { _pending.TryRemove(id, out _); }
    }

    /// <summary>
    /// The image settings page as the camera last reported it: the read-back after a SET, or the camera's
    /// own <c>8334</c> notification (the operator turned the mode dial, or the phone app changed
    /// something). Null until the first read - the UI shows "unbekannt" rather than a guess.
    /// </summary>
    public ImageSettings? LastImageSettings => Volatile.Read(ref _lastImageSettings);

    /// <summary>
    /// True while a read-back of the image page is in flight after the camera changed an option by
    /// itself (notification 8334). The notification body can name a single option, so it is never shown
    /// as the page: <see cref="GetImageSettingsAsync"/> runs and its result replaces the page. Also the
    /// latch that keeps a burst of notifications from starting one read each.
    /// </summary>
    public bool ImageSettingsStale => Volatile.Read(ref _imageSettingsStale) != 0;

    /// <summary>
    /// The wake ladder measured on 2026-11-27: cmd 248 <c>{1:1}</c> (REQUEST_WAKEUP) then cmd 118
    /// <c>{1:5}</c>, after which the camera's own <c>8302</c> flips field 5 (sleep) <c>1 -&gt; 0</c> and
    /// <c>SET_ANGLE</c> is honoured. The wake is slow - allow ~10-20 s before judging the picture, and
    /// treat <c>8302</c> as the observation, not as proof of which command did it.
    /// </summary>
    public async Task<bool> WakeHeadAsync(TimeSpan? timeout = null)
    {
        var t = timeout ?? _opt.ExitTimeout;
        var a = await TrySendAsync(LunaCommands.RequestWakeup, LunaGimbal.RequestWakeupBody(), t);
        try { await Task.Delay(200); } catch { }
        var b = await TrySendAsync(LunaCommands.WakeGimbal, LunaGimbal.WakeBody(), t);
        return a && b;
    }

    /// <summary>Read-only view of the last zoom the camera reported, NaN until one is known.</summary>
    /// <remarks>
    /// Fed from two places, both the camera's own word: the read-back after a SET, and notification
    /// <c>8334</c>. The notification matters because a mode change resets the zoom to 1.0 by itself -
    /// without it the UI would keep showing the operator's last target while the lens sits at 1x.
    /// </remarks>
    public double LastZoom => Volatile.Read(ref _lastZoom);

    // ---- recording (cmd 4 / 5 / 15) ----------------------------------------

    /// <summary>
    /// Last capture status the camera reported (notification <c>8208</c> or a <c>cmd 15</c> read-back),
    /// null while nothing was read yet. <see cref="LunaCapture"/> carries the measured wire format.
    /// </summary>
    public LunaCapture.CaptureStatus? LastCaptureStatus => Volatile.Read(ref _lastCapture);

    /// <summary>True while the camera says it is capturing - the UI's recording lamp.</summary>
    public bool IsRecording => Volatile.Read(ref _lastCapture)?.IsCapturing == true;

    /// <summary>
    /// Last battery the camera reported (8195/8196), or null while nothing has arrived. Null means
    /// "unknown", not "empty" - the UI must not show 0 % for it.
    /// </summary>
    public LunaBatteryInfo? LastBattery => Volatile.Read(ref _lastBattery);

    /// <summary>
    /// Last card state the camera reported (reply to <c>cmd 166</c> or 8198), or null. This is
    /// polled every <see cref="TelemetryPollInterval"/> while the link is up, because 8198 only
    /// fires on a card change.
    /// </summary>
    public LunaStorageState? LastStorage => Volatile.Read(ref _lastStorage);

    /// <summary>Last temperature the camera reported (8214), or null while nothing has arrived.</summary>
    public LunaTemperatureInfo? LastTemperature => Volatile.Read(ref _lastTemperature);

    /// <summary>Remaining recording time / shots the camera reported (8225), or null.</summary>
    public LunaRemainInfo? LastRemain => Volatile.Read(ref _lastRemain);

    /// <summary>
    /// Asks the camera for card state and free space (<c>cmd 166 PHONE_COMMAND_GET_STORAGE</c>).
    /// The reply arrives as code 166 and lands in <see cref="LastStorage"/>; false means the send
    /// itself failed (no link), not that the camera had nothing to say.
    /// </summary>
    public Task<bool> QueryStorageAsync(TimeSpan? timeout = null, bool quiet = false)
        => TrySendAsync(LunaTelemetry.CommandGetStorage,
                        LunaTelemetry.BuildGetStorageBody(),
                        timeout ?? TimeSpan.FromSeconds(3),
                        quiet);

    /// <summary>File the last <see cref="StopCaptureAsync"/> produced ("/DCIM/Camera01/VID_....mp4").</summary>
    public string? LastRecordFile => Volatile.Read(ref _lastRecordFile);

    /// <summary>
    /// Start a recording on the camera while the live stream keeps running (measured to work, see
    /// <see cref="LunaCapture"/>). The camera's <c>code=200</c> only means "accepted" - the verdict is
    /// the read-back, so this returns false when the camera did not report a running capture.
    /// </summary>
    public async Task<bool> StartCaptureAsync(CaptureMode mode = CaptureMode.Normal, TimeSpan? timeout = null)
    {
        var t = timeout ?? TimeSpan.FromSeconds(3);
        if (!await TrySendAsync(LunaCapture.StartCapture, LunaCapture.StartBody(mode), t)) return false;
        // The 8208 notification usually beats the read-back; give it a moment before asking.
        await Task.Delay(300).ConfigureAwait(false);
        var status = await GetCaptureStatusAsync(t);
        return status?.IsCapturing == true;
    }

    /// <summary>
    /// Stop the running recording. The reply carries the file the camera wrote
    /// (<c>StopCaptureResp{1: Video{2: uri}}</c>) - that string is the evidence, and it is kept in
    /// <see cref="LastRecordFile"/>. Returns false while the camera still reports a running capture.
    /// </summary>
    public async Task<bool> StopCaptureAsync(CaptureMode mode = CaptureMode.Normal, TimeSpan? timeout = null)
    {
        var t = timeout ?? TimeSpan.FromSeconds(6); // the stop writes the file to the card first
        // The file name may come as its own message instead of (or after) the cmd-5 reply - arm a waiter
        // so this call can still report it. Cleared in the finally.
        var fileWait = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        Volatile.Write(ref _recordFileWait, fileWait);
        try
        {
            var reply = await SendRawAsync(LunaCapture.StopCapture, LunaCapture.StopBody(mode), t);
            var file = reply is null ? null : LunaCapture.TryParseStoppedFile(reply);
            if (file is null)
            {
                // Measured: ~2.7 s after the stop the camera sends the path on its own, a moment after
                // the (empty) reply. Wait briefly instead of reporting a nameless recording.
                using var waitCts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                try { file = await fileWait.Task.WaitAsync(waitCts.Token); }
                catch (OperationCanceledException) { }
            }

            if (file is not null)
            {
                Volatile.Write(ref _lastRecordFile, file);
                Log?.Invoke($"recording saved: {file}");
            }
            await Task.Delay(300).ConfigureAwait(false);
            var status = await GetCaptureStatusAsync(t);
            return status?.IsCapturing == false;
        }
        finally
        {
            Volatile.Write(ref _recordFileWait, null);
        }
    }

    /// <summary>
    /// Read the capture status back (cmd 15) and feed it to <see cref="CaptureChanged"/>.
    /// Null when the camera does not answer or the body carries no state.
    /// </summary>
    public async Task<LunaCapture.CaptureStatus?> GetCaptureStatusAsync(TimeSpan? timeout = null)
    {
        var reply = await SendRawAsync(LunaCapture.GetCaptureStatus, Array.Empty<byte>(),
                                       timeout ?? TimeSpan.FromSeconds(2));
        if (reply is null || !LunaCapture.TryParseStatus(reply, out var status)) return null;
        Volatile.Write(ref _lastCapture, status);
        CaptureChanged?.Invoke(status);
        return status;
    }

    // ---- deep tracking (cmd 246 / 230 / 231 / 239) -------------------------

    /// <summary>Last <c>0x85</c> sample - see <see cref="LunaTracking.TrackData"/>.</summary>
    public LunaTracking.TrackData? LastTrackData => Volatile.Read(ref _lastTrack);

    /// <summary>Zuletzt gemeldete Bildkomposition (cmd 244/245 bzw. 8318).</summary>
    public LunaTracking.TrackRect? LastComposition => Volatile.Read(ref _lastComposition);
    /// <summary>Number of <c>0x85</c> samples seen since the session started.</summary>
    public long TrackFrames => Volatile.Read(ref _trackFrames);

    /// <summary>
    /// True while the camera holds a subject <b>and</b> still sends samples for it. The staleness test
    /// matters: when tracking ends the camera simply stops sending <c>0x85</c> frames, so the last
    /// sample keeps saying "active" forever - without the timestamp check the lamp would never go out.
    /// </summary>
    public bool IsTracking
    {
        get
        {
            var d = Volatile.Read(ref _lastTrack);
            if (d is null || !d.IsTracking) return false;
            return Environment.TickCount64 - Volatile.Read(ref _lastTrackTick) < TrackStaleMs;
        }
    }

    /// <summary>No <c>0x85</c> sample for this long = tracking is over (the camera sends ~30/s).</summary>
    private const long TrackStaleMs = 1000;

    /// <summary>
    /// Turn deep tracking on - the app's counterpart to a single joystick press at the camera.
    /// <para>
    /// <b>Measured:</b> <c>cmd 246 START_TRACK_AUTO_DETECT</c> with an <b>empty</b> body is what a single
    /// joystick press sends, and it is enough on its own - the camera goes <c>End</c> -> <c>Active</c> and
    /// starts sending <c>0x85</c> frames within ~1 s (rect x=0.45 y=0.23 w=0.13 h=0.31 on a person).
    /// <c>cmd 230 OPEN_TRACKING</c> is <b>not</b> needed; it was tried as a fallback and removed, because a
    /// second command that does something else when the first one merely found no subject is a risk, not a
    /// safety net. The <c>code=200</c> acknowledgement says nothing - the stream decides, so this waits for
    /// a <c>0x85</c> frame and reports what really happened.
    /// </para>
    /// </summary>
    public async Task<bool> StartDeepTrackAsync(TimeSpan? timeout = null)
    {
        var window = timeout ?? TimeSpan.FromSeconds(4);
        if (!await TrySendAsync(LunaTracking.StartTrackAutoDetect, Array.Empty<byte>(), TimeSpan.FromSeconds(2)))
            return false;
        return await WaitForTrackStartAsync(window);
    }

    /// <summary>Turn deep tracking off: <c>cmd 231 CLOSE_TRACKING</c>, then <c>cmd 238 CANCEL_TRACKING</c>
    /// if the stream keeps reporting an active track.</summary>
    public async Task<bool> StopDeepTrackAsync(TimeSpan? timeout = null)
    {
        var window = timeout ?? TimeSpan.FromSeconds(3);
        if (await TrySendAsync(LunaTracking.CloseTracking, Array.Empty<byte>(), TimeSpan.FromSeconds(2))
            && await WaitForTrackStopAsync(window)) return true;

        if (await TrySendAsync(LunaTracking.CancelTracking, Array.Empty<byte>(), TimeSpan.FromSeconds(2))
            && await WaitForTrackStopAsync(window)) return true;

        return false;
    }

    // ---- Bildkomposition (cmd 244/245) und Gimbal-Stick (cmd 226 MOVE) -------

    /// <summary>
    /// Set the camera's <b>own</b> composition point (<c>cmd 244 SET_PRESET_COMPOSITION</c>): the
    /// rectangle the subject should sit in, normalised <c>0..1</c> with <paramref name="x"/> and
    /// <paramref name="y"/> as the <b>top-left corner</b>.
    /// </summary>
    /// <remarks>
    /// Das ist die Stelle, an der die neun festen Positionen der App sitzen. Die Kamera haelt den
    /// Punkt danach mit ihrer <b>eigenen</b> Regelschleife - deshalb darf hier nichts nachgeregelt
    /// werden: Kamera-Tracking und ein zweiter Regler von aussen kaempfen auf derselben Achse, und das
    /// Bild wackelt (gemessen am Geraet, 07.12.2026). Rueckgabe ist das Rechteck, das die Kamera
    /// zurueckmeldet; <c>code=200</c> allein ist kein Nachweis.
    /// </remarks>
    /// <remarks>
    /// <b>Kein Ruecklesen per <c>cmd 245</c> nach dem Setzen.</b> Die App benutzt <c>245</c> nur, um
    /// beim Oeffnen ihres Framing-Rasters den <b>aktuellen</b> Punkt anzuzeigen
    /// (<c>OpenInstaCine/docs/research/luna-official-fw1115-capture.md</c>); zum Setzen braucht sie es
    /// nicht, und wir auch nicht. Ein Ruecklesen hat hier nichts zu suchen - es waere ein zweiter
    /// Befehl an dieselbe Regelung, und gemessen hat der Dienst nach einem <c>245</c> eine andere
    /// Stelle gemeldet als die gesetzte. Die Stelle wird <b>gesetzt</b>, nicht abgefragt.
    /// </remarks>
    /// <remarks>
    /// <b>Die Kamera meldet die Komposition nicht zurueck.</b> Auf <c>244</c> antwortet sie mit
    /// <c>code=200</c> <b>ohne</b> Rechteck; eine Meldung <c>8318 PRESET_COMPOSITION</c> kam im
    /// gesamten Mitschnitt der Sitzung vom 07.12.2026 kein einziges Mal (Messung am Geraet). Der
    /// Rueckgabewert ist deshalb <b>die gesetzte Stelle selbst</b>, sobald die Kamera den Befehl
    /// quittiert hat - <c>null</c> heisst &bdquo;keine Quittung&ldquo;. Ob die Kamera die Stelle
    /// <b>haelt</b>, zeigt danach nur das Bild: sie richtet neu aus, und das ist im
    /// <c>0x85</c>-Rechteck der Statusmeldung zu sehen (die Oberflaeche prueft das und schreibt es
    /// hin; hier wird es nicht behauptet).
    /// </remarks>
    public async Task<LunaTracking.TrackRect?> SetCompositionAsync(
        double x, double y, double width, double height, TimeSpan? timeout = null)
    {
        var t = timeout ?? TimeSpan.FromSeconds(2);
        var body = LunaTracking.CompositionBody(x, y, width, height,
                                                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
        var reply = await SendRawAsync(LunaTracking.SetPresetComposition, body, t);
        if (reply is null) return null;                                  // keine Quittung
        if (LunaTracking.TryParseComposition(reply, out var rect)) return rect; // falls doch ein Rechteck kommt

        // Quittung ohne Rechteck - der gemessene Normalfall. Die gesetzte Stelle ist damit an die
        // Kamera gegangen; mehr weiss der Befehl selbst nicht zu sagen.
        return new LunaTracking.TrackRect((float)x, (float)y, (float)width, (float)height);
    }

    /// <summary>Read the composition point back (<c>cmd 245 GET_PRESET_COMPOSITION</c>). Null when the
    /// camera does not answer or the answer carries no rectangle.</summary>
    /// <remarks>
    /// <b>Achtung, 245 ist kein reines Lesen.</b> Die Kamera setzt die Komposition dabei auf ihre
    /// Voreinstellung (Mitte) zurueck und hebt eine zuvor per <c>244</c> gesetzte Position wieder auf
    /// (gemessen am Geraet, 07.12.2026). Nie als Rueckles-Schritt hinter ein <c>244</c> haengen - nur
    /// aufrufen, wenn die Voreinstellung ausdruecklich gewuenscht ist.
    /// </remarks>
    public async Task<LunaTracking.TrackRect?> GetCompositionAsync(TimeSpan? timeout = null)
    {
        var reply = await SendRawAsync(LunaTracking.GetPresetComposition, Array.Empty<byte>(),
                                       timeout ?? TimeSpan.FromSeconds(2));
        return reply is not null && LunaTracking.TryParseComposition(reply, out var rect) ? rect : null;
    }

    /// <summary>
    /// Push the gimbal stick (<c>cmd 226 MOVE</c> with <c>VirtualRC</c>): a <b>rate</b> command, both
    /// axes in <c>±99</c>, positive = right / up. Fire and forget on purpose - the app sends these
    /// continuously while the finger is down and never waits for an answer; a stick packet that needs
    /// an acknowledgement would stall the loop that keeps the motion smooth.
    /// </summary>
    public Task<bool> SetStickAsync(int upDown, int leftRight, TimeSpan? timeout = null)
        => TrySendAsync(LunaCommands.GimbalControl, LunaGimbal.StickBody(upDown, leftRight),
                        timeout ?? TimeSpan.FromMilliseconds(500), quiet: true);

    /// <summary>Release the stick (<c>{1: MOVE, 2: {}}</c>) - the head stops where it is.</summary>
    public Task<bool> ReleaseStickAsync(TimeSpan? timeout = null)
        => TrySendAsync(LunaCommands.GimbalControl, LunaGimbal.StickReleaseBody(),
                        timeout ?? TimeSpan.FromMilliseconds(500), quiet: true);

    // ---- file access on the card (cmd 13 / 38, Block B point 6) -------------

    /// <summary>
    /// List the media on the camera card (<c>GET_FILE_LIST</c>, cmd 13). Returns the page's
    /// entries together with the card's total count, or null when the camera does not answer.
    /// </summary>
    /// <remarks>
    /// Messt am 06.12.2026 (Kamera 1, echte Karte): die Antwort traegt <c>code=200</c> und unsere
    /// Message-ID mit gesetztem Antwortbit, also loest <see cref="SendRawAsync"/> sie auf. Der
    /// Rumpf hat die Pfade direkt in Feld 1 (78 Eintraege = 39 Aufnahmen, je <c>.mp4</c> +
    /// <c>.lrv</c>) und die Anzahl in Feld 2 - <b>kein</b> Feld 3.
    /// <para>
    /// Die Kamera laesst nur <b>einen</b> Steuerclient zu: fragt hier eine zweite Verbindung, wirft
    /// sie die laufende Live-Sitzung raus (gemessen). Deshalb geht der Clip-Browser ueber diesen
    /// Befehl durch die Sitzung des Dienstes statt selbst zur Kamera zu verbinden.
    /// </para>
    /// </remarks>
    public async Task<(List<LunaClipEntry> Entries, int Total)?> GetFileListAsync(
        LunaMediaType mediaType = LunaMediaType.Video,
        uint start = 0,
        uint limit = LunaFileList.DefaultPageSize,
        TimeSpan? timeout = null)
    {
        var body = LunaFileList.BuildGetFileListBody(mediaType, start, limit);
        var reply = await SendRawAsync(LunaCommands.GetFileList, body,
                                       timeout ?? TimeSpan.FromSeconds(5));
        if (reply is null || !LunaFileList.TryParseFileList(reply, out var entries, out var total)
            || entries is null)
            return null;
        return (entries, total);
    }

    /// <summary>
    /// File paths plus metadata (<c>GET_FILEINFO_LIST</c>, cmd 38) - the only source of date and
    /// duration. Null when the camera does not answer, and it is allowed to: at the measurement on
    /// 06.12.2026 this command stayed unanswered while cmd 13 served the list, so the browser shows
    /// the date from the camera's own file name instead.
    /// </summary>
    public async Task<List<LunaClipInfo>?> GetFileInfoListAsync(TimeSpan? timeout = null)
    {
        var body = LunaFileList.BuildGetFileInfoListBody();
        var reply = await SendRawAsync(LunaCommands.GetFileInfoList, body,
                                       timeout ?? TimeSpan.FromSeconds(5));
        if (reply is null || !LunaFileList.TryParseFileInfoList(reply, out var clips) || clips is null)
            return null;
        return clips;
    }

    /// <summary>Ask the camera for its tracking state (cmd 239). Null when it does not answer.</summary>
    public async Task<LunaTracking.TrackReport?> GetTrackReportAsync(TimeSpan? timeout = null)
    {
        var reply = await SendRawAsync(LunaTracking.GetPtzTrackState, Array.Empty<byte>(),
                                       timeout ?? TimeSpan.FromSeconds(2));
        return reply is not null && LunaTracking.TryParseReport(reply, out var report) ? report : null;
    }

    /// <summary>Wait for the first <c>0x85</c> frame after a start request.</summary>
    private async Task<bool> WaitForTrackStartAsync(TimeSpan window)
    {
        var until = DateTime.UtcNow + window;
        long start = Volatile.Read(ref _trackFrames);
        while (DateTime.UtcNow < until)
        {
            if (Volatile.Read(ref _trackFrames) > start) return true;
            try { await Task.Delay(200).ConfigureAwait(false); } catch { }
        }
        return false;
    }

    /// <summary>Wait until the camera stopped sending track samples (or reports a finished track).</summary>
    private async Task<bool> WaitForTrackStopAsync(TimeSpan window)
    {
        var until = DateTime.UtcNow + window;
        while (DateTime.UtcNow < until)
        {
            if (!IsTracking) return true;
            try { await Task.Delay(200).ConfigureAwait(false); } catch { }
        }
        return false;
    }

    /// <summary>
    /// Hexdarstellung fuer das Protokoll: die ganze Nachricht bis <paramref name="max"/> Byte, darueber
    /// gekuerzt <b>mit</b> Marker. Ein stilles Abschneiden hat schon einmal ein Byte verschluckt - die
    /// 65 Byte lange Bildseite stand als 64 Byte im Log und ausgerechnet das letzte Feld fehlte
    /// (gemessen 02.12.2026).
    /// </summary>
    private static string Hex(byte[] payload, int max = 512)
        => payload.Length <= max
            ? Convert.ToHexString(payload)
            : Convert.ToHexString(payload.AsSpan(0, max)) + $"...+{payload.Length - max}B";

    /// <summary>
    /// Akku, Speicherkarte und Temperatur aus den Meldungen der Kamera. Reine Auswertung ohne
    /// Eigeninitiative: was nicht lesbar oder unplausibel ist, wird verworfen und geloggt - ein
    /// misslungener Parse darf nie als "0 %" oder "0 °C" in der Oberflaeche landen.
    ///
    /// Feldnummern und Enum-Werte kommen aus dem APK-Dump (siehe <see cref="LunaTelemetry"/>).
    /// </summary>
    private void HandleTelemetry(LunaMessage m)
    {
        switch (m.Code)
        {
            case LunaTelemetry.NotificationBatteryUpdate:
            case LunaTelemetry.NotificationBatteryLow:
                if (LunaTelemetry.TryParseBattery(m.Payload, out var battery) && battery is not null)
                {
                    Volatile.Write(ref _lastBattery, battery);
                    var percent = battery.Percent is { } p ? $"{p} %" : "unbekannt";
                    Log?.Invoke($"camera battery {percent}" +
                                (battery.OnAdapter ? ", am Netz" : "") +
                                (battery.TemperatureC > 0 ? $", {battery.TemperatureC} °C" : "") +
                                $" ({m.Code})");
                    TelemetryChanged?.Invoke();
                }
                else
                {
                    Log?.Invoke($"battery notification {m.Code} not readable (body={Hex(m.Payload, 24)})");
                }
                break;

            case LunaTelemetry.NotificationStorageUpdate:
            case LunaTelemetry.NotificationStorageFull:
            case LunaTelemetry.CommandGetStorage: // Antwort auf cmd 166 (GetStorageResp)
                if (LunaTelemetry.TryParseStorage(m.Payload, out var storage) && storage is not null)
                {
                    Volatile.Write(ref _lastStorage, storage);
                    Volatile.Write(ref _lastStoragePollTick, Environment.TickCount64);
                    Log?.Invoke($"camera storage {storage.State}" +
                                (storage.SpaceKnown
                                    ? $", frei {Bytes(storage.FreeBytes)} von {Bytes(storage.TotalBytes)}"
                                    : ", ohne Platzangabe") +
                                $" ({m.Code})");
                    TelemetryChanged?.Invoke();
                }
                else
                {
                    // 8199 (STORAGE_FULL) kann einen leeren Rumpf haben - dann gibt es nichts zu lesen.
                    if (m.Payload.Length > 0)
                        Log?.Invoke($"storage notification {m.Code} not readable (body={Hex(m.Payload, 24)})");
                }
                break;

            case LunaTelemetry.NotificationStorageLocationChange:
                if (LunaTelemetry.TryParseLocationChange(m.Payload, out var location) && location is not null)
                {
                    Log?.Invoke($"camera storage location now {location} - reading the card state");
                    // Der Standortwechsel ist der Moment, in dem sich Fuellstand und Zustand
                    // wirklich geaendert haben - deshalb sofort nachlesen statt auf den Takt zu warten.
                    _ = Task.Run(async () =>
                    {
                        try { await QueryStorageAsync(); } catch { }
                    });
                }
                break;

            case LunaTelemetry.NotificationCamTemperature:
                if (LunaTelemetry.TryParseTemperature(m.Payload, out var temp) && temp is not null)
                {
                    Volatile.Write(ref _lastTemperature, temp);
                    Log?.Invoke($"camera temperature {temp.ValueC} °C ({temp.State}, {temp.Tag}) (8214)");
                    TelemetryChanged?.Invoke();
                }
                else
                {
                    Log?.Invoke($"temperature notification not readable (body={Hex(m.Payload, 24)})");
                }
                break;

            case LunaTelemetry.NotificationEncStorageRemain:
                if (LunaTelemetry.TryParseRemain(m.Payload, out var remain) && remain is not null)
                {
                    Volatile.Write(ref _lastRemain, remain);
                    TelemetryChanged?.Invoke();
                }
                break;
        }
    }

    /// <summary>Byte-Zahl kurz und lesbar fuer das Log (1,2 GB statt 1288490188).</summary>
    private static string Bytes(long value)
    {
        string[] units = { "B", "kB", "MB", "GB", "TB" };
        double v = value;
        int u = 0;
        while (v >= 1024 && u < units.Length - 1) { v /= 1024; u++; }
        return string.Create(System.Globalization.CultureInfo.InvariantCulture,
                             $"{v:0.#} {units[u]}");
    }

    private void HandleMessage(LunaMessage m)
    {
        // Resolve a pending request/response wait first (the camera echoes our message id),
        // then let subscribers see everything - the UI needs 8234 and 8302 as well.
        if (_pending.TryRemove(m.MessageId, out var pending)) pending.TrySetResult(m.Payload);
        Message?.Invoke(m);
        if (m.Code == LunaCommands.PhotographyOptionsChanged) // notification 8334
        {
            // The camera changed an option on its own (mode change -> zoom back to 1.0). Only react
            // when the body really carries zoom_scale: 8334 also fires for resolution and the like.
            bool seen = false;
            if (LunaPhotography.TryParseZoomScale(m.Payload, out var zoom))
            {
                Volatile.Write(ref _lastZoom, zoom);
                Log?.Invoke($"camera reports zoom {zoom:0.##}x (option changed)");
                seen = true;
            }
            if (LunaImageOptions.TryParse(m.Payload, out var image))
            {
                // The notification can name a single option, so its body is NOT the full page. Read the
                // page back instead of showing a fragment's defaults as the camera's values. The flag is
                // the "one read in flight" latch: the camera can send several of these in a burst.
                seen = true;
                if (Interlocked.Exchange(ref _imageSettingsStale, 1) == 0)
                {
                    // NICHT image.ExposureSummary() zeigen: der Body nennt oft nur die eine Option,
                    // die die Kamera geaendert hat, und die uebrigen Felder sind dann 0. Ein Fragment
                    // als Seite auszugeben liest sich im Log wie "Kamera meldet Auto", obwohl sie auf
                    // ISO-Vorrang steht (gemessen 02.12.2026) - das schickt die Fehlersuche in die
                    // falsche Richtung. Nur sagen, was wirklich dasteht: die genannten Optionen.
                    Log?.Invoke($"camera reports image option changed ({LunaImageOptions.DescribeTypes(m.Payload)}) " +
                                $"- page is being read back (body={Hex(m.Payload, 48)})");
                    _ = Task.Run(async () =>
                    {
                        try { await GetImageSettingsAsync().ConfigureAwait(false); }
                        catch (Exception ex) { Log?.Invoke($"reading image page back failed: {ex.Message}"); }
                        finally { Volatile.Write(ref _imageSettingsStale, 0); }
                    });
                }
            }
            if (!seen)
            {
                Log?.Invoke($"<- option changed, body {Hex(m.Payload, 32)}");
            }
        }
        else if (m.Code == LunaCommands.StreamInfo) // notification 8234
        {
            var w = ProtoVarint.GetField(m.Payload, 2);
            var h = ProtoVarint.GetField(m.Payload, 3);
            var f = ProtoVarint.GetField(m.Payload, 4);
            if (w.HasValue && h.HasValue)
            {
                StreamWidth = (int)w.Value; StreamHeight = (int)h.Value; StreamFps = (int)(f ?? 0);
                Log?.Invoke($"stream geometry: {StreamWidth}x{StreamHeight} @ {StreamFps}");
                StreamGeometry?.Invoke(StreamWidth, StreamHeight, StreamFps);

                // The live pipeline is up now - this is the first moment the gimbal accepts a
                // command. Home the head on its start pose (cmd 226 BACK_CENTER), once per live run.
                if ((_opt.WakeHeadOnStream || _opt.SendGimbalBackCenter)
                    && Interlocked.Exchange(ref _gimbalHomed, 1) == 0)
                {
                    long session = SessionNumber;
                    _ = Task.Run(async () =>
                    {
                        try { await Task.Delay(_opt.GimbalHomeDelayMs); } catch { }
                        if (LiveHeld || session != SessionNumber) return;
                        // Unfold first, then home. A fresh session starts parked; BACK_CENTER alone
                        // leaves the head folded (measured 2026-11-28).
                        if (_opt.WakeHeadOnStream)
                        {
                            try { await WakeHeadAsync(); } catch { }
                            try { await Task.Delay(400); } catch { }
                        }
                        if (LiveHeld || session != SessionNumber) return;
                        if (_opt.SendGimbalBackCenter)
                        {
                            try { await GimbalBackCenterAsync(); } catch { }
                        }
                    });
                }
            }
        }
        else if (m.Code is LunaTelemetry.NotificationBatteryUpdate
                      or LunaTelemetry.NotificationBatteryLow
                      or LunaTelemetry.NotificationStorageUpdate
                      or LunaTelemetry.NotificationStorageFull
                      or LunaTelemetry.NotificationCamTemperature
                      or LunaTelemetry.NotificationEncStorageRemain
                      or LunaTelemetry.NotificationStorageLocationChange
                      or LunaTelemetry.CommandGetStorage)
        {
            HandleTelemetry(m);
        }
        else if (m.Code == LunaCapture.CurrentCaptureStatus) // notification 8208
        {
            // Body is the bare CameraCaptureStatus (measured: 0801 1000 3800 on a record start), while the
            // cmd 15 reply wraps the same message - TryParseStatus accepts both.
            if (LunaCapture.TryParseStatus(m.Payload, out var status))
            {
                Volatile.Write(ref _lastCapture, status);
                Log?.Invoke($"recording: {status.Describe()} (8208)");
                CaptureChanged?.Invoke(status);
            }
        }
        else if (m.Code == LunaCapture.RecordStatus) // notification 8230
        {
            if (LunaCapture.TryParseRecordStatus(m.Payload, out var rec))
            {
                Log?.Invoke($"recording status {rec.State} mode={rec.CaptureMode} t={rec.TimeSeconds}s (8230)");
            }
        }
        else if (m.Code == LunaCapture.CaptureStopped) // notification 8201
        {
            var file = LunaCapture.TryParseStoppedFile(m.Payload);
            Log?.Invoke("recording stopped" + (file is null ? $" (8201, body={Hex(m.Payload, 64)})" : $": {file}"));
        }
        else if (m.Code == LunaTracking.PtzTrackStateReport) // notification 8315
        {
            if (LunaTracking.TryParseReport(m.Payload, out var report))
            {
                Log?.Invoke($"Tracking {report.State}" +
                            (report.State == PtzTrackState.End ? $" (reason {report.EndReason})" : "") +
                            (report.DetectCount > 0 ? $" - {report.DetectCount} target(s)" : ""));
            }
        }
        else if (m.Code == LunaTracking.PresetCompositionReport) // notification 8318
        {
            // Body ist NotifyPresetCompositionResp{1: rect}. Einmal loggen, nicht pro Frame: die
            // Kamera schickt die Komposition auch dann, wenn sie ihr eigenes Tracking nachfuehrt.
            if (LunaTracking.TryParseComposition(m.Payload, out var composition))
            {
                Volatile.Write(ref _lastComposition, composition);
                Log?.Invoke($"composition point {composition} (8318)");
                CompositionChanged?.Invoke(composition);
            }
            else
            {
                Log?.Invoke($"composition notification 8318 without a rectangle (body={Hex(m.Payload, 32)})");
            }
        }
        else if (m.Code == LunaCommands.ResponseOk && LunaCapture.TryParseStoppedFile(m.Payload) is { } stoppedFile)
        {
            // <b>Measured</b>: the camera names the finished file in its OWN message (a bare code=200
            // carrying {1:{1:uri}}), which can arrive next to - not inside - the cmd-5 reply, whose body
            // is sometimes empty. So take the name wherever it comes in: hand it to a pending stop, or
            // keep it when the recording was stopped at the camera itself.
            var waiter = Volatile.Read(ref _recordFileWait);
            if (waiter is null)
            {
                Volatile.Write(ref _lastRecordFile, stoppedFile);
                Log?.Invoke($"recording saved: {stoppedFile}");
            }
            else
            {
                waiter.TrySetResult(stoppedFile);
            }
        }
        else
        {
            Log?.Invoke($"<- msg code={m.Code} id=0x{m.RawMessageId:X8} len={m.Payload.Length}" +
                        (m.Payload.Length > 0 ? $" body={Hex(m.Payload)}" : ""));
        }
    }

    /// <summary>
    /// One <c>0x85</c> deep-track sample from the media stream. Logged only when the state or the
    /// presence of a subject box changes - the camera sends these 30 times a second while tracking,
    /// and a per-frame log line would bury everything else.
    /// </summary>
    private void HandleTrackFrame(ReadOnlySpan<byte> payload)
    {
        if (!LunaTracking.TryParseTrackData(payload, out var data)) return;

        var previous = Volatile.Read(ref _lastTrack);
        Volatile.Write(ref _lastTrack, data);
        Volatile.Write(ref _lastTrackTick, Environment.TickCount64);
        Interlocked.Increment(ref _trackFrames);
        TrackDataReceived?.Invoke(data);

        bool changed = previous is null
                       || previous.State != data.State
                       || (previous.Rect is null) != (data.Rect is null);
        if (changed)
            Log?.Invoke($"Tracking {data.Describe()} (0x85 #{Volatile.Read(ref _trackFrames)})");
    }

    private void DisposeClient()
    {
        try { _stream?.Dispose(); } catch { }
        try { _client?.Dispose(); } catch { }
        _stream = null; _client = null;
    }

    public async ValueTask DisposeAsync()
    {
        // Leave the camera in a defined state: live off, gimbal left where it is.
        // We deliberately do NOT send 118 {1:1} - that folds the head down again.
        try { await StopLiveOnExitAsync(); } catch { }
        DisposeClient();
    }
}
