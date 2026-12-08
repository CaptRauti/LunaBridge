# LunaBridge — Installeren op een Windows-pc

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [**Nederlands**](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge maakt van de **Insta360 Luna Ultra** een normale Windows-camera. De pc
haalt de livestream via Wi-Fi van de camera, decodeert die op de gpu en
publiceert die op **twee** plaatsen:

| Camerapad | Naam in toepassingen | bedoeld voor |
|---|---|---|
| **Media Foundation** (moderne virtuele camera) | `LunaBridge (Windows Virtual Camera)` | Teams, Camera-app, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, oudere Win32-toepassingen |

Beide tonen hetzelfde beeld. Kies degene die jouw toepassing aanbiedt.

---

## 1. Vereisten

* Windows 10 **2004 of nieuwer** (build 19041) of Windows 11 — oudere builds hebben geen
  virtuele Media Foundation-camera
* 64-bits pc, ~1 GB vrij op C:
* Beheerdersrechten **alleen voor de installatie** (Windows-service + COM-registratie)
* Camera ingeschakeld, pc verbonden met de **eigen Wi-Fi** van de camera (`Luna Ultra … OSC`)
* Geen .NET nodig — de toepassingen leveren hun eigen runtime mee

> **Windows waarschuwt bij het starten:** de bestanden zijn niet ondertekend (geen
> code-signingcertificaat). SmartScreen meldt een „onbekende uitgever” — „Meer info” →
> „Toch uitvoeren”. Dit is te verwachten.

## 2. Installatie

1. Pak de ZIP uit in een **blijvende** map, bijv. `C:\Temp\LunaBridge-<Version>`
   (direct vanuit de ZIP installeren werkt, maar dan wijst de verwijderinformatie
   naar de tijdelijke map).
2. Dubbelklik op **`Install.cmd`** → bevestig de UAC-vraag.
3. Wacht tot het klaar is (`=== installation succeeded ===`). Het logboek wordt
   naar `C:\ProgramData\LunaBridge\install.log` geschreven.

Wat de installer doet:

| Stap | Doel |
|---|---|
| Kopiëren | `C:\ProgramData\LunaBridge` (`app\` service, `client\` UI, `bin\ffmpeg.exe`, filter, MF DLL) |
| Registreren | Media Foundation-camera + DirectShow-filter, computerbreed in `HKLM\SOFTWARE\Classes\CLSID` |
| Service | Windows-service `LunaBridge`, automatisch starten, opnieuw starten bij crash, log `service.log` |
| Snelkoppelingen | Startmenu + bureaublad → `LunaBridge-Client` |
| Vermelding | „Apps en onderdelen”, verwijderbaar via de Windows-instellingen |

Camera-IP anders dan `192.168.42.1`? Dan in een opdrachtprompt:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Alle meldingen volgen de weergavetaal van Windows. Forceer die met
`-Language de` of `-Language en`. Hetzelfde geldt voor de controle:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Beeldkwaliteit (optioneel)

Standaard levert de service **720p zonder filters** — precies het beeld dat je hiervoor had. Wil
je meer, dan kun je dat bij de installatie meegeven (dit stelt alleen de kwaliteitsvlaggen van de service in):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Schakelaars: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. Een **update zonder deze schakelaars behoudt de bestaande instelling.** Die later
wijzigen kan altijd in de client via **Services & verbinding → Beeldkwaliteit van de service** (hetzelfde
`Set-LunaBridgeQuality.ps1`-script, één UAC-vraag, de service wordt opnieuw gestart). Details: handleiding §18.

### Tweede camera (optioneel)

Elke camera heeft **een eigen Wi-Fi-adapter** nodig — Windows kan niet tegelijk in je thuis-/kantoornetwerk
en in het cameranetwerk op dezelfde adapter zitten. Wie de camera via de
enige Wi-Fi-adapter van de pc koppelt, verliest de internetverbinding van die adapter.

1. Verbind de tweede Wi-Fi-adapter met het netwerk van de tweede camera (`Luna Ultra … OSC`).
2. Voer **`Zweite-Kamera.cmd`** uit deze map uit (één UAC-vraag). Het vraagt om de adapterindex
   — Enter neemt 46. De client toont de index in de regel **Wi-Fi-adapter**, of voer
   `netsh interface ipv4 show interfaces` uit.
3. Camera 2 verschijnt als **`LunaBridge 2 Virtual Camera`** (DirectShow) resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Kies de camera bovenaan de client —
   de regel **Wi-Fi-adapter** toont dan het netwerk van *die* camera (`WLAN 4 (ifIndex 46)`).

Ook in de client: **Help** (korte handleiding in de app plus de PDF's uit het pakket — werkt
zonder internet, dus ook in de camera-Wi-Fi), **Logs exporteren (ZIP)** voor supportgevallen (log,
instellingen, status van beide camera's, adapter-/netwerkgegevens, servicelogs), **Bij het opstarten naar updates zoeken**
met *Nu controleren*, en **Verwijderen** voor de service en de virtuele camera.

## 3. De camera verbinden

1. Zet de camera aan (zijn OSC-Wi-Fi start pas dan). Verbind de pc **eenmalig handmatig** met de Wi-Fi
   `Luna Ultra … OSC` — dan maakt Windows het profiel aan, en alleen een
   bestaand profiel kan later door de service worden gebruikt.
2. Start **`LunaBridge-Client`** (snelkoppeling op het bureaublad). **De service verbindt bij
   het opstarten zelf met de opgeslagen camera-Wi-Fi** en schrijft de uitkomst naar het log, bijv.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Als het
   mislukt, bevat het log een waarschuwing met een begrijpelijke hint, bijv.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` of
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (servicemeldingen zijn Duits).
3. Als de verbinding **later wegvalt**, druk op **`Wi-Fi verbinden`** in de client — zonder de Windows-Wi-Fi-
   instellingen. Dit vereist nog steeds een netwerk dat **eenmalig handmatig is gekoppeld**. Je hoeft echter
   niets in te drukken: **zolang er geen beeld binnenkomt, herhaalt de service de verbinding elke
   minuut** (schakel dit uit met `--wlan-retry-sec 0`). Je kunt de camera dus later aanzetten — de
   service haalt die zelf op en logt
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. De regels bovenaan tonen de status: **Service**, **Besturingskanaal**, **Beeld** (fps, frames),
   **Kophoek**, **Wi-Fi-adapter** (`WLAN 4 (ifIndex 46)`) en **Camera**. Daarnaast de
   knoppen **Verbinden**, **Service starten/stoppen**, **Beeld opnieuw starten/stoppen**, de schuifregelaars van de camerakop en
   **Help** (korte handleiding in de app, plus de PDF's uit dit pakket).

## 4. De camera in een toepassing selecteren

* **Teams / Camera-app / browser:** camera `LunaBridge (Windows Virtual Camera)`
* **OBS:** bron „Video Capture Device” → `LunaBridge Virtual Camera`

Standaardwaarden (aanpasbaar in het DirectShow-eigenschappendixlog): helderheid 116,
contrast 128, verzadiging 128. De waarden staan in
`C:\ProgramData\LunaBridge\procamp.txt` en overleven herstarts.

In **OBS** is er ook „Configure Video” met formaat/snelheid — overbodig voor
LunaBridge: de onderhandeling levert altijd NV12 op cameragrootte (dus de vervolgkeuzelijsten voor formaat en snelheid
tonen 0 vermeldingen). Het beeld komt binnen zoals geconfigureerd.

## 5. Controleren en diagnostiek

```bat
Diagnose.cmd        :: statusrapport, vereist geen beheerdersrechten, wijzigt niets
```

Toont de status van de service, registraties, bestanden en de laatste regels van het servicelog.
Voor de volledige controle van de payload inclusief SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Nuttige plekken wanneer iets misgaat:

* `C:\ProgramData\LunaBridge\install.log` — wat de installer heeft gedaan
* `C:\ProgramData\LunaBridge\service.log` — status, verbindingspogingen, fouten
* Event Viewer → Windows Logs → System → bron `Service Control Manager`

**Camera verschijnt niet?** Start de service opnieuw
(`Restart-Service LunaBridge` in een beheerdersopdrachtprompt) en start de
toepassing opnieuw. Teams/Chrome houden de virtuele camera soms vergrendeld na het afsluiten.

## 6. Verwijderen

`Uninstall.cmd` (bevestig beheerder) of Windows Instellingen → Apps → „LunaBridge”.
Verwijdert de service, beide registraties en de snelkoppelingen.

```bat
Uninstall.cmd purge      :: ook logs en instellingen verwijderen
```

Logs, `procamp.txt` en instellingen blijven standaard staan — handig als je alleen opnieuw
wilt installeren.

## 7. Bekende beperkingen van deze versie

* Geen code-signing → SmartScreen-waarschuwing voor de installer, en toepassingen vermelden
  de camera onder een onbekende fabrikant.
* **Stream en camera-display tegelijk preview** is nog een open projectdoel
  (de Android-app van de camera kan beide); in de Wi-Fi-modus streamt LunaBridge
  alleen.
* Alleen 64-bits Windows; de virtuele camera vereist Windows 10 2004+.
* **Beeldkwaliteit** wordt gelezen wanneer de **service start**: die wijzigen kost een herstart van de service
  (een paar seconden zonder beeld). De upscaling-/gpu-cijfers zijn ffmpeg-metingen van de
  kandidaat-pipelines, niet gemeten door de ring; `vulkan` is geïmplementeerd maar ongemeten op een
  NVIDIA-machine.
* Één pc per camerasessie: terwijl LunaBridge draait, mag de telefoon-app niet
  tegelijk streamen.
