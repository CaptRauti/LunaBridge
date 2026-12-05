namespace LunaBridge.Core.Ndi;

/// <summary>
/// Who is taking the picture right now — the answer of <c>NDIlib_send_get_tally</c>.
/// </summary>
/// <remarks>
/// Set by whoever receives the source: OBS with DistroAV marks the source on program when it is in
/// the live scene and on preview when it sits in the preview pane, vMix and TriCaster do the same.
/// It is a property of the NDI connection, not of the camera — the camera never knows, which is why
/// the tally frame in the GUI can only come from the sender.
/// </remarks>
public enum NdiTally
{
    /// <summary>Nobody has us on program or preview — we are just sending into the void.</summary>
    Off,

    /// <summary>A receiver has us on preview (the next shot).</summary>
    Preview,

    /// <summary>A receiver has us on program — we are on air.</summary>
    Program,
}

/// <summary>
/// The words the tally travels under, in the status line and in <c>GET /api/status</c>.
/// </summary>
/// <remarks>
/// One place for both ends on purpose: the service writes the string, the GUI reads it back and
/// colours its frame, and the HTTP client compares against the same words. A second spelling
/// ("on-air", "PGM") somewhere would be a silent mismatch — the frame would simply never turn red.
/// </remarks>
public static class NdiTallyText
{
    /// <summary>Nobody takes the picture.</summary>
    public const string Off = "off";

    /// <summary>Someone has us on preview.</summary>
    public const string Preview = "preview";

    /// <summary>Someone has us on program.</summary>
    public const string Program = "program";

    /// <summary>The word for a tally value.</summary>
    public static string Describe(NdiTally tally) => tally switch
    {
        NdiTally.Program => Program,
        NdiTally.Preview => Preview,
        _ => Off,
    };

    /// <summary>
    /// Reads a tally word back. Returns false for anything else — null from an older service, an
    /// unknown word, an empty string. The caller must then show no tally at all rather than an
    /// "off" frame: "I cannot tell" and "nobody is watching" are different statements.
    /// </summary>
    public static bool TryParse(string? text, out NdiTally tally)
    {
        tally = NdiTally.Off;
        if (string.IsNullOrWhiteSpace(text)) return false;

        switch (text.Trim().ToLowerInvariant())
        {
            case Program: tally = NdiTally.Program; return true;
            case Preview: tally = NdiTally.Preview; return true;
            case Off: tally = NdiTally.Off; return true;
            default: return false;
        }
    }
}
