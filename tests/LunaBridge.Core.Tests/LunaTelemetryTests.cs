using System.Text.Json;
using LunaBridge.Core.Http;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Pairing;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Die Telemetrie-Auswertung (Akku, Speicherkarte, Temperatur) gegen die Feldnummern aus dem
/// APK-Dump. Zwei Arten von Belegen:
///
/// <list type="bullet">
/// <item>Byte-genaue Vektoren aus echten Meldungen (<see cref="BatteryFromTheDevice"/>) — die
///   sind die harte Referenz.</item>
/// <item>Selbst gebaute Rumpfe aus den Feldnummern der Klassen <c>BatteryInfo</c>,
///   <c>StorageState</c>, <c>TempState</c>, <c>StorageEncRemainInfo</c> — sie pruefen die
///   Zuordnung der Felder.</item>
/// </list>
///
/// Der wichtigste Fall steht ganz unten: eine Meldung, die nicht lesbar ist, darf NICHT als
/// 0 % durchgehen. "Unbekannt" und "leer" sind zwei verschiedene Dinge, und ein falscher
/// Akkustand waere schlimmer als gar keiner.
/// </summary>
public class LunaTelemetryTests
{
    /// <summary>Echte Meldung der Kamera (NotificationBatteryUpdate): level 99, power_type 0.</summary>
    private static readonly byte[] BatteryFromTheDevice = Convert.FromHexString("0A0408001063");

    /// <summary>Ein Status mit den Pflichtfeldern — die Telemetrie ist hier das Interessante.</summary>
    private static LunaStatus StatusWith(LunaTelemetryState? telemetry)
        => new(Connected: true, Width: 1920, Height: 1080, Fps: 30, Frames: 0, PendingReplies: 0,
               Angle: null, Telemetry: telemetry);

    // ------------------------------------------------------------------ Bauhilfen

    /// <summary>Varint-Felder (Wire-Type 0) hintereinander, wie sie die Kamera schickt.</summary>
    private static byte[] Varint(params (int Field, long Value)[] fields)
    {
        var body = new List<byte>();
        foreach (var (field, value) in fields) LunaProto.WriteVarintField(body, field, value);
        return body.ToArray();
    }

    /// <summary>Ein laengen-begrenztes Feld (Wire-Type 2) — so ist <c>Notification{1: Inner}</c> gebaut.</summary>
    private static byte[] Wrapped(int field, byte[] inner)
    {
        var body = new List<byte>();
        LunaProto.WriteBytesField(body, field, inner);
        return body.ToArray();
    }

    // ------------------------------------------------------------------ Akku

    [Fact]
    public void BatteryFromTheDeviceIsReadAsPercent()
    {
        Assert.True(LunaTelemetry.TryParseBattery(BatteryFromTheDevice, out var battery));

        Assert.NotNull(battery);
        // Kein scale-Feld in dieser Meldung: level 99 ist bereits Prozent.
        Assert.Equal(99, battery!.Percent);
        Assert.Equal(0, battery.TemperatureC);
        Assert.False(battery.OnAdapter);
    }

    [Fact]
    public void BatteryPercentIsScaledWhenTheDeviceSendsAScale()
    {
        // power_type ADAPTER_, level 75, scale 100, Temperatur 31 °C
        var inner = Varint((1, 1), (2, 75), (3, 100), (5, 31));
        Assert.True(LunaTelemetry.TryParseBattery(Wrapped(1, inner), out var battery));

        Assert.Equal(75, battery!.Percent);
        Assert.True(battery.OnAdapter);
        Assert.Equal(31, battery.TemperatureC);
    }

    [Fact]
    public void BatteryAcceptsTheBareInfoWithoutTheWrapper()
    {
        // Manche Antworten tragen BatteryInfo direkt (kein Notification-Briefumschlag).
        var bare = Varint((2, 42), (3, 100));
        Assert.True(LunaTelemetry.TryParseBattery(bare, out var battery));

        Assert.Equal(42, battery!.Percent);
    }

    [Fact]
    public void BatteryWithoutALevelIsNotReadAtAll()
    {
        // Nur power_type, kein level: es gibt keinen Stand zu melden. Das darf nicht 0 % werden.
        var onlyPower = Varint((1, 1));
        Assert.False(LunaTelemetry.TryParseBattery(onlyPower, out var battery));
        Assert.Null(battery);
    }

    [Fact]
    public void BatteryPercentIsClampedToTheRangeOfAPercentage()
    {
        // Die Kamera soll nicht mehr als 100 % melden; falls doch, wird es begrenzt.
        var inner = Varint((2, 150), (3, 100));
        Assert.True(LunaTelemetry.TryParseBattery(inner, out var battery));
        Assert.Equal(100, battery!.Percent);
    }

    [Fact]
    public void GarbageIsRejectedInsteadOfGuessed()
    {
        // Der Rumpf kommt von der Kamera: ein unlesbarer darf nie eine Ausnahme werfen (das wuerde
        // die Verbindung reissen) und nie als "0" durchgehen. Jeder Leser muss false sagen.
        var garbage = new byte[] { 0xFF, 0xFF, 0xFF };

        Assert.False(LunaTelemetry.TryParseBattery(garbage, out var battery));
        Assert.Null(battery);
        Assert.False(LunaTelemetry.TryParseStorage(garbage, out var storage));
        Assert.Null(storage);
        Assert.False(LunaTelemetry.TryParseTemperature(garbage, out var temp));
        Assert.Null(temp);
        Assert.False(LunaTelemetry.TryParseRemain(garbage, out var remain));
        Assert.Null(remain);
        Assert.False(LunaTelemetry.TryParseLocationChange(garbage, out _));

        // Leerer Rumpf ebenso - "nichts gemeldet" ist kein Wert.
        Assert.False(LunaTelemetry.TryParseBattery(Array.Empty<byte>(), out _));
        Assert.False(LunaTelemetry.TryParseStorage(Array.Empty<byte>(), out _));
        Assert.False(LunaTelemetry.TryParseTemperature(Array.Empty<byte>(), out _));
        Assert.False(LunaTelemetry.TryParseRemain(Array.Empty<byte>(), out _));
        Assert.False(LunaTelemetry.TryParseLocationChange(Array.Empty<byte>(), out _));
    }

    // ------------------------------------------------------------------ Speicherkarte

    [Fact]
    public void StorageIsReadFromTheGetStorageReply()
    {
        // GetStorageResp{1: StorageState{card_state PASS, frei 100 GB, gesamt 128 GB, Location SD}}
        const long free = 100L * 1024 * 1024 * 1024;
        const long total = 128L * 1024 * 1024 * 1024;
        var inner = Varint((1, 0), (2, free), (3, total), (4, 3));

        Assert.True(LunaTelemetry.TryParseStorage(Wrapped(1, inner), out var storage));
        Assert.NotNull(storage);
        Assert.Equal(LunaCardState.Pass, storage!.State);
        Assert.Equal(free, storage.FreeBytes);
        Assert.Equal(total, storage.TotalBytes);
        Assert.Equal(LunaCardLocation.CameraSd, storage.Location);
        Assert.True(storage.SpaceKnown);
        Assert.Equal(22, storage.UsedPercent);   // 28 GB von 128 GB belegt
        Assert.Equal(78, storage.FreePercent);
        Assert.True(storage.Ready);
    }

    [Fact]
    public void StorageWithoutSpaceLeavesTheNumbersUnknown()
    {
        // 8198 kommt auch beim reinen Zustandswechsel und traegt dann keinen Fuellstand.
        var bare = Varint((1, 1));   // NoCard
        Assert.True(LunaTelemetry.TryParseStorage(bare, out var storage));

        Assert.Equal(LunaCardState.NoCard, storage!.State);
        Assert.False(storage.SpaceKnown);
        Assert.Null(storage.UsedPercent);
        Assert.Null(storage.FreePercent);
        Assert.False(storage.Ready);
    }

    [Fact]
    public void StorageWithoutACardStateIsNotAStorageMessage()
    {
        // Ohne card_state ist es kein StorageState — lieber verwerfen als den Rest deuten.
        Assert.False(LunaTelemetry.TryParseStorage(Varint((2, 1234)), out var storage));
        Assert.Null(storage);
    }

    [Fact]
    public void GetStorageBodyAsksForTheSdCardByDefault()
    {
        // cmd 166 traegt card_location; Voreinstellung ist die SD-Karte (3), denn die ist gemeint,
        // wenn von "Speicher" die Rede ist.
        Assert.Equal("0803", Convert.ToHexString(LunaTelemetry.BuildGetStorageBody()).ToLowerInvariant());
        Assert.Equal("0802", Convert.ToHexString(
            LunaTelemetry.BuildGetStorageBody(LunaCardLocation.CameraInner)).ToLowerInvariant());
    }

    // ------------------------------------------------------------------ Temperatur und Restaufnahme

    [Fact]
    public void TemperatureIsReadFromTheStateAndValue()
    {
        // TempState{state MIDDLE, value 38, tag SENSOR}
        Assert.True(LunaTelemetry.TryParseTemperature(Varint((1, 2), (2, 38), (3, 0)), out var temp));
        Assert.Equal(LunaTemperatureState.Middle, temp!.State);
        Assert.Equal(38, temp.ValueC);
        Assert.Equal(LunaTemperatureTag.Sensor, temp.Tag);
    }

    [Fact]
    public void AnImpossibleTemperatureIsRejected()
    {
        // 999 °C gibt es an einer Kamera nicht — dann lieber keine Anzeige als eine falsche.
        Assert.False(LunaTelemetry.TryParseTemperature(Varint((1, 3), (2, 999)), out var temp));
        Assert.Null(temp);
    }

    [Fact]
    public void RemainingRecordingTimeIsRead()
    {
        Assert.True(LunaTelemetry.TryParseRemain(Varint((1, 5400), (2, 12)), out var remain));
        Assert.Equal(5400, remain!.RecordingSeconds);
        Assert.Equal(12, remain.Photos);
    }

    [Fact]
    public void StorageLocationChangeIsRead()
    {
        Assert.True(LunaTelemetry.TryParseLocationChange(Varint((1, 1)), out var location));
        Assert.Equal(LunaCardLocation.Reader, location);
        Assert.False(LunaTelemetry.TryParseLocationChange(Array.Empty<byte>(), out _));
    }

    // ------------------------------------------------------------------ Zustand und JSON

    [Fact]
    public void AnEmptyTelemetryStateSaysSo()
    {
        // Genau dieses Objekt entsteht, wenn die Kamera noch nichts gemeldet hat — die Oberflaeche
        // schreibt dann "noch keine Meldung" und nicht 0 %.
        Assert.True(new LunaTelemetryState().IsEmpty);
        Assert.False(new LunaTelemetryState(BatteryPercent: 99).IsEmpty);
        Assert.False(new LunaTelemetryState(SdState: "Pass").IsEmpty);
        Assert.False(new LunaTelemetryState(CamTempC: 38).IsEmpty);
    }

    [Fact]
    public void UnknownValuesAreLeftOutOfTheJsonInsteadOfBecomingZero()
    {
        // Der Kern der Sache: eine fehlende Akku-Meldung darf in /api/status nicht als
        // "BatteryPercent": 0 auftauchen — ein Regie-Skript wuerde die Aufnahme abbrechen.
        var status = StatusWith(new LunaTelemetryState());
        var json = JsonSerializer.Serialize(status, LocalControlJson.Options);

        Assert.DoesNotContain("BatteryPercent", json);
        Assert.DoesNotContain("SdFreeBytes", json);
        Assert.DoesNotContain("CamTempC", json);
    }

    [Fact]
    public void ReportedValuesSurviveTheJsonRoundTrip()
    {
        var telemetry = new LunaTelemetryState(
            BatteryPercent: 99,
            BatteryOnAdapter: false,
            SdFreeBytes: 100L * 1024 * 1024 * 1024,
            SdTotalBytes: 128L * 1024 * 1024 * 1024,
            SdState: "Pass",
            CamTempC: 38,
            CamTempState: "Middle");

        var json = JsonSerializer.Serialize(StatusWith(telemetry), LocalControlJson.Options);
        var back = JsonSerializer.Deserialize<LunaStatus>(json, LocalControlJson.Options);

        Assert.NotNull(back!.Telemetry);
        Assert.Equal(99, back.Telemetry!.BatteryPercent);
        Assert.Equal(100L * 1024 * 1024 * 1024, back.Telemetry.SdFreeBytes);
        Assert.Equal(38, back.Telemetry.CamTempC);
        Assert.Equal("Pass", back.Telemetry.SdState);
    }

    [Fact]
    public void AnOlderServiceWithoutTelemetryKeepsTheStatusUsable()
    {
        // Ein Dienst ohne das Feld liefert null - und das ist kein Fehler, sondern "weiss nicht".
        var status = StatusWith(null);
        Assert.Null(status.Telemetry);

        var json = JsonSerializer.Serialize(status, LocalControlJson.Options);
        Assert.DoesNotContain("Telemetry", json);
        Assert.True(JsonSerializer.Deserialize<LunaStatus>(json, LocalControlJson.Options)!.Connected);
    }
}
