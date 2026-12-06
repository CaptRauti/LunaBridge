using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using LunaBridge.Core.Http;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Patrol;
using LunaBridge.Core.Presets;

namespace LunaBridge.Client;

/// <summary>
/// Punkt 7 der Wunschliste: die weiche Pendelfahrt zwischen zwei Presets und der
/// Kompositions-Versatz beim Deep Tracking.
/// </summary>
/// <remarks>
/// <para>
/// Getrennt von <c>MainWindow.Studio.cs</c>, weil beides eigene Uhren mitbringt: die Fahrt einen
/// Zeitschritt alle 100 ms, der Versatz einen alle 250 ms. Beide Uhren schicken Befehle auf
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
    /// <summary>Zeitschritt der Pendelfahrt. Feiner als der Sekundentakt: 6 Grad/s waeren sonst 6-Grad-Spruenge.</summary>
    private static readonly TimeSpan PatrolStepInterval = TimeSpan.FromMilliseconds(100);

    /// <summary>Zeitschritt des Tracking-Versatzes. Groeber, weil die Kamera selbst nachregelt und Zeit braucht.</summary>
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

    private DateTime _patrolLastTick = DateTime.UtcNow;

    // --- Kompositions-Versatz -------------------------------------------------

    private TrackingOffsetSettings _offset = new();

    /// <summary>Die zuletzt befohlene Kopfstellung — Ausgangspunkt fuer die kleinen Nachfuehr-Schritte.</summary>
    private double _offsetYaw, _offsetPitch;

    /// <summary>Wahr, sobald eine Kopfstellung gelesen wurde; ohne sie wird der Versatz nicht geregelt.</summary>
    private bool _offsetHasBase;

    /// <summary>Wahr, solange ein Versatz-Schritt auf der Leitung liegt.</summary>
    private bool _offsetBusy;

    private DateTime _offsetLastTick = DateTime.UtcNow;

    /// <summary>Wahr, wenn der Hinweis „Versatz braucht eine Grundstellung" schon im Protokoll steht.</summary>
    private bool _offsetHintLogged;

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
        _offsetHasBase = false;
        _offsetHintLogged = false;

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
        UpdatePatrolLabels();
        ScheduleOffsetSave();
    }

    private void OffsetEnable_Changed(object sender, RoutedEventArgs e)
    {
        _offsetHasBase = false;
        ScheduleOffsetSave();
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
            DegreesPerUnit = _offset.DegreesPerUnit,
            MaxRateDegPerSec = _offset.MaxRateDegPerSec,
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

    /// <summary>Ein Pendel-Schritt: rechnen, auf die Leitung legen, Anzeige nachfuehren.</summary>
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

        // Im Halt steht die Stellung still; sie noch einmal zu schicken waere eine Anfrage ohne
        // Wirkung alle 100 ms.
        if (Math.Abs(step.Yaw - _patrolSentYaw) < 1e-6 && Math.Abs(step.Pitch - _patrolSentPitch) < 1e-6)
        {
            RefreshPatrolUi();
            return;
        }

        _patrolBusy = true;
        try
        {
            var (wireYaw, wirePitch) = _runningTransform.ApplyOperatorAxes(step.Yaw, step.Pitch);

            await RunAsync(Loc.T("Act_PatrolStep"),
                () => Client.SetAngleAsync(0, wirePitch, wireYaw));

            _patrolSentYaw = step.Yaw;
            _patrolSentPitch = step.Pitch;
        }
        finally { _patrolBusy = false; }

        RefreshPatrolUi();
    }

    /// <summary>
    /// Ein Schritt des Kompositions-Versatzes: aus dem gemeldeten Rechteck den Nachfuehr-Winkel
    /// rechnen und den Kopf um genau diesen Betrag weiterdrehen.
    /// </summary>
    /// <remarks>
    /// Der Versatz ist ein kleiner Betrag auf die ZULETZT befohlene Stellung, keine absolute
    /// Vorgabe: der Dienst meldet im Sekundentakt keinen Winkel, und die Kamera dreht beim Tracking
    /// selbst mit. Wie die Kamera auf die Nachfuehrung antwortet, steht im Handbuch unter „Stand der
    /// Pruefung" — die Rechnung ist geprueft, das Ergebnis am Geraet nicht.
    /// </remarks>
    private async Task OffsetStepAsync()
    {
        if (_offsetBusy) return;
        if (OffsetEnableBox.IsChecked != true) return;
        if (_offset.IsZero) return;

        var cam = _cameras[_selected];
        if (cam.Status?.Track is not { Tracking: true, HasBox: true } track) return;

        if (!_offsetHasBase)
        {
            // Ohne Grundstellung waere der erste Schritt eine absolute Vorgabe aus dem Nichts: der
            // Kopf springt dann auf einen Winkel, den niemand gewollt hat. Also erst die Stellung
            // holen (das tut „Winkel lesen" — und der Hinweis steht einmal im Protokoll).
            if (!_offsetHintLogged)
            {
                _offsetHintLogged = true;
                Log(Loc.T("Log_OffsetNeedsAngle"));
            }
            return;
        }

        var now = DateTime.UtcNow;
        var elapsed = now - _offsetLastTick;
        _offsetLastTick = now;
        if (elapsed > TimeSpan.FromSeconds(0.5)) elapsed = TimeSpan.Zero;

        var box = new TrackingBox(track.X!.Value, track.Y!.Value, track.W!.Value, track.H!.Value);
        var nudge = TrackingOffset.Step(box, _offset, _runningTransform, elapsed);
        if (nudge.InDeadband) return;

        // Die Summe wird begrenzt: kann die Kamera den Fehler nicht abbauen (weil ihr eigener
        // Regler dagegen haelt), darf der Versatz nicht endlos weiterlaufen — sonst wandert der
        // Kopf ueber die Grenze hinaus und die Fahrt endet an einem Anschlag.
        var nextYaw = Math.Clamp(_offsetYaw + nudge.YawDelta,
            -TrackingOffsetSettings.MaxHoldDegrees, TrackingOffsetSettings.MaxHoldDegrees);
        var nextPitch = Math.Clamp(_offsetPitch + nudge.PitchDelta,
            -TrackingOffsetSettings.MaxHoldDegrees, TrackingOffsetSettings.MaxHoldDegrees);

        if (Math.Abs(nextYaw - _offsetYaw) < 1e-6 && Math.Abs(nextPitch - _offsetPitch) < 1e-6) return;

        _offsetBusy = true;
        try
        {
            await RunAsync(Loc.T("Act_OffsetStep"),
                () => Client.SetAngleAsync(0, nextPitch, nextYaw));

            _offsetYaw = nextYaw;
            _offsetPitch = nextPitch;
        }
        finally { _offsetBusy = false; }

        RefreshPatrolUi();
    }

    /// <summary>Der Bediener hat eine Kopfstellung gelesen — das ist die Grundstellung des Versatzes.</summary>
    private void NoteOffsetBase(double yaw, double pitch)
    {
        _offsetYaw = yaw;
        _offsetPitch = pitch;
        _offsetHasBase = true;
        _offsetHintLogged = false;
    }

    // ---------------------------------------------------------------- Anzeige

    /// <summary>Knopf, Anzeige und Farben auf den Zustand bringen.</summary>
    private void RefreshPatrolUi()
    {
        if (PatrolBtn is null) return;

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
    /// Tracking gibt es kein Rechteck und keine Person, die zu versetzen waere.
    /// </summary>
    private void StartOffsetLoop()
    {
        if (OffsetEnableBox?.IsChecked != true || _offset.IsZero) return;
        _offsetLastTick = DateTime.UtcNow;
        _offsetTimer?.Start();
    }

    private void StopOffsetLoop() => _offsetTimer?.Stop();
}
