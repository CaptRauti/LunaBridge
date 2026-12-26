# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [**Čeština**](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Vyberte si jeden ze šesti vestavěných stylů nebo importujte soubor .cube. Intenzitu pro virtuální kameru a NDI nastavte v rozsahu 0–100 %.

**Vaše Insta360 Luna Ultra jako běžná kamera Windows — přes Wi-Fi, bez zachytávací karty, bez HDMI, bez
telefonu ve smyčce.** Obraz *i* ovládání na PC zároveň, v softwaru, který už
používáte: gimbal, zoom s volbou objektivu, expozice, vyvážení bílé, nahrávání, hluboké sledování, živý náhled.

> Nezávislý projekt. Není spojen se společností Insta360
> (Arashi Vision Inc.), není jí schválen ani podporován. „Insta360“ a „Luna“ jsou ochranné známky
> společnosti Arashi Vision Inc., zde použité pouze pro identifikaci. Není použit žádný SDK Insta360.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge na Windows" width="640">
</p>

## Co vám přináší

**Vaše kamera v každé aplikaci, kterou už používáte.** Živý obraz vychází jako virtuální kamera
(Media Foundation a DirectShow) a jako zdroj NDI — Teams, Zoom, OBS, aplikace Kamera ve Windows,
Chrome/Edge, vMix. Bez zachytávací karty, bez HDMI, bez telefonu.

**Plné ovládání od stolu.** Gimbal (otáčení/naklopení), lišta zoomu s volbou objektivu (širokoúhlý 1–15×, tele
4.5–22.5×), okno teleobjektivu, expozice a vyvážení bílé, spuštění/zastavení nahrávání a hluboké sledování —
z klienta, nikoli z telefonní aplikace kamery.

**Pevné pozice jedním stisknutím.** Šest presetů na kameru (otáčení, naklopení, krok zoomu a objektiv v jednom)
na `Ctrl+1` … `Ctrl+6`, navíc místní koncový bod HTTP, který může ovládat Stream Deck nebo Bitfocus Companion.

**Nahrávání běží v kameře, nikoli na PC.** Spuštění a zastavení z klienta; soubor se uloží na
vlastní kartu kamery s tam nastavenými hodnotami a živý obraz běží dál
(měřeno: nezměněné ~30 fps).

**Poslední sekundy nejsou ztraceny.** **Uložit replay** (`Ctrl+Shift+R`) zapíše poslední sekundy z
paměti na disk — aniž by se dotkl kamery a aniž by přerušil nahrávání.

**Sledování, které si můžete ověřit — a místo, které kamera drží sama.** Spuštění/zastavení se chová jako stisk
tlačítka joysticku a náhled v aplikaci vykresluje obdélník sledování červeně. Během hlubokého sledování je
sledovaná osoba umístěna na jednu z **devíti pevných pozic** aplikace Insta360 — nebo na jakékoli místo,
které nastavíte **ve zlomcích obrazu** (`±0.45`) — a **kamera je tam drží vlastní regulační
smyčkou**. **Jízda** plynule přejíždí mezi dvěma uloženými polohami; manuální zásah nebo zapnutí sledování ji
pozastaví, stejné tlačítko ji obnoví.

**Baterie, karta a teplota na první pohled.** Stavový řádek ukazuje, co kamera skutečně
nahlásila — nabití, síťové napájení, volné místo, zbývající čas nahrávání, teplotu senzoru — nebo „zatím žádné hlášení
z kamery“ místo vymyšlených 0 %, a zbarví se oranžově při nabití pod 15 %, při téměř plné
kartě nebo horkém senzoru.

**Klipy z karty bez jejího vytažení.** Prohlížeč klipů (**Nahrávky…**) vypisuje videa na
paměťové kartě kamery — datum, délka, velikost — a stahuje je přes vlastní souborovou službu Wi-Fi kamery.
Na kartě se nic nemění: žádné mazání, žádné přepisování.

**Ostřejší obraz tam, kde o tom rozhodnete.** Zvětšování Lanczos, dekódování na GPU, doostření a potlačení šumu
se zapínají jako profil na kameru (Služby a připojení → Kvalita obrazu). Kamera posílá přes
Wi-Fi 720p; zvětšit ho jednou, správně, ještě než ho aplikace uvidí, vypadá lépe a spotřebuje méně CPU.

**Tři rozvržení — jedno pro každý úkol.** *Asistent* staví dopředu tři věci, které skutečně děláte
(nahrávat, uložit poslední sekundy, namířit hlavu), a vše ostatní skryje pod *Další*; *Kokpit* je
plná paluba se záložkami pro kameru, obraz, diagnostiku a protokol; *Studio* drží ovládání vlevo
a velký náhled vpravo. **Barevné schéma** (Podle Windows, Světlé, Tmavé) se pamatuje, včetně tmavých
titulkových lišt.

**Běží bez obsluhy.** Služba se při spuštění připojí k uložené Wi-Fi kamery a připojení opakuje jednou
za minutu, dokud obraz nepřijde; pokud snímky na minuty zamrznou, obnoví relaci a zaparkovaná
hlava se automaticky probudí.

**Dvě kamery, dva adaptéry, dva zdroje.** Každá Luna Ultra dostane vlastní adaptér Wi-Fi a vlastní
službu — dvě virtuální kamery a dva zdroje NDI, zachytávané nezávisle. Dva úhly bez
přepínače a bez druhého PC.

**Zdarma a otevřený.** Apache-2.0, žádný SDK Insta360, žádný účet, žádná telemetrie. Windows 10 2004+ nebo
Windows 11, 64bitová verze, **žádná instalace .NET** — balíček si nese vlastní runtime. **Nápověda**
v aplikaci funguje bez internetu (jste přece na Wi-Fi kamery) a **Exportovat protokoly (ZIP)** shromáždí
vše potřebné pro požadavek na podporu do jednoho souboru.

## Proč stojí za podporu

Luna Ultra je skvělá kamera, která jinak komunikuje jen s telefonní aplikací Insta360 — tento projekt
ji dává na PC. Vše zde bylo změřeno na skutečném hardwaru, nikoli odhadnuto: proud byl
rozložen, příkazy byly zkoumány na kameře a čísla v tomto README jsou to, co se
vrátilo (viz [Stav](#status)). Je to projekt jednoho člověka, nestojí za ním žádný výrobce a záměrně
zůstává nezávislý.

Pokud vám ušetří zachytávací kartu, druhého člověka u hlavy nebo zkažený záběr, můžete něco
vrátit:

- **[Kupte mi kávu](https://buymeacoffee.com/captrauti)** — odkaz na domovskou stránku tohoto repozitáře.
- **Dejte hvězdičku a řekněte o tom ostatním.** U nástroje, jako je tento, je hvězdička tou reklamou.
- **Hlaste, co se pokazí, a jak vaše sestava běží.** Protokol v ZIP a popis porazí odhad — hlášení
  z jiného hardwaru jsou jediný způsob, jak zde čísla zůstanou poctivá.

Vše technické — instalace, protokol, architektura, měření — je níže.


## Stažení a instalace

Windows 10 2004+ nebo Windows 11, 64bitová verze. **Není potřeba instalace .NET** — balíček
si nese vlastní runtime.

1. Stáhněte `LunaBridge-<version>-win-x64.zip` z
   [nejnovějšího vydání](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Rozbalte jej do trvalé složky a spusťte **`Install.cmd`** (jedna výzva UAC).
3. Připojte se k přístupovému bodu Wi-Fi kamery (`Luna Ultra … OSC`) a spusťte **LunaBridge Client** — nebo v klientu
   stiskněte **Připojit Wi-Fi**. Pokud je kamera již uloženým profilem Wi-Fi, služba
   se k ní připojí sama, jakmile se spustí, a výsledek zapíše do protokolu.

> **Důležité: jedno připojení Wi-Fi na kameru.** LunaBridge se váže na **jeden** adaptér Wi-Fi
> (`--if-index`) a udržuje své spojení s přístupovým bodem kamery trvale. Použijte k tomu
> **druhý** adaptér (USB Wi-Fi stick) a nechte ho jen pro kameru. Kdo
> spáruje kameru přes jediný adaptér Wi-Fi v PC, přijde u tohoto adaptéru o internet: Windows
> nemohou být zároveň ve vaší domácí/kancelářské síti a v síti kamery na stejném adaptéru. Viz
> [Dvě kamery, dva adaptéry](#two-cameras-two-adapters).

Zvolte kameru ve vaší aplikaci:

| Příjemce | Zařízení |
| --- | --- |
| Teams, aplikace Kamera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, starší aplikace Win32 | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` pro kameru 2 (NDI; vyžaduje bezplatný runtime NDI, viz [Výstup NDI](#ndi-output)) |

V klientu: **Exportovat protokoly (ZIP)** shromáždí protokol GUI, nastavení, stav obou
kamer, údaje o adaptéru/síti a protokoly služby do jednoho souboru pro požadavky na podporu.
**Při spuštění hledat aktualizace** (plus *Zkontrolovat nyní*) načte nová vydání z GitHubu a
**Odinstalovat** opět odebere službu a virtuální kameru. Volba
**Pohybovat hlavou živě, dokud je posuvník držen** nechá gimbal sledovat posuvník přímo —
bez ní se hlava pohne, teprve když pustíte.

**Dobré vědět:** služba se při spuštění sama připojí k uloženému profilu Wi-Fi kamery a připojení
opakuje jednou za minutu, dokud obraz nepřijde — kamera tedy může být zapnuta dlouho po PC.
**Připojit Wi-Fi** v klientu udělá totéž na vyžádání a **Nápověda** otevře v aplikaci
průvodce v šesti krocích; funguje na Wi-Fi kamery, kde není internet.

Binární soubory nejsou podepsané, takže SmartScreen jednou varuje — to je očekávané.
Podrobné pokyny, diagnostika a odinstalace: [průvodce instalací (anglicky)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Úplná příručka (od instalace po odinstalaci, každé okno a hlášení):
[**Uživatelská příručka (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
obojí je součástí archivu vydání a vedle klienta ve složce `help\`.

Vlastní sestavení archivu vydání:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dvě kamery, dva adaptéry

Každá Luna Ultra dostane **vlastní adaptér Wi-Fi** a **vlastní službu**. Obě kamery odpovídají na
`192.168.42.1` — jediné, co je odliší, je adaptér (`ifIndex`), na který je služba
vázána.

1. Připojte první kameru přes první adaptér, spusťte `Install.cmd` (kamera 1 → virtuální kamera
   `LunaBridge Virtual Camera`).
2. Připojte druhou kameru přes druhý adaptér a poté spusťte
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **se zvýšenými právy**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. V klientu LunaBridge zvolte kameru nahoře: řádek **adaptér Wi-Fi** ukazuje, v jaké
   síti *ta* kamera je (`WLAN 4 (ifIndex 46)`), takže dvě kamery nelze zaměnit.

Pokud dvě kamery sdílejí jeden adaptér, párování selže nebo spojení obrazu vypadne — každá kamera potřebuje
vlastní připojení.

## Výstup NDI

Každá služba navíc ohlásí svůj obraz v síti jako **zdroj NDI** — žádný další software, žádný
druhý proud z kamery:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Předponu s názvem počítače dodává runtime NDI, nikoli LunaBridge. Vyžaduje bezplatný runtime NDI
(NDI 5 nebo 6, z ndi.video) na počítači, kde běží služba; bez něj služba běží
nezměněně a řádek **NDI:** v klientu hlásí `runtime not found` — tlačítko **Stáhnout runtime NDI**
vedle tohoto řádku otevře oficiální stránku. Pokud není připojen žádný příjemce,
služba nekopíruje žádný snímek a nic neposílá — ring se čte, teprve když se příjemce připojí.
`--no-ndi` výstup vypne, `--ndi-name` jej přejmenuje (instalátor: `-NoNdi`, `-NdiName`). Podrobnosti:
příručka, oddíl 17. Příjemci NDI musí hledat v běžné síti LAN/WLAN — ne v izolované
podsíti přístupového bodu kamery `192.168.42.0/24`.

## Kvalita obrazu (zvětšování, dekódování na GPU, doostření)

Návrh, měření a co bylo vynecháno: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera posílá přes Wi-Fi 720p; služba dekóduje HEVC a zapisuje snímky NV12 do sdíleného
rindu, který čte virtuální kamera a NDI. **Jak** se to děje, je nastavení služby, nikoli
pevná cesta kódu:

| Přepínač služby | Hodnoty | Výchozí |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staré chování) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | publikovaná geometrie (ring, virtuální kamera, NDI) | `1280` / `720` |

**Praktická poznámka k `--hwdec cuda`:** při hardwarovém dekódování se dekódované snímky kopírují zpět z
VRAM do systémové RAM (`hwdownload`), než dosáhnou sdíleného ringu `LunaBridgeFrames` a NDI. Na
slabém iGPU znamenají dvě kamery běžící s `--hwdec`, že tento přenos zpět probíhá dvakrát po stejné sběrnici PCIe — pro
720p30 může čisté dekódování na CPU (`off`) dát nižší zatížení sběrnice a stabilnější snímkovou frekvenci než `--hwdec`.

Vše probíhá uvnitř podřízeného procesu ffmpeg (řetězec `-vf` a volby hwaccel). Žádná nová
nativní závislost, žádná paměť GPU v ringu: ffmpeg stále zapisuje právě jeden snímek NV12
cílové velikosti do `pipe:1`.

**Výchozí hodnoty reprodukují staré chování bajt po bajtu.** Unit test porovnává úplný
seznam argumentů `VideoPipelineOptions.Default` s dříve natvrdo zadaným, takže „nic
nevybráno“ nemůže tiše změnit obraz.

### Co to přinese (měřeno na vývojovém stroji, HEVC 720p → 1080p, čas CPU na snímek)

| Cesta | CPU/snímek |
|---|---|
| přímý průchod 720p (bez zvětšování) | ~1.2 ms |
| CPU `scale` bilinear *(stará cesta)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| dekódování NVDEC + `scale_cuda` | 0.53 ms |
| softwarové dekódování + CPU lanczos | 8.5 ms |

Dvě poctivé poznámky. Zvětšování si nevymýšlí detaily — zdroj zůstává 720p a přínosem je *jeden* dobrý
krok zvětšení pomocí Lanczos namísto druhého, levného uvnitř Teams nebo OBS, plus doostření CAS
proti měkkosti, kterou zanechává komprese Wi-Fi. A výstup 1440p/2160p dělá obraz
větší, ne lepší.

### Jak to přepnout

* **V klientu:** *Služby a připojení → Kvalita obrazu služby*, zvolte profil, **Použít**. Tlačítko
  zavolá `Set-LunaBridgeQuality.ps1`, který přepíše pouze příznaky kvality v registraci
  služby (`sc.exe config`) a restartuje službu. Registrace virtuální kamery se
  nikdy nedotkne — její opětovné vytvoření by zanechalo duplicitní položky v Teams a Zoom. Stavová karta
  zobrazuje pod **Kvalita obrazu:** to, co hlásí služba; služba příliš stará na to, aby pole znala,
  nehlásí nic a aplikace to řekne, místo aby hádala.
* **V terminálu:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` odstraní všechny příznaky, `-DryRun` jen vypíše, `-NoRestart` zapíše bez restartu.
* **Při instalaci nebo aktualizaci:** `Install-LunaBridge.ps1` přijímá stejné přepínače (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); aktualizace
  bez nich zachová to, co služba už měla.

Windows si pro změnu profilu vyžádá práva (UAC), protože registrace služby sídlí v
`HKLM\SYSTEM\CurrentControlSet\Services`. Profil je tam také, takže přežije aktualizace a
zmizí spolu se službou při odinstalaci.

### Proč virtuální kamera drží krok

`--width/--height` bývalo pastí: ring a filtr DirectShow byly natvrdo nastaveny na 1280x720, takže
větší ring znamenal, že se každý snímek čte jako posunutý výřez (diagonální schody, duchové, chroma
v rovině jasu = stupně šedi). Filtr DirectShow i zdroj Media Foundation nyní berou
geometrii z **hlavičky ringu** a ohlašují přesně to, co služba produkuje, s návratem
k 1280x720, dokud ring neběží.

## Proč je to možné

Kamera mluví vlastním protokolem Bluetooth a Wi-Fi. To, co tento projekt staví, je
**strana Windows**: služba běžící na pozadí, která vlastní spojení s kamerou, a zařízení virtuální kamery,
které jej spotřebovává.

## Architektura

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

* **Služba kontroléru** — producent. Vlastní rádiové spojení, provádí handshake UCD2,
  demultiplexuje mediální snímky typu 1, dekóduje a zapisuje snímky do sdíleného
  kruhového bufferu.
* **Filtr virtuální kamery** — tenký zdrojový filtr DirectShow registrovaný přes
  `regsvr32`. Běží v procesu spotřebitelské aplikace a čte snímky z
  kruhového bufferu. Je to stejný model, jaký používá OBS Virtual Camera, a proto se
  kamera objeví u každého spotřebitele DirectShow.
* **Obrazová pipeline** — krok dekódování je podřízený proces ffmpeg, konfigurovaný přes
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Jeho příznaky jsou nastavení služby
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); výchozí hodnoty jsou
  předchozí natvrdo zadaná pipeline, ověřená unit testem. Klient je přepíná v
  *Služby a připojení → Kvalita obrazu služby* přes `Set-LunaBridgeQuality.ps1`.

**Síťování:** **vyhrazený druhý adaptér Wi-Fi** se připojí k přístupovému bodu kamery a
nese trasu `192.168.42.0/24`, takže hlavní adaptér si zachová internet/LAN.

## Stav

| Fáze | Rozsah | Stav |
| --- | --- | --- |
| 0 | Kodek UCD2, kontrolní součet, mock server kamery, testy protokolu | ✅ hotovo |
| 1 | Bootstrap BLE (probuzení, handshake P-256/AES-GCM, údaje Wi-Fi) | ✅ ověřeno (skutečná kamera) |
| 2 | Připojení Wi-Fi na druhém adaptéru + relace TCP | ✅ ověřeno (skutečná kamera) |
| 3 | Spuštění živého obrazu, demux HEVC, ověření proti skutečné kameře | ✅ ověřeno (skutečná kamera) |
| 4 | Dekódování na snímky, ring ve sdílené paměti | ✅ ověřeno (skutečná kamera, 720p30) |
| 5 | Filtr virtuální kamery DirectShow | ✅ ověřeno (skutečná kamera, zachytávání ffmpeg) |
| 6 | Balení služby, konfigurace, řídicí kanál | ✅ nainstalovaná služba Windows, živě 720p30 |
| 7 | Přepracování GUI, automatický živý obraz při připojení, jezdce gimbalu, instalátor | ✅ hotovo (vydán balíček 0.1.0) |
| 8 | Druhá kamera (jedna služba na adaptér), export protokolů (ZIP), automatické aktualizace, odinstalace z GUI, živý jezdec | ✅ hotovo (balíček 1.1.0) |
| 9 | Automatické připojení Wi-Fi při spuštění služby, tlačítko opětovného připojení Wi-Fi, nápověda v aplikaci, příručky jako PDF v archivu | ✅ hotovo (1.1.5) |
| 10 | Opakovat připojení Wi-Fi každou minutu, dokud obraz nepřijde (kamera může být zapnuta později) | ✅ hotovo (1.1.6) |
| 11 | Poškození obrazu z virtuální kamery: služba zvětšuje na velikost ringu, filtr kontroluje hlavičku ringu a vrací černou místo posunutého obrazu | ✅ hotovo (1.1.7) |
| 12 | Zamrznutí se samo zahojí: žádné snímky po minuty, služba sama obnoví relaci | ✅ hotovo (1.1.8) |
| 13 | Instalátor: `-WlanSsid` s mezerami už nerozbije kameru 1 a `--if-index` přežije registraci služby | ✅ hotovo (1.1.9) |
| 14 | Zvětšování do ringu se zachováním poměru stran (černé pruhy místo roztaženého obrazu) | ✅ hotovo (1.1.10) |
| 15 | Párování BLE se dokončí místo přerušení s `chyba` | ✅ hotovo (1.1.11) |
| 16 | Vazba adaptéru přežije restart (GUID rozhraní místo čísla adaptéru) | ✅ hotovo (1.1.12) |
| 17 | Lišta zoomu a volba objektivu (širokoúhlý 1–15×, tele 4.5–22.5×), okno teleobjektivu | ✅ hotovo (1.1.13) |
| 18 | Ovládání kamery z PC: nahrávání, hluboké sledování, živý náhled v aplikaci a název souboru nahrávky | ✅ hotovo (1.1.14) |
| 19 | Virtuální kamera přežije restart služby (zastaralý ring se nahradí, místo aby zařízení přestalo fungovat) | ✅ hotovo (1.1.15) |
| 20 | Výstup NDI: každá služba ohlásí svůj obraz jako vlastní zdroj NDI (OBS/DistroAV, vMix) | ✅ hotovo (1.1.15) |
| 21 | Kvalita obrazu ve službě: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometrie z hlavičky ringu, profily v klientu | ✅ hotovo (1.2.3) |
| 22 | Ovládání studia: šest PTZ presetů (klient, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, nahrávání a tally snímky NDI | ✅ hotovo (1.2.4) |
| 23 | Telemetrie hardwaru: baterie, provoz ze sítě, místo na kartě, zbývající čas nahrávání a teplota ve stavovém řádku a v `/api/status` | ✅ hotovo (1.2.4) |
| 24 | Vazba adaptéru, druhé kolo: spojení znovu rozliší GUID rozhraní před **každým** pokusem o připojení (měřeno 2026-12-05: stejný dongle se přesunul z ifIndex 19 na 20, spojení mrtvé, dokud se služba nerestartovala); `--if-index` bez adaptéru Wi-Fi je odmítnut, místo aby skončil s „An invalid argument“ | ✅ hotovo (1.2.4) |
| 25 | Vazba profilu v průvodci nastavením: **Svázat profil pouze s tímto adaptérem** zapíše profil Wi-Fi kamery výhradně na vybraný adaptér (`interface=`, `user=all`, `autoSwitch=false`) a odebere jej ze všech ostatních bezdrátových adaptérů (měřeno 2026-12-05: internetový adaptér poté nemá žádný profil Luna, oba proudy zpět na 30 fps) | ✅ hotovo (1.2.4) |
| 26 | Virtuální adaptéry Wi-Fi Direct se už v seznamu adaptérů nenabízejí (hlásí se jako bezdrátové, ale nikdy nemohou nést profil) a vazba profilu uklízí vzhledem k **vybranému** adaptéru místo uloženého GUID — jinak si dříve svázaný adaptér ponechal profil kamery | ✅ hotovo (1.2.4) |
| 27 | Přepínače geometrie reagují na vlastní tlačítko **Použít geometrii** (dříve nezapisovaly nic, dokud se nestisklo Použít u bloku kvality, což vypadalo jako „bez funkce“) a pojmenovaný slot presetu už nezavírá klienta (`{}` ve vzoru formátu vyhazoval výjimku při vykreslování) | ✅ hotovo (1.2.5) |
| 28 | Prohlížeč klipů: tlačítko **Nahrávky…** vypíše videa na paměťové kartě kamery (`GET_FILE_LIST` cmd 13 přes **běžící** relaci služby, `.mp4` + `.lrv` sloučené do jedné nahrávky), zjistí velikost přes hlavičku range (`HEAD` odpovídá `405`), stahuje jedno po druhém přes souborovou službu kamery a přerušený soubor ponechá jako `.part`, místo aby polovinu MP4 vydával za úplnou (měřeno 2026-12-06: 53.4 MB přesně na bajt, `cmd 38` mlčel → datum z názvu souboru) | ✅ hotovo (1.2.6) |
| 29 | Jízda a posun sledování: plynulý pohyb mezi dvěma sloty presetu (kroky po 100 ms ze skutečně uplynulého času, vynucená pauza se zahodí, jízda se pozastaví při jakémkoli manuálním zásahu a při zapnutí sledování) plus kompoziční posun ve **zlomcích obrazu** (±0.45) během hlubokého sledování (`/api/patrol/*`, `Patrol`/`TrackingOffset` v `/api/status`) | 🟡 jízda měřena proti kameře (2026-12-06: hlava se pohybuje plynule 0 ↔ 47° za ~9 s = 6°/s, prodleva 3 s na obou koncích, jeden cyklus 22 s, `/api/patrol/start` i `/stop` obě `200`) — posun sledování byl **přepracován ve verzi 1.2.8**: místo už nesleduje smyčka úhlu na straně klienta (ta se třásla), ale nastavuje se na kameře samotné (`cmd 244 SET_PRESET_COMPOSITION`, bod pro **střed** osoby plus marker aplikace `0.0591 × 0.1051`), který je pak drží vlastní smyčkou; devět pevných pozic jako v aplikaci, volné jezdce ve zlomcích obrazu; měřeno na zařízení 2026-12-07 (cíl `0.267/0.447` → střed subjektu `0.295/0.454`, horní řádek přichycen k okraji obrazu u vysoké osoby) (1.2.8) |
| 30 | Okamžité přehrání na PC: poslední sekundy sedí v paměti služby a stisknutím tlačítka se zapíší do klipu (`--replay-seconds`, tlačítko **Uložit replay** nebo `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` v `/api/status`); remux do MP4/hvc1 bez opětovného kódování | ✅ spuštěno proti kameře (2026-12-06, `--replay-seconds 15`): klip obsahuje 14.95 s / 448 snímků a dekóduje se bez chyb (hvc1, 1280×720, 29.97 fps); přitom se našla chyba v logice bufferu, která je nyní opravena — `Take()` začínal na nejnovějším klíčovém snímku místo nejstaršího v okně, takže klip obsahoval jen 0.0 s / 1.3 s (1.2.8) |

| 31 | Rozhraní: tři rozvržení (**Asistent** — tři velká tlačítka vpředu, zbytek pod *Další* —, **Kokpit** — plná paluba se záložkami kamera/obraz/diagnostika/protokol —, **Studio** — ovládání vlevo, velký náhled vpravo), **barevné schéma** (systém/světlé/tmavé, tmavé titulkové lišty, použité před prvním oknem) a **Obnovit výchozí hodnoty** v každém okně nastavení (jen pole tohoto okna, spojení s kamerou zachováno, zapsáno, teprve když stisknete *Uložit*) | ✅ hotovo (1.2.8) |
| 32 | Párování a vazba WLAN: po spárování je profil WLAN kamery ve Windows svázán s **právě jedním** adaptérem a odebrán ze všech ostatních; cizí profil kamery na cílovém adaptéru je nahlášen, místo aby byl tiše použit (obě kamery jsou `192.168.42.1`, odliší je jen adaptér); o úspěchu rozhoduje opětovné přečtení úložiště profilů, protože netsh hlásí „úspěch“ i tehdy, když se nic neuložilo. S tím byly opraveny dvě chyby rozhraní: přepnutí kamery znovu sváže náhled (dříve předchozí kamera dál malovala do sdíleného obrazu, zatímco nová ještě neměla stav — obraz kamery 2 v profilu kamery 1, zatímco její služba byla mimo provoz) a **Export protokolů** nyní najdete také v zápatí vedle *Hledat aktualizace* a *Odinstalovat* (dostupné ve všech třech rozvrženích) | ✅ hotovo (1.2.9) |

Fáze 0–5 jsou ověřeny proti skutečné Luna Ultra: bootstrap BLE a připojení Wi-Fi na
skutečném hardwaru, poté živý demux HEVC, dekódování (720p30) do
sdíleného ringu a zachytávání ffmpeg z virtuální kamery DirectShow.

**Více kamer funguje:** každá s vlastní službou na vlastním adaptéru — viz
[Dvě kamery, dva adaptéry](#two-cameras-two-adapters); návrh v
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Když obraz dorazí zkosený nebo bez barvy

Diagonální schody, několikanásobně posunutí duchové, stupně šedi s barevným nádechem: to není problém
formátu OBS a dialog vlastností kamery to nedokáže opravit. Příčinou je **nesoulad geometrie
mezi ringem a tím, kdo jej čte**: čtenář předpokládající jinou velikost (nebo krok řádku), než ring
skutečně zapisuje, čte každý snímek jako špatný výřez.

Od opravy zvětšování:

- ffmpeg zvětšuje proud **se zachováním poměru stran** na velikost ringu
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), takže obraz zůstane
  správný, i když kamera dodá něco jiného. Proud, který není 16:9, dostane **černé pruhy**
  doplněné dovnitř; do 1.1.8 byl místo toho roztažen (zdeformovaný obraz, nahlášeno 1. prosince 2026). Ostrost
  následuje velikost proudu; služba při prvním rozdílu zapíše do protokolu `Hinweis` s oběma velikostmi a směrem
  pruhů.
- Filtr čte hlavičku ringu a od verze 1.2.1 ohlašuje **přesně tu velikost, kterou ring zapisuje**
  (s návratem k 1280×720, dokud ring neběží). Pokud hlavička stále neodpovídá tomu, co filtr
  nabízí, vrátí **černou** a zapíše důvod, místo aby zobrazil posunutý obraz. Velikost změněná
  přes `--width/--height` se tedy projeví bez přeinstalace kamery.

Kontrola na počítači testera:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dva procesy `lunabridge-service.exe` (jeden v relaci 0 jako služba, jeden spuštěný ručně v
relaci 1) zapisují do stejného ringu a produkují roztržené snímky s posunutými pásy — to není
problém geometrie, ale dvojí provoz.

## Sestavení a test

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Hygiena relace (proč gimbal zůstává vzhůru)

Hlava se zaparkuje - namíří dolů, plochý/šedý obraz - kdykoli ji nic nedrží: to je
pohotovostní stav kamery a na aktuálním firmwaru už pouhé spuštění živého obrazu
ji nerozloží. Služba proto

* před každým spuštěním živého obrazu pošle **cmd 118 `{1:5}`** (znovu po každém opětovném připojení) a
  nikdy neposílá **118 `{1:1}`**, což je signál aplikace „složit pro album“;
* sama rozpozná zaparkovaný stav z dekódovaných snímků: `ParkedFrameDetector` sleduje
  rozptyl jasu a po ~50 plochých snímcích hlavu znovu probudí a restartuje živý obraz
  (omezeno na jeden pokus za 15 s; `--no-rewake` to vypne);
* při čistém ukončení pošle **cmd 2** (zastavit živý obraz), tak jak aplikace opouští relaci.

Kamera se stále zaparkuje podle vlastního časovače **Auto Power Off**, jakmile neběží žádná relace -
nastavte jej na zařízení na *Never*, pokud má hlava zůstat venku.

## Spuštění mock kamery (bez hardwaru)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Spuštění virtuální kamery (bez hardwaru)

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

Filtr čte ring (`LunaBridgeFrames`) a opakuje nejnovější snímek na
25 fps; když neběží žádný producent, dodává černou, místo aby zablokoval graf.
Smlouva mezi oběma stranami: `[0..4096) header + slots × (stride × height × 3/2)`
bajtů, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` a
struktura `RingHeader` ve filtru musí zůstat synchronní.

**Matice spotřebitelů (kdo zařízení skutečně vidí):** ffmpeg/DirectShow ✅ ověřeno.
Spotřebitelé pouze s Media Foundation (Chrome, Kamera Windows 11) nevidí filtr
pouze s DirectShow — proto existuje cesta virtuální kamery MF.

## Rozvržení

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

## Poděkování

Znalosti protokolu a veřejné odkazy:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP codec, P-256 + AES-GCM handshake (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — příručka protokolu, dokumentace živého náhledu a médií (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — naměřená ID příkazů a zachycená data.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — komunitní schéma protobuf.

## Podpora

LunaBridge je zdarma a zdarma zůstane. Pokud vás ušetřil telefonu ve smyčce, můžete
mi koupit kávu — to je to, co drží práci na protokolu v chodu:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licence

Apache-2.0 — viz [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
