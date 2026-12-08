using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Jeder Text der Oberflaeche ist ein <c>string.Format</c>-Muster, sobald er durch <c>Loc.F</c>
/// laeuft (die Zahl der Platzhalter ist Teil der Uebersetzung). Ein ungueltiger Platzhalter faellt
/// deshalb nicht beim Uebersetzen auf und auch nicht beim Start, sondern erst dann, wenn genau
/// dieser Text gezeichnet wird - und dort als unbehandelte Ausnahme, die das Fenster schliesst.
/// </summary>
/// <remarks>
/// Gemessen 2026-12-06: <c>Preset_SlotNamed</c> stand als <c>{}{0}  ({1})</c> in beiden
/// Sprachdateien. Das <c>{}</c> ist kein Platzhalter; <c>string.Format</c> wirft
/// <c>FormatException</c> ("Input string was not in a correct format… Expected an ASCII digit").
/// Die App stuerzte ab, sobald ein belegter Preset-Slot eine Beschriftung bekam - also schon beim
/// Oeffnen von "Aktuelle Position auf Slot…", noch bevor gespeichert wurde.
///
/// Seit der Uebersetzung auf die 24 Amtssprachen der EU (2026-12-08) laufen die Pruefungen ueber
/// <b>alle</b> Dateien des Ordners statt ueber eine feste Aufzaehlung: eine neue Sprache wird
/// geprueft, sobald sie da ist, ohne dass der Test angefasst werden muss. Nur der Soll-Bestand der
/// Sprachen steht hier als Liste - er faengt eine vergessene oder falsch benannte Datei.
/// </remarks>
public class LocalizationFormatTests
{
    /// <summary>Amtssprachen der EU — jede hat genau eine <c>Strings.&lt;code&gt;.xaml</c>.</summary>
    private static readonly string[] ExpectedLanguages =
    {
        "bg", "cs", "da", "de", "el", "en", "es", "et", "fi", "fr", "ga", "hr", "hu", "it",
        "lt", "lv", "mt", "nl", "pl", "pt", "ro", "sk", "sl", "sv",
    };

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "LunaBridge.sln"))) dir = dir.Parent;
        Assert.True(dir is not null, "LunaBridge.sln not found above " + AppContext.BaseDirectory);
        return dir!.FullName;
    }

    private static string LocalizationDir()
        => Path.Combine(RepoRoot(), "src", "LunaBridge.Client", "Localization");

    private static string StringsPath(string language)
        => Path.Combine(LocalizationDir(), $"Strings.{language}.xaml");

    /// <summary>Die Sprachkuerzel, fuer die es wirklich eine Datei gibt.</summary>
    private static string[] PresentLanguages()
        => Directory.GetFiles(LocalizationDir(), "Strings.*.xaml")
                    .Select(Path.GetFileNameWithoutExtension)
                    .Select(n => n!.Substring("Strings.".Length))
                    .OrderBy(x => x, StringComparer.Ordinal)
                    .ToArray();

    /// <summary>Die Eintraege einer Sprachdatei als Schluessel/Wert — XAML ist XML, also liest der
    /// XML-Leser die Entitaeten (<c>&#10;</c>) gleich mit.</summary>
    private static IEnumerable<(string Key, string Value)> Entries(string path)
    {
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        var doc = XDocument.Load(path);
        foreach (var element in doc.Root!.Elements())
        {
            var key = element.Attribute(x + "Key")?.Value;
            if (key is not null) yield return (key, element.Value);
        }
    }

    /// <summary>
    /// Der Soll-Bestand: fuer jede Amtssprache liegt eine Datei da, und keine darueber hinaus.
    /// Fehlt eine Datei, waehlt der Anwender in den Einstellungen eine Sprache, die beim
    /// <c>Loc.Apply</c> als unbekannt auf Englisch zurueckfaellt — ohne Fehlermeldung.
    /// </summary>
    [Fact]
    public void EveryEuLanguageHasItsOwnStringsFile()
    {
        var expected = ExpectedLanguages.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, PresentLanguages());
    }

    /// <summary>Alle Sprachen definieren dieselben Schluessel: ein fehlender <c>x:Key</c> laesst
    /// die betroffene Beschriftung leer (Code-Behind zeigt den Schluesselnamen selbst), und ein
    /// ueberzaehliger faellt beim Uebersetzen nicht auf.</summary>
    [Fact]
    public void AllLanguagesDefineTheSameKeys()
    {
        var reference = Entries(StringsPath("en")).Select(e => e.Key).ToArray();
        var broken = new List<string>();

        foreach (var language in PresentLanguages())
        {
            var keys = Entries(StringsPath(language)).Select(e => e.Key).ToArray();
            var missing = reference.Except(keys, StringComparer.Ordinal).ToArray();
            var extra = keys.Except(reference, StringComparer.Ordinal).ToArray();
            if (missing.Length > 0) broken.Add($"{language}: fehlt {string.Join(", ", missing)}");
            if (extra.Length > 0) broken.Add($"{language}: zusaetzlich {string.Join(", ", extra)}");
            if (keys.Length != reference.Length) broken.Add($"{language}: {keys.Length} statt {reference.Length} Schluessel");
        }

        Assert.True(broken.Count == 0, "Schluessel weichen von en ab:\n  " + string.Join("\n  ", broken));
    }

    /// <summary>Jedes Muster jeder Sprachdatei muss <c>string.Format</c> ueberstehen.</summary>
    [Fact]
    public void EveryStringIsAValidFormatTemplate()
    {
        // Mehr Argumente als jeder Text braucht: string.Format straft zu viele nicht ab, zu wenige
        // schon. Sechs deckt die hoechste vorkommende Nummer ({4}) mit Reserve.
        var args = new object[] { "a", "b", "c", "d", "e", "f" };

        var broken = new List<string>();
        foreach (var language in PresentLanguages())
        {
            foreach (var (key, value) in Entries(StringsPath(language)))
            {
                try { _ = string.Format(CultureInfo.InvariantCulture, value, args); }
                catch (FormatException ex) { broken.Add($"Strings.{language}.xaml: {key} = \"{value}\" -> {ex.Message}"); }
            }
        }

        Assert.True(broken.Count == 0,
            "ungueltige Formatmuster in den Sprachdateien:\n  " + string.Join("\n  ", broken));
    }

    /// <summary>
    /// Gleiche Platzhalter in allen Sprachen: eine Uebersetzung, die <c>{0}</c> verliert, ist kein
    /// Absturz, sondern eine still falsch oder leer gezeichnete Meldung ("Preset  meldet…").
    /// Beide Faelle gehoeren hierher, weil nur der Absturz von selbst auffaellt.
    /// </summary>
    [Fact]
    public void AllLanguagesUseTheSamePlaceholders()
    {
        static HashSet<string> Items(string value) =>
            Regex.Matches(value, @"\{(\d+)(?::[^}]*)?\}")
                 .Select(m => m.Groups[1].Value)
                 .ToHashSet(StringComparer.Ordinal);

        var reference = Entries(StringsPath("en")).ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);
        var mismatched = new List<string>();

        foreach (var language in PresentLanguages())
        {
            if (language == "en") continue;
            foreach (var (key, value) in Entries(StringsPath(language)))
            {
                if (!reference.TryGetValue(key, out var english)) continue;   // fehlende Schluessel deckt ein eigener Test ab
                var a = Items(value);
                var b = Items(english);
                if (!a.SetEquals(b))
                    mismatched.Add($"{language} {key}: {{{string.Join(",", a.OrderBy(x => x))}}} statt {{{string.Join(",", b.OrderBy(x => x))}}}");
            }
        }

        Assert.True(mismatched.Count == 0,
            "Platzhalter weichen von en ab:\n  " + string.Join("\n  ", mismatched));
    }
}
