# LunaBridge — Felhasználói kézikönyv

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [**Magyar**](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Válasszon a hat beépített képi stílus közül, vagy importáljon egy .cube fájlt. Állítsa be a hatás erősségét (0–100 %) a virtuális kamera és az NDI kimenetén.

Válasszon stílust, kapcsolja ki az összehasonlítást, majd kattintson az „Apply to virtual camera and NDI” gombra. A szerkesztéshez kattintson a „Disable output and edit” gombra. Ha nem kapcsolja ki korábban, a stílus a szolgáltatás újraindításáig aktív marad a kimeneten. A képellenőrző segédeszközök csak az előnézetben láthatók.

Ez a kézikönyv a **telepítéstől a futó képig vezető teljes utat** tárgyalja: a kamera párosítása,
csatlakozás a Wi-Fi-jéhez, a kép betáplálása az OBS-be/Teamsbe, a fej mozgatása, egy második kamera, az
automatikus frissítés, a hibaelhárítás és az eltávolítás. A LunaBridge **1.1.5** és újabb verzióira érvényes.

* Nyomtatható példány: `User-Manual.pdf` (a ZIP-ben, e fájl mellett található)
* Rövid telepítési útmutató: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architektúra és fázisállapot: [`README.md`](../README.md)

---

## 1. Mi a LunaBridge

Az **Insta360 Luna Ultra** élő képét HEVC-folyamként küldi a **saját Wi-Fi** hálózatán
(`192.168.42.1`, TCP `6666`). A LunaBridge ezt a folyamot egy **második Wi-Fi adapteren** fogadja,
a GPU-n dekódolja, és **virtuális kameraként** teszi közzé.

| Kamera útvonal | Az alkalmazásoknak megjelenő név | rendeltetése |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, régebbi Win32-alkalmazások |

Mindkét útvonal ugyanazt a képet mutatja. Válassza azt az eszközt, amelyet az alkalmazás felkínál.

Két program vesz részt benne:

* **Windows-szolgáltatás** (`lunabridge-service.exe`) — tartósan birtokolja a kamerakapcsolatot. Bejelentkezett
  felhasználó nélkül fut, és rendszerindításkor automatikusan elindul.
* **Vezérlő felhasználói felület** (`LunaBridge.Client`) — állapot, párosítás, fejcsúszkák, naplók, frissítések. Az
  ablak bármikor bezárható — **a kép megmarad**, mert a szolgáltatás tovább fut.

---

## 2. Rendszerkövetelmények

| | | |
|---|---|---|
| Operációs rendszer | Windows 10 **2004 vagy újabb** (19041-es build) vagy Windows 11, 64 bites |
| Lemez | ~1 GB szabad hely a `C:` meghajtón (program, ffmpeg, runtime) |
| Jogosultságok | **Rendszergazda csak a telepítéshez** (szolgáltatás + virtuális kamera) |
| Wi-Fi | **két** Wi-Fi adapter — lásd az alábbi megjegyzést |
| .NET | **nem szükséges** — az alkalmazások magukkal szállítják a futtatókörnyezetüket |

> **Fontos: kameránként egy Wi-Fi adapter.** A LunaBridge **egy** adapterhez kötődik (`--if-guid`,
> a `--if-index` tartalék megoldás) és tartósan fenntartja a kapcsolatot a kamera hozzáférési pontjával. Használjon
> **második** adaptert (USB Wi-Fi stick), és azt kizárólag a kamera számára hagyja. Ha a kamerát a
> PC egyetlen Wi-Fi adapterén párosítja, az az adapter elveszíti az internetkapcsolatát — a Windows nem lehet
> egyszerre az otthoni/irodai hálózatban és a kamera hálózatában.
>
> **A kötés az adapter illesztőfelület-GUID-ját követi, nem a számát.** A Windows minden indításkor
> újra kiosztja a számot (`--if-index`) — újraindítás, illesztőprogram-újratelepítés vagy az USB-stick
> újbóli bedugása után ugyanaz az adapter hirtelen másikat viselhet, és a szolgáltatás már nem találja
> („kein Adapter mit ifIndex …", a kép fekete marad). A GUID nem változik. Ezért a telepítő
> mindkettőt beírja a szolgáltatásba; egy régebbi telepítést, amely csak a `--if-index` értéket ismeri,
> a következő futáskor magától frissít.

---

## 3. Telepítés

1. Töltse le a `LunaBridge-<version>-win-x64.zip` fájlt a
   [kiadási oldalról](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Csomagolja ki egy **állandó** mappába, pl. `C:\Tools\LunaBridge-1.1.5`
   (ne a `Temp` mappába — az eltávolítási információ oda mutat).
3. Kattintson duplán az **`Install.cmd`** fájlra, és erősítse meg a **UAC**-kérést.

A telepítő ellenőrzi a csomagot (SHA256), átmásolja a fájlokat a `C:\ProgramData\LunaBridge` helyre
(almappák: `app`, `client`, `bin`; a beállítások és a naplók is ott találhatók), regisztrálja a Windows-szolgáltatást
és a virtuális kamerát, valamint Start menü és asztali parancsikonokat hoz létre. Egy **Alkalmazások és szolgáltatások**
bejegyzés is megjelenik. Nincs második hely: a program teljes egészében a
`C:\ProgramData\LunaBridge` mappából fut, és a parancsikonok is oda mutatnak.

> **SmartScreen.** A bináris fájlok aláírás nélküliek (nincs kódaláírási tanúsítvány). A Windows az első indításkor
> „ismeretlen kiadó"-t jelez → **További információ → Futtatás mindenképp**. Ez várható.

A telepítő kétnyelvű (német/angol, a Windows megjelenítési nyelve szerint) és megismételhető:
**a ZIP-ből történő újbóli telepítés a frissítési útvonal** (lásd §12).

---

## 4. Első indítás

Sorrend: **adapter → párosítás → csatlakozás → kép**. A kép, amint a kapcsolat feláll, megjelenik.

### 4.1 A kamera Wi-Fi-kártyájának kiválasztása

1. Kapcsolja be a kamerát (akkumulátorral, nem csak töltésre).
2. Indítsa el a **LunaBridge Client** alkalmazást (Start menü) → **Beállítások…**
3. A **„Wi-Fi-kártya a kamerakapcsolathoz"** blokkban válassza a **második** adaptert.
   A „Csak vezeték nélküli kártyák mutatása" elrejti a LAN/Bluetooth elemeket, az „Újratöltés" újraolvassa a listát.
4. **Mentés**. A főablak **Wi-Fi adapter** sora most a kiválasztott adaptert mutatja, annak
   `ifIndex` értékével együtt — ez a „ez a kamera ezen az adapteren van" leképezés.

Ugyanezen ablak alján a **Nyelv** váltja a felületet (német/angol); a módosítás
az ablak újbóli megnyitása után lép érvénybe.

Kiválasztott Wi-Fi-kártya nélkül semmi sem csatlakozik: az állapotsor
„(nincs kiválasztva Wi-Fi-kártya — nyissa meg a beállításokat)" értéken marad.

### 4.2 A kamera párosítása (Bluetooth LE)

A **Beállítások** ablakban, a **„Kamera és párosítás (Bluetooth LE)"** blokkban:

| Mező/gomb | Jelentés |
|---|---|
| **BLE-név** | opcionális. A kamera csak a sorozatszámának végét hirdeti, pl. `9SVKRS`. Üresen hagyva = a `BE80` szolgáltatást kínáló legerősebb eszköz kerül kiválasztásra és az eszközinformációi alapján ellenőrzésre. |
| **Kamera SSID** | a kamera Wi-Fi-jének neve, pl. `Luna Ultra 9SVKRS.OSC`. A párosítás során állítódik be. |
| **Párosítás indítása** | BLE-n megtalálja a kamerát, és kiolvassa belőle az **SSID-t és a Wi-Fi-jelszót**, majd mindkettőt eltárolja. |
| **Mégse** | megszakít egy futó párosítási kísérletet. |
| **Szimuláció (kamera nélkül)** | rádió nélküli tesztfutás — kizárólag hibaelhárításhoz. |

**A kamera a saját kijelzőjén kéri a jóváhagyást — ott erősítse meg.** A párosítási napló ezután
pl. ezt mutatja: `Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`. A jelszó a
beállításokban tárolódik, és **nem** íródik a naplóba.

### 4.3 Csatlakozás

1. A főablakban nyomja meg a **Csatlakozás** gombot (indításkor automatikusan megtörténik).
2. Ha a kamera Wi-Fi-je még nincs csatlakoztatva, **a szolgáltatás indításkor maga csatlakozik hozzá** (lásd §7) —
   vagy nyomja meg a **Wi-Fi csatlakoztatása** gombot.
3. **Vezérlőcsatorna: csatlakozva (pipe '…')** és **Kép: fut … fps** igazolja a működést.
4. Válassza ki a virtuális kamerát az OBS-ben/Teamsben/Chrome-ban (§1) — a kép ott van.

---

## 5. A főablak

Az ablak a fejléc **Felület** pontja alatt háromféleképpen rendezhető el — **Asszisztens**, **Cockpit**
és **Studio** (mindhárom ugyanazokat a funkciókat kínálja; §25 végigveszi őket). Mellette a **színvilág**
kapcsoló **Windows szerint** / **Világos** / **Sötét** között vált, és az ablakkal együtt újrafesti a Windows címsávjait is.

E fejezet további része a **Cockpit** elrendezést írja le. A tartalma négy lap mögött van —
a **Kamera** lap a kameravezérlőket tartalmazza (állapot, kép, felvétel, követés és fej),
a **Kép** lap a képbeállításokat (§18), a **Diagnosztika** lap a kép és a
folyam állapotát, a **Napló** lap pedig a naplót. A szolgáltatás és a kapcsolat mezői a lapok **alatti**, saját
összecsukható csoportban vannak (az **Asszisztens** elrendezésben a három nagy gombon kívül minden a *Tovább* alatt
található).

### Az Asszisztens elrendezés

**Asszisztens** az előtérbe helyezi a három leggyakoribb műveletet:

| Gomb | Alcím |
|---|---|
| **Felvétel indítása** (vagy **Felvétel befejezése**, amíg fut) | *a kamera kártyájára* / *fut — itt befejezni* |
| **Az utolsó másodpercek mentése** | *instant replay az élő képből* |
| **A fej beigazítása** | *központosítás, ébresztés vagy preset behívása* |

Felettük egy állapotsor követi a kamerát — `Kamera ellenőrzése …`, `A(z) <name>. kamera készen áll — a kép <n> fps beállítással fut.`, `A(z) <name>. kamera csatlakozva — a kép még várat magára.` vagy
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Minden más — fej, presetek,
képútvonal, kapcsolat, diagnosztika és a napló — a **Tovább — fej,
presetek, képútvonal, kapcsolat, diagnosztika** kirekesztő alá van behajtva. A **Cockpit** az az elrendezés, amelyet e fejezet
további része leír; a **Studio** a vezérlést balra, a nagy előnézetet pedig jobbra teszi.

### Állapot

| Sor | Jelentés |
|---|---|
| **Szolgáltatás** | szolgáltatás állapota: `A Windows-szolgáltatás fut` / `A Windows-szolgáltatás leállt` / `Windows-szolgáltatás indítása …` / `Windows-szolgáltatás leállítása …` / `nincs Windows-szolgáltatás (fejlesztői build)` |
| **Vezérlőcsatorna** | ezen ablak kapcsolata a szolgáltatással: `csatlakozva (pipe '…')` vagy `nincs csatlakozva — indítsa el a szolgáltatást, majd kattintson a Csatlakozás gombra` |
| **Kép** | az aktív kamerapálya gyűrűmérete, képkockasebessége és kiírt képkockái (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Fejszög** | a legutóbb beolvasott fejpozíció (`roll 0,0° · pitch 0,0° · yaw 0,0°`); az első „Szögek beolvasása" előtt ez áll: `(not in status — query with "Read angles")` |
| **Wi-Fi adapter** | a kötött adapter + `ifIndex` — ez különbözteti meg a két kamerát; kiválasztás nélkül `(nincs kiválasztva Wi-Fi-kártya — nyissa meg a beállításokat)` |
| **Kamera** | párosított kamera (név/sorozatszám) vagy `(nincs párosítva)` |
| **NDI** | az NDI-kimenet állapota: `aktív (1 receiver)` / `aktív (waiting for receivers)` / `off` / `runtime not found` / `ismeretlen`. Amíg a futtatókörnyezet hiányzik, a sor melletti **NDI runtime letöltése** gomb megnyitja a hivatalos oldalt (ndi.video). Részletek: §17. |
| **Hardver** | amit a **kamera maga** jelent: `akkumulátor 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Csak a jelentett értékek jelennek meg — ha a kamera még nem küldött semmit, `még nincs jelentés a kamerától` áll 0 helyett. A sor **narancssárgára** vált 15 % alatti akkumulátor, csaknem tele kártya vagy magas érzékelőhőmérséklet esetén (a felvétel piros, a figyelmeztetés narancssárga — ne keverje össze őket). Ugyanezek az értékek megjelennek a `GET /api/status` válaszban, amíg a helyi vezérlővégpont be van kapcsolva. Részletek: §20. |
| **Képminőség** | amit a szolgáltatás **ténylegesen** kiszámít: `off`, vagy pl. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. A jelzők a szolgáltatás regisztrációjában élnek, és csak a szolgáltatás ismeri őket — az alkalmazás csak tükrözi itt őket. Egy túl régi szolgáltatás, amely nem ismeri a mezőt, `ismeretlen (régebbi szolgáltatás)` értéket jelent a kitalált sor helyett. Részletek: §18. |

### Kép

* **Kijelző visszaadása** — visszaadja a kamera kijelzőjét; az élő kép szünetel.
* **Kép visszahozása** — visszahozza az élő képet a kijelző visszaadása után.
* Megjegyzés az ablakban: a kamera kijelzője és az élő kép kölcsönösen kizárják egymást a jelenlegi
  LunaBridge-buildben. Hogy a **kettő egyszerre** lehetséges-e, ezen projektszakasz **nyitott ellenőrzési pontja**
  (a kamera Android-alkalmazása mindkettőre képes; a LunaBridge esetében még nem mérték). Részletek: §9.

### Felvétel és követés

| Elem | Hatás |
|---|---|
| **Felvétel indítása** / **Felvétel leállítása** | felvétel **a kamerán**, az ott beállított értékekkel — az élő kép tovább fut. A **Felvétel:** sor `kész`, `felvétel folyamatban: <name>, <n> s` (piros lámpa), leállítás után pedig `Felvétel mentve: <path>` értéket mutat — az az útvonal **a kamerán** van, nem a PC-n. |
| **Deep Tracking indítása** / **Deep Tracking leállítása** | mint egy gombnyomás a kamera joystickján: a kamera maga keresi a motívumot és követi. A **Deep Tracking:** sor `off` vagy `aktív <values>` értéket mutat. |

### Élő előnézet az alkalmazásban

* **Előnézet megjelenítése** a kameraképet **az ablakon belül** jeleníti meg (ugyanazok a képkockák, mint az OBS-ben, de
  anélkül, hogy bármit kiküldene). Az előnézet ugyanazt a képmemóriát olvassa, mint a virtuális kamera,
  ezért a folyam, az előnézet és a felvétel egyszerre fut; a követett téglalap piros színnel rajzolódik fölé.
  Kép nélkül ezt írja: `még nincs képmemória a szolgáltatástól`.

Felvétel, Deep Tracking és előnézet részletesen: §10.

### Szolgáltatások és kapcsolat (szolgáltatás, kapcsolat, képminőség, geometria)

Ezek a gombok és mezők a **Cockpit** és **Studio** elrendezésben a lapok alatti **Szolgáltatások
és kapcsolat — szolgáltatás, kapcsolat, képminőség, geometria** összecsukható csoportban találhatók; az
**Asszisztens** elrendezésben a *Tovább* alatt. A mellettük lévő **Diagnosztika** lap a kép és a folyam állapotát mutatja.

| Gomb/mező | Hatás |
|---|---|
| **Kamera IP** | alapértelmezés `192.168.42.1` — csak akkor módosítsa, ha a kamera más címen válaszol. |
| **Csatlakozás** | összekapcsolja ezt az ablakot a futó szolgáltatással (indításkor automatikus). |
| **Wi-Fi csatlakoztatása** | a kamera adapterét visszahelyezi a kamera Wi-Fi hálózatára a Windows Wi-Fi-beállításainak megnyitása nélkül (a mentett Windows-profil használatával). A szolgáltatás ezt már indításkor megpróbálja — a gomb egy később megszakadt kapcsolathoz van. |
| **Szolgáltatás indítása** / **Szolgáltatás leállítása** | elindítja/leállítja a Windows-szolgáltatást (az indításhoz rendszergazdai jogok kellhetnek). Ha már fut, nem történik semmi. |
| **Kép újraindítása** | vészhelyzeti segítség, ha a kép lefagy. |
| **Kép leállítása** | tisztán befejezi az élő közvetítést — a kamera visszakapja a kijelzőjét. |
| **A szolgáltatás képminősége** | kész profilok legördülő listája (720p mint korábban, 1080p Lanczos, CAS-élesítéssel/élesítés nélkül, GPU-val/GPU nélkül, 1440p), valamint az **Alkalmaz** gomb. A lista a szolgáltatás **tényleges** állapotára van állítva: csak akkor van előválasztva, ha a folyamat *és* a képméret pontosan megegyezik egy profillal; egyébként semmi nincs kiválasztva, és az alatta lévő sor azt írja, amit a szolgáltatás jelent — egy tévesen előválasztott profil egy olyan beállításra vonatkozó állítás lenne, amely nem fut. Az **Alkalmaz** rendszergazdai jogokat kér (UAC), újraindítja a szolgáltatást (a kép néhány másodpercre kiesik), és csak a **telepített** verzióhoz érhető el. Részletek: §18. |

**Kameránként egy példány.** A szolgáltatás általában automatikusan fut a háttérben.

### Kamerafej

Húzza el a csúszkát, és engedje el — a fej arra a pozícióra áll. A csúszkák a **kért**
értékeket tartják, a felette lévő szögsor a **tényleges** pozíciót mutatja.

| Elem | Jelentés |
|---|---|
| **Pan** | −180° … +180°. A 0° előrefelé, a ±180° hátrafelé. Kb. −58° és −120° között egy **tiltott szektor** van (végállás); az azon túli értékek (egészen −180°-ig, bal hátsó) közvetlen kattintással érhetők el. |
| **Tilt** | −60° … +90°. −60° alatt a fej a végállásába ütközik, ezért a csúszka ott ér véget. |
| **Objektív** | **Nagylátószögű** vagy **Teleobjektív** — melyik van felszerelve. A teleobjektív a **teljes** zoom-tartományt eltolja: 4.5× … 22.5× az 1× … 15× helyett. A csúszka tartománya és lépcsőpontjai ehhez igazodnak. A kijelzés az objektív saját skáláján marad; a szolgáltatás átváltja a kamera számára (tele 4.5× / 9× / 13.5× / 18× / 22.5× → 3× / 6× / 9× / 12× / 15×), különben a kamera nem fogadja el az értéket. |
| **Zoom** | 1× … 15× a nagylátószögű objektívnél, 4.5× … 22.5× a teleobjektívnél. A kamerának rögzített lépcsőpontjai vannak (nagylátószögű 1× / 2× / 3× / 6× / 12× / 15×, tele 4.5× / 9× / 13.5× / 18× / 22.5×); közte a tartomány **folytonos**. Ugyanaz a parancs, mint az alkalmazás zoomsávja (cmd 9). Az objektív fokozatosan mozog, nem ugrik — az alatta lévő sor a **kamerából visszaolvasott** értéket mutatja, addig olvasva, amíg be nem áll. A tartományon kívüli értékeket a kamera **figyelmen kívül hagyja**, nem korlátozza — ezért ér véget ott a csúszka. |
| **Zoom 1×** (**Zoom 4.5×** a teleobjektívnél) | vissza a zoom-tartomány elejére — arra az értékre, amelyre a kamera maga esik vissza módváltáskor. |
| **Szögek beolvasása** | visszaolvassa az aktuális pozíciót a kamerából. |
| **Közép (0°/0°/0°)** | a középső pozícióba mozgatja. |
| **Fej ébresztése** | felébreszti az alvó fejet. Az alvó fej **figyelmen kívül hagyja a pozícióparancsokat**, és képtelenségeket jelent — előbb ébressze fel, aztán olvasson. |
| **A fej élő mozgatása, amíg a csúszkát tartja** | a fej húzás közben követ (max. ~20 parancs/s); a jelölő nélkül csak elengedéskor mozdul. |

A roll (forgatás) **nem rendelkezik funkcióval** ezen az eszközön.

### Napló

Minden művelet és minden szolgáltatásválasz, beleértve a Wi-Fi-automatizálást is. A **Törlés** kiüríti a
panelt, az **Automatikus görgetés** a legfrissebb sort tartja láthatóan.

### Verzió, frissítés, naplók, eltávolítás, súgó

| Elem | Hatás |
|---|---|
| **Verzió** | telepített build (az EXE melletti `VERSION` fájlból). |
| **Frissítések keresése indításkor** / **Ellenőrzés most** | a legújabb buildet keresi a GitHubon, és kérésre telepíti (§12). |
| **Súgó** | megnyitja az alkalmazáson belüli rövid útmutatót: hat lépés a képig, Wi-Fi súgó, hibaelhárítás — valamint gombokat ehhez a kézikönyvhöz PDF-ben és ahhoz a mappához, amelyben található. Internet nélkül is működik, azaz a kamera WLAN-jában is. |
| **Naplók exportálása (ZIP)…** | a GUI-naplót, a beállításokat, a kamera állapotát, az adapter-/hálózati tényeket és a szolgáltatásnaplókat **egyetlen ZIP-fájlba** gyűjti — ez a támogatási kérés melléklete. |
| **Eltávolítás…** | eltávolítja a szolgáltatást és a virtuális kamerát; a `C:\ProgramData\LunaBridge` mappában lévő beállítások megmaradnak. |

---

## 6. Második kamera (saját adapter, saját szolgáltatás)

Minden Luna Ultra **saját Wi-Fi adaptert** és **saját szolgáltatást** kap; mindkét kamera
`192.168.42.1`, csak az adapter (`ifIndex`) különbözteti meg őket.

1. Párosítsa a második kamerát a **második** adapterrel (beállítások, §4.1/§4.2).
2. Futtassa a **`Zweite-Kamera.cmd`** fájlt a ZIP-ből **rendszergazdaként**.
   Csak az **adapterindexet** kéri (alapértelmezés `46` = `WLAN 4`) és a **második kamera
   SSID-jét** (Enter = a mentett Windows-profilokból levezetve). Ez létrehozza a
   **`LunaBridge 2`** szolgáltatást a `LunaBridge 2 Virtual Camera` virtuális kamerával.
3. A kliensben a tetején válthat a kamerák között (**Kamera kezelése:**) — a **Wi-Fi adapter** sor
   mutatja, melyik kamera melyik adapteren van.

> Két kamera **egy** adapteren nem működik: a Windows adapterenként csak egy hálózatban lehet.
> A kapcsolat ilyenkor megszakad, vagy a párosítás nem vezet sehová.

A repository-ból (fejlesztés) ez a
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) a `-IfIndex` és `-WlanSsid` kapcsolókkal.

---

## 7. Wi-Fi-automatizálás és megszakadt kapcsolatok

A szolgáltatás birtokolja a kamerakapcsolatot — a PC újraindításain keresztül is.

**A szolgáltatás indításakor:**

1. A kamera Wi-Fi-je **már csatlakozva van** → nincs teendő, a napló jelzi
   („… ist auf 'WLAN 3' bereits verbunden.").
2. **Nincs csatlakozva**, és az SSID ismert (`--wlan-ssid`, a telepítő állítja be a
   párosításból) → csatlakozik a **mentett Windows-profilhoz**, és a szolgáltatás vár a kapcsolatra
   (alapértelmezés szerint legfeljebb 20 s, `--wlan-timeout-ms`).
3. **Nincs** beállítva SSID → a szolgáltatás a mentett Windows-profilokból vezeti le. Ha **két** kamera-
   hálózat van mentve, **nem találgat** — a napló mindkettőt felsorolja, és megnevezi a váltást:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Futás közben — az automatizálás ismétlődik:**

Az indításkori csatlakozás csak az első kísérlet. **Amíg nem érkezik kép**, a szolgáltatás
**percenként egyszer** újrapróbálja (`--wlan-retry-sec`, alapértelmezés `60`; a `--no-wlan-retry` kikapcsolja) — így
később is bekapcsolhatja a kamerát anélkül, hogy bármit megnyomna. Amíg a kép fut, a szolgáltatás
nem kérdez semmit, és nem ír semmit.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Csak a futás **első** hibája hozza a teljes utalást; az ismétlések csak az okot nevezik meg
(ez a kézikönyv nem ismétli önmagát percenként). Amint működik, a csatlakozott sor megjelenik a
naplóban — a kép most már jöhet.

**Ha a kapcsolat később megszakad**, a főablak **Wi-Fi csatlakoztatása** gombja újracsatlakoztatja —
a Windows Wi-Fi-beállításai nélkül. A hálózatnak **egyszer manuálisan csatlakozva** kellett lennie: a Windows
az első párosításkor menti a profilt, és csak az ilyen profilokhoz tud a szolgáltatás csatlakozni.

**Üzenetek a naplóban** (a fontosak — pontosan úgy, ahogy az ablakban megjelennek):

| Üzenet | Jelentés / mit tegyen |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | csatlakozás folyamatban. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | minden rendben, nincs teendő. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | a csatlakozás sikerült. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | a kamera soha nem csatlakozott manuálisan ezen az adapteren (vagy az SSID el van írva). A felsorolt hálózatoknak a kamerához kell tartozniuk — különben rossz Wi-Fi-kártya van kiválasztva. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | az adapter hiányzik/le van tiltva, vagy másik PC-be van dugva. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | a kamera ki van kapcsolva, hatótávolságon kívül van, vagy a hozzáférési pontja még nem áll fel. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | párosítson (§4.2), vagy adja meg az SSID-t. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | a Windows elutasította a csatlakozást (pl. sérült profil) — csatlakozzon a hálózathoz egyszer manuálisan, majd próbálja újra. |

A **szolgáltatás** ugyanezt az automatizálást a saját naplójában jelenti (`C:\ProgramData\LunaBridge\logs`,
`[wlan ]` előtaggal). E sorok közül kettő fontos a beállításhoz, mert indításkor történnek, és
**nem** jelennek meg az ablakban:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

További szolgáltatássorok: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Az automatizálás **nem helyettesíti a Windows beállításait**: meglévő profilokat használ, de nem hoz
létre egyet sem. Az első párosítás után már nincs szüksége a Windows Wi-Fi-listájára.
Kapcsolja ki a `--no-wlan` kapcsolóval.

---

## 8. Futás a felhasználói felület nélkül (a szolgáltatás kézzel)

A szolgáltatás rendes Windows-alkalmazás, és közvetlenül elindítható:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

A fő kapcsolók:

| Kapcsoló | Jelentés |
|---|---|
| `--ip` | kamera címe, alapértelmezés `192.168.42.1` |
| `--if-index` | **Wi-Fi adapter ehhez a kamerához** — nélküle két kamera nem különböztethető meg. Csak tartalék: a szám újraindítás után megváltozhat |
| `--if-guid` | **stabil adapterkötés** — ugyanazon adapter illesztőfelület-GUID-ja (`Get-NetAdapter \| fl InterfaceGuid`). Felülírja a `--if-index`-et; ha az adapter hiányzik, az index érvényesül |
| `--wlan-ssid` / `--wlan-profile` | csatlakozás a kamera hálózatához (profil) indításkor |
| `--wlan-timeout-ms` (alapértelmezés 20000) / `--no-wlan` | a csatlakozás várakozási ideje / az automatizálás kikapcsolása |
| `--wlan-retry-sec` (alapértelmezés 60) / `--no-wlan-retry` | a csatlakozás ismétlése futás közben / nincs ismétlés |
| `--ffmpeg` | a `ffmpeg.exe` útvonala (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuális kamera |
| `--no-vcam` | csak folyam/dekódolás, virtuális kamera nélkül (diagnosztika) |
| `--log <file>` | naplófájl |
| `--no-rewake` | a fej újraébresztési automatizálásának kikapcsolása (§11) |
| `--no-stall` / `--no-stall-wake` | lefagyásfigyelő ki / ébresztési létra nélkül (§9) |
| `--stall-rebuild <n>` | n sikertelen kísérlet után a TCP-munkamenet újjáépítése (alapértelmezés 6 ≈ 30 s, `0` = ki) |
| `--seconds <n>` | kilépés n másodperc után (0 = tovább fut) — tesztekhez |

`--service` nélkül ugyanez az EXE konzolfolyamatként fut, és a felhasználói felület által vezérelhető marad.

---

## 9. Kijelző és élő kép

* A **Kijelző visszaadása** felszabadítja a kamera kijelzőjét, a **Kép visszahozása** visszaveszi azt.
* Élő kép indításakor a szolgáltatás a **118 `{1:5}`** parancsot küldi (a fej kinyitása), és **soha** nem
  118 `{1:1}` (az alkalmazás „összecsukás az albumhoz”).
* **Ha a fej mégis parkol** (készenlét, lapos/szürke kép), a szolgáltatás maga ismeri fel a dekódolt
  képkockákból (`ParkedFrameDetector`), és újra felébreszti a fejet — legfeljebb 15 másodpercenként egy kísérlet.
  Letiltás: `--no-rewake`.
* **Ha a kép lefagy, miközben a vezérlőcsatorna tovább válaszol** (a `service.log`-ban a `frames=` számláló
  megáll, `connected=True`, és a kamera minden parancsra ACK-kal válaszol), akkor az élő kép
  **a kamera belsejében** akadt el — nem a ring, nem a virtuális kamera, nem a Wi-Fi. A szolgáltatás
  magától fokozza, 5 másodpercenként egy lépést: `cmd 1`, a harmadik kísérlettől az ébresztési létra is
  (226/248/118), és a `--stall-rebuild`-től (alapértelmezés: a hatodik kísérlet, azaz kb. 30 s után) a
  **TCP-munkamenet eldobásra és újjáépítésre kerül**. Csak egy új munkamenet építi újjá a kamera élő útját
  (mérés: 2026-12-01: egy hatperces fagyás megszűnt, amint egy friss munkamenet felállt). Minden lépés
  `[stall]` sorral kerül a naplóba (§14); letiltás: `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* A kamera emellett a saját **Auto Power Off** időzítője szerint is parkol, amikor nem fut munkamenet —
  állítsa azt a készüléken *Never*-re, ha a fejnek kint kell maradnia.
* **Nyitott ellenőrzési pont:** hogy a kamera kijelzője és az élő kép lehetséges-e **egyszerre**.
  Bizonyított, hogy a kamera Android-alkalmazása mindkettőt egyszerre tudja; a LunaBridge esetében ez még
  nincs megmérve. Az ügyfél jegyzete **készüléktulajdonságként** fogalmazza meg („A kamera saját kijelzője
  és az élő videó kölcsönösen kizárják egymást a készüléken — a kamera így készült, és a
  hivatalos alkalmazás is ugyanígy viselkedik.”) — eddig csak a **LunaBridge**-megállapítás
  megalapozott; magára a készülékre vonatkozó állítás nyitott marad, amíg meg nem mérik.

---

## 10. Felvétel, mély követés és élő előnézet

Ez a három vezérlő a **kamerát** irányítja, nem a PC-t. A szolgáltatáson (§5, „vezérlőcsatorna”) keresztül
mennek — a kamera saját alkalmazására **nincs** szükség. Két kamera esetén mindig arra vonatkoznak, amelyik
felül ki van jelölve: jelölje ki a kamerát, nyomja meg a **Csatlakozás** gombot, majd használja a gombokat.

### Felvétel

| Elem | Hatás |
|---|---|
| **Felvétel indítása** | elindítja a felvételt **a kamerán**; az élő kép tovább fut |
| **Felvétel leállítása** | befejezi, és jelenti a fájlnevet; a fájl a kamerán marad |
| **Felvétel:** | állapotsor lámpával: `kész` (lámpa szürke), `felvétel folyamatban: <name>, <n> s` (lámpa **piros**), leállítás után `Felvétel mentve: <path>` (lámpa szürke) |

* **A felvétel a kamerán fut, az ott beállított értékekkel** (felbontás, képsebesség,
  formátum). A LunaBridge csak „indítás”/„leállítás” parancsot küld — az alkalmazásban **nincsenek**
  felvételi beállítások. Ha 4K-t vagy más képsebességet szeretne, állítsa be a kamerán.
* **Az élő kép és a felvétel nem zárják ki egymást** (mérés: 2026-12-04: változatlan ~30 fps
  felvétel közben, a munkamenet fennmarad). Az OBS-be menő kép tovább fut.
* **A fájl a kamera memóriakártyáján van, nem a PC-n.** A megjelenített útvonal
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — szándékosan nem létezik a Windows fájl-
  rendszerében. Hogy megkapja: csatlakoztassa a kamerát USB-n, vagy használja a kamera saját alkalmazását.
* **A fájlnév külön üzenetként érkezik**, körülbelül három másodperccel a leállítási parancs **után** —
  nem annak válaszaként. Egy rövid ideig üres sor nem hiba.
* Ha nem fut felvétel, a leállítás `A felvétel nem fut (…)` üzenetet jelent; a parancs ekkor
  nem csinál semmit.

### Mély követés

| Elem | Hatás |
|---|---|
| **Mély követés indítása** | mint **egy gombnyomás a kamera joystickján**: a kamera maga keresi a motívumot, és követi |
| **Mély követés leállítása** | leállítja a követést |
| **Deep Tracking:** | `off` vagy `aktív <values>` a kamera által jelentett értékekkel (`x=0.43 y=0.32 w=0.11 h=0.25`, mind 0…1, a képhez viszonyítva) |

* **Érzékelés, nem kézi kijelölés.** A kamera objektum-/arcfelismeréssel találja meg a motívumot.
  A kézzel rajzolt téglalap (célpont kijelölése) más dolog, és itt nincs használatban.
* **Leállítás után a kamera tovább érzékel**, és jelent egy téglalapot — de **már nem követi a
  motívumot**. Az állapotsor visszavált `off`-ra. Ha a „jön egy téglalap” jelenséget „fut a követés”-ként
  olvassa, félreérti a leállított követést.
* Közvetlenül a csatlakozás után az indítás **túl korai** lehet; a kamera indoklással elutasítja
  (`A követés nem kapcsol be (…)`). Csak nyomja meg újra.
* A követett téglalap **piros keretként** rajzolódik az élő előnézetbe (lásd lent) — csak amíg a követés
  fut.

### Élő előnézet az alkalmazásban

* **Előnézet megjelenítése** a kamera képét **az ablakon belül** jeleníti meg (kb. 230 px magas) — hogy
  OBS-re váltás nélkül ellenőrizhesse a kompozíciót, az élességet és a követést.
* Az előnézet **ugyanazt a képmemóriát olvassa, amelyet a virtuális kamera használ**; **nem intéz második
  képkérést** a kamerához (a kamera elutasítaná a második kérést). Ezért fut egyszerre a stream, az előnézet
  és a felvétel.
* Ha az áll, hogy `még nincs képmemória a szolgáltatástól`, akkor még nem épült fel kép — az előnézet és a
  stream együtt érkezik. A kép csak megjelenítésre kerül, **nem** kerül mentésre, és nem kerül továbbításra; amit
  az OBS/Teams kap, ugyanaz a képkockasorozat.
* A szolgáltatás naplósorai **németül** maradnak még az angol alkalmazásban is (`service.log`), pl.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Együtt élni a fejjel

* Alvó fej: először nyomja meg a **Fej ébresztése** gombot, majd a **Szögek beolvasása** gombot — a
  **visszaolvasott érték** a bizonyíték, nem a parancs nyugtája.
* Hosszabb tétlenség után a kamera magától parkol; a szolgáltatás a következő képnél felébreszti (§9).
* A pozíciók fokban értendők; elérhető a pásztázás −180…+180° (tiltott szektor −58…−120°),
  a billentés −60…+90°, a döntés funkció nélkül.

---

## 12. Frissítés

* **Automatikus:** az „Indításkor frissítések keresése” (alapértelmezés) a GitHub kiadási oldalát ellenőrzi. Ha
  újabb build létezik, letölti, ellenőrzi a **SHA256 ellenőrző összegét**, kicsomagolja az archívumot, és elindítja a
  telepítőt UAC-kal. Előtte a LunaBridge leáll, utána újraindul. A `C:\ProgramData\LunaBridge` mappában lévő
  beállítások megmaradnak.
* **Kézi:** töltse le az új ZIP-et, csomagolja ki, futtassa az `Install.cmd` fájlt — a telepítő felismeri a
  meglévő telepítést, és megőrzi az adapter-hozzárendelést (`--if-guid`, tartalékként plusz `--if-index`) és a Wi-Fi-
  célt (`--wlan-ssid`). Ha a meglévő telepítés csak a `--if-index` értéket ismeri, a telepítő
  ebből vezeti le a GUID-ot, amíg az adapter még e számon válaszol.
  A bájtazonos fájlokhoz nem nyúl hozzá, ezért működik a frissítés futó telepítés felett.
* **Eltérő ellenőrző összeg** → **semmi** nem települ (a sérült letöltések elleni védelem). Töltse le
  újra a ZIP-et a kiadási oldalról.

---

## 13. Eltávolítás

* **Eltávolítás…** az ügyfélprogramban (eltávolítja a szolgáltatást és a virtuális kamerát) **vagy**
* **`Uninstall.cmd`** a kicsomagolt ZIP-ből **rendszergazdaként** **vagy**
* **Alkalmazások és szolgáltatások** → *LunaBridge*.

A beállítások, a naplók és a tárolt kamerapárosítás a `C:\ProgramData\LunaBridge` mappában élnek, és
szándékosan megmaradnak — a teljes eltávolításhoz kézzel törölje azt a mappát.

---

## 14. Naplók, diagnosztika, támogatás

A **`Diagnose.cmd`** (a ZIP-ben) állapotjelentést gyűjt a PC-ről (Windows-build, szolgáltatások,
adapterek, virtuális kamera), és a szkript mellé írja. A **Naplók exportálása (ZIP)…** az ügyfélprogramban
emellett a GUI-naplót, a beállításokat, a kamera állapotát és a szolgáltatás naplóit is gyűjti.

Támogatási kéréshez kérjük, csatoljon **egy** export-ZIP-et, és adja meg:

1. melyik lépés hibázik (telepítés / párosítás / Wi-Fi / kép / virtuális kamera),
2. melyik kamera-build (sorozatszám) és melyik adapter (a `Wi-Fi adapter` sor),
3. a naplóüzenetet **szó szerint** — Wi-Fi-problémák esetén a §7-beli sort (a szolgáltatás németül naplóz).

---

## 15. Hibaelhárítás

| Tünet | Valószínű ok | Megoldás |
|---|---|---|
| `Control channel: not connected` | a szolgáltatás nem fut | **Szolgáltatás indítása** (rendszergazda), majd **Csatlakozás**. |
| Nincs kép az OBS-ben/Teamsben | rossz eszköz van kijelölve, vagy leállt a szolgáltatás | ellenőrizze az eszközlistát (§1), **Kép újraindítása**. |
| A kép fekete marad, a fej összecsukva | a kamera készenlétben | **Fej ébresztése**, állítsa az `Auto Power Off` értéket *Never*-re. |
| A párosítás nem talál semmit | a kamera ki van kapcsolva / a BLE foglalt / rossz név | kapcsolja be a kamerát, törölje a BLE-nevet, ismét **Párosítás indítása**. |
| A párosítás sikerül, de nincs kép | a kamerahálózat nincs csatlakozva | nyomja meg a **Wi-Fi csatlakoztatása** gombot, ellenőrizze a §7-beli naplósorokat. |
| A Wi-Fi kiesik készenlét után | adapter energiatakarékosság | Eszközkezelő → **Energiagazdálkodás**: törölje a „Számítógép kikapcsolhatja az eszközt” jelölőnégyzetet. |
| Eltűnik az internet, miközben a kamera fut | a kamera az egyetlen Wi-Fi-adapteren van | használjon **második adaptert** (§2). |
| A második kamera nem ad képet | ugyanaz az adapter, ugyanaz a ring | saját adapter + saját szolgáltatás (§6). |
| Frissítés után hiányzik a virtuális kamera | a szűrő nincs regisztrálva | futtassa újra az `Install.cmd` fájlt (rendszergazda). |
| A kép ferde, többszörösen megkettőződött, szürke (OBS/Teams/Zoom) | a kamerastream és a ring mérete eltért — a szűrő fix 1280×720-ra készült | **Telepítse a frissítést** (§12): az 1.1.7-től a szolgáltatás a ring méretére skálázza a streamet (1.1.8-ig nyújtva — lásd a következő sort). Ha a ring továbbra sem egyezik, a szűrő **feketét** mutat az eltolt kép helyett, és a `service.log` megnevezi mindkét méretet („WARNUNG: Ring liefert …”) — exportálja a naplókat (§14). |
| A kép lefagy, a vezérlőcsatorna válaszol, a `service.log`-ban a `frames=` megáll | a kamera nem ad videót ezen a munkameneten — az élő útja elakadt (nem Wi-Fi-, ring- vagy szűrőprobléma) | Az **1.1.8**-tól a szolgáltatás kb. 30 másodpercet vár, és maga építi újjá a TCP-munkamenetet (§9); ez előtt **Kép újraindítása** vagy a szolgáltatás újraindítása. Nyom: `[stall]` sorok a naplóban (§14). |
| A kép oldalra nyújtva vagy függőlegesen összenyomva (rossz képarány az OBS-ben/Teamsben/Zoomben) | a kamera nem 16:9-et streamel (pl. 4:3 vagy álló), míg a ring és a szűrő fix 1280×720-ra áll. Az **1.1.8**-ig az ffmpeg keményen **nyújtotta** a streamet 1280×720-ra | **Telepítse az 1.1.10-et** (§12): a szolgáltatás képarányt megtartva skáláz, a maradékot pedig **fekete sávokkal** tölti ki — a kép ekkor helyes, oldalt (vagy fent/lent) feketével. Nyom: `[stat ] Hinweis: Kamera streamt WxH …` a `service.log`-ban (§14). |
| Semmi sem világos | — | **Naplók exportálása (ZIP)…** és a §14. |

---

## 16. A csomagban lévő fájlok

| Fájl | Rendeltetés |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | telepítés / eltávolítás (rendszergazda) |
| `Install-LunaBridge.ps1` | a telepítő, amelyet az `Install.cmd` hív |
| `Zweite-Kamera.cmd` | létrehozza a második szolgáltatást a második kamerához |
| `install-lunabridge2.ps1` | a mögötte lévő szkript (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | a PC állapotjelentése |
| `Set-LunaBridgeQuality.ps1` | egy szolgáltatás képminőségének módosítása (kapcsolók + újraindítás); ezt hívja az alkalmazás **Alkalmaz** gombja is (§18) |
| `VERSION` | a csomag verziója (az ügyfélprogram is megjeleníti) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | ez a kézikönyv PDF-ben |
| `README-INSTALL.md` / `.en.md` | rövid telepítési útmutató |
| `THIRD-PARTY.md` / `.en.md` | a mellékelt harmadik féltől származó összetevők licencei |
| `payload\\` | programok, ffmpeg, virtuális kamera; a `payload\\client\\help\\` tartalmazza azokat a PDF-eket, amelyeket a Súgó gomb megnyit |
| `payload\\checksums.sha256` | a csomag összes fájljának ellenőrző összege (a telepítő ez alapján ellenőriz) |

## 17. NDI-kimenet (OBS, vMix, DistroAV)

Minden szolgáltatás emellett **NDI-forrásként** hirdeti a képét a hálózaton — nincs szükség külön
szoftverre, nincs második stream a kamerától. A forrás neve

    SZÁMÍTÓGÉPNÉV (LunaBridge)        1. kamera
    SZÁMÍTÓGÉPNÉV (LunaBridge 2)      2. kamera

A zárójel előtti név a Windows gépneve; az NDI runtime-tól származik, nem a
LunaBridge-től. Pontosan ezt a karakterláncot választja az OBS-ben (DistroAV/NDI) vagy a vMixben.

**Költség:** nincs, amíg senki sem nézi. Csatolt fogadó nélkül a szolgáltatás egyetlen képkockát sem
másol, és semmit nem küld; csak amikor egy fogadó csatlakozik, olvassa a ringet. Figyelje a főablak **NDI:** sorát:

| Megjelenítés | Jelentés |
|---|---|
| `aktív (1 receiver)` | egy fogadó csatlakozva, a képkockák áramlanak |
| `aktív (waiting for receivers)` | a forrás hirdetve, senki sem nézi |
| `off` | az NDI-kimenet letiltva (`--no-ndi`) |
| `runtime not found` | hiányzik az NDI runtime ezen a PC-n (ingyenes a ndi.video oldalról) |
| `ismeretlen` | a szolgáltatás régebbi ennél a funkciónál |

**Feltétel:** az ingyenes NDI runtime (NDI 5 vagy 6, „NDI Runtime” a ndi.video oldalról) azon a gépen,
amely a szolgáltatást futtatja. Nélküle a LunaBridge változatlanul működik — csak az NDI-sor jelenti
`runtime not found`. Amíg ez a helyzet, a főablak az NDI-sor mellett megjeleníti az **NDI runtime letöltése**
gombot; ez megnyitja a hivatalos letöltési oldalt (ndi.video). Az NDI Tools tartalmazza a runtime-ot,
és ingyenes. Az NDI-fogadóknak a normál LAN/WLAN hálózaton kell keresniük — nem a kamera saját izolált
AP-alhálózatán belül (`192.168.42.0/24`).

**Letiltás vagy átnevezés** — a virtuális kamera nevéhez hasonlóan telepítéskori beállítás:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # nincs NDI-forrás
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # más forrásnév
```

Argumentumok nélkül az NDI **be van kapcsolva**, és a virtuális kamera nevét viseli (`--vcam-name`), azaz
`LunaBridge` vagy `LunaBridge 2`. A beállítás a szolgáltatás regisztrációjában él; a későbbi módosítás
azt jelenti, hogy rendszergazdaként újra le kell futtatni a telepítőszkriptet.

**Két kamera, két forrás:** az 1. és a 2. kamera külön szolgáltatásként fut, külön ringgel
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — ezért jelenik meg két független NDI-eszköz az OBS-ben,
amelyek külön-külön felvehetők.

## 18. Képminőség (skálázás, GPU, élesítés)

A kamera **720p-t küld Wi-Fi-n**. A szolgáltatás HEVC-et dekódol, és NV12 képkockákat tesz abba a közös
ringbe, amelyből a virtuális kamera, az előnézet és az NDI olvas. Az, hogy *hogyan* teszi ezt, szolgáltatás-
beállítás: az alapértelmezés pontosan az eddigi viselkedés, kérésre pedig Lanczosszal skáláz,
a GPU-n dekódol, és kontrasztadaptívan élesít.

| Kapcsoló | Értékek | Alapértelmezés |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= régi viselkedés) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | bejelentett méret (ring, virtuális kamera, NDI) | `1280` / `720` |

**Fej feletti rögzítés és tükrözés (`--flip`, `--mirror`).** A `--flip on` 180°-kal elforgatja a képet —
a fejjel lefelé, tartóra vagy gémre rögzített kamerákhoz. Ez valódi elforgatás, nem tengelytükrözés: a
szolgáltatás `hflip,vflip` értéket számol. A `--mirror on` vízszintesen tükröz (`hflip`), teleprompter- és
tükör-elrendezésekhez. Mindkettő a közös ring **előtt** történik, így egyszer számolódnak ki, és utána egyszerre
helyesek a virtuális kamerához, az NDI-hez és az előnézethez — nem háromszor.

Az alkalmazásban a két kapcsoló a **Szolgáltatások és kapcsolat → Képgeometria** alatt található („180°-os elforgatás
(fej feletti vagy gémrögzítés)” és „Vízszintes tükrözés”), közvetlenül alattuk a **Geometria alkalmazása** gombbal. A skálázáshoz és az
élesítéshez hasonlóan a szolgáltatás regisztrációjához tartoznak, de külön gombjuk van: a **Geometria
alkalmazása** **csak** a `--flip`/`--mirror` értékeket írja, és újraindítja a szolgáltatást (UAC) — a méret, a felskálázás és az
élesítés változatlan marad, mert a szkript átveszi a nem megadott kapcsolókat a
meglévő regisztrációból. A fenti minőségblokk **Alkalmaz** gombja a geometriát a kiválasztott profillal együtt
írja. Mindkét gomb újraindítja a szolgáltatást, és rendszergazdai jogokat igényel. Amíg
a futó szolgáltatás geometriája ismeretlen, a kapcsolók zárolva vannak — jobb békén hagyni őket,
mint véletlenül törölni egy meglévő elforgatást.

**A pan/tilt követi az elforgatást.** Elforgatott képnél az alkalmazás automatikusan megfordítja a csúszka és a preset
irányát, így a „balra” valóban balra megy. Tükrözött képnél a vízszintes tengely
fordított; 180°-nál mindkét tengely. Ez a csúszkákra, a nyílbillentyűkre és a presetekre vonatkozik — egy tárolt
preset mindig a kép ugyanazon pontjára állít, bármilyen geometria fut.

**Gyakorlati megjegyzés a `--hwdec cuda` értékről:** hardveres dekódolásnál a dekódolt képkockák a
VRAM-ból a rendszermemóriába (`hwdownload`) másolódnak vissza, mielőtt elérnék a közös `LunaBridgeFrames` ringet és az NDI-t. Gyenge
iGPU-n két `--hwdec`-kel futó kamera esetén ez a visszaolvasás kétszer fut le ugyanazon a PCIe buszon — 720p30-nál
a tiszta CPU-s dekódolás (`off`) alacsonyabb buszterhelést és egyenletesebb képsebességet adhat, mint a `--hwdec`.

**Módosítás az alkalmazásban:** *Szolgáltatások és kapcsolat → A szolgáltatás képminősége* → válasszon profilt → **Alkalmaz**.
A lista a **tényleges** állapotra van állítva (lásd §5): ha a folyamat *és* a méret sem felel meg egyetlen profilnak sem, semmi
nincs előre kijelölve, és az alatta lévő sor megmondja, mit jelent valójában a szolgáltatás. Az **Alkalmaz** rendszergazdai
jogokat igényel (UAC), és újraindítja a szolgáltatást — a kép néhány másodpercre kiesik. **Utána az előnézet,
a virtuális kamera és az NDI magától felveszi az új képméretet** — az alkalmazásnak nem kell
újraindulnia; az előnézet magától az új méretre épül újjá. A kamera bejegyzése a
Teamsben/OBS-ben megmarad; a virtuális kamera **nem** épül újjá, mert az újjáépítés
duplikált bejegyzéseket hagyna maga után.

**Módosítás terminálból** (ugyanaz a szkript, amelyet a gomb hív):

```powershell
# 1080p, Lanczos, GPU-dekódolás
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS-élesítés
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# megnézni, nem módosít semmit
.\Set-LunaBridgeQuality.ps1 -DryRun

# vissza az alapértelmezésre (720p, szűrők nélkül)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# újraindítás nélkül (az új kapcsolók a következő szolgáltatásindításkor lépnek életbe)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

A szkript **rendszergazdai jogokat** igényel (a szolgáltatás regisztrációjába ír). Csak
a minőségkapcsolókat módosítja; a kamera neve, a Wi-Fi-adapter, az NDI-név és minden más a regisztrációban
változatlan marad. A `C:\ProgramData\LunaBridge\quality.log` fájlba naplóz.

**Telepítéskor vagy frissítéskor** az `Install-LunaBridge.ps1` ugyanezeket a beállításokat fogadja (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Az
ezek **nélküli** frissítés megtartja, amije a szolgáltatásnak már volt — a beállítás túléli a frissítéseket,
és az eltávolítás a szolgáltatással együtt törli.

**Két őszinte megjegyzés.** A felskálázás nem talál ki részleteket: a forrás 720p marad, és a nyereség *egy* jó
skálázási lépés Lanczosszal a Teamsen vagy OBS-en belüli második, olcsó lépés helyett, plusz a CAS-élesítés
a Wi-Fi-tömörítés után maradó lágyság ellen. Az 1440p/2160p nagyobbá teszi a képet, nem
jobbá. A kapcsolóknak pedig **egyezniük kell** a ring képméretével — ezért olvassa a virtuális kamera
a méretet a ring fejlécéből, és pontosan azt hirdeti, amit a szolgáltatás előállít; a kézzel, szolgáltatás-újraindítás
nélkül módosított méret nem ad képet.

**Két kamera:** a beállítás minden esetben *egy* szolgáltatáshoz tartozik. A 2. kamerához a `LunaBridge2`
szolgáltatást válassza (`-ServiceName LunaBridge2`), vagy váltson kamerát az alkalmazás kameralistájában — a lista ekkor
annak a kamerának az értékeit mutatja.

---

## 19. Presetek, Stream Deck/Companion és tally

### Presetek (rögzített kamerapozíciók)

Hat slot kameránként. Minden slot egy gomb a tengelyek feletti sávban: a **bal kattintás behív**,
a **jobb kattintás** megnyitja a menüt (behívás, mentés/felülírás, átnevezés, törlés). Az **Aktuális pozíció egy Slotra…**
gomb a jelenlegi pozíciót egy kiválasztott slotra menti.

Egy preset a **pant, a tiltet, a zoom-fokozatot és az objektívet** jegyzi meg (nagylátószögű vagy tele). Az objektív vezérlődik először,
mert a teleobjektív eltolja a teljes zoom-tartományt — egy „6×” a nagylátószögű objektívvel utána más
képméretet jelent. A zoom-fokozat csak akkor kerül alkalmazásra, ha illeszkedik a bejelentett objektív tartományába;
egyébként a zoom változatlan marad, és a mozgás így is helyes.

**Ami tárolódik, az egy mérés.** Mentéskor az alkalmazás a kamera szögét olvassa vissza
a csúszka pozíciója helyett: a csúszka az utolsó *parancs*, és egy alvó fej soha
nem hajtotta végre. A gimbal kézi mozgatása után egyetlen preset sem egyezik többé a tényleges szöggel — a
slot kiemelése ekkor magától eltűnik, ahelyett hogy tovább világítana.

A presetek **a kamerához** tartoznak, nem a listához: a szolgáltatás pipe-neve alatt tárolódnak.
Két kamera ezért külön készlettel rendelkezik, és a kamera átnevezése a felületen nem veszíti el őket. A
`settings.json` fájlban élnek, a többi beállítás mellett.

| Gomb | Hatás |
|---|---|
| `Ctrl+1` … `Ctrl+6` | az 1–6. preset behívása (számbillentyűzeten is) |
| `Ctrl+R` | felvétel indítása/leállítása |

A gyorsbillentyűk addig működnek, amíg a főablak fókuszban van — bármelyik mező van is kijelölve.

### Helyi vezérlővégpont (Stream Deck, Companion)

Egy kis HTTP-szolgáltatás a **`127.0.0.1`** címen, alapértelmezésben **kikapcsolva**. A **Beállításokban**
kapcsolhatja be („Helyi vezérlővégpont”, alapértelmezett port **17823**). Kizárólag a loopbacken figyel, így
kívülről nem érhető el; egy portot megnyitó program csak kifejezett kérésre teszi ezt.

| Hívás | Hatás |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | preset behívása |
| `POST /api/recording/start` | felvétel indítása |
| `POST /api/recording/stop` | felvétel leállítása |
| `POST /api/recording/toggle` | felvétel váltása |
| `POST /api/tracking/toggle` | mély követés váltása |
| `POST /api/patrol/start` | a pásztázás indítása (a végpontok és a sebesség a beállításokból) |
| `POST /api/patrol/stop` | a pásztázás befejezése (nem szüneteltetés — egy távirányítónak nincs folytatás gombja) |
| `POST /api/patrol/toggle` | a pásztázás váltása |
| `POST /api/replay/save` | az instant replay puffer mentése |
| `GET /api/status` | állapot JSON-ként |

A válaszok JSON-ök — a hibák is, így a `curl | jq` nem akad meg egy HTML-oldalon. Egy ismeretlen útvonal
`404`-et ad, egy rossz ige `405`-öt (egy `GET /api/recording/start` nem kapcsol semmit), az 1–6-on kívüli preset
`400`-at. Az állapot ugyanabból a lekérdezésből származik, amelyet az ablak mutat; a parancsok azonnal frissítik, így egy
közvetlenül a `POST` utáni lekérdezés nem a korábbi állapotot jelenti. Azokat a mezőket, amelyeket a szolgáltatás nem ismer,
**elhagyja** a JSON-ből, ahelyett hogy `0`-t jelentene — az „ismeretlen” és a „0 %” különböző
állítások.

```powershell
# megnézés
curl.exe -s http://127.0.0.1:17823/api/status | jq

# a 3. preset behívása, felvétel váltása
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# pásztázás be, majd ki újra
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

A **Bitfocus Companionban** elég egy *Generic HTTP* gomb, amely `POST`-ot küld a
`http://127.0.0.1:17823/api/preset/3` címre; egy állapotmező a `GET /api/status` címet olvassa, és
pl. `Recording` vagy `Tally` értéket mutat. **Megjegyzés:** a `/api/replay/save` a pufferelt másodperceket egy klipbe írja a
lemezre — ehhez a **szolgáltatásnak** `--replay-seconds <seconds>` kapcsolóval kell futnia. Puffer nélkül a hívás
őszintén `409`-et válaszol okkal (`der Dienst läuft ohne Instant-Replay-Puffer`), ahelyett hogy
sikert jelentene; a kiírt útvonal a `Detail` mezőben van. Lásd a 24. fejezetet.

### Felvétel- és tally-jelzés

Az előnézeti képen az alkalmazás azt mutatja, amit a kamera és az NDI-fogadó jelent:

| Jelzés | Jelentés |
|---|---|
| piros keret + `REC` | a kamera felvételt készít |
| zöld keret + `PROGRAM` | egy NDI-fogadó adásban tartja a képet (OBS DistroAV, vMix, TriCaster) |
| narancssárga keret + `ELŐNÉZET` | egy NDI-fogadó előnézetben mutatja |

A tally a szolgáltatás NDI-küldőjében a `NDIlib_send_get_tally`-ból származik, és megjelenik
a `GET /api/status` válaszban is (`Tally` mező). Ha hiányzik az NDI runtime, vagy a szolgáltatás
nem mond semmit a tallyról, az alkalmazás **semmilyen** keretet nem mutat: a zöld keret itt
állítás lenne, a „senki sem rögzít” és a „nem tudom” pedig nem ugyanaz.

---

## 20. A kamera hardveres telemetriája (akkumulátor, SD-kártya, hőmérséklet)

A **Hardver:** sor az állapotsorban azt mutatja, amit a kamera magáról jelent — nem azt, amit a
LunaBridge feltételez:

| Érték | Forrás a kamerában |
|---|---|
| `akkumulátor 99 %` | 8195/8196 értesítés (`BatteryInfo.level`); skálamező nélkül az érték már százalék |
| `hálózatról` | `power_type = ADAPTER_` ugyanabban az üzenetben — ez a hálózati üzem |
| `akkumulátor 31 °C` | `BatteryInfo.temperature`, ha a kamera küldi |
| `SD szabad 100 GB / 128 GB` | a `cmd 166` válasza (`GetStorageResp`) vagy 8198 értesítés |
| `nincs SD-kártya`, `SD-kártya tele`, `SD-kártya formázatlan`, … | `card_state` ugyanabból a válaszból |
| `rögzíthető 1:30` | 8225 értesítés (`StorageEncRemainInfo.record_time`, 1. mező) |
| `kamera 38 °C` | 8214 értesítés (`TempState.value`), `forró!` jelzéssel `HIGH`/`HIGH_SHUTDOWN` esetén |

**Amit szándékosan nem mutatunk.** Ha a kamera még nem jelentett, a sor így szól:
`még nincs jelentés a kamerától` — nem 0. A különbség számít: egy jelentett 0 %-os akkumulátor
azt jelenti, „mindjárt lemerül”, egy hiányzó jelentés pedig azt, „nem tudom”. Egy kijelzés, amely
a kettőt összemossa, leállítana egy még futó felvételt. Ugyanezen okból a `GET /api/status`
**elhagyja** az ismeretlen mezőket, ahelyett hogy 0-ként vagy null-helyettesítőként küldené őket.

**Szín.** A sor **narancssárgára** vált, ha az akkumulátor 15 % alá esik, a kártya kevesebb mint
5 %-a szabad, a kártya állapota nem engedélyezi a felvételt, vagy a hőmérséklet `HIGH`-ot jelent.
A narancssárga figyelmeztetés; maga a felvétel **piros** (lásd 19. §). Egy vezérlőszkript ugyanezeket
az értékeket olvashatja a `/api/status` végpontról (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`,
`SdTotalBytes`, `SdRemainingSeconds`, `Temperature`).

**Miért van lekérdezve a kártyaszint.** Az akkumulátor magától érkezik (8195); a kártyaszint nem —
a 8198 értesítés csak változáskor indul (kártya be/ki, formázás), a fájl viszont felvétel közben
folyamatosan nő. Ezért a szolgáltatás 30 másodpercenként lekérdezi a `cmd 166`-ot, amíg a kapcsolat
áll, így az érték legfeljebb fél percnél régebbi.

**Az ellenőrzés állapota.** A mezőszámok és enumerációs értékek az APK-dumpból származnak; a dekóder
egy valós akkumulátorüzenet bájtpontos rögzítéséhez van rögzítve, és egységtesztek fedik
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). A megjelenített értékek összevetése egy
futó kamerával (akkumulátor, kártya, hőmérséklet) még hátravan — addig a sor csak azt mutatja,
amit jelentettek, de hogy a kamera ténylegesen minden értéket elküld-e, nincs mérve.

## 21. A kamera Wi-Fi-jének kötése pontosan egy adapterhez

A beállításokban a **Wi-Fi adapter** alatt van egy **Profil kötése csak ehhez a kártyához** gomb. Ez
a kamera Windows Wi-Fi-profilját a kiválasztott adapterre írja, és **eltávolítja minden más vezeték
nélküli adapterről** — ez az a lépés, amelyet egyébként kézzel gépelne be a Windows Wi-Fi-listájába:
keresse meg az SSID-t, adja meg a jelszót, és remélje, hogy a beépített kártya nem találja meg előbb
a kamerát.

**Miért a takarítás a lényeg.** Az `interface=` nélkül mentett profil **minden** vezeték nélküli
adapteren felkínálásra kerül. A Windows ilyenkor a kamera AP-ját (192.168.42.x) előnyben részesíti
az otthoni hálózattal szemben, amint hatótávolságon belül van — az internetkapcsolat látható ok nélkül
megszakad egy felvétel kellős közepén. Egy három vezeték nélküli adapterrel rendelkező gépen (beépített,
két USB) ezért a kameraprofil mindháromra rákerül, holott csak egyre kellene. Ez a szokásos eset egy
csere után.

**Honnan származik az SSID és a jelszó.** A **párosításból** (4. §). Nélküle a gomb nem ír profilt, és
ezt meg is mondja. Egy LAN-adapter nem hordozhat Wi-Fi-profilt; ha ilyen van a listában, a gomb
megtagadja, ahelyett hogy egy valódi problémának látszó netsh-hibát produkálna.

**A napló olvasása.** Minden sor egy fajtát és egy eredményt hordoz:

| Fajta | jelentése |
|---|---|
| `Preflight` | írás **előtt** ellenőrizve vagy megtisztítva (beleértve egy régi profil lecserélését) |
| `OtherAdapter` | a profil eltávolítva egy másik adapterről (vagy: ott sem volt jelen) |
| `Import` | a profil a kiválasztott adapterre írva — minden felhasználó számára, hogy a szolgáltatás csatlakozhasson |
| `Verify` | a profil **visszaolvasott** listája — egyedül ez a sor dönt |

Az utolsó sor oka: a `netsh wlan add profile` „sikeres”-t jelent akkor is, ha semmi használható nem
lett belőle, és a kilépési kódja megbízhatatlan. Egy `Import/Ok` tehát nem bizonyíték. Kész azt
jelenti, hogy `Verify/Ok` van a cél-adapteren **és** `Verify/Ok` minden másikon.

**Egy profil lecserélése — és mit csinál másképp a főablak gombja.** A beállítások gombja lecserél
egy meglévő profilt; a futó kamera Wi-Fi rövid időre megszakad. Az indok: a kamerától származó jelszó
mérvadó, egy korábbi párosításból származó profil a régi kulcsot hordozza, és „nem tud csatlakozni”
hibával bukik el, miközben minden beállítottnak látszik. A főablak **Wi-Fi csatlakoztatása** gombja
másképp működik: létrehoz egy **hiányzó** profilt (ugyanaz a sorrend, majd újra csatlakozik), de
egy **meglévőt** békén hagy — így egy futó kapcsolatot nem szakít szét egy kattintás. Csak akkor állít
be bármit, ha az adapter az, amely **a beállításokban hozzá van kötve**: csak ekkor tartoznak
bizonyíthatóan össze az SSID, az adapter és az adapter GUID-ja. Egy második kameránál csak a szolgáltatás
ismeri annak adapterét — oda semmi nem íródik, ahelyett hogy az első kamera profilját a rossz adapterre
tennénk.

**A választási lista csak profilt hordozni képes kártyákat mutat.** A virtuális `LAN-Verbindung*`
adapterek, amelyeket a Windows minden Wi-Fi-kártya mellé tesz (Wi-Fi Direct), vezeték nélküliként
jelentkeznek, de nincsenek a listán: egy ilyen adapteren a profil soha nem használatos. Ami a listán
marad, az számít — a beépített kártya és az USB-dongle-ok.

**Amit a gomb nem tesz.** Nem telepít illesztőprogramot, nem nevez át adaptert, és nem nyúl a BLE-
párosításhoz. A **szolgáltatás** csak akkor veszi át a kiválasztott adaptert, amikor **menti** a
beállításokat (`--if-guid` alapján köt, lásd 8. §).

**Az ellenőrzés állapota.** A sorrend egy szimulált `netsh` ellenében van tesztelve
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): a sorrend, a többi adapter tisztítása,
a csere és az ellenőrzési lépések. Valós környezetben mérve (2026-12-05, három vezeték nélküli
adapter): a kötés után az 1. kamera (`WLAN 3`) pontosan a `Luna Ultra XXXXXX.OSC`-t hordozza, a
2. kamera (`WLAN 4`) pontosan a `Luna Ultra 9SVKRS.OSC`-t, az internetkártya (`WLAN 2`) pedig
**semmilyen** Luna-profilt nem hordoz; mindkét szolgáltatás ezután `connected=True`-t jelent 30 fps-en.
Ami mérve nem marad, az a „cserélje ki a kártyát és azonnal kösse be” eset — ott a **sorrend**
bizonyított, a Windows viselkedése egy **frissen bedugott** USB-adapterre történő importáláskor nem.

## 22. Felvételek kiolvasása a kamera memóriakártyájáról

A főablak fejlécében a **Felvételek…** gomb (a **Beállítások** mellett) nyitja meg a klipböngészőt:
a kártyán **a kamerában** lévő videók — nézze meg őket, és húzza át a PC-re a kártya eltávolítása nélkül.

| Oszlop | Forrás |
|---|---|
| `Fájl` | `GET_FILE_LIST` (cmd 13) — **egy** sor felvételenként, noha két fájl van a kártyán (lásd lent) |
| `Felvéve` | `GET_FILEINFO_LIST` (cmd 38); ha a kamera hallgat, a kamera **fájlnevéből** — `(a fájlnévből)` jelöléssel |
| `Hossz` | csak cmd 38 — egyébként `–`, soha nem tippelve |
| `Méret` | a kamera fájlszolgáltatásának fejléceválasza, a lista megjelenítése után töltve ki |

**A lista a szolgáltatáson keresztül érkezik; a letöltés egyenesen a kamerához megy.** A kamera pontosan
**egy** vezérlő klienst engedélyez: ha a böngésző másodszor kapcsolódna, a kamera eldobná a futó élő
munkamenetet (mérve 2026-12-06 — a kép meghalt). A listát ezért a **szolgáltatás** kéri le a saját
munkamenetében (cmd 13/38 a vezérlőcsatornán); csak maguk a fájlok mennek közvetlenül a kamerához, annak
HTTP-fájlszolgáltatásán (`192.168.42.1`). Ez a szolgáltatás bájttartományokat is támogat (Range).

**Két fájl, egy felvétel.** Minden felvétel mellett a kamera a `VID_*.mp4`-t és annak kisfelbontású
másolatát, a `LRV_*.lrv`-t tárolja (a telefonos app előnézeti anyaga) — mindkettőn ugyanaz az
időbélyeg. A böngésző ezeket **egy** sorba vonja össze; a megjelenített és letöltött tényleges fájl
a `VID_*.mp4`.

**Miért kell a mérethez kerülőút.** A `HEAD`-re `405 Not Allowed` a válasz (nginx 1.24.0) — csak fejlécet
kérő méretlekérdezés ott nem létezik. Ezért **egy** bájt kérését küldi (`Range: bytes=0-0`); a kamera
`206 Partial Content`-tel válaszol, `Content-Range: bytes 0-0/<teljes méret>` fejléccel. A törzs soha
nem kerül beolvasásra — csak fejlécek mennek át a vezetéken. A méretek a lista megjelenése **után**
érkeznek (egyszerre hat), így egy hosszt nem jelentő kamera nem tartja fel a listát; válasz nélkül a
méret `ismeretlen` marad.

**Letöltés.** Válasszon célmappát (alapérték: a felhasználó Videók mappája), majd **Összes letöltése…**
vagy **Kijelöltek letöltése…**. Ha nincs semmi kijelölve, a **Kijelöltek letöltése…** mindent letölt.
A fájlok **egymás után** mentődnek — a kamera közben streameljen:

- A fájl először `<cél>.part` néven íródik, és csak az utolsó bájt után neveződik át. Egy megszakítás
  (a kamera eltűnik) ezért egy nyilvánvalóan **befejezetlen** `.part` fájlt hagy, és soha nem egy
  késznek látszó fél MP4-et. A **Mégse** pontosan ezt teszi — a `.part` bizonyítékként megmarad.
- Egy már foglalt névhez ` (1)` kerül: egy letöltés soha nem ír felül egy meglévő felvételt.
- Minden fájl külön számol be, soha nem kötegként: egy a lista közepén elbukó fájl nem megy át
  sikeresként. A végén a sor így szól: `x/y elmentve ide: <mappa>`, plusz a hibák száma.

**A kártyán semmi sem változik.** Itt nincs törlés, nincs átnevezés és nincs felülírás — csak olvasás
és letöltés.

**Az ellenőrzés állapota.** Valós kamera ellenében mérve (2026-12-06, 1. kamera, valós kártya
39 felvétellel): a `cmd 13` 78 bejegyzést ad vissza (`VID_*.mp4` + `LRV_*.lrv` felvételenként), a
`cmd 38` hallgat — ezért a dátum a fájlnevekből származik, a **hossz** pedig nyitva marad. Egy
ugyanezen az úton történő letöltést élőben végrehajtottunk: **53.4 MB**, bájtpontosan akkora, amekkorát
a kamera a `Content-Range`-ben bejelentett. Egységtesztek fedik
(`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`, `LunaClipDownloadTests.cs`: csoportosítás,
névépítés, névütközés, `.part`-folyamat), valamint a `LunaBridge.Probe` `--filelist`, `--filesize`,
`--download` kapcsolói.

**Ami szándékosan még hiányzik.** Az extension-folyamatból származó **miniatűrök** **nincsenek**
megvalósítva — a lista nevet, dátumot, hosszt és méretet mutat, képkockát nem. És amíg a kamera nem
válaszol a cmd 38-ra, a `Hossz` oszlop üres marad; ez a kamera tulajdonsága, nem mulasztás.

---

## 23. Pásztázás és követési eltolás

Két, a képhez tartozó elem: a kamerának **magától kell mozognia** (oda-vissza pásztázni két pozíció
között) — és miközben követ egy embert, annak **nem pont középen** kell ülnie, hanem szépen
komponálva a képkockában. Mindkettő a főablak **Kamera** fülében él (az Asszisztens elrendezésben
a *Tovább* alatt).

### Pásztázás („zökkenőmentes pásztázás”)

Két elmentett pozíció, oda-vissza közöttük — lassan és egyenletesen, nem ugrálva. A végpontok
**preset-helyek**: válassza ki a *honnan* és *hová* értéket (1–6), valamint a `Sebesség`-et
fok/másodpercben és a `Várakozás végpontonként`-et másodpercben. A **Pásztázás indítása** elkezdi,
a **Pásztázás leállítása** befejezi.

| Mező | Tartomány | Alapérték |
|---|---|---|
| Sebesség | 0.5 … 60 °/s (ez alatt áll, ez felett ugrás) | 6 |
| Várakozás végpontonként | 0 … 3600 s | 3 |

**Miért nem akadozik.** A pásztázás a kamera **virtuális botkormányát** hajtja (`cmd 226 MOVE`
egy `VirtualRC` hasznos teherrel, üres `VirtualRC`-vel elengedve) a célzott szögek láncolása helyett.
A célok lánca minden egyes lépésnél új fel-/lefutást indít, és léptetőmotorként néz ki; egy botkormány-
lökés egy **sebesség**parancs, és a fej egyenletesen halad, amíg el nem engedik. Az átváltási arányt
a készüléken mértük (2026-12-07): botkormány 10 → **0.68 °/s**, botkormány 30 → **2.05 °/s**,
botkormány 60 → **4.13 °/s**, azaz lineárisan **0.0688 °/s botkormányegységenként**. Ha a kamera
elutasítja a mozgatási parancsot, a napló megmondja
(`Pásztázás: a kamera elutasította a mozgatási parancsot (<reason>) — a pásztázás fut, de nem zökkenőmentesen.`),
ahelyett hogy zökkenőmentesnek tettetné a pásztázást.

**Tartás a harc helyett.** A fej bármely kézi mozgatása — **Közép**, egy preset behívása, egy
tengelycsúszka megrántása — **tartja** a pásztázást, ahelyett hogy két hely szabályozna egymás ellen.
Ugyanez történik, amint a **mély követés** bekapcsol: ilyenkor a fej kell. Mindkét esetben az
állapotsor megmondja, *miért* állt meg („kézi mozgatás”, „követés fut”). Egy kattintás a **Pásztázás
leállítása** gombon ugyanott folytatja, egy második véglegesen befejezi.

**Ami nem működik.** Amíg a pásztázás fut, a végpontok, a sebesség és a várakozás **zárolva** van
(közbeni megváltoztatásuk félúton elhajlítaná a futó szabályozási kört). A *honnan* és a *hová* nem
lehet ugyanaz a hely, és egy üres hely bejelentésre kerül, ahelyett hogy csendben odamozgatnánk. A
pásztázás a **kamerához** tartozik — a beállítása a `settings.json`-ban él a szolgáltatás csatorna-
neve alatt, és egy csatornaváltás felveszi (és tartja a futó pásztázást).

### Követési eltolás (kompozíció mély követés közben)

A mély követés a követett személyt magától központosítja. A harmadolási szabályhoz viszont a személynek
a közép **mellett** kell állnia. A **A személy tartása ezen a helyen** jelölőnégyzet kapcsolja be, az
`X` (jobbra/balra) és `Y` (fel/le) csúszka állítja be a helyet, a **Rögzített pozíciók** pedig ugyanazt
a kilenc helyet kínálja, mint az Insta360 app.

**A hely egyszer van beállítva; a kamera maga tartja.** Egy változtatás **egyszer** küldi el a
`cmd 244 SET_PRESET_COMPOSITION`-t — a parancs a **pontot** hordozza, amelyen a személy közepének
ülnie kell (képtörtrész, lásd lent), együtt az app **jelölő**-geometriájával (`0.0591 × 0.1051`);
onnantól a kamera saját szabályozási köre végzi a követést. A PC-n már nincs zárt hurok: egy korábbi
build kis szöglépéseket küldött 250 ms-os ütemben, és azok az ütemek a kamera számára saját
szabályozója friss indításaként olvasódtak, és remegtették a képet. A kamera soha nem jelenti vissza
a kompozíciót (nincs `8318` üzenet), ezért a felület maga figyeli a `0x85` követési téglalapot, hogy
lássa, a hely ténylegesen odakerült-e.

**Az eltolás a képkocka törtrészeiben van, nem fokban.** `X = 0.15` azt jelenti: „jobbra a képkocka
szélességének 0.15-ével” — és ez ugyanaz a kompozíció marad, akár a nagylátószögű objektíven van,
akár 22× teleobjektíven; fokban ugyanez az érték teljesen más kép lenne zoomoláskor. A csúszkák
±0.45-ig mennek (0.45-nél a személy majdnem a szélen ül), és alapértéke 0. A **Rögzített pozíciók**
a csúszkákat a kilenc hely egyikére állítja; ezután pontosan ugyanazzal a számítással kerül kiküldésre,
mint a szabad finomhangolás.

| Rögzített pozíció | x | y |
|---|---|---|
| Bal | 0.267 | 0.447 |
| Közép | 0.470 | 0.447 |
| Jobb | 0.674 | 0.447 |
| Bal felső | 0.267 | 0.224 |
| Felső | 0.470 | 0.224 |
| Jobb felső | 0.674 | 0.224 |
| Bal alsó | 0.267 | 0.671 |
| Alsó | 0.470 | 0.671 |
| Jobb alsó | 0.674 | 0.671 |

(x jobbra, y lefelé; ezek az app kilenc rácspontja képtörtrészként.)

**Az állapotsor** a blokk alatt megmondja, hol áll a hely:

| Sor | Jelentés |
|---|---|
| `Eltolás ki.` | a jelölőnégyzet nincs bejelölve. |
| `Nincs eltolás — a kamera magától központosít.` | be van kapcsolva, de X és Y 0. |
| `Várakozás a mély követésre (a téglalapnak állnia kell).` | be van kapcsolva, de még nincs követési téglalap. |
| `Hely beállítása …` | a parancs úton van. |
| `Tartja: <spot> — a kamera újrakeretezett (<n>× beállítva).` | a követési téglalap a helyre került. |
| `Beállítva: <spot> (<n>×) — a kamera még nem láthatóan keretezett újra.` | elküldve, de a téglalap (még) nem mozdult el. |
| `A kamera nem erősítette meg a helyet — hamarosan újrapróbálja (nem a ciklus ütemében, hogy a kép stabil maradjon).` | egy sikertelen beállítás növekvő szünetekkel próbálkozik újra (0.6 s, majd akár 4 s), nem a ciklus ütemén. |

**A készüléken mérve (2026-12-07).** `x 0.267 / y 0.447` célponttal a szubjektum-téglalap
`0.400 / 0.191`-ről `0.149 / 0.111`-re mozdult, és a közepe `0.295 / 0.454`-nél állapodott meg — a
kért helyen, a képkocka egy századán belül. A felső sor (`y 0.223`) a képkocka széléhez van
szorítva, amikor a személytéglalap magas: a jelölő nem éri el, és a kamera a tetejéhez rögzíti —
ez a kamera saját viselkedése, nem a kliens hibája, és az app ezt mutatja is. Mivel a kamera soha
nem jelenti vissza a kompozíciót (nincs `8318`), az „elfogadva” nem „tartva”, ezért a felület maga
figyeli a követési téglalapot, és „újrakeretezett”-et vagy „még nem láthatóan keretezett újra”-t ír.
A bal oldali él pedig nem a hely: a parancs a **közép**-pontot kéri — a személy méretének elküldése
a jelölő helyett úgy tűnik, mintha a parancs semmit sem csinálna.

### A helyi vezérlővégponton keresztül

A `POST /api/patrol/start`, `/api/patrol/stop` és `/api/patrol/toggle` kapcsolja a pásztázást (19. §).
A `GET /api/status` válaszban az állapotuk a **`Patrol`** mezőként jelenik meg („Pásztázás: Slot 1 ↔
Slot 3 …”, pásztázás kikapcsolásakor hiányzik) és a **`TrackingOffset`** mezőként („X +0.15 / Y 0”,
futó eltolás nélkül hiányzik) — így egy vezérlőterem meg tudja különböztetni a „ki”-t a „a szolgáltatás
nem ismeri azt a mezőt” esettől.

### Az ellenőrzés állapota

Mindkettőt **egységtesztek** fedik (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): a pásztázás egyenessége és időzítése, fordulás és várakozás, a kényszerített
szünet, valamint az eltolás helyszámítása és állapotátmenetei.

**A készüléken mérve (2026-12-07).** A pásztázás botkormány-átváltása lineáris, **0.0688 °/s
botkormányegységenként** (botkormány 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), az eltolást pedig valós
személyen mértük: `x 0.267 / y 0.447` célponttal a téglalap a közepe `0.295 / 0.454`-nél állapodott
meg. Ami nyitva marad, hogy ezek egyszeri mérések — hogy ugyanez minden keretezésre és minden
személyre érvényes-e, az a következő mérési lépés, nem kész eredmény.

---

## 24. Azonnali visszajátszás a PC-n

A kamera utolsó másodpercei a szolgáltatás memóriájában ülnek, és egy gombnyomásra klipként a lemezre
írhatók — a kamera érintése és a felvétel megszakítása nélkül.

### Bekapcsolása

A puffer **alapértelmezésben ki van kapcsolva** (memóriát költ; akinek nincs rá szüksége, ne fizessen
érte). A szolgáltatás két kapcsolóval kapcsolja be:

| Kapcsoló | Jelentése |
|---|---|
| `--replay-seconds <n>` | az ablak hossza másodpercben; a `0` (alapérték) a **ki** jelentése |
| `--replay-dir <folder>` | célmappa; alapértéke a szolgáltatás exe melletti `Clips` |

Ami pufferezve van, az a **kódolt** képadat (HEVC), nem a dekódolt képkockák: 30 másodperc néhány
megabájt néhány gigabájt helyett. A mentés csak újracsomagol, **nem kódol újra** — a klip bitről
bitre az, amit a kamera szállított.

### Mentés

Három mód ugyanarra:

* A **Replay mentése** gomb az app *Felvétel* blokkjában (látható, amint a szolgáltatás pufferrrel
  fut; puffer nélkül a blokk egyáltalán nem jelenik meg).
* A **`Ctrl+Shift+R`** gyorsbillentyű (a `Ctrl+R` önmagában továbbra is a felvételt kapcsolja).
* A `POST /api/replay/save` a helyi vezérlővégponton (19. §) — pl. Stream Deckről vagy Companionból.

A klip mindig egy **keyframe**-nél kezdődik, így az első képkockájától dekódolható. A fájlnév a mentés
pillanatát hordozza (`Replay_2026-12-06_11-04-33.mp4`) — erre gondolnak az emberek, amikor azt mondják,
„épp most”. A puffer a mentéskor **nem** ürül ki: két egymás utáni visszajátszás normális lépés, a
másodiknak nem szabad üresen előjönnie.

A gomb alatt az app megmutatja, mennyi van éppen pufferezve (`28,4 s / 41,2 MB pufferelve (30 s ablak)`),
az utolsó megírt klip útvonalát — vagy az utolsó kísérlet kudarcának okát (pl. „a puffer üres”,
közvetlenül egy indítás után).

### Az ellenőrzés állapota

A puffert és a remuxot **egységtesztek** fedik (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
ablak- és bájtplafon, a vágás a keyframe-nél, egy rövidebb kérés, és egy keyframe nélküli klip (ilyenkor
ilyenként megjelölve). Az egyik teszt a remuxot **valós ffmpeg-gel** hajtja végre a tesztfájlon, és
visszaolvassa a fájlt (az ffprobe HEVC 1280×720-at jelent, egy teljes dekódolási futás lefut).

**Valódi kamerán még nem indítottunk visszajátszást** — ez a következő mérési lépés.

---

## 25. Felület, színvilág és visszaállítás

### A három elrendezés

A kliens átrendezhető a fejlécben a **Felület** alatt — **Asszisztens**, **Cockpit** és **Studio**.
Mindhárom ugyanazokat a **funkciókat** hívja; csak az elrendezés tér el, és a választás
megjegyzésre kerül.

| Elrendezés | Mit mutat |
|---|---|
| **Asszisztens** | elöl a három gyakori művelet — **Felvétel indítása** (alcím *a kamera kártyájára*, vagy **Felvétel befejezése**, *fut — itt befejezni*), **Az utolsó másodpercek mentése** (*instant replay az élő képből*) és **A fej beigazítása** (*központosítás, ébresztés vagy preset behívása*). Egy állapotsor követi a kamerát (`Kamera ellenőrzése …`, `A(z) <name>. kamera készen áll — a kép <n> beállítással fut.`, `A(z) <name>. kamera csatlakozva — a kép még várat magára.`, `A(z) <name>. kamera nincs csatlakozva — a „Wi-Fi csatlakoztatása” a „Tovább” alatt található.`). Minden más a **Tovább — fej, presetek, képútvonal, kapcsolat, diagnosztika** kinyitó alatt van. |
| **Cockpit** | a teljes tábla — a **Kamera**, **Kép**, **Diagnosztika** és **Napló** fülek mögötti tartalom. Ezt az elrendezést írja le az 5. §. |
| **Studio** | a vezérlés balra, egy nagy élő előnézet jobbra. |

### A színvilág

A **színvilág**-váltó a fejlécben van (tippszöveg: `Színséma váltása (jelenlegi: …)`), és a
**Windows szerint**, a **Világos** és a **Sötét** között vált. A sötét világban a Windows **címsávjai**
az ablakkal együtt festődnek — különben egy világos csík ülne egy sötét ablak fölött. A téma az első
ablak kirajzolása előtt kerül alkalmazásra, így indításkor semmi sem villan fehéren.

### Ablakonkénti visszaállítás

Minden beállításablaknak van egy **Visszaállítás** gombja. Ez **az adott ablak mezőit** állítja vissza
az alapértékeikre — semmi mást. Előbb rákérdez: *„Ebben az ablakban minden mezőt visszaállít az
alapértelmezett értékére? A kamerával való párosítás megmarad.”* A kamera-csatolás **megmarad** (a
Wi-Fi-kulcs, a párosított kamera, a kiválasztott adapter), és **semmi sem íródik, amíg meg nem nyomja
a Mentés** gombot — a napló ekkor így szól: *„Mezők visszaállítva az alapértékekre — még nincs
mentve.”* Egy nem szándékolt visszaállítást még el lehet dobni az ablak mentés nélküli bezárásával.

A főablakról lásd az 5. §-t; a pásztázásról és a követési kompozícióról lásd a 23. §-t.

---

A LunaBridge független projekt, nem kapcsolódik az Insta360 (Arashi Vision Inc.) céghez.
Az „Insta360” és a „Luna” az Arashi Vision Inc. védjegye, itt kizárólag azonosítás céljából
szerepel. Licenc: Apache-2.0.
