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
                                              (m.Payload.Length > 0 ? $"  {Convert.ToHexString(m.Payload.AsSpan(0, Math.Min(m.Payload.Length, 48)))}" : ""));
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

await Task.Delay(600, cts.Token);
if (!listenOnly)
{
    Console.WriteLine("Sending auth check (cmd 39)...");
    if (skipAuth)
    {
        Console.WriteLine("  uebersprungen (--no-auth)");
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
        Console.WriteLine("  uebersprungen (--no-wake)");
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
        Console.WriteLine("  uebersprungen (--no-live): Verbindung + Keepalive halten, Stream bleibt aus.");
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
        Console.WriteLine($"Keep-alive aktiv: '{mode}' alle {keepAliveSeconds}s  (Watchdog liegt bei 30s)");
        _ = Task.Run(async () =>
        {
            int n = 0;
            try
            {
                while (!cts.IsCancellationRequested)
                {
                    await Task.Delay(every, cts.Token);
                    n++;
                    Console.WriteLine($"  [keepalive #{n}] sende '{mode}'");
                    switch (mode)
                    {
                        case "118": Send(LunaCommands.WakeGimbal, (uint)(5000 + n), new byte[] { 0x08, 0x05 }); break;
                        case "39": Send(LunaCommands.AuthCheck, (uint)(5000 + n), Array.Empty<byte>()); break;
                        case "1": Send(LunaCommands.StartLive, (uint)(5000 + n), liveBody); break;
                        case "129": Send(129, (uint)(5000 + n), Array.Empty<byte>()); break;
                        case "49": Send(49, (uint)(5000 + n), Array.Empty<byte>()); break;
                        default: Console.WriteLine($"     (unbekannter Modus '{mode}')"); break;
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Console.WriteLine($"  [keepalive] abgebrochen: {ex.Message}"); }
        });
    }

    if (screenProbe)
    {
        // Manual, one-step-at-a-time screen test: each candidate is sent on Enter, so the
        // operator can look at the camera's own display as long as needed and type what
        // he saw (it lands in the log next to the command that caused it).
        var steps = new (string label, ushort code, byte[] body)[]
        {
            ("A: OPEN_OLED (cmd 49) - Kamera-Display an, Live laeuft weiter", 49, Array.Empty<byte>()),
            ("B: Shooting-View erneut anmelden (cmd 118 {1:5}), Live laeuft weiter", 118, new byte[] { 0x08, 0x05 }),
            ("C: PREVIEW_MODE_SET {1:1} (cmd 128)", 128, new byte[] { 0x08, 0x01 }),
            ("D: Live freigeben (cmd 2) - Kamera uebernimmt ihren Screen", LunaCommands.StopLive, Array.Empty<byte>()),
            ("E: PREVIEW_MODE_GET (cmd 129) - reine Abfrage", 129, Array.Empty<byte>()),
            ("F: Live anfordern (cmd 1) - PC-Stream an, OHNE Gimbal-Wake", LunaCommands.StartLive, liveBody),
        };

        // Driven from a file, not stdin: a console launched from a shell has no usable stdin
        // (ReadLine returns null at once and the test rips through all five steps in
        // milliseconds - observed live). The operator watches the camera; the driver appends
        // one line per step to the inbox file and the probe polls it.
        var inbox = Path.GetFullPath(stepsFile);
        bool quit = false;
        try
        {
            File.WriteAllText(inbox, "# A B C D E = senden | s = skip | q = Ende | !<code> [hexbody] | sonst = Beobachtung\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!! Steuerdatei {inbox} nicht schreibbar: {ex.Message}");
            quit = true;
        }

        Console.WriteLine();
        Console.WriteLine("==== MANUELLER SCREEN-TEST ====");
        Console.WriteLine($"  Steuerdatei: {inbox}");
        Console.WriteLine("  A B C D E = Schritt senden | s = skip | q = Ende");
        Console.WriteLine("  !<code> [hexbody] = freier Befehl, z.B.  !115   oder  !128 0801");
        Console.WriteLine("  Jede andere Zeile landet als Beobachtung im Log.");
        Console.WriteLine("  Ziel: welcher Buchstabe holt die Vorschau AUF DER KAMERA zurueck?");

        var obs = new List<string>();
        int processed = 0;

        void Handle(string? raw)
        {
            var line = (raw ?? "").Trim();
            if (line.Length == 0 || line.StartsWith('#')) return;
            if (line.Equals("q", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("### Ende durch Operator");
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
                    Console.WriteLine("  !! Syntax: !<code> [hexbody]   z.B. !115   oder  !128 0801");
                    return;
                }
                body = parts.Length > 1 ? Convert.FromHexString(parts[1]) : Array.Empty<byte>();
                label = $"freier Befehl cmd {code} body {Convert.ToHexString(body)}";
            }
            else
            {
                obs.Add(line);
                Console.WriteLine($"### BEOBACHTUNG notiert: {line}");
                return;
            }

            try
            {
                Send(code, 900u + code, body);
                Console.WriteLine();
                Console.WriteLine($"===== GESENDET  {label}  (cmd {code}) =====");
                Console.WriteLine("      >>> jetzt aufs Kamera-Display schauen");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  !! senden fehlgeschlagen: {ex.Message}");
                Console.WriteLine("     Nach cmd 2 trennt die Kamera - danach geht nichts mehr raus.");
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
        Console.WriteLine("==== FERTIG ====");
        foreach (var o in obs) Console.WriteLine($"  Beobachtung: {o}");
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
    Console.WriteLine($"BLE-Scan {seconds}s (nach Name/Insta360/BE80 gefiltert hervorgehoben) …");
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
        Console.WriteLine($"  {a.BluetoothAddress:X12}  RSSI {a.RawSignalStrengthInDBm,4} dBm  \"{name}\"  dienste[{services}]"
                          + (manufacturer.Length > 0 ? $"  hersteller[{manufacturer}]" : string.Empty)
                          + $"  bloecke[{(a.Advertisement.DataSections.Count == 0 ? "-" : string.Join(",", a.Advertisement.DataSections.Select(s => $"0x{s.DataType:X2}:{s.Data.Length}")))}]"
                          + (advertisesLuna ? "  <-- BE80" : looksLuna ? "  <-- Name passt" : string.Empty));

        seen[a.BluetoothAddress] = (name, a.RawSignalStrengthInDBm, looksLuna);
        if (looksLuna && candidate is null)
        {
            candidate = (a.BluetoothAddress, name);
        }
    };

    watcher.Start();
    await Task.Delay(TimeSpan.FromSeconds(seconds));
    watcher.Stop();

    Console.WriteLine($"{seen.Count} Geräte gesehen.");
    if (candidate is { } found)
    {
        Console.WriteLine($"Luna-Kandidat: \"{found.Name}\"  [{found.Address:X}]");
    }
    else
    {
        Console.WriteLine("Keine Luna-Kamera im Funkbereich gefunden (Name, Dienst BE80 oder Hersteller-Kennung).");
        Environment.ExitCode = 2;
    }
}

static async Task BlePairAsync(string? name, int seconds, int approvalSeconds, bool showCredentials)
{
    Console.WriteLine($"BLE-Pairing{(name is null ? string.Empty : $" (Name „{name}“)")}, "
                      + $"Zeitlimit {seconds}s, Kamerafreigabe-Fenster {approvalSeconds}s …");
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
            Console.WriteLine("        >>> Jetzt die Freigabe am Kameradisplay antippen. <<<");
        }
    };

    try
    {
        var credentials = await session.ReadWifiCredentialsAsync(cts.Token);
        Console.WriteLine($"ERFOLG  Kamera: {session.DeviceModel ?? transport.DeviceName ?? "?"}  "
                          + $"[{transport.BluetoothAddress:X}]  S/N {session.DeviceSerial ?? "unbekannt"}");
        Console.WriteLine($"        WLAN-SSID: {credentials.Ssid}");
        Console.WriteLine(showCredentials
            ? $"        WLAN-Passwort: {credentials.Password}"
            : $"        WLAN-Passwort: gelesen, {credentials.Password.Length} Zeichen (--show-credentials zeigt es)");
    }
    catch (OperationCanceledException)
    {
        // The scan result separates "camera asleep" from "a different Luna device
        // is in range but never answers with UCD2".
        Console.WriteLine($"ABBRUCH Zeitlimit {seconds}s erreicht — {transport.ScanSummary}.");
        Environment.ExitCode = 1;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FEHLER {ex.GetType().Name}: {ex.Message}");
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
