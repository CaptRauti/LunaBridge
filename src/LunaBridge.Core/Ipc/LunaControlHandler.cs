using System.Globalization;
using LunaBridge.Core.Link;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Ipc;

/// <summary>
/// Maps control-pipe requests onto one live <see cref="CameraLink"/>.
/// </summary>
/// <remarks>
/// Lives in Core rather than in the service's <c>Program.cs</c> so the mapping is unit-testable and
/// the console host stays a wiring file. Every command that needs the camera checks
/// <see cref="CameraLink.IsConnected"/> first, so a dead link answers <c>Ok = false</c> instead of
/// surfacing as an exception in the UI.
/// </remarks>
public sealed class LunaControlHandler
{
    private readonly CameraLink _link;
    private readonly Func<LunaStatus> _status;
    private readonly Action<string>? _log;

    // ---- Instant-Replay-Puffer (Block C, Punkt 8) ---------------------------
    // Der Puffer gehoert dem Dienst, weil nur er die Access Units der Kamera sieht. Der Handler haelt
    // ihn nur, um save-replay zu bedienen und den Zustand in den Status zu mischen. Ohne Puffer
    // (--replay-seconds 0) bleibt _replay null und der Befehl antwortet ehrlich mit einem Fehler.
    private readonly Replay.ReplayBuffer? _replay;
    private readonly Func<string>? _replayDirectory;
    private readonly Func<Replay.ReplayClip, string, CancellationToken, Task<string>> _writeClip;

    /// <summary>Pfad des zuletzt geschriebenen Clips, null solange keiner gespeichert wurde. volatile,
    /// weil der Status von einem anderen Thread gelesen wird als der Schreibvorgang laeuft.</summary>
    private volatile string? _lastClipPath;

    /// <summary>Fehler des letzten Speichervorgangs, null wenn er lief.</summary>
    private volatile string? _lastReplayError;

    /// <summary>
    /// The lens the last <c>set-zoom</c> came from - wide until one arrives. The status reports the
    /// camera's own zoom in <i>display</i> units and only this handler knows which lens the operator
    /// fitted, so <c>LunaBridgeEngine</c> asks here. volatile because the control pipe answers on its
    /// own thread while a slider drag sets this from another.
    /// </summary>
    private volatile string _lensId = LunaPhotography.WideZoom.Id;

    /// <inheritdoc cref="_lensId"/>
    public string LensId => _lensId;

    public LunaControlHandler(CameraLink link, Func<LunaStatus> status, Action<string>? log = null)
    {
        _link = link;
        _status = status;
        _log = log;
        _writeClip = (clip, dir, ct) => Replay.ReplayClipWriter.SaveAsync(clip, dir, null, "ffmpeg", ct);
    }

    /// <summary>
    /// Wie oben, aber mit Instant-Replay-Puffer (Block C, Punkt 8).
    /// </summary>
    /// <param name="replay">Der Puffer des Dienstes. Null = kein Puffer, <c>save-replay</c> antwortet
    /// dann mit einem Fehler statt zu luegen.</param>
    /// <param name="replayDirectory">Wohin Clips geschrieben werden. Null = <c>Clips</c> neben der
    /// Dienst-EXE.</param>
    /// <param name="writeClip">Schreibt einen Clip und liefert den Pfad. Tests setzen hier eine eigene
    /// Funktion ein, damit kein ffmpeg laufen muss; im Dienst ist es der Remuxer.</param>
    public LunaControlHandler(
        CameraLink link,
        Func<LunaStatus> status,
        Replay.ReplayBuffer? replay,
        Func<string>? replayDirectory = null,
        Func<Replay.ReplayClip, string, CancellationToken, Task<string>>? writeClip = null,
        Action<string>? log = null)
        : this(link, status, log)
    {
        _replay = replay;
        _replayDirectory = replayDirectory;
        _writeClip = writeClip
            ?? ((clip, dir, ct) => Replay.ReplayClipWriter.SaveAsync(clip, dir, null, "ffmpeg", ct));
    }

    /// <summary>Zustand des Replay-Puffers fuer den Status, oder null ohne Puffer.</summary>
    public LunaReplayState? ReplayState => _replay is null
        ? null
        : new LunaReplayState(
            WindowSeconds: (int)Math.Round(_replay.Window.TotalSeconds),
            BufferedSeconds: _replay.Span.TotalSeconds,
            BufferedBytes: _replay.Bytes,
            Units: _replay.AddedCount,
            LastClip: _lastClipPath,
            LastError: _lastReplayError);

    /// <summary>Handle one request and log the round trip. Never throws for a bad request.</summary>
    public async Task<LunaResponse> HandleAsync(LunaRequest request)
    {
        // Ein Stick-Befehl der Pendelfahrt kommt 25-mal je Sekunde. Er wird deshalb nicht mitgeschrieben
        // — ausser er geht schief: dann ist die Zeile das Wichtigste im Protokoll.
        var quiet = request.Quiet == true;

        if (!quiet) _log?.Invoke($"[ctl ] <- {Describe(request)}");

        var response = await DispatchAsync(request);

        if (!quiet || !response.Ok)
        {
            _log?.Invoke($"[ctl ] -> {request.Command}: {(response.Ok ? "ok" : "fehlgeschlagen")}" +
                         (response.Detail is null ? "" : $" — {response.Detail}") +
                         (response.Error is null ? "" : $" ({response.Error})"));
        }

        return response;
    }

    private Task<LunaResponse> DispatchAsync(LunaRequest request) => request.Command switch
    {
        LunaControlCommands.Status => Task.FromResult(new LunaResponse(true, Status: _status())),

        LunaControlCommands.SetAngle => SetAngleAsync(request),
        LunaControlCommands.GetAngle => GetAngleAsync(),
        LunaControlCommands.SetZoom => SetZoomAsync(request),
        LunaControlCommands.SetImage => SetImageAsync(request),
        LunaControlCommands.GetImage => GetImageAsync(),
        LunaControlCommands.Inject => InjectAsync(request),

        LunaControlCommands.StartRecord => StartRecordAsync(request),
        LunaControlCommands.StopRecord => StopRecordAsync(request),
        LunaControlCommands.GetRecord => GetRecordAsync(),
        LunaControlCommands.StartTrack => StartTrackAsync(request),
        LunaControlCommands.StopTrack => StopTrackAsync(request),
        LunaControlCommands.GetTrack => GetTrackAsync(),
        LunaControlCommands.SetComposition => SetCompositionAsync(request),
        LunaControlCommands.GetComposition => GetCompositionAsync(),
        LunaControlCommands.SetStick => SetStickAsync(request),

        LunaControlCommands.ListClips => ListClipsAsync(),
        LunaControlCommands.SaveReplay => SaveReplayAsync(request),

        LunaControlCommands.BackCenter => Ack(_link.GimbalBackCenterAsync(), "head centered"),
        LunaControlCommands.WakeHead => Ack(_link.WakeHeadAsync(), "head woken"),
        LunaControlCommands.AcquireLive => Ack(_link.AcquireLiveAsync(), "live requested"),
        LunaControlCommands.ReleasePreview => Ack(_link.ReleaseForCameraPreviewAsync(), "preview released"),
        LunaControlCommands.RestartLive => Ack(_link.RestartLiveAsync(), "live requested again"),
        LunaControlCommands.StopLive => Ack(_link.StopLiveAsync(), "live stopped"),

        _ => Task.FromResult(new LunaResponse(false, $"unknown command '{request.Command}'")),
    };

    // ---- Clip-Browser von der Speicherkarte (Block B, Punkt 6) --------------

    /// <summary>
    /// Listet die Aufnahmen, die auf der Kamera-Speicherkarte liegen. Der Dienst holt die Liste in
    /// <b>seiner eigenen</b> Sitzung: die Kamera laesst genau einen Steuerclient zu, eine zweite
    /// Verbindung wuerde den laufenden Stream verwerfen (am 06.12.2026 gemessen). Datum und Dauer
    /// kann nur cmd 38 liefern; antwortet die Kamera darauf nicht (so gemessen), steht das Datum aus
    /// dem Dateinamen der Kamera da und die Dauer bleibt offen - erfunden wird hier nichts.
    /// </summary>
    private async Task<LunaResponse> ListClipsAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        var listed = await _link.GetFileListAsync();
        if (listed is null)
            return new LunaResponse(false, "die Kamera hat die Dateiliste (cmd 13) nicht beantwortet");

        // cmd 38 darf schweigen - dann fehlen Datum und Dauer, die Dateien selbst sind trotzdem da.
        var metadata = await _link.GetFileInfoListAsync();
        var recordings = LunaClipFiles.GroupRecordings(listed.Value.Entries, metadata);

        var detail = $"{recordings.Count} Aufnahmen auf der Karte";
        if (listed.Value.Total > recordings.Count)
            detail += $" (die Kamera meldet {listed.Value.Total} Dateien)";
        detail += metadata is null
            ? " — ohne Datum/Dauer von der Kamera (cmd 38 schwieg), Datum aus dem Dateinamen"
            : $" — mit Datum/Dauer von der Kamera ({metadata.Count} Eintraege)";

        return new LunaResponse(true, Clips: recordings, ClipTotal: listed.Value.Total, Detail: detail);
    }

    // ---- Instant-Replay-Puffer (Block C, Punkt 8) ---------------------------

    /// <summary>
    /// Schreibt den Pufferinhalt als Clip auf die Platte. Der Puffer wird dabei <b>nicht</b> geleert:
    /// zwei Replays hintereinander sind ein normaler Handgriff, das zweite darf nicht leer ausgehen.
    /// Der Clip beginnt immer an einem Keyframe (siehe <see cref="Replay.ReplayBuffer.Take"/>) und
    /// wird nur neu verpackt, nicht neu kodiert.
    /// </summary>
    private async Task<LunaResponse> SaveReplayAsync(LunaRequest request)
    {
        if (_replay is null)
            return new LunaResponse(false,
                "der Dienst laeuft ohne Instant-Replay-Puffer (Start mit --replay-seconds <Sekunden>)");

        var clip = _replay.Take(request.Seconds);
        if (clip.IsEmpty)
        {
            _lastReplayError = "der Puffer ist leer";
            return new LunaResponse(false,
                "der Puffer ist noch leer — er fuellt sich, waehrend die Kamera laeuft",
                Replay: ReplayState);
        }

        string directory = request.Directory
                           ?? _replayDirectory?.Invoke()
                           ?? System.IO.Path.Combine(AppContext.BaseDirectory, "Clips");

        try
        {
            // Einen Clip zu schreiben ist ein Dateivorgang von Sekundenbruchteilen: weder das Netz noch
            // die Kamera sind beteiligt, deshalb darf hier auch mal kurz gewartet werden.
            string path = await _writeClip(clip, directory, CancellationToken.None);
            _lastClipPath = path;
            _lastReplayError = null;
            return new LunaResponse(true, Detail: $"{path} ({clip.Describe()})", Replay: ReplayState);
        }
        catch (Exception ex)
        {
            _lastReplayError = ex.Message;
            return new LunaResponse(false, $"Clip konnte nicht geschrieben werden: {ex.Message}",
                                    Replay: ReplayState);
        }
    }

    private async Task<LunaResponse> SetAngleAsync(LunaRequest request)
    {
        if (request.Roll is null || request.Pitch is null || request.Yaw is null)
            return new LunaResponse(false, "set-angle needs roll, pitch and yaw");
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        bool accepted = await _link.SetGimbalAngleAsync(request.Roll.Value, request.Pitch.Value, request.Yaw.Value);
        if (!accepted)
            return new LunaResponse(false, "camera did not accept the angle");

        // code=200 means "accepted", not "moved" - the read-back is the evidence (see LunaGimbal).
        // A sleeping head ignores SET_ANGLE and still reads 0.000, so report what actually came back.
        var angle = await _link.GetGimbalAngleAsync();
        return angle is { } a
            ? new LunaResponse(true, Roll: a.Roll, Pitch: a.Pitch, Yaw: a.Yaw,
                               Detail: $"set, read back: {a}")
            : new LunaResponse(true, Roll: request.Roll, Pitch: request.Pitch, Yaw: request.Yaw,
                               Detail: "set (read back without a reply - head possibly in standby)");
    }

    private async Task<LunaResponse> GetAngleAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        var angle = await _link.GetGimbalAngleAsync();
        return angle is { } a
            ? new LunaResponse(true, Roll: a.Roll, Pitch: a.Pitch, Yaw: a.Yaw, Detail: a.ToString())
            : new LunaResponse(false, "no angle reply from the camera");
    }

    /// <summary>
    /// Zoom is the one control where the camera's own limit is a hard wall instead of a clamp: values
    /// outside 1x..15x are <b>ignored</b> (measured on the device), so an out-of-range request is
    /// refused here with the range in the message rather than sent and silently dropped.
    /// <para>
    /// The request carries <i>display</i> units (what the operator sees on the slider), the wire carries
    /// the camera's own scale: with the 1.5x tele lens 22.5x on the slider is camera 15.0x. Everything
    /// sent is divided by the lens' magnification and everything read back is multiplied by it, so the
    /// whole window the operator can reach is also one the camera accepts.
    /// </para>
    /// </summary>
    private async Task<LunaResponse> SetZoomAsync(LunaRequest request)
    {
        if (request.Zoom is not { } zoom)
            return new LunaResponse(false, "set-zoom needs zoom");
        var lens = LunaPhotography.ZoomFor(request.Lens);
        if (!LunaPhotography.IsZoomInRange(zoom, lens.Id))
            return new LunaResponse(false,
                $"zoom {zoom:0.##}x is outside {lens.Min:0.#}-{lens.Max:0.#}x " +
                $"({lens.Id} lens range; the tele lens shifts the whole window)");
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        _lensId = lens.Id;

        // Display units -> camera units. Without this the top of the tele window went out as 18.0x /
        // 22.5x, the camera ignored it (it only accepts up to 15.0x) and stayed where it was while the
        // SET was still answered Ok - the slider looked dead above camera 15.0x.
        double cameraZoom = LunaPhotography.ToCameraZoom(zoom, lens.Id);

        // While the slider is being dragged only the SET is sent: the read-back costs ~0.4 s and the
        // operator feels that as lag. The value on release is verified completely.
        bool live = request.Live == true;
        bool ok = await _link.SetZoomAsync(cameraZoom, readBack: !live);
        if (!ok)
            return new LunaResponse(false, $"camera did not accept zoom {zoom:0.##}x (type 53 missing from the reply)");

        double read = LunaPhotography.ToDisplayZoom(_link.LastZoom, lens.Id);
        string detail = live || double.IsNaN(read)
            ? $"zoom {zoom:0.##}x set"
            : $"zoom {zoom:0.##}x set, camera reports {read:0.##}x";
        return new LunaResponse(true, Zoom: zoom, Detail: detail);
    }

    /// <summary>
    /// Apply the whole image settings page - exposure program (Auto/ISO priority/shutter priority/Manual),
    /// ISO, shutter, EV, white balance, filter, colour, sharpness, AF and metering.
    /// </summary>
    /// <remarks>
    /// The page travels as a unit, so a single field cannot be changed on its own: the UI keeps a copy,
    /// changes one field and sends the whole page back. <c>new ImageSettings()</c> is Auto.
    /// <para>
    /// Two traps are handled here rather than in the UI. The ISO ceiling (option 24) must be left out of
    /// a manual SET that carries an ISO, or the camera quietly turns program 3 into program 2 and drops
    /// the ISO - <see cref="LunaImageOptions.SetBody"/> does that. And the values are checked against the
    /// measured lists, because the camera stores unknown ones without complaining.
    /// </para>
    /// </remarks>
    private async Task<LunaResponse> SetImageAsync(LunaRequest request)
    {
        if (request.Image is not { } image)
            return new LunaResponse(false, "set-image needs image");
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        if (!LunaImageOptions.Validate(image, out string problem))
            return new LunaResponse(false, problem);

        // Slider drag: only the SET, no read-back (see set-zoom for the same trade).
        bool live = request.Live == true;
        if (!await _link.SetImageSettingsAsync(image, readBack: !live))
            return new LunaResponse(false,
                $"camera did not accept the image settings ({image.ExposureSummary()})");

        var read = _link.LastImageSettings;
        string detail = read is null || live
            ? $"image: {image.ExposureSummary()}"
            : $"image set, camera reports: {read.ExposureSummary()}";

        // Beim Live-SET (Reglerziehen) darf die Antwort NICHT den zuletzt gelesenen Stand
        // zurueckgeben: der ist aelter als die Geste, und die Oberflaeche schreibt ihn sofort in
        // die Regler zurueck - der Wert springt mitten im Ziehen auf den letzten bestaetigten
        // Stand (gemessen 02.12.2026: EV +2.3/+2.7/+3.7 gesendet, Rueckmeldung jeweils +1.7, beim
        // Loslassen wurde +1.7 uebernommen). Beim Live-SET gehoert der Regler dem Bediener, also
        // keine Bildseite mitliefern; die naechste Nicht-Live-Ruecklesung setzt den Stand.
        return new LunaResponse(true, Image: live ? null : read ?? image, Detail: detail);
    }

    /// <summary>Read the image settings page from the camera (cmd 10) - what the UI shows in the panel.</summary>
    private async Task<LunaResponse> GetImageAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        var page = await _link.GetImageSettingsAsync();
        return page is null
            ? new LunaResponse(false, "no image page received from the camera")
            : new LunaResponse(true, Image: page, Detail: $"image: {page.ExposureSummary()}");
    }

    // ---- recording (cmd 4 / 5 / 15) ----------------------------------------

    /// <summary>
    /// Start a recording on the camera while the stream keeps running. The verdict is the camera's own
    /// read-back (<see cref="CameraLink.LastCaptureStatus"/>), never the <c>code=200</c>: an accepted
    /// command is not a running recording.
    /// </summary>
    private async Task<LunaResponse> StartRecordAsync(LunaRequest request)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        var mode = CaptureModeFor(request.Mode, out string? modeError);
        if (modeError is not null)
            return new LunaResponse(false, modeError);

        bool ok = await _link.StartCaptureAsync(mode);
        var snapshot = CaptureSnapshot();
        return ok
            ? new LunaResponse(true, Capture: snapshot, Detail: $"recording running ({snapshot?.Text})")
            : new LunaResponse(false,
                $"camera did not start the recording (message: {snapshot?.Text ?? "no reply"})",
                Capture: snapshot);
    }

    /// <summary>
    /// Stop the recording. The camera answers with the file it wrote - that string is the evidence a
    /// recording really happened, and it goes into <see cref="LunaResponse.Detail"/>.
    /// </summary>
    private async Task<LunaResponse> StopRecordAsync(LunaRequest request)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        var mode = CaptureModeFor(request.Mode, out string? modeError);
        if (modeError is not null)
            return new LunaResponse(false, modeError);

        bool ok = await _link.StopCaptureAsync(mode);
        var snapshot = CaptureSnapshot();
        string file = _link.LastRecordFile is { } f ? $" saved: {f}" : "";
        return ok
            ? new LunaResponse(true, Capture: snapshot, Detail: $"recording stopped.{file}")
            : new LunaResponse(false,
                $"camera still reports an active recording ({snapshot?.Text ?? "no reply"})",
                Capture: snapshot);
    }

    private async Task<LunaResponse> GetRecordAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        var status = await _link.GetCaptureStatusAsync();
        var snapshot = CaptureSnapshot();
        return status is null
            ? new LunaResponse(false, "no recording feedback from the camera", Capture: snapshot)
            : new LunaResponse(true, Capture: snapshot, Detail: snapshot?.Text);
    }

    // ---- deep tracking (cmd 246 / 230 / 231 / 239) -------------------------

    /// <summary>
    /// Turn deep tracking on. The camera's acknowledgement says nothing here - tracking is visible in
    /// the <c>0x85</c> stream samples, so the answer is built from those
    /// (<see cref="CameraLink.IsTracking"/>).
    /// </summary>
    private async Task<LunaResponse> StartTrackAsync(LunaRequest request)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        bool ok = await _link.StartDeepTrackAsync();
        var snapshot = TrackSnapshot();
        return ok
            ? new LunaResponse(true, Track: snapshot, Detail: $"tracking running ({snapshot?.Text})")
            : new LunaResponse(false,
                $"camera did not start tracking ({snapshot?.Text ?? "no frames"}) - " +
                "see the service log for which command was sent", Track: snapshot);
    }

    private async Task<LunaResponse> StopTrackAsync(LunaRequest request)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        bool ok = await _link.StopDeepTrackAsync();
        var snapshot = TrackSnapshot();
        return ok
            ? new LunaResponse(true, Track: snapshot, Detail: "tracking stopped")
            : new LunaResponse(false, $"tracking still running ({snapshot?.Text})", Track: snapshot);
    }

    private async Task<LunaResponse> GetTrackAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        var report = await _link.GetTrackReportAsync();
        var snapshot = TrackSnapshot();
        string detail = report is null
            ? (snapshot?.Text ?? "no tracking reply from the camera")
            : $"{report.State}{(report.EndReason != TrackEndReason.Unknown ? $" (reason {report.EndReason})" : "")}" +
              (report.DetectCount > 0 ? $", {report.DetectCount} target(s)" : "");
        return new LunaResponse(true, Track: snapshot, Detail: detail);
    }

    /// <summary>
    /// Die Bildkomposition der Kamera setzen (<c>cmd 244</c>) - die Stelle, an der die Kamera die
    /// Person mit <b>ihrer eigenen</b> Regelschleife haelt. Genau das ersetzt das Nachregeln von
    /// aussen: zwei Regler auf derselben Achse kaempfen gegeneinander, und das Bild wackelt.
    /// </summary>
    /// <remarks>
    /// <c>x</c>/<c>y</c> sind der <b>Zielpunkt</b> - die Stelle, an der die <b>Mitte</b> der Person
    /// sitzen soll (gemessen, siehe <see cref="TrackingComposition"/>). Das Rechteck auf der Leitung
    /// baut <see cref="TrackingComposition.Rect"/> daraus: ein kleiner Marker um den Punkt, nicht die
    /// Personengroesse - mit der Personengroesse im Befehl bewegt die Kamera sich <b>nicht</b>
    /// (am Geraet gemessen am 07.12.2026). <c>w</c>/<c>h</c> aus der Anfrage werden nur noch
    /// weitergereicht, wenn sie ausdruecklich gesetzt sind; Vorgabe ist der Marker der App.
    /// <para>
    /// Die Kamera antwortet mit <c>code=200</c> ohne Rechteck und meldet die Komposition auch sonst
    /// nicht zurueck (gemessen: keine <c>8318</c>-Meldung). &bdquo;Ok&ldquo; heisst deshalb: der
    /// Befehl ist quittiert an die Kamera gegangen. Ob sie die Stelle <b>haelt</b>, sagt der Befehl
    /// nicht - das zeigt die Neuausrichtung im Bild, die die Oberflaeche selbst beobachtet.
    /// </para>
    /// </remarks>
    private async Task<LunaResponse> SetCompositionAsync(LunaRequest request)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        if (request.X is not { } x || request.Y is not { } y)
            return new LunaResponse(false, "set-composition needs x and y (0..1, the target point for the subject's centre)");
        if (x is < 0 or > 1 || y is < 0 or > 1)
            return new LunaResponse(false, string.Create(CultureInfo.InvariantCulture,
                $"set-composition x/y must be 0..1 (got x={x}, y={y})"));

        var markerWidth = request.W ?? TrackingComposition.MarkerWidth;
        var markerHeight = request.H ?? TrackingComposition.MarkerHeight;
        if (markerWidth is <= 0 or > 1 || markerHeight is <= 0 or > 1)
            return new LunaResponse(false, string.Create(CultureInfo.InvariantCulture,
                $"set-composition w/h must be 0..1 (got w={markerWidth}, h={markerHeight})"));

        var (rectX, rectY, width, height) = TrackingComposition.Rect(x, y, markerWidth, markerHeight);
        var rect = await _link.SetCompositionAsync(rectX, rectY, width, height);
        if (rect is null)
            return new LunaResponse(false,
                "the camera did not acknowledge the composition command (cmd 244); "
                + "see the service log for cmd 244");

        var state = LunaCompositionState.From(rect);
        string detail = $"set {TrackingComposition.Describe(x, y)}";
        return new LunaResponse(true, Composition: state, Detail: detail);
    }

    /// <summary>Die Bildkomposition zuruecklesen (<c>cmd 245</c>).</summary>
    private async Task<LunaResponse> GetCompositionAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        var rect = await _link.GetCompositionAsync();
        if (rect is null)
            return new LunaResponse(false, "camera did not report a composition point");

        var state = LunaCompositionState.From(rect);
        return new LunaResponse(true, Composition: state, Detail: $"composition {state.Text}");
    }

    /// <summary>
    /// Den virtuellen Stick druecken (<c>cmd 226 MOVE</c>): eine <b>Geschwindigkeits</b>vorgabe, keine
    /// Position - der Kopf faehrt, solange der Stick gedrueckt ist, und bleibt beim Loslassen stehen.
    /// </summary>
    /// <remarks>
    /// Bewusst ohne Rueckmeldung: die App schickt diese Pakete fortlaufend, waehrend der Finger unten
    /// ist. Ein Paket, das auf eine Antwort wartet, wuerde die Schleife anhalten, die die Fahrt
    /// fluessig macht - und ein Positionsbefehl pro Schritt ist genau das Ruckeln, das hier weg soll.
    /// </remarks>
    private async Task<LunaResponse> SetStickAsync(LunaRequest request)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        int upDown = Math.Clamp(request.UpDown ?? 0, -LunaGimbal.StickRange, LunaGimbal.StickRange);
        int leftRight = Math.Clamp(request.LeftRight ?? 0, -LunaGimbal.StickRange, LunaGimbal.StickRange);
        bool release = upDown == 0 && leftRight == 0;

        bool sent = release ? await _link.ReleaseStickAsync() : await _link.SetStickAsync(upDown, leftRight);
        return sent
            ? new LunaResponse(true, Detail: release
                ? "stick released"
                : $"stick up_down={upDown} left_right={leftRight}")
            : new LunaResponse(false, "stick packet not sent");
    }

    /// <summary>Die zuletzt gemeldete Bildkomposition, fuer den Status der Oberflaeche.</summary>
    public LunaCompositionState? CompositionState => _link.LastComposition is { } r
        ? LunaCompositionState.From(r)
        : null;

    /// <summary>The capture snapshot the UI shows, from the camera's last report.</summary>    /// <summary>The capture snapshot the UI shows, from the camera's last report.</summary>
    private LunaCaptureState? CaptureSnapshot() => _link.LastCaptureStatus is { } s
        ? new LunaCaptureState(s.IsCapturing, s.State.ToString(), s.CaptureTimeSeconds, _link.LastRecordFile)
        : null;

    /// <summary>The tracking snapshot the UI shows, from the last <c>0x85</c> sample. Raw numbers, not a
    /// formatted string - the preview draws its box straight from them.</summary>
    private LunaTrackState? TrackSnapshot() => new(
        _link.IsTracking,
        _link.LastTrackData?.State.ToString(),
        _link.LastTrackData?.Rect?.X,
        _link.LastTrackData?.Rect?.Y,
        _link.LastTrackData?.Rect?.Width,
        _link.LastTrackData?.Rect?.Height,
        _link.TrackFrames);

    /// <summary>
    /// The recording mode name to <see cref="CaptureMode"/>. Unknown names are refused here instead of
    /// being sent: the camera stores what it does not know without complaining (same lesson as zoom).
    /// </summary>
    private static CaptureMode CaptureModeFor(string? name, out string? error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(name)) return CaptureMode.Normal;
        if (Enum.TryParse<CaptureMode>(name, ignoreCase: true, out var mode) && mode != CaptureMode.Unknown)
            return mode;
        error = $"unknown recording mode '{name}' " +
                $"(known: {string.Join(", ", Enum.GetNames<CaptureMode>().Skip(1))})";
        return CaptureMode.Unknown;
    }

    private async Task<LunaResponse> InjectAsync(LunaRequest request)
    {
        if (request.Code is not { } code)
            return new LunaResponse(false, "inject needs a command code");
        if (code is < 0 or > ushort.MaxValue)
            return new LunaResponse(false, $"command code {code} is outside 0..65535");

        byte[] body;
        try { body = ParseHex(request.Body); }
        catch (FormatException ex) { return new LunaResponse(false, ex.Message); }

        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");

        var reply = await _link.SendRawAsync((ushort)code, body, TimeSpan.FromSeconds(3));
        return reply is null
            ? new LunaResponse(false, $"cmd {code}: no reply within 3s")
            : new LunaResponse(true,
                Detail: $"cmd {code} reply {reply.Length} B: {Convert.ToHexString(reply)}");
    }

    /// <summary>Wraps an action that needs the camera: null <c>Task</c> result = not connected.</summary>
    private async Task<LunaResponse> Ack(Task<bool> action, string okText)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "not connected to the camera");
        bool ok = await action;
        return ok
            ? new LunaResponse(true, Detail: okText)
            : new LunaResponse(false, $"{okText} — camera did not confirm");
    }

    /// <summary>Hex body, tolerant about separators ("0801", "08 01", "0x08,0x01").</summary>
    private static byte[] ParseHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return Array.Empty<byte>();
        var clean = hex.Replace("0x", "", StringComparison.OrdinalIgnoreCase)
                       .Replace(" ", "").Replace(",", "").Replace("-", "");
        if (clean.Length % 2 != 0)
            throw new FormatException($"hex body '{hex}' has an odd number of characters");
        try { return Convert.FromHexString(clean); }
        catch (FormatException) { throw new FormatException($"'{hex}' is not a valid hex body"); }
    }

    private static string Describe(LunaRequest request) => request.Command switch
    {
        LunaControlCommands.SetAngle =>
            $"set-angle roll={request.Roll} pitch={request.Pitch} yaw={request.Yaw}",
        LunaControlCommands.SetZoom =>
            $"set-zoom zoom={request.Zoom:0.##}{(request.Live == true ? " (live, without read back)" : "")}",
        LunaControlCommands.SetImage =>
            $"set-image {(request.Image?.ExposureSummary() ?? "(empty)")}" +
            $"{(request.Live == true ? " (live, without read back)" : "")}",
        LunaControlCommands.GetImage => "get-image",
        LunaControlCommands.StartRecord => $"start-record mode={request.Mode ?? "normal"}",
        LunaControlCommands.StopRecord => $"stop-record mode={request.Mode ?? "normal"}",
        LunaControlCommands.GetRecord => "get-record",
        LunaControlCommands.StartTrack => "start-track",
        LunaControlCommands.StopTrack => "stop-track",
        LunaControlCommands.GetTrack => "get-track",
        LunaControlCommands.Inject =>
            $"inject cmd={request.Code} body={request.Body ?? "(empty)"}",
        LunaControlCommands.SetComposition => string.Create(CultureInfo.InvariantCulture,
            $"set-composition x={request.X} y={request.Y} w={request.W} h={request.H}"),
        LunaControlCommands.GetComposition => "get-composition",
        LunaControlCommands.SetStick =>
            $"stick up_down={request.UpDown ?? 0} left_right={request.LeftRight ?? 0}",
        _ => request.Command,
    };
}
