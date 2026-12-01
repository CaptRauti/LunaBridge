using System.Diagnostics;

namespace LunaBridge.Core.Video;

/// <summary>
/// HEVC decoder backed by an ffmpeg child process: Annex-B access units go in on
/// stdin, raw NV12 frames come out on stdout.
///
/// Pragmatic for bring-up; the documented target is an in-process Media
/// Foundation (GPU) decoder — swap this out behind the same shape later.
/// </summary>
public sealed class FfmpegHevcDecoder : IDisposable
{
    private readonly Process _proc;
    private readonly Stream _stdin;
    private readonly Stream _stdout;

    public int Width { get; }
    public int Height { get; }
    public int Stride { get; }
    public int FrameBytes { get; }

    public FfmpegHevcDecoder(int width, int height, string ffmpegPath = "ffmpeg")
    {
        Width = width; Height = height; Stride = width;
        FrameBytes = width * height * 3 / 2;

        var psi = new ProcessStartInfo(ffmpegPath)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var a in new[]
        {
            "-hide_banner", "-loglevel", "error",
            "-fflags", "nobuffer", "-flags", "low_delay",
            "-f", "hevc", "-i", "pipe:0",
            // Die Stream-Groesse bestimmt die Kamera (Aufloesungsfeld in cmd 1, Firmware, Ausrichtung).
            // Ring und DirectShow-Filter sind aber fest auf Width x Height verdrahtet, und gelesen wird
            // stur FrameBytes pro Bild: kommt der Stream anders, wird jedes Bild ein verschobener
            // Ausschnitt (diagonale Treppen, Geisterbilder, Chroma im Y-Bereich = Graustufen).
            // Deshalb hier auf die Zielgroesse skalieren - aber seitenverhaeltnis-treu (ScaleFilter):
            // ein blosses scale=W:H streckt jeden Stream, der nicht zufaellig 16:9 ist (verzerrtes
            // Bild im Filter/virtuellen Kamera, gemeldet 1.12.2026).
            "-vf", ScaleFilter(width, height),
            "-pix_fmt", "nv12", "-f", "rawvideo", "pipe:1"
        }) psi.ArgumentList.Add(a);

        _proc = Process.Start(psi) ?? throw new InvalidOperationException("could not start ffmpeg");
        _stdin = _proc.StandardInput.BaseStream;
        _stdout = _proc.StandardOutput.BaseStream;
        _ = Task.Run(async () => { try { await _proc.StandardError.ReadToEndAsync(); } catch { } });
    }

    /// <summary>
    /// ffmpeg-Filterkette fuer die feste Ring-/Filter-Groesse: erst seitenverhaeltnis-treu verkleinern
    /// (force_original_aspect_ratio=decrease), dann auf <paramref name="width"/> x <paramref name="height"/>
    /// mit Schwarz auffuellen. Ergebnis ist immer genau ein NV12-Bild der Zielgroesse (FrameBytes stimmen),
    /// ohne das Bild zu strecken. Quelle und Ziel haben fast nie dasselbe Seitenverhaeltnis (die Kamera
    /// streamt z. B. 4:3 oder hochkant), ein blosses scale=W:H waere dort eine Verzerrung.
    /// </summary>
    public static string ScaleFilter(int width, int height) =>
        $"scale={width}:{height}:force_original_aspect_ratio=decrease:flags=bilinear," +
        $"pad={width}:{height}:(ow-iw)/2:(oh-ih)/2:color=black";

    /// <summary>Feed one Annex-B access unit (VPS/SPS/PPS + slice).</summary>
    public void Feed(ReadOnlySpan<byte> annexB)
    {
        try { _stdin.Write(annexB); _stdin.Flush(); }
        catch (IOException) { /* decoder gone */ }
    }

    /// <summary>Read exactly one NV12 frame. Returns false on EOF/interrupt.</summary>
    public async Task<bool> TryReadFrameAsync(byte[] dest, CancellationToken ct)
    {
        int got = 0;
        while (got < FrameBytes)
        {
            int n = await _stdout.ReadAsync(dest.AsMemory(got, FrameBytes - got), ct);
            if (n == 0) return false;
            got += n;
        }
        return true;
    }

    public void Dispose()
    {
        try { _stdin.Close(); } catch { }
        try { if (!_proc.WaitForExit(1500)) _proc.Kill(entireProcessTree: true); } catch { }
        try { _proc.Dispose(); } catch { }
    }
}
