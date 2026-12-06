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
/// </remarks>
public class LocalizationFormatTests
{
    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "LunaBridge.sln"))) dir = dir.Parent;
        Assert.True(dir is not null, "LunaBridge.sln not found above " + AppContext.BaseDirectory);
        return dir!.FullName;
    }

    private static string StringsPath(string language)
        => Path.Combine(RepoRoot(), "src", "LunaBridge.Client", "Localization", $"Strings.{language}.xaml");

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

    [Theory]
    [InlineData("de")]
    [InlineData("en")]
    public void EveryStringIsAValidFormatTemplate(string language)
    {
        // Mehr Argumente als jeder Text braucht: string.Format straft zu viele nicht ab, zu wenige
        // schon. Sechs deckt die hoechste vorkommende Nummer ({4}) mit Reserve.
        var args = new object[] { "a", "b", "c", "d", "e", "f" };

        var broken = new List<string>();
        foreach (var (key, value) in Entries(StringsPath(language)))
        {
            try { _ = string.Format(CultureInfo.InvariantCulture, value, args); }
            catch (FormatException ex) { broken.Add($"{key} = \"{value}\" -> {ex.Message}"); }
        }

        Assert.True(broken.Count == 0,
            $"Strings.{language}.xaml enthaelt ungueltige Formatmuster:\n  " + string.Join("\n  ", broken));
    }

    /// <summary>
    /// Gleiche Platzhalter in beiden Sprachen: eine Uebersetzung, die <c>{0}</c> verliert, ist kein
    /// Absturz, sondern eine still falsche oder leere Meldung ("Preset  meldet…"). Beide Faelle
    /// gehoeren hierher, weil nur der Absturz von selbst auffaellt.
    /// </summary>
    [Fact]
    public void BothLanguagesUseTheSamePlaceholders()
    {
        static HashSet<string> Items(string value) =>
            Regex.Matches(value, @"\{(\d+)(?::[^}]*)?\}")
                 .Select(m => m.Groups[1].Value)
                 .ToHashSet(StringComparer.Ordinal);

        var de = Entries(StringsPath("de")).ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);

        var mismatched = new List<string>();
        foreach (var (key, value) in Entries(StringsPath("en")))
        {
            if (!de.TryGetValue(key, out var german)) continue;   // fehlende Schluessel deckt ein eigener Test ab
            var a = Items(german);
            var b = Items(value);
            if (!a.SetEquals(b))
                mismatched.Add($"{key}: de={{{string.Join(",", a.OrderBy(x => x))}}} en={{{string.Join(",", b.OrderBy(x => x))}}}");
        }

        Assert.True(mismatched.Count == 0,
            "Platzhalter weichen zwischen de und en ab:\n  " + string.Join("\n  ", mismatched));
    }
}
