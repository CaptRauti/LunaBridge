using System.Diagnostics;
using System.IO;
using System.Windows;
using LunaBridge.Client.Localization;

namespace LunaBridge.Client;

/// <summary>
/// Hilfe-Fenster: die Kurzanleitung fuer den Alltag — direkt neben dem Programm, ohne Browser
/// und ohne Netzzugang. Die ausfuehrliche Fassung liegt als PDF daneben (im Archiv
/// <c>Bedienungsanleitung.pdf</c> bzw. <c>User-Manual.pdf</c>, im Paket unter <c>client\help</c>);
/// die Knopfzeile unten oeffnet sie oder zeigt wenigstens den Ordner.
///
/// Warum kein WebView/Browser: im Kamera-WLAN gibt es kein Internet, und ein Hilfetext, der
/// dann nicht aufgeht, hilft nicht. Deshalb reine WPF-Texte aus dem Sprachwörterbuch plus die
/// mitgelieferte PDF.
/// </summary>
public partial class HelpWindow : Window
{
    /// <summary>Dateinamen der Handbuecher, wie sie im Paket liegen (build-release.ps1).
    /// Deutsch und Englisch behalten ihre gewachsenen Namen; jede weitere Sprache liegt als
    /// <c>User-Manual.&lt;code&gt;.pdf</c> daneben. Fehlt das Handbuch der eingestellten Sprache,
    /// greift Englisch — ein Handbuch in einer fremden Sprache ist besser als gar keins.</summary>
    private static readonly string[] ManualDe = { "Bedienungsanleitung.pdf", "User-Manual.pdf" };
    private static readonly string[] ManualEn = { "User-Manual.pdf", "Bedienungsanleitung.pdf" };

    private static string[] ManualNames()
    {
        var code = Loc.Normalize(Loc.Current);
        if (code == "de") return ManualDe;
        if (code == "en") return ManualEn;
        return new[] { $"User-Manual.{code}.pdf", "User-Manual.pdf", "Bedienungsanleitung.pdf" };
    }

    private string? _pdf;

    public HelpWindow()
    {
        InitializeComponent();
        _pdf = FindManual();

        PdfPathText.Text = _pdf ?? "";
        // Kein PDF gefunden (z. B. Entwicklungs-Build ohne Packaging) -> ehrlich sagen,
        // statt einen Knopf anzubieten, der nichts tut.
        OpenPdfBtn.IsEnabled = _pdf is not null;
        PdfMissingText.Visibility = _pdf is null ? Visibility.Visible : Visibility.Collapsed;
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

    /// <summary>
    /// Sucht das Handbuch an den Stellen, an denen es liegen kann: neben dem Programm
    /// (<c>help\</c>), direkt in dessen Ordner (Entwicklungs-Build) und einen Schritt darueber
    /// (Archivwurzel, falls jemand den Client-Ordner einzeln kopiert hat).
    /// </summary>
    private static string? FindManual()
    {
        var names = ManualNames();
        var roots = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "help"),
            AppContext.BaseDirectory,
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..")),
        };

        foreach (var name in names)
        {
            foreach (var root in roots)
            {
                var candidate = Path.Combine(root, name);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }

    private void OpenPdf_Click(object sender, RoutedEventArgs e)
    {
        if (_pdf is null) return;
        try
        {
            Process.Start(new ProcessStartInfo(_pdf) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Loc.T("App_Title"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        // Ordner, in dem das Handbuch liegt — ohne PDF der Programmordner, damit man die
        // Logs/Einstellungen trotzdem findet.
        var folder = _pdf is not null ? Path.GetDirectoryName(_pdf) : AppContext.BaseDirectory;
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{folder}\"") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Loc.T("App_Title"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void ExportLogs_Click(object sender, RoutedEventArgs e)
    {
        // Denselben Weg wie im Hauptfenster (eine Umsetzung, zwei Zugänge).
        if (Owner is MainWindow main) main.ExportLogsFromHelp();
    }
}
