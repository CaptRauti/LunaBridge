namespace LunaBridge.Core.Protocol;

/// <summary>
/// The camera's photography options - today only the zoom, which is the lever behind the app's zoom
/// bar and reaches <b>15x</b>.
/// </summary>
/// <remarks>
/// <para>
/// Evidence (fw 1.1.15, official iOS app captured 2026-12-02): every tap on a zoom preset and every
/// swipe of the zoom bar is <c>cmd 9 SET_PHOTOGRAPHY_OPTIONS</c> with the option type list
/// <c>[53]</c> and <c>PhotographyOptions.zoom_scale</c> (field 53) as a <b>fixed64 double</b>. The
/// presets the app offers are <c>1.0 / 2.0 / 3.0 / 6.0 / 15.0</c>; the bar itself streams <c>[53]</c>
/// SETs 10-25 ms apart with two-decimal values (1.04, 1.09, ... 4.14), i.e. the range is continuous
/// and the app just paces its messages.
/// </para>
/// <para>
/// Limits measured on the device, not inferred from the manual: values <b>above 15.0 or below 1.0
/// are ignored, not clamped</b> - the camera keeps its last value and the SET is simply not listed in
/// the answer's <c>success_types</c>. So the UI has to clamp, which is why <see cref="ClampZoom"/>
/// exists. A mode change resets the zoom to <c>1.0</c> and the camera announces it itself with
/// notification <c>8334</c> (<c>{1:53, 2:{53:1.0}, 3:&lt;previous function mode&gt;}</c>).
/// </para>
/// <para>
/// <c>cmd 170 SET_ZOOM</c> / <c>171 GET_ZOOM</c> do exist in the APK (<c>ZoomControl</c> with
/// <c>SET_VALUE / CONTINUOUS_IN / CONTINUOUS_OUT / STOP</c>) but they are <b>not</b> what the app
/// uses - the measured zoom path is cmd 9. Do not "simplify" this to cmd 170.
/// </para>
/// </remarks>
public static class LunaPhotography
{
    /// <summary>Smallest zoom the camera accepts (1x = wide).</summary>
    public const double ZoomMin = 1.0;

    /// <summary>Largest zoom the camera accepts. Measured: 15.0 works, anything above is ignored.
    /// The camera's fixed step points are 1x / 2x / 3x / 6x / 12x / 15x; in between it takes continuous values.
    /// <para>
    /// This is the camera's own scale and it holds for every lens: a screw-on lens multiplies the
    /// <i>effective</i> focal length, it does not raise what the camera accepts. A lens therefore only
    /// shifts the window the slider covers - <see cref="ZoomWindow.Min"/>/<see cref="ZoomWindow.Max"/> are
    /// display values, <see cref="ToCameraZoom"/> converts them down to this scale.
    /// </para></summary>
    public const double ZoomMax = 15.0;

    /// <summary>
    /// One lens' zoom window: the range the slider may cover (in <b>display</b> units, i.e. what the
    /// operator sees) and the camera's fixed step points inside it.
    /// <para>
    /// Wide (the lens the camera ships with): 1x … 15x, steps 1 / 2 / 3 / 6 / 12 / 15 - identical to the
    /// camera's own scale, magnification 1.0.
    /// </para>
    /// <para>
    /// Tele (optional screw-on lens, 1.5x): 4.5x … 22.5x, steps 4.5 / 9 / 13.5 / 18 / 22.5. Those are the
    /// camera's own 3 / 6 / 9 / 12 / 15 times the lens' <see cref="Magnification"/>, so the whole window
    /// still fits the camera's 1..15 wall. The window starts at 4.5x (= camera 3x) because the screw-on
    /// lens vignettes below that.
    /// </para>
    /// Between the steps the range is continuous; the steps are anchors, not the only reachable values.
    /// </summary>
    /// <param name="Magnification">What the lens multiplies the camera's own scale by: 1.0 for the lens the
    /// camera ships with, 1.5 for the tele lens. The tele window is only reachable through this factor -
    /// measured on the device, a SET of 18.0x / 22.5x was answered with Ok while the camera stayed at
    /// 13.5x, because display values were sent as if they were camera values and the camera ignores
    /// anything above 15.0 instead of clamping it.</param>
    public sealed record ZoomWindow(string Id, double Min, double Max, double[] Steps, double Magnification);

    public static readonly ZoomWindow WideZoom = new("wide", 1.0, 15.0, new[] { 1.0, 2.0, 3.0, 6.0, 12.0, 15.0 }, 1.0);
    public static readonly ZoomWindow TeleZoom = new("tele", 4.5, 22.5, new[] { 4.5, 9.0, 13.5, 18.0, 22.5 }, 1.5);

    /// <summary>Zoom window for a lens id: "tele" for the screw-on tele lens, anything else = wide.</summary>
    public static ZoomWindow ZoomFor(string? lensId)
        => string.Equals(lensId, TeleZoom.Id, StringComparison.OrdinalIgnoreCase) ? TeleZoom : WideZoom;

    /// <summary>
    /// Display value -> the value the camera wants: divide by the lens' magnification (tele 22.5x on the
    /// slider = camera 15.0x). <b>Every</b> zoom that goes on the wire must pass through here - the
    /// camera's own scale is the only one it understands, and it ignores rather than clamps.
    /// </summary>
    public static double ToCameraZoom(double displayZoom, string? lensId = null)
        => displayZoom / ZoomFor(lensId).Magnification;

    /// <summary>
    /// The camera's own value -> the display value for the fitted lens (tele: camera 15.0x = 22.5x on the
    /// slider). For the read-back after a SET and for the camera's own <c>8334</c> report.
    /// </summary>
    public static double ToDisplayZoom(double cameraZoom, string? lensId = null)
        => cameraZoom * ZoomFor(lensId).Magnification;

    /// <summary><c>FunctionMode</c> normal video - the mode every captured zoom SET carried.</summary>
    public const ushort FunctionModeVideo = 7;

    /// <summary><c>PhotographyOptionType.ZOOM_SCALE</c> - the type list entry that selects the zoom.</summary>
    public const int ZoomScaleType = 53;

    /// <summary><c>PhotographyOptions.zoom_scale</c> - fixed64 double in the nested options message.</summary>
    public const int ZoomScaleField = 53;

    /// <summary>
    /// Pull a zoom into the range the camera accepts. Required on the UI side: the camera does not
    /// clamp, it ignores (measured), so an out-of-range value would look like a dead control.
    /// </summary>
    public static double ClampZoom(double zoom, string? lensId = null)
    {
        var w = ZoomFor(lensId);
        if (double.IsNaN(zoom)) return w.Min;
        return Math.Clamp(zoom, w.Min, w.Max);
    }

    /// <summary>
    /// In range for the given lens (wide when <paramref name="lensId"/> is null). Checks the display
    /// window <b>and</b> the camera's own 1..15 wall, because the lens window is derived from that wall:
    /// a window that outran it would pass values the camera ignores silently, which looks like a dead
    /// control. (Measured: exactly that happened with the tele lens before
    /// <see cref="ToCameraZoom"/> was applied to outgoing values.)
    /// </summary>
    public static bool IsZoomInRange(double zoom, string? lensId = null)
    {
        var w = ZoomFor(lensId);
        if (double.IsNaN(zoom) || zoom < w.Min || zoom > w.Max) return false;
        double camera = ToCameraZoom(zoom, lensId);
        return camera >= ZoomMin && camera <= ZoomMax;
    }

    /// <summary>
    /// The lens' step point nearest to <paramref name="zoom"/>, or null when it is farther than
    /// <paramref name="tolerance"/> from every step. Used by the slider's magnet: the range stays
    /// continuous, but the steps are easy to land on exactly.
    /// </summary>
    public static double? NearestZoomStep(double zoom, string? lensId = null, double tolerance = 0.2)
    {
        double? best = null;
        foreach (var s in ZoomFor(lensId).Steps)
            if (Math.Abs(s - zoom) <= tolerance && (best is null || Math.Abs(s - zoom) < Math.Abs(best.Value - zoom)))
                best = s;
        return best;
    }

    /// <summary>
    /// cmd 9 <c>SET_PHOTOGRAPHY_OPTIONS</c> body:
    /// <c>SetPhotographyOptions{1: [53], 2: PhotographyOptions{53: zoom}, 3: function_mode}</c>.
    /// <para>
    /// Reference for <c>zoom = 2.0</c>, byte for byte as the official app sends it:
    /// <c>0A 01 35 | 12 0A | A9 03 &lt;00 00 00 00 00 00 00 40&gt; | 18 07</c>.
    /// The type list is <b>packed</b> here (field 1 length-delimited) while the GET below sends it
    /// unpacked - that asymmetry is the app's own encoding, verified against
    /// <c>tools/luna_wire.py</c> (<c>photography_set</c> = <c>blob(1, packed)</c>) and the captured
    /// <c>0A 01 5B 18 07</c> for a type-91 SET. The nested part
    /// <c>12 0A A9 03 &lt;double&gt;</c> is the literal capture
    /// <c>120AA9030000000000000040</c> decoded as <c>{2:{53:d2}}</c>.
    /// </para>
    /// </summary>
    public static byte[] SetZoomBody(double zoom, ushort functionMode = FunctionModeVideo)
    {
        var inner = new List<byte>(10);
        ProtoVarint.WriteDoubleField(inner, ZoomScaleField, zoom);

        var packed = new List<byte>(2);
        ProtoVarint.WriteValue(packed, ZoomScaleType);

        var o = new List<byte>(inner.Count + packed.Count + 8);
        ProtoVarint.WriteTag(o, 1, 2);                  // repeated option_types, packed
        ProtoVarint.WriteValue(o, (ulong)packed.Count);
        o.AddRange(packed);
        ProtoVarint.WriteTag(o, 2, 2);                  // field 2, length-delimited (nested options)
        ProtoVarint.WriteValue(o, (ulong)inner.Count);
        o.AddRange(inner);
        ProtoVarint.WriteField(o, 3, functionMode);    // FunctionMode
        return o.ToArray();
    }

    /// <summary>
    /// cmd 10 <c>GET_PHOTOGRAPHY_OPTIONS</c> body: <c>{1: [53], 2: function_mode}</c>.
    /// The answer is <c>GetPhotographyOptionsResp{1: [53], 2: PhotographyOptions{53: zoom}}</c>.
    /// </summary>
    public static byte[] GetZoomBody(ushort functionMode = FunctionModeVideo)
    {
        var o = new List<byte>(4);
        ProtoVarint.WriteField(o, 1, ZoomScaleType);
        ProtoVarint.WriteField(o, 2, functionMode);
        return o.ToArray();
    }

    /// <summary>
    /// The <c>success_types</c> list of a <c>SetPhotographyOptionsResp</c> (<c>{1: repeated type}</c>).
    /// The camera lists only what it actually applied - an out-of-range zoom never shows up here,
    /// which makes this the acceptance test for a SET. Both encodings of a repeated field are read:
    /// plain varints and the packed length-delimited form (the app packs on SET, so do not assume one).
    /// </summary>
    public static List<int> ParseAcceptedTypes(ReadOnlySpan<byte> payload)
    {
        var types = new List<int>();
        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) break;
            if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out var v)) break;
                if (field == 1) types.Add((int)v);
            }
            else if (wire == 2)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) break;
                int end = pos + (int)len;
                if (end > payload.Length) break;
                if (field == 1)
                {
                    int p = pos;
                    while (p < end && ProtoVarint.TryReadValue(payload, ref p, out var v)) types.Add((int)v);
                }
                pos = end;
            }
            else break;
        }
        return types;
    }

    /// <summary>
    /// Read <c>zoom_scale</c> out of a body, tolerating both shapes seen in practice: the bare
    /// <c>PhotographyOptions</c> (field 53 directly, what the nested part of a SET looks like) and the
    /// wrapped <c>{2: PhotographyOptions}</c> of <c>GetPhotographyOptionsResp</c> and of the <c>8334</c>
    /// notification (<c>{1:53, 2:{53:1.0}, 3:mode}</c>). False when no zoom is present - a reply about
    /// a different option must not be mistaken for "zoom 0".
    /// </summary>
    public static bool TryParseZoomScale(ReadOnlySpan<byte> payload, out double zoom)
    {
        zoom = 0;
        if (payload.Length == 0) return false;

        bool found = false;
        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) return found;
            switch (wire)
            {
                case 0: // varint: the option type list, function mode, counters
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out _)) return found;
                    break;
                case 1: // fixed64 double - this is zoom_scale
                    if (!ProtoVarint.TryReadDoubleAt(payload, ref pos, out var d)) return found;
                    if (field == ZoomScaleField) { zoom = d; found = true; }
                    break;
                case 2: // length-delimited: nested PhotographyOptions
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) return found;
                    int end = pos + (int)len;
                    if (end > payload.Length) return found;
                    if (!found && TryParseZoomScale(payload.Slice(pos, (int)len), out var nested))
                    {
                        zoom = nested;
                        found = true;
                    }
                    pos = end;
                    break;
                case 5: // fixed32: not part of the options we read, skip
                    pos += 4;
                    if (pos > payload.Length) return found;
                    break;
                default:
                    return found;
            }
        }
        return found;
    }
}
