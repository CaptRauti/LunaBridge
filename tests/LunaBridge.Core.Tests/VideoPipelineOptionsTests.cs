using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Die Qualitaets-Pipeline ist ein <c>-vf</c>-Umbau im ffmpeg-Kindprozess. Zwei Dinge muessen
/// garantiert sein: (1) der Default ist byte-identisch zum bisherigen festverdrahteten Aufruf
/// (keine Regression), und (2) die GPU-Ketten enthalten die Filter, die auf dieser ffmpeg-Version
/// tatsaechlich verifiziert wurden (scale_cuda mit force_original_aspect_ratio; libplacebo statt
/// scale_vulkan, weil scale_vulkan kein force_original_aspect_ratio kennt).
/// </summary>
public class VideoPipelineOptionsTests
{
    private static string Vf(VideoPipelineOptions o, int w = 1280, int h = 720) =>
        o.BuildFfmpegArguments(w, h).SkipWhile(a => a != "-vf").ElementAt(1);

    [Fact]
    public void Default_arguments_match_the_legacy_hardcoded_call()
    {
        var legacy = new[]
        {
            "-hide_banner", "-loglevel", "error",
            "-fflags", "nobuffer", "-flags", "low_delay",
            "-f", "hevc", "-i", "pipe:0",
            "-vf", FfmpegHevcDecoder.ScaleFilter(1280, 720),
            "-pix_fmt", "nv12", "-f", "rawvideo", "pipe:1",
        };

        Assert.Equal(legacy, VideoPipelineOptions.Default.BuildFfmpegArguments(1280, 720));
    }

    [Fact]
    public void Default_describes_as_off()
    {
        Assert.Equal("off", VideoPipelineOptions.Default.Describe());
    }

    [Fact]
    public void Cpu_lanczos_preserves_aspect_and_pads()
    {
        var o = VideoPipelineOptions.Default with { Upscale = UpscaleBackend.Cpu };
        var vf = Vf(o, 1920, 1080);
        Assert.Contains("scale=1920:1080:force_original_aspect_ratio=decrease:flags=lanczos", vf);
        Assert.Contains("pad=1920:1080:(ow-iw)/2:(oh-ih)/2:color=black", vf);
    }

    [Fact]
    public void Cuda_without_hwdec_uploads_then_downloads()
    {
        var o = VideoPipelineOptions.Default with { Upscale = UpscaleBackend.Cuda };
        var args = o.BuildFfmpegArguments(1920, 1080);
        Assert.Contains("-init_hw_device", args);
        Assert.Contains("cuda=cu", args);
        var vf = Vf(o, 1920, 1080);
        Assert.StartsWith("hwupload_cuda,scale_cuda=1920:1080", vf);
        Assert.Contains("hwdownload,format=nv12", vf);
        Assert.DoesNotContain("-hwaccel", args);
    }

    [Fact]
    public void Cuda_with_hwdec_decodes_on_gpu_and_uses_scale_cuda_directly()
    {
        var o = VideoPipelineOptions.Default with { Upscale = UpscaleBackend.Cuda, HwDecode = HwDecodeBackend.Cuda };
        var args = o.BuildFfmpegArguments(1920, 1080);
        Assert.Contains("-hwaccel", args);
        Assert.Contains("cuda", args);
        Assert.Contains("-hwaccel_output_format", args);
        // Kein hwupload, weil die Frames schon auf der GPU liegen; kein globales Device noetig.
        Assert.DoesNotContain("-init_hw_device", args);
        Assert.StartsWith("scale_cuda=1920:1080:force_original_aspect_ratio=decrease", Vf(o, 1920, 1080));
    }

    [Fact]
    public void Vulkan_uses_libplacebo_not_scale_vulkan()
    {
        var o = VideoPipelineOptions.Default with { Upscale = UpscaleBackend.Vulkan };
        var args = o.BuildFfmpegArguments(1920, 1080);
        Assert.Contains("vulkan=vl", args);
        var vf = Vf(o, 1920, 1080);
        Assert.Contains("libplacebo=w=1920:h=1080", vf);
        Assert.Contains("upscaler=ewa_lanczos", vf);
        Assert.Contains("force_original_aspect_ratio=decrease", vf);
        Assert.DoesNotContain("scale_vulkan", vf);
    }

    [Fact]
    public void Sharpen_and_denoise_append_after_the_download()
    {
        var o = VideoPipelineOptions.Default with
        {
            Upscale = UpscaleBackend.Cuda,
            HwDecode = HwDecodeBackend.Cuda,
            Sharpen = SharpenMode.Cas,
            Denoise = DenoiseMode.Hqdn3d,
        };
        var vf = Vf(o, 1920, 1080);
        Assert.EndsWith(",cas=strength=0.4,hqdn3d", vf);
    }

    [Theory]
    [InlineData("off", UpscaleBackend.Off)]
    [InlineData("CPU", UpscaleBackend.Cpu)]
    [InlineData("cuda", UpscaleBackend.Cuda)]
    [InlineData("vulkan", UpscaleBackend.Vulkan)]
    public void ParseUpscale_accepts_the_documented_names(string text, UpscaleBackend expected) =>
        Assert.Equal(expected, VideoPipelineOptions.ParseUpscale(text));

    [Fact]
    public void ParseUpscale_rejects_unknown_backend() =>
        Assert.Throws<ArgumentException>(() => VideoPipelineOptions.ParseUpscale("qualcomm"));

    // --- Block A: Bild-Geometrie (180°-Flip / Spiegelung) ----------------------

    [Fact]
    public void Flip180_rotates_the_finished_picture_inside_ffmpeg()
    {
        var o = VideoPipelineOptions.Default with { Flip180 = true };
        var vf = Vf(o);

        // Echte Drehung (hflip+vflip), angehaengt an die bestehende Kette - nicht als zweiter
        // Durchlauf hinter dem Ring, sonst rechneten virtuelle Kamera, NDI und Vorschau je einzeln.
        Assert.EndsWith(",hflip,vflip", vf);
        Assert.StartsWith(FfmpegHevcDecoder.ScaleFilter(1280, 720), vf);
        Assert.Equal("flip180", o.Describe());
    }

    [Fact]
    public void Mirror_appends_hflip()
    {
        var o = VideoPipelineOptions.Default with { Mirror = true };
        Assert.EndsWith(",hflip", Vf(o));
        Assert.Equal("mirror", o.Describe());
    }

    [Fact]
    public void Flip_and_mirror_together_collapse_to_a_single_vflip()
    {
        var o = VideoPipelineOptions.Default with { Flip180 = true, Mirror = true };
        Assert.EndsWith(",vflip", Vf(o));
        Assert.DoesNotContain("hflip", Vf(o));
        Assert.Equal("flip180+mirror", o.Describe());
    }

    [Fact]
    public void Geometry_lands_before_sharpen_and_denoise()
    {
        var o = VideoPipelineOptions.Default with
        {
            Flip180 = true,
            Sharpen = SharpenMode.Cas,
            Denoise = DenoiseMode.Hqdn3d,
        };
        Assert.EndsWith(",hflip,vflip,cas=strength=0.4,hqdn3d", Vf(o));
    }

    [Fact]
    public void Geometry_alone_is_not_reported_as_off()
    {
        // Vorher stand bei "keine Bildqualitaet, aber gedreht" die Zeile "off": der Bediener haette
        // ein gedrehtes Bild ohne jeden Hinweis in der Statuszeile gehabt.
        var o = VideoPipelineOptions.Default with { Flip180 = true };
        Assert.NotEqual("off", o.Describe());
        Assert.Equal("flip180", o.Describe());
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("on", true)]
    [InlineData("ON", true)]
    [InlineData("off", false)]
    [InlineData("OFF", false)]
    public void ParseSwitch_accepts_the_written_forms(string text, bool expected) =>
        Assert.Equal(expected, VideoPipelineOptions.ParseSwitch(text, "--flip"));

    [Fact]
    public void ParseSwitch_rejects_a_value_that_is_not_a_switch() =>
        Assert.Throws<ArgumentException>(() => VideoPipelineOptions.ParseSwitch("180", "--flip"));
}
