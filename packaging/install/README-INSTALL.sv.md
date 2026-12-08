# LunaBridge — Installera på en Windows-dator

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [**Svenska**](README-INSTALL.sv.md)

LunaBridge gör en **Insta360 Luna Ultra** till en vanlig Windows-kamera. Datorn
hämtar livebilden från kameran över Wi-Fi, avkodar den på GPU:n och
publicerar den på **två** ställen:

| Kameraväg | Namn i program | avsett för |
|---|---|---|
| **Media Foundation** (modern virtuell kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, Kamera-appen, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, äldre Win32-program |

Båda visar samma bild. Välj den som ditt program erbjuder.

---

## 1. Systemkrav

* Windows 10 **2004 eller senare** (build 19041) eller Windows 11 — äldre buildar har ingen
  virtuell Media Foundation-kamera
* 64-bitars dator, ca 1 GB ledigt på C:\
* Administratörsrättigheter **endast för installationen** (Windows-tjänst + COM-registrering)
* Kameran påslagen, datorn ansluten till kamerans **eget Wi-Fi** (`Luna Ultra … OSC`)
* Ingen .NET behövs — programmen har sin egen runtime med sig

> **Windows varnar vid start:** filerna är inte signerade (inget kodsignerings-
> certifikat). SmartScreen rapporterar "okänd utgivare" — "Mer information" →
> "Kör ändå". Detta är förväntat.

## 2. Installation

1. Packa upp ZIP-filen i en **permanent** mapp, t.ex. `C:\Temp\LunaBridge-<Version>`
   (att installera direkt från ZIP-filen fungerar, men då pekar avinstallationsinformationen
   in i temp-mappen).
2. Dubbelklicka på **`Install.cmd`** → bekräfta UAC-frågan.
3. Vänta tills den är klar (`=== installation succeeded ===`). Loggen skrivs
   till `C:\ProgramData\LunaBridge\install.log`.

Vad installationsprogrammet gör:

| Steg | Mål |
|---|---|
| Kopiera | `C:\ProgramData\LunaBridge` (`app\` tjänsten, `client\` gränssnittet, `bin\ffmpeg.exe`, filter, MF-DLL) |
| Registrera | Media Foundation-kamera + DirectShow-filter, för hela datorn i `HKLM\SOFTWARE\Classes\CLSID` |
| Tjänst | Windows-tjänsten `LunaBridge`, autostart, startar om vid krash, logg `service.log` |
| Genvägar | Startmenyn + skrivbordet → `LunaBridge-Client` |
| Post | "Appar och funktioner", avinstallerbar från Windows-inställningarna |

Kamera-IP annat än `192.168.42.1`? Då i en kommandotolk:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Alla meddelanden följer Windows visningsspråk. Tvinga fram det med
`-Language de` eller `-Language en`. Samma sak gäller kontrollen:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Bildkvalitet (valfritt)

Som standard levererar tjänsten **720p utan filter** — exakt den bild du hade tidigare. Om
du vill ha mer kan du ange det vid installationen (detta ställer bara in tjänstens kvalitetsflaggor):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Växlar: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. En **uppdatering utan dessa växlar behåller den befintliga inställningen.** Att ändra den
senare fungerar när som helst i klienten via **Tjänster & anslutning → Tjänstens bildkvalitet** (samma
`Set-LunaBridgeQuality.ps1`-skript, en UAC-fråga, tjänsten startar om). Detaljer: handboken §18.

### Andra kameran (valfritt)

Varje kamera behöver **sin egen Wi-Fi-adapter** — Windows kan inte vara i hem-/kontorsnätverket
och kameranätverket på samma adapter samtidigt. Den som parar ihop kameran över datorns
enda Wi-Fi-adapter förlorar den adapterns internet.

1. Anslut den andra Wi-Fi-adaptern till den andra kamerans nätverk (`Luna Ultra … OSC`).
2. Kör **`Zweite-Kamera.cmd`** från den här mappen (en UAC-fråga). Den frågar efter adapterindex
   — Enter tar 46. Klienten visar indexet i raden **Wi-Fi-adapter**, eller kör
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 visas som **`LunaBridge 2 Virtual Camera`** (DirectShow) resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Välj kameran högst upp i klienten —
   raden **Wi-Fi-adapter** visar då *den* kamerans nätverk (`WLAN 4 (ifIndex 46)`).

Dessutom i klienten: **Hjälp** (snabbguide i appen plus PDF-filerna från paketet — fungerar
utan internet, dvs. även i kamera-Wi-Fi), **Exportera loggar (ZIP)** för supportärenden (logg,
inställningar, status för båda kamerorna, adapter-/nätverksfakta, tjänsteloggar), **Sök efter uppdateringar vid
start** med *Kontrollera nu*, och **Avinstallera** för tjänsten och den virtuella kameran.

## 3. Ansluta kameran

1. Sätt på kameran (dess OSC-Wi-Fi startar först då). Anslut datorn till Wi-Fi-nätet
   `Luna Ultra … OSC` **manuellt en gång** — det är då Windows skapar profilen, och bara en
   befintlig profil kan användas av tjänsten senare.
2. Starta **`LunaBridge-Client`** (skrivbordsgenväg). **Tjänsten ansluter själv till det sparade kamera-Wi-Fi:t vid
   start** och skriver resultatet till loggen, t.ex.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Om det
   misslyckas bär loggen en varning med en tydlig antydan, t.ex.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` eller
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (tjänstemeddelanden är på tyska).
3. Om länken **tappas senare**, tryck **`Anslut Wi-Fi`** i klienten — utan Windows Wi-Fi-
   inställningar. Detta kräver fortfarande ett nätverk som **parats manuellt en gång**. Du behöver dock
   inte trycka på något: **så länge ingen bild kommer in upprepar tjänsten anslutningen var
   minut** (stäng av med `--wlan-retry-sec 0`). Så du kan sätta på kameran senare —
   tjänsten hämtar den själv och loggar
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Raderna högst upp visar statusen: **Tjänst**, **Styrkanal**, **Video** (fps, bildrutor),
   **Huvudvinkel**, **Wi-Fi-adapter** (`WLAN 4 (ifIndex 46)`) och **Kamera**. Bredvid dem
   knapparna **Anslut**, **Starta/stoppa tjänst**, **Starta om/stoppa video**, kamerahuvudets reglage och
   **Hjälp** (snabbguide i appen, plus PDF-filerna från detta paket).

## 4. Välja kameran i ett program

* **Teams / Kamera-appen / webbläsare:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** källa "Video Capture Device" → `LunaBridge Virtual Camera`

Standardvärden (justerbara i DirectShow-egenskapsdialogen): ljusstyrka 116,
kontrast 128, mättnad 128. Värdena finns i
`C:\ProgramData\LunaBridge\procamp.txt` och överlever omstarter.

I **OBS** finns också "Configure Video" med format/hastighet — onödigt för
LunaBridge: förhandlingen ger alltid NV12 i kamerans storlek (så format- och hastighets-
rullistorna visar 0 poster). Bilden kommer in enligt konfigurationen.

## 5. Kontroll och diagnostik

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Visar tjänstens status, registreringar, filer och de sista raderna i tjänsteloggen.
För den fullständiga nyttokontrollen inklusive SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Användbara platser när något är fel:

* `C:\ProgramData\LunaBridge\install.log` — vad installationsprogrammet gjorde
* `C:\ProgramData\LunaBridge\service.log` — status, anslutningsförsök, fel
* Loggboken → Windows-loggar → System → källa `Service Control Manager`

**Kameran visas inte?** Starta om tjänsten
(`Restart-Service LunaBridge` i en kommandotolk som administratör) och starta om
programmet. Teams/Chrome håller ibland den virtuella kameran låst efter avslut.

## 6. Avinstallera

`Uninstall.cmd` (bekräfta administratör) eller Windows-inställningar → Appar → "LunaBridge".
Tar bort tjänsten, båda registreringarna och genvägarna.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Loggar, `procamp.txt` och inställningar finns kvar som standard — praktiskt om du bara vill
installera om.

## 7. Kända begränsningar i den här versionen

* Ingen kodsignering → SmartScreen-varning för installationsprogrammet, och program listar
  kameran under en okänd tillverkare.
* **Strömma och förhandsvisa kameradisplayen samtidigt** är fortfarande ett öppet
  projektmål (kamerans Android-app klarar båda); i Wi-Fi-läget strömmar LunaBridge
  bara.
* Endast 64-bitars Windows; den virtuella kameran kräver Windows 10 2004+.
* **Bildkvalitet** läses när **tjänsten startar**: att ändra den kostar en omstart av tjänsten
  (några sekunder utan bild). Upscalings-/GPU-siffrorna är ffmpeg-mätningar av de
  möjliga pipelines som testats, inte uppmätta genom ringen; `vulkan` är implementerat men omätt på en
  NVIDIA-dator.
* En dator per kamerasession: medan LunaBridge kör bör telefonappen inte
  strömma samtidigt.