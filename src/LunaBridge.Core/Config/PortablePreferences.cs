using System.Text.Json;
using System.Text.Json.Serialization;

namespace LunaBridge.Core.Config;

// Closed wire format. Never serialize LunaBridgeSettings, even for backups.
public sealed record PortablePreferences(
    [property: JsonRequired] int Version,
    [property: JsonRequired] string Language,
    [property: JsonRequired] string Theme,
    [property: JsonRequired] string Layout)
{
    private const int MaxBytes = 4096;
    private static readonly JsonSerializerOptions Options = new()
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true
    };

    public static PortablePreferences Capture(LunaBridgeSettings settings) =>
        new(1, settings.Language, settings.Theme, settings.Layout);

    private void Validate()
    {
        if (Version != 1 || Theme is not ("system" or "light" or "dark") ||
            Layout is not ("assistant" or "cockpit" or "studio") ||
            Language is not ("bg" or "hr" or "cs" or "da" or "nl" or "en" or "et" or "fi" or
                "fr" or "de" or "el" or "hu" or "ga" or "it" or "lv" or "lt" or "mt" or "pl" or
                "pt" or "ro" or "sk" or "sl" or "es" or "sv"))
            throw new InvalidDataException();
    }

    public static PortablePreferences Read(string path)
    {
        using var stream = File.OpenRead(path);
        var buffer = new byte[MaxBytes + 1];
        int count = stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        if (count > MaxBytes) throw new InvalidDataException();
        using var doc = JsonDocument.Parse(buffer.AsMemory(0, count), new() { MaxDepth = 2 });
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 4)
            throw new InvalidDataException();
        // Exactly four properties + four required keys also excludes duplicates.
        var result = root.Deserialize<PortablePreferences>(Options)!;
        result.Validate();
        return result;
    }

    public void Write(string path)
    {
        Validate();
        var temp = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, Path.GetRandomFileName());
        var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            using (file)
            {
                JsonSerializer.Serialize(file, this, Options);
                file.Flush(true);
            }
            File.Move(temp, path, overwrite: false);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
    }

    public void ApplyWithBackup(LunaBridgeSettings target, string backupPath)
    {
        Validate();
        Capture(target).Write(backupPath);
        target.Language = Language;
        target.Theme = Theme;
        target.Layout = Layout;
    }
}
