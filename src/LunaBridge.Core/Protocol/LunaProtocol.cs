using System.Buffers.Binary;

namespace LunaBridge.Core.Protocol;

/// <summary>Command codes and helpers for UCD2 Message frames (type 0x04).</summary>
public static class LunaCommands
{
    public const ushort StartLive = 1;      // cmd 1: enable live preview
    public const ushort StopLive = 2;       // cmd 2
    public const ushort SetOptions = 7;     // cmd 7
    public const ushort GetOptions = 8;     // cmd 8
    /// <summary>cmd 9 <c>SET_PHOTOGRAPHY_OPTIONS</c> - carries the zoom (type 53), see <see cref="LunaPhotography"/>.</summary>
    public const ushort SetPhotographyOptions = 9;
    /// <summary>cmd 10 <c>GET_PHOTOGRAPHY_OPTIONS</c> - the zoom read-back.</summary>
    public const ushort GetPhotographyOptions = 10;
    public const ushort CaptureStatus = 15; // cmd 15
    public const ushort AuthCheck = 39;     // cmd 39
    public const ushort WakeGimbal = 118;   // cmd 118 {1:5} - wakes folded gimbal before live
    public const ushort RequestWakeup = 248; // cmd 248 {1:1} - REQUEST_WAKEUP (WakeupTrigger ALBUM_PAGE)
    public const ushort PreviewModeSet = 128;// cmd 128 - preview mode
    public const ushort PreviewModeGet = 129;// cmd 129 - read-only query, used as heartbeat
    public const ushort OpenOled = 49;      // cmd 49 - camera screen on
    // --- app's camera-live pipeline (from the APK, DeviceSdkDriverFacade) ---
    public const ushort SetCameraLivePrepare = 221; // cmd 221 - prepare camera live (empty body)
    public const ushort StartCameraLive = 137;      // cmd 137 - start camera live (empty body)
    public const ushort StopCameraLive = 144;       // cmd 144 - stop camera live
    public const ushort StreamIframe = 105;         // cmd 105 - _IFRAME_REQUEST
    public const ushort GetStorage = 166;           // cmd 166 - read card state / free space
    // --- file/album access (from the APK, see the protocol map: PHONE_COMMAND_*_FILE*) ---
    public const ushort GetFileExtra = 11;          // cmd 11  - per-file extra metadata (gyro options etc.)
    public const ushort DeleteFiles = 12;           // cmd 12  - delete files on the card
    public const ushort GetFileList = 13;           // cmd 13  - list media on the card (GetFileList/GetFileListResp)
    public const ushort GetMiniThumbnail = 30;      // cmd 30  - small thumbnail bytes for one uri
    public const ushort GetFileInfoList = 38;       // cmd 38  - file paths + metadata blob (FileInfo_List)
    public const ushort GetFileContent = 290;       // cmd 290 - random-access read of a file (start/length)
    public const ushort RegisterDownloadClient = 285; // cmd 285 - announce this PC as a download client
    public const ushort GimbalControl = 226;        // cmd 226 - real gimbal control (GimbalAction)
    public const ushort SwitchLiveStream = 250;     // cmd 250 - switch live feed between clients
    public const ushort ResponseOk = 200;   // response code 200 (binary, not HTTP)
    public const ushort StreamInfo = 8234;  // notification after cmd 1: {2:w, 3:h, 4:rate, 5:1}
    /// <summary>
    /// Notification 8334 <c>PHOTOGRAPHY_OPTIONS_CHANGED</c>: <c>{1:type, 2:{&lt;field&gt;: value}, 3:function_mode}</c>.
    /// The camera sends it when it changes an option itself - e.g. a mode change resets the zoom to
    /// <c>1.0</c> and reports <c>{1:53, 2:{53:1.0}, 3:&lt;previous mode&gt;}</c>.
    /// </summary>
    public const ushort PhotographyOptionsChanged = 8334;

    /// <summary>Request-flag bit set by the request builder (messageId OR 0x80000000).</summary>
    public const uint RequestFlag = 0x80000000u;
    public const uint MessageIdMask = 0x3FFFFFFFu;

    /// <summary>
    /// The exact captured live-start protobuf body (official app, fw 1.1.15):
    ///   10 01 20 80 f7 02 38 2b 50 0e 60 01
    /// Decodes to fields 2=1, 4=48000, 7=43, 10=14, 12=1.
    /// </summary>
    public static byte[] LiveStartBody() =>
        new byte[] { 0x10, 0x01, 0x20, 0x80, 0xf7, 0x02, 0x38, 0x2b, 0x50, 0x0e, 0x60, 0x01 };

    /// <summary>
    /// cmd 226 <c>GIMBAL_CONTROL</c> body moving the head to its **start pose**:
    /// <c>GimbalControl{gimbal_action: 2}</c> = <c>GimbalAction BACK_CENTER = 2</c>.
    /// Live-verified on fw 1.1.15: answers <c>code=200</c>. Note cmd 118 {1:5} is NOT a
    /// gimbal command (it is SET_ACCESS_CAMERA_FILE_STATE) - see the skill.
    /// </summary>
    public static byte[] GimbalBackCenterBody() => new byte[] { 0x08, 0x02 };

    /// <summary>Build a type-4 Message frame body: 9-byte inner header + protobuf payload.</summary>
    public static byte[] BuildMessageBody(ushort code, uint messageId, ReadOnlySpan<byte> protobuf, bool request = true)
    {
        var body = new byte[Ucd2Frame.InnerHeaderLength + protobuf.Length];
        Span<byte> s = body;
        BinaryPrimitives.WriteUInt16LittleEndian(s.Slice(0, 2), code);
        s[2] = 0x02; // content type = protobuf
        uint id = request ? (messageId | RequestFlag) : messageId;
        BinaryPrimitives.WriteUInt32LittleEndian(s.Slice(3, 4), id);
        // s[7..8] reserved zero
        protobuf.CopyTo(s.Slice(Ucd2Frame.InnerHeaderLength));
        return body;
    }
}

/// <summary>A decoded type-4 command/response message.</summary>
public sealed class LunaMessage
{
    public ushort Code { get; init; }
    public uint RawMessageId { get; init; }
    public uint MessageId => RawMessageId & LunaCommands.MessageIdMask;
    public bool IsRequest => (RawMessageId & LunaCommands.RequestFlag) != 0;
    public byte[] Payload { get; init; } = Array.Empty<byte>();
    public bool IsOk => Code == LunaCommands.ResponseOk;

    public static bool TryParse(Ucd2Frame frame, out LunaMessage? message)
    {
        message = null;
        if (frame.Type != Ucd2FrameType.Message) return false;
        if (frame.Body.Length < Ucd2Frame.InnerHeaderLength) return false;
        var b = frame.Body;
        message = new LunaMessage
        {
            Code = BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(0, 2)),
            RawMessageId = BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(3, 4)),
            Payload = b.AsSpan(Ucd2Frame.InnerHeaderLength).ToArray(),
        };
        return true;
    }
}

/// <summary>Media-frame subtypes seen on UCD2 type-1 frames.</summary>
public static class LunaMediaSubtype
{
    public const byte Video = 0x20;      // HEVC Annex-B access unit
    public const byte Imu = 0x30;        // u64 ms + 6 x f64 (accel g, gyro rad/s)
    public const byte Shutter = 0x40;    // f64 seconds
    public const byte DeepTrack = 0x85;  // protobuf {1:ms, 2:state, 4:{x,y,w,h}}
}

/// <summary>Per-packet type-1 media header: subtype:u8 | timestamp:u64le(ms) | data.</summary>
public sealed class LunaMediaPayload
{
    public byte Subtype { get; init; }
    public ulong TimestampMs { get; init; }
    public byte[] Data { get; init; } = Array.Empty<byte>();

    public static bool TryParse(Ucd2Frame frame, out LunaMediaPayload? payload)
    {
        payload = null;
        if (frame.Type != Ucd2FrameType.Media) return false;
        if (frame.Body.Length < Ucd2Frame.InnerHeaderLength) return false;
        var b = frame.Body;
        payload = new LunaMediaPayload
        {
            Subtype = b[0],
            TimestampMs = BinaryPrimitives.ReadUInt64LittleEndian(b.AsSpan(1, 8)),
            Data = b.AsSpan(Ucd2Frame.InnerHeaderLength).ToArray(),
        };
        return true;
    }

    public static byte[] BuildBody(byte subtype, ulong timestampMs, ReadOnlySpan<byte> data)
    {
        var body = new byte[Ucd2Frame.InnerHeaderLength + data.Length];
        body[0] = subtype;
        BinaryPrimitives.WriteUInt64LittleEndian(body.AsSpan(1, 8), timestampMs);
        data.CopyTo(body.AsSpan(Ucd2Frame.InnerHeaderLength));
        return body;
    }
}
