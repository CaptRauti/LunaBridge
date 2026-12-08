using System.Linq;
using System.Windows;

namespace LunaBridge.Client.Localization;

/// <summary>
/// Sehr schlanke Laufzeit-Lokalisierung fuer die GUI.
///
/// Warum kein .resx: die Oberflaeche wird zur Laufzeit aus ResourceDictionaries gespeist
/// (<c>Localization/Strings.&lt;code&gt;.xaml</c>), die beim Start in die
/// <see cref="Application.Resources"/> gemischt werden. XAML-Bindungen koennen dadurch
/// <c>{DynamicResource Key}</c> benutzen, und Code-Behind ruft <see cref="T"/> auf — beides
/// greift auf dieselben Schluessel zu, sodass keine Zeichenkette doppelt gepflegt wird.
///
/// Ein Sprachwechsel wirkt beim naechsten Start der GUI: <see cref="Apply"/> wird einmal in
/// <c>App.OnStartup</c> vor dem Hauptfenster aufgerufen. Ein Umschalten zur Laufzeit ist
/// bewusst nicht vorgesehen (Stefan: "ggf. Neustart der GUI"), weil sonst jede bereits
/// gesetzte Zeichenkette einzeln nachgezogen werden muesste.
/// </summary>
public static class Loc
{
    /// <summary>Sprache einer frischen Installation (ohne settings.json).</summary>
    public const string Default = "en";

    private static readonly (string Code, string Display)[] AllLanguages =
    {
        ("bg", "Български"),
        ("hr", "Hrvatski"),
        ("cs", "Čeština"),
        ("da", "Dansk"),
        ("nl", "Nederlands"),
        ("en", "English"),
        ("et", "Eesti"),
        ("fi", "Suomi"),
        ("fr", "Français"),
        ("de", "Deutsch"),
        ("el", "Ελληνικά"),
        ("hu", "Magyar"),
        ("ga", "Gaeilge"),
        ("it", "Italiano"),
        ("lv", "Latviešu"),
        ("lt", "Lietuvių"),
        ("mt", "Malti"),
        ("pl", "Polski"),
        ("pt", "Português"),
        ("ro", "Română"),
        ("sk", "Slovenčina"),
        ("sl", "Slovenščina"),
        ("es", "Español"),
        ("sv", "Svenska"),
    };

    private static readonly string[] Supported = AllLanguages.Select(l => l.Code).ToArray();

    /// <summary>
    /// Anzeigename je Sprache fuer die Auswahl in den Einstellungen — die Eigenbezeichnung,
    /// sortiert nach dem englischen Sprachnamen (Amtssprachen der EU, 24 Stueck).
    /// </summary>
    public static IReadOnlyList<LanguageOption> Languages { get; } =
        AllLanguages.Select(l => new LanguageOption(l.Code, l.Display)).ToArray();

    /// <summary>Aktuell aktive Sprache (nach <see cref="Apply"/>).</summary>
    public static string Current { get; private set; } = Default;

    private static ResourceDictionary? _applied;

    /// <summary>
    /// Akzeptiert "de", "de-DE", "DE" usw. und faellt bei allem Unbekannten auf
    /// <see cref="Default"/> zurueck — eine kaputte Einstellung darf die GUI nie aufhalten.
    /// </summary>
    public static string Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Default;
        var head = code.Trim().Replace('_', '-').Split('-')[0].ToLowerInvariant();
        return Array.IndexOf(Supported, head) >= 0 ? head : Default;
    }

    /// <summary>Mischt das Sprachwörterbuch in die Anwendungsressourcen.</summary>
    public static void Apply(string? code)
    {
        Current = Normalize(code);

        var app = Application.Current;
        if (app is null) return;

        var dict = new ResourceDictionary
        {
            Source = new Uri(
                $"/LunaBridge.Client;component/Localization/Strings.{Current}.xaml",
                UriKind.Relative),
        };

        var merged = app.Resources.MergedDictionaries;
        if (_applied is not null) merged.Remove(_applied);
        // Vorne einfuegen: spaeter gemischte Dictionaries behalten das letzte Wort.
        merged.Insert(0, dict);
        _applied = dict;
    }

    /// <summary>Zeichenkette zu einem Schluessel; der Schluessel selbst, falls er fehlt.</summary>
    public static string T(string key)
        => Application.Current?.TryFindResource(key) as string ?? key;

    /// <summary>Wie <see cref="T"/>, mit <see cref="string.Format(string,object?)"/>-Platzhaltern.</summary>
    public static string F(string key, params object?[] args)
        => string.Format(T(key), args);
}

public sealed record LanguageOption(string Code, string Display);
