using LunaBridge.Core.Link;
using LunaBridge.Core.Video;

// lunabridge-service — the controller service (Phase 4).
//
//   [Luna Ultra] --TCP 6666--> CameraLink --HEVC AU--> ffmpeg --NV12--> FrameRing
//
// The DirectShow filter (Phase 5) reads the ring and exposes it as a camera.
//
//   lunabridge-service [--ip 192.168.42.1] [--width 1280] [--height 720]
//                      [--ring LunaBridgeFrames] [--seconds 0]

string ip = "192.168.42.1";
int width = 1280, height = 720;
string ringName = FrameRing.DefaultName;
int seconds = 0;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--ip": ip = args[++i]; break;
        case "--width": width = int.Parse(args[++i]); break;
        case "--height": height = int.Parse(args[++i]); break;
        case "--ring": ringName = args[++i]; break;
        case "--seconds": seconds = int.Parse(args[++i]); break;
    }
}

using var cts = new CancellationTokenSource();
if (seconds > 0) cts.CancelAfter(TimeSpan.FromSeconds(seconds));
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

Console.WriteLine($"lunabridge-service — {ip}:6666 -> {width}x{height} -> ring '{ringName}'");

using var ring = FrameRing.Create(ringName, width, height, width);
Console.WriteLine($"ring ready: {FrameRing.RequiredSize(width, height) / 1024} KiB, {ring.Slots} slots, {ring.FrameBytes} bytes/frame");

using var decoder = new FfmpegHevcDecoder(width, height);
await using var link = new CameraLink(new CameraLinkOptions { Host = ip });
link.Log += m => Console.WriteLine($"[link ] {m}");

long lastAuTs = 0;
long ausFed = 0;
link.VideoFrame += au =>
{
    Volatile.Write(ref lastAuTs, au.TimestampMs);
    Interlocked.Increment(ref ausFed);
    decoder.Feed(au.Data);
};

// decode loop: ffmpeg -> ring
var decodeTask = Task.Run(async () =>
{
    var buf = new byte[decoder.FrameBytes];
    while (!cts.IsCancellationRequested)
    {
        try
        {
            if (!await decoder.TryReadFrameAsync(buf, cts.Token)) break;
            ring.WriteFrame(buf, Volatile.Read(ref lastAuTs));
        }
        catch (OperationCanceledException) { break; }
    }
});

// stats
var statsTask = Task.Run(async () =>
{
    long lastSeq = 0, lastAus = 0;
    var sw = System.Diagnostics.Stopwatch.StartNew();
    double lastT = 0;
    while (!cts.IsCancellationRequested)
    {
        try { await Task.Delay(1000, cts.Token); } catch { break; }
        long seq = ring.PublishedSeq;
        long aus = Interlocked.Read(ref ausFed);
        double t = sw.Elapsed.TotalSeconds;
        double fps = (seq - lastSeq) / Math.Max(0.001, t - lastT);
        double auRate = (aus - lastAus) / Math.Max(0.001, t - lastT);
        Console.WriteLine($"[stat ] decoded {fps:0.0} fps | wire {auRate:0.0} AU/s | frames={seq} | " +
                          $"geometry={link.StreamWidth}x{link.StreamHeight}@{link.StreamFps} | connected={link.IsConnected}");
        lastSeq = seq; lastAus = aus; lastT = t;
    }
});

await link.RunAsync(cts.Token);
cts.Cancel();
try { await Task.WhenAll(decodeTask, statsTask); } catch { }
Console.WriteLine($"stopped — {ring.PublishedSeq} frames written to '{ringName}'");
