# LunaBridge — Installing on a Windows PC

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [**English**](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge turns the **Insta360 Luna Ultra** into a normal Windows camera. The PC
pulls the live stream from the camera over Wi-Fi, decodes it on the GPU and
publishes it in **two** places:

| Camera path | Name in applications | intended for |
|---|---|---|
| **Media Foundation** (modern virtual camera) | `LunaBridge (Windows Virtual Camera)` | Teams, Camera app, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, older Win32 applications |

Both show the same picture. Pick the one your application offers.

---

## 1. Requirements

* Windows 10 **2004 or newer** (build 19041) or Windows 11 — older builds have no
  virtual Media Foundation camera
* 64-bit PC, ~1 GB free on C:
* Administrator rights **for the installation only** (Windows service + COM registration)
* Camera switched on, PC connected to the camera's **own Wi-Fi** (`Luna Ultra … OSC`)
* No .NET needed — the applications ship their own runtime

> **Windows warns on start:** the files are not signed (no code-signing
> certificate). SmartScreen reports an "unknown publisher" — "More info" →
> "Run anyway". This is expected.

## 2. Installation

1. Unpack the ZIP into a **permanent** folder, e.g. `C:\Temp\LunaBridge-<Version>`
   (installing straight out of the ZIP works, but then the uninstall information
   points into the temp folder).
2. Double-click **`Install.cmd`** → confirm the UAC prompt.
3. Wait until it finishes (`=== installation succeeded ===`). The log is written
   to `C:\ProgramData\LunaBridge\install.log`.

What the installer does:

| Step | Target |
|---|---|
| Copy | `C:\ProgramData\LunaBridge` (`app\` service, `client\` UI, `bin\ffmpeg.exe`, filter, MF DLL) |
| Register | Media Foundation camera + DirectShow filter, machine-wide in `HKLM\SOFTWARE\Classes\CLSID` |
| Service | Windows service `LunaBridge`, autostart, restart on crash, log `service.log` |
| Shortcuts | Start menu + desktop → `LunaBridge-Client` |
| Entry | "Apps & features", uninstallable from the Windows settings |

Camera IP other than `192.168.42.1`? Then in a command prompt:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

All messages follow the Windows display language. Force it with
`-Language de` or `-Language en`. Same for the check:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Image quality (optional)

By default the service delivers **720p with no filters** — exactly the picture you had before. If
you want more, you can pass that at install time (this sets only the service's quality flags):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Switches: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. An **update without these switches keeps the existing setting.** Changing it
later works any time in the client via **Services & connection → Image quality of the service** (the same
`Set-LunaBridgeQuality.ps1` script, one UAC prompt, the service restarts). Details: manual §18.

### Second camera (optional)

Every camera needs **its own Wi-Fi adapter** — Windows cannot be in your home/office network
and the camera network on the same adapter at the same time. Whoever pairs the camera over the
PC's only Wi-Fi adapter loses that adapter's internet.

1. Join the second Wi-Fi adapter to the second camera's network (`Luna Ultra … OSC`).
2. Run **`Zweite-Kamera.cmd`** from this folder (one UAC prompt). It asks for the adapter index
   — Enter takes 46. The client shows the index in the **Wi-Fi adapter** row, or run
   `netsh interface ipv4 show interfaces`.
3. Camera 2 shows up as **`LunaBridge 2 Virtual Camera`** (DirectShow) resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Pick the camera at the top of the client —
   the **Wi-Fi adapter** row then shows *that* camera's network (`WLAN 4 (ifIndex 46)`).

Also in the client: **Help** (quick guide inside the app plus the PDFs from the package — works
without internet, i.e. also in the camera Wi-Fi), **Export logs (ZIP)** for support cases (log,
settings, status of both cameras, adapter/network facts, service logs), **Check for updates at
startup** with *Check now*, and **Uninstall** for the service and the virtual camera.

## 3. Connecting the camera

1. Switch the camera on (its OSC Wi-Fi only starts then). Connect the PC to the Wi-Fi
   `Luna Ultra … OSC` **manually once** — that is when Windows creates the profile, and only an
   existing profile can be used by the service later.
2. Start **`LunaBridge-Client`** (desktop shortcut). **The service joins the saved camera Wi-Fi at
   startup by itself** and writes the outcome to the log, e.g.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` If it
   fails, the log carries a warning with a plain-language hint, e.g.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` or
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (service messages are German).
3. If the link **drops later**, press **`Connect Wi-Fi`** in the client — without the Windows Wi-Fi
   settings. This still requires a network that was **paired manually once**. You do not have to
   press anything, though: **as long as no picture arrives, the service repeats the join every
   minute** (switch it off with `--wlan-retry-sec 0`). So you can switch the camera on later — the
   service fetches it by itself and logs
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. The rows at the top show the state: **Service**, **Control channel**, **Video** (fps, frames),
   **Head angle**, **Wi-Fi adapter** (`WLAN 4 (ifIndex 46)`) and **Camera**. Next to them the
   buttons **Connect**, **Start/Stop service**, **Restart/Stop video**, the camera-head sliders and
   **Help** (quick guide inside the app, plus the PDFs from this package).

## 4. Selecting the camera in an application

* **Teams / Camera app / browser:** camera `LunaBridge (Windows Virtual Camera)`
* **OBS:** source "Video Capture Device" → `LunaBridge Virtual Camera`

Defaults (adjustable in the DirectShow property dialog): brightness 116,
contrast 128, saturation 128. The values live in
`C:\ProgramData\LunaBridge\procamp.txt` and survive reboots.

In **OBS** there is also "Configure Video" with format/rate — unnecessary for
LunaBridge: negotiation always yields NV12 at camera size (so the format and rate
dropdowns show 0 entries). The picture arrives as configured.

## 5. Checking and diagnostics

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Shows service status, registrations, files and the last lines of the service log.
For the full payload check including SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Useful places when something is wrong:

* `C:\ProgramData\LunaBridge\install.log` — what the installer did
* `C:\ProgramData\LunaBridge\service.log` — state, connection attempts, errors
* Event Viewer → Windows Logs → System → source `Service Control Manager`

**Camera does not show up?** Restart the service
(`Restart-Service LunaBridge` in an admin command prompt) and restart the
application. Teams/Chrome sometimes keep the virtual camera locked after exit.

## 6. Uninstalling

`Uninstall.cmd` (confirm admin) or Windows Settings → Apps → "LunaBridge".
Removes the service, both registrations and the shortcuts.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Logs, `procamp.txt` and settings stay by default — handy if you only want to
reinstall.

## 7. Known limits of this version

* No code signing → SmartScreen warning for the installer, and applications list
  the camera under an unknown manufacturer.
* **Stream and camera-display preview at the same time** is still an open project
  goal (the camera's Android app can do both); in Wi-Fi mode LunaBridge only
  streams.
* 64-bit Windows only; the virtual camera needs Windows 10 2004+.
* **Image quality** is read when the **service starts**: changing it costs a service restart
  (a few seconds without picture). The upscaling/GPU numbers are ffmpeg measurements of the
  candidate pipelines, not measured through the ring; `vulkan` is implemented but unmeasured on an
  NVIDIA box.
* One PC per camera session: while LunaBridge runs, the phone app should not
  stream at the same time.
