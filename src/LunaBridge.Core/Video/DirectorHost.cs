using System.IO.Pipes;
using LunaBridge.Core.Ndi;

namespace LunaBridge.Core.Video;

public sealed class DirectorHost(MixerLayout initial = MixerLayout.A, string inputA = FrameRing.DefaultName,
    string inputB = "LunaBridgeFrames2", bool ndi = false, string output = DirectorHost.ProgramRing)
{
    public const string ProgramRing = @"Local\LunaBridgeProgram";
    public const string Pipe = "lunabridge-director";
    private readonly Director720 mix = new(initial);
    private readonly object gate = new();
    private volatile bool send = ndi;
    private volatile string health = "Starting";
    public event Action<byte[], byte[], string>? Frame;
    public (DirectorScene Preview, DirectorScene Program, MixerLayout Actual, bool Auto, bool Fade, bool A, bool B, bool Ndi) State
    {
        get { lock (gate) return (mix.Preview, mix.Program, mix.EffectiveProgram, mix.Failover, mix.Fading, hasA, hasB, send); }
    }
    private bool hasA, hasB;

    public string Execute(string command)
    {
        lock (gate)
        {
            switch (command.Trim().ToLowerInvariant())
            {
                case "status": break;
                case "ndi on": send = true; break;
                case "ndi off": send = false; break;
                default: if (!mix.Command(command, Environment.TickCount64)) return "ERR invalid command or fade busy"; break;
            }
            return $"OK Preview={mix.Preview.Layout}@{mix.Preview.X},{mix.Preview.Y} Program={mix.Program.Layout}@{mix.Program.X},{mix.Program.Y} Fade={mix.Fading} Auto={mix.Failover} {health}";
        }
    }

    public void Run(CancellationToken token, bool synthetic = false)
    {
        if (inputA == output || inputB == output) throw new ArgumentException("Output cannot be an input");
        var scoped = output.StartsWith(@"Local\", StringComparison.Ordinal) || output.StartsWith(FrameRing.GlobalPrefix, StringComparison.Ordinal);
        using var owner = new Mutex(true, (scoped ? output : FrameRing.GlobalPrefix + output) + "-writer", out bool created);
        if (!created) throw new InvalidOperationException("Director already running");
        using var ring = FrameRing.Create(output, 1280, 720, 1280);
        using var a = new Input(inputA);
        using var b = new Input(inputB);
        var red = new MixerFrame([81,81,81,81,90,240], 2, 2, 2);
        var blue = new MixerFrame([41,41,41,41,240,110], 2, 2, 2);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        var control = output == ProgramRing ? Listen(stop.Token) : Task.CompletedTask;
        NdiSender? sender = null;
        string ndiState = "off";
        double next = Environment.TickCount64;
        try
        {
            for (int i = 0; !token.IsCancellationRequested && (!synthetic || i < 30); i++)
            {
                if (control.IsFaulted) control.GetAwaiter().GetResult();
                long now = Environment.TickCount64;
                var left = synthetic ? red : a.Read(now);
                var right = synthetic ? blue : b.Read(now);
                lock (gate) { hasA = left.HasValue; hasB = right.HasValue; mix.Render(left, right, now); }
                ring.WriteFrame(mix.Live, now);
                try
                {
                    if (!send && sender != null) { sender.Dispose(); sender = null; ndiState = "off"; }
                    if (send && sender == null && !NdiSender.TryCreate(synthetic ? $"LunaBridge Mixer Test {Environment.ProcessId}" : "LunaBridge Mixer", out sender, out var reason))
                    {
                        ndiState = reason ?? "unavailable";
                        send = false;
                    }
                    if (sender != null)
                    {
                        int count = sender.ReceiverCount;
                        ndiState = $"{sender.SourceName} ({count})";
                        if (synthetic || count > 0) sender.Send(mix.Live, 1280, 720, 1280, 30, 1);
                    }
                }
                catch (Exception ex) { send = false; sender?.Dispose(); sender = null; ndiState = ex.Message; }
                health = $"A={left.HasValue} B={right.HasValue} Ring={ring.Name} NDI={ndiState}";
                Frame?.Invoke(mix.Next, mix.Live, Execute("status"));
                next = Math.Max(next + 1000d / 30, Environment.TickCount64);
                token.WaitHandle.WaitOne(Math.Max(0, (int)Math.Ceiling(next - Environment.TickCount64)));
            }
        }
        finally
        {
            stop.Cancel();
            sender?.Dispose();
            try { control.GetAwaiter().GetResult(); } catch (OperationCanceledException) { }
        }
    }

    private async Task Listen(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            using var pipe = new NamedPipeServerStream(Pipe, PipeDirection.InOut, 1, PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
            await pipe.WaitForConnectionAsync(token).ConfigureAwait(false);
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
            timeout.CancelAfter(1500);
            try
            {
                using var reader = new StreamReader(pipe);
                // Write directly: disposing a buffered writer after disconnect can flush a broken pipe.
                var text = new char[128];
                for (int i = 0; i < text.Length; i++)
                {
                    if (await reader.ReadAsync(text.AsMemory(i, 1), timeout.Token).ConfigureAwait(false) == 0) break;
                    if (text[i] != '\n') continue;
                    var reply = Execute(new string(text, 0, i)).ReplaceLineEndings(" ") + "\n";
                    await pipe.WriteAsync(System.Text.Encoding.UTF8.GetBytes(reply), timeout.Token).ConfigureAwait(false);
                    break;
                }
            }
            catch (IOException) { }
            catch (OperationCanceledException) when (!token.IsCancellationRequested) { }
        }
    }

    private sealed class Input(string name) : IDisposable
    {
        private FrameRing? ring;
        private byte[] buffer = [];
        private long retry, lastChange, seq;
        public MixerFrame? Read(long now)
        {
            try
            {
                if (ring == null && now >= retry)
                {
                    retry = now + 1000;
                    ring = FrameRing.Open(name);
                }
                if (ring == null) return null;
                ring.RefreshGeometry();
                if (ring.FrameBytes is <= 0 or > 33554432) return null;
                if (buffer.Length < ring.FrameBytes) buffer = new byte[ring.FrameBytes];
                if (!ring.TryReadLatest(buffer, out _, out long current)) return null;
                if (current != seq) { seq = current; lastChange = now; }
                if (now - lastChange >= 1500 || ((ring.Width | ring.Height) & 1) != 0 || ring.Stride < ring.Width) return null;
                return new(buffer, ring.Width, ring.Height, ring.Stride);
            }
            catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException or InvalidDataException)
            {
                ring?.Dispose(); ring = null; retry = now + 1000; return null;
            }
        }
        public void Dispose() => ring?.Dispose();
    }
}
