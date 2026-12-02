using LunaBridge.Core.Ipc;
using LunaBridge.Core.Link;
using LunaBridge.Core.Protocol;
using LunaBridge.Mock;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The zoom path (cmd 9 <c>SET_PHOTOGRAPHY_OPTIONS</c>, option type 53 <c>ZOOM_SCALE</c>).
/// </summary>
/// <remarks>
/// The expected bytes are not invented from the proto file. They come from the existing reverse
/// engineering of the official app (fw 1.1.15):
/// <list type="bullet">
/// <item>the encoder <c>OpenInstaCine/tools/luna_wire.py</c> (<c>photography_set</c> packs the type
/// list, <c>photography_get</c> sends it unpacked),</item>
/// <item>the decoded capture in <c>OpenInstaCine/tools/test_luna_pcap_decode.py</c>:
/// <c>120AA9030000000000000040</c> is <c>{2:{53:d2}}</c> - the nested part of a zoom SET,</item>
/// <item>the spec <c>OpenInstaCine/handbook/.../luna-ultra/controls.md</c>: range 1.0-15.0, values
/// outside are ignored not clamped, presets 1/2/3/6/15, the bar streams every 10-25 ms, and a mode
/// change resets the zoom via notification 8334.</item>
/// </list>
/// If one of these fails, the wire format drifted, not the test.
/// </remarks>
public class LunaZoomTests
{
    /// <summary>
    /// The app's 2x preset, assembled from the captured pieces: the packed type list
    /// <c>0A 01 35</c> (the app's cmd 9 encoding, as in the captured <c>0A 01 5B 18 07</c>), the
    /// literal captured nested part <c>12 0A A9 03 00 00 00 00 00 00 00 40</c> (double 2.0), and
    /// function mode 7.
    /// </summary>
    private const string AppZoom2xHex = "0A0135120AA90300000000000000401807";

    [Fact]
    public void SetZoomBodyMatchesTheOfficialAppsMessage()
    {
        Assert.Equal(AppZoom2xHex, Convert.ToHexString(LunaPhotography.SetZoomBody(2.0)));
    }

    [Fact]
    public void TheNestedPartIsTheLiteralCapture()
    {
        // {2:{53:d2}} - the captured bytes, byte for byte, in the middle of our message.
        Assert.Contains("120AA9030000000000000040", Convert.ToHexString(LunaPhotography.SetZoomBody(2.0)));
    }

    [Theory]
    [InlineData(1.0, "000000000000F03F")]
    [InlineData(3.0, "0000000000000840")]
    [InlineData(6.0, "0000000000001840")]
    [InlineData(15.0, "0000000000002E40")]
    public void SetZoomBodyCarriesTheScaleAsAFixed64Double(double zoom, string expectedDoubleHex)
    {
        var body = Convert.ToHexString(LunaPhotography.SetZoomBody(zoom));

        Assert.StartsWith("0A0135120AA903", body); // packed type 53, nested options, field 53 wire type 1
        Assert.Contains(expectedDoubleHex, body);  // the double itself
        Assert.EndsWith("1807", body);             // function mode 7 = video
    }

    [Fact]
    public void GetZoomBodyAsksForType53InVideoMode()
    {
        // photography_get sends the type list UNPACKED: {1: 53, 2: 7}.
        Assert.Equal("08351007", Convert.ToHexString(LunaPhotography.GetZoomBody()));
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(2.0)]
    [InlineData(6.0)]
    [InlineData(15.0)]
    public void SetBodyRoundTripsThroughTheParser(double zoom)
    {
        Assert.True(LunaPhotography.TryParseZoomScale(LunaPhotography.SetZoomBody(zoom), out var read));
        Assert.Equal(zoom, read, 6);
    }

    [Fact]
    public void ParsesTheWrappedShapeOfTheModeChangeNotification()
    {
        // Notification 8334 after a mode change: {1: 53, 2: {53: 1.0}, 3: <previous mode>}.
        // The camera resets the zoom itself here, so this must be understood - otherwise the UI keeps
        // showing the operator's target while the lens sits at 1x.
        var payload = new byte[]
        {
            0x08, 0x35,                                                                // 1: 53
            0x12, 0x0A, 0xA9, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xF0, 0x3F,    // 2: {53: 1.0}
            0x18, 0x07,                                                                // 3: 7
        };

        Assert.True(LunaPhotography.TryParseZoomScale(payload, out var zoom));
        Assert.Equal(1.0, zoom, 6);
    }

    [Fact]
    public void ARelativeAboutAnotherOptionIsNotMistakenForZoomZero()
    {
        // {1: 31, 2: {31: 1}} - a different photography option (e.g. resolution). Reporting "zoom 0"
        // here would drive the UI to a value the camera never accepted.
        var payload = new byte[] { 0x08, 0x1F, 0x12, 0x02, 0x98, 0x03 };

        Assert.False(LunaPhotography.TryParseZoomScale(payload, out var zoom));
        Assert.Equal(0, zoom);
    }

    [Fact]
    public void EmptyAndTruncatedBodiesAreRefused()
    {
        Assert.False(LunaPhotography.TryParseZoomScale(ReadOnlySpan<byte>.Empty, out _));
        Assert.False(LunaPhotography.TryParseZoomScale(new byte[] { 0xA9, 0x03, 0x00, 0x00 }, out _));
    }

    [Fact]
    public void AcceptedTypesAreReadInBothEncodings()
    {
        // Plain varint {1: 53} and packed {1: [53]} must both be understood: the camera's answer shape
        // is not ours to choose, and missing it would report a working SET as refused.
        Assert.Equal(new[] { 53 }, LunaPhotography.ParseAcceptedTypes(new byte[] { 0x08, 0x35 }));
        Assert.Equal(new[] { 53 }, LunaPhotography.ParseAcceptedTypes(new byte[] { 0x0A, 0x01, 0x35 }));
        Assert.Empty(LunaPhotography.ParseAcceptedTypes(ReadOnlySpan<byte>.Empty));
    }

    [Theory]
    [InlineData(0.5, 1.0)]
    [InlineData(1.0, 1.0)]
    [InlineData(7.5, 7.5)]
    [InlineData(15.0, 15.0)]
    [InlineData(20.0, 15.0)]
    [InlineData(double.NaN, 1.0)]
    public void ClampZoomPullsIntoTheMeasuredRange(double input, double expected)
    {
        // The camera IGNORES out-of-range values instead of clamping them (measured), so the UI has to.
        Assert.Equal(expected, LunaPhotography.ClampZoom(input), 6);
    }

    [Theory]
    [InlineData(1.0, true)]
    [InlineData(15.0, true)]
    [InlineData(0.99, false)]
    [InlineData(15.01, false)]
    [InlineData(double.NaN, false)]
    public void RangeCheckMatchesWhatTheCameraAccepts(double zoom, bool inRange)
        => Assert.Equal(inRange, LunaPhotography.IsZoomInRange(zoom));

    [Fact]
    public void TheTwoLensesDescribeTheirOwnWindowAndStepPoints()
    {
        // Wide is what the camera ships with; tele is the optional screw-on lens. The step points are
        // the camera's fixed detents - everything in between stays continuously reachable.
        Assert.Equal(1.0, LunaPhotography.WideZoom.Min);
        Assert.Equal(15.0, LunaPhotography.WideZoom.Max);
        Assert.Equal(new[] { 1.0, 2.0, 3.0, 6.0, 12.0, 15.0 }, LunaPhotography.WideZoom.Steps);

        Assert.Equal(4.5, LunaPhotography.TeleZoom.Min);
        Assert.Equal(22.5, LunaPhotography.TeleZoom.Max);
        Assert.Equal(new[] { 4.5, 9.0, 13.5, 18.0, 22.5 }, LunaPhotography.TeleZoom.Steps);

        // Every step point must be inside its own window, or the slider could not show it.
        foreach (var w in new[] { LunaPhotography.WideZoom, LunaPhotography.TeleZoom })
            Assert.All(w.Steps, s => Assert.InRange(s, w.Min, w.Max));
    }

    [Theory]
    [InlineData(null, "wide")]
    [InlineData("", "wide")]
    [InlineData("wide", "wide")]
    [InlineData("WIDE", "wide")]
    [InlineData("something-else", "wide")]
    [InlineData("tele", "tele")]
    [InlineData("TELE", "tele")]
    public void AnUnknownLensIdFallsBackToWide(string? lensId, string expectedId)
        => Assert.Equal(expectedId, LunaPhotography.ZoomFor(lensId).Id);

    [Theory]
    [InlineData(4.5, "tele", true)]
    [InlineData(22.5, "tele", true)]
    [InlineData(4.49, "tele", false)]
    [InlineData(22.51, "tele", false)]
    [InlineData(1.0, "tele", false)]     // inside the wide window, below the tele window
    [InlineData(20.0, "tele", true)]     // beyond the wide window, inside the tele one
    [InlineData(20.0, "wide", false)]
    [InlineData(1.0, "wide", true)]
    public void TheRangeCheckFollowsTheFittedLens(double zoom, string lensId, bool inRange)
        => Assert.Equal(inRange, LunaPhotography.IsZoomInRange(zoom, lensId));

    [Theory]
    [InlineData(1.0, "tele", 4.5)]
    [InlineData(30.0, "tele", 22.5)]
    [InlineData(20.0, "tele", 20.0)]
    [InlineData(30.0, "wide", 15.0)]
    public void ClampingFollowsTheFittedLensToo(double input, string lensId, double expected)
        => Assert.Equal(expected, LunaPhotography.ClampZoom(input, lensId), 6);

    [Theory]
    [InlineData(3.0, "wide", 3.0)]      // exactly on a step
    [InlineData(3.15, "wide", 3.0)]     // close enough -> magnet
    [InlineData(3.5, "wide", null)]     // halfway between 3 and 6 -> stays continuous
    [InlineData(7.0, "wide", null)]     // no step near 7
    [InlineData(11.95, "wide", 12.0)]
    [InlineData(14.85, "wide", 15.0)]
    [InlineData(22.45, "tele", 22.5)]
    [InlineData(4.6, "tele", 4.5)]
    [InlineData(4.9, "tele", null)]     // 4.5 is 0.4 away, 9 is 4.1 -> nothing
    [InlineData(6.0, "wide", 6.0)]
    public void TheMagnetOnlyGrabsWithinItsTolerance(double zoom, string lensId, double? expected)
        => Assert.Equal(expected, LunaPhotography.NearestZoomStep(zoom, lensId));

    [Fact]
    public void TheMagnetToleranceIsConfigurable()
    {
        Assert.Null(LunaPhotography.NearestZoomStep(3.5, "wide"));
        Assert.Equal(3.0, LunaPhotography.NearestZoomStep(3.5, "wide", tolerance: 0.5));
    }

    // ---------------------------------------------------------------------------------------------
    // Display units vs. the camera's own scale. The slider speaks display units, the wire speaks the
    // camera's, and the lens is the factor between them. Measured on the device: the camera takes
    // 1.0..15.0 and IGNORES anything above instead of clamping it - so a display value sent raw at the
    // top of the tele window (18.0x / 22.5x) was dropped in silence while the SET still answered Ok.
    // The slider simply looked dead above camera 15.0x.
    // ---------------------------------------------------------------------------------------------

    [Theory]
    [InlineData(4.5, 3.0)]      // the tele window starts where the screw-on lens stops vignetting
    [InlineData(9.0, 6.0)]
    [InlineData(13.5, 9.0)]
    [InlineData(18.0, 12.0)]
    [InlineData(22.5, 15.0)]    // the top of the tele window IS the camera's hard wall
    public void TheTeleAnchorsLandOnTheCamerasOwnScale(double displayZoom, double cameraZoom)
        => Assert.Equal(cameraZoom, LunaPhotography.ToCameraZoom(displayZoom, "tele"), 6);

    [Fact]
    public void EveryValueTheTeleSliderCanReachIsOneTheCameraTakes()
    {
        var w = LunaPhotography.TeleZoom;
        Assert.Equal(1.5, w.Magnification);
        Assert.Equal(LunaPhotography.ZoomMax, LunaPhotography.ToCameraZoom(w.Max, w.Id), 6);
        Assert.True(LunaPhotography.IsZoomInRange(w.Max, w.Id));
        foreach (var step in w.Steps)
            Assert.InRange(LunaPhotography.ToCameraZoom(step, w.Id),
                           LunaPhotography.ZoomMin, LunaPhotography.ZoomMax);
    }

    [Theory]
    [InlineData(1.0, "wide")]
    [InlineData(15.0, "wide")]
    [InlineData(4.5, "tele")]
    [InlineData(22.5, "tele")]
    public void DisplayAndCameraUnitsRoundTrip(double displayZoom, string lensId)
        => Assert.Equal(displayZoom,
            LunaPhotography.ToDisplayZoom(LunaPhotography.ToCameraZoom(displayZoom, lensId), lensId), 6);

    [Fact]
    public void TheWideLensIsItsOwnScale()
    {
        // Magnification 1.0: the conversion must not move a wide value, or every existing capture and
        // the whole wide window would silently change meaning.
        Assert.Equal(1.0, LunaPhotography.WideZoom.Magnification);
        Assert.Equal(7.25, LunaPhotography.ToCameraZoom(7.25), 6);
        Assert.Equal(7.25, LunaPhotography.ToDisplayZoom(7.25), 6);
    }

    [Fact]
    public void TheRangeCheckStillRefusesOutsideTheWindow()
    {
        Assert.True(LunaPhotography.IsZoomInRange(22.5, "tele"));
        Assert.False(LunaPhotography.IsZoomInRange(22.6, "tele"));   // past the window
        Assert.False(LunaPhotography.IsZoomInRange(4.4, "tele"));    // below it
    }

    // ---------------------------------------------------------------------------------------------
    // End to end against the mock camera: what actually leaves the process for a tele slider value.
    // The mock reproduces the measured wall, so this fails if the conversion ever drops out of the
    // send path - 22.5 would arrive on the wire and the fake camera would refuse it, exactly as the
    // real one does.
    // ---------------------------------------------------------------------------------------------

    [Fact]
    public async Task TheTeleSliderValueLeavesAsTheCamerasOwnScale()
    {
        await using var server = new MockCameraServer(0, MockCameraServer.SyntheticAccessUnits(1));
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var serverRun = server.RunAsync(cts.Token);

        await using var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1", Port = server.Port });
        var linkRun = link.RunAsync(cts.Token);
        for (int i = 0; i < 200 && !link.IsConnected; i++) await Task.Delay(25, cts.Token);
        Assert.True(link.IsConnected, "der Link kam nicht an den Mock");

        // Guards the guard: the mock has to drop what the device drops, or the assertion below proves
        // nothing. A raw 22.5 is outside the camera's range and must be swallowed.
        Assert.False(await link.SetZoomAsync(22.5, readBack: false));
        Assert.Equal(1.0, server.Zoom, 6);

        var handler = new LunaControlHandler(link, () => new LunaStatus(
            Connected: link.IsConnected, Width: 0, Height: 0, Fps: 0, Frames: 0, PendingReplies: 0, Angle: null));

        var response = await handler.HandleAsync(new LunaRequest(
            LunaControlCommands.SetZoom, Zoom: 22.5, Lens: "tele"));

        Assert.True(response.Ok, response.Error);
        Assert.Equal(15.0, server.LastZoomRequested ?? double.NaN, 6);   // on the wire: camera units
        Assert.True(server.LastZoomAccepted);
        Assert.Equal(15.0, link.LastZoom, 6);              // the camera's answer, still camera units
        Assert.Contains(22.5.ToString("0.##"), response.Detail ?? "");   // ... reported in display units

        cts.Cancel();
        try { await linkRun; } catch { /* the supervisor loop ends on cancellation */ }
        try { await serverRun; } catch (OperationCanceledException) { }
    }

    // ---------------------------------------------------------------------------------------------
    // Over the pipe, against a deliberately unconnected camera (the state before it joins the WLAN):
    // every answer must be readable, and an out-of-range value must be refused BEFORE anything is sent.
    // ---------------------------------------------------------------------------------------------

    private static (LunaControlServer Server, CameraLink Link, Task Loop, CancellationTokenSource Cts) Start()
    {
        var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1" });
        var handler = new LunaControlHandler(link, () => new LunaStatus(
            Connected: link.IsConnected, Width: 0, Height: 0, Fps: 0, Frames: 0, PendingReplies: 0, Angle: null));
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var server = new LunaControlServer($"lunabridge-zoom-test-{Guid.NewGuid():N}", handler.HandleAsync);
        return (server, link, server.RunAsync(cts.Token), cts);
    }

    [Fact]
    public async Task OutOfRangeZoomIsRefusedWithoutTouchingTheCamera()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            var reply = await client.SetZoomAsync(20.0);

            Assert.NotNull(reply);
            Assert.False(reply!.Ok);
            Assert.Contains("ausserhalb", reply.Error);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Fact]
    public async Task AValueBeyondTheWideWindowIsAcceptedOnceTheTeleLensIsDeclared()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            // 20x is outside the wide window (refused, see the test above) but inside the tele one.
            // The camera is not connected here, so the answer is the link error - the point is that the
            // RANGE GUARD let it through and the refusal no longer mentions "ausserhalb".
            var tele = await client.SetZoomAsync(20.0, lens: "tele");
            Assert.NotNull(tele);
            Assert.False(tele!.Ok);
            Assert.DoesNotContain("ausserhalb", tele.Error);

            // Below the tele window, and the message names the tele window's bounds.
            var tooLow = await client.SetZoomAsync(1.0, lens: "tele");
            Assert.NotNull(tooLow);
            Assert.False(tooLow!.Ok);
            Assert.Contains("ausserhalb", tooLow.Error);
            Assert.Contains("tele", tooLow.Error);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Fact]
    public async Task AZoomWithoutAValueIsRefused()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            // A raw request without Zoom (the client helper always sets one).
            var reply = await client.SendAsync(new LunaRequest(LunaControlCommands.SetZoom));

            Assert.NotNull(reply);
            Assert.False(reply!.Ok);
            Assert.Contains("zoom", reply.Error);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Fact]
    public async Task AnInRangeZoomOnAnOfflineCameraAnswersReadably()
    {
        var (server, link, loop, cts) = Start();
        try
        {
            await using var client = new LunaControlClient(server.PipeName);
            Assert.True(await client.ConnectAsync(TimeSpan.FromSeconds(10)));

            var reply = await client.SetZoomAsync(6.0);

            Assert.NotNull(reply);
            Assert.False(reply!.Ok);
            Assert.Contains("verbunden", reply.Error);
        }
        finally
        {
            await cts.CancelAsync();
            try { await loop; } catch (OperationCanceledException) { }
            await link.DisposeAsync();
        }
    }

    [Fact]
    public async Task TheStatusCarriesTheCamerasOwnZoomReport()
    {
        var link = new CameraLink(new CameraLinkOptions { Host = "127.0.0.1" });
        try
        {
            // Unknown until the camera says something - not "1x", which would be a claim.
            Assert.True(double.IsNaN(link.LastZoom));
        }
        finally { await link.DisposeAsync(); }
    }
}
