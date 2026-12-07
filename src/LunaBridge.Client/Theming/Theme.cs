using System.Windows;
using Microsoft.Win32;

namespace LunaBridge.Client.Theming;

/// <summary>
/// Farbwelt der Oberflaeche: hell, dunkel oder wie Windows.
/// </summary>
/// <remarks>
/// Gebaut wie <see cref="Localization.Loc"/>: die Werte liegen in ResourceDictionaries
/// (<c>Themes/Tokens.&lt;Oberflaeche&gt;.Light.xaml</c> bzw. <c>…Dark.xaml</c>), die in die
/// <see cref="Application.Resources"/> gemischt werden. Ein Wechsel ist damit ein reiner
/// Wörterbuchtausch — alles, was per <c>DynamicResource</c> gebunden ist, zieht sofort nach,
/// ohne Fenster neu zu bauen oder die GUI neu zu starten.
///
/// Jede der drei Oberflaechen hat eine eigene Farbwelt (Assistent warm, Cockpit Teal, Studio
/// Indigo); zusammen mit hell/dunkel sind das sechs Wertesaetze. Die Schluesselnamen sind in allen
/// sechs gleich, deshalb braucht <c>Controls.xaml</c> keine zweite Fassung.
/// </remarks>
public static class Theme
{
    /// <summary>Vorgabe einer frischen Installation: der Systemeinstellung folgen.</summary>
    public const string Default = "system";

    private static readonly string[] Supported = { "system", "light", "dark" };

    /// <summary>Oberflaechen mit eigener Farbwelt; ohne Eintrag gilt <see cref="DefaultSurface"/>.</summary>
    private static readonly string[] Surfaces = { "assistant", "cockpit", "studio" };

    /// <summary>Ohne eigene Angabe wird die Farbwelt des Assistenten benutzt.</summary>
    public const string DefaultSurface = "assistant";

    /// <summary>Auswahl fuer die Einstellungen; der Text kommt aus dem Sprachwörterbuch.</summary>
    public static IReadOnlyList<ThemeOption> Modes { get; } = new[]
    {
        new ThemeOption("system", "Theme_System"),
        new ThemeOption("light", "Theme_Light"),
        new ThemeOption("dark", "Theme_Dark"),
    };

    /// <summary>Gewaehlter Modus ("system", "light", "dark").</summary>
    public static string Current { get; private set; } = Default;

    /// <summary>Oberflaeche, deren Farbwelt gerade gilt.</summary>
    public static string Surface { get; private set; } = DefaultSurface;

    /// <summary>Was gerade tatsaechlich zu sehen ist (bei "system" aus Windows abgeleitet).</summary>
    public static bool IsDark { get; private set; }

    private static ResourceDictionary? _tokens;
    private static ResourceDictionary? _controls;

    /// <summary>
    /// Akzeptiert "dark", "Dark", "dunkel" usw. und faellt bei Unbekanntem auf
    /// <see cref="Default"/> zurueck — eine kaputte Einstellung darf die GUI nie aufhalten.
    /// </summary>
    public static string Normalize(string? mode)
    {
        if (string.IsNullOrWhiteSpace(mode)) return Default;
        var head = mode.Trim().ToLowerInvariant();
        return head switch
        {
            "hell" => "light",
            "dunkel" => "dark",
            "auto" => "system",
            _ => Array.IndexOf(Supported, head) >= 0 ? head : Default,
        };
    }

    /// <summary>
    /// Akzeptiert "assistant", "Assistent", "cockpit", "studio" usw. und faellt bei Unbekanntem
    /// auf <see cref="DefaultSurface"/> zurueck — eine kaputte Einstellung darf die GUI nie aufhalten.
    /// </summary>
    public static string NormalizeSurface(string? surface)
    {
        if (string.IsNullOrWhiteSpace(surface)) return DefaultSurface;
        var head = surface.Trim().ToLowerInvariant();
        return head switch
        {
            "assistent" => "assistant",
            _ => Array.IndexOf(Surfaces, head) >= 0 ? head : DefaultSurface,
        };
    }

    /// <summary>Fragt Windows, ob Anwendungen dunkel dargestellt werden sollen.</summary>
    public static bool WindowsPrefersDark()
    {
        try
        {
            var value = Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme", 1);
            return value is int light && light == 0;
        }
        catch
        {
            // Kein Zugriff (Richtlinie, fremdes Profil) ist kein Grund fuer ein dunkles Fenster.
            return false;
        }
    }

    /// <summary>
    /// Mischt die Farbwerte der Oberflaeche und die Stile in die Anwendungsressourcen.
    /// <paramref name="surface"/> waehlt die Farbwelt (assistent/cockpit/studio).
    /// </summary>
    public static void Apply(string? surface, string? mode)
    {
        Current = Normalize(mode);
        Surface = NormalizeSurface(surface);
        IsDark = Current == "dark" || (Current == "system" && WindowsPrefersDark());

        var app = Application.Current;
        if (app is null) return;

        var merged = app.Resources.MergedDictionaries;

        // Die Stile werden nur einmal gemischt; sie greifen per DynamicResource auf die Werte zu.
        if (_controls is null)
        {
            _controls = new ResourceDictionary
            {
                Source = new Uri("/LunaBridge.Client;component/Themes/Controls.xaml", UriKind.Relative),
            };
            merged.Add(_controls);
        }

        var tokens = new ResourceDictionary
        {
            Source = new Uri(
                $"/LunaBridge.Client;component/Themes/Tokens.{Surface switch { "cockpit" => "Cockpit", "studio" => "Studio", _ => "Assistant" }}.{(IsDark ? "Dark" : "Light")}.xaml",
                UriKind.Relative),
        };

        if (_tokens is not null) merged.Remove(_tokens);
        // Vorne einfuegen: die Werte haben Vorrang vor allem, was sonst noch gemischt ist.
        merged.Insert(0, tokens);
        _tokens = tokens;

        // Die Titelleiste zeichnet Windows, nicht WPF: sie zieht beim Wörterbuchtausch nicht mit.
        // Jedes offene Fenster braucht sie neu — auch die Unterfenster (Aufnahmen, Einstellungen,
        // Hilfe), die sonst im dunklen Design einen hellen Streifen behalten.
        foreach (Window window in app.Windows)
        {
            TitleBar.Apply(window, IsDark);
        }
    }

    /// <summary>Der jeweils andere Modus — fuer den Umschalter im Kopf des Fensters.</summary>
    public static string Toggle() => IsDark ? "light" : "dark";
}

/// <summary>Ein Eintrag der Designauswahl; <see cref="LabelKey"/> zeigt in das Sprachwörterbuch.</summary>
public sealed record ThemeOption(string Code, string LabelKey);
