using System.Diagnostics;

namespace LunaBridge.Core.Replay;

/// <summary>
/// Writes an instant-replay clip to disk by <b>remuxing</b> the buffered access units with ffmpeg
/// (<c>-c copy</c>): not a single frame is decoded or encoded, so saving a 30-second clip costs a
/// fraction of a second and the result is the camera's own stream, byte for byte.
/// </summary>
/// <remarks>
/// Container is MP4 with an <c>hvc1</c> tag — and that is a <b>measurement</b>, not a preference.
/// The obvious choice, Matroska, was tried first and <i>fails</i>: a raw HEVC elementary stream that
/// comes in over a pipe has no presentation timestamps, and the Matroska muxer refuses such packets
/// outright — <c>Can't write packet with unknown timestamp ... exit -22</c>. The MP4 muxer accepts
/// them: the raw HEVC parser supplies a per-packet duration (here 0.04 s = 25 fps), and MP4 derives
/// the timeline from that. No <c>-r</c>, no <c>-fflags +genpts</c>, no bitstream filter changes this
/// for Matroska — all four were tried against a real file and all four failed the same way.
///
/// The <c>hvc1</c> tag is deliberate too. <c>-c copy</c> without it produces <c>hev1</c>; both were
/// written and both decode, but only <c>hvc1</c> is fully self-consistent here: ffmpeg's MP4 muxer
/// lifts the parameter sets into the <c>hvcC</c> box (verified: NAL arrays for VPS/SPS/PPS are present
/// in the produced file), and <c>hvc1</c> is the tag that <i>requires</i> them out-of-band. <c>hev1</c>
/// promises them in-band, which after the copy they no longer are. So <c>hvc1</c> is the honest tag.
/// </remarks>
public static class ReplayClipWriter
{
    /// <summary>ffmpeg arguments used to remux a clip. Exposed so a test can assert the copy path
    /// without starting a process.</summary>
    /// <param name="frameRate">
    /// Frames per second for the input. The MP4 muxer can derive a timeline from packet durations
    /// alone, so this is not what makes the save succeed (see the type remarks) — but declaring the
    /// rate sets a correct <c>avg_frame_rate</c> for streams whose VUI timing is absent, which is
    /// cheap insurance. Pass the rate derived from the camera's own timestamps
    /// (<see cref="FrameRateOf"/>); null omits the flag.
    /// </param>
    public static IReadOnlyList<string> BuildArguments(string outputPath, double? frameRate = null)
    {
        var args = new List<string>
        {
            "-hide_banner",
            "-loglevel", "error",
        };
        if (frameRate is { } rate && rate > 0)
            args.AddRange(new[] { "-r", rate.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) });
        args.AddRange(new[]
        {
            "-f", "hevc",     // input is a raw HEVC elementary stream (Annex-B), read from the pipe
            "-i", "pipe:0",
            "-c", "copy",     // no re-encode: the clip is the camera's bitstream
            "-tag:v", "hvc1", // parameter sets live in hvcC after the copy - see the type remarks
            "-y",
            "-f", "mp4",      // be explicit - do not let the extension decide
            "-movflags", "+faststart",  // moov up front, so a preview/stream can start before EOF
            outputPath,
        });
        return args;
    }

    /// <summary>
    /// The clip's frame rate, from the camera's own timestamps: the frame intervals (N-1) divided by
    /// their span.
    /// Returns null when the span is too short to say anything (a single unit, or all units at the same
    /// timestamp) — then ffmpeg's default is used rather than an invented number.
    /// </summary>
    public static double? FrameRateOf(ReplayClip clip)
    {
        double seconds = clip.Seconds;
        if (clip.AccessUnits.Count < 2 || seconds < 0.05) return null;
        // N Bilder spannen (N-1) Bildabstaende auf - der letzte Frame hat keinen Nachfolger, der
        // seine Dauer belegen wuerde. N/T waere systematisch zu hoch (bei 25 fps genau 1 Frame).
        return (clip.AccessUnits.Count - 1) / seconds;
    }

    /// <summary>The file name a clip gets: <c>Replay_2026-12-06_11-04-33.mp4</c>, from the moment it
    /// was <i>saved</i> (that is what the operator calls "gerade eben").</summary>
    public static string DefaultFileName(DateTime local) =>
        $"Replay_{local:yyyy-MM-dd_HH-mm-ss}.mp4";

    /// <summary>
    /// Write <paramref name="clip"/> into <paramref name="directory"/> and return the full path of the
    /// file. Throws <see cref="InvalidOperationException"/> if ffmpeg fails — a save that silently wrote
    /// nothing would be worse than an error message.
    /// </summary>
    /// <param name="fileName">Target name; <c>null</c> uses <see cref="DefaultFileName"/>.</param>
    /// <param name="ffmpegPath">ffmpeg to use (same one the service decodes with).</param>
    public static async Task<string> SaveAsync(
        ReplayClip clip,
        string directory,
        string? fileName = null,
        string ffmpegPath = "ffmpeg",
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(clip);
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        if (clip.IsEmpty)
            throw new InvalidOperationException("the replay buffer is empty - nothing to save");

        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, fileName ?? DefaultFileName(DateTime.Now));

        var psi = new ProcessStartInfo(ffmpegPath)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var a in BuildArguments(path, FrameRateOf(clip))) psi.ArgumentList.Add(a);

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException("could not start ffmpeg");

        // stderr muss gelesen werden, sonst blockiert ffmpeg, sobald der Puffer voll ist.
        var stderr = proc.StandardError.ReadToEndAsync(ct);

        try
        {
            var stdin = proc.StandardInput.BaseStream;
            foreach (var unit in clip.AccessUnits)
            {
                await stdin.WriteAsync(unit.AsMemory(), ct);
            }
            await stdin.FlushAsync(ct);
            stdin.Close();   // EOF: erst jetzt weiss ffmpeg, dass der Clip zu Ende ist
        }
        catch (IOException)
        {
            // ffmpeg ist frueher gestorben; der Exit-Code unten sagt warum.
        }

        await proc.WaitForExitAsync(ct);
        string errors = await stderr;
        if (proc.ExitCode != 0)
            throw new InvalidOperationException(
                $"ffmpeg exited with {proc.ExitCode} writing '{path}': {errors.Trim()}");

        // Ein Exit-Code 0 ohne Datei waere ein leeres Versprechen - deshalb wird nachgesehen.
        var info = new FileInfo(path);
        if (!info.Exists || info.Length == 0)
            throw new InvalidOperationException($"ffmpeg reported success but '{path}' is missing or empty");

        return path;
    }
}
