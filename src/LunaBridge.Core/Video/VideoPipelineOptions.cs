namespace LunaBridge.Core.Video;

/// <summary>Wohin skaliert/verbessert wird (das Ausgabebild bleibt immer Width x Height NV12).</summary>
public enum UpscaleBackend
{
    /// <summary>Heutiges Verhalten: CPU-swscale, bilinear. Default.</summary>
    Off,
    /// <summary>CPU-swscale mit waehlbarem Interpolations-Algorithmus (lanczos/bicubic/...).</summary>
    Cpu,
    /// <summary>NVIDIA: scale_cuda (decodiert optional auch auf der GPU). CPUs werden entlastet.</summary>
    Cuda,
    /// <summary>Herstellerneutral: libplacebo auf Vulkan (AMD/Intel/NVIDIA, spaeter macOS via MoltenVK).</summary>
    Vulkan,
}

/// <summary>Wo HEVC decodiert wird. GPU-Decode ist der groesste CPU-Gewinn (0,5 statt 8,5 ms/Bild).</summary>
public enum HwDecodeBackend
{
    Off,
    Cuda,
}

/// <summary>Nachschaerfen nach dem Skalieren (auf CPU-Frames, also auch fuer GPU-Backends).</summary>
public enum SharpenMode
{
    Off,
    /// <summary>Contrast Adaptive Sharpening (entspricht AMDs CAS). Guenstig, ohne Halos.</summary>
    Cas,
    Unsharp,
}

/// <summary>Leichtes Entrauschen gegen die WiFi-/HEVC-Kompressionsartefakte der Quelle.</summary>
public enum DenoiseMode
{
    Off,
    Hqdn3d,
}

/// <summary>
/// Die Qualitaets-/Upscaling-Pipeline des ffmpeg-Kindprozesses, einstellbar per CLI.
///
/// Alles landet in der <c>-vf</c>-Kette (und ggf. in hwaccel-Optionen) — es gibt KEINE neue
/// native Abhaengigkeit und keinen GPU-Speicher im Ring: ffmpeg gibt weiterhin genau ein
/// NV12-Bild der Zielgroesse nach stdout. Damit ist das Feature so portabel wie der
/// .NET-Kern selbst; nur die Backend-*Auswahl* ist pro OS/GPU unterschiedlich.
///
/// Default (<see cref="Default"/>) reproduziert exakt das bisherige Verhalten.
/// </summary>
public sealed record VideoPipelineOptions
{
    public UpscaleBackend Upscale { get; init; } = UpscaleBackend.Off;

    /// <summary>Interpolations-Algorithmus; null = Backend-Default (cpu/cuda: lanczos, vulkan: ewa_lanczos).</summary>
    public string? UpscaleAlgo { get; init; }

    public HwDecodeBackend HwDecode { get; init; } = HwDecodeBackend.Off;

    public SharpenMode Sharpen { get; init; } = SharpenMode.Off;

    /// <summary>CAS-Stärke 0..1 bzw. unsharp-amount. Nur wenn <see cref="Sharpen"/> != Off.</summary>
    public float SharpenStrength { get; init; } = 0.4f;

    public DenoiseMode Denoise { get; init; } = DenoiseMode.Off;

    public static VideoPipelineOptions Default { get; } = new();

    // ---- CLI-Parsing -------------------------------------------------------

    public static UpscaleBackend ParseUpscale(string v) => v.Trim().ToLowerInvariant() switch
    {
        "" or "off" or "none" or "0" => UpscaleBackend.Off,
        "cpu" or "sw" => UpscaleBackend.Cpu,
        "cuda" or "nvidia" or "nvdec" => UpscaleBackend.Cuda,
        "vulkan" or "vk" => UpscaleBackend.Vulkan,
        _ => throw new ArgumentException($"unbekanntes --upscale: '{v}' (off|cpu|cuda|vulkan)"),
    };

    public static HwDecodeBackend ParseHwDecode(string v) => v.Trim().ToLowerInvariant() switch
    {
        "" or "off" or "none" or "0" => HwDecodeBackend.Off,
        "cuda" or "nvidia" or "nvdec" => HwDecodeBackend.Cuda,
        _ => throw new ArgumentException($"unbekanntes --hwdec: '{v}' (off|cuda)"),
    };

    public static SharpenMode ParseSharpen(string v) => v.Trim().ToLowerInvariant() switch
    {
        "" or "off" or "none" or "0" => SharpenMode.Off,
        "cas" => SharpenMode.Cas,
        "unsharp" => SharpenMode.Unsharp,
        _ => throw new ArgumentException($"unbekanntes --sharpen: '{v}' (off|cas|unsharp)"),
    };

    public static DenoiseMode ParseDenoise(string v) => v.Trim().ToLowerInvariant() switch
    {
        "" or "off" or "none" or "0" => DenoiseMode.Off,
        "hqdn3d" or "on" => DenoiseMode.Hqdn3d,
        _ => throw new ArgumentException($"unbekanntes --denoise: '{v}' (off|hqdn3d)"),
    };

    /// <summary>Eine Beschreibung fuer die Statuszeile, z. B. "cuda(lanczos)+cas" oder "off".</summary>
    public string Describe()
    {
        if (Upscale == UpscaleBackend.Off && HwDecode == HwDecodeBackend.Off
            && Sharpen == SharpenMode.Off && Denoise == DenoiseMode.Off)
            return "off";

        var parts = new List<string>();
        parts.Add($"upscale={Upscale.ToString().ToLowerInvariant()}({Algo()})");
        if (HwDecode != HwDecodeBackend.Off) parts.Add($"hwdec={HwDecode.ToString().ToLowerInvariant()}");
        if (Sharpen != SharpenMode.Off) parts.Add($"sharpen={Sharpen.ToString().ToLowerInvariant()}");
        if (Denoise != DenoiseMode.Off) parts.Add($"denoise={Denoise.ToString().ToLowerInvariant()}");
        return string.Join("+", parts);
    }

    private string Algo() => UpscaleAlgo ?? Upscale switch
    {
        UpscaleBackend.Vulkan => "ewa_lanczos",
        _ => "lanczos",
    };

    // ---- ffmpeg-Argumente --------------------------------------------------

    /// <summary>
    /// Die vollstaendige ffmpeg-Argumentliste (vom Start bis <c>pipe:1</c>) fuer diese Optionen.
    /// Mit <see cref="Default"/> ist sie byte-identisch zum bisherigen festverdrahteten Aufruf.
    /// </summary>
    public IReadOnlyList<string> BuildFfmpegArguments(int width, int height)
    {
        var a = new List<string> { "-hide_banner", "-loglevel", "error" };

        // Globales HW-Device nur, wenn wir es zum Hochladen brauchen (Decode-Variante bringt ihr eigenes).
        if (Upscale == UpscaleBackend.Cuda && HwDecode != HwDecodeBackend.Cuda)
            a.AddRange(new[] { "-init_hw_device", "cuda=cu", "-filter_hw_device", "cu" });
        else if (Upscale == UpscaleBackend.Vulkan)
            a.AddRange(new[] { "-init_hw_device", "vulkan=vl", "-filter_hw_device", "vl" });

        if (HwDecode == HwDecodeBackend.Cuda)
            a.AddRange(new[] { "-hwaccel", "cuda", "-hwaccel_output_format", "cuda" });

        a.AddRange(new[] { "-fflags", "nobuffer", "-flags", "low_delay", "-f", "hevc", "-i", "pipe:0" });
        a.AddRange(new[] { "-vf", BuildFilterChain(width, height) });
        a.AddRange(new[] { "-pix_fmt", "nv12", "-f", "rawvideo", "pipe:1" });
        return a;
    }

    /// <summary>
    /// Die <c>-vf</c>-Kette. Reihenfolge ist wichtig: seitenverhaeltnis-treu skalieren, auffuellen,
    /// dann schaerfen/entrauschen (immer auf CPU-NV12, damit es fuer jeden Backend gleich wirkt).
    /// </summary>
    public string BuildFilterChain(int width, int height)
    {
        var pad = $"pad={width}:{height}:(ow-iw)/2:(oh-ih)/2:color=black";
        var chain = Upscale switch
        {
            UpscaleBackend.Off => FfmpegHevcDecoder.ScaleFilter(width, height),
            UpscaleBackend.Cpu =>
                $"scale={width}:{height}:force_original_aspect_ratio=decrease:flags={Algo()},{pad}",
            // GPU-Decode aktiv: Frames liegen schon als cuda-Surface vor -> direkt scale_cuda.
            UpscaleBackend.Cuda when HwDecode == HwDecodeBackend.Cuda =>
                $"scale_cuda={width}:{height}:force_original_aspect_ratio=decrease:interp_algo={Algo()}:format=nv12," +
                $"hwdownload,format=nv12,{pad}",
            // Sonst hochladen. hwupload_cuda nimmt keine Optionen (derive_device gibt es dort nicht).
            UpscaleBackend.Cuda =>
                $"hwupload_cuda,scale_cuda={width}:{height}:force_original_aspect_ratio=decrease:interp_algo={Algo()}:format=nv12," +
                $"hwdownload,format=nv12,{pad}",
            // scale_vulkan kennt kein force_original_aspect_ratio; libplacebo kann es (und padet via 'contain').
            UpscaleBackend.Vulkan =>
                $"format=nv12,hwupload=derive_device=vulkan," +
                $"libplacebo=w={width}:h={height}:upscaler={Algo()}:force_original_aspect_ratio=decrease:format=nv12," +
                $"hwdownload,format=nv12,{pad}",
            _ => FfmpegHevcDecoder.ScaleFilter(width, height),
        };

        // Schärfen/Entrauschen laufen auf CPU-NV12 (nach dem Download), damit die Wirkung
        // backend-unabhängig identisch ist. cas/unsharp auf reinem Luma ist billig.
        if (Sharpen == SharpenMode.Cas)
            chain += $",cas=strength={Fmt(SharpenStrength)}";
        else if (Sharpen == SharpenMode.Unsharp)
            chain += $",unsharp=5:5:{Fmt(SharpenStrength)}";

        if (Denoise == DenoiseMode.Hqdn3d)
            chain += ",hqdn3d";

        return chain;
    }

    private static string Fmt(float f) => f.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
}
