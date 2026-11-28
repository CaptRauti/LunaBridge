using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using LunaBridge.Core.Ipc;

namespace LunaBridge.Client;

/// <summary>
/// Kamera-Steuerung. Dieses Fenster ist ein CLIENT des laufenden Dienstes: es oeffnet nie eine
/// eigene Kamerasitzung (die Kamera bedient nur einen Client) — es startet/verbindet sich mit
/// <c>lunabridge-service</c> und steuert dessen Sitzung ueber die Named Pipe.
///
/// Alle sichtbaren Texte kommen ueber <see cref="Loc"/> aus dem Sprachwörterbuch; die
/// Schluesselnamen stehen in <c>Localization/Strings.en.xaml</c>.
/// </summary>
public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly LunaControlClient _client = new();
    private LunaBridgeSettings _settings;
    private Process? _service;
    private bool _autoConnect;
    private bool _tickRunning;
    private bool _autoLiveRequested;
    private bool _gimbalDragging;          // Griff in Bewegung: keine Rueckmeldung in den Regler
    private bool _gimbalBusy;              // ein set-angle gleichzeitig (die Steuer-Pipe vertraegt keine zwei)
    private bool _gimbalPending;           // waehrend des Sendens weitergezogen: danach noch einmal
    private double _sentYaw = double.NaN, _sentPitch = double.NaN;

    public MainWindow()
    {
        InitializeComponent();
        _settings = SettingsStore.Load();
        IpBox.Text = string.IsNullOrWhiteSpace(_settings.CameraHost) ? "192.168.42.1" : _settings.CameraHost;

        AdapterValue.Text = string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
            ? Loc.T("Val_NoAdapter")
            : _settings.WifiAdapterName;
        UpdateCameraValue();

        // Ticks duerfen sich nicht ueberholen: ein langsamer Statusabruf liess sonst zwei Aufrufe
        // gleichzeitig auf der Steuer-Pipe laufen und der Prozess starb an einer
        // InvalidOperationException (gemessen 2026-11-28). Ausserdem darf ein Tick-Fehler die
        // Oberflaeche nie mehr abschiessen.
        _timer.Tick += async (_, _) =>
        {
            if (_tickRunning) return;
            _tickRunning = true;
            try { await TickAsync(); }
            catch (Exception ex) { Log(Loc.F("Log_TickError", ex.Message)); }
            finally { _tickRunning = false; }
        };
        _timer.Start();

        Log(Loc.F("Log_Started", LunaControlCommands.DefaultPipeName));
        Log(Loc.T("Log_ServiceHint"));
        ShowLink(false);

        // Laeuft der Dienst schon (installierter Windows-Dienst), soll sich das Fenster von selbst
        // anhaengen — der Anwender muss nichts anklicken.
        _autoConnect = true;
    }

    private void UpdateCameraValue()
        => CameraValue.Text = (_settings.IsPaired
            ? $"{_settings.PairedCameraName} (SN {_settings.PairedCameraSerial})"
            : Loc.T("Val_NotPaired")) + $" · SSID {_settings.CameraSsid}";

    // ---------------------------------------------------------------- status

    private async Task TickAsync()
    {
        if (!_client.IsConnected)
        {
            ShowLink(false);
            if (_autoConnect) await TryConnectAsync(silent: true);
            return;
        }

        var response = await _client.StatusAsync();
        if (response?.Status is not { } status)
        {
            Log(Loc.T("Log_ControlGone"));
            await _client.DisposeAsync();
            ShowLink(false);
            return;
        }

        ShowLink(true);
        // Kein Note-Text vom Dienst mehr: er war deutsch formuliert und wiederholte nur, was in
        // der Video-Zeile darunter schon steht. Der Client bildet seinen Statustext selbst.
        ServiceValue.Text = Loc.T("Val_Running");
        StreamValue.Text = Loc.F("Val_Ring", status.Width, status.Height)
                         + (status.Fps > 0 ? Loc.F("Val_AtFps", status.Fps) : Loc.T("Val_NoImage"))
                         + Loc.F("Val_FramesWritten", status.Frames)
                         + (status.PendingReplies > 0 ? Loc.F("Val_PendingReplies", status.PendingReplies) : "");
        AngleValue.Text = status.Angle ?? Loc.T("Val_AngleMissing");

        // Bild automatisch anfordern, sobald die Verbindung steht (genau einmal pro Verbindung).
        if (!_autoLiveRequested && status.Fps <= 0)
        {
            _autoLiveRequested = true;
            Log(Loc.T("Log_AutoRequest"));
            Report(Loc.T("Act_RequestVideo"), await _client.AcquireLiveAsync());
        }
        else if (status.Fps > 0)
        {
            _autoLiveRequested = true;
        }
    }

    private void ShowLink(bool connected)
    {
        LinkValue.Text = connected
            ? Loc.F("Val_ConnectedPipe", LunaControlCommands.DefaultPipeName)
            : Loc.T("Val_NotConnected");
        ServiceValue.Text = _service is { HasExited: false }
            ? Loc.F("Val_RunningPid", _service.Id)
            : Loc.T("Val_NotStarted");
    }

    private async Task<bool> TryConnectAsync(bool silent)
    {
        bool ok = await _client.ConnectAsync(TimeSpan.FromSeconds(2));
        ShowLink(ok);
        if (ok)
        {
            Log(Loc.T("Log_PipeConnected"));
            _autoLiveRequested = false;
        }
        else if (!silent) Log(Loc.T("Log_NoPipe"));
        return ok;
    }

    // ---------------------------------------------------------------- dienst

    private async void ServiceStart_Click(object sender, RoutedEventArgs e)
    {
        if (_service is { HasExited: false })
        {
            Log(Loc.F("Log_ServiceAlready", _service.Id));
            _autoConnect = true;
            return;
        }

        // Antwortet schon ein Dienst auf der Steuer-Pipe (typisch: der installierte Windows-Dienst),
        // dann KEINEN zweiten starten: zwei Instanzen kaempfen um EINE Kamerasitzung (Bild weg,
        // Gimbal faehrt nicht in die Startposition, gemessen 2026-11-28).
        if (await _client.ConnectAsync(TimeSpan.FromSeconds(1)))
        {
            Log(Loc.T("Log_PipeAnswers"));
            _autoConnect = true;
            return;
        }

        string? exe = FindServiceExe();
        if (exe is null)
        {
            Log(Loc.T("Log_ExeNotFound"));
            return;
        }

        string ip = IpBox.Text.Trim();
        if (ip.Length == 0) ip = "192.168.42.1";

        var startInfo = new ProcessStartInfo(exe, $"--ip {ip}")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,   // Dienst schreibt UTF-8 (Umlaute, Gradzeichen)
            StandardErrorEncoding = Encoding.UTF8,
        };

        try { _service = Process.Start(startInfo); }
        catch (Exception ex) { Log(Loc.F("Log_StartFailed", ex.Message)); return; }
        if (_service is null) { Log(Loc.T("Log_StartFailedNoProc")); return; }

        _service.OutputDataReceived += (_, a) => { if (a.Data is not null) Dispatcher.Invoke(() => Log(a.Data)); };
        _service.ErrorDataReceived += (_, a) => { if (a.Data is not null) Dispatcher.Invoke(() => Log("! " + a.Data)); };
        _service.EnableRaisingEvents = true;
        _service.Exited += (_, _) => Dispatcher.Invoke(() =>
        {
            Log(Loc.T("Log_ServiceExited"));
            ShowLink(false);
        });
        _service.BeginOutputReadLine();
        _service.BeginErrorReadLine();

        _settings.CameraHost = ip;
        SettingsStore.Save(_settings);
        Log(Loc.F("Log_ServiceStarted", _service.Id, Path.GetFileName(exe), ip));
        _autoConnect = true;
    }

    private async void ServiceStop_Click(object sender, RoutedEventArgs e)
    {
        if (_service is null || _service.HasExited)
        {
            Log(Loc.T("Log_NoOwnService"));
            return;
        }

        try
        {
            // Display zurueckgeben, bevor der Produzent stirbt — sonst streamt die Kamera in eine
            // Sitzung, die niemand mehr besitzt.
            if (_client.IsConnected) Report(Loc.T("Act_StopVideoBeforeExit"), await _client.StopLiveAsync());
            _autoConnect = false;
            _service.Kill(entireProcessTree: true);
            Log(Loc.T("Log_ServiceStopped"));
        }
        catch (Exception ex) { Log(Loc.F("Log_StopFailed", ex.Message)); }

        _service = null;
        ShowLink(false);
    }

    /// <summary>Sucht vom App-Ordner aufwaerts den neuesten Dienst-Build.</summary>
    private static string? FindServiceExe()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir?.Parent is not null; dir = dir.Parent)
        {
            foreach (var candidate in new[]
                     {
                         Path.Combine(dir.FullName, "src", "LunaBridge.Service", "bin"),
                         Path.Combine(dir.FullName, "LunaBridge.Service", "bin"),
                     })
            {
                if (!Directory.Exists(candidate)) continue;
                var exe = Directory.EnumerateFiles(candidate, "lunabridge-service.exe", SearchOption.AllDirectories)
                                   .OrderByDescending(File.GetLastWriteTimeUtc)
                                   .FirstOrDefault();
                if (exe is not null) return exe;
            }
        }

        string local = Path.Combine(AppContext.BaseDirectory, "lunabridge-service.exe");
        return File.Exists(local) ? local : null;
    }

    // ---------------------------------------------------------------- befehle

    private async void Connect_Click(object sender, RoutedEventArgs e)
    {
        _autoConnect = true;
        await TryConnectAsync(silent: false);
    }

    private async void AcquireLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_GetVideo"), () => _client.AcquireLiveAsync());

    private async void ReleasePreview_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_ReleasePreview"), () => _client.ReleasePreviewAsync());

    private async void RestartLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_RestartVideo"), () => _client.RestartLiveAsync());

    private async void StopLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_StopVideo"), () => _client.StopLiveAsync());

    private async void WakeHead_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_WakeHead"), () => _client.WakeHeadAsync());

    private async void GetAngle_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_ReadAngles"), () => _client.GetAngleAsync(), ApplyAngle);

    /// <summary>Setzt den Kopf auf die Mittelstellung — ueber SET_ANGLE, nicht ueber BACK_CENTER
    /// (BACK_CENTER bewegt einen geparkten Kopf nicht, am Geraet gemessen).</summary>
    private async void Center_Click(object sender, RoutedEventArgs e)
    {
        // Der Regler ist die VORGABE des Bedieners: nach dem Zentrieren stehen beide Regler sofort
        // auf 0. Die Antwort bewusst NICHT ueber ApplyAngle uebernehmen — sie traegt die Stellung
        // VOR der Fahrt (der Kopf faehrt noch), der Griff sprang damit auf den alten Wert zurueck
        // und der Knopf schien mehrere Klicks zu brauchen, obwohl der Kopf schon beim ersten Klick
        // auf 0 stand (gemeldet und gemessen 2026-11-28: Anzeige 69,9° bei Kopf 0,000°).
        // Den IST-Wert zeigt die Protokollzeile "gesetzt, zurueckgelesen: ..." und "Winkel lesen".
        YawSlider.Value = 0;
        PitchSlider.Value = 0;
        UpdateAngleLabels();

        await RunAsync(Loc.T("Act_Center"), () => _client.SetAngleAsync(0, 0, 0));
        _sentYaw = 0; _sentPitch = 0;
    }

    /// <summary>Regler gezogen: nur die Anzeige mitfuehren, noch nichts senden.</summary>
    private void GimbalSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        => UpdateAngleLabels();

    private void GimbalSlider_DragStarted(object sender, DragStartedEventArgs e) => _gimbalDragging = true;

    /// <summary>Regler losgelassen: die drei Werte als Position setzen.</summary>
    private async void GimbalSlider_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        _gimbalDragging = false;
        await SendAngleAsync();
    }

    /// <summary>Pfeiltasten aendern den Wert nur, wenn der Regler den Tastaturfokus hat.</summary>
    private async void GimbalSlider_KeyUp(object sender, KeyEventArgs e) => await SendAngleAsync();

    /// <summary>
    /// Mausrad = ein Grad pro Rastschritt. WPF-Regler reagieren von sich aus NICHT auf das Rad —
    /// ohne das eigene Stellen liefe der Handler ins Leere und der Kopf bliebe stehen (im Test
    /// 2026-11-28 genau so passiert). Ein Rastschritt wird sofort gesendet; schnelles Drehen
    /// fasst <see cref="SendAngleAsync"/> zu einem Befehl mit dem letzten Wert zusammen.
    /// </summary>
    private async void GimbalSlider_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is not Slider slider) return;

        double step = e.Delta > 0 ? 1 : -1;
        slider.Value = Math.Clamp(slider.Value + step, slider.Minimum, slider.Maximum);
        e.Handled = true;
        await SendAngleAsync();
    }

    /// <summary>
    /// Faengt jede Maus-Geste beim Loslassen ab — auch den Klick auf die Schiene, der den Griff
    /// nur springen laesst (IsMoveToPointEnabled) und deshalb kein <c>Thumb.DragCompleted</c>
    /// ausloest. Doppelt gesendet wird nicht: <see cref="SendAngleAsync"/> vergleicht mit dem
    /// zuletzt gesendeten Wert.
    /// </summary>
    private async void GimbalSlider_MouseUp(object sender, MouseButtonEventArgs e)
    {
        // Auch hier loesen: wird ein Ziehen abgebrochen (Fokusverlust, Escape), kommt kein
        // DragCompleted — ohne das bliebe _gimbalDragging haengen und "Winkel lesen" duerfte
        // die Regler nie wieder nachfuehren.
        _gimbalDragging = false;
        await SendAngleAsync();
    }

    /// <summary>
    /// Setzt den Kopf auf die drei Reglerwerte — genau ein Befehl pro Geste, nie zwei gleichzeitig.
    ///
    /// Bewusst OHNE <see cref="ApplyAngle"/>: der Dienst liest nach dem Setzen den Winkel zurueck
    /// und liefert ihn in der Antwort mit (<c>LunaControlHandler.SetAngleAsync</c>). Der Kopf ist
    /// beim Ruecklesen aber noch am Fahren bzw. rundet anders — der Griff sprang damit auf den
    /// gemeldeten Wert zurueck und die eingestellte Position blieb nicht stehen (gemeldet
    /// 2026-11-28). Der Regler ist die VORGABE des Bedieners, den IST-Wert zeigt die Winkel-Zeile
    /// (Sekundentakt) und die Protokollzeile "gesetzt, zurueckgelesen: ...".
    ///
    /// Wird waehrend des Sendens weitergezogen, laeuft die Schleife noch einmal: die letzte
    /// Stellung gewinnt, und trotzdem laufen nie zwei Befehle parallel auf der Steuer-Pipe —
    /// zwei gleichzeitige Aufrufe haben den Prozess schon einmal abgeschossen (gemessen 2026-11-28).
    /// </summary>
    private async Task SendAngleAsync()
    {
        if (_gimbalBusy) { _gimbalPending = true; return; }

        _gimbalBusy = true;
        try
        {
            do
            {
                _gimbalPending = false;
                double yaw = YawSlider.Value, pitch = PitchSlider.Value;
                if (yaw == _sentYaw && pitch == _sentPitch) break;

                await RunAsync(Loc.F("Act_SetAngle", yaw.ToString("0.#"), pitch.ToString("0.#")),
                    () => _client.SetAngleAsync(0, pitch, yaw));

                _sentYaw = yaw; _sentPitch = pitch;
            }
            while (_gimbalPending);
        }
        finally { _gimbalBusy = false; }
    }

    private void UpdateAngleLabels()
    {
        YawValue.Text = $"{YawSlider.Value:0.0}°";
        PitchValue.Text = $"{PitchSlider.Value:0.0}°";
    }

    private async Task RunAsync(string what, Func<Task<LunaResponse?>> call, Action<LunaResponse>? onOk = null)
    {
        try
        {
            if (!_client.IsConnected && !await TryConnectAsync(silent: true))
            {
                Log(Loc.F("Rep_NoControlFor", what));
                return;
            }

            var response = await call();
            Report(what, response);
            if (response is { Ok: true }) onOk?.Invoke(response);
        }
        catch (Exception ex)
        {
            Log($"{what}: {ex.Message}");
            ShowLink(false);
        }
    }

    private void Report(string what, LunaResponse? response)
    {
        if (response is null)
        {
            Log(Loc.F("Rep_NoReply", what));
            ShowLink(false);
            return;
        }

        Log(response.Ok
            ? (response.Detail is null ? Loc.F("Rep_Ok", what) : Loc.F("Rep_OkDetail", what, response.Detail))
            : Loc.F("Rep_Failed", what, response.Error));
    }

    private void ApplyAngle(LunaResponse response)
    {
        // Nicht uebernehmen, solange der Bediener am Griff zieht — die Antwort wuerde ihm den
        // Regler unter der Maus wegziehen.
        if (_gimbalDragging) return;

        if (response.Yaw is { } y) YawSlider.Value = y;
        if (response.Pitch is { } p) PitchSlider.Value = p;
        UpdateAngleLabels();
    }

    // ---------------------------------------------------------------- rahmen

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        // Vor dem Dialog merken: das Einstellungsfenster schreibt in DIESE Instanz.
        var languageBefore = Loc.Normalize(_settings.Language);

        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            SettingsStore.Save(_settings);

            AdapterValue.Text = string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
                ? Loc.T("Val_NoAdapter")
                : _settings.WifiAdapterName;
            UpdateCameraValue();
            if (string.IsNullOrWhiteSpace(IpBox.Text)) IpBox.Text = _settings.CameraHost;

            // Die Sprache wirkt erst beim naechsten Start (die Texte haengen an den beim Start
            // gemischten Ressourcen). Deshalb hier nur fragen, nicht heimlich neu starten —
            // ein Neustart waehrend einer laufenden Aufnahme waere eine boese Ueberraschung.
            if (Loc.Normalize(_settings.Language) != languageBefore)
            {
                var answer = MessageBox.Show(this,
                    Loc.T("Msg_LanguageChanged"), Loc.T("App_Title"),
                    MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes);
                if (answer == MessageBoxResult.Yes) RestartGui();
            }
        }
    }

    /// <summary>Startet die Oberflaeche neu und beendet den laufenden Prozess. Der Dienst bleibt
    /// unberuehrt — ein Kamera-Neustart waere dafuer nicht noetig.</summary>
    private static void RestartGui()
    {
        var exe = Environment.ProcessPath;
        if (!string.IsNullOrWhiteSpace(exe))
        {
            try { Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true }); }
            catch { /* Neustart ist Komfort, kein Muss — der Anwender kann auch selbst oeffnen. */ }
        }
        Application.Current.Shutdown();
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => LogBox.Clear();

    private void Log(string line)
    {
        LogBox.AppendText($"{DateTime.Now:HH:mm:ss}  {line}{Environment.NewLine}");
        if (AutoScrollBox.IsChecked != true) return;
        LogBox.CaretIndex = LogBox.Text.Length;
        LogBox.ScrollToEnd();
    }

    protected override async void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _timer.Stop();
        // Der Dienst laeuft bewusst weiter: OBS liest den Ring ueber den DirectShow-Filter,
        // das Schliessen des Steuerfensters darf den Stream nicht abreissen.
        if (_service is { HasExited: false })
            Log(Loc.T("Log_WindowClosed"));
        await _client.DisposeAsync();
    }
}
