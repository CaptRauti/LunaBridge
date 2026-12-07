using LunaBridge.Core.Patrol;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Punkt 7, zweite Haelfte: die Bildkomposition beim Deep Tracking.
/// </summary>
/// <remarks>
/// <para>
/// Geprueft wird die <b>Rechnung</b>: an welcher Stelle das Rechteck liegt, das wir der Kamera als
/// Komposition geben, und ob die neun festen Positionen das treffen, was auf ihren Knoepfen steht.
/// </para>
/// <para>
/// <b>Was hier absichtlich nicht geprueft wird:</b> ob die Kamera die Stelle haelt. Das kann kein
/// Test dieser Welt zeigen — es haengt an der Kamera und ist nur an ihr mit einer echten Person
/// messbar. Ein Test, der das „bestaetigt", waere eine Behauptung: der alte, nachgeregelte Ansatz
/// bestand seine Rechentests ebenfalls und wackelte am Geraet trotzdem (Rueckmeldung Stefan,
/// 07.12.2026).
/// </para>
/// </remarks>
public class TrackingOffsetTests
{
    private static TrackingOffsetSettings Einstellen(
        double x = 0, double y = 0, double deadband = TrackingOffsetSettings.DefaultDeadband)
        => new() { X = x, Y = y, Deadband = deadband };

    /// <summary>Der Zielpunkt, der gesendet wird — die Mitte des Markers auf der Leitung.</summary>
    private static (double PointX, double PointY) Stelle(
        TrackingOffsetSettings settings, ImageTransform display = default)
    {
        var (x, y, w, h) = TrackingOffset.Composition(settings, display);
        return (x + w / 2, y + h / 2);
    }

    // ----------------------------------------------------------------- Versatz als Bildstelle

    [Fact]
    public void OhneVersatzWirdDieMitteDerAppPositionenGehalten()
    {
        // Nicht 0.5: die neun Positionen der App liegen um 0.470 / 0.447 (gemessen, siehe
        // TrackingComposition) - dort liegt auch die unverschobene Stelle.
        var (x, y) = Stelle(Einstellen());
        Assert.Equal(0.470, x, 9);
        Assert.Equal(0.447, y, 9);
    }

    [Fact]
    public void VersatzNachRechtsSchiebtDiePersonNachRechts()
    {
        // Der Bediener stellt X positiv — die Person sitzt dann rechts der Mitte, damit links Platz
        // fuer eine Bauchbinde bleibt.
        var (x, _) = Stelle(Einstellen(x: 0.15));
        Assert.Equal(0.62, x, 9);
    }

    [Fact]
    public void VersatzNachUntenSchiebtDiePersonNachUnten()
    {
        // X und Y in Bildkoordinaten: positiv ist nach rechts und nach UNTEN.
        var (_, y) = Stelle(Einstellen(y: 0.12));
        Assert.Equal(0.567, y, 9);
    }

    [Fact]
    public void DieAchsenBewegenSichUnabhaengig()
    {
        var (x, y) = Stelle(Einstellen(x: 0.15, y: -0.12));
        Assert.Equal(0.62, x, 9);
        Assert.Equal(0.327, y, 9);
    }

    [Fact]
    public void DieGroesseImBefehlIstDerMarkerDerApp()
    {
        // Die Kamera bewegt sich mit der Personengroesse im Befehl ueberhaupt nicht (am Geraet
        // gemessen, 07.12.2026); der Befehl traegt deshalb immer den Marker der App.
        var (_, _, w, h) = TrackingOffset.Composition(Einstellen(), default);
        Assert.Equal(0.0591, w, 9);
        Assert.Equal(0.1051, h, 9);
    }

    [Fact]
    public void DerMarkerLiegtMitSeinerMitteAufDemZielpunkt()
    {
        // Felder 2/3 des Befehls sind die linke/obere Kante des Markers. Der Zielpunkt selbst steht
        // nirgends im Befehl - er ist die Mitte dieses Rechtecks.
        var (x, y, w, h) = TrackingComposition.Rect(0.267, 0.224);
        Assert.Equal(0.267 - w / 2, x, 9);
        Assert.Equal(0.224 - h / 2, y, 9);
        Assert.Equal(0.267, x + w / 2, 9);
        Assert.Equal(0.224, y + h / 2, 9);
    }

    [Fact]
    public void AmRandBleibtDasRechteckImBild()
    {
        // Versatz bis an den Anschlag: keine Kante darf aus dem Bild rutschen, sonst liegt das
        // Suchfenster ausserhalb und die Kamera sucht ins Leere.
        var (x, _, w, _) = TrackingOffset.Composition(Einstellen(x: -0.45), default);
        Assert.Equal(0, x, 9);
        Assert.Equal(0.0591, w, 9);

        var (rx, _, _, _) = TrackingOffset.Composition(Einstellen(x: 0.45), default);
        Assert.InRange(rx, 0, 1 - 0.0591);
    }

    [Fact]
    public void UnbrauchbareWerteWerdenZuVorgabewerten()
    {
        var settings = Einstellen(x: double.NaN, y: double.PositiveInfinity, deadband: -1).Normalized();
        Assert.Equal(0, settings.X, 9);
        Assert.Equal(0, settings.Y, 9);
        Assert.Equal(0, settings.Deadband, 9);
    }

    [Fact]
    public void ZuGrosserVersatzWirdGeklammert()
    {
        var settings = Einstellen(x: 3, y: -3).Normalized();
        Assert.Equal(TrackingOffsetSettings.MaxOffset, settings.X, 9);
        Assert.Equal(-TrackingOffsetSettings.MaxOffset, settings.Y, 9);
    }

    // ----------------------------------------------------------------- Spiegelung / Drehung

    [Fact]
    public void GespiegeltesBildDrehtDieRichtungUm()
    {
        // Der Bediener meint sein Bild. Laeuft es gespiegelt, muss „rechts" fuer ihn auch rechts im
        // gespiegelten Bild sein — sonst wandert die Person auf die verkehrte Seite.
        var gerade = Stelle(Einstellen(x: 0.15));
        var gespiegelt = Stelle(Einstellen(x: 0.15), new ImageTransform(Flip180: false, Mirror: true));
        Assert.Equal(0.62, gerade.PointX, 9);
        Assert.Equal(0.38, gespiegelt.PointX, 9);   // Spiegelung heisst 1 - x, nicht eine andere Mitte
        Assert.Equal(0.447, gespiegelt.PointY, 9);
    }

    [Fact]
    public void KopfstehendesBildDrehtWaagerechtUndSenkrechtUm()
    {
        var stelle = Stelle(Einstellen(x: 0.15, y: 0.12), new ImageTransform(Flip180: true, Mirror: false));
        Assert.Equal(0.38, stelle.PointX, 9);
        Assert.Equal(0.433, stelle.PointY, 9);
    }

    // ------------------------------------------------------------- die neun festen Positionen

    [Fact]
    public void DieNeunPositionenSindAlleVerschieden()
        => Assert.Equal(9, TrackingComposition.All.Distinct().Count());

    [Fact]
    public void DieNeunPositionenStehenInDerReihenfolgeIhrerKnoepfe()
    {
        // 3x3, zeilenweise — sonst zeigt ein Knopf auf eine andere Stelle, als auf ihm steht.
        Assert.Equal(
            new[]
            {
                CompositionAnchor.TopLeft, CompositionAnchor.Top, CompositionAnchor.TopRight,
                CompositionAnchor.Left, CompositionAnchor.Center, CompositionAnchor.Right,
                CompositionAnchor.BottomLeft, CompositionAnchor.Bottom, CompositionAnchor.BottomRight,
            },
            TrackingComposition.All);
    }

    [Fact]
    public void DieNeunPositionenSindDieDerApp()
    {
        // Die Zahlen aus dem App-Mitschnitt (fw 1.1.15, Take 19): x 0.267 / 0.470 / 0.674,
        // y 0.224 / 0.447 / 0.671. Wer diese Werte aendert, aendert die Positionen, die der Bediener
        // aus der App kennt - nicht die Rechnung. Verglichen wird je Achse, nicht als Tupel: die
        // Tupel-Gleichheit vergleicht die letzten Bits, und 0.470 - 0.203 ist nicht bitgleich 0.267.
        AssertAnchorPoint(CompositionAnchor.Center, 0.470, 0.447);
        AssertAnchorPoint(CompositionAnchor.Left, 0.267, 0.447);
        AssertAnchorPoint(CompositionAnchor.Right, 0.673, 0.447);
        AssertAnchorPoint(CompositionAnchor.Top, 0.470, 0.223);
        AssertAnchorPoint(CompositionAnchor.Bottom, 0.470, 0.671);
        AssertAnchorPoint(CompositionAnchor.TopLeft, 0.267, 0.223);
        AssertAnchorPoint(CompositionAnchor.TopRight, 0.673, 0.223);
        AssertAnchorPoint(CompositionAnchor.BottomLeft, 0.267, 0.671);
        AssertAnchorPoint(CompositionAnchor.BottomRight, 0.673, 0.671);
    }

    private static void AssertAnchorPoint(CompositionAnchor anchor, double x, double y)
    {
        var (ax, ay) = TrackingComposition.AnchorPoint(anchor);
        Assert.Equal(x, ax, 9);
        Assert.Equal(y, ay, 9);
    }

    [Fact]
    public void DieNeunPositionenLiegenImBild()
    {
        foreach (var anchor in TrackingComposition.All)
        {
            var (x, y) = TrackingComposition.AnchorPoint(anchor);
            Assert.InRange(x, 0, 1);
            Assert.InRange(y, 0, 1);
        }
    }

    [Fact]
    public void JedePositionFindetSichSelbstWieder()
    {
        // Der Anker, auf dem die Komposition steht, wird aus dem Zielpunkt zurueckgerechnet (fuer das
        // Hervorheben des Knopfes). Hin und zurueck muss denselben Anker ergeben.
        foreach (var anchor in TrackingComposition.All)
        {
            var (x, y) = TrackingComposition.AnchorPoint(anchor);
            Assert.Equal(anchor, TrackingComposition.Nearest(x, y));
        }
    }

    [Fact]
    public void FreieFeinjustageTrifftKeinenKnopf()
    {
        // Zwischen den Ankern soll kein Knopf hervorgehoben sein — dort ist es eben keine feste
        // Position, sondern eine eigene Komposition.
        Assert.Null(TrackingComposition.Nearest(
            TrackingComposition.CenterX + 0.09, TrackingComposition.CenterY + 0.09));
    }

    [Fact]
    public void DerKnopfSetztDieselbeStelleWieDieRechnung()
    {
        // Der Anker-Knopf stellt nur die Regler; gesendet wird aus derselben Rechnung wie die freie
        // Feinjustage. Beide Wege muessen deshalb dieselbe Stelle ergeben — sonst gaebe es zwei Wege
        // zur Kamera, die sich unterscheiden koennen.
        foreach (var anchor in TrackingComposition.All)
        {
            var (px, py) = TrackingComposition.AnchorPoint(anchor);
            var wieDerKnopf = Stelle(Einstellen(
                x: px - TrackingComposition.CenterX, y: py - TrackingComposition.CenterY));
            Assert.Equal(px, wieDerKnopf.PointX, 9);
            Assert.Equal(py, wieDerKnopf.PointY, 9);
        }
    }

    [Fact]
    public void AussenliegendePositionBleibtImBild()
    {
        // Unten rechts ist die aeusserste Stelle. Der Marker darf trotzdem nicht ueber den Rand.
        var (x, y) = TrackingComposition.AnchorPoint(CompositionAnchor.BottomRight);
        var (rx, ry, rw, rh) = TrackingComposition.Rect(x, y);
        Assert.Equal(0.673, x, 9);
        Assert.Equal(0.671, y, 9);
        Assert.InRange(rx, 0, 1 - rw);
        Assert.InRange(ry, 0, 1 - rh);
    }

    [Fact]
    public void DieToleranzLiegtUnterDemKleinstenAnkerAbstand()
    {
        // Sonst wuerden zwei Anker als „dieselbe Stelle" gelten und der hervorgehobene Knopf waere
        // mehrdeutig.
        Assert.True(TrackingComposition.AnchorTolerance < TrackingComposition.SideOffsetY);
        Assert.True(TrackingComposition.AnchorTolerance < TrackingComposition.SideOffsetX);
    }

    // ------------------------------------------------------------------------------ Zustand

    [Fact]
    public void OhneVersatzIstDieEinstellungNullUndVorgabe()
    {
        Assert.True(Einstellen().IsZero);
        Assert.True(Einstellen().IsDefault);
        Assert.False(Einstellen(x: 0.1).IsZero);
        Assert.False(Einstellen(x: 0.1).IsDefault);
    }

    [Fact]
    public void DieStatuszeileZeigtBeideAchsenInvariant()
    {
        // Bewusst invariant formatiert: eine technische Ablesung darf nicht davon abhaengen, auf
        // welchem Rechner sie gedruckt wird.
        Assert.Equal("X +0.15 / Y -0.05", Einstellen(x: 0.15, y: -0.05).Describe());
        Assert.Equal("X 0 / Y 0", Einstellen().Describe());
    }
}
