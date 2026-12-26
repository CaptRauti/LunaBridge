using System.Text.Json;
using System.Text.Json.Serialization;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Presets;

// Operator axes, independent of PTZ preset slots. Missing fields must not silently reset the head.
public sealed record CameraScene(
    [property: JsonRequired] double Yaw, [property: JsonRequired] double Pitch,
    [property: JsonRequired] double Zoom, [property: JsonRequired] string Lens,
    [property: JsonRequired] ImageSettings Image)
{
    public void Validate()
    {
        if (Lens != LunaPhotography.WideZoom.Id && Lens != LunaPhotography.TeleZoom.Id)
            throw new InvalidDataException("Invalid scene lens");
        var range = LunaPhotography.ZoomFor(Lens);
        if (!(Yaw >= -180 && Yaw <= 180 && Pitch >= -60 && Pitch <= 90 && Zoom >= range.Min && Zoom <= range.Max))
            throw new InvalidDataException("Invalid scene position");
        if (Image is null) throw new InvalidDataException("Missing image settings");
        if (!LunaImageOptions.Validate(Image, out var error)) throw new InvalidDataException(error);
    }
}

public sealed class SceneStore(string directory)
{
    private string FileName(string pipe, int slot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pipe);
        if (slot is < 1 or > PtzPresetSet.SlotCount) throw new ArgumentOutOfRangeException(nameof(slot));
        var key = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(pipe.ToUpperInvariant())));
        return Path.Combine(directory, $"{key}-{slot}.json");
    }

    public CameraScene? Load(string pipe, int slot)
    {
        var path = FileName(pipe, slot);
        if (!File.Exists(path)) return null;
        var scene = JsonSerializer.Deserialize<CameraScene>(File.ReadAllText(path)) ?? throw new InvalidDataException();
        scene.Validate();
        return scene;
    }

    public void Save(string pipe, int slot, CameraScene scene)
    {
        scene.Validate();
        var path = FileName(pipe, slot);
        Directory.CreateDirectory(directory);
        var temp = path + $".{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(scene));
            File.Move(temp, path, overwrite: true);
        }
        finally { File.Delete(temp); }
    }
}
