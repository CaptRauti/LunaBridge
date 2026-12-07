using LunaBridge.Core.Patrol;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Fahr-Stick mit Flankenschaltung: dieselbe Stellung darf nicht in jedem Schritt erneut auf die
/// Leitung. Geprueft wird die Zahl der Befehle, denn genau sie ist der Unterschied zwischen einem
/// ruhigen und einem ruckelnden Kopf, wenn der Kopf jeden Befehl als eigenen Anlauf nimmt.
/// </summary>
public class StickThrottleTests
{
    private static double Rate(int units) => units * LunaGimbal.StickDegPerSecPerUnit;

    [Fact]
    public void DieselbeRateWirdNurEinmalBefohlen()
    {
        var stick = new StickThrottle();

        Assert.True(stick.TryFit(Rate(40), 0, out var up, out var left));
        stick.MarkSent(up, left);

        Assert.False(stick.TryFit(Rate(40), 0, out _, out _));
        Assert.False(stick.TryFit(Rate(40), 0, out _, out _));
    }

    [Fact]
    public void EineGeaenderteRateWirdBefohlen()
    {
        var stick = new StickThrottle();
        Assert.True(stick.TryFit(Rate(40), 0, out var up, out var left));
        stick.MarkSent(up, left);

        // Eine ganze Einheit Unterschied ist eine echte Aenderung.
        Assert.True(stick.TryFit(Rate(41), 0, out _, out _));
    }

    [Fact]
    public void RundungszappelnAnDerGrenzeBleibtAus()
    {
        // Genau das ist der Zweck der Hysterese: die Rate steht an einer Rundungsgrenze, die
        // Ganzzahl wuerde bei fast gleicher Rate hin und her springen.
        var stick = new StickThrottle();
        var grenze = 40.5 * LunaGimbal.StickDegPerSecPerUnit;

        Assert.True(stick.TryFit(grenze - 1e-9, 0, out var up, out var left));
        stick.MarkSent(up, left);

        Assert.False(stick.TryFit(grenze + 1e-9, 0, out _, out _));
    }

    [Fact]
    public void EinVorzeichenwechselWirdImmerBefohlen()
    {
        var stick = new StickThrottle();
        stick.MarkSent(40, 0);

        Assert.True(stick.TryFit(-Rate(40), 0, out var up, out _));
        Assert.Equal(-40, up);
    }

    [Fact]
    public void AusDemStandWirdImmerBefohlen()
    {
        var stick = new StickThrottle();

        Assert.True(stick.TryFit(-Rate(3), 0, out _, out _));
    }

    [Fact]
    public void StillstandLoestUndBefiehltNichtErneut()
    {
        var stick = new StickThrottle();
        stick.MarkSent(40, 10);

        Assert.True(stick.IsPushed);
        Assert.True(stick.TryFit(0, 0, out var up, out var left));
        Assert.Equal(0, up);
        Assert.Equal(0, left);

        stick.Release();
        Assert.False(stick.IsPushed);

        // Aus dem Stand ist derselbe Wert wieder eine Aenderung — sonst wuerde der Kopf nach dem
        // naechsten Anlauf stehen bleiben.
        Assert.True(stick.TryFit(Rate(40), Rate(10), out _, out _));
    }

    [Fact]
    public void EineFahrtBrauchtWenigeBefehleStattHunderte()
    {
        // Der eigentliche Gewinn: eine volle Pendelfahrt in 40-ms-Schritten. Vorher ging in JEDEM
        // Schritt ein Befehl raus, jetzt nur beim Wechsel der Stellung.
        var patrol = new PatrolRunner(
            new LunaBridge.Core.Presets.PtzPreset("A", -20, 0),
            new LunaBridge.Core.Presets.PtzPreset("B", 20, 0),
            new PatrolSettings { SpeedDegPerSec = 6, DwellSeconds = 1, RampSeconds = 0.5 });

        var stick = new StickThrottle();
        var dt = TimeSpan.FromSeconds(0.04);
        int schritte = 0, befohlen = 0;

        for (int i = 0; i < 1200; i++)
        {
            var step = patrol.Advance(dt);
            schritte++;

            if (stick.TryFit(step.PitchRate, step.YawRate, out var up, out var left))
            {
                befohlen++;
                stick.MarkSent(up, left);
            }
        }

        // Grosszuegige Obergrenze — sie belegt die Groessenordnung, nicht eine bestimmte Zahl. Wichtig
        // ist: es sind nicht mehr Befehle als Schritte, sondern deutlich weniger.
        Assert.True(befohlen < schritte / 4,
            $"{befohlen} Befehle in {schritte} Schritten ist noch keine Flankenschaltung");
    }

    [Fact]
    public void DieNullWirdNichtAlsRundungBehandelt()
    {
        // Eine sehr kleine positive Rate wird auf 1 Einheit gerundet, nicht auf 0 — der Kopf soll
        // auch langsam fahren und nicht stehen bleiben.
        Assert.Equal(1, StickThrottle.Fit(0, 0.01));
        Assert.Equal(0, StickThrottle.Fit(0, 0.0));
    }
}
