using System.Net;
using System.Net.Sockets;
using System.Text;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Mock;

/// <summary>
/// A fake Luna Ultra that speaks just enough UCD2 to exercise the client end to
/// end without hardware: it greets, answers control commands with 200, and on
/// "start live" (cmd 1) streams the supplied access units as type-1 media frames
/// (substream 0x20), timestamps 40 ms apart (25 fps).
/// <para>
/// Zoom (option type 53) is answered for real, including the device's hard limit: the camera takes
/// 1.0..15.0 and <b>ignores</b> anything outside instead of clamping it (measured: 14.53x arrived,
/// 15.02x was dropped). A SET outside that range therefore gets an empty success list, which is how
/// the real camera distinguishes an applied value from a swallowed one.
/// </para>
/// </summary>
public sealed class MockCameraServer : IAsyncDisposable
{
    private readonly TcpListener _listener;
    private readonly IReadOnlyList<byte[]> _accessUnits;
    private readonly object _writeLock = new();
    private readonly object _zoomLock = new();
    private readonly object _imageLock = new();
    private TcpClient? _client;
    private NetworkStream? _stream;
    private byte _seq;
    private readonly List<ushort> _codes = new();
    private double _zoom = 1.0;
    private double? _lastZoomRequested;
    private bool _lastZoomAccepted;
    private ImageSettings _image = new();
    private int _imageSets;

    public int Port { get; }

    /// <summary>The zoom the fake camera holds, in <b>camera</b> units (1.0..15.0).</summary>
    public double Zoom { get { lock (_zoomLock) return _zoom; } }

    /// <summary>The image settings page the fake camera holds - what a read-back sees.</summary>
    public ImageSettings Image { get { lock (_imageLock) return _image; } }

    /// <summary>How many image pages arrived. Lets a test see that the read-back costs no extra SETs.</summary>
    public int ImageSets { get { lock (_imageLock) return _imageSets; } }

    /// <summary>
    /// How long the fake camera takes to adopt the fields the real one adopts late (white balance,
    /// metering, sharpness). 0 means at once. With a delay set, the first read-back after a SET still
    /// shows the old page - which is the bug the settle loop guards against.
    /// </summary>
    public TimeSpan ImageLateDelay { get; set; } = TimeSpan.Zero;

    /// <summary>The last zoom that arrived on the wire, in camera units - what a test asserts on to see
    /// whether display units were converted before sending.</summary>
    public double? LastZoomRequested { get { lock (_zoomLock) return _lastZoomRequested; } }

    /// <summary>Whether that last zoom was inside the wall and therefore applied.</summary>
    public bool LastZoomAccepted { get { lock (_zoomLock) return _lastZoomAccepted; } }

    /// <summary>Control command codes the client sent, in order (test diagnostics).</summary>
    public IReadOnlyList<ushort> ReceivedCodes { get { lock (_codes) return _codes.ToArray(); } }
    public int CountOf(ushort code) { lock (_codes) return _codes.Count(c => c == code); }

    /// <summary>True when cmd 118 arrived with body {1:1} - the app's "fold the head" signal.</summary>
    public bool ReceivedGimbalFold { get; private set; }
    public int FrameIntervalMs { get; init; } = 40;
    public bool LoopStream { get; init; }
    public byte VideoSubtype { get; init; } = LunaMediaSubtype.Video;

    /// <summary>
    /// Was auf der echten Karte liegt (Block B, Punkt 6). Voreinstellung: zwei Aufnahmen in der
    /// Reihenfolge, die die echte Kamera geliefert hat — Low-Resolution-Kopie zuerst, Nutzdatei
    /// danach, neueste Aufnahme zuerst. Ein Test darf die Liste ersetzen.
    /// </summary>
    public IReadOnlyList<string> CardFiles { get; set; } = new[]
    {
        "/DCIM/Camera01/LRV_20261204_224452_039.lrv",
        "/DCIM/Camera01/VID_20261204_224452_039.mp4",
        "/DCIM/Camera01/LRV_20260812_175842_001.lrv",
        "/DCIM/Camera01/VID_20260812_175842_001.mp4",
    };

    /// <summary>
    /// Ob die Kamera auf <c>GET_FILEINFO_LIST</c> (cmd 38) mit Datum/Dauer antwortet. Die echte Kamera
    /// tat das am 06.12.2026 <b>nicht</b> — mit <c>false</c> laesst sich dieser Fall nachstellen.
    /// </summary>
    public bool AnswerFileInfo { get; set; } = true;

    /// <summary>Dauer, die der Mock fuer jede Aufnahme meldet (nur cmd 38 kann sie liefern).</summary>
    public int CardClipDurationMs { get; set; } = 12_000;

    public MockCameraServer(int port, IReadOnlyList<byte[]> accessUnits)
    {
        _accessUnits = accessUnits;
        _listener = new TcpListener(IPAddress.Loopback, port);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
    }

    /// <summary>Small synthetic access units - enough to test transport framing.</summary>
    public static IReadOnlyList<byte[]> SyntheticAccessUnits(int count = 10)
    {
        var list = new List<byte[]>(count);
        for (int i = 0; i < count; i++)
        {
            var nal = new byte[16];
            nal[0] = 0; nal[1] = 0; nal[2] = 0; nal[3] = 1; // start code
            nal[4] = 0x26; // HEVC NAL header (IDR_W_RADL-ish)
            nal[5] = 0x80; // first_slice_segment_in_pic_flag set
            for (int k = 6; k < nal.Length; k++) nal[k] = (byte)(i * 17 + k);
            list.Add(nal);
        }
        return list;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        using var client = await _listener.AcceptTcpClientAsync(ct);
        _client = client;
        _stream = client.GetStream();
        var parser = new Ucd2StreamParser();
        var readBuf = new byte[64 * 1024];
        Task? streaming = null;

        SendFrame(Ucd2FrameType.Stream, ReadOnlySpan<byte>.Empty); // empty greeting (type 05)

        try
        {
            while (!ct.IsCancellationRequested)
            {
                int n = await _stream.ReadAsync(readBuf, ct);
                if (n == 0) break;
                parser.Append(readBuf.AsSpan(0, n));
                while (parser.TryRead(out var frame) && frame is not null)
                {
                    if (!LunaMessage.TryParse(frame, out var msg) || msg is null) continue;
                    lock (_codes) _codes.Add(msg.Code);
                    if (msg.Code == LunaCommands.WakeGimbal && msg.Payload.Length == 2
                        && msg.Payload[0] == 0x08 && msg.Payload[1] == 0x01)
                        ReceivedGimbalFold = true;

                    byte[] reply = msg.Code switch
                    {
                        LunaCommands.SetPhotographyOptions => ApplyPhotographySet(msg.Payload),
                        LunaCommands.GetPhotographyOptions => PhotographyReport(msg.Payload),
                        LunaCommands.GetFileList => FileListReport(),
                        LunaCommands.GetFileInfoList => AnswerFileInfo ? FileInfoReport() : Array.Empty<byte>(),
                        LunaTracking.SetPresetComposition => ApplyCompositionSet(msg.Payload),
                        LunaTracking.GetPresetComposition => DropCompositionToCentre(),
                        _ => Array.Empty<byte>(),
                    };

                    // Reply 200 with the same message id (response flag cleared). Auf ein
                    // SET_PRESET_COMPOSITION antwortet die echte Kamera mit code=200 OHNE Rechteck -
                    // und sie meldet die Komposition danach auch nicht selbst nach (gemessen am
                    // 07.12.2026: keine 8318-Meldung). Der Mock bildet genau das nach; ein Rueckgriff
                    // auf ein zurueckgemeldetes Rechteck faellt damit hier auf, statt am Geraet.
                    if (msg.Code != LunaTracking.SetPresetComposition || AcknowledgeCompositionSet)
                    {
                        var body = LunaCommands.BuildMessageBody(
                            LunaCommands.ResponseOk, msg.MessageId, reply, request: false);
                        SendFrame(Ucd2FrameType.Message, body);
                    }

                    if (msg.Code == LunaCommands.StartLive)
                        streaming ??= Task.Run(() => StreamVideoAsync(ct), ct);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }

        if (streaming is not null)
        {
            try { await streaming; }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
        }
    }

    /// <summary>
    /// Die Kartenliste in der Form, die die echte Kamera schickt (gemessen am 06.12.2026):
    /// wiederholtes Feld 1 mit den Pfaden, Feld 2 mit der Anzahl der Dateien — <b>kein</b> Feld 3.
    /// </summary>
    private byte[] FileListReport()
    {
        var files = CardFiles;
        var o = new List<byte>();
        foreach (var path in files)
            ProtoVarint.WriteBytesField(o, 1, Encoding.UTF8.GetBytes(path));
        ProtoVarint.WriteField(o, 2, (ulong)files.Count);
        return o.ToArray();
    }

    /// <summary>
    /// Datum und Dauer je Datei (<c>FileInfo</c> in Feld 1, Metadaten-Blob in Feld 2) — die einzige
    /// Quelle dafuer. Das Datum leitet der Mock aus dem Dateinamen ab, damit er dieselben Werte
    /// zeigt wie die echte Karte.
    /// </summary>
    private byte[] FileInfoReport()
    {
        var o = new List<byte>();
        foreach (var path in CardFiles)
        {
            long created = LunaClipFiles.TryParseCreatedFromName(LunaClipFiles.SafeFileName(path), out var at)
                ? at.ToUnixTimeMilliseconds()
                : 0;

            var meta = new List<byte>();
            ProtoVarint.WriteField(meta, 1, (ulong)created);
            ProtoVarint.WriteField(meta, 2, (ulong)CardClipDurationMs);
            ProtoVarint.WriteField(meta, 4, (ulong)LunaQuickShareFileType.Common);
            ProtoVarint.WriteField(meta, 3, LunaMediaSubtype.Video);

            var fileInfo = new List<byte>();
            ProtoVarint.WriteBytesField(fileInfo, 1, Encoding.UTF8.GetBytes(path));
            ProtoVarint.WriteBytesField(fileInfo, 2, meta.ToArray());
            ProtoVarint.WriteBytesField(o, 1, fileInfo.ToArray());
        }
        ProtoVarint.WriteField(o, 2, (ulong)CardFiles.Count);
        return o.ToArray();
    }

    /// <summary>
    /// Applies a <c>SET_PRESET_COMPOSITION</c> (cmd 244) the way the device does: the rectangle is taken
    /// and <b>not</b> echoed in the command's reply — the camera reports it afterwards as its own
    /// notification (8318). The body of the command is <c>{1: Zeitstempel, 2: x, 3: y, 4: w, 5: h}</c>
    /// (all floats, normalised), while the notification carries <c>TrackRect{1: x, 2: y, 3: w, 4: h}</c>.
    /// </summary>
    private byte[] ApplyCompositionSet(ReadOnlySpan<byte> payload)
    {
        if (TryReadRectFields(payload, timestampFirst: true) is { } rect)
        {
            lock (_compositionLock) { _composition = rect; _compositionSets++; }
        }
        return Array.Empty<byte>();
    }

    /// <summary>
    /// <c>GET_PRESET_COMPOSITION</c> (cmd 245) - <b>kein reines Lesen</b>: die Kamera setzt dabei ihre
    /// eigene Voreinstellung (Mitte) und hebt eine zuvor gesetzte Stelle auf. Genau das hat den
    /// Regler in der Oberflaeche zum Springen gebracht; der Mock bildet es nach, damit ein
    /// Rueckgriff auf 245 in einem Test auffaellt statt erst am Geraet.
    /// </summary>
    private byte[] DropCompositionToCentre()
    {
        var centre = (X: 0.5, Y: 0.5, W: 0.25, H: 0.25);
        lock (_compositionLock) { _composition = centre; }
        return CompositionReportBody(centre);
    }

    /// <summary>Das Rechteck in der Form, in der die Kamera es selbst meldet (<c>TrackRect{1..4}</c>).</summary>
    private static byte[] CompositionReportBody((double X, double Y, double W, double H) rect)
    {
        var o = new List<byte>(20);
        ProtoVarint.WriteFloatField(o, 1, (float)rect.X);
        ProtoVarint.WriteFloatField(o, 2, (float)rect.Y);
        ProtoVarint.WriteFloatField(o, 3, (float)rect.W);
        ProtoVarint.WriteFloatField(o, 4, (float)rect.H);
        return o.ToArray();
    }

    /// <summary>
    /// Liest <c>x, y, w, h</c> aus einem Kompositions-Body: beim Befehl liegen sie in Feld 2..5
    /// (Feld 1 ist der Zeitstempel), in einer Meldung in Feld 1..4.
    /// </summary>
    private static (double X, double Y, double W, double H)? TryReadRectFields(
        ReadOnlySpan<byte> payload, bool timestampFirst)
    {
        var shift = timestampFirst ? 1 : 0;
        var x = 0d; var y = 0d; var w = 0d; var h = 0d; var any = false;
        var pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out var field, out var wire)) break;
            if (wire == 5)
            {
                if (!ProtoVarint.TryReadFloatAt(payload, ref pos, out var f)) break;
                if (field == 1 + shift) { x = f; any = true; }
                else if (field == 2 + shift) { y = f; any = true; }
                else if (field == 3 + shift) { w = f; any = true; }
                else if (field == 4 + shift) { h = f; any = true; }
            }
            else if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out _)) break;
            }
            else break;
        }
        return any ? (x, y, w, h) : null;
    }

    private readonly object _compositionLock = new();
    private (double X, double Y, double W, double H) _composition = (0.5, 0.5, 0.25, 0.25);
    private int _compositionSets;

    /// <summary>Die Stelle, auf der die Kamera steht (Mitte, solange nichts gesetzt wurde).</summary>
    public (double X, double Y, double W, double H) CompositionNow()
    {
        lock (_compositionLock) return _composition;
    }

    /// <summary>Wie oft die Komposition gesetzt wurde - ein zweiter Befehl ohne Aenderung faellt damit auf.</summary>
    public int CompositionSets { get { lock (_compositionLock) return _compositionSets; } }

    /// <summary>
    /// Ob die Kamera den Kompositions-Befehl quittiert (<c>code=200</c> ohne Rechteck, wie am Geraet
    /// gemessen). Auf <c>false</c> gesetzt bleibt die Quittung aus - dann darf ein Aufrufer die Stelle
    /// nicht als abgeschickt behandeln.
    /// </summary>
    public bool AcknowledgeCompositionSet { get; set; } = true;

    /// <summary>Applies a <c>SET_PHOTOGRAPHY_OPTIONS</c> the way the device does: 1.0..15.0 is taken, anything
    /// outside is ignored rather than clamped (measured: 14.53x arrived, 15.02x was dropped). The reply
    /// is the success list - empty when nothing was applied, which is how a caller can tell an accepted
    /// zoom from a swallowed one.
    /// </summary>
    private byte[] ApplyZoomSet(ReadOnlySpan<byte> payload)
    {
        bool asked = LunaPhotography.TryParseZoomScale(payload, out double zoom);
        bool accepted = asked && zoom >= LunaPhotography.ZoomMin && zoom <= LunaPhotography.ZoomMax;
        lock (_zoomLock)
        {
            _lastZoomRequested = asked ? zoom : null;
            _lastZoomAccepted = accepted;
            if (accepted) _zoom = zoom;
        }
        if (!accepted) return Array.Empty<byte>();
        var o = new List<byte>(2);
        ProtoVarint.WriteField(o, 1, LunaPhotography.ZoomScaleType);
        return o.ToArray();
    }

    /// <summary>
    /// cmd 9 carries two pages: the zoom (type 53 only) and the image settings page (the exposure and
    /// image types). The page is recognised by its own types, exactly as <c>LunaImageOptions.TryParse</c>
    /// does for the device.
    /// </summary>
    private byte[] ApplyPhotographySet(ReadOnlySpan<byte> payload)
    {
        if (LunaImageOptions.TryParse(NestedOptions(payload), out var page)) return ApplyImageSet(page);
        return ApplyZoomSet(payload);
    }

    /// <summary>
    /// Stores the page and answers with the type list, like the device: it names every type that was
    /// sent, whether or not it takes the value. With <see cref="ImageLateDelay"/> the late fields arrive
    /// afterwards, so the first read-back still shows the old ones.
    /// </summary>
    private byte[] ApplyImageSet(ImageSettings page)
    {
        lock (_imageLock)
        {
            _imageSets++;
            if (ImageLateDelay <= TimeSpan.Zero)
            {
                _image = page;
            }
            else
            {
                // Die Felder, die die Kamera sofort hat, sofort setzen - die verzoegerten erst spaeter.
                _image = page with
                {
                    Kelvin = _image.Kelvin, Metering = _image.Metering, Sharpness = _image.Sharpness,
                };
                var target = page;
                var delay = ImageLateDelay;
                _ = Task.Run(async () =>
                {
                    try { await Task.Delay(delay); } catch { return; }
                    lock (_imageLock)
                        _image = _image with
                        {
                            Kelvin = target.Kelvin, Metering = target.Metering, Sharpness = target.Sharpness,
                        };
                });
            }
        }

        var accepted = new List<byte>(LunaImageOptions.TypesFor(page).Count * 2);
        foreach (int t in LunaImageOptions.TypesFor(page)) ProtoVarint.WriteField(accepted, 1, (ulong)t);
        return accepted.ToArray();
    }

    /// <summary>Answers <c>GET_PHOTOGRAPHY_OPTIONS</c>: the zoom for a request that names type 53, the
    /// image page for the exposure/image types.</summary>
    private byte[] PhotographyReport(ReadOnlySpan<byte> payload)
        => NamesType(payload, LunaPhotography.ZoomScaleType) ? ZoomReport() : LunaImageOptions.AnswerBody(Image);

    /// <summary>The <c>{2: ...}</c> part of a cmd 9 body - the nested options, or empty.</summary>
    private static ReadOnlySpan<byte> NestedOptions(ReadOnlySpan<byte> payload)
    {
        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) break;
            if (wire == 2)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) break;
                int end = pos + (int)len;
                if (end > payload.Length) break;
                if (field == 2) return payload.Slice(pos, (int)len);
                pos = end;
            }
            else if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out _)) break;
            }
            else break;
        }
        return ReadOnlySpan<byte>.Empty;
    }

    /// <summary>True when a cmd 10 type list names a type - packed or one varint per type.</summary>
    private static bool NamesType(ReadOnlySpan<byte> payload, int type)
    {
        int pos = 0;
        while (pos < payload.Length)
        {
            if (!ProtoVarint.TryReadTag(payload, ref pos, out int field, out int wire)) break;
            if (field != 1) { if (!SkipField(payload, ref pos, wire)) break; continue; }
            if (wire == 0)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out var v)) break;
                if ((int)v == type) return true;
            }
            else if (wire == 2)
            {
                if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) break;
                int end = pos + (int)len;
                if (end > payload.Length) break;
                int p = pos;
                while (p < end && ProtoVarint.TryReadValue(payload, ref p, out var v))
                    if ((int)v == type) return true;
                pos = end;
            }
            else break;
        }
        return false;
    }

    private static bool SkipField(ReadOnlySpan<byte> payload, ref int pos, int wire)
    {
        switch (wire)
        {
            case 0: return ProtoVarint.TryReadValue(payload, ref pos, out _);
            case 1: pos += 8; return pos <= payload.Length;
            case 2:
                if (!ProtoVarint.TryReadValue(payload, ref pos, out var len)) return false;
                pos += (int)len; return pos <= payload.Length;
            case 5: pos += 4; return pos <= payload.Length;
            default: return false;
        }
    }

    /// <summary>Answers <c>GET_PHOTOGRAPHY_OPTIONS</c> with <c>{1: [53], 2: {53: zoom}}</c>.</summary>
    private byte[] ZoomReport()
    {
        var inner = new List<byte>(10);
        ProtoVarint.WriteDoubleField(inner, LunaPhotography.ZoomScaleField, Zoom);
        var o = new List<byte>(inner.Count + 6);
        ProtoVarint.WriteField(o, 1, LunaPhotography.ZoomScaleType);
        ProtoVarint.WriteTag(o, 2, 2);
        ProtoVarint.WriteValue(o, (ulong)inner.Count);
        o.AddRange(inner);
        return o.ToArray();
    }

    private async Task StreamVideoAsync(CancellationToken ct)
    {
        do
        {
            ulong ts = 0;
            foreach (var au in _accessUnits)
            {
                if (ct.IsCancellationRequested) return;
                var body = LunaMediaPayload.BuildBody(VideoSubtype, ts, au);
                try { SendFrame(Ucd2FrameType.Media, body); }
                catch (IOException) { return; }              // client went away
                catch (ObjectDisposedException) { return; }
                ts += (ulong)FrameIntervalMs;
                try { await Task.Delay(FrameIntervalMs, ct); }
                catch (OperationCanceledException) { return; }
            }
        } while (LoopStream && !ct.IsCancellationRequested);
    }

    private void SendFrame(Ucd2FrameType type, ReadOnlySpan<byte> body)
    {
        var frame = Ucd2Codec.Encode(type, _seq++, body);
        lock (_writeLock)
        {
            _stream!.Write(frame, 0, frame.Length);
            _stream.Flush();
        }
    }

    public async ValueTask DisposeAsync()
    {
        try { _client?.Dispose(); } catch { }
        try { _listener.Stop(); } catch { }
        await Task.CompletedTask;
    }
}
