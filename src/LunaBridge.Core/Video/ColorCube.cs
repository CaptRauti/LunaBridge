using System.Globalization;
using System.Numerics;

namespace LunaBridge.Core.Video;

/// <summary>RGB .cube, red index changes fastest. No 1D shapers.</summary>
public sealed class ColorCube
{
    private readonly Vector3[] _data;
    private readonly int _size;
    private readonly Vector3 _min, _range;

    private ColorCube(Vector3[] data, int size, Vector3 min, Vector3 max)
    {
        _data = data;
        _size = size;
        _min = min;
        _range = max - min;
    }

    public static ColorCube Read(TextReader reader)
    {
        Vector3 min = Vector3.Zero, max = Vector3.One;
        Vector3[]? data = null;
        int size = 0, count = 0, line = 0;
        var headers = new HashSet<string>();
        FormatException Invalid() => new($"Invalid or unsupported 3D .cube at line {line} ({count} samples)");
        float Number(string s) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var f)
            && float.IsFinite(f) ? f : throw Invalid();
        while (reader.ReadLine() is { } raw)
        {
            line++;
            var fields = raw.Split('#', 2)[0].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (fields.Length == 0) continue;
            Vector3 Triple(int i) => fields.Length == i + 3
                ? new(Number(fields[i]), Number(fields[i+1]), Number(fields[i+2])) : throw Invalid();
            if (fields[0] is "TITLE" or "DOMAIN_MIN" or "DOMAIN_MAX" or "LUT_3D_SIZE")
            {
                if (count != 0 || !headers.Add(fields[0])) throw Invalid();
                switch (fields[0])
                {
                    case "DOMAIN_MIN": min = Triple(1); break;
                    case "DOMAIN_MAX": max = Triple(1); break;
                    case "LUT_3D_SIZE":
                        if (fields.Length != 2 || !int.TryParse(fields[1], NumberStyles.None,
                            CultureInfo.InvariantCulture, out size) || size is < 2 or > 65) throw Invalid();
                        data = new Vector3[size * size * size];
                        break;
                }
                continue;
            }
            if (data == null || count >= data.Length) throw Invalid();
            var sample = Triple(0);
            data[count++] = sample;
        }
        var range = max - min;
        if (data == null || data.Length != count || range.X <= 0 || range.Y <= 0 || range.Z <= 0
            || !float.IsFinite(range.X) || !float.IsFinite(range.Y) || !float.IsFinite(range.Z)) throw Invalid();
        return new(data, size, min, max);
    }

    public Vector3 Sample(Vector3 rgb)
    {
        var p = Vector3.Clamp((rgb - _min) / _range, Vector3.Zero, Vector3.One) * (_size - 1);
        int x = Math.Min((int)p.X, _size - 2), y = Math.Min((int)p.Y, _size - 2), z = Math.Min((int)p.Z, _size - 2);
        int index = x + _size * (y + _size * z);
        Vector3 Row(int i) => Vector3.Lerp(_data[i], _data[i + 1], p.X - x);
        Vector3 Plane(int i) => Vector3.Lerp(Row(i), Row(i + _size), p.Y - y);
        return Vector3.Lerp(Plane(index), Plane(index + _size * _size), p.Z - z);
    }
}
