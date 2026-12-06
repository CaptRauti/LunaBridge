using LunaBridge.Core.Patrol;
using LunaBridge.Core.Presets;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Punkt 7, erste Haelfte: die Pendelfahrt als Zustandsmaschine. Geprueft wird die Rechnung, nicht
/// ein Timer — deshalb laufen die Tests mit gesetzten Zeitschritten und nicht mit <c>Task.Delay</c>.
/// Ein Test, der auf die Uhr wartet, ist entweder langsam oder unzuverlaessig.
/// </summary>
public class PatrolRunnerTests
{
    private static PtzPreset At(string name, double yaw, double pitch = 0) => new(name, yaw, pitch);

    private static PatrolRunner Runner(
        double yawA = 0, double yawB = 10, double speed = 10, double dwell = 2, int slotA = 1, int slotB = 2)
        => new(At("A", yawA), At("B", yawB), new PatrolSettings
        {
            SlotA = slotA,
            SlotB = slotB,
            SpeedDegPerSec = speed,
            DwellSeconds = dwell,
        });

    [Fact]
    public void StartStehtAmErstenEndpunktUndFaehrtZumZweiten()
    {
        var patrol = Runner();

        Assert.Equal(PatrolPhase.Travelling, patrol.Phase);
        Assert.Equal(0, patrol.Yaw);
        Assert.Equal(2, patrol.TargetSlot);
        Assert.Equal(1.0, patrol.TravelSeconds, 6);
        Assert.False(patrol.IsDegenerate);
    }

    [Fact]
    public void HalberWegIstDieMitte()
    {
        var patrol = Runner(yawA: 0, yawB: 10, speed: 10);

        var step = patrol.Advance(TimeSpan.FromSeconds(0.5));

        Assert.Equal(5.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Travelling, step.Phase);
        Assert.False(step.ReachedEnd);
    }

    [Fact]
    public void AmEndpunktBeginntDerHalt()
    {
        var patrol = Runner();

        var step = patrol.Advance(TimeSpan.FromSeconds(1));

        Assert.Equal(10.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Dwelling, step.Phase);
        Assert.True(step.ReachedEnd);
        Assert.Equal(2, step.TargetSlot);
    }

    [Fact]
    public void NachDemHaltGehtEsZurueck()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(1));      // am zweiten Endpunkt

        var step = patrol.Advance(TimeSpan.FromSeconds(2));   // Halt vorbei

        // Wenden heisst: der Abschnitt wechselt die Richtung, die Kamera steht weiter am Endpunkt
        // und faehrt von dort zurueck. Ein Sprung auf den anderen Winkel waere kein Schwenk.
        Assert.Equal(PatrolPhase.Travelling, step.Phase);
        Assert.Equal(10.0, step.Yaw, 6);
        Assert.Equal(1, step.TargetSlot);
        Assert.True(step.ReachedEnd);
    }

    [Fact]
    public void NachDemHaltGehtEsZurueckZumErstenWinkel()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(1));               // hin
        patrol.Advance(TimeSpan.FromSeconds(2));               // Halt
        var step = patrol.Advance(TimeSpan.FromSeconds(0.5));  // halbe Rueckfahrt

        Assert.Equal(5.0, step.Yaw, 6);
    }

    [Fact]
    public void EinVollerDurchlaufIstHinUndZurueckMitBeidenHalten()
    {
        var patrol = Runner(yawA: 0, yawB: 30, speed: 10, dwell: 2);

        Assert.Equal(TimeSpan.FromSeconds(2 * (3 + 2)), patrol.CycleTime);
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

        // Zwei volle Durchlaeufe: sechs Sekunden Fahrt in 40-ms-Schritten.
        for (int i = 0; i < 500; i++)
        {
            var step = patrol.Advance(dt);
            var sprung = Math.Sqrt(Sq(step.Yaw - vorherYaw) + Sq(step.Pitch - vorherPitch));
            Assert.True(sprung <= erlaubt, $"Schritt {i} sprang {sprung:0.###} Grad, erlaubt {erlaubt:0.###}");
            vorherYaw = step.Yaw;
            vorherPitch = step.Pitch;
        }
    }

    [Fact]
    public void EinVerspaeteterTickVerkuerztDenNaechstenAbschnittNicht()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(1));               // am zweiten Endpunkt
        patrol.Advance(TimeSpan.FromSeconds(2.5));             // Halt plus 0,5 s zu spaet

        // Die halbe Sekunde Ueberschuss zaehlt fuer den Rueckweg: er ist nicht bei 0, sondern bei 5.
        Assert.Equal(PatrolPhase.Travelling, patrol.Phase);
        Assert.Equal(5.0, patrol.Yaw, 6);
    }

    [Fact]
    public void EinUeberschussGroesserAlsDerAbschnittStehtGleichAmZiel()
    {
        var patrol = Runner(speed: 10, dwell: 1);

        // Erster Aufruf: eine Sekunde Fahrt bis zum zweiten Endpunkt.
        patrol.Advance(TimeSpan.FromSeconds(1));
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
        patrol.Advance(TimeSpan.FromSeconds(0.5));

        var step = patrol.Advance(TimeSpan.FromSeconds(-3));

        Assert.Equal(5.0, step.Yaw, 6);
        Assert.Equal(PatrolPhase.Travelling, step.Phase);
    }

    [Fact]
    public void ResetStelltDenAnfangWiederHer()
    {
        var patrol = Runner();
        patrol.Advance(TimeSpan.FromSeconds(1));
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
        var patrol = new PatrolRunner(At("A", 0, -10), At("B", 0, 10), new PatrolSettings
        {
            SpeedDegPerSec = 10,
            DwellSeconds = 1,
        });

        patrol.Advance(TimeSpan.FromSeconds(1));   // halbe Fahrt der 20 Grad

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
    public void UnbrauchbareZahlenWerdenZuVorgabewerten()
    {
        var settings = new PatrolSettings
        {
            SpeedDegPerSec = double.NaN,
            DwellSeconds = double.PositiveInfinity,
        }.Normalized();

        Assert.Equal(PatrolSettings.DefaultSpeedDegPerSec, settings.SpeedDegPerSec);
        Assert.Equal(PatrolSettings.DefaultDwellSeconds, settings.DwellSeconds);
    }

    [Fact]
    public void GleicherSlotAufBeidenSeitenIstErkennbar()
    {
        Assert.True(new PatrolSettings { SlotA = 3, SlotB = 3 }.IsSameSlot);
        Assert.False(new PatrolSettings { SlotA = 1, SlotB = 2 }.IsSameSlot);
    }

    private static double Sq(double v) => v * v;
}
