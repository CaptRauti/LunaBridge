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
        var wizardTitle = T("Einrichtungsassistent", "Setup wizard");
        var centerTitle = T("Diagnosezentrum", "Diagnostics center");
        var mode = new Button { Content = wizardTitle, HorizontalAlignment = HorizontalAlignment.Left,
            Padding = new Thickness(12, 6, 12, 6) };
        body.Children.Add(mode);
        var heading = Line(centerTitle, true);
        var guidance = Line();
        var navigation = new WrapPanel();
        body.Children.Add(navigation);
        Button StepButton(string text)
        {
            var button = new Button { Content = text, Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(3) };
            navigation.Children.Add(button);
            return button;
        }
        var back = StepButton(T("Zurueck", "Back"));
        var settings = StepButton(T("Adapter & Kopplung …", "Adapter & pairing …"));
        var next = StepButton(T("Weiter", "Next"));
        int step = 0;
        var state = Line(heading: true);
        var frames = Line();
        Line(T("Dienst", "Service") + ": " + cam.ServiceName + " · " + cam.PipeName);
        Line(T("WLAN am PC", "PC Wi-Fi"), true);
        var network = Line();
        var savedLine = Line();
        bool? found = null, observed = null, matches = null;
        int? sampledIndex = null;
        int generation = 0;
        ConnectionReport? report = null;
        var match = Line();
        Line(T("Neu verbinden nutzt nur den Dienst dieser Kamera. WLAN und Adapterbindung bleiben unveraendert.",
               "Reconnect uses only this camera's service. Wi-Fi and adapter binding stay unchanged."));
        Line(T("JSON enthaelt nur Status und Messwerte, keine Namen, Adressen, GUIDs oder Logs.",
            "JSON contains only state and metrics, no names, addresses, GUIDs or logs."));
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
        var export = ActionButton(T("Anonymes JSON …", "Anonymous JSON …"));
        ActionButton(T("Schliessen", "Close")).IsCancel = true;
        var watch = new ConnectionWatch();
        using var lifetime = new CancellationTokenSource();
        var token = lifetime.Token;
        bool reading = false, busy = false;
        long nextRead = 0;
        async Task ReadNetworkAsync()
        {
            reading = true;
            var index = CurrentIndex();
            var request = generation;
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
                if (token.IsCancellationRequested || index != CurrentIndex() || request != generation) return;
                found = index is > 0 || (primary && Guid.TryParse(_settings.WifiAdapterId, out var guid) && guid != Guid.Empty)
                    ? adapter != null : null;
                observed = adapter == null ? null : !string.IsNullOrWhiteSpace(ssid);
                matches = primary ? ConnectionReport.CompareBinding(_settings.WifiAdapterId, _settings.CameraSsid, adapter?.Id, ssid) : null;
                network.Text = (index is > 0 ? $"ifIndex {index}" : T("Dienstbindung unbekannt", "Service binding unknown"))
                    + $" · {adapter?.Name ?? (cam.Client.IsConnected ? cam.Status?.AdapterName : null) ?? unknown}\nGUID: {adapter?.Id ?? unknown}\nSSID: {ssid ?? unknown}";
                match.Text = !primary ? "" : matches is null ? T("Abgleich nicht moeglich.", "Cannot verify binding.") : matches.Value
                    ? T("GUID und SSID stimmen ueberein.", "GUID and SSID match.")
                    : T("GUID oder SSID weicht ab.", "GUID or SSID differs.");
            }
            catch (Exception) { found = observed = matches = null; network.Text = T("WLAN-Daten nicht verfuegbar", "Wi-Fi details unavailable"); match.Text = ""; }
            finally { reading = false; nextRead = request == generation ? Environment.TickCount64 + 5000 : 0; }
        }
        int? CurrentIndex() => cam.Client.IsConnected ? cam.Status?.NetworkInterfaceIndex : null;
        void ResetNetwork()
        {
            generation++;
            nextRead = 0;
            sampledIndex = CurrentIndex();
            found = observed = matches = null;
            network.Text = unknown;
            match.Text = "";
        }
        void Refresh()
        {
            if (sampledIndex != CurrentIndex()) ResetNetwork();
            var s = cam.Client.IsConnected ? cam.Status : null;
            savedLine.Text = primary ? T("Gespeichert", "Saved") + $": {_settings.WifiAdapterName} · SSID {_settings.CameraSsid}\nGUID: {_settings.WifiAdapterId ?? unknown}"
                : T("Die Einstellungen der ersten Kamera gelten hier nicht.", "The first camera's settings do not apply here.");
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
            report = new ConnectionReport(cam.Client.IsConnected, link, s?.Frames, watch.ProgressAgeMs,
                s?.Width, s?.Height, s?.Fps, s?.Capture?.Capturing, found, observed, matches);
            if (s is { Width: > 0, Height: > 0 }) frames.Text += $"\n{s.Width} × {s.Height} · {s.Fps} fps (nominal)";
            reconnect.IsEnabled = !busy && cam.Status?.Capture?.Capturing != true && link is VideoLink.Offline or VideoLink.Stalled;
            mode.Content = step == 0 ? wizardTitle : centerTitle;
            navigation.Visibility = step == 0 ? Visibility.Collapsed : Visibility.Visible;
            settings.Visibility = primary && step == 1 ? Visibility.Visible : Visibility.Collapsed;
            settings.IsEnabled = !busy && cam.Status?.Capture?.Capturing != true;
            back.IsEnabled = step > 1;
            next.Content = step == 3 ? centerTitle : T("Weiter", "Next");
            heading.Text = step switch
            {
                1 => "1 / 3 · " + T("WLAN einrichten", "Set up Wi-Fi"),
                2 => "2 / 3 · " + T("Dienst verbinden", "Connect service"),
                3 => "3 / 3 · " + T("Video pruefen", "Check video"),
                _ => centerTitle
            };
            guidance.Text = step switch
            {
                1 when !primary => T("Verbinde den eigenen WLAN-Adapter dieser Kamera mit ihrem Netz. Pruefe unten die Dienstbindung.", "Connect this camera's dedicated adapter to its network. Check the service binding below."),
                1 when matches != true => T("Kamera einschalten, Adapter auswaehlen, koppeln und speichern. Danach GUID und SSID unten pruefen.", "Power on the camera, choose its adapter, pair and save. Then check GUID and SSID below."),
                1 => T("Gespeichertes WLAN gefunden. Weiter zum Dienst.", "Saved Wi-Fi found. Continue to the service."),
                2 when cam.Client.IsConnected => T("Steuerkanal verbunden. Weiter zur Bildpruefung.", "Control channel connected. Continue to video check."),
                2 => T("Unten neu verbinden. Bleibt der Kanal offline, den angegebenen Dienst in Windows pruefen.", "Reconnect below. If still offline, check the listed Windows service."),
                _ when cam.Status?.Capture?.Capturing == true => T("Aufnahme aktiv. Neu verbinden ist gesperrt.", "Recording active. Reconnect is locked."),
                _ when link == VideoLink.Live => T("Neue Frames erkannt. Pruefe die Vorschau und waehle die Kamera in der Ziel-App.", "New frames detected. Check preview and select the camera in your target app."),
                _ when link == VideoLink.Checking => T("Warte auf neue Bilder …", "Waiting for new frames …"),
                _ when matches == false => T("WLAN-Bindung pruefen, dann neu verbinden.", "Check Wi-Fi binding, then reconnect."),
                _ => T("Kamera und WLAN pruefen, dann unten neu verbinden.", "Check camera and Wi-Fi, then reconnect below.")
            };
            if (!reading && Environment.TickCount64 >= nextRead) _ = ReadNetworkAsync();
        }
        mode.Click += (_, _) => { step = step == 0 ? 1 : 0; Refresh(); };
        next.Click += (_, _) => { step = step == 3 ? 0 : step + 1; Refresh(); };
        back.Click += (_, _) => { step--; Refresh(); };
        settings.Click += (sender, args) =>
        {
            Settings_Click(sender, args);
            ResetNetwork();
            Refresh();
        };
        export.Click += (_, _) =>
        {
            Refresh();
            string json = report!.AnonymousJson();
            var picker = new Microsoft.Win32.SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "LunaBridge-diagnostics.json" };
            try
            {
                if (picker.ShowDialog(dialog) != true) return;
                System.IO.File.WriteAllText(picker.FileName, json);
                result.Text = T("Bericht gespeichert.", "Report saved.");
            }
            catch (Exception ex) { result.Text = ex.Message; }
        };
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
