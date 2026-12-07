using LunaBridge.Core.Patrol;
using LunaBridge.Core.Presets;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Punkt 7, erste Haelfte: die Pendelfahrt als Zustandsmaschine. Geprueft wird die Rechnung, nicht
/// ein Timer — deshalb laufen die Tests mit gesetzten Zeitschritten und nicht mit <c>Task.Delay</c>.
/// Ein Test, der auf die Uhr wartet, ist entweder langsam oder unzuverlaessig.
/// </summary>
/// <remarks>
/// <para>
/// Ein Abschnitt hat seit dem Umbau einen <b>Anlauf und Auslauf</b> (Trapez): die Geschwindigkeit
/// steigt in <see cref="PatrolSettings.RampSeconds"/> von 0 auf die eingestellte und faellt am Ende
/// wieder auf 0. Eine Fahrt, die mit voller Geschwindigkeit anfaengt und aufhoert, ruckt an beiden
/// Enden — der Kopf hat Masse. Daraus folgt: die Fahrzeit ist <b>reine Fahrzeit plus Rampe</b>, und
/// die eingestellte Geschwindigkeit ist eine Hoechstgeschwindigkeit.
/// </para>
/// <para>
/// <b>Warum hier keine Geschwindigkeit ueber 6,8 Grad je Sekunde steht.</b> Der Stick ist das
/// Tempolimit des Geraets (<see cref="LunaGimbal.StickRange"/> mal
/// <see cref="LunaGimbal.StickDegPerSecPerUnit"/>). Eine Einstellung darueber wird geklammert, und
/// dann stimmten die Fahrzeiten dieser Tests nicht mehr — frueher stand hier 10 und 7, und genau
/// daran sind sie beim Umbau gescheitert. Die Zahlen sind jetzt fahrbar gewaehlt.
/// </para>
/// <para>
/// <b>Was hier nicht geprueft wird:</b> ob die Fahrt am Geraet fluessig aussieht. Das haengt an Kopf,
/// Paketabstand und Kamera und ist nur dort messbar.
/// </para>
/// </remarks>
public class PatrolRunnerTests
{
    /// <summary>Die Fahrzeit, die dieses Modell aus einer Strecke rechnet — Nachrechnung zum Test.</summary>
    private static double ErwarteteFahrzeit(double strecke, double speed, double ramp)
        => strecke / speed + Math.Min(ramp, strecke / speed);

    private static PtzPreset At(string name, double yaw, double pitch = 0) => new(name, yaw, pitch);

    private static PatrolRunner Runner(
        double yawA = 0, double yawB = 12, double speed = 6, double dwell = 2, int slotA = 1, int slotB = 2,
        double ramp = PatrolSettings.DefaultRampSeconds)
        => new(At("A", yawA), At("B", yawB), new PatrolSettings
        {
            SlotA = slotA,
            SlotB = slotB,
            SpeedDegPerSec = speed,
            DwellSeconds = dwell,
            RampSeconds = ramp,
        });

    [Fact]
    public void StartStehtAmErstenEndpunktUndFaehrtZumZweiten()
    {
        var patrol = Runner();

        Assert.Equal(PatrolPhase.Travelling, patrol.Phase);
        Assert.Equal(0, patrol.Yaw);
        Assert.Equal(2, patrol.TargetSlot);
        Assert.False(patrol.IsDegenerate);

        // 12 Grad bei 6 Grad/s sind zwei Sekunden Fahrt, dazu die halbe Sekunde Anlauf.
        Assert.Equal(12.0, patrol.DistanceDeg, 6);
        Assert.Equal(0.5, patrol.RampSeconds, 6);
        Assert.Equal(2.5, patrol.TravelSeconds, 6);
    }

    [Fact]
    public void BeiHalberFahrzeitIstDerHalbeWeg()
    {
        // Ein Trapez ist symmetrisch: Anlauf und Auslauf heben sich zeitlich auf, also liegt zur
        // halben Fahrzeit auch der halbe Weg. Zur halben REINEN Fahrzeit liegt er nicht in der Mitte
        // — das war das alte, gleichmaessige Modell.
        var patrol = Runner();

        var step = patrol.Advance(TimeSpan.FromSeconds(1.25));

        Assert.Equal(6.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Travelling, step.Phase);
        Assert.False(step.ReachedEnd);
    }

    [Fact]
    public void AmEndpunktBeginntDerHalt()
    {
        var patrol = Runner();

        var step = patrol.Advance(TimeSpan.FromSeconds(2.5));

        Assert.Equal(12.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Dwelling, step.Phase);
        Assert.True(step.ReachedEnd);
        Assert.Equal(2, step.TargetSlot);
        // Am Endpunkt steht der Kopf: eine Drehrate waere dort ein Befehl zum Weiterfahren.
        Assert.Equal(0, step.YawRate, 9);
    }

    [Fact]
    public void DerEndpunktWirdGenauGetroffen()
    {
        // Das Profil wird geschlossen gerechnet, nicht aus Zeitschritten summiert. Sonst stuende die
        // Kamera am Ende ein paar Hundertstel daneben, und der Stick muesste nachholen — genau das
        // Nachregeln, das hier weg soll. Ein krummer erster Schritt macht das sichtbar.
        var patrol = Runner(yawA: 0, yawB: 27.3, ramp: 0.4);

        var step = patrol.Advance(TimeSpan.FromMilliseconds(0.17));
        while (!step.ReachedEnd) step = patrol.Advance(TimeSpan.FromMilliseconds(37));

        Assert.Equal(27.3, step.Yaw, 9);
        Assert.Equal(0, step.YawRate, 9);
    }

    [Fact]
    public void NachDemHaltGehtEsZurueck()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(2.5));            // am zweiten Endpunkt

        var step = patrol.Advance(TimeSpan.FromSeconds(2));   // Halt vorbei

        // Wenden heisst: der Abschnitt wechselt die Richtung, die Kamera steht weiter am Endpunkt
        // und faehrt von dort zurueck. Ein Sprung auf den anderen Winkel waere kein Schwenk.
        Assert.Equal(PatrolPhase.Travelling, step.Phase);
        Assert.Equal(12.0, step.Yaw, 6);
        Assert.Equal(1, step.TargetSlot);
        Assert.True(step.ReachedEnd);
    }

    [Fact]
    public void NachDemHaltGehtEsZurueckZumErstenWinkel()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(2.5));             // hin
        patrol.Advance(TimeSpan.FromSeconds(2));               // Halt
        var step = patrol.Advance(TimeSpan.FromSeconds(1.25)); // halbe Rueckfahrt

        Assert.Equal(6.0, step.Yaw, 6);
    }

    [Fact]
    public void EinVollerDurchlaufIstHinUndZurueckMitBeidenHalten()
    {
        var patrol = Runner(yawA: 0, yawB: 30, dwell: 2);

        // 30 Grad bei 6 Grad/s = 5 s Fahrt, dazu 0,5 s Rampe — je Abschnitt, also zweimal.
        Assert.Equal(5.5, patrol.TravelSeconds, 6);
        Assert.Equal(TimeSpan.FromSeconds(2 * (5.5 + 2)), patrol.CycleTime);
    }

    [Fact]
    public void KeinSchrittSpringtWeiterAlsDieGeschwindigkeitErlaubt()
    {
        const double speed = 6;
        var dt = TimeSpan.FromSeconds(0.04);
        var patrol = Runner(yawA: -20, yawB: 20, speed: speed, dwell: 1);
        var vorherYaw = patrol.Yaw;
        var vorherPitch = patrol.Pitch;
        var erlaubt = speed * dt.TotalSeconds + 1e-9;

        // Genug Schritte fuer mehrere volle Durchlaeufe in 40-ms-Schritten.
        for (int i = 0; i < 1200; i++)
        {
            var step = patrol.Advance(dt);
            var sprung = Math.Sqrt(Sq(step.Yaw - vorherYaw) + Sq(step.Pitch - vorherPitch));
            Assert.True(sprung <= erlaubt, $"Schritt {i} sprang {sprung:0.###} Grad, erlaubt {erlaubt:0.###}");
            vorherYaw = step.Yaw;
            vorherPitch = step.Pitch;
        }
    }

    [Fact]
    public void DerAnlaufFaengtBeiNullAnUndBeschleunigtLangsam()
    {
        // Das ist der eigentliche Zweck der Rampe: der erste Schritt darf nicht sofort die volle
        // Geschwindigkeit befehlen, sonst reisst der Kopf an.
        var patrol = Runner(yawA: 0, yawB: 60, speed: 6, ramp: 1);
        var dt = TimeSpan.FromSeconds(0.04);

        var erster = patrol.Advance(dt);
        Assert.True(erster.YawRate < 6 * 0.2, $"erste Rate {erster.YawRate:0.###} Grad/s ist kein Anlauf");

        // Nach der Rampe laeuft sie auf die eingestellte Geschwindigkeit — und bleibt dort.
        var spaeter = erster;
        for (double t = 0; t < 1.2; t += dt.TotalSeconds) spaeter = patrol.Advance(dt);
        Assert.Equal(6.0, spaeter.YawRate, 6);
    }

    [Fact]
    public void DieRampeWirdNieLaengerAlsDieFahrt()
    {
        // Ein kurzer Abschnitt darf nicht zur reinen Rampe werden: sonst kaeme er nie auf seine
        // Geschwindigkeit, und der naechste Halt faenge schon waehrend der Fahrt an.
        var patrol = Runner(yawA: 0, yawB: 0.6, speed: 6, ramp: 5);

        Assert.Equal(0.1, patrol.RampSeconds, 9);
        Assert.Equal(0.2, patrol.TravelSeconds, 9);
    }

    [Fact]
    public void OhneRampeFaehrtEsWieFrueher()
    {
        var patrol = Runner(yawA: 0, yawB: 6, speed: 6, ramp: 0);

        Assert.Equal(1.0, patrol.TravelSeconds, 9);
        Assert.Equal(3.0, patrol.Advance(TimeSpan.FromSeconds(0.5)).Yaw, 9);
    }

    [Fact]
    public void EinVerspaeteterTickVerkuerztDenNaechstenAbschnittNicht()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(2.5));            // am zweiten Endpunkt
        patrol.Advance(TimeSpan.FromSeconds(2.5));            // Halt plus 0,5 s zu spaet

        // Die halbe Sekunde Ueberschuss zaehlt fuer den Rueckweg: er steht nicht mehr am Endpunkt,
        // sondern ist schon unterwegs — und zwar zurueck, nicht weiter.
        Assert.Equal(PatrolPhase.Travelling, patrol.Phase);
        Assert.Equal(1, patrol.TargetSlot);
        Assert.InRange(patrol.Yaw, 0.01, 11.99);
    }

    [Fact]
    public void EinUeberschussGroesserAlsDerAbschnittStehtGleichAmZiel()
    {
        var patrol = Runner(dwell: 1);

        // Erster Aufruf: bis zum zweiten Endpunkt (2 s Fahrt plus 0,5 s Rampe).
        patrol.Advance(TimeSpan.FromSeconds(2.5));
        // Zweiter Aufruf: zehn Sekunden — Halt plus mehr als ein ganzer Rueckweg.
        var step = patrol.Advance(TimeSpan.FromSeconds(10));

        Assert.True(step.ReachedEnd);
        Assert.Equal(PatrolPhase.Dwelling, step.Phase);
        Assert.Equal(0.0, step.Yaw, 6);
    }

    [Fact]
    public void ZweiGleicheEndpunkteStehenStill()
    {
        var patrol = Runner(yawA: 7, yawB: 7);

        Assert.True(patrol.IsDegenerate);
        Assert.Equal(0, patrol.TravelSeconds, 6);

        var step = patrol.Advance(TimeSpan.FromSeconds(3600));

        Assert.Equal(7.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Dwelling, step.Phase);
        Assert.False(step.ReachedEnd);
    }

    [Fact]
    public void EineRueckwaertsLaufendeUhrBewegtNichts()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(1.25));

        var step = patrol.Advance(TimeSpan.FromSeconds(-3));

        Assert.Equal(6.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Travelling, step.Phase);
    }

    [Fact]
    public void ResetStelltDenAnfangWiederHer()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(2.5));
        patrol.Advance(TimeSpan.FromSeconds(2));
        patrol.Advance(TimeSpan.FromSeconds(0.7));

        patrol.Reset();

        Assert.Equal(PatrolPhase.Travelling, patrol.Phase);
        Assert.Equal(0.0, patrol.Yaw, 6);
        Assert.Equal(2, patrol.TargetSlot);
    }

    [Fact]
    public void DerPitchFaehrtMit()
    {
        // Die Strecke zaehlt beide Achsen: 12 Grad Nick sind 2 s Fahrt plus 0,5 s Rampe.
        var patrol = new PatrolRunner(At("A", 0, -6), At("B", 0, 6), new PatrolSettings
        {
            SpeedDegPerSec = 6,
            DwellSeconds = 1,
        });

        Assert.Equal(12.0, patrol.DistanceDeg, 6);
        Assert.Equal(2.5, patrol.TravelSeconds, 6);
        patrol.Advance(TimeSpan.FromSeconds(1.25));

        Assert.Equal(0.0, patrol.Yaw, 6);
        Assert.Equal(0.0, patrol.Pitch, 6);
    }

    [Fact]
    public void GeschwindigkeitUndHaltWerdenGeklammert()
    {
        var still = new PatrolSettings { SpeedDegPerSec = 0, DwellSeconds = -5, SlotA = 0, SlotB = 99 }.Normalized();
        Assert.Equal(PatrolSettings.MinSpeedDegPerSec, still.SpeedDegPerSec);
        Assert.Equal(0, still.DwellSeconds);
        Assert.Equal(1, still.SlotA);
        Assert.Equal(PtzPresetSet.SlotCount, still.SlotB);

        var zuSchnell = new PatrolSettings { SpeedDegPerSec = 1000, DwellSeconds = 99999 }.Normalized();
        Assert.Equal(PatrolSettings.MaxSpeedDegPerSec, zuSchnell.SpeedDegPerSec);
        Assert.Equal(PatrolSettings.MaxDwellSeconds, zuSchnell.DwellSeconds);
    }

    [Fact]
    public void DieRampeWirdGeklammert()
    {
        Assert.Equal(0, new PatrolSettings { RampSeconds = -1 }.Normalized().RampSeconds);
        Assert.Equal(PatrolSettings.MaxRampSeconds,
            new PatrolSettings { RampSeconds = 1e6 }.Normalized().RampSeconds);
    }

    [Fact]
    public void UnbrauchbareZahlenWerdenZuVorgabewerten()
    {
        var settings = new PatrolSettings
        {
            SpeedDegPerSec = double.NaN,
            DwellSeconds = double.PositiveInfinity,
            RampSeconds = double.NaN,
        }.Normalized();

        Assert.Equal(PatrolSettings.DefaultSpeedDegPerSec, settings.SpeedDegPerSec);
        Assert.Equal(PatrolSettings.DefaultDwellSeconds, settings.DwellSeconds);
        Assert.Equal(PatrolSettings.DefaultRampSeconds, settings.RampSeconds);
    }

    [Fact]
    public void GleicherSlotAufBeidenSeitenIstErkennbar()
    {
        Assert.True(new PatrolSettings { SlotA = 3, SlotB = 3 }.IsSameSlot);
        Assert.False(new PatrolSettings { SlotA = 1, SlotB = 2 }.IsSameSlot);
    }

    [Fact]
    public void DieFahrzeitEntsprichtDerFormelDesModells()
    {
        // Haelt die Rechnung und die Formel im Test zusammen, damit ein spaeterer Umbau auffaellt.
        foreach (var (strecke, speed, ramp) in new[] { (12.0, 6.0, 0.5), (30.0, 6.0, 0.4), (0.6, 6.0, 5.0) })
        {
            var patrol = Runner(yawA: 0, yawB: strecke, speed: speed, ramp: ramp);
            Assert.Equal(ErwarteteFahrzeit(strecke, speed, ramp), patrol.TravelSeconds, 9);
        }
    }

    [Fact]
    public void DieHoechstgeschwindigkeitIstDieReichweiteDesSticks()
    {
        // Die Einstellung darf nichts versprechen, was der Befehl nicht hergibt: der Stick geht bis
        // StickRange Einheiten, eine Einheit ist StickDegPerSecPerUnit Grad je Sekunde. Waeren die
        // Grenzen weiter, rechnete das Modell eine Fahrzeit, die der Kopf nicht fahren kann — und am
        // gerechneten Endpunkt risse der nachgesetzte Winkel ihn ans Ziel.
        Assert.Equal(LunaGimbal.StickRange * LunaGimbal.StickDegPerSecPerUnit, PatrolSettings.MaxSpeedDegPerSec, 9);
        Assert.True(PatrolSettings.DefaultSpeedDegPerSec <= PatrolSettings.MaxSpeedDegPerSec,
            "die Vorgabe-Geschwindigkeit liegt ueber dem, was der Stick fahren kann");
    }

    private static double Sq(double v) => v * v;
}
