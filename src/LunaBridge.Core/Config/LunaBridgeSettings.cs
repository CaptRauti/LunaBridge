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
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(settings, Options));
    }
}
