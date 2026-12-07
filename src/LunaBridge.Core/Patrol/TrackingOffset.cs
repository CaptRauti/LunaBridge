using LunaBridge.Core.Protocol;
using LunaBridge.Core.Video;

namespace LunaBridge.Core.Patrol;

/// <summary>
/// Wo im Bild die verfolgte Person sitzen soll — als Versatz aus der Mitte der neun
/// App-Positionen (<c>x 0.470, y 0.447</c>).
/// </summary>
/// <remarks>
/// <para>
/// Der Versatz ist in Bildanteilen angegeben, nicht in Grad: <c>X = 0.15</c> heisst „ein Sechstel
/// Bildbreite nach rechts", und das bleibt dieselbe Bildkomposition, egal ob gerade weit oder tele
/// gefahren wird. In Grad waere derselbe Wert bei Tele ein voellig anderes Bild.
/// </para>
/// <para>
/// <b>Vorzeichen in Bildkoordinaten:</b> <c>X</c> positiv ist nach rechts, <c>Y</c> positiv ist
/// nach UNTEN — genau wie die Bildkoordinaten, in denen die Kamera das verfolgte Rechteck meldet.
/// Das ist absichtlich die gemessene Richtung und nicht die, die auf einem Regler bequemer waere;
/// die Oberflaeche dreht fuer den Bediener um.
/// </para>
/// <para>
/// <c>X</c> und <c>Y</c> sind aus Sicht des Bedieners gemeint — bezogen auf das Bild, das er sieht.
/// Ist das Bild gespiegelt oder steht es auf dem Kopf, dreht <see cref="TrackingOffset"/> das
/// ueber die Anzeige-Abbildung selbst um; die Einstellung bleibt die Absicht des Bedieners.
/// </para>
/// </remarks>
public sealed record TrackingOffsetSettings
{
    /// <summary>
    /// Groesster sinnvoller Versatz je Achse. Bei 0,45 sitzt die Person schon fast am Bildrand —
    /// weiter waere kein Versatz mehr, sondern ein Abschied.
    /// </summary>
    public const double MaxOffset = 0.45;

    /// <summary>Vorgabe: Toleranz, ab der dieselbe Stelle als „steht schon" gilt (Bildanteile).</summary>
    public const double DefaultDeadband = 0.02;

    /// <summary>Versatz nach rechts (Bildanteile; positiv = rechts, wie der Bediener es sieht).</summary>
    public double X { get; set; }

    /// <summary>Versatz nach UNTEN (Bildanteile; positiv = unten, siehe Vorzeichen oben).</summary>
    public double Y { get; set; }

    /// <summary>
    /// Toleranz um die Zielstelle, in der nicht erneut gesendet wird. Eine Bildkomposition wird
    /// <b>gesetzt</b>, nicht nachgefuehrt — derselbe Befehl im Sekundentakt waere eine Anfrage ohne
    /// Wirkung.
    /// </summary>
    public double Deadband { get; set; } = DefaultDeadband;

    /// <summary>Wahr, wenn gar kein Versatz gewuenscht ist — dann bleibt alles in der Bildmitte.</summary>
    public bool IsZero => Math.Abs(X) < 1e-9 && Math.Abs(Y) < 1e-9;

    /// <summary>Wahr, wenn alles auf Vorgabe steht; solche Eintraege werden nicht gespeichert.</summary>
    public bool IsDefault => IsZero && Math.Abs(Deadband - DefaultDeadband) < 1e-9;

    /// <summary>Geklammerte Werte; unbrauchbare Zahlen werden zu Vorgabewerten.</summary>
    public TrackingOffsetSettings Normalized() => new()
    {
        X = ClampFinite(X, -MaxOffset, MaxOffset, 0),
        Y = ClampFinite(Y, -MaxOffset, MaxOffset, 0),
        Deadband = ClampFinite(Deadband, 0, 0.2, DefaultDeadband),
    };

    private static double ClampFinite(double value, double min, double max, double fallback)
        => double.IsFinite(value) ? Math.Clamp(value, min, max) : fallback;

    /// <summary>Kurzform fuer die Statuszeile, z. B. „X +0,15 / Y −0,05".</summary>
    public string Describe() => FormattableString.Invariant($"X {X:+0.##;-0.##;0} / Y {Y:+0.##;-0.##;0}");
}

/// <summary>
/// Das Rechteck, in dem die Kamera die verfolgte Person sieht — in Bildanteilen, wie es der
/// Statuskanal meldet.
/// </summary>
/// <param name="X">Linke Kante (0 = links, 1 = rechts).</param>
/// <param name="Y">Obere Kante (0 = oben, 1 = unten).</param>
/// <param name="W">Breite.</param>
/// <param name="H">Hoehe.</param>
public readonly record struct TrackingBox(double X, double Y, double W, double H)
{
    /// <summary>Waagerechte Mitte des Rechtecks.</summary>
    public double CenterX => X + W / 2;

    /// <summary>Senkrechte Mitte des Rechtecks.</summary>
    public double CenterY => Y + H / 2;
}

/// <summary>
/// Der Kompositions-Versatz fuer das Deep Tracking: die Kamera zentriert die verfolgte Person von
/// sich aus; dieser Baustein sagt ihr, wo sie sie stattdessen halten soll (Drittel-Regel, Kopfraum).
/// </summary>
/// <remarks>
/// <para>
/// <b>Gesetzt, nicht geregelt.</b> Die Kamera kann die Bildkomposition selbst halten — sie hat
/// dafuer einen eigenen Befehl (<c>cmd 244 SET_PRESET_COMPOSITION</c>, derselbe, hinter dem die neun
/// festen Positionen der Insta360-App stehen). Der PC rechnet deshalb nur die gewuenschte Stelle aus
/// und gibt sie einmal dorthin; das Nachfuehren ist danach Sache der Kamera.
/// </para>
/// <para>
/// Der fruehere Weg — der PC rechnet aus dem gemeldeten Rechteck einen Winkel und schickt ihn als
/// Stellbefehl nach — ist <b>verworfen</b>: die Kamera regelt beim Deep Tracking selbst gegen, und
/// zwei Regler auf derselben Achse schaukeln sich auf. Am Geraet gemessen wackelte das Bild dabei
/// stark und der Versatz blieb ungenau (Rueckmeldung Stefan, 07.12.2026).
/// </para>
/// </remarks>
public static class TrackingOffset
{
    /// <summary>
    /// Die Stelle, an der die Kamera die Person halten soll — als Rechteck auf der Leitung
    /// (Marker um den Zielpunkt, <c>0..1</c>, Kamera-Koordinaten).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Der Zielpunkt ist die Mitte der Person, nicht die linke obere Ecke</b> - siehe die Messung
    /// in <see cref="TrackingComposition"/>. Der Bezug ist die Mitte der neun App-Positionen
    /// (<c>0.470 / 0.447</c>), nicht die Bildmitte: bei den Tele-Stufen der App liegt das Zentrum
    /// ohnehin nicht auf 0.5, und der Versatz des Bedieners ist ein Zusatz zu genau dieser Mitte.
    /// </para>
    /// <para>
    /// <b>Die Groesse im Befehl ist der Marker der App</b> (<see cref="TrackingComposition.MarkerWidth"/>),
    /// nicht die gemessene Personengroesse: mit der Personengroesse bewegt die Kamera sich nicht
    /// (gemessen am Geraet am 07.12.2026).
    /// </para>
    /// </remarks>
    /// <param name="settings">Gewuenschter Versatz aus der App-Mitte (Absicht des Bedieners).</param>
    /// <param name="display">Anzeige-Abbildung — dreht den Versatz mit, wenn das Bild gespiegelt oder gedreht laeuft.</param>
    public static (double X, double Y, double W, double H) Composition(
        TrackingOffsetSettings settings, ImageTransform display)
    {
        var s = settings.Normalized();

        // Der Bediener meint sein Bild. Es gibt genau eine Stelle im Programm, die „Bediener sieht"
        // in „Kamera" uebersetzt — und hier zaehlt die Bildgeometrie, nicht die Kopf-Achse: die
        // Person soll dort bleiben, wo der Bediener hinzeigt, und das haelt die Kamera selbst.
        var (pointX, pointY) = display.MapOperatorPoint(
            TrackingComposition.CenterX + s.X, TrackingComposition.CenterY + s.Y);

        // Der Punkt wird zur Mitte des Markers; Groesse und Randpruefung macht der gemeinsame
        // Baustein, damit App und Kamera dieselbe Geometrie benutzen.
        return TrackingComposition.Rect(pointX, pointY);
    }
}
