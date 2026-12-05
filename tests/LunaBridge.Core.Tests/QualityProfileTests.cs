using System;
using System.IO;
using System.Linq;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The image quality is optional: untouched, the service runs the original 720p path, and every
/// switch away from it has to be a complete statement about the filter chain.
/// </summary>
/// <remarks>
/// Two measured defects sit behind these guards (2026-12-05, release 1.2.1):
/// <list type="bullet">
/// <item>the quality script wrote the new <c>ImagePath</c> with <c>sc.exe config</c>; PowerShell 5.1
/// does not escape the quotes inside the path, so sc.exe printed its syntax help, the service came
/// back with the <b>unchanged</b> path and every switch ended in a warning for the operator while the
/// profile never changed;</item>
/// <item>the presets only named the switches they wanted, so a preset applied after another one kept
/// the other one's filters (CUDA + CAS stayed alive while "1080p, Lanczos, CPU" was selected, the
/// chain never matched the preset and the pending hint stuck).</item>
/// </list>
/// </remarks>
public class QualityProfileTests
{
    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "LunaBridge.sln"))) dir = dir.Parent;
        Assert.True(dir is not null, "LunaBridge.sln not found above " + AppContext.BaseDirectory);
        return dir!.FullName;
    }

    private static string Read(string relativePath)
        => File.ReadAllText(Path.Combine(RepoRoot(), relativePath.Replace('/', Path.DirectorySeparatorChar)));

    [Fact]
    public void QualityScriptWritesTheServicePathThroughTheRegistry()
    {
        var script = Read("packaging/install/Set-LunaBridgeQuality.ps1");

        Assert.DoesNotContain("sc.exe config", script);
        Assert.Contains("SetValue('ImagePath'", script);
        Assert.Contains("RegistryValueKind]::ExpandString", script);
        // Nur der Rueckvergleich gilt als Erfolg - sonst meldet das Skript "angewendet", waehrend der
        // Dienst noch den alten Pfad faehrt.
        Assert.Contains("$written = (Get-ItemProperty $key -Name ImagePath).ImagePath", script);
    }

    [Fact]
    public void EveryQualityStageCanBeSwitchedOff()
    {
        var script = Read("packaging/install/Set-LunaBridgeQuality.ps1");

        foreach (var flag in new[] { "Upscale", "UpscaleAlgo", "Hwdec", "Sharpen", "Denoise", "Flip", "Mirror" })
        {
            var start = script.IndexOf("[string]$" + flag + " =", StringComparison.Ordinal);
            Assert.True(start > 0, "quality script has no -" + flag + " parameter any more");
            // Die Zulassungsliste steht in der Zeile ueber dem Parameter.
            var lineStart = script.LastIndexOf('\n', start) + 1;
            var previous = script.LastIndexOf('\n', Math.Max(0, lineStart - 2)) + 1;
            var block = script[previous..script.IndexOf('\n', start)];
            Assert.Contains("'off'", block);
        }
    }

    [Fact]
    public void EveryPresetNamesItsCompleteFilterChain()
    {
        var code = Read("src/LunaBridge.Client/MainWindow.xaml.cs");
        var table = PresetTable(code);

        Assert.True(table.Length >= 6, "the preset list lost entries: " + table.Length);

        foreach (var chunk in table)
        {
            var name = chunk[..chunk.IndexOf('"')];
            if (name == "Off")
            {
                // Das Standardprofil bleibt das urspruengliche 720p-Bild ohne Filter.
                Assert.Contains("-ResetQuality", chunk);
                Assert.Contains("1280, 720", chunk);
                continue;
            }

            foreach (var flag in new[] { "-Width", "-Height", "-Upscale", "-UpscaleAlgo", "-Hwdec", "-Sharpen", "-Denoise" })
                Assert.True(chunk.Contains(flag, StringComparison.Ordinal),
                    "preset Qp_" + name + " does not name " + flag + ": the script keeps switches it is not given, so the previous profile's filter would survive and the reported chain would never match the preset.");
        }
    }

    [Fact]
    public void UntouchedInstallationKeepsTheOriginal720pPath()
    {
        foreach (var script in new[] { "packaging/install/Install-LunaBridge.ps1", "scripts/install-lunabridge2.ps1" })
        {
            var text = Read(script);
            foreach (var flag in new[] { "Upscale", "UpscaleAlgo", "Hwdec", "Sharpen", "Denoise", "Flip", "Mirror" })
            {
                var start = text.IndexOf("[string]$" + flag + " =", StringComparison.Ordinal);
                Assert.True(start > 0, script + " has no -" + flag + " parameter any more");
                var line = text[start..text.IndexOf('\n', start)];
                Assert.Contains("= ''", line);
            }
        }
    }

    [Fact]
    public void GeometrySwitchesAreWrittenWithoutAValueAndNeverEatTheNextFlag()
    {
        foreach (var (script, target) in new[]
                 {
                     ("packaging/install/Set-LunaBridgeQuality.ps1", "$newArgs"),
                     ("scripts/install-lunabridge2.ps1", "$args"),
                 })
        {
            var text = Read(script);

            // Beide Geometrie-Schalter in EINER Tabelle: nur den gewuenschten zu schreiben hiesse,
            // den anderen aus der alten Registrierung zu uebernehmen - und das faellt erst am Bild auf.
            Assert.Contains("@{ Flag = '--flip';", text);
            Assert.Contains("@{ Flag = '--mirror';", text);
            // Ohne Wert: '--flip', nicht '--flip on'. Der Dienst liest beide Formen, aber im
            // ImagePath ist die kurze die richtige.
            Assert.Contains(target + " += ' {0}' -f $t.Flag", text);
            // Beim Streichen darf das Muster nicht das naechste Flag fressen: aus
            // '--flip --mirror' wuerde sonst beim Entfernen von flip auch mirror verschwinden.
            Assert.Contains("(?!-{2})", text);
        }
    }

    [Fact]
    public void GeometrySurvivesAResetOfTheImageQuality()
    {
        // -ResetQuality raeumt die Bildqualitaet weg, aber wer dabei -Flip on sagt, will die Drehung
        // behalten. Stuende die Geometrie im else-Zweig, waere der Dienst neu gestartet und das Bild
        // ungedreht zurueckgekommen - ohne Fehlermeldung.
        var text = Read("packaging/install/Set-LunaBridgeQuality.ps1");
        Assert.Contains("-not $ResetQuality -and $oldBin -match", text);

        // Gegenprobe strukturell: der Reset-Zweig selbst darf die Geometrie nicht anfassen. Stuende
        // der Block darin, waere der Dienst neu gestartet und das Bild ungedreht zurueckgekommen -
        // ohne Fehlermeldung, denn "kein Flip" sieht im ImagePath wie "nie gedreht" aus.
        var reset = text.IndexOf("if ($ResetQuality)", StringComparison.Ordinal);
        Assert.True(reset > 0, "the reset branch is gone");
        var branchEnd = text.IndexOf("} else {", reset, StringComparison.Ordinal);
        Assert.True(branchEnd > reset, "the reset branch is no longer a branch");
        Assert.DoesNotContain("--flip", text[reset..branchEnd]);

        // Und hinter dem Zweig steht er wirklich - die Tabelle ist der einzige Ort, der die beiden
        // Schalter schreibt.
        Assert.Contains("@{ Flag = '--flip';", text[branchEnd..]);
    }

    [Fact]
    public void TheClientSendsBothGeometrySwitchesWithEveryProfile()
    {
        var code = Read("src/LunaBridge.Client/MainWindow.xaml.cs");

        // Immer beide, mit 'on'/'off' - sonst uebernimmt das Skript den nicht genannten Schalter aus
        // der bestehenden Registrierung und das alte Bild bleibt stehen.
        Assert.Contains("[\"-Flip\", want.Flip180 ? \"on\" : \"off\", \"-Mirror\", want.Mirror ? \"on\" : \"off\"]", code);
        // Ein Dienst, der die Geometrie nicht meldet, wird nicht angefasst: lieber unveraendert als
        // versehentlich aufgehoben.
        Assert.Contains("if (!FlipCheck.IsEnabled) return [];", code);
    }

    [Fact]
    public void BothLanguageFilesCarryTheSameKeys()
    {
        // Ein fehlender Schluessel zeigt im Fenster seinen Namen ("Grp_Transform") statt Text - und
        // zwar nur in der einen Sprache, also faellt es im Alltag nicht auf.
        static HashSet<string> Keys(string path)
        {
            var text = File.ReadAllText(path);
            return System.Text.RegularExpressions.Regex
                .Matches(text, "x:Key=\"([^\"]+)\"")
                .Select(m => m.Groups[1].Value)
                .ToHashSet(StringComparer.Ordinal);
        }

        var root = Path.Combine(RepoRoot(), "src", "LunaBridge.Client", "Localization");
        var de = Keys(Path.Combine(root, "Strings.de.xaml"));
        var en = Keys(Path.Combine(root, "Strings.en.xaml"));

        Assert.Empty(de.Except(en).OrderBy(k => k, StringComparer.Ordinal));
        Assert.Empty(en.Except(de).OrderBy(k => k, StringComparer.Ordinal));
    }

    /// <summary>Die Preset-Tabelle als einzelne Eintraege, beginnend bei <c>new("Qp_</c>.</summary>
    private static string[] PresetTable(string code)
    {
        var start = code.IndexOf("QualityPreset[] QualityPresets", StringComparison.Ordinal);
        Assert.True(start > 0, "MainWindow.xaml.cs no longer declares QualityPresets");
        var end = code.IndexOf("];", start, StringComparison.Ordinal);
        Assert.True(end > start, "the QualityPresets array is not closed");

        return code[start..end]
            .Split("new(\"Qp_", StringSplitOptions.None)
            .Skip(1)
            .ToArray();
    }
}
