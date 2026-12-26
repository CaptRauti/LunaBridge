using LunaBridge.Core.Ipc;
using LunaBridge.Core.Link;
using LunaBridge.Core.Protocol;
using LunaBridge.Core.Video;
using LunaBridge.Service;

// lunabridge-service — the controller service (Phase 4).
//
//   [Luna Ultra] --TCP 6666--> CameraLink --HEVC AU--> ffmpeg --NV12--> FrameRing
//
// The DirectShow filter (Phase 5) reads the ring and exposes it as a camera.
// The WPF app (Phase 6) drives THIS session over the named pipe ("lunabridge-control") — it never
// opens its own camera session, because the camera answers only one client at a time.
//
//   lunabridge-service [--ip 192.168.42.1] [--width 1280] [--height 720]
//                      [--ring LunaBridgeFrames] [--seconds 0] [--no-rewake]
//                      [--no-stall-wake] [--no-stall] [--stall-rebuild <n>] [--inject <control-file>]
//                      [--no-control] [--control-pipe lunabridge-control]
//                      [--start-seq 39,1] [--step-ms 400] [--keepalive-ms 10000]
//                      [--ffmpeg <path>] [--service] [--log <file>]
//
// Qualitaet/Upscaling (Phase: post-decode pipeline). Default ist AUS - das Bild bleibt exakt wie
// bisher (CPU-swscale, bilinear). Alles laeuft in der -vf-Kette des ffmpeg-Kindprozesses, es gibt
// keine neue native Abhaengigkeit und keinen GPU-Speicher im Ring.
//                      [--upscale off|cpu|cuda|vulkan]   (cpu = lanczos; cuda/vulkan = GPU)
//                      [--upscale-algo <name>]          (cpu/cuda: lanczos, bicubic, ...; vulkan: ewa_lanczos, ...)
//                      [--hwdec off|cuda]               (HEVC auf der GPU decodieren - groesster CPU-Gewinn)
//                      [--sharpen off|cas|unsharp] [--sharpen-strength <0..1>]
//                      [--denoise off|hqdn3d]
// Beispiel 1080p auf NVIDIA:  --width 1920 --height 1080 --upscale cuda --hwdec cuda --sharpen cas
//
// Optional nach ffmpeg auf der CPU, je Instanz beim Start, fuer alle Ring-Leser (nicht HEVC-Replay):
//   --color 0.02,1.05,0.95 --lut "C:\Looks\Studio.cube"   (auch einzeln nutzbar)
//   Helligkeit -1..1, Kontrast 0..2, Saettigung 0..2; neutral 0,1,1. Danach RGB-LUT
//   (BT.709, trilinear, LUT_3D_SIZE 2..65, optional DOMAIN_MIN/MAX, keine 1D-Stufe).
//   Absoluter, fuer das Dienstkonto lesbarer Pfad. Fehler: Startabbruch mit Code 2.
// Mehr-Kamera: ein Prozess je Kamera, jeder mit eigenem Ring und eigenem Steuerkanal.
// Die Kamera steckt an GENAU EINEM Adapter; ohne --if-index waere unbestimmt, welche
// gemeint ist (alle Kameras sind 192.168.42.1).
//                      [--if-index <n>] [--local-ip 192.168.42.x]
//                      [--vcam-name "LunaBridge (Luna A)"] [--vcam-clsid {GUID}]
//                      [--no-vcam] [--vcam-lifetime session|system] [--vcam-access user|all]
//
// WLAN beim Start (Phase 9): ist das Kamera-AP nicht verbunden, wird das gespeicherte
// Windows-Profil gejoint, damit die erste TCP-Verbindung nicht ins Leere laeuft.
//                      [--wlan-ssid "<ssid>"] [--wlan-profile "<profilname>"]
//                      [--wlan-timeout-ms 20000] [--no-wlan]
// Ohne --wlan-ssid wird aus den gespeicherten Profilen abgeleitet; sind zwei Kameras
// gespeichert, wird nicht geraten, sondern der Fund im Log gelistet.
//
// Ohne --service laeuft die EXE als Konsolenprozess (wie bisher, GUI-kompatibel).
// MIT --service uebernimmt der Dienst-Wirt (install-service.bat registriert sie).

// The console is piped into the app's log pane; without this the German messages and the degree
// signs from GimbalAngle.ToString() arrive as mojibake (CP850 -> UTF-8 boundary).
try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }

// ---- Wirt-Auswahl ---------------------------------------------------------
// Ein Dienst wird vom SCM ohne Argumente gestartet; die Parameter (IP, Ring,
// ffmpeg) stehen im binPath der Registrierung.
if (args.Contains("--service"))
{
    System.ServiceProcess.ServiceBase.Run(new LunaBridgeWindowsService(args));
    return 0;
}

return await LunaBridgeEngine.RunAsync(args);
