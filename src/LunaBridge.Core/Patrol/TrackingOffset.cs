using LunaBridge.Core.Video;

namespace LunaBridge.Core.Patrol;

/// <summary>
/// Wo im Bild die verfolgte Person sitzen soll — als Versatz aus der Bildmitte.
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

    /// <summary>Vorgabe: wie viele Grad die Kamera fuer eine volle Bildbreite dreht (mittleres Objektiv).</summary>
    public const double DefaultDegreesPerUnit = 40.0;

    /// <summary>Vorgabe: hoechste Nachfuehr-Geschwindigkeit des Versatzes.</summary>
    public const double DefaultMaxRateDegPerSec = 4.0;

    /// <summary>Vorgabe: Toleranz, ab der nicht mehr nachgefuehrt wird (Bildanteile).</summary>
    public const double DefaultDeadband = 0.02;

    /// <summary>
    /// Wie weit der Nachfuehr-Versatz hoechstens laufen darf (Grad, je Achse, ab der Grundstellung).
    /// Eine Kamera, deren eigener Regler den Fehler nicht abbaut, treibt den Kopf sonst Schritt fuer
    /// Schritt bis an den Anschlag: der Versatz ist eine Komposition, keine Dauerfahrt.
    /// </summary>
    public const double MaxHoldDegrees = 20.0;

    /// <summary>Versatz nach rechts (Bildanteile; positiv = rechts, wie der Bediener es sieht).</summary>
    public double X { get; set; }

    /// <summary>Versatz nach UNTEN (Bildanteile; positiv = unten, siehe Vorzeichen oben).</summary>
    public double Y { get; set; }

    /// <summary>
    /// Wie viele Grad Schwenk eine volle Bildbreite entsprechen. Haengt am Objektiv; der Wert ist
    /// eine Schaetzung, bis die Bildkomposition an der echten Kamera nachgemessen ist (siehe
    /// Handbuch, Stand der Pruefung).
    /// </summary>
    public double DegreesPerUnit { get; set; } = DefaultDegreesPerUnit;

    /// <summary>Hoechste Geschwindigkeit, mit der der Versatz nachgefuehrt wird.</summary>
    public double MaxRateDegPerSec { get; set; } = DefaultMaxRateDegPerSec;

    /// <summary>Toleranz um den Zielpunkt, in der nicht nachgefuehrt wird.</summary>
    public double Deadband { get; set; } = DefaultDeadband;

    /// <summary>Wahr, wenn gar kein Versatz gewuenscht ist — dann bleibt alles in der Bildmitte.</summary>
    public bool IsZero => Math.Abs(X) < 1e-9 && Math.Abs(Y) < 1e-9;

    /// <summary>Wahr, wenn alles auf Vorgabe steht; solche Eintraege werden nicht gespeichert.</summary>
    public bool IsDefault =>
        IsZero &&
        Math.Abs(DegreesPerUnit - DefaultDegreesPerUnit) < 1e-9 &&
        Math.Abs(MaxRateDegPerSec - DefaultMaxRateDegPerSec) < 1e-9 &&
        Math.Abs(Deadband - DefaultDeadband) < 1e-9;

    /// <summary>Geklammerte Werte; unbrauchbare Zahlen werden zu Vorgabewerten.</summary>
    public TrackingOffsetSettings Normalized() => new()
    {
        X = ClampFinite(X, -MaxOffset, MaxOffset, 0),
        Y = ClampFinite(Y, -MaxOffset, MaxOffset, 0),
        // Eine Bildbreite, die 0 Grad entspricht, ist keine Einstellung, sondern ein fehlender Wert:
        // dann lieber die Vorgabe als ein Versatz, der nie greift.
        DegreesPerUnit = DegreesPerUnit > 0 && double.IsFinite(DegreesPerUnit)
            ? Math.Clamp(DegreesPerUnit, 1, 180)
            : DefaultDegreesPerUnit,
        MaxRateDegPerSec = ClampFinite(MaxRateDegPerSec, 0, 60, DefaultMaxRateDegPerSec),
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

/// <summary>Ein Nachfuehr-Schritt fuer den Gimbal, in Grad auf der Leitung.</summary>
/// <param name="YawDelta">Zusaetzlicher Gierwinkel (positiv = nach rechts schwenken).</param>
/// <param name="PitchDelta">Zusaetzlicher Nickwinkel (positiv = nach oben neigen).</param>
/// <param name="ErrorX">Verbleibender Fehler in Bildanteilen, positiv = Person ist zu weit links.</param>
/// <param name="ErrorY">Verbleibender Fehler, positiv = Person ist zu weit oben.</param>
/// <param name="InDeadband">Wahr, wenn der Fehler innerhalb der Toleranz liegt.</param>
public sealed record TrackingNudge(double YawDelta, double PitchDelta, double ErrorX, double ErrorY, bool InDeadband);

/// <summary>
/// Der Kompositions-Versatz fuer das Deep Tracking: die Kamera zentriert die verfolgte Person von
/// sich aus; dieser Baustein schiebt den Zielpunkt so, dass die Person bildkompositorisch sauber
/// steht (Drittel-Regel, Kopfraum).
/// </summary>
/// <remarks>
/// <para>
/// Das ist eine Rueckfuehrung auf der PC-Seite, keine Kameraeinstellung: die Kamera hat kein Feld
/// fuer einen Bildversatz (siehe <c>LunaTracking</c> — der Zielpunkt steckt in einem Rechteck, nicht
/// in einem Versatz). Der Baustein rechnet aus dem gemeldeten Rechteck, wohin die Kamera
/// nachfuehren muss, gedrosselt auf <see cref="TrackingOffsetSettings.MaxRateDegPerSec"/>, damit ein
/// grosser Fehler nicht als Sprung am Bild ankommt.
/// </para>
/// <para>
/// Die Kamera regelt gleichzeitig selbst gegen. Der erreichte Versatz ist deshalb das Ergebnis
/// beider Regelkreise und NICHT vorhersagbar — er muss an der echten Kamera mit einer echten Person
/// nachgemessen werden. Geprueft ist hier die Rechnung: Richtung, Toleranz, Drosselung.
/// </para>
/// </remarks>
public static class TrackingOffset
{
    /// <summary>
    /// Ein Nachfuehr-Schritt.
    /// </summary>
    /// <param name="box">Wo die Kamera die Person gerade sieht.</param>
    /// <param name="settings">Gewuenschter Versatz und Drosselung.</param>
    /// <param name="display">Anzeige-Abbildung — dreht den Versatz mit, wenn das Bild gespiegelt oder gedreht laeuft.</param>
    /// <param name="elapsed">Zeit seit dem letzten Schritt; begrenzt mit der Hoechstgeschwindigkeit.</param>
    public static TrackingNudge Step(
        TrackingBox box, TrackingOffsetSettings settings, ImageTransform display, TimeSpan elapsed)
    {
        var s = settings.Normalized();

        // Der Bediener meint sein Bild. Laeuft das Bild gespiegelt oder auf dem Kopf, ist seine
        // rechte Seite die linke der Kamera — der Versatz wird mitgedreht, damit die Komposition
        // die bleibt, die er eingestellt hat. Dieselben Vorzeichen wie die Bedienachsen: es gibt
        // genau eine Stelle im Programm, die „Bediener sieht" in „Kamera" uebersetzt.
        var (xSign, ySign) = display.OperatorSigns;

        var desiredX = 0.5 + xSign * s.X;
        var desiredY = 0.5 + ySign * s.Y;

        // Fehler positiv heisst: die Person ist im Kamerabild noch nicht weit genug rechts bzw.
        // unten. Beides in Bildkoordinaten (Y nach unten).
        var errorX = desiredX - box.CenterX;
        var errorY = desiredY - box.CenterY;

        if (Math.Abs(errorX) <= s.Deadband && Math.Abs(errorY) <= s.Deadband)
        {
            return new TrackingNudge(0, 0, errorX, errorY, InDeadband: true);
        }

        var dt = elapsed.TotalSeconds;
        if (!double.IsFinite(dt) || dt <= 0) dt = 0;
        var maxStep = s.MaxRateDegPerSec * dt;

        // Ein positiver Yaw dreht den Blick nach rechts — die Person im Bild wandert dadurch nach
        // LINKS. Um sie nach rechts zu bringen, muss der Blick nach links: deshalb das Minus.
        // Ein positiver Pitch hebt den Blick, die Person wandert im Bild nach unten — passt zum
        // Vorzeichen von errorY und bleibt deshalb positiv. Beide Vorzeichenannahmen stehen im
        // Handbuch unter „Stand der Pruefung": sie folgen dem ueblichen Luna-Protokoll, sind an
        // einer echten Person aber noch nicht nachgemessen.
        var yawDelta = Limit(-errorX * s.DegreesPerUnit, maxStep);
        var pitchDelta = Limit(errorY * s.DegreesPerUnit, maxStep);

        return new TrackingNudge(yawDelta, pitchDelta, errorX, errorY, InDeadband: false);
    }

    private static double Limit(double value, double max)
        => Math.Clamp(value, -Math.Abs(max), Math.Abs(max));
}
