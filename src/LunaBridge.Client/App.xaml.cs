using System.Windows;
using LunaBridge.Client.Localization;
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
        // und deren Language ist "en".
        Loc.Apply(SettingsStore.Load().Language);

        base.OnStartup(e);

        new MainWindow().Show();
    }
}

