using System.Text.Json;
using System.Text.Json.Serialization;

namespace LunaBridge.Core.Config;

/// <summary>Persisted user configuration. Resolution/fps are optional and only
/// meaningful once we know what the camera accepts.</summary>
public sealed class LunaBridgeSettings
{
    public string? WifiAdapterId { get; set; }
    public string? WifiAdapterName { get; set; }

    /// <summary>The model-name placeholder older builds stored as <see cref="CameraBleName"/>.</summary>
    public const string DefaultBleNamePlaceholder = "Luna Ultra";

    /// <summary>
    /// BLE name filter for the camera. The Luna Ultra advertises only the tail of
    /// its serial (e.g. "9SVKRS"), not the model name, so the default is empty:
    /// the scan then takes the strongest BE80 device and the session verifies it
    /// against the camera's own device info.
    /// </summary>
    public string CameraBleName { get; set; } = string.Empty;

    /// <summary>Camera AP SSID used as the Wi-Fi fallback.</summary>
    public string CameraSsid { get; set; } = "Insta360 Luna Ultra.OSC";

    /// <summary>Camera address once the PC has joined its WLAN (fixed by the camera firmware).</summary>
    public string CameraHost { get; set; } = "192.168.42.1";

    /// <summary>Name/serial of the paired camera, once pairing succeeded.</summary>
    public string? PairedCameraName { get; set; }
    public string? PairedCameraSerial { get; set; }

    /// <summary>AP password read from the camera during pairing; needed to join the camera WLAN.</summary>
    public string? CameraWifiPassword { get; set; }

    // Desired preview format — left null until the real camera is probed.
    public int? PreferredWidth { get; set; }
    public int? PreferredHeight { get; set; }
    public int? PreferredFps { get; set; }

    public bool ConnectOnStartup { get; set; }

    /// <summary>
    /// Gimbal sliders: send while the mouse button is held (true) or only when it is released (false).
    /// Both were in use — holding moves the head live and feels direct, releasing is calmer for fine
    /// framing. Remembered per user, default false (release), because that is what the shipped builds
    /// do today.
    /// </summary>
    public bool LiveSliderWhileDragging { get; set; }

    /// <summary>Ask GitHub for a newer release once at startup (silent when nothing new).</summary>
    public bool CheckForUpdatesOnStartup { get; set; } = true;

    /// <summary>Version the user chose to skip — not offered again ("nicht mehr fragen").</summary>
    public string? SkippedUpdateVersion { get; set; }

    /// <summary>
    /// Sprache der GUI als ISO-Kuerzel ("en", "de"). Vorgabe ist Englisch: eine frische
    /// Installation (noch keine settings.json) startet damit englisch. Die Einstellungen
    /// schreiben den Wert, wirksam wird er beim naechsten Start der GUI.
    /// </summary>
    public string Language { get; set; } = "en";

    /// <summary>
    /// Farbwelt der GUI: "system" (folgt der Windows-Einstellung), "light" oder "dark".
    /// Anders als die Sprache wirkt ein Wechsel sofort — die Oberflaeche haengt an
    /// DynamicResource und zieht beim Umschalten nach (siehe Theming/Theme.cs).
    /// </summary>
    public string Theme { get; set; } = "system";

    /// <summary>
    /// Anordnung der Oberflaeche: "assistant" (Standard), "cockpit" oder "studio". Alle drei zeigen
    /// dieselben Bedienelemente in anderer Aufteilung, siehe Layout/Layouts.cs. Ein Wechsel wirkt
    /// sofort, ohne Neustart.
    /// </summary>
    public string Layout { get; set; } = "assistant";

    /// <summary>
    /// Breite der linken Spalte (Vorschau) in Pixeln; 0 heisst: so breit, wie die Anordnung es
    /// vorgibt. Die Vorschau ist ein 16:9-Bild und skaliert allein ueber die Hoehe — eine breite
    /// Spalte laesst links und rechts nur leere Flaeche stehen, die den Karten fehlt. Der Anwender
    /// zieht die Breite deshalb am Trenner; ein gezogener Wert bleibt ueber den Neustart erhalten.
    /// </summary>
    public double PreviewColumnWidth { get; set; }

    /// <summary>
    /// Hoehen der Abschnitte in der linken Spalte in Pixeln, mit Semikolon getrennt und in der
    /// Reihenfolge Vorschau, Aufnahme, Kopfsteuerung ("220;180;448"). Leer heisst: die Anordnung
    /// gibt die Hoehen vor. Wird wie die Breite am Trenner gezogen.
    /// </summary>
    public string? LeftSectionHeights { get; set; }

    /// <summary>
    /// Lokaler Steuer-Endpoint (127.0.0.1) fuer Stream Deck, Companion und Skripte. Standard aus:
    /// ein Dienst, der auf einem Port lauscht, wird nur eingeschaltet, wenn der Anwender das will —
    /// nicht, weil er die Anwendung gestartet hat.
    /// </summary>
    public bool LocalControlEnabled { get; set; }

    /// <summary>Port des lokalen Steuer-Endpoints.</summary>
    public int LocalControlPort { get; set; } = Http.LocalControlServer.DefaultPort;

    /// <summary>
    /// PTZ-Presets je Kamera-Instanz. Schluessel ist der Pipe-Name des Dienstes, denn er ist die
    /// stabile Kennung einer Kamera: dieselbe Kamera laeuft immer unter demselben Kanal, auch wenn
    /// sich Reihenfolge oder Beschriftung in der Oberflaeche aendern. Ein Preset-Satz gehoert
    /// deshalb an den Kanal, nicht an den Index in einer Liste.
    /// </summary>
    public Dictionary<string, Presets.PtzPresetSet>? CameraPresets { get; set; }

    /// <summary>
    /// Pendelfahrt (Smooth Patrol) je Kamera-Instanz. Gleicher Schluessel wie die Presets — der
    /// Pipe-Name des Kanals. Die Einstellung gehoert zur Kamera, nicht zum Fenster: ein zweiter
    /// Start der Anwendung soll dieselbe Fahrt wiederfinden.
    /// </summary>
    public Dictionary<string, Patrol.PatrolSettings>? CameraPatrols { get; set; }

    /// <summary>
    /// Kompositions-Versatz beim Deep Tracking je Kamera-Instanz (siehe
    /// <see cref="Patrol.TrackingOffsetSettings"/>). Ebenfalls am Kanal, nicht am Fenster.
    /// </summary>
    public Dictionary<string, Patrol.TrackingOffsetSettings>? CameraTrackingOffsets { get; set; }

    [JsonIgnore]
    public bool HasWifiAdapter => !string.IsNullOrWhiteSpace(WifiAdapterId);

    [JsonIgnore]
    public bool IsPaired => !string.IsNullOrWhiteSpace(PairedCameraName);
}

public static class SettingsStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static string DefaultPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LunaBridge", "settings.json");

    public static LunaBridgeSettings Load(string? path = null)
    {
        path ??= DefaultPath;
        try
        {
            if (!File.Exists(path)) return new LunaBridgeSettings();
            return JsonSerializer.Deserialize<LunaBridgeSettings>(File.ReadAllText(path), Options)
                   ?? new LunaBridgeSettings();
        }
        catch
        {
            return new LunaBridgeSettings();
        }
    }

    public static void Save(LunaBridgeSettings settings, string? path = null)
    {
        path ??= DefaultPath;

        // Leere Preset-Saetze nicht in die Datei schreiben: eine frische settings.json soll nicht
        // mit sechs leeren Slots je Kamera beginnen. Die Datei ist auch ein Nachschlagewerk fuer
        // Anwender — was nie benutzt wurde, gehoert nicht hinein.
        if (settings.CameraPresets is { } presets)
        {
            foreach (var key in presets.Where(p => p.Value is null || p.Value.IsEmpty)
                                       .Select(p => p.Key).ToList())
            {
                presets.Remove(key);
            }
            if (presets.Count == 0) settings.CameraPresets = null;
        }

        // Dasselbe fuer die Pendelfahrt und den Tracking-Versatz: eine Einstellung, die genau den
        // Vorgabewerten entspricht, ist keine Einstellung. Sonst waechst die Datei bei jedem Start
        // um einen Block, den niemand angefasst hat.
        Prune(settings.CameraPatrols, p => p.IsDefault);
        Prune(settings.CameraTrackingOffsets, o => o.IsDefault);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(settings, Options));
    }

    /// <summary>
    /// Der Preset-Satz einer Kamera — vorhanden oder neu angelegt. Wird beim Speichern eines
    /// Presets gebraucht; die GUI haelt den Satz zusaetzlich im Speicher, damit ein Speichern
    /// nicht bei jeder Aenderung die Datei liest.
    /// </summary>
    public static Presets.PtzPresetSet PresetsFor(LunaBridgeSettings settings, string pipeName)
    {
        settings.CameraPresets ??= new Dictionary<string, Presets.PtzPresetSet>();
        if (!settings.CameraPresets.TryGetValue(pipeName, out var set) || set is null)
        {
            set = new Presets.PtzPresetSet();
            settings.CameraPresets[pipeName] = set;
        }
        return set;
    }

    /// <summary>
    /// Die Pendelfahrt einer Kamera — vorhanden oder auf Vorgabewerte gesetzt. Anders als bei den
    /// Presets wird hier nichts gespeichert, solange der Bediener die Werte nicht anfasst; die
    /// Vorgabe ist eine gueltige Fahrt und braucht keinen Eintrag in der Datei.
    /// </summary>
    public static Patrol.PatrolSettings PatrolFor(LunaBridgeSettings settings, string pipeName)
    {
        if (settings.CameraPatrols is not null &&
            settings.CameraPatrols.TryGetValue(pipeName, out var patrol) && patrol is not null)
        {
            return patrol.Normalized();
        }

        return new Patrol.PatrolSettings().Normalized();
    }

    /// <summary>Die Pendelfahrt einer Kamera merken.</summary>
    public static void SetPatrolFor(LunaBridgeSettings settings, string pipeName, Patrol.PatrolSettings patrol)
    {
        settings.CameraPatrols ??= new Dictionary<string, Patrol.PatrolSettings>();
        settings.CameraPatrols[pipeName] = patrol.Normalized();
    }

    /// <summary>Den Kompositions-Versatz einer Kamera — vorhanden oder auf Vorgabewerte gesetzt.</summary>
    public static Patrol.TrackingOffsetSettings TrackingOffsetFor(LunaBridgeSettings settings, string pipeName)
    {
        if (settings.CameraTrackingOffsets is not null &&
            settings.CameraTrackingOffsets.TryGetValue(pipeName, out var offset) && offset is not null)
        {
            return offset.Normalized();
        }

        return new Patrol.TrackingOffsetSettings().Normalized();
    }

    /// <summary>Den Kompositions-Versatz einer Kamera merken.</summary>
    public static void SetTrackingOffsetFor(LunaBridgeSettings settings, string pipeName, Patrol.TrackingOffsetSettings offset)
    {
        settings.CameraTrackingOffsets ??= new Dictionary<string, Patrol.TrackingOffsetSettings>();
        settings.CameraTrackingOffsets[pipeName] = offset.Normalized();
    }

    /// <summary>
    /// Eintraege wegwerfen, die genau den Vorgabewerten entsprechen — sie tragen keine Information
    /// und liessen die Konfigurationsdatei bei jedem Start weiter wachsen.
    /// </summary>
    private static void Prune<T>(Dictionary<string, T>? map, Func<T, bool> isDefault)
    {
        if (map is null) return;

        foreach (var key in map.Where(e => e.Value is null || isDefault(e.Value)).Select(e => e.Key).ToList())
        {
            map.Remove(key);
        }
    }
}
