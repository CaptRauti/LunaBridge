using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using LunaBridge.Core.Http;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Ndi;
using LunaBridge.Core.Presets;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Client;

/// <summary>
/// Studio-Teil des Hauptfensters: PTZ-Presets, der lokale Steuer-Endpoint (Stream Deck, Companion)
/// und die Anzeige von Aufnahme und NDI-Tally am Bild.
/// </summary>
/// <remarks>
/// Bewusst eine eigene Datei neben <c>MainWindow.xaml.cs</c>: das ist kein Fensteraufbau, sondern
/// eine Bedienschicht darueber. Alles, was hier passiert, geht durch dieselben Wege wie ein Klick
/// des Bedieners — <see cref="RunAsync"/> fuer Befehle, dieselben Anzeigefunktionen fuer die
/// Rueckmeldung. Ein Endpoint, der die Kamera auf einem zweiten Weg anspricht, wuerde frueher oder
/// spaeter etwas anderes tun als das Fenster daneben.
/// </remarks>
public partial class MainWindow
{
    /// <summary>
    /// Wie weit der zuletzt gelesene Winkel von einem Preset abweichen darf, damit der Slot noch
    /// als "angefahren" gilt. Die Kamera faehrt auf Zehntelgrad genau; ein halbes Grad ist enger
    /// als jede Handbewegung und weiter als das Nachlaufen der Regelung.
    /// </summary>
    private const double ActivePresetTolerance = 0.5;

    /// <summary>Die sechs Preset-Knoepfe der Leiste, nach Slot-Nummer.</summary>
    private readonly Dictionary<int, Button> _presetButtons = new();

    private LocalControlServer? _localControl;

    // Rahmenfarben an einer Stelle: Rahmen und Abzeichen muessen dieselbe Lage gleich zeigen.
    private static readonly Brush FrameRecording = Freeze(Color.FromRgb(0xC6, 0x28, 0x28));
    private static readonly Brush FrameProgram = Freeze(Color.FromRgb(0x2E, 0x7D, 0x32));
    private static readonly Brush FramePreview = Freeze(Color.FromRgb(0xE6, 0x8A, 0x00));

    private static Brush Freeze(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    // ------------------------------------------------------------------ Aufbau

    /// <summary>
    /// Haengt die Preset-Leiste ins Fenster und startet den Steuer-Endpoint, wenn er eingeschaltet
    /// ist. Wird einmal am Ende des Konstruktors aufgerufen.
    /// </summary>
    private void InitStudio()
    {
        for (var slot = 1; slot <= PtzPresetSet.SlotCount; slot++)
        {
            var number = slot;
            var button = new Button
            {
                MinWidth = 78,
                Margin = new Thickness(0, 0, 6, 6),
                Padding = new Thickness(8, 4, 8, 4),
            };
            button.Click += (_, _) => _ = RecallPresetAsync(number);
            button.MouseRightButtonUp += (_, _) => OpenPresetMenu(button, number);
            _presetButtons[number] = button;
            PresetBar.Children.Add(button);
        }

        RefreshPresetBar();
        ApplyLocalControlSetting();
        InitPatrol();
    }

    /// <summary>Der Preset-Satz der gewaehlten Kamera. Schluessel ist der Pipe-Name: er ist die
    /// stabile Kennung eines Kamera-Kanals, waehrend der Listenplatz sich aendern kann.</summary>
    private PtzPresetSet PresetsOf(CameraEntry cam) => SettingsStore.PresetsFor(_settings, cam.PipeName);

    /// <summary>
    /// Zeichnet die sechs Knoepfe neu: Beschriftung, Tooltip, Hervorhebung des angefahrenen Slots.
    /// </summary>
    private void RefreshPresetBar()
    {
        var cam = _cameras[_selected];
        var set = PresetsOf(cam);
        var active = ActivePresetSlot(cam);

        foreach (var (slot, button) in _presetButtons)
        {
            var preset = set.Get(slot);
            if (preset is null)
            {
                button.Content = Loc.F("Preset_SlotEmpty", slot);
                button.ToolTip = Loc.F("Preset_TipEmpty", slot);
            }
            else
            {
                button.Content = preset.DisplayName.Length > 0
                    ? Loc.F("Preset_SlotNamed", preset.DisplayName, slot)
                    : Loc.F("Preset_SlotEmpty", slot);
                button.ToolTip = Loc.F("Preset_TipNamed", slot, preset.Describe());
            }

            // Fett statt einer zweiten Farbe: die Rahmenfarben am Bild gehoeren dem Tally, und ein
            // Slot darf nicht wie "auf Sendung" aussehen, nur weil er angefahren ist.
            button.FontWeight = slot == active ? FontWeights.Bold : FontWeights.Normal;
        }
    }

    /// <summary>Rahmen und Abzeichen am Vorschaubild (Block A3).</summary>
    private void UpdateStudioUi()
    {
        var status = _cameras[_selected].Status;
        var recording = status?.Capture?.Capturing == true;

        // Erst deuten, dann malen: "der Dienst sagt nichts ueber Tally" ist keine Aussage und darf
        // nicht als "niemand greift ab" erscheinen. Ein gruener Rahmen waere hier eine Behauptung.
        var known = NdiTallyText.TryParse(status?.NdiTally, out var tally);
        var onProgram = known && tally == NdiTally.Program;
        var onPreview = known && tally == NdiTally.Preview;

        PreviewFrame.BorderBrush = recording ? FrameRecording
            : onProgram ? FrameProgram
            : onPreview ? FramePreview
            : Brushes.Transparent;

        RecBadge.Visibility = recording ? Visibility.Visible : Visibility.Collapsed;
        RecBadge.ToolTip = recording ? status?.Capture?.Text : null;

        if (onProgram || onPreview)
        {
            TallyBadgeText.Text = Loc.T(onProgram ? "Tally_Program" : "Tally_Preview");
            TallyBadge.Background = onProgram ? FrameProgram : FramePreview;
            TallyBadge.ToolTip = Loc.T(onProgram ? "Tip_TallyProgram" : "Tip_TallyPreview");
            TallyBadge.Visibility = Visibility.Visible;
        }
        else
        {
            TallyBadge.Visibility = Visibility.Collapsed;
            TallyBadge.ToolTip = status is null ? Loc.T("Tip_TallyUnknown") : Loc.T("Tip_TallyOff");
        }
    }

    /// <summary>
    /// Welcher Slot gerade angefahren ist — abgeleitet, nicht gemerkt.
    /// </summary>
    /// <remarks>
    /// Verglichen wird der zuletzt von der Kamera gelesene Winkel mit den gespeicherten Presets.
    /// Nach einer Handbewegung am Gimbal passt keiner mehr, und die Hervorhebung faellt von selbst
    /// zurueck. Ein gemerktes "aktives Preset" wuerde dagegen weiterleuchten, obwohl der Kopf
    /// laengst woanders steht. Ohne Messung (leere Winkelzeile) wird nichts behauptet.
    /// </remarks>
    private int ActivePresetSlot(CameraEntry cam)
    {
        if (!cam.Client.IsConnected || string.IsNullOrWhiteSpace(AngleValue.Text)) return 0;

        foreach (var (slot, preset) in PresetsOf(cam).Filled())
        {
            if (Math.Abs(preset.Yaw - YawSlider.Value) <= ActivePresetTolerance &&
                Math.Abs(preset.Pitch - PitchSlider.Value) <= ActivePresetTolerance)
            {
                return slot;
            }
        }
        return 0;
    }

    // ------------------------------------------------------------------ Presets: anfahren, speichern, verwalten

    private async Task<bool> RecallPresetAsync(int slot)
    {
        var cam = _cameras[_selected];
        var preset = PresetsOf(cam).Get(slot);
        if (preset is null)
        {
            Log(Loc.F("Rep_PresetEmpty", slot));
            return false;
        }

        // Reihenfolge: erst das Objektiv, dann Winkel und Zoom. Die Telelinse verschiebt das ganze
        // Zoom-Fenster — ein "6x" aus dem Weitwinkel ist hinterher eine andere Bildgroesse.
        if (!string.IsNullOrWhiteSpace(preset.Lens) && preset.Lens != CurrentLensId)
        {
            if (preset.Lens == LunaPhotography.TeleZoom.Id) LensTele.IsChecked = true;
            else LensWide.IsChecked = true;
        }

        // Die gespeicherten Winkel sind Bediener-Winkel, genau wie die Regler. Bei gedrehtem oder
        // gespiegeltem Bild dreht der Client sie auf dem Weg zur Kamera um — sonst faehrt ein als
        // "nach links" gespeichertes Preset bei aktiver Spiegelung nach rechts.
        var (wireYaw, wirePitch) = _runningTransform.ApplyOperatorAxes(preset.Yaw, preset.Pitch);

        // Ein Preset faehrt den Kopf: die Pendelfahrt haelt an, statt gegen den Sprung zu regeln.
        PausePatrolForManualInput();

        await RunAsync(Loc.F("Act_PresetRecall", slot),
                       () => Client.SetAngleAsync(0, wirePitch, wireYaw));

        // Die befohlene Stellung ist auch eine brauchbare Grundstellung des Tracking-Versatzes —
        // sie steht auf der Leitung fest, anders als eine Vermutung.
        NoteOffsetBase(wireYaw, wirePitch);

        // Die Regler zeigen den Befehl, nicht die Messung — wie beim Zentrieren. Der tatsaechliche
        // Winkel kommt beim naechsten Statuslauf aus der Kamera.
        YawSlider.Value = preset.Yaw;
        PitchSlider.Value = preset.Pitch;
        _sentYaw = preset.Yaw;
        _sentPitch = preset.Pitch;

        if (preset.Zoom is { } zoom &&
            zoom >= ZoomSlider.Minimum && zoom <= ZoomSlider.Maximum)
        {
            ZoomSlider.Value = zoom;
            await SendZoomAsync(false);
        }

        RefreshPresetBar();
        return true;
    }

    /// <summary>
    /// Speichert die aktuelle Position auf einen Slot.
    /// </summary>
    /// <remarks>
    /// Die Winkel werden von der Kamera gelesen, nicht vom Regler: der Regler ist der letzte Befehl,
    /// und ein schlafender Kopf hat ihn nie ausgefuehrt. Was hier landet, ist die Messung.
    /// </remarks>
    private async Task SavePresetAsync(int slot)
    {
        var cam = _cameras[_selected];
        var reply = await RunForResultAsync(Loc.F("Act_PresetSave", slot), () => Client.GetAngleAsync());
        if (reply is not { Ok: true, Yaw: { } yaw, Pitch: { } pitch })
            return;   // Report() hat den Grund schon ins Protokoll geschrieben

        var set = PresetsOf(cam);
        // Ein vorhandener Name bleibt: "Ueberschreiben" heisst die Position, nicht die Beschriftung.
        var name = set.Get(slot)?.DisplayName ?? string.Empty;
        var preset = new PtzPreset(name, yaw, pitch,
                                   Math.Round(ZoomSlider.Value, 2), CurrentLensId);
        set.Set(slot, preset);
        SettingsStore.Save(_settings);

        Log(Loc.F("Rep_PresetSaved", slot, preset.Describe()));
        RefreshPresetBar();
    }

    /// <summary>Benennt einen Slot um. Kein Netzverkehr, deshalb synchron: der Dialog blockiert
    /// ohnehin, und eine Aufgabe ohne Warten waere nur Verpackung.</summary>
    private void RenamePreset(int slot)
    {
        var set = PresetsOf(_cameras[_selected]);
        if (set.Get(slot) is not { } preset)
        {
            Log(Loc.F("Rep_PresetEmpty", slot));
            return;
        }

        var name = PromptText(Loc.T("Preset_NameTitle"), Loc.F("Preset_NamePrompt", slot), preset.DisplayName);
        if (name is null) return;   // abgebrochen

        set.Set(slot, preset with { Name = name });
        SettingsStore.Save(_settings);
        Log(Loc.F("Rep_PresetSaved", slot, set.Get(slot)!.Describe()));
        RefreshPresetBar();
    }

    private void ClearPreset(int slot)
    {
        var set = PresetsOf(_cameras[_selected]);
        set.Set(slot, null);
        SettingsStore.Save(_settings);
        Log(Loc.F("Act_PresetClear", slot));
        RefreshPresetBar();
    }

    private void OpenPresetMenu(Button button, int slot)
    {
        var filled = PresetsOf(_cameras[_selected]).Get(slot) is not null;

        var menu = new ContextMenu();
        if (filled) menu.Items.Add(PresetMenuItem(Loc.T("Menu_PresetRecall"), () => _ = RecallPresetAsync(slot)));
        menu.Items.Add(PresetMenuItem(Loc.T("Menu_PresetSave"), () => _ = SavePresetAsync(slot)));
        if (filled)
        {
            menu.Items.Add(PresetMenuItem(Loc.T("Menu_PresetRename"), () => RenamePreset(slot)));
            menu.Items.Add(PresetMenuItem(Loc.T("Menu_PresetClear"), () => ClearPreset(slot)));
        }

        menu.PlacementTarget = button;
        menu.IsOpen = true;
    }

    private static MenuItem PresetMenuItem(string header, Action action)
    {
        var item = new MenuItem { Header = header };
        item.Click += (_, _) => action();
        return item;
    }

    /// <summary>Speichern auf einen Slot, der per Dialog gewaehlt wird ("Aktuelle Position auf Slot…").</summary>
    private void PresetSave_Click(object sender, RoutedEventArgs e)
    {
        var set = PresetsOf(_cameras[_selected]);
        var filled = set.Count;

        var menu = new ContextMenu();
        for (var slot = 1; slot <= PtzPresetSet.SlotCount; slot++)
        {
            var number = slot;
            var preset = set.Get(slot);
            // Dieselbe Regel wie die Knopfleiste: ein belegter, aber unbenannter Slot heisst wie ein
            // leerer - sonst traegt die Beschriftung den Namen "leer" und beim Umbenennen stolpert man.
            var label = preset is null || preset.DisplayName.Length == 0
                ? Loc.F("Preset_SlotEmpty", slot)
                : Loc.F("Preset_SlotNamed", preset.DisplayName, slot);
            menu.Items.Add(PresetMenuItem(label, () => _ = SavePresetAsync(number)));
        }

        if (filled == 0) Log(Loc.T("Tip_PresetSaveAll"));
        menu.PlacementTarget = PresetSaveBtn;
        menu.IsOpen = true;
    }

    // ------------------------------------------------------------------ Tastenkuerzel

    /// <summary>
    /// Strg+1..Strg+6 fahren ein Preset an, Strg+R schaltet die Aufnahme um, Strg+Umschalt+R schreibt
    /// ein Replay (Block C, Punkt 8).
    /// </summary>
    /// <remarks>
    /// Am Fenster und nicht an einzelnen Knoepfen: die Kuerzel sollen greifen, egal welches Feld
    /// gerade den Fokus hat. Deshalb auch <c>PreviewKeyDown</c> — ein Textfeld wuerde die Tasten
    /// sonst zuerst bekommen und Strg+R als "nichts" schlucken. Felder, die selbst mit Strg+Ziffer
    /// etwas anfangen, sind hier nicht vorhanden; waeren sie es, muesste der Fall hier stehen.
    /// </remarks>
    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // Replay speichern VOR der Aufnahme-Maske pruefen: Strg+Umschalt+R ist Strg+R mit Umschalt,
        // die beiden duerfen nicht verwechselt werden.
        if (e.Key == Key.R && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
        {
            e.Handled = true;
            _ = ReplaySaveAsync();
            return;
        }

        if (Keyboard.Modifiers != ModifierKeys.Control) return;

        if (e.Key == Key.R)
        {
            e.Handled = true;
            _ = ToggleRecordingAsync();
            return;
        }

        // Strg+1..6: die Ziffernreihe und der Ziffernblock.
        var digit = e.Key switch
        {
            >= Key.D1 and <= Key.D6 => e.Key - Key.D0,
            >= Key.NumPad1 and <= Key.NumPad6 => e.Key - Key.NumPad0,
            _ => 0,
        };
        if (digit is >= 1 and <= PtzPresetSet.SlotCount)
        {
            e.Handled = true;
            _ = RecallPresetAsync(digit);
        }
    }

    private Task ToggleRecordingAsync()
        => _cameras[_selected].Status?.Capture?.Capturing == true
            ? RecordingAsync(start: false)
            : RecordingAsync(start: true);

    // ------------------------------------------------------------------ Lokaler Steuer-Endpoint

    /// <summary>
    /// Startet oder stoppt den Endpoint nach der Einstellung. Wird beim Fensteraufbau und nach
    /// jedem Speichern der Einstellungen aufgerufen.
    /// </summary>
    private void ApplyLocalControlSetting()
    {
        // Immer erst schliessen: ein Portwechsel ist ein Neustart des Lauschers, nicht ein zweiter
        // Lauscher auf einem zweiten Port.
        _localControl?.Dispose();
        _localControl = null;

        if (!_settings.LocalControlEnabled) return;

        var server = new LocalControlServer(_settings.LocalControlPort, HandleLocalControlAsync, Log);
        if (server.TryStart(out var reason))
        {
            _localControl = server;
            Log(Loc.F("Log_LocalControlOn", server.Port));
        }
        else
        {
            // Ein belegter Port ist ein normaler Ausgang, kein Absturz: die Zeile im Protokoll
            // sagt, warum nichts lauscht, und der Rest der Anwendung laeuft weiter.
            server.Dispose();
            Log(Loc.F("Log_LocalControlFailed", reason));
        }
    }

    /// <summary>
    /// Nimmt eine Anfrage vom Endpoint an. Der Lauscher ruft aus Threadpool-Threads und mehrere
    /// Anfragen gleichzeitig — jeder Zugriff auf Fenster und Kamerakanal gehoert deshalb auf den
    /// Oberflaechen-Thread. Der Aufrufer wartet derweil; seine Antwort haengt an dieser Arbeit.
    /// </summary>
    private Task<LocalControlReply> HandleLocalControlAsync(LocalControlRequest request)
        => Dispatcher.InvokeAsync(() => ExecuteLocalControlAsync(request)).Task.Unwrap();

    private async Task<LocalControlReply> ExecuteLocalControlAsync(LocalControlRequest request)
    {
        var what = request.Slot > 0 ? $"{request.Action} {request.Slot}" : request.Action.ToString();
        Log(Loc.F("Log_LocalControlCall", what));

        switch (request.Action)
        {
            case LocalControlAction.Status:
                return LocalControlReply.Ok(BuildLocalStatus());

            case LocalControlAction.RecallPreset:
                return await RecallPresetAsync(request.Slot)
                    ? LocalControlReply.Ok(new LocalControlDone(Slot: request.Slot))
                    : LocalControlReply.Error(409, Loc.F("Rep_PresetEmpty", request.Slot));

            case LocalControlAction.RecordingStart:
                return await RecordingAsync(start: true);
            case LocalControlAction.RecordingStop:
                return await RecordingAsync(start: false);
            case LocalControlAction.RecordingToggle:
                return await RecordingAsync(start: !IsRecording);

            case LocalControlAction.TrackingToggle:
                return await ToggleTrackingAsync();

            case LocalControlAction.PatrolStart:
                return StartPatrol(notify: false)
                    ? LocalControlReply.Ok(new LocalControlDone(Detail: PatrolDescription()))
                    : LocalControlReply.Error(409, PatrolState.Text);

            case LocalControlAction.PatrolStop:
                // Ein Stopp aus einem Regie-Skript heisst "aus", nicht "pausiert": die Fernsteuerung
                // hat keine Taste, um eine Pause fortzusetzen.
                if (_patrol is null && !_patrolPaused)
                    return LocalControlReply.Ok(new LocalControlDone(Detail: null));

                StopPatrol(notify: false);
                return LocalControlReply.Ok(new LocalControlDone(Detail: null));

            case LocalControlAction.PatrolToggle:
                if (_patrol is not null)
                {
                    StopPatrol(notify: false);
                    return LocalControlReply.Ok(new LocalControlDone(Detail: null));
                }

                return StartPatrol(notify: false)
                    ? LocalControlReply.Ok(new LocalControlDone(Detail: PatrolDescription()))
                    : LocalControlReply.Error(409, PatrolState.Text);

            case LocalControlAction.ReplaySave:
                return await ReplaySaveAsync();

            default:
                return LocalControlReply.Error(404, Loc.T("Rep_EndpointUnknown"));
        }
    }

    private bool IsRecording => _cameras[_selected].Status?.Capture?.Capturing == true;

    /// <summary>
    /// Den Instant-Replay-Puffer des Dienstes auf die Platte schreiben, ausgeloest ueber den lokalen
    /// Steuer-Endpunkt (Block C, Punkt 8). Der Endpunkt ist absichtlich ohne Parameter (siehe
    /// <see cref="LocalControlRoutes"/>) — es geht also immer der ganze Puffer in den Standardordner
    /// des Dienstes. Der geschriebene Pfad kommt als <c>Detail</c> zurueck, damit ein curl-Aufrufer
    /// weiss, welche Datei entstanden ist.
    /// </summary>
    private async Task<LocalControlReply> ReplaySaveAsync()
    {
        var what = Loc.T("Act_ReplaySave");
        var reply = await RunForResultAsync(what, () => Client.SaveReplayAsync());
        if (reply is not { Ok: true })
        {
            // Die Fehlermeldung des Dienstes ist hier die hilfreichere ("der Puffer ist noch leer,
            // die Aufnahme liefert noch keine Bilder") als ein allgemeines "hat nicht geklappt".
            return LocalControlReply.Error(409, reply?.Error ?? Loc.F("Rep_EndpointFailed", what));
        }

        // Den Pufferzustand gleich mitziehen — die Antwort traegt ihn (BufferedSeconds, LastClip).
        if (reply.Replay is { } replay)
        {
            ApplyReplay(replay);
            var cam = _cameras[_selected];
            if (cam.Status is { } status)
                cam.Status = status with { Replay = replay };
        }

        var path = reply.Detail ?? what;
        Log(Loc.F("Log_ReplaySaved", path));
        return LocalControlReply.Ok(new LocalControlDone(Detail: path));
    }

    /// <summary>Der Bedienknopf in der App: dasselbe wie die lokale Route <c>/api/replay/save</c>.</summary>
    private async void ReplaySave_Click(object sender, RoutedEventArgs e) => await ReplaySaveAsync();

    private async Task<LocalControlReply> RecordingAsync(bool start)
    {
        var what = Loc.T(start ? "Act_RecordStart" : "Act_RecordStop");
        var reply = await RunForResultAsync(what,
            () => start ? Client.StartRecordAsync() : Client.StopRecordAsync());
        if (reply is not { Ok: true })
            return LocalControlReply.Error(409, Loc.F("Rep_EndpointFailed", what));

        ApplyCapture(reply.Capture);
        // Den gemerkten Status gleich mitziehen: /api/status wird meist unmittelbar nach dem Befehl
        // abgefragt, und eine Sekunde alte Auskunft ueber die laufende Aufnahme waere eine falsche.
        var cam = _cameras[_selected];
        if (cam.Status is { } status)
            cam.Status = status with { Capture = reply.Capture ?? status.Capture };

        return LocalControlReply.Ok(new LocalControlDone(Detail: what));
    }

    private async Task<LocalControlReply> ToggleTrackingAsync()
    {
        var tracking = _cameras[_selected].Status?.Track?.Tracking == true;
        var what = Loc.T(tracking ? "Act_TrackStop" : "Act_TrackStart");
        var reply = await RunForResultAsync(what,
            () => tracking ? Client.StopTrackAsync() : Client.StartTrackAsync());
        if (reply is not { Ok: true })
            return LocalControlReply.Error(409, Loc.F("Rep_EndpointFailed", what));

        ApplyTrack(reply.Track);
        var cam = _cameras[_selected];
        if (cam.Status is { } status)
            cam.Status = status with { Track = reply.Track ?? status.Track };

        return LocalControlReply.Ok(new LocalControlDone(Detail: what));
    }

    /// <summary>
    /// Der Status fuer <c>GET /api/status</c>. Er kommt aus demselben Statuslauf, den die
    /// Oberflaeche zeigt (hoechstens eine Sekunde alt) — ein zweiter Weg zur Kamera wuerde nur
    /// eine zweite Wahrheit schaffen. Befehle ziehen den gemerkten Status sofort mit, damit die
    /// Abfrage direkt nach einem POST nicht den Zustand von vorher meldet.
    /// </summary>
    private LocalControlStatus BuildLocalStatus()
    {
        var cam = _cameras[_selected];
        var status = cam.Status;
        var set = PresetsOf(cam);
        var active = ActivePresetSlot(cam);
        var tallyKnown = NdiTallyText.TryParse(status?.NdiTally, out var tally);
        var telemetry = status?.Telemetry;

        return new LocalControlStatus
        {
            Camera = cam.Label,
            Connected = cam.Client.IsConnected,
            Angle = status?.Angle,
            Zoom = status?.Zoom,
            Recording = status?.Capture?.Capturing == true,
            RecordingSeconds = status?.Capture?.Seconds ?? 0,
            RecordingFile = status?.Capture?.File,
            Tracking = status?.Track?.Tracking == true,
            Tally = tallyKnown ? NdiTallyText.Describe(tally) : null,
            ActivePreset = active > 0 ? active : null,
            ActivePresetName = active > 0 ? set.Get(active)?.DisplayName : null,
            Presets = set.Count > 0 ? set.Describe() : null,
            // Hardware-Telemetrie: null heisst "die Kamera hat nichts gemeldet", nicht "0". Die
            // JSON-Ausgabe laesst null-Felder weg, ein Aufrufer kann also "unbekannt" von "leer"
            // unterscheiden. Ein Regie-Skript darf eine fehlende Batteriemeldung nicht als 0 %
            // lesen und die Aufnahme abbrechen.
            BatteryPercent = telemetry?.BatteryPercent,
            BatteryCharging = telemetry?.BatteryOnAdapter,
            SdFreeBytes = telemetry?.SdFreeBytes,
            SdTotalBytes = telemetry?.SdTotalBytes,
            SdRemainingSeconds = telemetry?.SdRemainingSeconds is { } secs ? (uint)secs : null,
            Temperature = DescribeTemperature(telemetry),
            Ndi = status?.Ndi,
            Pipeline = status?.Pipeline,
            Note = status?.Note,
            Patrol = PatrolDescription(),
            TrackingOffset = TrackingOffsetDescription(),
            // Nur melden, wenn der Dienst wirklich einen Puffer haelt: WindowSeconds 0 heisst
            // "--replay-seconds fehlt", und dann gibt es nichts zu zeigen.
            Replay = status?.Replay is { WindowSeconds: > 0 } replay ? replay.Text : null,
        };
    }

    /// <summary>
    /// Temperatur fuer <c>/api/status</c> als eine Zeile ("camera 38 °C, middle"), oder null wenn
    /// die Kamera keine gemeldet hat. Eine hohe Temperatur wird mit ausgegeben, damit ein
    /// Regie-Skript darauf reagieren kann, ohne die Zahl selbst zu deuten.
    /// </summary>
    private static string? DescribeTemperature(LunaTelemetryState? telemetry)
    {
        if (telemetry?.CamTempC is not { } value) return null;
        var state = telemetry.CamTempState;
        return state is null ? $"{value} °C" : $"{value} °C, {state}";
    }

    /// <summary>Beendet den Endpoint beim Schliessen des Fensters.</summary>
    private void StopLocalControl()
    {
        _localControl?.Dispose();
        _localControl = null;
    }

    // ------------------------------------------------------------------ Hilfsmittel

    /// <summary>
    /// Wie <see cref="RunAsync"/>, gibt aber die Antwort zurueck. Gebraucht, wo der Erfolg
    /// ausgewertet werden muss — beim Preset-Speichern sind die gelesenen Winkel das Ergebnis.
    /// </summary>
    private async Task<LunaResponse?> RunForResultAsync(string what, Func<Task<LunaResponse?>> call)
    {
        try
        {
            if (!Client.IsConnected && !await TryConnectAsync(silent: true))
            {
                Log(Loc.F("Rep_NoControlFor", what));
                return null;
            }

            var response = await call();
            Report(what, response);
            return response;
        }
        catch (Exception ex)
        {
            Log($"{what}: {ex.Message}");
            ShowLink(false);
            return null;
        }
    }

    /// <summary>Ein-Zeilen-Abfrage (Umbenennen). Null = abgebrochen.</summary>
    private string? PromptText(string title, string question, string initial)
    {
        var box = new TextBox { Text = initial, MinWidth = 320, Margin = new Thickness(0, 8, 0, 12) };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var ok = new Button { Content = Loc.T("Set_Save"), Padding = new Thickness(16, 6, 16, 6), IsDefault = true };
        var cancel = new Button { Content = Loc.T("Set_Cancel"), Padding = new Thickness(16, 6, 16, 6), Margin = new Thickness(8, 0, 0, 0), IsCancel = true };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);

        var panel = new StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(box);
        panel.Children.Add(buttons);

        var window = new Window
        {
            Title = title,
            Content = panel,
            Owner = this,
            SizeToContent = SizeToContent.WidthAndHeight,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };
        ok.Click += (_, _) => window.DialogResult = true;
        window.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };

        return window.ShowDialog() == true ? box.Text.Trim() : null;
    }
}
