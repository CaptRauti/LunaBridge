using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Patrol;

/// <summary>
/// Der Fahr-Stick der Pendelfahrt: rechnet eine gewuenschte Drehrate in Stick-Einheiten um, mit
/// <b>Hysterese</b>, und behaelt die Stellung zwischen zwei Schritten bei.
/// </summary>
/// <remarks>
/// <para>
/// <b>Warum nicht einfach je Schritt neu runden.</b> Die Rate faehrt einen Anlauf und Auslauf, aendert
/// sich also laufend. Bei jedem Schritt entsteht so eine neue, gerundete Ganzzahl. Solange sich der
/// Wert wirklich aendert, ist das richtig — steht er aber an einer Rundungsgrenze (etwa 4,49 gegen
/// 4,51 Einheiten), dann springt die Ganzzahl bei fast gleichbleibender Rate hin und her, und der Kopf
/// bekommt einen zappelnden Befehl. Die Hysterese haelt die alte Stellung, solange die neue Rate
/// weniger als eine Einheit davon entfernt ist.
/// </para>
/// <para>
/// <b>Warum Flankenschaltung.</b> Gemessen am Geraet (Kamera 1, 07.12.2026): ein Stick-Befehl ist eine
/// <i>Vorgabe</i> — der Kopf faehrt sie durch, bis er losgelassen wird
/// (<see cref="LunaGimbal.StickReleaseBody"/>). Es ist also nicht noetig, dieselbe Stellung 25-mal je
/// Sekunde zu wiederholen; das Wiederholen ist im Gegenteil der Verdacht fuer das Mikro-Ruckeln, denn
/// jeder Befehl kann im Kopf einen eigenen kleinen Anlauf ausloesen. Deshalb liefert
/// <see cref="TryFit"/> nur dann <c>true</c>, wenn sich die Stellung gegenueber der zuletzt
/// <i>befohlenen</i> wirklich aendert.
/// </para>
/// <para>
/// <b>Der Versuch ist noch offen.</b> Ob der Kopf eine Stellung auch ohne Wiederholung haelt, ist am
/// Geraet nicht gemessen. Bleibt er stehen, ist die Gegenmassnahme ein Halt-Auffrischen
/// (<see cref="KeepAliveInterval"/>) — dann wird dieselbe Stellung in diesem Abstand erneut befohlen.
/// </para>
/// </remarks>
public sealed class StickThrottle
{
    /// <summary>
    /// Eine Stellung wird beibehalten, solange die gewuenschte Rate weniger als eine Einheit davon
    /// entfernt ist. Genau eine Einheit, weil die Stellung selbst ganzzahlig ist: feiner gibt es nichts,
    /// groeber wuerde die Fahrt sichtbar in Stufen springen.
    /// </summary>
    public const int HysteresisUnits = 1;

    /// <summary>
    /// Abstand, in dem dieselbe Stellung wiederholt wird — <b>null heisst: gar nicht</b>. Dann faehrt
    /// der Kopf auf einen einzigen Befehl hin bis zum Endpunkt. Der Wert ist die Gegenmassnahme fuer
    /// den Fall, dass der Kopf eine Stellung nicht haelt.
    /// </summary>
    public static readonly TimeSpan? KeepAliveInterval = null;

    private int _upDown;
    private int _leftRight;

    /// <summary>Zuletzt befohlene Neigung, in Stick-Einheiten (positiv = nach oben).</summary>
    public int UpDown => _upDown;

    /// <summary>Zuletzt befohlene Drehung, in Stick-Einheiten (positiv = nach rechts).</summary>
    public int LeftRight => _leftRight;

    /// <summary>Wahr, wenn der Stick gedrueckt ist, der Kopf also faehrt.</summary>
    public bool IsPushed => _upDown != 0 || _leftRight != 0;

    /// <summary>Die Stellung vergessen — beim Anhalten und beim Loslassen.</summary>
    public void Reset()
    {
        _upDown = 0;
        _leftRight = 0;
    }

    /// <summary>
    /// Der Stick fuer das Loslassen. Nach <see cref="Reset"/> ist das dieselbe Stellung; der Aufruf
    /// loescht sie, damit ein spaeterer Anlauf wieder als Aenderung gilt.
    /// </summary>
    public (int UpDown, int LeftRight) Release()
    {
        Reset();
        return (0, 0);
    }

    /// <summary>
    /// Die Stellung zu den gewuenschten Raten in Grad je Sekunde — und ob sie auf die Leitung gehoert.
    /// </summary>
    /// <param name="pitchRate">Nick-Drehrate in Grad je Sekunde (positiv = nach oben).</param>
    /// <param name="yawRate">Gier-Drehrate in Grad je Sekunde (positiv = nach rechts).</param>
    /// <param name="upDown">Die Neigungs-Einheit, wenn der Befehl rausgeht.</param>
    /// <param name="leftRight">Die Dreh-Einheit, wenn der Befehl rausgeht.</param>
    /// <returns>Wahr, wenn die Stellung gegenueber der zuletzt befohlenen verschieden ist.</returns>
    public bool TryFit(double pitchRate, double yawRate, out int upDown, out int leftRight)
    {
        upDown = Fit(_upDown, pitchRate);
        leftRight = Fit(_leftRight, yawRate);

        return upDown != _upDown || leftRight != _leftRight;
    }

    /// <summary>Den Befehl als befohlen vermerken. Ohne das gilt jede Stellung als noch nicht gesendet.</summary>
    public void MarkSent(int upDown, int leftRight)
    {
        _upDown = upDown;
        _leftRight = leftRight;
    }

    /// <summary>
    /// Die Einheit fuer eine Rate, mit Hysterese gegenueber <paramref name="previous"/>.
    /// </summary>
    /// <remarks>
    /// Die Null ist ausgenommen: sie ist kein Wert auf dem Zahlenstrahl, sondern das Loslassen. Und ein
    /// Vorzeichenwechsel gehoert immer durchgereicht, denn er dreht die Fahrt und ist keine Rundung.
    /// </remarks>
    public static int Fit(int previous, double degPerSec)
    {
        var next = LunaGimbal.StickUnitsFor(degPerSec);

        if (next == 0 || previous == 0) return next;
        if (Math.Sign(next) != Math.Sign(previous)) return next;

        var gewuenscht = Math.Abs(degPerSec) / LunaGimbal.StickDegPerSecPerUnit;
        return Math.Abs(gewuenscht - Math.Abs(previous)) < HysteresisUnits ? previous : next;
    }
}
