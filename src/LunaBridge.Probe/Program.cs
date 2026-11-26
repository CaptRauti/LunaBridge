using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Video;
using LunaBridge.Core.Imaging;

// lunabridge-probe — talk to a real Luna Ultra over TCP 6666.
//
//   lunabridge-probe [--ip 192.168.42.1] [--port 6666] [--seconds 15]
//                    [--out preview.hevc] [--listen] [--osc]

string ip = "192.168.42.1";
int port = 6666;
int seconds = 15;
string outFile = "preview.hevc";
bool listenOnly = false;
bool oscOnly = false;
bool ringSnapshot = false;
string ringName = FrameRing.DefaultName;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--ip": ip = args[++i]; break;
        case "--port": port = int.Parse(args[++i]); break;
        case "--seconds": seconds = int.Parse(args[++i]); break;
        case "--out": outFile = args[++i]; break;
        case "--listen": listenOnly = true; break;
        case "--osc": oscOnly = true; break;
        case "--ring-snapshot": ringSnapshot = true; break;
        case "--ring": ringName = args[++i]; break;
    }
}

Console.WriteLine($"lunabridge-probe -> {ip}:{port}  ({seconds}s, out={outFile})");

if (ringSnapshot)
{
    await RingSnapshotAsync(ringName, outFile, seconds);
    return;
}

if (oscOnly)
{
    await OscProbeAsync(ip);
    return;
}

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(seconds + 12));
using var client = new TcpClient();
client.NoDelay = true;

try
{
    var connect = client.ConnectAsync(IPAddress.Parse(ip), port);
    var winner = await Task.WhenAny(connect, Task.Delay(6000, cts.Token));
    if (winner != connect || !client.Connected)
        throw new TimeoutException("connect timed out");
    await connect;
}
catch (Exception ex)
{
    Console.WriteLine($"CONNECT FAILED: {ex.Message}");
    Console.WriteLine("Is the Wi-Fi joined and the camera awake? (ping 192.168.42.1)");
    return;
}

Console.WriteLine("CONNECTED.");

await using var stream = client.GetStream();
var parser = new Ucd2StreamParser();
var readBuf = new byte[64 * 1024];
byte seq = 0;
var writeLock = new object();
int msgFrames = 0, streamFrames = 0, mediaFrames = 0, videoAus = 0;
long videoBytes = 0;
var subtypeCounts = new Dictionary<byte, int>();
using var hevc = new FileStream(outFile, FileMode.Create, FileAccess.Write);

void Send(ushort code, uint id, byte[] payload)
{
    var body = LunaCommands.BuildMessageBody(code, id, payload, request: true);
    var frame = Ucd2Codec.Encode(Ucd2FrameType.Message, seq++, body);
    lock (writeLock) { stream.Write(frame, 0, frame.Length); stream.Flush(); }
    Console.WriteLine($"  -> cmd {code} id {id}  ({frame.Length} bytes)  {Convert.ToHexString(frame)}");
}

// Reader loop.
var reader = Task.Run(async () =>
{
    try
    {
        while (!cts.IsCancellationRequested)
        {
            int n = await stream.ReadAsync(readBuf, cts.Token);
            if (n == 0) { Console.WriteLine("  (camera closed the connection)"); break; }
            parser.Append(readBuf.AsSpan(0, n));
            while (parser.TryRead(out var frame) && frame is not null)
            {
                switch (frame.Type)
                {
                    case Ucd2FrameType.Message:
                        msgFrames++;
                        if (LunaMessage.TryParse(frame, out var m) && m is not null)
                            Console.WriteLine($"  <- MSG code={m.Code} id=0x{m.RawMessageId:X8} " +
                                              $"(req={m.IsRequest}) len={m.Payload.Length}" +
                                              (m.Payload.Length > 0 ? $"  {Convert.ToHexString(m.Payload.AsSpan(0, Math.Min(m.Payload.Length, 48)))}" : ""));
                        break;
                    case Ucd2FrameType.Media:
                        mediaFrames++;
                        if (LunaMediaPayload.TryParse(frame, out var p) && p is not null)
                        {
                            subtypeCounts[p.Subtype] = subtypeCounts.GetValueOrDefault(p.Subtype) + 1;
                            if (p.Subtype == LunaMediaSubtype.Video)
                            {
                                videoAus++; videoBytes += p.Data.Length;
                                hevc.Write(p.Data, 0, p.Data.Length);
                                if (videoAus <= 3 || videoAus % 50 == 0)
                                    Console.WriteLine($"  <- VIDEO AU #{videoAus}  ts={p.TimestampMs}ms  {p.Data.Length} bytes");
                            }
                        }
                        break;
                    default:
                        streamFrames++;
                        Console.WriteLine($"  <- stream/frame type={frame.Type} bodyLen={frame.Body.Length}");
                        break;
                }
            }
        }
    }
    catch (OperationCanceledException) { }
    catch (IOException) { }
    catch (Exception ex) { Console.WriteLine($"  reader error: {ex.Message}"); }
});

await Task.Delay(600, cts.Token);
if (!listenOnly)
{
    Console.WriteLine("Sending auth check (cmd 39)...");
    Send(LunaCommands.AuthCheck, 1, Array.Empty<byte>());
    await Task.Delay(400, cts.Token);

    Console.WriteLine("Waking gimbal (cmd 118 {1:5})...");
    Send(LunaCommands.WakeGimbal, 2, new byte[] { 0x08, 0x05 });
    await Task.Delay(400, cts.Token);

    Console.WriteLine("Starting live preview (cmd 1)...");
    Send(LunaCommands.StartLive, 3, LunaCommands.LiveStartBody());
}

await Task.Delay(TimeSpan.FromSeconds(seconds), cts.Token);
cts.Cancel();
try { await reader; } catch { }
try { await stream.WriteAsync(Array.Empty<byte>(), cts.Token); } catch { }

hevc.Flush();
Console.WriteLine();
Console.WriteLine("==== SUMMARY ====");
Console.WriteLine($"  message frames : {msgFrames}");
Console.WriteLine($"  stream frames  : {streamFrames}");
Console.WriteLine($"  media frames   : {mediaFrames}");
Console.WriteLine($"  video AUs      : {videoAus}  ({videoBytes} bytes -> {outFile})");
foreach (var kv in subtypeCounts.OrderBy(k => k.Key))
    Console.WriteLine($"    subtype 0x{kv.Key:X2}: {kv.Value}");

if (videoAus > 0)
{
    Console.WriteLine();
    var (ok, output) = Run("ffprobe",
        $"-hide_banner -loglevel error -show_entries stream=codec_name,width,height,avg_frame_rate,pix_fmt -of default=noprint_wrappers=1 \"{outFile}\"");
    Console.WriteLine(ok ? "ffprobe:\n" + output : "ffprobe not available / failed: " + output);
}

static (bool ok, string output) Run(string file, string argLine)
{
    try
    {
        var psi = new ProcessStartInfo(file, argLine)
        { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        using var p = Process.Start(psi)!;
        string o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
        p.WaitForExit(15000);
        return (p.ExitCode == 0, o.Trim());
    }
    catch (Exception ex) { return (false, ex.Message); }
}

static async Task RingSnapshotAsync(string name, string outFile, int seconds)
{
    Console.WriteLine($"opening frame ring '{name}' ...");
    using var ring = FrameRing.OpenWhenReady(name, TimeSpan.FromSeconds(Math.Max(5, seconds)));
    Console.WriteLine($"ring '{name}': {ring.Width}x{ring.Height}, stride={ring.Stride}, " +
                      $"{ring.Slots} slots, {ring.FrameBytes} bytes/frame");

    var nv12 = new byte[ring.FrameBytes];
    var rgb = new byte[ring.Width * ring.Height * 3];

    // wait for the writer to publish at least one frame
    var deadline = DateTime.UtcNow.AddSeconds(Math.Max(5, seconds));
    long seq = 0, ts = 0;
    while (DateTime.UtcNow < deadline)
    {
        if (ring.TryReadLatest(nv12, out ts, out seq)) break;
        await Task.Delay(200);
    }
    if (seq == 0) { Console.WriteLine("no frame published yet — is the service running and the camera awake?"); return; }

    Nv12.ToRgb24(nv12, ring.Width, ring.Height, ring.Stride, rgb);
    PngWriter.WriteRgb24(outFile, ring.Width, ring.Height, rgb);
    Console.WriteLine($"snapshot: seq={seq} ts={ts}ms -> {outFile}  ({new FileInfo(outFile).Length / 1024} KiB)");

    // also report whether frames are still advancing
    long before = ring.PublishedSeq;
    await Task.Delay(2000);
    Console.WriteLine($"ring advancing: {before} -> {ring.PublishedSeq} ({(ring.PublishedSeq - before) / 2.0:0.0} fps)");
}

static async Task OscProbeAsync(string ip)
{
    Console.WriteLine("Trying OSC live preview (MJPEG): POST /osc/commands/execute");
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    var body = new StringContent("{\"name\":\"camera.getLivePreview\"}", System.Text.Encoding.UTF8, "application/json");
    try
    {
        using var resp = await http.PostAsync($"http://{ip}/osc/commands/execute", body);
        Console.WriteLine($"  status: {(int)resp.StatusCode} {resp.StatusCode}");
        Console.WriteLine($"  content-type: {resp.Content.Headers.ContentType}");
        var ms = new MemoryStream();
        using var s = await resp.Content.ReadAsStreamAsync();
        var buf = new byte[64 * 1024];
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        try
        {
            while (ms.Length < 8 * 1024 * 1024)
            {
                int n = await s.ReadAsync(buf, cts.Token);
                if (n == 0) break;
                ms.Write(buf, 0, n);
            }
        }
        catch (OperationCanceledException) { }
        Console.WriteLine($"  received {ms.Length} bytes");
        var all = ms.ToArray();
        Console.WriteLine($"  first bytes: {Convert.ToHexString(all, 0, Math.Min(all.Length, 64))}");
        File.WriteAllBytes("osc_capture.bin", all);
        Console.WriteLine("  saved -> osc_capture.bin");
    }
    catch (Exception ex) { Console.WriteLine($"  OSC failed: {ex.Message}"); }
}
