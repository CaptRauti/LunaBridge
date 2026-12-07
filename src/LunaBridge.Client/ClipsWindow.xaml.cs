using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Protocol;
using Microsoft.Win32;

namespace LunaBridge.Client;

/// <summary>
/// Die Aufnahmen auf der Kamera-Speicherkarte (Block B, Punkt 6): ansehen und auf den Rechner holen.
/// <para>
/// Die Liste holt der <b>Dienst</b> in seiner laufenden Sitzung — eine zweite Steuerverbindung
/// wuerde die Kamera dafuer die Live-Sitzung verwerfen (gemessen am 06.12.2026). Nur der Download
/// selbst geht direkt zur Kamera, ueber ihren Dateidienst per HTTP. Auf der Karte wird nichts
/// geaendert: es gibt hier kein Loeschen und kein Ueberschreiben, heruntergeladen wird nur.
/// </para>
/// </summary>
public partial class ClipsWindow : Window
{
    // Der Dateidienst der Kamera laeuft ueber die direkte WLAN-Strecke; keine Zeitbegrenzung, dafuer
    // bricht der Nutzer ueber den Abbrechen-Knopf ab (und eine .part bleibt als Beweis liegen).
    private static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };

    private readonly LunaControlClient _client;
    private readonly ObservableCollection<ClipRow> _rows = new();
    private CancellationTokenSource? _download;
    private string? _lastSaved;

    public ClipsWindow(LunaControlClient client)
    {
        InitializeComponent();
        _client = client;
        ClipList.ItemsSource = _rows;
        FolderBox.Text = DefaultFolder();
        Loaded += async (_, _) => await RefreshAsync();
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

    /// <summary>Videos-Ordner des Benutzers; gibt es ihn nicht, das Benutzerprofil.</summary>
    private static string DefaultFolder()
    {
        var videos = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
        return Directory.Exists(videos) ? videos : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await RefreshAsync();

    /// <summary>
    /// Holt die Liste ueber den Dienst. Ein leeres Ergebnis wird als solches benannt — "keine
    /// Aufnahmen" und "kein Dienst" sind verschiedene Lagen, auch wenn beide eine leere Liste zeigen.
    /// </summary>
    private async Task RefreshAsync()
    {
        if (_download is not null) return;                       // waehrend eines Downloads nicht dazwischenfunken
        SetButtons(busy: true);
        StatusText.Text = Loc.T("Clips_StatusLoading");
        try
        {
            if (!_client.IsConnected && !await _client.ConnectAsync(TimeSpan.FromSeconds(3)))
            {
                _rows.Clear();
                StatusText.Text = Loc.T("Clips_NoService");
                return;
            }

            var reply = await _client.ListClipsAsync();
            if (reply is null || !reply.Ok)
            {
                _rows.Clear();
                StatusText.Text = reply?.Error ?? Loc.T("Clips_NoService");
                return;
            }

            _rows.Clear();
            foreach (var recording in reply.Clips ?? Array.Empty<LunaClipFiles.LunaRecording>())
                _rows.Add(new ClipRow(recording));

            StatusText.Text = _rows.Count == 0
                ? Loc.T("Clips_StatusEmpty")
                : Loc.F("Clips_StatusLoaded", reply.Detail ?? _rows.Count.ToString());

            _ = FillSizesAsync();                                // Groessen erst nach dem Anzeigen nachreichen
        }
        finally
        {
            SetButtons(busy: false);
        }
    }

    /// <summary>
    /// Groesse je Datei per HTTP-Kopf. Bewusst nachtraeglich: die Liste soll sofort stehen, und eine
    /// Kamera, die keine Laenge nennt, haelt den Rest nicht auf. Ohne Antwort bleibt "unbekannt".
    /// </summary>
    private async Task FillSizesAsync()
    {
        var rows = _rows.ToArray();
        using var gate = new SemaphoreSlim(6);                   // die Kamera ist kein Webserver
        var work = rows.Select(async row =>
        {
            await gate.WaitAsync();
            try
            {
                var size = await LunaClipDownload.TryGetSizeAsync(Http, row.Recording.Uri);
                row.SizeText = size is null ? Loc.T("Clips_SizeUnknown") : LunaClipFiles.FormatSize(size);
            }
            finally
            {
                gate.Release();
            }
        });
        await Task.WhenAll(work);
    }

    private async void DownloadPicked_Click(object sender, RoutedEventArgs e)
    {
        var picked = ClipList.SelectedItems.Cast<ClipRow>().ToList();
        if (picked.Count == 0)
        {
            // Keine Auswahl ist kein Fehler: gefragt war "Auswahl", gemeint ist sonst alles.
            await DownloadAsync(_rows.ToList());
            return;
        }
        await DownloadAsync(picked);
    }

    private async void DownloadAll_Click(object sender, RoutedEventArgs e)
        => await DownloadAsync(_rows.ToList());

    /// <summary>
    /// Holt die Aufnahmen nacheinander (nicht parallel: die Kamera soll streamen koennen, waehrend
    /// gespeichert wird). Jede Datei wird einzeln gemeldet, damit ein Fehlschlag mitten in der Liste
    /// nicht als Erfolg durchgeht.
    /// </summary>
    private async Task DownloadAsync(IReadOnlyList<ClipRow> rows)
    {
        if (_download is not null) return;

        var folder = (FolderBox.Text ?? string.Empty).Trim();
        if (folder.Length == 0 || !Directory.Exists(folder))
        {
            StatusText.Text = Loc.T("Clips_NoFolder");
            return;
        }
        if (rows.Count == 0)
        {
            StatusText.Text = Loc.T("Clips_StatusEmpty");
            return;
        }

        _download = new CancellationTokenSource();
        SetButtons(busy: true, downloading: true);
        var saved = 0;
        var failed = 0;
        try
        {
            for (var i = 0; i < rows.Count; i++)
            {
                if (_download.IsCancellationRequested) break;
                var row = rows[i];
                Progress.Value = 0;
                StatusText.Text = Loc.F("Clips_Downloading", row.NameText, $"{i + 1}/{rows.Count}");

                var progress = new Progress<double>(fraction => Progress.Value = fraction < 0 ? 0 : fraction * 100);
                var result = await LunaClipDownload.DownloadAsync(
                    Http, row.Recording, folder, progress: progress, ct: _download.Token);

                if (result.Ok)
                {
                    saved++;
                    _lastSaved = result.Path;
                    StatusText.Text = Loc.F("Clips_Downloaded", result.Path!);
                }
                else
                {
                    failed++;
                    StatusText.Text = Loc.F("Clips_DownloadFailed", row.NameText, result.Error ?? string.Empty);
                }
            }

            var cancelled = _download.IsCancellationRequested;
            Progress.Value = cancelled ? 0 : 100;
            StatusText.Text = cancelled
                ? Loc.T("Clips_DownloadCancelled")
                : Loc.F("Clips_DownloadSummary", saved, rows.Count, folder) +
                  (failed > 0 ? "  " + Loc.F("Clips_DownloadSomeFailed", failed) : string.Empty);
        }
        finally
        {
            _download.Dispose();
            _download = null;
            SetButtons(busy: false);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => _download?.Cancel();

    private void PickFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = Loc.T("Clips_Folder") };
        var current = (FolderBox.Text ?? string.Empty).Trim();
        if (Directory.Exists(current)) dialog.InitialDirectory = current;
        if (dialog.ShowDialog(this) == true) FolderBox.Text = dialog.FolderName;
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        var folder = (FolderBox.Text ?? string.Empty).Trim();
        var target = _lastSaved is not null && File.Exists(_lastSaved)
            ? Path.GetDirectoryName(_lastSaved)!
            : folder;
        if (!Directory.Exists(target))
        {
            StatusText.Text = Loc.T("Clips_NoFolder");
            return;
        }
        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is IOException or Win32Exception)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void SetButtons(bool busy, bool downloading = false)
    {
        RefreshBtn.IsEnabled = !busy;
        DownloadAllBtn.IsEnabled = !busy;
        DownloadPickedBtn.IsEnabled = !busy;
        OpenFolderBtn.IsEnabled = !busy;
        CancelBtn.IsEnabled = busy && downloading;
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) Close();
    }

    /// <summary>
    /// Eine Zeile der Liste. <see cref="SizeText"/> aendert sich noch, wenn der HTTP-Kopf antwortet —
    /// dafuer braucht die Bindung eine Meldung, sonst bliebe "…" stehen.
    /// </summary>
    private sealed class ClipRow : INotifyPropertyChanged
    {
        private string _sizeText;

        public ClipRow(LunaClipFiles.LunaRecording recording)
        {
            Recording = recording;
            _sizeText = Loc.T("Clips_SizePending");
        }

        public LunaClipFiles.LunaRecording Recording { get; }

        public string NameText => Recording.Name;

        /// <summary>
        /// Aufnahmezeitpunkt. Steht dabei, wenn er aus dem Dateinamen der Kamera stammt — dann ist er
        /// echt, aber nicht von der Kamera selbst gemeldet (die tat das am 06.12.2026 nicht).
        /// </summary>
        public string DateText => Recording.Created is null
            ? Loc.T("Clips_DateUnknown")
            : Recording.CreatedFromName
                ? Loc.F("Clips_DateFromName", Recording.Created.Value.ToString("dd.MM.yyyy HH:mm:ss"))
                : Recording.Created.Value.ToString("dd.MM.yyyy HH:mm:ss");

        public string DurationText => LunaClipFiles.FormatDuration(Recording.Duration);

        public string SizeText
        {
            get => _sizeText;
            set
            {
                if (_sizeText == value) return;
                _sizeText = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SizeText)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
