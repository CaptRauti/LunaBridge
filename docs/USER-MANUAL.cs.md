# LunaBridge — Uživatelská příručka

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [**Čeština**](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Vyberte si jeden ze šesti vestavěných stylů nebo importujte soubor .cube. Intenzitu pro virtuální kameru a NDI nastavte v rozsahu 0–100 %.

Vyberte styl, vypněte porovnání a klikněte na „Apply to virtual camera and NDI“. Chcete-li styl upravit, klikněte na „Disable output and edit“. Styl zůstane na výstupu aktivní až do restartování služby. Pomůcky pro sledování obrazu se zobrazují pouze v náhledu.

Tato příručka pokrývá **celou cestu od instalace až k běžícímu obrazu**: spárování kamery,
připojení k její Wi-Fi, přivedení obrazu do OBS/Teams, pohyb hlavy, druhá kamera,
automatická aktualizace, řešení potíží a odinstalace. Platí pro LunaBridge **1.1.5** a novější.

* Verze k tisku: `User-Manual.pdf` (je součástí ZIPu vedle tohoto souboru)
* Stručný průvodce instalací: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Architektura a stav fáze: [`README.md`](../README.md)

---

## 1. Co je LunaBridge

**Insta360 Luna Ultra** vysílá svůj živý obraz jako stream HEVC přes **vlastní Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge přijímá tento stream na **druhém adaptéru Wi-Fi**,
dekóduje jej na GPU a publikuje jako **virtuální kameru**.

| Cesta kamery | Název zobrazený aplikacím | určeno pro |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, starší aplikace Win32 |

Obě cesty zobrazují stejný obraz. Zvolte zařízení, které aplikace nabízí.

Zúčastňují se dva programy:

* **Služba Windows** (`lunabridge-service.exe`) — trvale vlastní spojení s kamerou. Běží bez
  přihlášeného uživatele a spouští se automaticky při startu.
* **Ovládací GUI** (`LunaBridge.Client`) — stav, párování, jezdce hlavy, protokoly, aktualizace. Okno můžete kdykoli zavřít — **obraz zůstává**, protože služba běží dál.

---

## 2. Požadavky

| | |
|---|---|
| OS | Windows 10 **2004 nebo novější** (build 19041) nebo Windows 11, 64bit |
| Disk | ~1 GB volného místa na `C:` (program, ffmpeg, runtime) |
| Práva | **Správce jen pro instalaci** (služba + virtuální kamera) |
| Wi-Fi | **dva** adaptéry Wi-Fi — viz poznámka níže |
| .NET | **není potřeba** — aplikace si přinášejí vlastní runtime |

> **Důležité: jeden adaptér Wi-Fi na kameru.** LunaBridge se váže na **jeden** adaptér (`--if-guid`,
> s `--if-index` jako záložní možností) a udržuje své spojení s přístupovým bodem kamery trvale. Použijte
> **druhý** adaptér (USB Wi-Fi stick) a nechte jej jen pro kameru. Pokud kameru spárujete přes
> jediný adaptér Wi-Fi v počítači, ztratí tento adaptér přístup k internetu — Windows nemohou být
> zároveň v domácí/kancelářské síti a v síti kamery.
>
> **Vazba se řídí GUID rozhraní adaptéru, ne jeho číslem.** Windows přidělují číslo
> (`--if-index`) znovu při každém spuštění — po restartu, přeinstalování ovladače nebo opětovném zapojení USB
> sticku může tentýž adaptér náhle nést jiné číslo a služba jej už nenajde
> ("kein Adapter mit ifIndex …", obraz zůstává černý). GUID se nemění. Instalátor
> proto zapisuje do služby obojí; starší instalace, která zná jen `--if-index`, se při dalším spuštění
> sama aktualizuje.

---

## 3. Instalace

1. Stáhněte `LunaBridge-<version>-win-x64.zip` ze
   [stránky vydání](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Rozbalte do **trvalé** složky, např. `C:\Tools\LunaBridge-1.1.5`
   (ne do `Temp` — ukazují tam informace pro odinstalaci).
3. Dvojkliknutím spusťte **`Install.cmd`** a potvrďte dotaz **UAC**.

Instalátor ověří balíček (SHA256), zkopíruje soubory do `C:\ProgramData\LunaBridge`
(podsložky `app`, `client`, `bin`; tam jsou i nastavení a protokoly), zaregistruje službu Windows
a virtuální kameru a vytvoří zástupce v nabídce Start a na ploše. Zobrazí se také záznam v
**Aplikace a funkce**. Neexistuje žádné druhé umístění: program běží zcela z
`C:\ProgramData\LunaBridge` a zástupci tam také ukazují.

> **SmartScreen.** Binární soubory nejsou podepsané (žádný certifikát pro podepisování kódu). Windows
> při prvním spuštění ohlásí "neznámý vydavatel" → **Další informace → Přesto spustit**. To je
> očekávané.

Instalátor je dvojjazyčný (němčina/angličtina, podle zobrazovacího jazyka Windows) a opakovatelný:
**opětovná instalace ze ZIPu je cesta k aktualizaci** (viz §12).

---

## 4. První spuštění

Pořadí: **adaptér → párování → připojení → obraz**. Obraz se objeví, jakmile je spojení navázáno.

### 4.1 Volba karty Wi-Fi pro kameru

1. Zapněte kameru (na baterii, ne jen při nabíjení).
2. Spusťte **LunaBridge Client** (nabídka Start) → **Nastavení…**
3. V bloku **„Adaptér Wi-Fi pro spojení s kamerou"** zvolte **druhý** adaptér.
   „Zobrazit pouze bezdrátové adaptéry" skryje LAN/Bluetooth, „Znovu načíst" znovu přečte seznam.
4. **Uložit**. Řádek **Adaptér Wi-Fi** v hlavním okně nyní zobrazuje zvolený adaptér včetně jeho
   `ifIndex` — to je mapování „tato kamera sedí na tomto adaptéru".

V dolní části téhož okna **Jazyk** přepíná rozhraní (němčina/angličtina); změna
se projeví po znovuotevření okna.

Bez zvolené karty Wi-Fi není nic připojeno: stavový řádek zůstává na
"(není vybrán adaptér Wi-Fi — otevřete nastavení)".

### 4.2 Spárování kamery (Bluetooth LE)

V **Nastavení**, blok **„Kamera a párování (Bluetooth LE)"**:

| Pole/tlačítko | Význam |
|---|---|
| **Název BLE** | nepovinné. Kamera inzeruje jen konec svého sériového čísla, např. `9SVKRS`. Ponecháno prázdné = vezme se nejsilnější zařízení nabízející službu `BE80` a ověří se podle informací o zařízení. |
| **SSID kamery** | název Wi-Fi kamery, např. `Luna Ultra 9SVKRS.OSC`. Nastaví se při párování. |
| **Spustit párování** | najde kameru přes BLE a přečte z ní **SSID a heslo Wi-Fi**, obojí uloží. |
| **Zrušit** | zruší probíhající pokus o párování. |
| **Simulace (bez kamery)** | zkušební běh bez rádia — jen pro řešení potíží. |

**Kamera si vyžádá schválení na svém displeji — potvrďte tam.** Protokol párování pak ukazuje např.
`Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`. Heslo se ukládá
do nastavení a **nezapisuje** se do protokolu.

### 4.3 Připojení

1. V hlavním okně stiskněte **Připojit** (probíhá automaticky při spuštění).
2. Pokud Wi-Fi kamery ještě není připojena, **služba se k ní sama připojí při spuštění** (viz §7) —
   nebo stisknete **Připojit Wi-Fi**.
3. **Řídicí kanál: připojeno (pipe '…')** a **Obraz: běží … fps** potvrzují provoz.
4. V OBS/Teams/Chrome zvolte virtuální kameru (§1) — obraz je tam.

---

## 5. Hlavní okno

Okno lze uspořádat třemi způsoby pod **Rozhraní** v záhlaví — **Asistent**, **Kokpit**
a **Studio** (všechny tři nabízejí stejné funkce; §25 je prochází). Vedle něj přepínač **barevného
schématu** cykluje **Podle Windows** / **Světlé** / **Tmavé** a překresluje spolu s oknem
i záhlaví oken Windows.

Zbytek této kapitoly popisuje uspořádání **Kokpit**. Jeho obsah je za čtyřmi kartami —
karta **Kamera** obsahuje ovládání kamery (stav, obraz, nahrávání, sledování a hlava), karta
**Obraz** nastavení obrazu (§18), karta **Diagnostika** stav obrazu a
streamu a karta **Protokol** protokol. Pole služby a připojení jsou ve vlastní sbalitelné skupině
**pod kartami** (v uspořádání **Asistent** je vše kromě tří velkých
tlačítek pod *Další*).

### Uspořádání Asistent

**Asistent** staví dopředu tři nejčastější akce:

| Tlačítko | Podtitulek |
|---|---|
| **Spustit nahrávání** (nebo **Zastavit nahrávání**, když běží) | *na kartu kamery* / *běží — zastavit zde* |
| **Uložit poslední sekundy** | *okamžité přehrání z živého obrazu* |
| **Vyrovnat hlavu** | *vycentrovat, probudit nebo najet preset* |

Nad nimi stavový řádek sleduje kameru — `Kamera se kontroluje …`, `Kamera <name> je připravena — obraz běží v <n> fps.`, `Kamera <name> je připojena — obraz ještě čeká.` nebo
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Vše ostatní — hlava, presety,
cesta obrazu, připojení, diagnostika a protokol — je sbaleno pod rozbalovačem **Další — hlava,
presety, cesta obrazu, připojení, diagnostika**. **Kokpit** je uspořádání, které popisuje zbytek této
kapitoly; **Studio** staví ovládání vlevo a velký náhled vpravo.

### Stav

| Řádek | Význam |
|---|---|
| **Služba** | stav služby: `Služba Windows běží` / `Služba Windows zastavena` / `spouští se služba Windows …` / `zastavuje se služba Windows …` / `žádná služba Windows (vývojový build)` |
| **Řídicí kanál** | spojení tohoto okna se službou: `připojeno (pipe '…')` nebo `nepřipojeno — spusťte službu a poté klikněte na Připojit` |
| **Obraz** | velikost ringu, snímková frekvence a zapsané snímky aktivní cesty kamery (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Úhel hlavy** | naposledy načtená poloha hlavy (`roll 0,0° · pitch 0,0° · yaw 0,0°`); před prvním „Načíst úhly" hlásí `(not in status — query with "Read angles")` |
| **Adaptér Wi-Fi** | vázaný adaptér + `ifIndex` — právě to rozlišuje dvě kamery; bez výběru `(není vybrán adaptér Wi-Fi — otevřete nastavení)` |
| **Kamera** | spárovaná kamera (název/sériové číslo) nebo `(nespárováno)` |
| **NDI** | stav výstupu NDI: `aktivní (1 receiver)` / `aktivní (waiting for receivers)` / `off` / `runtime not found` / `neznámé`. Dokud runtime chybí, tlačítko **Stáhnout runtime NDI** vedle řádku otevře oficiální stránku (ndi.video). Podrobnosti: §17. |
| **Hardware** | co hlásí **sama kamera**: `baterie 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Zobrazují se jen hlášené hodnoty — pokud kamera ještě nic neposlala, stojí tam `zatím žádné hlášení z kamery` místo 0. Řádek zoranžoví při baterii pod 15 %, téměř plné kartě nebo vysoké teplotě senzoru (nahrávání je červené, upozornění oranžové — nepleťte si je). Stejné hodnoty se objevují v `GET /api/status`, když je zapnutý místní řídicí endpoint. Podrobnosti: §20. |
| **Kvalita obrazu** | co služba **skutečně** počítá: `off`, nebo např. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Příznaky žijí v registraci služby a zná je jen služba — aplikace je zde pouze zrcadlí. Příliš stará služba, která pole nezná, hlásí `neznámá (starší služba)` místo odhadnutého řádku. Podrobnosti: §18. |

### Obraz

* **Vrátit displej** — vrátí displej kameře; živý obraz se pozastaví.
* **Znovu získat obraz** — vrátí živý obraz poté, co byl displej uvolněn.
* Poznámka v okně: displej kamery a živý obraz se v současném sestavení
  LunaBridge navzájem vylučují. Zda je možné **obojí zároveň**, je **otevřený kontrolní bod** této fáze projektu
  (aplikace kamery pro Android umí obojí; u LunaBridge to zatím nebylo měřeno). Podrobnosti: §9.

### Nahrávání a sledování

| Prvek | Účinek |
|---|---|
| **Spustit nahrávání** / **Zastavit nahrávání** | nahrávání **v kameře** s hodnotami nastavenými přímo v ní — živý obraz běží dál. Řádek **Nahrávání:** zobrazuje `připraveno`, `Probíhá nahrávání: <name>, <n> s` (kontrolka červená) a po zastavení `Nahrávání uloženo: <path>` — tato cesta je **v kameře**, ne v počítači. |
| **Spustit Deep Tracking** / **Zastavit Deep Tracking** | jako jedno stisknutí joysticku kamery: kamera sama hledá objekt a sleduje ho. Řádek **Deep Tracking:** zobrazuje `off` nebo `aktivní <values>`. |

### Živý náhled v aplikaci

* **Zobrazit náhled** zobrazuje obraz kamery **uvnitř okna** (stejné snímky jako v OBS, ale
  bez odesílání ven). Náhled čte stejnou obrazovou paměť jako virtuální kamera,
  proto stream, náhled a nahrávání běží zároveň; sledovaný obdélník se vykresluje navrch
  červeně. Bez obrazu hlásí `zatím žádná obrazová paměť ze služby`.

Nahrávání, hluboké sledování a náhled podrobně: §10.

### Služby a připojení (služba, připojení, kvalita obrazu, geometrie)

Tato tlačítka a pole jsou v uspořádáních **Kokpit** a **Studio** ve sbalitelné skupině
**Služby a připojení — služba, připojení, kvalita obrazu, geometrie** pod kartami; v
**Asistentovi** jsou pod *Další*. Karta **Diagnostika** vedle nich zobrazuje stav
obrazu a streamu.

| Tlačítko/pole | Účinek |
|---|---|
| **IP kamery** | výchozí `192.168.42.1` — měňte jen když kamera odpovídá na jiné adrese. |
| **Připojit** | připojí toto okno k běžící službě (automaticky při spuštění). |
| **Připojit Wi-Fi** | vrátí adaptér této kamery zpět na Wi-Fi kamery bez otevírání nastavení Wi-Fi ve Windows (používá uložený profil Windows). Služba to zkouší už při spuštění — tlačítko je pro spojení, které později vypadlo. |
| **Spustit službu** / **Zastavit službu** | spustí/zastaví službu Windows (spuštění může vyžadovat práva správce). Pokud už běží, nic se nestane. |
| **Restartovat obraz** | první pomoc, když obraz zamrzne. |
| **Zastavit obraz** | čistě ukončí živé vysílání — kamera dostane displej zpět. |
| **Kvalita obrazu služby** | rozbalovací seznam hotových profilů (720p jako dosud, 1080p Lanczos, s doostřením CAS/bez, s GPU/bez, 1440p) plus tlačítko **Použít**. Seznam se nastavuje podle **skutečného** stavu služby: předvolí se jen tehdy, když pipeline *a* velikost obrazu přesně odpovídají profilu; jinak není vybráno nic a řádek níže říká, co služba hlásí — chybně předvolený profil by byl tvrzením o nastavení, které neběží. **Použít** si vyžádá práva správce (UAC), restartuje službu (obraz na několik sekund vypadne) a je dostupné jen pro **nainstalovanou** verzi. Podrobnosti: §18. |

**Jedna instance na kameru.** Služba obvykle běží automaticky na pozadí.

### Hlava kamery

Táhněte jezdcem a pusťte — hlava se přesune do dané polohy. Jezdce drží **požadované**
hodnoty, řádek s úhly výše ukazuje **skutečnou** polohu.

| Prvek | Význam |
|---|---|
| **Otáčení** | −180° … +180°. 0° je dopředu, ±180° dozadu. Mezi přibližně −58° a −120° je **blokovaný sektor** (doraz); hodnoty za ním (až do −180°, levá zadní strana) jsou dostupné přímým kliknutím. |
| **Naklopení** | −60° … +90°. Pod −60° hlava narazí na doraz, proto tam jezdec končí. |
| **Objektiv** | **Širokoúhlý** nebo **Teleobjektiv** — který je nasazen. Teleobjektiv posouvá **celé** okno zoomu: 4,5× … 22,5× místo 1× … 15×. Rozsah jezdce a pevné body se řídí touto volbou. Údaj zůstává ve vlastní škále objektivu; služba jej pro kameru převádí (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), jinak kamera hodnotu nepřijme. |
| **Zoom** | 1× … 15× u širokoúhlého objektivu, 4,5× … 22,5× s teleobjektivem. Kamera má pevné krokové body (širokoúhlý 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); mezi nimi je rozsah **plynulý**. Stejný příkaz jako lišta zoomu aplikace (cmd 9). Objektiv najíždí plynule místo skoku — řádek níže zobrazuje hodnotu **přečtenou zpět z kamery**, čtenou tak dlouho, dokud se neustálí. Hodnoty mimo okno kamera **ignoruje**, nikoli omezuje — proto tam jezdec končí. |
| **Zoom 1×** (**Zoom 4,5×** s teleobjektivem) | zpět na začátek okna zoomu — hodnota, na kterou kamera sama spadne při změně režimu. |
| **Načíst úhly** | přečte aktuální polohu zpět z kamery. |
| **Střed (0°/0°/0°)** | přesune hlavu do středové polohy. |
| **Probudit hlavu** | probudí spící hlavu. Spící hlava **ignoruje příkazy k poloze** a hlásí nesmysly — nejprve probuďte, pak čtěte. |
| **Pohybovat hlavou živě, dokud je posuvník držen** | hlava sleduje, dokud táhnete (max. ~20 příkazů/s); bez zaškrtnutí se pohne jen když pustíte. |

Natočení (rotace) na tomto zařízení **nemá žádnou funkci**.

### Protokol

Každá akce a každá odpověď služby, včetně automatizace Wi-Fi. **Vymazat** vyprázdní panel,
**Automatické posouvání** udržuje nejnovější řádek viditelný.

### Verze, aktualizace, protokoly, odinstalace, nápověda

| Prvek | Účinek |
|---|---|
| **Verze** | nainstalované sestavení (ze souboru `VERSION` vedle EXE). |
| **Při spuštění hledat aktualizace** / **Zkontrolovat nyní** | hledá nejnovější sestavení na GitHubu a na požádání je nainstaluje (§12). |
| **Nápověda** | otevře stručného průvodce v aplikaci: šest kroků k obrazu, pomoc s Wi-Fi, řešení potíží — plus tlačítka pro tento manuál jako PDF a pro složku, ve které leží. Funguje bez internetu, tedy i v síti WLAN kamery. |
| **Exportovat protokoly (ZIP)…** | shromáždí protokol GUI, nastavení, stav kamery, údaje o adaptéru/síti a protokoly služby do **jednoho souboru ZIP** — to je příloha pro žádost o podporu. |
| **Odinstalovat…** | odebere službu a virtuální kameru; nastavení v `C:\ProgramData\LunaBridge` zůstávají zachována. |

---

## 6. Druhá kamera (vlastní adaptér, vlastní služba)

Každá Luna Ultra dostane **vlastní adaptér Wi-Fi** a **vlastní službu**; obě kamery jsou
`192.168.42.1`, rozlišuje je jen adaptér (`ifIndex`).

1. Spárujte druhou kameru s **druhým** adaptérem (nastavení, §4.1/§4.2).
2. Spusťte **`Zweite-Kamera.cmd`** ze ZIPu **jako správce**.
   Vyžádá si jen **index adaptéru** (výchozí `46` = `WLAN 4`) a **SSID druhé
   kamery** (Enter = odvodit z uložených profilů Windows). Tím se vytvoří služba
   **`LunaBridge 2`** s virtuální kamerou `LunaBridge 2 Virtual Camera`.
3. V klientu přepínejte mezi kamerami nahoře (**Ovládat kameru:**) — řádek **Adaptér Wi-Fi**
   ukazuje, která kamera sedí na kterém adaptéru.

> Dvě kamery na **jednom** adaptéru nefungují: Windows mohou být na jeden adaptér jen v jedné síti.
> Spojení pak vypadne nebo párování nikam nevede.

V repozitáři (vývoj) je to
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) s `-IfIndex` a `-WlanSsid`.

---

## 7. Automatizace Wi-Fi a vypadnutá spojení

Spojení s kamerou vlastní služba — i napříč restarty počítače.

**Při spuštění služby:**

1. Wi-Fi kamery je **už připojena** → není co dělat, protokol to hlásí
   („… ist auf 'WLAN 3' bereits verbunden.").
2. Není **připojena** a SSID je známo (`--wlan-ssid`, nastaví instalátor z
   párování) → připojí se **uložený profil Windows** a služba čeká na spojení
   (výchozí až 20 s, `--wlan-timeout-ms`).
3. Není nastaveno **žádné** SSID → služba jej odvodí z uložených profilů Windows. Pokud jsou uloženy **dvě** sítě
   kamery, **nehádá** — protokol vypíše obě a pojmenuje přepínač:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Za běhu — automatizace se opakuje:**

Připojení při spuštění je jen první pokus. **Dokud nedorazí obraz**, služba to zkouší
znovu **jednou za minutu** (`--wlan-retry-sec`, výchozí `60`; `--no-wlan-retry` to vypne) — takže
kameru můžete zapnout později, aniž byste na něco tiskli. Dokud obraz běží, služba
se na nic neptá a nic nezapisuje.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Plnou nápovědu nese jen **první** selhání jednoho běhu; opakování jmenují už jen
důvod (tato příručka se neopakuje každou minutu). Jakmile to funguje, v protokolu se objeví řádek
o připojení — obraz už může dorazit.

**Pokud spojení později vypadne**, tlačítko **Připojit Wi-Fi** v hlavním okně jej znovu připojí —
bez nastavení Wi-Fi ve Windows. Síť musela být **jednou připojena ručně**: Windows
uloží profil při prvním párování a jen takové profily může služba připojit.

**Hlášení v protokolu** (ta důležitá — přesně jak se zobrazují v okně):

| Hlášení | Význam / co dělat |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | probíhá připojování. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | vše v pořádku, není třeba nic dělat. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | připojení proběhlo úspěšně. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kamera nebyla na tomto adaptéru nikdy připojena ručně (nebo je SSID přepsáno špatně). Uvedené sítě musí patřit ke kameře — jinak je vybrána špatná karta Wi-Fi. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adaptér chybí/vypnut nebo zapojen do jiného počítače. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera vypnutá, mimo dosah nebo její AP ještě nestojí. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | spárujte (§4.2) nebo zadejte SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows připojení odmítly (např. poškozený profil) — připojte síť jednou ručně a pak to zkuste znovu. |

**Služba** hlásí stejnou automatizaci ve vlastním protokolu (`C:\ProgramData\LunaBridge\logs`,
s předponou `[wlan ]`). Dva z těch řádků jsou důležité pro nastavení, protože nastávají při spuštění a
v okně se **nezobrazují**:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Další řádky služby: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatizace **nenahrazuje nastavení Windows**: používá existující profily, ale žádné
nevytváří. Po prvním párování už seznam Wi-Fi ve Windows nepotřebujete.
Vypnete ji pomocí `--no-wlan`.

---

## 8. Spuštění bez GUI (služba ručně)

Služba je běžná aplikace Windows a lze ji spustit přímo:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Hlavní přepínače:

| Přepínač | Význam |
|---|---|
| `--ip` | adresa kamery, výchozí `192.168.42.1` |
| `--if-index` | **adaptér Wi-Fi pro tuto kameru** — bez něj nelze dvě kamery rozlišit. Jen záložní: číslo se může po restartu změnit |
| `--if-guid` | **stabilní vazba adaptéru** — GUID rozhraní téhož adaptéru (`Get-NetAdapter \| fl InterfaceGuid`). Má přednost před `--if-index`; pokud adaptér chybí, uplatní se index |
| `--wlan-ssid` / `--wlan-profile` | připojit síť kamery (profil) při spuštění |
| `--wlan-timeout-ms` (výchozí 20000) / `--no-wlan` | doba čekání na připojení / vypnout automatizaci |
| `--wlan-retry-sec` (výchozí 60) / `--no-wlan-retry` | opakovat připojení za běhu / žádné opakování |
| `--ffmpeg` | cesta k `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuální kamera |
| `--no-vcam` | jen stream/dekódování, bez virtuální kamery (diagnostika) |
| `--log <file>` | soubor protokolu |
| `--no-rewake` | vypnout automatizaci opětovného probuzení hlavy (§11) |
| `--no-stall` / `--no-stall-wake` | vypnout watchdog zaseknutí / bez žebříku probuzení (§9) |
| `--stall-rebuild <n>` | po n neúspěšných pokusech znovu sestavit relaci TCP (výchozí 6 ≈ 30 s, `0` = vypnuto) |
| `--seconds <n>` | ukončit po n sekundách (0 = běžet dál) — pro testy |

Bez `--service` běží stejné EXE jako konzolový proces a zůstává ovladatelné přes GUI.

---

## 9. Displej a živý obraz

* **Vrátit displej** uvolní displej kamery, **Znovu získat obraz** jej zase převezme.
* Při spuštění živého obrazu služba odešle příkaz **118 `{1:5}`** (rozložení hlavy) a **nikdy**
  118 `{1:1}` („složení pro album“ v aplikaci).
* **Pokud se hlava přesto zaparkuje** (pohotovostní režim, plochý/šedý obraz), služba to sama rozpozná
  z dekodovaných snímků (`ParkedFrameDetector`) a hlavu znovu probudí — nejvýše jeden pokus každých 15 s.
  Vypnete pomocí `--no-rewake`.
* **Pokud se obraz zasekne, zatímco řídicí kanál dál odpovídá** (počítadlo `frames=` v
  `service.log` přestane růst, `connected=True` a kamera potvrzuje každý příkaz), je živá cesta
  zaseknutá **uvnitř kamery** — ne v ringu, ne ve virtuální kameře, ne ve Wi-Fi. Služba
  eskaluje sama, jeden krok každých 5 s: `cmd 1`, od třetího pokusu také žebřík probuzení
  (226/248/118) a od `--stall-rebuild` (výchozí: šestý pokus, tedy po asi 30 s) se
  **relace TCP ukončí a znovu sestaví**. Jen nová relace znovu sestaví živou cestu kamery
  (změřeno 2026-12-01: šestiminutové zaseknutí skončilo, jakmile byla navázána nová relace). Každý krok se
  zaprotokoluje jako řádek `[stall]` (§14); vypnete pomocí `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kamera se navíc sama zaparkuje podle vlastního časovače **Auto Power Off**, když neběží žádná relace —
  pokud má hlava zůstat vysunutá, nastavte jej na zařízení na *Nikdy*.
* **Otevřený kontrolní bod:** zda je displej kamery a živý obraz možný **zároveň**.
  Je prokázáno, že aplikace kamery pro Android zvládne obojí současně; u LunaBridge to zatím
  nebylo změřeno. Poznámka klienta to formuluje jako **vlastnost zařízení** („Displej kamery
  a živý obraz se v zařízení navzájem vylučují — tak je kamera navržena a
  oficiální aplikace se chová stejně.“) — zatím je podložen jen poznatek o **LunaBridge**;
  tvrzení o samotném zařízení zůstává otevřené, dokud nebude změřeno.

---

## 10. Nahrávání, hluboké sledování a živý náhled

Tyto tři ovládací prvky ovládají **kameru**, ne PC. Procházejí přes službu (§5, „řídicí
kanál“) — aplikace kamery není **potřeba**. Při dvou kamerách se vždy vztahují na tu
vybranou nahoře: vyberte kameru, stiskněte **Připojit** a poté použijte tlačítka.

### Nahrávání

| Prvek | Účinek |
|---|---|
| **Spustit nahrávání** | spustí nahrávání **v kameře**; živý obraz běží dál |
| **Zastavit nahrávání** | ukončí je a ohlásí název souboru; soubor zůstává v kameře |
| **Nahrávání:** | stavový řádek s kontrolkou: `připraveno` (kontrolka šedá), `Probíhá nahrávání: <name>, <n> s` (kontrolka **červená**), po zastavení `Nahrávání uloženo: <path>` (kontrolka šedá) |

* **Nahrávání běží v kameře, s hodnotami nastavenými přímo v ní** (rozlišení, snímková frekvence,
  formát). LunaBridge pouze odesílá „start“/„stop“ — v aplikaci **nejsou** žádná nastavení nahrávání.
  Pokud chcete 4K nebo jinou snímkovou frekvenci, nastavte ji v kameře.
* **Živý obraz a nahrávání se navzájem nevylučují** (změřeno 2026-12-04: nezměněných ~30 fps
  během nahrávání, relace zůstává navázaná). Obraz jdoucí do OBS běží dál.
* **Soubor je na paměťové kartě kamery, ne na PC.** Zobrazená cesta je
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — v systému souborů Windows záměrně neexistuje.
  Chcete-li jej získat: připojte kameru přes USB nebo použijte aplikaci kamery.
* **Název souboru dorazí jako samostatná zpráva**, asi tři sekundy **po** příkazu k zastavení —
  ne jako jeho odpověď. Krátce prázdný řádek není chyba.
* Když neběží žádné nahrávání, zastavení ohlásí `Nahrávání neběží (…)`; příkaz poté
  nic neudělá.

### Hluboké sledování

| Prvek | Účinek |
|---|---|
| **Spustit Deep Tracking** | jako **jedno stisknutí joysticku kamery**: kamera sama hledá objekt a sleduje ho |
| **Zastavit Deep Tracking** | zastaví sledování |
| **Deep Tracking:** | `off` nebo `aktivní <values>` s hodnotami hlášenými kamerou (`x=0.43 y=0.32 w=0.11 h=0.25`, všechny 0…1, relativně k obrazu) |

* **Detekce, ne ruční výběr.** Kamera najde objekt pomocí detekce objektů/tváří.
  Kreslení rámečku rukou (výběr cíle) je něco jiného a zde se nepoužívá.
* **Po zastavení kamera detekuje dál** a hlásí rámeček — ale **objekt už nesleduje**.
  Stavový řádek se vrátí na `off`. Číst „přichází rámeček“ jako „sledování běží“
  znamená chápat zastavené sledování špatně.
* Hned po připojení může start přijít **příliš brzy**; kamera jej odmítne s odůvodněním
  (`Sledování nezabírá (…)`). Stačí stisknout znovu.
* Sledovaný obdélník se vykresluje jako **červený rám** v živém náhledu (níže) — jen dokud sledování
  běží.

### Živý náhled v aplikaci

* **Zobrazit náhled** zobrazí obraz kamery **uvnitř okna** (asi 230 px vysoký) — pro kontrolu
  zarámování, ostrosti a sledování bez přepnutí do OBS.
* Náhled čte **stejnou obrazovou paměť, kterou plní virtuální kamera**; neposílá kameře **žádné druhé
  vyžádání obrazu** (kamera by druhé vyžádání zahodila). Proto proud, náhled
  a nahrávání běží současně.
* Pokud se zobrazí `zatím žádná obrazová paměť ze služby`, ještě nebyl sestaven žádný obraz — náhled a
  proud dorazí společně. Obraz se pouze zobrazuje, **ne** ukládá a nikam neposílá; to, co
  dostávají OBS/Teams, je stejná sekvence snímků.
* Řádky protokolu služby zůstávají **německé**, i v anglické aplikaci (`service.log`), např.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Soužití s hlavou

* Spící hlava: nejprve stiskněte **Probudit hlavu**, poté **Načíst úhly** — důkazem je
  **zpětně načtená hodnota**, ne odpověď na příkaz.
* Po delší době nečinnosti se kamera sama zaparkuje; služba ji probudí při dalším obraze (§9).
* Polohy se udávají ve stupních; dosažitelné je otáčení −180…+180° (blokovaný sektor −58…−120°),
  naklopení −60…+90°, natočení bez funkce.

---

## 12. Aktualizace

* **Automaticky:** „Při spuštění hledat aktualizace“ (výchozí) kontroluje stránku vydání na GitHubu. Pokud
  existuje novější sestavení, stáhne se, ověří se jeho **kontrolní součet SHA256**, archiv se rozbalí a
  instalátor se spustí s UAC. LunaBridge se předtím zastaví a poté znovu spustí. Nastavení v
  `C:\ProgramData\LunaBridge` zůstávají zachována.
* **Ručně:** stáhněte nový ZIP, rozbalte, spusťte `Install.cmd` — instalátor rozpozná existující
  instalaci a zachová vazbu adaptéru (`--if-guid`, případně `--if-index` jako náhradní) a cíl
  Wi-Fi (`--wlan-ssid`). Pokud existující instalace zná jen `--if-index`, instalátor
  z něj odvodí GUID, dokud adaptér ještě odpovídá pod tímto číslem.
  Bajtově shodné soubory se nedotknou, a proto funguje aktualizace nad běžící instalací.
* **Neshoda kontrolního součtu** → **nic** se nenainstaluje (ochrana před poškozenými soubory ke stažení). Stáhněte
  ZIP ze stránky vydání znovu.

---

## 13. Odinstalace

* **Odinstalovat…** v klientovi (odebere službu a virtuální kameru) **nebo**
* **`Uninstall.cmd`** z rozbaleného archivu ZIP **jako správce** **nebo**
* **Aplikace a funkce** → *LunaBridge*.

Nastavení, protokoly a uložené spárování kamery žijí v `C:\ProgramData\LunaBridge` a jsou záměrně
zachovány — pro úplné odstranění tuto složku smažte ručně.

---

## 14. Protokoly, diagnostika, podpora

**`Diagnose.cmd`** (v ZIP) shromáždí stavovou zprávu o PC (sestavení Windows, služby,
adaptéry, virtuální kamera) a zapíše ji vedle skriptu. **Exportovat protokoly (ZIP)…** v klientovi
navíc shromáždí protokol rozhraní (GUI), nastavení, stav kamery a protokoly služby.

Pro žádost o podporu prosím přiložte **jeden** exportovaný ZIP a uveďte:

1. který krok selhává (instalace / párování / Wi-Fi / obraz / virtuální kamera),
2. které sestavení kamery (sériové číslo) a který adaptér (řádek `Wi-Fi adapter`),
3. zprávu protokolu **doslovně** — u problémů s Wi-Fi řádek z §7 (služba protokoluje v němčině).

---

## 15. Řešení potíží

| Příznak | Pravděpodobná příčina | Řešení |
|---|---|---|
| `Control channel: not connected` | služba neběží | **Spustit službu** (správce) a poté **Připojit**. |
| Žádný obraz v OBS/Teams | vybráno špatné zařízení nebo služba zastavena | zkontrolujte seznam zařízení (§1), **Restartovat obraz**. |
| Obraz zůstává černý, hlava složená | kamera v pohotovostním režimu | **Probudit hlavu**, nastavte `Auto Power Off` na *Nikdy*. |
| Párování nic nenajde | kamera vypnutá / BLE zaneprázdněno / špatný název | zapněte kameru, vymažte název BLE, znovu **Spustit párování**. |
| Párování uspěje, ale žádný obraz | síť kamery není připojena | stiskněte **Připojit Wi-Fi**, zkontrolujte řádky protokolu v §7. |
| Wi-Fi vypadne po pohotovostním režimu | úspora energie adaptéru | Správce zařízení → **Řízení spotřeby**: zrušte zaškrtnutí „Povolit počítači vypnout toto zařízení“. |
| Internet zmizí, když běží kamera | kamera na jediném adaptéru Wi-Fi | použijte **druhý adaptér** (§2). |
| Druhá kamera nedodává žádný obraz | stejný adaptér, stejný ring | vlastní adaptér + vlastní služba (§6). |
| Virtuální kamera po aktualizaci chybí | filtr není zaregistrován | spusťte znovu `Install.cmd` (správce). |
| Obraz zkosený, několikrát zdvojený, šedý (OBS/Teams/Zoom) | proud z kamery a ring měly různé velikosti — filtr je stavěn pro pevných 1280×720 | **Nainstalujte aktualizaci** (§12): od 1.1.7 služba škáluje proud na velikost ringu (do 1.1.8 natažený — viz další řádek). Pokud ring stále nesouhlasí, filtr zobrazí **černý** obraz místo posunutého obrazu a `service.log` uvede obě velikosti („WARNUNG: Ring liefert …“) — exportujte protokoly (§14). |
| Obraz se zasekne, řídicí kanál odpovídá, `frames=` v `service.log` přestane růst | kamera na této relaci nedodává video — její živá cesta je zaseknutá (není to problém Wi-Fi, ringu ani filtru) | Od **1.1.8** služba počká asi 30 s a sama znovu sestaví relaci TCP (§9); předtím **Restartovat obraz** nebo restart služby. Trasování: řádky `[stall]` v protokolu (§14). |
| Obraz natažený do stran nebo svisle stlačený (špatný poměr stran v OBS/Teams/Zoom) | kamera nevysílá 16:9 (např. 4:3 nebo na výšku), zatímco ring a filtr jsou pevně na 1280×720. Do **1.1.8** ffmpeg proud tvrdě **natahoval** na 1280×720 | **Nainstalujte 1.1.10** (§12): služba škáluje se zachováním poměru stran a zbytek doplní **černými pruhy** — obraz je pak správný, s černou po stranách (nebo nahoře/dole). Trasování: `[stat ] Hinweis: Kamera streamt WxH …` v `service.log` (§14). |
| Nic není jasné | — | **Exportovat protokoly (ZIP)…** a §14. |

---

## 16. Soubory v balíčku

| Soubor | Účel |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalace / odinstalace (správce) |
| `Install-LunaBridge.ps1` | instalátor, který `Install.cmd` volá |
| `Zweite-Kamera.cmd` | vytvoří druhou službu pro druhou kameru |
| `install-lunabridge2.ps1` | skript, který za tím stojí (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | stavová zpráva o PC |
| `Set-LunaBridgeQuality.ps1` | změní kvalitu obrazu služby (přepínače + restart); také to, co volá tlačítko **Použít** v aplikaci (§18) |
| `VERSION` | verze balíčku (zobrazuje ji i klient) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | tento manuál jako PDF |
| `README-INSTALL.md` / `.en.md` | stručný průvodce instalací |
| `THIRD-PARTY.md` / `.en.md` | licence přibalených komponent třetích stran |
| `payload\` | programy, ffmpeg, virtuální kamera; `payload\client\help\` obsahuje PDF, která otevírá tlačítko Nápověda |
| `payload\checksums.sha256` | kontrolní součty všech souborů balíčku (instalátor podle nich ověřuje) |

## 17. Výstup NDI (OBS, vMix, DistroAV)

Každá služba navíc ohlásí svůj obraz v síti jako **zdroj NDI** — žádný software navíc, žádný druhý
proud z kamery. Zdroj se jmenuje

    MACHINENAME (LunaBridge)        kamera 1
    MACHINENAME (LunaBridge 2)      kamera 2

Název před závorkami je název počítače Windows; pochází z modulu NDI runtime, ne z
LunaBridge. Přesně tento řetězec vybíráte v OBS (DistroAV/NDI) nebo vMix.

**Cena:** žádná, dokud se nikdo nedívá. Pokud není připojen žádný příjemce, služba nezkopíruje žádný snímek
a nic neposílá; teprve když se příjemce připojí, ring se čte. Sledujte řádek **NDI:** v
hlavním okně:

| Zobrazení | Význam |
|---|---|
| `aktivní (1 receiver)` | příjemce je připojen, snímky proudí |
| `aktivní (waiting for receivers)` | zdroj je ohlášen, nikdo se nedívá |
| `off` | výstup NDI vypnut (`--no-ndi`) |
| `runtime not found` | modul NDI runtime na tomto PC chybí (zdarma z ndi.video) |
| `neznámé` | služba je starší než tato funkce |

**Požadavek:** bezplatný modul NDI runtime (NDI 5 nebo 6, „NDI Runtime“ z ndi.video) na počítači, který
spouští službu. Bez něj LunaBridge funguje dál beze změny — jen řádek NDI hlásí
`runtime not found`. Dokud tomu tak je, hlavní okno zobrazuje vedle řádku NDI tlačítko **Stáhnout runtime NDI**;
otevře oficiální stránku pro stažení (ndi.video). Nástroje NDI obsahují runtime
a jsou zdarma. Příjemci NDI musí hledat v běžné síti LAN/WLAN — ne v izolované podsíti přístupového bodu
samotné kamery `192.168.42.0/24`.

**Vypnutí nebo přejmenování** — stejně jako název virtuální kamery jde o nastavení v době instalace:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # žádný zdroj NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # jiný název zdroje
```

Bez argumentů je NDI **zapnuté** a nese název virtuální kamery (`--vcam-name`), tedy
`LunaBridge` nebo `LunaBridge 2`. Nastavení žije v registraci služby; pozdější změna
znamená spustit instalační skript znovu jako správce.

**Dvě kamery, dva zdroje:** kamera 1 a kamera 2 běží jako samostatné služby se samostatnými ringy
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — proto se v OBS objeví dvě nezávislá zařízení NDI,
z nichž každé lze snímat samostatně.

## 18. Kvalita obrazu (škálování, GPU, doostřování)

Kamera posílá **720p přes Wi-Fi**. Služba dekóduje HEVC a ukládá snímky NV12 do sdíleného
ringu, ze kterého čte virtuální kamera, náhled a NDI. *Jak* to dělá, je nastavení
služby: výchozí je přesně chování, které jste měli, a na požádání škáluje pomocí Lanczos,
dekóduje na GPU a doostřuje adaptivně podle kontrastu.

| Přepínač | Hodnoty | Výchozí |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staré chování) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | ohlášená velikost (ring, virtuální kamera, NDI) | `1280` / `720` |

**Montáž nad hlavou a zrcadlení (`--flip`, `--mirror`).** `--flip on` otočí obraz o 180° — pro
kamery visící vzhůru nohama z nosníku nebo ramene. Je to skutečné otočení, ne zrcadlení osy:
služba vypočítá `hflip,vflip`. `--mirror on` zrcadlí vodorovně (`hflip`), pro teleprompter a
zrcadlová uspořádání. Obě probíhají **před** sdíleným ringem, takže se vypočítají jednou a jsou pak správné pro
virtuální kameru, NDI i náhled zároveň — ne třikrát.

V aplikaci jsou oba přepínače pod **Služby a připojení → Geometrie obrazu** („Otočit o 180° (montáž nad hlavou nebo na rameni)“ a
„Zrcadlit vodorovně“), s tlačítkem **Použít geometrii** přímo pod nimi. Stejně jako škálování a
doostřování patří k registraci služby, ale mají vlastní tlačítko: **Použít geometrii** zapíše **pouze**
`--flip`/`--mirror` a restartuje službu (UAC) — velikost, škálování a
doostřování zůstávají, jak jsou, protože skript přebírá přepínače, které nejsou zadány, z
existující registrace. Tlačítko **Použít** v bloku kvality výše zapíše geometrii spolu
s vybraným profilem. Obě tlačítka restartují službu a vyžadují práva správce. Dokud
je geometrie běžící služby neznámá, jsou přepínače uzamčené — je lepší je nechat na pokoji,
než omylem zrušit existující otočení.

**Otáčení a naklopení se řídí otočením.** U otočeného obrazu aplikace automaticky obrátí směr jezdce a presetů,
takže „vlevo“ skutečně jde vlevo. U zrcadleného obrazu se obrátí vodorovná osa;
u 180° obě osy. Týká se to jezdců, kláves se šipkami i presetů — uložený
preset vždy najede na stejné místo v obraze, ať běží jakákoli geometrie.

**Praktická poznámka k `--hwdec cuda`:** při hardwarovém dekódování se dekodované snímky zkopírují zpět z
VRAM do systémové RAM (`hwdownload`), než dorazí do sdíleného ringu `LunaBridgeFrames` a do NDI. U
slabé iGPU znamenají dvě kamery běžící s `--hwdec`, že toto zpětné čtení probíhá dvakrát po stejné sběrnici PCIe — u
720p30 může čisté dekódování na CPU (`off`) dát nižší zatížení sběrnice a stabilnější snímkové frekvence než `--hwdec`.

**Změna v aplikaci:** *Služby a připojení → Kvalita obrazu služby* → zvolte profil → **Použít**.
Seznam je nastaven na **skutečný** stav (viz §5): pokud pipeline *i* velikost odpovídají žádnému profilu, nic
není předvybráno a řádek níže uvádí, co služba skutečně hlásí. **Použít** vyžaduje práva správce
(UAC) a restartuje službu — obraz na několik sekund vypadne. **Poté náhled,
virtuální kamera a NDI samy převezmou novou velikost obrazu** — aplikaci není třeba
restartovat; náhled se sám přestaví na novou velikost. Záznam kamery v
Teams/OBS zůstává; virtuální kamera se **znovu nevytváří**, protože její nové vytvoření by zanechalo
duplicitní záznamy.

**Změna v terminálu** (stejný skript, který volá tlačítko):

```powershell
# 1080p, Lanczos, dekódování na GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + doostření CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# zobrazit, nic neměnit
.\Set-LunaBridgeQuality.ps1 -DryRun

# zpět na výchozí (720p, bez filtrů)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# bez restartu (nové přepínače se použijí při příštím spuštění služby)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skript potřebuje **práva správce** (zapisuje do registrace služby). Mění pouze
přepínače kvality; název kamery, adaptér Wi-Fi, název NDI a vše ostatní v registraci zůstává
jako dřív. Protokoluje do `C:\ProgramData\LunaBridge\quality.log`.

**Při instalaci nebo aktualizaci** přijímá `Install-LunaBridge.ps1` stejná nastavení (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Aktualizace
**bez** těchto přepínačů zachová to, co služba už měla — nastavení přežije aktualizace,
a odinstalace je odstraní spolu se službou.

**Dvě poctivé poznámky.** Škálování si nevymýšlí žádný detail: zdroj zůstává 720p, a přínosem je *jeden* dobrý
krok škálování pomocí Lanczos místo druhého, levného kroku uvnitř Teams nebo OBS, plus doostření CAS
proti měkkosti, kterou za sebou zanechává komprese Wi-Fi. 1440p/2160p zvětší obraz, ne
že by jej zlepšily. A přepínače **musí** odpovídat velikosti obrazu ringu — proto virtuální kamera čte
velikost z hlavičky ringu a ohlašuje přesně to, co služba produkuje; velikost změněná
ručně bez restartu služby vám nedá žádný obraz.

**Dvě kamery:** nastavení patří vždy *jedné* službě. Pro kameru 2 zvolte službu `LunaBridge2`
(`-ServiceName LunaBridge2`) nebo přepněte kameru v seznamu kamer aplikace — seznam pak
zobrazí hodnoty dané kamery.

---

## 19. Presety, Stream Deck/Companion a tally

### Presety (pevné polohy kamery)

Šest slotů na kameru. Každý slot je tlačítko v liště nad osami: **levé kliknutí najede**,
**pravé kliknutí** otevře nabídku (najet, uložit/přepsat, přejmenovat, vymazat). Tlačítko **Aktuální poloha do slotu**
uloží aktuální polohu do zvoleného slotu.

Preset si pamatuje **otáčení, naklopení, krok zoomu a objektiv** (širokoúhlý nebo tele). Objektiv se nastaví první,
protože teleobjektiv posouvá celé okno zoomu — „6×“ ze širokoúhlého objektivu je poté jiná
velikost obrazu. Krok zoomu se použije jen tehdy, když se vejde do rozsahu ohlášeného objektivu;
jinak zoom zůstane, jak je, a pohyb je přesto správný.

**Ukládá se měření.** Při ukládání aplikace načte úhel z kamery
zpět, místo aby vzala polohu jezdce: jezdec je poslední *příkaz* a spící hlava jej nikdy
nevykonala. Po ručním pohybu gimbalem už žádný preset neodpovídá skutečnému úhlu —
zvýraznění slotu pak samo zmizí, místo aby dál svítilo.

Presety patří **ke kameře**, ne k seznamu: ukládají se pod názvem kanálu (pipe) služby.
Dvě kamery proto mají oddělené sady a přejmenování kamery v rozhraní je neztratí. Žijí
v `settings.json` vedle ostatních nastavení.

| Klávesa | Účinek |
|---|---|
| `Ctrl+1` … `Ctrl+6` | najetí presetu 1–6 (i na numerické klávesnici) |
| `Ctrl+R` | spuštění/zastavení nahrávání |

Klávesové zkratky fungují, dokud má hlavní okno fokus — bez ohledu na to, které pole je vybráno.

### Místní řídicí endpoint (Stream Deck, Companion)

Malá služba HTTP na **`127.0.0.1`**, ve výchozím stavu **vypnutá**. Zapnete ji v **Nastavení**
(„Místní řídicí endpoint“, výchozí port **17823**). Naslouchá výhradně na loopbacku, takže není
dosažitelná zvenčí; program, který otevře port, tak činí jen na výslovnou žádost.

| Volání | Účinek |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | najetí presetu |
| `POST /api/recording/start` | spuštění nahrávání |
| `POST /api/recording/stop` | zastavení nahrávání |
| `POST /api/recording/toggle` | přepnutí nahrávání |
| `POST /api/tracking/toggle` | přepnutí hlubokého sledování |
| `POST /api/patrol/start` | spuštění jízdy (koncové body a rychlost z nastavení) |
| `POST /api/patrol/stop` | ukončení jízdy (ne pozastavení — dálkový ovladač nemá tlačítko pokračovat) |
| `POST /api/patrol/toggle` | přepnutí jízdy |
| `POST /api/replay/save` | uložení vyrovnávací paměti okamžitého přehrání |
| `GET /api/status` | stav jako JSON |

Odpovědi jsou JSON — i chyby, takže `curl | jq` se nezadusí stránkou HTML. Neznámá cesta vrátí
`404`, špatné sloveso `405` (`GET /api/recording/start` nic nepřepne), preset mimo 1–6
`400`. Stav pochází ze stejného dotazování, které zobrazuje okno; příkazy jej aktualizují okamžitě, takže
dotaz hned po `POST` nehlásí stav z dřívějška. Pole, která služba nezná,
se z JSON **vynechají**, místo aby se hlásila jako `0` — „neznámé“ a „0 %“ jsou různá
tvrzení.

```powershell
# zobrazit
curl.exe -s http://127.0.0.1:17823/api/status | jq

# najetí presetu 3, přepnutí nahrávání
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# jízda zapnout a zase vypnout
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

V **Bitfocus Companion** stačí tlačítko *Generic HTTP* s `POST` na
`http://127.0.0.1:17823/api/preset/3`; stavové pole čte `GET /api/status` a zobrazuje
např. `Recording` nebo `Tally`. **Poznámka:** `/api/replay/save` zapíše na disk jako klip sekundy z vyrovnávací paměti
— **služba** kvůli tomu musí běžet s `--replay-seconds <seconds>`. Bez vyrovnávací paměti volání
poctivě odpoví `409` s odůvodněním (`der Dienst läuft ohne Instant-Replay-Puffer`) místo
hlášení úspěchu; zapsaná cesta je v `Detail`. Viz kapitola 24.

### Indikace nahrávání a tally

Na náhledovém obraze aplikace zobrazuje, co hlásí kamera a přijímač NDI:

| Indikace | Význam |
|---|---|
| červený rámeček + `REC` | kamera nahrává |
| zelený rámeček + `PROGRAM` | některý přijímač NDI má obraz v programu (OBS DistroAV, vMix, TriCaster) |
| oranžový rámeček + `NÁHLED` | některý přijímač NDI jej zobrazuje v náhledu |

Tally pochází z `NDIlib_send_get_tally` ve vysílači NDI služby a objevuje se také v
`GET /api/status` (pole `Tally`). Pokud runtime NDI chybí nebo služba o tally nic nehlásí, aplikace
nezobrazí **žádný** rámeček: zelený rámeček by zde byl tvrzením a „nikdo nenahrává“ a „nevím“ není
totéž.

---

## 20. Telemetrie hardwaru kamery (baterie, SD karta, teplota)

Řádek **Hardware:** ve stavovém řádku ukazuje, co kamera hlásí o sobě — ne to, co LunaBridge
předpokládá:

| Údaj | Zdroj uvnitř kamery |
|---|---|
| `baterie 99 %` | oznámení 8195/8196 (`BatteryInfo.level`); bez pole měřítka je hodnota již procentem |
| `ze sítě` | `power_type = ADAPTER_` v téže zprávě — to je provoz ze sítě |
| `baterie 31 °C` | `BatteryInfo.temperature`, pokud je kamera posílá |
| `SD volné 100 GB z 128 GB` | odpověď na `cmd 166` (`GetStorageResp`) nebo oznámení 8198 |
| `žádná SD karta`, `SD karta plná`, `SD karta neformátovaná`, … | `card_state` z téže odpovědi |
| `lze nahrát 1:30` | oznámení 8225 (`StorageEncRemainInfo.record_time`, pole 1) |
| `kamera 38 °C` | oznámení 8214 (`TempState.value`), s `horká!` při `HIGH`/`HIGH_SHUTDOWN` |

**Co se záměrně nezobrazuje.** Pokud kamera ještě nic nehlásila, řádek zní
`zatím žádné hlášení z kamery` — ne 0. Rozdíl je podstatný: hlášených 0 % baterie znamená „brzy se
vybije“, chybějící hlášení znamená „nevím“. Zobrazení, které obojí slije dohromady, by ukončilo
nahrávání, které stále běží. Ze stejného důvodu `GET /api/status` **vynechává** neznámá pole úplně,
místo aby je posílalo jako 0 nebo jako zástupnou hodnotu null.

**Barva.** Řádek se zbarví **oranžově**, když baterie klesne pod 15 %, je volných méně než 5 %
karty, stav karty nedovoluje nahrávání nebo teplota hlásí `HIGH`. Oranžová je upozornění; samotné
nahrávání je **červené** (viz §19). Řídicí skript může stejné hodnoty číst z `/api/status`
(`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`, `SdRemainingSeconds`,
`Temperature`).

**Proč se úroveň karty dotazuje.** Baterie přichází sama (8195); úroveň karty ne — oznámení 8198 se
spustí jen při změně (vložení/vyjmutí karty, formátování), zatímco během nahrávání soubor stále
roste. Služba se proto dotazuje `cmd 166` každých 30 sekund, dokud je spojení navázáno, takže
hodnota je nejvýše půl minuty stará.

**Stav ověření.** Čísla polí a hodnoty enum pocházejí z výpisu APK; dekodér je ukotven na bajtově
přesný záznam skutečné zprávy o baterii a pokrytý unit testy
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Porovnání **zobrazených** hodnot s běžící
kamerou (baterie, karta, teplota) stále chybí — do té doby: řádek zobrazuje jen to, co bylo hlášeno,
ale zda kamera skutečně posílá každou hodnotu, není změřeno.

## 21. Svázání Wi-Fi kamery s právě jedním adaptérem

V nastavení je pod **Adaptér Wi-Fi** tlačítko **Svázat profil pouze s tímto adaptérem**. Zapíše
profil Wi-Fi kamery pro Windows na vybraný adaptér a
**odebere jej ze všech ostatních bezdrátových adaptérů** — krok, který byste jinak museli ručně
napsat do seznamu Wi-Fi ve Windows: hledat SSID, zadat heslo a doufat, že vestavěná karta nenajde
kameru jako první.

**Proč je úklid tím hlavním.** Profil uložený bez `interface=` se nabízí na **každém** bezdrátovém
adaptéru. Windows pak dají přednost AP kamery (192.168.42.x) před domácí sítí, jakmile je v dosahu —
internetové připojení vypadne uprostřed nahrávání bez viditelné příčiny. Na stroji se třemi
bezdrátovými adaptéry (vestavěný, dva USB) tak profil kamery skončí na všech třech, ačkoli patří jen
na jeden. To je běžný případ po výměně.

**Odkud pochází SSID a heslo.** Z **párování** (§4). Bez něj tlačítko nezapíše žádný profil a řekne
to. LAN adaptér nemůže nést profil Wi-Fi; je-li v seznamu, tlačítko odmítne, místo aby vyprodukovalo
chybu netsh, která vypadá jako skutečný problém.

**Čtení protokolu.** Každý řádek nese druh a výsledek:

| Druh | znamená |
|---|---|
| `Preflight` | zkontrolováno nebo uklizeno **před** zápisem (zahrnuje nahrazení starého profilu) |
| `OtherAdapter` | profil odebrán z jiného adaptéru (nebo: tam nebyl přítomen) |
| `Import` | profil zapsán na zvolený adaptér — pro všechny uživatele, aby se služba mohla připojit |
| `Verify` | seznamy profilů **zpětně přečteny** — rozhoduje jen tento řádek |

Důvod pro poslední řádek: `netsh wlan add profile` hlásí „úspěch“, i když z toho nevzešlo nic
použitelného, a jeho návratový kód je nespolehlivý. `Import/Ok` tedy není důkaz. Hotovo znamená
`Verify/Ok` na cílovém adaptéru **a** `Verify/Ok` na každém dalším.

**Nahrazení profilu — a co dělá tlačítko v hlavním okně jinak.** Tlačítko v nastavení nahradí
existující profil; běžící Wi-Fi kamery krátce vypadne. Odůvodnění: heslo z kamery je směrodatné,
profil z dřívějšího párování nese starý klíč a selže s „nelze se připojit“, zatímco vše vypadá
nastavené. Tlačítko **Připojit Wi-Fi** v hlavním okně funguje jinak: vytvoří **chybějící** profil
(stejný postup, pak se znovu připojí), ale **existující** ponechá nedotčený — kliknutím se tedy
nezruší běžící spojení. Něco nastaví jen tehdy, když je adaptér ten **svázaný v nastavení**: teprve
pak SSID, adaptér a GUID adaptéru prokazatelně patří k sobě. U druhé kamery zná její adaptér jen
služba — nic se tam nezapisuje, místo aby se profil první kamery zapsal na špatný adaptér.

**Seznam voleb zobrazuje jen karty, které mohou nést profil.** Virtuální adaptéry `LAN-Verbindung*`,
které Windows přidávají vedle každé karty Wi-Fi (Wi-Fi Direct), se hlásí jako bezdrátové, ale v
seznamu nejsou: profil na takovém adaptéru se nikdy nepoužije. V seznamu zůstává to, na čem záleží —
vestavěná karta a USB dongly.

**Co tlačítko nedělá.** Neinstaluje žádný ovladač, nepřejmenovává adaptér a nesahá na párování BLE.
**Služba** převezme zvolený adaptér teprve tehdy, když nastavení **uložíte** (svazuje se přes
`--if- guid`, viz §8).

**Stav ověření.** Postup je testován proti simulovanému `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): pořadí, úklid ostatních adaptérů,
nahrazení a ověřovací kroky. Změřeno na skutečném uspořádání (2026-12-05, tři bezdrátové adaptéry):
po svázání nese kamera 1 (`WLAN 3`) přesně `Luna Ultra XXXXXX.OSC`, kamera 2 (`WLAN 4`) přesně
`Luna Ultra 9SVKRS.OSC` a internetová karta (`WLAN 2`) nenese **žádný** profil Luna; obě služby poté
hlásí `connected=True` při 30 fps. Nezměřený zůstává případ „vyměň kartu a hned svaž“ — tam je
**pořadí** prokázané, chování Windows při importu na **právě připojený** USB adaptér nikoli.

## 22. Jak dostat nahrávky z paměťové karty kamery

Tlačítko **Nahrávky…** v záhlaví hlavního okna (vedle **Nastavení**) otevře prohlížeč klipů: videa,
která leží na kartě **uvnitř kamery** — prohlédněte si je a přetáhněte do počítače, aniž byste kartu
vyjímali.

| Sloupec | Zdroj |
|---|---|
| `Soubor` | `GET_FILE_LIST` (cmd 13) — **jeden** řádek na nahrávku, i když na kartě leží dva soubory (viz níže) |
| `Nahráno` | `GET_FILEINFO_LIST` (cmd 38); pokud kamera mlčí, převzato z názvu souboru kamery — označeno `(from the file name)` |
| `Délka` | pouze cmd 38 — jinak `–`, nikdy odhadováno |
| `Velikost` | odpověď v hlavičce souborové služby kamery, doplněná poté, co je seznam zobrazen |

**Seznam přichází přes službu; stahování jde přímo na kameru.** Kamera povoluje právě **jednoho**
řídicího klienta: kdyby se prohlížeč připojil podruhé, kamera by zrušila běžící živou relaci
(změřeno 2026-12-06 — obraz zemřel). Seznam tedy načítá **služba** ve své vlastní relaci (cmd 13/38
přes řídicí kanál); přímo na kameru jdou jen soubory samotné, a to přes její souborovou službu HTTP
(`192.168.42.1`). Ta služba podporuje i rozsahy bajtů (Range).

**Dva soubory, jedna nahrávka.** Vedle každé nahrávky kamera ukládá `VID_*.mp4` a jeho
nízkorozlišovací kopii `LRV_*.lrv` (náhledový materiál mobilní aplikace) — u obou stejné časové
razítko. Prohlížeč je sloučí do **jednoho** řádku; skutečný soubor `VID_*.mp4` je to, co se
zobrazuje a stahuje.

**Proč velikost potřebuje okliku.** `HEAD` je odpovězeno `405 Not Allowed` (nginx 1.24.0) — dotaz na
velikost pouze z hlavičky tam neexistuje. Pošle se tedy požadavek na **jeden** bajt
(`Range: bytes=0-0`); kamera odpoví `206 Partial Content` s `Content-Range: bytes 0-0/<total size>`.
Tělo se nikdy nečte — po drátě putují jen hlavičky. Velikosti se načítají **poté**, co je seznam
zobrazen (vždy šest najednou), takže kamera, která nehlásí žádnou délku, seznam nezdrží; bez
odpovědi velikost zůstává `neznámé`.

**Stahování.** Zvolte cílovou složku (výchozí: složka Videa uživatele), pak **Stáhnout vše…** nebo
**Stáhnout výběr…**. Není-li nic vybráno, **Stáhnout výběr…** stáhne vše. Soubory se ukládají
**jeden po druhém** — kamera by měla během zápisu dál streamovat:

- Soubor se nejprve zapisuje do `<target>.part` a přejmenuje se teprve po posledním bajtu. Přerušení
  (kamera zmizí) tak zanechá zjevně **nedokončený** `.part` a nikdy ne poloviční MP4, který vypadá
  hotový. **Zrušit** dělá přesně to — `.part` zůstává jako doklad.
- Již obsazený název dostane příponu ` (1)`: stahování nikdy nepřepíše existující nahrávku.
- Každý soubor se hlásí samostatně, nikdy jako dávka: soubor, který selže uprostřed seznamu,
  neprojde jako úspěch. Na konci řádek zní `x of y saved to <folder>` plus počet selhání.

**Na kartě se nic nemění.** Není zde žádné mazání, přejmenování ani přepisování — jen čtení a
stahování.

**Stav ověření.** Změřeno proti skutečné kameře (2026-12-06, kamera 1, skutečná karta s 39
nahrávkami): `cmd 13` vrací 78 položek (`VID_*.mp4` + `LRV_*.lrv` na nahrávku), `cmd 38` mlčí —
datum tedy pochází z názvů souborů a **délka** zůstává otevřená. Stažení po stejné cestě proběhlo
naživo: **53.4 MB**, bajtově přesně velikost, kterou kamera ohlásila v `Content-Range`. Pokryto unit
testy (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`, `LunaClipDownloadTests.cs`: seskupení,
tvorba názvu, kolize názvů, postup `.part`) a přepínači `--filelist`, `--filesize`, `--download`
nástroje `LunaBridge.Probe`.

**Co záměrně stále chybí.** **Náhledové obrázky** z rozšiřujícího kanálu **nejsou** implementovány —
seznam zobrazuje název, datum, délku a velikost, žádný statický snímek. A dokud kamera neodpovídá na
cmd 38, sloupec `Délka` zůstává prázdný; to je vlastnost kamery, ne opomenutí.

---

## 23. Jízda a posun sledování

Dva prvky obrazu, které patří k sobě: kamera by se měla **pohybovat sama** (otáčet se tam a zpět
mezi dvěma polohami) — a když sleduje osobu, tato osoba by neměla sedět **přesně uprostřed**, ale
správně komponovaná v záběru. Oba žijí na kartě **Kamera** v hlavním okně (v uspořádání Asistent pod
*Další*).

### Jízda („plynulá jízda“)

Dvě uložené polohy, tam a zpět mezi nimi — pomalu a rovnoměrně, ne ve skocích. Koncové body jsou
**sloty presetu**: zvolte *od* a *do* (1–6) plus `speed` ve stupních za sekundu a `dwell per end` v
sekundách. **Spustit jízdu** ji zahájí, **Zastavit jízdu** ji ukončí.

| Pole | Rozsah | Výchozí |
|---|---|---|
| Rychlost | 0.5 … 60 °/s (pod tím stojí, nad tím je skok) | 6 |
| Prodleva na koncích | 0 … 3600 s | 3 |

**Proč neškube.** Jízda pohání **virtuální páčku** kamery (`cmd 226 MOVE` s datovou zprávou
`VirtualRC`, uvolněnou prázdnou `VirtualRC`) místo řetězení cílových úhlů. Řetěz cílů spouští pro
každý jednotlivý krok novou náběhovou/doběhovou rampu a vypadá jako krokový motor; stisk páčky je
příkaz **rychlosti** a hlava se pohybuje plynule, dokud není uvolněna. Kurz výměny byl změřen na
zařízení (2026-12-07): páčka 10 → **0.68 °/s**, páčka 30 → **2.05 °/s**, páčka 60 → **4.13 °/s**,
tj. lineárně **0.0688 °/s na jednotku páčky**. Pokud kamera příkaz k jízdě odmítne, protokol to
uvede
(`Jízda: kamera odmítla povel k jízdě (<reason>) — jízda běží, ale ne plynule.`)
místo aby předstíral, že jízda je plynulá.

**Pozdržet místo boje.** Jakýkoli manuální pohyb hlavy — **vycentrování**, vyvolání presetu, tažení
za jezdec osy — jízdu **pozastaví**, místo aby proti sobě regulovala dvě místa. Totéž se stane,
jakmile se zapne **hluboké sledování**: hlava je pak potřeba. V obou případech stavový řádek uvede,
*proč* byla pozastavena („zásah do hlavy“, „běží sledování“). Jedno kliknutí na **Zastavit jízdu**
pokračuje na stejném místě, druhé ji ukončí nadobro.

**Co nefunguje.** Dokud jízda běží, jsou koncové body, rychlost a prodleva **uzamčeny** (jejich
změna za běhu by rozpůlila běžící regulační smyčku v polovině). *Od* a *do* nesmějí být stejné místo
a prázdný slot se ohlásí, místo aby se do něj tiše najelo. Jízda patří **kameře** — její nastavení
žije v `settings.json` pod názvem kanálu služby a přepnutí kanálu ji převezme (a běžící jízdu
pozastaví).

### Posun sledování (kompozice při hlubokém sledování)

Hluboké sledování vycentruje sledovanou osobu samo. Podle pravidla třetin by však osoba měla stát
**vedle** středu. Zaškrtávací políčko **Držet osobu na tomto místě** to zapne, jezdce `X`
(doprava/doleva) a `Y` (nahoru/dolů) nastaví místo a **Pevné pozice** nabízejí stejných devět míst
jako aplikace Insta360.

**Místo se nastaví jednou; kamera je drží sama.** Změna odešle `cmd 244 SET_PRESET_COMPOSITION`
**jednou** — příkaz nese **bod**, na kterém má sedět střed osoby (zlomek obrazu, viz níže), spolu s
geometrií **značky** aplikace (`0.0591 × 0.1051`); od té chvíle následování provádí vlastní
regulační smyčka kamery. V počítači už není žádná uzavřená smyčka: dřívější sestavení posílalo malé
úhlové kroky v taktu 250 ms a tyto takty kamera četla jako nový start svého regulátoru a obraz se
rozkmital. Kamera kompozici nikdy nehlásí zpět (neexistuje zpráva `8318`), takže rozhraní samo
sleduje sledovací obdélník `0x85`, aby zjistilo, zda místo skutečně dosedlo.

**Posun je ve zlomcích obrazu, ne ve stupních.** `X = 0.15` znamená „doprava o 0.15 šířky obrazu“ —
a to zůstává stejnou kompozicí, ať jste na širokoúhlém objektivu nebo na 22× tele; ve stupních by
stejná hodnota byla při přiblížení úplně jiný obraz. Jezdcům jde ±0.45 (při 0.45 sedí osoba téměř na
okraji) a výchozí hodnota je 0. **Pevné pozice** nastaví jezdce na jedno z devíti míst; to se pak
odešle přesně stejným výpočtem jako volné jemné doladění.

| Pevná pozice | x | y |
|---|---|---|
| Vlevo | 0.267 | 0.447 |
| Střed | 0.470 | 0.447 |
| Vpravo | 0.674 | 0.447 |
| Vlevo nahoře | 0.267 | 0.224 |
| Nahoře | 0.470 | 0.224 |
| Vpravo nahoře | 0.674 | 0.224 |
| Vlevo dole | 0.267 | 0.671 |
| Dole | 0.470 | 0.671 |
| Vpravo dole | 0.674 | 0.671 |

(x doprava, y dolů; to jsou body devítibodové mřížky aplikace jako zlomky obrazu.)

**Stavový řádek** pod blokem říká, kde místo stojí:

| Řádek | Význam |
|---|---|
| `Posun vypnut.` | zaškrtávací políčko je prázdné. |
| `Žádný posun — kamera centruje sama.` | zapnuto, ale X a Y jsou 0. |
| `Čeká na hluboké sledování (obdélník musí být aktivní).` | zapnuto, ale zatím žádný sledovací obdélník. |
| `Místo se nastavuje …` | příkaz je na cestě. |
| `Drží <spot> — kamera znovu zarámovala (<n>× nastaveno).` | sledovací obdélník se přesunul na místo. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | odesláno, ale obdélník se (zatím) nepohnul. |
| `Kamera místo nepotvrdila — další pokus brzy (ne v rytmu smyčky, aby obraz nekmital).` | neúspěšné nastavení se opakuje s rostoucími pauzami (0.6 s, pak až 4 s), ne v taktu smyčky. |

**Změřeno na zařízení (2026-12-07).** S cílem na `x 0.267 / y 0.447` se rámeček objektu přesunul z
`0.400 / 0.191` na `0.149 / 0.111` a usadil se středem na `0.295 / 0.454` — požadované místo, s
přesností na setinu obrazu. Horní řada (`y 0.223`) se při vysokém rámečku osoby přichytí na okraj
obrazu: značka se do ní nedostane a kamera ji přitiskne nahoru — to je vlastní chování kamery, ne
chyba klienta, a také to aplikace zobrazuje. Protože kamera kompozici nikdy nehlásí zpět (žádné
`8318`), „přijato“ není „drženo“, a proto rozhraní samo sleduje sledovací obdélník a píše „znovu
zarámovala“ nebo „zatím znatelně znovu nezarámovala“. A levý okraj není místo: příkaz chce
**středový** bod — poslání velikosti osoby místo značky působí, jako by příkaz nic nedělal.

### Přes místní řídicí endpoint

`POST /api/patrol/start`, `/api/patrol/stop` a `/api/patrol/toggle` přepínají jízdu (§19). V
`GET /api/status` se jejich stav objevuje jako pole **`Patrol`** („Přejíždí slot 1 ↔ slot 3 …“,
chybí, když je jízda vypnutá) a **`TrackingOffset`** („X +0.15 / Y 0“, chybí bez běžícího posunu) —
takže řídicí pracoviště rozezná „vypnuto“ od „služba toto pole nezná“.

### Stav ověření

Oba jsou pokryty **unit testy** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): přímost a časování jízdy, otáčení a prodleva, vynucená pauza a výpočet
místa posunu a přechody stavů.

**Změřeno na zařízení (2026-12-07).** Výměna páčky u jízdy je lineární
**0.0688 °/s na jednotku páčky** (páčka 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13) a posun byl změřen
proti skutečné osobě: s cílem na `x 0.267 / y 0.447` se obdélník usadil středem na `0.295 / 0.454`.
Otevřené zůstává, že jde o jednotlivá měření — zda totéž platí pro každé zarámování a každou osobu,
je dalším krokem měření, ne hotovým výsledkem.

---

## 24. Instant-Replay v počítači

Poslední sekundy kamery sedí v paměti služby a lze je na stisk tlačítka zapsat na disk jako klip —
aniž bychom se dotkli kamery a aniž bychom přerušili nahrávání.

### Zapnutí

Vyrovnávací paměť je **ve výchozím stavu vypnutá** (spotřebovává paměť; kdo ji nepotřebuje, neměl by
za ni platit). Služba ji zapíná dvěma přepínači:

| Přepínač | Význam |
|---|---|
| `--replay-seconds <n>` | délka okna v sekundách; `0` (výchozí) znamená **vypnuto** |
| `--replay-dir <folder>` | cílová složka; výchozí je `Clips` vedle spustitelného souboru služby |

Do paměti se ukládají **kódovaná** obrazová data (HEVC), ne dekódované snímky: 30 sekund je několik
megabajtů místo několika gigabajtů. Uložení jen přebalí, **nedochází k opětovnému kódování** — klip
je bit po bitu to, co kamera dodala.

### Ukládání

Tři způsoby, jak udělat totéž:

* Tlačítko **Uložit replay** v bloku *Nahrávání* aplikace (viditelné, jakmile služba běží s
  vyrovnávací pamětí; bez paměti se blok vůbec nezobrazuje).
* Zkratka **`Ctrl+Shift+R`** (samotné `Ctrl+R` stále přepíná nahrávání).
* `POST /api/replay/save` přes místní řídicí endpoint (§19) — např. ze Stream Decku nebo Companionu.

Klip vždy začíná **klíčovým snímkem**, takže je dekódovatelný už od svého prvního snímku. Název
souboru nese okamžik uložení (`Replay_2026-12-06_11-04-33.mp4`) — což je to, co lidé míní slovem
„právě teď“. Vyrovnávací paměť se při uložení **nevymaže**: dvě přehrání hned po sobě jsou běžný
postup, druhé nesmí vyjít naprázdno.

Pod tlačítkem aplikace zobrazuje, kolik je právě ve vyrovnávací paměti
(`28,4 s / 41,2 MB gepuffert (Fenster 30 s)`), cestu k naposledy zapsanému klipu — nebo důvod, proč
poslední pokus selhal (např. „vyrovnávací paměť je prázdná“, hned po startu).

### Stav ověření

Vyrovnávací paměť a remux jsou pokryty **unit testy**
(`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`): okno a strop v bajtech, střih na klíčovém
snímku, kratší požadavek a klip bez klíčového snímku (ten se pak takto označí). Jeden test pohání
remux **se skutečným ffmpeg** nad testovacím souborem a soubor zpětně sonduje (ffprobe hlásí HEVC
1280×720, úplný dekódovací běh proběhne).

**Žádné přehrání ještě nebylo spuštěno proti skutečné kameře** — to je dalším krokem měření.

---

## 25. Rozhraní, barevný svět a reset

### Tři uspořádání

Klienta lze přeuspořádat pod **Rozhraní** v záhlaví — **Asistent**, **Kokpit** a **Studio**. Všechny
tři volají **stejné funkce**; liší se jen uspořádání a volba se pamatuje.

| Uspořádání | Co zobrazuje |
|---|---|
| **Asistent** | tři nejčastější akce vpředu — **Spustit nahrávání** (podtitul *na kartu kamery*, nebo **Ukončit nahrávání**, *běží — ukončit zde*), **Uložit poslední sekundy** (*okamžité přehrání z živého obrazu*) a **Vyrovnat hlavu** (*vycentrovat, probudit nebo najet preset*). Stavový řádek sleduje kameru (`Kamera se kontroluje …`, `Kamera <name> je připravena — obraz běží v <n> fps.`, `Kamera <name> je připojena — obraz ještě čeká.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Vše ostatní je pod rozbalovacím prvkem **Další — hlava, presety, cesta obrazu, připojení, diagnostika**. |
| **Kokpit** | celá deska — obsah za kartami **Kamera**, **Obraz**, **Diagnostika** a **Protokol**. Toto je uspořádání popsané v §5. |
| **Studio** | ovládání vlevo, velký živý náhled vpravo. |

### Barevný svět

Přepínač **barevného světa** je v záhlaví (popisek `Přepnout barevné schéma (aktuální: …)`) a přepíná
**Podle Windows**, **Světlé** a **Tmavé**. V tmavém světě se **záhlaví** oken Windows vykreslují
spolu s oknem — jinak by nad tmavým oknem seděl jasný pruh. Motiv se použije dřív, než se vykreslí
první okno, takže při startu nic neblikne bíle.

### Reset po jednotlivých oknech

Každé okno nastavení má tlačítko **Resetovat**. Vrátí **pole tohoto okna** na výchozí hodnoty — nic
víc. Nejdřív se zeptá:
*„Obnovit výchozí hodnoty všech polí v tomto okně? Párování s kamerou zůstává.“* Propojení s kamerou
zůstává **zachováno** (klíč Wi-Fi, spárovaná kamera, zvolený adaptér) a
**nic se nezapíše, dokud nestisknete Uložit** — protokol pak zní
*„Pole obnovena na výchozí hodnoty — zatím neuloženo.“* Nechtěný reset lze ještě zahodit zavřením
okna bez uložení.

Pro hlavní okno viz §5; pro jízdu a kompozici při sledování viz §23.

---

LunaBridge je nezávislý projekt, není spojen se společností Insta360 (Arashi Vision Inc.).
„Insta360“ a „Luna“ jsou ochranné známky společnosti Arashi Vision Inc. a jsou zde použity pouze pro
identifikaci. Licence: Apache-2.0.
