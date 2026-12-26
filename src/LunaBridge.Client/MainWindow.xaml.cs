using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.ServiceProcess;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LunaBridge.Client.Layout;
using LunaBridge.Client.Localization;
using LunaBridge.Client.Theming;
using LunaBridge.Core.Config;
using LunaBridge.Core.Diagnostics;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Update;
using LunaBridge.Core.Video;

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

    /// <summary>
    /// Die Kameras, die dieses Fenster steuern kann: je Kamera ein eigener Steuerkanal
    /// (Named Pipe). "LunaBridge" ist der installierte Dienst (Kamera an WLAN 3), "LunaBridge 2"
    /// der zweite Dienst aus <c>scripts\install-lunabridge2.ps1</c> (Kamera an WLAN 4).
    /// Beide Kameras heißen 192.168.42.1 — unterschieden werden sie nur durch den Adapter
    /// (ifIndex) des jeweiligen Dienstes, nicht durch die Adresse.
    /// </summary>
    private static readonly (string Label, string Pipe, string Service)[] KnownCameras =
    [
        ("LunaBridge", LunaControlCommands.DefaultPipeName, "LunaBridge"),
        ("LunaBridge 2", "lb-ctl-cam2", "LunaBridge2"),
    ];

    private readonly List<CameraEntry> _cameras;
    private int _selected;
    private LunaBridgeSettings _settings;
    private Process? _service;
    private bool _autoConnect;
    private bool _tickRunning;
    private bool _ready;                   // Konstruktor fertig: erst dann darf der Kamerawechsel laufen
    private readonly UpdateChecker _updates = new();
    private bool _updateBusy;
    private DateTime _lastLiveSend = DateTime.MinValue;   // Live-Regler: hoechstens ~20 Nachrichten/s

    // ---- Live-Vorschau -----------------------------------------------------
    // Die Vorschau liest denselben Bildspeicher, den die virtuelle Kamera benutzt: kein zweiter
    // Bildabruf an die Kamera (sie bedient nur einen), kein zusaetzlicher Netzverkehr. Der Dienst
    // veroeffentlicht den Namen des Rings im Status (RingName).
    private FrameRing? _previewRing;       // read-only geoeffnetes Mapping; der Loop gibt es frei
    private string? _previewRingName;      // Name, zu dem das offene Mapping gehoert
    private WriteableBitmap? _previewBitmap;
    private byte[]? _previewNv12;          // letztes gelesenes Bild (NV12)
    private byte[]? _previewBgra;          // fertig konvertiertes Bild fuer WriteableBitmap
    private CancellationTokenSource? _previewCts;
    private int _previewW, _previewH, _previewStride;
    private long _previewFrames;           // gezeichnete Bilder: die ehrliche Antwort auf "laeuft sie?"
    private bool _recordBusy, _trackBusy;  // je Art ein Befehl gleichzeitig

    private static readonly Brush LampOff = new SolidColorBrush(Color.FromRgb(0x66, 0x66, 0x66));
    private static readonly Brush LampOn = new SolidColorBrush(Color.FromRgb(0xE0, 0x30, 0x20));
    /// <summary>
    /// Warnfarbe fuer die Telemetriezeile (schwacher Akku, volle Karte, heisser Sensor). Bewusst
    /// orange und nicht das Aufnahme-Rot: "Vorsicht" ist keine laufende Aufnahme.
    /// </summary>
    private static readonly Brush WarnBrush = new SolidColorBrush(Color.FromRgb(0xE0, 0x90, 0x20));

    /// <summary>
    /// Official NDI download page. The NDI Tools package includes the runtime and is free; the
    /// button next to the NDI line opens it while the service reports the runtime as missing.
    /// </summary>
    private const string NdiDownloadUrl = "https://ndi.video/tools/download/";

    // ------------------------------------------------------------- Bildqualitaet
    // Die Qualitaetsflags (--width/--height/--upscale/--hwdec/--sharpen/--denoise) stehen in der
    // Dienst-Registrierung und werden beim Start gelesen. Die App schreibt sie daher nicht selbst,
    // sondern ruft Set-LunaBridgeQuality.ps1 erhoeht auf; das Skript aendert ausschliesslich diese
    // Flags und startet den Dienst neu. Die Kamera-Registrierung bleibt unberuehrt - ein
    // Neuanlegen der virtuellen Kamera hinterliesse Doppel-Eintraege in Teams/Zoom.
    //
    // Jedes Profil kennt seinen "Fingerabdruck": genau den Text, den VideoPipelineOptions.Describe()
    // im Status meldet, plus die Bildgroesse. Nur so kann die Liste den IST-Zustand des Dienstes
    // vorauswaehlen, statt einen Wunsch zu behaupten.
    private sealed record QualityPreset(string LabelKey, string[] Args, string MatchPipeline, int Width, int Height);

    private static readonly QualityPreset[] QualityPresets =
    [
        new("Qp_Off", ["-ResetQuality"], "off", 1280, 720),
        // Jedes Preset nennt die VOLLSTAENDIGE Filterkette. Ohne die "off"-Werte kaeme ein Filter
        // aus dem vorigen Profil zurueck (das Skript behaelt nicht genannte Flags bei), der Dienst
        // meldete dann z. B. "upscale=cpu(lanczos)+hwdec=cuda+sharpen=cas", obwohl "1080p, Lanczos, CPU"
        // gewaehlt war: die Kette passte nie zu MatchPipeline und die Hinweiszeile blieb stehen.
        new("Qp_1080Cpu",
            ["-Width", "1920", "-Height", "1080", "-Upscale", "cpu", "-UpscaleAlgo", "lanczos",
             "-Hwdec", "off", "-Sharpen", "off", "-Denoise", "off"],
            "upscale=cpu(lanczos)", 1920, 1080),
        new("Qp_1080CpuCas",
            ["-Width", "1920", "-Height", "1080", "-Upscale", "cpu", "-UpscaleAlgo", "lanczos",
             "-Hwdec", "off", "-Sharpen", "cas", "-SharpenStrength", "0.5", "-Denoise", "off"],
            "upscale=cpu(lanczos)+sharpen=cas", 1920, 1080),
        new("Qp_1080Cuda",
            ["-Width", "1920", "-Height", "1080", "-Upscale", "cuda", "-UpscaleAlgo", "lanczos", "-Hwdec", "cuda",
             "-Sharpen", "off", "-Denoise", "off"],
            "upscale=cuda(lanczos)+hwdec=cuda", 1920, 1080),
        new("Qp_1080CudaCas",
            ["-Width", "1920", "-Height", "1080", "-Upscale", "cuda", "-UpscaleAlgo", "lanczos", "-Hwdec", "cuda",
             "-Sharpen", "cas", "-SharpenStrength", "0.5", "-Denoise", "off"],
            "upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas", 1920, 1080),
        new("Qp_1440Cuda",
            ["-Width", "2560", "-Height", "1440", "-Upscale", "cuda", "-UpscaleAlgo", "lanczos", "-Hwdec", "cuda",
             "-Sharpen", "cas", "-SharpenStrength", "0.5", "-Denoise", "off"],
            "upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas", 2560, 1440),
    ];

    private bool _qualityUiReady;   // erst nach dem Fuellen darf ein Wechsel als Bedienung gelten

    // Der Bediener hat ein Profil gewaehlt: die Liste gehoert von da an ihm, bis der Dienst genau
    // dieses Profil meldet (oder die Kamera gewechselt wurde). Ohne dieses Merkmal setzte der
    // Sekundentakt des Statuslaufs die Auswahl sofort auf den laufenden Dienst zurueck - in der
    // Bedienung sieht das aus, als springe das Menue von selbst auf den alten Wert.
    private bool _qualityUserChoice;

    // Die Geometrie, die der DIENST gerade faehrt (aus seiner Statuszeile), nicht die, die in den
    // Kontrollkaestchen steht: die Achseninvertierung gehoert zum Bild, das der Bediener vor sich
    // sieht. Zwischen "Kaestchen umgelegt" und "Dienst neu gestartet" ist das noch die alte.
    private ImageTransform _runningTransform = ImageTransform.None;

    // Wie bei der Qualitaetsliste: das Vorbelegen aus dem Status ist keine Bedienung.
    private bool _transformUiReady;

    // Der Bediener hat an den Geometrie-Kaestchen gedreht, der Dienst weiss noch nichts davon.
    private bool _transformUserChoice;

    /// <summary>Skript, das die Qualitaetsflags eines Dienstes setzt (liegt neben dem Installer).</summary>
    private static string QualityScriptPath() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "LunaBridge", "install", "Set-LunaBridgeQuality.ps1");

    /// <summary>Log und Exit-Code-Datei des Skripts (der Exit-Code kommt ueber die Datei zurueck:
    /// mit "runas" laesst sich der Kindprozess-Status nicht auslesen).</summary>
    private static string QualityExitPath() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "LunaBridge", "quality.exit");

    private static string QualityLogPath() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "LunaBridge", "quality.log");

    /// <summary>Eine steuerbare Kamera: eigener Kanal, eigener letzter Status.</summary>
    private sealed class CameraEntry(string label, string pipeName, string serviceName)
    {
        public string Label { get; } = label;
        public string PipeName { get; } = pipeName;

        /// <summary>Windows-Dienstname dieser Kamera - Grundlage fuer Deinstallation und Diagnose-ZIP.</summary>
        public string ServiceName { get; } = serviceName;
        public LunaControlClient Client { get; } = new(pipeName);
        public LunaStatus? Status { get; set; }

        /// <summary>Je Kamera einmal: das automatische "Bild holen" darf sich nicht wiederholen.</summary>
        public bool AutoLiveRequested { get; set; }
    }

    /// <summary>Der Kanal der gerade gewaehlten Kamera — alle Knoepfe wirken auf sie.</summary>
    private LunaControlClient Client => _cameras[_selected].Client;
    private bool _gimbalDragging;          // Griff in Bewegung: keine Rueckmeldung in den Regler
    private bool _gimbalBusy;              // ein set-angle gleichzeitig (die Steuer-Pipe vertraegt keine zwei)
    private bool _gimbalPending;           // waehrend des Sendens weitergezogen: danach noch einmal
    private double _sentYaw = double.NaN, _sentPitch = double.NaN;
    private bool _zoomDragging;            // Zoom-Griff in Bewegung
    private bool _zoomBusy;                // ein set-zoom gleichzeitig (wie beim Winkel)
    private bool _zoomPending;             // waehrend des Sendens weitergezogen: danach noch einmal
    private double _sentZoom = double.NaN;
    private DateTime _lastZoomSend = DateTime.MinValue;   // Live-Zoom: hoechstens ~10 Nachrichten/s

    // --- Bildeinstellungen (cmd 9 SET / cmd 10 GET) -----------------------------------------------

    /// <summary>Die Seite, die die Kamera zuletzt gemeldet hat. Sie ist die Grundlage jeder
    /// Aenderung: die Regler bestimmen nur die Felder, die sie auch anzeigen.</summary>
    private ImageSettings? _imagePage;
    private bool _imageBusy;               // ein set-image gleichzeitig
    private bool _imagePending;            // waehrend des Sendens weitergeklickt: danach noch einmal
    private bool _imagePendingReadBack;    // der wartende Aufruf will ein Ruecklesen (nicht live)
    private bool _imageEvDragging;
    private bool _imageUiUpdating;         // wir schreiben die Regler, nicht der Bediener
    // XAML feuert "Checked" schon beim Aufbau des Fensters - zu dem Zeitpunkt sind die spaeter
    // deklarierten Felder (ImagePro, ImageProPanel) noch null. Ohne dieses Tor stirbt der Prozess
    // beim Start an einer NullReferenceException (gemessen 2026-12-02).
    private bool _imageUiReady;

    /// Oberflaechenauswahl: solange false, gilt ein SelectionChanged als Aufbau, nicht als Bedienung.
    private bool _layoutUiReady;
    private ImageSettings? _sentImage;
    private DateTime _lastImageSend = DateTime.MinValue;  // EV-Live: hoechstens ~10 Nachrichten/s
    private double[] _shutterValues = Array.Empty<double>();  // Index -> Sekunden (0 = Auto)

    public MainWindow()
    {
        InitializeComponent();
        _cameras = KnownCameras.Select(c => new CameraEntry(c.Label, c.Pipe, c.Service)).ToList();
        CameraBox.ItemsSource = _cameras.Select(c => c.Label).ToList();
        _settings = SettingsStore.Load();
        IpBox.Text = string.IsNullOrWhiteSpace(_settings.CameraHost) ? "192.168.42.1" : _settings.CameraHost;

        // Zwei Nutzerentscheidungen, die bleiben sollen: Live-Regler und Auto-Update.
        LiveDragBox.IsChecked = _settings.LiveSliderWhileDragging;
        AutoUpdateBox.IsChecked = _settings.CheckForUpdatesOnStartup;

        // Das Objektiv wird bewusst NICHT gemerkt: jeder Start beginnt mit dem Weitwinkel - dem
        // Objektiv, mit dem die Kamera ausgeliefert wird. Die Telelinse ist eine Zusatzanschaffung;
        // ihr Zoom-Fenster (4,5x-22,5x) wird erst durch die Auswahl aktiv. Hier explizit gesetzt,
        // damit der Standard nicht davon abhaengt, in welcher Reihenfolge XAML die Felder fuellt.
        LensWide.IsChecked = true;
        ApplyLensWindow();
        VersionValue.Text = $"{Loc.T("Txt_Version")} {LunaVersion.Current}";
        UpdateThemeButton();  // Beschriftung des Umschalters haengt an der Sprache
        // Deinstallieren geht nur bei einer installierten Fassung (Eintrag in "Apps & Features").
        UninstallBtn.IsEnabled = InstalledUninstallerPath() is not null;
        UpdateCameraValue();
        UpdateZoomLabel();   // Startwert der Zoom-Anzeige (siehe UpdateZoomLabel)
        FillImagePickers();  // Auswahllisten der Bildeinstellungen (Werte = die der Kamera)
        FillQualityBox();    // Profile der Bildqualitaet (Beschriftungen in der aktuellen Sprache)
        UpdateImageLabels();
        FillLayoutBox();     // Oberflaechen (Assistent/Cockpit/Studio) in die Kopfzeile
        ApplyLayout(_settings.Layout);   // Anordnung herstellen — Standard ist "assistant"
        _imageUiReady = true;   // ab hier darf ein Ereignis als Bedienung gelten

        // Zieht der Anwender an einem Trenner, wandert die neue Groesse sofort in die Einstellungen.
        AddHandler(Thumb.DragCompletedEvent, new DragCompletedEventHandler(Splitter_DragCompleted));

        // Auto-Update: still im Hintergrund. Kein Netz oder kein GitHub ist kein Fehlerfall -
        // so etwas landet im Log, nicht in einem Dialog beim Start.
        if (_settings.CheckForUpdatesOnStartup)
        {
            Loaded += async (_, _) => await CheckForUpdateAsync(silent: true);
        }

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

            // Zustandszeile der Arbeitsflaeche nachziehen: der Satz und die Chips lesen dieselben
            // Werte wie die Statuskarte im Reiter "Diagnose", deshalb genuegt der Takt der
            // Statusabfrage.
            UpdateAssistantSurface();
        };
        _timer.Start();

        Log(Loc.F("Log_Started", LunaControlCommands.DefaultPipeName));
        Log(Loc.F("Log_CamerasKnown", string.Join(", ", _cameras.Select(c => $"{c.Label} ({c.PipeName})"))));
        Log(Loc.T("Log_ServiceHint"));
        ShowLink(false);

        // Auswahl erst stellen, wenn alles initialisiert ist: der Handler laeuft sonst in ein
        // halbfertiges Fenster (Regler, Log) — deshalb das Tor _ready.
        CameraBox.SelectedIndex = 0;

        // Laeuft der Dienst schon (installierter Windows-Dienst), soll sich das Fenster von selbst
        // anhaengen — der Anwender muss nichts anklicken.
        _autoConnect = true;
        _ready = true;

        // Preset-Leiste und Steuer-Endpoint, nachdem die Kameraliste steht.
        InitStudio();
        SceneSlot.ItemsSource = Enumerable.Range(1, LunaBridge.Core.Presets.PtzPresetSet.SlotCount);
        SceneSlot.SelectedIndex = 0;
        SceneSlot.SelectionChanged += (_, _) => SceneFeedback.Text = string.Empty;
        SetupStudioMonitor();
        StudioColorCameraChanged();
    }

    private void UpdateCameraValue()
    {
        CameraValue.Text = (_settings.IsPaired
            ? $"{_settings.PairedCameraName} (SN {_settings.PairedCameraSerial})"
            : Loc.T("Val_NotPaired")) + $" · SSID {_settings.CameraSsid}";
        AdapterValue.Text = DescribeAdapter(_cameras[_selected]);
    }

    /// <summary>
    /// Der Adapter, ueber den DIESE Kamera laeuft. Quelle ist der Dienst selbst (er kennt sein
    /// <c>--if-index</c>) — bei zwei Kameras ist das der einzige Unterschied: beide heissen
    /// 192.168.42.1. Ohne Kanal gilt die Einstellung, aber die beschreibt nur die erste Kamera;
    /// bei der zweiten waere sie schlicht falsch (genau der Fehler, der vorher "WLAN 3" bei
    /// Kamera 2 anzeigte).
    /// </summary>
    private string DescribeAdapter(CameraEntry cam)
    {
        if (cam.Status is { } s)
        {
            if (s.NetworkInterfaceIndex is int idx && idx > 0)
            {
                return string.IsNullOrWhiteSpace(s.AdapterName)
                    ? NetworkAdapterService.DescribeIndex(idx)
                    : $"{s.AdapterName} (ifIndex {idx})";
            }
            if (!string.IsNullOrWhiteSpace(s.AdapterName)) return s.AdapterName;
        }

        if (cam.PipeName == LunaControlCommands.DefaultPipeName &&
            !string.IsNullOrWhiteSpace(_settings.WifiAdapterName))
        {
            return _settings.WifiAdapterName;
        }
        return Loc.T("Val_AdapterUnknown");
    }

    /// <summary>
    /// Der Adapter fuer einen WLAN-Join als Name, den netsh akzeptiert. Reihenfolge wie bei
    /// <see cref="DescribeAdapter"/>: erst was der Dienst meldet (das ist die Wahrheit fuer diese
    /// Kamera), dann die Einstellung - und die gilt nur fuer die erste Kamera.
    /// </summary>
    private string? ResolveWlanAdapter(CameraEntry cam)
    {
        if (cam.Status is { } s)
        {
            if (!string.IsNullOrWhiteSpace(s.AdapterName)) return s.AdapterName;
            if (s.NetworkInterfaceIndex is int idx && idx > 0) return NetworkAdapterService.NameOfIndex(idx);
        }
        return cam.PipeName == LunaControlCommands.DefaultPipeName ? _settings.WifiAdapterName : null;
    }

    // ---------------------------------------------------------------- status

    /// <summary>
    /// Ein Tick fuer ALLE Kameras: jede wird verbunden (falls noetig) und abgefragt. Die
    /// Sammelzeile zeigt danach alle, die Detailzeilen die gewaehlte. Der Tick darf sich nicht
    /// ueberholen (siehe Konstruktor) — deshalb laeuft die Schleife seriell, nicht parallel.
    /// </summary>
    private async Task TickAsync()
    {
        foreach (var cam in _cameras)
        {
            if (!cam.Client.IsConnected)
            {
                // _autoConnect ist das Tor: das Fenster verbindet sich von selbst mit allem, was auf
                // einem Kanal antwortet — aber nach "Dienst beenden" rennt es nicht endlos gegen
                // einen Dienst an, den Stefan absichtlich gestoppt hat.
                if (!_autoConnect || !await cam.Client.ConnectAsync(TimeSpan.FromSeconds(1)))
                {
                    cam.Status = null;
                    continue;
                }
            }

            var response = await cam.Client.StatusAsync();
            if (response?.Status is not { } status)
            {
                Log(Loc.F("Log_ControlGoneOne", cam.Label));
                cam.Status = null;
                await cam.Client.DisposeAsync();
                continue;
            }

            // Kein Note-Text vom Dienst mehr: er war deutsch formuliert und wiederholte nur, was in
            // der Video-Zeile darunter schon steht. Der Client bildet seinen Statustext selbst.
            cam.Status = status;

            // Bild automatisch anfordern, sobald die Verbindung steht (genau einmal pro Kamera).
            if (!cam.AutoLiveRequested && status.Fps <= 0)
            {
                cam.AutoLiveRequested = true;
                Log(Loc.F("Log_AutoRequestCamera", cam.Label));
                Report(Loc.T("Act_RequestVideo"), await cam.Client.AcquireLiveAsync());
            }
            else if (status.Fps > 0)
            {
                cam.AutoLiveRequested = true;
            }
        }

        UpdateCameraOverview();
        UpdateSelectedStatus();
        // Rahmen, Abzeichen und Preset-Hervorhebung haengen am Statuslauf: sie sollen zeigen, was
        // die Kamera zuletzt gemeldet hat, und nicht auf einen Klick warten.
        RefreshPresetBar();
    }

    /// <summary>Sammelzeile: je Kamera eine Zeile — auch die, die gerade nicht gewaehlt ist.</summary>
    private void UpdateCameraOverview()
        => CamerasValue.Text = string.Join(Environment.NewLine, _cameras.Select(DescribeCamera));

    private static string DescribeCamera(CameraEntry cam)
        => cam.Status is { } s
            ? Loc.F("Cam_Line", cam.Label, s.Width, s.Height,
                    s.Fps > 0 ? Loc.F("Cam_AtFps", s.Fps) : Loc.T("Cam_NoImage"), s.Frames)
            : Loc.F("Cam_NoChannel", cam.Label);

    /// <summary>Die Detailzeilen gehoeren der GEWAEHLTEN Kamera.</summary>
    private void UpdateSelectedStatus()
    {
        var cam = _cameras[_selected];
        ShowLink(cam.Client.IsConnected);

        // Der Adapter gehoert zur gewaehlten Kamera: bei jedem Statuslauf mitziehen, sonst zeigt
        // die Zeile nach einem Wechsel weiter das Netz der vorigen Kamera ("WLAN 3" bei Kamera 2).
        AdapterValue.Text = DescribeAdapter(cam);

        if (cam.Status is not { } status)
        {
            if (cam.Client.IsConnected) StreamValue.Text = Loc.T("Val_NoImage");
            NdiValue.Text = Loc.T("Val_NdiUnknown");
            NdiDownloadBtn.Visibility = Visibility.Collapsed;
            PipelineValue.Text = Loc.T("Val_PipelineUnknown");
            UpdateQualityPresetSelection(null);
            // Auch ohne Statuszeile: die Geometrieschalter sind gesperrt, solange der Dienst nicht
            // sagt, was er faehrt. Ohne diesen Aufruf blieben sie sichtbar aktiv (Vorbelegung aus
            // dem XAML), und ein Klick darauf liefe ins Leere - "Keaestchen umgelegt, nichts passiert".
            UpdateTransformUi(null);
            // Ohne Statusmeldung des Dienstes gibt es auch keine Telemetrie - "noch keine Meldung"
            // statt einer stehengebliebenen Zahl der vorigen Kamera.
            ApplyTelemetry(null);
            return;
        }

        StreamValue.Text = Loc.F("Val_Ring", status.Width, status.Height)
                         + (status.Fps > 0 ? Loc.F("Val_AtFps", status.Fps) : Loc.T("Val_NoImage"))
                         + Loc.F("Val_FramesWritten", status.Frames)
                         + (status.PendingReplies > 0 ? Loc.F("Val_PendingReplies", status.PendingReplies) : "");
        // NDI-Ausgabe: den Zustand formuliert der Dienst selbst ("active (1 receiver)", "off",
        // "runtime not found"). Ein aelterer Dienst ohne NDI-Feld liefert null - dann steht dort
        // "unbekannt" und nicht faelschlich "aus".
        NdiValue.Text = status.Ndi ?? Loc.T("Val_NdiUnknown");
        // Der Download-Knopf erscheint nur, wenn NDI eingeschaltet ist und die Runtime fehlt -
        // dann steht direkt daneben "runtime not found" und der Nutzer weiss, was zu tun ist.
        NdiDownloadBtn.Visibility = status.NdiRuntimeMissing ? Visibility.Visible : Visibility.Collapsed;
        // Bildqualitaet: den Zustand kennt nur der Dienst (die Flags stehen in seiner
        // Registrierung). Ein aelterer Dienst ohne das Feld liefert null - dann steht dort
        // "unbekannt" und nicht faelschlich "aus".
        PipelineValue.Text = status.Pipeline ?? Loc.T("Val_PipelineUnknown");
        ApplyTelemetry(status.Telemetry);
        UpdateQualityPresetSelection(status);
        UpdateTransformUi(status);
        // Die Winkelzeile gehoert der letzten Messung: der Dienst liefert im Status (Stand heute)
        // keinen Winkel, und ihn jede Sekunde auf "nicht im Status" zurueckzusetzen loeschte genau
        // das Ergebnis von "Winkel lesen". Nur ein wirklich gelieferter Winkel ueberschreibt sie;
        // ist noch keiner gemessen, steht der Hinweis da.
        if (status.Angle is { } angle)
            AngleValue.Text = angle;
        else if (string.IsNullOrWhiteSpace(AngleValue.Text))
            AngleValue.Text = Loc.T("Val_AngleMissing");

        // Die Zoom-Zeile traegt nur, was die KAMERA sagt (Ruecklesen nach dem Setzen oder ihre
        // eigene 8334-Meldung). Der Regler ist die Vorgabe des Bedieners und wird nie nachgefuehrt -
        // genau wie beim Winkel. Kommt kein Wert, bleibt der letzte bekannte stehen.
        if (status.Zoom is { } zoom)
            ZoomReport.Text = Loc.F("Val_ZoomRead", zoom);

        // Dasselbe fuer die Bildeinstellungen: nur was die Kamera wirklich meldet. Solange sie
        // schweigt, bleiben die Regler die Vorgabe des Bedieners stehen. Waehrend eines eigenen
        // Sendevorgangs ist der Status aelter als das, was gerade rausgeht - dann nicht folgen.
        if (!_imageBusy && status.Image is { } image && image != _imagePage)
            ApplyImage(image);

        // Aufnahme und Tracking gehoeren der KAMERA: die Anzeige folgt ihrem Status, nicht unserem
        // letzten Klick. Damit stimmt sie auch, wenn am Geraet selbst gestartet wurde.
        ApplyCapture(status.Capture);
        ApplyTrack(status.Track);
        ApplyReplay(status.Replay);

        // Die Vorschau haengt am Ring des Dienstes. Kommt er erst spaeter (frisch gestarteter Dienst)
        // oder wechselt die Kamera, dann hier nachziehen - die Checkbox bleibt die Absicht des
        // Bedieners, der Ring nur die Voraussetzung.
        if (PreviewChk.IsChecked == true && _previewRingName != status.RingName)
            StartPreview();
    }

    /// <summary>
    /// Kamerawechsel: die Auswahl bestimmt, wem alle Knoepfe und Regler gehoeren.
    /// </summary>
    private async void CameraBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || CameraBox.SelectedIndex < 0) return;
        _selected = CameraBox.SelectedIndex;
        SceneFeedback.Text = string.Empty;
        MonitorCameraChanged();
        StudioColorCameraChanged();

        // Die Regler gelten fuer die gewaehlte Kamera: die zuletzt gesendeten Werte der anderen
        // duerfen nicht als "steht schon so" gelten, sonst faellt die erste Geste aus.
        _sentYaw = double.NaN;
        _sentPitch = double.NaN;
        _sentZoom = double.NaN;
        // Die Zoom-Meldung gehoert der Kamera: beim Wechsel darf die Zeile nicht den Wert der
        // vorigen Kamera weitertragen.
        ZoomReport.Text = Loc.T("Val_ZoomUnknown");
        // Jede Kamera hat ihre eigene Bildqualitaet: eine offene Wahl der vorigen Kamera darf die
        // Liste der neuen nicht besetzen - sie wird aus dem Status der neuen Kamera gefuellt.
        _qualityUserChoice = false;

        var cam = _cameras[_selected];
        Log(Loc.F("Log_CameraSwitched", cam.Label, cam.PipeName));

        // Erst leeren: die Winkel-Zeile darf nicht die Messung der VORIGEN Kamera weiterzeigen,
        // solange die neue nicht geantwortet hat.
        AngleValue.Text = string.Empty;

        if (!cam.Client.IsConnected) await TryConnectAsync(silent: true);
        UpdateCameraOverview();
        UpdateSelectedStatus();
        UpdateCameraValue();   // Kopfzeile samt Adapter der neuen Kamera

        // Die Vorschau gehoert der gewaehlten Kamera: ohne diesen Schubs malt der Loop der vorigen
        // Kamera weiter ins gemeinsame Bild, solange die neue noch keinen Status gemeldet hat
        // (gemessen: Bild von Kamera 2 im Profil von Kamera 1, waehrend deren Dienst stand).
        // StartPreview raeumt zuerst auf und bindet dann an den Ring der neuen Kamera.
        if (PreviewChk.IsChecked == true) StartPreview();

        // Die Preset-Leiste gehoert der Kamera: der gewechselte Kanal bringt seinen eigenen Satz.
        RefreshPresetBar();

        // Pendelfahrt und Versatz haengen an der Kamera: der Kanalwechsel holt ihre Einstellungen
        // und stoppt eine laufende Fahrt (sie wuerde sonst die neue Kamera mit den alten Endpunkten
        // fahren).
        ReloadPatrolForCamera();

        // Kopfstellung LESEN statt raten: der Regler soll zeigen, wo die neue Kamera steht.
        await RunAsync(Loc.T("Act_ReadAngles"), () => cam.Client.GetAngleAsync(), ApplyAngle);
    }

    private void ShowLink(bool connected)
    {
        LinkValue.Text = connected
            ? Loc.F("Val_ConnectedPipe", Client.PipeName)
            : Loc.T("Val_NotConnected");
        UpdateServiceStatus();
    }

    // ---------------------------------------------------------------- Windows-Dienst

    /// <summary>
    /// Der Windows-Dienst einer Kamera - oder null, wenn es ihn auf dieser Maschine nicht gibt
    /// (Entwicklungsbuild direkt aus dem Repo). <c>ServiceController.Status</c> wirft eine
    /// <c>InvalidOperationException</c>, wenn der Dienstname unbekannt ist.
    /// </summary>
    private static ServiceController? FindService(string name)
    {
        try
        {
            var sc = new ServiceController(name);
            _ = sc.Status;
            return sc;
        }
        catch { return null; }
    }

    /// <summary>
    /// Die Zeile "Dienst" zeigt den ECHTEN Dienstzustand: den Windows-Dienst der gewaehlten Kamera.
    /// Vorher zeigte sie nur, ob DIESES Fenster selbst einen Prozess gestartet hat - ein laufender
    /// Windows-Dienst stand dort als "nicht gestartet", und "Dienst starten" tat nichts.
    /// </summary>
    private void UpdateServiceStatus()
    {
        if (_service is { HasExited: false })
        {
            ServiceValue.Text = Loc.F("Val_RunningPid", _service.Id);
            return;
        }

        using var sc = FindService(_cameras[_selected].ServiceName);
        if (sc is null)
        {
            ServiceValue.Text = Loc.T("Val_ServiceMissing");
            return;
        }

        ServiceValue.Text = sc.Status switch
        {
            ServiceControllerStatus.Running => Loc.T("Val_ServiceRunning"),
            ServiceControllerStatus.Stopped => Loc.T("Val_ServiceStopped"),
            ServiceControllerStatus.StartPending => Loc.T("Val_ServiceStarting"),
            ServiceControllerStatus.StopPending => Loc.T("Val_ServiceStopping"),
            var other => Loc.F("Val_ServiceState", other),
        };
    }

    private async Task<bool> TryConnectAsync(bool silent)
    {
        var cam = _cameras[_selected];
        bool ok = await cam.Client.ConnectAsync(TimeSpan.FromSeconds(2));
        ShowLink(ok);
        if (ok)
        {
            Log(Loc.F("Log_PipeConnectedOne", cam.Label));
            cam.AutoLiveRequested = false;
            _autoConnect = true;          // ab jetzt haelt der Tick die Kanaele von selbst offen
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

        var wanted = _cameras[_selected];

        // Antwortet der Kanal der GEWAEHLTEN Kamera, laeuft IHR Dienst bereits - nichts zu tun.
        // Bewusst nur die gewaehlte: frueher galt "irgendeine antwortet" und damit liess sich
        // Kamera 2 nicht mehr starten, solange Kamera 1 lief.
        if (await wanted.Client.ConnectAsync(TimeSpan.FromSeconds(1)))
        {
            Log(Loc.F("Log_PipeAlready", wanted.Label));
            _autoConnect = true;
            UpdateCameraOverview();
            UpdateServiceStatus();
            return;
        }

        // Ist ein Windows-Dienst installiert, wird DIESER gestartet - nicht ein zweiter Prozess.
        // Er laeuft als LocalSystem in Session 0 und darf den globalen Frame-Ring halten und die
        // virtuelle Kamera oeffnen; ein Kindprozess dieses Fensters kann das ohne Erhoehung nicht
        // (die Kamera bliebe schwarz). Das Start-Recht fuer angemeldete Benutzer setzt der
        // Installer (sc sdset, Recht RP) - ohne dieses Recht kommt hier "Zugriff verweigert".
        if (FindService(wanted.ServiceName) is { } svc)
        {
            using (svc)
            {
                try
                {
                    if (svc.Status is ServiceControllerStatus.Stopped or ServiceControllerStatus.StartPending)
                    {
                        Log(Loc.F("Log_ServiceStarting", svc.ServiceName));
                        svc.Start();
                        await Task.Run(() => svc.WaitForStatus(ServiceControllerStatus.Running,
                                                              TimeSpan.FromSeconds(20)));
                    }
                    Log(Loc.F("Log_ServiceRunningSvc", svc.ServiceName));
                }
                catch (Exception ex)
                {
                    // Bewusst KEIN Ausweichen auf einen eigenen Prozess: zwei Produzenten kaempfen
                    // um dieselbe Kamerasitzung (Bild weg, Gimbal faehrt nicht zur Startposition).
                    Log(Loc.F("Log_ServiceStartDenied", svc.ServiceName, ex.Message));
                    UpdateServiceStatus();
                    return;
                }
            }

            UpdateServiceStatus();
            _autoConnect = true;
            await TryConnectAsync(silent: false);
            return;
        }

        // Kein Dienst installiert (Entwicklungsbuild): wie bisher einen eigenen Prozess starten.
        // Antwortet schon EINE der Kameras, waere das der zweite Produzent zu viel.
        bool anyAnswers = false;
        foreach (var cam in _cameras)
            anyAnswers |= await cam.Client.ConnectAsync(TimeSpan.FromSeconds(1));

        if (anyAnswers)
        {
            Log(Loc.T("Log_PipeAnswers"));
            _autoConnect = true;
            UpdateCameraOverview();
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
            var wanted = _cameras[_selected];
            using var svc = FindService(wanted.ServiceName);
            if (svc is null)
            {
                Log(Loc.T("Log_NoOwnService"));
                return;
            }

            try
            {
                // Display zurueckgeben, bevor der Produzent stirbt - sonst streamt die Kamera in
                // eine Sitzung, die niemand mehr besitzt.
                if (Client.IsConnected) Report(Loc.T("Act_StopVideoBeforeExit"), await Client.StopLiveAsync());
                if (svc.Status is ServiceControllerStatus.Running or ServiceControllerStatus.StartPending)
                {
                    svc.Stop();
                    await Task.Run(() => svc.WaitForStatus(ServiceControllerStatus.Stopped,
                                                          TimeSpan.FromSeconds(20)));
                }
                _autoConnect = false;   // nicht endlos gegen einen absichtlich gestoppten Dienst laufen
                Log(Loc.F("Log_ServiceStoppedSvc", svc.ServiceName));
            }
            catch (Exception ex)
            {
                // Stoppen braucht das Recht WP - das haben nur Administratoren.
                Log(Loc.F("Log_ServiceStopDenied", svc.ServiceName, ex.Message));
            }

            UpdateServiceStatus();
            UpdateCameraOverview();
            return;
        }

        try
        {
            // Display zurueckgeben, bevor der Produzent stirbt — sonst streamt die Kamera in eine
            // Sitzung, die niemand mehr besitzt.
            if (Client.IsConnected) Report(Loc.T("Act_StopVideoBeforeExit"), await Client.StopLiveAsync());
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

    /// <summary>
    /// Opens the official NDI download page. The button is only visible while the service reports
    /// that the NDI runtime is missing, so it sits right next to the "runtime not found" line.
    /// </summary>
    private void NdiDownloadBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(NdiDownloadUrl) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Loc.T("Btn_NdiDownload"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void Connect_Click(object sender, RoutedEventArgs e)
    {
        _autoConnect = true;
        await TryConnectAsync(silent: false);
    }

    /// <summary>
    /// "WLAN verbinden": den Adapter DIESER Kamera auf ihr WLAN bringen, ohne die Windows-Einstellungen.
    /// Adapter kommt vom Dienst (er kennt sein <c>--if-index</c>), SSID aus den Einstellungen. Der
    /// Dienst versucht dasselbe beim Start — der Knopf ist fuer den Fall, dass die Kamera spaeter
    /// eingeschaltet oder umgesteckt wurde.
    /// </summary>
    private async void WlanConnect_Click(object sender, RoutedEventArgs e)
    {
        var cam = _cameras[_selected];
        string? adapter = ResolveWlanAdapter(cam);
        string ssid = _settings.CameraSsid;

        if (string.IsNullOrWhiteSpace(ssid))
        {
            Log(Loc.T("Log_WlanNoSsid"));
            return;
        }

        WlanBtn.IsEnabled = false;
        Log(Loc.F("Log_WlanJoining", ssid, adapter ?? Loc.T("Val_AdapterUnknown")));
        try
        {
            var result = await WlanConnector.EnsureConnectedAsync(adapter, ssid);

            // Kein gespeichertes Profil auf diesem Adapter — der Normalfall nach einem Umstecken oder
            // auf einem neuen Rechner. Dann einmal einrichten und den Join wiederholen: genau das
            // tippt der Nutzer sonst von Hand in die Windows-WLAN-Liste. ReplaceExisting bleibt hier
            // false — ein vorhandenes Profil wird nicht angefasst, damit ein laufender Kamera-Link
            // durch diesen Knopf nicht kurz abreisst.
            //
            // Nur wenn der aufgeloeste Adapter der in den Einstellungen gebundene ist, gehoeren SSID,
            // Adapter und Adapter-GUID nachweislich zusammen. Bei einer zweiten Kamera kennt nur der
            // Dienst seinen Adapter (Kanalname, --if-guid) — dann waere das geschriebene Profil das
            // der ersten Kamera, also ein falsches, und das darf nicht passieren.
            bool ownAdapter = !string.IsNullOrWhiteSpace(_settings.WifiAdapterName)
                && string.Equals(adapter, _settings.WifiAdapterName, StringComparison.OrdinalIgnoreCase);
            if (result.Reason == WlanConnector.WlanConnectReason.NoProfile && adapter is not null && ownAdapter)
            {
                Log(Loc.F("Log_WlanSetupRetry", ssid, adapter));
                // Aufraeumen relativ zu dem Adapter, auf dem gerade eingerichtet wird — nicht relativ
                // zur gespeicherten GUID (die zeigt bei zwei Kameras auf die andere Karte).
                var wlan = NetworkAdapterService.ListAdapters(wirelessOnly: true);
                var keep = wlan.FirstOrDefault(a =>
                    string.Equals(a.Name, adapter, StringComparison.OrdinalIgnoreCase));
                var report = await WlanAdapterSetup.RunAsync(new WlanSetupRequest(
                    adapter, ssid, _settings.CameraWifiPassword ?? string.Empty,
                    WlanAdapterSetup.OtherAdapterNames(wlan, keep),
                    ReplaceExisting: false));

                foreach (var step in report.Steps)
                {
                    Log($"[{step.Kind}/{step.Outcome}] {step.Message}"
                        + (string.IsNullOrWhiteSpace(step.Detail) ? string.Empty : $" — {step.Detail}"));
                }

                if (report.Ok)
                    result = await WlanConnector.EnsureConnectedAsync(adapter, ssid);
                else
                    Log(Loc.F("Log_WlanSetupFailed", adapter));
            }
            else if (result.Reason == WlanConnector.WlanConnectReason.NoProfile)
            {
                // Fremder/nicht gebundener Adapter (zweite Kamera) oder gar keiner: hier wird nichts
                // geschrieben. Einrichten geht im Einstellungsdialog.
                Log(Loc.T("Log_WlanSetupNoAdapter"));
            }

            Log(result.Reason switch
            {
                WlanConnector.WlanConnectReason.AlreadyConnected =>
                    Loc.F("Log_WlanAlready", result.Ssid ?? ssid, result.InterfaceName ?? "?"),
                WlanConnector.WlanConnectReason.Connected =>
                    Loc.F("Log_WlanConnected", result.Ssid ?? ssid, result.InterfaceName ?? "?",
                          result.Elapsed.TotalSeconds),
                WlanConnector.WlanConnectReason.NoProfile =>
                    Loc.F("Log_WlanNoProfile", result.Profile ?? ssid, result.Detail ?? "-"),
                WlanConnector.WlanConnectReason.NoInterface =>
                    Loc.F("Log_WlanNoInterface", result.Detail ?? "-"),
                WlanConnector.WlanConnectReason.Timeout =>
                    Loc.F("Log_WlanTimeout", ssid, result.Elapsed.TotalSeconds),
                _ => Loc.F("Log_WlanFailed", result.Detail ?? result.Reason.ToString()),
            });
        }
        catch (Exception ex)
        {
            Log(Loc.F("Log_WlanFailed", ex.Message));
        }
        finally
        {
            WlanBtn.IsEnabled = true;
        }

        // Gleich hinterher den Kanal: nach dem WLAN ist der Dienst der naechste Schritt.
        await TryConnectAsync(silent: true);
    }

    private async void AcquireLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_GetVideo"), () => Client.AcquireLiveAsync());

    private async void ReleasePreview_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_ReleasePreview"), () => Client.ReleasePreviewAsync());

    private async void RestartLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_RestartVideo"), () => Client.RestartLiveAsync());

    private async void StopLive_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_StopVideo"), () => Client.StopLiveAsync());

    private async void WakeHead_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_WakeHead"), () => Client.WakeHeadAsync());

    private async void GetAngle_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_ReadAngles"), () => Client.GetAngleAsync(), ApplyAngle);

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

        // Zentrieren faehrt den Kopf — die Pendelfahrt haelt an.
        PausePatrolForManualInput();

        await RunAsync(Loc.T("Act_Center"), () => Client.SetAngleAsync(0, 0, 0));
        _sentYaw = 0; _sentPitch = 0;
    }

    /// <summary>
    /// Regler gezogen: Anzeige mitfuehren — und im Live-Modus den Kopf gleich mitfahren lassen.
    /// Gesendet wird nur waehrend einer echten Geste (Griff gezogen oder linke Maustaste gedrueckt)
    /// und hoechstens alle 100 ms; der letzte Wert kommt beim Loslassen ohnehin noch einmal.
    /// Ohne diese Bremse schickte jede Statusaktualisierung einen Befehl ueber die Steuer-Pipe.
    /// </summary>
    private void GimbalSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateAngleLabels();

        if (LiveDragBox.IsChecked != true) return;
        if (!_gimbalDragging && Mouse.LeftButton != MouseButtonState.Pressed) return;
        if ((DateTime.UtcNow - _lastLiveSend).TotalMilliseconds < 100) return;

        _lastLiveSend = DateTime.UtcNow;
        _ = SendAngleAsync();
    }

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
        // Ein Eingriff am Kopf hat Vorrang: die Pendelfahrt haelt an, statt gegen den Bediener zu
        // fahren. Sie laeuft erst nach „Fortsetzen" weiter.
        PausePatrolForManualInput();

        if (_gimbalBusy) { _gimbalPending = true; return; }

        _gimbalBusy = true;
        try
        {
            do
            {
                _gimbalPending = false;
                double yaw = YawSlider.Value, pitch = PitchSlider.Value;
                if (yaw == _sentYaw && pitch == _sentPitch) break;

                // Am gedrehten/gespiegelten Bild laufen die Achsen andersherum (siehe ImageTransform):
                // der Regler bleibt die Absicht des Bedieners, umgedreht wird nur der Wert auf der
                // Leitung. Die Ruecklesung der Kamera geht NICHT durch diese Stelle — der Regler
                // bleibt also stehen, wo ihn der Bediener hingeschoben hat.
                var (wireYaw, wirePitch) = _runningTransform.ApplyOperatorAxes(yaw, pitch);

                await RunAsync(Loc.F("Act_SetAngle", yaw.ToString("0.#"), pitch.ToString("0.#")),
                    () => Client.SetAngleAsync(0, wirePitch, wireYaw));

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

    // ---------------------------------------------------------------------------------------------
    // Zoom (cmd 9, Feld 53). Die Kamera hat feste Rastschritte (Weitwinkel 1/2/3/6/12/15, Tele
    // 4,5/9/13,5/18/22,5), dazwischen ist der Bereich stufenlos - die Schritte sind Ankerpunkte, nicht
    // die einzigen erreichbaren Werte. Der Regler zeigt sie als Teilstriche und zieht den Wert beim
    // Loslassen magnetisch darauf, wenn er dicht genug dran liegt. Die Grenzen haengen am Objektiv
    // (Telelinse verschiebt das ganze Fenster) und stehen in LunaPhotography.ZoomFor. Die Kamera
    // begrenzt Werte ausserhalb NICHT, sie ignoriert sie: ginge der Regler weiter, saehe ein Wert
    // jenseits des Fensters wie ein toter Regler aus. Auf 2 Stellen gerundet, sonst schickt der
    // Rastschritt Werte wie 6.099999999999999.
    // ---------------------------------------------------------------------------------------------

    /// <summary>Welches Objektiv sitzt drauf - bestimmt Bereich und Rastschritte des Reglers.</summary>
    private string CurrentLensId
        => LensTele?.IsChecked == true ? LunaPhotography.TeleZoom.Id : LunaPhotography.WideZoom.Id;

    private async void ZoomLens_Changed(object sender, RoutedEventArgs e)
    {
        ApplyLensWindow();

        // Ein Objektivwechsel ist ein echter Wechsel am Geraet: den neuen Anfangswert auch senden,
        // sonst zeigt der Regler etwas anderes als die Kamera. Beim Laden des Fensters nicht - da
        // steht noch keine Verbindung.
        if (!IsLoaded || !Client.IsConnected) return;
        await SendZoomAsync(live: false);
    }

    /// <summary>
    /// Bereich, Teilstriche und Reset-Taste an das gewaehlte Objektiv anpassen. Laeuft auch schon beim
    /// Laden (die RadioButton-Option <c>IsChecked="True"</c> loest <c>Checked</c> aus, bevor die
    /// uebrigen Felder stehen) - daher die Null-Tests.
    /// </summary>
    private void ApplyLensWindow()
    {
        if (ZoomSlider is null) return;

        var w = LunaPhotography.ZoomFor(CurrentLensId);
        ZoomSlider.Ticks = new DoubleCollection(w.Steps);
        ZoomSlider.Minimum = w.Min;
        ZoomSlider.Maximum = w.Max;
        ZoomSlider.Value = w.Min;              // der Wechsel setzt auf den Anfang des neuen Fensters
        _sentZoom = double.NaN;

        if (ZoomResetBtn is not null) ZoomResetBtn.Content = Loc.F("Btn_ZoomResetFmt", w.Min.ToString("0.0#"));
        UpdateZoomLabel();
    }

    /// <summary>
    /// Magnet an den Rastschritten: liegt der Wert dicht an einem Ankerpunkt, wird er genau darauf
    /// gezogen. Bewusst nur beim Loslassen/Rad, nicht waehrend des Ziehens - sonst waere der Regler
    /// nicht mehr stufenlos.
    /// </summary>
    private void SnapZoomToStep()
    {
        if (ZoomSlider is null) return;
        if (LunaPhotography.NearestZoomStep(ZoomSlider.Value, CurrentLensId) is { } step)
            ZoomSlider.Value = step;
    }

    /// <summary>
    /// Zoom-Regler gezogen: Anzeige mitfuehren und im Live-Modus sofort senden - dieselbe Bremse wie
    /// bei Pan/Tilt (hoechstens alle 100 ms), damit eine Geste die Steuer-Pipe nicht flutet.
    /// </summary>
    private void ZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateZoomLabel();

        if (LiveDragBox.IsChecked != true) return;
        if (!_zoomDragging && Mouse.LeftButton != MouseButtonState.Pressed) return;
        if ((DateTime.UtcNow - _lastZoomSend).TotalMilliseconds < 100) return;

        _lastZoomSend = DateTime.UtcNow;
        _ = SendZoomAsync(live: true);
    }

    private void ZoomSlider_DragStarted(object sender, DragStartedEventArgs e) => _zoomDragging = true;

    /// <summary>Losgelassen: erst auf den Ankerpunkt einrasten, dann ein letztes Mal senden - MIT
    /// Ruecklesen (Beweis).</summary>
    private async void ZoomSlider_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        _zoomDragging = false;
        SnapZoomToStep();
        await SendZoomAsync(live: false);
    }

    private async void ZoomSlider_KeyUp(object sender, KeyEventArgs e)
    {
        SnapZoomToStep();
        await SendZoomAsync(live: false);
    }

    /// <summary>Mausrad = 0,5x pro Rastschritt (bei 1x-15x waere 1x zu grob).</summary>
    private async void ZoomSlider_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is not Slider slider) return;

        double step = e.Delta > 0 ? 0.5 : -0.5;
        slider.Value = Math.Clamp(Math.Round(slider.Value + step, 2), slider.Minimum, slider.Maximum);
        e.Handled = true;
        SnapZoomToStep();
        await SendZoomAsync(live: false);
    }

    /// <summary>Faengt auch den Klick auf die Schiene ab (IsMoveToPointEnabled loest kein
    /// <c>DragCompleted</c> aus) - wie beim Winkel-Regler.</summary>
    private async void ZoomSlider_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _zoomDragging = false;
        SnapZoomToStep();
        await SendZoomAsync(live: false);
    }

    // ===============================================================================================
    //  Bildeinstellungen: Auto/Pro, Belichtung, Weissabgleich, Filter, Bildstil (cmd 9 / cmd 10)
    // ===============================================================================================

    /// <summary>
    /// Die Auswahllisten mit den am Geraet gemessenen Werten fuellen. "Auto" ist in jeder Liste der
    /// Wert 0 - so deutet die Kamera "entscheide selbst" (gemessen: Programm 0, ISO 0, Verschluss 0,
    /// Kelvin 0). Was die Kamera nicht anbietet, steht hier auch nicht.
    /// </summary>
    private void FillImagePickers()
    {
        ImageProgramBox.ItemsSource = LunaImageOptions.Programs.ToArray();

        var iso = new List<ImageChoice> { new(0, Loc.T("Val_Auto")) };
        iso.AddRange(LunaImageOptions.IsoSteps.Select(v => new ImageChoice(v, v.ToString(CultureInfo.InvariantCulture))));
        ImageIsoBox.ItemsSource = iso.ToArray();

        // Die Verschlusszeit ist auf der Leitung eine Fliesskommazahl; ImageChoice traegt eine
        // Ganzzahl. Deshalb traegt hier der INDEX den Wert, und _shutterValues uebersetzt ihn -
        // ueber Mikrosekunden zu gehen wuerde 1/60 s (16666,7 us) beim Rueckweg verfaelschen.
        _shutterValues = new double[LunaImageOptions.ShutterSteps.Length + 1];
        _shutterValues[0] = 0;
        Array.Copy(LunaImageOptions.ShutterSteps, 0, _shutterValues, 1, LunaImageOptions.ShutterSteps.Length);
        ImageShutterBox.ItemsSource = _shutterValues
            .Select((v, i) => new ImageChoice(i, ShutterLabel(v)))
            .ToArray();

        ImageEvSlider.Minimum = LunaImageOptions.EvTenthsSteps[0];
        ImageEvSlider.Maximum = LunaImageOptions.EvTenthsSteps[^1];
        // Die Rastmarken sind die Drittelstufen der Kamera. Der Regler laeuft stufenlos (ein Raster
        // auf 3,33 Zehntel waere ungenau); gesendet wird der naechstgelegene echte Wert
        // (SnapImageEv), alles andere wiese Validate zurueck.
        ImageEvSlider.Ticks = new DoubleCollection(LunaImageOptions.EvTenthsSteps.Select(v => (double)v));

        ImageWbBox.ItemsSource = WithAuto(LunaImageOptions.KelvinSteps.Where(k => k > 0)
            .Select(k => new ImageChoice(k, $"{k} K")).ToArray());
        ImageFilterBox.ItemsSource = LunaImageOptions.Filters.ToArray();
        ImageColorBox.ItemsSource = LunaImageOptions.ColorModes.ToArray();
        ImageSharpnessBox.ItemsSource = LunaImageOptions.SharpnessLevels.ToArray();
        ImageAfBox.ItemsSource = LunaImageOptions.AfModes.ToArray();
        ImageMeteringBox.ItemsSource = LunaImageOptions.Meterings.ToArray();
        ImageIsoMaxBox.ItemsSource = WithAuto(LunaImageOptions.IsoCeilings.Where(c => c > 0)
            .Select(c => new ImageChoice(c, c.ToString(CultureInfo.InvariantCulture))).ToArray());
    }

    private static ImageChoice[] WithAuto(ImageChoice[] rest)
        => new[] { new ImageChoice(0, Loc.T("Val_Auto")) }.Concat(rest).ToArray();

    /// <summary>"1/50" fuer 0,02 s, "Auto" fuer 0.</summary>
    private static string ShutterLabel(double seconds)
        => seconds <= 0 ? Loc.T("Val_Auto") : LunaImageOptions.ShutterLabel(seconds) ?? $"{seconds:0.####}s";

    private static int ChoiceValue(ComboBox box, int fallback = 0)
        => box.SelectedItem is ImageChoice c ? c.Value : fallback;

    private static string ChoiceLabel(ComboBox box)
        => box.SelectedItem is ImageChoice c ? c.Label : "?";

    /// <summary>
    /// Einen Wert im Auswahlfeld einstellen. Steht er nicht in der Liste (die Kamera speichert auch
    /// Werte, die ihre eigene Oberflaeche nicht anbietet), wird er als eigener Eintrag angehaengt -
    /// sonst zeigte das Feld etwas anderes an, als in der Kamera steht, und die naechste Aenderung
    /// wuerde den echten Wert still ueberschreiben.
    /// </summary>
    private static void SelectChoice(ComboBox box, ImageChoice wanted)
    {
        var items = ((IEnumerable<ImageChoice>)box.ItemsSource).ToList();
        var match = items.FirstOrDefault(i => i.Value == wanted.Value);
        if (match is null)
        {
            items.Add(wanted);
            box.ItemsSource = items;
            match = wanted;
        }
        box.SelectedItem = match;
    }

    private void SelectShutter(double seconds)
    {
        int idx = Array.FindIndex(_shutterValues,
            v => Math.Abs(v - seconds) <= Math.Max(v, seconds) * 1e-6);
        if (idx < 0)
        {
            _shutterValues = _shutterValues.Append(seconds).ToArray();
            idx = _shutterValues.Length - 1;
        }
        SelectChoice(ImageShutterBox, new ImageChoice(idx, ShutterLabel(seconds)));
    }

    /// <summary>Die Seite, wie sie in der Oberflaeche steht. In Auto entscheidet die Kamera ueber
    /// ISO und Verschluss (0 = automatisch); die uebrigen Felder - Weissabgleich, Filter, Bildstil -
    /// bleiben auch dort gesetzt, denn sie sind keine Belichtung.</summary>
    private ImageSettings CurrentPage()
    {
        var page = _imagePage ?? new ImageSettings();
        if (ImagePro.IsChecked != true)
            return page with { Program = ExposureProgram.Auto, Iso = 0, ShutterSeconds = 0 };

        int shutterIdx = ChoiceValue(ImageShutterBox);
        double shutter = shutterIdx >= 0 && shutterIdx < _shutterValues.Length ? _shutterValues[shutterIdx] : 0;
        return page with
        {
            Program = (ExposureProgram)ChoiceValue(ImageProgramBox),
            Iso = ChoiceValue(ImageIsoBox),
            ShutterSeconds = shutter,
            IsoCeiling = ChoiceValue(ImageIsoMaxBox),
            EvTenths = (int)Math.Round(ImageEvSlider.Value),
            Kelvin = ChoiceValue(ImageWbBox),
            Filter = ChoiceValue(ImageFilterBox),
            ColorMode = ChoiceValue(ImageColorBox),
            Sharpness = ChoiceValue(ImageSharpnessBox),
            AfMode = ChoiceValue(ImageAfBox),
            Metering = ChoiceValue(ImageMeteringBox),
        };
    }

    /// <summary>Der naechstgelegene echte Drittelstufen-Wert - die Kamera kennt keine anderen.</summary>
    private void SnapImageEv()
    {
        int want = (int)Math.Round(ImageEvSlider.Value);
        int best = LunaImageOptions.EvTenthsSteps
            .OrderBy(v => Math.Abs(v - want))
            .First();
        if (best != want) ImageEvSlider.Value = best;
    }

    /// <summary>Der ISO, mit dem "Pro" anfaengt, wenn noch keiner gewaehlt war - die Kamera weist
    /// ISO-Prioritaet ohne ISO ab (gemessen auf fw 1.1.15).</summary>
    private const int DefaultProIso = 400;

    /// <summary>
    /// Auto/Pro umgeschaltet: "Auto" gibt die Belichtung an die Kamera zurueck, "Pro" uebernimmt sie mit
    /// dem, was in den Feldern steht.
    /// </summary>
    /// <remarks>
    /// "Pro" faengt mit ISO-Prioritaet und festem ISO an, weil die Kamera ISO-Prio ohne ISO abweist
    /// (gemessen auf fw 1.1.15). Wer den Verschluss dazustellt, landet in <b>Manuell</b> (Programm 3) -
    /// das ist die Kombination, mit der die Kamera beide Werte zusammen annimmt (gemessen 02.12.2026);
    /// ob die Belichtung sichtbar wirkt, beurteilt der Bediener am Bild.
    /// </remarks>
    private async void ImageMode_Changed(object sender, RoutedEventArgs e)
    {
        if (!_imageUiReady || _imageUiUpdating) return;
        bool pro = ImagePro.IsChecked == true;
        ImageProPanel.Visibility = pro ? Visibility.Visible : Visibility.Collapsed;

        if (pro)
        {
            if (ChoiceValue(ImageIsoBox) == 0 && SelectedShutterSeconds() == 0)
                SelectChoice(ImageIsoBox, new ImageChoice(DefaultProIso, DefaultProIso.ToString(CultureInfo.InvariantCulture)));
            SyncExposureProgram(shutterTouched: SelectedShutterSeconds() > 0 && ChoiceValue(ImageIsoBox) == 0);
        }

        UpdateImageLabels();
        await SendImageAsync(live: false);
    }

    /// <summary>Der im Verschlussfeld gewaehlte Wert in Sekunden, 0 = Auto.</summary>
    private double SelectedShutterSeconds()
    {
        int idx = ChoiceValue(ImageShutterBox);
        return idx > 0 && idx < _shutterValues.Length ? _shutterValues[idx] : 0;
    }

    /// <summary>
    /// Programm und Belichtungsfeld zusammenhalten. Die Kamera nimmt ISO und Verschluss zusammen nur mit
    /// Programm 3 (Manuell) an: Programm 1 mit Verschluss und Programm 2 mit ISO werden abgewiesen, ohne
    /// dass sich etwas aendert (gemessen, fw 1.1.15). Stehen beide Felder gesetzt, ist Manuell also die
    /// gueltige Kombination; sonst gilt das zuletzt gestellte Feld und das andere geht sichtbar auf Auto.
    /// </summary>
    private void SyncExposureProgram(bool shutterTouched)
    {
        if (ImagePro.IsChecked != true) return;

        bool previous = _imageUiUpdating;
        _imageUiUpdating = true;
        try
        {
            bool shutterSet = SelectedShutterSeconds() > 0;
            int iso = ChoiceValue(ImageIsoBox);

            // Manuell bleibt Manuell: der Bediener hat es ausdruecklich gewaehlt, und nur hier nimmt die
            // Kamera beide Werte zusammen. Sonst wuerde jede ISO-Aenderung ihn in die ISO-Prioritaet
            // werfen und den Verschluss loeschen.
            if ((ExposureProgram)ChoiceValue(ImageProgramBox) == ExposureProgram.Manual)
            {
                if (iso == 0 && !shutterSet)
                    SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.Auto, "Auto"));
                return;
            }

            // Beide Felder gesetzt: das ist genau Manuell (Programm 3) - die einzige Kombination, in der
            // die Kamera ISO und Verschluss zugleich behaelt (gemessen 02.12.2026).
            if (iso > 0 && shutterSet)
            {
                SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.Manual, "Manual (ISO + shutter)"));
                return;
            }

            if (shutterTouched && shutterSet)
            {
                SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.ShutterPriority, "Shutter priority"));
                SelectChoice(ImageIsoBox, new ImageChoice(0, Loc.T("Val_Auto")));
            }
            else if (!shutterTouched && iso > 0)
            {
                SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.IsoPriority, "ISO priority"));
                SelectChoice(ImageShutterBox, new ImageChoice(0, ShutterLabel(0)));
            }
            else if (shutterTouched && !shutterSet)
            {
                // Verschluss zurueck auf Auto: bleibt der ISO, gilt ISO-Prioritaet, sonst gar nichts.
                if (iso > 0) SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.IsoPriority, "ISO priority"));
                else SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.Auto, "Auto"));
            }
            else
            {
                // ISO zurueck auf Auto: bleibt ein Verschluss, gilt Verschluss-Prioritaet, sonst gar nichts.
                if (shutterSet) SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.ShutterPriority, "Shutter priority"));
                else SelectChoice(ImageProgramBox, new ImageChoice((int)ExposureProgram.Auto, "Auto"));
            }
        }
        finally { _imageUiUpdating = previous; }
    }

    /// <summary>Eine Auswahlliste wurde geaendert - die Kamera nimmt die Seite als Ganzes, also geht
    /// sie auch als Ganzes raus.</summary>
    private async void ImageControl_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_imageUiReady || _imageUiUpdating) return;

        if (ReferenceEquals(sender, ImageIsoBox)) SyncExposureProgram(shutterTouched: false);
        else if (ReferenceEquals(sender, ImageShutterBox)) SyncExposureProgram(shutterTouched: true);

        UpdateImageLabels();
        await SendImageAsync(live: false);
    }

    private void ImageEv_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!_imageUiReady || _imageUiUpdating) return;
        UpdateImageLabels();

        // Wie beim Zoom: im Live-Modus waehrend der Geste senden (hoechstens alle 100 ms), sonst
        // erst beim Loslassen - dann mit Ruecklesen.
        if (LiveDragBox.IsChecked != true) return;
        if (!_imageEvDragging && Mouse.LeftButton != MouseButtonState.Pressed) return;
        if ((DateTime.UtcNow - _lastImageSend).TotalMilliseconds < 100) return;

        _lastImageSend = DateTime.UtcNow;
        _ = SendImageAsync(live: true);
    }

    private void ImageEv_DragStarted(object sender, DragStartedEventArgs e) => _imageEvDragging = true;

    private async void ImageEv_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        _imageEvDragging = false;
        SnapImageEv();
        await SendImageAsync(live: false);
    }

    private async void ImageEv_KeyUp(object sender, KeyEventArgs e)
    {
        SnapImageEv();
        await SendImageAsync(live: false);
    }

    private async void ImageEv_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is not Slider slider) return;
        slider.Value = Math.Clamp(slider.Value + (e.Delta > 0 ? 1 : -1), slider.Minimum, slider.Maximum);
        e.Handled = true;
        SnapImageEv();
        await SendImageAsync(live: false);
    }

    private async void ImageEv_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _imageEvDragging = false;
        SnapImageEv();
        await SendImageAsync(live: false);
    }

    /// <summary>Die Kamera nach ihrer Seite fragen - sie ist die Wahrheit, nicht die Oberflaeche.</summary>
    private async void ImageRead_Click(object sender, RoutedEventArgs e)
        => await RunAsync(Loc.T("Act_GetImage"), () => Client.GetImageAsync(),
            r => { if (r.Image is { } img) ApplyImage(img); });

    /// <summary>Zurueck auf Auto - der Auslieferungszustand.</summary>
    private async void ImageReset_Click(object sender, RoutedEventArgs e)
    {
        _imagePage = new ImageSettings();
        ApplyImage(_imagePage);
        await SendImageAsync(live: false);
    }

    /// <summary>
    /// Genau ein set-image gleichzeitig, der letzte Stand gewinnt. <paramref name="live"/> = true
    /// waehrend einer Geste (der Dienst sendet dann ohne Ruecklesen, das kostet ~0,4 s); jeder
    /// andere Aufruf prueft und uebernimmt, was die Kamera zurueckmeldet.
    /// <para>
    /// Vor dem Senden laeuft <see cref="LunaImageOptions.Validate"/>: die Kamera prueft keine
    /// Bereiche, sie speichert Unbekanntes stillschweigend. Lieber eine ehrliche Absage im Log als
    /// eine Anzeige, die nicht in der Kamera steht.
    /// </para>
    /// </summary>
    private async Task SendImageAsync(bool live)
    {
        if (_imageBusy) { _imagePending = true; _imagePendingReadBack |= !live; return; }

        _imageBusy = true;
        try
        {
            do
            {
                _imagePending = false;

                // Ein Nicht-Live-Aufruf (Loslassen, Rad, Tastatur, Zuruecksetzen) traf waehrend eines
                // Live-SETs ein: die laufende Schleife behaelt sonst ihr live=true und schickt die
                // Geste ohne Ruecklesen - die Oberflaeche erfuehre nie, was die Kamera daraus gemacht
                // hat. Der letzte Aufruf entscheidet, also hier auf Nicht-Live hochstufen.
                bool liveNow = live && !_imagePendingReadBack;
                _imagePendingReadBack = false;

                var page = CurrentPage();

                if (!LunaImageOptions.Validate(page, out string problem))
                {
                    Log(Loc.F("Log_ImageRefused", problem));
                    ImageReport.Text = Loc.F("Val_ImageRefused", problem);
                    return;
                }

                if (liveNow && _sentImage == page) break;

                await RunAsync(Loc.F("Act_SetImage", ImageSummary(page)),
                    () => Client.SetImageAsync(page, liveNow),
                    r => { if (r.Image is { } img) ApplyImage(img); });

                _sentImage = page;
            }
            while (_imagePending);
        }
        finally { _imageBusy = false; }
    }

    /// <summary>Kurzbeschreibung der Seite mit den Beschriftungen der Oberflaeche (deutsch), nicht
    /// mit den Namen der Aufzaehlung.</summary>
    private string ImageSummary(ImageSettings s)
    {
        var parts = new List<string> { ChoiceLabel(ImageProgramBox) };
        if (s.Iso > 0) parts.Add($"ISO {s.Iso}");
        if (s.ShutterSeconds > 0) parts.Add(ShutterLabel(s.ShutterSeconds));
        if (s.EvTenths != 0) parts.Add($"EV {s.EvTenths / 10.0:+0.0;-0.0}");
        return string.Join(" · ", parts);
    }

    /// <summary>
    /// Uebernimmt, was die KAMERA gemeldet hat: Regler, Auswahlfelder und die Zeile darunter. Der
    /// Torwaechter <c>_imageUiUpdating</c> verhindert, dass das Setzen der Felder als Bedienung
    /// gilt und eine neue Nachricht ausloest.
    /// </summary>
    private void ApplyImage(ImageSettings s)
    {
        // Waehrend einer Geste gehoert der EV-Regler dem Bediener. Ein Status- oder Ruecklesebild,
        // das jetzt eintrifft, ist aelter als die Bewegung und wuerde den Regler mitten im Ziehen
        // zuruecksetzen (gemessen 02.12.2026: EV sprang auf den letzten bestaetigten Stand zurueck,
        // der naechste Schritt ging von dort weiter). Den Stand merken, aber die Regler in Ruhe
        // lassen - DragCompleted/MouseUp senden danach selbst und uebernehmen die Kamera.
        _imagePage = s;
        if (_imageEvDragging)
        {
            UpdateImageLabels();
            return;
        }

        _imageUiUpdating = true;
        try
        {
            bool pro = !s.IsAuto;
            ImageAuto.IsChecked = !pro;
            ImagePro.IsChecked = pro;
            ImageProPanel.Visibility = pro ? Visibility.Visible : Visibility.Collapsed;

            SelectChoice(ImageProgramBox, new ImageChoice((int)s.Program, ((ExposureProgram)s.Program).ToString()));
            SelectChoice(ImageIsoBox, new ImageChoice(s.Iso, s.Iso <= 0 ? Loc.T("Val_Auto") : s.Iso.ToString(CultureInfo.InvariantCulture)));
            SelectShutter(s.ShutterSeconds);
            SelectChoice(ImageWbBox, new ImageChoice(s.Kelvin, s.Kelvin <= 0 ? Loc.T("Val_Auto") : $"{s.Kelvin} K"));
            SelectChoice(ImageIsoMaxBox, new ImageChoice(s.IsoCeiling, s.IsoCeiling <= 0 ? Loc.T("Val_Auto") : s.IsoCeiling.ToString(CultureInfo.InvariantCulture)));
            SelectChoice(ImageFilterBox, new ImageChoice(s.Filter, $"Filter {s.Filter}"));
            SelectChoice(ImageColorBox, new ImageChoice(s.ColorMode, $"Mode {s.ColorMode}"));
            SelectChoice(ImageSharpnessBox, new ImageChoice(s.Sharpness, $"Level {s.Sharpness}"));
            SelectChoice(ImageAfBox, new ImageChoice(s.AfMode, $"AF {s.AfMode}"));
            SelectChoice(ImageMeteringBox, new ImageChoice(s.Metering, $"Metering {s.Metering}"));

            int ev = Math.Clamp(s.EvTenths, (int)ImageEvSlider.Minimum, (int)ImageEvSlider.Maximum);
            ImageEvSlider.Value = ev;
        }
        finally { _imageUiUpdating = false; }

        UpdateImageLabels();
        ImageReport.Text = Loc.F("Val_ImageRead", ImageSummary(s));
    }

    /// <summary>EV-Anzeige und die beiden Hinweise, welches Feld das gewaehlte Programm ueberhaupt
    /// wirken laesst (im ISO-Vorrang stellt die Kamera die Zeit, und umgekehrt).</summary>
    private void UpdateImageLabels()
    {
        if (ImageEvNote is null) return;

        int ev = (int)Math.Round(ImageEvSlider.Value);
        ImageEvNote.Text = $"{ev / 10.0:+0.0;-0.0;0.0} EV";

        var program = (ExposureProgram)ChoiceValue(ImageProgramBox);
        bool cameraPicks = ImagePro.IsChecked != true || program == ExposureProgram.Auto;
        ImageIsoNote.Text = cameraPicks || program == ExposureProgram.ShutterPriority ? Loc.T("Val_CameraPicks") : "";
        ImageShutterNote.Text = cameraPicks || program == ExposureProgram.IsoPriority ? Loc.T("Val_CameraPicks") : "";
    }


    /// <summary>Zurueck auf den Anfang des Fensters - beim Weitwinkel 1x, mit Telelinse 4,5x. 1x ist
    /// der Wert, auf den die Kamera bei einem Moduswechsel selbst faellt.</summary>
    private async void ZoomReset_Click(object sender, RoutedEventArgs e)
    {
        ZoomSlider.Value = ZoomSlider.Minimum;
        UpdateZoomLabel();
        await SendZoomAsync(live: false);
    }

    /// <summary>
    /// Genau ein set-zoom gleichzeitig, der letzte Wert gewinnt. <paramref name="live"/> = true
    /// waehrend einer Geste (der Dienst sendet dann ohne Ruecklesen, das kostet ~0,4 s); der Aufruf
    /// beim Loslassen prueft immer, auch wenn der Wert derselbe ist - sonst gaebe es fuer eine
    /// gezogene Geste nie eine Bestaetigung.
    /// </summary>
    private async Task SendZoomAsync(bool live)
    {
        if (_zoomBusy) { _zoomPending = true; return; }

        _zoomBusy = true;
        try
        {
            do
            {
                _zoomPending = false;
                double zoom = Math.Round(ZoomSlider.Value, 2);
                if (live && Math.Abs(zoom - _sentZoom) < 0.001) break;

                await RunAsync(Loc.F("Act_SetZoom", zoom.ToString("0.0#")),
                    () => Client.SetZoomAsync(zoom, live, CurrentLensId));

                _sentZoom = zoom;
            }
            while (_zoomPending);
        }
        finally { _zoomBusy = false; }
    }

    /// <summary>
    /// Anzeige mitfuehren. Der Null-Test ist kein Zierrat: <c>Minimum="1"</c> im XAML zieht den Wert
    /// schon beim Laden von 0 auf 1 und loest <c>ValueChanged</c> aus, BEVOR die Anzeige existiert -
    /// ohne den Test starb der Prozess beim Start mit einer NullReferenceException. Den Startwert
    /// setzt deshalb der Konstruktor.
    /// </summary>
    private void UpdateZoomLabel()
    {
        if (ZoomValue is null) return;
        ZoomValue.Text = $"{ZoomSlider.Value:0.0#}×";
    }

    private async Task<bool> RunAsync(string what, Func<Task<LunaResponse?>> call, Action<LunaResponse>? onOk = null)
    {
        try
        {
            if (!Client.IsConnected && !await TryConnectAsync(silent: true))
            {
                Log(Loc.F("Rep_NoControlFor", what));
                return false;
            }

            var response = await call();
            Report(what, response);
            if (response is { Ok: true })
            {
                onOk?.Invoke(response);
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            Log($"{what}: {ex.Message}");
            ShowLink(false);
            return false;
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

        // Die Winkel-Zeile zeigt den ZURUECKGELESENEN Wert — nur er belegt, wo der Kopf steht.
        // Der Sekundentakt laesst sie stehen (der Dienst liefert im Status keinen Winkel), sonst
        // waere das Ergebnis von "Winkel lesen" nach einer Sekunde wieder weg (gemessen 2026-11-29).
        if (response.Roll is { } roll && response.Pitch is { } pitchRead && response.Yaw is { } yawRead)
            AngleValue.Text = Loc.F("Val_AnglesRead", roll, pitchRead, yawRead);
    }

    // ---------------------------------------------------------------- rahmen

    /// <summary>
    /// Der Clip-Browser (Block B, Punkt 6). Er bekommt <b>dieselbe</b> Steuerverbindung wie das
    /// Hauptfenster: die Kamera laesst nur einen Steuerclient zu, eine zweite Verbindung wuerde die
    /// laufende Live-Sitzung verwerfen (gemessen am 06.12.2026).
    /// </summary>
    private void Clips_Click(object sender, RoutedEventArgs e)
    {
        new ClipsWindow(Client) { Owner = this }.ShowDialog();
    }

    /// <summary>
    /// Fuellt die Oberflaechenauswahl der Kopfzeile. Der Text kommt aus dem Sprachwörterbuch,
    /// die Reihenfolge aus <see cref="Layouts.All"/>.
    /// </summary>
    private void FillLayoutBox()
    {
        _layoutUiReady = false;

        var wanted = Layouts.Normalize(_settings.Layout);
        var labels = new List<string>();
        var selected = 0;

        for (var i = 0; i < Layouts.All.Count; i++)
        {
            labels.Add(Loc.T(Layouts.All[i].LabelKey));
            if (Layouts.All[i].Code == wanted) selected = i;
        }

        LayoutBox.ItemsSource = labels;
        LayoutBox.SelectedIndex = selected;
        _layoutUiReady = true;
    }

    /// <summary>
    /// Stellt die gewuenschte Anordnung her. Die Zellen vergibt <see cref="Layouts.Apply"/>; diese
    /// Methode reicht nur die vier beweglichen Abschnitte des Fensters durch. Weil jede Oberflaeche
    /// ihre eigene Farbwelt hat, wechselt hier auch das Farbwörterbuch mit.
    /// </summary>
    private void ApplyLayout(string? code)
    {
        Layouts.Apply(code, new LayoutParts
        {
            Root = RootGrid,
            AssistantLeft = AssistantLeft,
            SideTabs = SideTabs,
            TabCameraHost = TabCameraHost,
            TabImageHost = TabImageHost,
            TabStatusHost = TabStatusHost,
            TabLogHost = TabLogHost,
            ServicePanel = ServicePanel,
            PreviewCard = PreviewCard,
            CameraBar = CameraBar,
            GimbalCard = GimbalCard,
            TrackCard = TrackCard,
            PresetCard = PresetCard,
            ImageCard = ImageCard,
            StatusCard = StatusCard,
            LogCard = LogCard,
        });

        // Die Anordnung vergibt nur die Zellen: Breite und Hoehen der linken Spalte hat der Anwender
        // gezogen, und die gehoeren ihm — nicht dem Layout.
        RestoreLayoutSizes();

        Theme.Apply(code, _settings.Theme);
    }

    /// <summary>
    /// Die gezogenen Groessen der linken Spalte herstellen: Breite der Vorschau und Hoehen ihrer
    /// Abschnitte. Ohne gespeicherten Wert bleibt es bei dem, was die Anordnung vorgibt.
    /// </summary>
    private void RestoreLayoutSizes()
    {
        if (_settings.PreviewColumnWidth >= PreviewColumn.MinWidth &&
            _settings.PreviewColumnWidth <= PreviewColumn.MaxWidth)
        {
            PreviewColumn.Width = new GridLength(_settings.PreviewColumnWidth);
        }

        if (string.IsNullOrWhiteSpace(_settings.LeftSectionHeights)) return;

        var heights = _settings.LeftSectionHeights.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var index = 0;

        // Nur die Abschnitte, die wirklich links stehen: in "studio" liegt zum Beispiel nur die
        // Vorschau dort, die uebrigen Zahlen gehoeren dann zu Abschnitten im Reiter.
        foreach (var card in new FrameworkElement[] { PreviewCard, CameraBar, GimbalCard })
        {
            if (card.Parent != AssistantLeft) continue;
            if (index >= heights.Length) break;

            if (double.TryParse(heights[index], NumberStyles.Float, CultureInfo.InvariantCulture, out var height) &&
                height > 0)
            {
                var row = Grid.GetRow(card);
                if (row >= 0 && row < AssistantLeft.RowDefinitions.Count)
                {
                    // Nicht unter die Mindesthoehe des Abschnitts ziehen: sonst laege sein Inhalt
                    // ueber der naechsten Zeile.
                    var min = double.IsNaN(card.MinHeight) ? 120 : card.MinHeight;
                    AssistantLeft.RowDefinitions[row].Height = new GridLength(Math.Max(min, height));
                }
            }

            index++;
        }
    }

    /// <summary>
    /// Breite und Hoehen der linken Spalte merken. Wird nach jedem Ziehen an einem Trenner
    /// aufgerufen: der Anwender gestaltet die Oberflaeche selbst, und das soll den Neustart
    /// ueberleben.
    /// </summary>
    private void SaveLayoutSizes()
    {
        _settings.PreviewColumnWidth = Math.Round(PreviewColumn.ActualWidth);
        _settings.LeftSectionHeights = string.Join(';',
            new FrameworkElement[] { PreviewCard, CameraBar, GimbalCard }
                .Where(card => card.Parent == AssistantLeft)
                .Select(card => Math.Round(card.ActualHeight).ToString(CultureInfo.InvariantCulture)));

        SettingsStore.Save(_settings);
    }

    /// <summary>
    /// Nach dem Ziehen an einem Trenner die neue Groesse merken. Das Ereignis kommt vom Thumb, den
    /// jeder GridSplitter mitbringt; es steigt auf, deshalb haengt der Handler am Fenster.
    /// </summary>
    private void Splitter_DragCompleted(object sender, DragCompletedEventArgs e)
    {
        if (e.OriginalSource is GridSplitter) SaveLayoutSizes();
    }

    /// <summary>
    /// Andere Anordnung gewaehlt: sofort herstellen und merken. Wirkt wie der Farbwechsel ohne
    /// Neustart, weil nur Zellen neu vergeben werden — die Bedienelemente bleiben dieselben.
    /// </summary>
    private void Layout_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_layoutUiReady) return;

        var index = LayoutBox.SelectedIndex;
        if (index < 0 || index >= Layouts.All.Count) return;

        _settings.Layout = Layouts.All[index].Code;
        ApplyLayout(_settings.Layout);
        SettingsStore.Save(_settings);
    }

    /// <summary>
    /// Farbwelt umschalten (hell/dunkel). Wirkt sofort: die Oberflaeche haengt an
    /// <c>DynamicResource</c>, deshalb genuegt der Wörterbuchtausch — anders als beim
    /// Sprachwechsel, der einen Neustart braucht.
    /// </summary>
    private void Theme_Click(object sender, RoutedEventArgs e)
    {
        _settings.Theme = Theme.Toggle();
        Theme.Apply(Theme.Surface, _settings.Theme);
        TitleBar.Apply(this, Theme.IsDark);
        UpdateThemeButton();
        SettingsStore.Save(_settings);
    }

    /// <summary>
    /// Beschriftet den Umschalter mit dem Ziel, nicht mit dem Zustand: im dunklen Modus steht
    /// "Hell" darauf. Nebenwirkung erwünscht — der Anwender sieht, dass sich etwas aendern wird.
    /// </summary>
    private void UpdateThemeButton()
    {
        if (ThemeBtn is null) return;
        ThemeBtn.Content = Loc.T(Theme.IsDark ? "Btn_ThemeLight" : "Btn_ThemeDark");
        var label = Loc.T(Theme.Current switch
        {
            "light" => "Theme_Light",
            "dark" => "Theme_Dark",
            _ => "Theme_System",
        });
        ThemeBtn.ToolTip = Loc.F("Tip_Theme", label);
    }

    /// <summary>
    /// Die Titelleiste gehoert zu Windows, nicht zu WPF: sie bleibt hell, wenn die App im dunklen
    /// Design laeuft, und liegt dann als heller Streifen ueber der dunklen Flaeche. Deshalb wird sie
    /// einmal beim Erscheinen des Fensters (und bei jedem Wechsel) mitgefaerbt.
    /// </summary>
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        TitleBar.Apply(this, Theme.IsDark);
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        // Vor dem Dialog merken: das Einstellungsfenster schreibt in DIESE Instanz.
        var languageBefore = Loc.Normalize(_settings.Language);

        var window = new SettingsWindow(_settings) { Owner = this };
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            SettingsStore.Save(_settings);

            // Zuruecksetzen in den Einstellungen stellt auch die Aufteilung wieder her: die
            // Anordnung neu auslegen und die gezogenen Groessen (jetzt wieder leer) anwenden.
            ApplyLayout(_settings.Layout);

            // Endpoint-Schalter und Port wirken sofort: sonst muesste der Anwender das Programm
            // neu starten, um etwas einzuschalten, das er gerade eingeschaltet hat.
            ApplyLocalControlSetting();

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

    // ---------------------------------------------------------------- Diagnose, Update, Deinstallation

    /// <summary>Öffnet die Kurzhilfe — derselbe Inhalt wie im Handbuch, aber direkt in der App
    /// (im Kamera-WLAN gibt es kein Internet, ein Hilfetext muss also lokal funktionieren).</summary>
    private void Help_Click(object sender, RoutedEventArgs e)
    {
        new HelpWindow { Owner = this }.ShowDialog();
    }

    /// <summary>
    /// "Logs exportieren": ein ZIP mit allem, was ein Supportfall braucht (GUI-Protokoll,
    /// Einstellungen, Status beider Kameras, Adapter/Netz, Dienst-Protokolle). Der Anwender soll
    /// nichts zusammenkopieren muessen — er legt die Datei ab und haengt sie an die Mail.
    /// </summary>
    private void ExportLogs_Click(object sender, RoutedEventArgs e) => ExportLogs();

    /// <summary>Log-Export aus dem Hilfe-Fenster heraus (ein Weg, zwei Zugänge).</summary>
    internal void ExportLogsFromHelp() => ExportLogs();

    private void ExportLogs()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            FileName = $"LunaBridge-Logs-{DateTime.Now:yyyyMMdd-HHmm}.zip",
            DefaultExt = ".zip",
            Filter = Loc.T("Dlg_ZipFilter"),
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
        };
        if (dialog.ShowDialog(this) != true) return;

        try
        {
            var bundle = new LogBundle(
                GuiLog: LogBox.Text,
                SettingsJson: JsonSerializer.Serialize(_settings, JsonOptions),
                StatusJson: BuildStatusJson(),
                AppDirectory: AppContext.BaseDirectory,
                ServiceLogFiles: CollectServiceLogs(),
                ServiceNames: _cameras.Select(c => c.ServiceName).ToArray());
            var count = LogExporter.Export(dialog.FileName, bundle);
            Log(Loc.F("Log_LogsExported", dialog.FileName, count));
        }
        catch (Exception ex)
        {
            Log(Loc.F("Log_LogsExportFailed", ex.Message));
            MessageBox.Show(this, Loc.F("Msg_LogsExportFailed", ex.Message), Loc.T("App_Title"),
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    /// <summary>Status aller Kameras als JSON — "welche Kamera sitzt auf welchem Netz" beantwortet
    /// der Bericht damit ohne Rueckfragen.</summary>
    private string BuildStatusJson() => JsonSerializer.Serialize(
        _cameras.Select(c => new
        {
            c.Label,
            c.ServiceName,
            c.PipeName,
            Connected = c.Client.IsConnected,
            Adapter = DescribeAdapter(c),
            Status = c.Status,
        }),
        JsonOptions);

    /// <summary>Dienst-Protokolle, die auf dieser Maschine liegen (C:\ProgramData\LunaBridge und
    /// neben der EXE). Eine fehlende Datei ist kein Fehler.</summary>
    private static string[] CollectServiceLogs()
    {
        var files = new List<string>();
        var dirs = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "LunaBridge"),
            AppContext.BaseDirectory,
        };
        foreach (var dir in dirs)
        {
            try
            {
                if (Directory.Exists(dir)) files.AddRange(Directory.EnumerateFiles(dir, "*.log"));
            }
            catch { /* unlesbarer Ordner: der Rest des ZIP ist wichtiger */ }
        }
        return files.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    // ---------------------------------------------------------------- Auto-Update

    private async void CheckUpdate_Click(object sender, RoutedEventArgs e)
        => await CheckForUpdateAsync(silent: false);

    private void AutoUpdate_Changed(object sender, RoutedEventArgs e)
    {
        _settings.CheckForUpdatesOnStartup = AutoUpdateBox.IsChecked == true;
        SettingsStore.Save(_settings);
    }

    private void LiveDrag_Changed(object sender, RoutedEventArgs e)
    {
        _settings.LiveSliderWhileDragging = LiveDragBox.IsChecked == true;
        SettingsStore.Save(_settings);
        Log(Loc.F("Log_LiveDrag", LiveDragBox.IsChecked == true ? Loc.T("Val_On") : Loc.T("Val_Off")));
    }

    /// <summary>
    /// Sucht eine neue Fassung. <paramref name="silent"/> = Start (nur Protokoll, kein Dialog);
    /// ein Klick auf den Knopf darf dagegen antworten — auch mit "alles aktuell".
    /// </summary>
    private async Task CheckForUpdateAsync(bool silent)
    {
        if (_updateBusy) return;
        _updateBusy = true;
        if (!silent)
        {
            CheckUpdateBtn.IsEnabled = false;
            Log(Loc.T("Log_UpdateChecking"));
        }

        try
        {
            var info = await _updates.CheckLatestAsync();
            if (info is null)
            {
                Log(Loc.F("Log_UpdateUpToDate", LunaVersion.Current));
                if (!silent)
                    MessageBox.Show(this, Loc.F("Msg_UpdateUpToDate", LunaVersion.Current), Loc.T("App_Title"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Log(Loc.F("Log_UpdateFound", info.Version, LunaVersion.Current));
            // Beim Start nicht wieder fragen: der Nutzer hat diese Fassung schon abgelehnt.
            if (silent && _settings.SkippedUpdateVersion == info.Version)
            {
                Log(Loc.F("Log_UpdateSkipped", info.Version));
                return;
            }

            var answer = MessageBox.Show(this, Loc.F("Msg_UpdateAvailable", info.Version, LunaVersion.Current),
                Loc.T("App_Title"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes);
            if (answer != MessageBoxResult.Yes)
            {
                _settings.SkippedUpdateVersion = info.Version;
                SettingsStore.Save(_settings);
                Log(Loc.F("Log_UpdateSkipped", info.Version));
                return;
            }

            await DownloadAndInstallAsync(info);
        }
        catch (Exception ex)
        {
            // Kein Netz, GitHub offline, Rate-Limit: beim Start nur ins Protokoll, auf Klick auch
            // als Meldung. Ein Update darf die Arbeit nie blockieren.
            Log(Loc.F("Log_UpdateFailed", ex.Message));
            if (!silent)
                MessageBox.Show(this, Loc.F("Msg_UpdateFailed", ex.Message), Loc.T("App_Title"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _updateBusy = false;
            CheckUpdateBtn.IsEnabled = true;
        }
    }

    /// <summary>Laedt das Archiv, prueft die Pruefsumme und uebergibt es dem Installer. Ohne
    /// passende Pruefsumme wird nichts installiert — ein halbes oder getauschtes Archiv waere
    /// schlimmer als kein Update.</summary>
    private async Task DownloadAndInstallAsync(UpdateInfo info)
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LunaBridge", "updates", info.Version);
        Directory.CreateDirectory(dir);

        Log(Loc.F("Log_UpdateDownloading", info.AssetName));
        var lastDecile = new[] { -1 };
        var progress = new Progress<double>(p =>
        {
            if (p < 0) return;
            var decile = (int)(p * 10);
            if (decile == lastDecile[0]) return;
            lastDecile[0] = decile;
            Log(Loc.F("Log_UpdateProgress", Math.Min(decile * 10, 100)));
        });

        var zip = await _updates.DownloadAsync(info, dir, progress);

        if (!await _updates.VerifyAsync(zip, info))
        {
            Log(Loc.T("Log_UpdateChecksumFailed"));
            MessageBox.Show(this, Loc.T("Msg_UpdateChecksumFailed"), Loc.T("App_Title"),
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        Log(Loc.T("Log_UpdateChecksumOk"));

        Log(Loc.F("Log_UpdateUnpack", info.Version));
        var installer = UpdateChecker.ExtractInstaller(zip, Path.Combine(dir, "payload"));
        // ExtractInstaller nimmt Install.cmd zuerst; fuer das Warten-Skript brauchen wir das
        // PowerShell-Skript, das daneben liegt.
        if (installer is not null && installer.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase))
        {
            var ps1 = Path.Combine(Path.GetDirectoryName(installer)!, "Install-LunaBridge.ps1");
            if (File.Exists(ps1)) installer = ps1;
        }
        if (installer is null)
        {
            Log(Loc.T("Log_UpdateNoInstaller"));
            MessageBox.Show(this, Loc.T("Msg_UpdateNoInstaller"), Loc.T("App_Title"),
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Die Oberflaeche sperrt ihre eigene EXE: der Installer darf erst laufen, wenn dieser
        // Prozess beendet ist. Deshalb ein kleines Skript, das auf das Ende wartet und dann
        // installiert und die Oberflaeche neu startet.
        var script = WriteApplyScript(dir, Environment.ProcessId, installer, startClient: true, uninstall: false);
        if (!UpdateChecker.RunInstallerElevated(script))
        {
            Log(Loc.T("Log_UpdateUacDeclined"));
            MessageBox.Show(this, Loc.T("Msg_UpdateUacDeclined"), Loc.T("App_Title"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        Log(Loc.F("Log_UpdateClosing", info.Version));
        Application.Current.Shutdown();
    }

    // ---------------------------------------------------------------- Deinstallation

    /// <summary>Deinstallieren aus dem Fenster heraus — derselbe Weg wie "Apps &amp; Features":
    /// das Skript steht im Registry-Eintrag. Die Konfiguration in ProgramData bleibt erhalten.</summary>
    private void Uninstall_Click(object sender, RoutedEventArgs e)
    {
        var script = InstalledUninstallerPath();
        if (script is null)
        {
            MessageBox.Show(this, Loc.T("Msg_UninstallNotInstalled"), Loc.T("App_Title"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show(this, Loc.T("Msg_UninstallConfirm"), Loc.T("App_Title"),
                MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
        {
            return;
        }

        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LunaBridge");
        var cmd = WriteApplyScript(dir, Environment.ProcessId, script, startClient: false, uninstall: true);
        if (!UpdateChecker.RunInstallerElevated(cmd))
        {
            Log(Loc.T("Log_UpdateUacDeclined"));
            return;
        }

        Log(Loc.T("Log_UninstallStarted"));
        Application.Current.Shutdown();
    }

    // ---------------------------------------------------- Bildqualitaet (Bedienung)

    /// <summary>Fuellt die Profilliste der Bildqualitaet.</summary>
    private void FillQualityBox()
    {
        _qualityUiReady = false;
        _qualityUserChoice = false;     // frische Liste: keine Wahl aus einer frueheren Kamera/Sprache
        try
        {
            QualityBox.Items.Clear();
            foreach (var p in QualityPresets)
                QualityBox.Items.Add(new ComboBoxItem { Content = Loc.T(p.LabelKey), Tag = p });
            QualityBox.SelectedIndex = -1;
            QualityHintValue.Text = string.Empty;
        }
        finally { _qualityUiReady = true; }
    }

    /// <summary>
    /// Stellt die Liste auf den IST-Zustand des Dienstes: nur wenn Pipeline UND Bildgroesse genau
    /// zu einem Profil passen, ist es vorausgewaehlt. Sonst bleibt die Liste leer und darunter
    /// steht, was der Dienst tatsaechlich meldet - ein falsch vorausgewaehltes Profil waere eine
    /// Behauptung ueber eine Einstellung, die so gar nicht laeuft.
    /// </summary>
    private void UpdateQualityPresetSelection(LunaStatus? status)
    {
        _qualityUiReady = false;
        try
        {
            int idx = -1;
            string running;
            if (status?.Pipeline is { } pipe)
            {
                // Die Geometrie gehoert nicht zum Profil: ein laufendes "1080p Lanczos CPU" mit
                // eingeschalteter Drehung ist immer noch dieses Profil. Ohne das Abschneiden waere
                // die Liste bei jedem gedrehten Bild leer, und der Bediener muesste raten, welches
                // Profil laeuft. Die Zeile darunter zeigt die Rohzeile des Dienstes, also inklusive
                // "flip180" - dort steht die Geometrie.
                var qualityOnly = QualityPipelineWithoutTransform(pipe);
                for (int i = 0; i < QualityBox.Items.Count; i++)
                {
                    if (QualityBox.Items[i] is ComboBoxItem it && it.Tag is QualityPreset p
                        && QualityPipelineWithoutTransform(p.MatchPipeline) == qualityOnly
                        && p.Width == status.Width && p.Height == status.Height)
                    { idx = i; break; }
                }
                running = idx >= 0 ? "" : Loc.F("Txt_QualityCurrent", pipe, status.Width, status.Height);
            }
            else
            {
                running = Loc.T("Txt_QualityUnknown");
            }

            // Erst wenn der Dienst GENAU das gewaehlte Profil meldet, ist der Wunsch erfuellt -
            // dann faellt das Merkmal und die Liste folgt dem Status wieder von selbst.
            if (_qualityUserChoice && idx == QualityBox.SelectedIndex)
                _qualityUserChoice = false;

            // Solange der Bediener eine Wahl offen hat, zeigt die Liste seine Wahl und der
            // Statuslauf laesst sie stehen; die Zeile darunter sagt, dass sie noch nicht laeuft.
            if (_qualityUserChoice)
            {
                QualityHintValue.Text = PendingQualityHint();
                return;
            }

            QualityBox.SelectedIndex = idx;
            QualityHintValue.Text = running;
        }
        finally { _qualityUiReady = true; }
    }

    /// <summary>Zeile unter der Liste, solange eine Wahl des Bedieners noch nicht am Dienst steht.</summary>
    private string PendingQualityHint()
        => QualityBox.SelectedItem is ComboBoxItem it && it.Tag is QualityPreset p
            ? Loc.F("Txt_QualityPending", Loc.T(p.LabelKey))
            : "";

    // ------------------------------------------- Bild-Geometrie (180°-Flip / Spiegelung)

    /// <summary>
    /// Die Pipeline-Zeile ohne die Geometrie-Token. Der Profilvergleich darf an "flip180" nicht
    /// scheitern — sonst gaelte kein Profil mehr als laufend, sobald das Bild gedreht ist.
    /// </summary>
    private static string QualityPipelineWithoutTransform(string pipeline)
    {
        var parts = pipeline.Split('+', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => !p.Equals("flip180", StringComparison.OrdinalIgnoreCase)
                     && !p.Equals("mirror", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        return parts.Length == 0 ? "off" : string.Join('+', parts);
    }

    /// <summary>Was in den Kaestchen steht - die Absicht des Bedieners, nicht der Zustand des Dienstes.</summary>
    private ImageTransform CurrentTransformFromUi()
        => new(FlipCheck.IsChecked == true, MirrorCheck.IsChecked == true);

    /// <summary>
    /// Uebernimmt die Geometrie aus der Statuszeile des Dienstes. Ein Dienst, der das Feld gar nicht
    /// meldet (aeltere Version), sperrt die Kaestchen: ein leeres Kaestchen waere dort die Behauptung
    /// "nichts gedreht", obwohl niemand das weiss.
    /// </summary>
    private void UpdateTransformUi(LunaStatus? status)
    {
        _transformUiReady = false;
        try
        {
            var known = status?.Pipeline is not null;
            _runningTransform = known
                ? ImageTransform.FromPipelineDescription(status!.Pipeline)
                : ImageTransform.None;

            FlipCheck.IsEnabled = known;
            MirrorCheck.IsEnabled = known;

            // Der Wunsch des Bedieners faellt genau dann, wenn der Dienst ihn erfuellt - dann folgt
            // die Anzeige wieder von selbst (wie bei der Qualitaetsliste).
            if (_transformUserChoice && CurrentTransformFromUi() == _runningTransform)
                _transformUserChoice = false;

            if (!_transformUserChoice)
            {
                FlipCheck.IsChecked = _runningTransform.Flip180;
                MirrorCheck.IsChecked = _runningTransform.Mirror;
            }

            TransformHintValue.Text = !known
                ? Loc.T("Txt_TransformUnknown")
                : _transformUserChoice ? Loc.T("Txt_TransformPending") : RunningTransformHint();
        }
        finally { _transformUiReady = true; }
    }

    /// <summary>Was der Dienst faehrt, in Worten — inklusive der Achsenumkehr am gedrehten Bild.</summary>
    private string RunningTransformHint()
    {
        if (_runningTransform == ImageTransform.None) return Loc.T("Txt_TransformNone");

        var text = Loc.F("Txt_TransformRunning", _runningTransform.Describe());
        if (_runningTransform.OperatorSigns.Yaw == -1) text += " " + Loc.T("Txt_TransformAxes");
        return text;
    }

    private void Transform_Changed(object sender, RoutedEventArgs e)
    {
        if (!_transformUiReady) return;   // Vorbelegung aus dem Status, keine Bedienung

        _transformUserChoice = CurrentTransformFromUi() != _runningTransform;
        TransformHintValue.Text = _transformUserChoice ? Loc.T("Txt_TransformPending") : RunningTransformHint();
    }

    /// <summary>
    /// Die Geometrie-Schalter fuer das Setz-Skript. Immer beide: das Skript uebernimmt nicht
    /// gegebene Schalter aus der bestehenden Registrierung, ein "nur Flip an" wuerde eine alte
    /// Spiegelung also stehen lassen. Ist die Geometrie des Dienstes unbekannt, wird sie gar nicht
    /// angefasst - lieber unveraendert als versehentlich aufgehoben.
    /// </summary>
    private string[] TransformArgs()
    {
        if (!FlipCheck.IsEnabled) return [];

        var want = CurrentTransformFromUi();
        return ["-Flip", want.Flip180 ? "on" : "off", "-Mirror", want.Mirror ? "on" : "off"];
    }

    private void QualityBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_qualityUiReady) return;   // Vorauswahl aus dem Status, keine Bedienung

        // Ab hier ist es Bedienung: die Wahl bleibt stehen, bis der Dienst sie meldet. Ohne das
        // ueberschrieb der naechste Statuslauf (jede Sekunde) die Auswahl wieder.
        _qualityUserChoice = QualityBox.SelectedIndex >= 0;
        if (_qualityUserChoice) QualityHintValue.Text = PendingQualityHint();
    }

    private async void QualityApply_Click(object sender, RoutedEventArgs e)
        => await ApplyQualityAsync(geometryOnly: false);

    /// <summary>
    /// Eigener Knopf an den Geometrieschaltern. Bis hierher wirkte die Drehung nur ueber den
    /// Anwenden-Knopf im Qualitaetsblock darueber - wer die Kaestchen umlegte, wartete auf eine
    /// Wirkung, die ausblieb (gemeldet 2026-12-06, "hatten keine Funktion"). Dieser Knopf schreibt
    /// ausschliesslich -Flip/-Mirror; Groesse, Skalierung und Schaerfe behaelt das Skript aus der
    /// Registrierung, es wird also nichts anderes zurueckgesetzt.
    /// </summary>
    private async void TransformApply_Click(object sender, RoutedEventArgs e)
        => await ApplyQualityAsync(geometryOnly: true);

    private async Task ApplyQualityAsync(bool geometryOnly)
    {
        var cam = _cameras[_selected];
        var preset = (QualityBox.SelectedItem as ComboBoxItem)?.Tag as QualityPreset;

        if (geometryOnly)
        {
            // Gesperrte Schalter (Geometrie des Dienstes unbekannt) oder nichts verstellt: nichts zu tun.
            if (!_transformUserChoice || TransformArgs().Length == 0)
            {
                Log(Loc.T("Rep_TransformNothing"));
                return;
            }

            await ApplyQualityArgsAsync(cam, Loc.F("Lbl_TransformOnly", CurrentTransformFromUi().Describe()),
                TransformArgs());
            return;
        }

        // Ohne gewaehltes Profil laesst sich immer noch die Geometrie schreiben - sonst waere
        // "Drehung an" ein Knopf, der nichts tut, solange die Liste leer steht (und leer steht sie
        // genau dann, wenn der Dienst etwas faehrt, das zu keinem Profil passt).
        if (preset is null && !_transformUserChoice)
        {
            // Nicht stumm bleiben: "Anwenden" ohne gewaehltes Profil und ohne geaenderte Geometrie
            // hat nichts zu tun - das muss dastehen, sonst sieht es wie ein toter Knopf aus.
            Log(Loc.T("Rep_QualityNothing"));
            return;
        }

        var label = preset is null
            ? Loc.F("Lbl_TransformOnly", CurrentTransformFromUi().Describe())
            : Loc.T(preset.LabelKey);

        var args = new List<string>();
        if (preset is not null) args.AddRange(preset.Args);
        args.AddRange(TransformArgs());

        await ApplyQualityArgsAsync(cam, label, args.ToArray());
    }

    private async Task ApplyQualityArgsAsync(CameraEntry cam, string label, string[] args)
    {
        var script = QualityScriptPath();
        if (!File.Exists(script))
        {
            MessageBox.Show(this, Loc.F("Msg_QualityNoScript", script), Loc.T("Msg_QualityTitle"),
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        QualityApplyBtn.IsEnabled = false;
        TransformApplyBtn.IsEnabled = false;
        Log(Loc.F("Log_QualityApplying", cam.ServiceName, label));
        try
        {
            var (ok, code) = await Task.Run(() => RunQualityScript(script, cam.ServiceName, args));

            if (ok)
            {
                Log(Loc.F("Log_QualityApplied", cam.ServiceName, label));
                MessageBox.Show(this, Loc.F("Msg_QualityDone", cam.Label, cam.ServiceName, label),
                    Loc.T("Msg_QualityTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (code == 1223)
            {
                Log(Loc.T("Log_QualityDenied"));
                MessageBox.Show(this, Loc.T("Msg_QualityDenied"), Loc.T("Msg_QualityTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                Log(Loc.F("Log_QualityFailed", cam.ServiceName, code));
                MessageBox.Show(this, Loc.F("Msg_QualityFailed", cam.Label, cam.ServiceName, code, QualityLogPath()),
                    Loc.T("Msg_QualityTitle"), MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        finally { QualityApplyBtn.IsEnabled = true; TransformApplyBtn.IsEnabled = true; }
    }

    /// <summary>
    /// Ruft Set-LunaBridgeQuality.ps1 erhoeht auf und wartet auf das Ergebnis. Der Status des
    /// Kindprozesses ist ueber "runas" nicht auslesbar, deshalb schreibt das Skript seinen
    /// Exit-Code in quality.exit - die Datei wird hier vorher geloescht, damit kein alter Wert
    /// als Erfolg durchgeht.
    /// </summary>
    private static (bool Ok, int Code) RunQualityScript(string script, string service, string[] args)
    {
        try { File.Delete(QualityExitPath()); } catch { /* gibt es nicht: egal */ }

        var argv = new List<string>
        {
            "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", Quote(script),
            "-ServiceName", service,
        };
        argv.AddRange(args.Select(Quote));

        var psi = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = string.Join(' ', argv),
            UseShellExecute = true,          // fuer "runas" zwingend
            Verb = "runas",                  // ImagePath des Dienstes schreiben braucht Adminrechte
            WindowStyle = ProcessWindowStyle.Hidden,
        };

        try
        {
            using var p = Process.Start(psi);
            if (p is null) return (false, -1);
            p.WaitForExit(240_000);          // Dienst stoppen, schreiben, starten
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return (false, 1223);            // 1223 = UAC abgelehnt
        }

        var code = -1;
        try
        {
            if (File.Exists(QualityExitPath()))
                _ = int.TryParse(File.ReadAllText(QualityExitPath()).Trim(), out code);
        }
        catch { /* unlesbar: dann bleibt -1 */ }
        return (code == 0, code);
    }

    private static string Quote(string s) => s.Contains(' ') ? $"\"{s}\"" : s;

    /// <summary>Pfad des Deinstallations-Skripts aus "Apps &amp; Features" (null = nicht installiert,
    /// zum Beispiel ein Entwicklerbuild).</summary>
    private static string? InstalledUninstallerPath()
    {
        const string subKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\LunaBridge";
        foreach (var root in new[] { Microsoft.Win32.Registry.LocalMachine, Microsoft.Win32.Registry.CurrentUser })
        {
            try
            {
                using var sub = root.OpenSubKey(subKey);
                if (sub?.GetValue("UninstallString") is not string text || text.Length == 0) continue;
                // Der Eintrag lautet "powershell.exe ... -File "<Skript>" -Uninstall": es zaehlt das Skript.
                var match = System.Text.RegularExpressions.Regex.Match(text, "\"([^\"]+\\.ps1)\"");
                var file = match.Success ? match.Groups[1].Value : null;
                if (file is not null && File.Exists(file)) return file;
            }
            catch { /* Registry unlesbar: dann gilt "nicht installiert" */ }
        }
        return null;
    }

    /// <summary>
    /// Schreibt ein Warte-Skript: es blockiert, bis dieser Prozess beendet ist, und ruft dann den
    /// Installer (oder die Deinstallation) auf. Der Installer braucht eine EXE, die nicht mehr
    /// laeuft — ohne das Warten scheitert das Kopieren an der laufenden Oberflaeche.
    /// </summary>
    private static string WriteApplyScript(string dir, int pid, string script, bool startClient, bool uninstall)
    {
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, uninstall ? "deinstallieren.cmd" : "update-installieren.cmd");

        var arguments = uninstall ? " -Uninstall" : startClient ? " -StartClient" : "";
        var invoke = script.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase)
            ? $"powershell -NoProfile -ExecutionPolicy Bypass -File \"{script}\"{arguments}"
            : $"call \"{script}\"{arguments}";

        var text = new StringBuilder()
            .AppendLine("@echo off")
            .AppendLine(uninstall
                ? "title LunaBridge - Uninstall"
                : "title LunaBridge - installing update")
            .AppendLine("rem Waits until the running LunaBridge UI has exited.")
            .AppendLine(":warten")
            .AppendLine($"tasklist /FI \"PID eq {pid}\" /NH 2>nul | findstr /C:\"{pid}\" >nul")
            .AppendLine("if not errorlevel 1 (")
            .AppendLine("  timeout /t 1 /nobreak >nul")
            .AppendLine("  goto warten")
            .AppendLine(")")
            .AppendLine(invoke)
            .AppendLine("echo.")
            .AppendLine(uninstall
                ? "echo LunaBridge was removed."
                : "echo Done. LunaBridge was updated.")
            .AppendLine("pause >nul")
            .ToString();

        File.WriteAllText(path, text, Encoding.ASCII);
        return path;
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e) => LogBox.Clear();

    // ==================== Aufnahme (Kamera) ====================

    /// <summary>
    /// Aufnahme in der KAMERA starten - der Live-Strom laeuft dabei weiter (gemessen: die Kamera
    /// nimmt mit ihren eigenen Einstellungen auf und bedient die Vorschau/den Strom unveraendert).
    /// Der Knopf zeigt danach, was die Kamera meldet, nicht was wir geschickt haben.
    /// </summary>
    private async void RecordStart_Click(object sender, RoutedEventArgs e)
    {
        if (_recordBusy) return;
        _recordBusy = true;
        SetRecordButtons(enabled: false);
        try
        {
            await RunAsync(Loc.T("Act_RecordStart"), () => Client.StartRecordAsync(), r =>
            {
                ApplyCapture(r.Capture);
                // Eine angenommene Anweisung ist keine laufende Aufnahme: sagt die Kamera "laeuft
                // nicht", steht das im Log - sonst sucht man den Fehler in der Aufnahme selbst.
                if (r.Capture is { Capturing: false })
                    Log(Loc.F("Rep_RecordNotRunning", r.Capture.State ?? "?"));
            });
        }
        finally
        {
            _recordBusy = false;
            SetRecordButtons(enabled: true);
        }
    }

    /// <summary>Aufnahme stoppen; die Kamera nennt dabei die geschriebene Datei.</summary>
    private async void RecordStop_Click(object sender, RoutedEventArgs e)
    {
        if (_recordBusy) return;
        _recordBusy = true;
        SetRecordButtons(enabled: false);
        try
        {
            await RunAsync(Loc.T("Act_RecordStop"), () => Client.StopRecordAsync(), r => ApplyCapture(r.Capture));
        }
        finally
        {
            _recordBusy = false;
            SetRecordButtons(enabled: true);
        }
    }

    private void SetRecordButtons(bool enabled)
    {
        RecordStartBtn.IsEnabled = enabled;
        RecordStopBtn.IsEnabled = enabled;
    }

    /// <summary>
    /// Hardware-Telemetrie der Kamera in der Statuszeile: Akku, Speicherkarte, Temperatur.
    ///
    /// Gezeigt wird ausschliesslich, was die Kamera selbst gemeldet hat. Meldet sie nichts, steht
    /// "noch keine Meldung der Kamera" da - nie eine 0, denn "unbekannt" und "leer" sind zwei
    /// verschiedene Dinge. Ein Wert von 0 % Akku waere eine Behauptung, die die Kamera nicht
    /// aufgestellt hat.
    ///
    /// Bei schwachem Akku (&lt; 15 %), fast voller Karte (&lt; 5 % frei) oder hoher Kameratemperatur
    /// wird die Zeile farbig: das soll auffallen, ohne dass jemand die Zahlen liest.
    /// </summary>
    private void ApplyTelemetry(LunaTelemetryState? telemetry)
    {
        if (TelemetryValue is null) return;

        if (telemetry is null || telemetry.IsEmpty)
        {
            TelemetryValue.Text = Loc.T("Val_TelemetryUnknown");
            TelemetryValue.ClearValue(TextBlock.ForegroundProperty);
            return;
        }

        var parts = new List<string>();
        bool warn = false;

        if (telemetry.BatteryPercent is { } percent)
        {
            parts.Add(Loc.F("Val_Battery", percent));
            if (percent < 15)
            {
                warn = true;
                parts.Add(Loc.T("Val_BatteryLow"));
            }
        }
        if (telemetry.BatteryOnAdapter == true) parts.Add(Loc.T("Val_OnAdapter"));
        if (telemetry.BatteryTempC is { } batteryTemp) parts.Add(Loc.F("Val_BatteryTemp", batteryTemp));

        // Kartenzustand: "Pass" ist der Normalfall und braucht keine eigene Aussage; alles andere
        // heisst, dass so nicht aufgenommen werden kann.
        if (telemetry.SdState is { } sdState)
        {
            var cardText = sdState switch
            {
                "Pass" => null,
                "NoCard" => Loc.T("Val_CardMissing"),
                "NoSpace" => Loc.T("Val_CardFull"),
                "InvalidFormat" => Loc.T("Val_CardFormat"),
                "WpCard" => Loc.T("Val_CardWriteProtect"),
                "OtherError" => Loc.T("Val_CardError"),
                "Formatting" => Loc.T("Val_CardFormatting"),
                "Mounting" => Loc.T("Val_CardMounting"),
                "NoMount" => Loc.T("Val_CardNoMount"),
                _ => Loc.F("Val_CardOther", sdState),
            };
            if (cardText is not null)
            {
                parts.Add(cardText);
                warn = true;
            }
        }

        if (telemetry.SdFreeBytes is { } free && telemetry.SdTotalBytes is { } total && total > 0)
        {
            parts.Add(Loc.F("Val_SdFree", Bytes(free), Bytes(total)));
            if (free * 100 / total < 5)
            {
                warn = true;
                parts.Add(Loc.T("Val_SdNearlyFull"));
            }
        }
        else if (telemetry.SdFreeBytes is { } freeOnly)
        {
            parts.Add(Loc.F("Val_SdFreeOnly", Bytes(freeOnly)));
        }

        if (telemetry.SdRemainingSeconds is { } seconds) parts.Add(Loc.F("Val_SdRemaining", Duration(seconds)));

        if (telemetry.CamTempC is { } camTemp)
        {
            parts.Add(Loc.F("Val_CamTemp", camTemp));
            if (telemetry.CamTempState is "High" or "HighShutdown")
            {
                warn = true;
                parts.Add(Loc.T("Val_CamTempHigh"));
            }
        }

        TelemetryValue.Text = string.Join(" · ", parts);
        TelemetryValue.Foreground = warn ? WarnBrush : LampOff;
    }

    /// <summary>Byte-Zahl kurz und lesbar (1,2 GB statt 1288490188).</summary>
    private static string Bytes(long value)
    {
        string[] units = { "B", "kB", "MB", "GB", "TB" };
        double v = value;
        int u = 0;
        while (v >= 1024 && u < units.Length - 1) { v /= 1024; u++; }
        return string.Create(CultureInfo.InvariantCulture, $"{v:0.#} {units[u]}");
    }

    /// <summary>Restaufnahmezeit als <c>h:mm</c> bzw. <c>m:ss</c> - wie im Kamera-Display.</summary>
    private static string Duration(long seconds)
        => seconds >= 3600
            ? $"{seconds / 3600}:{seconds % 3600 / 60:00}"
            : $"{seconds / 60}:{seconds % 60:00}";

    /// <summary>
    /// Aufnahme-Anzeige aus der KAMERA-Meldung setzen (Ruecklesen, 8208-Meldung oder Status des
    /// Dienstes) - nie aus dem eigenen Wunsch. Lampe grau = keine Aufnahme.
    /// </summary>
    private void ApplyCapture(LunaCaptureState? capture)
    {
        // Der Zustand der Aufnahme kommt aus der Meldung der Kamera, nicht aus dem eigenen Wunsch.
        _capturing = capture?.Capturing == true;

        if (capture is null)
        {
            RecordLamp.Fill = LampOff;
            RecordStateText.Text = Loc.T("Val_RecordUnknown");
            return;
        }

        RecordLamp.Fill = capture.Capturing ? LampOn : LampOff;
        RecordStateText.Text = capture.Capturing
            ? Loc.F("Val_RecordRunning", capture.State ?? "?", capture.Seconds)
            : Loc.T("Val_RecordIdle");

        if (!string.IsNullOrWhiteSpace(capture.File))
            RecordFileText.Text = Loc.F("Log_RecordFile", capture.File);
    }

    /// <summary>
    /// Den Instant-Replay-Block zeigen und beschriften (Block C, Punkt 8). Ohne Puffer im Dienst
    /// (aelterer Dienst oder kein <c>--replay-seconds</c>) ist <paramref name="replay"/> null — dann
    /// bleibt der Block eingeklappt, statt einen Knopf zu zeigen, der nur absagen wuerde.
    /// </summary>
    private void ApplyReplay(LunaReplayState? replay)
    {
        if (replay is null)
        {
            ReplayPanel.Visibility = Visibility.Collapsed;
            return;
        }

        ReplayPanel.Visibility = Visibility.Visible;

        // Der Zusatz gehoert sichtbar dazu: ein Fehler des letzten Speicherns (z. B. "der Puffer ist
        // leer") oder der Pfad des zuletzt geschriebenen Clips. Sonst sieht die Zeile wie "alles gut"
        // aus, obwohl der letzte Versuch danebenging.
        var line = replay.Text;
        if (!string.IsNullOrWhiteSpace(replay.LastError))
            line += "  —  " + replay.LastError;
        else if (!string.IsNullOrWhiteSpace(replay.LastClip))
            line += "  —  " + Loc.F("Val_ReplayLastClip", System.IO.Path.GetFileName(replay.LastClip));

        ReplayStateText.Text = line;
    }

    // ==================== Deep Tracking (Kamera) ====================

    /// <summary>
    /// Deep Tracking in der Kamera starten - das Gegenstueck zu einem Tastendruck am Joystick.
    /// Die Kamera sucht das Motiv selbst und folgt ihm; sie meldet den Fortschritt ueber den
    /// 0x85-Strom. "Ok" der Steuerpipe heisst hier nichts - entscheidend ist <c>Track.Tracking</c>.
    /// </summary>
    private async void TrackStart_Click(object sender, RoutedEventArgs e)
    {
        if (_trackBusy) return;
        _trackBusy = true;
        SetTrackButtons(enabled: false);
        try
        {
            await RunAsync(Loc.T("Act_TrackStart"), () => Client.StartTrackAsync(), r =>
            {
                ApplyTrack(r.Track);
                if (r.Track is { Tracking: false })
                    Log(Loc.F("Rep_TrackNotRunning", r.Track.State ?? "?"));
            });
        }
        finally
        {
            _trackBusy = false;
            SetTrackButtons(enabled: true);
        }
    }

    private async void TrackStop_Click(object sender, RoutedEventArgs e)
    {
        if (_trackBusy) return;
        _trackBusy = true;
        SetTrackButtons(enabled: false);
        try
        {
            await RunAsync(Loc.T("Act_TrackStop"), () => Client.StopTrackAsync(), r => ApplyTrack(r.Track));
        }
        finally
        {
            _trackBusy = false;
            SetTrackButtons(enabled: true);
        }
    }

    private void SetTrackButtons(bool enabled)
    {
        TrackStartBtn.IsEnabled = enabled;
        TrackStopBtn.IsEnabled = enabled;
    }

    /// <summary>Tracking-Anzeige aus dem, was die Kamera wirklich sendet (0x85-Strom).</summary>
    private void ApplyTrack(LunaTrackState? track)
    {
        if (track is not { Tracking: true } t)
        {
            TrackLamp.Fill = LampOff;
            TrackStateText.Text = Loc.T("Val_TrackOff");

            // Der Kopf ist wieder frei: der Versatz-Regler hat nichts mehr zu tun.
            StopOffsetLoop();
            return;
        }

        TrackLamp.Fill = LampOn;
        TrackStateText.Text = Loc.F("Val_TrackOn", t.Text);

        // Solange das Tracking den Kopf fuehrt, haelt die Pendelfahrt an (sie wuerde gegen den
        // Regler der Kamera arbeiten), und der Versatz-Regler darf laufen.
        PausePatrolForTracking();
        StartOffsetLoop();
    }

    // ==================== Live-Vorschau ====================

    private void PreviewChk_Changed(object sender, RoutedEventArgs e)
    {
        if (PreviewChk.IsChecked == true) StartPreview();
        else StopPreview();
    }

    /// <summary>
    /// Vorschau starten: den vom Dienst veroeffentlichten Bildspeicher read-only oeffnen und in
    /// einem Hintergrund-Loop nach BGRA wandeln (der UI-Thread malt nur noch). Ohne Ring - Dienst
    /// zu alt oder noch nicht bereit - bleibt der Hinweis stehen; geraten wird nichts.
    /// </summary>
    private void StartPreview()
    {
        StopPreview();

        var ringName = _cameras[_selected].Status?.RingName;
        if (string.IsNullOrWhiteSpace(ringName))
        {
            PreviewHint.Text = Loc.T("Val_PreviewUnavailable");
            PreviewHint.Visibility = Visibility.Visible;
            Log(Loc.F("Log_PreviewNoRing", Loc.T("Val_PreviewUnavailable")));
            return;
        }

        FrameRing ring;
        try
        {
            ring = FrameRing.Open(ringName);
        }
        catch (Exception ex)
        {
            PreviewHint.Text = Loc.T("Val_PreviewUnavailable");
            PreviewHint.Visibility = Visibility.Visible;
            Log(Loc.F("Log_PreviewNoRing", ex.Message));
            return;
        }

        _previewRing = ring;
        _previewRingName = ringName;
        _previewW = ring.Width;
        _previewH = ring.Height;
        _previewStride = ring.Stride;
        _previewFrames = 0;

        var nv12 = new byte[ring.FrameBytes];
        var bgra = new byte[_previewW * _previewH * 4];
        var bitmap = new WriteableBitmap(_previewW, _previewH, 96, 96, PixelFormats.Bgra32, null);
        _previewNv12 = nv12;
        _previewBgra = bgra;
        _previewBitmap = bitmap;

        PreviewImage.Source = bitmap;
        PreviewHint.Text = Loc.T("Val_PreviewUnavailable");
        PreviewHint.Visibility = Visibility.Visible;   // bleibt, bis das erste Bild wirklich da ist
        TrackBox.Visibility = Visibility.Collapsed;

        var cts = new CancellationTokenSource();
        _previewCts = cts;
        int w = _previewW, h = _previewH, stride = _previewStride;

        Log(Loc.F("Log_PreviewStarted", ringName, w, h));

        _ = Task.Run(async () =>
        {
            long last = -1;
            bool rebuildBitmap = false;  // neue Bitmap auf dem UI-Thread anlegen und umschalten
            string? geometryLog = null;  // Groessenaenderung, auf dem UI-Thread ins Log
            try
            {
                while (!cts.IsCancellationRequested)
                {
                    // Nach einem Ringwechsel (Dienst neu gestartet) kann die Geometrie eine andere
                    // sein - und genau das passiert bei JEDEM Wechsel der Bildqualitaet: der neue
                    // Dienst findet den Ring vor (CreateOrOpen), behaelt das Objekt und schreibt
                    // nur die neue Groesse in den Kopf. Deshalb hier Puffer und Bitmap auf die
                    // neue Geometrie umbauen, statt mit der alten Stride weiterzurechnen: sonst
                    // wird das Bild schraeg verzerrt (Streifenmuster) und die Vorschau laeuft
                    // langsam, weil sie die viel groessere alte Flaeche konvertiert (gemessen
                    // 05.12.2026: 1080p -> 720p bei offener App: ~1,4 statt 30 Bilder/s).
                    //
                    // Der Kopf wird VOR dem Lesen aufgefrischt: beim Vergroessern passt das Bild
                    // nicht mehr in den vorhandenen Puffer, TryReadLatest liefert dann false - wer
                    // erst nach einem geglueckten Lesen vergleicht, merkt die Aenderung nie und
                    // bleibt auf dem alten Bild stehen.
                    if (ring.RefreshGeometry() && (ring.Width != w || ring.Height != h || ring.Stride != stride))
                    {
                        w = ring.Width; h = ring.Height; stride = ring.Stride;
                        nv12 = new byte[ring.FrameBytes];
                        bgra = new byte[w * h * 4];
                        _previewW = w; _previewH = h; _previewStride = stride;
                        _previewNv12 = nv12; _previewBgra = bgra;
                        // Die Bitmap gehoert dem UI-Thread - sie wird dort unten angelegt und
                        // umgeschaltet. Hier im Vorschau-Thread eine WriteableBitmap zu bauen und
                        // dem Image zuzuweisen laesst die Vorschau sterben ("Objekt ist im Besitz
                        // eines anderen Threads", im Feld passiert beim Wechsel auf 1080p).
                        rebuildBitmap = true;
                        geometryLog = $"Preview: ring geometry changed to {w}x{h} - preview rebuilt.";
                        last = -1;
                        // Weiter zum naechsten Durchlauf: der liest mit den neuen Puffern.
                    }

                    if (!ring.TryReadLatest(nv12, out _, out var seq) || seq == last)
                    {
                        await Task.Delay(8, cts.Token).ConfigureAwait(false);
                        continue;
                    }

                    last = seq;

                    var original = _lookSampleRequested && _colorCamera?.Status?.StudioColorActive != true
                        ? LookThumbnail.Capture(nv12, w, h, stride, false) : null;
                    ApplyStudioColor(nv12, w, h, stride);
                    Nv12.ToBgra32(nv12, w, h, stride, bgra);
                    DrawStudioMonitor(nv12, w, h, stride, bgra);

                    // Der WriteableBitmap gehoert dem UI-Thread. Das await haelt den Loop an, bis er
                    // das Bild uebernommen hat - deshalb genuegt ein Puffer, und die Vorschau kann
                    // dem Strom nicht davonlaufen (sie zeigt notfalls das naechste Bild, nie ein
                    // zerrissenes).
                    await Dispatcher.InvokeAsync(() =>
                    {
                        // Nach einer Groessenaenderung erst jetzt auf die neue Bitmap umschalten:
                        // bis hierhin stand das letzte alte Bild, statt eines schwarzen Kastens.
                        // Angelegt wird sie hier, weil eine WriteableBitmap dem Thread gehoert,
                        // der sie erzeugt - und sie danach dem Image zugewiesen wird.
                        if (rebuildBitmap)
                        {
                            bitmap = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
                            _previewBitmap = bitmap;
                            PreviewImage.Source = bitmap;
                            TrackBox.Visibility = Visibility.Collapsed;
                            rebuildBitmap = false;
                        }
                        if (original != null && _lookSampleRequested && _previewCts == cts)
                        {
                            _lookSample = original;
                            _lookSampleRequested = false;
                        }
                        bitmap.WritePixels(new Int32Rect(0, 0, w, h), bgra, w * 4, 0);
                        PreviewHint.Visibility = Visibility.Collapsed;
                        _previewFrames++;
                        DrawTrackBox();
                        if (geometryLog != null) { Log(geometryLog); geometryLog = null; }
                    }, DispatcherPriority.Render, cts.Token).Task.ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _ = Dispatcher.InvokeAsync(() => Log(Loc.F("Log_PreviewStopped", ex.Message)));
            }
            finally
            {
                // Den Ring gibt der Loop frei: er haelt ihn noch, waehrend er auf den UI-Thread wartet.
                // Eine Groessenaenderung wird oben im Loop umgebaut - die Vorschau laeuft weiter,
                // sie wird dafuer nicht mehr angehalten und neu gestartet.
                ring.Dispose();
            }
        });
    }

    /// <summary>Vorschau anhalten. Den Ring gibt der Loop frei, sobald er wirklich steht.</summary>
    private void StopPreview()
    {
        var cts = _previewCts;
        _previewCts = null;
        if (cts is not null)
        {
            try { cts.Cancel(); } catch { /* schon entsorgt */ }
            cts.Dispose();
        }

        _previewRing = null;
        _previewRingName = null;
        _previewBitmap = null;
        _lookSample = null;
        _previewNv12 = null;
        _previewBgra = null;

        PreviewImage.Source = null;
        TrackBox.Visibility = Visibility.Collapsed;
        PreviewHint.Text = Loc.T("Val_PreviewUnavailable");
        PreviewHint.Visibility = Visibility.Visible;
        _previewFrames = 0;
    }

    /// <summary>
    /// Das Tracking-Rechteck auf das Bild legen. Die Kamera liefert es in Anteilen der Bildbreite
    /// (0..1); das Bild wird aber "Uniform" eingepasst, also mit ungleichen Raendern. Ohne diese
    /// Rechnung sitzt der Rahmen neben dem Motiv, sobald das Fenster nicht im Bildseitenverhaeltnis ist.
    /// </summary>
    private void DrawTrackBox()
    {
        if (_cameras[_selected].Status?.Track is not { Tracking: true, HasBox: true } t)
        {
            TrackBox.Visibility = Visibility.Collapsed;
            return;
        }

        double cw = PreviewOverlay.ActualWidth, ch = PreviewOverlay.ActualHeight;
        if (cw <= 1 || ch <= 1 || _previewW <= 0 || _previewH <= 0)
        {
            TrackBox.Visibility = Visibility.Collapsed;
            return;
        }

        double scale = Math.Min(cw / _previewW, ch / _previewH);
        double drawW = _previewW * scale, drawH = _previewH * scale;
        double offsetX = (cw - drawW) / 2, offsetY = (ch - drawH) / 2;

        TrackBox.Width = Math.Max(1, t.W!.Value * drawW);
        TrackBox.Height = Math.Max(1, t.H!.Value * drawH);
        Canvas.SetLeft(TrackBox, offsetX + t.X!.Value * drawW);
        Canvas.SetTop(TrackBox, offsetY + t.Y!.Value * drawH);
        TrackBox.Visibility = Visibility.Visible;
    }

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
        StopPreview();   // der Vorschau-Loop darf den Prozess nicht am Leben halten
        StopPatrolWork();   // Pendelfahrt und Versatz-Regler enden mit dem Fenster
        StopLocalControl();   // der Steuer-Endpoint haengt am Fenster und endet mit ihm
        // Der Dienst laeuft bewusst weiter: OBS liest den Ring ueber den DirectShow-Filter,
        // das Schliessen des Steuerfensters darf den Stream nicht abreissen.
        if (_service is { HasExited: false })
            Log(Loc.T("Log_WindowClosed"));

        // Beide Kanaele schliessen, nicht nur den der gewaehlten Kamera.
        foreach (var cam in _cameras)
            await cam.Client.DisposeAsync();
    }
}
