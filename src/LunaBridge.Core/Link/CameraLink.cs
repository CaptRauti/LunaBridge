using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Link;

public sealed class CameraLinkOptions
{
    public string Host { get; init; } = "192.168.42.1";
    public int Port { get; init; } = 6666;
    public bool SendAuthCheck { get; init; } = false; // cmd 39: no reply on the real camera
    public bool WakeGimbal { get; init; } = true;      // cmd 118 {1:5}
    public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(8);
    public TimeSpan ReconnectDelay { get; init; } = TimeSpan.FromSeconds(2);
}

public sealed record VideoAccessUnit(byte[] Data, long TimestampMs);

/// <summary>
/// Owns the TCP 6666 UCD2 session against a Luna Ultra: connect, handshake
/// (cmd 118, cmd 1), then demux incoming media frames and raise the video
/// access units. Auto-reconnects until the token is cancelled.
/// </summary>
public sealed class CameraLink : IAsyncDisposable
{
    private readonly CameraLinkOptions _opt;
    private TcpClient? _client;
    private NetworkStream? _stream;

    public CameraLink(CameraLinkOptions? opt = null) => _opt = opt ?? new();

    public bool IsConnected { get; private set; }
    public int StreamWidth { get; private set; }
    public int StreamHeight { get; private set; }
    public int StreamFps { get; private set; }
    public long VideoAusReceived { get; private set; }
    public long BytesReceived { get; private set; }

    public event Action<VideoAccessUnit>? VideoFrame;
    public event Action<int, int, int>? StreamGeometry; // width, height, fps
    public event Action<string>? Log;

    public async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ConnectAsync(ct);
                await PumpAsync(ct);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                Log?.Invoke($"link error: {ex.Message}");
            }
            finally
            {
                IsConnected = false;
                DisposeClient();
            }

            if (ct.IsCancellationRequested) break;
            Log?.Invoke($"reconnecting in {_opt.ReconnectDelay.TotalSeconds:0.#}s ...");
            try { await Task.Delay(_opt.ReconnectDelay, ct); } catch { break; }
        }
    }

    private async Task ConnectAsync(CancellationToken ct)
    {
        var client = new TcpClient { NoDelay = true };
        var connect = client.ConnectAsync(IPAddress.Parse(_opt.Host), _opt.Port);
        var winner = await Task.WhenAny(connect, Task.Delay(_opt.ConnectTimeout, ct));
        if (winner != connect) throw new TimeoutException($"connect to {_opt.Host}:{_opt.Port} timed out");
        await connect;
        _client = client;
        _stream = client.GetStream();
        IsConnected = true;
        Log?.Invoke($"connected to {_opt.Host}:{_opt.Port}");
    }

    private async Task PumpAsync(CancellationToken ct)
    {
        var parser = new Ucd2StreamParser();
        var buf = new byte[64 * 1024];
        byte seq = 0;
        var writeLock = new SemaphoreSlim(1, 1);

        async Task SendAsync(ushort code, uint id, byte[] payload)
        {
            var body = LunaCommands.BuildMessageBody(code, id, payload, request: true);
            var frame = Ucd2Codec.Encode(Ucd2FrameType.Message, seq++, body);
            await writeLock.WaitAsync(ct);
            try { await _stream!.WriteAsync(frame, ct); await _stream!.FlushAsync(ct); }
            finally { writeLock.Release(); }
            Log?.Invoke($"-> cmd {code}");
        }

        // handshake: give the camera a moment, then wake + start live
        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(600, ct);
                if (_opt.SendAuthCheck) await SendAsync(LunaCommands.AuthCheck, 1, Array.Empty<byte>());
                if (_opt.WakeGimbal) { await SendAsync(LunaCommands.WakeGimbal, 2, new byte[] { 0x08, 0x05 }); await Task.Delay(400, ct); }
                await SendAsync(LunaCommands.StartLive, 3, LunaCommands.LiveStartBody());
            }
            catch (Exception ex) { Log?.Invoke($"handshake error: {ex.Message}"); }
        }, ct);

        while (!ct.IsCancellationRequested)
        {
            int n = await _stream!.ReadAsync(buf, ct);
            if (n == 0) throw new IOException("camera closed the connection");
            BytesReceived += n;
            parser.Append(buf.AsSpan(0, n));
            while (parser.TryRead(out var frame) && frame is not null)
            {
                switch (frame.Type)
                {
                    case Ucd2FrameType.Media:
                        if (LunaMediaPayload.TryParse(frame, out var p) && p is not null
                            && p.Subtype == LunaMediaSubtype.Video)
                        {
                            VideoAusReceived++;
                            VideoFrame?.Invoke(new VideoAccessUnit(p.Data, (long)p.TimestampMs));
                        }
                        break;
                    case Ucd2FrameType.Message:
                        if (LunaMessage.TryParse(frame, out var m) && m is not null)
                            HandleMessage(m);
                        break;
                }
            }
        }
    }

    private void HandleMessage(LunaMessage m)
    {
        if (m.Code == LunaCommands.StreamInfo) // notification 8234
        {
            var w = ProtoVarint.GetField(m.Payload, 2);
            var h = ProtoVarint.GetField(m.Payload, 3);
            var f = ProtoVarint.GetField(m.Payload, 4);
            if (w.HasValue && h.HasValue)
            {
                StreamWidth = (int)w.Value; StreamHeight = (int)h.Value; StreamFps = (int)(f ?? 0);
                Log?.Invoke($"stream geometry: {StreamWidth}x{StreamHeight} @ {StreamFps}");
                StreamGeometry?.Invoke(StreamWidth, StreamHeight, StreamFps);
            }
        }
        else
        {
            Log?.Invoke($"<- msg code={m.Code} id=0x{m.RawMessageId:X8} len={m.Payload.Length}");
        }
    }

    private void DisposeClient()
    {
        try { _stream?.Dispose(); } catch { }
        try { _client?.Dispose(); } catch { }
        _stream = null; _client = null;
    }

    public async ValueTask DisposeAsync()
    {
        DisposeClient();
        await Task.CompletedTask;
    }
}
