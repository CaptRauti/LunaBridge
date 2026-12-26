using LunaBridge.Core.Link;
using LunaBridge.Core.Video;
using System.Runtime.InteropServices;

if (args.Length is not (3 or 4) || (args.Length == 4 && args[3] != "--ptz") ||
    !int.TryParse(args[1], out var port) || port is < 1 or > 65535)
{
    Console.Error.WriteLine("Feed HOST PORT FFMPEG [--ptz] > video.nv12");
    return 2;
}
using var stop = new CancellationTokenSource();
using var term = PosixSignalRegistration.Create(PosixSignal.SIGTERM, ctx =>
{
    ctx.Cancel = true;
    stop.Cancel();
});
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
using var decoder = new FfmpegHevcDecoder(1280, 720, args[2]);
await using var link = new CameraLink(new CameraLinkOptions { Host = args[0], Port = port });
link.Log += Console.Error.WriteLine;
link.VideoFrame += unit => decoder.Feed(unit.Data);
using var output = Console.OpenStandardOutput();
var run = link.RunAsync(stop.Token);
// Console reads may block synchronously. Keep them off the frame pump.
if (args.Length == 4) _ = Task.Run(async () =>
{
    try
    {
        while (!stop.IsCancellationRequested && Console.ReadLine() is { } command)
        {
            if (stop.IsCancellationRequested) break;
            bool ok = link.IsConnected && await Control(command);
            Console.Error.WriteLine($"PTZ {(ok ? "sent" : "rejected")} {command}");
        }
    }
    catch (IOException e) { Console.Error.WriteLine(e.Message); }
    finally { stop.Cancel(); }
});
try
{
    var frame = new byte[decoder.FrameBytes];
    while (await decoder.TryReadFrameAsync(frame, stop.Token))
        await output.WriteAsync(frame, stop.Token);
    return stop.IsCancellationRequested ? 0 : 1;
}
catch (OperationCanceledException) when (stop.IsCancellationRequested) { return 0; }
finally
{
    stop.Cancel();
    try { await run; } catch (OperationCanceledException) { }
}

Task<bool> Control(string command) => command switch
{
    "Left" => Nudge(0, -30), "Right" => Nudge(0, 30),
    "Up" => Nudge(30, 0), "Down" => Nudge(-30, 0),
    "Center" => link.GimbalBackCenterAsync(),
    "1x" => link.SetZoomAsync(1), "2x" => link.SetZoomAsync(2), "4x" => link.SetZoomAsync(4),
    _ => Task.FromResult(false)
};

async Task<bool> Nudge(int vertical, int horizontal)
{
    bool released;
    try
    {
        if (!await link.SetStickAsync(vertical, horizontal)) return false;
        await Task.Delay(150);
    }
    finally { released = await link.ReleaseStickAsync(); }
    return released;
}
