namespace LunaBridge.Core.Protocol;

/// <summary>
/// Die neun festen Bildkompositionen, die die Insta360-App fuer das Deep-Tracking anbietet:
/// Mitte, links, rechts und die sechs drumherum.
/// </summary>
/// <remarks>
/// Die Kamera kann das selbst (<c>cmd 244 SET_PRESET_COMPOSITION</c>): sie haelt die Person danach
/// mit ihrer <b>eigenen</b> Regelschleife an dieser Stelle. Genau das ist der Unterschied zum
/// bisherigen Ansatz, bei dem der PC den Winkel nachgeregelt hat - zwei Regler auf derselben Achse
/// kaempfen gegeneinander und das Bild wackelt.
/// </remarks>
public enum CompositionAnchor
{
    Center = 0,
    Left = 1,
    Right = 2,
    TopLeft = 3,
    Top = 4,
    TopRight = 5,
    BottomLeft = 6,
    Bottom = 7,
    BottomRight = 8,
}

/// <summary>
/// Rechnet aus einem Zielpunkt das Wire-Rechteck fuer <c>cmd 244 SET_PRESET_COMPOSITION</c> und
/// ordnet einen Punkt dem naechsten der neun Anker zu.
/// </summary>
/// <remarks>
/// <para>
/// <b>Herkunft der Zahlen:</b> die drei x- und y-Stufen und die Groesse des Rechtecks stammen aus dem
/// Mitschnitt der offiziellen App auf Firmware 1.1.15
/// (<c>OpenInstaCine/docs/research/luna-official-fw1115-capture.md</c>, Take 19): &bdquo;Framing grid
/// point (3 x 3) | cmd <b>244</b> <c>{1: ms, 2 x, 3 y, 4 0.0591, 5 0.1051}</c>: top-left x 0.267
/// y 0.224, centre x 0.470 y 0.447, bottom-right x 0.674 y 0.671. The gimbal re-frames the subject at
/// that point&ldquo;. Nicht aus dem Handbuch geschaetzt.
/// </para>
/// <para>
/// <b>Der Zielpunkt ist die Stelle, an der die <i>Mitte</i> des verfolgten Rechtecks sitzen soll</b>
/// (nicht dessen linke obere Ecke). Am Geraet gemessen (07.12.2026, Person stehend, Rechteck
/// <c>w~0.21 h~0.62</c>): Wunsch <c>x=0.470</c> ergab eine linke Kante von <c>0.393</c> (= 0.470 −
/// 0.21/2), Wunsch <c>x=0.267</c> eine linke Kante von <c>0.17</c> (= 0.267 − 0.10); fuer die Hoehe
/// ergab <c>y=0.447</c> eine obere Kante von <c>0.165</c> (= 0.447 − 0.31) und <c>y=0.224</c> das
/// <b>obere Bildende</b> (0.224 − 0.31 &lt; 0, die Kamera klemmt). Alle vier Werte passen auf diese
/// Regel, keiner auf eine andere.
/// </para>
/// <para>
/// <b>Die Groesse im Befehl ist ein kleiner Marker, nicht die Groesse der Person.</b> Mit der
/// Personengroesse (<c>w=0.2 h=0.63</c>) <b>bewegte sich die Kamera ueberhaupt nicht</b> - gemessen
/// am Geraet am 07.12.2026; mit <c>0.0591 x 0.1051</c> richtete sie sofort neu aus (Rechteck sprang
/// von <c>x=0.400 y=0.191</c> auf <c>x=0.148 y=0.048</c> und lief danach weiter auf das Ziel zu).
/// Deshalb steht hier die Markergroesse der App.
/// </para>
/// </remarks>
public static class TrackingComposition
{
    /// <summary>Mittlere x-Stufe der App (Bildanteil) - nicht 0.5.</summary>
    public const double CenterX = 0.470;

    /// <summary>Mittlere y-Stufe der App (Bildanteil) - nicht 0.5.</summary>
    public const double CenterY = 0.447;

    /// <summary>Seitlicher Abstand der Anker von der Mitte (0.674 − 0.470 und 0.470 − 0.267).</summary>
    public const double SideOffsetX = 0.203;

    /// <summary>Abstand der oberen/unteren Anker von der Mitte (0.671 − 0.447 und 0.447 − 0.224).</summary>
    public const double SideOffsetY = 0.224;

    /// <summary>Breite des Rechtecks im Befehl - der Marker der App, keine Personengroesse.</summary>
    public const double MarkerWidth = 0.0591;

    /// <summary>Hoehe des Rechtecks im Befehl - der Marker der App, keine Personengroesse.</summary>
    public const double MarkerHeight = 0.1051;

    /// <summary>Ab hier gilt ein Zielpunkt als "auf einem Anker" - darunter ist es freie Feinjustage.</summary>
    public const double AnchorTolerance = 0.05;

    /// <summary>Alle neun Anker in der Reihenfolge der Oberflaeche (3x3, zeilenweise).</summary>
    public static readonly CompositionAnchor[] All =
    [
        CompositionAnchor.TopLeft, CompositionAnchor.Top, CompositionAnchor.TopRight,
        CompositionAnchor.Left, CompositionAnchor.Center, CompositionAnchor.Right,
        CompositionAnchor.BottomLeft, CompositionAnchor.Bottom, CompositionAnchor.BottomRight,
    ];

    /// <summary>Der Zielpunkt eines Ankers in <c>0..1</c> - dort sitzt die Mitte der Person.</summary>
    public static (double X, double Y) AnchorPoint(CompositionAnchor anchor) => anchor switch
    {
        CompositionAnchor.Left => (CenterX - SideOffsetX, CenterY),
        CompositionAnchor.Right => (CenterX + SideOffsetX, CenterY),
        CompositionAnchor.TopLeft => (CenterX - SideOffsetX, CenterY - SideOffsetY),
        CompositionAnchor.Top => (CenterX, CenterY - SideOffsetY),
        CompositionAnchor.TopRight => (CenterX + SideOffsetX, CenterY - SideOffsetY),
        CompositionAnchor.BottomLeft => (CenterX - SideOffsetX, CenterY + SideOffsetY),
        CompositionAnchor.Bottom => (CenterX, CenterY + SideOffsetY),
        CompositionAnchor.BottomRight => (CenterX + SideOffsetX, CenterY + SideOffsetY),
        _ => (CenterX, CenterY),
    };

    /// <summary>
    /// Das Wire-Rechteck fuer einen Zielpunkt: der Marker liegt so um den Punkt, dass seine Mitte auf
    /// dem Punkt sitzt, und ist so geklemmt, dass er im Bild bleibt. Felder 2/3 des Befehls sind die
    /// linke/obere Kante des Markers - der Zielpunkt selbst steht nirgends im Befehl, deshalb passiert
    /// diese Umrechnung an genau einer Stelle.
    /// </summary>
    public static (double X, double Y, double W, double H) Rect(
        double pointX, double pointY, double width = MarkerWidth, double height = MarkerHeight)
    {
        if (!double.IsFinite(width) || width <= 0) width = MarkerWidth;
        if (!double.IsFinite(height) || height <= 0) height = MarkerHeight;
        width = Math.Clamp(width, 0.01, 1.0);
        height = Math.Clamp(height, 0.01, 1.0);

        double x = Math.Clamp(pointX - width / 2, 0, 1 - width);
        double y = Math.Clamp(pointY - height / 2, 0, 1 - height);
        return (x, y, width, height);
    }

    /// <summary>
    /// Welcher der neun Anker einem Zielpunkt am naechsten liegt - oder <c>null</c>, wenn keiner in
    /// Reichweite ist (dann ist es eine freie Feinjustage und kein Knopf leuchtet).
    /// </summary>
    public static CompositionAnchor? Nearest(double pointX, double pointY)
    {
        CompositionAnchor? best = null;
        double bestDistance = double.MaxValue;
        foreach (var anchor in All)
        {
            var (ax, ay) = AnchorPoint(anchor);
            double distance = Math.Sqrt((ax - pointX) * (ax - pointX) + (ay - pointY) * (ay - pointY));
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = anchor;
            }
        }
        return bestDistance <= AnchorTolerance ? best : null;
    }

    /// <summary>Kurztext fuer Log und Statuszeile, z. B. <c>Left (Punkt x 27 %, y 45 %)</c>.</summary>
    public static string Describe(double pointX, double pointY)
    {
        string name = Nearest(pointX, pointY)?.ToString() ?? "frei";
        return string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"{name} (Punkt x {pointX * 100:0.#} %, y {pointY * 100:0.#} %)");
    }
}
