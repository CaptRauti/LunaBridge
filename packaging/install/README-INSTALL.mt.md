# LunaBridge — L-Installazzjoni fuq PC tal-Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [**Malti**](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge tibdel l-**Insta360 Luna Ultra** fi kamera normali tal-Windows. Il-PC
jiġbed il-fluss dirett mill-kamera bil-Wi-Fi, jiddekodifikah fuq il-GPU u
jippubblikah f'**żewġ** postijiet:

| Triq tal-kamera | Isem fl-applikazzjonijiet | maħsub għal |
|---|---|---|
| **Media Foundation** (kamera virtwali moderna) | `LunaBridge (Windows Virtual Camera)` | Teams, Camera app, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, applikazzjonijiet Win32 anzjani |

It-tnejn juru l-istess stampa. Agħżel dik li toffri l-applikazzjoni tiegħek.

---

## 1. Rekwiżiti

* Windows 10 **2004 jew aktar ġdid** (build 19041) jew Windows 11 — builds anzjani m'għandhomx
  kamera virtwali Media Foundation
* PC ta' 64-bit, ~1 GB liberu fuq C:
* Drittijiet ta' amministratur **għall-installazzjoni biss** (servizz tal-Windows + reġistrazzjoni COM)
* Il-kamera mixgħula, il-PC konness mal-**Wi-Fi proprju tal-kamera** (`Luna Ultra … OSC`)
* L-ebda .NET meħtieġ — l-applikazzjonijiet jiġu bir-runtime tagħhom stess

> **Il-Windows iwissi mal-bidu:** il-fajls mhumiex iffirmati (l-ebda ċertifikat
> tal-iffirmar tal-kodiċi). SmartScreen jirrapporta "pubblikatur mhux magħruf" — "Aktar informazzjoni" →
> "Ħaddem xorta waħda". Dan huwa mistenni.

## 2. L-Installazzjoni

1. Iftaħ il-ZIP f'folder **permanenti**, eż. `C:\Temp\LunaBridge-<Version>`
   (l-installazzjoni diretta mill-ZIP taħdem, imma mbagħad l-informazzjoni
   tad-disinstallazzjoni tipponta lejn il-folder temporanju).
2. Agħmel double-click fuq **`Install.cmd`** → ikkonferma l-prompt tal-UAC.
3. Stenna sakemm jispiċċa (`=== installation succeeded ===`). Il-log jinkiteb
   f'`C:\ProgramData\LunaBridge\install.log`.

X'jagħmel l-installer:

| Pass | Mira |
|---|---|
| Ikkopja | `C:\ProgramData\LunaBridge` (`app\` servizz, `client\` UI, `bin\ffmpeg.exe`, filtru, DLL tal-MF) |
| Irreġistra | Kamera Media Foundation + filtru DirectShow, fuq il-magna kollha f'`HKLM\SOFTWARE\Classes\CLSID` |
| Servizz | Servizz tal-Windows `LunaBridge`, awtostart, jerġa' jibda waqt crash, log `service.log` |
| Shortcuts | Menu Start + desktop → `LunaBridge-Client` |
| Entrata | "Apps & features", tiddiżinstalla mis-settings tal-Windows |

IP tal-kamera differenti minn `192.168.42.1`? Mela f'prompt tal-kmand:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Il-messaġġi kollha jsegwu l-lingwa tal-wiri tal-Windows. Ġegħelha b'
`-Language de` jew `-Language en`. L-istess għall-verifika:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Kwalità tal-immaġni (fakultattiv)

B'mod default is-servizz jikkonsenja **720p mingħajr filtri** — eżattament l-istampa li kellek qabel. Jekk
trid aktar, tista' tgħaddiha waqt l-installazzjoni (dan jissettja biss il-flags tal-kwalità tas-servizz):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Switches: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Aġġornament mingħajr dawn is-switches iżomm l-issettjar eżistenti.** Il-bidla tiegħu
aktar tard taħdem fi kwalunkwe ħin fil-klijent permezz ta' **Servizzi u konnessjoni → Kwalità tal-immaġni tas-servizz** (l-istess
skript `Set-LunaBridgeQuality.ps1`, prompt tal-UAC wieħed, is-servizz jerġa' jibda). Dettalji: manwal §18.

### It-tieni kamera (fakultattiv)

Kull kamera teħtieġ **l-adapter Wi-Fi tagħha stess** — il-Windows ma jistax ikun fin-network tad-dar/tal-uffiċċju
u fin-network tal-kamera fuq l-istess adapter fl-istess ħin. Min jgħaqqad il-kamera permezz tal-uniku
adapter Wi-Fi tal-PC jitlef l-internet ta' dak l-adapter.

1. Għaqqad it-tieni adapter Wi-Fi man-network tat-tieni kamera (`Luna Ultra … OSC`).
2. Ħaddem **`Zweite-Kamera.cmd`** minn dan il-folder (prompt tal-UAC wieħed). Jistaqsi għall-index tal-adapter
   — Enter jieħu 46. Il-klijent juri l-index fil-linja **Adapter Wi-Fi**, jew ħaddem
   `netsh interface ipv4 show interfaces`.
3. Il-Kamera 2 tidher bħala **`LunaBridge 2 Virtual Camera`** (DirectShow) jew `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Agħżel il-kamera fil-parti ta' fuq tal-klijent —
   il-linja **Adapter Wi-Fi** mbagħad turi n-network ta' *dik* il-kamera (`WLAN 4 (ifIndex 46)`).

Ukoll fil-klijent: **Għajnuna** (gwida qasira ġewwa l-app flimkien mal-PDFs mill-pakkett — taħdem
mingħajr internet, jiġifieri anki fil-Wi-Fi tal-kamera), **Esporta l-logs (ZIP)** għal każijiet ta' support (log,
settings, l-istat taż-żewġ kameras, fatti tal-adapter/network, logs tas-servizz), **Iċċekkja għal aġġornamenti fil-
bidu** b'*Iċċekkja issa*, u **Iddiżinstalla** għas-servizz u l-kamera virtwali.

## 3. Il-Konnessjoni tal-kamera

1. Ixegħel il-kamera (il-Wi-Fi OSC tagħha jibda biss imbagħad). Qabbad il-PC mal-Wi-Fi
   `Luna Ultra … OSC` **manwalment darba** — allura l-Windows joħloq il-profil, u aktar tard is-servizz
   jista' juża biss profil eżistenti.
2. Ibda **`LunaBridge-Client`** (shortcut fuq id-desktop). **Is-servizz jingħaqad mal-Wi-Fi tal-kamera salvat
   waħdu mal-bidu** u jikteb ir-riżultat fil-log, eż.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Jekk
   ifalli, il-log iġorr twissija b'ħjiel bil-lingwaġġ sempliċi, eż.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` jew
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (il-messaġġi tas-servizz huma bil-Ġermaniż).
3. Jekk il-konnessjoni **taqa' aktar tard**, agħfas **`Qabbad il-Wi-Fi`** fil-klijent — mingħajr is-settings
   tal-Wi-Fi tal-Windows. Dan xorta jeħtieġ network li kien **imqabbad manwalment darba**. Madankollu m'għandekx
   tagħfas xejn: **sakemm ma tasal l-ebda stampa, is-servizz jirrepeti l-konnessjoni kull
   minuta** (itfiha b'`--wlan-retry-sec 0`). Allura tista' ixegħel il-kamera aktar tard — is-servizz
   jiġbedha waħdu u jirreġistra
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Il-linji fil-parti ta' fuq juru l-istat: **Servizz**, **Kanal ta' kontroll**, **Vidjow** (fps, frames),
   **Anglu tar-ras**, **Adapter Wi-Fi** (`WLAN 4 (ifIndex 46)`) u **Kamera**. Ħdejhom il-
   buttuni **Qabbad**, **Ibda/Waqqaf is-servizz**, **Erġa' ibda/Waqqaf il-vidjow**, is-sliders tar-ras tal-kamera u
   **Għajnuna** (gwida qasira ġewwa l-app, flimkien mal-PDFs ta' dan il-pakkett).

## 4. L-Għażla tal-kamera f'applikazzjoni

* **Teams / Camera app / browser:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** sors "Video Capture Device" → `LunaBridge Virtual Camera`

Valuri default (aġġustabbli fid-djalogu tal-proprjetà ta' DirectShow): luminożità 116,
kuntrast 128, saturazzjoni 128. Il-valuri jgħixu f'
`C:\ProgramData\LunaBridge\procamp.txt` u jibqgħu jeżistu wara r-restarts.

Fl-**OBS** hemm ukoll "Configure Video" b'format/rate — mhux meħtieġ għal
LunaBridge: in-negozjazzjoni dejjem tagħti NV12 fid-daqs tal-kamera (allura l-menus dropdown
ta' format u rate juru 0 entrati). L-istampa tasal kif konfigurata.

## 5. Il-Verifika u d-dijanjostika

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Juri l-istat tas-servizz, ir-reġistrazzjonijiet, il-fajls u l-aħħar linji tal-log tas-servizz.
Għall-verifika sħiħa tal-payload inkluż SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Postijiet utli meta xi ħaġa tmur ħażin:

* `C:\ProgramData\LunaBridge\install.log` — dak li għamel l-installer
* `C:\ProgramData\LunaBridge\service.log` — stat, tentattivi ta' konnessjoni, żbalji
* Event Viewer → Windows Logs → System → sors `Service Control Manager`

**Il-kamera ma tidhirx?** Erġa' ibda s-servizz
(`Restart-Service LunaBridge` f'prompt tal-kmand tal-amministratur) u erġa' ibda l-
applikazzjoni. Teams/Chrome xi kultant iżommu l-kamera virtwali msakkra wara l-ħruġ.

## 6. Id-Disinstallazzjoni

`Uninstall.cmd` (ikkonferma l-amministratur) jew Settings tal-Windows → Apps → "LunaBridge".
Ineħħi s-servizz, iż-żewġ reġistrazzjonijiet u l-shortcuts.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Il-logs, `procamp.txt` u s-settings jinżammu b'mod default — prattiċi jekk trid biss
terġa' tinstalla.

## 7. Limiti magħrufa ta' din il-verżjoni

* L-ebda code signing → twissija ta' SmartScreen għall-installer, u l-applikazzjonijiet jelenkaw
  il-kamera taħt manifattur mhux magħruf.
* **Fluss u preview tal-wiri tal-kamera fl-istess ħin** għadu mira tal-proġett
  miftuħa (l-app Android tal-kamera tista' tagħmel it-tnejn); fil-mod Wi-Fi LunaBridge
  tistreamja biss.
* Windows 64-bit biss; il-kamera virtwali teħtieġ Windows 10 2004+.
* Il-**Kwalità tal-immaġni** tinqara meta **jibda s-servizz**: il-bidla tagħha tiswa restart tas-servizz
  (ftit sekondi mingħajr stampa). In-numri tal-upscaling/GPU huma kejl ffmpeg tal-
  pipelines kandidati, mhux imkejla permezz tar-ring; `vulkan` hija implimentata imma mhix imkejla fuq
  magna NVIDIA.
* PC wieħed għal kull sessjoni tal-kamera: waqt li LunaBridge taħdem, l-app tal-phone m'għandhiex
  tistreamja fl-istess ħin.
