using LunaBridge.Core.Config;

namespace LunaBridge.Core.Tests;

public sealed class PortablePreferencesTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory().FullName;
    private string FileName => Path.Combine(_dir, "ui.json");
    public void Dispose() => Directory.Delete(_dir, true);

    [Fact]
    public void RoundTripAndRestoreOnlyExplicitPreferences()
    {
        var local = new LunaBridgeSettings { CameraWifiPassword = "private", WifiAdapterId = "private",
            CameraSsid = "private", PairedCameraSerial = "private", LocalControlEnabled = true };
        var before = PortablePreferences.Capture(local);
        var next = new PortablePreferences(1, "de", "dark", "studio");
        next.Write(FileName);
        var parsed = PortablePreferences.Read(FileName);
        Assert.Equal(next, parsed);
        Assert.Equal(before, PortablePreferences.Capture(local));
        var backup = Path.Combine(_dir, "backup.json");
        parsed.ApplyWithBackup(local, backup);
        Assert.Equal(next, PortablePreferences.Capture(local));
        Assert.True(local.LocalControlEnabled);
        Assert.Equal("private", local.CameraWifiPassword);
        Assert.Equal("private", local.WifiAdapterId);
        Assert.DoesNotContain("private", File.ReadAllText(backup));
        Assert.Equal(before, PortablePreferences.Read(backup));
        PortablePreferences.Read(backup).ApplyWithBackup(local, Path.Combine(_dir, "undo.json"));
        Assert.Equal(before, PortablePreferences.Capture(local));
    }

    [Fact]
    public void BackupFailureLeavesTargetAndExistingFileUntouched()
    {
        File.WriteAllText(FileName, "existing");
        var local = new LunaBridgeSettings();
        var before = PortablePreferences.Capture(local);
        var next = before with { Theme = "dark" };
        Assert.ThrowsAny<IOException>(() => next.ApplyWithBackup(local, FileName));
        Assert.Equal(before, PortablePreferences.Capture(local));
        Assert.Equal("existing", File.ReadAllText(FileName));
    }

    [Theory]
    [InlineData("1", "2")]
    [InlineData("dark", "../program.exe")]
    [InlineData("studio", "invalid")]
    [InlineData("de", "zz")]
    [InlineData("\"de\"", "null")]
    [InlineData("\"Language\"", "\"Theme\"")]
    [InlineData("}", ",\"LocalControlEnabled\":true}")]
    [InlineData("}", ",\"CameraWifiPassword\":\"private\"}")]
    [InlineData("}", "")]
    [InlineData("}", "} padded")]
    public void RejectsInvalidInput(string from, string to)
    {
        const string valid = """{"Version":1,"Language":"de","Theme":"dark","Layout":"studio"}""";
        File.WriteAllText(FileName, valid.Replace(from, to == "} padded" ? "}" + new string(' ', 4096) : to));
        var error = Record.Exception(() => PortablePreferences.Read(FileName));
        Assert.True(error is InvalidDataException or System.Text.Json.JsonException);
    }
}
