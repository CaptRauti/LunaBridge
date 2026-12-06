using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Clip-Browser (Block B, Punkt 6). Prueft das Zusammenfassen der Kartenliste zu Aufnahmen —
/// vor allem gegen die <b>echte</b> Kameraantwort aus <c>TestData/get-file-list-real.hex</c>, denn
/// die Form der Antwort (Pfade in Feld 1, kein Feld 3) ist gemessen und nicht abgeleitet.
/// </summary>
public class LunaClipFilesTests
{
    private static List<LunaClipEntry> RealCardEntries()
    {
        var payload = TestData.HexFixture("get-file-list-real.hex");
        Assert.True(LunaFileList.TryParseFileList(payload, out var entries, out _));
        return entries!;
    }

    [Fact]
    public void RealCardListBecomesOneRowPerRecording()
    {
        var recordings = LunaClipFiles.GroupRecordings(RealCardEntries());

        // 78 Dateien der echten Karte sind 39 Aufnahmen, weil jede als .mp4 + .lrv vorliegt.
        Assert.Equal(39, recordings.Count);
        Assert.All(recordings, r => Assert.True(r.HasProxy));
        Assert.All(recordings, r => Assert.EndsWith(".mp4", r.Uri));

        // Neueste zuerst - die Reihenfolge der Kamera bleibt erhalten.
        Assert.Equal("VID_20261204_224452_039.mp4", recordings[0].Name);
        Assert.Equal("/DCIM/Camera01/LRV_20261204_224452_039.lrv", recordings[0].ProxyUri);
        Assert.Equal("VID_20260812_175842_001.mp4", recordings[^1].Name);

        // Die Kamera meldete kein Datum, also kommt es aus ihrem Dateinamen - und das steht dabei.
        Assert.All(recordings, r => Assert.True(r.CreatedFromName));
        Assert.All(recordings, r => Assert.Equal(0, r.DurationMs));
        Assert.Equal(new DateTime(2026, 12, 4, 22, 44, 52), recordings[0].Created!.Value.DateTime);
        Assert.Equal(new DateTime(2026, 8, 12, 17, 58, 42), recordings[^1].Created!.Value.DateTime);

        // Ohne gemeldete Dauer zeigt die Oberflaeche "–" statt einer erfundenen Zeit.
        Assert.Null(recordings[0].Duration);
        Assert.Equal("–", LunaClipFiles.FormatDuration(recordings[0].Duration));
    }

    [Fact]
    public void MetadataFromTheCameraWinsOverTheFileName()
    {
        var entries = new List<LunaClipEntry>
        {
            new("/DCIM/Camera01/VID_20260101_101112_001.mp4", LunaQuickShareFileType.Common),
            new("/DCIM/Camera01/LRV_20260101_101112_001.lrv", LunaQuickShareFileType.Common),
        };
        var created = new DateTimeOffset(2026, 3, 5, 8, 0, 0, TimeSpan.Zero);
        var metadata = new List<LunaClipInfo>
        {
            new("/DCIM/Camera01/VID_20260101_101112_001.mp4", "/DCIM/Camera01/VID_20260101_101112_001.mp4",
                created.ToUnixTimeMilliseconds(), 12_345, 0, 0),
        };

        var recordings = LunaClipFiles.GroupRecordings(entries, metadata);

        var only = Assert.Single(recordings);
        Assert.False(only.CreatedFromName);                 // kam von der Kamera, nicht aus dem Namen
        Assert.Equal(created.ToLocalTime(), only.Created);
        Assert.Equal(12_345, only.DurationMs);
        Assert.Equal("00:12", LunaClipFiles.FormatDuration(only.Duration));
    }

    [Fact]
    public void ProxyWithoutItsVideoIsStillOffered()
    {
        // Kommt vor, wenn die Kamera die Nutzdatei schon entfernt hat: dann ist die Kopie das,
        // was noch da ist - und nicht etwa eine leere Zeile.
        var recordings = LunaClipFiles.GroupRecordings(new List<LunaClipEntry>
        {
            new("/DCIM/Camera01/LRV_20260901_120000_007.lrv", LunaQuickShareFileType.Common),
        });

        var only = Assert.Single(recordings);
        Assert.Equal("/DCIM/Camera01/LRV_20260901_120000_007.lrv", only.Uri);
        Assert.False(only.HasProxy);                        // sie IST die Kopie, kein Paar
        Assert.Equal(new DateTime(2026, 9, 1, 12, 0, 0), only.Created!.Value.DateTime);
    }

    [Theory]
    [InlineData("/DCIM/Camera01/VID_20261204_224452_039.mp4", "20261204_224452_039", false)]
    [InlineData("/DCIM/Camera01/LRV_20261204_224452_039.lrv", "20261204_224452_039", true)]
    [InlineData("/DCIM/Camera01/IMG_20261204_224452.JPG", "IMG_20261204_224452", false)]
    [InlineData("", "", false)]
    public void PairKeyBindsTheTwoFilesOfOneRecording(string uri, string key, bool proxy)
    {
        Assert.Equal(key, LunaClipFiles.PairKeyOf(uri));
        Assert.Equal(proxy, LunaClipFiles.IsProxy(uri));
    }

    [Theory]
    [InlineData("VID_20261204_224452_039.mp4", true, 2026, 12, 4, 22, 44, 52)]
    [InlineData("LRV_20261204_224452_039.lrv", true, 2026, 12, 4, 22, 44, 52)]
    [InlineData("VID_20261204_224452.mp4", true, 2026, 12, 4, 22, 44, 52)]   // ohne laufende Nummer
    [InlineData("unbenannt.mp4", false, 0, 0, 0, 0, 0, 0)]
    [InlineData("VID_20261304_224452.mp4", false, 0, 0, 0, 0, 0, 0)]         // Monat 13 gibt es nicht
    public void CreatedComesFromTheCameraFileNameWhenItLooksLikeOne(
        string name, bool expected, int year, int month, int day, int hour, int minute, int second)
    {
        var ok = LunaClipFiles.TryParseCreatedFromName(name, out var created);
        Assert.Equal(expected, ok);
        if (expected)
            Assert.Equal(new DateTime(year, month, day, hour, minute, second), created.DateTime);
    }
}
