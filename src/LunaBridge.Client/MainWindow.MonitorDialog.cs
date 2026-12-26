using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LunaBridge.Client.Localization;
using LunaBridge.Client.Theming;
using LunaBridge.Core.Video;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private static string MonitorText(string de, string en) => Loc.Current == "de" ? de : en;

    private void OpenStudioMonitor(object sender, RoutedEventArgs e)
    {
        var camera = _selected;
        var profile = _monitor;
        var panel = new StackPanel { Margin = new Thickness(18), Width = 340 };
        var dialog = new Window
        {
            Owner = this, Title = MonitorText("Vorschauhilfen", "Preview aids"), Content = panel,
            ShowInTaskbar = false, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            SizeToContent = SizeToContent.WidthAndHeight, ResizeMode = ResizeMode.NoResize
        };
        dialog.SetResourceReference(BackgroundProperty, "Brush_Window");
        dialog.SourceInitialized += (_, _) => TitleBar.Apply(dialog, Theme.IsDark);
        ComboBox Choice(string title, string[] items, int index)
        {
            var combo = new ComboBox { ItemsSource = items, SelectedIndex = index };
            panel.Children.Add(new TextBlock { Text = title, Margin = new Thickness(0, 8, 0, 4) });
            panel.Children.Add(combo);
            return combo;
        }
        var zebra = Choice(MonitorText("Zebra ab", "Zebra threshold"),
            Enumerable.Range(50, 51).Select(i => $"{i} IRE").ToArray(), profile.ZebraIre - 50);
        var color = Choice(MonitorText("Peaking-Farbe", "Peaking color"),
            [MonitorText("Gruen", "Green"), MonitorText("Rot", "Red"), MonitorText("Blau", "Blue"), MonitorText("Gelb", "Yellow")], (int)profile.Color);
        var sensitivity = Choice(MonitorText("Peaking-Empfindlichkeit", "Peaking sensitivity"),
            [MonitorText("Niedrig", "Low"), "Normal", MonitorText("Hoch", "High")], profile.Sensitivity);
        var loupe = Choice(MonitorText("Fokuslupe", "Focus loupe"), [MonitorText("Aus", "Off"), "2x", "4x"], profile.Loupe / 2);
        var help = MonitorText(
            "Doppelklick: Vollbild / Esc zum Beenden. Strg + Mausrad: Kamera-Zoom (alle Ausgaben). Die Lupe folgt der Maus.",
            "Double-click: full screen / Esc to exit. Ctrl + wheel: camera zoom (all outputs). The loupe follows the pointer.");
        panel.Children.Add(new TextBlock { Text = help, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 14, 0, 14) });
        var apply = new Button { Content = MonitorText("Uebernehmen", "Apply"), IsDefault = true };
        apply.Click += (_, _) => dialog.DialogResult = true;
        panel.Children.Add(apply);
        dialog.KeyDown += (_, key) => { if (key.Key == Key.Escape) dialog.Close(); };
        if (dialog.ShowDialog() != true || camera != _selected) return;
        _monitor = profile with { ZebraIre = zebra.SelectedIndex + 50, Color = (PeakColor)color.SelectedIndex,
            Sensitivity = sensitivity.SelectedIndex, Loupe = loupe.SelectedIndex * 2 };
        MonitorChanged(sender, e);
    }
}
