# LunaBridge

**English** | [Deutsch](README.de.md)

Turn an **Insta360 Luna Ultra** into a **Windows webcam** — over Wi-Fi, no phone in the loop.
Picture **and** camera control from the PC: gimbal, zoom and lens, exposure and white balance,
**recording**, **deep tracking**, live preview.

The camera's live preview is a reverse-engineered HEVC stream on the camera's own
Wi-Fi AP (`192.168.42.1`, TCP `6666`, UCD2 framing). LunaBridge connects to that
stream and republishes it as a **virtual camera** and an **NDI source**. DirectShow consumers (OBS, the
bundled ffmpeg, most Win32 capture apps) and NDI receivers (OBS via DistroAV, vMix, NDI Studio Monitor)
see it as a normal capture device. Apps
that capture through **Media Foundation only** (Chrome, the Windows 11 Camera app)
need the Media Foundation virtual-camera path instead; see [Status](#status).

> Independent project. Not affiliated with, endorsed by, or supported by Insta360
> (Arashi Vision Inc.). "Insta360" and "Luna" are trademarks of Arashi Vision Inc.,
> used here for identification only. No Insta360 SDK is used.

<p align="center">
  <img src="docs/images/lunabridge-client.png" alt="LunaBridge on Windows" width="640">
</p>

## Highlights

**The Luna Ultra as a normal Windows webcam — over Wi-Fi, no phone in the loop.**
The camera's live picture is republished as a virtual camera, so OBS, Teams, Zoom, the Windows
Camera app and Chrome/Edge see it as an ordinary capture device.
*Why you need it:* the Luna Ultra is a superb camera that otherwise only talks to Insta360's phone
app. LunaBridge turns it into a camera the software you already use can pick up — no capture card,
no HDMI, no phone.

**Fixed positions, hotkeys and Stream Deck buttons.**
Six presets per camera — pan, tilt, zoom step and lens in one — with `Ctrl+1` … `Ctrl+6` and a local
HTTP endpoint (`127.0.0.1`) that Stream Deck or Bitfocus Companion can drive directly.
*Why you want this:* the positions you use again and again (lectern, wide, pulpit) should sit on one
press instead of being steered by hand — and a control surface next to the machine should be able to
move the head without taking over the mouse.

**Recording and NDI tally at a glance.**
A red frame and `REC` on the preview as soon as the camera records; a green or orange frame with
`PROGRAM`/`PREVIEW` as soon as an NDI receiver (OBS DistroAV, vMix, TriCaster) takes the picture.
*Why you want this:* "is it recording?" and "am I on air?" are the two questions that must be
answered by a glance — asking comes too late.

**Battery, card and temperature in the status line.**
The camera reports its own hardware: charge level, mains operation, free space on the card,
remaining recording time and sensor temperature. The line only shows what the camera actually
reported — "no report from the camera yet" instead of a made-up 0 % — and turns orange when the
battery drops below 15 %, the card is nearly full or the sensor runs hot.
*Why you want this:* the battery dies in the middle of a session, and the card fills up; both are
knowable beforehand — the camera already knows, it just never says so on the PC.

**Pull recordings off the card without removing it.**
The clip browser (**Recordings…**) lists the videos on the camera's memory card — date, length and
size — and downloads them straight to the PC over the camera's own Wi-Fi file service. Nothing on the
card is touched: no delete, no overwrite.
*Why you need it:* the card sits inside the camera, and the camera is up on the rig — pulling it means
stopping the recording, dismantling the rig and hunting for a card reader.

**The last seconds are not gone.**
The service keeps the camera's last seconds in memory; a button press (**Save replay**,
`Ctrl+Shift+R`) writes them to disk as a clip — without touching the camera and without interrupting
the recording. The cut is at the keyframe, repackaged instead of re-encoded.
*Why you want this:* the best moment of the session is the one you did not press record for.

**Overhead and mirror.**
`--flip` rotates the picture 180° for boom and overhead rigs, `--mirror` mirrors horizontally; the app
reverses the pan/tilt direction to match, so "left" stays left.
*Why you want this:* a hanging camera otherwise delivers an upside-down picture, and the controls run
the wrong way.

**Full camera control from the PC.**
Gimbal (pan/tilt), a zoom bar with lens choice (wide 1–15×, tele 4.5–22.5×), a tele window,
exposure and white balance, recording start/stop and deep tracking — all from the client.
*Why you need it:* the head stands on a desk or a tripod, usually out of reach. Walking over to it —
or grabbing the phone — for every framing change ruins the take.

**Three layouts — one for each job.**
*Assistant* puts the three things you actually do in a session in front (record, save the last
seconds, aim the head) and folds everything else under *More*; *Cockpit* is the full board with tabs
for camera, image, diagnostics and log; *Studio* keeps control on the left and a big preview on the
right. All three expose the same functions, and the choice is remembered — as is the **colour world**
(system, light, dark), dark title bars included.
*Why you want this:* the person at the lectern wants three buttons, the operator in the control room
wants everything on screen at once, and a dark studio wants a dark window.

**Recording runs on the camera, not on the PC.**
Start/stop from the client; the file lands on the camera's own card with the settings configured
there, and the live picture keeps running (measured: unchanged ~30 fps).
*Why you need it:* you keep the camera's own quality and stabilisation, the PC carries no extra
capture load, and the file is where you expect it.

**Deep tracking you can verify.**
Start/stop works like pressing the joystick button on the camera, and the in-app live preview draws
the tracking rectangle as a red box.
*Why you need it:* you see whether the tracker has really locked onto your subject — before you
record, not after.

**Patrol, and a spot the camera holds itself.**
The camera pans smoothly between two saved positions (speed and dwell per end adjustable); any manual
move of the head and switching tracking on hold the patrol, the same button resumes it. During deep
tracking the followed person is put on one of the **nine fixed positions** of the Insta360 app — or on
any spot you dial in **in frame fractions** (`±0.45`, so the composition is the same whether wide or
long) — and the **camera keeps them there with its own control loop**. The PC sends the spot once per
change; a second controller on the same axis is what made the picture judder.
*Why you need it:* a locked-off tripod shot gets boring after two minutes, a centred followed person
is the most boring centre of frame there is, and a sponsor banner needs a free corner. All of it runs
without a second person at the head.

**NDI output — every camera its own NDI source.**
Each service announces its picture on the network as an NDI source (`MACHINENAME (LunaBridge)`), so
OBS (DistroAV), vMix and any other NDI receiver grab it directly — no virtual camera, no second
stream from the camera, no extra software.
*Why you need it:* NDI is the standard in live production, it gives you a second independent path to
the picture on the same machine, and it costs nothing while nobody is watching — with no receiver
attached the service copies no frame at all.

**Two cameras, two adapters, two sources.**
Every Luna Ultra gets its own Wi-Fi adapter and its own service — two virtual cameras and two NDI
devices that can be captured independently.
*Why you need it:* two angles without a switcher and without a second PC.

**Sharper picture, decided at the service, switchable at runtime.**
Decoding and scaling are no longer hard-wired: `--upscale`, `--hwdec`, `--sharpen` and `--denoise`
turn on Lanczos scaling, GPU decoding and contrast-adaptive sharpening, and the client switches it
per camera (Advanced → Image quality) from a profile list that shows what is *really* running.
*Why you need it:* the camera sends 720p over Wi-Fi and Teams/OBS scale that themselves — cheaply.
Scaling once, properly, before the picture reaches the app looks better and costs less CPU, and
decoding on the GPU frees the CPU for the rest of the machine.

**Wi-Fi that heals itself.**
The service joins the camera's saved Wi-Fi profile by itself when it starts and repeats the join
once a minute while no picture arrives.
*Why you need it:* the camera may be switched on long after the PC — you don't have to babysit the
link, and you get a clear note in the log instead of a silent black picture.

**A session that heals itself.**
If frames stop for minutes the service rebuilds the session on its own; if the head parks (flat,
grey picture) it re-wakes it and restarts live.
*Why you need it:* unattended operation — a stream that recovers instead of a black window you have
to notice.

**Help that works without internet.**
The in-app **Help** button opens a six-step quick guide with Wi-Fi help and troubleshooting.
*Why you need it:* while you are joined to the camera's Wi-Fi you have no internet — the help has to
be local.

**One file for support.**
**Export logs (ZIP)** collects the GUI log, the settings, the status of both cameras, adapter and
network facts and the service logs into a single file.
*Why you need it:* one attachment instead of ten questions.

**No .NET install, one UAC prompt.**
The package carries its own runtime; `Install.cmd` needs a single UAC prompt.
*Why you need it:* it runs on a clean Windows box.

**Free and open.**
Apache-2.0, no Insta360 SDK, no account, no telemetry.

## Download & install

Windows 10 2004+ or Windows 11, 64-bit. **No .NET install needed** — the package
carries its own runtime.

1. Download `LunaBridge-<version>-win-x64.zip` from the
   [latest release](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Unpack it into a permanent folder and run **`Install.cmd`** (one UAC prompt).
3. Join the camera's Wi-Fi AP (`Luna Ultra … OSC`) and start **LunaBridge Client** — or press
   **Connect Wi-Fi** in the client. If the camera is already a saved Wi-Fi profile, the service
   joins it by itself as soon as it starts and writes the result to the log.

> **Important: one Wi-Fi connection per camera.** LunaBridge binds to **one** Wi-Fi adapter
> (`--if-index`) and keeps its link to the camera's access point up permanently. Use a
> **second** adapter (a USB Wi-Fi stick) for that and leave it to the camera alone. Whoever
> pairs the camera over the PC's only Wi-Fi adapter loses that adapter's internet: Windows
> cannot be in your home/office network and the camera network on the same adapter at the same
> time. See [Two cameras, two adapters](#two-cameras-two-adapters).

Pick the camera in your app:

| Consumer | Device |
| --- | --- |
| Teams, Camera app, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, older Win32 apps | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` for camera 2 (NDI; needs the free NDI runtime, see [NDI output](#ndi-output)) |

In the client: **Export logs (ZIP)** collects the GUI log, settings, the status of both
cameras, adapter/network facts and the service logs into one file for support requests.
**Check for updates at startup** (plus *Check now*) fetches new releases from GitHub, and
**Uninstall** removes the service and the virtual camera again. The option
**Move the head live while the slider is held** makes the gimbal follow the slider directly —
without it the head moves only when you let go.

**Wi-Fi without hand work (1.1.5/1.1.6):** the service **joins the camera's saved Wi-Fi profile by
itself when it starts** and logs the result — if that fails you get a clear note in the log
instead of a silent no-picture. **As long as no picture arrives, it repeats the join once a
minute** (1.1.6), so the camera may be switched on later — the service fetches it by itself.
**Connect Wi-Fi** in the client does the same on demand (for
example after the camera was off), and the **Help** button opens a quick guide inside the app —
six steps to a picture, Wi-Fi help, troubleshooting — with a shortcut to the full manual, so it
works in the camera WLAN where there is no internet.

**Camera control from the PC (1.1.13/1.1.14):** the client drives the **camera** over the service, not
over the camera's phone app. **Gimbal** (pan/tilt, with the live option above), a **zoom bar with lens
choice** (wide 1–15×, tele 4.5–22.5×) and a **tele window** that crops the tele lens out of the stream
(1.1.13). **Recording start/stop** runs **on the camera with the settings configured there** and the
live picture keeps running while it records (measured: unchanged ~30 fps); the file stays on the
camera's card and the app shows its name (1.1.14). **Deep tracking start/stop** works like pressing the
joystick button on the camera, and the **live preview inside the app** shows the picture with the
tracking rectangle drawn on top as a red box (1.1.14).

The binaries are unsigned, so SmartScreen will warn once — expected.
Step-by-step instructions, diagnostics and uninstall: [install guide (English)](packaging/install/README-INSTALL.en.md) · [Deutsch](packaging/install/README-INSTALL.md).
Full operating manual (installation to uninstall, every window and message):
[**User Manual (PDF)**](docs/User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](docs/Bedienungsanleitung.pdf) —
both ship in the release archive and next to the client in `help\`.

Rebuilding the release archive yourself:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.8
```

## Two cameras, two adapters

Each Luna Ultra gets **its own Wi-Fi adapter** and **its own service**. Both cameras answer on
`192.168.42.1` — the only thing that tells them apart is the adapter (`ifIndex`) the service is
bound to.

1. Join the first camera with the first adapter, run `Install.cmd` (camera 1 → virtual camera
   `LunaBridge Virtual Camera`).
2. Join the second camera with the second adapter, then run
   [`scripts/install-lunabridge2.ps1`](scripts/install-lunabridge2.ps1) **elevated**
   (camera 2 → `LunaBridge 2 Virtual Camera`).
3. In the LunaBridge client pick the camera at the top: the **Wi-Fi adapter** row shows which
   network *that* camera sits on (`WLAN 4 (ifIndex 46)`) so two cameras cannot be mixed up.

If two cameras share one adapter, pairing fails or the video link drops — every camera needs its
own connection.

## NDI output

Each service also announces its picture as an **NDI source** on the network — no extra software, no
second stream from the camera:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

The machine-name prefix comes from the NDI runtime, not from LunaBridge. Requires the free NDI
runtime (NDI 5 or 6, from ndi.video) on the machine running the service; without it the service runs
unchanged and the client's **NDI:** line reads `runtime not found` — a **Download NDI runtime**
button next to that line opens the official page. With no receiver attached the
service copies no frame and sends nothing — the ring is only read once a receiver connects.
`--no-ndi` disables the output, `--ndi-name` renames it (installer: `-NoNdi`, `-NdiName`). Details:
manual section 17. NDI receivers must look on the normal LAN/WLAN — not inside the camera's own
isolated AP subnet `192.168.42.0/24`.

## Image quality (upscaling, GPU decoding, sharpening)

Design, measurements and what was left out: [`docs/design/upscaling-and-image-quality.md`](docs/design/upscaling-and-image-quality.md).

The camera sends 720p over Wi-Fi; the service decodes HEVC and writes NV12 frames into the shared
ring that the virtual camera and NDI read. **How** that happens is a setting of the service, not a
fixed code path:

| Service switch | Values | Default |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= old behaviour) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | published geometry (ring, virtual camera, NDI) | `1280` / `720` |

**Practical note on `--hwdec cuda`:** with hardware decoding the decoded frames are copied back from
VRAM into system RAM (`hwdownload`) before they reach the shared ring `LunaBridgeFrames` and NDI. On a
weak iGPU, two cameras running `--hwdec` mean this readback runs twice over the same PCIe bus — for
720p30, pure CPU decoding (`off`) can give lower bus load and steadier frame rates than `--hwdec`.

Everything happens inside the ffmpeg child process (the `-vf` chain and the hwaccel options). No new
native dependency, no GPU memory in the ring: ffmpeg still writes exactly one NV12 frame of the
target size to `pipe:1`.

**The defaults reproduce the old behaviour byte for byte.** A unit test compares the complete
argument list of `VideoPipelineOptions.Default` with the previously hard-wired one, so "nothing
selected" cannot quietly change the picture.

### What it buys (measured on the dev box, HEVC 720p → 1080p, CPU time per frame)

| Path | CPU/frame |
|---|---|
| passthrough 720p (no scaling) | ~1.2 ms |
| CPU `scale` bilinear *(the old path)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| NVDEC decode + `scale_cuda` | 0.53 ms |
| software decode + CPU lanczos | 8.5 ms |

Two honest notes. Upscaling invents no detail — the source stays 720p, and the win is *one* good
scaling step with Lanczos instead of a second, cheap one inside Teams or OBS, plus CAS sharpening
against the softness Wi-Fi compression leaves behind. And 1440p/2160p output makes the picture
bigger, not better.

### Switching it

* **In the client:** *Advanced → Image quality of the service*, pick a profile, **Apply**. The button
  calls `Set-LunaBridgeQuality.ps1`, which rewrites only the quality flags in the service
  registration (`sc.exe config`) and restarts the service. The virtual camera's registration is
  never touched — recreating it would leave duplicate entries in Teams and Zoom. The status card
  shows under **Image quality:** what the service reports; a service too old to know the field
  reports nothing and the app says so instead of guessing.
* **In a terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` removes all flags, `-DryRun` only prints, `-NoRestart` writes without restarting.
* **At install or update time:** `Install-LunaBridge.ps1` accepts the same switches (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); an
  update without them keeps what the service already had.

Windows asks for rights (UAC) for the profile change, because the service registration lives in
`HKLM\SYSTEM\CurrentControlSet\Services`. The profile sits there too, so it survives updates and
disappearing with the service on uninstall.

### Why the virtual camera follows along

`--width/--height` used to be a trap: ring and DirectShow filter were hard-wired to 1280x720, so a
larger ring meant every frame was read as a shifted slice (diagonal staircases, ghost images, chroma
in the luma plane = greyscale). Both the DirectShow filter and the Media Foundation source now take
the geometry from the **ring header** and announce exactly what the service produces, falling back
to 1280x720 while no ring is running.

## Why this is possible

The camera speaks its own Bluetooth and Wi-Fi protocol. What this project builds is the
**Windows side**: a background service that owns the camera link and a virtual-camera
device that consumes it.

## Architecture

```
[Luna Ultra] --BLE (BE80/81/82)--> [Controller service]   wake / pair / decrypt Wi-Fi credentials
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Controller service]  TCP 6666: UCD2 handshake + live
                                          |
                                UCD2 demux -> HEVC Annex-B access units
                                          |
                                decode (ffmpeg child: CPU or NVDEC) -> NV12 frames,
                                optional Lanczos scale + CAS sharpen (see "Image quality")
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
* **Video pipeline** — the decode step is an ffmpeg child process, configured by
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Its flags are service settings
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); the defaults are the
  previous hard-wired pipeline, verified by a unit test. The client switches them in
  *Advanced → Image quality of the service* via `Set-LunaBridgeQuality.ps1`.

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
| 8 | Second camera (one service per adapter), log export (ZIP), auto-update, uninstall from the GUI, live slider | ✅ done (1.1.0 package) |
| 9 | Wi-Fi auto-join at service start, Wi-Fi reconnect button, in-app help, manuals as PDF in the archive | ✅ done (1.1.5) |
| 10 | Repeat the Wi-Fi join every minute while no picture arrives (camera can be switched on later) | ✅ done (1.1.6) |
| 11 | Picture corruption from the virtual camera: the service scales to the ring size, the filter checks the ring header and returns black instead of a shifted picture | ✅ done (1.1.7) |
| 12 | Stall heals itself: no frames for minutes, the service rebuilds the session on its own | ✅ done (1.1.8) |
| 13 | Installer: `-WlanSsid` with spaces no longer breaks camera 1, and `--if-index` survives the service registration | ✅ done (1.1.9) |
| 14 | Aspect-ratio preserving scaling into the ring (black bars instead of a stretched picture) | ✅ done (1.1.10) |
| 15 | BLE pairing completes instead of aborting with `error` | ✅ done (1.1.11) |
| 16 | Adapter binding survives a reboot (interface GUID instead of the adapter number) | ✅ done (1.1.12) |
| 17 | Zoom bar and lens choice (wide 1–15×, tele 4.5–22.5×), tele window | ✅ done (1.1.13) |
| 18 | Camera control from the PC: recording, deep tracking, live preview in the app, and the file name of a recording | ✅ done (1.1.14) |
| 19 | Virtual camera survives a service restart (the stale ring is replaced instead of the device going dead) | ✅ done (1.1.15) |
| 20 | NDI output: every service announces its picture as its own NDI source (OBS/DistroAV, vMix) | ✅ done (1.1.15) |
| 21 | Image quality on the service: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometry from the ring header, profiles in the client | ✅ done (1.2.3) |
| 22 | Studio control: six PTZ presets (client, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, recording and NDI tally frames | ✅ done (1.2.4) |
| 23 | Hardware telemetry: battery, mains operation, card space, remaining recording time and temperature in the status line and in `/api/status` | ✅ done (1.2.4) |
| 24 | Adapter binding, second round: the link re-resolves the interface GUID before **every** connection attempt (measured 2026-12-05: the same dongle moved from ifIndex 19 to 20, link dead until the service restarted); an `--if-index` without a Wi-Fi adapter is rejected instead of dying with "An invalid argument" | ✅ done (1.2.4) |
| 25 | Profile binding in the setup wizard: **Bind profile to this adapter only** writes the camera Wi-Fi profile exclusively to the selected adapter (`interface=`, `user=all`, `autoSwitch=false`) and clears it from every other wireless adapter (measured 2026-12-05: the internet adapter has no Luna profile afterwards, both streams back at 30 fps) | ✅ done (1.2.4) |
| 26 | Wi-Fi Direct virtual adapters are no longer offered in the adapter list (they report as wireless but can never carry a profile), and profile binding cleans up relative to the **selected** adapter instead of the stored GUID — otherwise the previously bound adapter kept the camera profile | ✅ done (1.2.4) |
| 27 | The geometry switches act on their own **Apply geometry** button (they used to write nothing until the quality block's Apply was pressed, which read like "no function"), and a named preset slot no longer closes the client (a `{}` in a format pattern threw while drawing) | ✅ done (1.2.5) |
| 28 | Clip browser: the **Recordings…** button lists the videos on the camera's memory card (`GET_FILE_LIST` cmd 13 through the **running** service session, `.mp4` + `.lrv` merged into one recording), fetches the size via a range header (`HEAD` answers `405`), downloads one after another over the camera's file service and leaves an aborted file as `.part` instead of passing a half MP4 off as complete (measured 2026-12-06: 53.4 MB byte-exact, `cmd 38` stayed silent → date from the file name) | ✅ done (1.2.6) |
| 29 | Patrol and tracking offset: smooth movement between two preset slots (100 ms steps from the time that actually elapsed, a forced pause is discarded, the patrol holds on any manual move and when tracking switches on) plus a composition offset in **frame fractions** (±0.45) during deep tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` in `/api/status`) | 🟡 patrol measured against the camera (2026-12-06: the head moves steadily 0 ↔ 47° in ~9 s = 6°/s, 3 s hold at both ends, one cycle 22 s, `/api/patrol/start` and `/stop` both `200`) — the tracking offset was **reworked in 1.2.8**: the spot is no longer followed by a client-side angle loop (that juddered) but set on the camera itself (`cmd 244 SET_PRESET_COMPOSITION`, a point for the **centre** of the person plus the app's marker `0.0591 × 0.1051`), which then holds it with its own loop; nine fixed positions like the app, free sliders in frame fractions; measured at the device 2026-12-07 (target `0.267/0.447` → subject centre `0.295/0.454`, top row clamped at the frame edge for a tall person) (1.2.8) |
| 30 | Instant replay on the PC: the last seconds sit in the service's memory and are written to a clip at the press of a button (`--replay-seconds`, **Save replay** button or `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` in `/api/status`); remux to MP4/hvc1 without re-encoding | ✅ triggered against the camera (2026-12-06, `--replay-seconds 15`): the clip holds 14.95 s / 448 frames and decodes without errors (hvc1, 1280×720, 29.97 fps); doing so turned up a fault in the buffer logic that is now fixed — `Take()` started at the newest keyframe instead of the oldest one inside the window, so the clip only held 0.0 s / 1.3 s (1.2.8) |

| 31 | Interface: three layouts (**Assistant** — three big buttons in front, the rest under *More* —, **Cockpit** — the full board with camera/image/diagnostics/log tabs —, **Studio** — control left, big preview right), a **colour world** (system/light/dark, dark title bars, applied before the first window) and **Reset to defaults** in every settings window (that window's fields only, the camera link kept, written only on *Save*) | ✅ done (1.2.8) |

Phases 0–5 are verified against a real Luna Ultra: BLE bootstrap and Wi-Fi join on
the real hardware, then live HEVC demux, decode (720p30) into the
shared ring and an ffmpeg capture from the DirectShow virtual camera.

**Multiple cameras work:** each with its own service on its own adapter — see
[Two cameras, two adapters](#two-cameras-two-adapters); design in
[`docs/design/multi-camera-and-cross-platform.md`](docs/design/multi-camera-and-cross-platform.md).

## When the picture arrives skewed or colourless

Diagonal stair-steps, several times offset ghosts, greyscale with a colour cast: this is not an OBS
format problem, and the camera properties dialog cannot fix it. The cause is a **geometry mismatch
between the ring and whoever reads it**: a reader assuming another size (or row stride) than the ring
actually writes reads every frame as a wrong slice.

Since the scaling fix:

- ffmpeg scales the stream **aspect-ratio preserving** to the ring size
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), so the picture stays
  correct even when the camera delivers something else. A stream that is not 16:9 gets **black bars**
  padded in; up to 1.1.8 it was stretched instead (distorted picture, reported 1 Dec 2026). Sharpness
  follows the stream size; the service logs a `Hinweis` with both sizes and the bar direction the first
  time they differ.
- The filter reads the ring header and, since 1.2.1, announces **exactly the size the ring writes**
  (falling back to 1280×720 while no ring runs). If the header still does not match what the filter
  offers, it returns **black** and logs the reason instead of showing a shifted image. A size changed
  via `--width/--height` therefore takes effect without reinstalling the camera.

Check on the tester's machine:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Two `lunabridge-service.exe` processes (one in session 0 as the service, one started by hand in
session 1) write into the same ring and produce torn frames with displaced bands — that is not a
geometry problem but double operation.

## Build & test

```bash
dotnet build
dotnet test          # 547 tests, incl. a real HEVC round trip verified with ffprobe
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
native/                   DirectShow virtual-camera filter (C++) + Media Foundation source
packaging/install/        installer, updater, Set-LunaBridgeQuality.ps1 (service image quality)
tests/LunaBridge.Core.Tests/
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

Apache-2.0 — see [LICENSE](LICENSE). Copyright 2026 CaptRauti.
