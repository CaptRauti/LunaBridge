using LunaBridge.Core.Ipc;
using LunaBridge.Core.Link;
using LunaBridge.Core.Networking;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Update;
using LunaBridge.Core.Video;

namespace LunaBridge.Service;

// Die eigentliche Arbeit: [Luna Ultra] --TCP 6666--> CameraLink --HEVC--> ffmpeg --NV12--> FrameRing.
// Zwei Wirte benutzen dieselbe Methode: der Konsolenstart (Program.cs, mit Konsolenfenster bzw. der
// WPF-Steuerung) und der Windows-Dienst (WindowsServiceHost.cs). Alles, was die Engine ausgibt, geht
// ueber Console - im Dienst wird das per Console.SetOut in eine Logdatei umgeleitet.
internal static class LunaBridgeEngine
{
    public static async Task<int> RunAsync(string[] args, CancellationToken token = default)
    {
        string ip = "192.168.42.1";
        int width = 1280, height = 720;
        string ringName = FrameRing.DefaultName;
        string ffmpegPath = "ffmpeg";
        int seconds = 0;
        bool rewake = true;
        bool stallWake = true;
        bool stallOn = true;
        bool controlOn = true;
        string injectPath = "";
        string startSeq = "";
        int stepMs = 400;
        int keepAliveMs = 10000;
        int? ifIndex = null;          // Socket an diesen Adapter binden (Multi-Kamera)
        string? localAddress = null;  // Quelladresse binden (Alternative zu --if-index)
        bool vcamOn = true;
        string vcamName = VirtualCameraHost.DefaultFriendlyName;
        string vcamClsid = VirtualCameraHost.DefaultSourceClsid;
        int vcamLifetime = 0;   // 0 = Session (stirbt mit diesem Prozess), 1 = System
        int vcamAccess = 1;     // 0 = CurrentUser, 1 = AllUsers (braucht Admin - der Dienst hat es)
        string controlPipe = LunaControlCommands.DefaultPipeName;  // pro Instanz eigener Kanal (Mehr-Kamera)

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
                case "--no-rewake": rewake = false; break;
                case "--no-stall-wake": stallWake = false; break;
                case "--no-stall": stallOn = false; break;
                case "--no-control": controlOn = false; break;
                case "--control-pipe": controlPipe = args[++i]; break;
                case "--inject": injectPath = args[++i]; break;
                case "--start-seq": startSeq = args[++i]; break;
                case "--step-ms": stepMs = int.Parse(args[++i]); break;
                case "--keepalive-ms": keepAliveMs = int.Parse(args[++i]); break;
                case "--if-index": ifIndex = int.Parse(args[++i]); break;
                case "--local-ip": localAddress = args[++i]; break;
                case "--no-vcam": vcamOn = false; break;
                case "--vcam-name": vcamName = args[++i]; break;
                case "--vcam-clsid": vcamClsid = args[++i]; break;
                case "--vcam-lifetime":
                    vcamLifetime = args[++i].Equals("system", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    break;
                case "--vcam-access":
                    vcamAccess = args[++i].Equals("all", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    break;
            }
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
        if (seconds > 0) cts.CancelAfter(TimeSpan.FromSeconds(seconds));
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

        Console.WriteLine($"lunabridge-service — {ip}:6666 -> {width}x{height} -> ring '{ringName}'");

        using var ring = FrameRing.Create(ringName, width, height, width);
        Console.WriteLine($"ring ready: {FrameRing.RequiredSize(width, height) / 1024} KiB, {ring.Slots} slots, {ring.FrameBytes} bytes/frame");

        // Virtuelle Kamera (Media Foundation) - der Dienst ist ihr Wirt, nicht mehr eine
        // separate VCamSample.exe. Sie startet NACH dem Ring: die Media-Source oeffnet den
        // Ring beim ersten Frame, und der muss bereits im GLOBALEN Namensraum liegen, sonst
        // sieht der Frame Server (NT AUTHORITY\LocalService, Sitzung 0) ihn nicht
        // (OpenFileMapping -> GetLastError=2) und liefert stillschweigend das Ersatzbild.
        // Ein Fehlschlag ist nicht fatal: der DirectShow-Filter bedient OBS/ffmpeg weiter.
        VirtualCameraHost? vcam = null;
        if (vcamOn)
        {
            vcam = new VirtualCameraHost(vcamName, vcamClsid, vcamLifetime, vcamAccess);
            Console.WriteLine(vcam.TryStart(out var vcamMsg) ? $"[vcam] {vcamMsg}" : $"[vcam] WARNUNG: {vcamMsg}");
        }
        else
        {
            Console.WriteLine("[vcam] virtuelle Kamera deaktiviert (--no-vcam)");
        }

        using var decoder = new FfmpegHevcDecoder(width, height, ffmpegPath);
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
            NetworkInterfaceIndex = ifIndex,
            LocalAddress = localAddress,
            StartSequence = startCodes,
            StartStepDelayMs = stepMs,
            KeepAliveInterval = TimeSpan.FromMilliseconds(keepAliveMs),
        });
        link.Log += m => Console.WriteLine($"[link ] {m}");

        long lastAuTs = 0;
        long ausFed = 0;
        link.VideoFrame += au =>
        {
            Volatile.Write(ref lastAuTs, au.TimestampMs);
            Interlocked.Increment(ref ausFed);
            decoder.Feed(au.Data);
        };

        // decode loop: ffmpeg -> ring, plus parked-gimbal recovery
        var park = new ParkedFrameDetector();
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
                    ring.WriteFrame(buf, Volatile.Read(ref lastAuTs));

                    // Standby sends flat frames; a long flat run means the head folded.
                    if (rewake && park.Feed(buf, width, height, width) && rewakeGate.Elapsed > TimeSpan.FromSeconds(15))
                    {
                        rewakeGate.Restart();
                        rewakes++;
                        Console.WriteLine($"[park ] {park.Threshold} flat frames - gimbal looks parked, re-waking (#{rewakes})");
                        Console.WriteLine(await link.RestartLiveAsync()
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
        var stallTask = Task.Run(async () =>
        {
            if (!stallOn) { Console.WriteLine("[stall] watchdog disabled (--no-stall)"); return; }
            long lastSeen = Interlocked.Read(ref ausFed);
            var idle = System.Diagnostics.Stopwatch.StartNew();
            int attempts = 0;
            while (!cts.IsCancellationRequested)
            {
                try { await Task.Delay(1000, cts.Token); } catch { break; }
                long now = Interlocked.Read(ref ausFed);
                if (now != lastSeen) { lastSeen = now; idle.Restart(); attempts = 0; continue; }
                if (idle.Elapsed < TimeSpan.FromSeconds(5) || !link.IsConnected) continue;

                attempts++;
                string how;
                if (stallWake && attempts >= 4)
                {
                    how = await link.RestartLiveAsync()
                        ? "cmd 226 {2:2} + cmd 1 (gimbal start pose)"
                        : "re-home failed";
                    attempts = 0; // stream flowing again -> go back to the gentle path
                }
                else
                {
                    how = await link.AcquireLiveAsync() ? "cmd 1" : "re-request failed";
                }
                Console.WriteLine($"[stall] no video for {idle.Elapsed.TotalSeconds:0}s - live re-requested ({how})");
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
            Console.WriteLine($"[inject] control file: {injectPath} (nur NEU angehaengte Zeilen werden gesendet)");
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
                        Console.WriteLine($"[inject] '{line}': keine Befehlsnummer - uebersprungen");
                        continue;
                    }
                    byte[] body = Array.Empty<byte>();
                    if (parts.Length > 1)
                    {
                        string hex = parts[1];
                        if (hex.Length % 2 != 0)
                        {
                            Console.WriteLine($"[inject] '{line}': Hex-Body ungerade - uebersprungen");
                            continue;
                        }
                        try { body = Convert.FromHexString(hex); }
                        catch { Console.WriteLine($"[inject] '{line}': Hex-Body unlesbar - uebersprungen"); continue; }
                    }
                    Console.WriteLine($"[inject] -> cmd {code}, body {body.Length} B");
                    bool ok = await link.TrySendAsync(code, body, TimeSpan.FromSeconds(3));
                    Console.WriteLine($"[inject] cmd {code}: {(ok ? "bestaetigt (code=200)" : "keine/abweichende Antwort")}");
                }
            }
        });

        // control channel (Phase 6) — the WPF app drives this session through the named pipe: status,
        // gimbal, preview hand-back, live re-acquire and the raw injector. The mapping lives in
        // LunaControlHandler so it is unit-tested; here it is only wired to the live link.
        Task? controlTask = null;
        if (controlOn)
        {
            var handler = new LunaControlHandler(link, () => new LunaStatus(
                Connected: link.IsConnected,
                // geometry from the RING, not from the camera: the ring exists from startup, so the UI has
                // real numbers before the camera reports anything (link.StreamWidth is 0 until then)
                Width: ring.Width,
                Height: ring.Height,
                Fps: link.StreamFps,
                Frames: ring.PublishedSeq,
                PendingReplies: link.PendingReplies,
                Angle: null,
                // No prose from here: the client owns the wording of its status line (the ring
                // geometry above already carries everything the UI shows).
                Note: null,
                // Which session is this? Two services answer the same question and differ only by their
                // adapter (both cameras are 192.168.42.1), so the client needs these facts to label the
                // selected camera with the network it is really on instead of its own settings.
                NetworkInterfaceIndex: ifIndex,
                AdapterName: ifIndex is { } idx ? NetworkAdapterService.NameOfIndex(idx) : null,
                Host: ip,
                PipeName: controlPipe,
                VcamName: vcamOn ? vcamName : null,
                Version: LunaVersion.Current));
            var server = new LunaControlServer(controlPipe, handler.HandleAsync);
            Console.WriteLine($"[ctl ] control pipe '{server.PipeName}' bereit " +
                              "(status, set-angle, get-angle, back-center, wake-head, acquire-live, " +
                              "release-preview, restart-live, stop-live, inject)");
            controlTask = server.RunAsync(cts.Token);
        }
        else
        {
            Console.WriteLine("[ctl ] control pipe disabled (--no-control)");
        }

        // stats
        var statsTask = Task.Run(async () =>
        {
            long lastSeq = 0, lastAus = 0;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            double lastT = 0;
            while (!cts.IsCancellationRequested)
            {
                try { await Task.Delay(1000, cts.Token); } catch { break; }
                long seq = ring.PublishedSeq;
                long aus = Interlocked.Read(ref ausFed);
                double t = sw.Elapsed.TotalSeconds;
                double fps = (seq - lastSeq) / Math.Max(0.001, t - lastT);
                double auRate = (aus - lastAus) / Math.Max(0.001, t - lastT);
                Console.WriteLine($"[stat ] decoded {fps:0.0} fps | wire {auRate:0.0} AU/s | frames={seq} | " +
                                  $"geometry={link.StreamWidth}x{link.StreamHeight}@{link.StreamFps} | connected={link.IsConnected}");
                lastSeq = seq; lastAus = aus; lastT = t;
            }
        });

        try { await link.RunAsync(cts.Token); }
        catch (OperationCanceledException) { }
        cts.Cancel();
        try { await Task.WhenAll(decodeTask, statsTask, stallTask, injectTask, controlTask ?? Task.CompletedTask); } catch { }
        vcam?.Dispose();
        Console.WriteLine($"stopped — {ring.PublishedSeq} frames written to '{ringName}'");
        return 0;
    }
}
