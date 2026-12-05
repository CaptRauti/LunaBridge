using System.Windows;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Pairing;

namespace LunaBridge.Client;

public partial class SettingsWindow : Window
{
    public LunaBridgeSettings Settings { get; }

    // In Pair_Click getauscht: standardmaessig der echte BLE-Dienst, bei „Simulation“ der Mock.
    private IPairingService? _pairing;
    private CancellationTokenSource? _pairCts;

    public SettingsWindow(LunaBridgeSettings settings)
    {
        Settings = settings;
        InitializeComponent();
        LoadAdapters();
        // Aeltere Builds belegten dieses Feld mit dem Modellnamen, den die Kamera nie anzeigt —
        // dieser gespeicherte Platzhalter gilt als „kein Filter“.
        BleNameBox.Text = settings.CameraBleName == LunaBridgeSettings.DefaultBleNamePlaceholder
            ? string.Empty
            : settings.CameraBleName;
        SsidBox.Text = settings.CameraSsid;

        LanguageCombo.ItemsSource = Loc.Languages;
        LanguageCombo.SelectedItem = Loc.Languages.FirstOrDefault(l => l.Code == Loc.Normalize(settings.Language))
                                     ?? Loc.Languages[0];

        Log(Loc.T("Set_LogReady"));

        // Port als Text: eine Zahl mit Tippfehler soll beim Speichern auffallen, nicht beim Start
        // des Endpoints. Deshalb hier der gespeicherte Wert, nicht ein heimlich korrigierter.
        LocalControlCheck.IsChecked = settings.LocalControlEnabled;
        LocalControlPortBox.Text = settings.LocalControlPort.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private void LoadAdapters()
    {
        var wirelessOnly = WirelessOnlyCheck.IsChecked == true;
        var adapters = NetworkAdapterService.ListAdapters(wirelessOnly);
        AdapterCombo.ItemsSource = adapters;

        var current = adapters.FirstOrDefault(a => a.Id == Settings.WifiAdapterId);
        if (current is not null)
        {
            AdapterCombo.SelectedItem = current;
        }
        else if (adapters.Count == 1)
        {
            AdapterCombo.SelectedIndex = 0;
        }

        Log(Loc.F("Set_LogAdapters", adapters.Count,
            Loc.T(wirelessOnly ? "Set_OnlyWireless" : "Set_All")));
    }

    private void WirelessOnly_Click(object sender, RoutedEventArgs e) => LoadAdapters();
    private void RefreshAdapters_Click(object sender, RoutedEventArgs e) => LoadAdapters();

    private async void Pair_Click(object sender, RoutedEventArgs e)
    {
        var simulate = SimulateCheck.IsChecked == true;
        IPairingService pairing;
        if (simulate)
        {
            pairing = new MockPairingService();
            Log(Loc.T("Set_LogSimulation"));
        }
        else
        {
            var real = new BleLunaPairingService(BleNameBox.Text.Trim());
            real.Trace = Log;
            pairing = real;
        }
        _pairing = pairing;

        _pairCts = new CancellationTokenSource();
        PairButton.IsEnabled = false;
        CancelPairButton.IsEnabled = true;
        PairStatusText.Text = Loc.T("Set_StatusRunning");
        try
        {
            await foreach (var progress in pairing.PairAsync(_pairCts.Token))
            {
                // Zwischenzustaende bleiben der Enum-Name: das sind technische Kennungen aus dem
                // Pairing-Verlauf, die im Protokoll wiedererkennbar bleiben sollen. Nur die
                // sichtbaren Endzustaende sind uebersetzt.
                Log($"[{progress.State}] {progress.Message}");
                // Achtung: Der Zustand kommt aus der Async-Iteration des Dienstes. Sobald der
                // BLE-Transport eine Benachrichtigung (OnValueChanged aus einem Threadpool-
                // Thread) durchreicht, laeuft dieser Block nicht mehr auf dem UI-Thread —
                // jeder Steuerelement-Zugriff muss deshalb ueber den Dispatcher.
                Ui(() => PairStatusText.Text = progress.State.ToString());
                if (progress.State == PairingState.Paired)
                {
                    if (pairing.PairedCamera is { } cam)
                    {
                        Settings.PairedCameraName = cam.Name;
                        Settings.PairedCameraSerial = cam.SerialNumber;
                        if (!string.IsNullOrWhiteSpace(cam.WifiSsid))
                        {
                            Settings.CameraSsid = cam.WifiSsid;
                            Ui(() => SsidBox.Text = cam.WifiSsid);
                        }
                    }
                    if (pairing is BleLunaPairingService { Credentials: { } credentials })
                    {
                        Settings.CameraWifiPassword = credentials.Password;
                        Log(Loc.T("Set_LogPassword"));
                    }
                    Ui(() => PairStatusText.Text = Loc.T("Set_StatusPaired"));
                }
            }
        }
        catch (OperationCanceledException)
        {
            Log(Loc.T("Set_LogPairCancelled"));
            Ui(() => PairStatusText.Text = Loc.T("Set_StatusCancelled"));
        }
        catch (Exception ex)
        {
            Log(Loc.F("Set_LogError", ex.Message));
            Ui(() => PairStatusText.Text = Loc.T("Set_StatusError"));
        }
        finally
        {
            Ui(() =>
            {
                PairButton.IsEnabled = true;
                CancelPairButton.IsEnabled = false;
            });
            _pairCts?.Dispose();
            _pairCts = null;
        }
    }

    private void CancelPair_Click(object sender, RoutedEventArgs e) => _pairCts?.Cancel();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (AdapterCombo.SelectedItem is NetworkAdapterInfo adapter)
        {
            Settings.WifiAdapterId = adapter.Id;
            Settings.WifiAdapterName = adapter.Name;
        }
        Settings.CameraBleName = BleNameBox.Text.Trim();
        Settings.CameraSsid = SsidBox.Text.Trim();

        if (LanguageCombo.SelectedItem is LanguageOption language)
        {
            Settings.Language = language.Code;
        }

        // Der Endpoint: eine unbrauchbare Portangabe wird gemeldet statt stillschweigend
        // ueberschrieben. Sonst lauscht der Dienst spaeter auf einem anderen Port als dem, den
        // das Stream Deck kennt - und niemand weiss, warum.
        var portText = LocalControlPortBox.Text.Trim();
        if (!int.TryParse(portText, System.Globalization.NumberStyles.None,
                          System.Globalization.CultureInfo.InvariantCulture, out var port) ||
            port < 1024 || port > 65535)
        {
            MessageBox.Show(this, Loc.T("Set_LocalControlPortBad"), Loc.T("Set_Title"),
                            MessageBoxButton.OK, MessageBoxImage.Warning);
            LocalControlPortBox.Focus();
            LocalControlPortBox.SelectAll();
            return;
        }
        Settings.LocalControlPort = port;
        Settings.LocalControlEnabled = LocalControlCheck.IsChecked == true;

        // Das Live-Bild ist fest auf 1280x720 — es gibt keine Aufloesungswahl mehr.
        Settings.PreferredWidth = Settings.PreferredHeight = Settings.PreferredFps = null;

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _pairCts?.Cancel();
        DialogResult = false;
    }

    // Pairing laeuft asynchron; Trace-Callbacks des BLE-Transports (GATT-Benachrichtigungen)
    // kommen aus Threadpool-Threads. Jeder Zugriff auf das Fenster muss deshalb ueber den
    // Dispatcher laufen — sonst bricht die Kopplung mit „Der aufrufende Thread kann nicht auf
    // dieses Objekt zugreifen, da sich das Objekt im Besitz eines anderen Threads befindet“ ab.
    private void Ui(Action action)
    {
        if (Dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            Dispatcher.BeginInvoke(action);
        }
    }

    private void Log(string message) => Ui(() =>
    {
        LogBox.AppendText($"{DateTime.Now:HH:mm:ss}  {message}\n");
        LogBox.ScrollToEnd();
    });
}
