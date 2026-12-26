using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Diagnostics;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Networking;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private void OpenConnections(object sender, RoutedEventArgs e)
    {
        if (_selected < 0 || _selected >= _cameras.Count) return;
        var cam = _cameras[_selected];
        bool primary = cam.PipeName == LunaControlCommands.DefaultPipeName;
        string T(string de, string en) => Loc.Current == "de" ? de : en;
        string unknown = T("unbekannt", "unknown");
        var body = new StackPanel { Margin = new Thickness(22) };
        var dialog = new Window
        {
            Owner = this, Title = T("Verbindungen", "Connections") + " · " + cam.Label,
            Width = 530, MinWidth = 390, SizeToContent = SizeToContent.Height,
            MaxHeight = SystemParameters.WorkArea.Height * .9, ShowInTaskbar = false,
            Background = Background, Foreground = Foreground, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        };
        TextBlock Line(string text = "", bool heading = false)
        {
            var line = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap,
                FontSize = heading ? 17 : 14, FontWeight = heading ? FontWeights.SemiBold : FontWeights.Normal,
                Margin = new Thickness(0, heading ? 12 : 4, 0, 4) };
            body.Children.Add(line);
            return line;
        }
        var state = Line(heading: true);
        var frames = Line();
        Line(T("Dienst", "Service") + ": " + cam.ServiceName + " · " + cam.PipeName);
        Line(T("WLAN am PC", "PC Wi-Fi"), true);
        var network = Line();
        if (primary) Line(T("Gespeichert", "Saved") + $": {_settings.WifiAdapterName} · SSID {_settings.CameraSsid}\nGUID: {_settings.WifiAdapterId ?? unknown}");
        else Line(T("Die Einstellungen der ersten Kamera gelten hier nicht.", "The first camera's settings do not apply here."));
        var match = Line();
        Line(T("Neu verbinden nutzt nur den Dienst dieser Kamera. WLAN und Adapterbindung bleiben unveraendert.",
               "Reconnect uses only this camera's service. Wi-Fi and adapter binding stay unchanged."));
        var result = Line();
        var actions = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        body.Children.Add(actions);
        Button ActionButton(string text)
        {
            var button = new Button { Content = text, Margin = new Thickness(4), Padding = new Thickness(12, 6, 12, 6) };
            actions.Children.Add(button);
            return button;
        }
        var reconnect = ActionButton(T("Neu verbinden", "Reconnect"));
        ActionButton(T("Schliessen", "Close")).IsCancel = true;
        var watch = new ConnectionWatch();
        using var lifetime = new CancellationTokenSource();
        var token = lifetime.Token;
        bool reading = false, busy = false;
        long nextRead = 0;
        async Task ReadNetworkAsync()
        {
            reading = true;
            var index = cam.Status?.NetworkInterfaceIndex;
            try
            {
                var adapters = await Task.Run(() => NetworkAdapterService.ListAdapters(wirelessOnly: true), token);
                // No fallback by name, address or enumeration order. The saved GUID is only a diagnostic fallback.
                var adapter = index is > 0 ? adapters.SingleOrDefault(a => a.Index == index)
                    : primary && Guid.TryParse(_settings.WifiAdapterId, out var saved) && saved != Guid.Empty
                    ? adapters.SingleOrDefault(a => Guid.TryParse(a.Id, out var id) && id == saved) : null;
                string? ssid = null;
                if (adapter != null)
                {
                    var raw = await WlanConnector.RunNetshAsync("wlan show interfaces", token);
                    ssid = WlanConnector.ParseInterfaces(raw).SingleOrDefault(w => w.IsConnected &&
                        string.Equals(w.Name, adapter.Name, StringComparison.OrdinalIgnoreCase))?.Ssid;
                }
                if (token.IsCancellationRequested || index != cam.Status?.NetworkInterfaceIndex) return;
                network.Text = (index is > 0 ? $"ifIndex {index}" : T("Dienstbindung unbekannt", "Service binding unknown"))
                    + $" · {adapter?.Name ?? cam.Status?.AdapterName ?? unknown}\nGUID: {adapter?.Id ?? unknown}\nSSID: {ssid ?? unknown}";
                match.Text = !primary ? "" : ConnectionWatch.MatchesBinding(_settings.WifiAdapterId, _settings.CameraSsid, adapter?.Id, ssid)
                    ? T("GUID und SSID stimmen ueberein.", "GUID and SSID match.")
                    : T("GUID oder SSID abweichend bzw. unbekannt.", "GUID or SSID differs or is unknown.");
            }
            catch (Exception) { network.Text = T("WLAN-Daten nicht verfuegbar", "Wi-Fi details unavailable"); match.Text = ""; }
            finally { reading = false; nextRead = Environment.TickCount64 + 5000; }
        }
        void Refresh()
        {
            var s = cam.Status;
            var link = watch.Observe(cam.Client.IsConnected && s?.Connected == true, s?.Frames ?? 0, Environment.TickCount64);
            state.Text = cam.Label + " · " + (link switch
            {
                VideoLink.Live => "Live",
                VideoLink.Stalled => T("Bild steht seit mindestens 5 s", "Video stalled for at least 5 s"),
                VideoLink.Checking => T("Pruefe Bildfortschritt …", "Checking for new frames …"),
                _ => "Offline"
            });
            var age = watch.ProgressAgeMs is long ms ? $"{ms / 1000.0:F1} s" : "—";
            frames.Text = $"Frames: {s?.Frames.ToString() ?? "—"} · " + T("Letzter Fortschritt", "Last progress") + $": {age}";
            reconnect.IsEnabled = !busy && s?.Capture?.Capturing != true && link is VideoLink.Offline or VideoLink.Stalled;
            if (!reading && Environment.TickCount64 >= nextRead) _ = ReadNetworkAsync();
        }
        reconnect.Click += async (_, _) =>
        {
            Refresh();
            if (!reconnect.IsEnabled || _cameras[_selected] != cam) return;
            busy = true;
            reconnect.IsEnabled = false;
            result.Text = T("Verbinde …", "Connecting …");
            try
            {
                _autoConnect = true;
                bool ok = cam.Client.IsConnected || await TryConnectAsync(silent: false);
                if (token.IsCancellationRequested || _cameras[_selected] != cam) return;
                // A cached status may predate a recording or a service restart.
                var fresh = ok ? (await cam.Client.StatusAsync())?.Status : null;
                if (token.IsCancellationRequested || _cameras[_selected] != cam) return;
                if (fresh is not null && fresh.Capture?.Capturing != true &&
                    (string.IsNullOrEmpty(fresh.PipeName) || fresh.PipeName == cam.PipeName))
                {
                    cam.AutoLiveRequested = true;
                    ok = fresh.Connected
                        ? await RunAsync(Loc.T("Act_RestartVideo"), () => cam.Client.RestartLiveAsync())
                        : await RunAsync(Loc.T("Act_GetVideo"), () => cam.Client.AcquireLiveAsync());
                }
                else ok = false;
                result.Text = ok ? T("Video angefordert", "Video requested") : T("Nicht verbunden – siehe Protokoll", "Not connected – see log");
            }
            catch (Exception ex) { result.Text = ex.Message; }
            finally { busy = false; }
        };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        timer.Tick += (_, _) => Refresh();
        try { Refresh(); timer.Start(); dialog.ShowDialog(); }
        finally { timer.Stop(); lifetime.Cancel(); }
    }
}
