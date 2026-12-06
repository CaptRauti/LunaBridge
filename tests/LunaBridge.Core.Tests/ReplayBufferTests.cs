using System.Diagnostics;
using LunaBridge.Core.Hevc;
using LunaBridge.Core.Replay;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Instant-Replay-Puffer (Block C, Punkt 8): Fenster, Byte-Deckel, Keyframe-Schnitt und ein
/// echter Remux mit der Testdatei. Der Remux-Test laeuft nur, wenn ffmpeg auf dem PATH liegt - er
/// wird uebersprungen statt rot zu werden, aber wenn er laeuft, prueft er die Datei zurueck.
/// </summary>
public class ReplayBufferTests
{
    // ---- Hilfsmittel ------------------------------------------------------------------------

    /// <summary>
    /// Ein synthetischer Access Unit: <c>Startcode + (type&lt;&lt;1) + 0x01 + Payload</c>. Genau die Form,
    /// die <see cref="AnnexB.SplitNalUnits"/> liest. Nicht als Video gemeint, sondern als Etikett:
    /// der Puffer entscheidet nur anhand des NAL-Typs, ob ein Keyframe vorliegt.
    /// </summary>
    private static byte[] Au(byte nalType, int payloadBytes = 8)
    {
        var b = new byte[3 + 2 + payloadBytes];
        b[0] = 0; b[1] = 0; b[2] = 1;         // 3-Byte-Startcode
        b[3] = (byte)((nalType << 1) & 0x7E); // forbidden_zero_bit=0, nal_unit_type
        b[4] = 0x01;                          // nuh_layer_id / nuh_temporal_id_plus1
        for (int i = 5; i < b.Length; i++) b[i] = (byte)(0x40 + i);
        return b;
    }

    private const byte TypeSlice = 1;   // TRAIL_R - VCL, kein Keyframe
    private const byte TypeIdr = 19;    // IDR_W_RADL - Keyframe
    private const byte TypeCra = 21;    // CRA_NUT   - Keyframe
    private const byte TypeSei = 39;    // SEI, kein Keyframe

    // ---- Keyframe-Erkennung -----------------------------------------------------------------

    [Fact]
    public void RandomAccessPointIsDetectedAndPlainSlicesAreNot()
    {
        Assert.True(AnnexB.IsRandomAccessPoint(Au(TypeIdr)));
        Assert.True(AnnexB.IsRandomAccessPoint(Au(TypeCra)));
        Assert.False(AnnexB.IsRandomAccessPoint(Au(TypeSlice)));
        Assert.False(AnnexB.IsRandomAccessPoint(Au(TypeSei)));

        // Ein AU mit SEI vor dem IDR-Slice ist ein Keyframe - die SEI gehoert zum Bild dazu.
        var au = new List<byte>();
        au.AddRange(Au(TypeSei));
        au.AddRange(Au(TypeIdr));
        Assert.True(AnnexB.IsRandomAccessPoint(au.ToArray()));
    }

    // ---- Fenster und Deckel -----------------------------------------------------------------

    [Fact]
    public void SpanComesFromCameraTimestamps()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(30));
        for (int i = 0; i < 50; i++) buf.Add(Au(TypeSlice), i * 100);

        Assert.Equal(50, buf.Count);
        Assert.Equal(50, buf.AddedCount);
        Assert.Equal(TimeSpan.FromSeconds(4.9), buf.Span);   // 0 .. 4900 ms
    }

    [Fact]
    public void OlderThanTheWindowIsEvicted()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(2));
        for (int i = 0; i < 10; i++) buf.Add(Au(TypeSlice), i * 1000);   // 0 s .. 9 s

        // Bei 2 s Fenster bleiben die letzten drei Stempel (7, 8, 9 s) - der Rand zaehlt mit, damit
        // das Fenster nie kuerzer ist als bestellt.
        Assert.True(buf.Span <= TimeSpan.FromSeconds(2));
        Assert.True(buf.Count is >= 3 and <= 4, $"unerwartet viele Units: {buf.Count}");
        Assert.Equal(10, buf.AddedCount);   // AddedCount zaehlt alles, auch das Verdraengte
    }

    [Fact]
    public void ByteCeilingWinsOverTheWindow()
    {
        // Riesenfenster, aber nur 3 Units Speicher - der Deckel muss greifen.
        var buf = new ReplayBuffer(TimeSpan.FromHours(1), maxBytes: 3 * 13);
        for (int i = 0; i < 20; i++) buf.Add(Au(TypeSlice), i * 10);

        Assert.True(buf.Bytes <= 3 * 13, $"Deckel gerissen: {buf.Bytes} B");
        Assert.True(buf.Count <= 4);        // nie mehr als Deckel + die frisch gegebene Unit
        Assert.True(buf.Count >= 1, "der Puffer darf nie auf null fallen");
    }

    [Fact]
    public void EmptyBufferNeverEvictsItsOnlyUnit()
    {
        // Ein Deckel kleiner als eine einzige Unit: der Puffer soll die Unit trotzdem halten, statt
        // zwischen "eine" und "keine" zu pendeln.
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(1), maxBytes: 1);
        buf.Add(Au(TypeSlice), 0);

        Assert.Equal(1, buf.Count);
        Assert.False(buf.IsEmpty);
    }

    // ---- Der Schnitt am Keyframe ------------------------------------------------------------

    [Fact]
    public void TakeStartsAtTheOldestKeyframeInsideTheWindow()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(10));
        buf.Add(Au(TypeIdr), 0);          // Keyframe
        buf.Add(Au(TypeSlice), 100);
        buf.Add(Au(TypeSlice), 200);
        buf.Add(Au(TypeIdr), 300);        // zweiter Keyframe
        buf.Add(Au(TypeSlice), 400);

        var clip = buf.Take();

        // Das ganze Fenster ab dem aeltesten Keyframe. "Die letzten 10 s" heisst 10 s und nicht
        // "seit dem letzten Keyframe": sonst kommt bei einem 15-s-Fenster nur die angefangene GOP
        // heraus — am Geraet gemessen 0,0 s bzw. 1,3 s statt 15 s.
        Assert.Equal(5, clip.AccessUnits.Count);
        Assert.Equal(0, clip.StartTimestampMs);
        Assert.Equal(400, clip.EndTimestampMs);
        Assert.True(clip.StartsAtKeyFrame);
        Assert.Equal(0, clip.LeadingUnitsDropped);
        Assert.Equal(0.4, clip.Seconds, 3);
    }

    [Fact]
    public void TakeFallsBackToTheOldestHeldKeyframeWhenTheWindowHasNone()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(60));
        buf.Add(Au(TypeIdr), 0);                                          // einziger Keyframe
        for (int i = 1; i <= 9; i++) buf.Add(Au(TypeSlice), i * 1000);    // bis 9 s

        var clip = buf.Take(seconds: 2);   // Fenster 7..9 s - darin liegt kein Keyframe

        Assert.Equal(0, clip.StartTimestampMs);   // laenger als gefordert, dafuer dekodierbar
        Assert.True(clip.StartsAtKeyFrame);
    }

    [Fact]
    public void TakeHonoursAShorterRequest()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(60));
        buf.Add(Au(TypeIdr), 0);
        for (int i = 1; i <= 9; i++) buf.Add(Au(TypeSlice), i * 1000);   // bis 9 s
        buf.Add(Au(TypeIdr), 10_000);
        buf.Add(Au(TypeSlice), 11_000);

        var clip = buf.Take(seconds: 2);   // nur die letzten 2 Sekunden

        Assert.Equal(10_000, clip.StartTimestampMs);
        Assert.Equal(11_000, clip.EndTimestampMs);
        Assert.Equal(2, clip.AccessUnits.Count);
    }

    [Fact]
    public void TakeWithoutAnyKeyframeStillReturnsTheUnitsAndSaysSo()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(10));
        buf.Add(Au(TypeSlice), 0);
        buf.Add(Au(TypeSlice), 100);

        var clip = buf.Take();

        // Ehrlich statt huebsch: der Clip wird geliefert, aber als "nicht dekodierbar ab Anfang"
        // gekennzeichnet - lieber eine Warnung im Log als ein Standbild mit Gruetze.
        Assert.Equal(2, clip.AccessUnits.Count);
        Assert.False(clip.StartsAtKeyFrame);
        Assert.Contains("keyframe", clip.Describe());
    }

    [Fact]
    public void TakeDoesNotClearTheBufferSoASecondReplayIsNotEmpty()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(10));
        buf.Add(Au(TypeIdr), 0);
        buf.Add(Au(TypeSlice), 100);

        var first = buf.Take();
        var second = buf.Take();

        Assert.Equal(2, first.AccessUnits.Count);
        Assert.Equal(2, second.AccessUnits.Count);
        Assert.Equal(2, buf.Count);        // der Puffer lebt weiter
    }

    [Fact]
    public void EmptyBufferTakesAnEmptyClip()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(10));
        var clip = buf.Take();

        Assert.True(clip.IsEmpty);
        Assert.Empty(clip.AccessUnits);
        Assert.False(clip.StartsAtKeyFrame);
    }

    [Fact]
    public void ClearEmptiesTheBuffer()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(10));
        for (int i = 0; i < 5; i++) buf.Add(Au(TypeSlice), i * 100);

        buf.Clear();

        Assert.True(buf.IsEmpty);
        Assert.Equal(0, buf.Count);
        Assert.Equal(0, buf.Bytes);
    }

    [Fact]
    public void RejectsNonsenseConfiguration()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReplayBuffer(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReplayBuffer(TimeSpan.FromSeconds(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReplayBuffer(TimeSpan.FromSeconds(1), maxBytes: 0));
    }

    // ---- Der Remux mit echtem ffmpeg --------------------------------------------------------

    /// <summary>Die Argumente sind der Vertrag mit ffmpeg: -c copy heisst, es wird nicht neu kodiert.</summary>
    [Fact]
    public void TheRemuxArgumentsCopyTheBitstream()
    {
        var args = ReplayClipWriter.BuildArguments(@"C:\temp\out.mp4", frameRate: 25);

        Assert.Contains("-c", args);
        Assert.Contains("copy", args);
        Assert.Contains("pipe:0", args);
        Assert.Contains(@"C:\temp\out.mp4", args);
        Assert.DoesNotContain("libx265", args);
        // Gemessen: Matroska verweigert PTS-lose Pakete, MP4 nimmt sie an -> MP4, mit hvc1-Tag.
        Assert.Contains("mp4", args);
        Assert.DoesNotContain("matroska", args);
        Assert.Contains("hvc1", args);
        Assert.Contains("-r", args);
        Assert.Contains("25", args);
    }

    [Fact]
    public void WithoutAFrameRateNoRateFlagIsInvented()
    {
        // Ein einzelner Frame oder alles auf demselben Zeitstempel: dann keine erfundene Zahl.
        var args = ReplayClipWriter.BuildArguments(@"C:\temp\out.mkv", frameRate: null);
        Assert.DoesNotContain("-r", args);
        Assert.Null(ReplayClipWriter.FrameRateOf(ReplayClip.Empty));
    }

    [Fact]
    public void FrameRateComesFromTheCameraTimestamps()
    {
        var buf = new ReplayBuffer(TimeSpan.FromSeconds(30));
        for (int i = 0; i < 25; i++) buf.Add(Au(TypeSlice), i * 40);   // 25 fps: 40 ms Abstand
        var clip = buf.Take();

        Assert.Equal(25.0, ReplayClipWriter.FrameRateOf(clip)!.Value, 3);
    }

    /// <summary>Der Dateiname traegt den Zeitpunkt des Speicherns - das ist, was der Anwender
    /// mit "gerade eben" meint.</summary>
    [Fact]
    public void TheClipNameCarriesTheSaveMoment()
    {
        var name = ReplayClipWriter.DefaultFileName(new DateTime(2026, 12, 6, 11, 4, 33));

        Assert.Equal("Replay_2026-12-06_11-04-33.mp4", name);
    }

    [Fact]
    public async Task ASavedClipProbesBackAsPlayableHevc()
    {
        var ffmpeg = FindOnPath("ffmpeg") ?? FindOnPath("ffmpeg.exe");
        if (ffmpeg is null) return;   // kein ffmpeg: ueberspringen statt rot

        // Echte Access Units aus der Testdatei, ehrlich mit Zeitstempeln versehen (die Datei selbst
        // traegt keine). Der Puffer sieht also genau das, was er im Dienst sieht.
        var source = File.ReadAllBytes(TestData.HevcPath);
        var aus = AnnexB.SplitAccessUnits(source);
        Assert.True(aus.Count >= 2, "die Testdatei sollte mehrere Access Units enthalten");
        Assert.Contains(aus, u => AnnexB.IsRandomAccessPoint(u));   // sonst waere der Clip nicht dekodierbar

        var buf = new ReplayBuffer(TimeSpan.FromSeconds(30));
        for (int i = 0; i < aus.Count; i++) buf.Add(aus[i], i * 40);
        var clip = buf.Take();

        Assert.True(clip.StartsAtKeyFrame);
        Assert.False(clip.IsEmpty);

        string dir = Path.Combine(Path.GetTempPath(), $"lunabridge-replay-{Guid.NewGuid():N}");
        string? path = null;
        try
        {
            path = await ReplayClipWriter.SaveAsync(clip, dir, "clip.mp4", ffmpeg);
            var info = new FileInfo(path);
            Assert.True(info.Exists && info.Length > 0, "ffmpeg meldete Erfolg, aber die Datei fehlt");

            // Zurueckproben: nur eine Datei, die ffprobe als HEVC erkennt, ist ein Beweis. Ein
            // Exit-Code von 0 allein wuerde auch ein leeres MKV schaffen.
            var ffprobe = FindOnPath("ffprobe") ?? FindOnPath("ffprobe.exe");
            if (ffprobe is null) return;

            var psi = new ProcessStartInfo(ffprobe)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var a in new[]
            {
                "-hide_banner", "-loglevel", "error",
                "-show_entries", "stream=codec_name,width,height",
                "-of", "csv=p=0", path!,
            }) psi.ArgumentList.Add(a);

            using var proc = Process.Start(psi)!;
            string output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync();

            Assert.Equal(0, proc.ExitCode);
            Assert.Contains("hevc", output);
            Assert.Contains("1280", output);
            Assert.Contains("720", output);

            // Und der Clip muss auch wirklich abspielbar sein: einmal komplett durchdekodieren.
            var dec = new ProcessStartInfo(ffmpeg)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var a in new[] { "-hide_banner", "-loglevel", "error", "-i", path!, "-f", "null", "-" })
                dec.ArgumentList.Add(a);

            using var decProc = Process.Start(dec)!;
            string decErr = await decProc.StandardError.ReadToEndAsync();
            await decProc.WaitForExitAsync();
            Assert.True(decProc.ExitCode == 0, $"der Clip liess sich nicht dekodieren: {decErr}");
        }
        finally
        {
            if (path is not null && File.Exists(path)) File.Delete(path);
            if (Directory.Exists(dir))
            {
                try { Directory.Delete(dir, recursive: true); } catch { /* egal */ }
            }
        }
    }

    [Fact]
    public async Task SavingAnEmptyClipFailsInsteadOfWritingNothing()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"lunabridge-replay-empty-{Guid.NewGuid():N}");
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => ReplayClipWriter.SaveAsync(ReplayClip.Empty, dir, "leer.mp4", "ffmpeg"));
    }

    private static string? FindOnPath(string exe)
    {
        var paths = Environment.GetEnvironmentVariable("PATH")?.Split(Path.PathSeparator) ?? Array.Empty<string>();
        foreach (var p in paths)
        {
            try { var full = Path.Combine(p, exe); if (File.Exists(full)) return full; }
            catch { }
        }
        return null;
    }
}
