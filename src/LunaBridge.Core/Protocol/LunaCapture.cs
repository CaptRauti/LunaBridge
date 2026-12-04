namespace LunaBridge.Core.Protocol;

/// <summary>
/// The camera's own recording modes (<c>CaptureMode</c>) - the value that travels in field 1 of
/// <c>cmd 4 START_CAPTURE</c> and in field 2 of <c>cmd 5 STOP_CAPTURE</c>.
/// </summary>
/// <remarks>
/// Values taken from the APK's protobuf map (<c>CaptureMode</c>). Only <see cref="Normal"/> is
/// measured on the device so far: <c>cmd 4</c> with body <c>0801</c> put the camera into
/// <c>NORMAL_CAPTURE</c> and produced a real file, see <see cref="LunaCapture"/>.
/// </remarks>
public enum CaptureMode
{
    Unknown = 0,
    Normal = 1,
    BulletTime = 2,
    Hdr = 3,
    TimeShift = 4,
    SuperVideo = 5,
    LoopRecording = 6,
    Fpv = 7,
    Movie = 8,
    SlowMotion = 9,
    Selfie = 10,
    PureVideo = 11,
    DashCam = 12,
    Ptz = 13,
    Mosquito = 14,
    ConcertVideo = 15,
    DualSceneVideo = 16,
}

/// <summary>
/// <c>CameraCaptureState</c> - what the camera is doing right now, as reported in field 1 of
/// <c>CameraCaptureStatus</c> (notification <c>8208</c>, reply to <c>cmd 15</c>).
/// <see cref="NotCapture"/> means idle; every other value is a running capture of that kind.
/// </summary>
public enum CaptureState
{
    NotCapture = 0,
    NormalCapture = 1,
    TimelapseCapture = 2,
    IntervalShootingCapture = 3,
    SingleShooting = 4,
    HdrShooting = 5,
    SelfTimerShooting = 6,
    BulletTimeCapture = 7,
    SettingsNewValue = 8,
    HdrCapture = 9,
    BurstShooting = 10,
    StaticTimelapseShooting = 11,
    IntervalVideoCapture = 12,
    TimeShiftCapture = 13,
    AebNightShooting = 14,
    SinglePowerPanoShooting = 15,
    HdrPowerPanoShooting = 16,
    SuperNormalCapture = 17,
    LoopRecordingCapture = 18,
    StarlapseShooting = 19,
    FpvRecordingCapture = 20,
    MovieRecordingCapture = 21,
    SlowMotionCapture = 22,
    SelfieRecordingCapture = 23,
    PureRecordingCapture = 24,
    PreRecord = 25,
    TimeRecording = 26,
    TimeIntervalShooting = 27,
    PreRecordStop = 28,
    DashCam = 29,
    PtzRecord = 30,
    MosquitoShooting = 31,
    GimbalPanoShooting = 32,
    ConcertVideoCapture = 33,
    PortraitPhotoShooting = 34,
    PortraitVideoCapture = 35,
}

/// <summary>
/// <c>CameraRecordState</c> - the finer-grained recording state of notification <c>8230</c>
/// (<c>RecordStatus</c>). <see cref="Recording"/> is the one that means "the card is being written".
/// </summary>
public enum RecordState
{
    Idle = 0,
    Ready = 1,
    PrepareRec = 2,
    Start = 3,
    Recording = 4,
    Stop = 5,
    Saved = 6,
    Exposuring = 7,
    PrepareCap = 8,
    Pause = 9,
}

/// <summary>
/// Recording control on the camera, next to the live stream - not instead of it.
/// </summary>
/// <remarks>
/// <para>
/// <b>Measured on the device (fw 1.1.15, 2026-12-04), camera 1, live stream running:</b>
/// <list type="bullet">
/// <item><c>cmd 4</c> body <c>0801</c> (mode = <see cref="CaptureMode.Normal"/>) answers <c>code=200</c>
/// with an empty body and the camera starts recording. The live stream keeps running throughout -
/// 29.7 fps before, one second at 21.8 fps while the camera spins the recording up, then 29.7 fps
/// again. So recording in parallel to the stream works.</item>
/// <item>The camera announces the start itself: notification <c>8208</c> with
/// <c>0801 1000 3800</c> = <c>{1: state=1 NORMAL_CAPTURE, 2: capture_time=0, 7: exposure_mode=0}</c>.
/// The same body shape is the reply to <c>cmd 15</c>, so one parser serves both.</item>
/// <item>Field 2 is the elapsed recording time in <b>seconds</b>: four seconds after the start the
/// read-back said <c>0A06 0801 1004 5000</c> (state 1, time 4). That is the counter the UI shows.</item>
/// <item><c>cmd 5</c> body <c>1001</c> (field 2 = mode <see cref="CaptureMode.Normal"/>) stops it and
/// answers with the file the camera wrote: <c>0A2C 0A2A "/DCIM/Camera01/VID_20261204_102600_029.mp4"</c>
/// (46 bytes, <c>StopCaptureResp{1: Video{2: uri}}</c>). That string is the proof a recording really
/// happened - <c>code=200</c> alone would only mean "accepted".</item>
/// <item>After the stop <c>cmd 15</c> reads <c>{1: state=0}</c> again and the camera sends <c>8208</c>
/// with state 0. No <c>8201 CAPTURE_STOPPED</c> arrived; the reply to <c>cmd 5</c> is the stop signal.</item>
/// </list>
/// </para>
/// <para>
/// The mode we start with must be the camera's current function mode, otherwise the request means a
/// different recording than the operator sees. <see cref="CaptureMode.Normal"/> is the plain video
/// mode; the camera's own answer (state + mode) is what the UI reports back, so a mismatch shows up
/// instead of being papered over.
/// </para>
/// </remarks>
public static class LunaCapture
{
    /// <summary><c>cmd 4 START_CAPTURE</c>.</summary>
    public const ushort StartCapture = 4;

    /// <summary><c>cmd 5 STOP_CAPTURE</c>.</summary>
    public const ushort StopCapture = 5;

    /// <summary><c>cmd 15 GET_CURRENT_CAPTURE_STATUS</c> - reply carries a <see cref="CaptureStatus"/> in field 1.</summary>
    public const ushort GetCaptureStatus = 15;

    /// <summary>Notification <c>CAMERA_NOTIFICATION_CURRENT_CAPTURE_STATUS</c> - carries a <see cref="CaptureStatus"/>.</summary>
    public const ushort CurrentCaptureStatus = 8208;

    /// <summary>Notification <c>CAMERA_NOTIFICATION_RECORD_STATUS</c> - carries a <see cref="RecordStatusBody"/>.</summary>
    public const ushort RecordStatus = 8230;

    /// <summary>Notification <c>CAMERA_NOTIFICATION_CAPTURE_STOPPED</c> - error code + the finished video.</summary>
    public const ushort CaptureStopped = 8201;

    /// <summary>
    /// <c>StartCapture</c> body: <c>{1: mode}</c> - measured as <c>0801</c> for
    /// <see cref="CaptureMode.Normal"/>. Field 2 (<c>trigger_source</c>) and field 3
    /// (<c>config_revision</c>) are left out: the camera accepted the bare mode.
    /// </summary>
    public static byte[] StartBody(CaptureMode mode)
    {
        var o = new List<byte>(2);
        ProtoVarint.WriteField(o, 1, (ulong)mode);
        return o.ToArray();
    }

    /// <summary>
    /// <c>StopCapture</c> body: <c>{2: mode}</c> - measured as <c>1001</c>. The mode field sits in
    /// field <b>2</b> here, not field 1: field 1 is <c>extra_metadata</c> and the camera ignored a
    /// stop sent as <c>{1: 1}</c> in the reference project. The stop must name the same mode the
    /// recording runs in.
    /// </summary>
    public static byte[] StopBody(CaptureMode mode)
    {
        var o = new List<byte>(2);
        ProtoVarint.WriteField(o, 2, (ulong)mode);
        return o.ToArray();
    }

    /// <summary>
    /// The running capture as the camera reports it (<c>CameraCaptureStatus</c>, fields 1, 2, 7 and 10
    /// of the 18). Everything else in that message belongs to timelapse/interval modes we do not drive.
    /// </summary>
    /// <param name="State">Field 1 - <see cref="CaptureState.NotCapture"/> when idle.</param>
    /// <param name="CaptureTimeSeconds">Field 2 - elapsed capture time in seconds.</param>
    /// <param name="ExposureMode">Field 7 - the camera's own exposure mode counter (0 in every
    /// measurement so far, so nothing is derived from it).</param>
    /// <param name="Submode">Field 10 - <c>CaptureStateSubmode</c>. Measured: the <c>cmd 4</c> reply carries
    /// <c>5</c> here while the <c>cmd 15</c> read-back carries <c>0</c>, so it is not elapsed time and
    /// nothing is derived from it.</param>
    public sealed record CaptureStatus(
        CaptureState State,
        uint CaptureTimeSeconds,
        uint ExposureMode,
        uint Submode)
    {
        /// <summary>True while the camera is capturing anything - the UI's recording lamp.</summary>
        public bool IsCapturing => State != CaptureState.NotCapture;

        /// <summary>Short line for the UI and the log, e.g. <c>NORMAL_CAPTURE 4 s</c>.</summary>
        public string Describe() => IsCapturing
            ? $"{State} {CaptureTimeSeconds} s"
            : "bereit";
    }

    /// <summary>
    /// Read a <c>CameraCaptureStatus</c> from a body. Accepts both shapes seen in practice: the bare
    /// message (<c>cmd 15</c> reply and the <c>8208</c> notification both carry it directly) and the
    /// wrapped <c>GetCurrentCaptureStatusResp{1: status}</c>. False when the body names no state at all -
    /// an empty or unrelated reply must not read as "idle".
    /// </summary>
    public static bool TryParseStatus(ReadOnlySpan<byte> payload, out CaptureStatus status)
    {
        status = new CaptureStatus(CaptureState.NotCapture, 0, 0, 0);
        if (payload.Length == 0) return false;

        var fields = ProtoVarint.ReadVarintFields(payload);
        if (fields.Count > 0)
        {
            status = new CaptureStatus(
                (CaptureState)Value(fields, 1),
                (uint)Value(fields, 2),
                (uint)Value(fields, 7),
                (uint)Value(fields, 10));
            return true;
        }

        // Wrapped: {1: CameraCaptureStatus}. One level is enough - the map has no deeper nesting here.
        if (TryReadBytesField(payload, 1, out var inner) && inner.Length > 0)
        {
            var nested = ProtoVarint.ReadVarintFields(inner);
            if (nested.Count > 0)
            {
                status = new CaptureStatus(
                    (CaptureState)Value(nested, 1),
                    (uint)Value(nested, 2),
                    (uint)Value(nested, 7),
                    (uint)Value(nested, 10));
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// The file the camera wrote, out of the stop reply's body. <b>Measured</b> as
    /// <c>0A2C 0A2A "/DCIM/Camera01/VID_20261204_104117_030.mp4"</c> - that is
    /// <c>{1: {1: uri}}</c>, <b>two</b> levels of field 1, not the <c>{1: Video{2: uri}}</c> the map
    /// suggested. Null when the body carries no URI - a stop that produced no file, or a camera that
    /// only said "accepted".
    /// </summary>
    public static string? TryParseStoppedFile(ReadOnlySpan<byte> payload)
    {
        if (!TryReadBytesField(payload, 1, out var outer)) return null;
        // Measured shape: the outer field 1 is a message whose own field 1 is the URI string.
        string? candidate =
            TryReadBytesField(outer, 1, out var inner) && inner.Length > 0 && IsPrintable(inner) ? Utf8(inner)
            : TryReadBytesField(outer, 2, out var uri) && uri.Length > 0 && IsPrintable(uri) ? Utf8(uri)
            : outer.Length > 0 && IsPrintable(outer) ? Utf8(outer)
            : null;
        // A path, not just any printable text: this also runs over every code=200 message the camera
        // sends, and a stray "NormalCapture" or a settings page must never pass as a finished recording.
        return candidate is not null && LooksLikeMediaPath(candidate) ? candidate : null;
    }

    /// <summary>Rooted path with an extension in its last segment - what the camera names a recording.</summary>
    private static bool LooksLikeMediaPath(string s)
    {
        if (s.Length < 6) return false;
        int slash = Math.Max(s.LastIndexOf('/'), s.LastIndexOf('\\'));
        bool rooted = s[0] == '/' || s[0] == '\\' || (s.Length > 2 && s[1] == ':');
        return rooted && slash > 0 && s.IndexOf('.', slash) > slash + 1;
    }

    /// <summary><c>RecordStatus</c> (notification <c>8230</c>) - fields 1, 2 and 4 of the message.</summary>
    /// <param name="State">Field 1 - <see cref="RecordState"/>, <see cref="RecordState.Recording"/> while writing.</param>
    /// <param name="TimeSeconds">Field 2 - the record clock.</param>
    /// <param name="CaptureMode">Field 4 - the mode the camera believes it is in.</param>
    public sealed record RecordStatusBody(RecordState State, uint TimeSeconds, uint CaptureMode);

    /// <summary>Read a <c>RecordStatus</c> (notification <c>8230</c>).</summary>
    public static bool TryParseRecordStatus(ReadOnlySpan<byte> payload, out RecordStatusBody status)
    {
        status = new RecordStatusBody(RecordState.Idle, 0, 0);
        if (payload.Length == 0) return false;
        var f = ProtoVarint.ReadVarintFields(payload);
        if (f.Count == 0) return false;
        status = new RecordStatusBody((RecordState)Value(f, 1), (uint)Value(f, 2), (uint)Value(f, 4));
        return true;
    }

    private static ulong Value(List<(int Field, ulong Value)> fields, int field)
    {
        foreach (var (f, v) in fields) if (f == field) return v;
        return 0;
    }

    /// <summary>Read one length-delimited field; false when it is absent or runs past the end.</summary>
    internal static bool TryReadBytesField(ReadOnlySpan<byte> data, int wanted, out ReadOnlySpan<byte> value)
    {
        value = default;
        int pos = 0;
        while (pos < data.Length)
        {
            if (!ProtoVarint.TryReadTag(data, ref pos, out int field, out int wire)) return false;
            if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(data, ref pos, out _)) return false;
            }
            else if (wire == 2)
            {
                if (!ProtoVarint.TryReadValue(data, ref pos, out var len)) return false;
                int end = pos + (int)len;
                if (end > data.Length) return false;
                if (field == wanted) { value = data.Slice(pos, (int)len); return true; }
                pos = end;
            }
            else if (wire == 5) { pos += 4; if (pos > data.Length) return false; }
            else if (wire == 1) { pos += 8; if (pos > data.Length) return false; }
            else return false;
        }
        return false;
    }

    private static string Utf8(ReadOnlySpan<byte> bytes) => System.Text.Encoding.UTF8.GetString(bytes);

    private static bool IsPrintable(ReadOnlySpan<byte> bytes)
    {
        foreach (var b in bytes) if (b < 0x20 || b > 0x7E) return false;
        return true;
    }
}
