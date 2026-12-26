using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Dienst legt seinen Ring mit CreateOrOpen an: haelt ein Leser (Client-Vorschau,
/// DirectShow-Filter, NDI) das Objekt noch offen, verwendet der neu gestartete Dienst
/// DASSELBE Objekt weiter und schreibt nur eine neue Groesse in den Kopf. Vor dem Fix
/// rechnete der Leser mit der alten Stride weiter - die Vorschau zeigte ein schraeg
/// verzogenes Streifenbild und lief mit ~1,4 statt 30 Bildern/s (gemessen 05.12.2026:
/// Wechsel der Bildqualitaet 1080p -> 720p bei offener App).
/// </summary>
public class FrameRingGeometryTests
{
    [Fact]
    public void DirectorKeepsItsOutputInTheInteractiveSession()
    {
        Assert.Equal(@"Local\LunaBridgeProgram", DirectorHost.ProgramRing);
        var name = DirectorHost.ProgramRing + Guid.NewGuid().ToString("N");
        Assert.Equal(name, Assert.Single(FrameRing.Candidates(name)));
        using var writer = FrameRing.Create(name, 1280, 720, 1280);
        using var reader = FrameRing.Open(name);
        Assert.Equal(name, writer.Name);
        Assert.Equal(name, reader.Name);
    }

    [Fact]
    public void AReaderTakesOverAGeometryTheWriterRewroteIntoTheSameRing()
    {
        var name = "LBGeometryTest_" + Guid.NewGuid().ToString("N");
        using var writer = FrameRing.Create(name, 1920, 1080, 1920);
        writer.WriteFrame(new byte[1920 * 1080 * 3 / 2], 1);
        using var reader = FrameRing.Open(name);
        Assert.Equal(1920, reader.Width);
        Assert.Equal(1080, reader.Height);

        // Ein neuer Schreiber findet das Objekt vor und ueberschreibt nur den Kopf
        // (genau das tut der Dienst nach einem Qualitaetswechsel).
        using var second = FrameRing.Create(name, 1280, 720, 1280);
        Assert.Equal(1280, second.Width);
        second.WriteFrame(new byte[1280 * 720 * 3 / 2], 2);

        // Der Leser haelt das alte Objekt - er muss die neue Groesse selbst bemerken.
        var dest = new byte[1920 * 1080 * 3 / 2];
        Assert.True(reader.TryReadLatest(dest, out _, out _));
        Assert.Equal(1280, reader.Width);
        Assert.Equal(720, reader.Height);
        Assert.Equal(1280, reader.Stride);
        Assert.Equal(1280 * 720 * 3 / 2, reader.FrameBytes);

        // Und danach ist alles ruhig: keine Groessenaenderung mehr zu melden.
        Assert.False(reader.RefreshGeometry());
        Assert.Equal(1280, reader.Width);
    }

    [Fact]
    public void AfterAGeometryChangeTheReadFrameConvertsExactlyLikeTheOriginal()
    {
        var name = "LBGeometryTest_" + Guid.NewGuid().ToString("N");
        using var writer = FrameRing.Create(name, 1920, 1080, 1920);
        writer.WriteFrame(new byte[1920 * 1080 * 3 / 2], 1);
        using var reader = FrameRing.Open(name);
        Assert.Equal(1920, reader.Width);

        // Neuer Schreiber, dasselbe Objekt: Kopf auf 1280x720 umgeschrieben, Bild mit Muster.
        using var second = FrameRing.Create(name, 1280, 720, 1280);
        var frame = new byte[1280 * 720 * 3 / 2];
        for (int y = 0; y < 720; y++)
            for (int x = 0; x < 1280; x++)
                frame[y * 1280 + x] = (byte)(x * 255 / 1279);      // Helligkeit steigt nach rechts
        for (int i = 1280 * 720; i < frame.Length; i++) frame[i] = 128;  // neutrales Chroma
        second.WriteFrame(frame, 2);

        // Der Leser haelt noch seinen alten, groesseren Puffer - genau wie die Vorschau.
        var nv12 = new byte[1920 * 1080 * 3 / 2];
        Assert.True(reader.TryReadLatest(nv12, out _, out _));
        Assert.Equal(1280, reader.Width);
        Assert.Equal(720, reader.Height);
        Assert.Equal(1280, reader.Stride);

        // Konvertiert er mit der ALTEN Stride (1920), entsteht das schraege Streifenbild aus
        // dem Fehlerbericht - der Vergleich mit der Referenz faellt dann zeilenweise auf.
        var reference = new byte[1280 * 720 * 4];
        Nv12.ToBgra32(frame, 1280, 720, 1280, reference);
        var actual = new byte[1280 * 720 * 4];
        Nv12.ToBgra32(nv12, reader.Width, reader.Height, reader.Stride, actual);
        Assert.Equal(reference, actual);
    }

    [Fact]
    public void AReaderWithATooSmallBufferStillSeesTheNewGeometry()
    {
        var name = "LBGeometryTest_" + Guid.NewGuid().ToString("N");

        // Der Dienst laeuft erst mit 1080p (Ringkapazitaet), der Kopf sagt aber 720p - so sieht
        // die Vorschau den Ring, wenn Stefan von Standard auf 1080p wechselt.
        using var big = FrameRing.Create(name, 1920, 1080, 1920);
        using var smallWriter = FrameRing.Create(name, 1280, 720, 1280);
        smallWriter.WriteFrame(new byte[1280 * 720 * 3 / 2], 1);
        using var reader = FrameRing.Open(name);
        Assert.Equal(1280, reader.Width);

        // Jetzt der Wechsel auf 1080p: der neue Dienst schreibt nur den Kopf um (dasselbe Objekt).
        using var switched = FrameRing.Create(name, 1920, 1080, 1920);
        var smallDest = new byte[1280 * 720 * 3 / 2];

        // Vor dem Fix verglich die App die Geometrie erst nach einem geglueckten Lesen: mit zu
        // kleinem Puffer kam nie eines, sie blieb auf dem alten Bild stehen (im Feld gemessen
        // 05.12.2026: 720p -> 1080p bei offener App, Vorschau stand still, kein Logeintrag).
        Assert.True(reader.RefreshGeometry(), "die groessere Geometrie muss ohne Bildlesung sichtbar sein");
        Assert.Equal(1920, reader.Width);
        Assert.Equal(1920, reader.Stride);
        Assert.Equal(1920 * 1080 * 3 / 2, reader.FrameBytes);
        Assert.False(reader.TryReadLatest(smallDest, out _, out _)); // zu klein: kein halbes Bild

        switched.WriteFrame(new byte[reader.FrameBytes], 2);
        var bigDest = new byte[reader.FrameBytes];
        Assert.True(reader.TryReadLatest(bigDest, out _, out _));
        Assert.False(reader.RefreshGeometry());
    }

    [Fact]
    public void AnUnchangedRingReportsNoGeometryChange()
    {
        var name = "LBGeometryTest_" + Guid.NewGuid().ToString("N");
        using var writer = FrameRing.Create(name, 640, 360, 640);
        writer.WriteFrame(new byte[640 * 360 * 3 / 2], 1);
        using var reader = FrameRing.Open(name);
        Assert.False(reader.RefreshGeometry());
        var dest = new byte[640 * 360 * 3 / 2];
        Assert.True(reader.TryReadLatest(dest, out _, out _));
        Assert.False(reader.RefreshGeometry());
        Assert.Equal(640, reader.Width);
    }
}
