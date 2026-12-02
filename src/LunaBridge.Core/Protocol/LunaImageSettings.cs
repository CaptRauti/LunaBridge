using System.Globalization;

namespace LunaBridge.Core.Protocol;

/// <summary>
/// The camera's exposure program - field 1 of <c>ExposureOptions</c> (option 21). This is the
/// Auto/Pro switch of the camera's own UI, not a LunaBridge invention: the app's panel and the
/// camera's settings screen write the same field.
/// </summary>
public enum ExposureProgram
{
    /// <summary>Program 0: the camera picks ISO and shutter. Nothing else on this page has an effect.</summary>
    Auto = 0,
    /// <summary>Program 1: the operator picks the ISO, the camera picks the shutter.</summary>
    IsoPriority = 1,
    /// <summary>Program 2: the operator picks the shutter, the camera picks the ISO.</summary>
    ShutterPriority = 2,
    /// <summary>
    /// Program 3: <b>the camera does not take this one.</b> A SET naming type 21 with program 3 is
    /// answered without 21 in its success list and the stored program stays as it was; program 4 behaves
    /// the same (measured, fw 1.1.15, video bank). The official app's Pro tab fixes either the ISO
    /// (program 1) or the shutter (program 2) - it never sends 3. Kept in the enum so a raw read of 3 is
    /// named, but it is not offered by <see cref="LunaImageOptions.Programs"/> and
    /// <see cref="LunaImageOptions.Validate"/> refuses it.
    /// </summary>
    Manual = 3,
}

/// <summary>One named value for a picker: the number that goes on the wire and its label.</summary>
public sealed record ImageChoice(int Value, string Label)
{
    public override string ToString() => Label;
}

/// <summary>
/// The camera's image settings - everything on the exposure/colour page that is a photography option
/// (cmd 9 SET, cmd 10 GET, see <see cref="LunaImageOptions"/>). One immutable snapshot; the GUI edits
/// copies of it, the service sends it as a whole page and reads it back.
/// </summary>
/// <remarks>
/// Zero always means "the camera decides" for ISO, shutter, kelvin and the ISO ceiling - that is what
/// the camera itself reports in Auto (measured: program 0, iso 0, shutter 0.0, kelvin 0).
/// <para>
/// The defaults below are the camera's own, as captured from the official app on fw 1.1.15
/// (<c>docs/research/luna-command-catalog.md</c>, video-family GET). They only matter until the first
/// read-back arrives - after that the camera's word wins.
/// </para>
/// </remarks>
public sealed record ImageSettings(
    ExposureProgram Program = ExposureProgram.Auto,
    /// <summary>ISO; 0 = automatic. Verified values in <see cref="LunaImageOptions.IsoSteps"/>.</summary>
    int Iso = 0,
    /// <summary>Shutter in <b>seconds</b>; 0 = automatic. 1/50 s is 0.02.</summary>
    double ShutterSeconds = 0,
    /// <summary>ISO ceiling for the automatic programs (option 24); 0 = none. Manual with an ISO must not carry it.</summary>
    int IsoCeiling = 0,
    /// <summary>Exposure bias in <b>tenths</b> of a stop (option 7, sint32): +0.3 EV is 3, -0.7 EV is -7.</summary>
    int EvTenths = 0,
    /// <summary>White balance in Kelvin (option 39); 0 = Auto.</summary>
    int Kelvin = 0,
    /// <summary>Filter (option 18, <c>VIDEO_GAMMA_MODE</c>); see <see cref="LunaImageOptions.Filters"/>.</summary>
    int Filter = 0,
    /// <summary>Filter strength (option 104).</summary>
    int FilterStrength = 0,
    /// <summary>Colour mode (option 35): 1 Standard, 2 I-Log, 5 Dolby Vision.</summary>
    int ColorMode = 1,
    /// <summary>Sharpness (option 6): 0 Low, 1 Medium, 2 High.</summary>
    int Sharpness = 1,
    /// <summary>Autofocus mode (option 93): 1 AF-S, 3 AF-C, 6 Product Showcase.</summary>
    int AfMode = 3,
    /// <summary>Metering (option 46): 0 Matrix, 1 Face Priority.</summary>
    int Metering = 0)
{
    /// <summary>The camera's Auto page: program 0, everything else at "camera decides".</summary>
    public static readonly ImageSettings Auto = new();

    /// <summary>True while the camera decides exposure (program 0).</summary>
    public bool IsAuto => LunaImageOptions.IsAutoProgram(Program);

    /// <summary>
    /// Exposure bias as a number of stops, for display ("+0.3").
    /// </summary>
    public double EvStops => EvTenths / 10.0;

    /// <summary>Shutter as the 1/x an operator reads, or null for automatic/zero.</summary>
    public string? ShutterLabel => LunaImageOptions.ShutterLabel(ShutterSeconds);

    /// <summary>Short human-readable summary of the exposure page, used in log lines and the status.</summary>
    public string ExposureSummary()
    {
        var parts = new List<string> { Program.ToString() };
        if (Iso > 0) parts.Add($"ISO {Iso}");
        if (ShutterSeconds > 0) parts.Add(ShutterLabel ?? $"{ShutterSeconds:0.####}s");
        if (EvTenths != 0) parts.Add($"EV {EvStops.ToString("+0.0;-0.0", CultureInfo.InvariantCulture)}");
        if (IsoCeiling > 0 && Iso == 0) parts.Add($"ISO max {IsoCeiling}");
        return string.Join(", ", parts);
    }
}

/// <summary>
/// Wire format, value tables and rules for the camera's photography options (cmd 9 / cmd 10), i.e. the
/// image settings page. The zoom lives in <see cref="LunaPhotography"/> - same command, different type.
/// </summary>
/// <remarks>
/// <para>
/// <b>Source of every number here:</b> the RE documentation of the official app on Luna Ultra firmware
/// 1.1.15 (<c>C:\Users\stefa\Documents\LunaBridge-RE-Doku</c>, curated copy in the vault under
/// <c>LunaBridge-RE\</c>, plus the protocol handbook of the OpenInstaCine project:
/// <c>handbook/src/content/docs/protocol/commands.md</c> and <c>docs/research/luna-command-catalog.md</c>).
/// Nothing on this page is guessed from a camera manual - the handbook states its evidence level per row
/// ("Verified", "Observed from the official app"), and the tables below carry the same split.
/// </para>
/// <para>
/// <b>The page goes out as a whole.</b> The official app always writes a whole options message and lets
/// field 1 name the types it wants applied. We do the same: one SET per user action carries every value
/// of the page, and the camera lists in its answer which types it actually stored - that list, not the
/// transport 200, is the acceptance test (see <see cref="LunaPhotography.ParseAcceptedTypes"/>).
/// </para>
/// <para>
/// <b>Measured traps</b> (each one cost a session):
/// <list type="bullet">
/// <item><b>The camera's answer is not a receipt.</b> A SET is answered with the list of types that were
/// sent - always all of them, even for values the camera then ignores (measured: metering 2, colour mode
/// 3, sharpness 3, filter 15 in Dolby Vision). The only proof that a value arrived is the read-back.
/// Older notes here read the answer as "the camera names only what it applied" and concluded program 3
/// was refused; that was a misreading.</item>
/// <item><b>Three fields arrive late</b>, so a single read-back straight after the SET shows the old
/// page: white balance on a <i>value</i> 1.5-3.5 s (on Auto under 0.3 s), metering 0.3-1.5 s, sharpness
/// mostly fast but once still unchanged after 20 s. The service therefore polls until they match, with a
/// cap - see <c>CameraLink.SettleImageAsync</c>. Anything that reads the page once and trusts it will
/// show the operator his own change undone.</item>
/// <item><b>Dolby Vision (colour mode 5) masks the filter</b> - the GET answers 0 while the mode is on,
/// and the stored filter is back after leaving it (measured 15 -&gt; 0 -&gt; 15). I-Log and Dolby Vision
/// both answer sharpness 1 whatever is stored. Neither is a lost write.</item>
/// <item><b>Filter values outside the app's list are remapped</b> by the camera instead of rejected:
/// 3 -&gt; 22, 5 -&gt; 19, 13 -&gt; 20, 23 -&gt; 14, everything above 51 -&gt; 0 (measured twice each).
/// Only <see cref="Filters"/> is safe.</item>
/// <item>Values the camera does not know are <b>ignored, not refused</b>: metering 2/3, colour mode
/// 3/4/6/7/8, sharpness 3, filter strength 0 and AF 7 all leave the stored value standing. The pickers
/// therefore carry the verified lists and the service does not silently clamp what the operator chose.</item>
/// <item>Program 3 (Manuell) is stored together with ISO and shutter (measured: program 3 + ISO 400 +
/// 1/60 s reads back complete) but no effect could be shown for it, and the official app has no manual
/// mode. "Pro" stays ISO priority (1, ISO fixed, shutter automatic) and shutter priority (2, shutter
/// fixed, ISO automatic) - each with its own field only: the camera stores the program and quietly leaves
/// the other program's field alone (measured 1+shutter, 2+ISO).</item>
/// <item>An ISO and type 24 in the same SET lose the whole exposure: program 1 + ISO 400 + ceiling came
/// back as program 0 with ISO 0, while the same write without 24 stored program 1 + ISO 400. So the
/// ceiling is left out whenever an ISO is fixed - the official app's ISO writes carry no 24 either.</item>
/// <item>Exposure bias is stored in every program, ISO priority included (measured +2.0 and -4.0 in ISO
/// priority, both read back). Whether it has a visible effect there could not be shown over the protocol
/// - the operator's own eye is the judge.</item>
/// <item>A GET that lists type 13 answers by writing 39 = 0, i.e. it reports Auto white balance even
/// when a kelvin is stored. We never ask for 13, only for 39.</item>
/// <item>The camera does <b>not</b> validate ranges: it stores ISO 50 and 12800 and shutters of 1 s
/// even though its own UI never offers them.</item>
/// </list>
/// </para>
/// </remarks>
public static class LunaImageOptions
{
    // --- option types (field 1 of cmd 9/10, and the field number inside PhotographyOptions) --------

    /// <summary><c>SHARPNESS</c> (6): 0 Low, 1 Medium, 2 High. Verified in Standard colour.</summary>
    public const int SharpnessType = 6;
    /// <summary><c>EXPOSURE_BIAS</c> (7): EV in tenths of a stop, <b>sint32</b> (zigzag).</summary>
    public const int ExposureBiasType = 7;
    /// <summary><c>VIDEO_GAMMA_MODE</c> (18): the filter picker of the app, not a gamma curve.</summary>
    public const int FilterType = 18;
    /// <summary><c>VIDEO_EXPOSURE_OPTIONS</c> (21): the nested program/ISO/shutter message.</summary>
    public const int ExposureType = 21;
    /// <summary><c>VIDEO_ISO_TOP_LIMIT</c> (24): ISO ceiling for the automatic programs.</summary>
    public const int IsoTopLimitType = 24;
    /// <summary><c>COLOR_MODE</c> (35): 1 Standard, 2 I-Log, 5 Dolby Vision.</summary>
    public const int ColorModeType = 35;
    /// <summary><c>WHITE_BALANCE_VALUE</c> (39): kelvin, 0 = Auto.</summary>
    public const int WhiteBalanceType = 39;
    /// <summary><c>metering_enable</c> (46): 0 Matrix, 1 Face Priority.</summary>
    public const int MeteringType = 46;
    /// <summary><c>AF_MODE_TYPE</c> (93): 1 AF-S, 3 AF-C, 6 Product Showcase.</summary>
    public const int AfModeType = 93;
    /// <summary><c>GAMMA_MODE_LEVEL</c> (104): filter strength.</summary>
    public const int FilterStrengthType = 104;

    /// <summary>
    /// <c>IQ_3A_MODE</c> (100): the app lists it in every exposure SET (types <c>[21, 24, 100]</c>), and
    /// the measured manual recipe is <c>[21, 100]</c>. The value it carries is not documented, so we do
    /// <b>not</b> send a field for it - only the type in the list, exactly as the measurements describe.
    /// Whether the camera needs it at all is settled by a device probe, not by this comment: see
    /// <see cref="SetBody"/>.
    /// </summary>
    public const int Iq3aModeType = 100;

    /// <summary>The nested <c>ExposureOptions</c> field numbers.</summary>
    public const int ExposureProgramField = 1;
    public const int ExposureIsoField = 2;
    public const int ExposureShutterField = 3;

    // --- value tables ------------------------------------------------------------------------------

    /// <summary>ISO values the app offers and the handbook verified: 100 to 6400. (50 and 12800 are stored
    /// by the camera but not offered by the app; the camera does not validate ranges.)</summary>
    public static readonly int[] IsoSteps = { 100, 160, 400, 800, 1600, 3200, 6400 };

    /// <summary>ISO ceilings verified for the automatic programs; 0 = no ceiling.</summary>
    public static readonly int[] IsoCeilings = { 0, 400, 1600, 3200, 6400 };

    /// <summary>
    /// Shutters verified from 1/8000 s to 1/5 s. The wire value is seconds; the camera honours long
    /// shutters and the live preview follows them (measured: ISO 6400 at 1/5 s gives 4.98 fps).
    /// </summary>
    public static readonly double[] ShutterSteps =
    {
        1 / 8000.0, 1 / 4000.0, 1 / 2000.0, 1 / 1000.0, 1 / 500.0, 1 / 250.0, 1 / 125.0,
        1 / 60.0, 1 / 50.0, 1 / 30.0, 1 / 25.0, 1 / 15.0, 1 / 10.0, 1 / 5.0,
    };

    /// <summary>
    /// Exposure bias in tenths of a stop, in the app's third-stop scale from -4 EV to +4 EV. Verified
    /// points: +0.3 (3), -0.7 (-7), +2 (20), -2 (-20) and 0.
    /// </summary>
    public static readonly int[] EvTenthsSteps = BuildThirdStops();

    /// <summary>Kelvin values verified on the device; 0 = Auto. There is no tint. The camera takes a
    /// <b>value</b> late - measured 1.5 to 3.5 s, and once it had not arrived after 4.2 s - while 0 (Auto)
    /// is applied in under 0.3 s. So read this field back late, never right after the SET.</summary>
    public static readonly int[] KelvinSteps = { 0, 2000, 2500, 3200, 4000, 5600, 6500, 8000, 10000 };

    /// <summary>
    /// Filter values (option 18) as the official app offers them. SET verified for all ten, and the camera
    /// reports them back unchanged. <b>In Dolby Vision (colour mode 5) the filter is masked, not deleted:</b>
    /// the GET answers 0 while the mode is active and the stored value is back after leaving it (measured
    /// 15 -> 0 -> 15). Values outside this list are not safe - the camera remaps some of them silently
    /// (measured 3 -> 22, 5 -> 19, 13 -> 20, 23 -> 14, and anything above 51 falls back to 0).
    /// </summary>
    public static readonly ImageChoice[] Filters =
    {
        new(0, "Standard"), new(1, "Standard+"), new(15, "Leica Natural"), new(16, "Leica Vivid"),
        new(24, "NC Film"), new(26, "GR-F"), new(34, "Positive Film"), new(36, "Leica Chrome"),
        new(37, "Cinematic"), new(38, "Fresh"),
    };

    /// <summary>Colour modes (option 35). Verified: 1, 2 and 5. Vivid (3) and HDR (4) are ignored - the
    /// stored mode stays what it was - so both are deliberately absent here. I-Log and Dolby Vision both
    /// answer sharpness 1 whatever is stored, and Dolby Vision masks the filter (see <see cref="Filters"/>).</summary>
    public static readonly ImageChoice[] ColorModes =
    {
        new(1, "Standard"), new(2, "I-Log"), new(5, "Dolby Vision"),
    };

    /// <summary>
    /// Sharpness (option 6). 0, 1 and 2 are verified, 3 is ignored (the stored value stays). <b>The write
    /// is unreliable and can take seconds:</b> measured mostly within 0.3 s, but once a change had still
    /// not arrived after 20 s - and in I-Log and Dolby Vision the camera reports 1 regardless. Do not read
    /// this field back once and call it truth.
    /// </summary>
    public static readonly ImageChoice[] SharpnessLevels =
    {
        new(0, "Niedrig"), new(1, "Mittel"), new(2, "Hoch"),
    };

    /// <summary>Autofocus modes (option 93). 0, 2, 4, 5 are stored by the camera but never offered by the
    /// app; 7 is ignored. Shared across function modes.</summary>
    public static readonly ImageChoice[] AfModes =
    {
        new(1, "AF-S"), new(3, "AF-C"), new(6, "Produkt-Showcase"),
    };

    /// <summary>Metering (option 46). Takes effect late, like kelvin: measured 0.3 to 1.5 s for a value,
    /// 0 again later still. 2 and 3 are ignored (the stored value stays). Read it back late.</summary>
    public static readonly ImageChoice[] Meterings =
    {
        new(0, "Matrix"), new(1, "Gesicht"),
    };

    /// <summary>
    /// Program value the camera reports for "Auto" outside the video bank. <b>Measured on the device:</b>
    /// the still and slow-motion banks answer a GET of the video exposure type with <c>program 5</c> for
    /// their automatic exposure, while the video bank answers 0. Both mean "the camera picks ISO and
    /// shutter", so <see cref="Parse"/> folds 5 onto <see cref="ExposureProgram.Auto"/>; written back as
    /// 0, which is what the official app sends when it restores Auto.
    /// </summary>
    public const int AutoProgramInStillBank = 5;

    /// <summary>True for both "Auto" spellings: the video bank's 0 and the still bank's 5.</summary>
    public static bool IsAutoProgram(ExposureProgram p)
        => p == ExposureProgram.Auto || (int)p == AutoProgramInStillBank;

    /// <summary>Fold the camera's bank-specific "Auto" value onto <see cref="ExposureProgram.Auto"/>.</summary>
    public static ExposureProgram NormalizeProgram(int raw)
        => raw == AutoProgramInStillBank ? ExposureProgram.Auto : (ExposureProgram)raw;

    /// <summary>
    /// Program names for the picker. <b>Program 3 (Manuell) is deliberately absent.</b> Measured on
    /// fw 1.1.15 (video bank): the camera <i>does</i> store it - a SET with program 3, ISO 400 and 1/60 s
    /// reads back as program 3 with both values - but no effect could be shown for it, and the official
    /// app does not offer a manual mode either. A wrong manual exposure in the stream is worse than none,
    /// so "Pro" stays ISO priority and shutter priority, the two levers the app's Pro tab writes.
    /// (The older note here claimed the camera drops program 3 because its answer omits type 21; that was
    /// a misreading - the answer always names every type that was sent, whatever the camera does with it.)
    /// </summary>
    public static readonly ImageChoice[] Programs =
    {
        new((int)ExposureProgram.Auto, "Auto"),
        new((int)ExposureProgram.IsoPriority, "ISO-Prioritaet"),
        new((int)ExposureProgram.ShutterPriority, "Verschluss-Prioritaet"),
    };

    private static int[] BuildThirdStops()
    {
        // A third of a stop is 10/3 = 3.33 tenths, so the scale is round(third * 10 / 3):
        // 0, +0.3 (3), +0.7 (7), +1.0 (10), ... +4.0 (40) - the values measured on the device.
        var list = new List<int>();
        for (int third = -12; third <= 12; third++) list.Add((int)Math.Round(third * 10 / 3.0));
        return list.Distinct().OrderBy(v => v).ToArray();
    }

    /// <summary>"1/50" for 0.02 s, or null for automatic/zero. Rounds to the nearest whole denominator,
    /// which is how shutters are spoken - 1/8000 to 1/5.</summary>
    public static string? ShutterLabel(double seconds)
    {
        if (seconds <= 0) return null;
        if (seconds >= 1) return $"{seconds:0.##}s";
        return $"1/{Math.Round(1 / seconds)}";
    }

    /// <summary>Which colour the camera reports while I-Log is on: it always reports sharpness 1, the
    /// stored value shows again after switching back to Standard.</summary>
    public static bool IsLogColor(int colorMode) => colorMode == 2;

    /// <summary>
    /// True when the ISO ceiling has to be left out of the message: whenever an ISO is fixed. With type
    /// 24 in the same SET the camera drops the whole exposure - ISO priority with an ISO and the ceiling
    /// came back as program 0 with ISO 0 (measured, fw 1.1.15, video bank); without 24 the same write
    /// stores program 1 and the ISO. The official app follows the same rule: its ISO writes carry no 24.
    /// </summary>
    public static bool MustOmitIsoCeiling(ImageSettings s)
        => s.Iso > 0;

    /// <summary>
    /// The types a page carries, in the order the official app uses (exposure first). Field 24 is left
    /// out when <see cref="MustOmitIsoCeiling"/> says so, and type 100 (IQ 3A) is only a name in the list
    /// - no field of its own, because its value is not documented.
    /// </summary>
    public static List<int> TypesFor(ImageSettings s, bool withIq3a = true)
    {
        var types = new List<int> { ExposureType };
        if (!MustOmitIsoCeiling(s)) types.Add(IsoTopLimitType);
        types.Add(ExposureBiasType);
        types.Add(WhiteBalanceType);
        types.Add(FilterType);
        types.Add(FilterStrengthType);
        types.Add(SharpnessType);
        types.Add(MeteringType);
        types.Add(AfModeType);
        types.Add(ColorModeType);
        if (withIq3a) types.Add(Iq3aModeType);
        return types;
    }

    /// <summary>
    /// cmd 9 <c>SET_PHOTOGRAPHY_OPTIONS</c> body for the whole image settings page:
    /// <c>{1: &lt;packed types&gt;, 2: PhotographyOptions{...}, 3: function_mode}</c>.
    /// <para>
    /// The type list is <b>packed</b> on SET and unpacked on GET - that asymmetry is the app's own
    /// encoding (see <see cref="LunaPhotography.SetZoomBody"/>, verified against the captures).
    /// </para>
    /// </summary>
    /// <param name="s">The page to apply.</param>
    /// <param name="functionMode">Function mode the values belong to; 7 = normal video.</param>
    /// <param name="withIq3a">Include type 100 in the name list (see <see cref="Iq3aModeType"/>).</param>
    public static byte[] SetBody(ImageSettings s, ushort functionMode = LunaPhotography.FunctionModeVideo,
        bool withIq3a = true)
    {
        // Nested ExposureOptions: program, ISO, shutter in seconds.
        var exposure = new List<byte>(16);
        if (!IsAutoProgram(s.Program)) ProtoVarint.WriteField(exposure, ExposureProgramField, (ulong)s.Program);
        if (s.Iso > 0) ProtoVarint.WriteField(exposure, ExposureIsoField, (ulong)s.Iso);
        if (s.ShutterSeconds > 0) ProtoVarint.WriteDoubleField(exposure, ExposureShutterField, s.ShutterSeconds);

        var inner = new List<byte>(64);
        ProtoVarint.WriteBytesField(inner, ExposureType, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(exposure));
        if (!MustOmitIsoCeiling(s)) ProtoVarint.WriteField(inner, IsoTopLimitType, (ulong)s.IsoCeiling);
        ProtoVarint.WriteSignedField(inner, ExposureBiasType, s.EvTenths);
        ProtoVarint.WriteField(inner, WhiteBalanceType, (ulong)s.Kelvin);
        ProtoVarint.WriteField(inner, FilterType, (ulong)s.Filter);
        ProtoVarint.WriteField(inner, FilterStrengthType, (ulong)s.FilterStrength);
        ProtoVarint.WriteField(inner, SharpnessType, (ulong)s.Sharpness);
        ProtoVarint.WriteField(inner, MeteringType, (ulong)s.Metering);
        ProtoVarint.WriteField(inner, AfModeType, (ulong)s.AfMode);
        ProtoVarint.WriteField(inner, ColorModeType, (ulong)s.ColorMode);

        var packed = new List<byte>(16);
        foreach (int t in TypesFor(s, withIq3a)) ProtoVarint.WriteValue(packed, (ulong)t);

        var body = PageFields(packed, inner);
        ProtoVarint.WriteField(body, 3, functionMode);
        return body.ToArray();
    }

    /// <summary>
    /// The shape of a <c>GetPhotographyOptionsResp</c>: <c>{1: &lt;type list&gt;, 2: PhotographyOptions}</c> -
    /// the page a SET carries, without the function mode. The camera answers the GET exactly like this
    /// (measured), so the mock builds its answer with it and a test can check the round trip.
    /// </summary>
    public static byte[] AnswerBody(ImageSettings s)
    {
        var exposure = new List<byte>(16);
        if (!IsAutoProgram(s.Program)) ProtoVarint.WriteField(exposure, ExposureProgramField, (ulong)s.Program);
        if (s.Iso > 0) ProtoVarint.WriteField(exposure, ExposureIsoField, (ulong)s.Iso);
        if (s.ShutterSeconds > 0) ProtoVarint.WriteDoubleField(exposure, ExposureShutterField, s.ShutterSeconds);

        var inner = new List<byte>(64);
        ProtoVarint.WriteBytesField(inner, ExposureType, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(exposure));
        if (!MustOmitIsoCeiling(s)) ProtoVarint.WriteField(inner, IsoTopLimitType, (ulong)s.IsoCeiling);
        ProtoVarint.WriteSignedField(inner, ExposureBiasType, s.EvTenths);
        ProtoVarint.WriteField(inner, WhiteBalanceType, (ulong)s.Kelvin);
        ProtoVarint.WriteField(inner, FilterType, (ulong)s.Filter);
        ProtoVarint.WriteField(inner, FilterStrengthType, (ulong)s.FilterStrength);
        ProtoVarint.WriteField(inner, SharpnessType, (ulong)s.Sharpness);
        ProtoVarint.WriteField(inner, MeteringType, (ulong)s.Metering);
        ProtoVarint.WriteField(inner, AfModeType, (ulong)s.AfMode);
        ProtoVarint.WriteField(inner, ColorModeType, (ulong)s.ColorMode);

        var packed = new List<byte>(16);
        foreach (int t in TypesFor(s)) ProtoVarint.WriteValue(packed, (ulong)t);

        return PageFields(packed, inner).ToArray();
    }

    /// <summary>The <c>{1: packed types, 2: nested options}</c> head that SET and GET answer share.</summary>
    private static List<byte> PageFields(List<byte> packed, List<byte> inner)
    {
        var body = new List<byte>(inner.Count + packed.Count + 8);
        ProtoVarint.WriteBytesField(body, 1, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(packed));
        ProtoVarint.WriteBytesField(body, 2, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(inner));
        return body;
    }

    /// <summary>
    /// cmd 10 <c>GET_PHOTOGRAPHY_OPTIONS</c> body: the type list <b>unpacked</b> (one field-1 varint per
    /// type) plus the function mode. Type 13 is deliberately absent - asking for it would clear the
    /// stored kelvin in the reply.
    /// </summary>
    public static byte[] GetBody(ushort functionMode = LunaPhotography.FunctionModeVideo)
    {
        var o = new List<byte>(24);
        foreach (int t in new[]
                 {
                     ExposureType, IsoTopLimitType, ExposureBiasType, WhiteBalanceType, FilterType,
                     FilterStrengthType, SharpnessType, MeteringType, AfModeType, ColorModeType,
                 })
            ProtoVarint.WriteField(o, 1, (ulong)t);
        ProtoVarint.WriteField(o, 2, functionMode);
        return o.ToArray();
    }

    /// <summary>
    /// Check a page against the values measured on the device before it is sent. The camera does not
    /// validate ranges: an unknown ISO, shutter or kelvin is stored or ignored without an error, so the
    /// app would show a setting the camera never took. Refusing here keeps the UI honest.
    /// </summary>
    /// <returns>True when the page can be sent, otherwise false with a reason in <paramref name="problem"/>.</returns>
    public static bool Validate(ImageSettings s, out string problem)
    {
        // Programm 3 (Manuell) bieten wir nicht an: die Kamera speichert es zwar samt ISO und Verschluss
        // (gemessen), eine Wirkung liess sich aber nicht nachweisen - und die App bietet es ebenfalls nicht.
        // Der alte Grund hier ("die Antwort nennt Typ 21 nicht") war ein Fehlschluss: die Antwort nennt
        // immer alle gesendeten Typen. Geprueft zuerst, damit der Bediener den gemessenen Grund sieht.
        if (s.Program == ExposureProgram.Manual || (int)s.Program == 4)
        {
            problem = $"Manuell (Programm {(int)s.Program}) bietet diese Kamera nicht an - ISO- oder Verschluss-Prioritaet waehlen";
            return false;
        }

        if (!Programs.Any(p => p.Value == (int)s.Program) && (int)s.Program != AutoProgramInStillBank)
        { problem = $"unbekanntes Belichtungsprogramm {(int)s.Program}"; return false; }

        if (s.Iso != 0 && !IsoSteps.Contains(s.Iso))
        { problem = $"ISO {s.Iso} steht nicht in der Liste der Kamera ({string.Join(", ", IsoSteps)})"; return false; }

        if (s.ShutterSeconds != 0 && !ShutterSteps.Any(v => Math.Abs(v - s.ShutterSeconds) <= v * 1e-6))
        { problem = $"Verschlusszeit {ShutterLabel(s.ShutterSeconds) ?? s.ShutterSeconds.ToString()} steht nicht in der Liste"; return false; }

        if (!IsoCeilings.Contains(s.IsoCeiling))
        { problem = $"ISO-Obergrenze {s.IsoCeiling} steht nicht in der Liste der Kamera"; return false; }

        if (!EvTenthsSteps.Contains(s.EvTenths))
        { problem = $"EV {s.EvTenths / 10.0:0.#} liegt nicht auf der Drittelstufen-Skala"; return false; }

        if (!KelvinSteps.Contains(s.Kelvin))
        { problem = $"Weissabgleich {s.Kelvin} K steht nicht in der Liste"; return false; }

        if (!Filters.Any(f => f.Value == s.Filter))
        { problem = $"Filter {s.Filter} steht nicht in der Liste"; return false; }

        if (!ColorModes.Any(c => c.Value == s.ColorMode))
        { problem = $"Farbmodus {s.ColorMode} steht nicht in der Liste (Vivid und HDR speichert die Kamera nicht)"; return false; }

        if (!SharpnessLevels.Any(v => v.Value == s.Sharpness))
        { problem = $"Schaerfe {s.Sharpness} steht nicht in der Liste"; return false; }

        if (!AfModes.Any(a => a.Value == s.AfMode))
        { problem = $"Autofokus {s.AfMode} steht nicht in der Liste"; return false; }

        if (!Meterings.Any(m => m.Value == s.Metering))
        { problem = $"Messmethode {s.Metering} steht nicht in der Liste"; return false; }

        // Jedes Prioritaetsprogramm besitzt genau ein Feld: die Kamera speichert das Programm und laesst
        // das Feld des anderen Programms still liegen (gemessen: 1+Verschluss -> Verschluss bleibt auto,
        // 2+ISO -> ISO bleibt 0; die Antwort nennt trotzdem alle Typen, sie ist kein Beleg). Die App
        // schickt die Kombination deshalb gar nicht erst - sonst zeigt sie einen Wert, den die Kamera nie
        // genommen hat.
        if (s.Program == ExposureProgram.IsoPriority && s.ShutterSeconds > 0)
        {
            problem = "ISO-Prioritaet haelt den Verschluss automatisch - die Kamera laesst den Verschluss liegen";
            return false;
        }

        if (s.Program == ExposureProgram.ShutterPriority && s.Iso > 0)
        {
            problem = "Verschluss-Prioritaet haelt den ISO automatisch - die Kamera laesst den ISO liegen";
            return false;
        }

        if (s.Program == ExposureProgram.IsoPriority && s.Iso == 0)
        { problem = "ISO-Prioritaet ohne ISO: die Kamera laesst das Programm liegen - erst einen ISO waehlen"; return false; }

        if (s.Program == ExposureProgram.ShutterPriority && s.ShutterSeconds == 0)
        { problem = "Verschluss-Prioritaet ohne Verschluss: die Kamera laesst das Programm liegen - erst eine Zeit waehlen"; return false; }

        if (IsAutoProgram(s.Program) && s.Iso > 0)
        { problem = "Auto mit festem ISO: die Kamera ignoriert das ISO - ISO-Prioritaet waehlen"; return false; }

        if (IsAutoProgram(s.Program) && s.ShutterSeconds > 0)
        { problem = "Auto mit festem Verschluss: die Kamera ignoriert das - Verschluss-Prioritaet waehlen"; return false; }

        problem = "";
        return true;
    }

    /// <summary>
    /// Read an <c>ImageSettings</c> out of a body, tolerating both shapes seen in practice: the bare
    /// <c>PhotographyOptions</c> (what the nested part of a SET looks like) and the wrapped
    /// <c>{2: PhotographyOptions}</c> of <c>GetPhotographyOptionsResp</c> and of notification 8334.
    /// Returns false when the body carries none of our types at all, so a reply about the zoom cannot be
    /// mistaken for a full page of zeroes.
    /// </summary>
    public static bool TryParse(ReadOnlySpan<byte> payload, out ImageSettings settings)
    {
        settings = new ImageSettings();
        if (payload.Length == 0) return false;

        bool found = false;
        var s = new ImageSettings();
        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) break;
            switch (wire)
            {
                case 0:
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var v)) { pos = payload.Length; break; }
                    if (ApplyVarint(ref s, field, v)) found = true;
                    break;
                case 1: // fixed64 - not part of this page (that is the zoom)
                    if (!ProtoVarint.TryReadDoubleAt(payload, ref pos, out _)) pos = payload.Length;
                    break;
                case 2:
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) { pos = payload.Length; break; }
                    int end = pos + (int)len;
                    if (end > payload.Length) { pos = payload.Length; break; }
                    var nested = payload.Slice(pos, (int)len);
                    if (field == ExposureType)
                    {
                        if (TryParseExposure(nested, out var exp)) { s = s with { Program = exp.Program, Iso = exp.Iso, ShutterSeconds = exp.Shutter }; found = true; }
                    }
                    else if (!found && TryParse(nested, out var inner)) // wrapped {2: PhotographyOptions}
                    {
                        s = Merge(s, inner);
                        found = true;
                    }
                    pos = end;
                    break;
                case 5:
                    pos += 4;
                    if (pos > payload.Length) pos = payload.Length;
                    break;
                default:
                    pos = payload.Length;
                    break;
            }
        }

        if (!found) return false;
        settings = s;
        return true;
    }

    /// <summary>
    /// Die Optionsnummern, die ein Body nennt, als Text fuers Protokoll - z. B.
    /// "21 Belichtung, 24 ISO-Deckel". Ein 8334-Body ist oft ein <b>Fragment</b> (nur die Option, die
    /// die Kamera selbst geaendert hat); genau das zu zeigen ist die ehrliche Auskunft. Ein Fragment
    /// als ganze Seite auszugeben hat im Log schon "Kamera meldet Auto" behauptet, obwohl die Kamera
    /// auf ISO-Vorrang stand (gemessen 02.12.2026).
    /// </summary>
    public static string DescribeTypes(ReadOnlySpan<byte> body)
    {
        var seen = new List<int>();
        int pos = 0;
        while (pos < body.Length)
        {
            if (!ProtoVarint.TryReadTag(body, ref pos, out int field, out int wire)) break;
            if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(body, ref pos, out var v)) break;
                if (field == 1 && !seen.Contains((int)v)) seen.Add((int)v);   // Typenliste
            }
            else if (wire == 2)
            {
                if (!ProtoVarint.TryReadValue(body, ref pos, out var len)) break;
                int end = pos + (int)len;
                if (end > body.Length) break;
                var nested = body.Slice(pos, (int)len);
                if (field == 1)   // gepackte Typenliste (SET): blanke Varints, keine Tags
                {
                    int p = 0;
                    while (p < nested.Length && ProtoVarint.TryReadValue(nested, ref p, out var v))
                        if (!seen.Contains((int)v)) seen.Add((int)v);
                }
                else if (field == 2)   // die eigentliche Optionsliste: die Feldnummern sind die Optionen
                {
                    foreach (var (f, _) in ProtoVarint.ReadVarintFields(nested))
                        if (!seen.Contains(f)) seen.Add(f);
                }
                pos = end;
            }
            else if (wire == 1) pos += 8;
            else if (wire == 5) pos += 4;
            else break;
            if (pos > body.Length) break;
        }

        if (seen.Count == 0) return "keine Option genannt";
        var text = new System.Text.StringBuilder();
        foreach (int n in seen)
        {
            if (text.Length > 0) text.Append(", ");
            text.Append(n).Append(' ').Append(OptionName(n));
        }
        return text.ToString();
    }

    /// <summary>Deutscher Kurzname einer Optionsnummer - nur fuer das Protokoll, unbekannte bleiben nackt.</summary>
    private static string OptionName(int type) => type switch
    {
        SharpnessType => "Schaerfe",
        ExposureBiasType => "EV",
        FilterType => "Filter",
        ExposureType => "Belichtung",
        IsoTopLimitType => "ISO-Deckel",
        ColorModeType => "Farbmodus",
        WhiteBalanceType => "Weissabgleich",
        MeteringType => "Messung",
        AfModeType => "AF",
        FilterStrengthType => "Filterstaerke",
        Iq3aModeType => "Betriebsart",
        _ => "?",
    };

    private static ImageSettings Merge(ImageSettings into, ImageSettings from)
        => into with
        {
            Program = from.Program, Iso = from.Iso, ShutterSeconds = from.ShutterSeconds,
            IsoCeiling = from.IsoCeiling, EvTenths = from.EvTenths, Kelvin = from.Kelvin,
            Filter = from.Filter, FilterStrength = from.FilterStrength, ColorMode = from.ColorMode,
            Sharpness = from.Sharpness, AfMode = from.AfMode, Metering = from.Metering,
        };

    private static bool ApplyVarint(ref ImageSettings s, int field, ulong value)
    {
        switch (field)
        {
            case IsoTopLimitType:
                // The camera stores a sentinel (4294964096) for "no ceiling" - do not show it as an ISO.
                s = s with { IsoCeiling = value > int.MaxValue ? 0 : (int)value };
                return true;
            case ExposureBiasType:
                s = s with { EvTenths = ProtoVarint.UnZigZag32(value) };
                return true;
            case WhiteBalanceType:
                s = s with { Kelvin = value > int.MaxValue ? 0 : (int)value };
                return true;
            case FilterType:
                s = s with { Filter = (int)value };
                return true;
            case FilterStrengthType:
                s = s with { FilterStrength = (int)value };
                return true;
            case SharpnessType:
                s = s with { Sharpness = (int)value };
                return true;
            case MeteringType:
                s = s with { Metering = (int)value };
                return true;
            case AfModeType:
                s = s with { AfMode = (int)value };
                return true;
            case ColorModeType:
                s = s with { ColorMode = (int)value };
                return true;
            default:
                return false;
        }
    }

    private static bool TryParseExposure(ReadOnlySpan<byte> data, out (ExposureProgram Program, int Iso, double Shutter) result)
    {
        result = default;
        bool any = false;
        int program = 0, iso = 0;
        double shutter = 0;
        int pos = 0;
        while (pos < data.Length)
        {
            if (!ProtoVarint.TryReadTag(data, ref pos, out int field, out int wire)) break;
            if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(data, ref pos, out var v)) break;
                if (field == ExposureProgramField) { program = (int)v; any = true; }
                else if (field == ExposureIsoField) { iso = v > int.MaxValue ? 0 : (int)v; any = true; }
            }
            else if (wire == 1)
            {
                if (!ProtoVarint.TryReadDoubleAt(data, ref pos, out var d)) break;
                if (field == ExposureShutterField) { shutter = d; any = true; }
            }
            else break;
        }
        result = (NormalizeProgram(program), iso, shutter);
        return any;
    }
}
