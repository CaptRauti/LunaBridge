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
        LoadAdapters(settings.WifiAdapterId);
        LoadControls(settings);

        Log(Loc.T("Set_LogReady"));
    }

    /// <summary>
    /// Die sichtbaren Felder aus einer Einstellung fuellen — beim Oeffnen aus der gespeicherten,
    /// beim Zuruecksetzen aus einer frischen. Die Kopplungsgeheimnisse (WLAN-Passwort, gekoppelte
    /// Kamera) stehen bewusst nicht hier: sie sind in diesem Fenster nicht sichtbar, und ohne die
    /// Kamera waeren sie nicht wiederzubeschaffen.
    /// </summary>
    private void LoadControls(LunaBridgeSettings source)
    {
        // Aeltere Builds belegten dieses Feld mit dem Modellnamen, den die Kamera nie anzeigt —
        // dieser gespeicherte Platzhalter gilt als „kein Filter“.
        BleNameBox.Text = source.CameraBleName == LunaBridgeSettings.DefaultBleNamePlaceholder
            ? string.Empty
            : source.CameraBleName;
        SsidBox.Text = source.CameraSsid;

        LanguageCombo.ItemsSource = Loc.Languages;
        LanguageCombo.SelectedItem = Loc.Languages.FirstOrDefault(l => l.Code == Loc.Normalize(source.Language))
                                     ?? Loc.Languages[0];

        // Port als Text: eine Zahl mit Tippfehler soll beim Speichern auffallen, nicht beim Start
        // des Endpoints. Deshalb hier der gespeicherte Wert, nicht ein heimlich korrigierter.
        LocalControlCheck.IsChecked = source.LocalControlEnabled;
        LocalControlPortBox.Text = source.LocalControlPort.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Die Titelleiste zeichnet Windows selbst und folgt der Systemeinstellung — im dunklen Design
    /// bliebe sie sonst ein heller Streifen ueber der dunklen Flaeche. Wie beim Hauptfenster wird
    /// sie beim Erscheinen mitgefaerbt; ein Wechsel waehrend der Anzeige kommt aus
    /// <see cref="Theming.Theme.Apply"/>.
    /// </summary>
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        Theming.TitleBar.Apply(this, Theming.Theme.IsDark);
    }

    private void LoadAdapters() => LoadAdapters(Settings.WifiAdapterId);

    /// <summary>
    /// Adapterliste fuellen und den zu einer Kennung passenden auswaehlen. Die Kennung kommt beim
    /// Oeffnen aus der gespeicherten Einstellung, beim Zuruecksetzen aus einer frischen — sonst
    /// waehlte das Zuruecksetzen heimlich den alten Adapter wieder aus.
    /// </summary>
    private void LoadAdapters(string? adapterId)
    {
        var wirelessOnly = WirelessOnlyCheck.IsChecked == true;
        var adapters = NetworkAdapterService.ListAdapters(wirelessOnly);
        AdapterCombo.ItemsSource = adapters;

        var current = adapters.FirstOrDefault(a => a.Id == adapterId);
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

    /// <summary>
    /// Punkt 4 (Block B): das Windows-WLAN-Profil der Kamera auf genau diesen Adapter binden und von
    /// allen anderen WLAN-Adaptern entfernen.
    ///
    /// SSID und Passwort kommen aus der BLE-Kopplung — ohne sie gibt es nichts zu schreiben, und der
    /// Knopf sagt das, statt ein leeres Profil anzulegen. Der Ablauf selbst (validieren, aufraeumen,
    /// importieren, nachlesen) liegt in <see cref="WlanAdapterSetup"/> und wird hier nur protokolliert:
    /// jede Zeile traegt Art und Ergebnis, weil netsh „erfolgreich" auch dann meldet, wenn nichts
    /// gespeichert wurde — die Wahrheit steht in der Zeile mit der Art <c>Verify</c>.
    /// </summary>
    private async void SetupAdapter_Click(object sender, RoutedEventArgs e)
    {
        if (AdapterCombo.SelectedItem is not NetworkAdapterInfo adapter)
        {
            Log(Loc.T("Set_LogAdapterMissing"));
            return;
        }
        if (!adapter.IsWireless)
        {
            // Ein LAN-Adapter kann kein WLAN-Profil tragen; die Liste zeigt ihn nur, wenn der
            // Filter „nur WLAN" aus ist.
            Log(Loc.F("Set_LogAdapterNotWireless", adapter.Name));
            SetupAdapterText.Text = Loc.T("Set_AdapterNotWireless");
            return;
        }

        string ssid = SsidBox.Text.Trim();
        string password = Settings.CameraWifiPassword ?? string.Empty;
        if (ssid.Length == 0 || password.Length == 0)
        {
            Log(Loc.T("Set_LogAdapterNoCredentials"));
            SetupAdapterText.Text = Loc.T("Set_AdapterNeedsPairing");
            return;
        }

        // Alle anderen WLAN-Adapter: von ihnen muss das Profil weg (sonst kann die eingebaute Karte
        // die Kamera-AP automatisch verbinden und die Internetverbindung kappen).
        // Der gewaehlte Adapter aus der Liste, nicht die gespeicherte GUID: sonst bleibt der zuletzt
        // gebundene Adapter aus der Aufraeumliste draussen und behaelt das Kamera-Profil.
        var others = WlanAdapterSetup.OtherAdapterNames(
            NetworkAdapterService.ListAdapters(wirelessOnly: true), adapter);

        SetupAdapterButton.IsEnabled = false;
        SetupAdapterText.Text = string.Empty;
        Log(Loc.F("Set_LogAdapterSetupStart", adapter.Name, others.Count));
        try
        {
            var report = await WlanAdapterSetup.RunAsync(new WlanSetupRequest(
                adapter.Name, ssid, password, others, ReplaceExisting: true));

            foreach (var step in report.Steps)
            {
                Log($"[{step.Kind}/{step.Outcome}] {step.Message}"
                    + (string.IsNullOrWhiteSpace(step.Detail) ? string.Empty : $" — {step.Detail}"));
            }

            SetupAdapterText.Text = report.Ok ? Loc.T("Set_AdapterOk") : Loc.T("Set_AdapterFailed");
            Log(report.Ok ? Loc.T("Set_LogAdapterOk") : Loc.T("Set_LogAdapterFailed"));
        }
        catch (Exception ex)
        {
            Log(Loc.F("Set_LogError", ex.Message));
            SetupAdapterText.Text = Loc.T("Set_AdapterFailed");
        }
        finally
        {
            SetupAdapterButton.IsEnabled = true;
        }
    }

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

    /// <summary>
    /// Alle sichtbaren Felder auf die Vorgabewerte stellen. Geschrieben wird erst mit „Speichern“ —
    /// wer danach abbricht, behaelt seine Einstellung. Die Kopplung bleibt unberuehrt.
    /// </summary>
    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(this, Loc.T("Set_ResetAsk"), Loc.T("Set_Title"),
                            MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
        {
            return;
        }

        var defaults = new LunaBridgeSettings();

        // Die gezogene Aufteilung haengt an keinem Feld in diesem Fenster: sie wird hier direkt
        // zurueckgesetzt, sonst ueberlebte sie ein „Zuruecksetzen“ unbemerkt.
        Settings.PreviewColumnWidth = 0;
        Settings.LeftSectionHeights = null;

        LoadAdapters(defaults.WifiAdapterId);
        LoadControls(defaults);
        Log(Loc.T("Set_LogReset"));
    }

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
