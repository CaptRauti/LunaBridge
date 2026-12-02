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
    /// Reverse-engineering aid: send a raw command to the camera INSIDE the running session, so a
    /// candidate code can be tried without dropping the stream (and without blanking the camera's
    /// own display). Uses <see cref="LunaRequest.Code"/> and <see cref="LunaRequest.Body"/>.
    /// </summary>
    public const string Inject = "inject";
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
    ImageSettings? Image = null);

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
    ImageSettings? Image = null);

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
    ImageSettings? Image = null);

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
