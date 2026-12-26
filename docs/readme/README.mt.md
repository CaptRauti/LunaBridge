# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [**Malti**](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Agħżel wieħed mis-sitt stili integrati jew importa fajl .cube. Aġġusta l-intensità tal-effett (0–100 %) għall-kamera virtwali u għall-NDI.

**L-Insta360 Luna Ultra tiegħek bħala kamera ordinarja tal-Windows — bil-Wi-Fi, mingħajr capture card, mingħajr HDMI, mingħajr
telefon fil-loop.** Stampa *u* kontroll fuq il-PC fl-istess ħin, fis-software li diġà tuża:
gimbal, zoom bl-għażla tal-lenti, espożizzjoni, bilanċ tal-abjad, rekording, deep tracking, preview dirett.

> Proġett indipendenti. Mhux affiljat ma', mhux approvat minn, u mhux appoġġat minn Insta360
> (Arashi Vision Inc.). "Insta360" u "Luna" huma trademarks ta' Arashi Vision Inc.,
> użati hawn biss għall-identifikazzjoni. L-ebda Insta360 SDK mhu użat.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge on Windows" width="640">
</p>

## X'jagħtik

**Il-kamera tiegħek f'kull app li diġà tuża.** L-istampa diretta toħroġ bħala kamera virtwali
(Media Foundation u DirectShow) u bħala sors NDI — Teams, Zoom, OBS, l-app Camera tal-Windows,
Chrome/Edge, vMix. Mingħajr capture card, mingħajr HDMI, mingħajr telefon.

**Kontroll sħiħ mill-iskrivanija.** Gimbal (pan/tilt), zoom bar bl-għażla tal-lenti (wiesa' 1–15×, tele
4.5–22.5×), tieqa tele, espożizzjoni u bilanċ tal-abjad, bidu/waqfien tar-rekording u deep tracking — mill-
klijent, mhux mill-app tal-kamera fuq it-telefon.

**Pożizzjonijiet fissi b'pressa waħda.** Sitt presets għal kull kamera (pan, tilt, pass taż-zoom u lenti fi ħdan waħda) fuq
`Ctrl+1` … `Ctrl+6`, flimkien ma' endpoint HTTP lokali li Stream Deck jew Bitfocus Companion jistgħu jmexxu.

**Ir-rekording isseħħ fuq il-kamera, mhux fuq il-PC.** Ibda u waqqaf mill-klijent; il-fajl jiġi salvat
fuq il-karta tal-kamera stess bl-issettjar magħmul hemmhekk, u l-istampa diretta tibqa' għaddejja
(imkejjel: mhux mibdul ~30 fps).

**L-aħħar sekondi ma jintilfux.** **Salva r-replay** (`Ctrl+Shift+R`) jikteb l-aħħar sekondi
mill-memorja fuq id-diska — mingħajr ma jmiss il-kamera u mingħajr ma jinterrompi r-rekording.

**Tracking li tista' tivverifika — u post li l-kamera żżomm waħedha.** Bidu/waqfien iġib ruħu bħall-pressa
fuq il-buttuna tal-joystick, u l-preview fl-app jinġibed il-kaxxa tat-tracking bl-aħmar. Waqt id-deep tracking il-
persuna segwita titpoġġa fuq waħda mid-**disa' pożizzjonijiet fissi** tal-app Insta360 — jew fuq kwalunkwe post
li tistabbilixxi **fi frazzjonijiet tal-frame** (`±0.45`) — u l-**kamera żżommhom hemm bil-loop ta' kontroll
tagħha stess**. **Pattulja** timxi bla xkiel bejn żewġ pożizzjonijiet maħżuna; moviment manwali jew l-attivazzjoni
tat-tracking iżommha; l-istess buttuna terġa' tibdiha.

**Batterija, karta u temperatura b'ħarsa waħda.** Il-linja tal-istat turi dak li rrappurtat tassew
il-kamera — ċċarġ, operazzjoni mill-mejn, spazju ħieles, ħin tar-rekording li jifdal, temperatura tas-sensor — jew "għadha l-ebda rapport
mill-kamera" minflok 0 % ivvintat, u ssir oranġjo b'batterija taħt 15 %, b'karta kważi mimlija
jew b'sensor sħun.

**Clips mill-karta mingħajr ma tneħħiha.** Il-browser tal-clips (**Rekordings…**) jelenka l-vidjows fuq il-
karta tal-memorja tal-kamera — data, tul, daqs — u jniżżilhom permezz tas-servizz tal-fajls Wi-Fi tal-kamera
stess. Xejn fuq il-karta ma jiġi mimsus: l-ebda tħassir, l-ebda sostituzzjoni.

**Stampa aktar sharp fejn tiddeċiedi int.** L-iskalar Lanczos, id-dekodifikazzjoni tal-GPU, is-sharpening u d-denoise
jixegħlu bħala profil għal kull kamera (Servizzi u konnessjoni → Kwalità tal-immaġni). Il-kamera tibgħat 720p bil-
Wi-Fi; l-iskalar tagħha darba, kif suppost, qabel ma jaraha l-app, jidher aħjar u jonqos il-CPU.

**Tliet layouts — waħda għal kull xogħol.** *Assistent* iqiegħed it-tliet affarijiet li tassew tagħmel quddiem
(rekordja, issejvja l-aħħar sekondi, ippunta r-ras) u jintewa kollox ieħor taħt *Aktar*; *Cockpit* hija
l-bord sħiħ b'tabs għall-kamera, l-istampa, id-dijanjostika u l-log; *Studio* iżomm il-kontroll fuq ix-xellug
u preview kbira fuq il-lemin. Id-**dinja tal-kulur** (Kif Windows, Ċar, Skur) hija mfakkra, inklużi l-
title bars skuri.

**Jaħdem waħdu.** Is-servizz jingħaqad mal-Wi-Fi salvat tal-kamera mal-bidu u jirrepeti t-tqabbid darba
kull minuta sakemm tasal l-ebda immaġni; jekk il-frames jieqfu għal minuti jerġa' jibni s-sessjoni, u ras
rieqda tiġi mqajma awtomatikament.

**Żewġ kameras, żewġ adapters, żewġ sorsi.** Kull Luna Ultra jkollha l-adapter Wi-Fi tagħha stess u s-servizz
tagħha stess — żewġ kameras virtwali u żewġ sorsi NDI, maqbuda indipendentement. Żewġ angli mingħajr
switcher u mingħajr PC ieħor.

**B'xejn u miftuħ.** Apache-2.0, l-ebda Insta360 SDK, l-ebda kont, l-ebda telemetry. Windows 10 2004+ jew
Windows 11, 64-bit, **l-ebda installazzjoni .NET** — il-pakkett iġorr ir-runtime tiegħu stess. L-**Għajnuna**
fl-app taħdem mingħajr internet (int fuq il-Wi-Fi tal-kamera, wara kollox), u **Esporta l-logs (ZIP)** jiġbor
kollox li talba ta' support teħtieġ f'fajl wieħed.

## Għaliex jistħoqqlu l-appoġġ

Il-Luna Ultra hija kamera tajba li inkella titkellem biss mal-app tal-Insta360 fuq it-telefon — dan il-proġett
jagħtiha lill-PC. Kollox hawn ġie mkejjel fuq ħardwer reali minflok ma nqas: l-istream ġie
mifrud biċċa biċċa, il-kmandi ġew ippruvati fuq il-kamera, u n-numri f'dan ir-README huma dak li ġie
lura (ara [Status](#status)). Huwa proġett ta' persuna waħda, m'hemmx bejjiegħ warajh, u jibqa'
indipendenti apposta.

Jekk ifaddallek capture card, persuna oħra mar-ras jew take meħlusa, tista' tagħti xi ħaġa
lura:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — il-link tal-homepage ta' dan ir-repo.
- **Ittik stella u għid lil oħrajn.** Għal għodda bħal din, stella hija r-reklam.
- **Irrapporta x'jinqala' u kif taħdem it-tagħmir tiegħek.** ZIP tal-log u deskrizzjoni jegħlbu stima — rapporti
  minn ħardwer ieħor huma l-uniku mod kif in-numri hawn jibqgħu onesti.

Kwalunkwe ħaġa teknika — installazzjoni, protokoll, arkitettura, kejl — tinsab hawn taħt.


## Niżżel u installa

Windows 10 2004+ jew Windows 11, 64-bit. **L-ebda installazzjoni .NET meħtieġa** — il-pakkett
iġorr ir-runtime tiegħu stess.

1. Niżżel `LunaBridge-<version>-win-x64.zip` mill-
   [aħħar rilaxx](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Iftaħha f'folder permanenti u wettaq **`Install.cmd`** (mistoqsija UAC waħda).
3. Ingħaqad mal-AP Wi-Fi tal-kamera (`Luna Ultra … OSC`) u ibda **LunaBridge Client** — jew agħfas
   **Qabbad il-Wi-Fi** fil-klijent. Jekk il-kamera hija diġà profil Wi-Fi salvat, is-servizz
   jingħaqad magħha waħdu hekk kif jibda u jikteb ir-riżultat fil-log.

> **Importanti: konnessjoni Wi-Fi waħda għal kull kamera.** LunaBridge jorbot ma' **adapter** Wi-Fi wieħed
> (`--if-index`) u jżomm il-konnessjoni tiegħu mal-access point tal-kamera dejjem attiva. Uża
> **it-tieni** adapter (stick Wi-Fi tal-USB) għal dan u ħalliha lill-kamera waħedha. Min
> iqabbad il-kamera fuq l-uniku adapter Wi-Fi tal-PC jitlef l-internet ta' dak l-adapter: Windows
> ma jistax ikun fin-network tad-dar/ufficċju tiegħek u fin-network tal-kamera fl-istess adapter fl-istess
> ħin. Ara [Żewġ kameras, żewġ adapters](#two-cameras-two-adapters).

Agħżel il-kamera fl-app tiegħek:

| Konsumatur | Apparat |
| --- | --- |
| Teams, l-app Camera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, apps Win32 anzjani | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` għall-kamera 2 (NDI; jeħtieġ in-NDI runtime bla ħlas, ara [Ħruġ NDI](#ndi-output)) |

Fil-klijent: **Esporta l-logs (ZIP)** jiġbor il-log tal-GUI, is-settings, l-istat taż-żewġ
kameras, il-fatti tal-adapter/network u l-logs tas-servizz f'fajl wieħed għat-talbiet ta' support.
**Iċċekkja għal aġġornamenti fil-bidu** (flimkien ma' *Iċċekkja issa*) jiġbed rilaxxi ġodda minn GitHub, u
**Iddiżinstalla** jneħħi s-servizz u l-kamera virtwali mill-ġdid. L-għażla
**Ċaqlaq ir-ras b'mod live waqt li l-slider jinżamm** tagħmel il-gimbal issegwi s-slider direttament —
mingħajrha r-ras tiċċaqlaq biss meta tħoll.

**Tajjeb li tkun taf:** is-servizz jingħaqad mal-profil Wi-Fi salvat tal-kamera waħdu mal-bidu u jirrepeti
t-tqabbid darba kull minuta sakemm tasal l-ebda immaġni — għalhekk il-kamera tista' tixgħel ħafna wara l-PC.
**Qabbad il-Wi-Fi** fil-klijent jagħmel l-istess fuq talba, u **Għajnuna** tiftaħ gwida ta' sitt passi ġewwa
l-app; taħdem fuq il-Wi-Fi tal-kamera, fejn m'hemmx internet.

Il-binaries mhumiex iffirmati, għalhekk SmartScreen javża darba — mistenni.
Istruzzjonijiet pass pass, dijanjostika u diżinstallazzjoni: [gwida tal-installazzjoni (Ingliż)](../../packaging/install/README-INSTALL.en.md) · [Ġermaniż](../../packaging/install/README-INSTALL.md).
Manwal operattiv sħiħ (mill-installazzjoni sad-diżinstallazzjoni, kull tieqa u messaġġ):
[**Manwal tal-Utent (PDF)**](../User-Manual.pdf) · [**Manwal tal-Operazzjoni (PDF, Ġermaniż)**](../Bedienungsanleitung.pdf) —
it-tnejn jiġu fornuti fl-arkivju tar-rilaxx u ħdejn il-klijent fi `help\`.

Biex terġa' tibni l-arkivju tar-rilaxx int stess:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Żewġ kameras, żewġ adapters

Kull Luna Ultra jkollha **l-adapter Wi-Fi tagħha stess** u **s-servizz tagħha stess**. Iż-żewġ kameras iwieġbu fuq
`192.168.42.1` — l-unika ħaġa li tiddistingwihom hija l-adapter (`ifIndex`) li s-servizz huwa
marbut miegħu.

1. Ingħaqad mal-ewwel kamera bl-ewwel adapter, wettaq `Install.cmd` (kamera 1 → kamera virtwali
   `LunaBridge Virtual Camera`).
2. Ingħaqad mat-tieni kamera bit-tieni adapter, imbagħad wettaq
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **elevated**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. Fil-klijent LunaBridge agħżel il-kamera fil-forma ta' fuq: il-linja tal-**Adapter Wi-Fi** turi liema
   network tinsab *dik* il-kamera (`WLAN 4 (ifIndex 46)`) biex żewġ kameras ma jiġux imħawwda.

Jekk żewġ kameras jaqsmu adapter wieħed, it-tqabbid ifalli jew il-konnessjoni tal-vidjow taqa' — kull kamera teħtieġ il-
konnessjoni tagħha stess.

## Ħruġ NDI

Kull servizz iħabbar ukoll l-istampa tiegħu bħala **sors NDI** fuq in-network — l-ebda software żejjed, l-ebda
tieni stream mill-kamera:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Il-prefiss tal-isem tal-magna ġej min-NDI runtime, mhux minn LunaBridge. Jeħtieġ in-NDI
runtime bla ħlas (NDI 5 jew 6, minn ndi.video) fuq il-magna li qed taħdem is-servizz; mingħajru s-servizz jaħdem
bla bidla u l-linja **NDI:** tal-klijent turi `runtime not found` — buttuna **Niżżel ir-NDI runtime**
ħdejn dik il-linja tiftaħ il-paġna uffiċjali. Mingħajr riċevitur magħqud is-
servizz ma jikkopja l-ebda frame u ma jibgħat xejn — ir-ring jinqara biss meta jingħaqad riċevitur.
`--no-ndi` iteqqef l-output, `--ndi-name` jaqla' isem ġdid (installer: `-NoNdi`, `-NdiName`). Dettalji:
manwal sezzjoni 17. Ir-riċevituri NDI għandhom ifittxu fuq il-LAN/WLAN normali — mhux ġewwa s-
subnet tal-AP iżolat tal-kamera stess `192.168.42.0/24`.

## Kwalità tal-immaġni (upscaling, dekodifikazzjoni GPU, sharpening)

Disinn, kejl u dak li tħalla barra: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Il-kamera tibgħat 720p bil-Wi-Fi; is-servizz jiddekodifika l-HEVC u jikteb frames NV12 fir-ring
kondiviż li l-kamera virtwali u n-NDI jaqraw. **Kif** jiġri dan hija setting tas-servizz, mhux
triq tal-kodiċi fissa:

| Swiċċ tas-servizz | Valuri | Default |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= imġiba l-qadima) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | ġeometrija ppubblikata (ring, kamera virtwali, NDI) | `1280` / `720` |

**Nota prattika dwar `--hwdec cuda`:** bid-dekodifikazzjoni tal-ħardwer il-frames dekodifikati jiġu kkupjati lura minn
VRAM għal ġewwa r-RAM tas-sistema (`hwdownload`) qabel ma jaslu għar-ring kondiviż `LunaBridgeFrames` u n-NDI. Fuq
iGPU dgħajfa, żewġ kameras li jaħdmu `--hwdec` ifissru li dan ir-readback isseħħ darbtejn fuq l-istess bus PCIe — għal
720p30, dekodifikazzjoni CPU pura (`off`) tista' tagħti tagħbija inqas fuq il-bus u frame rates aktar stabbli minn `--hwdec`.

Kollox jiġri ġewwa l-proċess child tal-ffmpeg (il-katina `-vf` u l-għażliet hwaccel). L-ebda
dipendenza nattiva ġdida, l-ebda memorja tal-GPU fir-ring: ffmpeg xorta jikteb eżattament frame NV12 wieħed
tad-daqs fil-mira lil `pipe:1`.

**Id-defaults jirriproduċu l-imġiba l-qadima byte b'byte.** Unit test iqabbel il-lista
kompleta tal-argumenti ta' `VideoPipelineOptions.Default` ma' dik li kienet hard-wired qabel, biex "xejn
magħżul" ma jistax ibiddel l-istampa bil-kwiet.

### X'joffri (imkejjel fuq il-dev box, HEVC 720p → 1080p, ħin tal-CPU għal kull frame)

| Triq | CPU/frame |
|---|---|
| passthrough 720p (l-ebda skalar) | ~1.2 ms |
| CPU `scale` bilinear *(it-triq l-qadima)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| NVDEC decode + `scale_cuda` | 0.53 ms |
| software decode + CPU lanczos | 8.5 ms |

Żewġ noti onesti. L-upscaling ma jivvinta l-ebda dettall — is-sors jibqa' 720p, u l-vantaġġ huwa *pass* wieħed tajjeb
ta' skalar bil-Lanczos minflok tieni wieħed irħis ġewwa Teams jew OBS, flimkien ma' sharpening CAS
kontra l-artab li tħalli l-kompressjoni tal-Wi-Fi. U output 1440p/2160p jagħmel l-istampa
akbar, mhux aħjar.

### Kif tibdilha

* **Fil-klijent:** *Servizzi u konnessjoni → Kwalità tal-immaġni tas-servizz*, agħżel profil, **Applika**. Il-buttuna
  issejjaħ `Set-LunaBridgeQuality.ps1`, li jerġa' jikteb biss il-flags tal-kwalità fir-reġistrazzjoni
  tas-servizz (`sc.exe config`) u jerġa' jibda s-servizz. Ir-reġistrazzjoni tal-kamera virtwali qatt
  ma tiġi mimsusa — li terġa' toħloqha tħalli entrati duplikati f'Teams u Zoom. Il-karta tal-istat
  turi taħt **Kwalità tal-immaġni:** dak li jirrapporta s-servizz; servizz wisq antik biex ikun jaf il-qasam
  ma jirrapporta xejn u l-app tgħid hekk minflok ma tistma.
* **F'terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` ineħħi l-flags kollha, `-DryRun` jistampa biss, `-NoRestart` jikteb mingħajr ma jerġa' jibda.
* **Fil-ħin tal-installazzjoni jew tal-aġġornament:** `Install-LunaBridge.ps1` jaċċetta l-istess swiċċijiet (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); aġġornament
  mingħajrhom iżomm dak li s-servizz diġà kellu.

Windows jitlob id-drittijiet (UAC) għall-bidla tal-profil, għax ir-reġistrazzjoni tas-servizz tgħix
f'`HKLM\SYSTEM\CurrentControlSet\Services`. Il-profil jinsab hemm ukoll, għalhekk jibqa' għaddej mill-aġġornamenti u
jisparixxi mas-servizz fl-uninstall.

### Għaliex il-kamera virtwali ssegwi

`--width/--height` kienu trap: ir-ring u l-filtru DirectShow kienu hard-wired għal 1280x720, għalhekk
ring akbar kien ifisser li kull frame jinqara bħala slice mċaqlaq (taraġ djagonali, immaġini fatati, chroma
fil-pjan tal-luma = greyscale). Kemm il-filtru DirectShow kif ukoll is-sors Media Foundation issa jieħdu
l-ġeometrija mill-**ring header** u jħabbru eżattament dak li jipproduċi s-servizz, b'riżerva
għal 1280x720 sakemm l-ebda ring ma jkun qed jaħdem.

## Għaliex dan huwa possibbli

Il-kamera titkellem il-protokoll Bluetooth u Wi-Fi tagħha stess. Dak li jibni dan il-proġett huwa n-
**naħa tal-Windows**: servizz fl-isfond li jżomm il-konnessjoni tal-kamera u apparat tal-kamera virtwali
li jikkunsmaha.

## Arkitettura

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

* **Servizz tal-kontrollur** — il-produttur. Iżomm il-konnessjoni bir-radju, jagħmel il-handshake
  UCD2, jid-demuxja l-frames tal-media tat-tip 1, jiddekodifika, jikteb il-frames f'ring buffer
  kondiviż.
* **Filtru tal-kamera virtwali** — filtru tas-sors DirectShow rqiq irreġistrat b'`regsvr32`.
  Jaħdem ġewwa l-proċess tal-app konsumatur u jaqra l-frames mir-ring buffer. Dan huwa l-istess
  mudell li juża OBS Virtual Camera, u huwa għaliex il-kamera tidher f'kull konsumatur DirectShow.
* **Pipeline tal-vidjow** — il-pass tad-dekodifikazzjoni huwa proċess child tal-ffmpeg, ikkonfigurat minn
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Il-flags tiegħu huma settings tas-servizz
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); id-defaults huma l-
  pipeline hard-wired preċedenti, ivverifikat minn unit test. Il-klijent ibiddilhom fi
  *Servizzi u konnessjoni → Kwalità tal-immaġni tas-servizz* permezz ta' `Set-LunaBridgeQuality.ps1`.

**Networking:** **tieni adapter Wi-Fi ddedikat** jingħaqad mal-AP tal-kamera u
jġorr rotta `192.168.42.0/24`, għalhekk l-adapter prinċipali jżomm internet/LAN.

## Status

| Fażi | Ambitu | Stat |
| --- | --- | --- |
| 0 | Kodiċi UCD2, checksum, mock camera server, testijiet tal-protokoll | ✅ lest |
| 1 | BLE bootstrap (wake, handshake P-256/AES-GCM, kredenzjali Wi-Fi) | ✅ ivverifikat (kamera reali) |
| 2 | Tqabbid Wi-Fi fuq it-2 adapter + sessjoni TCP | ✅ ivverifikat (kamera reali) |
| 3 | Bidu dirett, demux HEVC, verifika kontra l-kamera reali | ✅ ivverifikat (kamera reali) |
| 4 | Dekodifikazzjoni għal frames, ring tal-memorja kondiviża | ✅ ivverifikat (kamera reali, 720p30) |
| 5 | Filtru tal-kamera virtwali DirectShow | ✅ ivverifikat (kamera reali, qbid ffmpeg) |
| 6 | Ippakkjar tas-servizz, config, kanal ta' kontroll | ✅ servizz tal-Windows installat, 720p30 dirett |
| 7 | Rikostruzzjoni tal-GUI, auto-live mal-konnessjoni, sliders tal-gimbal, installer | ✅ lest (pakkett 0.1.0 rilaxxat) |
| 8 | Tieni kamera (servizz wieħed għal kull adapter), esportazzjoni tal-log (ZIP), auto-update, diżinstallazzjoni mill-GUI, slider live | ✅ lest (pakkett 1.1.0) |
| 9 | Auto-join Wi-Fi mal-bidu tas-servizz, buttuna tar-rikonnessjoni Wi-Fi, għajnuna fl-app, manwali bħala PDF fl-arkivju | ✅ lest (1.1.5) |
| 10 | Irrepeti t-tqabbid Wi-Fi kull minuta sakemm tasal l-ebda immaġni (il-kamera tista' tixgħel aktar tard) | ✅ lest (1.1.6) |
| 11 | Korruzzjoni tal-istampa mill-kamera virtwali: is-servizz jiskala għad-daqs tar-ring, il-filtru jiċċekkja r-ring header u jirritorna l-iswed minflok stampa mċaqilqa | ✅ lest (1.1.7) |
| 12 | L-istall ifejjaq waħdu: l-ebda frames għal minuti, is-servizz jerġa' jibni s-sessjoni waħdu | ✅ lest (1.1.8) |
| 13 | Installer: `-WlanSsid` b'spazji ma jibqax ikisser il-kamera 1, u `--if-index` jibqa' għaddej mir-reġistrazzjoni tas-servizz | ✅ lest (1.1.9) |
| 14 | Skalar li jżomm l-aspect-ratio fir-ring (bars suwed minflok stampa miġbuda) | ✅ lest (1.1.10) |
| 15 | It-tqabbid BLE jitlesta minflok ma jitwaqqaf b'`żball` | ✅ lest (1.1.11) |
| 16 | Il-binding tal-adapter jibqa' għaddej mir-reboot (interface GUID minflok in-numru tal-adapter) | ✅ lest (1.1.12) |
| 17 | Zoom bar u għażla tal-lenti (wiesa' 1–15×, tele 4.5–22.5×), tieqa tele | ✅ lest (1.1.13) |
| 18 | Kontroll tal-kamera mill-PC: rekording, deep tracking, preview dirett fl-app, u l-isem tal-fajl ta' rekording | ✅ lest (1.1.14) |
| 19 | Il-kamera virtwali tibqa' għaddejja mir-restart tas-servizz (ir-ring antik jiġi sostitwit minflok l-apparat imut) | ✅ lest (1.1.15) |
| 20 | Ħruġ NDI: kull servizz iħabbar l-istampa tiegħu bħala sors NDI tiegħu stess (OBS/DistroAV, vMix) | ✅ lest (1.1.15) |
| 21 | Kwalità tal-immaġni fuq is-servizz: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, ġeometrija mir-ring header, profili fil-klijent | ✅ lest (1.2.3) |
| 22 | Kontroll tal-istudjo: sitt presets PTZ (klijent, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, frames tat-tally tar-rekording u NDI | ✅ lest (1.2.4) |
| 23 | Telemetrija tal-ħardwer: batterija, operazzjoni mill-mejn, spazju fuq il-karta, ħin tar-rekording li jifdal u temperatura fil-linja tal-istat u fi `/api/status` | ✅ lest (1.2.4) |
| 24 | Binding tal-adapter, it-tieni rawnd: il-link jerġa' jsolvi l-interface GUID qabel **kull** tentattiv ta' konnessjoni (imkejjel 2026-12-05: l-istess dongle mċaqlaq mill-ifIndex 19 għal 20, link mejta sakemm is-servizz reġa' nbeda); `--if-index` mingħajr adapter Wi-Fi jiġi rrifjutat minflok ma jmut b'"An invalid argument" | ✅ lest (1.2.4) |
| 25 | Binding tal-profil fl-setup wizard: **Ibbinda l-profil ma' dan l-adapter biss** jikteb il-profil Wi-Fi tal-kamera esklussivament fuq l-adapter magħżul (`interface=`, `user=all`, `autoSwitch=false`) u jnaddafha minn kull adapter wireless ieħor (imkejjel 2026-12-05: l-adapter tal-internet ma għandux profil Luna wara, iż-żewġ streams lura għal 30 fps) | ✅ lest (1.2.4) |
| 26 | L-adapters virtwali Wi-Fi Direct m'għadhomx jiġu offruti fil-lista tal-adapters (jirrappurtaw bħala wireless imma qatt ma jistgħu jġorru profil), u l-binding tal-profil jiġi mnaddaf relattiv għall-adapter **magħżul** minflok il-GUID maħżun — inkella l-adapter marbut qabel baqa' jżomm il-profil tal-kamera | ✅ lest (1.2.4) |
| 27 | L-iswiċċijiet tal-ġeometrija jaġixxu fuq il-buttuna tagħhom **Applika l-ġeometrija** (qabel ma kitbu xejn sakemm jiġi ppressat l-Applik tal-blokk tal-kwalità, li qara bħal "l-ebda funzjoni"), u slot ta' preset b'isem ma jibqax jagħlaq il-klijent (`{}` f'format pattern tefa' waqt it-tpinġija) | ✅ lest (1.2.5) |
| 28 | Browser tal-clips: il-buttuna **Rekordings…** telenka l-vidjows fuq il-karta tal-memorja tal-kamera (`GET_FILE_LIST` cmd 13 permezz tas-sessjoni tas-servizz **għaddejja**, `.mp4` + `.lrv` magħqudin f'rekording waħda), tiġbed id-daqs permezz ta' range header (`HEAD` iwieġeb `405`), tniżżel wieħed wara l-ieħor mis-servizz tal-fajls tal-kamera u tħalli fajl imwaqqaf bħala `.part` minflok ma tgħaddi MP4 nofsu bħala komplut (imkejjel 2026-12-06: 53.4 MB byte-exact, `cmd 38` baqa' sieket → data mill-isem tal-fajl) | ✅ lest (1.2.6) |
| 29 | Pattulja u offset tat-tracking: moviment bla xkiel bejn żewġ slots ta' preset (passi ta' 100 ms mill-ħin li tassew għadda, pawsa sfurzata tiġi skartata, il-pattulja tinżamm fuq kwalunkwe moviment manwali u meta tixgħel it-tracking) flimkien ma' offset tal-kompożizzjoni fi **frazzjonijiet tal-frame** (±0.45) waqt id-deep tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` fi `/api/status`) | 🟡 pattulja mkejla kontra l-kamera (2026-12-06: ir-ras timxi b'mod kostanti 0 ↔ 47° f'~9 s = 6°/s, 3 s waqfien fit-tarf it-tnejn, ċiklu wieħed 22 s, `/api/patrol/start` u `/stop` it-tnejn `200`) — l-offset tat-tracking **ġie rrikostruwit fi 1.2.8**: il-post m'għadux issegwit minn loop tal-anglu fuq in-naħa tal-klijent (dak kien jitriegħed) imma jiġi stabbilit fuq il-kamera stess (`cmd 244 SET_PRESET_COMPOSITION`, punt għaċ-**ċentru** tal-persuna flimkien mal-marker tal-app `0.0591 × 0.1051`), li mbagħad iżommu bil-loop tiegħu stess; disa' pożizzjonijiet fissi bħall-app, sliders ħielsa fi frazzjonijiet tal-frame; imkejjel fuq l-apparat 2026-12-07 (mira `0.267/0.447` → ċentru tas-suġġett `0.295/0.454`, ringiela ta' fuq marbuta mat-tarf tal-frame għal persuna twila) (1.2.8) |
| 30 | Instant replay fuq il-PC: l-aħħar sekondi jinsabu fil-memorja tas-servizz u jinkitbu f'clip b'pressa ta' buttuna (`--replay-seconds`, buttuna **Salva r-replay** jew `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` fi `/api/status`); remux għal MP4/hvc1 mingħajr ma jerġa' jiġi kkodifikat | ✅ attivat kontra l-kamera (2026-12-06, `--replay-seconds 15`): il-clip iżżomm 14.95 s / 448 frames u tiddekodifika mingħajr żbalji (hvc1, 1280×720, 29.97 fps); dan wera difett fil-loġika tal-buffer li issa hija fissa — `Take()` beda mill-aktar keyframe ġdida minflok l-eqdem waħda ġewwa l-window, għalhekk il-clip iżżammet biss 0.0 s / 1.3 s (1.2.8) |

| 31 | Interfaċċa: tliet layouts (**Assistent** — tliet buttuni kbar quddiem, il-bqija taħt *Aktar* —, **Cockpit** — il-bord sħiħ b'tabs kamera/istampa/dijanjostika/log —, **Studio** — kontroll fuq ix-xellug, preview kbira fuq il-lemin), **dinja tal-kulur** (sistema/ċar/skur, title bars skuri, applikata qabel l-ewwel tieqa) u **Irrisettja** f'kull tieqa tal-issettjar (il-qasam ta' dik it-tieqa biss, il-konnessjoni tal-kamera miżmuma, miktuba biss fuq *Issejvja*) | ✅ lest (1.2.8) |
| 32 | Tqabbid u binding tal-WLAN: wara t-tqabbid, il-profil WLAN tal-Windows tal-kamera jiġi marbut ma' **eżattament wieħed** adapter u jitneħħa minn kull ieħor; profil ta' kamera barranjia fuq l-adapter fil-mira jiġi rrappurtat minflok ma jintuża bil-kwiet (iż-żewġ kameras huma `192.168.42.1`, l-adapter biss jiddistingwihom); is-suċċess jiġi deċiż billi terġa' taqra l-profil store, għax netsh jirrapporta "successful" anki meta xejn ma jkun ġie ssejvjat. Żewġ difetti tal-interfaċċa nħallu magħha: li tbiddel il-kamera terga' torbot il-preview (qabel, il-kamera preċedenti baqgħet tpinġi fl-istampa kondiviża waqt li dik ġdida ma kellhiex status għadha — l-istampa tal-kamera 2 fil-profil tal-kamera 1 waqt li s-servizz tagħha kien waqaf), u **Esporta l-logs** issa jinsab ukoll fil-footer ħdejn *Iċċekkja għal aġġornamenti* u *Iddiżinstalla* (jintlaħaq fit-tliet layouts kollha) | ✅ lest (1.2.9) |

Il-fażijiet 0–5 huma vverifikati kontra Luna Ultra reali: BLE bootstrap u tqabbid Wi-Fi fuq
il-ħardwer reali, imbagħad demux HEVC dirett, dekodifikazzjoni (720p30) fir-
ring kondiviż u qbid ffmpeg mill-kamera virtwali DirectShow.

**Diversi kameras jaħdmu:** kull waħda bis-servizz tagħha stess fuq l-adapter tagħha stess — ara
[Żewġ kameras, żewġ adapters](#two-cameras-two-adapters); disinn fi
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Meta l-istampa tasal mgħawġa jew bla kulur

Taraġ djagonali, immaġini fatati diversi drabi offset, greyscale b'cast tal-kulur: dan mhux problema
tal-format tal-OBS, u d-djalogu tal-proprjetajiet tal-kamera ma jistax isewwiha. Il-kawża hija **nuqqas ta' qbil
fil-ġeometrija bejn ir-ring u min jaqrah**: qarrej li jassumi daqs ieħor (jew row stride) minn dak li r-ring
tassew jikteb jaqra kull frame bħala slice żbaljat.

Mill-fix tal-iskalar:

- ffmpeg jiskala l-istream **b'mod li jżomm l-aspect-ratio** għad-daqs tar-ring
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), għalhekk l-istampa tibqa'
  korretta anki meta l-kamera twassal xi ħaġa oħra. Stream li mhuwiex 16:9 jingħata **bars suwed**
  mimlija ġewwa; sa 1.1.8 kien jiġi miġbud minflok (stampa distorta, irrappurtat 1 Diċ 2026). Is-sharpness
  isegwi d-daqs tal-istream; is-servizz jirreġistra `Hinweis` biż-żewġ daqsijiet u d-direzzjoni tal-bar l-ewwel
  darba li jkunu differenti.
- Il-filtru jaqra r-ring header u, minn 1.2.1, iħabbar **eżattament id-daqs li jikteb ir-ring**
  (b'riżerva għal 1280×720 sakemm l-ebda ring ma jkun qed jaħdem). Jekk il-header għadu ma jaqbilx ma' dak li
  joffri l-filtru, jirritorna **l-iswed** u jirreġistra r-raġuni minflok ma juri immaġni mċaqilqa. Daqs mibdul
  permezz ta' `--width/--height` għalhekk jieħu effett mingħajr ma terġa' tinstalla l-kamera.

Iċċekkja fuq il-magna tat-tester:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Żewġ proċessi `lunabridge-service.exe` (wieħed fis-sessjoni 0 bħala s-servizz, wieħed mibdi bl-idejn fis-
sessjoni 1) jiktbu fl-istess ring u jipproduċu frames imqattgħin bi strixxi mċaqilqa — dik mhix problema
ta' ġeometrija imma operazzjoni doppja.

## Ibni u ttestja

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Iġjene tas-sessjoni (għaliex il-gimbal jibqa' mqajjem)

Ir-ras tipparkja - tbaxxi 'l isfel, stampa ċatta/griża - kull meta xejn ma jżommha: dak huwa
l-istat ta' standby tal-kamera, u fuq il-firmware attwali bidu dirett biss ma jibqax
jiftaħha. Għalhekk is-servizz

* jibgħat **cmd 118 `{1:5}`** qabel kull bidu dirett (mill-ġdid wara kull rikonnessjoni), u
  qatt ma jibgħat **118 `{1:1}`**, li huwa s-sinjal "fold for album" tal-app;
* jiskopri l-istat parkjat mill-frames dekodifikati stess: `ParkedFrameDetector` josserva
  il-firxa tal-luma u, wara ~50 frames ċatti, jerġa' jqajjem ir-ras u jerġa' jibda d-dirett
  (rate-limited għal tentattiv wieħed kull 15 s; `--no-rewake` iteqqfu);
* jibgħat **cmd 2** (waqqaf dirett) fuq shutdown nadif, kif l-app tħalli s-sessjoni.

Il-kamera xorta tipparkja fuq it-timer tagħha **Auto Power Off** meta l-ebda sessjoni ma tkun qed taħdem -
issettja dan għal *Never* fuq l-apparat jekk ir-ras trid tibqa' barra.

## Mexxi l-mock camera (l-ebda ħardwer)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Mexxi l-kamera virtwali (l-ebda ħardwer)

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

Il-filtru jaqra r-ring (`LunaBridgeFrames`) u jirrepeti l-aktar frame ġdida f'
25 fps; mingħajr produttur għaddej iwassal l-iswed minflok ma jwaqqaf il-graph.
Kuntratt bejn iż-żewġ naħat: `[0..4096) header + slots × (stride × height × 3/2)`
bytes, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` u l-
struct `RingHeader` fil-filtru għandhom jibqgħu sinkronizzati.

**Matriċi tal-konsumaturi (dak li tassew jara l-apparat):** ffmpeg/DirectShow ✅ ivverifikat.
Konsumaturi biss Media Foundation (Chrome, Windows 11 Camera) ma jarawx filtru
biss DirectShow — għal dan hemm it-triq tal-kamera virtwali MF.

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

## Krediti

Għarfien tal-protokoll u referenzi pubbliċi:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — codec BLE/TCP, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — manwal tal-protokoll, dokumentazzjoni tal-live-view u tal-media (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — IDs tal-kmandi mkejla u captures.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — schema protobuf tal-komunità.

## Appoġġ

LunaBridge hija b'xejn u se tibqa' b'xejn. Jekk ifaddletlek telefon fil-loop, tista'
tixtrili kafè — dan huwa dak li jżomm il-ħidma tal-protokoll għaddejja:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Liċenza

Apache-2.0 — ara [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
