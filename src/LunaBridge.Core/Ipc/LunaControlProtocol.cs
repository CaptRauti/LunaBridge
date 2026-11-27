using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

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
    /// Reverse-engineering aid: send a raw command to the camera INSIDE the running session, so a
    /// candidate code can be tried without dropping the stream (and without blanking the camera's
    /// own display). Uses <see cref="LunaRequest.Code"/> and <see cref="LunaRequest.Body"/>.
    /// </summary>
    public const string Inject = "inject";
}

/// <summary>
/// One request line. <c>Command</c> is one of <see cref="LunaControlCommands"/>; the angle fields are
/// only read by <see cref="LunaControlCommands.SetAngle"/>, <c>Code</c>/<c>Body</c> only by
/// <see cref="LunaControlCommands.Inject"/> (<c>Body</c> is hex, spaces and commas allowed).
/// </summary>
public sealed record LunaRequest(
    string Command,
    double? Roll = null,
    double? Pitch = null,
    double? Yaw = null,
    int? Code = null,
    string? Body = null);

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
    string? Detail = null);

/// <summary>Snapshot of the service for the UI header - what is connected and what is streaming.</summary>
public sealed record LunaStatus(
    bool Connected,
    int Width,
    int Height,
    int Fps,
    long Frames,
    int PendingReplies,
    string? Angle,
    string? Note = null);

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
