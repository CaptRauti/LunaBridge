using LunaBridge.Core.Pairing;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Clip-Browser (Block B, Punkt 6): Bau und Auswertung der Datei-Kommandos gegen die
/// Feldnummern aus dem APK-Dump — und gegen die echte Antwort der Kamera, die am 06.12.2026
/// ueber TCP 6666 mitgelesen wurde (siehe <c>TestData/get-file-list-real.hex</c>). Gemessen:
/// Feld 1 sind 78 Pfad-Strings (39 Aufnahmen, je <c>VID_*.mp4</c> + <c>LRV_*.lrv</c>, neueste
/// zuerst), Feld 2 ist die Anzahl (Varint 78), Feld 3 (<c>QuickShareFileItem</c>) kommt bei der
/// Luna Ultra nicht. Die Leser bleiben trotzdem tolerant: fehlende Angaben gelten als
/// "unbekannt" (nicht als 0).
/// </summary>
public class LunaFileListTests
{
    private static byte[] Wrapped(int field, byte[] inner)
    {
        var body = new List<byte>();
        LunaProto.WriteBytesField(body, field, inner);
        return body.ToArray();
    }

    private static byte[] Varint(params (int Field, long Value)[] fields)
    {
        var body = new List<byte>();
        foreach (var (field, value) in fields) LunaProto.WriteVarintField(body, field, value);
        return body.ToArray();
    }

    // ------------------------------------------------------------------ Anfrage-Bau

    [Fact]
    public void GetFileListBodyCarriesMediaTypeStartLimitAndCard()
    {
        // Video(0), start 0, limit 200, Kamera-Karte(0) -> 08 00 | 10 00 | 18 C8 01 | 20 00
        var body = LunaFileList.BuildGetFileListBody();
        Assert.Equal(new byte[] { 0x08, 0x00, 0x10, 0x00, 0x18, 0xC8, 0x01, 0x20, 0x00 }, body);
    }

    [Fact]
    public void GetFileListBodyHonoursOverrides()
    {
        var body = LunaFileList.BuildGetFileListBody(LunaMediaType.Photo, start: 5, limit: 10,
                                                    location: LunaCardLocation.CameraSd);

        Assert.Equal(1, (int)LunaMediaType.Photo);
        Assert.Contains((byte)5, body);
        Assert.Contains((byte)10, body);
        Assert.Contains((byte)(int)LunaCardLocation.CameraSd, body);
    }

    // ------------------------------------------------------------------ Dateiliste

    [Fact]
    public void FileListResponseIsParsedFromItems()
    {
        // QuickShareFileItem{1: uri, 2: file_type}
        var qi1 = Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/DCIM/Camera01/VID_0001.mp4"));
        qi1 = Concat(qi1, Varint((2, 0)));
        var qi2 = Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/DCIM/Camera01/VID_0002.mp4"));
        qi2 = Concat(qi2, Varint((2, 1)));

        var resp = Concat(
            Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/DCIM/Camera01/VID_0001.mp4")),
            Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/DCIM/Camera01/VID_0002.mp4")),
            Varint((2, 2)),
            Wrapped(3, qi1),
            Wrapped(3, qi2));

        Assert.True(LunaFileList.TryParseFileList(resp, out var entries, out var total));

        Assert.Equal(2, total);
        Assert.NotNull(entries);
        Assert.Equal(2, entries!.Count);
        Assert.Equal("/DCIM/Camera01/VID_0001.mp4", entries[0].Uri);
        Assert.Equal(LunaQuickShareFileType.Common, entries[0].FileType);
        Assert.Equal(LunaQuickShareFileType.ApeiExport, entries[1].FileType);
    }

    [Fact]
    public void FileListFallsBackToBareUris()
    {
        var resp = Concat(
            Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/a.mp4")),
            Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/b.mp4")),
            Varint((2, 2)));

        Assert.True(LunaFileList.TryParseFileList(resp, out var entries, out var total));
        Assert.Equal(2, entries!.Count);
        Assert.Equal("/a.mp4", entries[0].Uri);
    }

    [Fact]
    public void EmptyFileListIsValidButYieldsNothing()
    {
        // total_count vorhanden, keine Eintraege: gueltige leere Seite.
        Api_EmptyListIsValid();
    }

    private static void Api_EmptyListIsValid()
    {
        var resp = Varint((2, 0));
        Assert.True(LunaFileList.TryParseFileList(resp, out var entries, out var total));
        Assert.Empty(entries!);
        Assert.Equal(0, total);
    }

    // ------------------------------------------------------------------ Datei-Info + Metadaten

    [Fact]
    public void FileInfoListIsParsedWithMetadata()
    {
        long created = new DateTimeOffset(2026, 12, 5, 18, 30, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
        var meta = Varint((1, created), (2, 5300), (3, 0), (4, 1));
        var fileInfo = Concat(
            Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/DCIM/Camera01/VID_0001.mp4")),
            Wrapped(2, meta));
        var resp = Concat(Wrapped(1, fileInfo), Varint((2, 0)));

        Assert.True(LunaFileList.TryParseFileInfoList(resp, out var clips));
        Assert.NotNull(clips);
        var clip = Assert.Single(clips!);
        Assert.Equal("/DCIM/Camera01/VID_0001.mp4", clip.FilePath);
        Assert.Equal("VID_0001.mp4", clip.FileName);
        Assert.True(clip.MetadataKnown);
        Assert.Equal(TimeSpan.FromMilliseconds(5300), clip.Duration);
        Assert.Equal(2026, clip.Created!.Value.Year);
    }

    [Fact]
    public void ImplausibleCreationTimeIsDropped()
    {
        var meta = Varint((1, 123), (2, 0)); // 1970 – unplausibel
        Assert.True(LunaFileList.TryParseFileMeta(meta, out var parsed));
        Assert.Equal(0, parsed.CreatedUnixMs);
    }

    [Fact]
    public void MissingMetadataLeavesClipUnknownNotZero()
    {
        // FileInfo ohne Metadaten-Blob: Pfad da, Datum/Dauer unbekannt.
        var fileInfo = Wrapped(1, System.Text.Encoding.UTF8.GetBytes("/DCIM/Camera01/IMG_0001.jpg"));
        var resp = Wrapped(1, fileInfo);

        Assert.True(LunaFileList.TryParseFileInfoList(resp, out var clips));
        var clip = Assert.Single(clips!);
        Assert.False(clip.MetadataKnown);
        Assert.Null(clip.Created);
        Assert.Null(clip.Duration);
    }

    // ------------------------------------------------------------------ Datei-Hilfen (HTTP)

    [Fact]
    public void RelativeUriBecomesCameraHttpUrl()
    {
        Assert.Equal("http://192.168.42.1/DCIM/Camera01/VID_0001.mp4",
            LunaClipFiles.HttpUrlFor("/DCIM/Camera01/VID_0001.mp4"));
        Assert.Equal("http://192.168.42.1/a.mp4", LunaClipFiles.HttpUrlFor("a.mp4"));
    }

    [Fact]
    public void AbsoluteHttpUriIsKept()
    {
        Assert.Equal("http://example/x.mp4", LunaClipFiles.HttpUrlFor("http://example/x.mp4"));
    }

    [Fact]
    public void SafeFileNameStripsPathAndFixiesBadChars()
    {
        Assert.Equal("VID_0001.mp4", LunaClipFiles.SafeFileName("/DCIM/Camera01/VID_0001.mp4"));
        Assert.Equal("luna-clip", LunaClipFiles.SafeFileName(""));
        Assert.DoesNotContain(":", LunaClipFiles.SafeFileName("/DCIM/a:b.mp4"));
    }

    [Fact]
    public void UniqueTargetPathDoesNotOverwrite()
    {
        var dir = Path.Combine(Path.GetTempPath(), "lbr-clips-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var first = LunaClipFiles.UniqueTargetPath(dir, "clip.mp4");
            Assert.Equal(Path.Combine(dir, "clip.mp4"), first);
            File.WriteAllText(first, "x");

            var second = LunaClipFiles.UniqueTargetPath(dir, "clip.mp4");
            Assert.Equal(Path.Combine(dir, "clip (1).mp4"), second);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void FormattersHandleKnownAndUnknown()
    {
        Assert.Equal("–", LunaClipFiles.FormatSize(null));
        Assert.Equal("512 B", LunaClipFiles.FormatSize(512));
        Assert.Equal("1 KB", LunaClipFiles.FormatSize(1024));
        Assert.Equal("–", LunaClipFiles.FormatDuration(null));
        Assert.Equal("00:05", LunaClipFiles.FormatDuration(TimeSpan.FromSeconds(5)));
        Assert.Equal("1:01:05", LunaClipFiles.FormatDuration(TimeSpan.FromSeconds(3665)));
    }

    // ------------------------------------------------------------------ Echte Kameraantwort

    /// <summary>
    /// Die einzige Fixture, die aus einer echten Kamera stammt (Kamera 1, 06.12.2026, 11:01:58).
    /// Sie belegt die tatsaechliche Form von <c>GetFileListResp</c>: wiederholtes Feld 1 mit den
    /// Pfaden, Feld 2 mit der Anzahl — und <b>kein</b> Feld 3. Genau dafuer ist der Rueckfallweg
    /// in <see cref="LunaFileList.TryParseFileList"/> da; ohne diese Datei waere er eine Vermutung.
    /// </summary>
    [Fact]
    public void RealCameraAnswerIsParsedAsBarePathList()
    {
        var payload = TestData.HexFixture("get-file-list-real.hex");
        Assert.Equal(3434, payload.Length);

        Assert.True(LunaFileList.TryParseFileList(payload, out var entries, out var total));

        Assert.Equal(78, total);
        Assert.NotNull(entries);
        Assert.Equal(78, entries!.Count);
        Assert.Equal("/DCIM/Camera01/LRV_20261204_224452_039.lrv", entries[0].Uri);   // neueste zuerst
        Assert.Equal("/DCIM/Camera01/VID_20260812_175842_001.mp4", entries[^1].Uri); // aelteste
        Assert.All(entries, e => Assert.StartsWith("/DCIM/Camera01/", e.Uri));
        Assert.All(entries, e => Assert.Equal(LunaQuickShareFileType.Common, e.FileType));

        // 39 Aufnahmen, je eine Low-Resolution-Kopie (LRV_) und die Nutzdatei (VID_) — die
        // Nummer am Ende verbindet die beiden. Der Browser muss die Paare zusammenfassen.
        Assert.Equal(39, entries.Count(e => e.Uri.EndsWith(".mp4")));
        Assert.Equal(39, entries.Count(e => e.Uri.EndsWith(".lrv")));
        static string PairKey(string uri)
        {
            var name = uri[(uri.LastIndexOf('/') + 1)..];
            name = name.StartsWith("LRV_") ? name[4..] : name.StartsWith("VID_") ? name[4..] : name;
            return name[..name.LastIndexOf('.')];
        }
        Assert.Equal(39, entries.Select(e => PairKey(e.Uri)).Distinct().Count());

        // Der HTTP-Weg, den der Download nimmt, ist derselbe Pfad (Live gemessen: 206 + Content-Range).
        Assert.Equal("http://192.168.42.1/DCIM/Camera01/LRV_20261204_224452_039.lrv",
            LunaClipFiles.HttpUrlFor(entries[0].Uri));
    }

    private static byte[] Concat(params byte[][] parts)
    {
        var body = new List<byte>();
        foreach (var p in parts) body.AddRange(p);
        return body.ToArray();
    }
}
