# LunaBridge

**English** | [Deutsch](README.de.md)

Turn an **Insta360 Luna Ultra** into a **Windows webcam** — over Wi-Fi, no phone in the loop.

The camera's live preview is a reverse-engineered HEVC stream on the camera's own
Wi-Fi AP (`192.168.42.1`, TCP `6666`, UCD2 framing). LunaBridge connects to that
stream and republishes it as a **virtual camera**. DirectShow consumers — OBS, the
bundled ffmpeg, most Win32 capture apps — see it as a normal capture device. Apps
that capture through **Media Foundation only** (Chrome, the Windows 11 Camera app)
need the Media Foundation virtual-camera path instead; see [Status](#status).

> Independent project. Not affiliated with, endorsed by, or supported by Insta360
> (Arashi Vision Inc.). "Insta360" and "Luna" are trademarks of Arashi Vision Inc.,
> used here for identification only. No Insta360 SDK is used.

## Download & install

Windows 10 2004+ or Windows 11, 64-bit. **No .NET install needed** — the package
carries its own runtime.

1. Download `LunaBridge-<version>-win-x64.zip` from the
   [latest release](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Unpack it into a permanent folder and run **`Install.cmd`** (one UAC prompt).
3. Join the camera's Wi-Fi AP (`Luna Ultra … OSC`) and start **LunaBridge Client**.

Pick the camera in your app:

| Consumer | Device |
| --- | --- |
| Teams, Camera app, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, older Win32 apps | `LunaBridge Virtual Camera` (DirectShow) |

The binaries are unsigned, so SmartScreen will warn once — expected.
Step-by-step instructions, diagnostics and uninstall: [install guide (English)](packaging/install/README-INSTALL.en.md) · [Deutsch](packaging/install/README-INSTALL.md).

Rebuilding the release archive yourself:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 0.1.0
```

## Why this is possible

The protocol work is already public (see [Protocol notes](docs/PROTOCOL-NOTES.md)).
The part we build is the **Windows side**: a background service that owns the
camera link and a virtual-camera device that consumes it.

## Architecture

```
[Luna Ultra] --BLE (BE80/81/82)--> [Controller service]   wake / pair / decrypt Wi-Fi credentials
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Controller service]  TCP 6666: UCD2 handshake + live
                                          |
                                UCD2 demux -> HEVC Annex-B access units
                                          |
                                decode (Media Foundation / GPU) -> NV12 frames
                                          |
                                shared-memory ring buffer  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow filter DLL]  reads frames, presents a capture device
```

* **Controller service** — the producer. Owns the radio link, does the UCD2
  handshake, demuxes type-1 media frames, decodes, writes frames to a shared
  ring buffer.
* **Virtual camera filter** — a thin DirectShow source filter registered with
  `regsvr32`. It runs inside the consuming app's process and reads frames from
  the ring buffer. This is the same model OBS Virtual Camera uses, and it is why
  the camera shows up in every DirectShow consumer.

**Networking:** a **dedicated second Wi-Fi adapter** joins the camera AP and
carries a `192.168.42.0/24` route, so the main adapter keeps internet/LAN.

## Status

| Phase | Scope | State |
| --- | --- | --- |
| 0 | UCD2 codec, checksum, mock camera server, protocol tests | ✅ done |
| 1 | BLE bootstrap (wake, P-256/AES-GCM handshake, Wi-Fi creds) | ✅ verified (real camera) |
| 2 | Wi-Fi join on 2nd adapter + TCP session | ✅ verified (real camera) |
| 3 | Live start, HEVC demux, verify against the real camera | ✅ verified (real camera) |
| 4 | Decode to frames, shared-memory ring | ✅ verified (real camera, 720p30) |
| 5 | DirectShow virtual camera filter | ✅ verified (real camera, ffmpeg capture) |
| 6 | Service packaging, config, control channel | ✅ installed Windows service, live 720p30 |
| 7 | GUI rework, auto-live on connect, gimbal sliders, installer | ✅ done (0.1.0 package released) |

Phases 0–5 are verified against a real Luna Ultra: BLE bootstrap and Wi-Fi join on
the real hardware, then live HEVC demux, Media Foundation decode (720p30) into the
shared ring and an ffmpeg capture from the DirectShow virtual camera.

**Later (evaluation):** run the Luna as a **client in an infrastructure WLAN**
(station mode) and support **multiple cameras** in one service — see
[`docs/design/station-mode-multi-device.md`](docs/design/station-mode-multi-device.md).

## Build & test

```bash
dotnet build
dotnet test          # 55 tests, incl. a real HEVC round trip verified with ffprobe
```

## Session hygiene (why the gimbal stays awake)

The head parks - points down, flat/grey picture - whenever nothing holds it: that is
the camera's standby state, and on current firmware a bare start-live no longer
unfolds it. So the service

* sends **cmd 118 `{1:5}`** before every start-live (again after every reconnect), and
  never sends **118 `{1:1}`**, which is the app's "fold for album" signal;
* detects the parked state from the decoded frames itself: `ParkedFrameDetector` watches
  the luma spread and, after ~50 flat frames, re-wakes the head and restarts live
  (rate-limited to one attempt per 15 s; `--no-rewake` turns it off);
* sends **cmd 2** (stop live) on a clean shutdown, the way the app leaves a session.

The camera still parks on its own **Auto Power Off** timer once no session is running -
set that to *Never* on the device if the head must stay out.

## Run the mock camera (no hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Run the virtual camera (no hardware)

```bash
# 1. mock camera: loop the HEVC fixture as UCD2 access units
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. producer: camera link -> HEVC demux -> decode -> NV12 shared-memory ring
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. build + register the filter (per-user, no admin required)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. consume it
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

The filter reads the ring (`LunaBridgeFrames`) and repeats the newest frame at
25 fps; with no producer running it delivers black rather than stalling the graph.
Contract between the two sides: `[0..4096) header + slots × (stride × height × 3/2)`
bytes, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` and the
`RingHeader` struct in the filter must stay in sync.

**Consumer matrix (what actually sees the device):** ffmpeg/DirectShow ✅ verified.
Media Foundation-only consumers (Chrome, Windows 11 Camera) do not see a
DirectShow-only filter — that is what the MF virtual-camera path is for.

## Layout

```
src/LunaBridge.Core/      UCD2 codec, checksum, protobuf, Annex-B, protocol types
src/LunaBridge.Mock/      fake Luna Ultra server (UCD2 + media streaming)
src/LunaBridge.Mock.Cli/  runnable mock
src/LunaBridge.Probe/     bring-up CLI: probe a real camera (TCP 6666, live capture)
src/LunaBridge.Service/   Windows service: camera link, decode, frame ring, control pipe
src/LunaBridge.Client/    WPF control app (status, live, gimbal)
native/                   DirectShow virtual-camera filter (C++)
tests/LunaBridge.Core.Tests/
docs/PROTOCOL-NOTES.md    verified protocol facts and sources
scripts/                  install/uninstall helpers (services, autostart)
```

## Credits

Protocol knowledge and public references:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP codec, P-256 + AES-GCM handshake (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protocol handbook, live-view and media documentation (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — measured command IDs and captures.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — community protobuf schema.

## Support

LunaBridge is free and will stay free. If it saved you a phone in the loop, you can
buy me a coffee — that is what keeps the protocol work going:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## License

Apache-2.0 (to be finalised).
