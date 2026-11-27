using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using LunaBridge.Core.Config;
using LunaBridge.Core.Ipc;

namespace LunaBridge.Client;

/// <summary>
/// Live control surface. This window is a CLIENT of the running service: it never opens its own
/// camera session (the camera answers one client at a time) — it starts/attaches to
/// <c>lunabridge-service</c> and drives that session over the named pipe.
/// </summary>
public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly LunaControlClient _client = new();
    private LunaBridgeSettings _settings;
    private Process? _service;
    private bool _autoConnect;

    public MainWindow()
    {
        InitializeComponent();
        _settings = SettingsStore.Load();
        IpBox.Text = string.IsNullOrWhiteSpace(_settings.CameraHost) ? "192.168.42.1" : _settings.CameraHost;

        AdapterValue.Text = string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
            ? "(keine WLAN-Karte gewählt — Einstellungen öffnen)"
            : _settings.WifiAdapterName;
        CameraValue.Text = (_settings.IsPaired
            ? $"{_settings.PairedCameraName} (SN {_settings.PairedCameraSerial})"
            : "(nicht gekoppelt)") + $" · SSID {_settings.CameraSsid}";

        _timer.Tick += async (_, _) => await TickAsync();
        _timer.Start();

        Log($"LunaBridge Live-Control — Steuerkanal '{LunaControlCommands.DefaultPipeName}'.");
        Log("Ablauf: Service starten (hält die Kamerasitzung) → Verbinden → Live anfordern.");
        ShowLink(false);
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
            Log("Steuerkanal weg — Service beendet?");
            await _client.DisposeAsync();
            ShowLink(false);
            return;
        }

        ShowLink(true);
        ServiceValue.Text = "läuft" + (status.Note is null ? "" : $" · {status.Note}");
        StreamValue.Text = $"Ring {status.Width}×{status.Height}"
                         + (status.Fps > 0 ? $" @ {status.Fps} fps" : "")
                         + $" · {status.Frames} Frames geschrieben"
                         + (status.PendingReplies > 0 ? $" · {status.PendingReplies} offene Befehle" : "");
        AngleValue.Text = status.Angle ?? "(nicht im Status — über „Winkel lesen“ abfragen)";
    }

    private void ShowLink(bool connected)
    {
        LinkValue.Text = connected
            ? $"verbunden (Pipe '{LunaControlCommands.DefaultPipeName}')"
            : "nicht verbunden — Service starten, dann „Verbinden“";
        ServiceValue.Text = _service is { HasExited: false }
            ? $"läuft (PID {_service.Id})"
            : "nicht gestartet";
    }

    private async Task<bool> TryConnectAsync(bool silent)
    {
        bool ok = await _client.ConnectAsync(TimeSpan.FromSeconds(2));
        ShowLink(ok);
        if (ok) Log("Steuerkanal verbunden.");
        else if (!silent) Log("Kein Steuerkanal — läuft der Service?");
        return ok;
    }

    // ---------------------------------------------------------------- service

    private void ServiceStart_Click(object sender, RoutedEventArgs e)
    {
        if (_service is { HasExited: false })
        {
            Log($"Service läuft bereits (PID {_service.Id}).");
            _autoConnect = true;
            return;
        }

        string? exe = FindServiceExe();
        if (exe is null)
        {
            Log("lunabridge-service.exe nicht gefunden — erst im Repo `dotnet build` ausführen.");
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
            StandardOutputEncoding = Encoding.UTF8,   // service writes UTF-8 (umlauts, degree signs)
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
            Log("Service beendet.");
            ShowLink(false);
        });
        _service.BeginOutputReadLine();
        _service.BeginErrorReadLine();

        _settings.CameraHost = ip;
        SettingsStore.Save(_settings);
        Log($"Service gestartet (PID {_service.Id}, {Path.GetFileName(exe)}, --ip {ip}).");
        _autoConnect = true;
    }

    private async void ServiceStop_Click(object sender, RoutedEventArgs e)
    {
        if (_service is null || _service.HasExited)
        {
            Log("Kein laufender Service.");
            return;
        }

        try
        {
            // hand the display back before the producer dies, otherwise the camera keeps streaming
            // into a session nobody owns
            if (_client.IsConnected) Report("Live stoppen (vor Beenden)", await _client.StopLiveAsync());
            _autoConnect = false;
            _service.Kill(entireProcessTree: true);
            Log("Service gestoppt — die Kamera sollte ihr Display zurückhaben.");
        }
        catch (Exception ex) { Log($"Stoppen fehlgeschlagen: {ex.Message}"); }

        _service = null;
        ShowLink(false);
    }

    /// <summary>Walks up from the app folder to the repo and picks the newest service build.</summary>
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

    // ---------------------------------------------------------------- commands

    private async void Connect_Click(object sender, RoutedEventArgs e)
    {
        _autoConnect = true;
        await TryConnectAsync(silent: false);
    }

    private async void AcquireLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Live anfordern", () => _client.AcquireLiveAsync());

    private async void ReleasePreview_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Vorschau freigeben", () => _client.ReleasePreviewAsync());

    private async void RestartLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Live neu starten", () => _client.RestartLiveAsync());

    private async void StopLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Live stoppen", () => _client.StopLiveAsync());

    private async void Center_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Zurück in Mitte", () => _client.BackCenterAsync());

    private async void WakeHead_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Kopf wecken", () => _client.WakeHeadAsync());

    private async void GetAngle_Click(object sender, RoutedEventArgs e)
        => await RunAsync("Winkel lesen", () => _client.GetAngleAsync(), ApplyAngle);

    private async void SetAngle_Click(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(RollBox.Text, out var roll) ||
            !double.TryParse(PitchBox.Text, out var pitch) ||
            !double.TryParse(YawBox.Text, out var yaw))
        {
            Log("Winkel setzen: Roll/Pitch/Yaw müssen Zahlen sein.");
            return;
        }

        await RunAsync($"Winkel setzen ({roll}/{pitch}/{yaw})",
            () => _client.SetAngleAsync(roll, pitch, yaw), ApplyAngle);
    }

    private async void Inject_Click(object sender, RoutedEventArgs e)
    {
        string codeText = CodeBox.Text.Trim();
        if (!int.TryParse(codeText, out int code))
        {
            Log("Injektor: „Befehl“ muss eine Zahl sein (z. B. 49).");
            return;
        }

        string body = BodyBox.Text.Trim();
        await RunAsync($"Injektor cmd {code}{(body.Length == 0 ? "" : $" body {body}")}",
            () => _client.InjectAsync(code, body.Length == 0 ? null : body));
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
        if (response.Roll is { } r) RollBox.Text = r.ToString("0.0");
        if (response.Pitch is { } p) PitchBox.Text = p.ToString("0.0");
        if (response.Yaw is { } y) YawBox.Text = y.ToString("0.0");
    }

    // ---------------------------------------------------------------- chrome

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            SettingsStore.Save(_settings);

            AdapterValue.Text = string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
                ? "(keine WLAN-Karte gewählt — Einstellungen öffnen)"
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
        // The service intentionally keeps running: OBS reads the ring through the DirectShow filter,
        // closing the control window must not drop the stream.
        if (_service is { HasExited: false })
            Log("Fenster geschlossen — Service läuft weiter (OBS-Feed bleibt).");
        await _client.DisposeAsync();
    }
}
