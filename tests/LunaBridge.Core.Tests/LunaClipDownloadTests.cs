using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Der Download von der Kamera (Block B, Punkt 6) gegen einen lokalen HTTP-Server, der sich wie der
/// Dateidienst der Kamera verhaelt. Geprueft wird, was der Nutzer am Ende merkt: liegt die Datei
/// <b>vollstaendig</b> da, stimmt sie <b>Byte fuer Byte</b> ueberein, und ein Abbruch hinterlaesst
/// keine Datei, die wie eine fertige aussieht.
/// </summary>
public class LunaClipDownloadTests : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly string _root = Path.Combine(Path.GetTempPath(), "lunabridge-clip-test", Guid.NewGuid().ToString("N"));
    private readonly string _url;
    private readonly string _host;
    private readonly CancellationTokenSource _cts = new();

    public LunaClipDownloadTests()
    {
        Directory.CreateDirectory(_root);
        // Freier Port, dann erst binden - die Kamera-IP steht hier absichtlich nicht zur Debatte.
        var port = FreePort();
        _url = $"http://127.0.0.1:{port}/";
        _host = $"127.0.0.1:{port}";
        _listener.Prefixes.Add(_url);
        _listener.Start();
        _ = ServeAsync();
    }

    private static int FreePort()
    {
        var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        return port;
    }

    /// <summary>
    /// Antwortet so, wie der Dateidienst der echten Kamera am 06.12.2026 gemessen wurde:
    /// <c>HEAD</c> wird mit <c>405 Not Allowed</c> abgelehnt (nginx), ein Range-Request bekommt
    /// <c>206</c> samt <c>Content-Range: bytes a-b/Gesamt</c>, ein normaler Abruf die ganze Datei.
    /// Damit haengt der Test an derselben Zusage wie der echte Download.
    /// </summary>
    private async Task ServeAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            HttpListenerContext context;
            try { context = await _listener.GetContextAsync(); }
            catch (Exception) { return; }

            var path = context.Request.Url!.AbsolutePath;
            var name = Path.GetFileName(path);
            var payload = File.Exists(Path.Combine(_root, name)) ? await File.ReadAllBytesAsync(Path.Combine(_root, name)) : null;

            if (path.Contains("fehlt", StringComparison.Ordinal) || payload is null)
            {
                context.Response.StatusCode = 404;
            }
            else if (context.Request.HttpMethod == "HEAD")
            {
                context.Response.StatusCode = 405;             // wie die Kamera: Groesse nur per Range
            }
            else if (context.Request.Headers["Range"] is { Length: > 0 } range)
            {
                var (from, to) = ParseRange(range, payload.Length);
                context.Response.StatusCode = 206;
                context.Response.AddHeader("Content-Range", $"bytes {from}-{to}/{payload.Length}");
                context.Response.ContentLength64 = to - from + 1;
                await context.Response.OutputStream.WriteAsync(payload.AsMemory((int)from, (int)(to - from + 1)));
            }
            else
            {
                context.Response.StatusCode = 200;
                context.Response.AddHeader("Accept-Ranges", "bytes");
                context.Response.ContentLength64 = payload.Length;
                await context.Response.OutputStream.WriteAsync(payload);
            }
            context.Response.Close();
        }
    }

    /// <summary>Liest <c>bytes=a-b</c>; offene Enden bedeuten "bis zum Ende" (wie beim echten Server).</summary>
    private static (long From, long To) ParseRange(string header, long length)
    {
        var spec = header["bytes=".Length..].Split(',')[0];
        var parts = spec.Split('-');
        var from = parts[0].Length > 0 ? long.Parse(parts[0]) : 0;
        var to = parts.Length > 1 && parts[1].Length > 0 ? long.Parse(parts[1]) : length - 1;
        return (from, Math.Min(to, length - 1));
    }

    private void ServeFile(string name, byte[] bytes) => File.WriteAllBytes(Path.Combine(_root, name), bytes);

    public void Dispose()
    {
        _cts.Cancel();
        try { _listener.Stop(); } catch (Exception) { }
        try { Directory.Delete(_root, recursive: true); } catch (Exception) { }
    }

    private static LunaClipFiles.LunaRecording Recording(string uri) =>
        new(LunaClipFiles.SafeFileName(uri), uri, null, null, false, 0);

    [Fact]
    public async Task DownloadWritesTheFileByteForByte()
    {
        var bytes = RandomNumberGenerator.GetBytes(300_000);
        ServeFile("VID_20261204_224452_039.mp4", bytes);
        var target = Path.Combine(_root, "ziel");
        Directory.CreateDirectory(target);

        using var http = new HttpClient();
        var seen = new List<double>();
        var result = await LunaClipDownload.DownloadAsync(
            http, Recording("/DCIM/Camera01/VID_20261204_224452_039.mp4"), target, _host,
            new Progress<double>(seen.Add));

        Assert.True(result.Ok, result.Error);
        Assert.Equal(bytes.Length, result.Bytes);

        var written = await File.ReadAllBytesAsync(result.Path!);
        Assert.Equal(SHA256.HashData(bytes), SHA256.HashData(written));
        Assert.EndsWith("VID_20261204_224452_039.mp4", result.Path);
        Assert.False(File.Exists(result.Path + ".part"));      // nichts Unfertiges bleibt liegen
        Assert.Equal(1, seen[^1]);                            // Fortschritt endet bei 100 %
    }

    [Fact]
    public async Task SecondDownloadDoesNotOverwriteTheFirst()
    {
        ServeFile("VID_20261204_224452_039.mp4", new byte[1024]);
        var target = Path.Combine(_root, "ziel2");
        Directory.CreateDirectory(target);

        using var http = new HttpClient();
        var uri = "/DCIM/Camera01/VID_20261204_224452_039.mp4";
        var first = await LunaClipDownload.DownloadAsync(http, Recording(uri), target, _host);
        var second = await LunaClipDownload.DownloadAsync(http, Recording(uri), target, _host);

        Assert.True(first.Ok && second.Ok);
        Assert.NotEqual(first.Path, second.Path);
        Assert.EndsWith("VID_20261204_224452_039 (1).mp4", second.Path);
    }

    [Fact]
    public async Task AMissingFileLeavesNothingBehind()
    {
        var target = Path.Combine(_root, "ziel3");
        Directory.CreateDirectory(target);

        using var http = new HttpClient();
        var result = await LunaClipDownload.DownloadAsync(
            http, Recording("/DCIM/Camera01/VID_gibtsnicht.mp4"), target, _host);

        Assert.False(result.Ok);
        Assert.Contains("404", result.Error);
        Assert.Empty(Directory.GetFiles(target));              // keine Reste, auch keine .part
    }

    [Fact]
    public async Task AnUnknownTargetFolderIsAnErrorAndNotAResult()
    {
        using var http = new HttpClient();
        var result = await LunaClipDownload.DownloadAsync(
            http, Recording("/DCIM/Camera01/VID_20261204_224452_039.mp4"),
            Path.Combine(_root, "gibtsnicht"), _host);

        Assert.False(result.Ok);
        Assert.Contains("Ordner", result.Error);
    }

    [Fact]
    public async Task TheSizeComesFromARangeRequestBecauseHeadIsRefused()
    {
        // Genau der gemessene Fall: die Kamera weist HEAD mit 405 ab, die Groesse steckt in
        // "Content-Range: bytes 0-0/4096". Ein HEAD-basierter Weg lieferte hier immer null.
        ServeFile("VID_20261204_224452_039.mp4", new byte[4096]);
        using var http = new HttpClient();

        Assert.Equal(4096, await LunaClipDownload.TryGetSizeAsync(
            http, "/DCIM/Camera01/VID_20261204_224452_039.mp4", _host));
        Assert.Null(await LunaClipDownload.TryGetSizeAsync(
            http, "/DCIM/Camera01/VID_gibtsnicht.mp4", _host));
    }

    [Fact]
    public async Task AServerThatRefusesEverythingGivesNoSizeInsteadOfAnException()
    {
        // Kein Absturz, wenn die Kamera gerade weg ist: "Groesse unbekannt" ist ein zulaessiger
        // Zustand der Liste, kein Fehler.
        using var http = new HttpClient();
        Assert.Null(await LunaClipDownload.TryGetSizeAsync(
            http, "/DCIM/Camera01/VID_x.mp4", "127.0.0.1:1", TimeSpan.FromMilliseconds(400)));
    }
}
