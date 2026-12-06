namespace LunaBridge.Core.Tests;

internal static class TestData
{
    /// <summary>Path to the real HEVC Annex-B sample copied next to the test assembly.</summary>
    public static string HevcPath => Path.Combine(AppContext.BaseDirectory, "TestData", "preview.hevc");

    /// <summary>
    /// Liest eine Hex-Fixture aus <c>TestData</c>. Zeilen, die mit <c>#</c> beginnen, sind Herkunft
    /// und Messumstaende und werden uebersprungen — so steht bei jedem Beleg dabei, woher er kommt.
    /// </summary>
    public static byte[] HexFixture(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
        var text = File.ReadAllText(path);
        var hex = new System.Text.StringBuilder();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            hex.Append(line);
        }
        return Convert.FromHexString(hex.ToString());
    }
}
