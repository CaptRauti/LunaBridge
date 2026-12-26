using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Ipc;

/// <summary>Everything the WPF app can ask the running service to do.</summary>
public static class LunaControlCommands
{
    /// <summary>Pipe name the service listens on; the UI connects to the same one.</summary>
    public const string DefaultPipeName = "lunabridge-control";

    public const string Status = "status";
    public const string SetAngle = "set-angle";
    public const string GetAngle = "get-angle";
    public const string BackCenter = "back-center";
    public const string WakeHead = "wake-head";
    public const string AcquireLive = "acquire-live";
    public const string ReleasePreview = "release-preview";
    public const string RestartLive = "restart-live";
    public const string StopLive = "stop-live";

    /// <summary>
    /// Set the camera zoom (1x to 15x, measured). Uses <see cref="LunaRequest.Zoom"/> and, while a
    /// slider is being dragged, <see cref="LunaRequest.Live"/> = true to skip the read-back.
    /// </summary>
    public const string SetZoom = "set-zoom";

    /// <summary>
    /// Set the image settings page: exposure program (Auto/ISO priority/shutter priority/Manual), ISO,
    /// shutter, EV, white balance, filter, colour, sharpness, AF and metering. Uses
    /// <see cref="LunaRequest.Image"/>; <see cref="LunaRequest.Live"/> = true skips the read-back while
    /// a slider is being dragged.
    /// </summary>
    public const string SetImage = "set-image";

    /// <summary>Read the camera's image settings page back (cmd 10) and answer with <see cref="LunaResponse.Image"/>.</summary>
    public const string GetImage = "get-image";

    /// <summary>
    /// Start a recording on the camera while the live stream keeps running (cmd 4, measured to work).
    /// Uses <see cref="LunaRequest.Mode"/> (null = normal video). Answers with
    /// <see cref="LunaResponse.Capture"/> - the camera's own read-back, not the acknowledgement.
    /// </summary>
    public const string StartRecord = "start-record";

    /// <summary>
    /// Stop the running recording (cmd 5). The camera answers with the file it wrote
    /// (<c>/DCIM/Camera01/VID_....mp4</c>), which lands in <see cref="LunaResponse.Detail"/> and in
    /// <see cref="LunaCaptureState.File"/>.
    /// </summary>
    public const string StopRecord = "stop-record";

    /// <summary>Read the capture status back (cmd 15) - answers with <see cref="LunaResponse.Capture"/>.</summary>
    public const string GetRecord = "get-record";

    /// <summary>
    /// Turn the camera's deep tracking on - the app's counterpart to a single joystick press at the
    /// camera (<c>cmd 246</c>, measured to be enough on its own). Answers with
    /// <see cref="LunaResponse.Track"/>.
    /// </summary>
    public const string StartTrack = "start-track";

    /// <summary>Turn deep tracking off (cmd 231).</summary>
    public const string StopTrack = "stop-track";

    /// <summary>Ask the camera for its tracking state (cmd 239) - answers with <see cref="LunaResponse.Track"/>.</summary>

    /// <summary>
    /// Die Bildkomposition der Kamera setzen (<c>cmd 244 SET_PRESET_COMPOSITION</c>) - die Stelle,
    /// an der die Kamera die Person <b>mit ihrer eigenen Regelschleife</b> haelt. Das sind die neun
    /// festen Positionen der Insta360-App (Mitte, links, rechts und die sechs drumherum).
    /// <see cref="LunaRequest.X"/> / <see cref="LunaRequest.Y"/> sind der <b>Zielpunkt</b>: dort
    /// soll die <b>Mitte</b> des verfolgten Rechtecks sitzen (alle normalisiert <c>0..1</c>).
    /// <see cref="LunaRequest.W"/> / <see cref="LunaRequest.H"/> sind der kleine Marker, den der
    /// Befehl traegt; ohne Angabe der Marker der App. Antwortet mit
    /// <see cref="LunaResponse.Composition"/> - dem gesetzten Rechteck, sobald die Kamera den
    /// Befehl quittiert hat. <b>Die Kamera meldet die Komposition nicht zurueck</b> (gemessen
    /// 07.12.2026: <c>code=200</c> ohne Rechteck, keine <c>8318</c>-Meldung), deshalb heisst
    /// &bdquo;Ok&ldquo; hier &bdquo;der Befehl ist angekommen&ldquo; - ob die Stelle
    /// <b>gehalten</b> wird, zeigt die Neuausrichtung im Bild.
    /// </summary>
    public const string SetComposition = "set-composition";

    /// <summary>Die Bildkomposition zuruecklesen (<c>cmd 245</c>) - Antwort in <see cref="LunaResponse.Composition"/>.</summary>
    public const string GetComposition = "get-composition";

    /// <summary>
    /// Den Gimbal-Stick druecken (<c>cmd 226 MOVE</c> mit <c>VirtualRC</c>): eine <b>Geschwindigkeits</b>-
    /// vorgabe, keine Position. Nutzt <see cref="LunaRequest.UpDown"/> und
    /// <see cref="LunaRequest.LeftRight"/> in <c>-99..99</c> (positiv = rechts bzw. oben).
    /// Beide 0 = Stick loslassen, der Kopf bleibt stehen, wo er ist. Der Befehl wartet bewusst
    /// nicht auf eine Antwort: die App schickt ihn fortlaufend, waehrend der Finger unten ist.
    /// </summary>
    public const string SetStick = "stick";
    public const string GetTrack = "get-track";

    /// <summary>
    /// Reverse-engineering aid: send a raw command to the camera INSIDE the running session, so a
    /// candidate code can be tried without dropping the stream (and without blanking the camera's
    /// own display). Uses <see cref="LunaRequest.Code"/> and <see cref="LunaRequest.Body"/>.
    /// </summary>
    public const string Inject = "inject";

    /// <summary>
    /// Die Aufnahmen auf der Kamera-Speicherkarte auflisten (Block B, Punkt 6). Die Liste holt der
    /// Dienst <b>in seiner eigenen Sitzung</b> (cmd 13) — die Kamera laesst nur einen Steuerclient
    /// zu, eine zweite Verbindung wuerde den laufenden Stream verwerfen (gemessen am 06.12.2026).
    /// Antwortet mit <see cref="LunaResponse.Clips"/>.
    /// </summary>
    public const string ListClips = "list-clips";

    /// <summary>
    /// Den Instant-Replay-Puffer des Dienstes als Clip auf die Festplatte schreiben (Block C, Punkt 8).
    /// Der Puffer lebt im Dienst - er sieht die Access Units der Kamera -, deshalb geht der Befehl ueber
    /// den Kanal statt direkt auf die Platte. <see cref="LunaRequest.Seconds"/> waehlt die Laenge
    /// (null = das ganze Fenster), <see cref="LunaRequest.Body"/> ist ein optionaler Zielordner.
    /// Antwortet mit <see cref="LunaResponse.Replay"/>; der geschriebene Pfad steht in
    /// <see cref="LunaResponse.Detail"/>.
    /// </summary>
    public const string SaveReplay = "save-replay";
}

/// <summary>
/// One request line. <c>Command</c> is one of <see cref="LunaControlCommands"/>; the angle fields are
/// only read by <see cref="LunaControlCommands.SetAngle"/>, <c>Code</c>/<c>Body</c> only by
/// <see cref="LunaControlCommands.Inject"/> (<c>Body</c> is hex, spaces and commas allowed),
/// <c>Zoom</c>/<c>Live</c> only by <see cref="LunaControlCommands.SetZoom"/>.
/// </summary>
public sealed record LunaRequest(
    string Command,
    double? Roll = null,
    double? Pitch = null,
    double? Yaw = null,
    int? Code = null,
    string? Body = null,
    double? Zoom = null,
    /// <summary>Set-zoom only: true while the operator is still dragging - the service sends the value
    /// but skips the ~0.4 s read-back so the gesture stays responsive. Null/false = verify.</summary>
    bool? Live = null,
    /// <summary>Set-zoom only: which lens is fitted ("wide"/"tele"), because the tele lens shifts the
    /// whole zoom window (4.5x-22.5x instead of 1x-15x). Null = wide.</summary>
    string? Lens = null,
    /// <summary>Set-image only: the whole image settings page to apply. Null fields keep the model's
    /// defaults, so <c>new ImageSettings()</c> means "back to Auto".</summary>
    ImageSettings? Image = null,
    /// <summary>start-record / stop-record only: the camera's recording mode as a name
    /// ("normal", "timeshift", "hdr", ...). Null = <c>normal</c>, the plain video mode.</summary>
    string? Mode = null,
    /// <summary>save-replay only: how many seconds back the clip should reach. Null = the whole
    /// configured window. The service clamps it to what the buffer actually holds and always starts the
    /// clip at a keyframe.</summary>
    int? Seconds = null,
    /// <summary>list-clips / save-replay only: an explicit target folder. Null = the service's own
    /// default (the folder of its own executable, <c>Clips</c> beside it).</summary>
    string? Directory = null,
    /// <summary>set-composition only: linke obere Ecke des Zielrechtecks, normalisiert 0..1.
    /// <c>0</c> = links/oben, <c>1</c> = rechts/unten - dieselbe Einheit, in der die Kamera ihr
    /// eigenes <c>TrackRect</c> meldet (am Geraet gemessen).</summary>
    double? X = null,
    /// <summary>set-composition only: obere Kante des Zielrechtecks, normalisiert 0..1.</summary>
    double? Y = null,
    /// <summary>set-composition only: Breite des Zielrechtecks, normalisiert 0..1. Null = die zuletzt
    /// gemeldete Personengroesse, sonst der Vorgabewert.</summary>
    double? W = null,
    /// <summary>set-composition only: Hoehe des Zielrechtecks, normalisiert 0..1.</summary>
    double? H = null,
    /// <summary>stick only: Nickachse in <c>-99..99</c>, positiv = nach oben.</summary>
    int? UpDown = null,
    /// <summary>stick only: Gierachse in <c>-99..99</c>, positiv = nach rechts. Beide Achsen 0 = loslassen.</summary>
    int? LeftRight = null,
    /// <summary>
    /// stick only: keine Protokollzeilen im Dienst. Die Pendelfahrt legt 25 Stick-Befehle je Sekunde
    /// auf die Leitung; mit Protokoll waeren das 50 Zeilen je Sekunde, und das Protokoll ist zum Lesen
    /// da, nicht zum Zuschuetten. Fehler werden trotzdem gemeldet.
    /// </summary>
    bool? Quiet = null,
    Video.ColorProfile? Color = null);

/// <summary>
/// One response line. Either <c>Ok</c> with a payload (<c>Status</c> and/or an angle) or an error -
/// the client never gets an exception from the pipe, it gets <c>Ok = false</c> plus <c>Error</c>.
/// <c>Detail</c> carries the human-readable outcome of an action (e.g. the angle read back).
/// </summary>
public sealed record LunaResponse(
    bool Ok,
    string? Error = null,
    double? Roll = null,
    double? Pitch = null,
    double? Yaw = null,
    LunaStatus? Status = null,
    string? Detail = null,
    /// <summary>The zoom that was set, echoed back by <see cref="LunaControlCommands.SetZoom"/>.</summary>
    double? Zoom = null,
    /// <summary>The image settings page the camera reported (set-image read-back or get-image).</summary>
    ImageSettings? Image = null,
    /// <summary>Capture snapshot for start-record / stop-record / get-record.</summary>
    LunaCaptureState? Capture = null,
    /// <summary>Tracking snapshot for start-track / stop-track / get-track.</summary>
    LunaTrackState? Track = null,
    /// <summary>Bildkomposition fuer set-composition / get-composition: das Rechteck, das die Kamera
    /// zurueckmeldet.</summary>
    LunaCompositionState? Composition = null,
    /// <summary>
    /// Die Aufnahmen auf der Karte (Block B, Punkt 6) fuer den Clip-Browser, neueste zuerst. Die
    /// Dateigroesse steht bewusst nicht hier drin: sie kommt per HTTP-Kopf vom Dateidienst der
    /// Kamera, den der Client ohnehin fuer den Download benutzt (siehe <see cref="Protocol.LunaClipFiles"/>).
    /// </summary>
    IReadOnlyList<Protocol.LunaClipFiles.LunaRecording>? Clips = null,
    /// <summary>
    /// Anzahl der Mediendateien, die die Kamera auf der Karte meldet (die Liste kann kuerzer sein,
    /// weil eine Aufnahme aus zwei Dateien besteht). 0 heisst "nicht gemeldet".
    /// </summary>
    int? ClipTotal = null,
    /// <summary>Instant-Replay-Puffer (Block C, Punkt 8): Zustand nach einem save-replay und in jedem
    /// Status. Null von einem aelteren Dienst ohne Puffer.</summary>
    LunaReplayState? Replay = null);

/// <summary>
/// The camera's capture state as the UI needs it - built from <see cref="Link.CameraLink.LastCaptureStatus"/>.
/// </summary>
/// <param name="Capturing">The camera reports a running capture (<c>CaptureState != NotCapture</c>).</param>
/// <param name="State">The camera's own state name ("NORMAL_CAPTURE", "NOT_CAPTURE", ...).</param>
/// <param name="Seconds">Elapsed capture time the camera reports - the recording counter.</param>
/// <param name="File">File the last stop wrote ("/DCIM/Camera01/VID_....mp4"), null until one arrives.</param>
public sealed record LunaCaptureState(bool Capturing, string? State, uint Seconds, string? File)
{
    /// <summary>One line for the UI, e.g. <c>NORMAL_CAPTURE 12 s</c> or <c>bereit</c>.</summary>
    public string Text => Capturing ? $"{State} {Seconds} s" : "bereit";
}

/// <summary>
/// Instant-Replay-Puffer eines Dienstes (Block C, Punkt 8): wie viel gerade im Speicher liegt und was
/// der letzte Speichervorgang geschrieben hat.
/// </summary>
/// <param name="WindowSeconds">Das eingestellte Fenster (<c>--replay-seconds</c>).</param>
/// <param name="BufferedSeconds">Was der Puffer gerade wirklich haelt, aus den Kamera-Zeitstempeln.
/// Kann kuerzer sein als das Fenster - direkt nach dem Start ist er leer und fuellt sich erst.</param>
/// <param name="BufferedBytes">Bytes an Access Units im Speicher.</param>
/// <param name="Units">Access Units seit dem Start - der Beweis, dass der Puffer gefuettert wird.</param>
/// <param name="LastClip">Pfad des zuletzt geschriebenen Clips, null solange keiner gespeichert wurde.</param>
/// <param name="LastError">Fehler des letzten Speichervorgangs, null wenn er lief.</param>
public sealed record LunaReplayState(
    int WindowSeconds,
    double BufferedSeconds,
    long BufferedBytes,
    long Units,
    string? LastClip = null,
    string? LastError = null)
{
    /// <summary>One line for the UI, e.g. <c>28,4 s / 41,2 MB gepuffert</c>.</summary>
    public string Text =>
        $"{BufferedSeconds:0.0} s / {BufferedBytes / 1024.0 / 1024.0:0.0} MB gepuffert" +
        (WindowSeconds > 0 ? $" (Fenster {WindowSeconds} s)" : "");
}

/// <summary>
/// The camera's deep-tracking state as the UI needs it - built from the <c>0x85</c> stream samples
/// (<see cref="Link.CameraLink.LastTrackData"/>) and the camera's own report.
/// </summary>
/// <param name="Tracking">The camera holds a subject and still sends samples for it.</param>
/// <param name="State">The camera's own state name ("Active", "Detecting", "End", ...).</param>
/// <param name="X">Left edge of the tracked box, normalised 0..1 of the frame width (camera's own units).</param>
/// <param name="Y">Top edge, normalised 0..1 of the frame height.</param>
/// <param name="W">Width, normalised 0..1 - the preview draws the box straight from these.</param>
/// <param name="H">Height, normalised 0..1.</param>
/// <param name="Frames">Samples seen since the session started - the proof tracking really runs.</param>
public sealed record LunaTrackState(bool Tracking, string? State, double? X, double? Y, double? W, double? H,
                                   long Frames)
{
    /// <summary>True when the camera sent a subject box with its last sample.</summary>
    public bool HasBox => X is not null && Y is not null && W is not null && H is not null;

    /// <summary>One line for the UI, e.g. <c>Active x=0.45 y=0.23 w=0.13 h=0.31</c> or <c>aus</c>.
    /// Invariant culture on purpose: the numbers are read back by the preview's box overlay, and a
    /// German decimal comma in a machine-read field is a bug waiting to happen.</summary>
    public string Text => State is null
        ? (Frames > 0 ? $"{Frames} Frames" : "aus")
        : (HasBox
            ? string.Format(CultureInfo.InvariantCulture, "{0} x={1:0.00} y={2:0.00} w={3:0.00} h={4:0.00}",
                            State, X, Y, W, H)
            : State);
}

/// <summary>
/// Hardware-Telemetrie einer Kamera, wie sie die Oberflaeche braucht: Akku, Speicherkarte,
/// Temperatur. Alle Felder sind absichtlich nullable — die Kamera meldet nicht alles zu jeder
/// Zeit, und "unbekannt" ist etwas anderes als "0 %". Gefuellt wird das ausschliesslich aus den
/// eigenen Meldungen der Kamera (siehe <see cref="Protocol.LunaTelemetry"/>).
/// </summary>
public sealed record LunaTelemetryState(
    /// <summary>Akkustand in Prozent, null solange die Kamera keinen gemeldet hat.</summary>
    int? BatteryPercent = null,
    /// <summary>True, wenn die Kamera am Netzteil haengt (<c>PowerType ADAPTER_</c>).</summary>
    bool? BatteryOnAdapter = null,
    /// <summary>Akkutemperatur in °C, null wenn nicht gemeldet.</summary>
    int? BatteryTempC = null,
    /// <summary>Freier Platz auf der Karte in Bytes, null wenn nicht gemeldet.</summary>
    long? SdFreeBytes = null,
    /// <summary>Gesamtplatz der Karte in Bytes, null wenn nicht gemeldet.</summary>
    long? SdTotalBytes = null,
    /// <summary>Kartenzustand als Text (<c>STOR_CS_PASS</c>, <c>STOR_CS_NOCARD</c>, ...), null wenn unbekannt.</summary>
    string? SdState = null,
    /// <summary>Restaufnahmezeit in Sekunden laut Kamera, null wenn nicht gemeldet.</summary>
    long? SdRemainingSeconds = null,
    /// <summary>Restbildzahl laut Kamera, null wenn nicht gemeldet.</summary>
    long? SdRemainingPhotos = null,
    /// <summary>Kameratemperatur in °C, null wenn nicht gemeldet.</summary>
    int? CamTempC = null,
    /// <summary>Temperaturbereich als Text (<c>TEMP_MIDDLE</c>, <c>TEMP_HIGH</c>, ...), null wenn unbekannt.</summary>
    string? CamTempState = null)
{
    /// <summary>True, wenn noch nichts gemeldet wurde - dann zeigt die Oberflaeche "unbekannt".</summary>
    public bool IsEmpty =>
        BatteryPercent is null && BatteryTempC is null && SdFreeBytes is null &&
        SdTotalBytes is null && SdState is null && CamTempC is null && CamTempState is null;
}

/// <summary>Snapshot of the service for the UI header - what is connected and what is streaming.</summary>
/// <remarks>
/// The session fields below the angle exist because a PC can run several LunaBridge services at
/// once (one camera per adapter). The client then asks each service the same questions and has to
/// show, per camera, which network that service is on - the camera address alone (192.168.42.1 for
/// every camera) cannot tell them apart. All of them are optional: an older service simply leaves
/// them null and the client falls back to its own settings.
/// </remarks>
public sealed record LunaStatus(
    bool Connected,
    int Width,
    int Height,
    int Fps,
    long Frames,
    int PendingReplies,
    string? Angle,
    string? Note = null,
    /// <summary>Adapter this service is pinned to (<c>--if-index</c>); null when it binds by address.</summary>
    int? NetworkInterfaceIndex = null,
    /// <summary>Adapter name as seen by the service ("WLAN 4"); resolved by the service itself.</summary>
    string? AdapterName = null,
    /// <summary>Camera address this service talks to (usually 192.168.42.1).</summary>
    string? Host = null,
    /// <summary>Control pipe of this service - the client's own key for "which camera is this?".</summary>
    string? PipeName = null,
    /// <summary>Virtual-camera name this service publishes ("LunaBridge 2").</summary>
    string? VcamName = null,
    /// <summary>
    /// Zoom the camera last reported ("6x"), or null while unknown. Comes from <see cref="Link.CameraLink.LastZoom"/>:
    /// the read-back after a set, or the camera's own 8334 notification (a mode change resets it to 1x).
    /// </summary>
    string? Zoom = null,
    /// <summary>Version of the running service binary (from VERSION next to the exe).</summary>
    string? Version = null,
    /// <summary>
    /// The camera's image settings page as last reported (from <see cref="Link.CameraLink.LastImageSettings"/>):
    /// the read-back after a set, or the camera's own 8334 notification. Null while nothing was read yet.
    /// </summary>
    ImageSettings? Image = null,
    /// <summary>Recording state of this camera (from the camera's own 8208/cmd 15 reports).</summary>
    LunaCaptureState? Capture = null,
    /// <summary>Deep-tracking state of this camera (from the 0x85 stream samples).</summary>
    LunaTrackState? Track = null,
    /// <summary>
    /// Name of the shared-memory frame ring this service publishes ("LunaBridgeFrames"). The WPF app
    /// opens the same ring read-only to show its own live preview - the ring is what makes a preview
    /// possible without a second stream request (the camera serves only one).
    /// </summary>
    string? RingName = null,
    /// <summary>
    /// NDI output of this service as one line for the UI: <c>active (1 receiver)</c>,
    /// <c>active (waiting for receivers)</c>, <c>off</c> or <c>runtime not found</c>. Wording comes
    /// from the service, which is the only side that knows whether the runtime loaded and how many
    /// receivers are attached. Null from an older service without NDI output.
    /// </summary>
    string? Ndi = null,
    /// <summary>
    /// True when NDI output is switched on but the runtime could not be loaded - the one case
    /// where the GUI offers the download link. False when NDI is off or running, and false from
    /// an older service that does not know the field.
    /// </summary>
    bool NdiRuntimeMissing = false,
    /// <summary>
    /// The decode/scale pipeline this service was started with, as one line for the UI:
    /// <c>off</c>, or e.g. <c>upscale=cuda(lanczos)+hwdec=cuda</c> (from
    /// <see cref="Video.VideoPipelineOptions.Describe"/>). The flags live in the service
    /// registration, so only the service can say what is really in effect - the client never
    /// guesses from its own settings. Null from an older service without the field.
    /// </summary>
    string? Pipeline = null,
    /// <summary>
    /// NDI tally of this service's sender: <c>off</c>, <c>preview</c> or <c>program</c> - i.e. who
    /// is taking this picture right now. Only the NDI sender can ask (<c>NDIlib_send_get_tally</c>),
    /// so the service polls it and passes the answer on; the GUI draws its tally frame from it and
    /// the local control endpoint reports it as <c>Tally</c>. Null from an older service, and while
    /// the service is not sending NDI at all - which is not the same as "off" and must not be shown
    /// as a green "nobody is taking this" frame.
    /// </summary>
    string? NdiTally = null,
    /// <summary>
    /// Akku, Speicherkarte und Temperatur der Kamera, aus den eigenen Meldungen des Geraets
    /// (siehe <see cref="LunaTelemetryState"/>). Null bzw. leere Felder heissen "noch nichts
    /// gemeldet" - die Oberflaeche schreibt dann "unbekannt" statt einer erfundenen Zahl.
    /// </summary>
    LunaTelemetryState? Telemetry = null,
    /// <summary>
    /// Der Instant-Replay-Puffer dieses Dienstes (Block C, Punkt 8). Null, wenn der Dienst ohne Puffer
    /// laeuft (<c>--replay-seconds 0</c>, die Voreinstellung) - dann bietet die Oberflaeche den Knopf
    /// nicht an, statt ihn ins Leere klicken zu lassen.
    /// </summary>
    LunaReplayState? Replay = null,
    /// <summary>Bildkomposition dieses Dienstes (cmd 244/245 bzw. Meldung 8318), null solange keine
    /// gesetzt oder gemeldet wurde.</summary>
    LunaCompositionState? Composition = null,
    bool? StudioColorActive = null);

/// <summary>
/// Die Bildkomposition einer Kamera in normalisierten Bildkoordinaten <c>0..1</c>: wo im Bild die
/// Person sitzen soll. Dieselbe Geometrie und dieselbe Einheit wie das <c>TrackRect</c>, das die
/// Kamera selbst meldet.
/// </summary>
/// <param name="X">Linke Kante, <c>0</c> = Bildrand links.</param>
/// <param name="Y">Obere Kante, <c>0</c> = Bildrand oben.</param>
/// <param name="Width">Breite als Anteil der Bildbreite.</param>
/// <param name="Height">Hoehe als Anteil der Bildhoehe.</param>
public sealed record LunaCompositionState(double X, double Y, double Width, double Height)
{
    /// <summary>Waagerechte Mitte des Zielrechtecks - der Punkt, den die Kamera haelt.</summary>
    public double CenterX => X + Width / 2;

    /// <summary>Senkrechte Mitte des Zielrechtecks.</summary>
    public double CenterY => Y + Height / 2;

    /// <summary>Aus dem Rechteck der Kamera uebernehmen.</summary>
    public static LunaCompositionState From(LunaTracking.TrackRect rect)
        => new(rect.X, rect.Y, rect.Width, rect.Height);

    /// <summary>Eine Zeile fuer die Oberflaeche, z. B. <c>Links x 30 % y 50 % 13 x 30 %</c>.
    /// Invariant culture: die Zahlen gehen in Log und Status, ein deutsches Komma waere dort ein Fehler.</summary>
    public string Text => string.Format(CultureInfo.InvariantCulture,
        "{0} x {1:0.#} % y {2:0.#} % · {3:0.#} x {4:0.#} %",
        TrackingComposition.Nearest(CenterX, CenterY)?.ToString() ?? "frei",
        X * 100, Y * 100, Width * 100, Height * 100);
}

/// <summary>JSON options shared by both ends; the format is newline-delimited JSON in UTF-8.</summary>
public static class LunaControlJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);
}
