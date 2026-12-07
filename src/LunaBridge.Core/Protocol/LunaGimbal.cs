using System.Globalization;

namespace LunaBridge.Core.Protocol;

/// <summary>cmd 226 <c>GIMBAL_CONTROL</c> actions (the app's <c>GimbalAction</c> enum).</summary>
public enum GimbalAction : ushort
{
    Move = 1,        // VirtualRC stick push (nested blob, field 2)
    BackCenter = 2,  // start pose
    Flip = 3,
    Cali = 4,
    SetAngle = 5,    // absolute roll/pitch/yaw in degrees, handle-relative
    GetAngle = 6,    // read the angle back - the read-back is the evidence, NOT code=200
}

/// <summary>Answer to <see cref="GimbalAction.GetAngle"/>: <c>GimbalControlResp{1:grf, 2:roll, 3:pitch, 4:yaw}</c>.
/// Careful: in the nested <c>Angle</c> message of SET_ANGLE yaw is field **3** (tag <c>0x1D</c>), in this
/// reply it is field **4** (tag <c>0x25</c>).</summary>
public readonly record struct GimbalAngle(int Grf, float Roll, float Pitch, float Yaw)
{
    /// <summary><c>grf = 1</c> was observed on the homing SET (accepted/executed), <c>0</c> on a plain query.</summary>
    /// <remarks>Invariant culture on purpose - a comma decimal separator in a log line is unreadable and
    /// breaks every downstream grep.</remarks>
    public override string ToString() => string.Create(CultureInfo.InvariantCulture,
        $"roll {Roll:0.000}°, pitch {Pitch:0.000}°, yaw {Yaw:0.000}° (grf {Grf})");
}

/// <summary>
/// The gimbal levers proven at the device (fw 1.1.15, 2026-11-27). A useful angle is a
/// <see cref="GimbalAction.SetAngle"/> on an **awake** head plus a read-back:
/// <list type="bullet">
/// <item><c>SET_ANGLE</c> <c>yaw=30</c> read back <c>30.014°</c>; homing (<c>0/0/0</c>) read back
/// <c>0.000°</c> - the sub-0.02° offsets are sensor noise, i.e. the head really moved.</item>
/// <item>A SLEEPING head ignores <c>SET_ANGLE</c> (all read-backs stayed <c>0.000°</c>). Wake it with
/// <see cref="RequestWakeupBody"/> (cmd 248) + <see cref="WakeBody"/> (cmd 118) and watch the camera's
/// own <c>8302</c> notification (field 5 = sleep, <c>1</c> = parked) - <c>code=200</c> proves nothing.</item>
/// </list>
/// </summary>
public static class LunaGimbal
{
    /// <summary>cmd 226 body for a bare action: <c>GimbalControl{gimbal_action}</c> (e.g. <c>08 02</c>).</summary>
    public static byte[] ActionBody(GimbalAction action)
    {
        var o = new List<byte>(2);
        ProtoVarint.WriteField(o, 1, (ulong)action);
        return o.ToArray();
    }

    /// <summary>
    /// cmd 226 <c>SET_ANGLE</c>: <c>08 05</c> + field 5 (<c>2A</c> + length) + <c>Angle{roll, pitch, yaw}</c>
    /// as fixed32 floats in degrees. Reference bytes from the device:
    /// yaw 30 = <c>08 05 2A 05 1D 00 00 F0 41</c> (the app omits zero-valued fields) and the verified
    /// homing frame = <c>08 05 2A 0F 0D 00 00 00 00 15 00 00 00 00 1D 00 00 00 00</c>.
    /// We always write all three axes, i.e. we produce the homing form - the app's shorter frame is
    /// just protobuf's default-value omission.
    /// </summary>
    public static byte[] SetAngleBody(double roll, double pitch, double yaw)
    {
        var inner = new List<byte>(15);
        ProtoVarint.WriteFloatField(inner, 1, (float)roll);
        ProtoVarint.WriteFloatField(inner, 2, (float)pitch);
        ProtoVarint.WriteFloatField(inner, 3, (float)yaw);

        var o = new List<byte>(4 + inner.Count);
        ProtoVarint.WriteField(o, 1, (ulong)GimbalAction.SetAngle);
        ProtoVarint.WriteTag(o, 5, 2);              // field 5, length-delimited (nested Angle)
        ProtoVarint.WriteValue(o, (ulong)inner.Count);
        o.AddRange(inner);
        return o.ToArray();
    }

    /// <summary>cmd 226 <c>GET_ANGLE</c> = <c>08 06</c>; answered <c>code=200</c> with a 17-byte body.</summary>
    public static byte[] GetAngleBody() => ActionBody(GimbalAction.GetAngle);

    /// <summary>cmd 226 <c>BACK_CENTER</c> = <c>08 02</c> - the head's start pose.</summary>
    public static byte[] BackCenterBody() => ActionBody(GimbalAction.BackCenter);

    /// <summary>cmd 118 <c>{1:5}</c> - the app sends this on entering live view.</summary>
    public static byte[] WakeBody() => new byte[] { 0x08, 0x05 };

    /// <summary>cmd 248 <c>{1:1}</c> - REQUEST_WAKEUP (<c>WakeupTrigger</c> ALBUM_PAGE).</summary>
    public static byte[] RequestWakeupBody() => new byte[] { 0x08, 0x01 };

    /// <summary>
    /// Parse <c>GimbalControlResp</c>. The observed reply is 17 bytes
    /// (<c>08 01 | 15 rrrr | 1D pppp | 25 yyyy</c>); fields may be omitted when zero, so treat a
    /// missing axis as 0 rather than failing. Returns false for an empty/garbled body.
    /// </summary>
    public static bool TryParseAngle(ReadOnlySpan<byte> payload, out GimbalAngle angle)
    {
        angle = default;
        if (payload.Length == 0) return false;

        int grf = 0;
        float roll = 0, pitch = 0, yaw = 0;
        bool any = false;
        int pos = 0;

        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) return false;
            switch (wire)
            {
                case 0: // varint: grf (and any unknown counter we can ignore)
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var v)) return false;
                    if (field == 1) { grf = (int)v; any = true; }
                    break;
                case 5: // fixed32 float: roll / pitch / yaw
                    if (!ProtoVarint.TryReadFloatAt(payload, ref pos, out var f)) return false;
                    if (field == 2) { roll = f; any = true; }
                    else if (field == 3) { pitch = f; any = true; }
                    else if (field == 4) { yaw = f; any = true; }
                    break;
                case 2: // length-delimited: skip (not part of the observed reply)
                    if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) return false;
                    pos += (int)len;
                    if (pos > payload.Length) return false;
                    break;
                case 1: // fixed64: skip
                    pos += 8;
                    if (pos > payload.Length) return false;
                    break;
                default:
                    return false;
            }
        }

        angle = new GimbalAngle(grf, roll, pitch, yaw);
        return any;
    }

    /// <summary>Full deflection of the virtual stick - the app's own range (<c>±99</c>).</summary>
    public const int StickRange = 99;

    /// <summary>
    /// cmd 226 <c>MOVE</c> with a <c>VirtualRC</c> stick push - the command behind the app's on-screen
    /// pad: <c>{1: MOVE, 2: {1: up_down, 2: left_right}}</c>, both axes <b>sint32</b> (zigzag) within
    /// <c>±99</c>, a zero axis omitted. Reference bytes from the device: right end <c>10 C6 01</c>
    /// (left_right 99) and up <c>08 C6 01</c> (up_down 99).
    /// </summary>
    /// <remarks>
    /// This is a <b>rate</b> command, not a position: the head keeps travelling as long as the stick is
    /// pushed and stops where it is when released (<see cref="StickReleaseBody"/>). That is why it
    /// moves smoothly where a chain of <see cref="SetAngleBody"/> targets steps - every SET_ANGLE
    /// starts a fresh position move with its own ramp-in/ramp-out, and ten of those per second look
    /// like a stepper motor. Signs measured at the device: up_down up = <c>+</c>, down = <c>-</c>;
    /// left_right right = <c>+</c>, left = <c>-</c>.
    /// </remarks>
    public static byte[] StickBody(int upDown, int leftRight)
    {
        upDown = Math.Clamp(upDown, -StickRange, StickRange);
        leftRight = Math.Clamp(leftRight, -StickRange, StickRange);

        var inner = new List<byte>(4);
        if (upDown != 0) ProtoVarint.WriteSignedField(inner, 1, upDown);
        if (leftRight != 0) ProtoVarint.WriteSignedField(inner, 2, leftRight);

        var o = new List<byte>(4 + inner.Count);
        ProtoVarint.WriteField(o, 1, (ulong)GimbalAction.Move);
        ProtoVarint.WriteBytesField(o, 2, inner.ToArray());
        return o.ToArray();
    }

    /// <summary>
    /// Wie viel Grad je Sekunde eine Stick-Einheit ergibt.
    /// </summary>
    /// <remarks>
    /// <b>Am Geraet gemessen</b> (Kamera 1, 07.12.2026, Gierachse, je 2,2 s gedrueckt und den Winkel
    /// vorher/nachher gelesen): Stick 10 ergab 0,68 Grad/s, Stick 30 ergab 2,05 Grad/s, Stick 60
    /// ergab 4,13 Grad/s. Das ist innerhalb der Messgenauigkeit linear — 0,068 / 0,0683 / 0,0688 Grad
    /// je Sekunde und Einheit. Der Wert gilt fuer die Gierachse; fuer die Nickachse ist derselbe
    /// Antrieb anzunehmen, aber nicht gemessen.
    /// </remarks>
    public const double StickDegPerSecPerUnit = 0.0688;

    /// <summary>
    /// Die Stick-Einheiten fuer eine gewuenschte Drehrate in Grad je Sekunde. Eine Rate ungleich 0
    /// ergibt mindestens eine Einheit — sonst waere ein sehr langsamer Befehl ein Befehl zum Stehen,
    /// und die Fahrt kaeme nie an.
    /// </summary>
    public static int StickUnitsFor(double degPerSec)
    {
        if (!double.IsFinite(degPerSec) || degPerSec == 0) return 0;

        var units = (int)Math.Round(Math.Abs(degPerSec) / StickDegPerSecPerUnit,
                                    MidpointRounding.AwayFromZero);
        units = Math.Clamp(units, 1, StickRange);
        return degPerSec < 0 ? -units : units;
    }

    /// <summary>
    /// Release the stick: <c>{1: MOVE, 2: {}}</c> - an <b>empty</b> <c>VirtualRC</c>, which is what the
    /// app sends on finger-up. The head stops where it is; it does not spring back to centre.
    /// </summary>
    public static byte[] StickReleaseBody()
    {
        var o = new List<byte>(4);
        ProtoVarint.WriteField(o, 1, (ulong)GimbalAction.Move);
        ProtoVarint.WriteBytesField(o, 2, ReadOnlySpan<byte>.Empty);
        return o.ToArray();
    }
}
