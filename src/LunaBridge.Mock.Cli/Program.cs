using LunaBridge.Core.Hevc;
using LunaBridge.Mock;

int port = 6666;
string? hevcPath = null;
bool loop = false;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--port" when i + 1 < args.Length: port = int.Parse(args[++i]); break;
        case "--hevc" when i + 1 < args.Length: hevcPath = args[++i]; break;
        case "--loop": loop = true; break;
        case "-h" or "--help":
            Console.WriteLine("LunaBridge.Mock.Cli --port <n> [--hevc <annexb-file>] [--loop]");
            return 0;
    }
}

IReadOnlyList<byte[]> aus;
if (hevcPath is not null)
{
    var data = File.ReadAllBytes(hevcPath);
    aus = AnnexB.SplitAccessUnits(data);
    Console.WriteLine($"Loaded {data.Length} bytes -> {aus.Count} access units from {hevcPath}");
}
else
{
    aus = MockCameraServer.SyntheticAccessUnits(25);
    Console.WriteLine($"Using {aus.Count} synthetic access units");
}

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

await using var server = new MockCameraServer(port, aus) { LoopStream = loop };
Console.WriteLine($"Mock Luna Ultra listening on 127.0.0.1:{server.Port} (Ctrl+C to stop)");
await server.RunAsync(cts.Token);
Console.WriteLine("Mock stopped.");
return 0;
