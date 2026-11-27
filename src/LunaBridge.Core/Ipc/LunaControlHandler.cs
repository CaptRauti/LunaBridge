using LunaBridge.Core.Link;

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

        bool ok = await _link.TrySendAsync((ushort)code, body, TimeSpan.FromSeconds(3));
        return ok
            ? new LunaResponse(true, Detail: $"cmd {code} bestätigt (code=200), Body {body.Length} B")
            : new LunaResponse(false, $"cmd {code}: keine oder abweichende Antwort");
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
        LunaControlCommands.Inject =>
            $"inject cmd={request.Code} body={request.Body ?? "(leer)"}",
        _ => request.Command,
    };
}
