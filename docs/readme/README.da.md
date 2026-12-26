# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [**Dansk**](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Vælg mellem seks indbyggede looks, eller importér en .cube-fil. Justér styrken (0–100 %) for det virtuelle kamera og NDI.

**Din Insta360 Luna Ultra som et almindeligt Windows-kamera — over Wi-Fi, intet capture-kort, ingen
HDMI, ingen telefon i kredsen.** Billede *og* styring samtidig på pc'en, i den software du allerede
bruger: gimbal, zoom med valg af objektiv, eksponering, hvidbalance, optagelse, deep tracking, live-forhåndsvisning.

> Uafhængigt projekt. Ikke tilknyttet Insta360 (Arashi Vision Inc.), hverken
> støttet eller anbefalet af dem. »Insta360« og »Luna« er varemærker tilhørende Arashi
> Vision Inc. og nævnes her udelukkende til identifikation. Der bruges ingen Insta360-SDK.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge på Windows" width="640">
</p>

## Hvad du får

**Dit kamera i enhver app, du allerede bruger.** Det levende billede sendes ud som et virtuelt kamera
(Media Foundation og DirectShow) og som en NDI-kilde — Teams, Zoom, OBS, Windows Kamera-appen,
Chrome/Edge, vMix. Intet capture-kort, ingen HDMI, ingen telefon.

**Fuld kontrol fra skrivebordet.** Gimbal (panorering/hældning), en zoomlinje med valg af objektiv
(vidvinkel 1–15×, tele 4.5–22.5×), et tele-vindue, eksponering og hvidbalance, start/stop af optagelse
og deep tracking — fra klienten, ikke fra kameraets telefon-app.

**Faste positioner på ét tryk.** Seks presets pr. kamera (panorering, hældning, zoomtrin og objektiv i
én) på `Ctrl+1` … `Ctrl+6`, plus et lokalt HTTP-endpoint, som et Stream Deck eller Bitfocus Companion kan styre.

**Optagelsen kører på kameraet, ikke på pc'en.** Start/stop fra klienten; filen lander
på kameraets eget kort med de indstillinger, der er sat der, og det levende billede fortsætter
(målt: uændret ~30 fps).

**De sidste sekunder er ikke tabt.** **Gem replay** (`Ctrl+Skift+R`) skriver de sidste
sekunder fra hukommelsen til disken — uden at røre kameraet og uden at afbryde optagelsen.

**Tracking, du kan efterprøve — og et sted, kameraet selv fastholder.** Start/stop virker
som et tryk på joystick-knappen, og forhåndsvisningen i appen tegner tracking-rammen som en
rød ramme. Under deep tracking sættes den fulgte person på en af de **ni faste
positioner** i Insta360-appen — eller på et vilkårligt sted, du indstiller **i billedandele**
(`±0.45`) — og **kameraet fastholder dem der med sin egen reguleringssløjfe**. **Pendulkørslen**
kører blødt mellem to gemte positioner; et indgreb på hovedet eller aktivering af tracking standser den, den samme knap fortsætter.

**Batteri, kort og temperatur med ét blik.** Statuslinjen viser, hvad kameraet virkelig har meldt
— ladning, netstrøm, ledig plads, resterende optagelsetid, sensortemperatur — eller »endnu
ingen melding fra kameraet« i stedet for opdigtede 0 %, og bliver orange, når batteriet falder under 15 %,
kortet er næsten fuldt, eller sensoren er varm.

**Klip fra kortet uden at tage det ud.** Klipbrowseren (**Optagelser…**) viser
videoerne på hukommelseskortet — dato, længde, størrelse — og henter dem over kameraets
egen Wi-Fi-filtjeneste. Der ændres intet på kortet: ingen sletning, ingen overskrivning.

**Et skarpere billede, hvor du bestemmer det.** Lanczos-skalering, GPU-dekodning, skarphed og
støjreduktion kan slås til pr. kamera som en profil (Tjenester & forbindelse → Billedkvalitet).
Kameraet leverer 720p over Wi-Fi; ét ordentligt skalerinstrin, før billedet når appen, ser bedre ud og bruger mindre CPU.

**Tre layouts — ét til hver opgave.** *Assistent* stiller de tre ting forrest, man faktisk gør
(optage, sikre de sidste sekunder, rette hovedet) og folder alt andet ind under *Mere*; *Cockpit* er
hele tavlen med faner til kamera, billede, diagnostik og log; *Studio* lader styringen være til venstre
og en stor forhåndsvisning til højre. **Farveverdenen** (Følg Windows, Lys, Mørk) huskes, inkl.
mørk titellinje.

**Det kører uden opsyn.** Tjenesten opretter selv forbindelse til kameraets gemte Wi-Fi
ved start og gentager forsøget én gang i minuttet, så længe der ikke kommer et billede; kommer der
i minutter ikke billeder, genopbygger den selv sessionen, og et parkeret hoved vækkes automatisk.

**To kameraer, to adaptere, to kilder.** Enhver Luna Ultra får sin egen Wi-Fi-adapter og
sin egen tjeneste — to virtuelle kameraer og to NDI-kilder, uafhængigt optaget. To
perspektiver uden switcher og uden en ekstra pc.

**Frit og åbent.** Apache-2.0, ingen Insta360-SDK, ingen konto, ingen telemetri. Windows 10 2004+
eller Windows 11, 64-bit, **ingen .NET nødvendig** — pakken har sin runtime med. **Hjælpen**
i appen virker uden internet (du er jo på kameraets Wi-Fi), og
**Eksportér logs (ZIP)** samler alt, hvad en supportanmodning har brug for, i én fil.

## Hvorfor det er værd at støtte

Luna Ultra er et fint kamera, der ellers kun taler med Insta360s telefon-app — dette
projekt bringer det til pc'en. Alt her er målt på rigtig hardware i stedet for gættet: strømmen
blev skilt ad, kommandoerne blev efterprøvet på kameraet, og tallene i denne README er det,
der kom tilbage (se [Status](#status)). Det er et enmandsprojekt, der står ingen producent
bag det, og uafhængigheden er med vilje.

Hvis det sparer dig for et capture-kort, en ekstra person ved hovedet eller et ødelagt optag,
kan du give noget tilbage:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — linket til dette repos forside.
- **Giv en stjerne og fortæl det videre.** For et værktøj som dette er en stjerne annoncen.
- **Rapportér, hvad der går i stykker, og hvordan dit setup kører.** En log-ZIP og en beskrivelse er mere værd
  end et gæt — rapporter fra anden hardware er den eneste måde, tallene her forbliver ærlige.

Alt teknisk — installation, protokol, arkitektur, målinger — står nedenfor.


## Download og installation

Windows 10 2004+ eller Windows 11, 64-bit. **Ingen .NET nødvendig** — pakken
har sin runtime med.

1. Hent `LunaBridge-<version>-win-x64.zip` fra den
   [nyeste udgivelse](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Udpak den i en permanent mappe, og start **`Install.cmd`** (én UAC-meddelelse).
3. Forbind pc'en til kameraets Wi-Fi (`Luna Ultra … OSC`) og start **LunaBridge-klienten** — eller
   tryk på **Forbind Wi-Fi** der. Er kameraet allerede en gemt Wi-Fi-profil, opretter tjenesten selv
   forbindelse ved start og skriver resultatet til loggen.

> **Vigtigt: én separat Wi-Fi-forbindelse pr. kamera.** LunaBridge binder sig til **én**
> Wi-Fi-adapter (`--if-index`) og holder dens forbindelse til kameraets access point permanent.
> Brug en **anden** adapter (USB Wi-Fi-stick) til det, og lad den udelukkende arbejde for
> kameraet. Den, der bruger pc'ens eneste Wi-Fi-adapter til parringen, mister dens
> internetforbindelse: Windows kan ikke være i hjemme-/kontornetværket og i kameraets netværk på
> samme adapter samtidig. Se [To kameraer, to adaptere](#two-cameras-two-adapters).

Vælg derefter kameraet i programmerne:

| Forbruger | Enhed |
| --- | --- |
| Teams, Kamera-app, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, ældre Win32-programmer | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `COMPUTERNAME (LunaBridge)` — ved kamera 2 `COMPUTERNAME (LunaBridge 2)` (NDI; forudsætningen er den gratis NDI-runtime, se [NDI-udgang](#ndi-output)) |

I klienten: **Eksportér logs (ZIP)** samler GUI-log, indstillinger, status for begge
kameraer, adapter-/netværksoplysninger og tjenesteloggene i én fil til supportanmodninger.
**Søg efter opdateringer ved start** (med *Tjek nu*) henter nye versioner fra GitHub, og
**Afinstallér** fjerner tjenesten og det virtuelle kamera igen. Indstillingen
**Bevæg hovedet live, mens skyderen holdes** lader gimbalen følge skyderen direkte —
uden den kører den først til positionen, når du slipper.

**Godt at vide:** Tjenesten opretter selv forbindelse til kameraets gemte Wi-Fi-profil ved
start og gentager forbindelsen hvert minut, så længe der ikke kommer et billede — kameraet kan altså tændes senere.
**Forbind Wi-Fi** i klienten gør det samme på et tryk, og **Hjælp** åbner en kort
vejledning i seks trin direkte i appen; den virker også på kameraets Wi-Fi, hvor der ikke er internet.

Filerne er ikke signerede, så SmartScreen advarer én gang — det er forventet.
Trin-for-trin-vejledning, diagnostik og afinstallation: [installationsvejledning (engelsk)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Fuld betjeningsvejledning (fra installation til afinstallation, hvert vindue, hver meddelelse):
[**User Manual (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
begge ligger også i udgivelsesarkivet og ved siden af klienten i `help\`.

Sådan bygger du udgivelsesarkivet selv:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## To kameraer, to adaptere

Enhver Luna Ultra får **sin egen Wi-Fi-adapter** og **sin egen tjeneste**. Begge
kameraer er tilgængelige i netværket på `192.168.42.1` — de kan kun skelnes via den
adapter (`ifIndex`), som tjenesten er bundet til.

1. Forbind den første adapter med det første kamera, kør `Install.cmd` (kamera 1 →
   virtuelt kamera `LunaBridge Virtual Camera`).
2. Forbind den anden adapter med det andet kamera, start derefter
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **med forhøjede rettigheder**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. Vælg kameraet øverst i LunaBridge-klienten: rækken **Wi-Fi-adapter** viser, på hvilket
   netværk *dette* kamera sidder (`WLAN 4 (ifIndex 46)`), så to kameraer ikke forveksles.

Deler to kameraer én adapter, mislykkes parringen, eller videoforbindelsen
falder ud — hvert kamera har brug for sin egen forbindelse.

## NDI-udgang

Hver tjeneste melder desuden sit billede som en **NDI-kilde** i netværket — uden ekstra software og
uden en anden strøm fra kameraet:

    COMPUTERNAME (LunaBridge)      kamera 1
    COMPUTERNAME (LunaBridge 2)    kamera 2

Navnet før parentesen er Windows-computernavnet; det kommer fra NDI-runtime'en, ikke fra
LunaBridge. Forudsætningen er den gratis NDI-runtime (NDI 5 eller 6, fra ndi.video) på den
maskine, hvor tjenesten kører; mangler den, kører tjenesten uændret videre, og rækken
**NDI:** i klienten melder `runtime not found` — ved siden af åbner en knap
**Hent NDI-runtime** den officielle side. Uden modtager kopierer tjenesten ikke
et eneste billede og sender intet — ringen læses først, når en modtager opretter forbindelse.
`--no-ndi` slår udgangen fra, `--ndi-name` omdøber den (installationsprogram: `-NoNdi`, `-NdiName`).
Detaljer: vejledningens afsnit 17. NDI-modtagere skal søge i det normale LAN/WLAN — ikke i kameraets isolerede AP-subnet `192.168.42.0/24`.

## Billedkvalitet (opskalering, GPU-dekodning, skarphed)

Design, målinger og hvad der bevidst ikke blev bygget: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kameraet leverer 720p over Wi-Fi; tjenesten dekoder HEVC og skriver NV12-billeder ind i den
fælles ring, som det virtuelle kamera og NDI læser fra. **Hvordan** det sker, er en
indstilling i tjenesten og ikke en hårdkodet vej:

| Tjenestens indstilling | Værdier | Standard |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= hidtidig adfærd) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | angivet geometri (ring, virtuelt kamera, NDI) | `1280` / `720` |

**Praktisk bemærkning om `--hwdec cuda`:** ved hardware-dekodning kopieres de dekodede billeder før
den delte hukommelsesring `LunaBridgeFrames` og NDI tilbage fra VRAM til system-RAM
(`hwdownload`). På en svag iGPU skal denne GPU-readback ved to kameraer, der kører `--hwdec`, køre dobbelt over samme
PCIe-strekning — for 720p30 kan ren CPU-dekodning (`off`) derfor give lavere busbelastning og mere stabile framerates end `--hwdec`.

Alt sker i ffmpeg-underprocessen (`-vf`-kæden og hwaccel-indstillingerne). Ingen ny native
afhængighed, ingen GPU-hukommelse i ringen: ffmpeg skriver fortsat præcis et NV12-billede i
målstørrelsen til `pipe:1`.

**Standardindstillingerne giver tegn for tegn den hidtidige adfærd.** En unit-test sammenligner den
komplette argumentliste for `VideoPipelineOptions.Default` med den tidligere hårdkodede, så
»intet valgt« ikke i stilhed kan ændre billedet.

### Hvad det giver (målt på udviklingsmaskinen, HEVC 720p → 1080p, CPU-tid pr. billede)

| Vej | CPU/billede |
|---|---|
| Gennemløb 720p (uden skalering) | ~1.2 ms |
| CPU `scale` bilinear *(den gamle vej)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| NVDEC-dekodning + `scale_cuda` | 0.53 ms |
| Software-dekodning + CPU-Lanczos | 8.5 ms |

To ærlige bemærkninger. Opskalering opfinder ingen detaljer — kilden forbliver 720p, og
gevinsten er *ét* godt skalerinstrin med Lanczos i stedet for et andet, billigt i Teams eller
OBS, plus CAS-skarphed mod den blødhed, som Wi-Fi-komprimeringen efterlader. Og 1440p/2160p
gør billedet større, ikke bedre.

### Sådan ændrer du det

* **I appen:** **Tjenester & forbindelse → Tjenestens billedkvalitet**, vælg en profil, **Anvend**. Knappen
  kalder `Set-LunaBridgeQuality.ps1`; scriptet skriver kun kvalitetsflagene i
  tjenesteregistreringen (`sc.exe config`) og genstarter tjenesten. Registreringen af
  det virtuelle kamera forbliver urørt — en genskabelse ville efterlade dobbeltposter i Teams og
  Zoom. Statuskortet viser under **Billedkvalitet:** det, tjenesten melder; en for gammel
  tjeneste kender ikke feltet, melder intet, og appen siger det i stedet for at gætte.
* **I terminalen:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` fjerner alle flag, `-DryRun` udskriver kun, `-NoRestart` skriver uden genstart.
* **Ved installation og opdatering:** `Install-LunaBridge.ps1` tager de samme kontakter (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); en
  opdatering uden disse kontakter beholder det, tjenesten allerede havde.

Windows beder om rettigheder (UAC) for profilen, fordi tjenesteregistreringen ligger i
`HKLM\SYSTEM\CurrentControlSet\Services`. Der ligger også profilen — den overlever opdateringer
og forsvinder ved afinstallation sammen med tjenesten.

### Hvorfor det virtuelle kamera følger med

`--width/--height` var tidligere en fælde: ring og DirectShow-filter var hardkodede til 1280x720,
så en større ring betød, at hvert billede blev læst som et forskudt udsnit
(diagonale trappetrin, spøgelsesbilleder, chroma i luma-planet = gråtoner). Både
DirectShow-filteret og Media Foundation-kilden læser nu geometrien fra
**ring-headeren** og melder præcis det, tjenesten producerer — med tilbagefald til 1280x720, så længe der ikke kører nogen ring.

## Hvorfor det overhovedet kan lade sig gøre

Kameraet taler sin egen Bluetooth- og Wi-Fi-protokol. Det, dette projekt bygger,
er **Windows-siden**: en baggrundstjeneste, der holder kamerabindingen, og en
enhed til det virtuelle kamera, der konsumerer den.

## Arkitektur

```
[Luna Ultra] --BLE (BE80/81/82)--> [Controllertjeneste]   væk / par / dekrypter Wi-Fi-legitimationsoplysninger
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Controllertjeneste]  TCP 6666: UCD2-handshake + live
                                          |
                                UCD2-demux -> HEVC Annex-B Access Units
                                          |
                                Dekod (ffmpeg-underproces: CPU eller NVDEC) -> NV12-billeder,
                                valgfri Lanczos-skalering + CAS-skarphed (se "Billedkvalitet")
                                          |
                                Delt-hukommelses-ringbuffer  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow-filter-DLL]  læser frames, stiller et optageenhed til rådighed
```

* **Controllertjeneste** — producenten. Holder radioforbindelsen, udfører UCD2-
  handshaket, demuxer type-1-medieframes, dekoder og skriver frames ind i en delt
  ringbuffer. Kører som Windows-tjeneste — kameraet står altså klar, før nogen applikation starter.
* **Filteret til det virtuelle kamera** — et slankt DirectShow-source-filter
  registreret med `regsvr32`. Det kører i den konsumerende applikations proces og
  læser frames fra ringbufferen. Det er den samme model, som OBS Virtual Camera
  bruger — derfor dukker kameraet op i enhver DirectShow-forbruger.
* **Videopipeline** — Dekodningen kører i en ffmpeg-underproces, konfigureret via
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Dens kontakter er indstillinger i
  tjenesten (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); standardværdierne
  giver præcis den hidtidige, hårdkodede vej — en unit-test kontrollerer det. Appen ændrer dem i
  *Tjenester & forbindelse → Tjenestens billedkvalitet* via `Set-LunaBridgeQuality.ps1`.

**Netværk:** En **anden, dedikeret Wi-Fi-adapter** opretter forbindelse til
kameraets AP og bærer ruten `192.168.42.0/24`, så hovedadapteren beholder internet og LAN.

## Status

| Fase | Omfang | Status |
| --- | --- | --- |
| 0 | UCD2-codec, kontrolsum, mock-kameraserver, protokoltests | ✅ færdig |
| 1 | BLE-bootstrap (væk, P-256/AES-GCM-handshake, Wi-Fi-legitimationer) | ✅ verificeret (rigtigt kamera) |
| 2 | Wi-Fi-forbindelse på 2. adapter + TCP-session | ✅ verificeret (rigtigt kamera) |
| 3 | Live-start, HEVC-demux, afstemning med det rigtige kamera | ✅ verificeret (rigtigt kamera) |
| 4 | Dekodning til frames, delt-hukommelses-ring | ✅ verificeret (rigtigt kamera, 720p30) |
| 5 | DirectShow-filter til det virtuelle kamera | ✅ verificeret (rigtigt kamera, ffmpeg-optagelse) |
| 6 | Tjenestepakning, konfiguration, styringskanal | ✅ installeret Windows-tjeneste, live 720p30 |
| 7 | GUI-omarbejdning, auto-live ved forbindelse, gimbal-skydere, installationsprogram | ✅ færdig (pakke 0.1.0 udgivet) |
| 8 | Andet kamera (egen tjeneste pr. adapter), logeksport (ZIP), auto-opdatering, afinstallation fra GUI'en, live-skyder | ✅ færdig (pakke 1.1.0) |
| 9 | Auto-Wi-Fi-forbindelse ved tjenestestart, WLAN-forbind-igen-knap, hjælp i appen, vejledninger som PDF i arkivet | ✅ færdig (1.1.5) |
| 10 | Gentag Wi-Fi-forbindelsen i drift hvert minut, så længe der ikke kommer et billede (kameraet kan tændes senere) | ✅ færdig (1.1.6) |
| 11 | Billedfejl fra det virtuelle kamera: tjenesten skalerer til ringstørrelsen, filteret kontrollerer ring-headeren og leverer sort i stedet for et forskudt billede | ✅ færdig (1.1.7) |
| 12 | Standsning helbreder sig selv: kommer der i minutter ingen frames, genopbygger tjenesten selv sessionen | ✅ færdig (1.1.8) |
| 13 | Installationsprogram: `-WlanSsid` med mellemrum tager ikke længere tjenesten fra kamera 1, og `--if-index` overlever tjenesteregistreringen | ✅ færdig (1.1.9) |
| 14 | Billedformatbevarende skalering ind i ringen (sorte bjælker i stedet for et strakt billede) | ✅ færdig (1.1.10) |
| 15 | BLE-parring gennemføres i stedet for at afbryde med `fejl` | ✅ færdig (1.1.11) |
| 16 | Adapterbinding overlever genstart (interface-GUID i stedet for adapternummer) | ✅ færdig (1.1.12) |
| 17 | Zoomlinje og valg af objektiv (vidvinkel 1–15×, tele 4.5–22.5×), tele-vindue | ✅ færdig (1.1.13) |
| 18 | Kamerastyring fra pc'en: optagelse, deep tracking, live-forhåndsvisning i appen og filnavnet på en optagelse | ✅ færdig (1.1.14) |
| 19 | Virtuelt kamera overlever tjenestegenstart (den fastlåste ring erstattes i stedet for at miste enheden) | ✅ færdig (1.1.15) |
| 20 | NDI-udgang: Hver tjeneste melder sit billede som sin egen NDI-kilde (OBS/DistroAV, vMix) | ✅ færdig (1.1.15) |
| 21 | Billedkvalitet på tjenesten: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometri fra ring-headeren, profiler i appen | ✅ færdig (1.2.3) |
| 22 | Studio-styring: seks PTZ-presets (app, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, optagelses- og NDI-tally-rammer | ✅ færdig (1.2.4) |
| 23 | Hardwaretelemetri: batteri, ladetilstand, SD-plads, resterende optagelsetid og temperatur i statuslinjen og i `/api/status` | ✅ færdig (1.2.4) |
| 24 | Adapterbinding, anden runde: linket opløser interface-GUID'en igen før **hvert** forbindelsesforsøg (målt 2026-12-05: den samme stick fra ifIndex 19 til 20, link dødt indtil tjenestegenstart), en `--if-index` uden Wi-Fi-adapter afvises i stedet for at dø med »et ugyldigt argument« | ✅ færdig (1.2.4) |
| 25 | Profilbinding i opsætningsassistenten: **Bind profilen udelukkende til denne adapter** skriver kameraets Wi-Fi-profil eksklusivt til den valgte adapter (`interface=`, `user=all`, `autoSwitch=false`) og rydder den fra alle andre trådløse adaptere (målt 2026-12-05: internetadapteren har derefter ingen Luna-profil, begge strømme igen 30 fps) | ✅ færdig (1.2.4) |
| 26 | Wi-Fi Direct-virtuelle adaptere står ikke længere i adaptervalget (de melder sig som trådløs, men kan ikke bære en profil), og profilbindingen rydder op relativt til den **valgte** adapter i stedet for den gemte GUID — ellers beholdt den sidst bundne adapter kameraprofilen | ✅ færdig (1.2.4) |
| 27 | Geometrikontakterne virker med deres egen knap **Anvend geometri** (før skrev de intet, indtil kvalitetsblokkens Anvend-knap blev trykket — det læstes som »ingen funktion«), og et navngivet preset-slot lukker ikke længere appen (et `{}` i formatmønstret kastede under tegningen) | ✅ færdig (1.2.5) |
| 28 | Klipbrowser: knappen **Optagelser…** viser videoerne på kameraets hukommelseskort (`GET_FILE_LIST` cmd 13 via den **kørende** tjenestesession, `.mp4` + `.lrv` slået sammen til én optagelse), henter størrelsen via et range-header (`HEAD` svarer `405`), downloader én efter én over kameraets filtjeneste og efterlader en afbrudt fil som `.part` i stedet for at udgive en halv MP4 som færdig (målt 06.12.2026: 53.4 MB byte-eksakt, `cmd 38` tav → dato fra filnavnet) | ✅ færdig (1.2.6) |
| 29 | Pendulkørsel og tracking-forskydning: blød kørsel mellem to preset-slots (100-ms-trin ud fra den faktiske tid, en tvungen pause kasseres, kørslen holder ved indgreb og når tracking slås til) og en kompositions-forskydning i **billedandele** (±0.45) under deep tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` i `/api/status`) | 🟡 pendulkørsel målt på enheden (06.12.2026: hovedet kører jævnt 0 ↔ 47° på ~9 s = 6°/s, 3 s hold i begge ender, cyklus 22 s, `/api/patrol/start` og `/stop` hver `200`) — tracking-forskydningen i 1.2.8 **nybygget**: stedet følges ikke længere af en vinkelsløjfe i klienten (det rystede), men angives til kameraet selv (`cmd 244 SET_PRESET_COMPOSITION`, et punkt for personens **midte** plus appens markør `0.0591 × 0.1051`), som holder det med sin egen reguleringssløjfe; ni faste positioner som i appen, frie skydere i billedandele; målt 07.12.2026 på enheden (mål `0.267/0.447` → boksens midte `0.295/0.454`, øverste række klemt ved billedkanten ved en høj person) (1.2.8) |
| 30 | Instant-replay på pc'en: de sidste sekunder ligger i tjenestens hukommelse og skrives til et klip ved tryk på en knap (`--replay-seconds`, knappen **Gem replay** eller `Ctrl+Skift+R`, `POST /api/replay/save`, `Replay` i `/api/status`); remux til MP4/hvc1 uden omkodning | ✅ udløst på enheden (06.12.2026, `--replay-seconds 15`): klippet har 14.95 s / 448 frames og afkodes fejlfrit (hvc1, 1280×720, 29.97 fps); derved blev en fejl i pufferlogikken fundet og rettet — `Take()` begyndte ved det nyeste keyframe i stedet for det ældste i vinduet, klippet indeholdt derfor kun 0.0 s / 1.3 s (1.2.8) |

| 31 | Oberflade: tre layouts (**Assistent** — tre store knapper forrest, resten under *Mere* —, **Cockpit** — hele tavlen med faner kamera/billede/diagnostik/log —, **Studio** — styring til venstre, stor forhåndsvisning til højre), en **farveverden** (Følg Windows/lys/mørk, mørk titellinje, anvendt før det første vindue) og **Gendan til standard** i hvert indstillingsvindue (kun felterne i dette vindue, parringen med kameraet bevares, der skrives først med *Gem*) | ✅ færdig (1.2.8) |
| 32 | Parring og WLAN-binding: efter parringen bindes kameraets Windows-WLAN-profil til **præcis én** adapter og fjernes fra alle andre; en fremmed kameraprofil på mål-adapteren meldes i stedet for at bruges i stilhed (begge kameraer er `192.168.42.1`, de skelnes kun via adapteren); succes afgøres ved at læse profillageret **igen**, fordi netsh også melder »succesfuld«, når intet blev gemt. Dertil blev to overfladefejl rettet: kameraskiftet binder forhåndsvisningen igen (før malede det forrige kamera videre ind i det fælles billede, så længe det nye ikke havde nogen status — billede fra kamera 2 i kamera 1's profil, mens dens tjeneste stod), og **Logs eksportéres** ligger nu også i underlinjen ved siden af *Tjek nu* og *Afinstallér* (tilgængelig i hver af de tre overflader) | ✅ færdig (1.2.9) |

Faserne 0–5 er verificeret mod en rigtig Luna Ultra: BLE-bootstrap og
Wi-Fi-forbindelse på den rigtige hardware, derefter live-HEVC-demux, decode
(720p30) ind i den delte ring og en ffmpeg-optagelse fra det virtuelle DirectShow-kamera.

**Flere kameraer kører:** hver med egen tjeneste på egen adapter — se
[To kameraer, to adaptere](#two-cameras-two-adapters); design i
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Når billedet ankommer forskudt eller farveløst

Diagonale trappetrin, spøgelsesbilleder forskudt flere gange, gråtoner med farvestik: det er ikke en
OBS-formatfejl, og i kameraets egenskaber kan der heller ikke indstilles noget for det —
årsagen er en **geometri-afvigelse mellem ringen og læseren**: den, der antager en anden størrelse
(eller linjelængde) end den, ringen faktisk skriver, læser hvert billede som et forkert udsnit.

Siden skalering-rettelsen:

- ffmpeg skalerer strømmen **billedformatbevarende** til ringstørrelsen
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`) — billedet forbliver
  korrekt, også når kameraet leverer noget andet. En strøm, der ikke er 16:9, får **sorte
  bjælker** indsat; indtil 1.1.8 blev den i stedet strakt (forvænget billede, rapporteret 01.12.2026).
  Skarpheden følger strømmens størrelse; tjenesten skriver ved første afvigelse et `Hinweis` med
  begge størrelser og bjælkeretningen i loggen.
- Filteret læser ring-headeren og melder siden 1.2.1 **præcis den størrelse, som ringen
  skriver** (tilbagefald 1280×720, så længe der ikke kører nogen ring). Passer headeren alligevel ikke til det,
  filteret tilbyder, leverer det **sort** og skriver årsagen i kameraloggen i stedet for at vise et
  forskudt billede. En størrelse ændret via `--width/--height` virker derfor uden geninstallation af kameraet.

Kontrollér hos testeren:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

To `lunabridge-service.exe`-processer (én i session 0 som tjeneste, én startet manuelt i session 1)
skriver ind i den samme ring og producerer flækkede frames med forskudte bånd — det er
ikke et geometri-problem, men dobbeltdrift.

## Byg og test

```bash
dotnet build
dotnet test          # 574 tests, inkl. rigtig HEVC-roundtrip verificeret med ffprobe
```

## Sessionshygiejne (hvorfor gimbalen forbliver vågen)

Hovedet parkerer — peger ned, fladt/gråt billede — så snart intet holder det.
Det er kameraets standby, og med aktuel firmware kører en bar
start-live det ikke længere ud. Derfor

* sender tjenesten **cmd 118 `{1:5}`** før hvert start-live (og igen efter hver
  reconnect) og sender **aldrig 118 `{1:1}`** — det er appens »fold til album«-signal;
* registrerer den selv parktilstanden ud fra de dekodede frames: `ParkedFrameDetector`
  overvåger luma-spredningen og vækker efter ~50 flade frames hovedet igen og
  genstarter live (droslet til ét forsøg pr. 15 s; `--no-rewake` slår det fra);
* sender den **cmd 2** (stop live) ved ren afslutning — sådan som appen forlader en session.

Kameraet parkerer alligevel via sin egen **Auto-Power-Off**-timer, så længe
ingen session kører — sæt den til *Aldrig*, hvis hovedet skal blive ude.

## Start mock-kameraet (uden hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# indfør en rigtig elementary stream og opdel den i access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Betjen det virtuelle kamera (uden hardware)

```bash
# 1. mock-kamera: loop HEVC-fixturen som UCD2-access-units
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. producent: kameralink -> HEVC-demux -> decode -> NV12-delt-hukommelses-ring
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. byg + registrér filteret (pr. bruger, ingen admin nødvendig)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <sti-til-ax-printet-af-build>

# 4. konsumér det
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Filteret læser ringen (`LunaBridgeFrames`) og gentager det nyeste frame med
25 fps; uden en kørende producent leverer det sort i stedet for at blokere grafen.
Kontrakt mellem de to sider: `[0..4096) header + slots × (stride × height × 3/2)`
bytes, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` og
`RingHeader`-strukturen i filteret skal forblive synkrone.

**Forbrugermatrix (hvem der virkelig ser enheden):** ffmpeg/DirectShow ✅ verificeret.
Rene Media Foundation-forbrugere (Chrome, Windows 11-kamera) ser ikke et
DirectShow-only-filter — det er Media Foundation-vejen til.

## Projektstruktur

```
src/LunaBridge.Core/      UCD2-codec, kontrolsum, protobuf, Annex-B, protokoltyper
src/LunaBridge.Mock/      falsk Luna Ultra server (UCD2 + mediestrøm)
src/LunaBridge.Mock.Cli/  kørbar mock
src/LunaBridge.Probe/     bring-up-CLI: undersøg et rigtigt kamera (TCP 6666, live-optagelse)
src/LunaBridge.Service/   Windows-tjeneste: kameralink, decode, frame-ring, styre-pipe
src/LunaBridge.Client/    WPF-styreflade (status, live, gimbal)
native/                   DirectShow-filter til det virtuelle kamera (C++) + Media Foundation-kilde
packaging/install/        installationsprogram, opdatering, Set-LunaBridgeQuality.ps1 (tjenestens billedkvalitet)
tests/LunaBridge.Core.Tests/
scripts/                  installations-/afinstallationshjælpere (tjenester, autostart)
```

## Anerkendelse

Protokolviden og offentlige kilder:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP-codec, P-256 + AES-GCM-handshake (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokolhåndbog, live-view- og mediedokumentation (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — målte kommandokoder og optagelser.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — fællesskabets protobuf-skema.

## Support

LunaBridge er gratis og forbliver gratis. Hvis det har sparet dig for en telefon i kæden,
kan du give mig en kaffe — det holder protokolarbejdet i gang:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licens

Apache-2.0 — se [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
