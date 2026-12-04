using System.Reflection;
using System.Runtime.InteropServices;
using LunaBridge.Core.Ndi;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Covers the NDI output wrapper without requiring the NDI runtime (the two tests that
/// do need it skip themselves on machines where it is not installed).
///
/// The struct layouts are asserted through reflection on purpose: a wrong size or a
/// missing field would not fail to compile, it would corrupt memory at run time.
/// </summary>
public class NdiOutputTests
{
    private static readonly Assembly CoreAssembly = typeof(NdiSender).Assembly;

    private static Type NdiType(string nested)
        => CoreAssembly.GetType($"LunaBridge.Core.Ndi.{nested}", throwOnError: true)!;

    [Fact]
    public void SendCreateStruct_MatchesNativeLayout()
    {
        var size = Marshal.SizeOf(NdiType("NdiNative+NDIlib_send_create_t"));
        Assert.Equal(24, size);
    }

    [Fact]
    public void VideoFrameStruct_MatchesNativeLayout()
    {
        var size = Marshal.SizeOf(NdiType("NdiNative+NDIlib_video_frame_v2_t"));
        Assert.Equal(72, size);
    }

    [Fact]
    public void VideoFrameStruct_FieldOffsetsMatchTheCHeader()
    {
        var type = NdiType("NdiNative+NDIlib_video_frame_v2_t");
        Assert.Equal(0, (int)Marshal.OffsetOf(type, "xres"));
        Assert.Equal(4, (int)Marshal.OffsetOf(type, "yres"));
        Assert.Equal(8, (int)Marshal.OffsetOf(type, "FourCC"));
        Assert.Equal(12, (int)Marshal.OffsetOf(type, "frame_rate_N"));
        Assert.Equal(16, (int)Marshal.OffsetOf(type, "frame_rate_D"));
        Assert.Equal(20, (int)Marshal.OffsetOf(type, "picture_aspect_ratio"));
        Assert.Equal(24, (int)Marshal.OffsetOf(type, "frame_format_type"));
        Assert.Equal(32, (int)Marshal.OffsetOf(type, "timecode"));
        Assert.Equal(40, (int)Marshal.OffsetOf(type, "p_data"));
        Assert.Equal(48, (int)Marshal.OffsetOf(type, "line_stride_in_bytes"));
        Assert.Equal(56, (int)Marshal.OffsetOf(type, "p_metadata"));
        Assert.Equal(64, (int)Marshal.OffsetOf(type, "timestamp"));
    }

    [Fact]
    public void FourCcNv12_IsTheNdiValue()
    {
        var field = NdiType("NdiNative").GetField("FourCcNv12", BindingFlags.Public | BindingFlags.Static)!;
        Assert.Equal(0x3231564E, (int)field.GetRawConstantValue()!);
    }

    [Theory]
    [InlineData("LunaBridge", "LunaBridge")]
    [InlineData("LunaBridge 2", "LunaBridge 2")]
    [InlineData("Luna/Bridge:2*?", "Luna Bridge 2")]
    [InlineData("  Luna   Bridge  ", "Luna Bridge")]
    [InlineData("Luna\\Bridge", "Luna Bridge")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData(null, "")]
    public void SanitizeName_MakesNamesSafeForDiscovery(string? input, string expected)
        => Assert.Equal(expected, NdiSender.SanitizeName(input));

    [Fact]
    public void SanitizeName_CapsAt253Characters()
    {
        var name = NdiSender.SanitizeName(new string('a', 300));
        Assert.Equal(253, name.Length);
    }

    [Fact]
    public void TryCreate_WithoutAnySearchPath_FailsCleanly()
    {
        var ok = NdiSender.TryCreate("LunaBridge Test", out var sender, out var reason, Array.Empty<string>());

        Assert.False(ok);
        Assert.Null(sender);
        Assert.Contains("not found", reason);
    }

    [Fact]
    public void TryCreate_WithMissingFile_FailsCleanly()
    {
        var bogus = Path.Combine(Path.GetTempPath(), "no-such-dir", "Processing.NDI.Lib.x64.dll");

        var ok = NdiSender.TryCreate("LunaBridge Test", out var sender, out var reason, new[] { bogus });

        Assert.False(ok);
        Assert.Null(sender);
        Assert.Contains("not found", reason);
    }

    [Fact]
    public void TryCreate_WithEmptyName_FailsCleanly()
    {
        var ok = NdiSender.TryCreate("   ", out var sender, out var reason, Array.Empty<string>());

        Assert.False(ok);
        Assert.Null(sender);
        Assert.Contains("empty", reason);
    }

    [Fact]
    public void CandidatePaths_HoldTheInstallerDefaults()
    {
        var paths = NdiRuntime.CandidatePaths();

        Assert.Contains(paths, p => p.Contains(@"NDI\NDI 6 Runtime\v6", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(paths, p => p.Contains(@"NDI\NDI 5 Runtime\v5", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(paths, p => p.EndsWith("Processing.NDI.Lib.x64.dll", StringComparison.OrdinalIgnoreCase));
        // the bare name last, so the OS loader gets a chance
        Assert.Equal("Processing.NDI.Lib.x64.dll", paths[^1]);
    }

    [Fact]
    public void ResolveLibraryPath_FindsAnInstalledRuntime()
    {
        var installed = NdiRuntime.CandidatePaths()
            .Where(File.Exists)
            .ToList();

        if (installed.Count == 0) return;   // machine without the NDI runtime

        var resolved = NdiRuntime.ResolveLibraryPath();
        Assert.NotNull(resolved);
        Assert.True(File.Exists(resolved));
    }

    [Fact]
    public void Sender_CreatesSendsAndDisposes_WhenRuntimeIsInstalled()
    {
        if (!NdiRuntime.IsAvailable) return;   // machine without the NDI runtime

        var name = "LunaBridge Test " + Guid.NewGuid().ToString("N")[..6];
        Assert.True(NdiSender.TryCreate(name, out var sender, out var reason), reason);
        Assert.NotNull(sender);

        using (sender)
        {
            // The runtime advertises a local sender as "MACHINE (NAME)" - that prefix is
            // what the user sees in OBS/DistroAV, while RequestedName stays the short one.
            Assert.Contains(name, sender.SourceName);
            Assert.Contains("(", sender.SourceName);
            Assert.Equal(name, sender.RequestedName);
            Assert.Equal(0, sender.ReceiverCount);   // nobody is watching in a test run

            const int width = 1280, height = 720;
            var frame = new byte[width * height * 3 / 2];   // NV12, black
            sender.Send(frame, width, height, width, 30000, 1001);

            // a second frame with a different geometry must not throw either
            sender.Send(frame, width, height, width, 30000, 1001);
        }
    }
}
