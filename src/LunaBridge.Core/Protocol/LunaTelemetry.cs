using LunaBridge.Core.Pairing;

namespace LunaBridge.Core.Protocol;

/// <summary>Zustand der Speicherkarte (APK: <c>Linsta360/messages/CardState</c>).</summary>
public enum LunaCardState
{
    Pass = 0,
    NoCard = 1,
    NoSpace = 2,
    InvalidFormat = 3,
    WpCard = 4,
    OtherError = 5,
    Formatting = 6,
    Mounting = 7,
    NoMount = 8,
}

/// <summary>Welcher Speicher gemeint ist (APK: <c>CardLocation</c>).</summary>
public enum LunaCardLocation
{
    Camera = 0,
    Reader = 1,
    CameraInner = 2,
    CameraSd = 3,
}

/// <summary>Temperaturbereich (APK: <c>TemperatureState</c>).</summary>
public enum LunaTemperatureState
{
    Low = 0,
    Alert = 1,
    Middle = 2,
    High = 3,
    HighShutdown = 4,
}

/// <summary>Welcher Fuehler (APK: <c>TemperatureTag</c>).</summary>
public enum LunaTemperatureTag
{
    Sensor = 0,
    Battery = 1,
    Bsp = 2,
    Null = 3,
}

/// <summary>
/// Stromversorgung (APK: <c>BatteryInfo$PowerType</c>). <see cref="Adapter"/> heisst: das Geraet
/// haengt am Netzteil — die Kamera selbst nennt das nicht "laedt", deshalb heisst das Feld hier
/// auch so und die Oberflaeche schreibt "am Netz" und nicht "laedt".
/// </summary>
public enum LunaPowerType
{
    Battery = 0,
    Adapter = 1,
}

/// <summary>
/// Akkustand aus <c>BatteryInfo</c> (Feld 2/3/5) bzw. aus den Notifications 8195/8196.
/// </summary>
public sealed record LunaBatteryInfo(int Level, int Scale, int TemperatureC, LunaPowerType Power)
{
    /// <summary>
    /// Prozent, oder null wenn die Kamera keinen Stand gemeldet hat. Ist <see cref="Scale"/> 0,
    /// ist <see cref="Level"/> bereits Prozent: die am Geraet gemessene Meldung
    /// <c>0A 04 08 00 10 63</c> traegt Level 99 ohne Scale-Feld — also 99 %.
    /// </summary>
    public int? Percent
    {
        get
        {
            if (Level < 0) return null;
            if (Scale > 0) return Math.Clamp((int)Math.Round(Level * 100.0 / Scale), 0, 100);
            return Math.Clamp(Level, 0, 100);
        }
    }

    public bool OnAdapter => Power == LunaPowerType.Adapter;
}

/// <summary>Speicherzustand aus <c>StorageState</c> (Antwort auf cmd 166 bzw. Notification 8198).</summary>
public sealed record LunaStorageState(
    LunaCardState State,
    long FreeBytes,
    long TotalBytes,
    LunaCardLocation Location)
{
    /// <summary>True, wenn die Kamera freien und gesamten Platz mitgeschickt hat.</summary>
    public bool SpaceKnown => FreeBytes >= 0 && TotalBytes > 0;

    /// <summary>Belegter Anteil in Prozent, oder null ohne Platzangabe.</summary>
    public int? UsedPercent => SpaceKnown
        ? Math.Clamp((int)Math.Round((TotalBytes - FreeBytes) * 100.0 / TotalBytes), 0, 100)
        : null;

    /// <summary>Freier Anteil in Prozent, oder null ohne Platzangabe.</summary>
    public int? FreePercent => SpaceKnown
        ? Math.Clamp((int)Math.Round(FreeBytes * 100.0 / TotalBytes), 0, 100)
        : null;

    public bool Ready => State == LunaCardState.Pass;
}

/// <summary>Temperaturmeldung aus <c>TempState</c> (Notification 8214).</summary>
public sealed record LunaTemperatureInfo(LunaTemperatureState State, int ValueC, LunaTemperatureTag Tag);

/// <summary>Restaufnahme aus <c>StorageEncRemainInfo</c> (Notification 8225).</summary>
public sealed record LunaRemainInfo(long RecordingSeconds, long Photos);

/// <summary>
/// Hardware-Telemetrie der Kamera: Akku, Speicherkarte, Temperatur.
///
/// Quellen sind ausschliesslich die vom Geraet gesendeten Notifications (8195/8196 Akku,
/// 8198 Speicher, 8214 Temperatur, 8225 Restaufnahme) und die Antwort auf den Abruf
/// <c>PHONE_COMMAND_GET_STORAGE</c> (166). Feldnummern und Enum-Werte stammen aus dem
/// APK-Dump (<c>docs/protocol/insta360-protocol-map.json</c>, Klasse <c>BatteryInfo</c>,
/// <c>StorageState</c>, <c>TempState</c>, <c>StorageEncRemainInfo</c>).
///
/// Bewusst ohne Raten: was die Kamera nicht mitschickt, bleibt null statt 0. Ein fehlender
/// Akkustand darf in der Oberflaeche nicht als "0 %" erscheinen.
/// </summary>
public static class LunaTelemetry
{
    /// <summary>Abruf des Speicherzustands (Antwort kommt als <c>GetStorageResp</c> auf demselben Code).</summary>
    public const ushort CommandGetStorage = LunaCommands.GetStorage;

    public const ushort NotificationBatteryUpdate = 8195;
    public const ushort NotificationBatteryLow = 8196;
    public const ushort NotificationStorageUpdate = 8198;
    public const ushort NotificationStorageFull = 8199;
    public const ushort NotificationCamTemperature = 8214;
    public const ushort NotificationEncStorageRemain = 8225;
    public const ushort NotificationStorageLocationChange = 8305;

    /// <summary>
    /// Rumpf fuer <c>PHONE_COMMAND_GET_STORAGE</c>: <c>GetStorage{card_location}</c>. Voreinstellung
    /// ist die SD-Karte (<see cref="LunaCardLocation.CameraSd"/> = 3), denn die ist gemeint, wenn
    /// von "Speicher" die Rede ist; der interne Speicher ist <see cref="LunaCardLocation.CameraInner"/>.
    /// </summary>
    public static byte[] BuildGetStorageBody(LunaCardLocation location = LunaCardLocation.CameraSd)
    {
        var body = new List<byte>();
        LunaProto.WriteVarintField(body, 1, (int)location);
        return body.ToArray();
    }

    /// <summary>
    /// <see cref="LunaProto.Parse"/> ohne Ausnahme. Die Rumpfe kommen von der Kamera, nicht aus
    /// unserem eigenen Code: eine Firmware-Variante mit anderem Rumpf darf den Leser nicht
    /// umbringen — sonst reisst eine unerwartete Meldung die Verbindung ab. Ein nicht lesbarer
    /// Rumpf liefert false, und die Aufrufer behandeln das als "nichts gemeldet".
    /// </summary>
    private static bool TryParseFields(ReadOnlySpan<byte> payload,
                                      out Dictionary<int, List<LunaProto.WireValue>> fields)
    {
        try
        {
            fields = LunaProto.Parse(payload);
            return true;
        }
        catch (Exception ex) when (ex is LunaBleProtocolException or ArgumentException or IndexOutOfRangeException)
        {
            fields = new Dictionary<int, List<LunaProto.WireValue>>();
            return false;
        }
    }

    /// <summary>
    /// Akku aus einer 8195/8196-Notification. Der Rumpf ist <c>NotificationBatteryUpdate{1: BatteryInfo}</c>;
    /// ein bereits ausgepacktes <c>BatteryInfo</c> wird ebenfalls angenommen, damit derselbe Leser
    /// auch fuer die Antwort auf einen direkten Abruf taugt.
    /// </summary>
    public static bool TryParseBattery(ReadOnlySpan<byte> payload, out LunaBatteryInfo? info)
    {
        info = null;
        if (!TryParseFields(payload, out var outer)) return false;

        if (LunaProto.BytesField(outer, 1) is { } inner &&
            TryParseFields(inner, out var innerFields) &&
            FromBatteryInfo(innerFields) is { } wrapped)
        {
            info = wrapped;
            return true;
        }

        if (FromBatteryInfo(outer) is { } bare)
        {
            info = bare;
            return true;
        }

        return false;
    }

    private static LunaBatteryInfo? FromBatteryInfo(Dictionary<int, List<LunaProto.WireValue>> fields)
    {
        // battery_level fehlt bei einer reinen Ladezustands-Meldung des Netzteils; ohne Stand
        // gibt es nichts anzuzeigen.
        var level = LunaProto.NumberField(fields, 2, -1);
        if (level < 0) return null;

        var scale = LunaProto.NumberField(fields, 3, 0);
        var temp = LunaProto.NumberField(fields, 5, 0);
        var power = (LunaPowerType)LunaProto.NumberField(fields, 1, 0);

        return new LunaBatteryInfo((int)level, (int)scale, (int)temp, power);
    }

    /// <summary>
    /// Speicherzustand aus der Antwort auf cmd 166 (<c>GetStorageResp{1: StorageState}</c>) oder aus
    /// einer 8198-Notification. Fuer 8198 gibt es im APK keine eigene Huellklasse — der Rumpf ist
    /// dort <c>StorageState</c> direkt; beide Formen werden angenommen.
    /// </summary>
    public static bool TryParseStorage(ReadOnlySpan<byte> payload, out LunaStorageState? state)
    {
        state = null;
        if (!TryParseFields(payload, out var outer)) return false;

        if (LunaProto.BytesField(outer, 1) is { } inner &&
            TryParseFields(inner, out var innerFields) &&
            FromStorageState(innerFields) is { } wrapped)
        {
            state = wrapped;
            return true;
        }

        if (FromStorageState(outer) is { } bare)
        {
            state = bare;
            return true;
        }

        return false;
    }

    private static LunaStorageState? FromStorageState(Dictionary<int, List<LunaProto.WireValue>> fields)
    {
        // card_state ist das Pflichtfeld: ohne es ist das kein StorageState. free/total_space
        // fehlen in manchen Meldungen (z. B. nur ein Zustandswechsel) und bleiben dann -1.
        if (!fields.ContainsKey(1)) return null;

        return new LunaStorageState(
            (LunaCardState)LunaProto.NumberField(fields, 1, 0),
            LunaProto.NumberField(fields, 2, -1),
            LunaProto.NumberField(fields, 3, -1),
            (LunaCardLocation)LunaProto.NumberField(fields, 4, 0));
    }

    /// <summary>
    /// Temperatur aus einer 8214-Notification. Der Rumpf ist <c>TempState{temp_state, temp_value,
    /// temp_tag}</c>; ein Wert ausserhalb von -40..150 °C wird als unplausibel verworfen, damit
    /// eine Fehldeutung nicht als Temperatur in der Oberflaeche landet.
    /// </summary>
    public static bool TryParseTemperature(ReadOnlySpan<byte> payload, out LunaTemperatureInfo? info)
    {
        info = null;
        if (!TryParseFields(payload, out var fields)) return false;
        if (!fields.ContainsKey(1)) return false;

        var value = (int)LunaProto.NumberField(fields, 2, 0);
        if (value < -40 || value > 150) return false;

        info = new LunaTemperatureInfo(
            (LunaTemperatureState)LunaProto.NumberField(fields, 1, 0),
            value,
            (LunaTemperatureTag)LunaProto.NumberField(fields, 3, 0));
        return true;
    }

    /// <summary>Restaufnahmezeit/-bilder aus einer 8225-Notification (<c>StorageEncRemainInfo</c>).</summary>
    public static bool TryParseRemain(ReadOnlySpan<byte> payload, out LunaRemainInfo? info)
    {
        info = null;
        if (!TryParseFields(payload, out var fields)) return false;
        if (fields.Count == 0) return false;

        info = new LunaRemainInfo(
            LunaProto.NumberField(fields, 1, 0),
            LunaProto.NumberField(fields, 2, 0));
        return true;
    }

    /// <summary>Standortwechsel der Karte aus einer 8305-Notification (<c>NotificationStorageLocationChange</c>).</summary>
    public static bool TryParseLocationChange(ReadOnlySpan<byte> payload, out LunaCardLocation? location)
    {
        location = null;
        if (!TryParseFields(payload, out var fields)) return false;
        if (!fields.ContainsKey(1)) return false;

        location = (LunaCardLocation)LunaProto.NumberField(fields, 1, 0);
        return true;
    }
}
