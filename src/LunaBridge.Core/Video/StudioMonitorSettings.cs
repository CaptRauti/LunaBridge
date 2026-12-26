using System.Text.Json;

namespace LunaBridge.Core.Video;

public enum PeakColor { Green, Red, Blue, Yellow }

public sealed record StudioMonitorSettings(MonitorTools Tools = MonitorTools.None, int ZebraIre = 95,
    PeakColor Color = PeakColor.Green, int Sensitivity = 1, int Loupe = 0)
{
    public static StudioMonitorSettings Load(string path)
    {
        try
        {
            var s = JsonSerializer.Deserialize<StudioMonitorSettings>(File.ReadAllText(path));
            if (s is { ZebraIre: >= 50 and <= 100, Sensitivity: >= 0 and <= 2, Loupe: 0 or 2 or 4 }
                && Enum.IsDefined(s.Color) && (uint)s.Tools <= 31) return s;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
        return new();
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temp = path + "." + Guid.NewGuid() + ".tmp";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(this));
            File.Move(temp, path, overwrite: true);
        }
        finally { File.Delete(temp); }
    }
}
