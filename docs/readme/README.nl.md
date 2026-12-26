# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [**Nederlands**](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Kies uit zes ingebouwde looks of importeer een .cube-bestand. Stel de sterkte in (0–100 %) en pas de look toe op de virtuele camera en NDI.

**Je Insta360 Luna Ultra als een gewone Windows-camera — via Wi-Fi, zonder capture-kaart, zonder HDMI, geen
telefoon ertussen.** Beeld *en* bediening tegelijk op de pc, in de software die je al
gebruikt: gimbal, zoom met objectiefkeuze, belichting, witbalans, opname, deep tracking, live-voorbeeld.

> Onafhankelijk project. Niet verbonden met, goedgekeurd door of ondersteund door Insta360
> (Arashi Vision Inc.). "Insta360" en "Luna" zijn handelsmerken van Arashi Vision Inc.,
> hier alleen ter identificatie gebruikt. Er wordt geen Insta360 SDK gebruikt.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge op Windows" width="640">
</p>

## Wat het je oplevert

**Je camera in elke app die je al gebruikt.** Het livebeeld gaat naar buiten als een virtuele camera
(Media Foundation en DirectShow) en als NDI-bron — Teams, Zoom, OBS, de Windows-app Camera,
Chrome/Edge, vMix. Geen capture-kaart, geen HDMI, geen telefoon.

**Volledige bediening vanaf het bureau.** Gimbal (pannen/kantelen), een zoombalk met objectiefkeuze (groothoek 1–15×, tele
4.5–22.5×), een televenster, belichting en witbalans, opname start/stop en deep tracking — vanuit
de client, niet vanuit de telefoonapp van de camera.

**Vaste posities met één druk.** Zes presets per camera (pannen, kantelen, zoomstap en objectief in één) op
`Ctrl+1` … `Ctrl+6`, plus een lokaal HTTP-endpoint dat Stream Deck of Bitfocus Companion kan aansturen.

**De opname loopt op de camera, niet op de pc.** Start en stop vanuit de client; het bestand komt op
de eigen kaart van de camera met de daar geconfigureerde instellingen, en het livebeeld blijft doorlopen
(gemeten: ongewijzigd ~30 fps).

**De laatste seconden gaan niet verloren.** **Replay opslaan** (`Ctrl+Shift+R`) schrijft de laatste seconden uit
het geheugen naar de schijf — zonder de camera aan te raken en zonder de opname te onderbreken.

**Tracking die je kunt verifiëren — en een plek die de camera zelf vasthoudt.** Start/stop gedraagt zich als het indrukken
van de joystickknop, en het voorbeeld in de app tekent de tracking-rechthoek in rood. Tijdens deep tracking wordt de
gevolgde persoon op een van de **negen vaste posities** van de Insta360-app gezet — of op elke plek
die je instelt **in beeldverhoudingen** (`±0.45`) — en de **camera houdt die daar met zijn eigen regel-
lus**. **Pendelbeweging** pant vloeiend tussen twee opgeslagen posities; een handmatige beweging of het inschakelen van tracking
pauzeert haar, dezelfde knop hervat.

**Accu, kaart en temperatuur in één oogopslag.** De statusregel toont wat de camera werkelijk
meldde — lading, netstroom, vrije ruimte, resterende opnameduur, sensortemperatuur — of "nog geen melding
van de camera" in plaats van een verzonnen 0 %, en wordt oranje onder 15 % accu, bij een bijna volle
kaart of een hete sensor.

**Clips van de kaart zonder die eruit te halen.** De clipbrowser (**Opnamen…**) toont de video's op de
geheugenkaart van de camera — datum, lengte, grootte — en downloadt ze via de eigen Wi-Fi-bestands-
dienst van de camera. Er wordt niets op de kaart aangeraakt: geen verwijderen, geen overschrijven.

**Een scherper beeld waar jij het bepaalt.** Lanczos-opschaling, GPU-decodering, verscherping en denoise
schakel je in als profiel per camera (Services & verbinding → Beeldkwaliteit). De camera stuurt 720p via
Wi-Fi; het één keer goed opschalen voordat de app het ziet, ziet er beter uit en kost minder CPU.

**Drie oppervlakken — één voor elke taak.** *Assistent* zet de drie dingen die je werkelijk doet vooraan
(opnemen, de laatste seconden opslaan, de kop richten) en klapt al het andere onder *Meer*; *Cockpit* is
het volledige bord met tabbladen voor camera, beeld, diagnose en log; *Studio* houdt de bediening links
en een groot voorbeeld rechts. De **kleurenwereld** (Zoals Windows, Licht, Donker) wordt onthouden, donkere
titelbalken inbegrepen.

**Het draait onbeheerd.** De service verbindt bij het starten met de opgeslagen Wi-Fi van de camera en herhaalt de verbinding één
keer per minuut zolang er geen beeld binnenkomt; als frames minutenlang stilstaan, bouwt ze de sessie opnieuw op, en een geparkeerde
kop wordt automatisch gewekt.

**Twee camera's, twee adapters, twee bronnen.** Elke Luna Ultra krijgt zijn eigen Wi-Fi-adapter en zijn eigen
service — twee virtuele camera's en twee NDI-bronnen, onafhankelijk vastgelegd. Twee hoeken zonder
switcher en zonder tweede pc.

**Gratis en open.** Apache-2.0, geen Insta360 SDK, geen account, geen telemetrie. Windows 10 2004+ of
Windows 11, 64-bit, **geen .NET-installatie** — het pakket brengt zijn eigen runtime mee. De **Help** in de app
werkt zonder internet (je zit tenslotte op de Wi-Fi van de camera), en **Logs exporteren (ZIP)** verzamelt
alles wat een supportverzoek nodig heeft in één bestand.

## Waarom het de moeite waard is om te steunen

De Luna Ultra is een prima camera die anders alleen met de telefoonapp van Insta360 praat — dit project
geeft hem aan de pc. Alles hier is op echte hardware gemeten in plaats van geraden: de stream werd
uit elkaar gehaald, de commando's werden op de camera getest, en de cijfers in deze README zijn wat er
terugkwam (zie [Status](#status)). Het is een eenpersoonsproject, er zit geen leverancier achter, en het blijft
met opzet onafhankelijk.

Als het je een capture-kaart, een tweede persoon bij de kop of een verpeste take bespaart, kun je iets
terugdoen:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — de homepage-link van deze repo.
- **Geef het een ster en vertel het door.** Voor een tool als deze is een ster de reclame.
- **Meld wat er kapotgaat, en hoe jouw opstelling draait.** Een log-ZIP en een beschrijving verslaan een gok — meldingen
  van andere hardware zijn de enige manier waarop de cijfers hier eerlijk blijven.

Alles technisch — installatie, protocol, architectuur, metingen — staat hieronder.


## Downloaden en installeren

Windows 10 2004+ of Windows 11, 64-bit. **Geen .NET-installatie nodig** — het pakket
brengt zijn eigen runtime mee.

1. Download `LunaBridge-<version>-win-x64.zip` van de
   [nieuwste release](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Pak het uit in een blijvende map en voer **`Install.cmd`** uit (één UAC-vraag).
3. Verbind met het Wi-Fi-AP van de camera (`Luna Ultra … OSC`) en start **LunaBridge Client** — of druk op
   **Wi-Fi verbinden** in de client. Is de camera al een opgeslagen Wi-Fi-profiel, dan
   verbindt de service er vanzelf mee zodra ze start en schrijft het resultaat naar het log.

> **Belangrijk: één Wi-Fi-verbinding per camera.** LunaBridge bindt aan **één** Wi-Fi-adapter
> (`--if-index`) en houdt de verbinding met het access point van de camera permanent in stand. Gebruik daarvoor
> een **tweede** adapter (een USB Wi-Fi-stick) en laat die met rust voor de camera. Wie
> de camera via de enige Wi-Fi-adapter van de pc koppelt, verliest het internet van die adapter: Windows
> kan niet tegelijkertijd in je thuis-/kantoornetwerk en het cameranetwerk op dezelfde adapter zitten.
> Zie [Twee camera's, twee adapters](#two-cameras-two-adapters).

Kies de camera in je app:

| Consument | Apparaat |
| --- | --- |
| Teams, Camera-app, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, oudere Win32-apps | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` voor camera 2 (NDI; vereist de gratis NDI-runtime, zie [NDI-uitvoer](#ndi-output)) |

In de client: **Logs exporteren (ZIP)** verzamelt het GUI-logboek, de instellingen, de status van beide
camera's, adapter-/netwerkgegevens en de servicelogs in één bestand voor supportverzoeken.
**Bij het opstarten naar updates zoeken** (plus *Nu controleren*) haalt nieuwe releases van GitHub op, en
**Verwijderen** verwijdert de service en de virtuele camera weer. De optie
**Kop live bewegen terwijl de schuifregelaar wordt vastgehouden** laat de gimbal de schuifregelaar direct volgen —
zonder deze optie beweegt de kop pas als je loslaat.

**Goed om te weten:** de service verbindt bij het starten zelf met het opgeslagen Wi-Fi-profiel van de camera en
herhaalt de verbinding één keer per minuut zolang er geen beeld binnenkomt — de camera mag dus lang na de pc worden aangezet.
**Wi-Fi verbinden** in de client doet hetzelfde op verzoek, en **Help** opent een gids in zes stappen in
de app; die werkt op de Wi-Fi van de camera, waar geen internet is.

De binaire bestanden zijn niet ondertekend, dus SmartScreen waarschuwt één keer — dat is te verwachten.
Stap-voor-stap instructies, diagnose en verwijderen: [installatiegids (Engels)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Volledige handleiding (van installatie tot verwijderen, elk venster en elke melding):
[**User Manual (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
beide worden meegeleverd in het release-archief en naast de client in `help\`.

Het release-archief zelf opnieuw bouwen:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Twee camera's, twee adapters

Elke Luna Ultra krijgt **zijn eigen Wi-Fi-adapter** en **zijn eigen service**. Beide camera's antwoorden op
`192.168.42.1` — het enige dat ze onderscheidt is de adapter (`ifIndex`) waaraan de service is
gebonden.

1. Verbind met de eerste camera via de eerste adapter, voer `Install.cmd` uit (camera 1 → virtuele camera
   `LunaBridge Virtual Camera`).
2. Verbind met de tweede camera via de tweede adapter en voer dan
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **verhoogd** uit
   (camera 2 → `LunaBridge 2 Virtual Camera`).
3. Kies in de LunaBridge-client de camera bovenaan: de regel **Wi-Fi-adapter** toont in welk
   netwerk *die* camera zit (`WLAN 4 (ifIndex 46)`), zodat twee camera's niet verwisseld kunnen worden.

Als twee camera's één adapter delen, mislukt het koppelen of valt de videoverbinding weg — elke camera heeft zijn
eigen verbinding nodig.

## NDI-uitvoer

Elke service meldt zijn beeld ook als **NDI-bron** aan op het netwerk — geen extra software, geen
tweede stream van de camera:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

De prefix van de computernaam komt van de NDI-runtime, niet van LunaBridge. Vereist de gratis NDI-
runtime (NDI 5 of 6, van ndi.video) op de machine waarop de service loopt; zonder deze blijft de service
ongewijzigd werken en leest de regel **NDI:** in de client `runtime not found` — een knop **NDI-runtime downloaden**
naast die regel opent de officiële pagina. Zonder aangesloten ontvanger
kopieert de service geen frame en verzendt niets — de ring wordt pas gelezen zodra een ontvanger verbinding maakt.
`--no-ndi` schakelt de uitvoer uit, `--ndi-name` hernoemt die (installer: `-NoNdi`, `-NdiName`). Details:
handleiding sectie 17. NDI-ontvangers moeten op het normale LAN/WLAN zoeken — niet binnen het eigen
geïsoleerde AP-subnet `192.168.42.0/24` van de camera.

## Beeldkwaliteit (opschaling, GPU-decodering, verscherping)

Ontwerp, metingen en wat is weggelaten: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

De camera stuurt 720p via Wi-Fi; de service decodeert HEVC en schrijft NV12-frames naar de gedeelde
ring die de virtuele camera en NDI lezen. **Hoe** dat gebeurt, is een instelling van de service, niet een
vast codepad:

| Service-schakelaar | Waarden | Standaard |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= oud gedrag) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | gepubliceerde geometrie (ring, virtuele camera, NDI) | `1280` / `720` |

**Praktische opmerking over `--hwdec cuda`:** bij hardwaredecodering worden de gedecodeerde frames vanuit
VRAM teruggekopieerd naar het systeemgeheugen (`hwdownload`) voordat ze de gedeelde ring `LunaBridgeFrames` en NDI bereiken. Op een
zwakke iGPU betekent dit dat bij twee camera's die `--hwdec` draaien deze terugleesactie twee keer over dezelfde PCIe-bus loopt — voor
720p30 kan zuivere CPU-decodering (`off`) een lagere busbelasting en stabielere framerates geven dan `--hwdec`.

Alles gebeurt in het ffmpeg-kindproces (de `-vf`-keten en de hwaccel-opties). Geen nieuwe
native afhankelijkheid, geen GPU-geheugen in de ring: ffmpeg schrijft nog steeds precies één NV12-frame van
de doelgrootte naar `pipe:1`.

**De standaardwaarden reproduceren het oude gedrag byte voor byte.** Een unit-test vergelijkt de volledige
argumentenlijst van `VideoPipelineOptions.Default` met de eerder vast gecodeerde, zodat "niets
geselecteerd" het beeld niet stilletjes kan veranderen.

### Wat het oplevert (gemeten op de dev-machine, HEVC 720p → 1080p, CPU-tijd per frame)

| Pad | CPU/frame |
|---|---|
| passthrough 720p (geen opschaling) | ~1.2 ms |
| CPU `scale` bilinear *(het oude pad)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| NVDEC-decodering + `scale_cuda` | 0.53 ms |
| software-decodering + CPU lanczos | 8.5 ms |

Twee eerlijke opmerkingen. Opschaling verzint geen detail — de bron blijft 720p, en de winst is *één* goede
opschalingsstap met Lanczos in plaats van een tweede, goedkope binnen Teams of OBS, plus CAS-verscherping
tegen de zachtheid die Wi-Fi-compressie achterlaat. En 1440p/2160p-uitvoer maakt het beeld
groter, niet beter.

### Het omschakelen

* **In de client:** *Services & verbinding → Beeldkwaliteit van de service*, kies een profiel, **Toepassen**. De knop
  roept `Set-LunaBridgeQuality.ps1` aan, dat alleen de kwaliteitsvlaggen in de
  serviceregistratie herschrijft (`sc.exe config`) en de service opnieuw start. De registratie van de
  virtuele camera wordt nooit aangeraakt — het opnieuw aanmaken zou dubbele vermeldingen in Teams en Zoom achterlaten. De statuskaart
  toont onder **Beeldkwaliteit:** wat de service meldt; een service die te oud is om het veld te kennen,
  meldt niets en de app zegt dat in plaats van te gokken.
* **In een terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` verwijdert alle vlaggen, `-DryRun` print alleen, `-NoRestart` schrijft zonder opnieuw op te starten.
* **Bij installatie of update:** `Install-LunaBridge.ps1` accepteert dezelfde schakelaars (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); een
  update zonder deze behoudt wat de service al had.

Windows vraagt om rechten (UAC) voor de profielwijziging, omdat de serviceregistratie in
`HKLM\SYSTEM\CurrentControlSet\Services` staat. Het profiel staat daar ook, dus het overleeft updates en
verdwijnt samen met de service bij het verwijderen.

### Waarom de virtuele camera meebeweegt

`--width/--height` was vroeger een valstrik: ring en DirectShow-filter waren vast gecodeerd op 1280x720, dus een
grotere ring betekende dat elk frame als een verschoven slice werd gelezen (diagonale trapjes, spookbeelden, chroma
in het luma-vlak = grijs). Zowel het DirectShow-filter als de Media Foundation-bron nemen nu de
geometrie over uit de **ring-header** en melden precies wat de service produceert, met terugval
op 1280x720 zolang er geen ring loopt.

## Waarom dit mogelijk is

De camera spreekt zijn eigen Bluetooth- en Wi-Fi-protocol. Wat dit project bouwt is de
**Windows-kant**: een achtergrondservice die de cameroverbinding bezit en een virtueel-camera-
apparaat dat die verbruikt.

## Architectuur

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

* **Controller service** — de producent. Bezit de radiolink, doet de UCD2-
  handshake, demultiplext type-1 mediaframes, decodeert, schrijft frames naar een gedeelde
  ring buffer.
* **Virtueel-camerafilter** — een dunne DirectShow-bronfilter die met
  `regsvr32` wordt geregistreerd. Hij loopt in het proces van de verbruikende app en leest frames uit
  de ring buffer. Dit is hetzelfde model dat OBS Virtual Camera gebruikt, en daarom
  verschijnt de camera in elke DirectShow-consument.
* **Videopijplijn** — de decodeerstap is een ffmpeg-kindproces, geconfigureerd door
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). De vlaggen zijn service-instellingen
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); de standaardwaarden zijn de
  eerdere vast gecodeerde pijplijn, geverifieerd door een unit-test. De client schakelt ze om in
  *Services & verbinding → Beeldkwaliteit van de service* via `Set-LunaBridgeQuality.ps1`.

**Netwerken:** een **toegewijde tweede Wi-Fi-adapter** verbindt met het camera-AP en
draagt een `192.168.42.0/24`-route, zodat de hoofdadapter internet/LAN behoudt.

## Status

| Fase | Bereik | Status |
| --- | --- | --- |
| 0 | UCD2-codec, checksum, mock-cameraserver, protocoltests | ✅ gedaan |
| 1 | BLE-bootstrap (wekken, P-256/AES-GCM-handshake, Wi-Fi-inloggegevens) | ✅ geverifieerd (echte camera) |
| 2 | Wi-Fi-verbinding op 2e adapter + TCP-sessie | ✅ geverifieerd (echte camera) |
| 3 | Live starten, HEVC-demux, verifiëren tegen de echte camera | ✅ geverifieerd (echte camera) |
| 4 | Decoderen naar frames, gedeelde-geheugenring | ✅ geverifieerd (echte camera, 720p30) |
| 5 | DirectShow-filter voor virtuele camera | ✅ geverifieerd (echte camera, ffmpeg-capture) |
| 6 | Service-verpakking, config, besturingskanaal | ✅ Windows-service geïnstalleerd, live 720p30 |
| 7 | GUI-herwerking, auto-live bij verbinden, gimbal-schuifregelaars, installer | ✅ gedaan (pakket 0.1.0 uitgebracht) |
| 8 | Tweede camera (één service per adapter), log-export (ZIP), auto-update, verwijderen vanuit de GUI, live-schuifregelaar | ✅ gedaan (pakket 1.1.0) |
| 9 | Automatische Wi-Fi-verbinding bij servicestart, Wi-Fi-opnieuw-verbinden-knop, help in de app, handleidingen als PDF in het archief | ✅ gedaan (1.1.5) |
| 10 | De Wi-Fi-verbinding elke minuut herhalen zolang er geen beeld binnenkomt (camera mag later worden aangezet) | ✅ gedaan (1.1.6) |
| 11 | Beeldcorruptie vanuit de virtuele camera: de service schaalt naar de ringgrootte, het filter controleert de ring-header en geeft zwart terug in plaats van een verschoven beeld | ✅ gedaan (1.1.7) |
| 12 | Een vastloper herstelt zichzelf: minutenlang geen frames, de service bouwt de sessie zelf opnieuw op | ✅ gedaan (1.1.8) |
| 13 | Installer: `-WlanSsid` met spaties breekt camera 1 niet meer, en `--if-index` overleeft de serviceregistratie | ✅ gedaan (1.1.9) |
| 14 | Beeldverhouding-behoudend schalen naar de ring (zwarte balken in plaats van een uitgerekt beeld) | ✅ gedaan (1.1.10) |
| 15 | BLE-koppeling voltooit in plaats van af te breken met `fout` | ✅ gedaan (1.1.11) |
| 16 | Adapterbinding overleeft een herstart (interface-GUID in plaats van het adapternummer) | ✅ gedaan (1.1.12) |
| 17 | Zoombalk en objectiefkeuze (groothoek 1–15×, tele 4.5–22.5×), televenster | ✅ gedaan (1.1.13) |
| 18 | Camerabediening vanaf de pc: opname, deep tracking, live-voorbeeld in de app, en de bestandsnaam van een opname | ✅ gedaan (1.1.14) |
| 19 | Virtuele camera overleeft een servicerestart (de verouderde ring wordt vervangen in plaats van dat het apparaat doodgaat) | ✅ gedaan (1.1.15) |
| 20 | NDI-uitvoer: elke service meldt zijn beeld als zijn eigen NDI-bron (OBS/DistroAV, vMix) | ✅ gedaan (1.1.15) |
| 21 | Beeldkwaliteit op de service: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometrie uit de ring-header, profielen in de client | ✅ gedaan (1.2.3) |
| 22 | Studiobediening: zes PTZ-presets (client, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, opname- en NDI-tallyframes | ✅ gedaan (1.2.4) |
| 23 | Hardwaretelemetrie: accu, netstroom, kaartruimte, resterende opnameduur en temperatuur in de statusregel en in `/api/status` | ✅ gedaan (1.2.4) |
| 24 | Adapterbinding, tweede ronde: de link her-resolve't de interface-GUID vóór **elke** verbindingspoging (gemeten 2026-12-05: dezelfde dongle verschoof van ifIndex 19 naar 20, link dood tot de service opnieuw startte); een `--if-index` zonder Wi-Fi-adapter wordt geweigerd in plaats van te sterven met "An invalid argument" | ✅ gedaan (1.2.4) |
| 25 | Profielbinding in de installatiewizard: **Profiel uitsluitend aan deze adapter binden** schrijft het Wi-Fi-profiel van de camera uitsluitend naar de geselecteerde adapter (`interface=`, `user=all`, `autoSwitch=false`) en wist het van elke andere draadloze adapter (gemeten 2026-12-05: de internetadapter heeft daarna geen Luna-profiel, beide streams weer op 30 fps) | ✅ gedaan (1.2.4) |
| 26 | Virtuele Wi-Fi Direct-adapters worden niet meer aangeboden in de adapterlijst (ze melden zich als draadloos maar kunnen nooit een profiel dragen), en profielbinding ruimt op ten opzichte van de **geselecteerde** adapter in plaats van de opgeslagen GUID — anders behield de eerder gebonden adapter het cameraprofiel | ✅ gedaan (1.2.4) |
| 27 | De geometrieschakelaars werken met hun eigen **Geometrie toepassen**-knop (vroeger schreven ze niets tot op Toepassen van het kwaliteitsblok werd gedrukt, wat las als "geen functie"), en een benoemd presetslot sluit de client niet meer (een `{}` in een formaatpatroon gaf een fout tijdens het tekenen) | ✅ gedaan (1.2.5) |
| 28 | Clipbrowser: de knop **Opnamen…** toont de video's op de geheugenkaart van de camera (`GET_FILE_LIST` cmd 13 via de **lopende** servicesessie, `.mp4` + `.lrv` samengevoegd tot één opname), haalt de grootte op via een range-header (`HEAD` antwoordt `405`), downloadt één na één via de bestandsdienst van de camera en laat een afgebroken bestand als `.part` achter in plaats van een half MP4 als compleet te presenteren (gemeten 2026-12-06: 53.4 MB byte-exact, `cmd 38` bleef stil → datum uit de bestandsnaam) | ✅ gedaan (1.2.6) |
| 29 | Pendelbeweging en tracking-offset: vloeiende beweging tussen twee presetslots (stappen van 100 ms op basis van de werkelijk verstreken tijd, een geforceerde pauze wordt genegeerd, de pendelbeweging houdt stil bij elke handmatige beweging en wanneer tracking wordt ingeschakeld) plus een compositie-offset in **beeldverhoudingen** (±0.45) tijdens deep tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` in `/api/status`) | 🟡 pendelbeweging gemeten tegen de camera (2026-12-06: de kop beweegt gelijkmatig 0 ↔ 47° in ~9 s = 6°/s, 3 s stilstand aan elk uiteinde, één cyclus 22 s, `/api/patrol/start` en `/stop` beide `200`) — de tracking-offset werd **herwerkt in 1.2.8**: de plek wordt niet langer gevolgd door een client-side hoeklus (die schokte) maar op de camera zelf ingesteld (`cmd 244 SET_PRESET_COMPOSITION`, een punt voor het **midden** van de persoon plus de marker van de app `0.0591 × 0.1051`), die het dan met zijn eigen lus vasthoudt; negen vaste posities zoals de app, vrije schuifregelaars in beeldverhoudingen; op het toestel gemeten 2026-12-07 (doel `0.267/0.447` → centrum van het onderwerp `0.295/0.454`, bovenste rij tegen de beeldrand geklemd voor een lang persoon) (1.2.8) |
| 30 | Instant replay op de pc: de laatste seconden zitten in het geheugen van de service en worden op één druk op de knop als clip naar de schijf geschreven (`--replay-seconds`, knop **Replay opslaan** of `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` in `/api/status`); remux naar MP4/hvc1 zonder opnieuw te coderen | ✅ tegen de camera getriggerd (2026-12-06, `--replay-seconds 15`): de clip bevat 14.95 s / 448 frames en decodeert zonder fouten (hvc1, 1280×720, 29.97 fps); daarbij kwam een fout in de bufferlogica aan het licht die nu is verholpen — `Take()` begon bij het nieuwste keyframe in plaats van het oudste binnen het venster, zodat de clip slechts 0.0 s / 1.3 s bevatte (1.2.8) |

| 31 | Interface: drie oppervlakken (**Assistent** — drie grote knoppen vooraan, de rest onder *Meer* —, **Cockpit** — het volledige bord met tabbladen camera/beeld/diagnose/log —, **Studio** — bediening links, groot voorbeeld rechts), een **kleurenwereld** (systeem/licht/donker, donkere titelbalken, toegepast vóór het eerste venster) en **Resetten naar de standaardwaarden** in elk instellingenvenster (alleen de velden van dat venster, de cameroverbinding blijft behouden, pas geschreven bij *Opslaan*) | ✅ gedaan (1.2.8) |
| 32 | Koppeling en WLAN-binding: na het koppelen wordt het Windows WLAN-profiel van de camera aan **precies één** adapter gebonden en van elke andere verwijderd; een vreemd cameraprofiel op de doeladapter wordt gemeld in plaats van stil gebruikt (beide camera's zijn `192.168.42.1`, alleen de adapter onderscheidt ze); succes wordt bepaald door het profielarchief opnieuw te lezen, omdat netsh "geslaagd" meldt zelfs wanneer er niets is opgeslagen. Twee interfacefouten mee verholpen: het wisselen van camera her-bindt het voorbeeld (voorheen bleef de vorige camera in het gedeelde beeld tekenen terwijl de nieuwe nog geen status had — het beeld van camera 2 in het profiel van camera 1 terwijl zijn service uit stond), en **Logs exporteren** staat nu ook in de voettekst naast *Nu controleren* en *Verwijderen* (bereikbaar in alle drie de oppervlakken) | ✅ gedaan (1.2.9) |

Fases 0–5 zijn geverifieerd tegen een echte Luna Ultra: BLE-bootstrap en Wi-Fi-verbinding op
de echte hardware, dan live HEVC-demux, decoderen (720p30) naar de
gedeelde ring en een ffmpeg-capture van de DirectShow-virtuele camera.

**Meerdere camera's werken:** elk met zijn eigen service op zijn eigen adapter — zie
[Twee camera's, twee adapters](#two-cameras-two-adapters); ontwerp in
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Wanneer het beeld scheef of kleurloos aankomt

Diagonale trapjes, meermaals verschoven spookbeelden, grijs met een kleurzweem: dit is geen OBS-
formaatprobleem, en de eigenschappendialoog van de camera kan het niet oplossen. De oorzaak is een **geometriemismatch
tussen de ring en wie die leest**: een lezer die een andere grootte (of rij-stride) aanneemt dan de ring
werkelijk schrijft, leest elk frame als een verkeerde slice.

Sinds de opschalingscorrectie:

- ffmpeg schaalt de stream **beeldverhouding-behoudend** naar de ringgrootte
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), zodat het beeld
  correct blijft, ook wanneer de camera iets anders levert. Een stream die niet 16:9 is krijgt **zwarte balken**
  erbij; tot 1.1.8 werd die in plaats daarvan uitgerekt (vervormd beeld, gemeld 1 dec 2026). Scherpte
  volgt de streamgrootte; de service logt een `Hinweis` met beide groottes en de balkrichting de eerste
  keer dat ze verschillen.
- Het filter leest de ring-header en meldt sinds 1.2.1 **precies de grootte die de ring schrijft**
  (met terugval op 1280×720 zolang er geen ring loopt). Als de header toch niet overeenkomt met wat het filter
  aanbiedt, geeft het **zwart** terug en logt de reden in plaats van een verschoven beeld te tonen. Een grootte die
  via `--width/--height` is gewijzigd, werkt dus zonder de camera opnieuw te installeren.

Controle op de machine van de tester:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Twee `lunabridge-service.exe`-processen (één in sessie 0 als de service, één met de hand gestart in
sessie 1) schrijven naar dezelfde ring en produceren gescheurde frames met verschoven banden — dat is geen
geometrieprobleem maar dubbele werking.

## Bouwen & testen

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Sessiehygiëne (waarom de gimbal wakker blijft)

De kop parkeert — wijst naar beneden, vlak/grijs beeld — zodra niets hem vasthoudt: dat is
de stand-bystand van de camera, en op de huidige firmware ontvouwt een kale start-live hem niet
meer. Dus de service

* stuurt **cmd 118 `{1:5}`** vóór elke start-live (opnieuw na elke herverbinding), en
  stuurt nooit **118 `{1:1}`**, het "opvouwen voor album"-signaal van de app;
* detecteert de geparkeerde toestand zelf uit de gedecodeerde frames: `ParkedFrameDetector` houdt
  de luma-spreiding in het oog en wekt na ~50 vlakke frames de kop opnieuw en herstart live
  (beperkt tot één poging per 15 s; `--no-rewake` schakelt dit uit);
* stuurt **cmd 2** (stop live) bij een nette afsluiting, zoals de app een sessie verlaat.

De camera parkeert nog steeds op zijn eigen **Auto Power Off**-timer zodra er geen sessie loopt —
stel die op het toestel in op *Nooit* als de kop uit moet blijven.

## De mock-camera draaien (geen hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## De virtuele camera draaien (geen hardware)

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

Het filter leest de ring (`LunaBridgeFrames`) en herhaalt het nieuwste frame op
25 fps; zonder draaiende producent levert het zwart in plaats van de graaf te laten vastlopen.
Contract tussen beide kanten: `[0..4096) header + slots × (stride × height × 3/2)`
bytes, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` en de
`RingHeader`-struct in het filter moeten in sync blijven.

**Consumentenmatrix (wat het apparaat werkelijk ziet):** ffmpeg/DirectShow ✅ geverifieerd.
Consumenten die alleen Media Foundation gebruiken (Chrome, Windows 11 Camera) zien een
filter met alleen DirectShow niet — daarvoor is het MF-virtuele-camerapad bedoeld.

## Indeling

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

Protocolkennis en openbare referenties:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP-codec, P-256 + AES-GCM-handshake (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protocolhandboek, live-view- en mediadocumentatie (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — gemeten commando-ID's en captures.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — community-protobufschema.

## Ondersteuning

LunaBridge is gratis en blijft gratis. Als het je een telefoon in de keten heeft bespaard, kun je
me trakteren op een koffie — dat houdt het protocolwerk gaande:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licentie

Apache-2.0 — zie [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
