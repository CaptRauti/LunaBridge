# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [**Slovenčina**](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Vyberte si jeden zo šiestich vstavaných štýlov alebo importujte súbor .cube. Nastavte intenzitu (0–100 %) a použite štýl na obraz z virtuálnej kamery aj na výstup NDI.

**Vaša Insta360 Luna Ultra ako bežná kamera Windows — cez Wi-Fi, bez zachytávacej karty, bez HDMI, bez
telefónu v reťazci.** Obraz *aj* ovládanie na PC súčasne, v softvéri, ktorý už používate: gimbal, zoom s voľbou objektívu, expozícia, vyváženie bielej, nahrávanie, deep tracking, živý náhľad.

> Nezávislý projekt. Nie je prepojený s Insta360 (Arashi Vision Inc.), ním schválený ani podporovaný.
> „Insta360“ a „Luna“ sú ochranné známky Arashi Vision Inc., použité tu len na identifikáciu.
> Nepoužíva sa žiadne Insta360 SDK.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge vo Windows" width="640">
</p>

## Čo vám prináša

**Vaša kamera v každej aplikácii, ktorú už používate.** Živý obraz vychádza ako virtuálna kamera
(Media Foundation a DirectShow) a ako NDI zdroj — Teams, Zoom, OBS, aplikácia Kamera Windows,
Chrome/Edge, vMix. Bez zachytávacej karty, bez HDMI, bez telefónu.

**Plné ovládanie od stola.** Gimbal (otáčanie/náklon), lišta zoomu s voľbou objektívu (širokouhlý 1–15×, tele
4.5–22.5×), okno teleobjektívu, expozícia a vyváženie bielej, spustenie/zastavenie nahrávania a deep tracking — z
klienta, nie z telefónnej aplikácie kamery.

**Pevné polohy na jedno stlačenie.** Šesť predvolieb na kameru (otáčanie, náklon, krok zoomu a objektív v jednom) na
`Ctrl+1` … `Ctrl+6`, plus lokálny HTTP endpoint, ktorý môže ovládať Stream Deck alebo Bitfocus Companion.

**Nahrávanie prebieha v kamere, nie na PC.** Spustenie a zastavenie z klienta; súbor pristane na
vlastnej karte kamery s tam nastavenými hodnotami a živý obraz pokračuje
(merané: nezmenených ~30 fps).

**Posledné sekundy nie sú preč.** **Uložiť replay** (`Ctrl+Shift+R`) zapíše posledné sekundy z
pamäte na disk — bez zásahu do kamery a bez prerušenia nahrávania.

**Sledovanie, ktoré si overíte — a miesto, ktoré si kamera drží sama.** Spustenie/zastavenie sa správa ako stlačenie
tlačidla joysticku a náhľad v aplikácii vykresľuje sledovaný obdĺžnik načerveno. Počas deep trackingu je
sledovaná osoba umiestnená na jednu z **deviatich pevných pozícií** aplikácie Insta360 — alebo na akékoľvek miesto,
ktoré nastavíte **v zlomkoch obrazu** (`±0.45`) — a **kamera ich tam udržiava vlastnou riadiacou
slučkou**. **Kyvadlový pohyb** plynulo prechádza medzi dvoma uloženými polohami; manuálny pohyb alebo zapnutie sledovania ho
pozastaví, to isté tlačidlo ho obnoví.

**Batéria, karta a teplota na jeden pohľad.** Stavový riadok zobrazuje to, čo kamera skutočne
nahlásila — nabitie, napájanie zo siete, voľné miesto, zostávajúci čas nahrávania, teplotu senzora — alebo „zatiaľ žiadne hlásenie
z kamery“ namiesto vymyslených 0 %, a zmení sa na oranžový pod 15 % batérie, pri takmer plnej
karte alebo horúcom senzore.

**Klipy z karty bez jej vybratia.** Prehliadač klipov (**Nahrávky…**) zobrazuje videá na
pamäťovej karte kamery — dátum, dĺžka, veľkosť — a sťahuje ich cez vlastnú Wi-Fi súborovú
službu kamery. Na karte sa nič nemení: žiadne mazanie, žiadne prepisovanie.

**Ostrejší obraz tam, kde o tom rozhodnete vy.** Lanczos škálovanie, dekódovanie na GPU, doostrenie a odšumovanie
sa zapínajú ako profil na kameru (Služby a pripojenie → Kvalita obrazu). Kamera posiela cez Wi-Fi 720p;
škálovať ho raz, správne, skôr než ho aplikácia uvidí, vyzerá lepšie a spotrebuje menej CPU.

**Tri rozhrania — jedno pre každú úlohu.** *Asistent* stavia dopredu tri veci, ktoré naozaj robíte
(nahrávať, uložiť posledné sekundy, namieriť hlavu), a všetko ostatné skladá pod *Viac*; *Cockpit* je
plná doska so záložkami pre kameru, obraz, diagnostiku a protokol; *Štúdio* drží ovládanie vľavo
a veľký náhľad vpravo. **Farebná schéma** (Ako Windows, Svetlá, Tmavá) sa pamätá, vrátane tmavých
titulkových pruhov.

**Beží bez dozoru.** Služba sa pri spustení pripojí k uloženej Wi-Fi kamery a pokus o pripojenie opakuje raz
za minútu, pokiaľ neprichádza obraz; ak sa snímky na minúty zaseknú, obnoví reláciu a zaparkovaná
hlava sa prebudí automaticky.

**Dve kamery, dva adaptéry, dva zdroje.** Každá Luna Ultra dostane vlastný Wi-Fi adaptér a vlastnú
službu — dve virtuálne kamery a dva NDI zdroje, snímané nezávisle. Dva uhly bez
prepínača a bez druhého PC.

**Zadarmo a otvorene.** Apache-2.0, žiadne Insta360 SDK, žiadny účet, žiadna telemetria. Windows 10 2004+ alebo
Windows 11, 64-bit, **žiadna inštalácia .NET** — balík si nesie vlastný runtime. **Pomocník** v aplikácii
funguje bez internetu (napokon, ste na Wi-Fi kamery) a **Exportovať logy (ZIP)** zhromaždí
všetko, čo žiadosť o podporu potrebuje, do jedného súboru.

## Prečo sa oplatí podporiť

Luna Ultra je skvelá kamera, ktorá inak komunikuje len s telefónnou aplikáciou Insta360 — tento projekt
ju sprístupňuje PC. Všetko tu bolo merané na skutočnom hardvéri namiesto hádania: prenos bol
rozložený, príkazy boli skúšané na kamere a čísla v tomto README sú to, čo sa vrátilo (pozri [Stav](#status)). Je to projekt jedného
človeka, nestojí za ním žiadny výrobca a zostáva zámerne nezávislý.

Ak vám ušetrí zachytávaciu kartu, druhého človeka pri hlave alebo pokazený záber, môžete niečo
vrátiť:

- **[Kúpte mi kávu](https://buymeacoffee.com/captrauti)** — odkaz na domovskej stránke tohto repozitára.
- **Dajte hviezdičku a povedzte to ďalej.** Pre nástroj ako tento je hviezdička reklamou.
- **Nahláste, čo sa pokazí a ako beží vaša zostava.** ZIP s logmi a popis porazia hádanie — hlásenia
  z iného hardvéru sú jediný spôsob, ako čísla tu zostanú poctivé.

Všetko technické — inštalácia, protokol, architektúra, merania — je nižšie.


## Stiahnutie a inštalácia

Windows 10 2004+ alebo Windows 11, 64-bit. **Nie je potrebná inštalácia .NET** — balík
si nesie vlastný runtime.

1. Stiahnite `LunaBridge-<version>-win-x64.zip` z
   [najnovšieho vydania](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Rozbaľte ho do trvalého priečinka a spustite **`Install.cmd`** (jedna výzva UAC).
3. Pripojte sa k Wi-Fi AP kamery (`Luna Ultra … OSC`) a spustite **LunaBridge Client** — alebo v klientovi stlačte
   **Pripojiť Wi-Fi**. Ak je kamera už uloženým Wi-Fi profilom, služba
   sa k nej pripojí sama hneď po spustení a výsledok zapíše do protokolu.

> **Dôležité: jedno Wi-Fi pripojenie na kameru.** LunaBridge sa viaže na **jeden** Wi-Fi adaptér
> (`--if-index`) a svoje spojenie s prístupovým bodom kamery udržiava natrvalo. Použite na to
> **druhý** adaptér (USB Wi-Fi kľúč) a nechajte ho kamere samotnej. Kto
> spáruje kameru cez jediný Wi-Fi adaptér PC, stratí internet tohto adaptéra: Windows
> nemôže byť súčasne vo vašej domácej/kancelárskej sieti aj v sieti kamery na tom istom adaptéri.
> Pozri [Dve kamery, dva adaptéry](#two-cameras-two-adapters).

Vyberte kameru v aplikácii:

| Aplikácia | Zariadenie |
| --- | --- |
| Teams, aplikácia Kamera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, staršie aplikácie Win32 | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` pre kameru 2 (NDI; potrebuje bezplatný NDI runtime, pozri [NDI výstup](#ndi-output)) |

V klientovi: **Exportovať logy (ZIP)** zhromažďuje log GUI, nastavenia, stav oboch
kamier, údaje o adaptéri/sieti a logy služby do jedného súboru pre žiadosti o podporu.
**Pri spustení kontrolovať aktualizácie** (plus *Skontrolovať teraz*) načíta nové vydania z GitHubu a
**Odinštalovať** znova odstráni službu a virtuálnu kameru. Voľba
**Pohybovať hlavou naživo počas držania posuvníka** nechá gimbal sledovať posuvník priamo —
bez nej sa hlava pohne len vtedy, keď pustíte.

**Dobré vedieť:** služba sa pri spustení pripojí k uloženému Wi-Fi profilu kamery sama a pokus o pripojenie
opakuje raz za minútu, pokiaľ neprichádza obraz — kamera teda môže byť zapnutá dávno po PC.
**Pripojiť Wi-Fi** v klientovi robí to isté na požiadanie a **Pomocník** otvorí v aplikácii návod v šiestich krokoch;
funguje na Wi-Fi kamery, kde nie je internet.

Binárne súbory nie sú podpísané, takže SmartScreen raz varuje — očakávané.
Návod krok za krokom, diagnostika a odinštalovanie: [návod na inštaláciu (anglicky)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Úplná príručka (od inštalácie po odinštalovanie, každé okno a každá správa):
[**Používateľská príručka (PDF)**](../User-Manual.pdf) · [**Návod na obsluhu (PDF, nemčina)**](../Bedienungsanleitung.pdf) —
obe sa dodávajú v archíve vydania a vedľa klienta v `help\`.

Opätovné zostavenie archívu vydania sami:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dve kamery, dva adaptéry

Každá Luna Ultra dostane **vlastný Wi-Fi adaptér** a **vlastnú službu**. Obe kamery odpovedajú na
`192.168.42.1` — jediné, čo ich od seba odlišuje, je adaptér (`ifIndex`), na ktorý je služba
naviazaná.

1. Pripojte prvú kameru s prvým adaptérom, spustite `Install.cmd` (kamera 1 → virtuálna kamera
   `LunaBridge Virtual Camera`).
2. Pripojte druhú kameru s druhým adaptérom a potom spustite
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **so zvýšenými právami**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. V klientovi LunaBridge vyberte hore kameru: riadok **Wi-Fi adaptér** ukazuje, v ktorej
   sieti *tá* kamera sedí (`WLAN 4 (ifIndex 46)`), takže sa dve kamery nemôžu pomiešať.

Ak dve kamery zdieľajú jeden adaptér, párovanie zlyhá alebo obrazové spojenie spadne — každá kamera potrebuje
vlastné pripojenie.

## NDI výstup

Každá služba tiež ohlasuje svoj obraz v sieti ako **NDI zdroj** — žiadny ďalší softvér, žiadny
druhý prúd z kamery:

    MACHINENAME (LunaBridge)      kamera 1
    MACHINENAME (LunaBridge 2)    kamera 2

Predpona s názvom počítača pochádza z NDI runtime, nie z LunaBridge. Vyžaduje bezplatný NDI
runtime (NDI 5 alebo 6, z ndi.video) na počítači, kde beží služba; bez neho služba beží
nezmenene a riadok **NDI:** v klientovi uvádza `runtime not found` — tlačidlo **Stiahnuť NDI runtime**
vedľa tohto riadka otvorí oficiálnu stránku. Ak nie je pripojený žiadny prijímač,
služba nekopíruje žiadnu snímku a nič neposiela — obrazová pamäť sa číta len vtedy, keď sa pripojí prijímač.
`--no-ndi` vypína výstup, `--ndi-name` ho premenuje (inštalátor: `-NoNdi`, `-NdiName`). Podrobnosti:
príručka, časť 17. Prijímače NDI musia hľadať v bežnej LAN/WLAN — nie v izolovanej podsieti AP samotnej kamery `192.168.42.0/24`.

## Kvalita obrazu (škálovanie, dekódovanie na GPU, doostrenie)

Návrh, merania a čo bolo vynechané: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera posiela cez Wi-Fi 720p; služba dekóduje HEVC a zapisuje NV12 snímky do zdieľanej
obrazovej pamäte, ktorú čítajú virtuálna kamera a NDI. **Ako** sa to deje, je nastavenie služby, nie
pevne daná cesta kódu:

| Prepínač služby | Hodnoty | Predvolené |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staré správanie) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | zverejnená geometria (obrazová pamäť, virtuálna kamera, NDI) | `1280` / `720` |

**Praktická poznámka k `--hwdec cuda`:** pri hardvérovom dekódovaní sa dekódované snímky kopírujú späť z
VRAM do systémovej RAM (`hwdownload`), skôr než dorazia do zdieľanej obrazovej pamäte `LunaBridgeFrames` a do NDI. Na
slabom iGPU dve kamery s `--hwdec` znamenajú, že toto spätné čítanie beží dvakrát po tej istej zbernici PCIe — pri
720p30 môže čisté dekódovanie na CPU (`off`) dať nižšie zaťaženie zbernice a stabilnejšie snímkové frekvencie než `--hwdec`.

Všetko sa deje vo vnútri podriadeného procesu ffmpeg (reťazec `-vf` a možnosti hwaccel). Žiadna nová
natívna závislosť, žiadna pamäť GPU v obrazovej pamäti: ffmpeg stále zapisuje presne jednu NV12 snímku
cieľovej veľkosti do `pipe:1`.

**Predvolené hodnoty reprodukujú staré správanie bajt po bajte.** Unit test porovnáva úplný
zoznam argumentov `VideoPipelineOptions.Default` s predtým pevne zakódovaným, takže „nič
nevybrané“ nemôže potichu zmeniť obraz.

### Čo to prináša (merané na vývojárskom počítači, HEVC 720p → 1080p, čas CPU na snímku)

| Cesta | CPU/snímka |
|---|---|
| priamy prechod 720p (bez škálovania) | ~1.2 ms |
| CPU `scale` bilineárne *(stará cesta)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ nahratie/stiahnutie) | 0.9 ms |
| NVDEC dekódovanie + `scale_cuda` | 0.53 ms |
| softvérové dekódovanie + CPU lanczos | 8.5 ms |

Dve úprimné poznámky. Škálovanie si nevymýšľa detaily — zdroj zostáva 720p a ziskom je *jeden* dobrý
krok škálovania s Lanczosom namiesto druhého, lacného kroku vo vnútri Teams alebo OBS, plus CAS doostrenie
proti mäkkosti, ktorú za sebou necháva Wi-Fi kompresia. A výstup 1440p/2160p robí obraz
väčším, nie lepším.

### Prepínanie

* **V klientovi:** *Služby a pripojenie → Kvalita obrazu služby*, vyberte profil, **Použiť**. Tlačidlo
  volá `Set-LunaBridgeQuality.ps1`, ktorý prepíše iba príznaky kvality v registrácii služby
  (`sc.exe config`) a reštartuje službu. Registrácia virtuálnej kamery sa
  nikdy nedotkne — jej opätovné vytvorenie by nechalo duplicitné položky v Teams a Zoom. Stavová karta
  pod **Kvalita obrazu:** zobrazuje to, čo hlási služba; služba príliš stará na to, aby pole poznala,
  nehlási nič a aplikácia to tak uvádza namiesto hádania.
* **V termináli:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` odstráni všetky príznaky, `-DryRun` iba vypíše, `-NoRestart` zapíše bez reštartu.
* **Pri inštalácii alebo aktualizácii:** `Install-LunaBridge.ps1` prijíma tie isté prepínače (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); aktualizácia
  bez nich zachová to, čo služba už mala.

Windows si pri zmene profilu vyžiada práva (UAC), pretože registrácia služby žije v
`HKLM\SYSTEM\CurrentControlSet\Services`. Profil tam tiež sedí, takže prežije aktualizácie a
zmizne spolu so službou pri odinštalovaní.

### Prečo virtuálna kamera drží krok

`--width/--height` bývalo pascou: obrazová pamäť a filter DirectShow boli pevne zakódované na 1280x720, takže
väčšia obrazová pamäť znamenala, že každá snímka sa čítala ako posunutý výrez (diagonálne schodíky, duchy
obrazu, chroma v rovine jasu = stupne sivej). Filter DirectShow aj zdroj Media Foundation teraz preberajú
geometriu z **hlavičky obrazovej pamäte** a ohlasujú presne to, čo služba produkuje, pričom sa vracajú
k 1280x720, kým obrazová pamäť nebeží.

## Prečo je to možné

Kamera hovorí vlastným protokolom Bluetooth a Wi-Fi. Tento projekt stavia
**stranu Windows**: službu na pozadí, ktorá vlastní spojenie s kamerou, a zariadenie
virtuálnej kamery, ktoré ho spotrebúva.

## Architektúra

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

* **Riadiaca služba** — producent. Vlastní rádiové spojenie, vykonáva handshake UCD2,
  demultiplexuje mediálne snímky typu 1, dekóduje, zapisuje snímky do zdieľanej
  obrazovej pamäte.
* **Filter virtuálnej kamery** — tenký zdrojový filter DirectShow registrovaný cez
  `regsvr32`. Beží vo vnútri procesu spotrebúvajúcej aplikácie a číta snímky z
  obrazovej pamäte. Je to ten istý model, aký používa OBS Virtual Camera, a preto sa
  kamera zobrazuje v každej aplikácii DirectShow.
* **Obrazová cesta** — krok dekódovania je podriadený proces ffmpeg, konfigurovaný cez
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Jeho prepínače sú nastavenia služby
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); predvolené hodnoty sú
  predchádzajúca pevne zakódovaná obrazová cesta, overená unit testom. Klient ich prepína v
  *Služby a pripojenie → Kvalita obrazu služby* cez `Set-LunaBridgeQuality.ps1`.

**Sieť:** **vyhradený druhý Wi-Fi adaptér** sa pripojí k AP kamery a
nesie trasu `192.168.42.0/24`, takže hlavný adaptér si ponechá internet/LAN.

## Stav

| Fáza | Rozsah | Stav |
| --- | --- | --- |
| 0 | UCD2 kodek, kontrolný súčet, mock server kamery, testy protokolu | ✅ hotové |
| 1 | BLE bootstrap (prebudenie, handshake P-256/AES-GCM, prihlasovacie údaje Wi-Fi) | ✅ overené (skutočná kamera) |
| 2 | Pripojenie Wi-Fi na 2. adaptéri + TCP relácia | ✅ overené (skutočná kamera) |
| 3 | Spustenie živého obrazu, demux HEVC, overenie voči skutočnej kamere | ✅ overené (skutočná kamera) |
| 4 | Dekódovanie na snímky, obrazová pamäť v zdieľanej pamäti | ✅ overené (skutočná kamera, 720p30) |
| 5 | Filter virtuálnej kamery DirectShow | ✅ overené (skutočná kamera, zachytávanie ffmpeg) |
| 6 | Balenie služby, konfigurácia, riadiaci kanál | ✅ nainštalovaná služba Windows, živý 720p30 |
| 7 | Prepracovanie GUI, automatický živý obraz pri pripojení, posúvače gimbalu, inštalátor | ✅ hotové (vydaný balík 0.1.0) |
| 8 | Druhá kamera (jedna služba na adaptér), export logov (ZIP), automatická aktualizácia, odinštalovanie z GUI, živý posúvač | ✅ hotové (balík 1.1.0) |
| 9 | Automatické pripojenie Wi-Fi pri spustení služby, tlačidlo opätovného pripojenia Wi-Fi, pomocník v aplikácii, príručky ako PDF v archíve | ✅ hotové (1.1.5) |
| 10 | Opakovanie pripojenia Wi-Fi každú minútu, pokiaľ neprichádza obraz (kamera môže byť zapnutá neskôr) | ✅ hotové (1.1.6) |
| 11 | Poškodenie obrazu z virtuálnej kamery: služba škáluje na veľkosť obrazovej pamäte, filter kontroluje hlavičku obrazovej pamäte a vracia čiernu namiesto posunutého obrazu | ✅ hotové (1.1.7) |
| 12 | Zaseknutie sa samo zahojí: žiadne snímky celé minúty, služba reláciu obnoví sama | ✅ hotové (1.1.8) |
| 13 | Inštalátor: `-WlanSsid` s medzerami už nerozbije kameru 1 a `--if-index` prežije registráciu služby | ✅ hotové (1.1.9) |
| 14 | Škálovanie do obrazovej pamäte so zachovaním pomeru strán (čierne pruhy namiesto natiahnutého obrazu) | ✅ hotové (1.1.10) |
| 15 | Párovanie BLE sa dokončí namiesto prerušenia s `chyba` | ✅ hotové (1.1.11) |
| 16 | Naviazanie adaptéra prežije reštart (GUID rozhrania namiesto čísla adaptéra) | ✅ hotové (1.1.12) |
| 17 | Lišta zoomu a voľba objektívu (širokouhlý 1–15×, tele 4.5–22.5×), okno teleobjektívu | ✅ hotové (1.1.13) |
| 18 | Ovládanie kamery z PC: nahrávanie, deep tracking, živý náhľad v aplikácii a názov súboru nahrávky | ✅ hotové (1.1.14) |
| 19 | Virtuálna kamera prežije reštart služby (stará obrazová pamäť sa nahradí namiesto znehybnenia zariadenia) | ✅ hotové (1.1.15) |
| 20 | NDI výstup: každá služba ohlasuje svoj obraz ako vlastný NDI zdroj (OBS/DistroAV, vMix) | ✅ hotové (1.1.15) |
| 21 | Kvalita obrazu na službe: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometria z hlavičky obrazovej pamäte, profily v klientovi | ✅ hotové (1.2.3) |
| 22 | Ovládanie štúdia: šesť PTZ predvolieb (klient, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, nahrávanie a tally snímky NDI | ✅ hotové (1.2.4) |
| 23 | Telemetria hardvéru: batéria, prevádzka zo siete, miesto na karte, zostávajúci čas nahrávania a teplota v stavovom riadku a v `/api/status` | ✅ hotové (1.2.4) |
| 24 | Naviazanie adaptéra, druhé kolo: spojenie znovu rozloží GUID rozhrania pred **každým** pokusom o pripojenie (merané 2026-12-05: ten istý kľúč sa presunul z ifIndex 19 na 20, spojenie mŕtve, kým sa služba nereštartovala); `--if-index` bez Wi-Fi adaptéra sa odmietne namiesto zlyhania s „An invalid argument“ | ✅ hotové (1.2.4) |
| 25 | Naviazanie profilu v sprievodcovi nastavením: **Priradiť profil iba tomuto adaptéru** zapíše Wi-Fi profil kamery výhradne na vybraný adaptér (`interface=`, `user=all`, `autoSwitch=false`) a vymaže ho z každého iného bezdrôtového adaptéra (merané 2026-12-05: internetový adaptér potom nemá žiadny profil Luna, oba prúdy späť na 30 fps) | ✅ hotové (1.2.4) |
| 26 | Virtuálne adaptéry Wi-Fi Direct sa už v zozname adaptérov neponúkajú (hlásia sa ako bezdrôtové, ale nikdy nemôžu niesť profil) a naviazanie profilu upratuje vo vzťahu k **vybranému** adaptéru namiesto uloženého GUID — inak by predtým naviazaný adaptér podržal profil kamery | ✅ hotové (1.2.4) |
| 27 | Prepínače geometrie účinkujú na vlastné tlačidlo **Použiť geometriu** (predtým nezapisovali nič, kým sa nestlačilo Použiť v bloku kvality, čo pôsobilo ako „bez funkcie“), a pomenovaný slot predvoľby už nezatvára klienta (`{}` vo vzore formátu vyhodilo výnimku pri kreslení) | ✅ hotové (1.2.5) |
| 28 | Prehliadač klipov: tlačidlo **Nahrávky…** zobrazuje videá na pamäťovej karte kamery (`GET_FILE_LIST` cmd 13 cez **bežiacu** reláciu služby, `.mp4` + `.lrv` spojené do jednej nahrávky), načíta veľkosť cez hlavičku rozsahu (`HEAD` odpovedá `405`), sťahuje jedno po druhom cez súborovú službu kamery a prerušený súbor nechá ako `.part` namiesto vydávania polovičného MP4 za kompletný (merané 2026-12-06: 53.4 MB bajtovo presne, `cmd 38` zostal ticho → dátum z názvu súboru) | ✅ hotové (1.2.6) |
| 29 | Kyvadlový pohyb a odsadenie sledovania: plynulý pohyb medzi dvoma slotmi predvolieb (kroky po 100 ms z času, ktorý skutočne uplynul, nútená pauza sa zahodí, kyvadlový pohyb sa pozastaví pri akomkoľvek manuálnom pohybe a pri zapnutí sledovania) plus odsadenie kompozície v **zlomkoch obrazu** (±0.45) počas deep trackingu (`/api/patrol/*`, `Patrol`/`TrackingOffset` v `/api/status`) | 🟡 kyvadlový pohyb meraný voči kamere (2026-12-06: hlava sa plynulo pohybuje 0 ↔ 47° za ~9 s = 6°/s, 3 s zdržanie na oboch koncoch, jeden cyklus 22 s, `/api/patrol/start` aj `/stop` oba `200`) — odsadenie sledovania bolo **prepracované v 1.2.8**: miesto už nesleduje klientská slučka uhlov (tá trhala obraz), ale nastavuje sa na samotnej kamere (`cmd 244 SET_PRESET_COMPOSITION`, bod pre **stred** osoby plus značka aplikácie `0.0591 × 0.1051`), ktorá ho potom drží vlastnou slučkou; deväť pevných pozícií ako v aplikácii, voľné posúvače v zlomkoch obrazu; merané na zariadení 2026-12-07 (cieľ `0.267/0.447` → stred objektu `0.295/0.454`, horný riadok zovretý na okraji obrazu pre vysokú osobu) (1.2.8) |
| 30 | Okamžitá repríza na PC: posledné sekundy sedia v pamäti služby a na stlačenie tlačidla sa zapíšu ako klip (`--replay-seconds`, tlačidlo **Uložiť replay** alebo `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` v `/api/status`); remux do MP4/hvc1 bez opätovného kódovania | ✅ spustené voči kamere (2026-12-06, `--replay-seconds 15`): klip obsahuje 14.95 s / 448 snímok a dekóduje sa bez chýb (hvc1, 1280×720, 29.97 fps); pri tom sa objavila chyba v logike vyrovnávacej pamäte, ktorá je teraz opravená — `Take()` začínal na najnovšom kľúčovom snímku namiesto najstaršieho v okne, takže klip obsahoval len 0.0 s / 1.3 s (1.2.8) |

| 31 | Rozhranie: tri rozhrania (**Asistent** — tri veľké tlačidlá vpredu, ostatné pod *Viac* —, **Cockpit** — plná doska so záložkami kamera/obraz/diagnostika/protokol —, **Štúdio** — ovládanie vľavo, veľký náhľad vpravo), **farebná schéma** (systém/svetlá/tmavá, tmavé titulkové pruhy, použité pred prvým oknom) a **Obnoviť predvolené** v každom okne nastavení (iba polia tohto okna, spojenie s kamerou zachované, zapíše sa až pri *Uložiť*) | ✅ hotové (1.2.8) |
| 32 | Spájanie a naviazanie WLAN: po spárovaní sa Windows profil WLAN kamery naviaže na **presne jeden** adaptér a odstráni zo všetkých ostatných; cudzí profil kamery na cieľovom adaptéri sa nahlási namiesto tichého použitia (obe kamery sú `192.168.42.1`, odlišuje ich iba adaptér); úspech sa rozhoduje opätovným načítaním úložiska profilov, pretože netsh hlási „úspech“ aj vtedy, keď sa nič neuložilo. Spolu s tým sa opravili dve chyby rozhrania: prepnutie kamery znovu naviaže náhľad (predtým predchádzajúca kamera stále kreslila do zdieľaného obrazu, kým nová ešte nemala stav — obraz kamery 2 v profile kamery 1, kým jej služba bola dole) a **Export logov** teraz sedí aj v pätičke vedľa *Pri spustení kontrolovať aktualizácie* a *Odinštalovať* (dostupné vo všetkých troch rozhraniach) | ✅ hotové (1.2.9) |

Fázy 0–5 sú overené voči skutočnej Luna Ultra: BLE bootstrap a pripojenie Wi-Fi na
skutočnom hardvéri, potom živý demux HEVC, dekódovanie (720p30) do
zdieľanej obrazovej pamäte a zachytávanie ffmpeg z virtuálnej kamery DirectShow.

**Viaceré kamery fungujú:** každá s vlastnou službou na vlastnom adaptéri — pozri
[Dve kamery, dva adaptéry](#two-cameras-two-adapters); návrh v
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Keď obraz prichádza skosený alebo bez farieb

Diagonálne schodíky, niekoľkonásobne posunuté duchy, stupne sivej s farebným nádychom: to nie je problém
formátu OBS a dialóg vlastností kamery to nedokáže opraviť. Príčinou je **nesúlad geometrie
medzi obrazovou pamäťou a tým, kto ju číta**: čitateľ predpokladajúci inú veľkosť (alebo krok riadka), než akú obrazová pamäť
skutočne zapisuje, číta každú snímku ako nesprávny výrez.

Od opravy škálovania:

- ffmpeg škáluje prúd **so zachovaním pomeru strán** na veľkosť obrazovej pamäte
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), takže obraz zostane
  správny, aj keď kamera dodá niečo iné. Prúd, ktorý nie je 16:9, dostane vložené **čierne pruhy**;
  do 1.1.8 sa namiesto toho naťahoval (skreslený obraz, hlásené 1. dec. 2026). Ostrosť
  sa riadi veľkosťou prúdu; služba pri prvom rozdiele zapíše `Hinweis` s oboma veľkosťami a smerom pruhov.
- Filter číta hlavičku obrazovej pamäte a od verzie 1.2.1 ohlasuje **presne tú veľkosť, akú obrazová pamäť zapisuje**
  (kým obrazová pamäť nebeží, vracia sa k 1280×720). Ak hlavička stále nezodpovedá tomu, čo filter
  ponúka, vráti **čiernu** a zapíše dôvod namiesto zobrazenia posunutého obrazu. Veľkosť zmenená
  cez `--width/--height` teda nadobudne účinnosť bez opätovnej inštalácie kamery.

Kontrola na počítači testera:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dva procesy `lunabridge-service.exe` (jeden v relácii 0 ako služba, jeden spustený ručne v
relácii 1) zapisujú do tej istej obrazovej pamäte a produkujú roztrhané snímky s posunutými pruhmi — to nie je
problém geometrie, ale dvojitá prevádzka.

## Zostavenie a testy

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Hygiena relácie (prečo gimbal zostáva hore)

Hlava sa zaparkuje - namieri dole, plochý/sivý obraz - vždy, keď ju nič nedrží: to je
pohotovostný stav kamery a na aktuálnom firmware ju holé spustenie živého obrazu už
nerozloží. Služba preto

* pošle **cmd 118 `{1:5}`** pred každým spustením živého obrazu (znova po každom opätovnom pripojení) a
  nikdy nepošle **118 `{1:1}`**, čo je signál aplikácie „zložiť pre album“;
* rozpozná zaparkovaný stav zo samotných dekódovaných snímok: `ParkedFrameDetector` sleduje
  rozptyl jasu a po ~50 plochých snímkach znova prebudí hlavu a reštartuje živý obraz
  (obmedzené na jeden pokus za 15 s; `--no-rewake` to vypína);
* pri čistom ukončení pošle **cmd 2** (zastaviť živý obraz), tak ako aplikácia opúšťa reláciu.

Kamera sa stále zaparkuje na vlastný časovač **Automatické vypnutie**, keď nebeží žiadna relácia -
nastavte ho v zariadení na *Nikdy*, ak má hlava zostať vysunutá.

## Spustenie mock kamery (bez hardvéru)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Spustenie virtuálnej kamery (bez hardvéru)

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

Filter číta obrazovú pamäť (`LunaBridgeFrames`) a opakuje najnovšiu snímku pri
25 fps; ak nebeží žiadny producent, dodáva čiernu namiesto zablokovania grafu.
Kontrakt medzi oboma stranami: `[0..4096) header + slots × (stride × height × 3/2)`
bajtov, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` a
štruktúra `RingHeader` vo filtri musia zostať v súlade.

**Matica aplikácií (kto zariadenie skutočne vidí):** ffmpeg/DirectShow ✅ overené.
Aplikácie používajúce iba Media Foundation (Chrome, Kamera Windows 11) nevidia
filter určený iba pre DirectShow — na to je cesta virtuálnej kamery MF.

## Usporiadanie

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

## Poďakovanie

Znalosti protokolu a verejné zdroje:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP kodek, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — príručka protokolu, dokumentácia živého náhľadu a médií (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — merané ID príkazov a zachytené prenosy.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — komunitná schéma protobuf.

## Podpora

LunaBridge je zadarmo a zadarmo zostane. Ak vám ušetril telefón v reťazci, môžete
mi kúpiť kávu — to udržiava prácu na protokole v chode:

[![Kúpte mi kávu](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licencia

Apache-2.0 — pozri [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
