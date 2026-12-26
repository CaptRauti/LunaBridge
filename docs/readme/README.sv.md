# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [**Svenska**](README.sv.md)

**Studio 1.3.0** — Välj en av sex inbyggda bildstilar eller importera en .cube-fil. Ställ in styrkan (0–100 %) och använd bildstilen för den virtuella kameran och NDI-utgången.

**Din Insta360 Luna Ultra som en vanlig Windows-kamera — över Wi-Fi, inget capture-kort, ingen
HDMI, ingen telefon i kedjan.** Bild *och* kontroll på datorn samtidigt, i programvaran du redan
använder: gimbal, zoom med objektivval, exponering, vitbalans, inspelning, Deep Tracking,
liveförhandsvisning.

> Oberoende projekt. Inte associerat med, godkänt av eller stödt av Insta360
> (Arashi Vision Inc.). "Insta360" och "Luna" är varumärken som tillhör Arashi Vision Inc.,
> och används här endast för identifiering. Ingen Insta360 SDK används.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge på Windows" width="640">
</p>

## Det här ger det dig

**Din kamera i alla appar du redan använder.** Livebilden skickas ut som en virtuell kamera
(Media Foundation och DirectShow) och som en NDI-källa — Teams, Zoom, OBS, Windows kamera-appen,
Chrome/Edge, vMix. Inget capture-kort, ingen HDMI, ingen telefon.

**Full kontroll från skrivbordet.** Gimbal (panorering/lutning), en zoomreglage-rad med objektivval
(vidvinkel 1–15×, tele 4.5–22.5×), ett tele-fönster, exponering och vitbalans, start/stopp av
inspelning och Deep Tracking — från klienten, inte från kamerans telefonapp.

**Fasta positioner med ett tryck.** Sex förinställningar per kamera (panorering, lutning, zoomsteg
och objektiv i ett) på `Ctrl+1` … `Ctrl+6`, plus en lokal HTTP-endpoint som Stream Deck eller
Bitfocus Companion kan styra.

**Inspelningen sker i kameran, inte på datorn.** Start och stopp från klienten; filen hamnar på
kamerans eget kort med de inställningar som gjorts där, och livebilden fortsätter köra (uppmätt:
oförändrat ~30 fps).

**De sista sekunderna är inte borta.** **Spara repris** (`Ctrl+Shift+R`) skriver de sista sekunderna
från minnet till disken — utan att röra kameran och utan att avbryta inspelningen.

**Spårning du kan verifiera — och en plats kameran håller själv.** Start/stopp beter sig som ett
tryck på styrspakens knapp, och förhandsvisningen i appen ritar den spårade rutan i rött. Under
Deep Tracking sätts den följda personen på en av Insta360-appens **nio fasta positioner** — eller på
valfri plats du ställer in **i bildandelar** (`±0.45`) — och **kameran håller dem där med sin egen
reglerloop**. **Pendling** panorerar mjukt mellan två sparade positioner; en manuell rörelse eller
påslagning av tracking stoppar den, samma knapp fortsätter.

**Batteri, kort och temperatur i ett ögonkast.** Statusraden visar vad kameran faktiskt
rapporterade — laddning, nät, ledigt utrymme, återstående inspelningstid, sensortemperatur — eller
"ingen rapport från kameran ännu" i stället för ett påhittat 0 %, och blir orange under 15 % batteri,
på ett nästan fullt kort eller en varm sensor.

**Klipp från kortet utan att ta ut det.** Klippbläddraren (**Inspelningar…**) listar videorna på
kamerans minneskort — datum, längd, storlek — och laddar ner dem via kamerans egen Wi-Fi-filtjänst.
Inget på kortet rörs: ingen radering, ingen överskrivning.

**En skarpare bild där du bestämmer den.** Lanczos-uppskalning, GPU-avkodning, skärpa och
brusreducering slås på som en profil per kamera (Tjänster och anslutning → Bildkvalitet). Kameran
skickar 720p över Wi-Fi; att skala den en gång, ordentligt, innan appen ser den ser bättre ut och
kostar mindre CPU.

**Tre gränssnitt — ett för varje uppgift.** *Assistent* ställer de tre saker du faktiskt gör främst
(spela in, spara de sista sekunderna, rikta huvudet) och lägger allt annat under *Mer*; *Cockpit* är
hela panelen med flikar för kamera, bild, diagnostik och logg; *Studio* håller kontrollen till
vänster och en stor förhandsvisning till höger. **Färgschemat** (Följ Windows, Ljust, Mörkt) kommer
ihåg, inklusive mörka rubrikfält.

**Det kör utan övervakning.** Tjänsten ansluter till kamerans sparade Wi-Fi vid start och upprepar
anslutningen en gång i minuten så länge ingen bild kommer in; om bildrutor stannar i minuter bygger
den upp sessionen på nytt, och ett parkerat huvud väcks automatiskt.

**Två kameror, två adaptrar, två källor.** Varje Luna Ultra får sin egen Wi-Fi-adapter och sin egen
tjänst — två virtuella kameror och två NDI-källor, fångade oberoende av varandra. Två vinklar utan
växlare och utan en andra dator.

**Fritt och öppet.** Apache-2.0, ingen Insta360 SDK, inget konto, ingen telemetri. Windows 10 2004+
eller Windows 11, 64-bit, **ingen .NET-installation** — paketet har sin egen runtime. Den inbyggda
**Hjälpen** fungerar utan internet (du är ju på kamerans Wi-Fi), och **Exportera loggar (ZIP)**
samlar allt en supportförfrågan behöver i en fil.

## Varför det är värt att stötta

Luna Ultra är en fin kamera som annars bara talar med Insta360s telefonapp — det här projektet ger
den till datorn. Allt här är uppmätt på riktig hårdvara i stället för gissat: strömmen plockades
isär, kommandona testades på kameran, och siffrorna i den här README är vad som kom tillbaka (se
[Status](#status)). Det är ett enmansprojekt, det finns ingen tillverkare bakom, och det förblir
oberoende med avsikt.

Om det sparar dig ett capture-kort, en andra person vid huvudet eller en förstörd tagning, kan du ge
något tillbaka:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — länken på startsidan för detta repo.
- **Ge den en stjärna och berätta för andra.** För ett verktyg som det här är en stjärna annonsen.
- **Rapportera vad som går sönder och hur din rigg kör.** En logg-ZIP och en beskrivning slår en
  gissning — rapporter från annan hårdvara är det enda sättet siffrorna här förblir ärliga.

Allt tekniskt — installation, protokoll, arkitektur, mätningar — finns nedan.


## Ladda ner och installera

Windows 10 2004+ eller Windows 11, 64-bit. **Ingen .NET-installation behövs** — paketet
har sin egen runtime.

1. Ladda ner `LunaBridge-<version>-win-x64.zip` från den
   [senaste utgåvan](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Packa upp det i en permanent mapp och kör **`Install.cmd`** (en UAC-fråga).
3. Anslut till kamerans Wi-Fi-AP (`Luna Ultra … OSC`) och starta **LunaBridge Client** — eller tryck
   på **Anslut Wi-Fi** i klienten. Om kameran redan är en sparad Wi-Fi-profil ansluter tjänsten
   till den själv så snart den startar och skriver resultatet till loggen.

> **Viktigt: en Wi-Fi-anslutning per kamera.** LunaBridge binder sig till **en** Wi-Fi-adapter
> (`--if-index`) och håller sin länk till kamerans åtkomstpunkt uppe permanent. Använd en
> **andra** adapter (en USB Wi-Fi-sticka) för det och lämna den åt kameran ensam. Den som
> parkopplar kameran över datorns enda Wi-Fi-adapter förlorar den adapterns internet: Windows
> kan inte vara i ditt hem-/kontorsnät och kameranätet på samma adapter samtidigt. Se
> [Två kameror, två adaptrar](#two-cameras-two-adapters).

Välj kameran i din app:

| App | Enhet |
| --- | --- |
| Teams, Kamera-app, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, äldre Win32-appar | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` för kamera 2 (NDI; kräver den kostnadsfria NDI-runtimen, se [NDI-utgång](#ndi-output)) |

I klienten: **Exportera loggar (ZIP)** samlar GUI-loggen, inställningar, status för båda
kamerorna, adapter-/nätverksfakta och tjänstens loggar i en fil för supportförfrågningar.
**Sök efter uppdateringar vid start** (plus *Kontrollera nu*) hämtar nya utgåvor från GitHub, och
**Avinstallera** tar bort tjänsten och den virtuella kameran igen. Alternativet
**Flytta huvudet live medan reglaget hålls** gör att gimbalen följer reglaget direkt —
utan det rör sig huvudet bara när du släpper.

**Bra att veta:** tjänsten ansluter till kamerans sparade Wi-Fi-profil själv vid start och upprepar
anslutningen en gång i minuten så länge ingen bild kommer in — så kameran kan slås på långt efter
datorn. **Anslut Wi-Fi** i klienten gör samma sak på begäran, och **Hjälp** öppnar en guide i sex
steg i appen; den fungerar på kamerans Wi-Fi, där det inte finns något internet.

Binärfilerna är osigneras, så SmartScreen varnar en gång — förväntat.
Steg-för-steg-instruktioner, diagnostik och avinstallation: [installationsguide (engelska)](../../packaging/install/README-INSTALL.en.md) · [tyska](../../packaging/install/README-INSTALL.md).
Fullständig handbok (installation till avinstallation, varje fönster och meddelande):
[**Användarhandbok (PDF)**](../User-Manual.pdf) · [**Handbok (PDF, tyska)**](../Bedienungsanleitung.pdf) —
båda medföljer i release-arkivet och bredvid klienten i `help\`.

Bygga om release-arkivet själv:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Två kameror, två adaptrar

Varje Luna Ultra får **sin egen Wi-Fi-adapter** och **sin egen tjänst**. Båda kamerorna svarar på
`192.168.42.1` — det enda som skiljer dem åt är adaptern (`ifIndex`) som tjänsten är bunden till.

1. Anslut den första kameran med den första adaptern, kör `Install.cmd` (kamera 1 → virtuell kamera
   `LunaBridge Virtual Camera`).
2. Anslut den andra kameran med den andra adaptern och kör sedan
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **som förhöjd**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. I LunaBridge-klienten väljer du kameran högst upp: raden **Wi-Fi-adapter** visar vilket
   nätverk *den* kameran sitter på (`WLAN 4 (ifIndex 46)`) så att två kameror inte kan blandas ihop.

Om två kameror delar en adapter misslyckas parkopplingen eller videolänken tappas — varje kamera
behöver sin egen anslutning.

## NDI-utgång

Varje tjänst annonserar dessutom sin bild som en **NDI-källa** i nätverket — ingen extra programvara,
ingen andra ström från kameran:

    MACHINENAME (LunaBridge)      kamera 1
    MACHINENAME (LunaBridge 2)    kamera 2

Maskinnamnsprefixet kommer från NDI-runtimen, inte från LunaBridge. Kräver den kostnadsfria
NDI-runtimen (NDI 5 eller 6, från ndi.video) på datorn som kör tjänsten; utan den kör tjänsten
oförändrat och klientens rad **NDI:** visar `runtime not found` — en knapp **Ladda ner NDI-runtime**
intill raden öppnar den officiella sidan. Utan någon mottagare ansluten kopierar tjänsten ingen
bildruta och skickar inget — ringen läses först när en mottagare ansluter.
`--no-ndi` stänger av utgången, `--ndi-name` byter namn på den (installationsprogram: `-NoNdi`, `-NdiName`). Detaljer:
handbokens avsnitt 17. NDI-mottagare måste söka i det vanliga LAN/WLAN — inte i kamerans eget
isolerade AP-subnät `192.168.42.0/24`.

## Bildkvalitet (uppskalning, GPU-avkodning, skärpa)

Design, mätningar och vad som lämnats utanför: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kameran skickar 720p över Wi-Fi; tjänsten avkodar HEVC och skriver NV12-bildrutor till den delade
ringen som den virtuella kameran och NDI läser. **Hur** det sker är en inställning hos tjänsten,
inte en fast kodväg:

| Tjänsteväxel | Värden | Standard |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= gammalt beteende) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | publicerad geometri (ring, virtuell kamera, NDI) | `1280` / `720` |

**Praktisk not om `--hwdec cuda`:** vid hårdvaruavkodning kopieras de avkodade bildrutorna tillbaka
från VRAM till systemminnet (`hwdownload`) innan de når den delade ringen `LunaBridgeFrames` och NDI.
På ett svagt iGPU innebär två kameror som kör `--hwdec` att denna återläsning sker två gånger över
samma PCIe-buss — för 720p30 kan ren CPU-avkodning (`off`) ge lägre busslast och jämnare
bildfrekvens än `--hwdec`.

Allt sker inuti ffmpeg-barnprocessen (`-vf`-kedjan och hwaccel-alternativen). Inget nytt nativt
beroende, inget GPU-minne i ringen: ffmpeg skriver fortfarande exakt en NV12-bildruta i målstorleken
till `pipe:1`.

**Standardvärdena återskapar det gamla beteendet byte för byte.** Ett enhetstest jämför den
kompletta argumentlistan för `VideoPipelineOptions.Default` med den tidigare hårdkodade, så att
"inget valt" inte tyst kan ändra bilden.

### Vad det ger (uppmätt på utvecklingsdatorn, HEVC 720p → 1080p, CPU-tid per bildruta)

| Väg | CPU/bildruta |
|---|---|
| passthrough 720p (ingen skalning) | ~1.2 ms |
| CPU `scale` bilinear *(den gamla vägen)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upp-/nedladdning) | 0.9 ms |
| NVDEC-avkodning + `scale_cuda` | 0.53 ms |
| mjukvaruavkodning + CPU lanczos | 8.5 ms |

Två ärliga noter. Uppskalning hittar inte på någon detalj — källan förblir 720p, och vinsten är *ett*
bra skalningssteg med Lanczos i stället för ett andra, billigt inuti Teams eller OBS, plus
CAS-skärpa mot den mjukhet som Wi-Fi-komprimeringen lämnar kvar. Och 1440p-/2160p-utgång gör bilden
större, inte bättre.

### Byta det

* **I klienten:** *Tjänster och anslutning → Tjänstens bildkvalitet*, välj en profil, **Tillämpa**. Knappen
  anropar `Set-LunaBridgeQuality.ps1`, som bara skriver om kvalitetsflaggorna i tjänstens
  registrering (`sc.exe config`) och startar om tjänsten. Den virtuella kamerans registrering rörs
  aldrig — att återskapa den skulle lämna dubbletter i Teams och Zoom. Statuskortet visar under
  **Bildkvalitet:** vad tjänsten rapporterar; en tjänst som är för gammal för att känna till fältet
  rapporterar inget och appen säger det i stället för att gissa.
* **I en terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` tar bort alla flaggor, `-DryRun` skriver bara ut, `-NoRestart` skriver utan att starta om.
* **Vid installation eller uppdatering:** `Install-LunaBridge.ps1` tar emot samma växlar (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); en
  uppdatering utan dem behåller det tjänsten redan hade.

Windows begär behörigheter (UAC) för profilbytet, eftersom tjänstens registrering ligger i
`HKLM\SYSTEM\CurrentControlSet\Services`. Profilen ligger där också, så den överlever uppdateringar
och försvinner med tjänsten vid avinstallation.

### Varför den virtuella kameran följer med

`--width/--height` brukade vara en fälla: ringen och DirectShow-filtret var hårdkodade till 1280x720,
så en större ring innebar att varje bildruta lästes som en förskjuten skiva (diagonala trappsteg,
spökbilder, kroma i lumaplanet = gråskala). Både DirectShow-filtret och Media Foundation-källan tar
nu geometrin från **ringhuvudet** och meddelar exakt vad tjänsten producerar, med fallback till
1280x720 medan ingen ring kör.

## Varför detta är möjligt

Kameran talar sitt eget Bluetooth- och Wi-Fi-protokoll. Det här projektet bygger **Windows-sidan**:
en bakgrundstjänst som äger kamerakopplingen och en virtuell kameraenhet som konsumerar den.

## Arkitektur

```
[Luna Ultra] --BLE (BE80/81/82)--> [Kontrollertjänst]   väck / parkoppla / dekryptera Wi-Fi-uppgifter
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Kontrollertjänst]  TCP 6666: UCD2-handskakning + live
                                          |
                                UCD2-demux -> HEVC Annex-B access units
                                          |
                                avkodning (ffmpeg-barnprocess: CPU eller NVDEC) -> NV12-bildrutor,
                                valfri Lanczos-skalning + CAS-skärpa (se "Bildkvalitet")
                                          |
                                delad-minnes ringbuffert  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow filter DLL]  läser bildrutor, presenterar en capture-enhet
```

* **Kontrollertjänst** — producenten. Äger radiolänken, gör UCD2-handskakningen, demuxar
  typ-1-mediebildrutor, avkodar, skriver bildrutor till en delad ringbuffert.
* **Virtuellt kamera-filter** — ett tunt DirectShow-källfilter registrerat med
  `regsvr32`. Det kör inuti den konsumerande appens process och läser bildrutor från
  ringbufferten. Det är samma modell som OBS Virtual Camera använder, och det är därför
  kameran dyker upp i varje DirectShow-konsument.
* **Videopipeline** — avkodningssteget är en ffmpeg-barnprocess, konfigurerad av
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Dess flaggor är tjänsteinställningar
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); standardvärdena är den
  tidigare hårdkodade pipelinen, verifierad av ett enhetstest. Klienten byter dem i
  *Tjänster och anslutning → Tjänstens bildkvalitet* via `Set-LunaBridgeQuality.ps1`.

**Nätverk:** en **dedikerad andra Wi-Fi-adapter** ansluter till kamerans AP och
bär en `192.168.42.0/24`-rutt, så att huvudadaptern behåller internet/LAN.

## Status

| Fas | Omfattning | Status |
| --- | --- | --- |
| 0 | UCD2-codec, kontrollsumma, mock-kameraserver, protokolltester | ✅ klar |
| 1 | BLE-bootstrap (väckning, P-256/AES-GCM-handskakning, Wi-Fi-uppgifter) | ✅ verifierad (riktig kamera) |
| 2 | Wi-Fi-anslutning på 2:a adaptern + TCP-session | ✅ verifierad (riktig kamera) |
| 3 | Livestart, HEVC-demux, verifiering mot den riktiga kameran | ✅ verifierad (riktig kamera) |
| 4 | Avkodning till bildrutor, delad minnesring | ✅ verifierad (riktig kamera, 720p30) |
| 5 | DirectShow-virtuellt kamera-filter | ✅ verifierad (riktig kamera, ffmpeg-infångning) |
| 6 | Tjänstepaketering, konfiguration, styrkanal | ✅ installerad Windows-tjänst, live 720p30 |
| 7 | GUI-omarbetning, autolive vid anslutning, gimbal-reglage, installationsprogram | ✅ klar (paket 0.1.0 släppt) |
| 8 | Andra kameran (en tjänst per adapter), loggexport (ZIP), autouppdatering, avinstallation från GUI:t, live-reglage | ✅ klar (paket 1.1.0) |
| 9 | Automatisk Wi-Fi-anslutning vid tjänstens start, Wi-Fi-återanslutningsknapp, hjälp i appen, handböcker som PDF i arkivet | ✅ klar (1.1.5) |
| 10 | Upprepa Wi-Fi-anslutningen varje minut så länge ingen bild kommer in (kameran kan slås på senare) | ✅ klar (1.1.6) |
| 11 | Bildförstöring från den virtuella kameran: tjänsten skalar till ringstorleken, filtret kontrollerar ringhuvudet och returnerar svart i stället för en förskjuten bild | ✅ klar (1.1.7) |
| 12 | Avbrott läker sig själv: inga bildrutor på minuter, tjänsten bygger upp sessionen på nytt | ✅ klar (1.1.8) |
| 13 | Installationsprogram: `-WlanSsid` med mellanslag bryter inte längre kamera 1, och `--if-index` överlever tjänstens registrering | ✅ klar (1.1.9) |
| 14 | Skalning till ringen som bevarar bildförhållandet (svarta kanter i stället för en utsträckt bild) | ✅ klar (1.1.10) |
| 15 | BLE-parkopplingen slutförs i stället för att avbrytas med `fel` | ✅ klar (1.1.11) |
| 16 | Adapterbindningen överlever en omstart (gränssnittets GUID i stället för adapternumret) | ✅ klar (1.1.12) |
| 17 | Zoomreglage och objektivval (vidvinkel 1–15×, tele 4.5–22.5×), tele-fönster | ✅ klar (1.1.13) |
| 18 | Kamerastyrning från datorn: inspelning, Deep Tracking, liveförhandsvisning i appen, och filnamnet på en inspelning | ✅ klar (1.1.14) |
| 19 | Den virtuella kameran överlever en tjänsteomstart (den inaktuella ringen ersätts i stället för att enheten slutar fungera) | ✅ klar (1.1.15) |
| 20 | NDI-utgång: varje tjänst annonserar sin bild som sin egen NDI-källa (OBS/DistroAV, vMix) | ✅ klar (1.1.15) |
| 21 | Bildkvalitet på tjänsten: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometri från ringhuvudet, profiler i klienten | ✅ klar (1.2.3) |
| 22 | Studiekontroll: sex PTZ-förinställningar (klient, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, inspelning och NDI-tally-bildrutor | ✅ klar (1.2.4) |
| 23 | Hårdvarutelemetri: batteri, nätdrift, kortutrymme, återstående inspelningstid och temperatur i statusraden och i `/api/status` | ✅ klar (1.2.4) |
| 24 | Adapterbindning, andra omgången: länken löser upp gränssnittets GUID på nytt före **varje** anslutningsförsök (uppmätt 2026-12-05: samma dongel flyttade från ifIndex 19 till 20, länken död tills tjänsten startades om); en `--if-index` utan Wi-Fi-adapter avvisas i stället för att dö med "An invalid argument" | ✅ klar (1.2.4) |
| 25 | Profilbindning i installationsguiden: **Bind profilen endast till denna adapter** skriver kamerans Wi-Fi-profil uteslutande till den valda adaptern (`interface=`, `user=all`, `autoSwitch=false`) och rensar den från alla andra trådlösa adaptrar (uppmätt 2026-12-05: internetadaptern har ingen Luna-profil efteråt, båda strömmarna tillbaka vid 30 fps) | ✅ klar (1.2.4) |
| 26 | Virtuella Wi-Fi Direct-adaptrar erbjuds inte längre i adapterlistan (de rapporterar som trådlösa men kan aldrig bära en profil), och profilbindningen rensar i förhållande till den **valda** adaptern i stället för det lagrade GUID:t — annars behöll den tidigare bundna adaptern kameraprofilen | ✅ klar (1.2.4) |
| 27 | Geometriväxlarna verkar på sin egen knapp **Tillämpa geometri** (de skrev tidigare inget förrän kvalitetsblockets Tillämpa trycktes, vilket lästes som "ingen funktion"), och en namngiven förinställningsplats stänger inte längre klienten (ett `{}` i ett formatmönster kastade vid ritning) | ✅ klar (1.2.5) |
| 28 | Klippbläddrare: knappen **Inspelningar…** listar videorna på kamerans minneskort (`GET_FILE_LIST` cmd 13 genom den **pågående** tjänstesessionen, `.mp4` + `.lrv` sammanslagna till en inspelning), hämtar storleken via en range-header (`HEAD` svarar `405`), laddar ner en efter en via kamerans filtjänst och lämnar en avbruten fil som `.part` i stället för att skicka en halv MP4 som komplett (uppmätt 2026-12-06: 53.4 MB byte-exakt, `cmd 38` förblev tyst → datum från filnamnet) | ✅ klar (1.2.6) |
| 29 | Pendling och tracking-förskjutning: mjuk rörelse mellan två förinställningsplatser (100 ms-steg från den tid som faktiskt förflöt, en påtvingad paus förkastas, pendlingen stannar vid varje manuell rörelse och när tracking slås på) plus en kompositionsförskjutning i **bildandelar** (±0.45) under Deep Tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` i `/api/status`) | 🟡 pendlingen uppmätt mot kameran (2026-12-06: huvudet rör sig jämnt 0 ↔ 47° på ~9 s = 6°/s, 3 s uppehåll vid båda ändarna, en cykel 22 s, `/api/patrol/start` och `/stop` båda `200`) — tracking-förskjutningen **arbetades om i 1.2.8**: platsen följs inte längre av en klientsidig vinkelloop (den hackade) utan sätts på kameran själv (`cmd 244 SET_PRESET_COMPOSITION`, en punkt för personens **centrum** plus appens markör `0.0591 × 0.1051`), som sedan håller den med sin egen loop; nio fasta positioner som appen, fria reglage i bildandelar; uppmätt vid enheten 2026-12-07 (mål `0.267/0.447` → motivets centrum `0.295/0.454`, översta raden klämd vid bildkanten för en lång person) (1.2.8) |
| 30 | Instant repris på datorn: de sista sekunderna ligger i tjänstens minne och skrivs till ett klipp med ett knapptryck (`--replay-seconds`, knappen **Spara repris** eller `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` i `/api/status`); remux till MP4/hvc1 utan omkodning | ✅ utlöst mot kameran (2026-12-06, `--replay-seconds 15`): klippet innehåller 14.95 s / 448 bildrutor och avkodas utan fel (hvc1, 1280×720, 29.97 fps); därvid upptäcktes ett fel i buffertlogiken som nu är åtgärdat — `Take()` började vid den nyaste nyckelbildrutan i stället för den äldsta inom fönstret, så klippet innehöll bara 0.0 s / 1.3 s (1.2.8) |

| 31 | Gränssnitt: tre layouter (**Assistent** — tre stora knappar främst, resten under *Mer* —, **Cockpit** — hela panelen med flikar för kamera/bild/diagnostik/logg —, **Studio** — kontroll till vänster, stor förhandsvisning till höger), ett **färgschema** (system/ljust/mörkt, mörka rubrikfält, tillämpat före det första fönstret) och **Återställ till standard** i varje inställningsfönster (endast det fönstrets fält, kamerakopplingen behålls, skrivs först vid *Spara*) | ✅ klar (1.2.8) |
| 32 | Koppling och WLAN-bindning: efter parkopplingen binds kamerans Windows-WLAN-profil till **exakt en** adapter och tas bort från alla andra; en främmande kameraprofil på mål-adaptern rapporteras i stället för att tyst användas (båda kamerorna är `192.168.42.1`, bara adaptern skiljer dem åt); framgång avgörs genom att läsa om profilarkivet, eftersom netsh rapporterar "lyckades" även när inget sparades. Två gränssnittsfel åtgärdades med det: att byta kamera binder om förhandsvisningen (tidigare fortsatte den föregående kameran att måla in i den delade bilden medan den nya ännu saknade status — kamera 2:s bild i kamera 1:s profil medan dess tjänst var nere), och **Loggexport** finns nu också i sidfoten bredvid *Sök efter uppdateringar* och *Avinstallera* (nåbar i alla tre layouterna) | ✅ klar (1.2.9) |

Faserna 0–5 är verifierade mot en riktig Luna Ultra: BLE-bootstrap och Wi-Fi-anslutning på
den riktiga hårdvaran, därefter live HEVC-demux, avkodning (720p30) till den
delade ringen och en ffmpeg-infångning från den virtuella DirectShow-kameran.

**Flera kameror fungerar:** var och en med sin egen tjänst på sin egen adapter — se
[Två kameror, två adaptrar](#two-cameras-two-adapters); design i
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## När bilden kommer sned eller färglös

Diagonala trappsteg, flera gånger förskjutna spökbilder, gråskala med färgstick: detta är inte ett
OBS-formatproblem, och kamerans egenskapsdialog kan inte åtgärda det. Orsaken är en
**geometrimissmatchning mellan ringen och den som läser den**: en läsare som antar en annan storlek
(eller radsteg) än ringen faktiskt skriver läser varje bildruta som en felaktig skiva.

Sedan skalningsfixen:

- ffmpeg skalar strömmen **med bevarat bildförhållande** till ringstorleken
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), så bilden förblir
  korrekt även när kameran levererar något annat. En ström som inte är 16:9 får **svarta kanter**
  ifyllda; fram till 1.1.8 sträcktes den i stället (förvrängd bild, rapporterat 1 dec 2026). Skärpan
  följer strömmens storlek; tjänsten loggar en `Hinweis` med båda storlekarna och kantriktningen första
  gången de skiljer sig.
- Filtret läser ringhuvudet och meddelar sedan 1.2.1 **exakt den storlek ringen skriver**
  (med fallback till 1280×720 medan ingen ring kör). Om huvudet ändå inte matchar vad filtret
  erbjuder returnerar det **svart** och loggar orsaken i stället för att visa en förskjuten bild.
  En storlek som ändrats via `--width/--height` träder därför i kraft utan att installera om kameran.

Kontroll på testarens dator:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Två `lunabridge-service.exe`-processer (en i session 0 som tjänsten, en startad för hand i session 1)
skriver in i samma ring och ger rivna bildrutor med förskjutna band — det är inte ett geometriproblem
utan dubbel drift.

## Bygg och testa

```bash
dotnet build
dotnet test          # 574 tester, inkl. en riktig HEVC-rundtur verifierad med ffprobe
```

## Sessionshygien (varför gimbalen håller sig vaken)

Huvudet parkerar - pekar nedåt, platt/grå bild - när inget håller det: det är kamerans
standbyläge, och i aktuell firmware fäller enbart en start-live inte längre ut det. Så tjänsten

* skickar **cmd 118 `{1:5}`** före varje start-live (igen efter varje återanslutning), och
  skickar aldrig **118 `{1:1}`**, som är appens "vik ihop för album"-signal;
* upptäcker det parkerade läget själv från de avkodade bildrutorna: `ParkedFrameDetector` bevakar
  luma-spridningen och väcker efter ~50 platta bildrutor huvudet på nytt och startar om live
  (begränsat till ett försök per 15 s; `--no-rewake` stänger av det);
* skickar **cmd 2** (stoppa live) vid en ren avstängning, så som appen lämnar en session.

Kameran parkerar ändå på sin egen **Auto Power Off**-timer när ingen session kör -
ställ in den på *Aldrig* på enheten om huvudet måste stanna ute.

## Kör mock-kameran (ingen hårdvara)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# mata in en riktig elementärström och dela upp den i access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Kör den virtuella kameran (ingen hårdvara)

```bash
# 1. mock-kamera: loopa HEVC-fixturen som UCD2-access units
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. producent: kamerakoppling -> HEVC-demux -> avkodning -> NV12-delad-minnesring
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. bygg + registrera filtret (per användare, ingen administratör krävs)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. konsumera den
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Filtret läser ringen (`LunaBridgeFrames`) och upprepar den nyaste bildrutan vid
25 fps; utan en körande producent levererar det svart i stället för att stanna upp grafen.
Kontraktet mellan de två sidorna: `[0..4096) header + slots × (stride × height × 3/2)`
byte, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` och
`RingHeader`-strukturen i filtret måste hållas i synk.

**Konsumentmatris (vad som faktiskt ser enheten):** ffmpeg/DirectShow ✅ verifierad.
Konsumenter som bara använder Media Foundation (Chrome, Windows 11 Kamera) ser inte ett
enbart DirectShow-filter — det är vad MF-vägen för virtuella kameror är till för.

## Katalogstruktur

```
src/LunaBridge.Core/      UCD2-codec, kontrollsumma, protobuf, Annex-B, protokolltyper
src/LunaBridge.Mock/      falsk Luna Ultra-server (UCD2 + mediaströmning)
src/LunaBridge.Mock.Cli/  körbar mock
src/LunaBridge.Probe/     bring-up-CLI: testa en riktig kamera (TCP 6666, live-infångning)
src/LunaBridge.Service/   Windows-tjänst: kamerakoppling, avkodning, bildring, styrpipe
src/LunaBridge.Client/    WPF-kontrollapp (status, live, gimbal)
native/                   DirectShow-virtuellt kamera-filter (C++) + Media Foundation-källa
packaging/install/        installationsprogram, uppdaterare, Set-LunaBridgeQuality.ps1 (tjänstens bildkvalitet)
tests/LunaBridge.Core.Tests/
scripts/                  installations-/avinstallationshjälpare (tjänster, autostart)
```

## Tack till

Protokollkunskap och offentliga referenser:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE-/TCP-codec, P-256 + AES-GCM-handskakning (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokollhandbok, live-view- och mediedokumentation (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — uppmätta kommando-ID:n och infångningar.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — communityns protobuf-schema.

## Support

LunaBridge är fritt och förblir fritt. Om det sparade dig en telefon i kedjan kan du
bjuda mig på en kaffe — det är vad som håller protokollarbetet igång:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licens

Apache-2.0 — se [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
