using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Befund vom 04.12.2026: "In OBS steht das Bild nach einem Service-Neustart,
/// in der Vorschau innerhalb der App ist das Video live." Ursache: ein Leser, der
/// den Ring einmal geoeffnet hat, hielt einen stehenden Ring (typisch: ein
/// verwaister sitzungslokaler Ring, waehrend der Dienst laengst in
/// Global\LunaBridgeFrames schreibt) und zeigte fuer immer dessen letztes Bild.
/// Diese Tests halten den Wechsel auf den tatsaechlich geschriebenen Ring fest.
/// </summary>
public sealed class FrameRingSwitchTests
{
    private static byte[] Frame(int w, int h, byte value)
    {
        var b = new byte[w * h * 3 / 2];
        Array.Fill(b, value);
        return b;
    }

    private static string Unique() => "LunaBridgeTest." + Guid.NewGuid().ToString("N");

    [Fact]
    public void Leser_wechselt_auf_den_Ring_der_geschrieben_wird()
    {
        string stale = Unique(), live = Unique();
        using var orphan = FrameRing.Create(stale, 64, 48, 64);
        using var writer = FrameRing.Create(live, 64, 48, 64);
        using var reader = FrameRing.OpenAny(stale, live);
        Assert.Equal(stale, reader.Name); // Vorliebe: der erste Kandidat

        // Der gehaltene Ring steht: einmal geschrieben, danach nie wieder.
        orphan.WriteFrame(Frame(64, 48, 7), 1);

        var dest = new byte[reader.FrameBytes];
        Assert.True(reader.TryReadLatest(dest, out var ts0, out _));
        Assert.Equal(1L, ts0);

        // Der andere Ring laeuft. Der Leser muss sich binnen StallMs+ReprobeMs
        // selbst umhaengen - ohne dass ihn jemand neu oeffnet.
        var until = DateTime.UtcNow.AddSeconds(8);
        bool switched = false;
        while (DateTime.UtcNow < until)
        {
            writer.WriteFrame(Frame(64, 48, 9), 2);
            if (reader.TryReadLatest(dest, out var ts, out _) && ts == 2L) { switched = true; break; }
            Thread.Sleep(50);
        }

        Assert.True(switched, "Leser hat den stehenden Ring nicht verlassen");
        Assert.Equal(live, reader.Name);
    }

    [Fact]
    public void Leser_bleibt_am_Ring_solange_er_geschrieben_wird()
    {
        string held = Unique(), other = Unique();
        using var writerHeld = FrameRing.Create(held, 64, 48, 64);
        using var writerOther = FrameRing.Create(other, 64, 48, 64);
        using var reader = FrameRing.OpenAny(held, other);

        var dest = new byte[reader.FrameBytes];
        var until = DateTime.UtcNow.AddSeconds(3);
        long last = -1;
        while (DateTime.UtcNow < until)
        {
            writerHeld.WriteFrame(Frame(64, 48, 1), 1);
            writerOther.WriteFrame(Frame(64, 48, 2), 2); // auch der andere laeuft
            if (reader.TryReadLatest(dest, out var ts, out var seq))
            {
                Assert.Equal(1L, ts);         // immer der gehaltene Ring
                Assert.Equal(held, reader.Name);
                last = seq;
            }
            Thread.Sleep(20);
        }
        Assert.True(last > 0, "kein Frame gelesen");
    }

    [Fact]
    public void Wechsel_uebernimmt_die_Geometrie_des_neuen_Rings()
    {
        string stale = Unique(), live = Unique();
        using var orphan = FrameRing.Create(stale, 64, 48, 64);
        using var writer = FrameRing.Create(live, 128, 96, 128);
        using var reader = FrameRing.OpenAny(stale, live);

        orphan.WriteFrame(Frame(64, 48, 7), 1);
        var small = new byte[reader.FrameBytes]; // Puffer des alten Rings
        Assert.True(reader.TryReadLatest(small, out _, out _));

        var until = DateTime.UtcNow.AddSeconds(8);
        while (DateTime.UtcNow < until && reader.Width == 64)
        {
            writer.WriteFrame(Frame(128, 96, 9), 2);
            // Der zu kleine Puffer darf nicht werfen - nur false liefern.
            reader.TryReadLatest(small, out _, out _);
            Thread.Sleep(50);
        }

        Assert.Equal(128, reader.Width);
        Assert.Equal(96, reader.Height);
        Assert.Equal(128 * 96 * 3 / 2, reader.FrameBytes);

        // Mit passendem Puffer kommt jetzt auch das Bild des neuen Rings.
        var big = new byte[reader.FrameBytes];
        Assert.True(reader.TryReadLatest(big, out var ts, out _));
        Assert.Equal(2L, ts);
        Assert.Equal((byte)9, big[0]);
    }

    [Fact]
    public void Geschriebene_Ringe_tragen_die_Identitaet_des_Schreibers()
    {
        string name = Unique();
        using var ring = FrameRing.Create(name, 64, 48, 64);
        Assert.Equal(0L, ring.PublishedSeq);
        ring.WriteFrame(Frame(64, 48, 3), 42);
        Assert.Equal(1L, ring.PublishedSeq);

        using var second = FrameRing.Create(Unique(), 32, 24, 32);
        Assert.NotEqual(ring.Name, second.Name);
        Assert.Equal(32, second.Stride);
    }
}
