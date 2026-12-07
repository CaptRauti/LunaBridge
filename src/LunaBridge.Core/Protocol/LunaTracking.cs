using System.Globalization;

namespace LunaBridge.Core.Protocol;

/// <summary>
/// <c>PtzTrackState</c> - where the tracking pipeline stands. Carried in field 2 of a
/// <c>StreamTrackData</c> media frame (<see cref="LunaMediaSubtype.DeepTrack"/>) and in field 1 of
/// the <c>8315</c> report.
/// </summary>
public enum PtzTrackState
{
    Unknown = 0,
    Start = 1,
    Active = 2,
    Recovering = 3,
    End = 4,
    Detecting = 5,
}

/// <summary>Why tracking stopped (<c>TrackEndReason</c>, field 2 of the <c>8315</c> report).</summary>
public enum TrackEndReason
{
    Unknown = 0,
    Error = 1,
    UserCancel = 2,
    Lost = 3,
    FuncModeSwitch = 4,
    DetectTimeout = 5,
}

/// <summary><c>TrackTargetMode</c> - what the camera should lock on to (field 1 of <c>cmd 230</c>).</summary>
public enum TrackTargetMode
{
    Unspecified = 0,
    SinglePerson = 1,
    MultiPerson = 2,
}

/// <summary><c>TrackOnoff</c> - the on/off value of <c>cmd 208 TRACK_USER_OPS</c>.</summary>
public enum TrackOnOff
{
    Init = 0,
    On = 1,
    Off = 2,
}

/// <summary><c>TrackOps</c> - the operation type of <c>cmd 208 TRACK_USER_OPS</c>.</summary>
public enum TrackOpsType
{
    Init = 0,
    AllSelect = 1,
    FileDetails = 2,
}

/// <summary>
/// Deep tracking - the camera's own subject lock, the thing a single joystick press turns on at the
/// camera itself.
/// </summary>
/// <remarks>
/// <para>
/// <b>Status: candidates, not yet measured.</b> The APK map has four entry points, and which one the
/// joystick press uses has to be decided by measurement on the device (the same rule as everywhere
/// else in this project: an accepted command is not a working command):
/// </para>
/// <list type="bullet">
/// <item><see cref="StartTrackAutoDetect"/> (<c>cmd 246</c>, empty body) - "let the camera find a
/// subject itself". This matches the described behaviour (one press, no rectangle drawn) best and is
/// the first candidate to try.</item>
/// <item><see cref="OpenTracking"/> (<c>cmd 230</c>, <c>{1: target_mode}</c>) - open the tracking
/// session with a target mode. Sent as <c>0801</c> (single person) the camera answered <c>code=200</c>
/// but sent no <c>8315</c> report and no track frames, so an accepted open on its own is not the
/// trigger - either it needs a following <see cref="StartTrackAutoDetect"/>, or the stream has to be
/// observed for the <c>0x85</c> frames we were dropping.</item>
/// <item><see cref="OpenTrackingWithRect"/> (<c>cmd 237</c>) - lock onto a rectangle the operator drew.</item>
/// <item><see cref="SwitchTrackTarget"/> (<c>cmd 243</c>) - move the lock to another subject.</item>
/// </list>
/// <para>
/// The answer to "is tracking running" does not come from the command replies. It comes from the
/// media stream: while tracking runs the camera interleaves <c>0x85</c> frames whose
/// <c>StreamTrackData</c> payload carries the state and the subject rectangle. Those frames are what
/// <see cref="CameraLink"/> now reads instead of dropping.
/// </para>
/// </remarks>
public static class LunaTracking
{
    /// <summary><c>cmd 208 TRACK_USER_OPS</c> - <c>{1: TrackOps, 2: TrackOnoff}</c>.</summary>
    public const ushort TrackUserOps = 208;

    /// <summary><c>cmd 230 OPEN_TRACKING</c> - <c>{1: TrackTargetMode}</c>.</summary>
    public const ushort OpenTracking = 230;

    /// <summary><c>cmd 231 CLOSE_TRACKING</c> - empty body.</summary>
    public const ushort CloseTracking = 231;

    /// <summary><c>cmd 237 OPEN_TRACKING_WITH_RECT</c> - <c>{1: timestamp, 2: x, 3: y, 4: w%, 5: h%}</c>.</summary>
    public const ushort OpenTrackingWithRect = 237;

    /// <summary><c>cmd 238 CANCEL_TRACKING</c> - empty body.</summary>
    public const ushort CancelTracking = 238;

    /// <summary><c>cmd 239 GET_PTZ_TRACK_STATE</c> - empty body, reply is a <see cref="TrackReport"/>.</summary>
    public const ushort GetPtzTrackState = 239;

    /// <summary><c>cmd 243 SWITCH_TRACK_TARGET</c> - <c>{1: x, 2: y, 3: w%, 4: h%}</c>.</summary>
    public const ushort SwitchTrackTarget = 243;

    /// <summary><c>cmd 246 START_TRACK_AUTO_DETECT</c> - empty body.</summary>
    public const ushort StartTrackAutoDetect = 246;

    /// <summary>
    /// <c>cmd 244 SET_PRESET_COMPOSITION</c> - the camera's <b>own</b> composition point:
    /// <c>{1: timestamp, 2: x, 3: y, 4: rect_width, 5: rect_height}</c>, i.e. exactly the geometry of
    /// <see cref="OpenWithRectBody"/>.
    /// </summary>
    /// <remarks>
    /// This is the command behind the nine fixed positions of the Insta360 app (middle, left, right
    /// and the corners). The camera then holds the subject at that point <b>with its own tracking
    /// loop</b>. That is the whole point: the PC must <b>not</b> nudge the angle on top of it. Two
    /// controllers on the same axis (camera tracking + our own offset loop) fight each other, and the
    /// picture wobbles - measured at the device on 2026-12-07.
    /// </remarks>
    public const ushort SetPresetComposition = 244;

    /// <summary><c>cmd 245 GET_PRESET_COMPOSITION</c> - empty body, reply <c>GetPresetCompositionResp{1: rect}</c>.</summary>
    public const ushort GetPresetComposition = 245;

    /// <summary>Notification <c>CAMERA_NOTIFICATION_PRESET_COMPOSITION</c> - <c>NotifyPresetCompositionResp{1: rect}</c>.</summary>
    public const ushort PresetCompositionReport = 8318;

    /// <summary>Notification <c>CAMERA_NOTIFICATION_PTZ_TRACK_STATE</c> - carries a <see cref="TrackReport"/>.</summary>
    public const ushort PtzTrackStateReport = 8315;

    /// <summary>Notification <c>CAMERA_NOTIFICATION_TRACK_SYNC</c> - the tracking timeline moved (e.g. after a trim).</summary>
    public const ushort TrackSync = 8244;

    /// <summary><c>cmd 230 OPEN_TRACKING</c> body: <c>{1: target_mode}</c>.</summary>
    public static byte[] OpenBody(TrackTargetMode mode = TrackTargetMode.SinglePerson)
    {
        var o = new List<byte>(2);
        ProtoVarint.WriteField(o, 1, (ulong)mode);
        return o.ToArray();
    }

    /// <summary><c>cmd 208 TRACK_USER_OPS</c> body: <c>{1: ops, 2: on/off}</c>.</summary>
    public static byte[] UserOpsBody(TrackOpsType ops, TrackOnOff value)
    {
        var o = new List<byte>(4);
        ProtoVarint.WriteField(o, 1, (ulong)ops);
        ProtoVarint.WriteField(o, 2, (ulong)value);
        return o.ToArray();
    }

    /// <summary>
    /// <c>cmd 237 OPEN_TRACKING_WITH_RECT</c> body: <c>{1: timestamp_ms, 2: x, 3: y, 4: w_percent, 5: h_percent}</c>.
    /// All four geometry fields are <b>float</b> (wire type 5) and the width/height are <b>percent of the
    /// frame</b> - that is the shape the map describes; <paramref name="x"/>/<paramref name="y"/> are in the
    /// same unit.
    /// </summary>
    public static byte[] OpenWithRectBody(double x, double y, double widthPercent, double heightPercent, long timestampMs = 0)
    {
        var o = new List<byte>(24);
        ProtoVarint.WriteField(o, 1, (ulong)timestampMs);
        ProtoVarint.WriteFloatField(o, 2, (float)x);
        ProtoVarint.WriteFloatField(o, 3, (float)y);
        ProtoVarint.WriteFloatField(o, 4, (float)widthPercent);
        ProtoVarint.WriteFloatField(o, 5, (float)heightPercent);
        return o.ToArray();
    }

    /// <summary>
    /// <c>cmd 244 SET_PRESET_COMPOSITION</c> body: same geometry as <see cref="OpenWithRectBody"/>
    /// (<c>{1: timestamp, 2: x, 3: y, 4: w, 5: h}</c>, normalised 0..1 - the unit the camera reports
    /// its own track rectangle in, see <see cref="TrackRect"/>).
    /// </summary>
    public static byte[] CompositionBody(double x, double y, double width, double height, long timestampMs = 0)
        => OpenWithRectBody(x, y, width, height, timestampMs);

    /// <summary>
    /// Read a <c>GetPresetCompositionResp</c> / <c>NotifyPresetCompositionResp</c> body: the target
    /// rectangle, either wrapped in field 1 (<c>{1: rect}</c>) or bare. False when neither is there.
    /// </summary>
    public static bool TryParseComposition(ReadOnlySpan<byte> payload, out TrackRect rect)
    {
        rect = new TrackRect(0, 0, 0, 0);
        if (payload.Length == 0) return false;

        if (LunaCapture.TryReadBytesField(payload, 1, out var inner) && inner.Length > 0
            && ParseRect(inner) is { } nested)
        {
            rect = nested;
            return true;
        }

        if (ParseRect(payload) is { } bare)
        {
            rect = bare;
            return true;
        }
        return false;
    }

    /// <summary><c>cmd 243 SWITCH_TRACK_TARGET</c> body - same geometry as <see cref="OpenWithRectBody"/>, without the timestamp.</summary>
    public static byte[] SwitchTargetBody(double x, double y, double widthPercent, double heightPercent)
    {
        var o = new List<byte>(20);
        ProtoVarint.WriteFloatField(o, 1, (float)x);
        ProtoVarint.WriteFloatField(o, 2, (float)y);
        ProtoVarint.WriteFloatField(o, 3, (float)widthPercent);
        ProtoVarint.WriteFloatField(o, 4, (float)heightPercent);
        return o.ToArray();
    }

    /// <summary>
    /// The tracked rectangle inside one frame. <c>TrackRect</c> in the map: four floats. The unit is
    /// whatever the camera sends - the <c>0x85</c> frames are the only place it appears, so the UI
    /// treats it as normalized frame coordinates and the raw values are logged once per state change.
    /// </summary>
    public sealed record TrackRect(float X, float Y, float Width, float Height)
    {
        public bool IsEmpty => Width <= 0 || Height <= 0;

        /// <summary>Invariant culture: these numbers travel into logs, the IPC status and the preview's
        /// box overlay - a German decimal comma in a machine-read field is a bug waiting to happen.</summary>
        public override string ToString() => string.Format(CultureInfo.InvariantCulture,
            "x={0:0.##} y={1:0.##} w={2:0.##} h={3:0.##}", X, Y, Width, Height);
    }

    /// <summary>
    /// A <c>StreamTrackData</c> payload from a <c>0x85</c> media frame -
    /// <c>{1: timestamp, 2: track_state, 3: track_result, 4: repeated TrackRect, 5: repeated candidate}</c>.
    /// </summary>
    /// <param name="Timestamp">Field 1 - the camera's own timestamp for this sample.</param>
    /// <param name="State">Field 2 - <see cref="PtzTrackState"/>.</param>
    /// <param name="Result">Field 3 - the camera's tracking result code (raw; no enum in the map).</param>
    /// <param name="Rect">First entry of field 4 - the subject box, null when the frame carries none.</param>
    /// <param name="Candidates">Number of entries in field 5 - the alternative subjects the camera sees.</param>
    public sealed record TrackData(ulong Timestamp, PtzTrackState State, ulong Result, TrackRect? Rect, int Candidates)
    {
        /// <summary>True while the camera is holding a subject (<see cref="PtzTrackState.Active"/> or
        /// <see cref="PtzTrackState.Recovering"/>) - the UI's tracking lamp.</summary>
        public bool IsTracking => State is PtzTrackState.Active or PtzTrackState.Recovering;

        public string Describe() => Rect is null ? $"{State}" : $"{State} {Rect}";
    }

    /// <summary>Parse a <c>0x85</c> media payload. False when the body has no state field at all.</summary>
    public static bool TryParseTrackData(ReadOnlySpan<byte> payload, out TrackData data)
    {
        data = new TrackData(0, PtzTrackState.Unknown, 0, null, 0);
        if (payload.Length == 0) return false;

        ulong timestamp = 0, state = 0, result = 0;
        TrackRect? rect = null;
        int candidates = 0;
        bool sawState = false;

        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) break;
            switch (wire)
            {
                case 0:
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var v)) return sawState;
                    if (field == 1) timestamp = v;
                    else if (field == 2) { state = v; sawState = true; }
                    else if (field == 3) result = v;
                    break;
                case 2:
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) return sawState;
                    int end = pos + (int)len;
                    if (end > payload.Length) return sawState;
                    if (field == 4)
                    {
                        rect ??= ParseRect(payload.Slice(pos, (int)len));
                    }
                    else if (field == 5)
                    {
                        candidates++;
                    }
                    pos = end;
                    break;
                case 5: pos += 4; if (pos > payload.Length) return sawState; break;
                case 1: pos += 8; if (pos > payload.Length) return sawState; break;
                default: return sawState;
            }
        }

        data = new TrackData(timestamp, (PtzTrackState)state, result, rect, candidates);
        return sawState;
    }

    /// <summary>A <c>TrackRect{1: x, 2: y, 3: width, 4: height}</c> - four fixed32 floats.</summary>
    private static TrackRect? ParseRect(ReadOnlySpan<byte> payload)
    {
        float x = 0, y = 0, w = 0, h = 0;
        bool any = false;
        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) break;
            if (wire == 5)
            {
                if (!ProtoVarint.TryReadFloatAt(payload, ref pos, out var f)) break;
                switch (field)
                {
                    case 1: x = f; any = true; break;
                    case 2: y = f; any = true; break;
                    case 3: w = f; any = true; break;
                    case 4: h = f; any = true; break;
                }
            }
            else if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out _)) break;
            }
            else break;
        }
        return any ? new TrackRect(x, y, w, h) : null;
    }

    /// <summary>
    /// The <c>8315</c> report (<c>PtzTrackStateReport</c>):
    /// <c>{1: track_state, 2: end_reason, 3: detect_countdown, 4: detect_count}</c>.
    /// </summary>
    /// <param name="State">Field 1 - <see cref="PtzTrackState"/>.</param>
    /// <param name="EndReason">Field 2 - <see cref="TrackEndReason"/>, only meaningful at
    /// <see cref="PtzTrackState.End"/>.</param>
    /// <param name="DetectCountdown">Field 3 - seconds left of the auto-detect window.</param>
    /// <param name="DetectCount">Field 4 - how many subjects the camera found while detecting.</param>
    public sealed record TrackReport(PtzTrackState State, TrackEndReason EndReason, ulong DetectCountdown, ulong DetectCount)
    {
        public bool IsTracking => State is PtzTrackState.Active or PtzTrackState.Recovering;
    }

    /// <summary>Read a <c>8315</c> / <c>cmd 239</c> report. False when the body names no state.</summary>
    public static bool TryParseReport(ReadOnlySpan<byte> payload, out TrackReport report)
    {
        report = new TrackReport(PtzTrackState.Unknown, TrackEndReason.Unknown, 0, 0);
        if (payload.Length == 0) return false;

        var f = ProtoVarint.ReadVarintFields(payload);
        if (f.Count == 0)
        {
            // cmd 239 answers wrapped: GetPtzTrackStateResp{1: report}.
            if (!LunaCapture.TryReadBytesField(payload, 1, out var inner) || inner.Length == 0) return false;
            f = ProtoVarint.ReadVarintFields(inner);
            if (f.Count == 0) return false;
        }

        ulong state = 0, reason = 0, countdown = 0, count = 0;
        foreach (var (field, value) in f)
        {
            switch (field)
            {
                case 1: state = value; break;
                case 2: reason = value; break;
                case 3: countdown = value; break;
                case 4: count = value; break;
            }
        }
        report = new TrackReport((PtzTrackState)state, (TrackEndReason)reason, countdown, count);
        return true;
    }
}
