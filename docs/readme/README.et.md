# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [**Eesti**](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Vali üks kuuest sisseehitatud pildistiilist või impordi .cube-fail. Reguleeri virtuaalkaamera ja NDI väljundi efekti tugevust vahemikus 0–100 %.

**Sinu Insta360 Luna Ultra tavalise Windowsi kaamerana — Wi-Fi kaudu, ilma võttekaardita, ilma HDMI-ta, ilma
telefonita vahelülina.** Pilt *ja* juhtimine samal ajal arvutis, tarkvaras, mida juba kasutad:
kardaan, suum objektiivi valikuga, säritus, valge tasakaal, salvestamine, sügav jälgimine, otsevaade.

> Sõltumatu projekt. Ei ole seotud Insta360-ga (Arashi Vision Inc.), ega ole nende poolt heaks kiidetud ega
> toetatud. „Insta360“ ja „Luna“ on Arashi Vision Inc. kaubamärgid, mida kasutatakse siin ainult
> identifitseerimiseks. Insta360 SDK-d ei kasutata.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge Windowsis" width="640">
</p>

## Mida see sulle annab

**Sinu kaamera igas rakenduses, mida juba kasutad.** Otsepilt väljastatakse virtuaalse kaamerana
(Media Foundation ja DirectShow) ja NDI-allikana — Teams, Zoom, OBS, Windowsi kaamerarakendus,
Chrome/Edge, vMix. Ilma võttekaardita, ilma HDMI-ta, ilma telefonita.

**Täielik juhtimine töökohalt.** Kardaan (pööre/kalle), suumiriba objektiivi valikuga (lainurk 1–15×, tele
4.5–22.5×), teleaken, säritus ja valge tasakaal, salvestamise algus/stopp ja sügav jälgimine —
kliendist, mitte kaamera telefonirakendusest.

**Fikseeritud asendid ühe vajutusega.** Kuus eelseadet kaamera kohta (pööre, kalle, suumiaste ja objektiiv ühes)
klahvidel `Ctrl+1` … `Ctrl+6`, lisaks kohalik HTTP-endpoint, mida Stream Deck või Bitfocus Companion saab juhtida.

**Salvestamine toimub kaameras, mitte arvutis.** Alusta ja peata kliendist; fail jõuab
kaamera enda kaardile seal seatud seadetega ja otsepilt jookseb edasi
(mõõdetud: muutumatult ~30 fps).

**Viimased sekundid ei ole kadunud.** **Salvesta kordus** (`Ctrl+Shift+R`) kirjutab viimased sekundid
mälust kettale — ilma kaamerat puudutamata ja salvestamist katkestamata.

**Jälgimine, mida saad kontrollida — ja koht, mida kaamera ise hoiab.** Alustamine/peatamine käitub nagu
juhtkangi nupu vajutamine ja rakendusesisene eelvaade joonistab jälgimiskasti punasena. Sügava jälgimise
ajal asetatakse jälgitud isik Insta360 rakenduse ühele **üheksast fikseeritud asukohast** — või suvalisele
kohale, mille valid **kaadri murdosades** (`±0.45`) — ja **kaamera hoiab neid seal oma
juhtimistsükliga**. **Patrull** pöörab sujuvalt kahe salvestatud asukoha vahel; käsitsi liigutamine või
jälgimise sisselülitamine peatab selle, sama nupp jätkab.

**Aku, kaart ja temperatuur ühe pilguga.** Olekurida näitab, mida kaamera tegelikult
teatas — laetus, vooluvõrk, vaba ruum, järelejäänud salvestusaeg, sensori temperatuur — või „kaamerast
pole veel teadet“ väljamõeldud 0 % asemel, ja muutub oranžiks alla 15 % aku, peaaegu täis
kaardi või kuuma sensori korral.

**Klipid kaardilt ilma seda eemaldamata.** Klipibrauser (**Salvestised…**) loetleb videod kaamera
mälukaardil — kuupäev, pikkus, suurus — ja laadib need alla kaamera enda Wi-Fi-failiteenuse
kaudu. Kaardil ei puudutata midagi: ei kustutata ega kirjutata üle.

**Teravam pilt seal, kus ise otsustad.** Lanczos-ülesskaleerimine, GPU-dekodeerimine, teravdamine ja
mürasummutus lülitatakse sisse profiilina kaamera kohta (Teenused & ühendus → Pildikvaliteet). Kaamera
saadab Wi-Fi kaudu 720p; selle üks kord korralikult skaleerimine enne, kui rakendus seda näeb, näeb parem välja ja nõuab vähem protsessorit.

**Kolm paigutust — üks iga töö jaoks.** *Assistent* toob kolm asja, mida tegelikult teed, ette
(salvesta, salvesta viimased sekundid, suuna pead) ja pakib kõik muu *Rohkem* alla; *Cockpit* on
täielik paneel vahekaartidega kaamera, pildi, diagnoosimise ja logi jaoks; *Stuudio* hoiab juhtimise vasakul
ja suure eelvaate paremal. **Värvimaailm** (Nagu Windows, Hele, Tume) jääb meelde, tumedad
tiitliribad kaasa arvatud.

**See töötab järelevalveta.** Teenus ühendub käivitumisel kaamera salvestatud Wi-Fi-võrku ja kordab
ühendumist kord minutis, kuni pilti ei saabu; kui kaadrid takerduvad minutiteks, ehitab see seansi
uuesti üles ja parkinud pea äratatakse automaatselt.

**Kaks kaamerat, kaks adapterit, kaks allikat.** Iga Luna Ultra saab omaette Wi-Fi-adapteri ja omaette
teenuse — kaks virtuaalset kaamerat ja kaks NDI-allikat, mida saab sõltumatult üles võtta. Kaks nurka
ilma videomikserita ja ilma teise arvutita.

**Tasuta ja avatud.** Apache-2.0, ilma Insta360 SDK-ta, ilma kontota, ilma telemeetriata. Windows 10 2004+ või
Windows 11, 64-bitine, **.NET-i pole vaja paigaldada** — pakett sisaldab oma runtime'i. Rakendusesisene **Abi**
töötab ilma internetita (oled ju kaamera Wi-Fi-võrgus) ja **Ekspordi logid (ZIP)** kogub
kõik, mida tugiteenuse taotlus vajab, ühte faili.

## Miks tasub seda toetada

Luna Ultra on suurepärane kaamera, mis muidu räägib ainult Insta360 telefonirakendusega — see projekt
annab selle arvutile. Kõik siin on mõõdetud päris riistvaral, mitte oletatud: voog võeti
osadeks, käske katsetati kaameral ja arvud selles README-s on need, mis tagasi
tulid (vt [Olek](#status)). See on ühe inimese projekt, selle taga pole ühtki tootjat ja see püsib
meelega sõltumatuna.

Kui see säästab sulle võttekaardi, teist inimest pea juures või ära rikutud võtet, võid midagi vastu
anda:

- **[Osta mulle kohv](https://buymeacoffee.com/captrauti)** — selle repo avalehe link.
- **Anna tärn ja räägi teistele.** Sellise tööriista puhul on tärn reklaam.
- **Teata, mis katki läheb, ja kuidas sinu süsteem töötab.** Logi-ZIP ja kirjeldus on paremad kui oletus — teated
  teistelt riistvaradelt on ainus viis, kuidas arvud siin ausad püsivad.

Kõik tehniline — paigaldus, protokoll, arhitektuur, mõõtmised — on allpool.


## Allalaadimine ja paigaldamine

Windows 10 2004+ või Windows 11, 64-bitine. **.NET-i pole vaja paigaldada** — pakett
sisaldab oma runtime'i.

1. Laadi `LunaBridge-<version>-win-x64.zip` alla
   [viimasest väljaandest](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Pakenda see püsivasse kausta lahti ja käivita **`Install.cmd`** (üks UAC-küsimus).
3. Ühendu kaamera Wi-Fi-pääsupunktiga (`Luna Ultra … OSC`) ja käivita **LunaBridge Client** — või vajuta
   kliendis **Ühenda Wi-Fi**. Kui kaamera on juba salvestatud Wi-Fi-profiil, ühendub teenus
   sellega ise kohe, kui käivitub, ja kirjutab tulemuse logisse.

> **Tähtis: üks Wi-Fi-ühendus kaamera kohta.** LunaBridge seob end **ühe** Wi-Fi-adapteriga
> (`--if-index`) ja hoiab selle ühendust kaamera pääsupunktiga püsivalt ülal. Kasuta selleks
> **teist** adapterit (USB Wi-Fi-pulk) ja jäta see ainult kaamera hooleks. Kes
> sidub kaamera arvuti ainsa Wi-Fi-adapteri kaudu, kaotab selle adapteri interneti: Windows
> ei saa olla korraga sinu kodu-/kontorivõrgus ja kaameravõrgus samal adapteril. Vt
> [Kaks kaamerat, kaks adapterit](#two-cameras-two-adapters).

Vali rakenduses kaamera:

| Tarbija | Seade |
| --- | --- |
| Teams, kaamerarakendus, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, vanemad Win32-rakendused | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — kaamera 2 jaoks `MACHINENAME (LunaBridge 2)` (NDI; vajab tasuta NDI runtime'i, vt [NDI väljund](#ndi-output)) |

Kliendis: **Ekspordi logid (ZIP)** kogub GUI-logi, seaded, mõlema
kaamera oleku, adapteri-/võrguandmed ja teenuse logid ühte faili tugiteenuse taotluste jaoks.
**Otsi käivitamisel värskendusi** (pluss *Kontrolli kohe*) toob GitHubist uued väljaanded ja
**Desinstalli** eemaldab teenuse ja virtuaalse kaamera jälle. Valik
**Liiguta pead reaalajas, kui liugurit hoitakse** paneb kardaani liugurit otse järgima —
ilma selleta liigub pea alles siis, kui käe lahti lased.

**Hea teada:** teenus ühendub käivitumisel ise kaamera salvestatud Wi-Fi-profiiliga ja kordab
ühendumist kord minutis, kuni pilti ei saabu — seega võib kaamera sisse lülitada kaua aega pärast arvutit.
**Ühenda Wi-Fi** kliendis teeb sama nõudmisel ja **Abi** avab rakendusesisese kuuesammulise juhendi;
see töötab kaamera Wi-Fi-võrgus, kus interneti pole.

Binaarfailid on allkirjastamata, seega SmartScreen hoiatab korra — see on ootuspärane.
Samm-sammulised juhised, diagnostika ja desinstallimine: [paigaldusjuhend (inglise)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Täielik kasutusjuhend (paigaldusest desinstallimiseni, iga aken ja teade):
[**User Manual (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
mõlemad tulevad kaasa väljaande arhiivis ja kliendi kõrval kaustas `help\`.

Väljaande arhiivi ise uuesti ülesehitamine:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Kaks kaamerat, kaks adapterit

Iga Luna Ultra saab **omaette Wi-Fi-adapteri** ja **omaette teenuse**. Mõlemad kaamerad vastavad
aadressil `192.168.42.1` — ainus, mis neid eristab, on adapter (`ifIndex`), millega teenus
on seotud.

1. Ühenda esimene kaamera esimese adapteriga, käivita `Install.cmd` (kaamera 1 → virtuaalkaamera
   `LunaBridge Virtual Camera`).
2. Ühenda teine kaamera teise adapteriga, seejärel käivita
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **administraatori õigustes**
   (kaamera 2 → `LunaBridge 2 Virtual Camera`).
3. Vali LunaBridge'i kliendis ülaosas kaamera: rida **Wi-Fi adapter** näitab, millises
   võrgus *see* kaamera asub (`WLAN 4 (ifIndex 46)`), et kahte kaamerat ei saaks segamini ajada.

Kui kaks kaamerat jagavad üht adapterit, sidumine ebaõnnestub või pildiühendus katkeb — iga kaamera vajab
omaette ühendust.

## NDI väljund

Iga teenus teatab oma pildist võrgus ka **NDI-allikana** — ilma täiendava tarkvarata, ilma
teise vooguta kaamerast:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Arvutinime eesliide tuleb NDI runtime'ist, mitte LunaBridge'ist. Nõuab tasuta NDI
runtime'i (NDI 5 või 6, saidilt ndi.video) teenust käitaval arvutil; ilma selleta töötab teenus
muutumatult edasi ja kliendi rida **NDI:** teatab `runtime not found` — nupp **Laadi alla NDI runtime**
selle rea kõrval avab ametliku lehe. Kui ühtki vastuvõtjat pole ühendatud,
ei kopeeri teenus ühtki kaadrit ega saada midagi — ringi loetakse alles siis, kui vastuvõtja ühendub.
`--no-ndi` lülitab väljundi välja, `--ndi-name` nimetab selle ümber (paigaldaja: `-NoNdi`, `-NdiName`). Üksikasjad:
juhendi jaotis 17. NDI-vastuvõtjad peavad otsima tavalises LAN/WLAN-is — mitte kaamera enda
isoleeritud pääsupunkti alamvõrgus `192.168.42.0/24`.

## Pildikvaliteet (ülesskaleerimine, GPU-dekodeerimine, teravdamine)

Disain, mõõtmised ja see, mis välja jäeti: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kaamera saadab Wi-Fi kaudu 720p; teenus dekodeerib HEVC ja kirjutab NV12-kaadrid jagatud
ringi, mida virtuaalkaamera ja NDI loevad. **Kuidas** see toimub, on teenuse säte, mitte
fikseeritud kooditee:

| Teenuse lüliti | Väärtused | Vaikeväärtus |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= vana käitumine) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | avaldatud geomeetria (ring, virtuaalkaamera, NDI) | `1280` / `720` |

**Praktiline märkus `--hwdec cuda` kohta:** riistvaralise dekodeerimise korral kopeeritakse dekodeeritud kaadrid
VRAM-ist tagasi süsteemi RAM-i (`hwdownload`), enne kui need jõuavad jagatud ringi `LunaBridgeFrames` ja NDI. Nõrgal
integreeritud GPU-l tähendab kaks `--hwdec`-iga töötavat kaamerat, et see tagasilugemine jookseb kaks korda üle sama PCIe-siini —
720p30 puhul võib puhas CPU-dekodeerimine (`off`) anda väiksema siinikoormuse ja ühtlasemad kaadrisagedused kui `--hwdec`.

Kõik toimub ffmpeg-i alamprotsessis (`-vf` ahel ja hwaccel-i valikud). Ei uut
natiivset sõltuvust, ei GPU-mälu ringis: ffmpeg kirjutab endiselt täpselt ühe sihtsuurusega NV12-kaadri
`pipe:1`-e.

**Vaikeväärtused taastoodavad vana käitumise bait-baidilt.** Ühiktest võrdleb `VideoPipelineOptions.Default`-i täielikku
argumentide loendit varem kõvakodeeritud loendiga, nii et „miski pole valitud“ ei saa pilti
vaikselt muuta.

### Mida see annab (mõõdetud arendusmasinal, HEVC 720p → 1080p, protsessori aeg kaadri kohta)

| Tee | Protsessor/kaader |
|---|---|
| otse läbi 720p (ilma skaleerimiseta) | ~1.2 ms |
| Protsessor `scale` bilineaarne *(vana tee)* | 4.4 ms |
| Protsessor `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ üles-/allalaadimine) | 0.9 ms |
| NVDEC dekodeerimine + `scale_cuda` | 0.53 ms |
| tarkvaraline dekodeerimine + protsessori lanczos | 8.5 ms |

Kaks ausat märkust. Ülesskaleerimine ei mõtle detaile juurde — allikas jääb 720p-ks ja võit on *üks* hea
skaleerimisaste Lanczosiga teise, odava asemel Teamsi või OBS-i sees, pluss CAS-teravdamine
Wi-Fi tihenduse jäetud pehmuse vastu. Ja 1440p/2160p väljund teeb pildi
suuremaks, mitte paremaks.

### Selle lülitamine

* **Kliendis:** *Teenused & ühendus → Teenuse pildikvaliteet*, vali profiil, **Rakenda**. Nupp
  kutsub `Set-LunaBridgeQuality.ps1`, mis kirjutab ümber ainult kvaliteedilipud teenuse
  registreeringus (`sc.exe config`) ja taaskäivitab teenuse. Virtuaalkaamera registreeringut
  ei puudutata kunagi — selle uuesti loomine jätaks Teamsi ja Zooma topeltkirjed. Olekukaart
  näitab **Pildikvaliteet:** all, mida teenus teatab; liiga vana teenus, kes seda välja ei tunne,
  ei teatagi midagi ja rakendus ütleb seda, mitte ei oleta.
* **Terminalis:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` eemaldab kõik lipud, `-DryRun` ainult prindib, `-NoRestart` kirjutab ilma taaskäivitamata.
* **Paigaldamise või värskendamise ajal:** `Install-LunaBridge.ps1` võtab vastu samad lülitid (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`);
  värskendus ilma nendeta hoiab alles selle, mis teenusel juba oli.

Windows küsib profiili muutmiseks õigusi (UAC), sest teenuse registreering asub
`HKLM\SYSTEM\CurrentControlSet\Services` all. Profiil asub samuti seal, seega see elab üle värskendused ja
kaob koos teenusega desinstallimisel.

### Miks virtuaalkaamera kaasa tuleb

`--width/--height` oli varem lõks: ring ja DirectShow-filter olid kõvakodeeritud 1280x720 peale,
seega suurem ring tähendas, et iga kaader loeti nihutatud viiluna (diagonaalsed trepid, kummituspildid, krooma
luma-tasandil = halltoonid). Nii DirectShow-filter kui ka Media Foundation allikas võtavad nüüd
geomeetria **ringi päisest** ja teatavad täpselt seda, mida teenus toodab, langedes
1280x720 peale tagasi, kuni ükski ring ei tööta.

## Miks see võimalik on

Kaamera räägib oma Bluetoothi- ja Wi-Fi-protokolli. See projekt ehitab
**Windowsi poolt**: taustateenuse, mis haldab kaameraühendust, ja virtuaalkaamera
seadme, mis seda tarbib.

## Arhitektuur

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

* **Kontrolleri teenus** — tootja. Haldab raadiosidet, teeb UCD2
  käepigistuse, demuksib 1. tüüpi meediakaadrid, dekodeerib, kirjutab kaadrid jagatud
  ringpuhvrisse.
* **Virtuaalkaamera filter** — õhuke DirectShow allikafilter, mis on registreeritud
  `regsvr32`-ga. See töötab tarbijarakenduse protsessi sees ja loeb kaadrid
  ringpuhvrist. See on sama mudel, mida kasutab OBS Virtual Camera, ja seepärast
  ilmub kaamera igas DirectShow tarbijas.
* **Videotorustik** — dekodeerimisaste on ffmpeg-i alamprotsess, mida seadistab
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Selle lipud on teenuse sätted
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); vaikeväärtused on
  eelmine kõvakodeeritud vool, mida kinnitab ühiktest. Klient lülitab neid
  *Teenused & ühendus → Teenuse pildikvaliteet* kaudu `Set-LunaBridgeQuality.ps1`-ga.

**Võrk:** **pühendatud teine Wi-Fi-adapter** ühendub kaamera pääsupunktiga ja
kannab `192.168.42.0/24` marsruuti, nii et põhiadapter hoiab alles interneti/LAN-i.

## Olek

| Faas | Ulatus | Olek |
| --- | --- | --- |
| 0 | UCD2-koodek, kontrollsumma, makettkaamera server, protokollitestid | ✅ valmis |
| 1 | BLE-bootstrap (äratamine, P-256/AES-GCM käepigistus, Wi-Fi identimisandmed) | ✅ kontrollitud (päris kaamera) |
| 2 | Wi-Fi ühendumine 2. adapteril + TCP-seanss | ✅ kontrollitud (päris kaamera) |
| 3 | Live-käivitus, HEVC-demuks, kontroll päris kaamera vastu | ✅ kontrollitud (päris kaamera) |
| 4 | Dekodeerimine kaadriteks, jagatud mälu ring | ✅ kontrollitud (päris kaamera, 720p30) |
| 5 | DirectShow virtuaalkaamera filter | ✅ kontrollitud (päris kaamera, ffmpeg-i püüdmine) |
| 6 | Teenuse pakendamine, konfiguratsioon, juhtkanal | ✅ paigaldatud Windowsi teenus, live 720p30 |
| 7 | GUI ümbertöötamine, automaatne live ühendamisel, kardaani liugurid, paigaldaja | ✅ valmis (pakett 0.1.0 välja antud) |
| 8 | Teine kaamera (üks teenus adapteri kohta), logi eksport (ZIP), automaatne värskendamine, desinstallimine GUI-st, reaalajas liugur | ✅ valmis (pakett 1.1.0) |
| 9 | Wi-Fi automaatühendus teenuse käivitumisel, Wi-Fi taasühendamise nupp, rakendusesisene abi, juhendid PDF-ina arhiivis | ✅ valmis (1.1.5) |
| 10 | Wi-Fi ühendumise kordamine iga minut, kuni pilti ei saabu (kaamera võib hiljem sisse lülitada) | ✅ valmis (1.1.6) |
| 11 | Pildi riknemine virtuaalkaamerast: teenus skaleerib ringi suurusele, filter kontrollib ringi päist ja tagastab nihutatud pildi asemel musta | ✅ valmis (1.1.7) |
| 12 | Takerdumine parandab end ise: minutiteks kaadreid pole, teenus ehitab seansi ise uuesti üles | ✅ valmis (1.1.8) |
| 13 | Paigaldaja: tühikutega `-WlanSsid` ei riku enam kaamerat 1 ja `--if-index` elab üle teenuse registreeringu | ✅ valmis (1.1.9) |
| 14 | Kuvasuhet säilitav skaleerimine ringi (venitatud pildi asemel mustad ribad) | ✅ valmis (1.1.10) |
| 15 | BLE-sidumine läheb läbi, selle asemel et `viga`-iga katkeda | ✅ valmis (1.1.11) |
| 16 | Adapteri sidumine elab üle taaskäivituse (adapteri numbri asemel liidese GUID) | ✅ valmis (1.1.12) |
| 17 | Suumiriba ja objektiivi valik (lainurk 1–15×, tele 4.5–22.5×), teleaken | ✅ valmis (1.1.13) |
| 18 | Kaamera juhtimine arvutist: salvestamine, sügav jälgimine, otsevaade rakenduses ja salvestise failinimi | ✅ valmis (1.1.14) |
| 19 | Virtuaalkaamera elab üle teenuse taaskäivituse (aegunud ring asendatakse, selle asemel et seade ära sureks) | ✅ valmis (1.1.15) |
| 20 | NDI väljund: iga teenus teatab oma pildist omaette NDI-allikana (OBS/DistroAV, vMix) | ✅ valmis (1.1.15) |
| 21 | Pildikvaliteet teenuses: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geomeetria ringi päisest, profiilid kliendis | ✅ valmis (1.2.3) |
| 22 | Stuudiojuhtimine: kuus PTZ-eelseadet (klient, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, salvestamise ja NDI tally-kaadrid | ✅ valmis (1.2.4) |
| 23 | Riistvara telemeetria: aku, vooluvõrgust töötamine, kaardi ruum, järelejäänud salvestusaeg ja temperatuur olekuribal ning `/api/status` all | ✅ valmis (1.2.4) |
| 24 | Adapteri sidumine, teine ring: ühendus lahendab liidese GUID uuesti enne **iga** ühenduskatse (mõõdetud 2026-12-05: sama pulk liikus ifIndexilt 19 asemele 20, ühendus surnud kuni teenuse taaskäivituseni); `--if-index` ilma Wi-Fi-adapterita lükatakse tagasi, selle asemel et surra veaga „Vigane argument“ | ✅ valmis (1.2.4) |
| 25 | Profiili sidumine seadistusnõustajas: **Seo profiil ainult selle adapteriga** kirjutab kaamera Wi-Fi-profiili eksklusiivselt valitud adapterile (`interface=`, `user=all`, `autoSwitch=false`) ja eemaldab selle kõigilt teistelt traadita adapteritelt (mõõdetud 2026-12-05: internetiadapteril pole pärast seda Luna profiili, mõlemad vood jälle 30 fps) | ✅ valmis (1.2.4) |
| 26 | Wi-Fi Directi virtuaaladaptereid ei pakuta enam adapterite loendis (need teatavad end traadita, kuid ei saa kunagi profiili kanda) ja profiili sidumine koristab **valitud** adapteri suhtes, mitte salvestatud GUID-i järgi — muidu jäi varem seotud adapterile kaamera profiil | ✅ valmis (1.2.4) |
| 27 | Geomeetrialülitid toimivad oma nupu **Rakenda geomeetria** peale (varem nad ei kirjutanud midagi, kuni vajutati kvaliteedibloki Rakenda — see luges nagu „funktsioon puudub“), ja nimetatud eelseadme pesa ei sulge enam klienti (formatmustris olev `{}` viskas joonistamise ajal erandi) | ✅ valmis (1.2.5) |
| 28 | Klipibrauser: nupp **Salvestised…** loetleb videod kaamera mälukaardil (`GET_FILE_LIST` cmd 13 **töötava** teenuseseansi kaudu, `.mp4` + `.lrv` üheks salvestiseks ühendatud), hangib suuruse vahemikupäise kaudu (`HEAD` vastab `405`), laadib üksteise järel alla kaamera failiteenuse kaudu ja jätab katkestatud faili `.part`-ina, selle asemel et pool MP4-d tervikuna esitada (mõõdetud 2026-12-06: 53.4 MB bait-täpne, `cmd 38` vaikis → kuupäev failinimest) | ✅ valmis (1.2.6) |
| 29 | Patrull ja jälgimise nihe: sujuv liikumine kahe eelseadme pesa vahel (100 ms sammud tegelikult möödunud ajast, sunnitud paus jäetakse kõrvale, patrull hoiab paigal iga käsitsi liigutamise ja jälgimise sisselülitamise korral) pluss kompositsiooninihe **kaadri murdosades** (±0.45) sügava jälgimise ajal (`/api/patrol/*`, `Patrol`/`TrackingOffset` väärtuses `/api/status`) | 🟡 patrull mõõdetud kaamera vastu (2026-12-06: pea liigub ühtlaselt 0 ↔ 47° umbes 9 s jooksul = 6°/s, 3 s peatus kummaski otsas, üks tsükkel 22 s, `/api/patrol/start` ja `/stop` mõlemad `200`) — jälgimise nihe **tehti 1.2.8-s uuesti**: kohta ei järgita enam kliendipoolse nurgatsükliga (see värises), vaid see seatakse kaameral endal (`cmd 244 SET_PRESET_COMPOSITION`, punkt isiku **keskpunkti** jaoks pluss rakenduse marker `0.0591 × 0.1051`), mis hoiab seda siis oma tsükliga; üheksa fikseeritud asendit nagu rakenduses, vabad liugurid kaadri murdosades; mõõdetud seadmel 2026-12-07 (sihtmärk `0.267/0.447` → subjekti keskpunkt `0.295/0.454`, ülemine rida pika inimese korral kaadri serva juures kinni surutud) (1.2.8) |
| 30 | Hetkekordus arvutis: viimased sekundid seisavad teenuse mälus ja kirjutatakse nupu vajutusel klipiks (`--replay-seconds`, nupp **Salvesta kordus** või `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` väärtuses `/api/status`); ümberpakendamine MP4/hvc1-ks ilma uuesti kodeerimata | ✅ käivitatud kaamera vastu (2026-12-06, `--replay-seconds 15`): klipp hoiab 14.95 s / 448 kaadrit ja dekodeerub vigadeta (hvc1, 1280×720, 29.97 fps); see tõi esile puhvriloogika vea, mis on nüüd parandatud — `Take()` algas akna sees uusimast võtmekaadrist vanima asemel, nii hoidis klipp ainult 0.0 s / 1.3 s (1.2.8) |

| 31 | Liides: kolm paigutust (**Assistent** — kolm suurt nuppu ees, ülejäänu *Rohkem* all —, **Cockpit** — täielik paneel vahekaartidega kaamera/pilt/diagnoos/logi —, **Stuudio** — juhtimine vasakul, suur eelvaade paremal), **värvimaailm** (süsteem/hele/tume, tumedad tiitliribad, rakendatakse enne esimest akent) ja **Lähtesta** igas seadete aknas (ainult selle akna väljad, kaameraühendus säilib, kirjutatakse alles *Salvesta* peale) | ✅ valmis (1.2.8) |
| 32 | Sidumine ja WLAN-i sidumine: pärast sidumist seotakse kaamera Windowsi WLAN-profiil **täpselt ühe** adapteriga ja eemaldatakse kõigilt teistelt; võõras kaameraprofiil sihtadapteril teatatakse, selle asemel et seda vaikselt kasutada (mõlemad kaamerad on `192.168.42.1`, neid eristab ainult adapter); edu otsustatakse profiilihoidla uuesti lugemisega, sest netsh teatab „edukast“ ka siis, kui midagi ei salvestatud. Sellega parandati kaks liideseviga: kaamera vahetamine seob eelvaate uuesti (varem maalis eelmine kaamera edasi ühisesse pilti, kuni uuel veel olekut polnud — kaamera 2 pilt kaamera 1 profiilis, kui selle teenus oli maas), ja **Logide eksport** asub nüüd ka jaluses *Otsi värskendusi* ja *Desinstalli* kõrval (kättesaadav kõigis kolmes paigutuses) | ✅ valmis (1.2.9) |

Faasid 0–5 on kontrollitud päris Luna Ultra vastu: BLE-bootstrap ja
Wi-Fi-ühendumine päris riistvaral, seejärel reaalajas HEVC-demuks, dekodeerimine
(720p30) jagatud ringi ja ffmpeg-i püüdmine DirectShow virtuaalkaamerast.

**Mitu kaamerat töötab:** igaüks omaette teenusega omaette adapteril — vt
[Kaks kaamerat, kaks adapterit](#two-cameras-two-adapters); disain failis
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Kui pilt saabub vildakalt või värvituna

Diagonaalsed trepid, mitu korda nihkunud kummituspildid, halltoonid värvinihkega: see ei ole OBS-i
vorminguprobleem ega suuda kaamera atribuutide dialoog seda parandada. Põhjus on **geomeetria
mittevastavus ringi ja selle lugeja vahel**: lugeja, kes eeldab teist suurust (või rea sammu) kui ring
tegelikult kirjutab, loeb iga kaadri vale viiluna.

Alates skaleerimise parandusest:

- ffmpeg skaleerib voo **kuvasuhet säilitades** ringi suurusele
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), nii et pilt jääb
  õigeks ka siis, kui kaamera edastab midagi muud. Voog, mis pole 16:9, saab **mustad ribad**
  juurde; kuni 1.1.8 venitati seda hoopis (moonutatud pilt, teatatud 1.12.2026). Teravus
  järgib voo suurust; teenus logib `Hinweis`-i mõlema suurusega ja riba suunaga, kui need esimest
  korda erinevad.
- Filter loeb ringi päise ja teatab alates 1.2.1 **täpselt selle suuruse, mille ring kirjutab**
  (langedes 1280×720 peale tagasi, kuni ükski ring ei tööta). Kui päis ei vasta ikkagi sellele, mida filter
  pakub, tagastab see **musta** ja logib põhjuse, selle asemel et näidata nihutatud pilti. `--width/--height` abil muudetud
  suurus jõustub seega ilma kaamerat uuesti paigaldamata.

Kontroll testimismasinal:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Kaks `lunabridge-service.exe` protsessi (üks sessioonis 0 teenusena, teine käsitsi käivitatud
sessioonis 1) kirjutavad samasse ringi ja tekitavad rebitud kaadreid nihkunud triipudega — see pole
geomeetriaprobleem, vaid topeltkäitus.

## Koostamine ja testimine

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Seansi hügieen (miks kardaan ärkvel püsib)

Pea parkib — osutab alla, lame/hall pilt — alati, kui miski teda ei hoia: see on
kaamera ooteseisund ja praegusel püsivaral ei ava paljas live-käivitus seda enam.
Seega teenus

* saadab **cmd 118 `{1:5}`** enne iga live-käivitust (uuesti pärast iga taastud ühendust) ega
  saada kunagi **118 `{1:1}`**, mis on rakenduse „albumiks kokku klappimise“ signaal;
* tuvastab pargitud oleku ise dekodeeritud kaadritest: `ParkedFrameDetector` jälgib
  luma hajuvust ja äratab ~50 lameda kaadri järel pea uuesti ning taaskäivitab live'i
  (piiratud ühe katsega 15 s kohta; `--no-rewake` lülitab selle välja);
* saadab puhtal sulgemisel **cmd 2** (stop live), nii nagu rakendus seansi jätab.

Kaamera parkib endiselt oma **Automaatse väljalülitamise** taimeri järgi, kui ükski seanss ei tööta —
sea see seadmes *Mitte kunagi* peale, kui pea peab väljas püsima.

## Makettkaamera käivitamine (ilma riistvarata)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Virtuaalkaamera käivitamine (ilma riistvarata)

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

Filter loeb ringi (`LunaBridgeFrames`) ja kordab uusimat kaadrit
25 fps juures; kui ükski tootja ei tööta, annab see musta, selle asemel et graafikuid takerduma panna.
Kahe poole vaheline leping: `[0..4096) header + slots × (stride × height × 3/2)`
baiti, maagiline arv `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` ja
`RingHeader`-struktuur filtris peavad sünkroonis püsima.

**Tarbijate maatriks (mis seadet tegelikult näeb):** ffmpeg/DirectShow ✅ kontrollitud.
Ainult Media Foundationi tarbijad (Chrome, Windows 11 kaamera) ei näe
ainult DirectShow-filtrit — selleks ongi MF virtuaalkaamera tee.

## Paigutus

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

## Tänusõnad

Protokolliteadmised ja avalikud viited:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP-koodek, P-256 + AES-GCM käepigistus (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokolli käsiraamat, otsevaate ja meedia dokumentatsioon (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — mõõdetud käsu-ID-d ja püüdmised.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — kogukonna protobuf-skeem.

## Toetus

LunaBridge on tasuta ja jääb tasuta. Kui see säästis sul telefoni vahelülina, võid
mulle kohvi osta — just see hoiab protokollitööd käimas:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Litsents

Apache-2.0 — vt [LICENSE](../../LICENSE). Autoriõigus 2026 CaptRauti.
