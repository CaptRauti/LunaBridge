using System.IO.Pipes;
using LunaBridge.Core.Ndi;
using LunaBridge.Core.Video;

if (args is ["--control", _, ..])
{
    try
    {
        using var pipe = new NamedPipeClientStream(".", DirectorHost.Pipe, PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
        await pipe.ConnectAsync(1500);
        using var reader = new StreamReader(pipe);
        await pipe.WriteAsync(System.Text.Encoding.UTF8.GetBytes(string.Join(' ', args.Skip(1)) + "\n"));
        var response = await reader.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(2));
        Console.WriteLine(response);
        return response?.StartsWith("OK ") == true ? 0 : 2;
    }
    catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
}
if (args.Length == 0 || args[0] is "--help" or "-h" || args.Length > 4 ||
    args[0] is not ("--live" or "--synthetic") || (args[0] == "--synthetic" && args.Length > 2))
{
    Console.WriteLine("LunaBridge.Mixer --live [Split|A|B|Pip|ReversePip] [ringA] [ringB]\nLunaBridge.Mixer --synthetic [layout] (30 test frames via NDI)\n--control status|preview A|cut|fade [ms]|position X Y|auto on|ndi off");
    return args.Length == 1 && args[0] is "--help" or "-h" ? 0 : 2;
}
if (!Enum.TryParse<MixerLayout>(args.ElementAtOrDefault(1) ?? "Split", true, out var layout) || !Enum.IsDefined(layout))
{
    Console.Error.WriteLine("Invalid layout");
    return 2;
}
bool demo = args[0] == "--synthetic";
using var stop = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
try
{
    var host = new DirectorHost(layout, args.ElementAtOrDefault(2) ?? FrameRing.DefaultName,
        args.ElementAtOrDefault(3) ?? "LunaBridgeFrames2", true, demo ? $"LunaBridgeDemo{Environment.ProcessId}" : DirectorHost.ProgramRing);
    string? last = null;
    int frames = 0;
    host.Frame += (_, _, status) =>
    {
        frames++;
        if (last != status) Console.WriteLine(last = status);
        if (Console.IsInputRedirected || !Console.KeyAvailable) return;
        var key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.Q) stop.Cancel();
        else if (key == ConsoleKey.F) host.Execute("fade");
        else if (key == ConsoleKey.Spacebar) host.Execute("cut");
        else
        {
            var scene = key switch { ConsoleKey.A => "A", ConsoleKey.B => "B", ConsoleKey.S => "Split",
                ConsoleKey.P => "Pip", ConsoleKey.R => "ReversePip", _ => null };
            if (scene != null && host.Execute("preview " + scene).StartsWith("OK ")) host.Execute("cut");
        }
    };
    host.Run(stop.Token, demo);
    if (demo) Console.WriteLine($"{frames} synthetic program frames");
    return 0;
}
catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
finally { NdiRuntime.Shutdown(); }
