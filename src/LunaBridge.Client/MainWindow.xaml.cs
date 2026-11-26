using System.Windows;
using LunaBridge.Core.Config;

namespace LunaBridge.Client;

public partial class MainWindow : Window
{
    private LunaBridgeSettings _settings;

    public MainWindow()
    {
        InitializeComponent();
        _settings = SettingsStore.Load();
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        AdapterText.Text = _settings.WifiAdapterName ?? "(keine WLAN-Karte gewählt — Einstellungen öffnen)";
        CameraText.Text = _settings.IsPaired
            ? $"{_settings.PairedCameraName} (SN {_settings.PairedCameraSerial})"
            : "(nicht gekoppelt)";
        SsidText.Text = _settings.CameraSsid;
        FormatText.Text = _settings.PreferredWidth is null
            ? "(Standard 1280×720 @ 25 fps — nach Verbindung anpassbar)"
            : $"{_settings.PreferredWidth}×{_settings.PreferredHeight} @ {_settings.PreferredFps} fps";
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            SettingsStore.Save(_settings);
            RefreshStatus();
        }
    }

    private void Connect_Click(object sender, RoutedEventArgs e)
    {
        var missing = new List<string>();
        if (!_settings.HasWifiAdapter) missing.Add("WLAN-Karte wählen");
        if (!_settings.IsPaired) missing.Add("Kamera koppeln");

        if (missing.Count > 0)
        {
            MessageBox.Show(this,
                "Noch offen:\n · " + string.Join("\n · ", missing),
                "Noch nicht bereit", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        MessageBox.Show(this,
            "Verbindungsaufbau (WLAN-Join → TCP 6666 → Live) wird mit der echten Kamera aktiviert.",
            "LunaBridge", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
