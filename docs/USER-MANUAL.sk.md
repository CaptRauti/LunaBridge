# LunaBridge — Používateľská príručka

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [**Slovenčina**](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Vyberte si jeden zo šiestich vstavaných štýlov alebo importujte súbor .cube. Nastavte intenzitu (0–100 %) a použite štýl na obraz z virtuálnej kamery aj na výstup NDI.

Vyberte štýl, vypnite porovnanie a kliknite na „Apply to virtual camera and NDI“. Ak chcete štýl upraviť, kliknite na „Disable output and edit“. Štýl zostane na výstupoch aktívny až do reštartu služby. Pomôcky na sledovanie obrazu sa zobrazujú iba v náhľade.

Táto príručka pokrýva **celú cestu od inštalácie až po bežiaci obraz**: párovanie kamery,
pripojenie k jej Wi-Fi, privedenie obrazu do OBS/Teams, pohyb hlavy, druhú kameru,
automatické aktualizácie, riešenie problémov a odinštalovanie. Platí pre LunaBridge **1.1.5** a novšie.

* Verzia na tlač: `User-Manual.pdf` (dodáva sa v ZIP archíve vedľa tohto súboru)
* Krátky návod na inštaláciu: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architektúra a stav fázy: [`README.md`](../README.md)

---

## 1. Čo je LunaBridge

**Insta360 Luna Ultra** odosiela svoj živý obraz ako HEVC stream cez **vlastnú Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge prijíma tento stream na **druhom Wi-Fi adaptéri**,
dekóduje ho na GPU a zverejňuje ako **virtuálnu kameru**.

| Cesta kamery | Názov zobrazený aplikáciám | určená pre |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, staršie Win32 aplikácie |

Obe cesty zobrazujú rovnaký obraz. Vyberte to zariadenie, ktoré aplikácia ponúka.

Zúčastňujú sa dva programy:

* **Služba Windows** (`lunabridge-service.exe`) — trvalo vlastní spojenie s kamerou. Beží bez
  prihláseného používateľa a spúšťa sa automaticky pri štarte.
* **Riadiaca GUI** (`LunaBridge.Client`) — stav, párovanie, posúvače hlavy, protokoly, aktualizácie. Okno môžete
  kedykoľvek zavrieť — **obraz zostáva**, pretože služba beží ďalej.

---

## 2. Požiadavky

| | |
|---|---|
| OS | Windows 10 **2004 alebo novší** (build 19041) alebo Windows 11, 64-bit |
| Disk | ~1 GB voľného miesta na `C:` (program, ffmpeg, runtime) |
| Práva | **Správca iba na inštaláciu** (služba + virtuálna kamera) |
| Wi-Fi | **dva** Wi-Fi adaptéry — pozri poznámku nižšie |
| .NET | **nie je potrebný** — aplikácie si prinášajú vlastný runtime |

> **Dôležité: jeden Wi-Fi adaptér na kameru.** LunaBridge sa viaže na **jeden** adaptér (`--if-guid`,
> s `--if-index` ako záložnou možnosťou) a trvalo si udržiava pripojenie k AP kamery. Použite
> **druhý** adaptér (USB Wi-Fi stick) a nechajte ho iba pre kameru. Ak kameru spárujete cez
> jediný Wi-Fi adaptér počítača, tento adaptér stratí internet — Windows nemôže byť súčasne
> v domácej/kancelárskej sieti a v sieti kamery.
>
> **Väzba sa riadi GUID rozhrania adaptéra, nie jeho číslom.** Windows priraďuje číslo
> (`--if-index`) nanovo pri každom štarte — po reštarte, preinštalovaní ovládača alebo opätovnom
> zapojení USB sticku môže ten istý adaptér zrazu niesť iné číslo a služba ho už nenájde
> ("kein Adapter mit ifIndex …", obraz zostáva čierny). GUID sa nemení. Inštalátor
> preto zapisuje obidve do služby; staršia inštalácia, ktorá pozná iba `--if-index`, sa
> pri najbližšom spustení sama aktualizuje.

---

## 3. Inštalácia

1. Stiahnite `LunaBridge-<version>-win-x64.zip` zo
   [stránky vydaní](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Rozbaľte do **trvalého** priečinka, napr. `C:\Tools\LunaBridge-1.1.5`
   (nie do `Temp` — ukazujú tam informácie o odinštalovaní).
3. Dvojkliknite na **`Install.cmd`** a potvrďte výzvu **UAC**.

Inštalátor overí balík (SHA256), skopíruje súbory do `C:\ProgramData\LunaBridge`
(podpriečinky `app`, `client`, `bin`; nachádzajú sa tam aj nastavenia a protokoly), zaregistruje službu Windows
a virtuálnu kameru a vytvorí odkazy v ponuke Štart a na ploche. Pribudne aj záznam
v **Aplikácie a funkcie**. Neexistuje druhé umiestnenie: program beží výlučne z
`C:\ProgramData\LunaBridge` a odkazy tiež ukazujú tam.

> **SmartScreen.** Binárne súbory nie sú podpísané (žiadny certifikát na podpisovanie kódu). Windows pri
> prvom spustení hlási "neznámy vydavateľ" → **Viac informácií → Napriek tomu spustiť**. Je to očakávané.

Inštalátor je dvojjazyčný (nemčina/angličtina, podľa jazyka zobrazenia Windows) a opakovateľný:
**opätovná inštalácia zo ZIP archívu je cesta aktualizácie** (pozri §12).

---

## 4. Prvé spustenie

Poradie: **adaptér → párovanie → pripojenie → obraz**. Obraz sa objaví hneď, ako sa spojenie nadviaže.

### 4.1 Výber Wi-Fi karty pre kameru

1. Zapnite kameru (na batériu, nie iba na nabíjanie).
2. Spustite **LunaBridge Client** (ponuka Štart) → **Nastavenia…**
3. V bloku **"Wi-Fi karta pre pripojenie kamery"** vyberte **druhý** adaptér.
   "Zobraziť iba bezdrôtové adaptéry" skryje LAN/Bluetooth, "Znovu načítať" znovu načíta zoznam.
4. **Uložiť**. Riadok **Wi-Fi adaptér** v hlavnom okne teraz zobrazuje zvolený adaptér vrátane jeho
   `ifIndex` — to je mapovanie "táto kamera patrí tomuto adaptéru".

V spodnej časti toho istého okna **Jazyk** prepína rozhranie (nemčina/angličtina); zmena
sa prejaví po opätovnom otvorení okna.

Bez zvolenej Wi-Fi karty sa nič nepripojí: riadok stavu zostáva na
"(nie je vybraná Wi-Fi karta — otvorte nastavenia)".

### 4.2 Spárovanie kamery (Bluetooth LE)

V **Nastaveniach**, blok **"Kamera a párovanie (Bluetooth LE)"**:

| Pole/tlačidlo | Význam |
|---|---|
| **Názov BLE** | voliteľný. Kamera hlási iba koniec svojho sériového čísla, napr. `9SVKRS`. Ponechať prázdne = použije sa najsilnejšie zariadenie ponúkajúce službu `BE80` a overí sa podľa svojich informácií o zariadení. |
| **SSID kamery** | názov Wi-Fi kamery, napr. `Luna Ultra 9SVKRS.OSC`. Nastaví sa počas párovania. |
| **Spustiť párovanie** | nájde kameru cez BLE a prečíta z nej **SSID a Wi-Fi heslo**, obe uloží. |
| **Zrušiť** | zruší prebiehajúci pokus o párovanie. |
| **Simulácia (bez kamery)** | skúšobný beh bez rádia — iba na riešenie problémov. |

**Kamera vyžiada schválenie na vlastnom displeji — potvrďte ho tam.** Protokol párovania potom zobrazí napr.
`Spárované: … · S/N … · Wi-Fi „Luna Ultra …OSC“ (heslo prečítané, 12 znakov)`. Heslo sa ukladá
v nastaveniach a **nezapisuje** sa do protokolu.

### 4.3 Pripojenie

1. V hlavnom okne stlačte **Pripojiť** (deje sa automaticky pri spustení).
2. Ak Wi-Fi kamery ešte nie je pripojená, **služba sa k nej pripojí sama pri spustení** (pozri §7) —
   alebo stlačíte **Pripojiť Wi-Fi**.
3. **Riadiaci kanál: pripojené (pipe '…')** a **Obraz: beží … fps** potvrdzujú prevádzku.
4. Vyberte virtuálnu kameru v OBS/Teams/Chrome (§1) — obraz je tam.

---

## 5. Hlavné okno

Okno možno usporiadať tromi spôsobmi pod **Rozhranie** v záhlaví — **Asistent**, **Cockpit**
a **Štúdio** (všetky tri ponúkajú rovnaké funkcie; §25 nimi prechádza). Vedľa toho prepínač **farebnej
schémy** cyklicky prepína **Ako Windows** / **Svetlá** / **Tmavá** a premaľuje aj titulkové lišty
Windows spolu s oknom.

Zvyšok tejto kapitoly opisuje usporiadanie **Cockpit**. Jeho obsah sa skrýva za štyrmi kartami —
karta **Kamera** obsahuje ovládanie kamery (stav, obraz, nahrávanie, sledovanie a hlavu),
karta **Obraz** nastavenia obrazu (§18), karta **Diagnostika** stav obrazu a
streamu a karta **Protokol** protokol. Polia pre službu a pripojenie sa nachádzajú v samostatnej
sklápateľnej skupine **pod kartami** (v usporiadaní **Asistent** je všetko okrem troch veľkých
tlačidiel pod *Viac*).

### Usporiadanie Asistent

**Asistent** stavia dopredu tri najbežnejšie akcie:

| Tlačidlo | Podtitul |
|---|---|
| **Spustiť nahrávanie** (alebo **Zastaviť nahrávanie**, keď beží) | *na kartu kamery* / *beží — zastaviť tu* |
| **Uložiť posledné sekundy** | *okamžitá repríza zo živého obrazu* |
| **Vyrovnať hlavu** | *vycentrovať, prebudiť alebo vyvolať predvoľbu* |

Nad nimi sleduje kameru stavový riadok — `Kamera sa kontroluje …`, `Kamera <name> je pripravená — obraz beží v <n> fps.`, `Kamera <name> je pripojená — obraz zatiaľ chýba.` alebo
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Všetko ostatné — hlava, predvoľby,
obrazová cesta, pripojenie, diagnostika a protokol — je zložené pod rozbaľovačom **Viac — hlava,
predvoľby, obrazová cesta, pripojenie, diagnostika**. **Cockpit** je usporiadanie, ktoré opisuje zvyšok tejto
kapitoly; **Štúdio** umiestňuje ovládanie vľavo a veľký náhľad vpravo.

### Stav

| Riadok | Význam |
|---|---|
| **Služba** | stav služby: `Služba Windows beží` / `Služba Windows zastavená` / `spúšťa sa služba Windows …` / `zastavuje sa služba Windows …` / `žiadna služba Windows (vývojové zostavenie)` |
| **Riadiaci kanál** | spojenie tohto okna so službou: `pripojené (pipe '…')` alebo `nepripojené — spustite službu a potom kliknite na „Pripojiť“` |
| **Obraz** | veľkosť ringu, snímková frekvencia a zapísané snímky aktívnej cesty kamery (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Uhol hlavy** | naposledy načítaná poloha hlavy (`roll 0,0° · pitch 0,0° · yaw 0,0°`); pred prvým "Čítať uhly" sa zobrazuje `(not in status — query with "Read angles")` |
| **Wi-Fi adaptér** | naviazaný adaptér + `ifIndex` — práve to odlišuje dve kamery; bez výberu `(nie je vybraná Wi-Fi karta — otvorte nastavenia)` |
| **Kamera** | spárovaná kamera (názov/výrobné číslo) alebo `(nie je spárované)` |
| **NDI** | stav výstupu NDI: `aktívne (1 receiver)` / `aktívne (waiting for receivers)` / `off` / `runtime not found` / `neznáme`. Kým runtime chýba, tlačidlo **Stiahnuť NDI runtime** vedľa riadka otvorí oficiálnu stránku (ndi.video). Podrobnosti: §17. |
| **Hardvér** | čo hlási **samotná kamera**: `Batéria 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Zobrazujú sa iba hlásené hodnoty — ak kamera ešte nič neposlala, namiesto 0 sa uvádza `zatiaľ žiadne hlásenie z kamery`. Pri batérii pod 15 %, takmer plnej karte alebo vysokej teplote senzora sa riadok zmení na **oranžový** (nahrávanie je červené, upozornenie oranžové — nezamieňajte ich). Rovnaké hodnoty sa objavujú v `GET /api/status`, keď je zapnutý lokálny riadiaci endpoint. Podrobnosti: §20. |
| **Kvalita obrazu** | čo služba **skutočne** počíta: `off`, alebo napr. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Príznaky žijú v registrácii služby a pozná ich iba služba — aplikácia ich tu iba zobrazuje. Služba príliš stará na to, aby pole poznala, hlási `neznáme (staršia služba)` namiesto odhadovaného riadka. Podrobnosti: §18. |

### Obraz

* **Vrátiť displej** — vráti displej kamere; živý obraz sa pozastaví.
* **Získať obraz späť** — vráti živý obraz po uvoľnení displeja.
* Poznámka v okne: displej kamery a živý obraz sa v súčasnom zostavení
  LunaBridge navzájom vylučujú. Či je možné **obidve súčasne**, je **otvorený bod na overenie** tejto fázy
  projektu (Android aplikácia kamery zvládne obidve; pre LunaBridge to zatiaľ nebolo merané). Podrobnosti: §9.

### Nahrávanie a sledovanie

| Prvok | Účinok |
|---|---|
| **Spustiť nahrávanie** / **Zastaviť nahrávanie** | nahrávanie **v kamere** s tam nastavenými hodnotami — živý obraz pokračuje ďalej. Riadok **Nahrávanie:** zobrazuje `pripravený`, `nahrávanie <name>, <n> s` (kontrolka červená) a po zastavení `Nahrávka uložená: <path>` — táto cesta je **v kamere**, nie v počítači. |
| **Spustiť Deep Tracking** / **Zastaviť Deep Tracking** | ako jedno stlačenie joysticku na kamere: kamera sama hľadá objekt a sleduje ho. Riadok **Deep Tracking:** zobrazuje `off` alebo `aktívne <values>`. |

### Živý náhľad v aplikácii

* **Zobraziť náhľad** zobrazuje obraz kamery **vnútri okna** (rovnaké snímky ako v OBS, ale
  bez odosielania čohokoľvek von). Náhľad číta tú istú obrazovú pamäť ako virtuálna kamera,
  preto stream, náhľad a nahrávanie bežia súčasne; sledovaný obdĺžnik sa vykresľuje navrch
  načerveno. Bez obrazu hlási `zatiaľ žiadna obrazová pamäť zo služby`.

Nahrávanie, Deep Tracking a náhľad podrobne: §10.

### Služby a pripojenie (služba, pripojenie, kvalita obrazu, geometria)

Tieto tlačidlá a polia sa nachádzajú v usporiadaniach **Cockpit** a **Štúdio** v sklápateľnej skupine
**Služby a pripojenie — služba, pripojenie, kvalita obrazu, geometria** pod kartami; v usporiadaní
**Asistent** sú pod *Viac*. Karta **Diagnostika** vedľa nich zobrazuje stav
obrazu a streamu.

| Tlačidlo/pole | Účinok |
|---|---|
| **IP kamery** | predvolené `192.168.42.1` — zmeňte len vtedy, ak kamera odpovedá na inej adrese. |
| **Pripojiť** | pripojí toto okno k bežiacej službe (automaticky pri spustení). |
| **Pripojiť Wi-Fi** | vráti adaptér tejto kamery späť na Wi-Fi kamery bez otvorenia nastavení Wi-Fi vo Windows (použije uložený profil Windows). Služba sa o to pokúša už pri spustení — tlačidlo je pre spojenie, ktoré sa neskôr prerušilo. |
| **Spustiť službu** / **Zastaviť službu** | spustí/zastaví službu Windows (spustenie môže vyžadovať práva správcu). Ak už beží, nič sa nestane. |
| **Reštartovať obraz** | núdzová pomoc, keď sa obraz zasekne. |
| **Zastaviť obraz** | čisto ukončí živý prenos — kamera dostane displej späť. |
| **Kvalita obrazu služby** | rozbaľovací zoznam hotových profilov (720p ako predtým, 1080p Lanczos, s/bez CAS doostrenia, s/bez GPU, 1440p) plus tlačidlo **Použiť**. Zoznam sa nastaví podľa **skutočného** stavu služby: iba keď sa pipeline *a* veľkosť obrazu presne zhodujú s profilom, je predvolený; inak nie je vybrané nič a riadok nižšie uvádza, čo hlási služba — nesprávne predvolený profil by bol tvrdením o nastavení, ktoré nebeží. **Použiť** si vyžiada práva správcu (UAC), reštartuje službu (obraz na niekoľko sekúnd zmizne) a je dostupné iba pre **nainštalovanú** verziu. Podrobnosti: §18. |

**Jedna inštancia na kameru.** Služba zvyčajne beží na pozadí automaticky.

### Hlava kamery

Potiahnite posúvač a pustite — hlava sa presunie na danú polohu. Posúvače si držia **požadované**
hodnoty, riadok s uhlom vyššie zobrazuje **skutočnú** polohu.

| Prvok | Význam |
|---|---|
| **Otáčanie** | −180° … +180°. 0° je dopredu, ±180° dozadu. Medzi približne −58° a −120° je **blokovaný sektor** (doraz); hodnoty za ním (až −180°, ľavá zadná strana) sú dosiahnuteľné priamym kliknutím. |
| **Náklon** | −60° … +90°. Pod −60° hlava narazí na doraz, preto tam posúvač končí. |
| **Objektív** | **Širokouhlý** alebo **Teleobjektív** — ktorý je nasadený. Teleobjektív posúva **celé** okno zoomu: 4,5× … 22,5× namiesto 1× … 15×. Podľa toho sa riadi rozsah a skokové body posúvača. Údaj zostáva v mierke samotného objektívu; služba ho pre kameru konvertuje (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), inak kamera hodnotu neprijme. |
| **Zoom** | 1× … 15× pri širokouhlom objektíve, 4,5× … 22,5× s teleobjektívom. Kamera má pevné skokové body (širokouhlý 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); medzitým je rozsah **plynulý**. Rovnaký príkaz ako lišta zoomu v aplikácii (cmd 9). Objektív mení hodnotu plynule (rampa) namiesto skoku — riadok nižšie zobrazuje hodnotu **načítanú späť z kamery**, čítanú dovtedy, kým sa ustáli. Hodnoty mimo okna kamera **ignoruje**, neobmedzuje — preto tam posúvač končí. |
| **Zoom 1×** (**Zoom 4,5×** s teleobjektívom) | späť na začiatok okna zoomu — hodnota, na ktorú kamera sama spadne pri zmene režimu. |
| **Čítať uhly** | načíta aktuálnu polohu späť z kamery. |
| **Stred (0°/0°/0°)** | presunie hlavu do stredovej polohy. |
| **Prebudiť hlavu** | prebudí spiacu hlavu. Spiaca hlava **ignoruje príkazy na polohu** a hlási nezmysly — najprv prebuďte, potom čítajte. |
| **Pohybovať hlavou naživo počas držania posúvača** | hlava sleduje počas ťahania (max. ~20 príkazov/s); bez zaškrtnutia sa pohne iba po pustení. |

Rotácia (roll) **nemá funkciu** na tomto zariadení.

### Protokol

Každá akcia a každá odpoveď služby, vrátane Wi-Fi automatizácie. **Vymazať** vymaže panel,
**Automatické posúvanie** udržiava najnovší riadok viditeľný.

### Verzia, aktualizácia, protokoly, odinštalovanie, pomocník

| Prvok | Účinok |
|---|---|
| **Verzia** | nainštalované zostavenie (zo súboru `VERSION` vedľa EXE). |
| **Pri spustení kontrolovať aktualizácie** / **Skontrolovať teraz** | hľadá najnovšie zostavenie na GitHub a na požiadanie ho nainštaluje (§12). |
| **Pomocník** | otvorí rýchly návod v aplikácii: šesť krokov k obrazu, pomoc s Wi-Fi, riešenie problémov — plus tlačidlá pre túto príručku ako PDF a pre priečinok, v ktorom je. Funguje bez internetu, teda aj v WLAN kamery. |
| **Exportovať logy (ZIP)…** | zhromažďuje protokol GUI, nastavenia, stav kamery, údaje o adaptéri/sieti a protokoly služby do **jedného ZIP súboru** — to je príloha pre žiadosť o podporu. |
| **Odinštalovať…** | odstráni službu a virtuálnu kameru; nastavenia v `C:\ProgramData\LunaBridge` zostávajú zachované. |

---

## 6. Druhá kamera (vlastný adaptér, vlastná služba)

Každá Luna Ultra dostane **vlastný Wi-Fi adaptér** a **vlastnú službu**; obidve kamery sú
`192.168.42.1`, odlíšiť ich možno iba podľa adaptéra (`ifIndex`).

1. Spárujte druhú kameru s **druhým** adaptérom (nastavenia, §4.1/§4.2).
2. Spustite **`Zweite-Kamera.cmd`** zo ZIP archívu **ako správca**.
   Pýta sa iba na **index adaptéra** (predvolené `46` = `WLAN 4`) a **SSID druhej
   kamery** (Enter = odvodí sa z uložených profilov Windows). Tým sa vytvorí služba
   **`LunaBridge 2`** s virtuálnou kamerou `LunaBridge 2 Virtual Camera`.
3. V klientovi prepínajte medzi kamerami hore (**Spravovať kameru:**) — riadok **Wi-Fi adaptér**
   zobrazuje, ktorá kamera je na ktorom adaptéri.

> Dve kamery na **jednom** adaptéri nefungujú: Windows môže byť na jednom adaptéri iba v jednej sieti.
> Spojenie sa potom preruší alebo párovanie nikam nevedie.

Z repozitára (vývoj) je to
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) s `-IfIndex` a `-WlanSsid`.

---

## 7. Wi-Fi automatizácia a prerušené spojenia

Služba vlastní spojenie s kamerou — aj naprieč reštartami počítača.

**Pri spustení služby:**

1. Wi-Fi kamery je **už pripojená** → nie je čo robiť, protokol to uvádza
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. **Nie je pripojená** a SSID je známe (`--wlan-ssid`, nastavené inštalátorom z
   párovania) → pripojí sa **uložený profil Windows** a služba čaká na spojenie
   (predvolene až 20 s, `--wlan-timeout-ms`).
3. **Nie je** nastavené SSID → služba ho odvodí z uložených profilov Windows. Ak sú uložené **dve**
   siete kamery, **neháda** — protokol vypíše obidve a pomenuje prepínač:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Počas behu — automatizácia sa opakuje:**

Pripojenie pri spustení je iba prvý pokus. **Pokiaľ neprichádza žiadny obraz**, služba skúša
znova **raz za minútu** (`--wlan-retry-sec`, predvolene `60`; `--no-wlan-retry` to vypne) — takže
kameru môžete zapnúť aj neskôr bez stlačenia čohokoľvek. Kým obraz beží, služba
sa na nič nepýta a nič nezapisuje.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Iba **prvé** zlyhanie behu nesie plnú nápovedu; opakovania uvádzajú len dôvod
(táto príručka sa neopakuje každú minútu). Keď to funguje, v protokole sa objaví riadok o pripojení
— obraz už môže prísť.

**Ak sa spojenie neskôr preruší**, tlačidlo **Pripojiť Wi-Fi** v hlavnom okne ho obnoví —
bez nastavení Wi-Fi vo Windows. Sieť musela byť **raz manuálne pripojená**: Windows
uloží profil pri prvom párovaní a iba takéto profily dokáže služba pripojiť.

**Správy v protokole** (tie dôležité — presne tak, ako sa zobrazujú v okne):

| Správa | Význam / čo robiť |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | prebieha pripájanie. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | všetko v poriadku, nie je potrebná žiadna akcia. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | pripojenie sa podarilo. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kamera nebola na tomto adaptéri nikdy pripojená manuálne (alebo je SSID napísané nesprávne). Uvedené siete musia patriť kamere — inak je vybraná nesprávna Wi-Fi karta. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adaptér chýba/zakázaný alebo je zapojený v inom počítači. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera je vypnutá, mimo dosahu alebo jej AP ešte nie je spustený. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | spárujte (§4.2) alebo zadajte SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows pripojenie odmietol (napr. poškodený profil) — pripojte sieť raz manuálne a potom to skúste znova. |

**Služba** hlási rovnakú automatizáciu vo svojom vlastnom protokole (`C:\ProgramData\LunaBridge\logs`,
s predponou `[wlan ]`). Dva z tých riadkov sú dôležité pri nastavovaní, pretože sa dejú pri spustení a
v okne sa **nezobrazujú**:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Ďalšie riadky služby: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatizácia **nie je náhradou za nastavenia Windows**: používa existujúce profily, ale
žiadne nevytvára. Po prvom párovaní už zoznam Wi-Fi vo Windows nepotrebujete.
Vypnete ju pomocou `--no-wlan`.

---

## 8. Beh bez GUI (služba ručne)

Služba je bežná aplikácia Windows a možno ju spustiť priamo:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Hlavné prepínače:

| Prepínač | Význam |
|---|---|
| `--ip` | adresa kamery, predvolene `192.168.42.1` |
| `--if-index` | **Wi-Fi adaptér pre túto kameru** — bez neho nemožno odlíšiť dve kamery. Iba záložná možnosť: číslo sa po reštarte môže zmeniť |
| `--if-guid` | **stabilná väzba adaptéra** — GUID rozhrania toho istého adaptéra (`Get-NetAdapter \| fl InterfaceGuid`). Má prednosť pred `--if-index`; ak adaptér chýba, platí index |
| `--wlan-ssid` / `--wlan-profile` | pripojiť sieť kamery (profil) pri spustení |
| `--wlan-timeout-ms` (predvolene 20000) / `--no-wlan` | čas čakania na pripojenie / vypnutie automatizácie |
| `--wlan-retry-sec` (predvolene 60) / `--no-wlan-retry` | opakovať pripojenie počas behu / žiadne opakovanie |
| `--ffmpeg` | cesta k `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuálna kamera |
| `--no-vcam` | iba stream/dekódovanie, bez virtuálnej kamery (diagnostika) |
| `--log <file>` | súbor protokolu |
| `--no-rewake` | vypnúť automatizáciu opätovného prebudenia hlavy (§11) |
| `--no-stall` / `--no-stall-wake` | strážca zaseknutia vypnutý / bez rebríka prebudenia (§9) |
| `--stall-rebuild <n>` | po n neúspešných pokusoch znovu zostaviť TCP reláciu (predvolene 6 ≈ 30 s, `0` = vypnuté) |
| `--seconds <n>` | ukončiť po n sekundách (0 = bežať ďalej) — pre testy |

Bez `--service` beží ten istý EXE ako konzolový proces a zostáva ovládateľný cez GUI.

---

## 9. Displej a živý obraz

* **Vrátiť displej** uvoľní displej kamery, **Získať obraz späť** ho zase prevezme.
* Pri spustení živého obrazu služba odošle príkaz **118 `{1:5}`** (vyklopenie hlavy) a **nikdy**
  118 `{1:1}` („zložiť pre album“ v aplikácii).
* **Ak sa hlava napriek tomu zaparkuje** (pohotovostný režim, plochý/šedý obraz), služba to sama rozpozná
  z dekódovaných snímok (`ParkedFrameDetector`) a hlavu znovu prebudí — nanajvýš jeden pokus každých 15 s.
  Vypnete pomocou `--no-rewake`.
* **Ak sa obraz zasekne, zatiaľ čo riadiaci kanál stále odpovedá** (počítadlo `frames=` v
  `service.log` prestane rásť, `connected=True` a kamera potvrdzuje každý príkaz), živá cesta je
  zaseknutá **vnútri kamery** — nie v ring, nie vo virtuálnej kamere, nie vo Wi-Fi. Služba
  eskaluje sama, jeden krok každých 5 s: `cmd 1`, od tretieho pokusu aj budiaca postupnosť
  (226/248/118) a od `--stall-rebuild` (predvolené: šiesty pokus, teda po asi 30 s) sa
  **relácia TCP zruší a znovu nadviaže**. Iba nová relácia znovu nadviaže živú cestu kamery
  (merané 2026-12-01: šesťminútové zaseknutie sa skončilo, len čo bola nadviazaná nová relácia). Každý krok sa
  zapíše do protokolu ako riadok `[stall]` (§14); vypnete pomocou `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kamera sa navyše sama zaparkuje podľa vlastného časovača **Auto Power Off**, keď nebeží žiadna relácia —
  ak má hlava zostať vyklopená, nastavte ho v zariadení na *Nikdy*.
* **Otvorený kontrolný bod:** či je displej kamery a živý obraz možný **zároveň**.
  Je preukázané, že aplikácia kamery pre Android zvládne oboje súčasne; pri LunaBridge to zatiaľ
  nebolo merané. Poznámka klienta to formuluje ako **vlastnosť zariadenia** („Displej kamery
  a živý obraz sa v zariadení navzájom vylučujú — tak je kamera navrhnutá a
  oficiálna aplikácia sa správa rovnako.“) — zatiaľ je podložený len poznatok o **LunaBridge**;
  tvrdenie o samotnom zariadení zostáva otvorené, kým sa neodmeria.

---

## 10. Nahrávanie, hlboké sledovanie a živý náhľad

Tieto tri ovládacie prvky ovládajú **kameru**, nie PC. Prechádzajú cez službu (§5, „riadiaci
kanál“) — aplikácia kamery **nie je** potrebná. Pri dvoch kamerách sa vždy vzťahujú na tú
vybranú hore: vyberte kameru, stlačte **Pripojiť** a potom použite tlačidlá.

### Nahrávanie

| Prvok | Účinok |
|---|---|
| **Spustiť nahrávanie** | spustí nahrávanie **v kamere**; živý obraz beží ďalej |
| **Zastaviť nahrávanie** | ukončí ho a ohlási názov súboru; súbor zostáva v kamere |
| **Nahrávanie:** | stavový riadok s kontrolkou: `pripravený` (kontrolka sivá), `nahrávanie <name>, <n> s` (kontrolka **červená**), po zastavení `Nahrávka uložená: <path>` (kontrolka sivá) |

* **Nahrávanie beží v kamere, s hodnotami nastavenými priamo v nej** (rozlíšenie, snímková frekvencia,
  formát). LunaBridge iba odosiela „start“/„stop“ — v aplikácii **nie sú** žiadne nastavenia nahrávania.
  Ak chcete 4K alebo inú snímkovú frekvenciu, nastavte ju v kamere.
* **Živý obraz a nahrávanie sa navzájom nevylučujú** (merané 2026-12-04: nezmenených ~30 fps
  počas nahrávania, relácia zostáva nadviazaná). Obraz idúci do OBS beží ďalej.
* **Súbor je na pamäťovej karte kamery, nie na PC.** Zobrazená cesta je
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — v systéme súborov Windows zámerne neexistuje.
  Ako ho získať: pripojte kameru cez USB alebo použite aplikáciu kamery.
* **Názov súboru dorazí ako samostatná správa**, asi tri sekundy **po** príkaze na zastavenie —
  nie ako jeho odpoveď. Krátko prázdny riadok nie je chyba.
* Keď nebeží žiadne nahrávanie, zastavenie ohlási `Nahrávanie neprebieha (…)`; príkaz potom
  nič neurobí.

### Hlboké sledovanie

| Prvok | Účinok |
|---|---|
| **Spustiť Deep Tracking** | ako **jedno stlačenie joysticku kamery**: kamera sama hľadá objekt a sleduje ho |
| **Zastaviť Deep Tracking** | zastaví sledovanie |
| **Deep Tracking:** | `off` alebo `aktívne <values>` s hodnotami hlásenými kamerou (`x=0.43 y=0.32 w=0.11 h=0.25`, všetky 0…1, relatívne k obrazu) |

* **Detekcia, nie ručný výber.** Kamera nájde objekt pomocou detekcie objektov/tvárí.
  Kreslenie rámu rukou (výber cieľa) je niečo iné a tu sa nepoužíva.
* **Po zastavení kamera deteguje ďalej** a hlási rám — ale **objekt už nesleduje**.
  Stavový riadok sa vráti na `off`. Čítať „prichádza rám“ ako „sledovanie beží“
  znamená chápať zastavené sledovanie nesprávne.
* Hneď po pripojení môže štart prísť **priliš skoro**; kamera ho odmietne s odôvodnením
  (`Sledovanie sa nechytá (…)`). Stačí stlačiť znova.
* Sledovaný obdĺžnik sa vykresľuje ako **červený rám** v živom náhľade (nižšie) — len kým sledovanie
  beží.

### Živý náhľad v aplikácii

* **Zobraziť náhľad** zobrazí obraz kamery **vnútri okna** (asi 230 px vysoký) — na kontrolu
  zarámovania, ostrosti a sledovania bez prepnutia do OBS.
* Náhľad číta **tú istú obrazovú pamäť, ktorú plní virtuálna kamera**; kameri neposiela **žiadnu druhú
  požiadavku na obraz** (kamera by druhú požiadavku zahodila). Preto tok, náhľad
  a nahrávanie bežia súčasne.
* Ak sa zobrazí `zatiaľ žiadna obrazová pamäť zo služby`, ešte nebol zostavený žiadny obraz — náhľad a
  tok dorazia spoločne. Obraz sa iba zobrazuje, **nie** ukladá a nikam neposiela; to, čo
  dostávajú OBS/Teams, je tá istá sekvencia snímok.
* Riadky protokolu služby zostávajú **nemecké**, aj v anglickej aplikácii (`service.log`), napr.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Súžitie s hlavou

* Spiaca hlava: najprv stlačte **Prebudiť hlavu**, potom **Čítať uhly** — dôkazom je
  **spätne načítaná hodnota**, nie odpoveď na príkaz.
* Po dlhšej dobe nečinnosti sa kamera sama zaparkuje; služba ju prebudí pri ďalšom obraze (§9).
* Polohy sa udávajú v stupňoch; dosiahnuteľné je otáčanie −180…+180° (blokovaný sektor −58…−120°),
  náklon −60…+90°, rotácia bez funkcie.

---

## 12. Aktualizácia

* **Automaticky:** „Pri spustení kontrolovať aktualizácie“ (predvolené) kontroluje stránku vydania na
  GitHube. Ak existuje novšie zostavenie, stiahne sa, overí sa jeho **kontrolný súčet SHA256**, archív
  sa rozbalí a inštalátor sa spustí s UAC. LunaBridge sa predtým zastaví a potom znovu spustí. Nastavenia v
  `C:\ProgramData\LunaBridge` zostávajú zachované.
* **Ručne:** stiahnite nový ZIP, rozbaľte, spustite `Install.cmd` — inštalátor rozpozná existujúcu
  inštaláciu a zachová väzbu adaptéra (`--if-guid`, prípadne `--if-index` ako náhradné) a cieľ
  Wi-Fi (`--wlan-ssid`). Ak existujúca inštalácia pozná len `--if-index`, inštalátor
  z neho odvodí GUID, kým adaptér ešte odpovedá pod týmto číslom.
  Bajtovo zhodné súbory sa nedotknú, a preto funguje aktualizácia nad bežiacou inštaláciou.
* **Nesúlad kontrolného súčtu** → **nič** sa nenainštaluje (ochrana pred poškodenými súbormi na stiahnutie). Stiahnite
  ZIP zo stránky vydania znova.

---

## 13. Odinštalovanie

* **Odinštalovať…** v klientovi (odoberie službu a virtuálnu kameru) **alebo**
* **`Uninstall.cmd`** z rozbaleného archívu ZIP **ako správca** **alebo**
* **Aplikácie a funkcie** → *LunaBridge*.

Nastavenia, protokoly a uložené párovanie kamery žijú v `C:\ProgramData\LunaBridge` a sú zámerne
zachované — na úplné odstránenie tento priečinok vymažte ručne.

---

## 14. Protokoly, diagnostika, podpora

**`Diagnose.cmd`** (v ZIP) zhromaždí stavovú správu o PC (zostavenie Windows, služby,
adaptéry, virtuálna kamera) a zapíše ju vedľa skriptu. **Exportovať logy (ZIP)…** v klientovi
navyše zhromaždí log rozhrania (GUI), nastavenia, stav kamery a logy služby.

Pre žiadosť o podporu prosím priložte **jeden** exportovaný ZIP a uveďte:

1. ktorý krok zlyháva (inštalácia / párovanie / Wi-Fi / obraz / virtuálna kamera),
2. ktoré zostavenie kamery (sériové číslo) a ktorý adaptér (riadok `Wi-Fi adapter`),
3. správu protokolu **doslovne** — pri problémoch s Wi-Fi riadok z §7 (služba protokoluje v nemčine).

---

## 15. Riešenie problémov

| Symptóm | Pravdepodobná príčina | Riešenie |
|---|---|---|
| `Control channel: not connected` | služba nebeží | **Spustiť službu** (správca) a potom **Pripojiť**. |
| Žiadny obraz v OBS/Teams | vybrané nesprávne zariadenie alebo služba zastavená | skontrolujte zoznam zariadení (§1), **Reštartovať obraz**. |
| Obraz zostáva čierny, hlava zložená | kamera v pohotovostnom režime | **Prebudiť hlavu**, nastavte `Auto Power Off` na *Nikdy*. |
| Párovanie nič nenájde | kamera vypnutá / BLE zaneprázdnené / nesprávny názov | zapnite kameru, vymažte názov BLE, znova **Spustiť párovanie**. |
| Párovanie uspeje, ale žiadny obraz | sieť kamery nie je pripojená | stlačte **Pripojiť Wi-Fi**, skontrolujte riadky protokolu v §7. |
| Wi-Fi vypadne po pohotovostnom režime | úspora energie adaptéra | Správca zariadení → **Riadenie spotreby**: zrušte začiarknutie „Povoliť počítaču vypnúť toto zariadenie“. |
| Internet zmizne, keď beží kamera | kamera na jedinom adaptéri Wi-Fi | použite **druhý adaptér** (§2). |
| Druhá kamera nedodáva žiadny obraz | rovnaký adaptér, rovnaký ring | vlastný adaptér + vlastná služba (§6). |
| Virtuálna kamera po aktualizácii chýba | filter nie je zaregistrovaný | spustite znova `Install.cmd` (správca). |
| Obraz skosený, niekoľkokrát zdvojený, šedý (OBS/Teams/Zoom) | tok z kamery a ring mali rôzne veľkosti — filter je stavaný pre pevných 1280×720 | **Nainštalujte aktualizáciu** (§12): od 1.1.7 služba škáluje tok na veľkosť ringu (do 1.1.8 natiahnutý — pozri ďalší riadok). Ak ring stále nesúhlasí, filter zobrazí **čierny** obraz namiesto posunutého obrazu a `service.log` uvedie obe veľkosti („WARNUNG: Ring liefert …“) — exportujte protokoly (§14). |
| Obraz sa zasekne, riadiaci kanál odpovedá, `frames=` v `service.log` prestane rásť | kamera na tejto relácii nedodáva video — jej živá cesta je zaseknutá (nie je to problém Wi-Fi, ringu ani filtra) | Od **1.1.8** služba počká asi 30 s a sama znovu nadviaže reláciu TCP (§9); predtým **Reštartovať obraz** alebo reštart služby. Trasovanie: riadky `[stall]` v protokole (§14). |
| Obraz natiahnutý do strán alebo zvisle stlačený (nesprávny pomer strán v OBS/Teams/Zoom) | kamera nevysiela 16:9 (napr. 4:3 alebo na výšku), zatiaľ čo ring a filter sú pevne na 1280×720. Do **1.1.8** ffmpeg tok tvrdo **naťahoval** na 1280×720 | **Nainštalujte 1.1.10** (§12): služba škáluje so zachovaním pomeru strán a zvyšok doplní **čiernymi pruhmi** — obraz je potom správny, s čiernou po stranách (alebo hore/dole). Trasovanie: `[stat ] Hinweis: Kamera streamt WxH …` v `service.log` (§14). |
| Nič nie je jasné | — | **Exportovať logy (ZIP)…** a §14. |

---

## 16. Súbory v balíčku

| Súbor | Účel |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | inštalácia / odinštalovanie (správca) |
| `Install-LunaBridge.ps1` | inštalátor, ktorý volá `Install.cmd` |
| `Zweite-Kamera.cmd` | vytvorí druhú službu pre druhú kameru |
| `install-lunabridge2.ps1` | skript, ktorý za tým stojí (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | stavová správa o PC |
| `Set-LunaBridgeQuality.ps1` | zmení kvalitu obrazu služby (prepínače + reštart); tiež to, čo volá tlačidlo **Použiť** v aplikácii (§18) |
| `VERSION` | verzia balíčka (zobrazuje ju aj klient) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | tento manuál ako PDF |
| `README-INSTALL.md` / `.en.md` | stručný sprievodca inštaláciou |
| `THIRD-PARTY.md` / `.en.md` | licencie pribalených komponentov tretích strán |
| `payload\` | programy, ffmpeg, virtuálna kamera; `payload\client\help\` obsahuje PDF, ktoré otvára tlačidlo Pomocník |
| `payload\checksums.sha256` | kontrolné súčty všetkých súborov balíčka (inštalátor podľa nich overuje) |

## 17. Výstup NDI (OBS, vMix, DistroAV)

Každá služba navyše ohlási svoj obraz v sieti ako **zdroj NDI** — žiadny softvér navyše, žiadny druhý
tok z kamery. Zdroj sa volá

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Názov pred zátvorkami je názov počítača Windows; pochádza z modulu NDI runtime, nie z
LunaBridge. Presne tento reťazec vyberáte v OBS (DistroAV/NDI) alebo vMix.

**Cena:** žiadna, kým sa nikto nepozerá. Ak nie je pripojený žiadny prijímač, služba nezkopíruje žiadnu snímku
a nič neposiela; až keď sa prijímač pripojí, ring sa číta. Sledujte riadok **NDI:** v
hlavnom okne:

| Zobrazenie | Význam |
|---|---|
| `aktívne (1 receiver)` | prijímač je pripojený, snímky prúdia |
| `aktívne (waiting for receivers)` | zdroj je ohlásený, nikto sa nepozerá |
| `off` | výstup NDI vypnutý (`--no-ndi`) |
| `runtime not found` | modul NDI runtime na tomto PC chýba (zadarmo z ndi.video) |
| `neznáme` | služba je staršia než táto funkcia |

**Požiadavka:** bezplatný modul NDI runtime (NDI 5 alebo 6, „NDI Runtime“ z ndi.video) na počítači, ktorý
spúšťa službu. Bez neho LunaBridge funguje ďalej bez zmeny — iba riadok NDI hlási
`runtime not found`. Kým je to tak, hlavné okno zobrazuje vedľa riadku NDI tlačidlo **Stiahnuť NDI runtime**;
otvorí oficiálnu stránku na stiahnutie (ndi.video). Nástroje NDI Tools obsahujú runtime
a sú zadarmo. Prijímače NDI musia hľadať v bežnej sieti LAN/WLAN — nie v izolovanej podsieti prístupového bodu
samotnej kamery `192.168.42.0/24`.

**Vypnutie alebo premenovanie** — rovnako ako názov virtuálnej kamery, nastavenie v čase inštalácie:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # žiadny zdroj NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # iný názov zdroja
```

Bez argumentov je NDI **zapnuté** a nesie názov virtuálnej kamery (`--vcam-name`), teda
`LunaBridge` alebo `LunaBridge 2`. Nastavenie žije v registrácii služby; neskoršia zmena
znamená spustiť inštalačný skript znova ako správca.

**Dve kamery, dva zdroje:** kamera 1 a kamera 2 bežia ako samostatné služby so samostatnými ringmi
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — preto sa v OBS objavia dve nezávislé zariadenia NDI,
z ktorých každé možno snímať samostatne.

## 18. Kvalita obrazu (škálovanie, GPU, doostrovanie)

Kamera posiela **720p cez Wi-Fi**. Služba dekóduje HEVC a ukladá snímky NV12 do zdieľaného
ringu, z ktorého číta virtuálna kamera, náhľad a NDI. *Ako* to robí, je nastavenie
služby: predvolené je presne správanie, ktoré ste mali, a na požiadanie škáluje pomocou Lanczos,
dekóduje na GPU a doostruje adaptívne podľa kontrastu.

| Prepínač | Hodnoty | Predvolené |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staré správanie) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | ohlásená veľkosť (ring, virtuálna kamera, NDI) | `1280` / `720` |

**Montáž nad hlavou a zrkadlenie (`--flip`, `--mirror`).** `--flip on` otočí obraz o 180° — pre
kamery visiace hore nohami z nosníka alebo ramena. Je to skutočné otočenie, nie zrkadlenie osi:
služba vypočíta `hflip,vflip`. `--mirror on` zrkadlí vodorovne (`hflip`), pre teleprompter a
zrkadlové zostavy. Obe prebiehajú **pred** zdieľaným ringom, takže sa vypočítajú raz a sú potom správne pre
virtuálnu kameru, NDI aj náhľad zároveň — nie trikrát.

V aplikácii sú oba prepínače pod **Služby a pripojenie → Geometria obrazu** („Otočiť o 180° (montáž nad hlavou alebo na ramene)“ a
„Zrkadliť horizontálne“), s tlačidlom **Použiť geometriu** priamo pod nimi. Rovnako ako škálovanie a
doostrovanie patria k registrácii služby, ale majú vlastné tlačidlo: **Použiť geometriu** zapíše **iba**
`--flip`/`--mirror` a reštartuje službu (UAC) — veľkosť, škálovanie a
doostrovanie zostávajú, ako sú, pretože skript preberá prepínače, ktoré nie sú zadané, z
existujúcej registrácie. Tlačidlo **Použiť** v bloku kvality vyššie zapíše geometriu spolu
s vybraným profilom. Obe tlačidlá reštartujú službu a vyžadujú práva správcu. Kým
je geometria bežiacej služby neznáma, sú prepínače uzamknuté — lepšie nechať ich na pokoji,
než omylom zrušiť existujúce otočenie.

**Otáčanie a náklon sa riadia otočením.** Pri otočenom obraze aplikácia automaticky obráti smer posúvača a predvolieb,
takže „vľavo“ skutočne ide vľavo. Pri zrkadlenom obraze sa obráti vodorovná os;
pri 180° obe osi. Týka sa to posúvačov, klávesov so šípkami aj predvolieb — uložená
predvoľba vždy nabehne na to isté miesto v obraze, nech beží akákoľvek geometria.

**Praktická poznámka k `--hwdec cuda`:** pri hardvérovom dekódovaní sa dekódované snímky skopírujú späť z
VRAM do systémovej RAM (`hwdownload`), než dorazia do zdieľaného ringu `LunaBridgeFrames` a do NDI. Na
slabej iGPU znamenajú dve kamery bežiace s `--hwdec`, že toto spätné čítanie prebieha dvakrát po tej istej zbernici PCIe — pri
720p30 môže čisté dekódovanie na CPU (`off`) dať nižšie zaťaženie zbernice a stabilnejšie snímkové frekvencie než `--hwdec`.

**Zmena v aplikácii:** *Služby a pripojenie → Kvalita obrazu služby* → zvoľte profil → **Použiť**.
Zoznam je nastavený na **skutočný** stav (pozri §5): ak pipeline *aj* veľkosť zodpovedajú žiadnemu profilu, nič
nie je predvybrané a riadok nižšie uvádza, čo služba skutočne hlási. **Použiť** vyžaduje práva správcu
(UAC) a reštartuje službu — obraz na niekoľko sekúnd vypadne. **Potom náhľad,
virtuálna kamera a NDI samy prevezmú novú veľkosť obrazu** — aplikáciu nie je potrebné
reštartovať; náhľad sa sám prestavia na novú veľkosť. Záznam kamery v
Teams/OBS zostáva; virtuálna kamera sa **znovu nevytvára**, pretože jej nové vytvorenie by zanechalo
duplicitné záznamy.

**Zmena v termináli** (ten istý skript, ktorý volá tlačidlo):

```powershell
# 1080p, Lanczos, dekódovanie na GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + doostrenie CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# zobraziť, nič nemeniť
.\Set-LunaBridgeQuality.ps1 -DryRun

# späť na predvolené (720p, bez filtrov)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# bez reštartu (nové prepínače sa použijú pri ďalšom spustení služby)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skript potrebuje **práva správcu** (zapisuje do registrácie služby). Mení iba
prepínače kvality; názov kamery, adaptér Wi-Fi, názov NDI a všetko ostatné v registrácii zostáva
ako predtým. Zapisuje do `C:\ProgramData\LunaBridge\quality.log`.

**Pri inštalácii alebo aktualizácii** prijíma `Install-LunaBridge.ps1` tie isté nastavenia (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Aktualizácia
**bez** týchto prepínačov zachová to, čo služba už mala — nastavenie prežije aktualizácie,
a odinštalovanie ho odstráni spolu so službou.

**Dve čestné poznámky.** Škálovanie si nevymýšľa žiadny detail: zdroj zostáva 720p a prínosom je *jeden* dobrý
krok škálovania pomocou Lanczos namiesto druhého, lacného kroku vnútri Teams alebo OBS, plus doostrenie CAS
proti mäkkosti, ktorú za sebou zanecháva kompresia Wi-Fi. 1440p/2160p zväčší obraz, nie
že by ho zlepšily. A prepínače **musia** zodpovedať veľkosti obrazu ringu — preto virtuálna kamera číta
veľkosť z hlavičky ringu a ohlasuje presne to, čo služba produkuje; veľkosť zmenená
ručne bez reštartu služby vám nedá žiadny obraz.

**Dve kamery:** nastavenie patrí vždy *jednej* službe. Pre kameru 2 zvoľte službu `LunaBridge2`
(`-ServiceName LunaBridge2`) alebo prepnite kameru v zozname kamier aplikácie — zoznam potom
zobrazí hodnoty danej kamery.

---

## 19. Predvoľby, Stream Deck/Companion a tally

### Predvoľby (pevné polohy kamery)

Šesť slotov na kameru. Každý slot je tlačidlo v lište nad osami: **ľavé kliknutie vyvolá**,
**pravé kliknutie** otvorí ponuku (vyvolať, uložiť/prepísať, premenovať, vymazať). Tlačidlo **Aktuálna poloha do slotu**
uloží aktuálnu polohu do zvoleného slotu.

Predvoľba si pamätá **otáčanie, náklon, krok zoomu a objektív** (širokouhlý alebo tele). Objektív sa nastaví prvý,
pretože teleobjektív posúva celé okno zoomu — „6×“ zo širokouhlého objektívu je potom iná
veľkosť obrazu. Krok zoomu sa použije len vtedy, keď sa zmestí do rozsahu ohláseného objektívu;
inak zoom zostane, ako je, a pohyb je aj tak správny.

**Ukladá sa meranie.** Pri ukladaní aplikácia načíta uhol z kamery
späť, namiesto toho, aby vzala polohu posúvača: posúvač je posledný *príkaz* a spiaca hlava ho nikdy
nevykonala. Po ručnom pohybe gimbalom už žiadna predvoľba nezodpovedá skutočnému uhlu —
zvýraznenie slotu potom samo zmizne, namiesto toho, aby ďalej svietilo.

Predvoľby patria **ku kamere**, nie k zoznamu: ukladajú sa pod názvom kanála (pipe) služby.
Dve kamery preto majú oddelené sady a premenovanie kamery v rozhraní ich nestratí. Žijú
v `settings.json` vedľa ostatných nastavení.

| Klávesa | Účinok |
|---|---|
| `Ctrl+1` … `Ctrl+6` | vyvolanie predvoľby 1–6 (aj na numerickej klávesnici) |
| `Ctrl+R` | spustenie/zastavenie nahrávania |

Klávesové skratky fungujú, kým má hlavné okno fokus — bez ohľadu na to, ktoré pole je vybrané.

### Lokálny riadiaci endpoint (Stream Deck, Companion)

Malá služba HTTP na **`127.0.0.1`**, v predvolenom stave **vypnutá**. Zapnete ju v **Nastaveniach**
(„Lokálny riadiaci endpoint“, predvolený port **17823**). Počúva výhradne na loopbacku, takže nie je
dosiahnuteľná zvonka; program, ktorý otvorí port, tak robí len na výslovnú žiadosť.

| Volanie | Účinok |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | vyvolanie predvoľby |
| `POST /api/recording/start` | spustenie nahrávania |
| `POST /api/recording/stop` | zastavenie nahrávania |
| `POST /api/recording/toggle` | prepnutie nahrávania |
| `POST /api/tracking/toggle` | prepnutie hlbokého sledovania |
| `POST /api/patrol/start` | spustenie kyvadlového pohybu (koncové body a rýchlosť z nastavení) |
| `POST /api/patrol/stop` | ukončenie kyvadlového pohybu (nie pozastavenie — diaľkový ovládač nemá tlačidlo pokračovať) |
| `POST /api/patrol/toggle` | prepnutie kyvadlového pohybu |
| `POST /api/replay/save` | uloženie vyrovnávacej pamäte okamžitého prehratia |
| `GET /api/status` | stav ako JSON |

Odpovede sú JSON — aj chyby, takže `curl | jq` sa nezadusí stránkou HTML. Neznáma cesta vráti
`404`, nesprávne sloveso `405` (`GET /api/recording/start` nič neprepne), predvoľba mimo 1–6
`400`. Stav pochádza z toho istého dopytovania, ktoré zobrazuje okno; príkazy ho aktualizujú okamžite, takže
dopyt hneď po `POST` nehlási stav z predtým. Polia, ktoré služba nepozná,
sa z JSON **vynechajú**, namiesto toho, aby sa hlásili ako `0` — „neznáme“ a „0 %“ sú rôzne
tvrdenia.

```powershell
# zobraziť
curl.exe -s http://127.0.0.1:17823/api/status | jq

# vyvolanie predvoľby 3, prepnutie nahrávania
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# kyvadlový pohyb zapnúť a zase vypnúť
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

V **Bitfocus Companion** stačí tlačidlo *Generic HTTP* s `POST` na
`http://127.0.0.1:17823/api/preset/3`; stavové pole číta `GET /api/status` a zobrazuje
napr. `Recording` alebo `Tally`. **Poznámka:** `/api/replay/save` zapíše na disk ako klip sekundy z vyrovnávacej pamäte
— **služba** kvôli tomu musí bežať s `--replay-seconds <seconds>`. Bez vyrovnávacej pamäte volanie
čestne odpovie `409` s odôvodnením (`der Dienst läuft ohne Instant-Replay-Puffer`) namiesto
hlásenia úspechu; zapísaná cesta je v `Detail`. Pozri kapitolu 24.

### Indikácia nahrávania a tally

Na obraze náhľadu aplikácia zobrazuje to, čo hlási kamera a prijímač NDI:

| Indikácia | Význam |
|---|---|
| červený rámik + `REC` | kamera nahráva |
| zelený rámik + `PROGRAM` | prijímač NDI má obraz vo vysielaní (OBS DistroAV, vMix, TriCaster) |
| oranžový rámik + `PREVIEW` | prijímač NDI ho zobrazuje v náhľade |

Tally pochádza z `NDIlib_send_get_tally` v NDI odosielateľovi služby a objavuje sa aj v
`GET /api/status` (pole `Tally`). Ak runtime NDI chýba alebo služba o tally nič nehlási, aplikácia
nezobrazí **žiadny** rámik: zelený rámik by tu bol tvrdením a „nikto nenahráva“ a „neviem“ nie je
to isté.

---

## 20. Hardvérová telemetria kamery (batéria, SD karta, teplota)

Riadok **Hardvér:** v stavovom riadku zobrazuje to, čo kamera hlási o sebe — nie to, čo LunaBridge
predpokladá:

| Údaj | Zdroj v kamere |
|---|---|
| `Batéria 99 %` | notifikácia 8195/8196 (`BatteryInfo.level`); bez poľa škály je hodnota už percento |
| `zo siete` | `power_type = ADAPTER_` v tej istej správe — to je prevádzka zo siete |
| `Batéria 31 °C` | `BatteryInfo.temperature`, ak ju kamera posiela |
| `SD voľné 100 GB z 128 GB` | odpoveď na `cmd 166` (`GetStorageResp`) alebo notifikácia 8198 |
| `žiadna SD karta`, `SD karta plná`, `SD karta neformátovaná`, … | `card_state` z tej istej odpovede |
| `možno nahrať 1:30` | notifikácia 8225 (`StorageEncRemainInfo.record_time`, pole 1) |
| `kamera 38 °C` | notifikácia 8214 (`TempState.value`), s `horúca!` pri `HIGH`/`HIGH_SHUTDOWN` |

**Čo sa zámerne nezobrazuje.** Ak kamera ešte nič nehlásila, riadok znie
`zatiaľ žiadne hlásenie z kamery` — nie 0. Rozdiel je podstatný: hlásená batéria 0 % znamená „takmer
vybitá“, chýbajúce hlásenie znamená „neviem“. Zobrazenie, ktoré tieto dve veci stotožní, by prerušilo
nahrávanie, ktoré ešte beží. Z rovnakého dôvodu `GET /api/status` neznáme polia úplne **vynecháva**,
namiesto ich odoslania ako 0 alebo zástupnej hodnoty null.

**Farba.** Riadok sa zmení na **oranžový**, keď batéria klesne pod 15 %, na karte je voľných menej
ako 5 %, stav karty nedovoľuje nahrávanie alebo teplota hlási `HIGH`. Oranžová je upozornenie;
samotné nahrávanie je **červené** (pozri §19). Riadiaci skript môže tie isté hodnoty čítať z
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Prečo sa úroveň karty dopytuje.** Batéria prichádza sama (8195); úroveň karty nie —
notifikácia 8198 sa spustí len pri zmene (vloženie/vybratie karty, formátovanie), zatiaľ čo súbor
počas nahrávania stále rastie. Služba sa preto každých 30 sekúnd, kým je spojenie aktívne, pýta na
`cmd 166`, takže hodnota je nanajvýš pol minúty stará.

**Stav overenia.** Čísla polí a hodnoty výčtov pochádzajú z dumpu APK; dekodér je ukotvený na
bajtovo presnom zázname skutočnej správy o batérii a pokrytý unit testami
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Porovnanie **zobrazených** hodnôt s
bežiacou kamerou (batéria, karta, teplota) ešte stále chýba — dovtedy: riadok zobrazuje len to,
čo bolo hlásené, ale či kamera skutočne posiela každú hodnotu, sa nemeria.

## 21. Priradenie Wi-Fi kamery presne jednému adaptéru

V nastaveniach sa pod **Wi-Fi adaptér** nachádza tlačidlo **Priradiť profil iba tomuto adaptéru**. Zapíše
Wi-Fi profil kamery na vybraný adaptér a **odstráni ho zo všetkých ostatných bezdrôtových adaptérov** —
krok, ktorý by ste inak ručne zadávali do zoznamu Wi-Fi v systéme Windows: hľadať SSID, zadať heslo
a dúfať, že vstavaná karta nenájde kameru skôr.

**Prečo je čistenie to podstatné.** Profil uložený bez `interface=` sa ponúka na **každom** bezdrôtovom
adaptéri. Windows potom uprednostní AP kamery (192.168.42.x) pred domácou sieťou, len čo je v dosahu —
internetové pripojenie počas nahrávania vypadne bez viditeľnej príčiny. Na počítači s tromi
bezdrôtovými adaptérmi (vstavaný, dva USB) preto profil kamery skončí na všetkých troch, hoci patrí
na jeden. To je po výmene bežný prípad.

**Odkiaľ pochádzajú SSID a heslo.** Z **párovania** (§4). Bez neho tlačidlo nezapíše žiadny profil a
oznámi to. LAN adaptér nemôže niesť Wi-Fi profil; ak sa nejaký nachádza v zozname, tlačidlo odmietne
konať, namiesto vytvorenia chyby netsh, ktorá vyzerá ako skutočný problém.

**Čítanie protokolu.** Každý riadok nesie druh a výsledok:

| Druh | znamená |
|---|---|
| `Preflight` | skontrolované alebo vyčistené **pred** zápisom (zahŕňa nahradenie starého profilu) |
| `OtherAdapter` | profil odstránený z iného adaptéra (alebo: tam nebol prítomný) |
| `Import` | profil zapísaný na zvolený adaptér — pre všetkých používateľov, aby sa služba mohla pripojiť |
| `Verify` | zoznamy profilov **načítané späť** — rozhoduje len tento riadok |

Dôvod pre posledný riadok: `netsh wlan add profile` hlási „úspešné“ aj vtedy, keď z toho nič použiteľné
nevzišlo, a jeho návratový kód je nespoľahlivý. `Import/Ok` teda nie je dôkaz. Hotovo znamená
`Verify/Ok` na cieľovom adaptéri **a** `Verify/Ok` na každom ďalšom.

**Nahradenie profilu — a čo tlačidlo v hlavnom okne robí inak.** Tlačidlo v nastaveniach
nahradí existujúci profil; bežiaca Wi-Fi kamery na chvíľu vypadne. Odôvodnenie: heslo z kamery je
smerodajné, profil z predchádzajúceho párovania nesie starý kľúč a zlyhá s „nedá sa pripojiť“, zatiaľ
čo všetko vyzerá nastavené. Tlačidlo **Pripojiť Wi-Fi** v hlavnom okne
funguje inak: vytvorí **chýbajúci** profil (rovnaký postup, potom sa znovu pripojí), ale **existujúci**
ponechá na pokoji — takže bežiaca spojenie sa kliknutím nepreruší. Nastaví niečo len vtedy, keď
je adaptér ten **priradený v nastaveniach**: iba vtedy SSID, adaptér a GUID adaptéra preukázateľne
patria k sebe. Pre druhú kameru pozná jej adaptér len služba — nič sa tam nezapisuje, namiesto
vloženia profilu prvej kamery na nesprávny adaptér.

**Zoznam výberu zobrazuje len karty, ktoré môžu niesť profil.** Virtuálne `LAN-Verbindung*`
adaptéry, ktoré Windows pridáva k akejkoľvek Wi-Fi karte (Wi-Fi Direct), sa hlásia ako bezdrôtové,
ale v zozname nie sú: profil na takomto adaptéri sa nikdy nepoužije. Čo v zozname zostáva, je to
podstatné — vstavaná karta a USB dongle.

**Čo tlačidlo nerobí.** Neinštaluje žiadny ovládač, nepremenúva žiadny adaptér a nedotýka sa
párovania BLE. **Služba** prevezme zvolený adaptér len vtedy, keď nastavenia **uložíte** (viaže sa
cez `--if-guid`, pozri §8).

**Stav overenia.** Postup je testovaný proti simulovanému `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): poradie, čistenie ostatných adaptérov,
nahradenie a overovacie kroky. Merané na skutočnej zostave (2026-12-05, tri bezdrôtové
adaptéry): po priradení nesie kamera 1 (`WLAN 3`) presne `Luna Ultra XXXXXX.OSC`, kamera 2
(`WLAN 4`) presne `Luna Ultra 9SVKRS.OSC` a internetová karta (`WLAN 2`) **žiadny** profil
Luna; obe služby potom hlásia `connected=True` pri 30 fps. Namerané nie je to, čo zostáva: prípad
„vymeniť kartu a hneď priradiť“ — tam je dokázané **poradie**, nie správanie systému Windows pri
importe na **novo pripojený** USB adaptér.

## 22. Získanie nahrávok z pamäťovej karty kamery

Tlačidlo **Nahrávky…** v záhlaví hlavného okna (vedľa **Nastavenia**) otvára prehliadač
klipov: videá, ktoré sedia na karte **vo vnútri kamery** — pozrite si ich a pretiahnite ich do
počítača bez vybratia karty.

| Stĺpec | Zdroj |
|---|---|
| `Súbor` | `GET_FILE_LIST` (cmd 13) — **jeden** riadok na nahrávku, hoci na karte sedia dva súbory (pozri nižšie) |
| `Nahrané` | `GET_FILEINFO_LIST` (cmd 38); ak kamera mlčí, prevzaté z **názvu súboru** kamery — označené `(from the file name)` |
| `Dĺžka` | iba cmd 38 — inak `–`, nikdy neodhadované |
| `Veľkosť` | odpoveď hlavičky súborovej služby kamery, doplnená po zobrazení zoznamu |

**Zoznam prichádza cez službu; sťahovanie ide priamo do kamery.** Kamera povoľuje
presne **jedného** riadiaceho klienta: ak by sa prehliadač pripojil druhýkrát, kamera by zrušila
bežiacu živú reláciu (merané 2026-12-06 — obraz zhasol). Zoznam preto načíta **služba** vo svojej
vlastnej relácii (cmd 13/38 cez riadiaci kanál); priamo do kamery idú len samotné súbory, cez jej
HTTP súborovú službu (`192.168.42.1`). Táto služba podporuje aj bajtové rozsahy (Range).

**Dva súbory, jedna nahrávka.** Ku každej nahrávke kamera ukladá `VID_*.mp4` a jeho
kópiu s nízkym rozlíšením `LRV_*.lrv` (náhľadový materiál aplikácie v telefóne) — rovnaký časový
údaj na oboch. Prehliadač ich zlúči do **jedného** riadku; zobrazuje a sťahuje sa skutočný
súbor `VID_*.mp4`.

**Prečo veľkosť potrebuje obchádzku.** Na `HEAD` sa odpovedá `405 Not Allowed` (nginx 1.24.0) —
dopyt na veľkosť len cez hlavičku tam neexistuje. Preto sa posiela požiadavka na **jeden** bajt
(`Range: bytes=0-0`); kamera odpovie `206 Partial Content` s
`Content-Range: bytes 0-0/<total size>`. Telo sa nikdy nečíta — po drôte idú len hlavičky. Veľkosti
sa načítavajú **po** zostavení zoznamu (šesť naraz), takže kamera, ktorá nehlási žiadnu dĺžku, nezdržiava
zoznam; bez odpovede zostáva veľkosť `neznáme`.

**Sťahovanie.** Vyberte cieľový priečinok (predvolené: priečinok Videá používateľa), potom **Stiahnuť všetko…** alebo
**Stiahnuť výber…**. Ak nie je nič vybrané, **Stiahnuť výber…** stiahne všetko. Súbory sa
ukladajú **jeden za druhým** — kamera by mala počas zápisu ďalej streamovať:

- Súbor sa najprv zapíše do `<target>.part` a premenuje sa až po poslednom bajte. Prerušenie (kamera
  zmizne) tak zanechá zjavne **nedokončený** `.part` a nikdy polovičné MP4, ktoré vyzerá kompletné.
  **Zrušiť** robí presne to — `.part` zostáva ako dôkaz.
- K už obsadenému názvu sa pridá ` (1)`: sťahovanie nikdy neprepíše existujúcu
  nahrávku.
- Každý súbor sa hlási samostatne, nikdy ako dávka: súbor, ktorý zlyhá v strede zoznamu, neprejde ako
  úspech. Na konci riadok znie `x of y saved to <folder>` plus počet zlyhaní.

**Na karte sa nič nemení.** Neexistuje tu žiadne odstránenie, premenovanie ani prepísanie — iba čítanie a
sťahovanie.

**Stav overenia.** Merané proti skutočnej kamere (2026-12-06, kamera 1, skutočná karta s
39 nahrávkami): `cmd 13` vráti 78 záznamov (`VID_*.mp4` + `LRV_*.lrv` na nahrávku), `cmd 38`
mlčí — dátum teda pochádza z názvov súborov a **dĺžka** zostáva otvorená. Sťahovanie po tej istej
ceste prebehlo naživo: **53,4 MB**, bajtovo presne veľkosť, ktorú kamera ohlásila v `Content-Range`.
Pokryté unit testami (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: zoskupovanie, zostavenie názvu, kolízia názvov, tok `.part`) a
prepínačmi `--filelist`, `--filesize`, `--download` nástroja `LunaBridge.Probe`.

**Čo zámerne ešte chýba.** **Náhľadové obrázky** z rozširujúcej pipeline **nie sú**
implementované — zoznam zobrazuje názov, dátum, dĺžku a veľkosť, žiadnu statickú snímku. A kým
kamera neodpovie na cmd 38, stĺpec `Dĺžka` zostáva prázdny; to je vlastnosť kamery, nie
opomenutie.

---

## 23. Kyvadlový pohyb a odsadenie sledovania

Dve časti k obrazu, ktoré patria k sebe: kamera by sa mala **pohybovať sama** (kyvať tam
a späť medzi dvoma polohami) — a zatiaľ čo sleduje osobu, táto osoba by nemala sedieť **presne
v strede**, ale byť správne skomponovaná v obraze. Obe sídlia na karte **Kamera** v hlavnom okne
(v usporiadaní Asistent pod *Viac*).

### Kyvadlový pohyb („plynulý kyvadlový pohyb“)

Dve uložené polohy, tam a späť medzi nimi — pomaly a rovnomerne, nie v skokoch. Koncové body sú
**sloty predvolieb**: vyberte *od* a *do* (1–6), plus `speed` v stupňoch za sekundu a `dwell per end`
v sekundách. **Spustiť kyvadlový pohyb** ho začne, **Zastaviť kyvadlový pohyb** ho ukončí.

| Pole | Rozsah | Predvolené |
|---|---|---|
| Rýchlosť | 0,5 … 60 °/s (pod tým stojí na mieste, nad tým je to skok) | 6 |
| Zdržanie na konci | 0 … 3600 s | 3 |

**Prečo netrhá.** Kyvadlový pohyb poháňa **virtuálnu páčku** kamery (`cmd 226 MOVE` s
nákladom `VirtualRC`, uvoľnenú prázdnym `VirtualRC`) namiesto reťazenia cieľových uhlov. Reťaz
cieľov spustí nový nábeh/výbeh pre každý jednotlivý krok a vyzerá ako krokový motor; zatlačenie
páčky je príkaz **rýchlosti** a hlava sa pohybuje plynule, kým sa neuvoľní. Výmena bola
meraná na zariadení (2026-12-07): páčka 10 → **0,68 °/s**, páčka 30 → **2,05 °/s**, páčka 60 →
**4,13 °/s**, teda lineárne pri **0,0688 °/s na jednotku páčky**. Ak kamera príkaz pohybu odmietne,
protokol to uvedie (`Kyvadlový pohyb: kamera odmietla príkaz pohybu (<reason>) — pohyb prebieha, ale nie plynulo.`) namiesto predstierania, že kyvadlový pohyb je plynulý.

**Pozastaviť namiesto súboja.** Akýkoľvek manuálny pohyb hlavy — **stred**, vyvolanie predvoľby, potiahnutie
posúvača osi — kyvadlový pohyb **pozastaví**, namiesto toho, aby proti sebe regulovali dve miesta. To isté
sa stane, len čo sa zapne **deep tracking**: hlava je vtedy potrebná. V oboch prípadoch stavový
riadok uvádza *prečo* bol pozastavený („manuálny pohyb“, „sledovanie je aktívne“). Jedno kliknutie na **Zastaviť kyvadlový pohyb** obnoví
pohyb na tom istom mieste, druhé ho natrvalo ukončí.

**Čo nefunguje.** Kým kyvadlový pohyb beží, koncové body, rýchlosť a zdržanie sú **uzamknuté** (ich
zmena za behu by ohla bežiacu riadiacu slučku). *Od* a *do* nesmú byť to isté
miesto a prázdny slot sa nahlási, namiesto tichého presunu doň. Kyvadlový pohyb patrí
**kamere** — jeho nastavenie žije v `settings.json` pod názvom kanála služby a prepnutie kanála
ho prevezme (a pozastaví bežiaci kyvadlový pohyb).

### Odsadenie sledovania (kompozícia počas deep tracking)

Deep tracking sám vycentruje sledovanú osobu. Pre pravidlo tretín by však osoba mala stáť **vedľa**
stredu. Zaškrtávacie pole **Udržať osobu na tomto mieste** to zapína, posúvače
`X` (vpravo/vľavo) a `Y` (hore/dole) nastavujú miesto a **Pevné pozície** ponúkajú tých istých deväť
miest ako aplikácia Insta360.

**Miesto sa nastaví raz; kamera ho potom drží sama.** Zmena odošle `cmd 244 SET_PRESET_COMPOSITION`
**raz** — príkaz nesie **bod**, na ktorom by mal sedieť stred osoby (zlomok obrazu, pozri
nižšie), spolu s geometriou **markeru** aplikácie (`0.0591 × 0.1051`); odvtedy nasledovanie vykonáva
vlastná riadiaca slučka kamery. V počítači už nie je žiadna uzavretá slučka: skoršie zostavenie posielalo
malé uhlové kroky v takte 250 ms a tieto tiky kamera vnímala ako nový štart vlastného
regulátora a obraz trhal. Kamera kompozíciu nikdy nehlási späť (neexistuje správa
`8318`), preto rozhranie samo sleduje sledovací rámik `0x85`, aby zistilo, či miesto skutočne
dosadlo.

**Odsadenie je v zlomkoch obrazu, nie v stupňoch.** `X = 0.15` znamená „doprava o 0,15
šírky obrazu“ — a táto kompozícia zostáva rovnaká, či ste na širokouhlom objektíve alebo pri 22×
tele; v stupňoch by tá istá hodnota pri priblížení bola úplne iný obraz. Posúvače
bežia ±0,45 (pri 0,45 sedí osoba takmer na okraji) a predvolene 0. **Pevné pozície** nastavia
posúvače na jedno z deviatich miest; odošle sa potom presne tým istým výpočtom ako voľné
doladenie.

| Pevná pozícia | x | y |
|---|---|---|
| Vľavo | 0.267 | 0.447 |
| Stred | 0.470 | 0.447 |
| Vpravo | 0.674 | 0.447 |
| Vľavo hore | 0.267 | 0.224 |
| Hore | 0.470 | 0.224 |
| Vpravo hore | 0.674 | 0.224 |
| Vľavo dole | 0.267 | 0.671 |
| Dole | 0.470 | 0.671 |
| Vpravo dole | 0.674 | 0.671 |

(x doprava, y nadol; toto je deväť bodov mriežky aplikácie ako zlomky obrazu.)

**Stavový riadok** pod blokom uvádza, kde miesto stojí:

| Riadok | Význam |
|---|---|
| `Odsadenie vypnuté.` | zaškrtávacie pole nie je začiarknuté. |
| `Žiadne odsadenie — kamera centrovaná sama.` | zapnuté, ale X a Y sú 0. |
| `Čaká sa na Deep Tracking (obdĺžnik musí byť zobrazený).` | zapnuté, ale zatiaľ žiadny sledovací rámik. |
| `Nastavuje sa miesto …` | príkaz je na ceste. |
| `Udržiava <spot> — kamera prekomponovala (<n>× nastavené).` | sledovací rámik sa presunul na miesto. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | odoslané, ale rámik sa (ešte) nepohol. |
| `Kamera nepotvrdila miesto — čoskoro ďalší pokus (nie v takte slučky, aby obraz zostal stabilný).` | neúspešné nastavenie sa opakuje s rastúcimi pauzami (0,6 s, potom až 4 s), nie v takte slučky. |

**Merané na zariadení (2026-12-07).** S cieľom na `x 0.267 / y 0.447` sa rámik objektu
posunul z `0.400 / 0.191` na `0.149 / 0.111` a ustálil sa so svojím stredom na `0.295 / 0.454` —
požadované miesto, v rámci stotiny obrazu. Horný riadok (`y 0.223`) sa pri vysokom rámiku osoby
prichytí na okraj obrazu: marker sa tam nedostane a kamera ho pritlačí nahor — to je
vlastné správanie kamery, nie chyba klienta, a to isté zobrazuje aj aplikácia. Pretože
kamera kompozíciu nikdy nehlási späť (žiadne `8318`), „prijaté“ nie je „držané“, preto rozhranie
samo sleduje sledovací rámik a zapisuje „prekomponovala“ alebo „ešte viditeľne neprekomponovala“.
A ľavý okraj nie je to miesto: príkaz chce **stredový** bod — odoslanie veľkosti osoby namiesto
markeru spôsobí, že príkaz vyzerá, akoby nerobil nič.

### Cez lokálny riadiaci endpoint

`POST /api/patrol/start`, `/api/patrol/stop` a `/api/patrol/toggle` prepínajú kyvadlový pohyb (§19).
V `GET /api/status` sa ich stav objavuje ako polia **`Patrol`** („Pendelt Slot 1 ↔ Slot 3 …“, chýba,
keď je kyvadlový pohyb vypnutý) a **`TrackingOffset`** („X +0.15 / Y 0“, chýba bez bežiaceho
odsadenia) — takže kontrolná miestnosť rozlíši „vypnuté“ od „služba toto pole nepozná“.

### Stav overenia

Obe sú pokryté **unit testami** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): priamosť a časovanie kyvadlového pohybu, otáčanie a zdržanie, vynútenú
pauzu a výpočet miesta odsadenia a prechody stavov.

**Merané na zariadení (2026-12-07).** Výmena páčky kyvadlového pohybu je lineárna pri **0,0688 °/s na
jednotku páčky** (páčka 10 → 0,68 °/s, 30 → 2,05, 60 → 4,13) a odsadenie bolo merané proti
skutočnej osobe: s cieľom na `x 0.267 / y 0.447` sa rámik ustálil so stredom na `0.295 / 0.454`.
Otvorené zostáva to, že ide o jednotlivé merania — či to platí pre každé komponovanie a
každú osobu, je ďalší krok merania, nie hotový výsledok.

---

## 24. Okamžitá repríza na počítači

Posledné sekundy kamery sedia v pamäti služby a dajú sa na stlačenie tlačidla zapísať na disk ako
klip — bez dotknutia sa kamery a bez prerušenia nahrávania.

### Zapnutie

Vyrovnávacia pamäť je **predvolene vypnutá** (stojí pamäť; kto ju nepotrebuje, nemal by za ňu
platiť). Služba ju zapína dvoma prepínačmi:

| Prepínač | Význam |
|---|---|
| `--replay-seconds <n>` | dĺžka okna v sekundách; `0` (predvolené) znamená **vypnuté** |
| `--replay-dir <folder>` | cieľový priečinok; predvolený je `Clips` vedľa exe súboru služby |

Ukladajú sa **kódované** obrazové dáta (HEVC), nie dekódované snímky: 30 sekúnd je pár
megabajtov namiesto niekoľkých gigabajtov. Uloženie len prebaľuje, **neprekóduje** — klip
je bit za bitom to, čo kamera dodala.

### Uloženie

Tri spôsoby, ako urobiť to isté:

* Tlačidlo **Uložiť replay** v bloku *Nahrávanie* aplikácie (viditeľné hneď, ako služba beží
  s vyrovnávacou pamäťou; bez vyrovnávacej pamäte sa blok vôbec nezobrazuje).
* Skratka **`Ctrl+Shift+R`** (samotné `Ctrl+R` stále prepína nahrávanie).
* `POST /api/replay/save` cez lokálny riadiaci endpoint (§19) — napr. zo Stream Decku alebo Companionu.

Klip vždy začína na **kľúčovej snímke**, takže je dekódovateľný od svojej prvej snímky. Názov
súboru nesie moment uloženia (`Replay_2026-12-06_11-04-33.mp4`) — čo je to, čo ľudia myslia pod „práve
teraz“. Vyrovnávacia pamäť sa pri ukladaní **nevymazáva**: dve reprízy krátko po sebe sú bežný postup, druhá
nesmie prísť naprázdno.

Pod tlačidlom aplikácia zobrazuje, koľko je práve vo vyrovnávacej pamäti (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), cestu k naposledy zapísanému klipu — alebo dôvod zlyhania posledného pokusu (napr.
„vyrovnávacia pamäť je prázdna“ hneď po spustení).

### Stav overenia

Vyrovnávacia pamäť a remux sú pokryté **unit testami** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
okno a bajtový strop, rez na kľúčovej snímke, kratšia požiadavka a klip bez kľúčovej snímky (potom je
takto označený). Jeden test poháňa remux **so skutočným ffmpeg** nad testovacím súborom a súbor
spätne skúša (ffprobe hlási HEVC 1280×720, plný dekódovací beh sa dokončí).

**Proti skutočnej kamere zatiaľ nebola spustená žiadna repríza** — to je ďalší krok merania.

---

## 25. Rozhranie, farebný svet a obnovenie

### Tri usporiadania

Klienta sa dá preusporiadať pod **Rozhranie** v záhlaví — **Asistent**, **Cockpit** a
**Štúdio**. Všetky tri volajú **rovnaké funkcie**; líši sa len usporiadanie a voľba sa
pamätá.

| Usporiadanie | Čo zobrazuje |
|---|---|
| **Asistent** | tri najbežnejšie akcie vpredu — **Spustiť nahrávanie** (podtitul *na kartu kamery*, alebo **Zastaviť nahrávanie**, *beží — zastaviť tu*), **Uložiť posledné sekundy** (*okamžitá repríza zo živého obrazu*) a **Vyrovnať hlavu** (*vycentrovať, prebudiť alebo vyvolať predvoľbu*). Stavový riadok sleduje kameru (`Kamera sa kontroluje …`, `Kamera <name> je pripravená — obraz beží v <n> fps.`, `Kamera <name> je pripojená — obraz zatiaľ chýba.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Všetko ostatné sídli pod rozbaľovačom **Viac — hlava, predvoľby, obrazová cesta, pripojenie, diagnostika**. |
| **Cockpit** | plná tabuľa — obsah za kartami **Kamera**, **Obraz**, **Diagnostika** a **Protokol**. Toto je usporiadanie, ktoré opisuje §5. |
| **Štúdio** | ovládanie vľavo, veľký živý náhľad vpravo. |

### Farebný svet

Prepínač **farebného sveta** sídli v záhlaví (tooltip `Prepnúť farebnú schému (aktuálne: …)`) a
cyklí medzi **Ako Windows**, **Svetlá** a **Tmavá**. V tmavom svete sa spolu s oknom vyfarbia aj **titulkové lišty** systému Windows —
inak by nad tmavým oknom sedel jasný pruh. Téma sa
aplikuje pred vykreslením prvého okna, takže pri štarte nič neblikne na bielo.

### Obnovenie po jednotlivých oknách

Každé okno nastavení má tlačidlo **Obnoviť**. Vráti **polia tohto okna** na ich
predvolené hodnoty — nič iné. Najprv sa opýta: *„Obnoviť všetky polia v tomto okne na predvolené hodnoty? Párovanie
s kamerou zostáva zachované.“* Prepojenie s kamerou zostáva **zachované** (Wi-Fi kľúč, spárovaná kamera,
zvolený adaptér) a **nič sa nezapíše, kým nestlačíte Uložiť** — protokol potom znie *„Polia obnovené na
predvolené hodnoty — ešte neuložené.“* Nechcené obnovenie sa dá ešte zahodiť zatvorením okna bez uloženia.

Pre hlavné okno pozri §5; pre kyvadlový pohyb a kompozíciu sledovania pozri §23.

---

LunaBridge je nezávislý projekt, nie je pridružený k spoločnosti Insta360 (Arashi Vision Inc.).
„Insta360“ a „Luna“ sú ochranné známky spoločnosti Arashi Vision Inc., použité tu iba na identifikáciu.
Licencia: Apache-2.0.
