using System.Windows;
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
        Log("Bereit. WLAN-Karte waehlen, dann Kopplung starten.");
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

        Log($"{adapters.Count} Adapter gelistet ({(wirelessOnly ? "nur WLAN" : "alle")}).");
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
            Log("Simulation aktiv — es wird kein Bluetooth kontaktiert.");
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
        PairStatusText.Text = "laeuft …";
        try
        {
            await foreach (var progress in pairing.PairAsync(_pairCts.Token))
            {
                Log($"[{progress.State}] {progress.Message}");
                PairStatusText.Text = progress.State.ToString();
                if (progress.State == PairingState.Paired)
                {
                    if (pairing.PairedCamera is { } cam)
                    {
                        Settings.PairedCameraName = cam.Name;
                        Settings.PairedCameraSerial = cam.SerialNumber;
                        if (!string.IsNullOrWhiteSpace(cam.WifiSsid))
                        {
                            Settings.CameraSsid = cam.WifiSsid;
                            SsidBox.Text = cam.WifiSsid;
                        }
                    }
                    if (pairing is BleLunaPairingService { Credentials: { } credentials })
                    {
                        Settings.CameraWifiPassword = credentials.Password;
                        Log("WLAN-Passwort der Kamera uebernommen (wird nicht protokolliert).");
                    }
                    PairStatusText.Text = "gekoppelt";
                }
            }
        }
        catch (OperationCanceledException)
        {
            Log("Kopplung abgebrochen.");
            PairStatusText.Text = "abgebrochen";
        }
        catch (Exception ex)
        {
            Log($"Fehler: {ex.Message}");
            PairStatusText.Text = "Fehler";
        }
        finally
        {
            PairButton.IsEnabled = true;
            CancelPairButton.IsEnabled = false;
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

        // Das Live-Bild ist fest auf 1280x720 — es gibt keine Aufloesungswahl mehr.
        Settings.PreferredWidth = Settings.PreferredHeight = Settings.PreferredFps = null;

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        _pairCts?.Cancel();
        DialogResult = false;
    }

    private void Log(string message)
    {
        LogBox.AppendText($"{DateTime.Now:HH:mm:ss}  {message}\n");
        LogBox.ScrollToEnd();
    }
}
