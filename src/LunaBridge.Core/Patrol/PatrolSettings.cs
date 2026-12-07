using LunaBridge.Core.Presets;
using LunaBridge.Core.Protocol;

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
    /// Schnellste Fahrt, die der Stick tatsaechlich fahren kann (Grad je Sekunde).
    /// </summary>
    /// <remarks>
    /// Das ist keine Geschmacksgrenze, sondern die Reichweite des Befehls: der Stick geht bis
    /// <see cref="LunaGimbal.StickRange"/> Einheiten, und eine Einheit ist
    /// <see cref="LunaGimbal.StickDegPerSecPerUnit"/> Grad je Sekunde (am Geraet gemessen, Kamera 1,
    /// 07.12.2026). Schneller laesst sich mit dem Stick nicht bestellen. Vorher stand hier 60 — der
    /// Kopf konnte das nicht fahren: das Modell rechnete eine kurze Fahrzeit, der Kopf brauchte ein
    /// Vielfaches davon, und am schon errechneten Endpunkt riss der dort nachgesetzte Winkel ihn
    /// schlagartig ans Ziel. Ein Sprung, den die Einstellung selbst versprochen hatte.
    /// </remarks>
    public const double MaxSpeedDegPerSec = LunaGimbal.StickRange * LunaGimbal.StickDegPerSecPerUnit;

    /// <summary>Laengste Verweildauer an einem Endpunkt (Sekunden).</summary>
    public const double MaxDwellSeconds = 3600.0;

    /// <summary>Vorgabe-Geschwindigkeit: ruhige Fahrt, etwa ein Drittel Grad je Bild bei 25 Bildern/s.</summary>
    public const double DefaultSpeedDegPerSec = 6.0;

    /// <summary>Vorgabe-Verweildauer an den Endpunkten.</summary>
    public const double DefaultDwellSeconds = 3.0;

    /// <summary>
    /// Laengste Anlauf- und Auslaufzeit eines Fahrabschnitts (Sekunden). Eine Fahrt, die mit voller
    /// Geschwindigkeit anfaengt und aufhoert, ruckt am Anfang und am Ende — der Kopf muss die Masse
    /// erst beschleunigen. Die Rampe ist die Zeit, in der die Geschwindigkeit von 0 auf die
    /// eingestellte steigt und wieder faellt.
    /// </summary>
    public const double MaxRampSeconds = 10.0;

    /// <summary>
    /// Vorgabe-Rampe. Kurz genug, dass sie bei den ueblichen Fahrzeiten kaum Zeit kostet, lang genug,
    /// dass der Anlauf nicht als Ruck zu sehen ist.
    /// </summary>
    public const double DefaultRampSeconds = 0.5;

    /// <summary>Erster Endpunkt (Preset-Slot 1..6).</summary>
    public int SlotA { get; set; } = 1;

    /// <summary>Zweiter Endpunkt (Preset-Slot 1..6).</summary>
    public int SlotB { get; set; } = 2;

    /// <summary>Fahrgeschwindigkeit in Grad je Sekunde.</summary>
    public double SpeedDegPerSec { get; set; } = DefaultSpeedDegPerSec;

    /// <summary>Verweildauer an jedem Endpunkt in Sekunden.</summary>
    public double DwellSeconds { get; set; } = DefaultDwellSeconds;

    /// <summary>
    /// Anlauf- und Auslaufzeit eines Abschnitts in Sekunden. 0 heisst: ohne Rampe fahren, also wie
    /// frueher mit sofort voller Geschwindigkeit.
    /// </summary>
    public double RampSeconds { get; set; } = DefaultRampSeconds;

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
        RampSeconds = ClampFinite(RampSeconds, 0, MaxRampSeconds, DefaultRampSeconds),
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
        Math.Abs(DwellSeconds - DefaultDwellSeconds) < 1e-9 &&
        Math.Abs(RampSeconds - DefaultRampSeconds) < 1e-9;

    /// <summary>Preset-Slot in 1..6 klemmen; ein unbrauchbarer Wert wird zu Slot 1.</summary>
    public static int ClampSlot(int slot) => Math.Clamp(slot, 1, PtzPresetSet.SlotCount);

    private static double ClampFinite(double value, double min, double max, double fallback)
        => double.IsFinite(value) ? Math.Clamp(value, min, max) : fallback;

    /// <summary>Kurzform fuer die Statuszeile.</summary>
    public string Describe() => FormattableString.Invariant(
        $"{SlotA} <-> {SlotB}, {SpeedDegPerSec:0.#} Grad/s, {DwellSeconds:0.#} s Halt");
}
