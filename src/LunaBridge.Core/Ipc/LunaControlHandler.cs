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
    }

    /// <summary>Handle one request and log the round trip. Never throws for a bad request.</summary>
    public async Task<LunaResponse> HandleAsync(LunaRequest request)
    {
        _log?.Invoke($"[ctl ] <- {Describe(request)}");
        var response = await DispatchAsync(request);
        _log?.Invoke($"[ctl ] -> {request.Command}: {(response.Ok ? "ok" : "fehlgeschlagen")}" +
                     (response.Detail is null ? "" : $" — {response.Detail}") +
                     (response.Error is null ? "" : $" ({response.Error})"));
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

        LunaControlCommands.BackCenter => Ack(_link.GimbalBackCenterAsync(), "Kopf zentriert"),
        LunaControlCommands.WakeHead => Ack(_link.WakeHeadAsync(), "Kopf geweckt"),
        LunaControlCommands.AcquireLive => Ack(_link.AcquireLiveAsync(), "Live angefordert"),
        LunaControlCommands.ReleasePreview => Ack(_link.ReleaseForCameraPreviewAsync(), "Vorschau freigegeben"),
        LunaControlCommands.RestartLive => Ack(_link.RestartLiveAsync(), "Live neu angefordert"),
        LunaControlCommands.StopLive => Ack(_link.StopLiveAsync(), "Live gestoppt"),

        _ => Task.FromResult(new LunaResponse(false, $"unbekannter Befehl '{request.Command}'")),
    };

    private async Task<LunaResponse> SetAngleAsync(LunaRequest request)
    {
        if (request.Roll is null || request.Pitch is null || request.Yaw is null)
            return new LunaResponse(false, "set-angle braucht roll, pitch und yaw");
        if (!_link.IsConnected)
            return new LunaResponse(false, "nicht mit der Kamera verbunden");

        bool accepted = await _link.SetGimbalAngleAsync(request.Roll.Value, request.Pitch.Value, request.Yaw.Value);
        if (!accepted)
            return new LunaResponse(false, "Kamera hat den Winkel nicht angenommen");

        // code=200 means "accepted", not "moved" - the read-back is the evidence (see LunaGimbal).
        // A sleeping head ignores SET_ANGLE and still reads 0.000, so report what actually came back.
        var angle = await _link.GetGimbalAngleAsync();
        return angle is { } a
            ? new LunaResponse(true, Roll: a.Roll, Pitch: a.Pitch, Yaw: a.Yaw,
                               Detail: $"gesetzt, zurueckgelesen: {a}")
            : new LunaResponse(true, Roll: request.Roll, Pitch: request.Pitch, Yaw: request.Yaw,
                               Detail: "gesetzt (Ruecklesen ohne Antwort - Kopf evtl. im Standby)");
    }

    private async Task<LunaResponse> GetAngleAsync()
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "nicht mit der Kamera verbunden");
        var angle = await _link.GetGimbalAngleAsync();
        return angle is { } a
            ? new LunaResponse(true, Roll: a.Roll, Pitch: a.Pitch, Yaw: a.Yaw, Detail: a.ToString())
            : new LunaResponse(false, "keine Winkelantwort der Kamera");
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
            return new LunaResponse(false, "set-zoom braucht zoom");
        var lens = LunaPhotography.ZoomFor(request.Lens);
        if (!LunaPhotography.IsZoomInRange(zoom, lens.Id))
            return new LunaResponse(false,
                $"Zoom {zoom:0.##}x liegt ausserhalb {lens.Min:0.#}-{lens.Max:0.#}x " +
                $"(Bereich des {lens.Id}-Objektivs; mit der Telelinse verschiebt sich das ganze Fenster)");
        if (!_link.IsConnected)
            return new LunaResponse(false, "nicht mit der Kamera verbunden");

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
            return new LunaResponse(false, $"Kamera hat Zoom {zoom:0.##}x nicht angenommen (Typ 53 fehlt in der Antwort)");

        double read = LunaPhotography.ToDisplayZoom(_link.LastZoom, lens.Id);
        string detail = live || double.IsNaN(read)
            ? $"Zoom {zoom:0.##}x gesetzt"
            : $"Zoom {zoom:0.##}x gesetzt, Kamera meldet {read:0.##}x";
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
            return new LunaResponse(false, "set-image braucht image");
        if (!_link.IsConnected)
            return new LunaResponse(false, "nicht mit der Kamera verbunden");
        if (!LunaImageOptions.Validate(image, out string problem))
            return new LunaResponse(false, problem);

        // Slider drag: only the SET, no read-back (see set-zoom for the same trade).
        bool live = request.Live == true;
        if (!await _link.SetImageSettingsAsync(image, readBack: !live))
            return new LunaResponse(false,
                $"Kamera hat die Bildeinstellungen nicht angenommen ({image.ExposureSummary()})");

        var read = _link.LastImageSettings;
        string detail = read is null || live
            ? $"Bild: {image.ExposureSummary()}"
            : $"Bild gesetzt, Kamera meldet: {read.ExposureSummary()}";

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
            return new LunaResponse(false, "nicht mit der Kamera verbunden");
        var page = await _link.GetImageSettingsAsync();
        return page is null
            ? new LunaResponse(false, "keine Bildseite von der Kamera erhalten")
            : new LunaResponse(true, Image: page, Detail: $"Bild: {page.ExposureSummary()}");
    }

    private async Task<LunaResponse> InjectAsync(LunaRequest request)
    {
        if (request.Code is not { } code)
            return new LunaResponse(false, "inject braucht einen Befehlscode");
        if (code is < 0 or > ushort.MaxValue)
            return new LunaResponse(false, $"Befehlscode {code} liegt außerhalb 0..65535");

        byte[] body;
        try { body = ParseHex(request.Body); }
        catch (FormatException ex) { return new LunaResponse(false, ex.Message); }

        if (!_link.IsConnected)
            return new LunaResponse(false, "nicht mit der Kamera verbunden");

        var reply = await _link.SendRawAsync((ushort)code, body, TimeSpan.FromSeconds(3));
        return reply is null
            ? new LunaResponse(false, $"cmd {code}: keine Antwort innerhalb 3s")
            : new LunaResponse(true,
                Detail: $"cmd {code} Antwort {reply.Length} B: {Convert.ToHexString(reply)}");
    }

    /// <summary>Wraps an action that needs the camera: null <c>Task</c> result = not connected.</summary>
    private async Task<LunaResponse> Ack(Task<bool> action, string okText)
    {
        if (!_link.IsConnected)
            return new LunaResponse(false, "nicht mit der Kamera verbunden");
        bool ok = await action;
        return ok
            ? new LunaResponse(true, Detail: okText)
            : new LunaResponse(false, $"{okText} — Kamera hat nicht bestätigt");
    }

    /// <summary>Hex body, tolerant about separators ("0801", "08 01", "0x08,0x01").</summary>
    private static byte[] ParseHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return Array.Empty<byte>();
        var clean = hex.Replace("0x", "", StringComparison.OrdinalIgnoreCase)
                       .Replace(" ", "").Replace(",", "").Replace("-", "");
        if (clean.Length % 2 != 0)
            throw new FormatException($"Hex-Body '{hex}' hat eine ungerade Zeichenzahl");
        try { return Convert.FromHexString(clean); }
        catch (FormatException) { throw new FormatException($"'{hex}' ist kein gültiger Hex-Body"); }
    }

    private static string Describe(LunaRequest request) => request.Command switch
    {
        LunaControlCommands.SetAngle =>
            $"set-angle roll={request.Roll} pitch={request.Pitch} yaw={request.Yaw}",
        LunaControlCommands.SetZoom =>
            $"set-zoom zoom={request.Zoom:0.##}{(request.Live == true ? " (live, ohne Ruecklesen)" : "")}",
        LunaControlCommands.SetImage =>
            $"set-image {(request.Image?.ExposureSummary() ?? "(leer)")}" +
            $"{(request.Live == true ? " (live, ohne Ruecklesen)" : "")}",
        LunaControlCommands.GetImage => "get-image",
        LunaControlCommands.Inject =>
            $"inject cmd={request.Code} body={request.Body ?? "(leer)"}",
        _ => request.Command,
    };
}
