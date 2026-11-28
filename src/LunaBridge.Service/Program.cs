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
//                      [--no-stall-wake] [--inject <control-file>] [--no-control]
//                      [--start-seq 39,226,1] [--step-ms 400] [--keepalive-ms 10000]
//                      [--ffmpeg <path>] [--service] [--log <file>]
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
