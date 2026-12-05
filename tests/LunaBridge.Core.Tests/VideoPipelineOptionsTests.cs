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
}
