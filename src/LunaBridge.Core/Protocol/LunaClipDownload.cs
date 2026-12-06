using System.Net.Http;
using System.Net.Http.Headers;

namespace LunaBridge.Core.Protocol;

/// <summary>
/// Das Ergebnis eines Downloads von der Kamera — oder der Grund, warum keiner draus wurde. Der Pfad
/// steht nur da, wenn die Datei wirklich vollstaendig liegt: geschrieben wird zuerst nach
/// <c>….part</c> und erst danach umbenannt (siehe <see cref="LunaClipDownload"/>), damit eine halbe
/// Datei nie wie eine fertige aussieht.
/// </summary>
public sealed record LunaClipDownloadResult(bool Ok, string? Path, long Bytes, string? Error);

/// <summary>
/// Holt Aufnahmen ueber den Dateidienst der Kamera auf den Rechner (Block B, Punkt 6). Die Kamera
/// liefert ihre Dateien per HTTP unter <see cref="LunaClipFiles.CameraIp"/>; die Steuerbefehle
/// (cmd 13/38) liefern nur die Liste, nicht die Daten. Gemessen am 06.12.2026: Dateien liegen als
/// <c>/DCIM/Camera01/VID_*.mp4</c> und daneben dieselbe Aufnahme als <c>LRV_*.lrv</c>.
/// </summary>
public static class LunaClipDownload
{
    /// <summary>
    /// Groesse per HTTP-Anfrage — nur dafuer da, die Liste vor dem Herunterladen zu zeigen.
    /// Null heisst "die Kamera hat keine Laenge genannt", nicht "Datei gibt es nicht".
    /// <para>
    /// Gemessen an der echten Kamera am 06.12.2026: <c>HEAD</c> antwortet <c>405 Not Allowed</c>
    /// (nginx 1.24.0) — eine Groessenabfrage per Kopf funktioniert dort also grundsaetzlich nicht.
    /// Deshalb wird ein Range-Request ueber genau ein Byte geschickt: die Kamera antwortet mit
    /// <c>206 Partial Content</c> und <c>Content-Range: bytes 0-0/&lt;Gesamtgroesse&gt;</c>. Antwortet
    /// ein anderer Server doch mit <c>200</c> und ignoriert das Range, zaehlt dessen Content-Length.
    /// Der Koerper wird nie gelesen (<see cref="HttpCompletionOption.ResponseHeadersRead"/>), es
    /// gehen also nur die Kopfzeilen ueber die Leitung.
    /// </para>
    /// </summary>
    public static async Task<long?> TryGetSizeAsync(
        HttpClient http, string uri, string cameraIp = LunaClipFiles.CameraIp,
        TimeSpan? timeout = null, CancellationToken ct = default)
    {
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(timeout ?? TimeSpan.FromSeconds(5));
            using var request = new HttpRequestMessage(HttpMethod.Get, LunaClipFiles.HttpUrlFor(uri, cameraIp));
            request.Headers.Range = new RangeHeaderValue(0, 0);
            using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token);
            if (!response.IsSuccessStatusCode) return null;

            // Bei 206 steht die Gesamtgroesse hinter dem Schraegstrich; Content-Length waere hier 1.
            return response.Content.Headers.ContentRange?.Length
                ?? response.Content.Headers.ContentLength;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException or UriFormatException)
        {
            return null;
        }
    }

    /// <summary>
    /// Laedt die Nutzdatei einer Aufnahme nach <paramref name="folder"/>.
    /// <para>
    /// Geschrieben wird nach <c>&lt;Ziel&gt;.part</c> und erst nach dem letzten Byte umbenannt: ein
    /// Abbruch (Kamera weg, Kabel raus) laesst also eine erkennbar unfertige <c>.part</c> liegen und
    /// keine vollstaendig aussehende, halbe MP4. Ein Name, der schon belegt ist, bekommt
    /// <c> (1)</c> angehaengt, damit ein zweiter Download nichts ueberschreibt.
    /// </para>
    /// </summary>
    public static async Task<LunaClipDownloadResult> DownloadAsync(
        HttpClient http, LunaClipFiles.LunaRecording recording, string folder,
        string cameraIp = LunaClipFiles.CameraIp, IProgress<double>? progress = null,
        CancellationToken ct = default)
    {
        if (recording is null) throw new ArgumentNullException(nameof(recording));
        if (string.IsNullOrWhiteSpace(folder)) return new LunaClipDownloadResult(false, null, 0, "kein Zielordner");
        if (!Directory.Exists(folder)) return new LunaClipDownloadResult(false, null, 0, $"Ordner gibt es nicht: {folder}");

        var fileName = LunaClipFiles.SafeFileName(recording.Uri);
        var target = LunaClipFiles.UniqueTargetPath(folder, fileName);
        var part = target + ".part";
        var url = LunaClipFiles.HttpUrlFor(recording.Uri, cameraIp);

        try
        {
            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!response.IsSuccessStatusCode)
                return new LunaClipDownloadResult(false, null, 0, $"die Kamera antwortet {(int)response.StatusCode} auf {url}");

            var expected = response.Content.Headers.ContentLength;
            long written = 0;
            await using (var source = await response.Content.ReadAsStreamAsync(ct))
            await using (var sink = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None,
                                                   81920, useAsync: true))
            {
                var buffer = new byte[81920];
                int read;
                while ((read = await source.ReadAsync(buffer, ct)) > 0)
                {
                    await sink.WriteAsync(buffer.AsMemory(0, read), ct);
                    written += read;
                    if (expected is > 0)
                        progress?.Report((double)written / expected.Value);
                    else if ((written & 0xFFFFF) == 0)      // ohne Laengenangabe im Megabyte-Takt melden
                        progress?.Report(-1);
                }
            }

            // Unvollstaendig heisst: nicht umbenennen. Die .part bleibt als Beweis liegen.
            if (expected is > 0 && written != expected.Value)
                return new LunaClipDownloadResult(false, null, written,
                    $"abgebrochen: {written} von {expected} Bytes");

            File.Move(part, target, overwrite: true);
            progress?.Report(1);
            return new LunaClipDownloadResult(true, target, written, null);
        }
        catch (OperationCanceledException)
        {
            TryDelete(part);
            return new LunaClipDownloadResult(false, null, 0, "abgebrochen");
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException)
        {
            TryDelete(part);
            return new LunaClipDownloadResult(false, null, 0, ex.Message);
        }
    }

    /// <summary>
    /// Groesse menschenlesbar — delegiert nur an <see cref="LunaClipFiles.FormatSize"/>, damit der
    /// Browser und das Protokoll dieselbe Schreibweise benutzen.
    /// </summary>
    public static string FormatSize(long? bytes) => LunaClipFiles.FormatSize(bytes);

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch (IOException) { /* dann bleibt sie eben */ }
    }
}
