namespace LunaBridge.Core.Tests;

internal static class TestData
{
    /// <summary>Path to the real HEVC Annex-B sample copied next to the test assembly.</summary>
    public static string HevcPath => Path.Combine(AppContext.BaseDirectory, "TestData", "preview.hevc");
}
