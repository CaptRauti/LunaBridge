# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [**Magyar**](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Válasszon a hat beépített képi stílus közül, vagy importáljon egy .cube fájlt. Állítsa be a hatás erősségét (0–100 %) a virtuális kamera és az NDI kimenetén.

**Az Ön Insta360 Luna Ultra kamerája hétköznapi Windows-kameraként — Wi-Fi-n keresztül, rögzítőkártya, HDMI és a
képbe bevont telefon nélkül.** Kép *és* vezérlés egyszerre a PC-n, abban a szoftverben, amelyet már
használ: gimbal, zoom objektív-választással, expozíció, fehéregyensúly, felvétel, Deep Tracking, élő előnézet.

> Független projekt. Nem áll kapcsolatban az Insta360-nal (Arashi Vision Inc.), és az nem támogatja.
> Az „Insta360" és a „Luna" az Arashi Vision Inc. védjegyei,
> itt kizárólag azonosításra szolgálnak. Insta360 SDK-t nem használ.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge Windows alatt" width="640">
</p>

## Mit nyújt Önnek

**Az Ön kamerája minden alkalmazásban, amelyet már használ.** Az élő kép virtuális kameraként
(Media Foundation és DirectShow), valamint NDI-forrásként megy ki — Teams, Zoom, OBS, a Windows Camera alkalmazás,
Chrome/Edge, vMix. Rögzítőkártya, HDMI és telefon nélkül.

**Teljes vezérlés az íróasztaltól.** Gimbal (pan/tilt), zoom-sáv objektív-választással (nagylátószögű 1–15×, tele
4.5–22.5×), tele-ablak, expozíció és fehéregyensúly, felvétel indítása/leállítása és Deep Tracking — a
kliensből, nem a kamera telefonos alkalmazásából.

**Rögzített pozíciók egyetlen gombnyomásra.** Hat előbeállítás kameránként (pan, tilt, zoom-fokozat és objektív együtt)
a `Ctrl+1` … `Ctrl+6` kombinációkon, plusz egy helyi HTTP-végpont, amelyet a Stream Deck vagy a Bitfocus Companion
vezérelhet.

**A felvétel a kamerán fut, nem a PC-n.** Indítás és leállítás a kliensből; a fájl a kamera saját kártyájára kerül
az ott beállított értékekkel, és az élő kép közben tovább fut
(mérve: változatlanul ~30 fps).

**Az utolsó másodpercek nem vesznek el.** A **Replay mentése** (`Ctrl+Shift+R`) a memóriából a lemezre írja
az utolsó másodperceket — anélkül, hogy hozzányúlna a kamerához, és anélkül, hogy megszakítaná a felvételt.

**Követés, amelyet ellenőrizni tud — és egy pont, amelyet a kamera magától tart.** Az indítás/leállítás úgy viselkedik,
mint a joystick gomb megnyomása, és az alkalmazásbeli előnézet pirosan rajzolja a követési téglalapot. Deep Tracking
közben a követett személy az Insta360 alkalmazás **kilenc rögzített pozíciójának** egyikére kerül — vagy bármely pontra,
amelyet **képkockatörtekben** (`±0.45`) állít be —, és a **kamera a saját szabályozókörével tartja ott**. A **Pásztázás**
simán mozog két mentett pozíció között; egy kézi mozgás vagy a követés bekapcsolása szünetelteti, ugyanaz a gomb folytatja.

**Akkumulátor, kártya és hőmérséklet egy pillantásra.** Az állapotsor azt mutatja, amit a kamera valójában jelentett —
töltöttség, hálózati táp, szabad hely, hátralévő felvételi idő, érzékelő-hőmérséklet —, vagy „még nincs jelentés a
kamerától" a kitalált 0 % helyett, és narancssárgára vált 15 % alatti akkumulátornál, csaknem tele
kártyánál vagy forró érzékelőnél.

**Videók a kártyáról anélkül, hogy kivenné.** A videóböngésző (**Felvételek…**) listázza a
kamera memóriakártyáján lévő videókat — dátum, hossz, méret —, és a kamera saját Wi-Fi fájlszolgáltatásán
keresztül letölti őket. A kártyán semmi nem változik: nincs törlés, nincs felülírás.

**Élesebb kép ott, ahol Ön dönti el.** A Lanczos-felskálázás, a GPU-dekódolás, az élesítés és a zajcsökkentés
profilként kapcsolható be kameránként (Szolgáltatás és kapcsolat → Képminőség). A kamera 720p-t küld
Wi-Fi-n; ha egyszer, rendesen felskálázzák, mielőtt az alkalmazás látja, az jobban néz ki, és kevesebb CPU-t igényel.

**Három felület — minden feladathoz egy.** Az *Asszisztens* előre teszi azt a három dolgot, amit valójában csinál
(felvétel, az utolsó másodpercek mentése, a fej beigazítása), és minden mást a *Továbbiak* alá hajt; a *Cockpit* a
teljes tábla kamerához, képhez, diagnosztikához és naplóhoz tartozó fülekkel; a *Studio* a vezérlést a bal
és a nagy előnézetet a jobb oldalon tartja. A **színvilág** (Windows szerint, Világos, Sötét) megjegyződik, a sötét
címsávokat is beleértve.

**Felügyelet nélkül is fut.** A szolgáltatás indításkor csatlakozik a kamera mentett Wi-Fi hálózatához, és percenként
egyszer megismétli a csatlakozást, amíg nem érkezik kép; ha a képkockák percekre leállnak, újjáépíti a
munkamenetet, és a parkolt fej automatikusan felébred.

**Két kamera, két adapter, két forrás.** Minden Luna Ultra saját Wi-Fi-adaptert és saját
szolgáltatást kap — két virtuális kamera és két NDI-forrás, egymástól függetlenül rögzítve. Két szög
váltó és második PC nélkül.

**Ingyenes és nyílt.** Apache-2.0, nincs Insta360 SDK, nincs fiók, nincs telemetria. Windows 10 2004+ vagy
Windows 11, 64 bites, **.NET telepítése nem szükséges** — a csomag saját futtatókörnyezetet tartalmaz. Az alkalmazásbeli **Súgó**
internet nélkül is működik (végül is a kamera Wi-Fi-hálózatán van), és a **Naplók exportálása (ZIP)** egyetlen
fájlba gyűjti mindazt, amire egy támogatási kéréshez szükség van.

## Miért érdemes támogatni

A Luna Ultra remek kamera, amely egyébként csak az Insta360 telefonos alkalmazásával beszél — ez a projekt
a PC-nek adja meg. Itt mindent valós hardveren mértek meg tippelés helyett: a streamet
szétszedték, a parancsokat a kamerán próbálták ki, és az ebben a README-ben szereplő számok azok, amelyek
visszajöttek (lásd az [Állapot](#status) részt). Ez egy egyszemélyes projekt, nincs mögötte gyártó, és szándékosan
független marad.

Ha megspórol Önnek egy rögzítőkártyát, egy második embert a kamera mellett vagy egy tönkretett felvételt, adhat
valamit vissza:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — e repó honlapjának hivatkozása.
- **Csillagozza meg, és mondja el másoknak.** Egy ilyen eszköznél a csillag a reklám.
- **Jelentse, mi romlik el, és hogyan fut a konfigurációja.** Egy napló-ZIP és egy leírás többet ér egy tippnél —
  a más hardverekről érkező jelentések az egyetlen módja annak, hogy az itteni számok őszinték maradjanak.

Minden technikai — telepítés, protokoll, architektúra, mérések — alább található.


## Letöltés és telepítés

Windows 10 2004+ vagy Windows 11, 64 bites. **.NET telepítése nem szükséges** — a csomag
saját futtatókörnyezetet tartalmaz.

1. Töltse le a `LunaBridge-<version>-win-x64.zip` fájlt a
   [legújabb kiadásból](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Csomagolja ki egy állandó mappába, és futtassa az **`Install.cmd`** fájlt (egy UAC-üzenet).
3. Csatlakozzon a kamera Wi-Fi hozzáférési pontjához (`Luna Ultra … OSC`), és indítsa el a **LunaBridge Client**
   alkalmazást — vagy nyomja meg a **Wi-Fi csatlakoztatása** gombot a kliensben. Ha a kamera már mentett Wi-Fi-profil,
   a szolgáltatás magától csatlakozik hozzá, amint elindul, és az eredményt a naplóba írja.

> **Fontos: kameránként egy Wi-Fi-kapcsolat.** A LunaBridge **egy** Wi-Fi-adapterhez kötődik
> (`--if-index`), és állandóan fenntartja a kapcsolatot a kamera hozzáférési pontjával. Erre használjon egy
> **második** adaptert (egy USB Wi-Fi-sticket), és hagyja a kamerának. Aki a kamerát a PC egyetlen Wi-Fi-adapterén
> keresztül párosítja, elveszíti annak az adapternek az internetét: a Windows nem lehet
> egyszerre az Ön otthoni/irodai hálózatában és a kamera hálózatában ugyanazon az adapteren.
> Lásd: [Két kamera, két adapter](#two-cameras-two-adapters).

Válassza ki a kamerát az alkalmazásában:

| Felhasználó | Eszköz |
| --- | --- |
| Teams, Camera alkalmazás, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, régebbi Win32 alkalmazások | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` a 2. kamerához (NDI; az ingyenes NDI runtime szükséges, lásd [NDI-kimenet](#ndi-output)) |

A kliensben: a **Naplók exportálása (ZIP)** egyetlen fájlba gyűjti a grafikus felület naplóját, a beállításokat, mindkét
kamera állapotát, az adapter/hálózat tényeit és a szolgáltatás naplóit, támogatási kérésekhez.
A **Frissítések keresése indításkor** (plusz az *Ellenőrzés most*) új kiadásokat tölt le a GitHubról, az
**Eltávolítás** pedig eltávolítja a szolgáltatást és a virtuális kamerát. A
**Fej élő mozgatása a csúszka tartása közben** beállítás hatására a gimbal közvetlenül követi a csúszkát —
nélküle a fej csak elengedéskor mozdul.

**Jó tudni:** a szolgáltatás indításkor magától csatlakozik a kamera mentett Wi-Fi-profiljához, és percenként egyszer
megismétli a csatlakozást, amíg nem érkezik kép — így a kamerát jóval a PC után is be lehet kapcsolni.
A **Wi-Fi csatlakoztatása** gomb a kliensben igény szerint ugyanezt teszi, a **Súgó** pedig egy hatlépéses útmutatót nyit meg
az alkalmazásban; a kamera Wi-Fi-hálózatán működik, ahol nincs internet.

A binárisok aláírás nélküliek, ezért a SmartScreen egyszer figyelmeztet — ez várható.
Lépésenkénti útmutató, diagnosztika és eltávolítás: [telepítési útmutató (angol)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Teljes használati kézikönyv (telepítéstől az eltávolításig, minden ablak és üzenet):
[**Felhasználói kézikönyv (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
mindkettő a kiadási archívumban és a kliens mellett a `help\` mappában található.

A kiadási archívum saját kezű újjáépítése:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Két kamera, két adapter

Minden Luna Ultra **saját Wi-Fi-adaptert** és **saját szolgáltatást** kap. Mindkét kamera a
`192.168.42.1` címen válaszol — az egyetlen, ami megkülönbözteti őket, az az adapter (`ifIndex`), amelyhez a szolgáltatás
kötődik.

1. Csatlakozzon az első kamerához az első adapterrel, futtassa az `Install.cmd` fájlt (1. kamera → `LunaBridge Virtual Camera`
   virtuális kamera).
2. Csatlakozzon a második kamerához a második adapterrel, majd futtassa a
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) szkriptet **emelt jogosultsággal**
   (2. kamera → `LunaBridge 2 Virtual Camera`).
3. A LunaBridge kliensben válassza ki a kamerát felül: a **Wi-Fi-adapter** sor mutatja, melyik
   hálózaton ül *az* a kamera (`WLAN 4 (ifIndex 46)`), így két kamera nem keverhető össze.

Ha két kamera osztozik egy adapteren, a párosítás meghiúsul, vagy a videokapcsolat megszakad — minden kamerának saját
kapcsolat kell.

## NDI-kimenet

Minden szolgáltatás a hálózaton **NDI-forrásként** is hirdeti a képét — külön szoftver nélkül, a
kamerától származó második stream nélkül:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

A gépnév-előtag az NDI runtime-tól származik, nem a LunaBridge-től. Szükséges hozzá az ingyenes NDI
runtime (NDI 5 vagy 6, az ndi.video oldalról) a szolgáltatást futtató gépen; enélkül a szolgáltatás
változatlanul fut, és a kliens **NDI:** sora `runtime not found` bejegyzést mutat — az e sor mellett lévő
**NDI runtime letöltése** gomb megnyitja a hivatalos oldalt. Csatlakoztatott vevő nélkül a
szolgáltatás egyetlen képkockát sem másol, és nem küld semmit — a ringet csak akkor olvassa, amikor egy vevő csatlakozik.
A `--no-ndi` kikapcsolja a kimenetet, a `--ndi-name` átnevezi (telepítő: `-NoNdi`, `-NdiName`). Részletek:
kézikönyv 17. szakasz. Az NDI-vevőknek a normál LAN/WLAN-hálózaton kell keresgélniük — nem a kamera saját
izolált AP-alhálózatán belül `192.168.42.0/24`.

## Képminőség (felskálázás, GPU-dekódolás, élesítés)

Tervezés, mérések és ami kimaradt: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

A kamera 720p-t küld Wi-Fi-n; a szolgáltatás HEVC-et dekódol, és NV12-képkockákat ír az osztott
ringbe, amelyet a virtuális kamera és az NDI olvas. **Hogyan** történik ez, a szolgáltatás egy beállítása, nem
rögzített kódútvonal:

| Szolgáltatás-kapcsoló | Értékek | Alapértelmezés |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= régi viselkedés) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | közzétett geometria (ring, virtuális kamera, NDI) | `1280` / `720` |

**Gyakorlati megjegyzés a `--hwdec cuda` kapcsolóhoz:** hardveres dekódolásnál a dekódolt képkockák a VRAM-ból a
rendszermemóriába másolódnak vissza (`hwdownload`), mielőtt elérnék az osztott `LunaBridgeFrames` ringet és az NDI-t. Egy
gyenge iGPU-n két `--hwdec`-kel futó kamera azt jelenti, hogy ez a visszaolvasás kétszer fut le ugyanazon a PCIe buszon — 720p30-nál
a tisztán CPU-s dekódolás (`off`) alacsonyabb buszterhelést és egyenletesebb képsebességet adhat, mint a `--hwdec`.

Minden az ffmpeg gyermekfolyamaton belül történik (a `-vf` lánc és a hwaccel opciók). Nincs új
natív függőség, nincs GPU-memória a ringben: az ffmpeg továbbra is pontosan egy NV12 képkockát ír a
célméretben a `pipe:1`-be.

**Az alapértelmezések bájtra pontosan a régi viselkedést állítják elő.** Egy egységteszt összehasonlítja a
`VideoPipelineOptions.Default` teljes argumentumlistáját a korábban keményen kódoltéval, így a „nincs
kiválasztva" nem változtathatja meg csendben a képet.

### Mit hoz (a fejlesztői gépen mérve, HEVC 720p → 1080p, CPU-idő képkockánként)

| Útvonal | CPU/képkocka |
|---|---|
| passthrough 720p (skálázás nélkül) | ~1.2 ms |
| CPU `scale` bilinear *(a régi útvonal)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ feltöltés/letöltés) | 0.9 ms |
| NVDEC-dekódolás + `scale_cuda` | 0.53 ms |
| szoftveres dekódolás + CPU lanczos | 8.5 ms |

Két őszinte megjegyzés. A felskálázás nem talál ki részleteket — a forrás 720p marad, és a nyereség *egy* jó
skálázási lépés Lanczos-sal egy második, olcsó lépés helyett a Teamsen vagy OBS-en belül, plusz CAS-élesítés
a Wi-Fi-tömörítés által hagyott puhaság ellen. A 1440p/2160p kimenet pedig nagyobbá, nem jobbá teszi a képet.

### Átkapcsolása

* **A kliensben:** *Szolgáltatás és kapcsolat → A szolgáltatás képminősége*, válasszon egy profilt, **Alkalmaz**. A gomb
  a `Set-LunaBridgeQuality.ps1` fájlt hívja meg, amely csak a minőségi jelzőket írja át a szolgáltatás
  regisztrációjában (`sc.exe config`), és újraindítja a szolgáltatást. A virtuális kamera regisztrációjához
  soha nem nyúl — újralétrehozása duplikált bejegyzéseket hagyna a Teamsben és a Zoomban. Az állapotkártya
  a **Képminőség:** alatt mutatja, mit jelent a szolgáltatás; egy túl régi szolgáltatás, amely nem ismeri a mezőt,
  nem jelent semmit, és az alkalmazás ezt mondja ki tippelés helyett.
* **Egy terminálban:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — a `-ResetQuality` eltávolítja az összes jelzőt, a `-DryRun` csak kiírja, a `-NoRestart` újraindítás nélkül ír.
* **Telepítéskor vagy frissítéskor:** az `Install-LunaBridge.ps1` ugyanazokat a kapcsolókat fogadja (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); a
  nélkülük végzett frissítés megtartja azt, ami a szolgáltatásban már megvolt.

A Windows jogosultságot (UAC) kér a profilváltáshoz, mert a szolgáltatás regisztrációja a
`HKLM\SYSTEM\CurrentControlSet\Services` alatt lakik. A profil is ott van, így túléli a frissítéseket, és
eltávolításkor a szolgáltatással együtt tűnik el.

### Miért követi a virtuális kamera

A `--width/--height` korábban csapda volt: a ring és a DirectShow-szűrő 1280x720-ra volt keményen kódolva, így egy
nagyobb ring azt jelentette, hogy minden képkocka eltolt szeletként olvasódott (átlós lépcsők, szellemképek, chroma
a luma síkban = szürkeárnyalat). A DirectShow-szűrő és a Media Foundation forrás is immár
a **ring fejlécéből** veszi a geometriát, és pontosan azt hirdeti, amit a szolgáltatás előállít, 1280x720-ra
esve vissza, amíg nem fut ring.

## Miért lehetséges ez

A kamera a saját Bluetooth- és Wi-Fi-protokollját beszéli. Ez a projekt a
**Windows oldalt** építi: egy háttérszolgáltatást, amely a kamerakapcsolatot birtokolja, és egy virtuális kamera
eszközt, amely azt fogyasztja.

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

* **Vezérlő szolgáltatás** — a gyártó. Birtokolja a rádiókapcsolatot, elvégzi az UCD2
  kézfogást, demultiplexeli az 1-es típusú médiaképkockákat, dekódol, és a képkockákat egy osztott
  ringpufferbe írja.
* **Virtuális kameraszűrő** — egy vékony DirectShow forrásszűrő, amelyet a
  `regsvr32` regisztrál. A fogyasztó alkalmazás folyamatán belül fut, és a képkockákat a
  ringpufferből olvassa. Ez ugyanaz a modell, amelyet az OBS Virtual Camera használ, és ezért
  jelenik meg a kamera minden DirectShow-fogyasztóban.
* **Videó-folyamat** — a dekódolási lépés egy ffmpeg gyermekfolyamat, amelyet a
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`) konfigurál. A jelzői szolgáltatás-beállítások
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); az alapértelmezések a
  korábbi keményen kódolt folyamat, amelyet egy egységteszt igazol. A kliens ezeket a
  *Szolgáltatás és kapcsolat → A szolgáltatás képminősége* alatt kapcsolja `Set-LunaBridgeQuality.ps1` révén.

**Hálózat:** egy **dedikált második Wi-Fi-adapter** csatlakozik a kamera hozzáférési pontjához, és
egy `192.168.42.0/24` útvonalat hordoz, így a fő adapter megtartja az internetet/LAN-t.

## Állapot

| Fázis | Hatókör | Állapot |
| --- | --- | --- |
| 0 | UCD2 codec, ellenőrző összeg, szimulált kameraszerver, protokolltesztek | ✅ kész |
| 1 | BLE-bootstrap (ébresztés, P-256/AES-GCM kézfogás, Wi-Fi-hitelesítő adatok) | ✅ ellenőrizve (valós kamera) |
| 2 | Wi-Fi csatlakozás a 2. adapteren + TCP-munkamenet | ✅ ellenőrizve (valós kamera) |
| 3 | Élő indítás, HEVC-demux, ellenőrzés a valós kamerán | ✅ ellenőrizve (valós kamera) |
| 4 | Dekódolás képkockákra, osztott memóriájú ring | ✅ ellenőrizve (valós kamera, 720p30) |
| 5 | DirectShow virtuális kameraszűrő | ✅ ellenőrizve (valós kamera, ffmpeg-rögzítés) |
| 6 | Szolgáltatás-csomagolás, konfiguráció, vezérlőcsatorna | ✅ telepített Windows-szolgáltatás, élő 720p30 |
| 7 | A felület átdolgozása, automatikus élő kép csatlakozáskor, gimbal-csúszkák, telepítő | ✅ kész (0.1.0 csomag kiadva) |
| 8 | Második kamera (adapterenként egy szolgáltatás), naplóexport (ZIP), automatikus frissítés, eltávolítás a felületről, élő csúszka | ✅ kész (1.1.0 csomag) |
| 9 | Automatikus Wi-Fi-csatlakozás a szolgáltatás indításakor, Wi-Fi-újracsatlakozás gomb, alkalmazásbeli súgó, kézikönyvek PDF-ben az archívumban | ✅ kész (1.1.5) |
| 10 | A Wi-Fi-csatlakozás ismétlése percenként, amíg nem érkezik kép (a kamerát később is be lehet kapcsolni) | ✅ kész (1.1.6) |
| 11 | Képromlás a virtuális kamerától: a szolgáltatás a ring méretére skáláz, a szűrő ellenőrzi a ring fejlécét, és eltolt kép helyett feketét ad vissza | ✅ kész (1.1.7) |
| 12 | A kiesés magától gyógyul: percekig nincs képkocka, a szolgáltatás magától újjáépíti a munkamenetet | ✅ kész (1.1.8) |
| 13 | Telepítő: a szóközöket tartalmazó `-WlanSsid` már nem töri el az 1. kamerát, és a `--if-index` túléli a szolgáltatás regisztrációját | ✅ kész (1.1.9) |
| 14 | Képarányt megtartó skálázás a ringbe (fekete sávok elnyújtott kép helyett) | ✅ kész (1.1.10) |
| 15 | A BLE-párosítás lefut ahelyett, hogy `hiba` hibával megszakadna | ✅ kész (1.1.11) |
| 16 | Az adapter-hozzákötés túléli az újraindítást (interfész-GUID az adapter szám helyett) | ✅ kész (1.1.12) |
| 17 | Zoom-sáv és objektív-választás (nagylátószögű 1–15×, tele 4.5–22.5×), tele-ablak | ✅ kész (1.1.13) |
| 18 | Kameravezérlés a PC-ről: felvétel, Deep Tracking, élő előnézet az alkalmazásban, és egy felvétel fájlneve | ✅ kész (1.1.14) |
| 19 | A virtuális kamera túléli a szolgáltatás újraindítását (az elavult ring lecserélődik, nem hal el az eszköz) | ✅ kész (1.1.15) |
| 20 | NDI-kimenet: minden szolgáltatás a saját NDI-forrásaként hirdeti a képét (OBS/DistroAV, vMix) | ✅ kész (1.1.15) |
| 21 | Képminőség a szolgáltatásban: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometria a ring fejlécéből, profilok a kliensben | ✅ kész (1.2.3) |
| 22 | Studio-vezérlés: hat PTZ-előbeállítás (kliens, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, felvétel- és NDI-tally-képkockák | ✅ kész (1.2.4) |
| 23 | Hardver-telemetria: akkumulátor, hálózati üzem, kártyahely, hátralévő felvételi idő és hőmérséklet az állapotsorban és a `/api/status` végpontban | ✅ kész (1.2.4) |
| 24 | Adapter-hozzákötés, második kör: a kapcsolat **minden** csatlakozási kísérlet előtt újra feloldja az interfész-GUID-ot (mérve 2026-12-05: ugyanaz a dongle az ifIndex 19-ről 20-ra került, a kapcsolat halott maradt, amíg a szolgáltatás újra nem indult); a Wi-Fi-adapter nélküli `--if-index` elutasításra kerül ahelyett, hogy „An invalid argument" hibával elhalna | ✅ kész (1.2.4) |
| 25 | Profil-hozzákötés a beállítási varázslóban: a **Profil hozzákötése csak ehhez az adapterhez** kizárólag a kiválasztott adapterre írja a kamera Wi-Fi-profilját (`interface=`, `user=all`, `autoSwitch=false`), és minden más vezeték nélküli adapterről törli (mérve 2026-12-05: az internetes adapter után már nem hordoz Luna-profilt, mindkét stream ismét 30 fps-sel) | ✅ kész (1.2.4) |
| 26 | A Wi-Fi Direct virtuális adapterek már nem szerepelnek az adapterlistában (vezeték nélküliként jelentkeznek, de soha nem hordozhatnak profilt), és a profil-hozzákötés a **kiválasztott** adapterhez képest takarít a tárolt GUID helyett — különben a korábban hozzákötött adapter megtartotta a kamera profilját | ✅ kész (1.2.4) |
| 27 | A geometria-kapcsolók a saját **Geometria alkalmazása** gombjukra hatnak (korábban addig nem írtak semmit, amíg meg nem nyomták a minőségi blokk Alkalmaz gombját, ami „nem működik" benyomást keltett), és egy elnevezett előbeállítás-hely már nem zárja be a klienst (egy formátummintában lévő `{}` kivételt dobott a kirajzolás közben) | ✅ kész (1.2.5) |
| 28 | Videóböngésző: a **Felvételek…** gomb listázza a kamera memóriakártyáján lévő videókat (`GET_FILE_LIST` cmd 13 a **futó** szolgáltatás-munkameneten keresztül, `.mp4` + `.lrv` egyetlen felvétellé összevonva), lekéri a méretet egy range-fejléccel (`HEAD` `405`-tel válaszol), egyenként letölti őket a kamera fájlszolgáltatásán keresztül, és egy megszakadt fájlt `.part`-ként hagy, ahelyett hogy egy fél MP4-et teljesnek adna ki (mérve 2026-12-06: 53.4 MB bájtpontosan, `cmd 38` hallgatott → dátum a fájlnévből) | ✅ kész (1.2.6) |
| 29 | Pásztázás és követési eltolás: sima mozgás két előbeállítás-hely között (100 ms-os lépések a ténylegesen eltelt időből, a kényszerített szünet elvetésre kerül, a pásztázás megáll minden kézi mozgásnál és a követés bekapcsolásakor) plusz egy kompozíciós eltolás **képkockatörtekben** (±0.45) Deep Tracking közben (`/api/patrol/*`, `Patrol`/`TrackingOffset` a `/api/status` végpontban) | 🟡 pásztázás a kamerán mérve (2026-12-06: a fej egyenletesen mozog 0 ↔ 47° között ~9 s alatt = 6°/s, 3 s megállás mindkét végén, egy ciklus 22 s, a `/api/patrol/start` és a `/stop` egyaránt `200`) — a követési eltolás **újra lett dolgozva az 1.2.8-ban**: a pontot már nem egy kliensoldali szögciklus követi (az remegett), hanem magán a kamerán állítódik be (`cmd 244 SET_PRESET_COMPOSITION`, egy pont a személy **közepéhez** plusz az alkalmazás markere `0.0591 × 0.1051`), amely aztán a saját ciklusával tartja; kilenc rögzített pozíció, mint az alkalmazásban, szabad csúszkák képkockatörtekben; az eszközön mérve 2026-12-07 (cél `0.267/0.447` → motívum középpontja `0.295/0.454`, a felső sor a képkocka széléhez szorítva egy magas személynél) (1.2.8) |
| 30 | Instant replay a PC-n: az utolsó másodpercek a szolgáltatás memóriájában ülnek, és egy gomb megnyomására klipbe íródnak (`--replay-seconds`, **Replay mentése** gomb vagy `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` a `/api/status` végpontban); remux MP4/hvc1 formátumba újrakódolás nélkül | ✅ a kamerán kiváltva (2026-12-06, `--replay-seconds 15`): a klip 14.95 s / 448 képkockát tartalmaz, és hibamentesen dekódol (hvc1, 1280×720, 29.97 fps); eközben a pufferműködés egy hibája került elő, amely mostanra javítva van — a `Take()` a legújabb kulcsképkockától indult az ablakon belüli legrégebbi helyett, így a klip csak 0.0 s / 1.3 s-ot tartalmazott (1.2.8) |

| 31 | Felület: három elrendezés (**Asszisztens** — három nagy gomb elöl, a többi a *Továbbiak* alatt —, **Cockpit** — a teljes tábla kamera/kép/diagnosztika/napló fülekkel —, **Studio** — vezérlés balra, nagy előnézet jobbra), egy **színvilág** (rendszer/világos/sötét, sötét címsávok, az első ablak előtt alkalmazva) és az **Alapértelmezések visszaállítása** minden beállítási ablakban (csak annak az ablaknak a mezői, a kamerakapcsolat megtartva, csak *Mentés* esetén íródik) | ✅ kész (1.2.8) |
| 32 | Párosítás és WLAN-hozzákötés: párosítás után a kamera Windows WLAN-profilja **pontosan egy** adapterhez kötődik, és minden másról eltávolításra kerül; a cél-adapteren lévő idegen kameraprofil jelzésre kerül ahelyett, hogy csendben felhasználnák (mindkét kamera `192.168.42.1`, csak az adapter különbözteti meg őket); a sikert a profilok tárolójának újraolvasása dönti el, mert a netsh akkor is „sikeres"-t jelent, ha semmi nem mentődött. Két felülethiba javítva vele: a kamera váltása újraköti az előnézetet (korábban az előző kamera tovább festett az osztott képbe, míg az újnak még nem volt állapota — a 2. kamera képe az 1. kamera profiljában, miközben annak a szolgáltatása állt), és a **Naplók exportálása** immár a láblécben is ott van a *Frissítések keresése* és az *Eltávolítás* mellett (mindhárom elrendezésben elérhető) | ✅ kész (1.2.9) |

A 0–5. fázisok egy valódi Luna Ultra kamerán ellenőrizve: BLE-bootstrap és Wi-Fi-csatlakozás
a valós hardveren, majd élő HEVC-demux, dekódolás (720p30) az
osztott ringbe és ffmpeg-rögzítés a DirectShow virtuális kamerából.

**Több kamera működik:** mindegyik a saját szolgáltatásával a saját adapterén — lásd
[Két kamera, két adapter](#two-cameras-two-adapters); a tervezés a
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md) fájlban.

## Amikor a kép ferde vagy színtelen

Átlós lépcsők, többszörösen eltolt szellemképek, szürkeárnyalatos kép színárnyalattal: ez nem
OBS-formátumprobléma, és a kamera tulajdonságai párbeszédablak sem tudja megoldani. Az ok a **geometriai eltérés
a ring és az azt olvasó között**: egy olvasó, amely más méretet (vagy sorméretet) feltételez, mint amit a ring
ténylegesen ír, minden képkockát rossz szeletként olvas.

A skálázási javítás óta:

- az ffmpeg **képarányt megtartva** skálázza a streamet a ring méretére
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), így a kép
  akkor is helyes marad, ha a kamera valami mást szolgáltat. Az 16:9-től eltérő stream **fekete sávokat**
  kap; az 1.1.8-ig ez helyette elnyújtva jelent meg (torz kép, jelezve 2026. december 1-jén). Az élesség
  a stream méretét követi; a szolgáltatás egy `Hinweis` bejegyzést ír mindkét mérettel és a sávok irányával az első
  alkalommal, amikor eltérnek.
- a szűrő olvassa a ring fejlécét, és az 1.2.1 óta **pontosan azt a méretet hirdeti, amelyet a ring ír**
  (1280×720-ra esik vissza, amíg nem fut ring). Ha a fejléc továbbra sem egyezik azzal, amit a szűrő
  kínál, **feketét** ad vissza, és naplózza az okot az eltolt kép megjelenítése helyett. A `--width/--height`
  révén megváltoztatott méret ezért a kamera újratelepítése nélkül érvényesül.

Ellenőrzés a tesztelő gépén:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Két `lunabridge-service.exe` folyamat (az egyik a 0. munkamenetben szolgáltatásként, a másik kézzel indítva az
1. munkamenetben) ugyanabba a ringbe ír, és szétszakadt képkockákat hoz létre eltolt sávokkal — ez nem
geometriai probléma, hanem kettős működés.

## Fordítás és tesztelés

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Munkamenet-higiénia (miért marad ébren a gimbal)

A fej leparkol - lefelé néz, lapos/szürke kép - , amikor semmi nem tartja: ez
a kamera készenléti állapota, és a jelenlegi firmware-en egy puszta start-live már nem
hozza ki belőle. Ezért a szolgáltatás

* **cmd 118 `{1:5}`** parancsot küld minden start-live előtt (újra minden újracsatlakozás után), és
  soha nem küldi a **118 `{1:1}`** parancsot, amely az alkalmazás „összecsukás az albumhoz" jelzése;
* maga állapítja meg a parkolt állapotot a dekódolt képkockákból: a `ParkedFrameDetector` figyeli
  a luma szórását, és ~50 lapos képkocka után újraébreszti a fejet, és újraindítja az élő képet
  (15 s-onként egy kísérletre korlátozva; a `--no-rewake` kikapcsolja);
* **cmd 2** parancsot (élő kép leállítása) küld tiszta leállításkor, ahogy az alkalmazás elhagy egy munkamenetet.

A kamera azonban a saját **Auto Power Off** időzítőjére továbbra is leparkol, amint nem fut munkamenet -
állítsa azt *Never*-re a készüléken, ha a fejnek kint kell maradnia.

## A szimulált kamera futtatása (hardver nélkül)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## A virtuális kamera futtatása (hardver nélkül)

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

A szűrő olvassa a ringet (`LunaBridgeFrames`), és a legfrissebb képkockát ismétli
25 fps-sel; futó producer nélkül feketét ad, ahelyett hogy megakasztaná a gráfot.
A két oldal közötti szerződés: `[0..4096) fejléc + slotok × (stride × height × 3/2)`
bájt, magic `'LBR1'` — a `src/LunaBridge.Core/Video/FrameRing.cs` és a
szűrőben lévő `RingHeader` struktúra szinkronban kell maradjon.

**Fogyasztói mátrix (mi látja valójában az eszközt):** ffmpeg/DirectShow ✅ ellenőrizve.
A csak Media Foundation-alapú fogyasztók (Chrome, Windows 11 Camera) nem látnak egy
csak DirectShow-s szűrőt — erre való az MF virtuális kamera útvonala.

## Elrendezés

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

## Köszönetnyilvánítás

Protokoll-ismeretek és nyilvános hivatkozások:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP codec, P-256 + AES-GCM kézfogás (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokoll-kézikönyv, live-view és médiadokumentáció (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — mért parancs-azonosítók és rögzítések.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — közösségi protobuf-séma.

## Támogatás

A LunaBridge ingyenes, és az is marad. Ha megspórolt Önnek egy telefont a képben, meghívhat
egy kávéra — ez tartja mozgásban a protokollmunkát:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licenc

Apache-2.0 — lásd [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
