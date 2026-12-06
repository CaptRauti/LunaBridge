using LunaBridge.Core.Pairing;

namespace LunaBridge.Core.Protocol;

/// <summary>
/// Medienart fuer <c>GET_FILE_LIST</c> (APK: <c>Linsta360/messages/MediaType</c>).
/// </summary>
public enum LunaMediaType
{
    Video = 0,
    Photo = 1,
    VideoAndPhoto = 2,
    Dng = 3,
    Mp4 = 4,
    Jpg = 5,
    InsData = 6,
    IdleAnalysis = 7,
    ProfileData = 8,
}

/// <summary>Art eines Eintrags aus <c>GET_FILE_LIST</c> (APK: <c>QuickShareFileType</c>).</summary>
public enum LunaQuickShareFileType
{
    Common = 0,
    ApeiExport = 1,
}

/// <summary>
/// Ein Eintrag aus der Antwort auf <c>GET_FILE_LIST</c> (APK: <c>QuickShareFileItem</c>):
/// der Karten-URI und eine grobe Art. Groesse/Datum/Dauer stehen hier noch nicht drin.
/// </summary>
public sealed record LunaClipEntry(string Uri, LunaQuickShareFileType FileType);

/// <summary>
/// Ein Clip der Kamera-Speicherkarte mit allem, was die Oberflaeche braucht. <see cref="MetadataKnown"/>
/// sagt, ob Datum/Dauer wirklich von der Kamera kamen; ohne sie bleibt <see cref="Created"/> und
/// <see cref="Duration"/> null statt 0. Die Dateigroesse kommt bewusst NICHT aus dem Protokoll —
/// sie wird per HTTP <c>HEAD</c> (<c>Content-Length</c>) vom Dateidienst geholt, siehe
/// <see cref="LunaClipFiles"/>.
/// </summary>
public sealed record LunaClipInfo(
    string Uri,
    string FilePath,
    long CreatedUnixMs,
    int DurationMs,
    int FileCategory,
    int SubMediaType)
{
    /// <summary>Datum/Dauer kamen wirklich von der Kamera (nicht 0 = "nicht gemeldet").</summary>
    public bool MetadataKnown => CreatedUnixMs > 0;

    /// <summary>Aufnahmezeitpunkt in lokaler Zeit, oder null, wenn die Kamera keinen nannte.</summary>
    public DateTimeOffset? Created => CreatedUnixMs > 0
        ? DateTimeOffset.FromUnixTimeMilliseconds(CreatedUnixMs).ToLocalTime()
        : null;

    /// <summary>Dauer, oder null, wenn die Kamera keine nannte (Fotos haben keine).</summary>
    public TimeSpan? Duration => DurationMs > 0 ? TimeSpan.FromMilliseconds(DurationMs) : null;

    /// <summary>Reiner Dateiname ohne Pfad — fuer die Anzeige und das Ziel im Download-Ordner.</summary>
    public string FileName
    {
        get
        {
            var source = string.IsNullOrEmpty(FilePath) ? Uri : FilePath;
            if (string.IsNullOrEmpty(source)) return string.Empty;
            var cut = source.Replace('\\', '/');
            var slash = cut.LastIndexOf('/');
            return slash >= 0 ? cut[(slash + 1)..] : cut;
        }
    }
}

/// <summary>
/// Datei-Zugriff auf der Kamera-Speicherkarte (Block B, Punkt 6): die Dateiliste kommt ueber die
/// Protokoll-Befehle <c>GET_FILE_LIST</c> (13) / <c>GET_FILEINFO_LIST</c> (38), die Bytes liefert der
/// parallele HTTP-Dateidienst (<c>http://192.168.42.1:80</c>, Range-Download) oder ersatzweise
/// <c>GET_FILE_CONTENT</c> (290).
///
/// Feldnummern und Enum-Werte stammen ausschliesslich aus dem APK-Dump
/// (<c>docs/protocol/insta360-protocol-map.json</c>, Klassen <c>GetFileList</c>, <c>GetFileListResp</c>,
/// <c>QuickShareFileItem</c>, <c>FileInfo_List</c>, <c>FileInfo</c>, <c>FileMeta</c>). Bis eine echte
/// Kamera die Antwortform bestaetigt, sind die Leser tolerant gebaut: was fehlt, bleibt null/0 statt
/// geraten — dieselbe Haltung wie bei der Telemetrie.
/// </summary>
public static class LunaFileList
{
    public const ushort CommandGetFileList = LunaCommands.GetFileList;
    public const ushort CommandGetFileInfoList = LunaCommands.GetFileInfoList;
    public const ushort CommandGetMiniThumbnail = LunaCommands.GetMiniThumbnail;
    public const ushort CommandGetFileContent = LunaCommands.GetFileContent;

    /// <summary>Aus dem APK bekannte Obergrenze einer Seite (<c>GetFileList.limit</c>).</summary>
    public const int DefaultPageSize = 200;

    /// <summary>
    /// Rumpf fuer <c>GET_FILE_LIST</c>: <c>GetFileList{media_type, start, limit, cardLocation}</c>.
    /// Voreinstellung ist Video auf der Kamera-Karte — genau das, was der Clip-Browser braucht.
    /// </summary>
    public static byte[] BuildGetFileListBody(
        LunaMediaType mediaType = LunaMediaType.Video,
        uint start = 0,
        uint limit = DefaultPageSize,
        LunaCardLocation location = LunaCardLocation.Camera)
    {
        var body = new List<byte>();
        LunaProto.WriteVarintField(body, 1, (int)mediaType);
        LunaProto.WriteVarintField(body, 2, (long)start);
        LunaProto.WriteVarintField(body, 3, (long)limit);
        LunaProto.WriteVarintField(body, 4, (int)location);
        return body.ToArray();
    }

    /// <summary>
    /// Antwort auf <c>GET_FILE_LIST</c> (<c>GetFileListResp{uri[], total_count, items[]}</c>).
    /// <see cref="totalCount"/> ist die Gesamtzahl auf der Karte, nicht die dieser Seite.
    /// </summary>
    public static bool TryParseFileList(
        ReadOnlySpan<byte> payload,
        out List<LunaClipEntry>? entries,
        out int totalCount)
    {
        entries = null;
        totalCount = 0;
        if (!TryParseFields(payload, out var fields)) return false;

        var list = new List<LunaClipEntry>();
        if (fields.TryGetValue(3, out var itemValues))
        {
            foreach (var value in itemValues)
            {
                if (value.WireType != 2 || value.Bytes is null) continue;
                if (!TryParseFields(value.Bytes, out var item)) continue;
                var uri = LunaProto.StringField(item, 1);
                if (string.IsNullOrEmpty(uri)) continue;
                var fileType = (LunaQuickShareFileType)LunaProto.NumberField(item, 2, 0);
                list.Add(new LunaClipEntry(uri!, fileType));
            }
        }

        // Aeltere/andere Firmware liefert die URIs direkt in Feld 1 statt als QuickShareFileItem.
        if (list.Count == 0 && fields.TryGetValue(1, out var uriValues))
        {
            foreach (var value in uriValues)
            {
                if (value.WireType != 2 || value.Bytes is null) continue;
                var uri = System.Text.Encoding.UTF8.GetString(value.Bytes);
                if (!string.IsNullOrEmpty(uri))
                    list.Add(new LunaClipEntry(uri, LunaQuickShareFileType.Common));
            }
        }

        if (list.Count == 0 && !fields.ContainsKey(2) && !fields.ContainsKey(3)) return false;

        entries = list;
        totalCount = (int)LunaProto.NumberField(fields, 2, list.Count);
        return true;
    }

    /// <summary>Rumpf fuer <c>GET_FILEINFO_LIST</c>: <c>GetFileInfoList{cardLocation}</c>.</summary>
    public static byte[] BuildGetFileInfoListBody(LunaCardLocation location = LunaCardLocation.Camera)
    {
        var body = new List<byte>();
        LunaProto.WriteVarintField(body, 1, (int)location);
        return body.ToArray();
    }

    /// <summary>
    /// Antwort auf <c>GET_FILEINFO_LIST</c> (<c>FileInfo_List{file_info[], cardLocation}</c>).
    /// Jedes <c>FileInfo{file_path, metadata}</c> traegt den Pfad und einen Metadaten-Blob, den
    /// <see cref="TryParseFileMeta"/> auswertet.
    /// </summary>
    public static bool TryParseFileInfoList(ReadOnlySpan<byte> payload, out List<LunaClipInfo>? clips)
    {
        clips = null;
        if (!TryParseFields(payload, out var fields)) return false;
        if (!fields.TryGetValue(1, out var fileValues)) return false;

        var list = new List<LunaClipInfo>();
        foreach (var value in fileValues)
        {
            if (value.WireType != 2 || value.Bytes is null) continue;
            if (!TryParseFields(value.Bytes, out var fileInfo)) continue;
            var path = LunaProto.StringField(fileInfo, 1) ?? string.Empty;
            long created = 0;
            int duration = 0, category = 0, subType = 0;
            if (LunaProto.BytesField(fileInfo, 2) is { } meta &&
                TryParseFileMeta(meta, out var parsed))
            {
                created = parsed.CreatedUnixMs;
                duration = parsed.DurationMs;
                category = parsed.FileCategory;
                subType = parsed.SubMediaType;
            }
            list.Add(new LunaClipInfo(path, path, created, duration, category, subType));
        }

        clips = list;
        return true;
    }

    /// <summary>
    /// Der Metadaten-Blob aus <c>FileInfo.metadata</c> (APK: <c>FileMeta{creation_time_ms,
    /// duration_ms, sub_media_type, file_category}</c>). Der Blob kann roh oder in Feld 1
    /// verpackt kommen — beide Formen werden angenommen. Eine Aufnahmezeit vor dem Jahr 2000
    /// gilt als unplausibel und wird verworfen (dann bleibt <c>CreatedUnixMs</c> 0).
    /// </summary>
    public static bool TryParseFileMeta(
        ReadOnlySpan<byte> payload,
        out (long CreatedUnixMs, int DurationMs, int FileCategory, int SubMediaType) meta)
    {
        meta = default;
        if (!TryParseFields(payload, out var fields)) return false;

        var candidate = fields;
        if (!candidate.ContainsKey(1) &&
            LunaProto.BytesField(fields, 1) is { } inner &&
            TryParseFields(inner, out var innerFields))
        {
            candidate = innerFields;
        }

        if (!candidate.ContainsKey(1) && !candidate.ContainsKey(2)) return false;

        var created = LunaProto.NumberField(candidate, 1, 0);
        if (created > 0 && created < DateTimeOffset.UtcNow.AddYears(-26).ToUnixTimeMilliseconds())
            created = 0; // unplausibel frueh -> als "nicht gemeldet" behandeln

        meta = (
            created,
            (int)LunaProto.NumberField(candidate, 2, 0),
            (int)LunaProto.NumberField(candidate, 4, 0),
            (int)LunaProto.NumberField(candidate, 3, 0));
        return true;
    }

    private static bool TryParseFields(
        ReadOnlySpan<byte> payload,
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
}
