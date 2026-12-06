using LunaBridge.Core.Patrol;
using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Punkt 7, zweite Haelfte: der Kompositions-Versatz beim Deep Tracking. Geprueft wird die Rechnung
/// — Richtung, Toleranz, Drosselung, Spiegelung. Was die Kamera daraus macht, steht im Handbuch unter
/// „Stand der Pruefung": die Kamera regelt gleichzeitig selbst gegen, der erreichte Versatz ist nur
/// an der echten Kamera mit einer echten Person messbar.
/// </summary>
public class TrackingOffsetTests
{
    private static TrackingOffsetSettings Einstellen(
        double x = 0, double y = 0, double deadband = TrackingOffsetSettings.DefaultDeadband)
        => new() { X = x, Y = y, Deadband = deadband };

    /// <summary>Ein Schritt von 100 ms — bei 4 Grad/s darf er hoechstens 0,4 Grad gross sein.</summary>
    private static TrackingNudge Schritt(
        TrackingBox box, TrackingOffsetSettings settings, ImageTransform transform = default)
        => TrackingOffset.Step(box, settings, transform, TimeSpan.FromSeconds(0.1));

    [Fact]
    public void PersonAmZielpunktBewegtNichts()
    {
        // Rechteck in der Mitte: 40 % breit, also Mitte 0,5.
        var nudge = Schritt(new TrackingBox(0.3, 0.3, 0.4, 0.4), Einstellen());

        Assert.True(nudge.InDeadband);
        Assert.Equal(0, nudge.YawDelta, 6);
        Assert.Equal(0, nudge.PitchDelta, 6);
        Assert.Equal(0, nudge.ErrorX, 6);
        Assert.Equal(0, nudge.ErrorY, 6);
    }

    [Fact]
    public void OhneVersatzWirdDieBildmitteGehalten()
    {
        // Person rechts der Mitte, kein Versatz gewuenscht: sie muss nach links.
        var nudge = Schritt(new TrackingBox(0.6, 0.3, 0.2, 0.4), Einstellen());

        Assert.False(nudge.InDeadband);
        Assert.True(nudge.ErrorX < 0, "Person zu weit rechts => Fehler negativ");
        Assert.True(nudge.YawDelta > 0, "nach links schwenken => positiver Yaw");
    }

    [Fact]
    public void DerVersatzSchiebtDenZielpunktNachRechts()
    {
        // Person genau in der Mitte, Versatz 0,15 nach rechts: sie ist noch nicht rechts genug.
        var nudge = Schritt(new TrackingBox(0.4, 0.3, 0.2, 0.4), Einstellen(x: 0.15));

        Assert.True(nudge.ErrorX > 0, "Zielpunkt liegt rechts der Person");
        Assert.True(nudge.YawDelta < 0, "Person nach rechts bringen heisst Blick nach links");
    }

    [Fact]
    public void DerVersatzSchiebtDenZielpunktNachUnten()
    {
        // Y positiv ist in Bildkoordinaten unten: der Zielpunkt liegt unter der Person.
        var nudge = Schritt(new TrackingBox(0.4, 0.3, 0.2, 0.4), Einstellen(y: 0.15));

        Assert.True(nudge.ErrorY > 0, "Zielpunkt liegt unter der Person");
        Assert.True(nudge.PitchDelta > 0, "Person nach unten bringen heisst Blick heben");
    }

    [Fact]
    public void InnerhalbDerToleranzWirdNichtNachgefuehrt()
    {
        // 1 % daneben, Toleranz 2 %: kein Nachfuehren.
        var nudge = Schritt(new TrackingBox(0.485, 0.3, 0.01, 0.4), Einstellen(x: 0.0));

        Assert.True(nudge.InDeadband);
        Assert.Equal(0, nudge.YawDelta, 6);
    }

    [Fact]
    public void EinKleinerFehlerWirdGenauUmgerechnet()
    {
        var nudge = Schritt(
            new TrackingBox(0.495, 0.3, 0.01, 0.4),
            Einstellen(x: 0.005, deadband: 0.001));

        // Fehler 0,005 Bildanteile zu 40 Grad je Bildbreite = 0,2 Grad — unter der Drossel von 0,4.
        Assert.Equal(-0.2, nudge.YawDelta, 6);
        Assert.Equal(0.005, nudge.ErrorX, 6);
    }

    [Fact]
    public void EinGrosserFehlerWirdGedrosselt()
    {
        var nudge = Schritt(new TrackingBox(0.4, 0.3, 0.2, 0.4), Einstellen(x: 0.45));

        // 0,45 * 40 = 18 Grad waeren ein Sprung; erlaubt sind in 100 ms nur 0,4.
        Assert.Equal(-0.4, nudge.YawDelta, 6);
        Assert.Equal(0.45, nudge.ErrorX, 6);
    }

    [Fact]
    public void OhneZeitWirdNichtBewegtAberDerFehlerBleibtSichtbar()
    {
        var nudge = TrackingOffset.Step(
            new TrackingBox(0.4, 0.3, 0.2, 0.4), Einstellen(x: 0.15), ImageTransform.None, TimeSpan.Zero);

        Assert.Equal(0, nudge.YawDelta, 6);
        Assert.False(nudge.InDeadband);
        Assert.Equal(0.15, nudge.ErrorX, 6);
    }

    [Fact]
    public void AmGespiegeltenBildDrehtDerVersatzMit()
    {
        var box = new TrackingBox(0.4, 0.3, 0.2, 0.4);   // Mitte 0,5
        var gerade = Schritt(box, Einstellen(x: 0.15), ImageTransform.None);
        var gespiegelt = Schritt(box, Einstellen(x: 0.15), new ImageTransform(false, true));

        // Der Bediener will seinen Versatz rechts sehen — am gespiegelten Bild ist das die andere
        // Kameraseite, also dreht das Vorzeichen.
        Assert.Equal(Math.Sign(gerade.YawDelta), -Math.Sign(gespiegelt.YawDelta));
        Assert.Equal(0, gerade.PitchDelta, 6);
        Assert.Equal(0, gespiegelt.PitchDelta, 6);
    }

    [Fact]
    public void AmUeberkopfBildDrehenBeideAchsenMit()
    {
        var box = new TrackingBox(0.4, 0.3, 0.2, 0.4);
        var gerade = Schritt(box, Einstellen(x: 0.15, y: 0.10), ImageTransform.None);
        var ueberkopf = Schritt(box, Einstellen(x: 0.15, y: 0.10), new ImageTransform(true, false));

        Assert.Equal(Math.Sign(gerade.YawDelta), -Math.Sign(ueberkopf.YawDelta));
        Assert.Equal(Math.Sign(gerade.PitchDelta), -Math.Sign(ueberkopf.PitchDelta));
    }

    [Fact]
    public void ZuGrosserVersatzWirdGeklammert()
    {
        var settings = Einstellen(x: 0.9, y: -0.9).Normalized();

        Assert.Equal(TrackingOffsetSettings.MaxOffset, settings.X, 6);
        Assert.Equal(-TrackingOffsetSettings.MaxOffset, settings.Y, 6);
    }

    [Fact]
    public void UnbrauchbareZahlenWerdenZuVorgabewerten()
    {
        var settings = new TrackingOffsetSettings
        {
            X = double.NaN,
            Y = double.NegativeInfinity,
            DegreesPerUnit = 0,
            MaxRateDegPerSec = double.NaN,
            Deadband = -1,
        }.Normalized();

        Assert.Equal(0, settings.X, 6);
        Assert.Equal(0, settings.Y, 6);
        Assert.Equal(TrackingOffsetSettings.DefaultDegreesPerUnit, settings.DegreesPerUnit, 6);
        Assert.Equal(TrackingOffsetSettings.DefaultMaxRateDegPerSec, settings.MaxRateDegPerSec, 6);
        Assert.Equal(0, settings.Deadband, 6);
    }

    [Fact]
    public void RechterWinkelAmRandBleibtImBild()
    {
        // Die aeuszerste Einstellung darf die Person nicht aus dem Bild schieben: 0,45 Bildanteile
        // neben der Mitte heisst 0,95 beziehungsweise 0,05 — noch im Bild.
        Assert.True(0.5 + TrackingOffsetSettings.MaxOffset < 1.0);
        Assert.True(0.5 - TrackingOffsetSettings.MaxOffset > 0.0);
    }

    [Fact]
    public void OhneVersatzIstDerWertNull()
    {
        Assert.True(Einstellen().IsZero);
        Assert.False(Einstellen(x: 0.01).IsZero);
    }

    [Fact]
    public void DieStatuszeileZeigtDenVersatzMitVorzeichen()
    {
        // Bewusst invariant formatiert: eine technische Ablesung darf nicht davon abhaengen, auf
        // welchem Rechner sie gedruckt wird.
        var text = Einstellen(x: 0.15, y: -0.05).Describe();

        Assert.Contains("+0.15", text);
        Assert.Contains("-0.05", text);
    }
}
