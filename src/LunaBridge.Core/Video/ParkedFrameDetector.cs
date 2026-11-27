namespace LunaBridge.Core.Video;

/// <summary>
/// Detects a parked/asleep gimbal from the decoded frames: the camera's standby
/// state sends a flat picture (grey/black, no structure), so a long run of frames
/// whose luma range stays inside <see cref="Tolerance"/> means "wake it up again".
///
/// Threshold defaults to ~1.7 s at 30 fps, so a single dark or blown-out scene
/// cannot trigger a re-wake on its own. Known limit: pointing the camera at a
/// featureless surface (blank wall, lens cap) is indistinguishable from standby -
/// the caller rate-limits the re-wake so that case stays harmless.
/// </summary>
public sealed class ParkedFrameDetector
{
    /// <summary>Consecutive flat frames needed to call it parked.</summary>
    public int Threshold { get; init; } = 50;

    /// <summary>Maximum luma spread (max-min) that still counts as flat.</summary>
    public int Tolerance { get; init; } = 12;

    /// <summary>Maximum chroma deviation from neutral (128) that still counts as colourless.</summary>
    public int ChromaTolerance { get; init; } = 14;

    /// <summary>Luma spread above which a colourless frame is still trusted as a real scene.</summary>
    public int LumaSpreadCeiling { get; init; } = 150;

    /// <summary>Luma spread of the last fed frame (for logging / calibration).</summary>
    public int LastLumaSpread { get; private set; }

    /// <summary>Max chroma deviation of the last fed frame (for logging / calibration).</summary>
    public int LastChromaSpread { get; private set; }

    /// <summary>Sample every Nth luma byte (cheap, and skipping rows avoids stride effects).</summary>
    public int SampleStride { get; init; } = 7;

    /// <summary>How many flat frames are currently queued up.</summary>
    public int FlatRun { get; private set; }

    /// <summary>Total times the detector reported "parked".</summary>
    public int TriggerCount { get; private set; }

    public void Reset() => FlatRun = 0;

    /// <summary>
    /// Feeds one NV12 frame. Returns true exactly when the flat run reaches the
    /// threshold; the run then resets so the caller can act and wait again.
    /// </summary>
    public bool Feed(ReadOnlySpan<byte> nv12, int width, int height, int stride = 0)
    {
        if (stride <= 0) stride = width;

        int min = 255, max = 0;
        for (int y = 0; y < height; y++)
        {
            var row = nv12.Slice(y * stride, width);
            for (int x = 0; x < width; x += SampleStride)
            {
                int v = row[x];
                if (v < min) min = v;
                if (v > max) max = v;
            }
        }

        // Chroma plane (NV12: U and V interleaved after the luma plane, height/2 rows).
        // A parked/standby head delivers a grey, colourless picture; a live scene carries
        // colour. Measured 2026-11-26: parked frame luma spread 81 / chroma deviation 10,
        // live scene 219 / 93.
        int uvOffset = stride * height;
        int cmax = 0;
        for (int y = 0; y < height / 2; y++)
        {
            var row = nv12.Slice(uvOffset + y * stride, width);
            for (int x = 0; x < width; x += SampleStride)
            {
                int d = Math.Abs(row[x] - 128);
                if (d > cmax) cmax = d;
            }
        }

        int lumaSpread = max - min;
        LastLumaSpread = lumaSpread;
        LastChromaSpread = cmax;

        bool flat = lumaSpread <= Tolerance
                    || (cmax <= ChromaTolerance && lumaSpread <= LumaSpreadCeiling);
        FlatRun = flat ? FlatRun + 1 : 0;

        if (FlatRun >= Threshold)
        {
            FlatRun = 0;
            TriggerCount++;
            return true;
        }
        return false;
    }

    /// <summary>Convenience for a plane of all-zeros / all-same luma (what standby looks like).</summary>
    public static byte[] FlatNv12(int width, int height, byte luma = 16, byte chroma = 128)
    {
        var buf = new byte[width * height * 3 / 2];
        for (int i = 0; i < width * height; i++) buf[i] = luma;
        for (int i = width * height; i < buf.Length; i++) buf[i] = chroma;
        return buf;
    }
}
