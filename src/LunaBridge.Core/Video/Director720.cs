namespace LunaBridge.Core.Video;

public readonly record struct DirectorScene(MixerLayout Layout, int X = 936, int Y = 516);

/// <summary>Single render thread. Commands and timestamps are applied at frame boundaries.</summary>
public sealed class Director720(MixerLayout initial = MixerLayout.A)
{
    public DirectorScene Program { get; private set; } = new(initial);
    public DirectorScene Preview { get; private set; } = new(initial == MixerLayout.B ? MixerLayout.A : MixerLayout.B);
    public bool Fading => duration != 0;
    public bool Failover { get; private set; } = true;
    public byte[] Live { get; } = new byte[Mixer720.Bytes];
    public byte[] Next { get; } = new byte[Mixer720.Bytes];
    public MixerLayout EffectiveProgram { get; private set; } = initial;

    private long start;
    private int duration;

    public bool Command(string command, long now)
    {
        var words = command.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        switch (words)
        {
            case ["cut"]:
                (Program, Preview) = (Preview, Program);
                duration = 0;
                return true;
            case ["auto", "on" or "off"]:
                Failover = words[1] == "on";
                return true;
            case ["fade"] when !Fading:
                start = now; duration = 500; return true;
            case ["fade", var ms] when !Fading && int.TryParse(ms, out int n) && n is >= 100 and <= 5000:
                start = now; duration = n; return true;
            case ["preview", var layout] when !Fading && Enum.TryParse<MixerLayout>(layout, true, out var l)
                && Enum.IsDefined(l) && l.ToString().Equals(layout, StringComparison.OrdinalIgnoreCase):
                Preview = Preview with { Layout = l }; return true;
            case ["position", var x, var y] when !Fading && int.TryParse(x, out int px) && int.TryParse(y, out int py)
                && (uint)px <= 960 && (uint)py <= 540 && ((px | py) & 1) == 0:
                Preview = Preview with { X = px, Y = py }; return true;
            default: return false;
        }
    }

    public void Render(MixerFrame? a, MixerFrame? b, long now)
    {
        if (Fading && now - start >= duration) Command("cut", now);
        MixerLayout? fallback = Failover && a.HasValue != b.HasValue ? (a.HasValue ? MixerLayout.A : MixerLayout.B) : null;
        EffectiveProgram = fallback ?? Program.Layout;
        Mixer720.Render(Live, a, b, EffectiveProgram, Program.X, Program.Y);
        Mixer720.Render(Next, a, b, Preview.Layout, Preview.X, Preview.Y);
        // Both program endpoints resolve to the same remaining camera during failover.
        if (!Fading || fallback.HasValue) return;
        int weight = (int)Math.Clamp((now - start) * 256 / duration, 0, 256);
        for (int i = 0; i < Live.Length; i++)
            Live[i] = (byte)((Live[i] * (256 - weight) + Next[i] * weight + 128) >> 8);
    }
}
