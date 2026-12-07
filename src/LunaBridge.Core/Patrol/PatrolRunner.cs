using LunaBridge.Core.Presets;

namespace LunaBridge.Core.Patrol;

/// <summary>Welche Haelfte der Pendelfahrt gerade laeuft.</summary>
public enum PatrolPhase
{
    /// <summary>Unterwegs von einem Endpunkt zum anderen.</summary>
    Travelling,

    /// <summary>Steht am Endpunkt und wartet die Verweildauer ab.</summary>
    Dwelling,
}

/// <summary>
/// Eine Anweisung fuer einen Zeitschritt: wohin der Gimbal jetzt soll und wie schnell er dort
/// unterwegs ist.
/// </summary>
/// <param name="Yaw">Ziel-Gierwinkel in Grad.</param>
/// <param name="Pitch">Ziel-Nickwinkel in Grad.</param>
/// <param name="Phase">Fahrt oder Verweilen.</param>
/// <param name="TargetSlot">Slot, den dieser Abschnitt anfaehrt (bei <see cref="PatrolPhase.Dwelling"/>: der erreichte).</param>
/// <param name="ReachedEnd">Wahr, wenn in diesem Schritt ein Abschnitt zu Ende ging.</param>
/// <param name="YawRate">
/// Gier-Drehrate in Grad je Sekunde. Sie ist der eigentliche Befehl: die Fahrt wird als
/// Geschwindigkeit gefahren, nicht als Kette von Zielwinkeln. Im Halt und an den Endpunkten ist sie 0.
/// </param>
/// <param name="PitchRate">Nick-Drehrate in Grad je Sekunde.</param>
public sealed record PatrolStep(
    double Yaw, double Pitch, PatrolPhase Phase, int TargetSlot, bool ReachedEnd,
    double YawRate = 0, double PitchRate = 0);

/// <summary>
/// Die Pendelfahrt zwischen zwei Presets als Zustandsmaschine — ohne Timer, ohne Kamera, ohne
/// Fenster. Sie bekommt nur gesagt, wie viel Zeit vergangen ist, und sagt zurueck, wohin der Gimbal
/// in diesem Schritt soll.
/// </summary>
/// <remarks>
/// <para>
/// Bewusst zeitlos: die Fahrt laeuft ueber <see cref="Advance"/> mit der tatsaechlich vergangenen
/// Zeit, nicht ueber einen eingebauten Timer. Nur so laesst sie sich ohne Warten pruefen, und nur so
/// bleibt die Fahrt gleich schnell, wenn Windows einen Tick verschluckt — die Kamera bekommt dann
/// einen groesseren Schritt, nicht eine langsamere Fahrt.
/// </para>
/// <para>
/// Ein Schritt wird nicht geteilt: endet die Fahrt mitten in einem Schritt, beginnt die Verweildauer
/// erst im naechsten. Bei den 40 ms eines Anzeigetakts ist der Fehler kleiner als ein Bild — dafuer
/// bleibt die Rechnung lesbar.
/// </para>
/// </remarks>
public sealed class PatrolRunner
{
    private readonly PtzPreset _a;
    private readonly PtzPreset _b;
    private readonly PatrolSettings _settings;

    private double _legElapsed;      // Sekunden im laufenden Fahrabschnitt
    private double _dwellElapsed;    // Sekunden im laufenden Halt
    private bool _towardB;           // Richtung des laufenden Abschnitts
    private double _yawRate;         // befohlene Gier-Drehrate in Grad je Sekunde
    private double _pitchRate;       // befohlene Nick-Drehrate in Grad je Sekunde

    /// <param name="a">Preset des ersten Endpunkts.</param>
    /// <param name="b">Preset des zweiten Endpunkts.</param>
    /// <param name="settings">Fahrt und Verweildauer; wird geklammert uebernommen.</param>
    public PatrolRunner(PtzPreset a, PtzPreset b, PatrolSettings settings)
    {
        _a = a;
        _b = b;
        _settings = settings.Normalized();
        _towardB = true;

        DistanceDeg = Math.Sqrt(Sq(b.Yaw - a.Yaw) + Sq(b.Pitch - a.Pitch));

        // Die Rampe kostet Zeit: der Abschnitt faehrt mit der eingestellten Geschwindigkeit erst nach
        // dem Anlauf. Deshalb ist die Fahrzeit die reine Fahrzeit PLUS die Rampe — die eingestellte
        // Geschwindigkeit bleibt damit die Hoechstgeschwindigkeit und wird nie ueberschritten.
        var pureSeconds = DistanceDeg <= 0 ? 0 : DistanceDeg / _settings.SpeedDegPerSec;
        RampSeconds = Math.Min(_settings.RampSeconds, pureSeconds);
        TravelSeconds = pureSeconds + RampSeconds;

        // Ein Durchlauf ohne Distanz hat nichts zu fahren: er steht am ersten Endpunkt.
        Phase = IsDegenerate ? PatrolPhase.Dwelling : PatrolPhase.Travelling;

        Yaw = a.Yaw;
        Pitch = a.Pitch;
    }

    /// <summary>
    /// Die wirksame Anlauf- und Auslaufzeit dieses Abschnitts in Sekunden. Sie ist nie laenger als die
    /// reine Fahrzeit, sonst waere ein kurzer Abschnitt nur noch Rampe und kaeme nie auf seine
    /// Geschwindigkeit.
    /// </summary>
    public double RampSeconds { get; }

    /// <summary>Die geklammerten Einstellungen, mit denen diese Fahrt laeuft.</summary>
    public PatrolSettings Settings => _settings;

    /// <summary>Geradlinige Entfernung der beiden Endpunkte in Grad.</summary>
    public double DistanceDeg { get; }

    /// <summary>Fahrzeit fuer einen Abschnitt in Sekunden.</summary>
    public double TravelSeconds { get; }

    /// <summary>Dauer eines vollen Durchlaufs: hin, halten, zurueck, halten.</summary>
    public TimeSpan CycleTime => TimeSpan.FromSeconds(2 * (TravelSeconds + _settings.DwellSeconds));

    /// <summary>Wahr, wenn beide Endpunkte auf demselben Winkel liegen — dann steht die Fahrt.</summary>
    public bool IsDegenerate => DistanceDeg <= 0;

    /// <summary>Was gerade laeuft.</summary>
    public PatrolPhase Phase { get; private set; }

    /// <summary>Aktuell befohlener Gierwinkel in Grad.</summary>
    public double Yaw { get; private set; }

    /// <summary>Aktuell befohlener Nickwinkel in Grad.</summary>
    public double Pitch { get; private set; }

    /// <summary>Der Slot, den der laufende Abschnitt anfaehrt beziehungsweise an dem er steht.</summary>
    public int TargetSlot => _towardB ? _settings.SlotB : _settings.SlotA;

    /// <summary>
    /// Ein Zeitschritt. <paramref name="elapsed"/> ist die tatsaechlich vergangene Zeit seit dem
    /// letzten Aufruf; eine Uhr, die rueckwaerts laeuft, ist keine Bewegung und wird als 0 gelesen.
    /// </summary>
    public PatrolStep Advance(TimeSpan elapsed)
    {
        var dt = elapsed.TotalSeconds;
        if (!double.IsFinite(dt) || dt <= 0) return Current(reachedEnd: false);

        // Ohne Distanz bleibt es beim ersten Endpunkt — der Halt endet nie, weil es nichts zu
        // wechseln gibt.
        if (IsDegenerate) return Current(reachedEnd: false);

        if (Phase == PatrolPhase.Travelling)
        {
            _legElapsed += dt;

            if (_legElapsed >= TravelSeconds)
            {
                _legElapsed = TravelSeconds;
                SetPosition(LegTo);
                Phase = PatrolPhase.Dwelling;
                _dwellElapsed = 0;
                return Current(reachedEnd: true);
            }

            FollowLeg(_legElapsed);
            return Current(reachedEnd: false);
        }

        // Verweilen.
        _dwellElapsed += dt;
        if (_dwellElapsed < _settings.DwellSeconds) return Current(reachedEnd: false);

        // Wenden. Der Ueberschuss laeuft in den neuen Abschnitt, damit ein verspaeteter Tick die
        // Fahrt nicht kuerzer macht als eingestellt.
        var carry = Math.Min(_dwellElapsed - _settings.DwellSeconds, TravelSeconds);
        _towardB = !_towardB;
        _legElapsed = carry;
        Phase = PatrolPhase.Travelling;

        if (carry >= TravelSeconds)
        {
            // Der Ueberschuss reicht schon fuer den ganzen naechsten Abschnitt: direkt dort stehen.
            _legElapsed = TravelSeconds;
            SetPosition(LegTo);
            Phase = PatrolPhase.Dwelling;
            _dwellElapsed = 0;
            return Current(reachedEnd: true);
        }

        FollowLeg(carry);
        return Current(reachedEnd: true);
    }

    /// <summary>
    /// Die Stellung und die Drehrate des laufenden Abschnitts zum Zeitpunkt <paramref name="tau"/>
    /// setzen: Weg aus dem Profil, Rate als Ableitung dazu.
    /// </summary>
    private void FollowLeg(double tau)
    {
        var (progress, rate) = Profile(tau);

        Yaw = Lerp(LegFrom.Yaw, LegTo.Yaw, progress);
        Pitch = Lerp(LegFrom.Pitch, LegTo.Pitch, progress);

        _yawRate = (LegTo.Yaw - LegFrom.Yaw) * rate;
        _pitchRate = (LegTo.Pitch - LegFrom.Pitch) * rate;
    }

    /// <summary>
    /// Der Verlauf eines Abschnitts: der zurueckgelegte Anteil (0..1) und seine Ableitung nach der
    /// Zeit in Anteil je Sekunde.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Ein Trapez: die Geschwindigkeit steigt in <see cref="RampSeconds"/> von 0 auf die eingestellte,
    /// bleibt dort, und faellt am Ende wieder auf 0. Der Weg ist das Integral davon und wird deshalb
    /// geschlossen gerechnet — eine Summe aus Zeitschritten wuerde bei einem verspaeteten Tick
    /// danebenliegen, und am Endpunkt kommt so genau der Endpunkt heraus.
    /// </para>
    /// <para>
    /// <c>RampSeconds = 0</c> ergibt wieder die gleichmaessige Fahrt von frueher.
    /// </para>
    /// </remarks>
    private (double Progress, double Rate) Profile(double tau)
    {
        var d = DistanceDeg;
        var v = _settings.SpeedDegPerSec;
        var r = RampSeconds;
        var t = TravelSeconds;

        if (d <= 0 || t <= 0) return (0, 0);

        // Ohne Rampe: gleichmaessig von Anfang bis Ende.
        if (r <= 0) return (Math.Clamp(tau / t, 0, 1), 1 / t);

        if (tau <= 0) return (0, 0);
        if (tau >= t) return (1, 0);

        double way, speed;
        if (tau < r)
        {
            // Anlauf: die Geschwindigkeit waechst linear von 0 auf v, der Weg quadratisch.
            way = v * tau * tau / (2 * r);
            speed = v * tau / r;
        }
        else if (tau <= t - r)
        {
            // Fahrt: volle Geschwindigkeit, konstanter Zuwachs.
            way = v * (tau - r / 2);
            speed = v;
        }
        else
        {
            // Auslauf: gespiegelt zum Anlauf, der Restweg wird quadratisch kleiner.
            var rest = t - tau;
            way = d - v * rest * rest / (2 * r);
            speed = v * rest / r;
        }

        return (way / d, speed / d);
    }

    /// <summary>Zurueck an den Anfang: am ersten Endpunkt, Fahrt zum zweiten.</summary>
    public void Reset()
    {
        _towardB = true;
        _legElapsed = 0;
        _dwellElapsed = 0;
        Phase = IsDegenerate ? PatrolPhase.Dwelling : PatrolPhase.Travelling;
        SetPosition(_a);
    }

    private PtzPreset LegFrom => _towardB ? _a : _b;

    private PtzPreset LegTo => _towardB ? _b : _a;

    private void SetPosition(PtzPreset preset)
    {
        Yaw = preset.Yaw;
        Pitch = preset.Pitch;

        // Am Endpunkt steht der Kopf: eine Drehrate waere dort ein Befehl zum Weiterfahren.
        _yawRate = 0;
        _pitchRate = 0;
    }

    private PatrolStep Current(bool reachedEnd)
        => new(Yaw, Pitch, Phase, TargetSlot, reachedEnd, _yawRate, _pitchRate);

    private static double Lerp(double from, double to, double t) => from + (to - from) * t;

    private static double Sq(double v) => v * v;
}
