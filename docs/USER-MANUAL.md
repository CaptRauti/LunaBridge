# LunaBridge — User Manual

**Director 2.0.0 — prepare a shot before going live.** Open Director and choose A, B, Split or PiP. In Preview, drag the green frame or use the corner arrows. The frame never appears in Program. With Director focused, press C to cut, F for a half-second fade or G for a one-second fade.

With just one camera live, Auto ON keeps that camera full-screen in Program. Preview still shows the requested layout. Auto OFF can put black areas on air. Enable NDI LAN only on a trusted network; the mixer sends video without audio and requires the NDI runtime.

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [**English**](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0 — Try a look before going live.** Select the camera and open Colour. Pick Studio Natural, Warm Portrait, Product Pop, Teal Amber, Soft Light or Noir, or import a .cube file. Start at 50% LUT intensity and compare with the original. At 0% the LUT has no effect, but brightness, contrast and saturation still apply.

Turn off Compare and select Apply to virtual camera and NDI. If the button stays grey, choose a non-neutral adjustment and check that the updated service is connected. Disable output and edit returns the outputs to the original picture. Closing the panel saves your preview settings for that camera; restarting the service switches the output effect off. Histogram, zebra, thirds, focus peaking and the focus loupe are preview aids only.

This manual covers the **whole path from installation to a running picture**: pairing the camera,
joining its Wi-Fi, feeding the picture into OBS/Teams, moving the head, a second camera,
auto-update, troubleshooting and uninstall. It applies to LunaBridge **1.1.5** and newer.

* Printable copy: `User-Manual.pdf` (ships in the ZIP next to this file)
* Short install guide: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architecture and phase status: [`README.md`](../README.md)

---

## 1. What LunaBridge is

The **Insta360 Luna Ultra** sends its live picture as an HEVC stream over its **own Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge receives that stream on a **second Wi-Fi adapter**,
decodes it on the GPU and publishes it as a **virtual camera**.

| Camera path | Name shown to applications | meant for |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, older Win32 apps |

Both paths show the same picture. Pick whichever device the application offers.

Two programs are involved:

* **Windows service** (`lunabridge-service.exe`) — owns the camera link permanently. Runs without a
  logged-in user and starts automatically at boot.
* **Control GUI** (`LunaBridge.Client`) — status, pairing, head sliders, logs, updates. You may close
  the window at any time — **the picture stays**, because the service keeps running.

---

## 2. Requirements

| | |
|---|---|
| OS | Windows 10 **2004 or newer** (build 19041) or Windows 11, 64-bit |
| Disk | ~1 GB free on `C:` (program, ffmpeg, runtime) |
| Rights | **Administrator for installation only** (service + virtual camera) |
| Wi-Fi | **two** Wi-Fi adapters — see the note below |
| .NET | **not required** — the applications ship their runtime |

> **Important: one Wi-Fi adapter per camera.** LunaBridge binds to **one** adapter (`--if-guid`,
> with `--if-index` as the fallback) and keeps its connection to the camera AP permanently. Use a
> **second** adapter (USB Wi-Fi stick) and leave it to the camera alone. If you pair the camera over
> the PC's only Wi-Fi adapter, that adapter loses its internet — Windows cannot be in the
> home/office network and the camera network at the same time.
>
> **The binding follows the adapter's interface GUID, not its number.** Windows assigns the number
> (`--if-index`) afresh on every start — after a reboot, a driver reinstall or re-plugging the USB
> stick the same adapter may suddenly carry a different one, and the service no longer finds it
> ("kein Adapter mit ifIndex …", the picture stays black). The GUID does not change. The installer
> therefore writes both into the service; an older installation that only knows `--if-index` is
> upgraded by itself on the next run.

---

## 3. Installation

1. Download `LunaBridge-<version>-win-x64.zip` from the
   [release page](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Unpack into a **permanent** folder, e.g. `C:\Tools\LunaBridge-1.1.5`
   (not into `Temp` — the uninstall information points there).
3. Double-click **`Install.cmd`** and confirm the **UAC** prompt.

The installer verifies the package (SHA256), copies the files to `C:\ProgramData\LunaBridge`
(subfolders `app`, `client`, `bin`; settings and logs live there too), registers the Windows service
and the virtual camera, and creates Start-menu and desktop shortcuts. An **Apps & Features** entry
appears as well. There is no second location: the program runs entirely out of
`C:\ProgramData\LunaBridge`, and the shortcuts point there too.

> **SmartScreen.** The binaries are unsigned (no code-signing certificate). Windows reports an
> "unknown publisher" on first start → **More info → Run anyway**. This is expected.

The installer is bilingual (German/English, following the Windows display language) and repeatable:
**installing from the ZIP again is the update path** (see §12).

---

## 4. First run

Order: **adapter → pairing → connect → picture**. The picture appears as soon as the link is up.

### 4.1 Choose the Wi-Fi card for the camera

1. Switch the camera on (battery, not charge-only).
2. Start the **LunaBridge Client** (Start menu) → **Settings…**
3. In the **"Wi-Fi adapter for the camera link"** block pick the **second** adapter.
   "Show wireless adapters only" hides LAN/Bluetooth, "Reload" re-reads the list.
4. **Save**. The main window's **Wi-Fi adapter** row now shows the chosen adapter including its
   `ifIndex` — that is the "this camera sits on this adapter" mapping.

At the bottom of the same window, **Language** switches the interface (German/English); the change
takes effect after reopening the window.

Without a chosen Wi-Fi card nothing is connected: the status row stays at
"(no Wi-Fi adapter selected — open settings)".

### 4.2 Pair the camera (Bluetooth LE)

In **Settings**, block **"Camera & pairing (Bluetooth LE)"**:

| Field/button | Meaning |
|---|---|
| **BLE name** | optional. The camera advertises only the end of its serial number, e.g. `9SVKRS`. Leave empty = the strongest device offering service `BE80` is taken and verified against its device info. |
| **Camera SSID** | name of the camera Wi-Fi, e.g. `Luna Ultra 9SVKRS.OSC`. Set during pairing. |
| **Start pairing** | finds the camera over BLE and reads **SSID and Wi-Fi password** out of it, storing both. |
| **Cancel** | cancels a running pairing attempt. |
| **Simulation (no camera)** | test run without radio — troubleshooting only. |

**The camera asks for approval on its own display — confirm there.** The pairing log then shows e.g.
`Paired: … · S/N … · Wi-Fi “Luna Ultra …OSC” (password read, 12 characters)`. The password is stored
in the settings and is **not** written to the log.

### 4.3 Connect

1. In the main window press **Connect** (happens automatically at startup).
2. If the camera Wi-Fi is not connected yet, **the service joins it itself at startup** (see §7) —
   or you press **Connect Wi-Fi**.
3. **Control channel: connected (pipe '…')** and **Video: running … fps** confirm operation.
4. Select the virtual camera in OBS/Teams/Chrome (§1) — the picture is there.

---

## 5. The main window

The window can be arranged in three ways under **Surface** in the header — **Assistant**, **Cockpit**
and **Studio** (all three offer the same functions; §25 goes through them). Next to it the **colour
world** switch cycles **Match Windows** / **Light** / **Dark** and repaints the Windows title bars
along with the window.

The rest of this chapter describes the **Cockpit** arrangement. Its content sits behind four tabs —
the **Camera** tab holds the camera controls (status, video, recording, tracking and head), the
**Image** tab the image settings (§18), the **Diagnostics** tab the state of the picture and the
stream, and the **Log** tab the log. The service and connection fields sit in a collapsible group of
their own **below the tabs** (in the **Assistant** arrangement everything except the three big
buttons is under *More*).

### The Assistant arrangement

**Assistant** puts the three most common actions in front:

| Button | Subtitle |
|---|---|
| **Start recording** (or **Stop recording**, while it runs) | *onto the camera's card* / *running — stop here* |
| **Save the last seconds** | *instant replay from the live picture* |
| **Align the head** | *centre, wake or recall a preset* |

Above them a status line tracks the camera — `Checking the camera …`, `Camera <name> is ready — the
picture is running at <n> fps.`, `Camera <name> is connected — the picture is still pending.` or
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Everything else — head, presets,
image path, connection, diagnostics and the log — is folded under the expander **More — head,
presets, image path, connection, diagnostics**. **Cockpit** is the arrangement the rest of this
chapter describes; **Studio** puts the control on the left and a large preview on the right.

### Status

| Row | Meaning |
|---|---|
| **Service** | service state: `Windows service running` / `Windows service stopped` / `starting Windows service …` / `stopping Windows service …` / `no Windows service (development build)` |
| **Control channel** | this window's link to the service: `connected (pipe '…')` or `not connected — start the service, then click Connect` |
| **Video** | ring size, frame rate and frames written of the active camera path (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Head angle** | last read head position (`roll 0,0° · pitch 0,0° · yaw 0,0°`); before the first "Read angles" it reads `(not in status — query with "Read angles")` |
| **Wi-Fi adapter** | the bound adapter + `ifIndex` — this is what tells two cameras apart; without a selection `(no Wi-Fi adapter selected — open settings)` |
| **Camera** | paired camera (name/serial) or `(not paired)` |
| **NDI** | NDI output state: `active (1 receiver)` / `active (waiting for receivers)` / `off` / `runtime not found` / `unknown`. While the runtime is missing, a **Download NDI runtime** button next to the line opens the official page (ndi.video). Details: §17. |
| **Hardware** | what the **camera itself** reports: `battery 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Only reported values are shown — if the camera has not sent anything yet, it reads `no report from the camera yet` instead of a 0. The line turns **orange** on a battery below 15 %, a nearly full card or a high sensor temperature (a recording is red, a warning is orange — don't mix them up). The same values appear in `GET /api/status` while the local control endpoint is on. Details: §20. |
| **Image quality** | what the service **actually** computes: `off`, or e.g. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. The flags live in the service registration and only the service knows them — the app only mirrors them here. A service too old to know the field reports `unknown (older service)` instead of a guessed line. Details: §18. |

### Video

* **Return display** — hands the camera display back; live view pauses.
* **Get video back** — brings live view back after releasing the display.
* Note in the window: camera display and live picture are mutually exclusive in the current
  LunaBridge build. Whether **both at once** is possible is an **open check point** of this project
  phase (the camera's Android app can do both; for LunaBridge it has not been measured yet). Details: §9.

### Recording & tracking

| Element | Effect |
|---|---|
| **Start recording** / **Stop recording** | recording **on the camera** with the settings made there — the live picture keeps running. The **Recording:** line shows `idle`, `recording <name>, <n> s` (lamp red) and after the stop `Recording saved: <path>` — that path is **on the camera**, not on the PC. |
| **Start deep tracking** / **Stop deep tracking** | like one press on the camera's joystick: the camera looks for the subject itself and follows it. The **Deep tracking:** line shows `off` or `active <values>`. |

### Live preview in the app

* **Show preview** displays the camera picture **inside the window** (the same frames as in OBS, but
  without sending anything out). The preview reads the same image memory as the virtual camera,
  which is why stream, preview and recording run at the same time; the tracked box is drawn on top
  in red. Without a picture it says `no image memory from the service yet`.

Recording, deep tracking and preview in detail: §10.

### Services & connection (service, connection, image quality, geometry)

These buttons and fields sit in the **Cockpit** and **Studio** arrangements in the collapsible group
**Services & connection — service, connection, image quality, geometry** below the tabs; in the
**Assistant** they are under *More*. The **Diagnostics** tab next to them shows the state of the
picture and the stream.

| Button/field | Effect |
|---|---|
| **Camera IP** | default `192.168.42.1` — change only if the camera answers on another address. |
| **Connect** | connects this window to the running service (automatic at startup). |
| **Connect Wi-Fi** | puts this camera's adapter back onto the camera Wi-Fi without opening the Windows Wi-Fi settings (uses the saved Windows profile). The service already tries this at startup — the button is for a link that dropped later. |
| **Start service** / **Stop service** | starts/stops the Windows service (starting may need administrator rights). If it is already running, nothing happens. |
| **Restart video** | emergency help when the picture stalls. |
| **Stop video** | ends live transmission cleanly — the camera gets its display back. |
| **Image quality of the service** | a drop-down of ready-made profiles (720p as before, 1080p Lanczos, with/without CAS sharpening, with/without GPU, 1440p) plus the **Apply** button. The list is set to the service's **actual** state: only when pipeline *and* picture size match a profile exactly is it preselected; otherwise nothing is selected and the line below says what the service reports — a wrongly preselected profile would be a claim about a setting that is not running. **Apply** asks for administrator rights (UAC), restarts the service (the picture drops for a few seconds) and is available for the **installed** version only. Details: §18. |

**One instance per camera.** The service normally runs in the background automatically.

### Camera head

Drag a slider and let go — the head moves to that position. The sliders hold the **requested**
values, the angle row above shows the **actual** position.

| Element | Meaning |
|---|---|
| **Pan** | −180° … +180°. 0° is forward, ±180° backward. Between about −58° and −120° there is a **blocked sector** (end stop); values beyond it (up to −180°, rear left) are reachable by clicking directly. |
| **Tilt** | −60° … +90°. Below −60° the head runs into its end stop, so the slider ends there. |
| **Lens** | **Wide** or **Tele lens** — which one is fitted. The tele lens shifts the **whole** zoom window: 4.5× … 22.5× instead of 1× … 15×. The slider's range and step points follow this. The readout stays in the lens's own scale; the service converts it for the camera (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), otherwise the camera does not accept the value. |
| **Zoom** | 1× … 15× on the wide lens, 4.5× … 22.5× with the tele lens. The camera has fixed step points (wide 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); in between the range is **continuous**. The same command as the app's zoom bar (cmd 9). The lens ramps instead of jumping — the line below shows the value **read back from the camera**, read until it settles. Values outside the window are **ignored** by the camera, not clamped — which is why the slider ends there. |
| **Zoom 1×** (**Zoom 4.5×** with the tele lens) | back to the start of the zoom window — the value the camera itself falls back to on a mode change. |
| **Read angles** | reads the current position back from the camera. |
| **Center (0°/0°/0°)** | moves to the centre position. |
| **Wake head** | wakes a sleeping head. A sleeping head **ignores position commands** and reports nonsense — wake first, then read. |
| **Move the head live while the slider is held** | the head follows while you drag (max. ~20 commands/s); without the tick it moves only when you let go. |

Roll (rotation) has **no function** on this device.

### Log

Every action and every service reply, including the Wi-Fi automation. **Clear** clears the pane,
**Auto-scroll** keeps the newest line visible.

### Version, update, logs, uninstall, help

| Element | Effect |
|---|---|
| **Version** | installed build (from the `VERSION` file next to the EXE). |
| **Check for updates at startup** / **Check now** | looks for the newest build on GitHub and installs it on request (§12). |
| **Help** | opens the quick guide inside the app: six steps to a picture, Wi-Fi help, troubleshooting — plus buttons for this manual as a PDF and for the folder it lives in. Works without internet, i.e. also in the camera WLAN. |
| **Export logs (ZIP)…** | collects GUI log, settings, camera status, adapter/network facts and the service logs into **one ZIP file** — that is the attachment for a support request. |
| **Uninstall…** | removes service and virtual camera; the settings in `C:\ProgramData\LunaBridge` are kept. |

---

## 6. A second camera (own adapter, own service)

Each Luna Ultra gets **its own Wi-Fi adapter** and **its own service**; both cameras are
`192.168.42.1`, only the adapter (`ifIndex`) tells them apart.

1. Pair the second camera with the **second** adapter (settings, §4.1/§4.2).
2. Run **`Zweite-Kamera.cmd`** from the ZIP **as administrator**.
   It asks only for the **adapter index** (default `46` = `WLAN 4`) and the **SSID of the second
   camera** (Enter = derive from the saved Windows profiles). This creates the service
   **`LunaBridge 2`** with the virtual camera `LunaBridge 2 Virtual Camera`.
3. In the client switch between cameras at the top (**Manage camera:**) — the **Wi-Fi adapter** row
   shows which camera sits on which adapter.

> Two cameras on **one** adapter do not work: Windows can only be in one network per adapter.
> The link then drops or pairing goes nowhere.

From the repository (development) this is
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) with `-IfIndex` and `-WlanSsid`.

---

## 7. Wi-Fi automation and dropped links

The service owns the camera link — across PC reboots as well.

**At service startup:**

1. Camera Wi-Fi is **already connected** → nothing to do, the log says so
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. It is **not connected** and the SSID is known (`--wlan-ssid`, set by the installer from the
   pairing) → the **saved Windows profile** is joined and the service waits for the link
   (default up to 20 s, `--wlan-timeout-ms`).
3. **No** SSID is set → the service derives it from the saved Windows profiles. If **two** camera
   networks are saved it does **not guess** — the log lists both and names the switch:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**While running — the automation repeats:**

The join at startup is only the first attempt. **As long as no picture arrives**, the service tries
again **once a minute** (`--wlan-retry-sec`, default `60`; `--no-wlan-retry` turns it off) — so you
can switch the camera on later without pressing anything. While the picture is running, the service
asks nothing and writes nothing.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Only the **first** failure of a run carries the full hint; the repetitions name the reason only
(this manual does not repeat itself every minute). Once it works, the connected line appears in the
log — the picture can come now.

**If the link drops later**, the **Connect Wi-Fi** button in the main window reconnects it —
without the Windows Wi-Fi settings. The network must have been **joined manually once**: Windows
saves the profile on first pairing, and only such profiles can be joined by the service.

**Messages in the log** (the important ones — exactly as shown in the window):

| Message | Meaning / what to do |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | join in progress. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | all good, no action needed. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | join succeeded. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | the camera was never joined manually on this adapter (or the SSID is misspelled). The listed networks must belong to the camera — otherwise the wrong Wi-Fi card is selected. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter missing/disabled or plugged into another PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | camera off, out of range, or its AP is not up yet. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | pair (§4.2) or enter the SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows refused the join (e.g. broken profile) — join the network manually once, then retry. |

The **service** reports the same automation in its own log (`C:\ProgramData\LunaBridge\logs`,
prefixed with `[wlan ]`). Two of those lines matter for setup, because they happen at startup and
do **not** appear in the window:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Further service lines: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

The automation is **no replacement for the Windows settings**: it uses existing profiles but does
not create any. After the first pairing you no longer need the Windows Wi-Fi list.
Turn it off with `--no-wlan`.

---

## 8. Running without the GUI (service by hand)

The service is a regular Windows application and can be started directly:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

The main switches:

| Switch | Meaning |
|---|---|
| `--ip` | camera address, default `192.168.42.1` |
| `--if-index` | **Wi-Fi adapter for this camera** — without it, two cameras cannot be told apart. Fallback only: the number may change after a reboot |
| `--if-guid` | **stable adapter binding** — interface GUID of the same adapter (`Get-NetAdapter \| fl InterfaceGuid`). Wins over `--if-index`; if the adapter is missing, the index applies |
| `--wlan-ssid` / `--wlan-profile` | join the camera network (profile) at startup |
| `--wlan-timeout-ms` (default 20000) / `--no-wlan` | join wait time / turn the automation off |
| `--wlan-retry-sec` (default 60) / `--no-wlan-retry` | repeat the join while running / no repetition |
| `--ffmpeg` | path to `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtual camera |
| `--no-vcam` | stream/decode only, no virtual camera (diagnostics) |
| `--log <file>` | log file |
| `--no-rewake` | disable the head re-wake automation (§11) |
| `--no-stall` / `--no-stall-wake` | stall watchdog off / without the wake ladder (§9) |
| `--stall-rebuild <n>` | after n failed attempts, rebuild the TCP session (default 6 ≈ 30 s, `0` = off) |
| `--seconds <n>` | exit after n seconds (0 = keep running) — for tests |

Without `--service` the same EXE runs as a console process and stays controllable by the GUI.

---

## 9. Display and live picture

* **Return display** releases the camera display, **Get video back** takes it back.
* On start-live the service sends command **118 `{1:5}`** (unfold the head) and **never**
  118 `{1:1}` (the app's "fold for album").
* **If the head parks anyway** (standby, flat/grey picture) the service detects it from the decoded
  frames itself (`ParkedFrameDetector`) and re-wakes the head — at most one attempt every 15 s.
  Disable with `--no-rewake`.
* **If the picture stalls while the control channel keeps answering** (the `frames=` counter in
  `service.log` stops growing, `connected=True`, and the camera ACKs every command), the live path
  is stuck **inside the camera** — not the ring, not the virtual camera, not Wi-Fi. The service
  escalates on its own, one step every 5 s: `cmd 1`, from the third attempt also the wake ladder
  (226/248/118), and from `--stall-rebuild` (default: the sixth attempt, i.e. after about 30 s) the
  **TCP session is dropped and rebuilt**. Only a new session rebuilds the camera's live path
  (measured 2026-12-01: a six-minute stall ended as soon as a fresh session was up). Every step is
  logged as a `[stall]` line (§14); disable with `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* The camera additionally parks on its own **Auto Power Off** timer when no session is running —
  set that to *Never* on the device if the head must stay out.
* **Open check point:** whether camera display and live picture are possible **at the same time**.
  It is established that the camera's Android app can do both at once; for LunaBridge this has not
  been measured. The client's note phrases it as a **device property** ("The camera's own display
  and the live video exclude each other on the device — that is how the camera is built, and the
  official app behaves the same way.") — only the **LunaBridge** finding is backed so
  far; the statement about the device itself stays open until it is measured.

---

## 10. Recording, deep tracking and live preview

These three controls drive the **camera**, not the PC. They go through the service (§5, “control
channel”) — the camera's own app is **not** needed. With two cameras they always apply to the one
selected at the top: select the camera, press **Connect**, then use the buttons.

### Recording

| Element | Effect |
|---|---|
| **Start recording** | starts the recording **on the camera**; the live picture keeps running |
| **Stop recording** | ends it and reports the file name; the file stays on the camera |
| **Recording:** | state line with a lamp: `idle` (lamp grey), `recording <name>, <n> s` (lamp **red**), after the stop `Recording saved: <path>` (lamp grey) |

* **The recording runs on the camera, with the settings made there** (resolution, frame rate,
  format). LunaBridge only sends “start”/“stop” — there are **no** recording settings in the app.
  If you want 4K or a different frame rate, set it on the camera.
* **Live picture and recording do not exclude each other** (measured 2026-12-04: unchanged ~30 fps
  while recording, the session stays up). The picture going to OBS keeps running.
* **The file is on the camera's memory card, not on the PC.** The path shown is
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — it deliberately does not exist in the Windows file
  system. To get it: connect the camera by USB or use the camera's own app.
* **The file name arrives as a separate message**, about three seconds **after** the stop command —
  not as its answer. A briefly empty line is not an error.
* With no recording running, the stop reports `Recording does not run (…)`; the command then does
  nothing.

### Deep tracking

| Element | Effect |
|---|---|
| **Start deep tracking** | like **one press on the camera's joystick**: the camera looks for the subject itself and follows it |
| **Stop deep tracking** | stops the following |
| **Deep tracking:** | `off` or `active <values>` with the values reported by the camera (`x=0.43 y=0.32 w=0.11 h=0.25`, all 0…1, relative to the picture) |

* **Detection, not manual selection.** The camera finds the subject by object/face detection.
  Drawing a box by hand (picking a target) is a different thing and is not used here.
* **After the stop the camera keeps detecting** and reports a box — but it **no longer follows the
  subject**. The state line goes back to `off`. Reading “a box is coming” as “tracking is running”
  gets a stopped tracking wrong.
* Right after connecting, the start can come **too early**; the camera declines it with a reason
  (`Tracking does not engage (…)`). Just press again.
* The tracked box is drawn as a **red frame** in the live preview (below) — only while tracking
  runs.

### Live preview in the app

* **Show preview** displays the camera picture **inside the window** (about 230 px high) — to check
  framing, focus and tracking without switching to OBS.
* The preview reads **the same image memory the virtual camera fills**; it makes **no second video
  request** to the camera (the camera would discard a second request). That is why stream, preview
  and recording run at the same time.
* If it says `no image memory from the service yet`, no picture has been built yet — preview and
  stream arrive together. The picture is only displayed, **not** saved and not sent anywhere; what
  OBS/Teams receive is the same sequence of frames.
* Service log lines stay **German** even in the English app (`service.log`), e.g.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Living with the head

* Sleeping head: press **Wake head** first, then **Read angles** — the **value read back** is the
  proof, not the reply to the command.
* After a longer idle period the camera parks itself; the service wakes it on the next picture (§9).
* Positions are given in degrees; reachable are pan −180…+180° (blocked sector −58…−120°),
  tilt −60…+90°, roll inoperative.

---

## 12. Update

* **Automatic:** "Check for updates at startup" (default) checks the GitHub release page. If a
  newer build exists it is downloaded, its **SHA256 checksum** verified, the archive unpacked and the
  installer started with UAC. LunaBridge is stopped beforehand and restarted afterwards. Settings in
  `C:\ProgramData\LunaBridge` are kept.
* **Manual:** download the new ZIP, unpack, run `Install.cmd` — the installer recognises the existing
  installation and keeps adapter binding (`--if-guid`, plus `--if-index` as the fallback) and Wi-Fi
  target (`--wlan-ssid`). If the existing installation only knows `--if-index`, the installer
  derives the GUID from it while the adapter still answers under that number.
  Byte-identical files are not touched, which is why updating over a running installation works.
* **Checksum mismatch** → **nothing** is installed (protection against broken downloads). Download the
  ZIP from the release page again.

---

## 13. Uninstall

* **Uninstall…** in the client (removes service and virtual camera) **or**
* **`Uninstall.cmd`** from the unpacked ZIP **as administrator** **or**
* **Apps & Features** → *LunaBridge*.

Settings, logs and the stored camera pairing live in `C:\ProgramData\LunaBridge` and are kept on
purpose — for a complete removal delete that folder manually.

---

## 14. Logs, diagnostics, support

**`Diagnose.cmd`** (in the ZIP) collects a status report of the PC (Windows build, services,
adapters, virtual camera) and writes it next to the script. **Export logs (ZIP)…** in the client
additionally collects the GUI log, settings, camera status and service logs.

For a support request please attach **one** export ZIP and state:

1. which step fails (installation / pairing / Wi-Fi / picture / virtual camera),
2. which camera build (serial number) and which adapter (the `Wi-Fi adapter` row),
3. the log message **verbatim** — for Wi-Fi problems the line from §7 (the service logs in German).

---

## 15. Troubleshooting

| Symptom | Likely cause | Remedy |
|---|---|---|
| `Control channel: not connected` | service not running | **Start service** (administrator), then **Connect**. |
| No picture in OBS/Teams | wrong device selected, or service stopped | check the device list (§1), **Restart video**. |
| Picture stays black, head folded | camera in standby | **Wake head**, set `Auto Power Off` to *Never*. |
| Pairing finds nothing | camera off / BLE busy / wrong name | switch the camera on, clear the BLE name, **Start pairing** again. |
| Pairing succeeds but no picture | camera network not connected | press **Connect Wi-Fi**, check the log lines in §7. |
| Wi-Fi drops after standby | adapter power saving | Device Manager → **Power Management**: clear "Allow the computer to turn off this device". |
| Internet gone while the camera runs | camera on the only Wi-Fi adapter | use a **second adapter** (§2). |
| Second camera delivers no picture | same adapter, same ring | own adapter + own service (§6). |
| Virtual camera missing after an update | filter not registered | run `Install.cmd` again (administrator). |
| Picture skewed, doubled several times, grey (OBS/Teams/Zoom) | camera stream and ring had different sizes — the filter is built for a fixed 1280×720 | **Install the update** (§12): from 1.1.7 the service scales the stream to the ring size (stretched until 1.1.8 — see the next row). If the ring still does not match, the filter shows **black** instead of a shifted picture and `service.log` names both sizes ("WARNUNG: Ring liefert …") — export the logs (§14). |
| Picture stalls, control channel answers, `frames=` in `service.log` stops growing | camera delivers no video on this session — its live path is stuck (not a Wi-Fi, ring or filter problem) | From **1.1.8** the service waits about 30 s and rebuilds the TCP session itself (§9); before that **Restart video** or restart the service. Trace: `[stall]` lines in the log (§14). |
| Picture stretched sideways or squeezed vertically (wrong aspect ratio in OBS/Teams/Zoom) | the camera does not stream 16:9 (e.g. 4:3 or portrait), while ring and filter are fixed at 1280×720. Up to **1.1.8** ffmpeg **stretched** the stream hard to 1280×720 | **Install 1.1.10** (§12): the service scales aspect-ratio preserving and pads the rest with **black bars** — the picture is then correct, with black at the sides (or top/bottom). Trace: `[stat ] Hinweis: Kamera streamt WxH …` in `service.log` (§14). |
| Nothing is clear | — | **Export logs (ZIP)…** and §14. |

---

## 16. Files in the package

| File | Purpose |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | install / uninstall (administrator) |
| `Install-LunaBridge.ps1` | the installer that `Install.cmd` calls |
| `Zweite-Kamera.cmd` | create the second service for the second camera |
| `install-lunabridge2.ps1` | the script behind it (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | status report of the PC |
| `Set-LunaBridgeQuality.ps1` | change the image quality of a service (flags + restart); also what the **Apply** button in the app calls (§18) |
| `VERSION` | version of the package (the client shows it too) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | this manual as PDF |
| `README-INSTALL.md` / `.en.md` | short install guide |
| `THIRD-PARTY.md` / `.en.md` | licences of the bundled third-party components |
| `payload\` | programs, ffmpeg, virtual camera; `payload\client\help\` holds the PDFs the Help button opens |
| `payload\checksums.sha256` | checksums of all package files (the installer verifies against it) |

## 17. NDI output (OBS, vMix, DistroAV)

Every service additionally announces its picture on the network as an **NDI source** — no extra
software, no second stream from the camera. The source is called

    MACHINENAME (LunaBridge)        camera 1
    MACHINENAME (LunaBridge 2)      camera 2

The name before the brackets is the Windows machine name; it comes from the NDI runtime, not from
LunaBridge. That exact string is what you pick in OBS (DistroAV/NDI) or vMix.

**Cost:** none, as long as nobody watches. With no receiver attached the service copies no frame at
all and sends nothing; only once a receiver connects is the ring read. Watch the **NDI:** line in
the main window:

| Display | Meaning |
|---|---|
| `active (1 receiver)` | a receiver is attached, frames are flowing |
| `active (waiting for receivers)` | the source is announced, nobody is watching |
| `off` | NDI output disabled (`--no-ndi`) |
| `runtime not found` | the NDI runtime is missing on this PC (free from ndi.video) |
| `unknown` | the service is older than this feature |

**Requirement:** the free NDI runtime (NDI 5 or 6, "NDI Runtime" from ndi.video) on the machine that
runs the service. Without it LunaBridge keeps working unchanged — only the NDI line reports
`runtime not found`. While that is the case, the main window shows a **Download NDI runtime** button
next to the NDI line; it opens the official download page (ndi.video). NDI Tools include the runtime
and are free. NDI receivers must look on the normal LAN/WLAN — not inside the camera's own isolated
AP subnet `192.168.42.0/24`.

**Disable or rename** — like the virtual camera's name, an installation-time setting:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # no NDI source
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # different source name
```

Without arguments NDI is **on** and carries the virtual camera's name (`--vcam-name`), i.e.
`LunaBridge` or `LunaBridge 2`. The setting lives in the service registration; changing it later
means running the install script again as administrator.

**Two cameras, two sources:** camera 1 and camera 2 run as separate services with separate rings
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — which is why two independent NDI devices show up in OBS,
each of which can be captured on its own.

## 18. Image quality (scaling, GPU, sharpening)

The camera sends **720p over Wi-Fi**. The service decodes HEVC and puts NV12 frames into the shared
ring that the virtual camera, the preview and NDI read from. *How* it does that is a service
setting: the default is exactly the behaviour you had, and on request it scales with Lanczos,
decodes on the GPU and sharpens contrast-adaptively.

| Switch | Values | Default |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= old behaviour) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | announced size (ring, virtual camera, NDI) | `1280` / `720` |

**Overhead and mirror (`--flip`, `--mirror`).** `--flip on` rotates the picture by 180° — for
cameras hanging upside down from a truss or a boom. It is a real rotation, not an axis mirror: the
service computes `hflip,vflip`. `--mirror on` mirrors horizontally (`hflip`), for teleprompter and
mirror rigs. Both sit **before** the shared ring, so they are computed once and are then right for
the virtual camera, NDI and the preview at the same time — not three times.

In the app the two switches are under **Services & connection → Picture geometry** ("Rotate 180° (overhead)" and
"Mirror horizontally"), with the **Apply geometry** button right below them. Like scaling and
sharpening they belong to the service registration, but they have their own button: **Apply
geometry** writes **only** `--flip`/`--mirror` and restarts the service (UAC) — size, upscaling and
sharpening stay as they are, because the script carries over switches that are not given from the
existing registration. The **Apply** button in the quality block above writes the geometry along
with the selected profile. Both buttons restart the service and need administrator rights. As long
as the running service's geometry is unknown the switches are locked — better to leave them alone
than to accidentally cancel an existing rotation.

**Pan/tilt follow the rotation.** With a rotated picture the app reverses the slider and preset
direction automatically, so "left" really goes left. With a mirrored picture the horizontal axis is
reversed; with 180° both axes. This covers the sliders, the arrow keys and the presets — a stored
preset always drives to the same place in the picture, whatever geometry is running.

**Practical note on `--hwdec cuda`:** with hardware decoding the decoded frames are copied back from
VRAM into system RAM (`hwdownload`) before they reach the shared ring `LunaBridgeFrames` and NDI. On a
weak iGPU, two cameras running `--hwdec` mean this readback runs twice over the same PCIe bus — for
720p30, pure CPU decoding (`off`) can give lower bus load and steadier frame rates than `--hwdec`.

**Changing it in the app:** *Services & connection → Image quality of the service* → pick a profile → **Apply**.
The list is set to the **actual** state (see §5): if pipeline *and* size match no profile, nothing is
preselected and the line below says what the service really reports. **Apply** needs administrator
rights (UAC) and restarts the service — the picture drops for a few seconds. **Afterwards preview,
virtual camera and NDI pick up the new picture size by themselves** — the app does not need a
restart; the preview rebuilds itself to the new size. The camera entry in
Teams/OBS stays; the virtual camera is **not** recreated, because recreating it would leave
duplicate entries.

**Changing it in a terminal** (the same script the button calls):

```powershell
# 1080p, Lanczos, GPU decoding
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS sharpening
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# look, change nothing
.\Set-LunaBridgeQuality.ps1 -DryRun

# back to the default (720p, no filters)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# without a restart (the new flags apply on the next service start)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

The script needs **administrator rights** (it writes to the service registration). It changes only
the quality flags; camera name, Wi-Fi adapter, NDI name and everything else in the registration stay
as they were. It logs to `C:\ProgramData\LunaBridge\quality.log`.

**At install or update time** `Install-LunaBridge.ps1` accepts the same settings (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). An
update **without** those switches keeps what the service already had — the setting survives updates,
and uninstalling removes it with the service.

**Two honest notes.** Upscaling invents no detail: the source stays 720p, and the win is *one* good
scaling step with Lanczos instead of a second, cheap one inside Teams or OBS, plus CAS sharpening
against the softness Wi-Fi compression leaves behind. 1440p/2160p make the picture bigger, not
better. And the flags **must** match the ring's picture size — which is why the virtual camera reads
the size from the ring header and announces exactly what the service produces; a size changed by
hand without a service restart gives you no picture.

**Two cameras:** the setting belongs to *one* service each. For camera 2 pick the `LunaBridge2`
service (`-ServiceName LunaBridge2`), or switch the camera in the app's camera list — the list then
shows that camera's values.

---

## 19. Presets, Stream Deck/Companion and tally

### Presets (fixed camera positions)

Six slots per camera. Each slot is a button in the bar above the axes: **left-click recalls**,
**right-click** opens the menu (recall, save/overwrite, rename, clear). The **Store position**
button saves the current position onto a chosen slot.

A preset remembers **pan, tilt, zoom step and lens** (wide or tele). The lens is driven first,
because the tele lens shifts the whole zoom window — a "6×" from the wide lens is a different
picture size afterwards. The zoom step is only applied when it fits the announced lens's range;
otherwise the zoom stays as it is and the move is still correct.

**What is stored is a measurement.** On saving, the app reads the angle back from the camera
instead of taking the slider position: the slider is the last *command*, and a sleeping head never
executed it. After a hand movement on the gimbal no preset matches the actual angle any more — the
slot's highlight then disappears by itself instead of glowing on.

Presets belong **to the camera**, not to the list: they are stored under the service's pipe name.
Two cameras therefore have separate sets, and renaming a camera in the UI does not lose them. They
live in `settings.json` next to the other settings.

| Key | Effect |
|---|---|
| `Ctrl+1` … `Ctrl+6` | recall preset 1–6 (numeric keypad too) |
| `Ctrl+R` | start/stop recording |

The shortcuts work as long as the main window has focus — whatever field is selected.

### Local control endpoint (Stream Deck, Companion)

A small HTTP service on **`127.0.0.1`**, **off** by default. Switch it on in the **Settings**
("Local control endpoint", default port **17823**). It listens on the loopback only, so it is not
reachable from outside; a program that opens a port does so only on an explicit request.

| Call | Effect |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | recall preset |
| `POST /api/recording/start` | start recording |
| `POST /api/recording/stop` | stop recording |
| `POST /api/recording/toggle` | toggle recording |
| `POST /api/tracking/toggle` | toggle deep tracking |
| `POST /api/patrol/start` | start the patrol (endpoints and speed from the settings) |
| `POST /api/patrol/stop` | end the patrol (not pause — a remote control has no resume button) |
| `POST /api/patrol/toggle` | toggle the patrol |
| `POST /api/replay/save` | save the instant-replay buffer |
| `GET /api/status` | state as JSON |

Answers are JSON — errors too, so `curl | jq` does not choke on an HTML page. An unknown path gives
`404`, a wrong verb `405` (a `GET /api/recording/start` switches nothing), a preset outside 1–6
`400`. The status comes from the same poll the window shows; commands update it immediately, so a
query right after a `POST` does not report the state from before. Fields the service does not know
are **left out** of the JSON rather than reporting `0` — "unknown" and "0 %" are different
statements.

```powershell
# look
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recall preset 3, toggle recording
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrol on and off again
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

In **Bitfocus Companion** a *Generic HTTP* button with `POST` to
`http://127.0.0.1:17823/api/preset/3` is enough; a status field reads `GET /api/status` and shows
e.g. `Recording` or `Tally`. **Note:** `/api/replay/save` writes the buffered seconds to a clip on
disk — the **service** must run with `--replay-seconds <seconds>` for that. Without a buffer the call
honestly answers `409` with a reason (`der Dienst läuft ohne Instant-Replay-Puffer`) instead of
reporting success; the written path is in `Detail`. See chapter 24.

### Recording and tally indication

On the preview picture the app shows what the camera and the NDI receiver report:

| Indication | Meaning |
|---|---|
| red frame + `REC` | the camera is recording |
| green frame + `PROGRAM` | an NDI receiver has the picture on air (OBS DistroAV, vMix, TriCaster) |
| orange frame + `PREVIEW` | an NDI receiver is showing it in preview |

The tally comes from `NDIlib_send_get_tally` in the service's NDI sender and also appears in
`GET /api/status` (field `Tally`). If the NDI runtime is missing or the service says nothing about
the tally, the app shows **no** frame: a green frame would be a claim here, and "nobody is
capturing" and "I don't know" are not the same thing.

---

## 20. Camera hardware telemetry (battery, SD card, temperature)

The **Hardware:** line in the status bar shows what the camera reports about itself — not what
LunaBridge assumes:

| Reading | Source inside the camera |
|---|---|
| `battery 99 %` | notification 8195/8196 (`BatteryInfo.level`); without a scale field the value is already a percentage |
| `on mains` | `power_type = ADAPTER_` in the same message — that is mains operation |
| `battery 31 °C` | `BatteryInfo.temperature`, if the camera sends it |
| `SD free 100 GB of 128 GB` | reply to `cmd 166` (`GetStorageResp`) or notification 8198 |
| `no SD card`, `SD card full`, `SD card unformatted`, … | `card_state` from the same reply |
| `can record 1:30` | notification 8225 (`StorageEncRemainInfo.record_time`, field 1) |
| `camera 38 °C` | notification 8214 (`TempState.value`), with `hot!` on `HIGH`/`HIGH_SHUTDOWN` |

**What is deliberately not shown.** If the camera has not reported yet, the line reads
`no report from the camera yet` — not 0. The difference matters: a reported 0 % battery means "about
to die", a missing report means "I don't know". A display that conflates the two would abort a
recording that is still running. For the same reason `GET /api/status` **omits** unknown fields
entirely instead of sending them as 0 or a null stand-in.

**Colour.** The line turns **orange** when the battery drops below 15 %, less than 5 % of the card is
free, the card state does not allow recording, or the temperature reports `HIGH`. Orange is a
warning; a recording itself is **red** (see §19). A control script can read the same values from
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Why the card level is polled.** The battery arrives by itself (8195); the card level does not —
notification 8198 only fires on a change (card in/out, formatting), while the file keeps growing
during a recording. The service therefore asks `cmd 166` every 30 seconds while the link is up, so
the value is at most half a minute old.

**State of verification.** The field numbers and enum values come from the APK dump; the decoder is
pinned to a byte-exact capture of a real battery message and covered by unit tests
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Comparing the **displayed** values against a
running camera (battery, card, temperature) is still outstanding — until then: the line shows only
what was reported, but whether the camera actually sends every value is not measured.

## 21. Binding the camera Wi-Fi to exactly one adapter

Under **Wi-Fi adapter** in the settings there is a button **Bind profile to this adapter only**. It
writes the camera's Windows Wi-Fi profile onto the selected adapter and **removes it from every other
wireless adapter** — the step you would otherwise type by hand into the Windows Wi-Fi list: hunt for
the SSID, enter the password, and hope the built-in card does not find the camera first.

**Why the clean-up is the actual point.** A profile saved without `interface=` is offered on
**every** wireless adapter. Windows then prefers the camera AP (192.168.42.x) over the home network as
soon as it is in range — the internet connection drops in the middle of a recording with no visible
cause. On a machine with three wireless adapters (built-in, two USB) the camera profile therefore
ends up on all three, although it belongs on one. That is the normal case after a swap.

**Where SSID and password come from.** From the **pairing** (§4). Without it the button writes no
profile and says so. A LAN adapter cannot carry a Wi-Fi profile; if one is in the list the button
refuses, instead of producing a netsh error that looks like a real problem.

**Reading the log.** Every line carries a kind and an outcome:

| Kind | means |
|---|---|
| `Preflight` | checked or cleaned up **before** writing (includes replacing an old profile) |
| `OtherAdapter` | profile removed from another adapter (or: was not present there) |
| `Import` | profile written to the chosen adapter — for all users, so the service can join |
| `Verify` | profile lists **read back** — only this line decides |

The reason for the last line: `netsh wlan add profile` reports "successful" even when nothing usable
came of it, and its exit code is unreliable. An `Import/Ok` is therefore not proof. Done means
`Verify/Ok` on the target adapter **and** `Verify/Ok` on every other one.

**Replacing a profile — and what the main-window button does differently.** The settings button
replaces an existing profile; the running camera Wi-Fi drops briefly. The reasoning: the password
from the camera is authoritative, a profile from an earlier pairing carries the old key and fails
with "cannot connect" while everything looks set up. The **Connect Wi-Fi** button in the main window
works differently: it creates a **missing** profile (same sequence, then joins again) but leaves an
**existing** one alone — so a running link is not torn down by a click. It only sets up anything when
the adapter is the one **bound in the settings**: only then do SSID, adapter and adapter GUID
demonstrably belong together. For a second camera only the service knows its adapter — nothing is
written there, rather than putting the first camera's profile onto the wrong adapter.

**The choice list only shows cards that can carry a profile.** The virtual `LAN-Verbindung*`
adapters Windows puts next to every Wi-Fi card (Wi-Fi Direct) report as wireless but are not in the
list: a profile on such an adapter is never used. What remains in the list is what matters — the
built-in card and the USB dongles.

**What the button does not do.** It installs no driver, renames no adapter and does not touch the BLE
pairing. The **service** only picks up the chosen adapter when you **save** the settings (it binds by
`--if-guid`, see §8).

**State of verification.** The sequence is tested against a simulated `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): order, cleaning the other adapters,
replacement and the verification steps. Measured on a real setup (2026-12-05, three wireless
adapters): after binding, camera 1 (`WLAN 3`) carries exactly `Luna Ultra XXXXXX.OSC`, camera 2
(`WLAN 4`) exactly `Luna Ultra 9SVKRS.OSC`, and the internet card (`WLAN 2`) carries **no** Luna
profile; both services report `connected=True` at 30 fps afterwards. What stays unmeasured is the
"swap the card and bind right away" case — there the **order** is proven, Windows' behaviour when
importing onto a **freshly plugged** USB adapter is not.

## 22. Getting recordings off the camera's memory card

The **Recordings…** button in the header of the main window (next to **Settings**) opens the clip
browser: the videos that sit on the card **inside the camera** — look at them and pull them onto the
PC without removing the card.

| Column | Source |
|---|---|
| `File` | `GET_FILE_LIST` (cmd 13) — **one** row per recording, even though two files sit on the card (see below) |
| `Recorded` | `GET_FILEINFO_LIST` (cmd 38); if the camera stays silent, taken from the camera's **file name** — marked `(from the file name)` |
| `Length` | cmd 38 only — otherwise `–`, never guessed |
| `Size` | header answer of the camera's file service, filled in after the list is shown |

**The list comes through the service; the download goes straight to the camera.** The camera allows
exactly **one** control client: if the browser connected a second time, the camera would drop the
running live session (measured 2026-12-06 — the picture died). The list is therefore fetched by the
**service** in its own session (cmd 13/38 over the control channel); only the files themselves go
directly to the camera, over its HTTP file service (`192.168.42.1`). That service also supports byte
ranges (Range).

**Two files, one recording.** Next to every recording the camera stores `VID_*.mp4` and its
low-resolution copy `LRV_*.lrv` (the preview material of the phone app) — same timestamp on both. The
browser merges them into **one** row; the real file `VID_*.mp4` is what is shown and downloaded.

**Why the size needs a detour.** `HEAD` is answered with `405 Not Allowed` (nginx 1.24.0) — a
header-only size query does not exist there. So a request for **one** byte is sent
(`Range: bytes=0-0`); the camera replies `206 Partial Content` with
`Content-Range: bytes 0-0/<total size>`. The body is never read — only headers cross the wire. Sizes
are fetched **after** the list is up (six at a time), so a camera that reports no length does not hold
the list; without an answer the size stays `unknown`.

**Downloading.** Pick a target folder (default: the user's Videos folder), then **Download all…** or
**Download selection…**. With nothing selected, **Download selection…** downloads everything. Files are
saved **one after another** — the camera should keep streaming while writing:

- The file is first written to `<target>.part` and renamed only after the last byte. An abort (camera
  gone) therefore leaves an obviously **unfinished** `.part` and never a half MP4 that looks complete.
  **Cancel** does exactly that — the `.part` stays as evidence.
- A name that is already taken gets ` (1)` appended: a download never overwrites an existing
  recording.
- Each file is reported on its own, never as a batch: a file failing mid-list does not pass as
  success. At the end the line reads `x of y saved to <folder>` plus the number of failures.

**Nothing on the card is changed.** There is no delete, no rename and no overwrite here — reading and
downloading only.

**State of verification.** Measured against the real camera (2026-12-06, camera 1, real card holding
39 recordings): `cmd 13` returns 78 entries (`VID_*.mp4` + `LRV_*.lrv` per recording), `cmd 38` stays
silent — hence the date comes from the file names and **length** stays open. A download over the same
path was carried out live: **53.4 MB**, byte-exact the size the camera announced in `Content-Range`.
Covered by unit tests (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: grouping, name building, name collision, `.part` flow) and the
`LunaBridge.Probe` switches `--filelist`, `--filesize`, `--download`.

**What is deliberately still missing.** The **thumbnails** from the extension pipeline are **not**
implemented — the list shows name, date, length and size, no still frame. And as long as the camera
does not answer cmd 38, the `Length` column stays empty; that is a property of the camera, not an
omission.

---

## 23. Patrol and tracking offset

Two pieces for the picture that belong together: the camera should **move on its own** (pan back and
forth between two positions) — and while it follows a person, that person should sit **not dead
centre** but composed properly in frame. Both live in the **Camera** tab of the main window (under
*More* in the Assistant arrangement).

### Patrol ("smooth patrol")

Two saved positions, back and forth between them — slow and even, not in jumps. The endpoints are
**preset slots**: pick *from* and *to* (1–6), plus `speed` in degrees per second and `dwell per end`
in seconds. **Start patrol** begins, **Stop patrol** ends it.

| Field | Range | Default |
|---|---|---|
| Speed | 0.5 … 60 °/s (below that it stands still, above it is a jump) | 6 |
| Dwell per end | 0 … 3600 s | 3 |

**Why it does not stutter.** The patrol drives the camera's **virtual stick** (`cmd 226 MOVE` with a
`VirtualRC` payload, released with an empty `VirtualRC`) instead of chaining target angles. A chain of
targets starts a fresh ramp-in/ramp-out for every single step and looks like a stepper motor; a stick
push is a **rate** command, and the head travels smoothly until it is released. The exchange rate was
measured at the device (2026-12-07): stick 10 → **0.68 °/s**, stick 30 → **2.05 °/s**, stick 60 →
**4.13 °/s**, i.e. linear at **0.0688 °/s per stick unit**. If the camera rejects the drive command,
the log says so (`Patrol: the camera refused the drive command (<reason>) — the patrol runs, but not
smoothly.`) instead of pretending the patrol is smooth.

**Hold instead of fight.** Any manual move of the head — **centre**, recalling a preset, a pull on an
axis slider — **holds** the patrol instead of two places regulating against each other. The same
happens as soon as **deep tracking** switches on: the head is needed then. In both cases the state
line says *why* it was held ("manual move", "tracking running"). One click on **Stop patrol** resumes
at the same spot, a second one ends it for good.

**What does not work.** While the patrol runs, endpoints, speed and dwell are **locked** (changing
them mid-run would bend the running control loop half-way). *From* and *to* must not be the same
spot, and an empty slot is reported instead of being silently driven to. The patrol belongs to the
**camera** — its setting lives in `settings.json` under the service's channel name, and a channel
switch picks it up (and holds a running patrol).

### Tracking offset (composition during deep tracking)

Deep tracking centres the tracked person by itself. For the rule of thirds, though, the person should
stand **beside** the centre. The **Hold the person at this spot** check box switches this on, the
`X` (right/left) and `Y` (up/down) sliders set the spot, and **Fixed positions** offers the same nine
spots as the Insta360 app.

**The spot is set once; the camera holds it itself.** A change sends `cmd 244 SET_PRESET_COMPOSITION`
**once** — the command carries the **point** the person's centre should sit on (a frame fraction, see
below) together with the app's **marker** geometry (`0.0591 × 0.1051`); from then on the camera's own
control loop does the following. There is no closed loop in the PC any more: an earlier build sent
small angle steps on a 250 ms tick, and those ticks read to the camera as a fresh start of its own
controller and made the picture judder. The camera never reports the composition back (there is no
`8318` message), so the interface watches the `0x85` tracking box itself to see whether the spot
actually landed.

**The offset is in fractions of the frame, not in degrees.** `X = 0.15` means "to the right by 0.15 of
the frame width" — and that stays the same composition whether you are on the wide lens or at 22×
tele; in degrees the same value would be a completely different picture when zoomed in. The sliders
run ±0.45 (at 0.45 the person sits almost at the edge) and default to 0. **Fixed positions** sets the
sliders to one of nine spots; it is then sent through exactly the same computation as free
fine-tuning.

| Fixed position | x | y |
|---|---|---|
| Left | 0.267 | 0.447 |
| Centre | 0.470 | 0.447 |
| Right | 0.674 | 0.447 |
| Top left | 0.267 | 0.224 |
| Top | 0.470 | 0.224 |
| Top right | 0.674 | 0.224 |
| Bottom left | 0.267 | 0.671 |
| Bottom | 0.470 | 0.671 |
| Bottom right | 0.674 | 0.671 |

(x to the right, y downwards; these are the app's nine grid points as frame fractions.)

**The state line** below the block says where the spot stands:

| Line | Meaning |
|---|---|
| `Offset off.` | the check box is clear. |
| `No offset — the camera centres on its own.` | on, but X and Y are 0. |
| `Waiting for deep tracking (the box must be up).` | on, but no tracking box yet. |
| `Setting the spot …` | the command is on its way. |
| `Holding <spot> — the camera has re-framed (<n>× set).` | the tracking box moved onto the spot. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | sent, but the box has not moved (yet). |
| `The camera did not confirm the spot — retrying shortly (not at the loop's rate, so the picture stays steady).` | a failed set is retried with growing pauses (0.6 s, then up to 4 s), not on the loop's tick. |

**Measured at the device (2026-12-07).** With the target at `x 0.267 / y 0.447` the subject box moved
from `0.400 / 0.191` to `0.149 / 0.111` and settled with its centre at `0.295 / 0.454` — the requested
spot, within a hundredth of the frame. The top row (`y 0.223`) is clamped at the frame edge when the
person box is tall: the marker cannot reach it and the camera pins it to the top — that is the
camera's own behaviour, not a fault in the client, and it is what the app shows too. Because the
camera never reports the composition back (no `8318`), "accepted" is not "held", which is why the
interface watches the tracking box itself and writes "has re-framed" or "not visibly re-framed yet".
And the left-hand edge is not the spot: the command wants the **centre** point — sending the person's
size instead of the marker makes the command look like it does nothing.

### Over the local control endpoint

`POST /api/patrol/start`, `/api/patrol/stop` and `/api/patrol/toggle` switch the patrol (§19). In
`GET /api/status` their state appears as the fields **`Patrol`** ("Pendelt Slot 1 ↔ Slot 3 …", absent
when the patrol is off) and **`TrackingOffset`** ("X +0.15 / Y 0", absent without a running offset) —
so a control room can tell "off" from "the service does not know that field".

### State of verification

Both are covered by **unit tests** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): straightness and timing of the patrol, turning and dwelling, the forced
pause, and the offset's spot computation and state transitions.

**Measured at the device (2026-12-07).** The patrol's stick exchange is linear at **0.0688 °/s per
stick unit** (stick 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), and the offset was measured against a real
person: with the target at `x 0.267 / y 0.447` the box settled with its centre at `0.295 / 0.454`.
What stays open is that these are single measurements — whether the same holds for every framing and
every person is the next measuring step, not a finished result.

---

## 24. Instant replay on the PC

The camera's last seconds sit in the service's memory and can be written to disk as a clip at the
press of a button — without touching the camera and without interrupting the recording.

### Switching it on

The buffer is **off by default** (it costs memory; whoever does not need it should not pay for it).
The service enables it with two switches:

| Switch | Meaning |
|---|---|
| `--replay-seconds <n>` | window length in seconds; `0` (default) means **off** |
| `--replay-dir <folder>` | target folder; default is `Clips` next to the service exe |

What is buffered is the **coded** picture data (HEVC), not the decoded frames: 30 seconds are a few
megabytes instead of several gigabytes. Saving only repackages, it does **not re-encode** — the clip
is bit for bit what the camera delivered.

### Saving

Three ways to do the same thing:

* The **Save replay** button in the *Recording* block of the app (visible as soon as the service runs
  with a buffer; without a buffer the block is not shown at all).
* The shortcut **`Ctrl+Shift+R`** (`Ctrl+R` alone still toggles recording).
* `POST /api/replay/save` over the local control endpoint (§19) — e.g. from Stream Deck or Companion.

The clip always starts at a **keyframe**, so it is decodable from its first frame. The file name
carries the moment of saving (`Replay_2026-12-06_11-04-33.mp4`) — which is what people mean by "just
now". The buffer is **not** cleared on saving: two replays back to back are a normal move, the second
must not come up empty.

Below the button the app shows how much is currently buffered (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), the path of the last clip written — or the reason the last attempt failed (e.g.
"the buffer is empty", right after a start).

### Verification status

The buffer and the remux are covered by **unit tests** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
window and byte ceiling, the cut at the keyframe, a shorter request, and a clip with no keyframe (it
is then marked as such). One test drives the remux **with real ffmpeg** over the test file and probes
the file back (ffprobe reports HEVC 1280×720, a full decode run completes).

**No replay has been triggered against a real camera yet** — that is the next measuring step.

---

## 25. Interface, colour world and reset

### The three arrangements

The client can be re-arranged under **Surface** in the header — **Assistant**, **Cockpit** and
**Studio**. All three call the **same functions**; only the arrangement differs, and the choice is
remembered.

| Arrangement | What it shows |
|---|---|
| **Assistant** | the three common actions up front — **Start recording** (subtitle *onto the camera's card*, or **Stop recording**, *running — stop here*), **Save the last seconds** (*instant replay from the live picture*) and **Align the head** (*centre, wake or recall a preset*). A status line tracks the camera (`Checking the camera …`, `Camera <name> is ready — the picture is running at <n> fps.`, `Camera <name> is connected — the picture is still pending.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Everything else sits under the expander **More — head, presets, image path, connection, diagnostics**. |
| **Cockpit** | the full board — the content behind the tabs **Camera**, **Image**, **Diagnostics** and **Log**. This is the arrangement §5 describes. |
| **Studio** | control on the left, a large live preview on the right. |

### The colour world

The **colour world** switch sits in the header (tooltip `Switch colour scheme (current: …)`) and
cycles **Match Windows**, **Light** and **Dark**. In the dark world the Windows **title bars** are
painted along with the window — otherwise a bright strip would sit above a dark window. The theme is
applied before the first window is drawn, so nothing flashes white on start.

### Per-window reset

Every settings window has a **Reset** button. It puts **the fields of that window** back to their
defaults — nothing else. It asks first: *"Restore every field in this window to its default? Pairing
with the camera is kept."* The camera coupling is **kept** (the Wi-Fi key, the paired camera, the
chosen adapter), and **nothing is written until you press Save** — the log then reads *"Fields set
back to their defaults — not saved yet."* A reset you did not mean can still be thrown away by
closing the window without saving.

For the main window see §5; for the patrol and the tracking composition see §23.

---

LunaBridge is an independent project, not affiliated with Insta360 (Arashi Vision Inc.).
"Insta360" and "Luna" are trademarks of Arashi Vision Inc., used here for identification only.
Licence: Apache-2.0.
