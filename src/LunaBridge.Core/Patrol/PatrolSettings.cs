using LunaBridge.Core.Presets;

namespace LunaBridge.Core.Patrol;

/// <summary>
/// Einstellungen der Pendelfahrt zwischen zwei Presets („Smooth Patrol").
/// </summary>
/// <remarks>
/// Die Werte kommen aus der Oberflaeche und aus der settings.json — also aus einer Datei, die ein
/// Anwender auch von Hand bearbeiten kann. Deshalb gibt es <see cref="Normalized"/>: eine
/// Geschwindigkeit von 0 oder negativ ist keine langsame Fahrt, sondern Stillstand, und ein
/// Durchlauf mit Stillstand waere eine Patrouille, die nichts tut. Statt still zu stehen wird auf
/// den kleinsten sinnvollen Wert gehoben und das im Handbuch benannt.
/// </remarks>
public sealed record PatrolSettings
{
    /// <summary>Langsamste Fahrt, die noch als Fahrt erkennbar ist (Grad je Sekunde).</summary>
    public const double MinSpeedDegPerSec = 0.5;

    /// <summary>
    /// Schnellste Fahrt. Darueber wird es kein Schwenk mehr, sondern ein Sprung — die Kamera regelt
    /// den Winkel nach, aber das Bild wuerde verwischen.
    /// </summary>
    public const double MaxSpeedDegPerSec = 60.0;

    /// <summary>Laengste Verweildauer an einem Endpunkt (Sekunden).</summary>
    public const double MaxDwellSeconds = 3600.0;

    /// <summary>Vorgabe-Geschwindigkeit: ruhige Fahrt, etwa ein Drittel Grad je Bild bei 25 Bildern/s.</summary>
    public const double DefaultSpeedDegPerSec = 6.0;

    /// <summary>Vorgabe-Verweildauer an den Endpunkten.</summary>
    public const double DefaultDwellSeconds = 3.0;

    /// <summary>Erster Endpunkt (Preset-Slot 1..6).</summary>
    public int SlotA { get; set; } = 1;

    /// <summary>Zweiter Endpunkt (Preset-Slot 1..6).</summary>
    public int SlotB { get; set; } = 2;

    /// <summary>Fahrgeschwindigkeit in Grad je Sekunde.</summary>
    public double SpeedDegPerSec { get; set; } = DefaultSpeedDegPerSec;

    /// <summary>Verweildauer an jedem Endpunkt in Sekunden.</summary>
    public double DwellSeconds { get; set; } = DefaultDwellSeconds;

    /// <summary>
    /// Klammerung und Ersatzwerte. <c>NaN</c> und <c>Unendlich</c> kommen aus keinem Regler, aber aus
    /// einer von Hand geschriebenen Datei — sie werden wie „nicht gesetzt" behandelt, nicht
    /// weitergereicht: ein <c>NaN</c> im Winkelverlauf waere ein Befehl, den die Kamera nicht
    /// versteht.
    /// </summary>
    public PatrolSettings Normalized() => new()
    {
        SlotA = ClampSlot(SlotA),
        SlotB = ClampSlot(SlotB),
        SpeedDegPerSec = ClampFinite(SpeedDegPerSec, MinSpeedDegPerSec, MaxSpeedDegPerSec, DefaultSpeedDegPerSec),
        DwellSeconds = ClampFinite(DwellSeconds, 0, MaxDwellSeconds, DefaultDwellSeconds),
    };

    /// <summary>Wahr, wenn beide Endpunkte denselben Slot meinen — dann gibt es nichts zu pendeln.</summary>
    public bool IsSameSlot => SlotA == SlotB;

    /// <summary>
    /// Wahr, wenn alles auf Vorgabe steht. Solche Eintraege werden beim Speichern weggelassen: eine
    /// Einstellung, die nichts eingestellt hat, gehoert nicht in die Datei.
    /// </summary>
    public bool IsDefault =>
        SlotA == 1 && SlotB == 2 &&
        Math.Abs(SpeedDegPerSec - DefaultSpeedDegPerSec) < 1e-9 &&
        Math.Abs(DwellSeconds - DefaultDwellSeconds) < 1e-9;

    /// <summary>Preset-Slot in 1..6 klemmen; ein unbrauchbarer Wert wird zu Slot 1.</summary>
    public static int ClampSlot(int slot) => Math.Clamp(slot, 1, PtzPresetSet.SlotCount);

    private static double ClampFinite(double value, double min, double max, double fallback)
        => double.IsFinite(value) ? Math.Clamp(value, min, max) : fallback;

    /// <summary>Kurzform fuer die Statuszeile.</summary>
    public string Describe() => FormattableString.Invariant(
        $"{SlotA} <-> {SlotB}, {SpeedDegPerSec:0.#} Grad/s, {DwellSeconds:0.#} s Halt");
}
