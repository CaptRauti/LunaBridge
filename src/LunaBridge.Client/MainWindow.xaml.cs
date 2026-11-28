using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using LunaBridge.Core.Config;
using LunaBridge.Core.Ipc;

namespace LunaBridge.Client;

/// <summary>
/// Kamera-Steuerung. Dieses Fenster ist ein CLIENT des laufenden Dienstes: es oeffnet nie eine
/// eigene Kamerasitzung (die Kamera bedient nur einen Client) — es startet/verbindet sich mit
/// <c>lunabridge-service</c> und steuert dessen Sitzung ueber die Named Pipe.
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

    public MainWindow()
    {
        InitializeComponent();
        _settings = SettingsStore.Load();
        IpBox.Text = string.IsNullOrWhiteSpace(_settings.CameraHost) ? "192.168.42.1" : _settings.CameraHost;

        AdapterValue.Text = string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
            ? "(keine WLAN-Karte gewaehlt — Einstellungen oeffnen)"
            : _settings.WifiAdapterName;
        CameraValue.Text = (_settings.IsPaired
            ? $"{_settings.PairedCameraName} (SN {_settings.PairedCameraSerial})"
            : "(nicht gekoppelt)") + $" · SSID {_settings.CameraSsid}";

        // Ticks duerfen sich nicht ueberholen: ein langsamer Statusabruf liess sonst zwei Aufrufe
        // gleichzeitig auf der Steuer-Pipe laufen und der Prozess starb an einer
        // InvalidOperationException (gemessen 2026-11-28). Ausserdem darf ein Tick-Fehler die
        // Oberflaeche nie mehr abschiessen.
        _timer.Tick += async (_, _) =>
        {
            if (_tickRunning) return;
            _tickRunning = true;
            try { await TickAsync(); }
            catch (Exception ex) { Log("Tick-Fehler: " + ex.Message); }
            finally { _tickRunning = false; }
        };
        _timer.Start();

        Log($"LunaBridge — Steuerkanal '{LunaControlCommands.DefaultPipeName}'.");
        Log("Der Dienst laeuft im Hintergrund; das Bild startet automatisch nach dem Verbinden.");
        ShowLink(false);

        // Laeuft der Dienst schon (installierter Windows-Dienst), soll sich das Fenster von selbst
        // anhaengen — der Anwender muss nichts anklicken.
        _autoConnect = true;
    }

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
            Log("Steuerkanal weg — Dienst beendet?");
            await _client.DisposeAsync();
            ShowLink(false);
            return;
        }

        ShowLink(true);
        ServiceValue.Text = "laeuft" + (status.Note is null ? "" : $" · {status.Note}");
        StreamValue.Text = $"Ring {status.Width}×{status.Height}"
                         + (status.Fps > 0 ? $" @ {status.Fps} fps" : " · kein Bild")
                         + $" · {status.Frames} Frames geschrieben"
                         + (status.PendingReplies > 0 ? $" · {status.PendingReplies} offene Befehle" : "");
        AngleValue.Text = status.Angle ?? "(nicht im Status — ueber „Winkel lesen“ abfragen)";

        // Bild automatisch anfordern, sobald die Verbindung steht (genau einmal pro Verbindung).
        if (!_autoLiveRequested && status.Fps <= 0)
        {
            _autoLiveRequested = true;
            Log("Bild wird automatisch angefordert …");
            Report("Bild anfordern", await _client.AcquireLiveAsync());
        }
        else if (status.Fps > 0)
        {
            _autoLiveRequested = true;
        }
    }

    private void ShowLink(bool connected)
    {
        LinkValue.Text = connected
            ? $"verbunden (Pipe '{LunaControlCommands.DefaultPipeName}')"
            : "nicht verbunden — Dienst starten, dann „Verbinden“";
        ServiceValue.Text = _service is { HasExited: false }
            ? $"laeuft (PID {_service.Id})"
            : "nicht gestartet";
    }

    private async Task<bool> TryConnectAsync(bool silent)
    {
        bool ok = await _client.ConnectAsync(TimeSpan.FromSeconds(2));
        ShowLink(ok);
        if (ok)
        {
            Log("Steuerkanal verbunden.");
            _autoLiveRequested = false;
        }
        else if (!silent) Log("Kein Steuerkanal — laeuft der Dienst?");
        return ok;
    }

    // ---------------------------------------------------------------- dienst

    private async void ServiceStart_Click(object sender, RoutedEventArgs e)
    {
        if (_service is { HasExited: false })
        {
            Log($"Dienst laeuft bereits (PID {_service.Id}).");
            _autoConnect = true;
            return;
        }

        // Antwortet schon ein Dienst auf der Steuer-Pipe (typisch: der installierte Windows-Dienst),
        // dann KEINEN zweiten starten: zwei Instanzen kaempfen um EINE Kamerasitzung (Bild weg,
        // Gimbal faehrt nicht in die Startposition, gemessen 2026-11-28).
        if (await _client.ConnectAsync(TimeSpan.FromSeconds(1)))
        {
            Log("Steuerkanal antwortet schon — kein zweiter Dienst gestartet.");
            _autoConnect = true;
            return;
        }

        string? exe = FindServiceExe();
        if (exe is null)
        {
            Log("lunabridge-service.exe nicht gefunden — erst im Repo `dotnet build` ausfuehren.");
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
        catch (Exception ex) { Log($"Start fehlgeschlagen: {ex.Message}"); return; }
        if (_service is null) { Log("Start fehlgeschlagen: kein Prozess."); return; }

        _service.OutputDataReceived += (_, a) => { if (a.Data is not null) Dispatcher.Invoke(() => Log(a.Data)); };
        _service.ErrorDataReceived += (_, a) => { if (a.Data is not null) Dispatcher.Invoke(() => Log("! " + a.Data)); };
        _service.EnableRaisingEvents = true;
        _service.Exited += (_, _) => Dispatcher.Invoke(() =>
        {
            Log("Dienst beendet.");
            ShowLink(false);
        });
        _service.BeginOutputReadLine();
        _service.BeginErrorReadLine();

        _settings.CameraHost = ip;
        SettingsStore.Save(_settings);
        Log($"Dienst gestartet (PID {_service.Id}, {Path.GetFileName(exe)}, --ip {ip}).");
        _autoConnect = true;
    }

    private async void ServiceStop_Click(object sender, RoutedEventArgs e)
    {
        if (_service is null || _service.HasExited)
        {
            Log("Kein selbst gestarteter Dienst in diesem Fenster.");
            return;
        }

        try
        {
            // Display zurueckgeben, bevor der Produzent stirbt — sonst streamt die Kamera in eine
            // Sitzung, die niemand mehr besitzt.
            if (_client.IsConnected) Report("Bild stoppen (vor Beenden)", await _client.StopLiveAsync());
            _autoConnect = false;
            _service.Kill(entireProcessTree: true);
            Log("Dienst gestoppt — die Kamera sollte ihr Display zurueckhaben.");
        }
        catch (Exception ex) { Log($"Stoppen fehlgeschlagen: {ex.Message}"); }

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
        => await RunAsync("Bild holen", () => _client.AcquireLiveAsync());

    private async void ReleasePreview_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Display zurueckgeben", () => _client.ReleasePreviewAsync());

    private async void RestartLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Bild neu starten", () => _client.RestartLiveAsync());

    private async void StopLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Bild stoppen", () => _client.StopLiveAsync());

    private async void WakeHead_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Kopf wecken", () => _client.WakeHeadAsync());

    private async void GetAngle_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Winkel lesen", () => _client.GetAngleAsync(), ApplyAngle);

    /// <summary>Setzt den Kopf auf die Mittelstellung — ueber SET_ANGLE, nicht ueber BACK_CENTER
    /// (BACK_CENTER bewegt einen geparkten Kopf nicht, am Geraet gemessen).</summary>
    private async void Center_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Mitte (0/0/0)", () => _client.SetAngleAsync(0, 0, 0), ApplyAngle);

    /// <summary>Regler gezogen: nur die Anzeige mitfuehren, noch nichts senden.</summary>
    private void GimbalSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        => UpdateAngleLabels();

    /// <summary>Regler losgelassen: die drei Werte als Position setzen.</summary>
    private async void GimbalSlider_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        double yaw = YawSlider.Value, pitch = PitchSlider.Value, roll = RollSlider.Value;
        await RunAsync($"Kopf auf Schwenk {yaw:0.#} / Neigung {pitch:0.#} / Drehung {roll:0.#}",
            () => _client.SetAngleAsync(roll, pitch, yaw), ApplyAngle);
    }

    private void UpdateAngleLabels()
    {
        YawValue.Text = $"{YawSlider.Value:0.0}°";
        PitchValue.Text = $"{PitchSlider.Value:0.0}°";
        RollValue.Text = $"{RollSlider.Value:0.0}°";
    }

    private async Task RunAsync(string what, Func<Task<LunaResponse?>> call, Action<LunaResponse>? onOk = null)
    {
        try
        {
            if (!_client.IsConnected && !await TryConnectAsync(silent: true))
            {
                Log($"{what}: kein Steuerkanal.");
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
            Log($"{what}: keine Antwort (Pipe weg?)");
            ShowLink(false);
            return;
        }

        Log(response.Ok
            ? $"{what}: ok{(response.Detail is null ? "" : $" — {response.Detail}")}"
            : $"{what}: fehlgeschlagen — {response.Error}");
    }

    private void ApplyAngle(LunaResponse response)
    {
        if (response.Yaw is { } y) YawSlider.Value = y;
        if (response.Pitch is { } p) PitchSlider.Value = p;
        if (response.Roll is { } r) RollSlider.Value = r;
        UpdateAngleLabels();
    }

    // ---------------------------------------------------------------- rahmen

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            SettingsStore.Save(_settings);

            AdapterValue.Text = string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
                ? "(keine WLAN-Karte gewaehlt — Einstellungen oeffnen)"
                : _settings.WifiAdapterName;
            CameraValue.Text = (_settings.IsPaired
                ? $"{_settings.PairedCameraName} (SN {_settings.PairedCameraSerial})"
                : "(nicht gekoppelt)") + $" · SSID {_settings.CameraSsid}";
            if (string.IsNullOrWhiteSpace(IpBox.Text)) IpBox.Text = _settings.CameraHost;
        }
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
            Log("Fenster geschlossen — Dienst laeuft weiter (OBS-Bild bleibt).");
        await _client.DisposeAsync();
    }
}
