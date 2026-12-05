using System.Text.Json;
using LunaBridge.Core.Presets;
using Xunit;

namespace LunaBridge.Core.Tests;

public class PtzPresetTests
{
    [Theory]
    [InlineData("1", 1)]
    [InlineData("6", 6)]
    [InlineData("3", 3)]
    public void SlotNumbersOneToSixAreAccepted(string text, int expected)
    {
        Assert.True(PtzPresetSet.TryParseSlot(text, out var slot));
        Assert.Equal(expected, slot);
    }

    [Theory]
    [InlineData("0")]      // slots are 1-based; 0 would silently mean slot 1 to a lenient parser
    [InlineData("7")]
    [InlineData("03")]     // leading zero: a typo, not a different way of writing 3
    [InlineData("3.0")]
    [InlineData("+3")]
    [InlineData("-3")]
    [InlineData("3 ")]
    [InlineData(" 3")]
    [InlineData("three")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("33")]
    public void AnythingElseIsRejected(string? text)
    {
        Assert.False(PtzPresetSet.TryParseSlot(text, out var slot));
        Assert.Equal(0, slot);
    }

    [Fact]
    public void AFreshSetHasSixEmptySlots()
    {
        var set = new PtzPresetSet();

        Assert.Equal(6, PtzPresetSet.SlotCount);
        Assert.Equal(6, set.Slots.Count);
        Assert.All(set.Slots, s => Assert.Null(s));
        Assert.Equal(0, set.Count);
        Assert.Empty(set.Filled());
        Assert.Equal(string.Empty, set.Describe());
    }

    [Fact]
    public void SlotsAreAddressedFromOne()
    {
        var set = new PtzPresetSet();
        set.Set(1, new PtzPreset("Eingang", 12, -3));
        set.Set(6, new PtzPreset("Kanzel", 180, 5, 6, "tele"));

        Assert.Equal("Eingang", set.Get(1)!.Name);
        Assert.Equal("Kanzel", set.Get(6)!.Name);
        Assert.Null(set.Get(2));
        Assert.Equal(2, set.Count);
        Assert.Equal("1 Eingang, 6 Kanzel", set.Describe());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void ASlotOutsideTheRowIsRefusedInsteadOfWrapped(int slot)
    {
        var set = new PtzPresetSet();
        Assert.Throws<ArgumentOutOfRangeException>(() => set.Get(slot));
        Assert.Throws<ArgumentOutOfRangeException>(() => set.Set(slot, new PtzPreset("x", 0, 0)));
    }

    [Fact]
    public void ClearingASlotFreesItForTheNextSave()
    {
        var set = new PtzPresetSet();
        set.Set(2, new PtzPreset("Alt", 10, 10));
        set.Set(2, null);

        Assert.Null(set.Get(2));
        Assert.Equal(0, set.Count);
    }

    [Fact]
    public void OverwritingASlotReplacesThePreset()
    {
        var set = new PtzPresetSet();
        set.Set(4, new PtzPreset("Vormittag", 10, 0));
        set.Set(4, new PtzPreset("Nachmittag", -10, 5, 8));

        Assert.Equal("Nachmittag", set.Get(4)!.Name);
        Assert.Equal(8, set.Get(4)!.Zoom);
        Assert.Equal(1, set.Count);
    }

    [Fact]
    public void FindByNameIgnoresCaseAndSurroundingSpace()
    {
        var set = new PtzPresetSet();
        set.Set(3, new PtzPreset(" Kanzel ", 0, 0));

        Assert.Equal(3, set.FindByName("kanzel"));
        Assert.Equal(3, set.FindByName("KANZEL"));
        Assert.Equal(0, set.FindByName("Kanzeln"));
        Assert.Equal(0, set.FindByName(""));
        Assert.Equal(0, set.FindByName(null));
    }

    [Fact]
    public void AShortListFromSettingsJsonIsPaddedToSixSlots()
    {
        // Ein von Hand gekuerztes settings.json darf die UI nicht auf vier Knoepfe schrumpfen:
        // Slot 5 und 6 muessen weiter antworten, nur eben leer.
        var set = new PtzPresetSet { Slots = [new PtzPreset("A", 1, 1), null, null, new PtzPreset("B", 2, 2)] };
        set.Normalize();

        Assert.Equal(6, set.Slots.Count);
        Assert.Equal("A", set.Get(1)!.Name);
        Assert.Null(set.Get(2));
        Assert.Equal("B", set.Get(4)!.Name);
        Assert.Null(set.Get(6));
    }

    [Fact]
    public void ALongerListFromSettingsJsonIsCutToSixSlots()
    {
        var set = new PtzPresetSet
        {
            Slots = Enumerable.Range(1, 9).Select(i => (PtzPreset?)new PtzPreset($"P{i}", i, 0)).ToList(),
        };
        set.Normalize();

        Assert.Equal(6, set.Slots.Count);
        Assert.Equal("P6", set.Get(6)!.Name);
    }

    [Fact]
    public void TheSlotsSurviveAJsonRoundTrip()
    {
        // Genau diese Form landet in settings.json - inklusive der nulls fuer leere Slots.
        var set = new PtzPresetSet();
        set.Set(1, new PtzPreset("Eingang", 12.5, -3.25, 6, "wide"));
        set.Set(6, new PtzPreset("Kanzel", -45, 8, 12.5, "tele"));

        var json = JsonSerializer.Serialize(set);
        var back = JsonSerializer.Deserialize<PtzPresetSet>(json)!;
        back.Normalize();

        Assert.Equal(set.Describe(), back.Describe());
        Assert.Equal(set.Get(1), back.Get(1));
        Assert.Equal(set.Get(6), back.Get(6));
        Assert.Null(back.Get(2));
        // Die Werte bleiben invariant formatiert: ein deutsches Komma waere hier ein Datenfehler,
        // weil die Datei auf jedem Rechner gelesen wird.
        Assert.Contains("12.5", json);
        Assert.DoesNotContain("12,5", json);
    }

    [Fact]
    public void AnEmptySetSerialisesToSixNulls()
    {
        var json = JsonSerializer.Serialize(new PtzPresetSet());
        Assert.Equal("{\"Slots\":[null,null,null,null,null,null]}", json);
    }

    [Fact]
    public void DescribeSpellsOutWhatTheHeadWillDo()
    {
        Assert.Equal("Halle yaw=12.5 pitch=-3", new PtzPreset("Halle", 12.5, -3).Describe());
        Assert.Equal("Halle yaw=12.5 pitch=-3 zoom=6x", new PtzPreset("Halle", 12.5, -3, 6).Describe());
        Assert.Equal("Halle yaw=0 pitch=0 tele", new PtzPreset("Halle", 0, 0, null, "tele").Describe());
        // Ohne Namen bleibt die Zeile trotzdem lesbar.
        Assert.Equal("Preset yaw=1 pitch=2", new PtzPreset("  ", 1, 2).Describe());
    }

    [Fact]
    public void APresetWithoutZoomLeavesTheZoomAlone()
    {
        // Wichtig fuer die Wiederholung: ein Preset ohne Zoomstufe darf den gerade gefahrenen Zoom
        // nicht auf 1x zuruecksetzen, sonst springt das Bild bei jedem Preset-Abruf.
        Assert.False(new PtzPreset("Nur Winkel", 10, 10).HasZoom);
        Assert.True(new PtzPreset("Mit Zoom", 10, 10, 4).HasZoom);
    }
}
