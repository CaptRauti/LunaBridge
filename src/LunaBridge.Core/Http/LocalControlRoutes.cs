using System.Text.Json;
using System.Text.Json.Serialization;
using LunaBridge.Core.Presets;

namespace LunaBridge.Core.Http;

/// <summary>What a call to the local control endpoint asked for.</summary>
public enum LocalControlAction
{
    /// <summary>Something the router did not recognise — answered with 404.</summary>
    NotFound,

    /// <summary>Recognised path, wrong verb (e.g. GET /api/recording/start) — answered with 405.</summary>
    MethodNotAllowed,

    /// <summary>POST /api/preset/&lt;n&gt; with an n outside 1..6 — answered with 400.</summary>
    BadSlot,

    /// <summary>GET /api/status</summary>
    Status,

    /// <summary>POST /api/preset/{1-6}</summary>
    RecallPreset,
    SaveScene,
    RecallScene,

    /// <summary>POST /api/recording/start</summary>
    RecordingStart,

    /// <summary>POST /api/recording/stop</summary>
    RecordingStop,

    /// <summary>POST /api/recording/toggle</summary>
    RecordingToggle,

    /// <summary>POST /api/tracking/toggle</summary>
    TrackingToggle,

    /// <summary>POST /api/patrol/start — starts the smooth patrol between two presets.</summary>
    PatrolStart,

    /// <summary>POST /api/patrol/stop</summary>
    PatrolStop,

    /// <summary>POST /api/patrol/toggle</summary>
    PatrolToggle,

    /// <summary>POST /api/replay/save — writes the instant-replay buffer to disk.</summary>
    ReplaySave,
}

/// <summary>One parsed call. Slot is used by presets and scenes.</summary>
public sealed record LocalControlRequest(LocalControlAction Action, int Slot = 0);

/// <summary>
/// The path part of the local control endpoint, without any networking.
/// </summary>
/// <remarks>
/// Kept apart from <see cref="LocalControlServer"/> on purpose: the mapping from URL to action is
/// the part that is worth testing, and it can be tested without opening a socket. The server then
/// only moves bytes.
///
/// The endpoint is meant for a Stream Deck, Companion or a plain curl — so it is deliberately
/// boring: fixed paths, no query parameters, no request body. A miss is a 404, a wrong verb a 405,
/// an impossible slot a 400, and nothing is ever silently ignored.
/// </remarks>
public static class LocalControlRoutes
{
    /// <summary>Everything lives under this prefix; anything else is a 404.</summary>
    public const string Prefix = "/api/";

    /// <summary>
    /// Maps method and path to an action. <paramref name="path"/> may carry a query string and a
    /// trailing slash — both are ignored, because a hand-written curl command grows them easily and
    /// neither changes what the caller means.
    /// </summary>
    public static LocalControlRequest Parse(string? method, string? path)
    {
        var verb = (method ?? "GET").Trim().ToUpperInvariant();
        var route = Normalize(path);

        if (route == "/api/status")
            return verb == "GET" ? new LocalControlRequest(LocalControlAction.Status)
                                 : new LocalControlRequest(LocalControlAction.MethodNotAllowed);

        if (route.StartsWith("/api/scene/", StringComparison.OrdinalIgnoreCase))
        {
            if (verb != "POST") return new(LocalControlAction.MethodNotAllowed);
            var parts = route["/api/scene/".Length..].ToLowerInvariant().Split('/');
            if (parts.Length != 2 || parts[1] is not ("save" or "recall"))
                return new(LocalControlAction.NotFound);
            return PtzPresetSet.TryParseSlot(parts[0], out var number)
                ? new(parts[1] == "save" ? LocalControlAction.SaveScene : LocalControlAction.RecallScene, number)
                : new(LocalControlAction.BadSlot);
        }

        if (route.Equals("/api/preset", StringComparison.OrdinalIgnoreCase) ||
            route.StartsWith("/api/preset/", StringComparison.OrdinalIgnoreCase))
        {
            if (verb != "POST") return new LocalControlRequest(LocalControlAction.MethodNotAllowed);

            // "/api/preset" ohne Zahl ist kein unbekannter Pfad, sondern ein vergessener Slot -
            // und "du hast den Slot vergessen" ist die hilfreichere Antwort als ein 404.
            var segment = route.Length > "/api/preset/".Length ? route["/api/preset/".Length..] : string.Empty;
            return PtzPresetSet.TryParseSlot(segment, out var slot)
                ? new LocalControlRequest(LocalControlAction.RecallPreset, slot)
                : new LocalControlRequest(LocalControlAction.BadSlot);
        }

        var action = route.ToLowerInvariant() switch
        {
            "/api/recording/start" => LocalControlAction.RecordingStart,
            "/api/recording/stop" => LocalControlAction.RecordingStop,
            "/api/recording/toggle" => LocalControlAction.RecordingToggle,
            "/api/tracking/toggle" => LocalControlAction.TrackingToggle,
            "/api/patrol/start" => LocalControlAction.PatrolStart,
            "/api/patrol/stop" => LocalControlAction.PatrolStop,
            "/api/patrol/toggle" => LocalControlAction.PatrolToggle,
            "/api/replay/save" => LocalControlAction.ReplaySave,
            _ => LocalControlAction.NotFound,
        };

        if (action == LocalControlAction.NotFound) return new LocalControlRequest(action);
        return verb == "POST" ? new LocalControlRequest(action)
                              : new LocalControlRequest(LocalControlAction.MethodNotAllowed);
    }

    /// <summary>Query string off, trailing slash off, empty path becomes "/".</summary>
    private static string Normalize(string? path)
    {
        var text = string.IsNullOrWhiteSpace(path) ? "/" : path.Trim();

        var query = text.IndexOf('?');
        if (query >= 0) text = text[..query];

        var fragment = text.IndexOf('#');
        if (fragment >= 0) text = text[..fragment];

        while (text.Length > 1 && text.EndsWith('/')) text = text[..^1];
        return text;
    }
}

/// <summary>
/// One answer of the local control endpoint: status code plus body.
/// </summary>
/// <remarks>
/// Every answer is JSON, including the errors — a caller that pipes curl into jq should never have
/// to special-case an HTML error page.
/// </remarks>
public sealed record LocalControlReply(int StatusCode, string Body)
{
    /// <summary>Content type of every answer; the endpoint speaks nothing else.</summary>
    public const string JsonContentType = "application/json; charset=utf-8";

    public static LocalControlReply Ok(object? payload)
        => new(200, JsonSerializer.Serialize(payload, LocalControlJson.Options));

    public static LocalControlReply Error(int statusCode, string message)
        => new(statusCode, JsonSerializer.Serialize(new LocalControlFailure(false, message), LocalControlJson.Options));
}

/// <summary>Body of an error answer: <c>{"Ok":false,"Error":"..."}</c>.</summary>
public sealed record LocalControlFailure(bool Ok, string Error);

/// <summary>
/// Body of a successful action call, e.g. <c>{"Ok":true,"Detail":"Preset 3 angefahren","Slot":3}</c>.
/// <c>Detail</c> is what the UI would have logged; it is for a human reading curl output, not for
/// a program.
/// </summary>
public sealed record LocalControlDone(bool Ok = true, string? Detail = null, int? Slot = null, string? Preset = null);

/// <summary>
/// Body of <c>GET /api/status</c>.
/// </summary>
/// <remarks>
/// Optional fields are null when the caller's service does not report them (an older service, or a
/// feature that is switched off) and are then left out of the JSON entirely — a caller can tell
/// "not available" from "zero" instead of reading a 0 as an empty battery.
/// </remarks>
public sealed record LocalControlStatus
{
    /// <summary>Always true on a 200; lets a caller test one field instead of the HTTP status.</summary>
    public bool Ok { get; init; } = true;

    /// <summary>Which camera this answer is about (the UI's label, e.g. "Luna 1").</summary>
    public string? Camera { get; init; }

    /// <summary>True while the camera link is up.</summary>
    public bool Connected { get; init; }

    /// <summary>Gimbal position as the UI shows it ("yaw 12.5 pitch -3").</summary>
    public string? Angle { get; init; }

    /// <summary>Zoom the camera last reported ("6x").</summary>
    public string? Zoom { get; init; }

    /// <summary>True while the camera is recording.</summary>
    public bool Recording { get; init; }

    /// <summary>Recording time the camera reports.</summary>
    public uint RecordingSeconds { get; init; }

    /// <summary>File the last recording wrote, once the camera reported one.</summary>
    public string? RecordingFile { get; init; }

    /// <summary>True while deep tracking runs.</summary>
    public bool Tracking { get; init; }

    /// <summary>NDI tally: "off", "preview" or "program" — who is taking this picture.</summary>
    public string? Tally { get; init; }

    /// <summary>Slot of the preset that was recalled last (1..6), null when none was.</summary>
    public int? ActivePreset { get; init; }

    /// <summary>Name of that preset, when it has one.</summary>
    public string? ActivePresetName { get; init; }

    /// <summary>The filled slots as one line ("1 Eingang, 3 Kanzel"), so a caller can offer them.</summary>
    public string? Presets { get; init; }

    /// <summary>Battery charge in percent, null while unknown.</summary>
    public int? BatteryPercent { get; init; }

    /// <summary>
    /// True while the camera reports itself on the mains adapter (<c>PowerType ADAPTER_</c> in the
    /// camera's own protocol), null while unknown. This is what the camera's charge indicator
    /// hangs off; the camera does not report a separate "charging" flag.
    /// </summary>
    public bool? BatteryCharging { get; init; }

    /// <summary>Free space on the camera's card in bytes, null while unknown.</summary>
    public long? SdFreeBytes { get; init; }

    /// <summary>Card capacity in bytes, null while unknown.</summary>
    public long? SdTotalBytes { get; init; }

    /// <summary>Recording time the card still holds, null while unknown.</summary>
    public uint? SdRemainingSeconds { get; init; }

    /// <summary>Temperature warning the camera sent, null when it sent none.</summary>
    public string? Temperature { get; init; }

    /// <summary>NDI output as one line, same wording as the UI.</summary>
    public string? Ndi { get; init; }

    /// <summary>The decode/scale pipeline in effect (the same line the UI shows).</summary>
    public string? Pipeline { get; init; }

    /// <summary>Anything the operator should know, e.g. why an action did not happen.</summary>
    public string? Note { get; init; }

    /// <summary>
    /// The smooth patrol as one line ("Patrol 1 ↔ 3, 6 deg/s, 3 s hold") while it runs, null when it
    /// is off. A caller can tell "off" from "the service is too old to know this field".
    /// </summary>
    public string? Patrol { get; init; }

    /// <summary>
    /// The framing offset that is being held during tracking ("X +0.15 / Y 0"), null while tracking
    /// runs without one or without the camera link. Frame fractions, not degrees — see the manual.
    /// </summary>
    public string? TrackingOffset { get; init; }

    /// <summary>
    /// The instant replay buffer as one line ("15,0 s / 10,9 MB gepuffert (Fenster 15 s)"), null while
    /// the service runs without a buffer (<c>--replay-seconds</c> fehlt oder ist 0). A caller can tell
    /// "off" from "the service is too old to know this field".
    /// </summary>
    public string? Replay { get; init; }

    /// <summary>The status line as JSON — what the HTTP layer writes out.</summary>
    public string ToJson() => JsonSerializer.Serialize(this, LocalControlJson.Options);
}

/// <summary>JSON settings of the control endpoint. PascalCase, like the control pipe's own format.</summary>
public static class LocalControlJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}
