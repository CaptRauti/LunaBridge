using System.Runtime.InteropServices;
using LunaBridge.Core.Ndi;
using Xunit;
using Xunit.Abstractions;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Proves the discovery path OBS uses: a sender is announced on the network and a finder -
/// the same mechanism behind OBS's "NDI Source" list - reports it. The runtime-dependent
/// test skips itself when no NDI runtime is installed, like the other NDI tests.
/// </summary>
public class NdiDiscoveryTests
{
    private readonly ITestOutputHelper _out;

    public NdiDiscoveryTests(ITestOutputHelper output) => _out = output;

    [Fact]
    public void FindCreateStruct_MatchesNativeLayout()
    {
        var type = typeof(NdiSender).Assembly
            .GetType("LunaBridge.Core.Ndi.NdiNative+NDIlib_find_create_t", throwOnError: true)!;

        Assert.Equal(24, Marshal.SizeOf(type));
        Assert.Equal(0, (int)Marshal.OffsetOf(type, "show_local_sources"));
        Assert.Equal(8, (int)Marshal.OffsetOf(type, "p_groups"));
        Assert.Equal(16, (int)Marshal.OffsetOf(type, "p_extra_ips"));
    }

    [Fact]
    public void Sender_IsVisibleToFinder()
    {
        // No runtime on this machine -> nothing to prove. Kept as a soft skip so the suite
        // stays green on machines without NDI (same convention as the other NDI tests).
        if (!NdiRuntime.IsAvailable) return;

        var name = "LunaBridge Discovery " + Guid.NewGuid().ToString("N")[..6];
        Assert.True(NdiSender.TryCreate(name, out var sender, out var reason), reason);

        using (sender)
        {
            // Advertise one frame: some NDI builds only list a source once it has sent something.
            sender!.Send(new byte[16 * 16 * 3 / 2], 16, 16, 16, 30000, 1001);

            Assert.True(NdiSourceFinder.TryCreate(out var finder, out var findReason), findReason);
            using (finder)
            {
                var seen = new List<string>();
                var deadline = DateTime.UtcNow.AddSeconds(25);
                while (DateTime.UtcNow < deadline)
                {
                    finder!.WaitForSources(2000);
                    seen = finder.GetSources().ToList();
                    _out.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] finder sees {seen.Count}: {string.Join(" | ", seen)}");
                    if (seen.Any(s => s.Contains(name, StringComparison.OrdinalIgnoreCase))) break;
                }

                Assert.True(
                    seen.Any(s => s.Contains(name, StringComparison.OrdinalIgnoreCase)),
                    $"NDI source '{name}' was not discovered within 25 s. Finder saw: " +
                    (seen.Count == 0 ? "(nothing)" : string.Join(", ", seen)));
            }
        }
    }
}
