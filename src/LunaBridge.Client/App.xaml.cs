using System.Windows;
using LunaBridge.Client.Localization;
using LunaBridge.Client.Theming;
using LunaBridge.Core.Config;

namespace LunaBridge.Client;

/// <summary>
/// Anwendungseinstieg.
///
/// Die Sprache wird gesetzt, <b>bevor</b> das erste Fenster entsteht: alle Fenster beziehen ihre
/// Texte per <c>DynamicResource</c> aus den gemischten Sprachressourcen, und ein Fenster, das
/// frueher geladen wird, haette noch die Schluesselnamen als Text. Deshalb kein
/// <c>StartupUri</c> in App.xaml — das Fenster wird hier von Hand geoeffnet.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Fehlt settings.json (frische Installation), liefert der Speicher die Vorgaben —
        // deren Language ist "en".
        var settings = SettingsStore.Load();
        Loc.Apply(settings.Language);
        // Farbwelt ebenfalls vor dem ersten Fenster: sonst blitzt beim Start das Standard-Weiss auf.
        Theme.Apply(settings.Layout, settings.Theme);

        base.OnStartup(e);

        new MainWindow().Show();
    }
}

