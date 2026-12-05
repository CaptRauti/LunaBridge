using System;
using System.IO;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Both installers keep what the existing installation carries when a switch is not given: the adapter
/// binding (<c>--if-index</c>/<c>--if-guid</c>/<c>--wlan-ssid</c>) and the image-quality switches
/// (<c>--width</c>/<c>--height</c>/<c>--upscale</c>/<c>--hwdec</c>/<c>--sharpen</c>/…) are read out of
/// the <c>ImagePath</c> of the service that is already registered.
/// </summary>
/// <remarks>
/// That makes the order inside the installer load-bearing: whoever resolves those values has to run
/// <b>before</b> the old registration is deleted. v1.2.0 called <c>Resolve-Quality</c> after the delete,
/// so every update silently reset a configured image quality to "off" - measured 2026-12-05 on the
/// published 1.2.0 archive (the service came back as 720p passthrough while the client still showed the
/// profile the user had applied).
/// </remarks>
public class InstallerQualityCarryOverTests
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

    private static int IndexOf(string text, string needle)
    {
        var index = text.IndexOf(needle, StringComparison.Ordinal);
        Assert.True(index >= 0, "installer no longer contains: " + needle);
        return index;
    }

    [Fact]
    public void FirstCameraInstallerResolvesQualityBeforeDeletingTheRegistration()
    {
        var script = Read("packaging/install/Install-LunaBridge.ps1");

        var quality = IndexOf(script, "$quality = Resolve-Quality");
        var delete = IndexOf(script, "& sc.exe delete $ServiceName");
        var binPath = IndexOf(script, "$binPath = '");

        Assert.True(quality < delete,
            "Resolve-Quality must run before the old registration is deleted, otherwise -Width/-Height/-Upscale of the existing installation are lost on update.");
        Assert.True(delete < binPath,
            "the new binPath is built after the old registration was removed");
    }

    [Fact]
    public void FirstCameraInstallerResolvesAdapterBindingBeforeDeletingTheRegistration()
    {
        var script = Read("packaging/install/Install-LunaBridge.ps1");
        var delete = IndexOf(script, "& sc.exe delete $ServiceName");

        Assert.True(IndexOf(script, "$IfIndex = Resolve-IfIndex") < delete);
        Assert.True(IndexOf(script, "$IfGuid  = Resolve-IfGuid") < delete);
        Assert.True(IndexOf(script, "$WlanTarget = Resolve-WlanSsid") < delete);
    }

    [Fact]
    public void SecondCameraInstallerResolvesEverythingBeforeRemovingTheService()
    {
        var script = Read("scripts/install-lunabridge2.ps1");

        var binPath = IndexOf(script, "$binPath = '\"{0}\" --service --ip 192.168.42.1");
        var remove = script.LastIndexOf("Remove-Service2", binPath, StringComparison.Ordinal);
        Assert.True(remove >= 0, "install-lunabridge2.ps1 no longer removes the old registration before registering");
        Assert.True(binPath > remove, "the new binPath is built after the old service was removed");

        foreach (var resolve in new[]
                 {
                     "$WlanSsid = Resolve-WlanSsid",
                     "$IfGuidResolved = Resolve-IfGuid",
                     "$quality = Resolve-Quality2",
                 })
        {
            Assert.True(IndexOf(script, resolve) < remove,
                resolve + " must run before Remove-Service2, otherwise the existing binding and image quality of the second camera are lost on update.");
        }
    }
}
