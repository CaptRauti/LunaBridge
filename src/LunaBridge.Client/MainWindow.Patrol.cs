using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using LunaBridge.Core.Http;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Patrol;
using LunaBridge.Core.Presets;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Client;

/// <summary>
/// Punkt 7 der Wunschliste: die weiche Pendelfahrt zwischen zwei Presets und der
/// Kompositions-Versatz beim Deep Tracking.
/// </summary>
/// <remarks>
/// <para>
/// Getrennt von <c>MainWindow.Studio.cs</c>, weil beides eigene Uhren mitbringt: die Fahrt einen
/// Zeitschritt alle 40 ms, der Versatz einen alle 250 ms. Beide Uhren schicken Befehle auf
/// DIESELBE Steuer-Pipe wie der Sekundentakt — die Kamera vertraegt keine zwei Steuerclients.
/// Das Serialisieren macht <see cref="LunaControlClient"/> selbst (ein Gate um jede Anfrage);
/// hier steht nur die Bremse, die ueberholende Schritte wegwirft.
/// </para>
/// <para>
/// Die Fahrt gehoert der KAMERA, nicht dem Fenster: die Einstellung liegt in den Einstellungen am
/// Pipe-Namen. Der Versatz ebenso.
/// </para>
/// </remarks>
public partial class MainWindow
{
    /// <summary>
    /// Zeitschritt der Pendelfahrt. Die Fahrt wird als Geschwindigkeit gefahren (Stick), nicht als
    /// Kette von Zielwinkeln: 40 ms sind 25 Befehle je Sekunde, und weil ein Stick-Befehl keine
    /// Antwort abwartet, haelt der Takt auch dann, wenn die Kamera traege antwortet.
    /// </summary>
    private static readonly TimeSpan PatrolStepInterval = TimeSpan.FromMilliseconds(40);

    /// <summary>
    /// Zeitschritt des Kompositions-Versatzes. Groeber als der der Fahrt, weil er nicht den Kopf
    /// nachfuehrt, sondern nur wacht, ob der Bediener die Stelle verstellt hat.
    /// </summary>
    private static readonly TimeSpan OffsetStepInterval = TimeSpan.FromMilliseconds(250);

    /// <summary>Der laufende Regelkreis; null = aus.</summary>
    private PatrolRunner? _patrol;

    private DispatcherTimer? _patrolTimer;
    private DispatcherTimer? _offsetTimer;

    /// <summary>Wahr, solange ein Pendel-Schritt auf der Leitung liegt — ueberholende Schritte fallen weg.</summary>
    private bool _patrolBusy;

    /// <summary>Wahr, wenn der Bediener oder das Tracking die Fahrt angehalten hat (Grund in <see cref="_patrolReason"/>).</summary>
    private bool _patrolPaused;

    /// <summary>Sprachschluessel fuer den Anhaltegrund, null wenn planmaessig.</summary>
    private string? _patrolReason;

    /// <summary>Zuletzt befohlene Stellung der Fahrt (Bediener-Achsen) — verhindert Wiederholungen im Halt.</summary>
    private double _patrolSentYaw = double.NaN, _patrolSentPitch = double.NaN;

    /// <summary>
    /// Wahr, solange der Fahr-Stick gedrueckt ist. Ein Stick-Befehl laeuft weiter, bis er losgelassen
    /// wird — bliebe er gedrueckt, wuerde der Kopf nach dem Ende der Fahrt weiterwandern.
    /// </summary>
    private bool _patrolStickPushed;

    /// <summary>
    /// Die zuletzt befohlene Stick-Stellung samt Hysterese. Sie merkt sich, was schon auf der Leitung
    /// liegt, damit derselbe Befehl nicht 25-mal je Sekunde wiederholt wird.
    /// </summary>
    private readonly StickThrottle _patrolStick = new();

    /// <summary>Wann die Stellung zuletzt befohlen wurde — Grundlage fuer das Halt-Auffrischen.</summary>
    private DateTime _patrolStickSentAt = DateTime.MinValue;

    /// <summary>Wahr, sobald ein Stick-Fehler gemeldet wurde — die Fahrt meldet nur den ersten je Lauf.</summary>
    private bool _patrolStickErrorShown;

    private DateTime _patrolLastTick = DateTime.UtcNow;

    // --- Kompositions-Versatz -------------------------------------------------

    private TrackingOffsetSettings _offset = new();

    /// <summary>Wahr, solange ein Versatz-Befehl auf der Leitung liegt.</summary>
    private bool _offsetBusy;

    /// <summary>
    /// Die Stelle, die die Kamera zuletzt von uns bekommen hat. Sie ist die Probe, ob ein neuer
    /// Befehl noetig ist — und null heisst: die Kamera haelt von uns nichts (sie zentriert selbst).
    /// </summary>
    private TrackingBox? _offsetSent;

    /// <summary>Die Stelle wurde in dieser Sitzung so oft gesetzt — macht „wirkt nicht" pruefbar.</summary>
    private int _offsetWrites;

    /// <summary>
    /// Die Stelle, die zuletzt an die Kamera ging, und ob sie angekommen ist. Ein Fehlschlag darf
    /// nicht im Takt der Schleife wiederholt werden: jedes Neusetzen ist fuer die Kamera der Anfang
    /// einer neuen Regelung, und vier davon je Sekunde sind genau das Ruckeln, das hier weg soll.
    /// </summary>
    private TrackingBox? _offsetLastTry;
    private bool _offsetAttemptFailed;

    /// <summary>Wann der naechste Versuch nach einem Fehlschlag erlaubt ist (<c>TickCount64</c>).</summary>
    private long _offsetRetryAt;

    /// <summary>Pause vor dem naechsten Versuch nach einem Fehlschlag — sie waechst mit jedem Fehlschlag.</summary>
    private static readonly TimeSpan OffsetRetryMin = TimeSpan.FromMilliseconds(600);
    private static readonly TimeSpan OffsetRetryMax = TimeSpan.FromSeconds(4);

    /// <summary>Die neun Anker-Knoepfe, je einmal je Lage (siehe <c>OffsetAnchorGrid</c>).</summary>
    private readonly List<(CompositionAnchor Anchor, Button Button)> _anchorButtons = new();

    /// <summary>
    /// Die Pendelfahrt und den Versatz-Regler aufbauen. Laeuft aus <see cref="InitStudio"/>, wenn
    /// die Kameraliste steht.
    /// </summary>
    private void InitPatrol()
    {
        FillPatrolSlots();

        _patrolTimer = new DispatcherTimer { Interval = PatrolStepInterval };
        _patrolTimer.Tick += async (_, _) => await PatrolStepAsync();

        _offsetTimer = new DispatcherTimer { Interval = OffsetStepInterval };
        _offsetTimer.Tick += async (_, _) => await OffsetStepAsync();

        ReloadPatrolForCamera();
    }

    /// <summary>Die sechs Slots in die beiden Auswahllisten fuellen — mit Namen, wo einer vergeben ist.</summary>
    private void FillPatrolSlots()
    {
        var cam = _cameras[_selected];
        var set = PresetsOf(cam);

        foreach (var box in new[] { PatrolSlotA, PatrolSlotB })
        {
            if (box is null) continue;

            var gewaehlt = box.SelectedIndex;
            box.Items.Clear();
            for (var slot = 1; slot <= PtzPresetSet.SlotCount; slot++)
            {
                var preset = set.Get(slot);
                // Ein leerer Slot steht zur Wahl, damit die Auswahl nicht springt, wenn ein Preset
                // geloescht wird — die Fahrt meldet dann selbst, dass ihr ein Endpunkt fehlt.
                var text = preset is null || preset.DisplayName.Length == 0
                    ? Loc.F("Preset_SlotEmpty", slot)
                    : Loc.F("Preset_SlotNamed", preset.DisplayName, slot);
                box.Items.Add(new ComboBoxItem { Content = text, Tag = slot });
            }

            box.SelectedIndex = gewaehlt >= 0 ? gewaehlt : 0;
        }
    }

    /// <summary>
    /// Einstellungen und Anzeige auf die gewaehlte Kamera umstellen. Die Fahrt laeuft dabei nicht
    /// weiter: ein Kanalwechsel haengt ein anderes Geraet an dieselbe Leitung, ein weiterlaufender
    /// Regler wuerde die neue Kamera mit den alten Endpunkten fahren.
    /// </summary>
    private void ReloadPatrolForCamera()
    {
        StopPatrol(notify: false);

        var cam = _cameras[_selected];
        var patrol = SettingsStore.PatrolFor(_settings, cam.PipeName);

        FillPatrolSlots();

        if (PatrolSlotA is not null) PatrolSlotA.SelectedIndex = Math.Clamp(patrol.SlotA, 1, PtzPresetSet.SlotCount) - 1;
        if (PatrolSlotB is not null) PatrolSlotB.SelectedIndex = Math.Clamp(patrol.SlotB, 1, PtzPresetSet.SlotCount) - 1;
        if (PatrolSpeed is not null) PatrolSpeed.Value = patrol.SpeedDegPerSec;
        if (PatrolDwell is not null) PatrolDwell.Value = patrol.DwellSeconds;

        _offset = SettingsStore.TrackingOffsetFor(_settings, cam.PipeName);
        if (OffsetEnableBox is not null) OffsetEnableBox.IsChecked = !_offset.IsZero;
        if (OffsetXSlider is not null) OffsetXSlider.Value = _offset.X;
        if (OffsetYSlider is not null) OffsetYSlider.Value = _offset.Y;

        // Eine andere Kamera haelt nichts von uns: erst die naechste Aufforderung setzt wieder
        // eine Stelle, und die gemerkte darf nicht als Tatsache stehenbleiben.
        _offsetSent = null;
        _offsetWrites = 0;
        CollectOffsetAnchors();

        UpdatePatrolLabels();
        RefreshPatrolUi();
    }

    // ---------------------------------------------------------------- Bedienung

    private void PatrolSpeed_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdatePatrolLabels();
        if (_patrol is not null) RefreshPatrolUi();
    }

    private void PatrolDwell_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdatePatrolLabels();
        if (_patrol is not null) RefreshPatrolUi();
    }

    private void PatrolSlot_Changed(object sender, SelectionChangedEventArgs e)
    {
        // Die Endpunkte sind beim Start festgelegt: eine Aenderung mitten in der Fahrt wuerde den
        // laufenden Regelkreis auf halber Strecke umlenken. Wer umstellen will, stoppt erst.
        if (_patrol is not null) StopPatrol(notify: false);

        RefreshPatrolUi();
    }

    private void UpdatePatrolLabels()
    {
        if (PatrolSpeedValue is not null)
            PatrolSpeedValue.Text = Loc.F("Patrol_DegPerSec", PatrolSpeed.Value.ToString("0.#"));

        if (PatrolDwellValue is not null)
            PatrolDwellValue.Text = Loc.F("Patrol_Seconds", PatrolDwell.Value.ToString("0.#"));

        if (OffsetXValue is not null)
            OffsetXValue.Text = $"{OffsetXSlider.Value:+0.00;-0.00;0.00}";

        if (OffsetYValue is not null)
            OffsetYValue.Text = $"{OffsetYSlider.Value:+0.00;-0.00;0.00}";
    }

    private void OffsetSlider_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        // Eine neue Absicht hebt die Pause eines alten Fehlversuchs auf: der Bediener soll nicht auf
        // die Wartezeit eines Versuchs warten, den er gar nicht mehr will.
        ClearOffsetAttempt();
        UpdatePatrolLabels();
        ScheduleOffsetSave();
    }

    private void OffsetEnable_Changed(object sender, RoutedEventArgs e)
    {
        // Der Haken ist die Absicht. Beim Abwaehlen gibt die Kamera die gehaltene Stelle frei und
        // zentriert wieder selbst — sonst bliebe sie stumm auf einer Stelle stehen, die niemand mehr
        // will. Beim Anwaehlen setzt der Regler die Stelle, sobald das Tracking laeuft.
        ClearOffsetAttempt();
        if (OffsetEnableBox?.IsChecked != true) StopOffsetLoop();
        else StartOffsetLoop();

        ScheduleOffsetSave();
        RefreshPatrolUi();
    }

    private DispatcherTimer? _offsetSaveTimer;

    /// <summary>
    /// Den Versatz eine halbe Sekunde nach der letzten Aenderung speichern. Ein Reglerzug erzeugt
    /// dutzende Werte; ohne diese Bremse schriebe jeder davon die Konfigurationsdatei.
    /// </summary>
    private void ScheduleOffsetSave()
    {
        if (OffsetEnableBox is null) return;

        if (_offsetSaveTimer is null)
        {
            _offsetSaveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _offsetSaveTimer.Tick += (_, _) => { _offsetSaveTimer!.Stop(); SaveOffset(); };
        }

        _offsetSaveTimer.Stop();
        _offsetSaveTimer.Start();
    }

    private void SaveOffset()
    {
        var cam = _cameras[_selected];
        var wanted = new TrackingOffsetSettings
        {
            // Der Haken ist die Absicht: ohne ihn steht der Versatz auf 0, egal wo die Regler
            // stehen — sonst waere ein versehentlich verschobener Regler ein Dauerzustand.
            X = OffsetEnableBox.IsChecked == true ? OffsetXSlider.Value : 0,
            Y = OffsetEnableBox.IsChecked == true ? OffsetYSlider.Value : 0,
            Deadband = _offset.Deadband,
        };

        _offset = wanted.Normalized();
        SettingsStore.SetTrackingOffsetFor(_settings, cam.PipeName, _offset);

        try { SettingsStore.Save(_settings); }
        catch (Exception ex) { Log(Loc.F("Log_SettingsSaveFailed", ex.Message)); }
    }

    private void Patrol_Click(object sender, RoutedEventArgs e)
    {
        if (_patrol is not null) { StopPatrol(); return; }

        if (_patrolPaused)
        {
            // Nach einer Pause setzt „Fortsetzen" die Fahrt an der angehaltenen Stelle fort.
            _patrolPaused = false;
            _patrolReason = null;
            _patrolLastTick = DateTime.UtcNow;
            _patrolTimer?.Start();
            RefreshPatrolUi();
            Log(Loc.T("Act_PatrolResume"));
            return;
        }

        StartPatrol();
    }

    /// <summary>
    /// Die Fahrt starten. <paramref name="notify"/> steuert die Protokollzeile — ein Start aus einem
    /// HTTP-Aufruf meldet sich anders als ein Klick.
    /// </summary>
    private bool StartPatrol(bool notify = true)
    {
        var cam = _cameras[_selected];
        var set = PresetsOf(cam);

        var settings = new PatrolSettings
        {
            SlotA = PatrolSlotA.SelectedIndex + 1,
            SlotB = PatrolSlotB.SelectedIndex + 1,
            SpeedDegPerSec = PatrolSpeed.Value,
            DwellSeconds = PatrolDwell.Value,
        }.Normalized();

        var a = set.Get(settings.SlotA);
        var b = set.Get(settings.SlotB);

        if (a is null || b is null)
        {
            var empty = a is null ? settings.SlotA : settings.SlotB;
            var text = Loc.F("Patrol_MissingSlot", empty);
            PatrolState.Text = text;
            Log(text);
            return false;
        }

        var runner = new PatrolRunner(a, b, settings);
        if (runner.IsDegenerate)
        {
            // Beide Endpunkte stehen auf derselben Stelle: es gaebe eine Fahrt ohne Weg.
            PatrolState.Text = Loc.T("Patrol_SameSpot");
            Log(Loc.T("Patrol_SameSpot"));
            return false;
        }

        _patrol = runner;
        _patrolPaused = false;
        _patrolReason = null;
        _patrolSentYaw = double.NaN;
        _patrolSentPitch = double.NaN;
        _patrolStickPushed = false;
        _patrolStick.Reset();
        _patrolStickSentAt = DateTime.MinValue;
        _patrolStickErrorShown = false;
        _patrolLastTick = DateTime.UtcNow;
        _patrolTimer?.Start();

        SettingsStore.SetPatrolFor(_settings, cam.PipeName, settings);
        try { SettingsStore.Save(_settings); }
        catch (Exception ex) { Log(Loc.F("Log_SettingsSaveFailed", ex.Message)); }

        if (notify) Log(Loc.F("Act_PatrolStart", settings.SlotA, settings.SlotB));

        RefreshPatrolUi();
        return true;
    }

    /// <summary>
    /// Die Fahrt anhalten. <paramref name="reason"/> ist der Sprachschluessel des Grundes; null
    /// heisst „auf Wunsch des Bedieners" und stoppt ganz, ein Grund pausiert nur (Fortsetzen
    /// moeglich).
    /// </summary>
    private void StopPatrol(bool notify = true, string? reason = null)
    {
        if (_patrol is null && !_patrolPaused) { RefreshPatrolUi(); return; }

        _patrolTimer?.Stop();

        // Der Stick laeuft weiter, bis er losgelassen wird. Wird die Fahrt angehalten, muss er
        // sofort los — sonst wandert der Kopf nach dem Stopp weiter.
        ReleasePatrolStick();

        if (reason is null)
        {
            _patrol = null;
            _patrolPaused = false;
            _patrolReason = null;
            if (notify) Log(Loc.T("Act_PatrolStop"));
        }
        else
        {
            _patrolPaused = true;
            _patrolReason = reason;
            if (notify) Log(Loc.F("Log_PatrolHeld", Loc.T(reason)));
        }

        RefreshPatrolUi();
    }

    /// <summary>Ein manueller Eingriff am Kopf haelt die Fahrt an — sie kaempft sonst gegen den Bediener.</summary>
    private void PausePatrolForManualInput()
    {
        if (_patrol is null || _patrolPaused) return;
        StopPatrol(reason: "Patrol_HeldByManual");
    }

    /// <summary>Das Tracking braucht den Kopf fuer sich — die Fahrt haelt an, solange es laeuft.</summary>
    private void PausePatrolForTracking()
    {
        if (_patrol is null || _patrolPaused) return;
        StopPatrol(reason: "Patrol_HeldByTracking");
    }

    // ---------------------------------------------------------------- Ablauf

    /// <summary>
    /// Ein Pendel-Schritt: die befohlene Drehrate als Stick auf die Leitung legen, am Abschnittsende
    /// den Endpunkt festsetzen, Anzeige nachfuehren.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Die Fahrt wird als <b>Geschwindigkeit</b> gefahren, nicht als Kette von Zielwinkeln. Eine Folge
    /// von Stellbefehlen sieht wie ein Schrittmotor aus: jeder Stellbefehl faehrt fuer sich an und
    /// wieder ab, und ein Dutzend davon je Sekunde sind ein Dutzend kleiner Anfahrten — genau das
    /// Mikro-Ruckeln. Der Stick ist dagegen eine Vorgabe, wie schnell gedreht werden soll; die Kamera
    /// faehrt sie durchgehend.
    /// </para>
    /// <para>
    /// Der Endpunkt des Abschnitts wird trotzdem als Winkel gesetzt: die Fahrt ueber den Stick trifft
    /// ihn nur so genau wie die Skalierung des Sticks (gemessen 0,0688 Grad je Sekunde und Einheit),
    /// und die Presets sollen genau angefahren werden. Der Stellbefehl ist dann nur eine kleine
    /// Korrektur.
    /// </para>
    /// </remarks>
    private async Task PatrolStepAsync()
    {
        if (_patrol is null || _patrolPaused || _patrolBusy) return;

        var now = DateTime.UtcNow;
        var elapsed = now - _patrolLastTick;
        _patrolLastTick = now;

        // Ein Schritt, der laenger als eine halbe Sekunde gedauert hat, ist kein Zeitschritt mehr:
        // die Anwendung kam aus dem Stand zurueck (z. B. nach dem Zuklappen des Rechners). Dann
        // waere die Fahrt in einem Sprung weitergelaufen.
        if (elapsed > TimeSpan.FromSeconds(0.5)) elapsed = TimeSpan.Zero;

        var step = _patrol.Advance(elapsed);

        // Die Rate in dieselben Achsen und Vorzeichen bringen wie die Stellbefehle. Am Geraet gemessen:
        // Stick nach rechts und ein positives Gier im Stellbefehl drehen in dieselbe Richtung, ebenso
        // Stick nach oben und ein positives Nick. Deshalb dieselbe Transformation wie beim Endpunkt.
        var (wireYawRate, wirePitchRate) = _runningTransform.ApplyOperatorAxes(step.YawRate, step.PitchRate);

        _patrolBusy = true;
        try
        {
            var needsSend = _patrolStick.TryFit(wirePitchRate, wireYawRate, out var upDown, out var leftRight);

            // Das Halt-Auffrischen ist normalerweise aus (KeepAliveInterval null): ein einmal befohlener
            // Stick laeuft weiter, bis er losgelassen wird, also braucht es keine Wiederholung. Nur
            // falls der Kopf eine Stellung doch nicht haelt, wird hier in dem Abstand erneut befohlen.
            if (!needsSend && _patrolStick.IsPushed &&
                StickThrottle.KeepAliveInterval is { } interval &&
                now - _patrolStickSentAt >= interval)
            {
                needsSend = true;
            }

            if (upDown == 0 && leftRight == 0)
            {
                // Halt: der Kopf soll stehen. Der Stick wird einmal losgelassen, danach ist Schweigen
                // der richtige Befehl — ein zweites Loslassen waere eine Anfrage ohne Wirkung.
                if (_patrolStickPushed) await ReleasePatrolStickAsync();
            }
            else if (needsSend)
            {
                // Nur bei geaenderter Stellung. Dieselbe Stellung in jedem Schritt erneut zu befohlen
                // ist der Verdacht fuer das Mikro-Ruckeln: jeder Befehl kann im Kopf einen eigenen
                // kleinen Anlauf ausloesen. Siehe <see cref="StickThrottle"/>.
                if (await SendPatrolStickAsync(upDown, leftRight))
                {
                    _patrolStick.MarkSent(upDown, leftRight);
                    _patrolStickSentAt = now;
                }
            }

            if (step.ReachedEnd)
            {
                // Endpunkt des Abschnitts: den Winkel setzen. Der Stick ist hier schon los (die Rate
                // ist am Endpunkt 0), der Kopf steht also still und faehrt den Rest nicht nach.
                var (wireYaw, wirePitch) = _runningTransform.ApplyOperatorAxes(step.Yaw, step.Pitch);
                await RunAsync(Loc.T("Act_PatrolStep"), () => Client.SetAngleAsync(0, wirePitch, wireYaw));

                _patrolSentYaw = step.Yaw;
                _patrolSentPitch = step.Pitch;
                _patrolStick.Reset();
            }
        }
        finally { _patrolBusy = false; }

        RefreshPatrolUi();
    }

    /// <summary>Die Drehrate der Fahrt als Stick auf die Leitung legen.</summary>
    /// <remarks>
    /// Ohne <see cref="RunAsync"/>: das meldet jeden Befehl, und bei vielen Befehlen je Sekunde waere
    /// das Protokoll unlesbar. Ein Fehler wird gemeldet — aber nur der erste je Fahrt.
    /// </remarks>
    /// <returns>Wahr, wenn der Befehl angenommen wurde — nur dann gilt die Stellung als befohlen.</returns>
    private async Task<bool> SendPatrolStickAsync(int upDown, int leftRight)
    {
        try
        {
            var response = await Client.SetStickAsync(upDown, leftRight, quiet: true);

            if (response is { Ok: false })
            {
                ReportPatrolStickFailure(response.Error ?? response.Detail);
                return false;
            }

            _patrolStickPushed = true;
            return true;
        }
        catch (Exception ex)
        {
            ReportPatrolStickFailure(ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Den Fahr-Stick loslassen. Ohne das faehrt der Kopf nach dem Ende der Fahrt weiter: ein
    /// Stick-Befehl gilt, bis er widerrufen wird.
    /// </summary>
    private async Task ReleasePatrolStickAsync()
    {
        _patrolStickPushed = false;
        _patrolStick.Release();

        try { await Client.SetStickAsync(0, 0, quiet: true); }
        catch (Exception ex) { ReportPatrolStickFailure(ex.Message); }
    }

    /// <summary>Den Fahr-Stick loslassen, wenn kein Warten moeglich ist (Anhalten, Trennen).</summary>
    private void ReleasePatrolStick()
    {
        if (!_patrolStickPushed) return;
        _patrolStickPushed = false;
        _ = ReleasePatrolStickAsync();
    }

    /// <summary>Ein abgelehnter Fahr-Stick. Nur der erste je Fahrt steht im Protokoll.</summary>
    private void ReportPatrolStickFailure(string? message)
    {
        if (_patrolStickErrorShown) return;
        _patrolStickErrorShown = true;
        Log(Loc.F("Log_PatrolStickFailed", message ?? "?"));
    }

    /// <summary>
    /// Die gewuenschte Bildkomposition setzen (<c>cmd 244</c>): die Kamera haelt die verfolgte Person
    /// danach mit ihrer EIGENEN Regelschleife an dieser Stelle — die neun festen Positionen der
    /// Insta360-App stehen hinter genau diesem Befehl.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Gesetzt, nicht geregelt.</b> Der fruehere Weg — der PC rechnet aus dem gemeldeten Rechteck
    /// einen Winkel und schickt ihn als Stellbefehl nach — ist am Geraet gemessen worden und wackelt:
    /// die Kamera regelt beim Deep Tracking selbst gegen, und zwei Regler auf derselben Achse
    /// schaukeln sich auf. Die Stelle wird deshalb einmal gesetzt; das Nachfuehren macht die Kamera.
    /// </para>
    /// <para>
    /// Ein neuer Befehl geht nur raus, wenn der Bediener den Regler weiterstellt oder die Person
    /// wirklich naeher/weiter kommt. Sonst gilt: <b>geschwiegen</b>. Der frueher hier stehende Weg,
    /// die gemeldete Personengroesse mitzufuehren, war der Fehler: sie streut auch bei stehender
    /// Person, und jedes Nachsetzen ist fuer die Kamera ein Neuanfang ihrer Regelung.
    /// </para>
    /// </remarks>
    private async Task OffsetStepAsync()
    {
        if (_offsetBusy) return;
        if (OffsetEnableBox.IsChecked != true) return;

        // Waehrend die Fahrt den Kopf ueber den Stick dreht, haelt der Versatz still. Sonst fahren
        // zwei Regler auf derselben Achse: die Fahrt sagt „so schnell drehen", das Halten sagt „an
        // dieser Stelle stehen" — und die Kamera fuehrt beide Befehle gegeneinander aus.
        if (_patrolTimer?.IsEnabled == true) return;

        var cam = _cameras[_selected];
        if (cam.Status?.Track is not { Tracking: true, HasBox: true } track) return;

        // Hat die Kamera sich bewegt, seit wir ihr die Stelle gegeben haben? Das ist der einzige
        // Nachweis, den es fuer diesen Befehl gibt (sie meldet die Komposition nicht zurueck).
        NoticeReframing(track);

        if (_offset.IsZero)
        {
            // Versatz zurueckgenommen: die Kamera darf wieder selbst zentrieren. Wir geben den Marker
            // auf die Mitte der neun App-Positionen — das ist ihre unverschobene Stelle; ohne sie
            // zentriert sie ohnehin selbst.
            if (_offsetSent is null) return;
            var release = TrackingComposition.Rect(TrackingComposition.CenterX, TrackingComposition.CenterY);
            if (OffsetStepBlocked(release)) return;
            await WriteOffsetAsync(release, releasing: true);
            return;
        }

        // Auf das gemeldete Rechteck wird hier nur noch gewartet (Tracking muss stehen), nicht mehr
        // gerechnet: Groesse und Punkt kommen aus der App-Geometrie, nicht aus der Person (siehe
        // TrackingComposition - mit der Personengroesse im Befehl bewegt die Kamera sich nicht).
        var place = TrackingOffset.Composition(_offset, _runningTransform);

        // Steht dieselbe Stelle schon, waere ein zweiter Befehl eine Anfrage ohne Wirkung.
        if (_offsetSent is { } sent && SamePlace(sent, place, _offset.Deadband)) return;

        // Und eine Stelle, die zuletzt nicht ankam, wird nicht im Takt der Schleife wiederholt:
        // jedes Neusetzen ist fuer die Kamera der Anfang einer neuen Regelung — genau das ruckelt.
        if (OffsetStepBlocked(place)) return;

        await WriteOffsetAsync(place, releasing: false);
    }

    /// <summary>
    /// Wahr, wenn dieselbe Stelle gerade erst vergeblich geschickt wurde und die Pause noch laeuft.
    /// Gilt nur fuer die <b>gleiche</b> Stelle: stellt der Bediener den Regler weiter, geht der neue
    /// Wert sofort raus — sonst muesste er auf eine Pause warten, die ihn nichts angeht.
    /// </summary>
    private bool OffsetStepBlocked((double X, double Y, double W, double H) place)
        => _offsetAttemptFailed
           && _offsetLastTry is { } last
           && SamePlace(last, place, _offset.Deadband)
           && Environment.TickCount64 < _offsetRetryAt;

    /// <summary>
    /// Den Fehlschlag-Zustand loeschen: eine neue Absicht (Regler bewegt, Tracking neu, Versatz aus)
    /// darf nicht auf die Pause eines alten Versuchs warten.
    /// </summary>
    private void ClearOffsetAttempt()
    {
        _offsetAttemptFailed = false;
        _offsetLastTry = null;
        _offsetRetryAt = 0;
    }

    /// <summary>Wahr, wenn zwei Stellen so nah beieinander liegen, dass ein Neusetzen nichts aendert.</summary>
    private static bool SamePlace(TrackingBox sent, (double X, double Y, double W, double H) place, double tolerance)
        => Math.Abs(sent.X - place.X) <= tolerance
        && Math.Abs(sent.Y - place.Y) <= tolerance
        && Math.Abs(sent.W - place.W) <= tolerance
        && Math.Abs(sent.H - place.H) <= tolerance;

    /// <summary>
    /// Die Stelle an die Kamera geben und den gemerkten Zustand aus dem bilden, was sie zurueckmeldet.
    /// Abweichungen meldet <see cref="RunAsync"/> ins Protokoll — eine Kamera, die die Stelle nicht
    /// uebernimmt, ist damit nachlesbar statt raetselhaft.
    /// </summary>
    private async Task WriteOffsetAsync((double X, double Y, double W, double H) place, bool releasing)
    {
        _offsetBusy = true;
        bool ok;
        try
        {
            // Der Dienst erwartet den <b>Zielpunkt</b> (die Stelle, an der die Mitte der Person sitzen
            // soll) und baut das Marker-Rechteck selbst - hier liegt das Rechteck vor, also wird der
            // Punkt daraus zurueckgerechnet. Ohne das laege die Stelle um einen halben Marker daneben
            // (x 0.03, y 0.05), weil der Dienst den Punkt sonst noch einmal um den Marker verschiebt.
            double pointX = place.X + place.W / 2;
            double pointY = place.Y + place.H / 2;
            ok = await RunAsync(Loc.T(releasing ? "Act_OffsetRelease" : "Act_OffsetHold"),
                () => Client.SetCompositionAsync(pointX, pointY, place.W, place.H, quiet: true));
        }
        finally { _offsetBusy = false; }

        if (ok)
        {
            _offsetSent = releasing ? null : new TrackingBox(place.X, place.Y, place.W, place.H);
            if (!releasing)
            {
                _offsetWrites++;
                // Den jetzigen Stand als Bezug nehmen: ob die Kamera sich bewegt, ist der einzige
                // Nachweis, dass sie die neue Stelle uebernommen hat.
                MarkReframePending(CurrentTrackState());
            }
            ClearOffsetAttempt();
        }
        else
        {
            // Nicht angekommen (die Kamera meldet die Stelle nicht zurueck): nicht im Takt der
            // Schleife weiterprobieren, sondern mit wachsender Pause erneut — hoechstens eine
            // Anfrage je Sekunde statt vier, und nie zwei Neuanfaenge der Kamera-Regelung hintereinander.
            _offsetLastTry = new TrackingBox(place.X, place.Y, place.W, place.H);
            _offsetAttemptFailed = true;
            var backoff = OffsetRetryMin.TotalMilliseconds * (1 << Math.Min(_offsetFailures, 3));
            _offsetRetryAt = Environment.TickCount64
                + (long)Math.Min(backoff, OffsetRetryMax.TotalMilliseconds);
            _offsetFailures = Math.Min(_offsetFailures + 1, 3);
        }

        RefreshPatrolUi();
    }

    /// <summary>Wie oft die Stelle hintereinander nicht ankam — Grundlage der wachsenden Pause.</summary>
    private int _offsetFailures;

    /// <summary>
    /// Wo die Person stand, als wir der Kamera die neue Stelle gegeben haben, und ob sie sich seitdem
    /// bewegt hat. <c>cmd 244</c> wird von der Kamera nur quittiert — sie meldet die Komposition
    /// <b>nicht</b> zurueck (gemessen 07.12.2026: <c>code=200</c> ohne Rechteck, keine
    /// <c>8318</c>-Meldung). Ob sie die Stelle <b>haelt</b>, zeigt allein die Neuausrichtung: am
    /// Geraet sprang das Rechteck dabei um 0,05 bis 0,25 - also weit ueber das Zittern der Messung.
    /// </summary>
    private TrackingBox? _offsetReframeFrom;
    private bool _offsetReframed;

    /// <summary>Ab hier gilt eine Bewegung des Rechtecks als Neuausrichtung der Kamera.</summary>
    private const double ReframeTolerance = 0.02;

    /// <summary>
    /// Eine Neueinstellung vormerken: der jetzige Stand der Person wird der Bezug, an dem die
    /// Neuausrichtung gemessen wird.
    /// </summary>
    private void MarkReframePending(LunaTrackState? track)
    {
        _offsetReframed = false;
        _offsetReframeFrom = track is { HasBox: true }
            ? new TrackingBox(track.X!.Value, track.Y!.Value, track.W!.Value, track.H!.Value)
            : null;
    }

    /// <summary>Pruefen, ob die Kamera sich seit dem Setzen bewegt hat. Eine Neuausrichtung laesst die Mitte
    /// des Rechtecks springen; ohne sie bleibt sie stehen und die Stelle wird nicht gehalten.
    /// </summary>
    private void NoticeReframing(LunaTrackState track)
    {
        if (_offsetReframed || _offsetReframeFrom is not { } from || !track.HasBox) return;

        var now = new TrackingBox(track.X!.Value, track.Y!.Value, track.W!.Value, track.H!.Value);
        double moved = Math.Max(Math.Abs(now.CenterX - from.CenterX), Math.Abs(now.CenterY - from.CenterY));
        if (moved >= ReframeTolerance)
        {
            _offsetReframed = true;
            _offsetReframeFrom = null;
        }
    }

    /// <summary>Der Tracking-Stand der gewaehlten Kamera, oder <c>null</c>, wenn keiner da ist.</summary>
    private LunaTrackState? CurrentTrackState()
        => _selected >= 0 && _selected < _cameras.Count ? _cameras[_selected].Status?.Track : null;

    /// <summary>
    /// Der Anker, auf dem der Versatz gerade steht — „Mitte", wenn gar kein Versatz laeuft.
    /// </summary>
    private CompositionAnchor? CurrentOffsetAnchor()
        => _offset.IsZero
            ? CompositionAnchor.Center
            : TrackingComposition.Nearest(
                TrackingComposition.CenterX + _offset.X, TrackingComposition.CenterY + _offset.Y);

    /// <summary>
    /// Die neun Anker-Knoepfe einsammeln. Ihre Lage steht im <c>Tag</c> jedes Knopfes, damit Anzeige
    /// und Befehl nicht zwei Listen sind, die auseinanderlaufen koennen.
    /// </summary>
    private void CollectOffsetAnchors()
    {
        if (OffsetAnchorGrid is null) return;

        _anchorButtons.Clear();
        foreach (var button in OffsetAnchorGrid.Children.OfType<Button>())
        {
            if (button.Tag is string tag && Enum.TryParse<CompositionAnchor>(tag, out var anchor))
            {
                _anchorButtons.Add((anchor, button));
            }
        }
    }

    /// <summary>
    /// Ein Anker-Knopf: die neun festen Positionen, die die Insta360-App ebenfalls anbietet. Der
    /// Knopf stellt nur die beiden Regler — gesendet wird danach aus derselben Rechnung wie bei
    /// freier Feinjustage, damit es genau einen Weg zur Kamera gibt.
    /// </summary>
    private void OffsetAnchor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string tag }
            || !Enum.TryParse<CompositionAnchor>(tag, out var anchor))
        {
            return;
        }

        var (x, y) = TrackingComposition.AnchorPoint(anchor);

        // Der Wert wird ueber den Regler gesetzt, nicht daneben: nur so speichert ihn derselbe Weg
        // wie eine Handbewegung, und die Anzeige zeigt denselben Zustand. Der Regler ist der Versatz
        // gegen die Mitte der App-Positionen, nicht gegen 0.5 (siehe TrackingComposition).
        if (OffsetXSlider is not null) OffsetXSlider.Value = x - TrackingComposition.CenterX;
        if (OffsetYSlider is not null) OffsetYSlider.Value = y - TrackingComposition.CenterY;

        UpdatePatrolLabels();
        StartOffsetLoop();
        RefreshPatrolUi();
    }

    // ---------------------------------------------------------------- Anzeige

    /// <summary>Knopf, Anzeige und Farben auf den Zustand bringen.</summary>
    private void RefreshPatrolUi()
    {
        if (PatrolBtn is null) return;

        RefreshOffsetState();

        var running = _patrol is not null && !_patrolPaused;

        PatrolBtn.Content = running || _patrolPaused ? Loc.T("Btn_PatrolStop") : Loc.T("Btn_PatrolStart");

        // Waehrend der Fahrt sind die Endpunkte gesperrt: ein Umstellen mitten in der Fahrt wuerde
        // den laufenden Regelkreis auf halber Strecke umlenken.
        PatrolSlotA.IsEnabled = PatrolSlotB.IsEnabled = !running && !_patrolPaused;
        PatrolSpeed.IsEnabled = PatrolDwell.IsEnabled = !running && !_patrolPaused;

        if (_patrol is null)
        {
            PatrolState.Text = _patrolPaused ? Loc.T("Patrol_PausedHint") : Loc.T("Patrol_Idle");
            return;
        }

        if (_patrolPaused)
        {
            PatrolState.Text = Loc.F("Patrol_Paused", Loc.T(_patrolReason ?? "Patrol_HeldByManual"));
            return;
        }

        PatrolState.Text = Loc.F("Patrol_Running",
            _patrol.Settings.SlotA, _patrol.Settings.SlotB,
            _patrol.Settings.SpeedDegPerSec.ToString("0.#"),
            _patrol.Settings.DwellSeconds.ToString("0.#"),
            _patrol.CycleTime.TotalSeconds.ToString("0"));
    }

    /// <summary>
    /// Eine Zeile darueber, was der Versatz gerade tut. Ohne sie blieb „wirkt nicht" raetselhaft:
    /// man sieht nicht, ob der Regler aus ist, auf Tracking wartet, im Totband steht oder Schritte
    /// sendet, die die Kamera nicht umsetzt.
    /// </summary>
    private void RefreshOffsetState()
    {
        if (OffsetStateText is null || OffsetEnableBox is null) return;

        var cam = _selected >= 0 && _selected < _cameras.Count ? _cameras[_selected] : null;
        var tracking = cam?.Status?.Track is { Tracking: true, HasBox: true };

        OffsetStateText.Text =
            OffsetEnableBox.IsChecked != true ? Loc.T("Off_StateOff")
            : _offset.IsZero ? Loc.T("Off_StateZero")
            : !tracking ? Loc.T("Off_StateNoTrack")
            : _offsetAttemptFailed ? Loc.T("Off_StateFailed")
            : _offsetSent is null ? Loc.T("Off_StateWaiting")
            : _offsetReframed
                ? Loc.F("Off_StateReframed", OffsetAnchorName(), _offsetWrites)
                : Loc.F("Off_StateSetOnly", OffsetAnchorName(), _offsetWrites);

        RefreshOffsetAnchorUi(tracking);
    }

    /// <summary>Der Name des Ankers, auf dem der Versatz steht („Mitte", wenn er ohne Versatz laeuft).</summary>
    private string OffsetAnchorName()
        => CurrentOffsetAnchor() is { } anchor
            ? Loc.T($"Off_Anchor_{anchor}")
            : Loc.T("Off_Anchor_Custom");

    /// <summary>
    /// Die neun Anker-Knoepfe: der getroffene ist hervorgehoben, die anderen treten zurueck. Ohne
    /// laufendes Tracking sind sie gesperrt — es gibt dann keine Person, die man halten koennte.
    /// </summary>
    private void RefreshOffsetAnchorUi(bool? tracking = null)
    {
        if (_anchorButtons.Count == 0) CollectOffsetAnchors();
        if (_anchorButtons.Count == 0) return;

        tracking ??= _selected >= 0 && _selected < _cameras.Count
            && _cameras[_selected].Status?.Track is { Tracking: true, HasBox: true };

        var usable = OffsetEnableBox?.IsChecked == true && tracking == true;
        var here = CurrentOffsetAnchor();

        foreach (var (anchor, button) in _anchorButtons)
        {
            button.IsEnabled = usable;
            button.Opacity = anchor == here ? 1.0 : 0.55;
        }
    }

    /// <summary>
    /// Die Fahrt als eine Zeile fuer <c>/api/status</c> — null, wenn sie aus ist. Ein Regie-Skript
    /// soll „aus" von „das Feld kennt der Dienst nicht" unterscheiden koennen.
    /// </summary>
    private string? PatrolDescription()
        => _patrol is null
            ? null
            : Loc.F("Patrol_Running",
                _patrol.Settings.SlotA, _patrol.Settings.SlotB,
                _patrol.Settings.SpeedDegPerSec.ToString("0.#"),
                _patrol.Settings.DwellSeconds.ToString("0.#"),
                _patrol.CycleTime.TotalSeconds.ToString("0"));

    /// <summary>
    /// Der gehaltene Versatz als eine Zeile fuer <c>/api/status</c> — null, wenn tracking aus ist
    /// oder kein Versatz laeuft.
    /// </summary>
    private string? TrackingOffsetDescription()
        => _offset.IsZero || OffsetEnableBox.IsChecked != true ? null : _offset.Describe();

    /// <summary>Alles anhalten, was in diesem Teil laeuft (Fenster schliesst, Dienst weg).</summary>
    private void StopPatrolWork()
    {
        _patrolTimer?.Stop();
        _offsetTimer?.Stop();
        _patrol = null;
        _patrolPaused = false;
        _patrolBusy = false;
        _offsetBusy = false;
    }

    /// <summary>
    /// Den Versatz-Regler laufen lassen. Er laeuft nur, solange das Deep Tracking an ist — ohne
    /// Tracking gibt es kein Rechteck und keine Person, die zu halten waere.
    /// </summary>
    private void StartOffsetLoop()
    {
        if (OffsetEnableBox?.IsChecked != true) return;
        _offsetTimer?.Start();
    }

    private void StopOffsetLoop()
    {
        _offsetTimer?.Stop();
        ClearOffsetAttempt();
        _offsetReframed = false;
        _offsetReframeFrom = null;

        // Die gehaltene Stelle gehoert zur Sitzung. Steht das Tracking nicht mehr, gibt die Kamera
        // sie frei (Mitte) und zentriert beim naechsten Mal wieder selbst; die gemerkte Stelle waere
        // sonst beim Wiedereinstieg eine Behauptung ueber einen Zustand, den niemand gesetzt hat.
        if (_offsetSent is not null)
        {
            _offsetSent = null;
            _offsetWrites = 0;
            _ = ReleaseOffsetAsync();
        }
    }

    /// <summary>Die Kamera aus der gehaltenen Stelle entlassen (Mitte) — Marker auf die App-Mitte.</summary>
    private async Task ReleaseOffsetAsync()
    {
        if (_offsetBusy) return;

        await WriteOffsetAsync(
            TrackingComposition.Rect(TrackingComposition.CenterX, TrackingComposition.CenterY),
            releasing: true);
    }
}

