using System.Globalization;

namespace LunaBridge.Core.Protocol;

/// <summary>
/// Adressierung der Kamera-Dateien fuer den Clip-Browser: der HTTP-Dateidienst laeuft auf
/// <c>http://192.168.42.1:80</c> parallel zum Steuerkanal (TCP 6666) und unterstuetzt
/// Range-Downloads, ohne die Live-Sitzung zu stoeren.
///
/// Diese Hilfen sind bewusst reine Zeichenketten-/Zahl-Logik (kein Netz), damit der Download
/// ohne Kamera testbar bleibt — die eigentliche Uebertragung macht der Client.
/// </summary>
public static class LunaClipFiles
{
    /// <summary>Kamera-IP am eigenen Hotspot (alle Lunas gleich — unterschieden wird ueber den Adapter).</summary>
    public const string CameraIp = "192.168.42.1";

    /// <summary>
    /// Macht aus einem Karten-URI der Kamera eine abrufbare HTTP-URL. Bereits absolute
    /// <c>http(s)://</c>-URIs bleiben unveraendert; ein fuehrender Schraegstrich wird an die
    /// Kamera-Basis gehaengt; alles andere ebenfalls.
    /// </summary>
    public static string HttpUrlFor(string uri, string cameraIp = CameraIp)
    {
        if (string.IsNullOrWhiteSpace(uri)) return string.Empty;
        var trimmed = uri.Trim();
        if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        var path = trimmed.Replace('\\', '/');
        if (!path.StartsWith('/')) path = "/" + path;
        return $"http://{cameraIp}{path}";
    }

    /// <summary>
    /// Ziel-Dateiname fuer den Download: der reine Name aus dem URI, ohne Pfadanteile. Zeichen,
    /// die Windows in Dateinamen verbietet, werden ersetzt; ein leerer Name wird zu
    /// <c>luna-clip</c>, damit nie ein ungueltiger Pfad entsteht.
    /// </summary>
    public static string SafeFileName(string uri)
    {
        var name = (uri ?? string.Empty).Replace('\\', '/');
        var slash = name.LastIndexOf('/');
        if (slash >= 0) name = name[(slash + 1)..];

        // Keep downloaded names portable even when running on Unix.
        foreach (var bad in Path.GetInvalidFileNameChars().Union("<>:\"|?*"))
            name = name.Replace(bad, '_');

        name = name.Trim();
        return name.Length == 0 ? "luna-clip" : name;
    }

    /// <summary>
    /// Eindeutiger Zielpfad in <paramref name="folder"/>: existiert der Name schon, wird
    /// <c> (1)</c>, <c> (2)</c> … vor die Endung gesetzt — ein Download ueberschreibt nie
    /// stillschweigend eine vorhandene Aufnahme.
    /// </summary>
    public static string UniqueTargetPath(string folder, string fileName)
    {
        var candidate = Path.Combine(folder, fileName);
        if (!File.Exists(candidate)) return candidate;

        var stem = Path.GetFileNameWithoutExtension(fileName);
        var ext = Path.GetExtension(fileName);
        for (var i = 1; i < 1000; i++)
        {
            candidate = Path.Combine(folder, $"{stem} ({i}){ext}");
            if (!File.Exists(candidate)) return candidate;
        }
        return Path.Combine(folder, $"{stem} ({Guid.NewGuid():N}){ext}");
    }

    /// <summary>Groesse menschenlesbar (z. B. <c>1,4 GB</c>), oder <c>–</c> wenn unbekannt.</summary>
    public static string FormatSize(long? bytes)
    {
        if (bytes is null || bytes < 0) return "–";
        double value = bytes.Value;
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        var unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }
        return unit == 0
            ? $"{bytes.Value} {units[unit]}"
            : $"{value:0.#} {units[unit]}";
    }

    /// <summary>Dauer als <c>mm:ss</c> bzw. <c>h:mm:ss</c>, oder <c>–</c> wenn unbekannt.</summary>
    public static string FormatDuration(TimeSpan? duration)
    {
        if (duration is null || duration < TimeSpan.Zero) return "–";
        var d = duration.Value;
        return d.TotalHours >= 1
            ? $"{(int)d.TotalHours}:{d.Minutes:00}:{d.Seconds:00}"
            : $"{d.Minutes:00}:{d.Seconds:00}";
    }

    // ---- Aufnahmen aus der Dateiliste gruppieren ------------------------------------------

    /// <summary>
    /// Eine Aufnahme der Karte: die Nutzdatei und, wenn die Kamera eine angelegt hat, ihre
    /// Low-Resolution-Kopie (<c>.lrv</c>, das Vorschaumaterial der App). Die Kamera beschriftet
    /// beide mit demselben Zeitstempel und setzt nur <c>VID_</c> bzw. <c>LRV_</c> davor — gemessen
    /// an der echten Karte am 06.12.2026: 39 Aufnahmen, jede als <c>VID_*.mp4</c> + <c>LRV_*.lrv</c>.
    /// <see cref="CreatedFromName"/> sagt, dass das Datum aus diesem Dateinamen der Kamera stammt
    /// (die Kamera hat selbst keines gemeldet) — es ist damit echt, aber nicht nachtraeglich
    /// gegengeprueft.
    /// </summary>
    public sealed record LunaRecording(
        string Name,
        string Uri,
        string? ProxyUri,
        DateTimeOffset? Created,
        bool CreatedFromName,
        int DurationMs)
    {
        /// <summary>True, wenn die Kamera zu dieser Aufnahme eine Low-Resolution-Kopie abgelegt hat.</summary>
        public bool HasProxy => ProxyUri is not null;

        /// <summary>Dauer, oder null, wenn keine gemeldet wurde (nur cmd 38 kennt sie).</summary>
        public TimeSpan? Duration => DurationMs > 0 ? TimeSpan.FromMilliseconds(DurationMs) : null;
    }

    /// <summary>
    /// Fasst die Eintraege aus <c>GET_FILE_LIST</c> zu Aufnahmen zusammen: <c>VID_x.mp4</c> und
    /// <c>LRV_x.lrv</c> werden eine Zeile, damit der Browser nicht jedes Material doppelt zeigt.
    /// Datum und Dauer kommen aus <paramref name="metadata"/> (<c>GET_FILEINFO_LIST</c>, darf null
    /// sein), sonst aus dem Dateinamen; die Reihenfolge der Kamera (neueste zuerst) bleibt erhalten.
    /// </summary>
    public static List<LunaRecording> GroupRecordings(
        IEnumerable<LunaClipEntry>? entries,
        IEnumerable<LunaClipInfo>? metadata = null)
    {
        var byKey = new Dictionary<string, LunaClipInfo>(StringComparer.OrdinalIgnoreCase);
        if (metadata is not null)
        {
            foreach (var info in metadata)
            {
                var key = PairKeyOf(info.FilePath.Length > 0 ? info.FilePath : info.Uri);
                if (key.Length > 0 && !byKey.ContainsKey(key)) byKey[key] = info;
            }
        }

        var order = new List<string>();
        var drafts = new Dictionary<string, (string? Video, string? Proxy)>(StringComparer.OrdinalIgnoreCase);
        if (entries is not null)
        {
            foreach (var entry in entries)
            {
                if (entry is null || string.IsNullOrWhiteSpace(entry.Uri)) continue;
                var key = PairKeyOf(entry.Uri);
                if (key.Length == 0) continue;

                if (!drafts.TryGetValue(key, out var draft))
                {
                    order.Add(key);
                    draft = (null, null);
                }
                if (IsProxy(entry.Uri))
                    draft.Proxy ??= entry.Uri;
                else
                    draft.Video ??= entry.Uri;
                drafts[key] = draft;
            }
        }

        var result = new List<LunaRecording>(order.Count);
        foreach (var key in order)
        {
            var (video, proxy) = drafts[key];
            var uri = video ?? proxy!;                 // ohne Nutzdatei bleibt die Kopie das, was man hat
            var name = SafeFileName(uri);

            DateTimeOffset? created = null;
            var fromName = false;
            var durationMs = 0;
            if (byKey.TryGetValue(key, out var info) && info.MetadataKnown)
            {
                created = info.Created;
                durationMs = info.DurationMs;
            }
            if (created is null && TryParseCreatedFromName(name, out var named))
            {
                created = named;
                fromName = true;
            }
            result.Add(new LunaRecording(name, uri, video is null ? null : proxy, created, fromName, durationMs));
        }
        return result;
    }

    /// <summary>
    /// Der gemeinsame Schluessel zweier zusammengehoeriger Dateien: Dateiname ohne die Vorsaetze
    /// <c>VID_</c> / <c>LRV_</c> und ohne Endung. Aus <c>/DCIM/Camera01/VID_20261204_224452_039.mp4</c>
    /// und <c>…/LRV_20261204_224452_039.lrv</c> wird beide Male <c>20261204_224452_039</c>.
    /// </summary>
    public static string PairKeyOf(string? uri)
    {
        var name = SafeFileName(uri ?? string.Empty);
        if (name == "luna-clip") return string.Empty;
        if (name.StartsWith("LRV_", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("VID_", StringComparison.OrdinalIgnoreCase))
            name = name[4..];
        var dot = name.LastIndexOf('.');
        return dot > 0 ? name[..dot] : name;
    }

    /// <summary>True, wenn der Eintrag die Low-Resolution-Kopie einer Aufnahme ist.</summary>
    public static bool IsProxy(string? uri)
    {
        var name = SafeFileName(uri ?? string.Empty);
        return name.StartsWith("LRV_", StringComparison.OrdinalIgnoreCase) ||
               name.EndsWith(".lrv", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Liest den Aufnahmezeitpunkt aus dem Dateinamen der Kamera
    /// (<c>VID_20261204_224452_039.mp4</c> → 04.12.2026 22:44:52). Die Kamera beschriftet mit
    /// ihrer eigenen Ortszeit; die wird als lokale Zeit uebernommen. Ein Name ohne dieses Muster
    /// ist kein Fehler — dann bleibt das Datum eben unbekannt.
    /// </summary>
    public static bool TryParseCreatedFromName(string? fileName, out DateTimeOffset created)
    {
        created = default;
        // Auch ein voller Pfad ist erlaubt - es zaehlt der Dateiname.
        var name = SafeFileName(fileName ?? string.Empty).Trim();
        if (name.Length >= 4 && name.StartsWith("VID_", StringComparison.OrdinalIgnoreCase)) name = name[4..];
        else if (name.Length >= 4 && name.StartsWith("LRV_", StringComparison.OrdinalIgnoreCase)) name = name[4..];

        // Erwartet JJJJMMTT_hhmmss (die laufende Nummer dahinter darf fehlen).
        if (name.Length < 15 || name[8] != '_') return false;
        if (!DateTime.TryParseExact(name[..15], "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture,
                                    DateTimeStyles.AssumeLocal, out var parsed))
            return false;

        created = new DateTimeOffset(parsed);
        return true;
    }
}
