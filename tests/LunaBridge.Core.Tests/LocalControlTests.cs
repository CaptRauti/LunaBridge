using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using LunaBridge.Core.Http;
using Xunit;

namespace LunaBridge.Core.Tests;

public class LocalControlTests
{
    // ------------------------------------------------------------------ Wegewahl (ohne Netz)

    [Theory]
    [InlineData("GET", "/api/status", LocalControlAction.Status)]
    [InlineData("get", "/api/status", LocalControlAction.Status)]
    [InlineData("GET", "/api/status/", LocalControlAction.Status)]
    [InlineData("GET", "/api/status?x=1", LocalControlAction.Status)]
    [InlineData("POST", "/api/preset/1", LocalControlAction.RecallPreset)]
    [InlineData("POST", "/api/preset/6", LocalControlAction.RecallPreset)]
    [InlineData("POST", "/api/preset/3/", LocalControlAction.RecallPreset)]
    [InlineData("POST", "/api/recording/start", LocalControlAction.RecordingStart)]
    [InlineData("POST", "/api/recording/stop", LocalControlAction.RecordingStop)]
    [InlineData("POST", "/api/recording/toggle", LocalControlAction.RecordingToggle)]
    [InlineData("POST", "/api/tracking/toggle", LocalControlAction.TrackingToggle)]
    [InlineData("POST", "/api/replay/save", LocalControlAction.ReplaySave)]
    public void KnownCallsAreRecognised(string method, string path, LocalControlAction expected)
        => Assert.Equal(expected, LocalControlRoutes.Parse(method, path).Action);

    [Fact]
    public void TheSlotOfAPresetCallIsCarried()
    {
        Assert.Equal(3, LocalControlRoutes.Parse("POST", "/api/preset/3").Slot);
        Assert.Equal(6, LocalControlRoutes.Parse("POST", "/api/preset/6").Slot);
        // Ein anderer Aufruf hat keinen Slot - 0 heisst hier "keiner", nie "Slot 1".
        Assert.Equal(0, LocalControlRoutes.Parse("GET", "/api/status").Slot);
    }

    [Theory]
    [InlineData("/api/preset/0")]
    [InlineData("/api/preset/7")]
    [InlineData("/api/preset/03")]
    [InlineData("/api/preset/abc")]
    [InlineData("/api/preset/")]
    [InlineData("/api/preset/3x")]
    public void AnImpossibleSlotIsItsOwnAnswer(string path)
        => Assert.Equal(LocalControlAction.BadSlot, LocalControlRoutes.Parse("POST", path).Action);

    [Theory]
    [InlineData("/api/nope")]
    [InlineData("/api")]
    [InlineData("/")]
    [InlineData("/index.html")]
    [InlineData("/api/presets/3")]   // Plural: nicht dieselbe Sache, also nicht raten
    [InlineData("/api/recording")]
    public void UnknownPathsAreNotFound(string path)
        => Assert.Equal(LocalControlAction.NotFound, LocalControlRoutes.Parse("POST", path).Action);

    [Theory]
    [InlineData("GET", "/api/preset/3")]
    [InlineData("GET", "/api/recording/start")]
    [InlineData("GET", "/api/tracking/toggle")]
    [InlineData("GET", "/api/replay/save")]
    [InlineData("POST", "/api/status")]        // Status ist lesend, ein POST darauf ist ein Irrtum
    [InlineData("PUT", "/api/status")]
    [InlineData("DELETE", "/api/preset/2")]
    public void TheWrongVerbIsRefusedWithMethodNotAllowed(string method, string path)
        => Assert.Equal(LocalControlAction.MethodNotAllowed, LocalControlRoutes.Parse(method, path).Action);

    // ------------------------------------------------------------------ Endpoint am Draht

    [Fact]
    public async Task TheEndpointAnswersStatusPresetAndErrors()
    {
        var calls = new List<LocalControlRequest>();
        var port = FreePort();

        using var server = new LocalControlServer(port, request =>
        {
            lock (calls) calls.Add(request);
            return Task.FromResult(request.Action switch
            {
                LocalControlAction.Status => LocalControlReply.Ok(new LocalControlStatus
                {
                    Camera = "Luna 1",
                    Connected = true,
                    Recording = true,
                    RecordingSeconds = 42,
                    Tracking = true,
                    Tally = "program",
                    ActivePreset = 3,
                    ActivePresetName = "Kanzel",
                    Presets = "1 Eingang, 3 Kanzel",
                }),
                LocalControlAction.RecallPreset => LocalControlReply.Ok(
                    new LocalControlDone(true, "Preset angefahren", request.Slot)),
                _ => LocalControlReply.Ok(new LocalControlDone()),
            });
        });

        Assert.True(server.TryStart(out var reason), reason);

        using var http = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}") };

        // Status: 200 mit JSON, aus dem ein Stream-Deck-Plugin die Felder direkt liest.
        var status = await http.GetAsync("/api/status");
        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        Assert.Equal("application/json; charset=utf-8", status.Content.Headers.ContentType!.ToString());
        using (var doc = JsonDocument.Parse(await status.Content.ReadAsStringAsync()))
        {
            var root = doc.RootElement;
            Assert.True(root.GetProperty("Ok").GetBoolean());
            Assert.True(root.GetProperty("Connected").GetBoolean());
            Assert.Equal(42, root.GetProperty("RecordingSeconds").GetInt32());
            Assert.Equal("program", root.GetProperty("Tally").GetString());
            Assert.Equal(3, root.GetProperty("ActivePreset").GetInt32());
            Assert.Equal("Kanzel", root.GetProperty("ActivePresetName").GetString());
        }

        // Preset: der Slot kommt durch.
        var preset = await http.PostAsync("/api/preset/3", null);
        Assert.Equal(HttpStatusCode.OK, preset.StatusCode);
        lock (calls) Assert.Contains(new LocalControlRequest(LocalControlAction.RecallPreset, 3), calls);

        // Ein unmoeglicher Slot wird abgewiesen und erreicht die Anwendung gar nicht.
        var bad = await http.PostAsync("/api/preset/9", null);
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
        lock (calls) Assert.DoesNotContain(calls, c => c.Action == LocalControlAction.BadSlot);

        // Falsches Verb, unbekannter Pfad: beides eine klare Absage statt eines leeren 200.
        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await http.GetAsync("/api/recording/start")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.PostAsync("/api/nope", null)).StatusCode);

        // Und der Query-String stoert nicht.
        Assert.Equal(HttpStatusCode.OK, (await http.PostAsync("/api/preset/2/?x=1", null)).StatusCode);

        // Fehlerantworten sind ebenfalls JSON - curl | jq bricht nicht an einer HTML-Seite ab.
        using var failure = JsonDocument.Parse(await (await http.PostAsync("/api/preset/9", null)).Content.ReadAsStringAsync());
        Assert.False(failure.RootElement.GetProperty("Ok").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(failure.RootElement.GetProperty("Error").GetString()));

        server.Stop();
    }

    [Fact]
    public async Task AThrowingHandlerBecomesA500AndNotACrash()
    {
        var port = FreePort();
        using var server = new LocalControlServer(port, _ => throw new InvalidOperationException("kaputt"));
        Assert.True(server.TryStart(out var reason), reason);

        using var http = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}") };
        var response = await http.GetAsync("/api/status");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Contains("kaputt", doc.RootElement.GetProperty("Error").GetString());

        server.Stop();
    }

    [Fact]
    public void StartingTwiceIsHarmlessAndAUsedPortIsReported()
    {
        var port = FreePort();
        using var first = new LocalControlServer(port, _ => Task.FromResult(LocalControlReply.Ok(new LocalControlDone())));
        Assert.True(first.TryStart(out var reason), reason);
        Assert.True(first.Running);

        // Zweiter Start auf demselben Objekt: kein zweiter Listener.
        Assert.True(first.TryStart(out _));

        // Ein anderer Prozess (hier: ein zweiter Server) auf demselben Port bekommt eine Begruendung
        // statt einer Ausnahme - der Schalter in den Einstellungen soll eine Meldung zeigen.
        using var second = new LocalControlServer(port, _ => Task.FromResult(LocalControlReply.Ok(new LocalControlDone())));
        Assert.False(second.TryStart(out var secondReason));
        Assert.False(string.IsNullOrWhiteSpace(secondReason));

        first.Stop();
        Assert.False(first.Running);

        // Nach dem Stoppen ist der Port wieder frei.
        Assert.True(second.TryStart(out var retryReason), retryReason);
        second.Stop();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(70000)]
    public void AnImpossiblePortIsRefusedAtConstruction(int port)
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new LocalControlServer(port, _ => Task.FromResult(LocalControlReply.Ok(new LocalControlDone()))));

    [Fact]
    public void TheStatusJsonLeavesOutWhatIsUnknownInsteadOfInventingZeroes()
    {
        // "unbekannt" und "0 %" sind verschiedene Aussagen - ein leeres Feld ist die ehrliche Form.
        var json = new LocalControlStatus { Camera = "Luna 1", Connected = true }.ToJson();

        Assert.Contains("\"Camera\":\"Luna 1\"", json);
        Assert.DoesNotContain("BatteryPercent", json);
        Assert.DoesNotContain("SdFreeBytes", json);
        Assert.DoesNotContain("Temperature", json);
        Assert.Contains("\"Ok\":true", json);
    }

    private static int FreePort()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        return port;
    }
}
