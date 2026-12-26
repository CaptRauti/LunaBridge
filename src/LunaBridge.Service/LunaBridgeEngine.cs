using LunaBridge.Core.Ipc;
using LunaBridge.Core.Ndi;
using LunaBridge.Core.Link;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Replay;
using LunaBridge.Core.Update;
using LunaBridge.Core.Video;
using System.IO;
using System.Text;

namespace LunaBridge.Service;

// Die eigentliche Arbeit: [Luna Ultra] --TCP 6666--> CameraLink --HEVC--> ffmpeg --NV12--> FrameRing.
// Zwei Wirte benutzen dieselbe Methode: der Konsolenstart (Program.cs, mit Konsolenfenster bzw. der
// WPF-Steuerung) und der Windows-Dienst (WindowsServiceHost.cs). Alles, was die Engine ausgibt, geht
// ueber Console - im Dienst wird das per Console.SetOut in eine Logdatei umgeleitet.
internal static class LunaBridgeEngine
{
    public static async Task<int> RunAsync(string[] args, CancellationToken token = default)
    {
        // Zeitstempel vor jede Zeile. Ohne ihn laesst sich das Protokoll nicht mit dem abgleichen, was
        // der Bediener getan hat - die EV-Ruecklesungen vom 02.12.2026 liessen sich keiner Bewegung
        // zuordnen. Ein Ort, alle Ausgaben (auch die der Unterklassen), weil der Dienst Console in die
        // Logdatei umleitet.
        Console.SetOut(new TimestampTextWriter(Console.Out));

        string ip = "192.168.42.1";
        int width = 1280, height = 720;
        string ringName = FrameRing.DefaultName;
        string ffmpegPath = "ffmpeg";
        int seconds = 0;
        bool rewake = true, outageSlate = false;
        bool stallWake = true;
        bool stallOn = true;
        int stallRebuild = 6;   // nach n erfolglosen Re-Requests die TCP-Sitzung neu aufbauen (0 = aus)
        bool controlOn = true;
        string injectPath = "";
        string startSeq = "";
        int stepMs = 400;
        int keepAliveMs = 10000;
        int? ifIndex = null;          // Socket an diesen Adapter binden (Multi-Kamera)
        string? ifGuid = null;        // Adapter per Interface-GUID binden (stabil, schlaegt --if-index)
        string? localAddress = null;  // Quelladresse binden (Alternative zu --if-index)
        bool vcamOn = true;
        string vcamName = VirtualCameraHost.DefaultFriendlyName;
        string vcamClsid = VirtualCameraHost.DefaultSourceClsid;
        int vcamLifetime = 1;   // 0 = Session (stirbt mit diesem Prozess), 1 = System
                                //     System: Geraet ueberlebt einen Dienst-Neustart, sonst
                                //     verliert OBS beim Neustart seinen Pin (Standbild).
        int vcamAccess = 1;     // 0 = CurrentUser, 1 = AllUsers (braucht Admin - der Dienst hat es)
        string controlPipe = LunaControlCommands.DefaultPipeName;  // pro Instanz eigener Kanal (Mehr-Kamera)
        bool wlanConnect = true;       // gespeichertes Kamera-WLAN beim Start verbinden
        string? wlanSsid = null;       // Kamera-AP; leer = aus den Windows-Profilen ableiten
        string? wlanProfile = null;    // Windows-Profilname, wenn er vom SSID abweicht
        int wlanTimeoutMs = 20000;     // wie lange auf die Assoziation gewartet wird
        int wlanRetrySec = 60;         // Join im Betrieb wiederholen (0 = aus)
        bool ndiOn = true;             // NDI-Ausgabe (Quelle im Netz); --no-ndi schaltet sie ab
        string? ndiName = null;        // Quellname; leer = aus --vcam-name ableiten (Mehr-Kamera)

        // Qualitaets-Pipeline (Upscaling/HW-Decode/Schaerfen). Default = bisheriges Verhalten.
        UpscaleBackend upscale = UpscaleBackend.Off;
        string? upscaleAlgo = null;
        HwDecodeBackend hwdec = HwDecodeBackend.Off;
        SharpenMode sharpen = SharpenMode.Off;
        float sharpenStrength = 0.4f;
        DenoiseMode denoise = DenoiseMode.Off;
        bool flip = false;              // 180° (Ueberkopf-/Galgenmontage)
        bool mirror = false;            // horizontale Spiegelung

        // Instant-Replay-Puffer (Block C, Punkt 8). Default AUS: 30 s 1080p-HEVC sind ~40 MB, aber
        // Speicher soll niemand bezahlen, der ihn nicht bestellt hat.
        int replaySeconds = 0;
        string? replayDir = null;
        string colorSettings = "0,1,1";
        string? lutPath = null;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--ip": ip = args[++i]; break;
                case "--width": width = int.Parse(args[++i]); break;
                case "--height": height = int.Parse(args[++i]); break;
                case "--ring": ringName = args[++i]; break;
                case "--ffmpeg": ffmpegPath = args[++i]; break;
                case "--seconds": seconds = int.Parse(args[++i]); break;
                case "--replay-seconds": replaySeconds = int.Parse(args[++i]); break;
                case "--replay-dir": replayDir = args[++i]; break;
                case "--outage-slate": outageSlate = true; break;
                case "--no-rewake": rewake = false; break;
                case "--no-stall-wake": stallWake = false; break;
                case "--no-stall": stallOn = false; break;
                case "--stall-rebuild": stallRebuild = int.Parse(args[++i]); break;
                case "--no-control": controlOn = false; break;
                case "--control-pipe": controlPipe = args[++i]; break;
                case "--inject": injectPath = args[++i]; break;
                case "--start-seq": startSeq = args[++i]; break;
                case "--step-ms": stepMs = int.Parse(args[++i]); break;
                case "--keepalive-ms": keepAliveMs = int.Parse(args[++i]); break;
                case "--if-index": ifIndex = int.Parse(args[++i]); break;
                case "--if-guid": ifGuid = args[++i]; break;
                case "--local-ip": localAddress = args[++i]; break;
                case "--wlan-ssid": wlanSsid = args[++i]; break;
                case "--wlan-profile": wlanProfile = args[++i]; break;
                case "--no-wlan": wlanConnect = false; break;
                case "--wlan-timeout-ms": wlanTimeoutMs = int.Parse(args[++i]); break;
                case "--wlan-retry-sec": wlanRetrySec = int.Parse(args[++i]); break;
                case "--no-wlan-retry": wlanRetrySec = 0; break;
                case "--no-vcam": vcamOn = false; break;
                case "--vcam-name": vcamName = args[++i]; break;
                case "--vcam-clsid": vcamClsid = args[++i]; break;
                case "--vcam-lifetime":
                    vcamLifetime = args[++i].Equals("system", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    break;
                case "--vcam-access":
                    vcamAccess = args[++i].Equals("all", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    break;
                case "--no-ndi": ndiOn = false; break;
                case "--ndi-name": ndiName = args[++i]; break;
                case "--upscale": upscale = VideoPipelineOptions.ParseUpscale(args[++i]); break;
                case "--upscale-algo": upscaleAlgo = args[++i]; break;
                case "--hwdec": hwdec = VideoPipelineOptions.ParseHwDecode(args[++i]); break;
                case "--sharpen": sharpen = VideoPipelineOptions.ParseSharpen(args[++i]); break;
                case "--sharpen-strength":
                    sharpenStrength = float.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
                    break;
                case "--denoise": denoise = VideoPipelineOptions.ParseDenoise(args[++i]); break;
                case "--color": colorSettings = args.ElementAtOrDefault(++i) ?? ""; break;
                case "--lut": lutPath = args.ElementAtOrDefault(++i) ?? ""; break;
                case "--flip": flip = SwitchValue(args, ref i, "--flip"); break;
                case "--mirror": mirror = SwitchValue(args, ref i, "--mirror"); break;
            }
        }

        ColorCorrection color;
        try
        {
            ColorCube? lut = null;
            if (lutPath != null)
            {
                if (!Path.IsPathFullyQualified(lutPath) || !lutPath.EndsWith(".cube", StringComparison.OrdinalIgnoreCase))
                    throw new FormatException("--lut requires an absolute .cube path");
                using var input = File.OpenText(lutPath);
                lut = ColorCube.Read(input);
            }
            color = new ColorCorrection(colorSettings, lut);
            if (color.Enabled) Console.WriteLine($"[color] {colorSettings}, LUT: {lutPath ?? "off"}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or ArgumentException or NotSupportedException)
        {
            Console.Error.WriteLine($"[color] {ex.Message}");
            return 2;
        }

        var pipeline = new VideoPipelineOptions
        {
            Upscale = upscale,
            UpscaleAlgo = upscaleAlgo,
            HwDecode = hwdec,
            Sharpen = sharpen,
            SharpenStrength = sharpenStrength,
            Denoise = denoise,
            Flip180 = flip,
            Mirror = mirror,
        };

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
        if (seconds > 0) cts.CancelAfter(TimeSpan.FromSeconds(seconds));
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

        Console.WriteLine($"lunabridge-service — {ip}:6666 -> {width}x{height} -> ring '{ringName}'");
        if (pipeline.Describe() != "off") Console.WriteLine($"[pipe ] quality pipeline: {pipeline.Describe()}");

        // Adapterbindung aufloesen. Die ifIndex ist NICHT stabil: Windows gibt demselben Adapter nach
        // einem Reboot, einer Treiberneuinstallation oder einem USB-Umstecken eine neue Nummer
        // (gemessen 2026-12-02: derselbe TP-Link-Adapter ging von 39 auf 19), und beide Dienste
        // melden danach "kein Adapter mit ifIndex n" bei frames=0, obwohl der Adapter da ist.
        // --if-guid ist die stabile Identitaet; --if-index bleibt der Rueckfall fuer Installationen
        // ohne GUID und fuer den Moment, in dem der Adapter (noch) fehlt.
        int? pinIndex = ResolvePinIndex(ifGuid, ifIndex, announce: true);

        // Erst das Netz, dann der Ring: haengt die Kamera an einem WLAN-Adapter, den Windows
        // gespeichert hat, aber gerade nicht verbunden haelt, wuerde jeder TCP-Versuch ins Leere
        // laufen. Der erste Join passiert hier beim Start; scheitert er, steht der Grund im Log,
        // und WlanAutoRetry versucht es im Betrieb weiter (siehe unten), solange kein Bild ankommt.
        if (wlanConnect)
        {
            var first = await JoinCameraWlanAsync(pinIndex, wlanSsid, wlanProfile,
                                                  TimeSpan.FromMilliseconds(Math.Max(1000, wlanTimeoutMs)),
                                                  verbose: true, cts.Token);
            if (first.Full.Length > 0) Console.WriteLine($"[wlan ] {first.Full}");
        }
        else
        {
            Console.WriteLine("[wlan ] automatic WLAN connection off (--no-wlan)");
        }

        using var ring = FrameRing.Create(ringName, width, height, width);
        Console.WriteLine($"[ring ] ready: {FrameRing.RequiredSize(width, height) / 1024} KiB, {ring.Slots} slots, " +
                          $"{width}x{height}, Stride {width}, {ring.FrameBytes} bytes/frame");

        // Virtuelle Kamera (Media Foundation) - der Dienst ist ihr Wirt, nicht mehr eine
        // separate VCamSample.exe. Sie startet NACH dem Ring: die Media-Source oeffnet den
        // Ring beim ersten Frame, und der muss bereits im GLOBALEN Namensraum liegen, sonst
        // sieht der Frame Server (NT AUTHORITY\LocalService, Sitzung 0) ihn nicht
        // (OpenFileMapping -> GetLastError=2) und liefert stillschweigend das Ersatzbild.
        // Ein Fehlschlag ist nicht fatal: der DirectShow-Filter bedient OBS/ffmpeg weiter.
        // Die Media-Source muss die Geometrie auch dann kennen, wenn der Ring gerade
        // nicht offen ist: der Kamera-Frame-Server uebernimmt ihre Formate beim
        // Anlegen der Geraetesitzung ein einziges Mal. Ohne diesen Eintrag faellt die
        // Source auf 1280x720 zurueck, und die Kamera bleibt dauerhaft 720p, selbst
        // wenn der Ring 1920x1080 liefert (Symptom 2026-12-05 an "LunaBridge 2").
        try
        {
            using var ringKey = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(
                $@"SOFTWARE\LunaBridge\Rings\{ringName}");
            ringKey?.SetValue("Width", width, Microsoft.Win32.RegistryValueKind.DWord);
            ringKey?.SetValue("Height", height, Microsoft.Win32.RegistryValueKind.DWord);
            Console.WriteLine($"[ring ] geometry {width}x{height} -> HKLM\\SOFTWARE\\LunaBridge\\Rings\\{ringName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ring ] WARNING: geometry not stored in registry: {ex.Message}");
        }

        VirtualCameraHost? vcam = null;
        if (vcamOn)
        {
            vcam = new VirtualCameraHost(vcamName, vcamClsid, vcamLifetime, vcamAccess);
            Console.WriteLine(vcam.TryStart(out var vcamMsg) ? $"[vcam] {vcamMsg}" : $"[vcam] WARNING: {vcamMsg}");
        }
        else
        {
            Console.WriteLine("[vcam] virtual camera disabled (--no-vcam)");
        }

        // NDI-Ausgabe: zweiter, unabhaengiger Konsument desselben Rings. Ohne Empfaenger wird
        // nichts kopiert und nichts gesendet (Zero-Load); fehlt die NDI-Runtime, laeuft der
        // Dienst unveraendert weiter. Der Quellname kommt aus --vcam-name, damit zwei Kameras
        // auf einem Rechner als "LunaBridge" und "LunaBridge 2" auseinanderzuhalten sind.
        NdiOutputWorker? ndi = null;
        Task? ndiTask = null;
        if (ndiOn)
        {
            var ndiSourceName = string.IsNullOrWhiteSpace(ndiName) ? vcamName : ndiName!;
            ndi = NdiOutputWorker.Start(ring, ndiSourceName, cts.Token);
            if (ndi is not null) ndiTask = ndi.RunAsync();
        }
        else
        {
            Console.WriteLine("[ndi ] output disabled (--no-ndi)");
        }

        using var decoder = new FfmpegHevcDecoder(width, height, pipeline, ffmpegPath);
        var startCodes = string.IsNullOrWhiteSpace(startSeq)
            // Auth + live. The gimbal start pose (226 BACK_CENTER) is NOT sent here: it is ACKed but ignored
            // before the live pipeline runs, so CameraLink sends it once the camera reports a running stream
            // (notification 8234). See CameraLinkOptions.GimbalHomeDelayMs / SendGimbalBackCenter.
            ? new ushort[] { LunaCommands.AuthCheck, LunaCommands.StartLive }
            : startSeq.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(s => ushort.Parse(s.Trim())).ToArray();
        Console.WriteLine($"[start] sequence: {(startCodes.Length == 0 ? "(none)" : string.Join(", ", startCodes))} " +
                          $"(step {stepMs} ms, keepalive {keepAliveMs} ms)");
        await using var link = new CameraLink(new CameraLinkOptions
        {
            Host = ip,
            NetworkInterfaceIndex = pinIndex,
            // Nach jedem Verbindungsversuch neu aufloesen: der ifIndex wandert (Reboot, Treiber,
            // Umstecken) und der Dienst startet meist vor seinem Adapter. Ohne das bleibt ein beim
            // Start falsch geratener Pin fuer die gesamte Laufzeit stehen.
            ResolveInterfaceIndex = () => ResolvePinIndex(ifGuid, ifIndex, announce: false),
            LocalAddress = localAddress,
            StartSequence = startCodes,
            StartStepDelayMs = stepMs,
            KeepAliveInterval = TimeSpan.FromMilliseconds(keepAliveMs),
        });
        link.Log += m => Console.WriteLine($"[link ] {m}");

        // Instant-Replay-Puffer (Block C, Punkt 8): haelt die letzten replaySeconds Sekunden der
        // Access Units der Kamera im Speicher. Bewusst die codierten Units und nicht die dekodierten
        // Bilder: 30 s HEVC kosten ein paar Dutzend MB, dieselbe Spanne als NV12 waere ~3 GB.
        ReplayBuffer? replay = replaySeconds > 0 ? new ReplayBuffer(TimeSpan.FromSeconds(replaySeconds)) : null;
        long lastAuTs = 0;
        long ausFed = 0;
        link.VideoFrame += au =>
        {
            Volatile.Write(ref lastAuTs, au.TimestampMs);
            Interlocked.Increment(ref ausFed);
            replay?.Add(au.Data, au.TimestampMs);
            decoder.Feed(au.Data);
        };
        if (replay is not null)
            Console.WriteLine($"[repl] Instant-Replay-Puffer aktiv: {replaySeconds} s Fenster, " +
                              $"Zielordner '{(replayDir ?? Path.Combine(AppContext.BaseDirectory, "Clips"))}'");

        // decode loop: ffmpeg -> ring, plus parked-gimbal recovery
        var studioColor = new ColorOutput(color);
        var park = new ParkedFrameDetector();
        var slate = outageSlate ? new LunaBridge.Core.Diagnostics.OutageSlate(width, height, Environment.TickCount64) : null;
        var publish = new object();
        long decoded = 0;
        bool standby = false;
        int rewakes = 0;
        var rewakeGate = System.Diagnostics.Stopwatch.StartNew();
        var decodeTask = Task.Run(async () =>
        {
            var buf = new byte[decoder.FrameBytes];
            while (!cts.IsCancellationRequested)
            {
                try
                {
                    if (!await decoder.TryReadFrameAsync(buf, cts.Token)) break;
                    long timestamp = Volatile.Read(ref lastAuTs);
                    // Never let an artistic LUT trigger a spurious standby wake.
                    bool parked = (rewake || outageSlate) && park.Feed(buf, width, height, width);
                    if (parked) standby = true;
                    else if (park.FlatRun == 0) standby = false;
                    studioColor.Apply(buf, width, height);
                    lock (publish)
                    {
                        if (slate != null && standby) ring.WriteFrame(slate.Frame, timestamp);
                        else
                        {
                            slate?.Live(Environment.TickCount64);
                            ring.WriteFrame(buf, timestamp);
                        }
                        Interlocked.Increment(ref decoded);
                    }

                    // Standby sends flat frames; a long flat run means the head folded.
                    if (rewake && parked && !link.LiveHeld && rewakeGate.Elapsed > TimeSpan.FromSeconds(15))
                    {
                        rewakeGate.Restart();
                        rewakes++;
                        Console.WriteLine($"[park ] {park.Threshold} flat frames - gimbal looks parked, re-waking (#{rewakes})");
                        Console.WriteLine(await link.RecoverLiveAsync(link.SessionNumber, wake: true)
                            ? "[park ] wake ladder + start pose + live re-sent (cmd 248, cmd 118, cmd 226 {2:2}, cmd 1)"
                            : "[park ] wake failed, link looks down - will retry");
                    }
                }
                catch (OperationCanceledException) { break; }
            }
        });

        // stall watchdog: the camera can simply STOP sending video while the TCP session stays up.
        // Measured 2026-11-26: ~30 fps for ~95 s, then decoded 0,0 fps with frames frozen, keep-alive
        // cmd 129 still answered (code=200) and a spontaneous code=8302 (gimbal/standby state). The
        // parked-frame recovery above can never fire in that case - no frames arrive at all. Re-request
        // the live stream with cmd 1 (no display impact); only escalate to the gimbal wake (cmd 118) as
        // a last resort, because that is what blocks the camera's own display.
        // Escalation ladder per stall (5 s per step): cmd 1, cmd 1, then the wake ladder, then the wake
        // ladder again, and after STALL_REBUILD_MAX steps a fresh TCP session. The last step is the one
        // that was missing until 2026-12-01: the camera can ACK every command on a session whose live
        // pipeline is dead, and only a NEW session revives it (6 min of ACKed cmd 1, cleared ~45 s after
        // a second session from the same adapter). See CameraLink.RebuildSession.
        // Ein kurzer Aussetzer darf nicht ~6 s eingefrorenes Bild kosten: gemessen 2026-12-08
        // stand das Bild im Verbraucher 153 Frames (~6 s) still, weil der Watchdog erst nach 5 s
        // eingriff - der Re-Request (cmd 1) brachte es dann sofort zurueck. Deshalb kommt der
        // erste Re-Request nach STALL_QUICK_MS; erst danach gilt wieder der alte 5-s-Takt.
        const int STALL_QUICK_MS = 1200;  // erster Re-Request (frueher fest 5 s)
        const int STALL_QUICK_MAX = 3;    // so viele schnelle Versuche, dann 5-s-Takt
        const int STALL_WAKE_AFTER = 3;   // ab hier die Wake-Leiter statt cmd 1 (die wirkt langsam)
        var stallTask = Task.Run(async () =>
        {
            if (!stallOn && slate == null) return;
            if (stallOn) Console.WriteLine(stallRebuild > 0
                ? $"[stall] watchdog active - re-request at {STALL_QUICK_MS}ms (x{STALL_QUICK_MAX}), then every 5s; wake ladder after {STALL_WAKE_AFTER} escalations, session rebuild after {stallRebuild}"
                : "[stall] watchdog active - session rebuild disabled (--stall-rebuild 0)");
            long lastSeen = Interlocked.Read(ref ausFed);
            long session = link.SessionNumber;
            var idle = System.Diagnostics.Stopwatch.StartNew();
            int attempts = 0;    // alle Re-Requests dieses Stalls
            int escalation = 0;  // nur die aus dem 5-s-Takt (fuer die Leiter)
            while (!cts.IsCancellationRequested)
            {
                try { await Task.Delay(500, cts.Token); } catch { break; }
                if (slate != null)
                {
                    lock (publish)
                        if (slate.Due(Environment.TickCount64))
                            ring.WriteFrame(slate.Frame, Volatile.Read(ref lastAuTs));
                }
                if (!stallOn) continue;
                long now = Interlocked.Read(ref ausFed);
                long current = link.SessionNumber;
                if (now != lastSeen || current != session || !link.IsConnected)
                {
                    session = current; lastSeen = now; idle.Restart(); attempts = 0; escalation = 0; continue;
                }
                // Gewollte Pause (stop-live / release-preview): die Kamera behaelt ihre Vorschau,
                // der Watchdog darf live nicht zurueckholen - sonst kaempft er gegen den Anwender.
                if (link.LiveHeld) { idle.Restart(); attempts = 0; escalation = 0; continue; }
                int graceMs = attempts < STALL_QUICK_MAX ? STALL_QUICK_MS : 5000;
                if (idle.Elapsed < TimeSpan.FromMilliseconds(graceMs)) continue;

                attempts++;
                string how;
                if (attempts <= STALL_QUICK_MAX)
                {
                    how = await link.RecoverLiveAsync(current, wake: false) ? "cmd 1" : "re-request failed";
                }
                else if (stallRebuild > 0 && ++escalation >= stallRebuild)
                {
                    // Every command on this session was ACKed and still not one video AU: the camera's
                    // live pipeline is dead on this connection. Only a new session rebuilds it - measured
                    // 2026-12-01, where exactly this step was missing and the stall lasted six minutes.
                    how = link.RebuildSession($"no video for {idle.Elapsed.TotalSeconds:0}s")
                        ? "session rebuild - socket dropped, fresh session"
                        : "session rebuild skipped (not connected)";
                    attempts = 0; escalation = 0; // fresh session -> go back to the gentle path
                }
                else if (stallWake && escalation >= STALL_WAKE_AFTER)
                {
                    how = await link.RecoverLiveAsync(current, wake: true)
                        ? "cmd 226 {2:2} + cmd 1 (gimbal start pose)"
                        : "re-home failed";
                }
                else
                {
                    how = await link.RecoverLiveAsync(current, wake: false) ? "cmd 1" : "re-request failed";
                }
                Console.WriteLine($"[stall] no video for {idle.Elapsed.TotalSeconds:1}s - live re-requested ({how})");
                idle.Restart();
            }
        });

        // command injector — reverse-engineering aid. Lines appended to the control file are sent to the
        // camera INSIDE this session, so a candidate command (e.g. 49 = OPEN_OLED, 128 = PREVIEW_MODE_SET)
        // can be tried without dropping the stream and blanking OBS. One command per line:
        //     "<code> [hexbody]"      e.g.  "49"   or   "128 0801"
        // Lines starting with '#' and blank lines are ignored; only content appended AFTER startup runs.
        var injectTask = Task.Run(async () =>
        {
            if (string.IsNullOrEmpty(injectPath)) return;
            long consumed = 0;
            try { if (File.Exists(injectPath)) consumed = new FileInfo(injectPath).Length; } catch { }
            Console.WriteLine($"[inject] control file: {injectPath} (only NEWLY appended lines are sent)");
            while (!cts.IsCancellationRequested)
            {
                try { await Task.Delay(500, cts.Token); } catch { break; }
                string text;
                try
                {
                    using var fs = new FileStream(injectPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    if (fs.Length <= consumed) continue;
                    fs.Seek(consumed, SeekOrigin.Begin);
                    using var sr = new StreamReader(fs);
                    text = await sr.ReadToEndAsync();
                    consumed = fs.Length;
                }
                catch { continue; }

                foreach (var raw in text.Split('\n'))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (!ushort.TryParse(parts[0], out var code))
                    {
                        Console.WriteLine($"[inject] '{line}': no command number - skipped");
                        continue;
                    }
                    byte[] body = Array.Empty<byte>();
                    if (parts.Length > 1)
                    {
                        string hex = parts[1];
                        if (hex.Length % 2 != 0)
                        {
                            Console.WriteLine($"[inject] '{line}': hex body odd - skipped");
                            continue;
                        }
                        try { body = Convert.FromHexString(hex); }
                        catch { Console.WriteLine($"[inject] '{line}': hex body unreadable - skipped"); continue; }
                    }
                    Console.WriteLine($"[inject] -> cmd {code}, body {body.Length} B");
                    bool ok = await link.TrySendAsync(code, body, TimeSpan.FromSeconds(3));
                    Console.WriteLine($"[inject] cmd {code}: {(ok ? "confirmed (code=200)" : "no/differing reply")}");
                }
            }
        });

        // control channel (Phase 6) — the WPF app drives this session through the named pipe: status,
        // gimbal, preview hand-back, live re-acquire and the raw injector. The mapping lives in
        // LunaControlHandler so it is unit-tested; here it is only wired to the live link.
        Task? controlTask = null;
        if (controlOn)
        {
            // Forward reference: the status lambda below needs the handler's lens, and the handler needs
            // the lambda. The lambda only runs once a request arrives, long after this assignment.
            LunaControlHandler? handler = null;
            handler = new LunaControlHandler(link, () => new LunaStatus(
                Connected: link.IsConnected,
                // geometry from the RING, not from the camera: the ring exists from startup, so the UI has
                // real numbers before the camera reports anything (link.StreamWidth is 0 until then)
                Width: ring.Width,
                Height: ring.Height,
                Fps: link.StreamFps,
                Frames: Interlocked.Read(ref decoded),
                PendingReplies: link.PendingReplies,
                Angle: null,
                // No prose from here: the client owns the wording of its status line (the ring
                // geometry above already carries everything the UI shows).
                Note: null,
                // Which session is this? Two services answer the same question and differ only by their
                // adapter (both cameras are 192.168.42.1), so the client needs these facts to label the
                // selected camera with the network it is really on instead of its own settings.
                NetworkInterfaceIndex: pinIndex,
                AdapterName: pinIndex is { } idx ? NetworkAdapterService.NameOfIndex(idx) : null,
                Host: ip,
                PipeName: controlPipe,
                VcamName: vcamOn ? vcamName : null,
                // What the decoder really does (the flags sit in the service registration, the UI
                // only mirrors them). "off" means the byte-for-byte old path.
                Pipeline: pipeline.Describe(),
                // The camera's own zoom report ("6x"), or null while unknown. Only the camera can say
                // where the lens really is: a mode change resets it to 1x without anyone asking. Reported
                // in DISPLAY units, i.e. multiplied by the fitted lens (only the handler knows which one;
                // it is set on every set-zoom) - with the 1.5x tele lens the camera's 15x reads as 22.5x.
                Zoom: double.IsNaN(link.LastZoom)
                    ? null
                    : $"{LunaPhotography.ToDisplayZoom(link.LastZoom, handler?.LensId):0.0#}x",
                // The camera's image settings page as last read (the read-back after a set, or after the
                // camera changed something itself). Null until the first read - the UI shows "unbekannt"
                // rather than inventing a page.
                Image: link.LastImageSettings,
                // Recording and deep tracking: both come from the camera itself (8208/cmd 15 for the
                // capture, the 0x85 stream samples for the track), never from our own request.
                Capture: link.LastCaptureStatus is { } cap
                    ? new LunaCaptureState(cap.IsCapturing, cap.State.ToString(), cap.CaptureTimeSeconds,
                                           link.LastRecordFile)
                    : null,
                Track: link.LastTrackData is { } trk
                    ? new LunaTrackState(link.IsTracking, trk.State.ToString(),
                                         trk.Rect?.X, trk.Rect?.Y, trk.Rect?.Width, trk.Rect?.Height,
                                         link.TrackFrames)
                    : null,
                // Die Bildkomposition, die die Kamera selbst gemeldet hat (cmd 244/245 oder Meldung
                // 8318). Sie ist der Beleg dafuer, dass SET_PRESET_COMPOSITION angekommen ist - das
                // code=200 allein ist keiner.
                Composition: link.LastComposition is { } comp
                    ? new LunaCompositionState(comp.X, comp.Y, comp.Width, comp.Height)
                    : null,
                // The ring this service publishes - the WPF app opens it read-only for its own preview.
                RingName: ringName,
                StudioColorActive: studioColor.Active,
                // NDI output, worded by the service (see the record): "runtime not found" is a
                // different situation from "off" and the client must not have to guess which.
                Ndi: ndiOn ? ndi?.Status ?? "runtime not found" : "off",
                // NDI gewuenscht, aber kein Sender -> die Runtime fehlt. Genau dann bietet die GUI
                // den Download an; "off" (bewusst abgeschaltet) darf den Knopf nicht zeigen.
                NdiRuntimeMissing: ndiOn && ndi is null,
                // Wer das Bild gerade abgreift (OBS auf Programm, vMix im Vorschaufenster). Nur der
                // Sender kann das fragen - die Kamera weiss es nicht. null = keine Auskunft moeglich.
                NdiTally: ndiOn ? ndi?.TallyText : null,
                // Hardware-Telemetrie (Akku, Karte, Temperatur) - ausschliesslich aus dem, was die
                // Kamera selbst gemeldet hat. Null, solange sie nichts gemeldet hat; die Oberflaeche
                // schreibt dann "unbekannt" statt einer erfundenen Zahl.
                Telemetry: TelemetryOf(link),
                Replay: handler?.ReplayState,
                Version: LunaVersion.Current),
                // Instant-Replay-Puffer (Block C, Punkt 8): der Puffer und der Remuxer werden hier
                // hereingereicht, damit der Handler testbar bleibt - er kennt nur die Funktion, nicht
                // ffmpeg. Geschrieben wird mit demselben ffmpeg, mit dem auch dekodiert wird.
                replay: replay,
                replayDirectory: () => replayDir ?? Path.Combine(AppContext.BaseDirectory, "Clips"),
                writeClip: replay is null
                    ? null
                    : (clip, dir, ct) => ReplayClipWriter.SaveAsync(clip, dir, null, ffmpegPath, ct),
                // Every control round trip goes into the same log as the link traffic: when a button in the
                // app does nothing, the first question is always "which command actually reached the camera".
                log: line => Console.WriteLine(line));
            var server = new LunaControlServer(controlPipe, request => request.Command == ColorOutput.Command
                ? Task.FromResult(studioColor.Set(request.Color)) : handler.HandleAsync(request));
            Console.WriteLine($"[ctl ] control pipe '{server.PipeName}' ready " +
                              "(status, set-angle, get-angle, back-center, wake-head, acquire-live, " +
                              "release-preview, restart-live, stop-live, inject, start-record, stop-record, " +
                              "get-record, start-track, stop-track, get-track" +
                              (replay is null ? "" : ", save-replay") + ")");
            controlTask = server.RunAsync(cts.Token);
        }
        else
        {
            Console.WriteLine("[ctl ] control pipe disabled (--no-control)");
        }

        // WLAN-Wiederholung: der Start-Join oben lief einmal. Schaltet der Anwender die Kamera erst
        // danach ein (oder faellt das WLAN spaeter weg), versucht es dieser Task alle wlanRetrySec
        // Sekunden erneut — aber nur, solange der Steuerkanal nicht steht. Laeuft das Bild, wird
        // nicht mal netsh gerufen.
        if (wlanConnect && wlanRetrySec > 0)
            Console.WriteLine($"[wlan ] retry: every {wlanRetrySec} s while no frame arrives");
        else if (wlanConnect)
            Console.WriteLine("[wlan ] WLAN retry off (--wlan-retry-sec 0)");

        var wlanRetryTask = Task.Run(() => WlanAutoRetry.RunAsync(
            TimeSpan.FromSeconds(wlanConnect ? Math.Max(0, wlanRetrySec) : 0),
            // Jede Wiederholung loest die GUID neu auf: wird der Adapter erst nach dem Dienststart
            // angesteckt (Kamera 2 haengt an einem USB-Stick), findet sie ihn dann von selbst.
            ct => JoinCameraWlanAsync(ResolvePinIndex(ifGuid, ifIndex, announce: false), wlanSsid, wlanProfile,
                                      TimeSpan.FromMilliseconds(Math.Max(1000, wlanTimeoutMs)),
                                      verbose: false, ct),
            () => link.IsConnected,
            (attempt, outcome) => Console.WriteLine(attempt == 1
                ? $"[wlan ] {outcome.Full}"
                : $"[wlan ] retry #{attempt}: {outcome.Short}"),
            cts.Token));

        // stats
        var statsTask = Task.Run(async () =>
        {
            long lastSeq = 0, lastAus = 0;
            bool geometryWarned = false;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            double lastT = 0;
            while (!cts.IsCancellationRequested)
            {
                try { await Task.Delay(1000, cts.Token); } catch { break; }
                long seq = Interlocked.Read(ref decoded);
                long aus = Interlocked.Read(ref ausFed);
                double t = sw.Elapsed.TotalSeconds;
                double fps = (seq - lastSeq) / Math.Max(0.001, t - lastT);
                double auRate = (aus - lastAus) / Math.Max(0.001, t - lastT);
                Console.WriteLine($"[stat ] decoded {fps:0.0} fps | wire {auRate:0.0} AU/s | frames={seq} | " +
                                  $"geometry={link.StreamWidth}x{link.StreamHeight}@{link.StreamFps} | connected={link.IsConnected}");
                // Die Kamera bestimmt ihre Stream-Groesse selbst; ffmpeg skaliert sie auf die Ring-Groesse
                // (siehe FfmpegHevcDecoder.ScaleFilter) — seitenverhaeltnis-treu, der Rest wird schwarz
                // aufgefuellt. Einmal laut sagen, wenn beides abweicht — sonst sucht man bei Bildfehlern
                // (Verzerrung, schwarze Balken) an der falschen Stelle.
                if (!geometryWarned && link.StreamWidth > 0 &&
                    (link.StreamWidth != width || link.StreamHeight != height))
                {
                    geometryWarned = true;
                    double srcAr = (double)link.StreamWidth / Math.Max(1, link.StreamHeight);
                    double dstAr = (double)width / Math.Max(1, height);
                    string bars = Math.Abs(srcAr - dstAr) < 0.01
                        ? "without bars (same aspect ratio)"
                        : srcAr < dstAr ? "with black pillars left/right"
                                        : "with black bars top/bottom";
                    Console.WriteLine($"[stat ] note: camera streams {link.StreamWidth}x{link.StreamHeight}, " +
                                      $"ring/filter are {width}x{height} — ffmpeg scales aspect-ratio-preserving " +
                                      $"{bars}, sharpness follows the stream size.");
                }
                lastSeq = seq; lastAus = aus; lastT = t;
            }
        });

        try { await link.RunAsync(cts.Token); }
        catch (OperationCanceledException) { }
        cts.Cancel();
        try { await Task.WhenAll(decodeTask, statsTask, stallTask, injectTask, wlanRetryTask, ndiTask ?? Task.CompletedTask, controlTask ?? Task.CompletedTask); } catch { }
        ndi?.Dispose();
        NdiRuntime.Shutdown();
        vcam?.Dispose();
        Console.WriteLine($"stopped — {ring.PublishedSeq} frames written to '{ringName}'");
        return 0;
    }

    /// <summary>
    /// Baut die Telemetrie-Zeile aus dem, was die Kamera selbst gemeldet hat (Akku 8195/8196,
    /// Karte cmd 166/8198, Temperatur 8214, Restaufnahme 8225). Fehlt alles, kommt null zurueck -
    /// nicht ein leeres Objekt: die Oberflaeche soll "unbekannt" schreiben koennen und nicht "0 %".
    ///
    /// Ein Wert von 0 wird als "nicht gemeldet" behandelt (Akkutemperatur, Restaufnahme), weil die
    /// Kamera diese Felder weglaesst statt sie zu nullen. Beim Kartenzustand ist 0 dagegen ein
    /// echter Wert (STOR_CS_PASS).
    /// </summary>
    private static LunaTelemetryState? TelemetryOf(CameraLink link)
    {
        var battery = link.LastBattery;
        var storage = link.LastStorage;
        var temp = link.LastTemperature;
        var remain = link.LastRemain;

        if (battery is null && storage is null && temp is null && remain is null) return null;

        return new LunaTelemetryState(
            BatteryPercent: battery?.Percent,
            BatteryOnAdapter: battery?.OnAdapter,
            BatteryTempC: battery is { TemperatureC: > 0 } ? battery.TemperatureC : null,
            SdFreeBytes: storage is { SpaceKnown: true } ? storage.FreeBytes : null,
            SdTotalBytes: storage is { SpaceKnown: true } ? storage.TotalBytes : null,
            SdState: storage?.State.ToString(),
            SdRemainingSeconds: remain is { RecordingSeconds: > 0 } ? remain.RecordingSeconds : null,
            SdRemainingPhotos: remain is { Photos: > 0 } ? remain.Photos : null,
            CamTempC: temp?.ValueC,
            CamTempState: temp?.State.ToString());
    }

    /// <summary>
    /// Liest einen Ja/Nein-Schalter der CLI, der auch ohne Wert stehen darf: <c>--flip</c> (an)
    /// oder <c>--flip on|off</c>. Ohne die zweite Form koennte das Qualitaets-Skript einen
    /// gesetzten Schalter nicht mehr entfernen — es muesste den binPath umbauen, und genau das
    /// tut es nirgends. Ein Folgeargument, das selbst ein Schalter ist (<c>--</c>...), gehoert
    /// nicht zu diesem Flag.
    /// </summary>
    private static bool SwitchValue(string[] args, ref int i, string flag)
    {
        if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
            return VideoPipelineOptions.ParseSwitch(args[++i], flag);
        return true;
    }

    /// <summary>
    /// Adapterbindung aufloesen: <c>--if-guid</c> gewinnt (stabil ueber Reboots), <c>--if-index</c>
    /// ist der Rueckfall. Fehlt der Adapter zur GUID, wird der alte Index benutzt und der Grund
    /// geloggt — nie stillschweigend gar nicht binden, denn dann raet Windows den Adapter (Internet
    /// weg oder die falsche Kamera). <paramref name="announce"/> steuert die Logzeile: beim Start
    /// einmal, in der WLAN-Wiederholung nicht jede Minute.
    ///
    /// Drei Faelle, nicht zwei: der Adapter kann <em>da sein</em>, ohne dass sein ifIndex schon
    /// lesbar ist (Karte ohne aktive Verbindung hat keine IPv4-Properties) — genau das passiert,
    /// wenn der Dienst vor dem Stick startet. Dann wird <c>null</c> zurueckgegeben und der naechste
    /// Versuch loest neu auf, statt auf einen alten <c>--if-index</c> auszuweichen: der zeigt nach
    /// einem Reboot auf einen fremden Adapter und der Link stirbt dauerhaft mit "invalid argument".
    /// </summary>
    private static int? ResolvePinIndex(string? ifGuid, int? ifIndex, bool announce)
    {
        if (string.IsNullOrWhiteSpace(ifGuid)) return ifIndex;
        var (found, resolved) = NetworkAdapterService.ResolveId(ifGuid);
        if (found && resolved > 0)
        {
            if (announce)
                Console.WriteLine(ifIndex is int old and > 0 && old != resolved
                    ? $"[net ] adapter binding: --if-guid {ifGuid} -> ifIndex {resolved} (binPath named {old})"
                    : $"[net ] adapter binding: --if-guid {ifGuid} -> ifIndex {resolved}");
            return resolved;
        }
        if (found)
        {
            if (announce)
                Console.WriteLine($"[net ] adapter {ifGuid} is present but its ifIndex is not readable yet " +
                                  "- not falling back to --if-index, the next attempt re-resolves it");
            return null;
        }
        if (announce)
            Console.WriteLine(ifIndex is int fallback and > 0
                ? $"[net ] WARNING: no adapter with GUID {ifGuid} - falling back to --if-index {fallback} " +
                  $"({SocketPinning.NativeNameOfIndex(fallback) ?? "index does not exist"})"
                : $"[net ] WARNING: no adapter with GUID {ifGuid} and no --if-index - socket stays unbound");
        // Ein Rueckfall auf einen Index, der gar kein WLAN-Adapter ist, kann nur schiefgehen:
        // gemessen 2026-12-05 zeigte --if-index 19 auf ethernet_32768 und jeder Versuch starb mit
        // "invalid argument". Lieber ungebunden weiterprobieren (naechster Versuch loest die GUID
        // neu auf) als dauerhaft auf den falschen Adapter zeigen.
        if (ifIndex is int fb and > 0 && !SocketPinning.IsWirelessIndex(fb))
        {
            if (announce)
                Console.WriteLine($"[net ] WARNING: --if-index {fb} is not a Wi-Fi adapter either - " +
                                  "leaving the socket unbound and re-resolving the GUID next attempt");
            return null;
        }
        return ifIndex;
    }

    /// <summary>
    /// Ein Join-Versuch auf das Kamera-WLAN (eine netsh-Runde): Adapter aufloesen, Passendes Profil
    /// finden, verbinden. Liefert die Protokollzeile(n) zurueck, statt selbst zu schreiben — so
    /// benutzt der Start denselben Code wie die Wiederholung im Betrieb.
    ///
    /// Ohne Ziel (--wlan-ssid) wird aus den gespeicherten Windows-Profilen abgeleitet. Zwei Kameras
    /// in Reichweite sehen dabei gleich aus — dann wird NICHT geraten, sondern gelistet, welche
    /// Profile gefunden wurden. Ein Fehlschlag ist nur ein Hinweis: die Kamera kann trotzdem schon
    /// verbunden sein (Windows hat selbst gejoint), und der Anwender kann es in der Oberflaeche
    /// nachholen.
    /// </summary>
    /// <param name="verbose">Beim Start true: dann steht die Fortschrittszeile "verbinde ..." im Log.</param>
    private static async Task<WlanJoinOutcome> JoinCameraWlanAsync(
        int? ifIndex, string? ssid, string? profileName, TimeSpan timeout, bool verbose, CancellationToken token)
    {
        string? adapter = ifIndex is int idx and > 0 ? NetworkAdapterService.NameOfIndex(idx) : null;
        if (ifIndex is int missing and > 0 && adapter is null)
        {
            return WlanJoinOutcome.Failed(
                $"WARNING: no adapter with ifIndex {missing} - WLAN connection skipped.",
                $"no adapter with ifIndex {missing}");
        }

        if (string.IsNullOrWhiteSpace(ssid))
        {
            IReadOnlyList<WlanConnector.WlanProfileEntry> profiles;
            try
            {
                profiles = WlanConnector.ParseProfiles(
                    await WlanConnector.RunNetshAsync("wlan show profiles", token));
            }
            catch (Exception ex)
            {
                return WlanJoinOutcome.Failed(
                    $"WARNING: saved profiles not readable: {ex.Message}",
                    $"profiles not readable: {ex.Message}");
            }

            var match = WlanConnector.MatchCameraProfile(profiles, adapter);
            if (match is null)
            {
                var cameras = profiles.Select(p => p.Name)
                    .Where(n => n.Contains("Luna", StringComparison.OrdinalIgnoreCase) ||
                                n.EndsWith(".OSC", StringComparison.OrdinalIgnoreCase))
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                return cameras.Count == 0
                    ? WlanJoinOutcome.Failed(
                        "no saved camera WLAN profile found - connect the camera once in the " +
                        "Windows WLAN settings, after that it runs automatically here.",
                        "no camera WLAN profile saved")
                    : WlanJoinOutcome.Failed(
                        $"multiple camera WLANs saved ({string.Join(", ", cameras)}) - not unique, " +
                        "pass the SSID to the service: --wlan-ssid \"<ssid>\".",
                        $"multiple camera WLANs saved ({string.Join(", ", cameras)})");
            }

            ssid = match;
        }

        if (verbose)
            Console.WriteLine($"[wlan ] connecting '{ssid}'{(adapter is null ? "" : $" on '{adapter}'")} ...");

        WlanConnector.WlanConnectResult result;
        try
        {
            result = await WlanConnector.EnsureConnectedAsync(adapter, ssid, profileName, timeout, token);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            return WlanJoinOutcome.Failed($"WARNING: {ex.Message}", ex.Message);
        }

        return WlanJoinOutcome.From(result);
    }
}

/// <summary>
/// Schreibt vor jede Zeile die Uhrzeit (HH:mm:ss.fff). Der Dienst leitet <see cref="Console"/> in die
/// Logdatei um, deshalb genuegt diese eine Stelle - auch die Ausgaben anderer Klassen laufen darueber.
/// </summary>
internal sealed class TimestampTextWriter(TextWriter inner) : TextWriter
{
    public override Encoding Encoding => inner.Encoding;
    public override void Write(char value) => inner.Write(value);
    public override void Write(string? value) => inner.Write(value);
    public override void WriteLine() => inner.WriteLine();
    public override void WriteLine(string? value)
        => inner.WriteLine(value is null ? "" : $"{DateTime.Now:HH:mm:ss.fff} {value}");
}
