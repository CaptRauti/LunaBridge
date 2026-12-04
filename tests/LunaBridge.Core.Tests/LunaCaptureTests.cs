using System.Text;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Dateiname der Aufnahme - gemessen an der Kamera, nicht aus der Karte geraten. Die Bytes unten
/// sind echte Mitschnitte aus <c>dev-service.log</c>; sie sind der Beleg, dass eine Aufnahme wirklich
/// auf der Karte gelandet ist.
/// </summary>
public class LunaCaptureTests
{
    /// <summary>
    /// Der Kamera-Mitschnitt vom 04.12.2026, 10:47:26: eine <c>code=200</c>-Meldung mit 46 Byte, die
    /// den Namen der gerade geschriebenen Datei traegt. Wichtig: das kam als EIGENE Meldung neben der
    /// cmd-5-Antwort (die war leer) - deshalb darf der Parser hier nicht auf die Antwort warten.
    /// </summary>
    private const string MeasuredStopBodyHex =
        "0A2C0A2A2F4443494D2F43616D65726130312F5649445F32303236313230345F3130343732345F3033312E6D7034";

    private static byte[] Hex(string hex)
    {
        var bytes = new byte[hex.Length / 2];
        for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
        return bytes;
    }

    [Fact]
    public void StopFileFromMeasuredMessage()
    {
        Assert.Equal("/DCIM/Camera01/VID_20261204_104724_031.mp4",
            LunaCapture.TryParseStoppedFile(Hex(MeasuredStopBodyHex)));
    }

    /// <summary>Der zuerst vermutete Aufbau {1: Video{2: uri}} - eine aeltere Firmware soll nicht verloren gehen.</summary>
    [Fact]
    public void StopFileFromNestedVideoUri()
    {
        var uri = Encoding.ASCII.GetBytes("/DCIM/Camera01/a.mp4");            // 20 Zeichen
        var body = new byte[] { 0x0A, 0x16, 0x12, 0x14 }.Concat(uri).ToArray(); // {1: Video{2: uri}}
        Assert.Equal("/DCIM/Camera01/a.mp4", LunaCapture.TryParseStoppedFile(body));
    }

    /// <summary>
    /// Die Gegenprobe: der Parser laeuft ueber JEDE code=200-Meldung der Kamera. Ein Status- oder
    /// Textkoerper darf niemals als Dateiname durchgehen - sonst behauptet die App eine Aufnahme,
    /// die es nicht gibt.
    /// </summary>
    [Theory]
    [InlineData("0A06080010005000")]   // Antwort auf cmd 15 (Aufnahmestatus)
    [InlineData("0A0408011064")]       // Meldung 8308
    [InlineData("")]                   // leere Antwort (kommt beim Stop vor)
    [InlineData("0A054E6F726D616C")]   // {1: "Normal"} - Text, aber kein Pfad
    public void NoFileFromNonFilePathBodies(string hex)
    {
        Assert.Null(LunaCapture.TryParseStoppedFile(Hex(hex)));
    }
}
