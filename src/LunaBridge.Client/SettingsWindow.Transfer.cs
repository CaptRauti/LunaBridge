using System.IO;
using System.Windows;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using Microsoft.Win32;

namespace LunaBridge.Client;

public partial class SettingsWindow
{
    private PortablePreferences? _pendingPreferences;
    private const string Filter = "LunaBridge (*.json)|*.json";
    private static string TransferText(string de, string en) => Loc.Current == "de" ? de : en;
    private static string BackupFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LunaBridge", "Backups");

    private PortablePreferences Draft() => (_pendingPreferences ?? PortablePreferences.Capture(Settings)) with
    {
        Language = (LanguageCombo.SelectedItem as LanguageOption)?.Code ?? Settings.Language
    };

    private void ExportPreferences_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = Filter, FileName = "LunaBridge-UI.json", DefaultExt = ".json" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            // Never replace a live settings file or an existing backup.
            Draft().Write(dialog.FileName);
            Log(TransferText("Export abgeschlossen.", "Export complete."));
        }
        catch (Exception)
        {
            TransferError("Export fehlgeschlagen. Bitte neuen Dateinamen verwenden.",
                "Export failed. Please choose a new file name.");
        }
    }

    private void ImportPreferences_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = Filter };
        if (Directory.Exists(BackupFolder)) dialog.InitialDirectory = BackupFolder;
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var next = PortablePreferences.Read(dialog.FileName);
            var current = Draft();
            var preview = $"{Loc.T("Set_LanguageGroup")}: {current.Language} → {next.Language}\n" +
                $"{TransferText("Design", "Theme")}: {current.Theme} → {next.Theme}\n" +
                $"{Loc.T("Lb_Layout")}: {current.Layout} → {next.Layout}\n\n" +
                TransferText("Zum Speichern vormerken? Backup in: ", "Stage for saving? Backup in: ") + BackupFolder;
            if (MessageBox.Show(this, preview, "LunaBridge · Import", MessageBoxButton.OKCancel,
                MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.OK) return;
            LanguageCombo.SelectedItem = Loc.Languages.Single(l => l.Code == next.Language);
            _pendingPreferences = next;
            TransferStatus.Text = TransferText("Vorgemerkt: ", "Pending: ") + $"{next.Theme} · {next.Layout}";
        }
        catch (Exception)
        {
            TransferError("Datei ungueltig oder nicht lesbar.", "Invalid or unreadable preferences file.");
        }
    }

    private bool CommitPreferences()
    {
        if (_pendingPreferences is null) return true;
        try
        {
            Directory.CreateDirectory(BackupFolder);
            var name = $"UI-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.json";
            Draft().ApplyWithBackup(Settings, Path.Combine(BackupFolder, name));
            return true;
        }
        catch (Exception)
        {
            TransferError("Backup fehlgeschlagen. Import nicht angewendet.", "Backup failed. Import not applied.");
            return false;
        }
    }

    private void TransferError(string de, string en) => MessageBox.Show(this, TransferText(de, en),
        Loc.T("Set_Title"), MessageBoxButton.OK, MessageBoxImage.Warning);
}
