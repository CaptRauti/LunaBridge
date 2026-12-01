using System.Diagnostics;
using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The virtual camera filter announces a fixed 1280x720 (NV12) and the ring is built for exactly that,
/// so the decoder must deliver frames of that size no matter what the camera streams. 1.1.7 did that
/// with a bare `scale=1280:720`, which STRETCHES every stream that is not 16:9 - reported on 1 Dec 2026
/// as "aspect ratio distorted" right after an update. This test pins the contract: keep the aspect
/// ratio, pad with black, never stretch. Frame size and picture stay intact for the filter.
/// </summary>
public class DecoderScaleFilterTests
{
    [Fact]
    public void ScaleFilterKeepsTheAspectRatioAndPadsInsteadOfStretching()
    {
        string filter = FfmpegHevcDecoder.ScaleFilter(1280, 720);

        Assert.Contains("scale=1280:720:force_original_aspect_ratio=decrease", filter);
        Assert.Contains("pad=1280:720:", filter);
        Assert.Contains("color=black", filter);
        // Exactly the old defect: plain scale without the aspect-ratio option.
        Assert.DoesNotContain("scale=1280:720:flags", filter);
    }

    [Theory]
    [InlineData(1280, 720, 0)]      // same aspect ratio -> no bars
    [InlineData(640, 480, 160)]     // 4:3 -> 960x720 plus 160 px black on each side
    [InlineData(1080, 1920, 437)]   // portrait -> narrow column in the middle
    public void FrameHasTheRingSizeAndBlackBarsInsteadOfDistortion(int srcW, int srcH, int expectedBar)
    {
        string? ffmpeg = FindFfmpeg();
        if (ffmpeg is null) return;   // no ffmpeg available (build machine without the winget package)

        const int W = 1280, H = 720;
        string outFile = Path.Combine(Path.GetTempPath(), $"lb_scalefilter_{Guid.NewGuid():N}.raw");
        try
        {
            var psi = new ProcessStartInfo(ffmpeg)
            {
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (var a in new[]
            {
                "-hide_banner", "-loglevel", "error",
                "-f", "lavfi", "-i", $"color=c=red:size={srcW}x{srcH}:rate=1:duration=1",
                "-vf", FfmpegHevcDecoder.ScaleFilter(W, H),
                "-pix_fmt", "nv12", "-frames:v", "1", "-f", "rawvideo", "-y", outFile
            }) psi.ArgumentList.Add(a);

            using var p = Process.Start(psi) ?? throw new InvalidOperationException("ffmpeg start failed");
            string err = p.StandardError.ReadToEnd();
            p.WaitForExit(60_000);
            Assert.True(p.ExitCode == 0, $"ffmpeg exit {p.ExitCode}: {err}");

            byte[] frame = File.ReadAllBytes(outFile);
            // Exactly one NV12 frame in the ring geometry (stride 1280, no padding, no partial frame).
            Assert.Equal(W * H * 3 / 2, frame.Length);

            int row = H / 2 * W;
            byte left = frame[row];
            byte right = frame[row + W - 1];
            Assert.True(frame[row + W / 2] > 20, "Bildmitte ist schwarz - es wurde kein Bild gezeichnet");

            if (expectedBar == 0)
            {
                Assert.True(left > 20 && right > 20,
                    $"schwarze Balken ohne unterschiedliches Seitenverhaeltnis (links {left}, rechts {right})");
            }
            else
            {
                Assert.True(left < 20 && right < 20,
                    $"keine schwarzen Saeulen (links {left}, rechts {right}) - das Bild waere gestreckt");
                Assert.True(frame[row + expectedBar - 2] < 20 && frame[row + expectedBar + 2] > 20,
                    "Balkenbreite passt nicht zum Seitenverhaeltnis (Streckung oder falsche Groesse)");
            }
        }
        finally
        {
            try { File.Delete(outFile); } catch { }
        }
    }

    private static string? FindFfmpeg()
    {
        var candidates = new List<string>();
        string bundled = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "LunaBridge", "bin", "ffmpeg.exe");
        candidates.Add(bundled);
        string path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in path.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            try { candidates.Add(Path.Combine(dir.Trim(), "ffmpeg.exe")); } catch { }
        }
        return candidates.FirstOrDefault(File.Exists);
    }
}
