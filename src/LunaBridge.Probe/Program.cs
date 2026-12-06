using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using LunaBridge.Core.Pairing;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Video;
using LunaBridge.Core.Imaging;
using LunaBridge.Core.Networking;

// lunabridge-probe — talk to a real Luna Ultra over TCP 6666.
//
//   lunabridge-probe [--ip 192.168.42.1] [--port 6666] [--seconds 15]
//                    [--out preview.hevc] [--listen] [--osc]
//                    [--ble] [--ble-name <name>] [--ble-seconds 30]
//                    [--approval-seconds 90] [--ble-scan] [--show-credentials]
//                    [--filelist [--filelist-page-size 200]] [--filesize]
//                    [--download /DCIM/Camera01/VID_*.mp4 [--download-dir <ordner>]]
//
// --filelist ist der NUR LESENDE Modus: er verbindet, schickt Auth (39) und die
// Karten-Abfragen GET_FILE_LIST (13) / GET_FILEINFO_LIST (38) und sonst nichts —
// kein 118 (Gimbal wecken), kein cmd 1 (Live starten). Er ist gedacht fuer eine
// laufende Sitzung, in der niemand den Stream abgerissen haben will.
// --filesize baut darauf auf: er holt zusaetzlich zu jeder Aufnahme die Groesse ueber
// den Dateidienst der Kamera (HTTP, genau der Weg, den der Download nimmt) — ebenfalls
// nur lesend, es wird kein Byte Video uebertragen.
// --download holt genau eine Datei ueber denselben Weg wie der Clip-Browser (LunaClipDownload)
// und meldet Bytes, Dauer und Pruefsumme. Es oeffnet KEINE Steuerverbindung zur Kamera: reines
// HTTP, also auch parallel zu laufenden Streams unbedenklich.

string ip = "192.168.42.1";
int port = 6666;
int seconds = 15;
string outFile = "preview.hevc";
bool listenOnly = false;
bool noLive = false;
bool skipAuth = false;
bool skipWake = false;
bool oscOnly = false;
bool ringSnapshot = false;
bool fileListMode = false;          // --filelist: nur lesend (Auth + 13/38)
bool fileSizeMode = false;          // --filesize: zusaetzlich Groessen per HTTP (nur lesend)
string? downloadUri = null;         // --download: eine Datei ueber HTTP holen (keine Steuerverbindung)
string downloadDir = Path.Combine(Path.GetTempPath(), "lunabridge-probe");
int fileListPageSize = LunaFileList.DefaultPageSize;
string ringName = FrameRing.DefaultName;
bool blePair = false;
bool bleScan = false;
string? bleName = null;
int bleSeconds = 30;
int approvalSeconds = 90;
bool showCredentials = false;
bool screenProbe = false;
string? keepAliveMode = null;
int keepAliveSeconds = 10;
string stepsFile = "steps.txt";
string? logFile = null;
string? liveBodyHex = null;   // --live-body: eigener cmd-1-Body (Auflösungs-/Audio-Tests)
int? ifIndex = null;          // --if-index: Socket an diesen Adapter binden (Multi-Kamera)
string? localAddress = null;  // --local-ip: Quelladresse binden (Alternative zu --if-index)

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--screen-probe": screenProbe = true; break;
        case "--keepalive": keepAliveMode = args[++i]; break;
        case "--keepalive-seconds": keepAliveSeconds = int.Parse(args[++i]); break;
        case "--steps-file": stepsFile = args[++i]; break;
        case "--ip": ip = args[++i]; break;
        case "--port": port = int.Parse(args[++i]); break;
        case "--seconds": seconds = int.Parse(args[++i]); break;
        case "--out": outFile = args[++i]; break;
        case "--listen": listenOnly = true; break;
        case "--no-live": noLive = true; break;
        case "--no-auth": skipAuth = true; break;
        case "--no-wake": skipWake = true; break;
        case "--osc": oscOnly = true; break;
        case "--ring-snapshot": ringSnapshot = true; break;
        case "--ring": ringName = args[++i]; break;
        case "--filelist": fileListMode = true; break;
        case "--filesize": fileSizeMode = true; fileListMode = true; break;
        case "--download": downloadUri = args[++i]; break;
        case "--download-dir": downloadDir = args[++i]; break;
        case "--filelist-page-size": fileListPageSize = int.Parse(args[++i]); break;
        case "--ble": blePair = true; break;
        case "--ble-scan": bleScan = true; break;
        case "--ble-name": bleName = args[++i]; break;
        case "--ble-seconds": bleSeconds = int.Parse(args[++i]); break;
        case "--approval-seconds": approvalSeconds = int.Parse(args[++i]); break;
        case "--show-credentials": showCredentials = true; break;
        case "--log": logFile = args[++i]; break;
        case "--live-body": liveBodyHex = args[++i]; break;
        case "--if-index": ifIndex = int.Parse(args[++i]); break;
        case "--local-ip": localAddress = args[++i]; break;
    }
}

// Das Feld `resolution` in cmd 1 entscheidet, was die Kamera senden soll. Default = byte-identisch
// zum offiziellen App-Capture. Aenderungen an einem *laufenden* Stream ignoriert die Kamera
// (6 Versuche, kein neues 8234), daher muss der Wunsch im ERSTEN cmd 1 stehen -> Override hier.
byte[] liveBody = liveBodyHex is null
    ? LunaCommands.LiveStartBody()
    : Convert.FromHexString(liveBodyHex.Replace(" ", "").Replace("-", ""));
if (liveBodyHex is not null)
    Console.WriteLine($"  (--live-body override: {Convert.ToHexString(liveBody)})");

if (logFile is not null)
{
    // The window's stdout is not readable from outside, so every run also writes a log file:
    // whoever drives the test needs to verify which commands actually went out.
    var writer = new StreamWriter(logFile, append: false) { AutoFlush = true };
    Console.SetOut(new TeeWriter(Console.Out, writer));
    Console.WriteLine($"# log: {Path.GetFullPath(logFile)}");
}

if (downloadUri is not null)
{
    // Genau der Weg des Clip-Browsers: dieselbe Funktion, dasselbe HTTP. Es wird KEINE
    // Steuerverbindung zur Kamera aufgebaut, der Befehl hier kann also auch laufen, waehrend
    // vorn ein Livestream steht.
    Directory.CreateDirectory(downloadDir);
    var recording = new LunaClipFiles.LunaRecording(
        LunaClipFiles.SafeFileName(downloadUri), downloadUri, null, null, false, 0);
    using var http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
    var watch = Stopwatch.StartNew();
    var lastTenth = -1;
    var progress = new Progress<double>(fraction =>
    {
        var tenth = fraction < 0 ? -1 : (int)(fraction * 10);
        if (tenth >= 0 && tenth == lastTenth) return;
        lastTenth = tenth;
        Console.WriteLine(fraction < 0
            ? $"      {watch.Elapsed.TotalSeconds,6:F1} s"
            : $"      {(int)(fraction * 100),3} %   {watch.Elapsed.TotalSeconds,6:F1} s");
    });

    Console.WriteLine($"==== DOWNLOAD {downloadUri} -> {downloadDir} ====");
    var result = await LunaClipDownload.DownloadAsync(http, recording, downloadDir, ip, progress);
    watch.Stop();

    if (!result.Ok)
    {
        Console.WriteLine($"FAILED: {result.Error}  ({result.Bytes} Bytes)");
        Environment.ExitCode = 1;
        return;
    }

    var megabytes = result.Bytes / 1024.0 / 1024.0;
    var elapsed = Math.Max(watch.Elapsed.TotalSeconds, 0.001);
    string hash;
    await using (var file = File.OpenRead(result.Path!))
        hash = Convert.ToHexString(
            await System.Security.Cryptography.SHA256.HashDataAsync(file))[..16];

    Console.WriteLine($"  Datei:     {result.Path}");
    Console.WriteLine($"  Bytes:     {result.Bytes}  ({megabytes:F1} MB)");
    Console.WriteLine($"  Dauer:     {elapsed:F1} s  =  {megabytes / elapsed:F1} MB/s");
    Console.WriteLine($"  SHA-256:   {hash}…  (die ersten 16 Stellen)");
    return;
}

if (fileListMode && outFile == "preview.hevc")
{
    // Der lesende Modus soll keine Vorschau-Datei ueberschreiben.
    outFile = Path.Combine(Path.GetTempPath(), "lunabridge-filelist-probe.hevc");
}

if (bleScan)
{
    await BleScanAsync(bleSeconds);
    return;
}

if (blePair)
{
    await BlePairAsync(bleName, bleSeconds, approvalSeconds, showCredentials);
    return;
}

Console.WriteLine($"lunabridge-probe -> {ip}:{port}  ({seconds}s, out={outFile})");

if (ringSnapshot)
{
    await RingSnapshotAsync(ringName, outFile, seconds);
    return;
}

if (oscOnly)
{
    await OscProbeAsync(ip);
    return;
}

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(seconds + 12));
using var client = new TcpClient(AddressFamily.InterNetwork);
client.NoDelay = true;
var pin = SocketPinning.Apply(client.Client, ifIndex, localAddress);
if (pin is not null) Console.WriteLine($"socket pinned: {pin}");

try
{
    var connect = client.ConnectAsync(IPAddress.Parse(ip), port);
    var winner = await Task.WhenAny(connect, Task.Delay(6000, cts.Token));
    if (winner != connect || !client.Connected)
        throw new TimeoutException("connect timed out");
    await connect;
}
catch (Exception ex)
{
    Console.WriteLine($"CONNECT FAILED: {ex.Message}");
    Console.WriteLine("Is the Wi-Fi joined and the camera awake? (ping 192.168.42.1)");
    return;
}

Console.WriteLine($"CONNECTED.  local endpoint = {client.Client.LocalEndPoint}" +
                  (pin is null ? "" : $"   (pin: {pin})"));

await using var stream = client.GetStream();
var parser = new Ucd2StreamParser();
var readBuf = new byte[64 * 1024];
byte seq = 0;
var writeLock = new object();
// --filelist: Antworten sammeln statt sie nur zu protokollieren, damit sie danach
// mit dem toleranten Leser ausgewertet werden koennen.
var fileListResponses = new List<(ushort Code, byte[] Payload)>();
int msgFrames = 0, streamFrames = 0, mediaFrames = 0, videoAus = 0;
long videoBytes = 0;
var subtypeCounts = new Dictionary<byte, int>();
using var hevc = new FileStream(outFile, FileMode.Create, FileAccess.Write);

void Send(ushort code, uint id, byte[] payload)
{
    var body = LunaCommands.BuildMessageBody(code, id, payload, request: true);
    var frame = Ucd2Codec.Encode(Ucd2FrameType.Message, seq++, body);
    lock (writeLock) { stream.Write(frame, 0, frame.Length); stream.Flush(); }
    Console.WriteLine($"  -> cmd {code} id {id}  ({frame.Length} bytes)  {Convert.ToHexString(frame)}");
}

// Reader loop.
var reader = Task.Run(async () =>
{
    try
    {
        while (!cts.IsCancellationRequested)
        {
            int n = await stream.ReadAsync(readBuf, cts.Token);
            if (n == 0) { Console.WriteLine("  (camera closed the connection)"); break; }
            parser.Append(readBuf.AsSpan(0, n));
            while (parser.TryRead(out var frame) && frame is not null)
            {
                switch (frame.Type)
                {
                    case Ucd2FrameType.Message:
                        msgFrames++;
                        if (LunaMessage.TryParse(frame, out var m) && m is not null)
                            Console.WriteLine($"  <- MSG code={m.Code} id=0x{m.RawMessageId:X8} " +
                                              $"(req={m.IsRequest}) len={m.Payload.Length}" +
                                              (m.Payload.Length > 0
                                                  ? $"  {Convert.ToHexString(fileListMode
                                                        ? m.Payload
                                                        : m.Payload.AsSpan(0, Math.Min(m.Payload.Length, 48)))}"
                                                  : ""));
                        // Die Kamera laesst in ihrer Antwort das Request-Bit stehen (gemessen 06.12.2026),
                        // deshalb wird hier NICHT auf IsRequest gefiltert — sonst faellt jede Antwort weg.
                        if (fileListMode && m.Payload.Length > 0)
                            lock (writeLock) fileListResponses.Add((m.Code, m.Payload));
                        break;
                    case Ucd2FrameType.Media:
                        mediaFrames++;
                        if (LunaMediaPayload.TryParse(frame, out var p) && p is not null)
                        {
                            subtypeCounts[p.Subtype] = subtypeCounts.GetValueOrDefault(p.Subtype) + 1;
                            if (p.Subtype == LunaMediaSubtype.Video)
                            {
                                videoAus++; videoBytes += p.Data.Length;
                                hevc.Write(p.Data, 0, p.Data.Length);
                                if (videoAus <= 3 || videoAus % 50 == 0)
                                    Console.WriteLine($"  <- VIDEO AU #{videoAus}  ts={p.TimestampMs}ms  {p.Data.Length} bytes");
                            }
                        }
                        break;
                    default:
                        streamFrames++;
                        Console.WriteLine($"  <- stream/frame type={frame.Type} bodyLen={frame.Body.Length}");
                        break;
                }
            }
        }
    }
    catch (OperationCanceledException) { }
    catch (IOException) { }
    catch (Exception ex) { Console.WriteLine($"  reader error: {ex.Message}"); }
});

if (fileListMode)
{
    // Nur lesend: Auth und die Karten-Abfragen, sonst nichts. Kein 118 (Gimbal wecken),
    // kein cmd 1 (Live starten) — dieser Lauf soll eine laufende Sitzung nicht anfassen.
    Console.WriteLine();
    Console.WriteLine("==== FILELIST (nur lesend) ====");
    Console.WriteLine("  Kommandos: 39 (Auth), 13 (GET_FILE_LIST), 38 (GET_FILEINFO_LIST). Sonst nichts.");
    Send(LunaCommands.AuthCheck, 1, Array.Empty<byte>());
    await Task.Delay(700, cts.Token);

    Console.WriteLine($"  -> cmd 13 GET_FILE_LIST  Video, start=0, limit={fileListPageSize}, location=Camera");
    Send(LunaCommands.GetFileList, 10,
         LunaFileList.BuildGetFileListBody(LunaMediaType.Video, 0, (uint)fileListPageSize, LunaCardLocation.Camera));
    await Task.Delay(3000, cts.Token);

    Console.WriteLine("  -> cmd 38 GET_FILEINFO_LIST  location=Camera");
    Send(LunaCommands.GetFileInfoList, 11, LunaFileList.BuildGetFileInfoListBody(LunaCardLocation.Camera));
    await Task.Delay(4000, cts.Token);

    Console.WriteLine();
    Console.WriteLine("==== AUSWERTUNG (toleranter Leser) ====");
    List<LunaClipFiles.LunaRecording>? sizeTargets = null;
    lock (writeLock)
    {
        if (fileListResponses.Count == 0)
            Console.WriteLine("  keine Antwort mit Rumpf angekommen — Antwortform NICHT bestaetigt.");

        foreach (var (code, payload) in fileListResponses)
        {
            // Wichtig (gemessen 06.12.2026 an der Luna Ultra): die Kamera antwortet auf JEDEN
            // Befehl mit code=200 — das ist ein Status, nicht der Befehls-Code. Welche Antwort
            // welche ist, sagt also nur der Inhalt; deshalb wird hier am Inhalt entschieden.
            if (LunaFileList.TryParseFileList(payload, out var entries, out var total) && entries is not null)
            {
                Console.WriteLine($"  Dateiliste (Antwort auf cmd 13): {entries.Count} Eintraege in dieser " +
                                  $"Seite, total_count={total}");
                foreach (var e in entries.Take(20)) Console.WriteLine($"      uri={e.Uri}   art={e.FileType}");
                if (entries.Count > 20) Console.WriteLine($"      … {entries.Count - 20} weitere");

                if (fileSizeMode) sizeTargets = LunaClipFiles.GroupRecordings(entries);
            }
            else if (LunaFileList.TryParseFileInfoList(payload, out var clips) && clips is not null)
            {
                Console.WriteLine($"  Datei-Infos (Antwort auf cmd 38): {clips.Count} Eintraege mit Metadaten");
                foreach (var c in clips.Take(20))
                    Console.WriteLine($"      {c.FileName}   pfad={c.FilePath}   " +
                                      $"aufnahme={(c.Created?.ToString("yyyy-MM-dd HH:mm:ss") ?? "unbekannt")}   " +
                                      $"dauer={(c.Duration?.ToString() ?? "unbekannt")}");
                if (clips.Count > 20) Console.WriteLine($"      … {clips.Count - 20} weitere");
            }
            else
            {
                Console.WriteLine($"  Antwort code={code}: nicht als Dateiliste lesbar — {payload.Length} Bytes roh.");
            }
        }
    }

    if (sizeTargets is { Count: > 0 })
    {
        // Der Weg des Downloads, live: jede Aufnahme einmal per HTTP anfragen (Range 0-0, siehe
        // LunaClipDownload.TryGetSizeAsync) und die Groesse aus Content-Range lesen. Uebertragen
        // wird dabei kein Video — nur Kopfzeilen.
        Console.WriteLine();
        Console.WriteLine($"==== GROESSEN ueber den Dateidienst (HTTP {ip}) ====");
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        long sum = 0;
        var known = 0;
        foreach (var rec in sizeTargets)
        {
            var size = await LunaClipDownload.TryGetSizeAsync(http, rec.Uri, ip, ct: cts.Token);
            if (size is not null) { sum += size.Value; known++; }
            Console.WriteLine($"      {rec.Name,-40} {LunaClipFiles.FormatSize(size),10}" +
                              (rec.HasProxy ? "   (+ .lrv-Kopie)" : ""));
        }
        Console.WriteLine($"  {known}/{sizeTargets.Count} Groessen gelesen, zusammen " +
                          $"{LunaClipFiles.FormatSize(sum)} auf der Karte.");
    }

    Console.WriteLine("FILELIST: fertig.");
    return;
}

await Task.Delay(600, cts.Token);
if (!listenOnly)
{
    Console.WriteLine("Sending auth check (cmd 39)...");
    if (skipAuth)
    {
        Console.WriteLine("  skipped (--no-auth)");
    }
    else
    {
        Send(LunaCommands.AuthCheck, 1, Array.Empty<byte>());
    }
    await Task.Delay(400, cts.Token);

    Console.WriteLine("Waking gimbal (cmd 118 {1:5})...");
    if (skipWake)
    {
        // cmd 118 {1:5} is the prime suspect for hiding the camera's own OLED preview: with a
        // bare connection (--listen, no commands at all) the preview survives, so one of the
        // handshake commands has to be the culprit.
        Console.WriteLine("  skipped (--no-wake)");
    }
    else
    {
        Send(LunaCommands.WakeGimbal, 2, new byte[] { 0x08, 0x05 });
    }
    await Task.Delay(400, cts.Token);

    Console.WriteLine("Starting live preview (cmd 1)...");
    if (noLive)
    {
        // Coexistence probe: hold the session (auth + wake + heartbeat) without ever asking
        // for the video stream. If the camera keeps its own preview here, "connected" and
        // "streaming" are separable states and a switcher is possible.
        Console.WriteLine("  skipped (--no-live): connection + keepalive held, stream stays off.");
    }
    else
    {
        Send(LunaCommands.StartLive, 3, liveBody);
    }

    if (keepAliveMode is not null)
    {
        // The camera drops any client after exactly 30.02 s unless it is fed (measured twice:
        // AU ts deltas 30019 ms / 30019 ms). The phone app obviously feeds the same watchdog.
        // This runs one candidate feeder and logs every send, so survival past 30 s identifies it.
        var mode = keepAliveMode;
        var every = TimeSpan.FromSeconds(keepAliveSeconds);
        Console.WriteLine($"Keep-alive active: '{mode}' every {keepAliveSeconds}s  (watchdog is at 30s)");
        _ = Task.Run(async () =>
        {
            int n = 0;
            try
            {
                while (!cts.IsCancellationRequested)
                {
                    await Task.Delay(every, cts.Token);
                    n++;
                    Console.WriteLine($"  [keepalive #{n}] sending '{mode}'");
                    switch (mode)
                    {
                        case "118": Send(LunaCommands.WakeGimbal, (uint)(5000 + n), new byte[] { 0x08, 0x05 }); break;
                        case "39": Send(LunaCommands.AuthCheck, (uint)(5000 + n), Array.Empty<byte>()); break;
                        case "1": Send(LunaCommands.StartLive, (uint)(5000 + n), liveBody); break;
                        case "129": Send(129, (uint)(5000 + n), Array.Empty<byte>()); break;
                        case "49": Send(49, (uint)(5000 + n), Array.Empty<byte>()); break;
                        default: Console.WriteLine($"     (unknown mode '{mode}')"); break;
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Console.WriteLine($"  [keepalive] cancelled: {ex.Message}"); }
        });
    }

    if (screenProbe)
    {
        // Manual, one-step-at-a-time screen test: each candidate is sent on Enter, so the
        // operator can look at the camera's own display as long as needed and type what
        // he saw (it lands in the log next to the command that caused it).
        var steps = new (string label, ushort code, byte[] body)[]
        {
            ("A: OPEN_OLED (cmd 49) - camera display on, live keeps running", 49, Array.Empty<byte>()),
            ("B: re-register Shooting View (cmd 118 {1:5}), live keeps running", 118, new byte[] { 0x08, 0x05 }),
            ("C: PREVIEW_MODE_SET {1:1} (cmd 128)", 128, new byte[] { 0x08, 0x01 }),
            ("D: release live (cmd 2) - camera takes back its screen", LunaCommands.StopLive, Array.Empty<byte>()),
            ("E: PREVIEW_MODE_GET (cmd 129) - query only", 129, Array.Empty<byte>()),
            ("F: request live (cmd 1) - PC stream on, WITHOUT gimbal wake", LunaCommands.StartLive, liveBody),
        };

        // Driven from a file, not stdin: a console launched from a shell has no usable stdin
        // (ReadLine returns null at once and the test rips through all five steps in
        // milliseconds - observed live). The operator watches the camera; the driver appends
        // one line per step to the inbox file and the probe polls it.
        var inbox = Path.GetFullPath(stepsFile);
        bool quit = false;
        try
        {
            File.WriteAllText(inbox, "# A B C D E = send | s = skip | q = quit | !<code> [hexbody] | else = observation\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!! control file {inbox} not writable: {ex.Message}");
            quit = true;
        }

        Console.WriteLine();
        Console.WriteLine("==== MANUAL SCREEN TEST ====");
        Console.WriteLine($"  control file: {inbox}");
        Console.WriteLine("  A B C D E = send step | s = skip | q = quit");
        Console.WriteLine("  !<code> [hexbody] = free command, e.g.  !115   or  !128 0801");
        Console.WriteLine("  Any other line is logged as an observation.");
        Console.WriteLine("  Goal: which letter brings the preview back ON THE CAMERA?");

        var obs = new List<string>();
        int processed = 0;

        void Handle(string? raw)
        {
            var line = (raw ?? "").Trim();
            if (line.Length == 0 || line.StartsWith('#')) return;
            if (line.Equals("q", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("### end by operator");
                quit = true;
                return;
            }
            if (line.Equals("s", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("### skip");
                obs.Add("skip");
                return;
            }

            ushort code;
            byte[] body;
            string label;
            var letter = line.Length == 1 ? line.ToUpperInvariant() : "";
            var idx = letter.Length == 1
                ? Array.FindIndex(steps, s => s.label.StartsWith(letter + ":", StringComparison.Ordinal))
                : -1;

            if (idx >= 0)
            {
                label = steps[idx].label;
                code = steps[idx].code;
                body = steps[idx].body;
            }
            else if (line.StartsWith('!'))
            {
                var parts = line[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0 || !ushort.TryParse(parts[0], out code))
                {
                    Console.WriteLine("  !! Syntax: !<code> [hexbody]   e.g. !115   or  !128 0801");
                    return;
                }
                body = parts.Length > 1 ? Convert.FromHexString(parts[1]) : Array.Empty<byte>();
                label = $"free command cmd {code} body {Convert.ToHexString(body)}";
            }
            else
            {
                obs.Add(line);
                Console.WriteLine($"### OBSERVATION noted: {line}");
                return;
            }

            try
            {
                Send(code, 900u + code, body);
                Console.WriteLine();
                Console.WriteLine($"===== SENT  {label}  (cmd {code}) =====");
                Console.WriteLine("      >>> now look at the camera display");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  !! send failed: {ex.Message}");
                Console.WriteLine("     After cmd 2 the camera disconnects - nothing goes out after that.");
            }
        }

        while (!cts.IsCancellationRequested && !quit)
        {
            try
            {
                var lines = File.ReadAllLines(inbox);
                for (; processed < lines.Length; processed++) Handle(lines[processed]);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }

            try { if (Console.KeyAvailable) Handle(Console.ReadLine()); } catch { }

            try { await Task.Delay(350, cts.Token); }
            catch (OperationCanceledException) { break; }
        }

        Console.WriteLine();
        Console.WriteLine("==== DONE ====");
        foreach (var o in obs) Console.WriteLine($"  observation: {o}");
    }
}

try { if (!screenProbe) await Task.Delay(TimeSpan.FromSeconds(seconds), cts.Token); }
catch (OperationCanceledException) { }
cts.Cancel();
try { await reader; } catch { }
try { await stream.WriteAsync(Array.Empty<byte>(), cts.Token); } catch { }

hevc.Flush();
Console.WriteLine();
Console.WriteLine("==== SUMMARY ====");
Console.WriteLine($"  message frames : {msgFrames}");
Console.WriteLine($"  stream frames  : {streamFrames}");
Console.WriteLine($"  media frames   : {mediaFrames}");
Console.WriteLine($"  video AUs      : {videoAus}  ({videoBytes} bytes -> {outFile})");
foreach (var kv in subtypeCounts.OrderBy(k => k.Key))
    Console.WriteLine($"    subtype 0x{kv.Key:X2}: {kv.Value}");

if (videoAus > 0)
{
    Console.WriteLine();
    var (ok, output) = Run("ffprobe",
        $"-hide_banner -loglevel error -show_entries stream=codec_name,width,height,avg_frame_rate,pix_fmt -of default=noprint_wrappers=1 \"{outFile}\"");
    Console.WriteLine(ok ? "ffprobe:\n" + output : "ffprobe not available / failed: " + output);
}

static (bool ok, string output) Run(string file, string argLine)
{
    try
    {
        var psi = new ProcessStartInfo(file, argLine)
        { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        using var p = Process.Start(psi)!;
        string o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
        p.WaitForExit(15000);
        return (p.ExitCode == 0, o.Trim());
    }
    catch (Exception ex) { return (false, ex.Message); }
}

static async Task RingSnapshotAsync(string name, string outFile, int seconds)
{
    Console.WriteLine($"opening frame ring '{name}' ...");
    using var ring = FrameRing.OpenWhenReady(name, TimeSpan.FromSeconds(Math.Max(5, seconds)));
    Console.WriteLine($"ring '{name}': {ring.Width}x{ring.Height}, stride={ring.Stride}, " +
                      $"{ring.Slots} slots, {ring.FrameBytes} bytes/frame");

    var nv12 = new byte[ring.FrameBytes];
    var rgb = new byte[ring.Width * ring.Height * 3];

    // wait for the writer to publish at least one frame
    var deadline = DateTime.UtcNow.AddSeconds(Math.Max(5, seconds));
    long seq = 0, ts = 0;
    while (DateTime.UtcNow < deadline)
    {
        if (ring.TryReadLatest(nv12, out ts, out seq)) break;
        await Task.Delay(200);
    }
    if (seq == 0) { Console.WriteLine("no frame published yet — is the service running and the camera awake?"); return; }

    Nv12.ToRgb24(nv12, ring.Width, ring.Height, ring.Stride, rgb);
    PngWriter.WriteRgb24(outFile, ring.Width, ring.Height, rgb);
    Console.WriteLine($"snapshot: seq={seq} ts={ts}ms -> {outFile}  ({new FileInfo(outFile).Length / 1024} KiB)");

    // also report whether frames are still advancing
    long before = ring.PublishedSeq;
    await Task.Delay(2000);
    Console.WriteLine($"ring advancing: {before} -> {ring.PublishedSeq} ({(ring.PublishedSeq - before) / 2.0:0.0} fps)");
}

static async Task OscProbeAsync(string ip)
{
    Console.WriteLine("Trying OSC live preview (MJPEG): POST /osc/commands/execute");
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
    var body = new StringContent("{\"name\":\"camera.getLivePreview\"}", System.Text.Encoding.UTF8, "application/json");
    try
    {
        using var resp = await http.PostAsync($"http://{ip}/osc/commands/execute", body);
        Console.WriteLine($"  status: {(int)resp.StatusCode} {resp.StatusCode}");
        Console.WriteLine($"  content-type: {resp.Content.Headers.ContentType}");
        var ms = new MemoryStream();
        using var s = await resp.Content.ReadAsStreamAsync();
        var buf = new byte[64 * 1024];
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        try
        {
            while (ms.Length < 8 * 1024 * 1024)
            {
                int n = await s.ReadAsync(buf, cts.Token);
                if (n == 0) break;
                ms.Write(buf, 0, n);
            }
        }
        catch (OperationCanceledException) { }
        Console.WriteLine($"  received {ms.Length} bytes");
        var all = ms.ToArray();
        Console.WriteLine($"  first bytes: {Convert.ToHexString(all, 0, Math.Min(all.Length, 64))}");
        File.WriteAllBytes("osc_capture.bin", all);
        Console.WriteLine("  saved -> osc_capture.bin");
    }
    catch (Exception ex) { Console.WriteLine($"  OSC failed: {ex.Message}"); }
}

// ---- BLE ------------------------------------------------------------------
// Pairing over the camera's BLE bridge (service BE80/81/82). Prints the full
// frame trace; --show-credentials also prints the read AP password.

static async Task BleScanAsync(int seconds)
{
    Console.WriteLine($"BLE scan {seconds}s (Name/Insta360/BE80 matches highlighted) …");
    var watcher = new Windows.Devices.Bluetooth.Advertisement.BluetoothLEAdvertisementWatcher
    {
        ScanningMode = Windows.Devices.Bluetooth.Advertisement.BluetoothLEScanningMode.Active
    };

    var lunaService = Guid.Parse(LunaBle.ServiceUuid);
    var seen = new Dictionary<ulong, (string Name, int Rssi, bool Luna)>();
    (ulong Address, string Name)? candidate = null;

    watcher.Received += (_, a) =>
    {
        var name = a.Advertisement.LocalName ?? string.Empty;
        var advertisesLuna = a.Advertisement.ServiceUuids.Contains(lunaService);
        var looksLuna = advertisesLuna
            || name.Contains("luna", StringComparison.OrdinalIgnoreCase)
            || name.Contains("insta360", StringComparison.OrdinalIgnoreCase);

        var services = string.Join(",", a.Advertisement.ServiceUuids.Select(u => u.ToString("N").Substring(4, 4)));
        var manufacturer = string.Join(" ", a.Advertisement.ManufacturerData.Select(m =>
        {
            using var reader = Windows.Storage.Streams.DataReader.FromBuffer(m.Data);
            var bytes = new byte[m.Data.Length];
            reader.ReadBytes(bytes);
            return $"0x{m.CompanyId:X4}:{Convert.ToHexString(bytes).ToLowerInvariant()}";
        }));
        Console.WriteLine($"  {a.BluetoothAddress:X12}  RSSI {a.RawSignalStrengthInDBm,4} dBm  \"{name}\"  services[{services}]"
                          + (manufacturer.Length > 0 ? $"  manufacturer[{manufacturer}]" : string.Empty)
                          + $"  blocks[{(a.Advertisement.DataSections.Count == 0 ? "-" : string.Join(",", a.Advertisement.DataSections.Select(s => $"0x{s.DataType:X2}:{s.Data.Length}")))}]"
                          + (advertisesLuna ? "  <-- BE80" : looksLuna ? "  <-- name matches" : string.Empty));

        seen[a.BluetoothAddress] = (name, a.RawSignalStrengthInDBm, looksLuna);
        if (looksLuna && candidate is null)
        {
            candidate = (a.BluetoothAddress, name);
        }
    };

    watcher.Start();
    await Task.Delay(TimeSpan.FromSeconds(seconds));
    watcher.Stop();

    Console.WriteLine($"{seen.Count} devices seen.");
    if (candidate is { } found)
    {
        Console.WriteLine($"Luna candidate: \"{found.Name}\"  [{found.Address:X}]");
    }
    else
    {
        Console.WriteLine("No Luna camera found in range (name, service BE80 or vendor ID).");
        Environment.ExitCode = 2;
    }
}

static async Task BlePairAsync(string? name, int seconds, int approvalSeconds, bool showCredentials)
{
    Console.WriteLine($"BLE pairing{(name is null ? string.Empty : $" (name \"{name}\")")}, "
                      + $"timeout {seconds}s, camera approval window {approvalSeconds}s …");
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));

    // Scan for the whole window: the camera's BLE is quiet while its display sleeps,
    // so a short scan would give up before the user even switched the camera on.
    await using var transport = new LunaWinRtBleTransport(name, TimeSpan.FromSeconds(seconds),
        message => Console.WriteLine($"    {message}"));
    await using var session = new LunaBleSession(transport) { AuthorizationTimeoutMs = approvalSeconds * 1000 };
    session.OnProgress = (state, message) =>
    {
        Console.WriteLine($"[{state}] {message}");
        if (state == PairingState.AwaitingCameraApproval)
        {
            Console.WriteLine("        >>> Now tap approve on the camera display. <<<");
        }
    };

    try
    {
        var credentials = await session.ReadWifiCredentialsAsync(cts.Token);
        Console.WriteLine($"SUCCESS  camera: {session.DeviceModel ?? transport.DeviceName ?? "?"}  "
                          + $"[{transport.BluetoothAddress:X}]  S/N {session.DeviceSerial ?? "unknown"}");
        Console.WriteLine($"        WLAN SSID: {credentials.Ssid}");
        Console.WriteLine(showCredentials
            ? $"        WLAN password: {credentials.Password}"
            : $"        WLAN password: read, {credentials.Password.Length} chars (--show-credentials shows it)");
    }
    catch (OperationCanceledException)
    {
        // The scan result separates "camera asleep" from "a different Luna device
        // is in range but never answers with UCD2".
        Console.WriteLine($"CANCELLED timeout {seconds}s reached — {transport.ScanSummary}.");
        Environment.ExitCode = 1;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR {ex.GetType().Name}: {ex.Message}");
        Environment.ExitCode = 1;
    }
}

/// <summary>Writes console output to the window and to a log file at once.</summary>
sealed class TeeWriter : TextWriter
{
    private readonly TextWriter[] _targets;
    public TeeWriter(params TextWriter[] targets) => _targets = targets;
    public override System.Text.Encoding Encoding => _targets[0].Encoding;
    public override void Write(char value) { foreach (var t in _targets) t.Write(value); }
    public override void Write(string? value) { foreach (var t in _targets) t.Write(value); }
    public override void WriteLine(string? value) { foreach (var t in _targets) t.WriteLine(value); }
    public override void Flush() { foreach (var t in _targets) t.Flush(); }
}
