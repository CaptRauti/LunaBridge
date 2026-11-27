using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Pins the gimbal-angle wire format to the bytes captured at the real device (fw 1.1.15,
/// 2026-11-27). These are the levers that actually move an awake head - a regression here
/// would silently send a different action.
/// </summary>
public class GimbalAngleTests
{
    /// <summary>The verified homing frame: roll 0.0, pitch 0.0, yaw 0.0.</summary>
    private static readonly byte[] HomingFrame = Convert.FromHexString("08052A0F0D0000000015000000001D00000000");

    [Fact]
    public void SetAngleBodyHomesWithTheVerifiedFrame()
    {
        Assert.Equal(HomingFrame, LunaGimbal.SetAngleBody(0, 0, 0));
    }

    [Fact]
    public void SetAngleBodyCarriesEveryAxisAsFixed32Float()
    {
        var body = LunaGimbal.SetAngleBody(1.5, -2.25, 30);

        Assert.Equal(19, body.Length);
        Assert.Equal("0805", Convert.ToHexString(body.AsSpan(0, 2)));   // action SET_ANGLE
        Assert.Equal("2A0F", Convert.ToHexString(body.AsSpan(2, 2)));   // field 5, 15 bytes
        Assert.Equal(0x0D, body[4]);                                    // field 1 roll  (fixed32)
        Assert.Equal(1.5f, BitConverter.ToSingle(body.AsSpan(5, 4)));
        Assert.Equal(0x15, body[9]);                                    // field 2 pitch (fixed32)
        Assert.Equal(-2.25f, BitConverter.ToSingle(body.AsSpan(10, 4)));
        Assert.Equal(0x1D, body[14]);                                   // field 3 yaw   (fixed32)
        Assert.Equal(30f, BitConverter.ToSingle(body.AsSpan(15, 4)));
    }

    [Fact]
    public void ActionBodiesMatchTheProvenBytes()
    {
        Assert.Equal(new byte[] { 0x08, 0x06 }, LunaGimbal.GetAngleBody());
        Assert.Equal(new byte[] { 0x08, 0x02 }, LunaGimbal.BackCenterBody());
        Assert.Equal(new byte[] { 0x08, 0x05 }, LunaGimbal.WakeBody());
        Assert.Equal(new byte[] { 0x08, 0x01 }, LunaGimbal.RequestWakeupBody());
        // Core must not grow two different BACK_CENTER encodings.
        Assert.Equal(LunaCommands.GimbalBackCenterBody(), LunaGimbal.BackCenterBody());
    }

    [Fact]
    public void ParsesTheSeventeenByteGetAngleReply()
    {
        // 08 01 = grf 1 | 15 0.0 = roll | 1D 0.0 = pitch | 25 30.014 = yaw
        var payload = Convert.FromHexString("080115000000001D0000000025AC1CF041");
        Assert.Equal(17, payload.Length);

        Assert.True(LunaGimbal.TryParseAngle(payload, out var angle));
        Assert.Equal(1, angle.Grf);
        Assert.Equal(0f, angle.Roll);
        Assert.Equal(0f, angle.Pitch);
        Assert.Equal(30.014f, angle.Yaw, 3);
    }

    [Fact]
    public void TreatsOmittedAxesAsZeroAndRejectsGarbage()
    {
        // Protobuf omits default-valued fields. In the GET_ANGLE reply yaw is field 4 -> tag 0x25
        // (in the SET_ANGLE Angle message it is field 3 -> 0x1D - the two are easy to swap).
        var onlyYaw = Convert.FromHexString("25AC1CF041");
        Assert.True(LunaGimbal.TryParseAngle(onlyYaw, out var angle));
        Assert.Equal(0f, angle.Roll);
        Assert.Equal(0f, angle.Pitch);
        Assert.Equal(30.014f, angle.Yaw, 3);

        // The same bytes as *field 3* must land on pitch, not yaw - this is the trap above.
        Assert.True(LunaGimbal.TryParseAngle(Convert.FromHexString("1DAC1CF041"), out var asPitch));
        Assert.Equal(30.014f, asPitch.Pitch, 3);
        Assert.Equal(0f, asPitch.Yaw);

        Assert.False(LunaGimbal.TryParseAngle(ReadOnlySpan<byte>.Empty, out _));
    }

    [Fact]
    public void AngleReadsBackForHumansAndLogs()
    {
        var text = new GimbalAngle(1, 0f, 0f, 30.014f).ToString();
        Assert.Contains("yaw 30.014", text);
        Assert.Contains("grf 1", text);
    }
}
