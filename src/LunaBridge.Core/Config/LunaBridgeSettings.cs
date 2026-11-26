using System.Text.Json;
using System.Text.Json.Serialization;

namespace LunaBridge.Core.Config;

/// <summary>Persisted user configuration. Resolution/fps are optional and only
/// meaningful once we know what the camera accepts (see PROTOCOL-NOTES).</summary>
public sealed class LunaBridgeSettings
{
    public string? WifiAdapterId { get; set; }
    public string? WifiAdapterName { get; set; }

    /// <summary>BLE name the camera advertises (Luna Ultra + serial suffix).</summary>
    public string CameraBleName { get; set; } = "Luna Ultra";

    /// <summary>Camera AP SSID used as the Wi-Fi fallback.</summary>
    public string CameraSsid { get; set; } = "Insta360 Luna Ultra.OSC";

    /// <summary>Name/serial of the paired camera, once pairing succeeded.</summary>
    public string? PairedCameraName { get; set; }
    public string? PairedCameraSerial { get; set; }

    // Desired preview format — left null until the real camera is probed.
    public int? PreferredWidth { get; set; }
    public int? PreferredHeight { get; set; }
    public int? PreferredFps { get; set; }

    public bool ConnectOnStartup { get; set; }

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
