using System.Windows;
using LunaBridge.Core.Config;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Pairing;

namespace LunaBridge.Client;

public partial class SettingsWindow : Window
{
    public LunaBridgeSettings Settings { get; }

    // Swapped to BleLunaPairingService once the BLE handshake is implemented.
    private readonly IPairingService _pairing = new MockPairingService();
    private CancellationTokenSource? _pairCts;

    public SettingsWindow(LunaBridgeSettings settings)
    {
        Settings = settings;
        InitializeComponent();
        LoadAdapters();
        BleNameBox.Text = settings.CameraBleName;
        SsidBox.Text = settings.CameraSsid;
        Log("Bereit. WLAN-Karte wählen, dann Pairing starten.");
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
        _pairCts = new CancellationTokenSource();
        PairButton.IsEnabled = false;
        CancelPairButton.IsEnabled = true;
        PairStatusText.Text = "läuft …";
        try
        {
            await foreach (var progress in _pairing.PairAsync(_pairCts.Token))
            {
                Log($"[{progress.State}] {progress.Message}");
                PairStatusText.Text = progress.State.ToString();
                if (progress.State == PairingState.Paired)
                {
                    if (_pairing is MockPairingService mock && mock.PairedCamera is { } cam)
                    {
                        Settings.PairedCameraName = cam.Name;
                        Settings.PairedCameraSerial = cam.SerialNumber;
                    }
                    PairStatusText.Text = "gekoppelt";
                }
            }
        }
        catch (OperationCanceledException)
        {
            Log("Pairing abgebrochen.");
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

        Settings.PreferredWidth = Settings.PreferredHeight = Settings.PreferredFps = null;
        if (ResolutionCombo.SelectedIndex > 0)
        {
            (Settings.PreferredWidth, Settings.PreferredHeight) = ResolutionCombo.SelectedIndex switch
            {
                1 => (1280, 720),
                2 => (1280, 960),
                3 => (1920, 1080),
                _ => ((int?)null, (int?)null),
            };
        }
        if (FpsCombo.SelectedIndex > 0 && int.TryParse(
                ((System.Windows.Controls.ComboBoxItem)FpsCombo.SelectedItem).Content?.ToString(), out var fps))
        {
            Settings.PreferredFps = fps;
        }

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
