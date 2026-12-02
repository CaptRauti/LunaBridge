using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Mock;

/// <summary>
/// A fake Luna Ultra that speaks just enough UCD2 to exercise the client end to
/// end without hardware: it greets, answers control commands with 200, and on
/// "start live" (cmd 1) streams the supplied access units as type-1 media frames
/// (substream 0x20), timestamps 40 ms apart (25 fps).
/// <para>
/// Zoom (option type 53) is answered for real, including the device's hard limit: the camera takes
/// 1.0..15.0 and <b>ignores</b> anything outside instead of clamping it (measured: 14.53x arrived,
/// 15.02x was dropped). A SET outside that range therefore gets an empty success list, which is how
/// the real camera distinguishes an applied value from a swallowed one.
/// </para>
/// </summary>
public sealed class MockCameraServer : IAsyncDisposable
{
    private readonly TcpListener _listener;
    private readonly IReadOnlyList<byte[]> _accessUnits;
    private readonly object _writeLock = new();
    private readonly object _zoomLock = new();
    private TcpClient? _client;
    private NetworkStream? _stream;
    private byte _seq;
    private readonly List<ushort> _codes = new();
    private double _zoom = 1.0;
    private double? _lastZoomRequested;
    private bool _lastZoomAccepted;

    public int Port { get; }

    /// <summary>The zoom the fake camera holds, in <b>camera</b> units (1.0..15.0).</summary>
    public double Zoom { get { lock (_zoomLock) return _zoom; } }

    /// <summary>The last zoom that arrived on the wire, in camera units - what a test asserts on to see
    /// whether display units were converted before sending.</summary>
    public double? LastZoomRequested { get { lock (_zoomLock) return _lastZoomRequested; } }

    /// <summary>Whether that last zoom was inside the wall and therefore applied.</summary>
    public bool LastZoomAccepted { get { lock (_zoomLock) return _lastZoomAccepted; } }

    /// <summary>Control command codes the client sent, in order (test diagnostics).</summary>
    public IReadOnlyList<ushort> ReceivedCodes { get { lock (_codes) return _codes.ToArray(); } }
    public int CountOf(ushort code) { lock (_codes) return _codes.Count(c => c == code); }

    /// <summary>True when cmd 118 arrived with body {1:1} - the app's "fold the head" signal.</summary>
    public bool ReceivedGimbalFold { get; private set; }
    public int FrameIntervalMs { get; init; } = 40;
    public bool LoopStream { get; init; }
    public byte VideoSubtype { get; init; } = LunaMediaSubtype.Video;

    public MockCameraServer(int port, IReadOnlyList<byte[]> accessUnits)
    {
        _accessUnits = accessUnits;
        _listener = new TcpListener(IPAddress.Loopback, port);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
    }

    /// <summary>Small synthetic access units - enough to test transport framing.</summary>
    public static IReadOnlyList<byte[]> SyntheticAccessUnits(int count = 10)
    {
        var list = new List<byte[]>(count);
        for (int i = 0; i < count; i++)
        {
            var nal = new byte[16];
            nal[0] = 0; nal[1] = 0; nal[2] = 0; nal[3] = 1; // start code
            nal[4] = 0x26; // HEVC NAL header (IDR_W_RADL-ish)
            nal[5] = 0x80; // first_slice_segment_in_pic_flag set
            for (int k = 6; k < nal.Length; k++) nal[k] = (byte)(i * 17 + k);
            list.Add(nal);
        }
        return list;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        using var client = await _listener.AcceptTcpClientAsync(ct);
        _client = client;
        _stream = client.GetStream();
        var parser = new Ucd2StreamParser();
        var readBuf = new byte[64 * 1024];
        Task? streaming = null;

        SendFrame(Ucd2FrameType.Stream, ReadOnlySpan<byte>.Empty); // empty greeting (type 05)

        try
        {
            while (!ct.IsCancellationRequested)
            {
                int n = await _stream.ReadAsync(readBuf, ct);
                if (n == 0) break;
                parser.Append(readBuf.AsSpan(0, n));
                while (parser.TryRead(out var frame) && frame is not null)
                {
                    if (!LunaMessage.TryParse(frame, out var msg) || msg is null) continue;
                    lock (_codes) _codes.Add(msg.Code);
                    if (msg.Code == LunaCommands.WakeGimbal && msg.Payload.Length == 2
                        && msg.Payload[0] == 0x08 && msg.Payload[1] == 0x01)
                        ReceivedGimbalFold = true;

                    byte[] reply = msg.Code switch
                    {
                        LunaCommands.SetPhotographyOptions => ApplyZoomSet(msg.Payload),
                        LunaCommands.GetPhotographyOptions => ZoomReport(),
                        _ => Array.Empty<byte>(),
                    };

                    // Reply 200 with the same message id (response flag cleared).
                    var body = LunaCommands.BuildMessageBody(
                        LunaCommands.ResponseOk, msg.MessageId, reply, request: false);
                    SendFrame(Ucd2FrameType.Message, body);

                    if (msg.Code == LunaCommands.StartLive)
                        streaming ??= Task.Run(() => StreamVideoAsync(ct), ct);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }

        if (streaming is not null)
        {
            try { await streaming; }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
        }
    }

    /// <summary>
    /// Applies a <c>SET_PHOTOGRAPHY_OPTIONS</c> the way the device does: 1.0..15.0 is taken, anything
    /// outside is ignored rather than clamped (measured: 14.53x arrived, 15.02x was dropped). The reply
    /// is the success list - empty when nothing was applied, which is how a caller can tell an accepted
    /// zoom from a swallowed one.
    /// </summary>
    private byte[] ApplyZoomSet(ReadOnlySpan<byte> payload)
    {
        bool asked = LunaPhotography.TryParseZoomScale(payload, out double zoom);
        bool accepted = asked && zoom >= LunaPhotography.ZoomMin && zoom <= LunaPhotography.ZoomMax;
        lock (_zoomLock)
        {
            _lastZoomRequested = asked ? zoom : null;
            _lastZoomAccepted = accepted;
            if (accepted) _zoom = zoom;
        }
        if (!accepted) return Array.Empty<byte>();
        var o = new List<byte>(2);
        ProtoVarint.WriteField(o, 1, LunaPhotography.ZoomScaleType);
        return o.ToArray();
    }

    /// <summary>Answers <c>GET_PHOTOGRAPHY_OPTIONS</c> with <c>{1: [53], 2: {53: zoom}}</c>.</summary>
    private byte[] ZoomReport()
    {
        var inner = new List<byte>(10);
        ProtoVarint.WriteDoubleField(inner, LunaPhotography.ZoomScaleField, Zoom);
        var o = new List<byte>(inner.Count + 6);
        ProtoVarint.WriteField(o, 1, LunaPhotography.ZoomScaleType);
        ProtoVarint.WriteTag(o, 2, 2);
        ProtoVarint.WriteValue(o, (ulong)inner.Count);
        o.AddRange(inner);
        return o.ToArray();
    }

    private async Task StreamVideoAsync(CancellationToken ct)
    {
        do
        {
            ulong ts = 0;
            foreach (var au in _accessUnits)
            {
                if (ct.IsCancellationRequested) return;
                var body = LunaMediaPayload.BuildBody(VideoSubtype, ts, au);
                try { SendFrame(Ucd2FrameType.Media, body); }
                catch (IOException) { return; }              // client went away
                catch (ObjectDisposedException) { return; }
                ts += (ulong)FrameIntervalMs;
                try { await Task.Delay(FrameIntervalMs, ct); }
                catch (OperationCanceledException) { return; }
            }
        } while (LoopStream && !ct.IsCancellationRequested);
    }

    private void SendFrame(Ucd2FrameType type, ReadOnlySpan<byte> body)
    {
        var frame = Ucd2Codec.Encode(type, _seq++, body);
        lock (_writeLock)
        {
            _stream!.Write(frame, 0, frame.Length);
            _stream.Flush();
        }
    }

    public async ValueTask DisposeAsync()
    {
        try { _client?.Dispose(); } catch { }
        try { _listener.Stop(); } catch { }
        await Task.CompletedTask;
    }
}
