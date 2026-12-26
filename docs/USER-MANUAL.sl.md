# LunaBridge — Uporabniški priročnik

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [**Slovenščina**](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Izberite enega od šestih vgrajenih slogov ali uvozite datoteko .cube. Nastavite jakost učinka (0–100 %) in uporabite slog za navidezno kamero in izhod NDI.

Izberite slog, izklopite primerjavo in kliknite »Apply to virtual camera and NDI«. Za urejanje sloga kliknite »Disable output and edit«. Slog ostane na izhodih aktiven do ponovnega zagona storitve. Pripomočki za spremljanje slike so vidni le v predogledu.

Ta priročnik zajema **celotno pot od namestitve do delujoče slike**: seznanjanje kamere,
povezovanje z njenim omrežjem Wi-Fi, posredovanje slike v OBS/Teams, premikanje glave, drugo kamero,
samodejno posodabljanje, odpravljanje težav in odstranitev. Velja za LunaBridge **1.1.5** in novejše.

* Za tiskanje: `User-Manual.pdf` (priložen v ZIP-u ob tej datoteki)
* Kratek vodnik za namestitev: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arhitektura in stanje faz: [`README.md`](../README.md)

---

## 1. Kaj je LunaBridge

**Insta360 Luna Ultra** pošilja svojo sliko v živo kot tok HEVC prek **lastnega omrežja Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge ta tok sprejema na **drugem adapterju Wi-Fi**,
ga dekodira na GPU in objavi kot **navidezno kamero**.

| Pot kamere | Ime, prikazano aplikacijam | namenjeno |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, starejše aplikacije Win32 |

Obe poti prikazujeta isto sliko. Izberite tisto napravo, ki jo aplikacija ponudi.

Vključena sta dva programa:

* **Storitev Windows** (`lunabridge-service.exe`) — trajno upravlja povezavo s kamero. Deluje brez
  prijavljenega uporabnika in se zažene samodejno ob zagonu sistema.
* **Nadzorni GUI** (`LunaBridge.Client`) — stanje, seznanjanje, drsniki glave, dnevniki, posodobitve. Okno lahko
  kadar koli zaprete — **slika ostane**, ker storitev teče naprej.

---

## 2. Zahteve

| | |
|---|---|
| OS | Windows 10 **2004 ali novejši** (build 19041) ali Windows 11, 64-bit |
| Disk | ~1 GB prostora na `C:` (program, ffmpeg, izvajalno okolje) |
| Pravice | **Skrbnik samo za namestitev** (storitev + navidezna kamera) |
| Wi-Fi | **dva** adapterja Wi-Fi — glejte opombo spodaj |
| .NET | **ni potreben** — aplikacije priložijo svoje izvajalno okolje |

> **Pomembno: en adapter Wi-Fi na kamero.** LunaBridge se veže na **en** adapter (`--if-guid`,
> z `--if-index` kot rezervo) in trajno ohranja povezavo z dostopno točko kamere. Uporabite
> **drugi** adapter (USB ključek Wi-Fi) in ga prepustite samo kameri. Če kamero seznanite prek
> edinega adapterja Wi-Fi v računalniku, ta adapter izgubi internet — Windows ne more biti hkrati v
> domačem/pisarniškem omrežju in v omrežju kamere.
>
> **Vezava sledi GUID vmesnika adapterja, ne njegovi številki.** Windows številko
> (`--if-index`) dodeli na novo ob vsakem zagonu — po ponovnem zagonu, ponovni namestitvi gonilnika
> ali ponovnem vklopu USB ključka lahko isti adapter nenadoma nosi drugo, in storitev ga ne najde več
> ("kein Adapter mit ifIndex …", slika ostane črna). GUID se ne spremeni. Namestitveni program
> zato v storitev zapiše oba; starejša namestitev, ki pozna le `--if-index`, se ob naslednjem zagonu
> samodejno nadgradi.

---

## 3. Namestitev

1. Prenesite `LunaBridge-<version>-win-x64.zip` s
   [strani z izdajami](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Razpakirajte v **trajno** mapo, npr. `C:\Tools\LunaBridge-1.1.5`
   (ne v `Temp` — tja kažejo informacije za odstranitev).
3. Dvokliknite **`Install.cmd`** in potrdite poziv **UAC**.

Namestitveni program preveri paket (SHA256), kopira datoteke v `C:\ProgramData\LunaBridge`
(podmape `app`, `client`, `bin`; tam sta tudi nastavitve in dnevniki), registrira storitev Windows
in navidezno kamero ter ustvari bližnjice v meniju Start in na namizju. Pojavi se tudi vnos v
**Aplikacije in funkcije**. Druge lokacije ni: program teče v celoti iz
`C:\ProgramData\LunaBridge`, tja pa kažejo tudi bližnjice.

> **SmartScreen.** Izvršne datoteke niso podpisane (ni potrdila za podpisovanje kode). Windows ob
> prvem zagonu javi »neznanega izdajatelja« → **Več informacij → Zaženi vseeno**. To je pričakovano.

Namestitveni program je dvojezičen (nemško/angleško, glede na jezik prikaza Windows) in ga je
mogoče ponoviti: **ponovna namestitev iz ZIP-a je pot posodobitve** (glejte §12).

---

## 4. Prvi zagon

Vrstni red: **adapter → seznanjanje → povezava → slika**. Slika se prikaže takoj, ko je povezava
vzpostavljena.

### 4.1 Izberite kartico Wi-Fi za kamero

1. Vklopite kamero (z baterijo, ne samo priključeno na polnjenje).
2. Zaženite **LunaBridge Client** (meni Start) → **Nastavitve…**
3. V bloku **"Adapter Wi-Fi za povezavo s kamero"** izberite **drugi** adapter.
   "Prikaži samo brezžične adapterje" skrije LAN/Bluetooth, "Znova naloži" znova prebere seznam.
4. **Shrani**. Vrstica **Adapter Wi-Fi** v glavnem oknu zdaj prikazuje izbrani adapter skupaj z
   njegovim `ifIndex` — to je preslikava "ta kamera sedi na tem adapterju".

Na dnu istega okna **Jezik** preklopi vmesnik (nemško/angleško); sprememba
začne veljati po ponovnem odprtju okna.

Brez izbrane kartice Wi-Fi ni nič povezano: vrstica stanja ostane pri
"(ni izbrane kartice Wi-Fi — odpri nastavitve)".

### 4.2 Seznanite kamero (Bluetooth LE)

V **Nastavitvah**, blok **"Kamera in seznanjanje (Bluetooth LE)"**:

| Polje/gumb | Pomen |
|---|---|
| **Ime BLE** | neobvezno. Kamera oglašuje le konec svoje serijske številke, npr. `9SVKRS`. Prazno = prevzame se najmočnejša naprava s storitvijo `BE80` in preveri prek svojih podatkov o napravi. |
| **SSID kamere** | ime omrežja Wi-Fi kamere, npr. `Luna Ultra 9SVKRS.OSC`. Nastavi se med seznanjanjem. |
| **Začni seznanjanje** | poišče kamero prek BLE in iz nje prebere **SSID in geslo Wi-Fi** ter oboje shrani. |
| **Prekliči** | prekliče seznanjanje, ki teče. |
| **Simulacija (brez kamere)** | preskusni zagon brez radia — samo za odpravljanje težav. |

**Kamera zahteva odobritev na svojem zaslonu — potrdite tam.** Dnevnik seznanjanja nato prikaže npr.
`Seznanjeno: … · S/N … · Wi-Fi »Luna Ultra …OSC« (geslo prebrano, 12 znakov)`. Geslo se shrani
v nastavitvah in se **ne** zapiše v dnevnik.

### 4.3 Povezava

1. V glavnem oknu pritisnite **Poveži** (zgodi se samodejno ob zagonu).
2. Če omrežje Wi-Fi kamere še ni povezano, **se storitev ob zagonu poveže sama** (glejte §7) —
   ali pa pritisnete **Poveži Wi-Fi**.
3. **Krmilni kanal: povezan (pipe '…')** in **Slika: deluje … fps** potrdita delovanje.
4. V OBS/Teams/Chrome izberite navidezno kamero (§1) — slika je tam.

---

## 5. Glavno okno

Okno lahko uredite na tri načine pod **Vmesnik** v glavi — **Pomočnik**, **Kokpit**
in **Studio** (vsi trije ponujajo enake funkcije; §25 jih obravnava). Ob njem stikalo **barvne
sheme** kroži med **Kot Windows** / **Svetlo** / **Temno** in prebarva naslovne vrstice Windows
skupaj z oknom.

Preostanek tega poglavja opisuje razporeditev **Kokpit**. Njena vsebina je za štirimi zavihki —
zavihek **Kamera** vsebuje krmilnike kamere (stanje, slika, snemanje, sledenje in glava), zavihek
**Slika** nastavitve slike (§18), zavihek **Diagnostika** stanje slike in toka, zavihek
**Dnevnik** pa dnevnik. Polja za storitev in povezavo so v svoji skupini, ki jo je mogoče strniti,
**pod zavihki** (v razporeditvi **Pomočnik** je vse razen treh velikih gumbov pod *Več*).

### Razporeditev Pomočnik

**Pomočnik** postavi v ospredje tri najpogostejša dejanja:

| Gumb | Podnaslov |
|---|---|
| **Začni snemanje** (ali **Ustavi snemanje**, med snemanjem) | *na kartico kamere* / *teče — ustavi tukaj* |
| **Shrani zadnje sekunde** | *takojšnja ponovitev iz slike v živo* |
| **Poravnaj glavo** | *centriraj, zbudi ali prikliči prednastavitev* |

Nad njimi vrstica stanja spremlja kamero — `Preverjanje kamere …`, `Kamera <name> je pripravljena — slika
teče pri <n> fps.`, `Kamera <name> je povezana — slika še čaka.` ali
`Kamera <name> ni povezana — „Poveži Wi-Fi“ je pod „Več“.` Vse ostalo — glava, prednastavitve,
slikovna pot, povezava, diagnostika in dnevnik — je zloženo pod razširitvijo **Več — glava,
prednastavitve, slikovna pot, povezava, diagnostika**. **Kokpit** je razporeditev, ki jo opisuje
preostanek tega poglavja; **Studio** postavi krmiljenje na levo in velik predogled na desno.

### Stanje

| Vrstica | Pomen |
|---|---|
| **Storitev** | stanje storitve: `Storitev Windows deluje` / `Storitev Windows ustavljena` / `zagon storitve Windows …` / `ustavljanje storitve Windows …` / `ni storitve Windows (razvojna različica)` |
| **Krmilni kanal** | povezava tega okna s storitvijo: `povezan (pipe '…')` ali `ni povezano — zaženite storitev, nato kliknite Poveži` |
| **Slika** | velikost obroča, hitrost sličic in zapisane sličice dejavne poti kamere (`Ring 3×720 · @ 30 fps · 1234 izpisanih sličic`) |
| **Kot glave** | nazadnje prebrani položaj glave (`roll 0,0° · pitch 0,0° · yaw 0,0°`); pred prvim »Preberi kote« piše `(ni v stanju — povprašaj z »Preberi kote«)` |
| **Adapter Wi-Fi** | vezani adapter + `ifIndex` — to loči dve kameri med seboj; brez izbire `(ni izbrane kartice Wi-Fi — odpri nastavitve)` |
| **Kamera** | seznanjena kamera (ime/serijska številka) ali `(ni seznanjeno)` |
| **NDI** | stanje izhoda NDI: `aktivno (1 sprejemnik)` / `aktivno (čakanje na sprejemnike)` / `izklopljeno` / `runtime not found` / `neznano`. Dokler izvajalno okolje manjka, gumb **Prenesi runtime NDI** ob vrstici odpre uradno stran (ndi.video). Podrobnosti: §17. |
| **Strojna oprema** | kar sporoča **kamera sama**: `baterija 99 % · SD prosto 100 GB od 128 GB · mogoče snemati 1:30 · kamera 38 °C`. Prikazane so le sporočene vrednosti — če kamera še ni poslala ničesar, piše `še ni sporočila iz kamere`, ne pa 0. Vrstica se ob bateriji pod 15 %, skoraj polni kartici ali visoki temperaturi senzorja obarva **oranžno** (snemanje je rdeče, opozorilo oranžno — ne zamenjujte). Iste vrednosti se pojavijo v `GET /api/status`, dokler je vklopljena lokalna nadzorna končna točka. Podrobnosti: §20. |
| **Kakovost slike** | kar storitev **dejansko** izračuna: `off`, ali npr. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Zastavice so v registraciji storitve in pozna jih le storitev — aplikacija jih tu samo zrcali. Storitev, prestara, da bi poznala polje, sporoči `neznano (starejša storitev)` namesto uganjene vrstice. Podrobnosti: §18. |

### Slika

* **Vrni zaslon** — vrne zaslon kameri; slika v živo se med tem ustavi.
* **Znova pridobi sliko** — prikliče sliko v živo nazaj, potem ko je bil zaslon vrnjen kameri.
* Opomba v oknu: zaslon kamere in slika v živo se v trenutni različici LunaBridge medsebojno
  izključujeta. Ali je mogoče **oboje hkrati**, je **odprta kontrolna točka** te faze projekta
  (kamerina aplikacija za Android zmore oboje; za LunaBridge še ni bilo izmerjeno). Podrobnosti: §9.

### Snemanje in sledenje

| Element | Učinek |
|---|---|
| **Začni snemanje** / **Ustavi snemanje** | snemanje **v kameri** z nastavitvami, določenimi tam — slika v živo teče naprej. Vrstica **Snemanje:** prikazuje `pripravljeno`, `snemanje <name>, <n> s` (lučka rdeča) in po ustavitvi `Snemanje shranjeno: <path>` — ta pot je **v kameri**, ne v računalniku. |
| **Zaženi Deep Tracking** / **Ustavi Deep Tracking** | kot en pritisk na joystick kamere: kamera sama poišče motiv in ga sledi. Vrstica **Deep Tracking:** prikazuje `izklopljeno` ali `aktivno <values>`. |

### Predogled v živo v aplikaciji

* **Prikaži predogled** prikaže sliko kamere **znotraj okna** (iste sličice kot v OBS, a
  brez pošiljanja navzven). Predogled bere isti slikovni pomnilnik kot navidezna kamera,
  zato tok, predogled in snemanje tečejo hkrati; sledeni pravokotnik je narisan čez v rdeči barvi. Brez slike piše `še ni slikovnega pomnilnika iz storitve`.

Snemanje, globoko sledenje in predogled podrobneje: §10.

### Storitve & povezava (storitev, povezava, kakovost slike, geometrija)

Ti gumbi in polja so v razporeditvah **Kokpit** in **Studio** v skupini, ki jo je mogoče strniti,
**Storitve & povezava — storitev, povezava, kakovost slike, geometrija** pod zavihki; v
**Pomočniku** so pod *Več*. Zavihek **Diagnostika** ob njih prikazuje stanje
slike in toka.

| Gumb/polje | Učinek |
|---|---|
| **IP kamere** | privzeto `192.168.42.1` — spremenite le, če se kamera odziva na drugem naslovu. |
| **Poveži** | poveže to okno z delujočo storitvijo (samodejno ob zagonu). |
| **Poveži Wi-Fi** | postavi adapter te kamere nazaj v omrežje Wi-Fi kamere brez odpiranja nastavitev Wi-Fi v sistemu Windows (uporabi shranjeni profil Windows). Storitev to poskusi že ob zagonu — gumb je za povezavo, ki je kasneje prekinjena. |
| **Zaženi storitev** / **Ustavi storitev** | zažene/ustavi storitev Windows (za zagon so morda potrebne skrbniške pravice). Če že deluje, se ne zgodi nič. |
| **Znova zaženi sliko** | prva pomoč, ko se slika ustavi. |
| **Ustavi sliko** | čisto konča prenos v živo — kamera dobi svoj zaslon nazaj. |
| **Kakovost slike storitve** | spustni seznam pripravljenih profilov (720p kot prej, 1080p Lanczos, z/brez izostritve CAS, z/brez GPU, 1440p) in gumb **Uporabi**. Seznam je nastavljen na **dejansko** stanje storitve: le kadar se cevovod *in* velikost slike natančno ujemata s profilom, je ta predizbran; sicer ni izbran nič in vrstica spodaj pove, kaj storitev sporoča — napačno predizbran profil bi bila trditev o nastavitvi, ki ne teče. **Uporabi** zahteva skrbniške pravice (UAC), znova zažene storitev (slika za nekaj sekund preneha) in je na voljo le za **nameščeno** različico. Podrobnosti: §18. |

**Ena instanca na kamero.** Storitev običajno deluje samodejno v ozadju.

### Glava kamere

Povlecite drsnik in ga spustite — glava se premakne na ta položaj. Drsniki hranijo **zahtevane**
vrednosti, vrstica kotov zgoraj prikazuje **dejanski** položaj.

| Element | Pomen |
|---|---|
| **Zasuk** | −180° … +180°. 0° je naprej, ±180° nazaj. Med približno −58° in −120° je **blokiran sektor** (omejitev); vrednosti onkraj tega (do −180°, levo zadaj) so dosegljive z neposrednim klikom. |
| **Nagib** | −60° … +90°. Pod −60° glava naleti na omejitev, zato se drsnik tam konča. |
| **Objektiv** | **Širokokotno** ali **Teleobjektiv** — kateri je nameščen. Teleobjektiv premakne **celotno** območje zooma: 4,5× … 22,5× namesto 1× … 15×. Temu se prilagodita obseg in sidrne točke drsnika. Odčitek ostane v lestvici objektiva; storitev ga za kamero pretvori (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), sicer kamera vrednosti ne sprejme. |
| **Zoom** | 1× … 15× pri širokokotnem objektivu, 4,5× … 22,5× s teleobjektivom. Kamera ima fiksne stopničaste točke (širokokotno 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); vmes je območje **zvezno**. Isti ukaz kot vrstica zooma aplikacije (cmd 9). Objektiv se vzpenja postopoma namesto skokovito — vrstica spodaj prikazuje vrednost, **prebrano nazaj iz kamere**, bеrana, dokler se ne ustali. Vrednosti zunaj območja kamera **prezre**, ne omeji — zato se drsnik tam konča. |
| **Zoom 1×** (**Zoom 4,5×** s teleobjektivom) | nazaj na začetek območja zooma — vrednost, na katero kamera sama pade ob spremembi načina. |
| **Preberi kote** | prebere trenutni položaj iz kamere. |
| **Sredina (0°/0°/0°)** | premakne v srednji položaj. |
| **Prebudi glavo** | prebudi spečo glavo. Speča glava **prezre ukaze za položaj** in sporoča neumnosti — najprej prebudite, nato preberite. |
| **Premakni glavo v živo, medtem ko držite drsnik** | glava sledi, medtem ko vlečete (največ ~20 ukazov/s); brez kljukice se premakne šele, ko spustite. |

Roll (rotacija) na tej napravi **nima funkcije**.

### Dnevnik

Vsako dejanje in vsak odgovor storitve, vključno z avtomatizacijo Wi-Fi. **Počisti** počisti podokno,
**Samodejno drsenje** ohranja najnovejšo vrstico vidno.

### Različica, posodobitev, dnevniki, odstranitev, pomoč

| Element | Učinek |
|---|---|
| **Različica** | nameščena različica (iz datoteke `VERSION` ob EXE). |
| **Ob zagonu preveri posodobitve** / **Preveri zdaj** | poišče najnovejšo različico na GitHubu in jo na zahtevo namesti (§12). |
| **Pomoč** | odpre kratek vodnik znotraj aplikacije: šest korakov do slike, pomoč za Wi-Fi, odpravljanje težav — in gumba za ta priročnik kot PDF ter za mapo, v kateri je. Deluje brez interneta, torej tudi v omrežju WLAN kamere. |
| **Izvozi dnevnike (ZIP)…** | zbere dnevnik GUI, nastavitve, stanje kamere, podatke o adapterju/omrežju in dnevnike storitve v **eno datoteko ZIP** — to je priloga za zahtevek za podporo. |
| **Odstrani…** | odstrani storitev in navidezno kamero; nastavitve v `C:\ProgramData\LunaBridge` se ohranijo. |

---

## 6. Druga kamera (svoj adapter, svoja storitev)

Vsaka Luna Ultra dobi **svoj adapter Wi-Fi** in **svojo storitev**; obe kameri sta
`192.168.42.1`, loči ju le adapter (`ifIndex`).

1. Seznanite drugo kamero z **drugim** adapterjem (nastavitve, §4.1/§4.2).
2. Zaženite **`Zweite-Kamera.cmd`** iz ZIP-a **kot skrbnik**.
   Vpraša le za **indeks adapterja** (privzeto `46` = `WLAN 4`) in **SSID druge
   kamere** (Enter = izpelji iz shranjenih profilov Windows). To ustvari storitev
   **`LunaBridge 2`** z navidezno kamero `LunaBridge 2 Virtual Camera`.
3. V odjemalcu preklapljajte med kamerami na vrhu (**Upravljaj kamero:**) — vrstica **Adapter Wi-Fi**
   prikaže, katera kamera sedi na katerem adapterju.

> Dve kameri na **enem** adapterju ne delujeta: Windows je na adapter lahko le v enem omrežju.
> Povezava se tedaj prekine ali pa seznanjanje ne pride nikamor.

Iz repozitorija (razvoj) je to
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) z `-IfIndex` in `-WlanSsid`.

---

## 7. Avtomatizacija Wi-Fi in prekinjene povezave

Storitev upravlja povezavo s kamero — tudi med ponovnimi zagoni računalnika.

**Ob zagonu storitve:**

1. Omrežje Wi-Fi kamere je **že povezano** → nič za storiti, dnevnik to pove
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. **Ni povezano** in SSID je znan (`--wlan-ssid`, ki ga namestitveni program nastavi iz
   seznanjanja) → pridruži se **shranjeni profil Windows** in storitev čaka na povezavo
   (privzeto do 20 s, `--wlan-timeout-ms`).
3. SSID **ni** nastavljen → storitev ga izpelje iz shranjenih profilov Windows. Če sta shranjeni
   **dve** kamerini omrežji, **ne uganjuje** — dnevnik navede obe in pove stikalo:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Med delovanjem — avtomatizacija se ponavlja:**

Pridružitev ob zagonu je le prvi poskus. **Dokler ne prispe slika**, storitev poskusi
znova **enkrat na minuto** (`--wlan-retry-sec`, privzeto `60`; `--no-wlan-retry` to izklopi) — tako
lahko kamero vklopite kasneje, ne da bi pritisnili kar koli. Dokler slika teče, storitev
ne vprašuje ničesar in ničesar ne piše.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Le **prva** napaka poskusa nosi celoten namig; ponovitve navedejo le razlog
(ta priročnik se ne ponavlja vsako minuto). Ko deluje, se v dnevniku pojavi vrstica o povezavi —
slika lahko zdaj pride.

**Če se povezava prekine kasneje**, jo gumb **Poveži Wi-Fi** v glavnem oknu znova vzpostavi —
brez nastavitev Wi-Fi v sistemu Windows. Omrežje je moralo biti **enkrat ročno pridruženo**: Windows
shrani profil ob prvem seznanjanju in le take profile lahko storitev pridruži.

**Sporočila v dnevniku** (pomembnejša — točno tako, kot so prikazana v oknu):

| Sporočilo | Pomen / kaj storiti |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | povezovanje poteka. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | vse v redu, ni potrebno nobeno dejanje. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | povezava uspela. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kamera na tem adapterju še nikoli ni bila ročno povezana (ali je SSID napačno črkovan). Našteta omrežja morajo pripadati kameri — sicer je izbrana napačna kartica Wi-Fi. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter manjka/onemogočen ali priklopljen v drug računalnik. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera izklopljena, zunaj dosega ali njena dostopna točka še ni aktivna. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | seznanite (§4.2) ali vnesite SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows je zavrnil povezavo (npr. okvarjen profil) — omrežje enkrat povežite ročno, nato poskusite znova. |

**Storitev** isto avtomatizacijo sporoča v svojem dnevniku (`C:\ProgramData\LunaBridge\logs`,
s predpono `[wlan ]`). Dve od teh vrstic sta pomembni za nastavitev, ker se pojavita ob zagonu in
se v oknu **ne** pojavita:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Nadaljnje vrstice storitve: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Avtomatizacija **ni nadomestilo za nastavitve Windows**: uporablja obstoječe profile, a nobenega
ne ustvari. Po prvem seznanjanju seznama Wi-Fi v sistemu Windows ne potrebujete več.
Izklopite jo z `--no-wlan`.

---

## 8. Delovanje brez GUI (storitev ročno)

Storitev je običajna aplikacija Windows in jo je mogoče zagnati neposredno:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Glavna stikala:

| Stikalo | Pomen |
|---|---|
| `--ip` | naslov kamere, privzeto `192.168.42.1` |
| `--if-index` | **adapter Wi-Fi za to kamero** — brez njega dveh kamer ni mogoče ločiti. Samo rezerva: številka se lahko po ponovnem zagonu spremeni |
| `--if-guid` | **stabilna vezava adapterja** — GUID vmesnika istega adapterja (`Get-NetAdapter \| fl InterfaceGuid`). Prevlada nad `--if-index`; če adapterja ni, velja indeks |
| `--wlan-ssid` / `--wlan-profile` | ob zagonu se pridruži omrežju kamere (profilu) |
| `--wlan-timeout-ms` (privzeto 20000) / `--no-wlan` | čakalni čas za povezavo / izklop avtomatizacije |
| `--wlan-retry-sec` (privzeto 60) / `--no-wlan-retry` | ponovi povezavo med delovanjem / brez ponavljanja |
| `--ffmpeg` | pot do `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | navidezna kamera |
| `--no-vcam` | samo tok/dekodiranje, brez navidezne kamere (diagnostika) |
| `--log <file>` | dnevniška datoteka |
| `--no-rewake` | izklop avtomatizacije ponovnega bujenja glave (§11) |
| `--no-stall` / `--no-stall-wake` | izklop nadzora zastoja / brez lestvice bujenja (§9) |
| `--stall-rebuild <n>` | po n neuspešnih poskusih znova vzpostavi sejo TCP (privzeto 6 ≈ 30 s, `0` = izklopljeno) |
| `--seconds <n>` | izhod po n sekundah (0 = nadaljuj delovanje) — za preskuse |

Brez `--service` ista EXE deluje kot konzolni proces in ostane krmiljiva prek GUI.

---

## 9. Zaslon in slika v živo

* **Vrni zaslon** sprosti zaslon kamere, **Znova pridobi sliko** ga vzame nazaj.
* Ob zagonu predvajanja v živo storitev pošlje ukaz **118 `{1:5}`** (razpre glavo) in **nikoli**
  118 `{1:1}` (»zapri za album« v aplikaciji).
* **Če se glava vseeno parkira** (stanje pripravljenosti, enotna/siva slika), storitev to sama zazna iz
  dekodiranih sličic (`ParkedFrameDetector`) in glavo znova prebudi — največ en poskus vsakih 15 s.
  Izklopite s `--no-rewake`.
* **Če se slika ustavi, medtem ko krmilni kanal še odgovarja** (števec `frames=` v
  `service.log` ne raste več, `connected=True`, kamera pa potrjuje vsak ukaz), je pot v živo
  zataknjena **znotraj kamere** — ne ring, ne navidezna kamera, ne Wi-Fi. Storitev
  ukrepa sama, en korak vsakih 5 s: `cmd 1`, od tretjega poskusa tudi lestvica prebujanja
  (226/248/118), od `--stall-rebuild` (privzeto: šesti poskus, tj. po približno 30 s) pa
  **seja TCP se prekine in znova vzpostavi**. Samo nova seja znova vzpostavi kamerino pot v
  živo (izmerjeno 2026-12-01: šestminutni zastoj se je končal takoj, ko je bila vzpostavljena
  nova seja). Vsak korak se zabeleži kot vrstica `[stall]` (§14); izklopite s `--no-stall` /
  `--no-stall-wake` / `--stall-rebuild 0`.
* Kamera se dodatno sama parkira po lastnem časovniku **samodejnega izklopa**, ko ne teče nobena
  seja — na napravi to nastavite na *nikoli*, če mora glava ostati zunaj.
* **Odprta kontrolna točka:** ali sta zaslon kamere in slika v živo mogoča **hkrati**.
  Ugotovljeno je, da zmore Android aplikacija kamere oboje naenkrat; za LunaBridge to ni
  bilo izmerjeno. Opomba odjemalca to ubesedi kot **lastnost naprave** (»Zaslon kamere
  in slika v živo se na napravi medsebojno izključujeta — tako je kamera zgrajena, uradna
  aplikacija pa se obnaša enako.«) — zaenkrat je podprta le ugotovitev za
  **LunaBridge**; trditev o sami napravi ostane odprta, dokler ni izmerjena.

---

## 10. Snemanje, globoko sledenje in predogled v živo

Te tri kontrole krmilijo **kamero**, ne računalnika. Gredo prek storitve (§5, „krmilni
kanal“) — lastna aplikacija kamere **ni** potrebna. Pri dveh kamerah vedno veljajo za
tisto, izbrano na vrhu: izberite kamero, pritisnite **Poveži**, nato uporabite gumbe.

### Snemanje

| Element | Učinek |
|---|---|
| **Začni snemanje** | začne snemanje **v kameri**; slika v živo teče naprej |
| **Ustavi snemanje** | konča ga in sporoči ime datoteke; datoteka ostane v kameri |
| **Snemanje:** | vrstica stanja z lučko: `pripravljeno` (lučka siva), `snemanje <name>, <n> s` (lučka **rdeča**), po ustavitvi `Snemanje shranjeno: <path>` (lučka siva) |

* **Snemanje poteka v kameri, z nastavitvami, določenimi tam** (ločljivost, hitrost sličic,
  format). LunaBridge pošlje le »začni«/»ustavi« — v aplikaciji **ni** nastavitev snemanja.
  Če želite 4K ali drugo hitrost sličic, to nastavite v kameri.
* **Slika v živo in snemanje se ne izključujeta** (izmerjeno 2026-12-04: nespremenjenih ~30 fps
  med snemanjem, seja ostane vzpostavljena). Slika, ki gre v OBS, teče naprej.
* **Datoteka je na pomnilniški kartici kamere, ne na računalniku.** Prikazana pot je
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — v datotečnem sistemu Windows namenoma ne
  obstaja. Da jo dobite: povežite kamero prek USB ali uporabite lastno aplikacijo kamere.
* **Ime datoteke prispe kot ločeno sporočilo**, približno tri sekunde **po** ukazu za
  ustavitev — ne kot njegov odgovor. Za kratek čas prazna vrstica ni napaka.
* Če snemanje ne teče, ustavitev sporoči `Snemanje ne poteka (…)`; ukaz takrat ne
  stori ničesar.

### Globoko sledenje

| Element | Učinek |
|---|---|
| **Zaženi Deep Tracking** | kot **en pritisk na joystick kamere**: kamera sama poišče motiv in ga sledi |
| **Ustavi Deep Tracking** | ustavi sledenje |
| **Deep Tracking:** | `off` ali `aktivno <values>` z vrednostmi, ki jih sporoči kamera (`x=0.43 y=0.32 w=0.11 h=0.25`, vse 0…1, glede na sliko) |

* **Zaznavanje, ne ročna izbira.** Kamera motiv poišče z zaznavanjem predmetov/obrazov.
  Ročno risanje pravokotnika (izbira cilja) je nekaj drugega in se tu ne uporablja.
* **Po ustavitvi kamera še vedno zaznava** in sporoča pravokotnik — a motivu **ne sledi več**.
  Vrstica stanja se vrne na `off`. Branje »pravokotnik prihaja« kot »sledenje teče« napačno
  presoja ustavljeno sledenje.
* Takoj po povezavi je začetek lahko **prezgoden**; kamera ga zavrne z razlogom
  (`Sledenje se ne aktivira (…)`). Preprosto pritisnite znova.
* Sledeni pravokotnik je v predogledu v živo (spodaj) narisan kot **rdeč okvir** — le dokler
  sledenje teče.

### Predogled v živo v aplikaciji

* **Prikaži predogled** prikaže kamerino sliko **znotraj okna** (visoko približno 230 px) — za
  preverjanje kadriranja, fokusa in sledenja, brez preklapljanja v OBS.
* Predogled bere **isti slikovni pomnilnik, ki ga polni navidezna kamera**; kameri **ne pošlje
  druge zahteve za sliko** (kamero bi drugo zahtevo zavrgla). Zato slikovni tok, predogled
  in snemanje tečejo hkrati.
* Če piše `še ni slikovnega pomnilnika iz storitve`, slika še ni zgrajena — predogled in
  slikovni tok prideta skupaj. Slika se le prikaže, **ne** shrani in se nikamor ne pošilja; kar
  prejmeta OBS/Teams, je isto zaporedje sličic.
* Vrstice v dnevniku storitve ostanejo **nemške** tudi v angleški aplikaciji (`service.log`), npr.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Življenje z glavo

* Speča glava: najprej pritisnite **Prebudi glavo**, nato **Preberi kote** — **prebrana vrednost**
  je dokaz, ne odgovor na ukaz.
* Po daljšem mirovanju se kamera sama parkira; storitev jo prebudi ob naslednji sliki (§9).
* Položaji so podani v stopinjah; dosegljivi so zasuk −180…+180° (blokiran sektor −58…−120°),
  nagib −60…+90°, rotacija brez funkcije.

---

## 12. Posodobitev

* **Samodejno:** „Ob zagonu preveri posodobitve“ (privzeto) preveri stran izdaj na GitHubu. Če
  obstaja novejša gradnja, se prenese, preveri se njena **kontrolna vsota SHA256**, arhiv se razpakira
  in namestitveni program se zažene z UAC. LunaBridge se pred tem ustavi in po tem znova zažene.
  Nastavitve v `C:\ProgramData\LunaBridge` se ohranijo.
* **Ročno:** prenesite nov ZIP, ga razpakirajte in zaženite `Install.cmd` — namestitveni program
  prepozna obstoječo namestitev in ohrani vezavo adapterja (`--if-guid`, poleg tega `--if-index` kot
  nadomestilo) in cilj Wi-Fi (`--wlan-ssid`). Če obstoječa namestitev pozna le `--if-index`,
  namestitveni program iz njega izpelje GUID, dokler se adapter še odziva pod to številko.
  Datotek, ki so bajt za bajt enake, se ne dotakne, zato posodobitev čez tekočo namestitev deluje.
* **Neujemanje kontrolne vsote** → **nič** se ne namesti (zaščita pred poškodovanimi prenosi). ZIP
  znova prenesite s strani izdaj.

---

## 13. Odstranitev

* **Odstrani…** v odjemalcu (odstrani storitev in navidezno kamero) **ali**
* **`Uninstall.cmd`** iz razpakiranega ZIP **kot skrbnik** **ali**
* **Aplikacije in funkcije** → *LunaBridge*.

Nastavitve, dnevniki in shranjeno seznanjanje s kamero so v `C:\ProgramData\LunaBridge` in se namenoma
ohranijo — za popolno odstranitev mapo izbrišite ročno.

---

## 14. Dnevniki, diagnostika, podpora

**`Diagnose.cmd`** (v ZIP) zbere poročilo o stanju računalnika (različica Windows, storitve,
adapterji, navidezna kamera) in ga zapiše poleg skripte. **Izvozi dnevnike (ZIP)…** v odjemalcu
dodatno zbere dnevnik GUI, nastavitve, stanje kamere in dnevnike storitve.

Za zahtevek za podporo priložite **en** izvožen ZIP in navedite:

1. kateri korak spodleti (namestitev / seznanjanje / Wi-Fi / slika / navidezna kamera),
2. katera različica kamere (serijska številka) in kateri adapter (vrstica `Wi-Fi adapter`),
3. sporočilo iz dnevnika **dobesedno** — pri težavah z Wi-Fi vrstico iz §7 (storitev beleži v nemščini).

---

## 15. Odpravljanje težav

| Simptom | Verjeten vzrok | Rešitev |
|---|---|---|
| `Control channel: not connected` | storitev ne deluje | **Zaženi storitev** (skrbnik), nato **Poveži**. |
| Ni slike v OBS/Teams | izbrana napačna naprava ali ustavljena storitev | preverite seznam naprav (§1), **Znova zaženi sliko**. |
| Slika ostane črna, glava zapognjena | kamera v stanju pripravljenosti | **Prebudi glavo**, nastavite `Auto Power Off` na *nikoli*. |
| Seznanjanje ne najde ničesar | kamera izklopljena / BLE zaseden / napačno ime | vklopite kamero, počistite ime BLE, znova **Začni seznanjanje**. |
| Seznanjanje uspe, a ni slike | omrežje kamere ni povezano | pritisnite **Poveži Wi-Fi**, preverite vrstice v dnevniku v §7. |
| Wi-Fi po mirovanju odpade | varčevanje z energijo adapterja | Upravitelj naprav → **Upravljanje porabe**: počistite »Dovoli računalniku, da izklopi to napravo«. |
| Internet izgine, medtem ko teče kamera | kamera na edinem adapterju Wi-Fi | uporabite **drugi adapter** (§2). |
| Druga kamera ne daje slike | isti adapter, isti ring | lasten adapter + lastna storitev (§6). |
| Po posodobitvi manjka navidezna kamera | filter ni registriran | znova zaženite `Install.cmd` (skrbnik). |
| Slika poševna, večkrat podvojena, siva (OBS/Teams/Zoom) | kamerin tok in ring sta imela različni velikosti — filter je zgrajen za fiksno 1280×720 | **Namestite posodobitev** (§12): od 1.1.7 storitev skalira tok na velikost ringa (raztegnjeno do 1.1.8 — glejte naslednjo vrstico). Če se ring še vedno ne ujema, filter prikaže **črno** namesto premaknjene slike in `service.log` navede obe velikosti („WARNUNG: Ring liefert …“) — izvozite dnevnike (§14). |
| Slika se ustavi, krmilni kanal odgovarja, `frames=` v `service.log` ne raste | kamera v tej seji ne daje slike — njena pot v živo je zataknjena (ni težava Wi-Fi, ringa ali filtra) | Od **1.1.8** storitev počaka približno 30 s in sama znova vzpostavi sejo TCP (§9); pred tem **Znova zaženi sliko** ali znova zaženite storitev. Sled: vrstice `[stall]` v dnevniku (§14). |
| Slika raztegnjena vstran ali stisnjena navpično (napačno razmerje stranic v OBS/Teams/Zoom) | kamera ne pretaka 16:9 (npr. 4:3 ali pokončno), medtem ko sta ring in filter fiksna na 1280×720. Do **1.1.8** je ffmpeg tok **močno raztegnil** na 1280×720 | **Namestite 1.1.10** (§12): storitev skalira ob ohranjanju razmerja stranic, preostanek pa zapolni s **črnimi črtami** — slika je takrat pravilna, ob straneh (ali zgoraj/spodaj) pa črna. Sled: `[stat ] Hinweis: Kamera streamt WxH …` v `service.log` (§14). |
| Nič ni jasno | — | **Izvozi dnevnike (ZIP)…** in §14. |

---

## 16. Datoteke v paketu

| Datoteka | Namen |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | namestitev / odstranitev (skrbnik) |
| `Install-LunaBridge.ps1` | namestitveni program, ki ga prikliče `Install.cmd` |
| `Zweite-Kamera.cmd` | ustvari drugo storitev za drugo kamero |
| `install-lunabridge2.ps1` | skripta za tem (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | poročilo o stanju računalnika |
| `Set-LunaBridgeQuality.ps1` | spremeni kakovost slike storitve (stikala + ponovni zagon); tudi to, kar prikliče gumb **Uporabi** v aplikaciji (§18) |
| `VERSION` | različica paketa (prikaže jo tudi odjemalec) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | ta priročnik kot PDF |
| `README-INSTALL.md` / `.en.md` | kratek vodnik za namestitev |
| `THIRD-PARTY.md` / `.en.md` | licence priloženih komponent tretjih oseb |
| `payload\` | programi, ffmpeg, navidezna kamera; `payload\client\help\` vsebuje PDF-je, ki jih odpre gumb Pomoč |
| `payload\checksums.sha256` | kontrolne vsote vseh datotek paketa (namestitveni program preverja proti njim) |

## 17. Izhod NDI (OBS, vMix, DistroAV)

Vsaka storitev svojo sliko dodatno objavi v omrežju kot **vir NDI** — brez dodatne
programske opreme, brez drugega toka iz kamere. Vir se imenuje

    MACHINENAME (LunaBridge)        camera 1
    MACHINENAME (LunaBridge 2)      camera 2

Ime pred oklepajem je ime računalnika Windows; prihaja iz izvajalnega okolja NDI, ne iz
LunaBridge. Točno ta niz izberete v OBS (DistroAV/NDI) ali vMix.

**Stroški:** nobenih, dokler nihče ne gleda. Brez priklopljenega sprejemnika storitev ne kopira nobene
sličice in ne pošilja nič; šele ko se sprejemnik priklopi, se bere ring. Opazujte vrstico **NDI:** v
glavnem oknu:

| Prikaz | Pomen |
|---|---|
| `aktivno (1 receiver)` | priklopljen je sprejemnik, sličice tečejo |
| `aktivno (waiting for receivers)` | vir je objavljen, nihče ne gleda |
| `off` | izhod NDI izklopljen (`--no-ndi`) |
| `runtime not found` | izvajalno okolje NDI na tem računalniku manjka (brezplačno z ndi.video) |
| `neznano` | storitev je starejša od te funkcije |

**Pogoj:** brezplačno izvajalno okolje NDI (NDI 5 ali 6, „NDI Runtime“ z ndi.video) na računalniku, ki
poganja storitev. Brez njega LunaBridge deluje nespremenjeno naprej — le vrstica NDI sporoči
`runtime not found`. Dokler je tako, glavno okno ob vrstici NDI prikaže gumb **Prenesi runtime NDI**;
odpre uradno stran za prenos (ndi.video). NDI Tools vključujejo izvajalno okolje in so brezplačna.
Sprejemniki NDI morajo iskati v običajnem omrežju LAN/WLAN — ne v kamerinem lastnem izoliranem
podomrežju AP `192.168.42.0/24`.

**Izklop ali preimenovanje** — kot ime navidezne kamere, nastavitev ob namestitvi:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # no NDI source
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # different source name
```

Brez argumentov je NDI **vklopljen** in nosi ime navidezne kamere (`--vcam-name`), tj.
`LunaBridge` ali `LunaBridge 2`. Nastavitev živi v registraciji storitve; kasnejša sprememba
pomeni, da namestitveno skripto znova zaženete kot skrbnik.

**Dve kameri, dva vira:** kamera 1 in kamera 2 tečeta kot ločeni storitvi z ločenima ringoma
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — zato se v OBS pojavita dve neodvisni napravi NDI,
vsako pa je mogoče zajeti posebej.

## 18. Kakovost slike (skaliranje, GPU, izostritev)

Kamera pošilja **720p prek Wi-Fi**. Storitev dekodira HEVC in vloži sličice NV12 v skupni
ring, iz katerega berejo navidezna kamera, predogled in NDI. *Kako* to počne, je nastavitev
storitve: privzeto je natanko vedenje, kot ste ga imeli, na zahtevo pa skalira z Lanczosom,
dekodira na GPU in izostri kontrastno prilagodljivo.

| Stikalo | Vrednosti | Privzeto |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staro vedenje) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | napovedana velikost (ring, navidezna kamera, NDI) | `1280` / `720` |

**Vrtenje za 180° in zrcaljenje (`--flip`, `--mirror`).** `--flip on` zavrti sliko za 180° — za
kamere, obešene obrnjeno navzdol z nosilne konstrukcije ali vzvodne roke. To je pravo vrtenje, ne
zrcaljenje osi: storitev izračuna `hflip,vflip`. `--mirror on` zrcali vodoravno (`hflip`), za
teleprompter in postavitve z zrcalom. Oboje deluje **pred** skupnim ringom, zato se izračuna enkrat
in velja hkrati za navidezno kamero, NDI in predogled — ne trikrat.

V aplikaciji sta stikali pod **Storitve in povezava → Geometrija slike** (»Zavrti za 180° (nadglavna ali
vzvodna montaža)« in »Zrcali vodoravno«), gumb **Uporabi geometrijo** pa je takoj pod njima. Kot
skaliranje in izostritev spadata v registracijo storitve, a imata svoj gumb: **Uporabi
geometrijo** zapiše **samo** `--flip`/`--mirror` in znova zažene storitev (UAC) — velikost, skaliranje in
izostritev ostanejo nespremenjeni, ker skripta prevzame stikala, ki niso podana, iz
obstoječe registracije. Gumb **Uporabi** v bloku kakovosti zgoraj zapiše geometrijo skupaj z
izbranim profilom. Oba gumba znova zaženeta storitev in potrebujeta skrbniške pravice. Dokler
geometrija tekoče storitve ni znana, so stikala zaklenjena — bolje jih pustiti pri miru,
kot pomotoma preklicati obstoječe vrtenje.

**Zasuk in nagib se prilagodita vrtenju.** Pri zavrti sliki aplikacija samodejno obrne smer drsnika in
prednastavitve, tako da »levo« res gre levo. Pri zrcaljeni sliki je obrnjena vodoravna os;
pri 180° obe osi. To zajema drsnike, puščične tipke in prednastavitve — shranjena
prednastavitev vedno vozi na isto mesto v sliki, ne glede na to, katera geometrija teče.

**Praktična opomba o `--hwdec cuda`:** pri strojnem dekodiranju se dekodirane sličice pred dosegom
skupnega ringa `LunaBridgeFrames` in NDI kopirajo nazaj iz VRAM v sistemski RAM (`hwdownload`). Na
šibkem iGPU pri dveh kamerah s `--hwdec` teče to vračanje dvakrat po isti vodilnici PCIe — pri
720p30 lahko čisto dekodiranje na CPU (`off`) da manjšo obremenitev vodilnice in bolj enakomerne
hitrosti sličic kot `--hwdec`.

**Spreminjanje v aplikaciji:** *Storitve in povezava → Kakovost slike storitve* → izberite profil → **Uporabi**.
Seznam se nastavi na **dejansko** stanje (glejte §5): če se cevovod *in* velikost ne ujemata z nobenim
profilom, ni nič predizbrano in vrstica spodaj pove, kaj storitev res sporoča. **Uporabi** potrebuje
skrbniške pravice (UAC) in znova zažene storitev — slika za nekaj sekund preneha. **Po tem predogled,
navidezna kamera in NDI sami prevzamejo novo velikost slike** — aplikacije ni treba znova
zagnati; predogled se sam obnovi na novo velikost. Vnos kamere v
Teams/OBS ostane; navidezna kamera se **ne** poustvari, ker bi poustvaritev pustila podvojene vnose.

**Spreminjanje v terminalu** (ista skripta, ki jo prikliče gumb):

```powershell
# 1080p, Lanczos, GPU decoding
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS sharpening
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# look, change nothing
.\Set-LunaBridgeQuality.ps1 -DryRun

# back to the default (720p, no filters)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# without a restart (the new flags apply on the next service start)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skripta potrebuje **skrbniške pravice** (piše v registracijo storitve). Spremeni le stikala
kakovosti; ime kamere, adapter Wi-Fi, ime NDI in vse drugo v registraciji ostanejo tako, kot so bili.
Beleži v `C:\ProgramData\LunaBridge\quality.log`.

**Ob namestitvi ali posodobitvi** `Install-LunaBridge.ps1` sprejme iste nastavitve (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Posodobitev
**brez** teh stikal obdrži, kar je storitev že imela — nastavitev preživi posodobitve,
odstranitev pa jo odstrani skupaj s storitvijo.

**Dve pošteni opombi.** Skaliranje navzgor si ne izmišlja podrobnosti: vir ostane 720p, pridobitev
pa je *en* dober korak skaliranja z Lanczosom namesto drugega, cenenega v Teams ali OBS, skupaj
z izostritvijo CAS proti mehkobi, ki jo za seboj pusti stiskanje Wi-Fi. 1440p/2160p naredita sliko
večjo, ne boljše. In stikala se **morajo** ujemati z velikostjo slike ringa — zato navidezna kamera prebere
velikost iz glave ringa in napove natanko to, kar ustvari storitev; če velikost spremenite
ročno brez ponovnega zagona storitve, ne dobite slike.

**Dve kameri:** nastavitev pripada vsaka *eni* storitvi. Za kamero 2 izberite storitev `LunaBridge2`
(`-ServiceName LunaBridge2`) ali v seznamu kamer aplikacije preklopite kamero — seznam takrat
prikaže vrednosti te kamere.

---

## 19. Prednastavitve, Stream Deck/Companion in tally

### Prednastavitve (fiksni položaji kamere)

Šest slotov na kamero. Vsak slot je gumb v vrstici nad osmi: **levi klik prikliče**,
**desni klik** odpre meni (prikliči, shrani/povozni, preimenuj, izbriši). Gumb **Shrani položaj**
shrani trenutni položaj v izbrani slot.

Prednastavitev si zapomni **zasuk, nagib, stopnjo zooma in objektiv** (širokokotni ali tele). Najprej
se nastavi objektiv, ker teleobjektiv premakne celotno območje zooma — »6×« s širokokotnim
objektivom je pozneje drugačna velikost slike. Stopnja zooma se uporabi le, kadar se prilega
obsegu sporočenega objektiva; sicer zoom ostane, kot je, in premik je vseeno pravilen.

**Shrani se meritev.** Ob shranjevanju aplikacija kot prebere nazaj iz kamere, namesto da bi
vzela položaj drsnika: drsnik je zadnji *ukaz*, in speča glava ga nikoli ni izvedla. Po
ročnem premiku na gimbalu nobena prednastavitev več ne ustreza dejanskemu kotu — poudarek
slota takrat sam izgine, namesto da bi naprej žarel.

Prednastavitve pripadajo **kameri**, ne seznamu: shranjene so pod imenom pipe storitve. Dve
kameri imata zato ločena niza, preimenovanje kamere v vmesniku pa ju ne izgubi. Živijo v
`settings.json` poleg drugih nastavitev.

| Tipka | Učinek |
|---|---|
| `Ctrl+1` … `Ctrl+6` | prikliči prednastavitev 1–6 (tudi numerična tipkovnica) |
| `Ctrl+R` | začni/ustavi snemanje |

Bližnjice delujejo, dokler ima glavno okno fokus — ne glede na to, katero polje je izbrano.

### Lokalna nadzorna končna točka (Stream Deck, Companion)

Majhna storitev HTTP na **`127.0.0.1`**, privzeto **izklopljena**. Vklopite jo v **Nastavitvah**
(„Lokalna nadzorna končna točka“, privzeta vrata **17823**). Posluša samo na loopback, zato ni
dosegljiva od zunaj; program, ki odpre vrata, to stori le na izrecno zahtevo.

| Klic | Učinek |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | prikliči prednastavitev |
| `POST /api/recording/start` | začni snemanje |
| `POST /api/recording/stop` | ustavi snemanje |
| `POST /api/recording/toggle` | preklopi snemanje |
| `POST /api/tracking/toggle` | preklopi globoko sledenje |
| `POST /api/patrol/start` | začni nihanje (končni točki in hitrost iz nastavitev) |
| `POST /api/patrol/stop` | končaj nihanje (ne ustavi — daljinski upravljalnik nima gumba za nadaljevanje) |
| `POST /api/patrol/toggle` | preklopi nihanje |
| `POST /api/replay/save` | shrani medpomnilnik za takojšnjo ponovitev |
| `GET /api/status` | stanje kot JSON |

Odgovori so JSON — tudi napake, tako da se `curl | jq` ne spotakne ob stran HTML. Neznana pot vrne
`404`, napačen glagol `405` (`GET /api/recording/start` ne preklopi ničesar), prednastavitev zunaj 1–6
`400`. Stanje prihaja iz istega poizvedovanja, kot ga prikazuje okno; ukazi ga posodobijo takoj, zato
poizvedba takoj po `POST` ne sporoči stanja od prej. Polja, ki jih storitev ne pozna, so iz JSON
**izpuščena**, namesto da bi sporočala `0` — »neznano« in »0 %« sta različni trditvi.

```powershell
# look
curl.exe -s http://127.0.0.1:17823/api/status | jq

# recall preset 3, toggle recording
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrol on and off again
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

V **Bitfocus Companion** zadošča gumb *Generic HTTP* z `POST` na
`http://127.0.0.1:17823/api/preset/3`; polje stanja prebere `GET /api/status` in prikaže
npr. `Recording` ali `Tally`. **Opomba:** `/api/replay/save` zapiše medpomnjene sekunde kot posnetek na
disk — za to mora **storitev** teči z `--replay-seconds <seconds>`. Brez medpomnilnika klic
pošteno odgovori `409` z razlogom (`der Dienst läuft ohne Instant-Replay-Puffer`), namesto da bi
sporočil uspeh; zapisana pot je v `Detail`. Glejte 24. poglavje.

### Prikaz snemanja in tallyja

Na sliki predogleda aplikacija prikazuje, kar sporočata kamera in sprejemnik NDI:

| Prikaz | Pomen |
|---|---|
| rdeč okvir + `REC` | kamera snema |
| zelen okvir + `PROGRAM` | sprejemnik NDI ima sliko na programu (OBS DistroAV, vMix, TriCaster) |
| oranžen okvir + `PREDOGLED` | sprejemnik NDI jo prikazuje v predogledu |

Tally prihaja iz `NDIlib_send_get_tally` v pošiljatelju NDI storitve in se pojavi
tudi v `GET /api/status` (polje `Tally`). Če izvajalnik NDI manjka ali storitev o
tallyju ne sporoči ničesar, aplikacija ne prikaže **nobenega** okvira: zelen okvir bi bil
tukaj trditev, „nihče ne snema“ in „ne vem“ pa nista isto.

---

## 20. Telemetrija strojne opreme kamere (baterija, kartica SD, temperatura)

Vrstica **Strojna oprema:** v vrstici stanja prikazuje, kar kamera sporoča o sebi — ne tega, kar
domneva LunaBridge:

| Odčitek | Vir v kameri |
|---|---|
| `baterija 99 %` | obvestilo 8195/8196 (`BatteryInfo.level`); brez polja lestvice je vrednost že odstotek |
| `na napajanju` | `power_type = ADAPTER_` v istem sporočilu — to je delovanje iz napajanja |
| `baterija 31 °C` | `BatteryInfo.temperature`, če ga kamera pošlje |
| `SD prosto 100 GB od 128 GB` | odgovor na `cmd 166` (`GetStorageResp`) ali obvestilo 8198 |
| `ni kartice SD`, `kartica SD polna`, `kartica SD neformatirana`, … | `card_state` iz istega odgovora |
| `mogoče snemati 1:30` | obvestilo 8225 (`StorageEncRemainInfo.record_time`, polje 1) |
| `kamera 38 °C` | obvestilo 8214 (`TempState.value`), z `vroče!` pri `HIGH`/`HIGH_SHUTDOWN` |

**Kaj se namenoma ne prikaže.** Če kamera še ni sporočila, se v vrstici izpiše
`še ni sporočila iz kamere` — ne 0. Razlika je pomembna: sporočenih 0 % baterije pomeni
„tik pred smrtjo“, manjkajoče sporočilo pomeni „ne vem“. Prikaz, ki bi oboje zlil v eno, bi
prekinil snemanje, ki še teče. Iz istega razloga `GET /api/status` neznana polja **v celoti izpusti**,
namesto da bi jih poslal kot 0 ali nadomestno vrednost null.

**Barva.** Vrstica se obarva **oranžno**, ko baterija pade pod 15 %, ko je na kartici prostih
manj kot 5 %, ko stanje kartice ne dovoljuje snemanja ali ko temperatura sporoči `HIGH`.
Oranžna je opozorilo; snemanje samo je **rdeče** (glej §19). Nadzorna skripta lahko iste
vrednosti prebere iz `/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Zakaj se raven kartice sprašuje.** Baterija prispe sama od sebe (8195); raven kartice ne —
obvestilo 8198 se sproži le ob spremembi (vstavljanje/odstranjevanje kartice, formatiranje),
medtem ko datoteka med snemanjem nenehno raste. Storitev zato vsakih 30 sekund, dokler je
povezava vzpostavljena, vpraša `cmd 166`, tako da je vrednost stara največ pol minute.

**Stanje preverjanja.** Številke polj in vrednosti enum prihajajo iz izpisa APK; dekoder je
pritrjen na bajtno natančen zajem resničnega sporočila o bateriji in pokrit z enotnimi testi
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Primerjava **prikazanih** vrednosti z
delujočo kamero (baterija, kartica, temperatura) še ni opravljena — do takrat: vrstica prikazuje
le to, kar je bilo sporočeno, ali kamera zares pošilja vsako vrednost, pa ni izmerjeno.

## 21. Vezava Wi-Fi kamere na natanko en adapter

V nastavitvah je pod **Adapter Wi-Fi** gumb **Profil poveži samo s tem adapterjem**. Profil
Wi-Fi kamere zapiše na izbrani adapter in ga **odstrani z vseh drugih brezžičnih adapterjev** —
to je korak, ki bi ga sicer ročno vtipkali v seznam Wi-Fi v sistemu Windows: iskanje SSID,
vnos gesla in upanje, da vgrajena kartica ne najde kamere prva.

**Zakaj je čiščenje bistvo.** Profil, shranjen brez `interface=`, je ponujen na **vsakem**
brezžičnem adapterju. Windows nato dajo prednost dostopni točki kamere (192.168.42.x) pred
domačim omrežjem takoj, ko je v dosegu — internetna povezava se med snemanjem prekine brez
vidnega vzroka. Na računalniku s tremi brezžičnimi adapterji (vgrajen, dva USB) zato profil
kamere pristane na vseh treh, čeprav sodi na enega. To je običajen primer po zamenjavi.

**Od kod SSID in geslo.** Iz **seznanjanja** (§4). Brez njega gumb ne zapiše profila in to tudi
pove. Omrežni adapter LAN ne more nositi profila Wi-Fi; če je tak v seznamu, gumb zavrne,
namesto da bi ustvaril napako netsh, ki je videti kot resnična težava.

**Branje dnevnika.** Vsaka vrstica nosi vrsto in izid:

| Vrsta | pomeni |
|---|---|
| `Preflight` | preverjeno ali počiščeno **pred** pisanjem (vključuje zamenjavo starega profila) |
| `OtherAdapter` | profil odstranjen z drugega adapterja (ali: tam ni bil prisoten) |
| `Import` | profil zapisan na izbrani adapter — za vse uporabnike, da se storitev lahko pridruži |
| `Verify` | seznami profilov **prebrani nazaj** — odloči le ta vrstica |

Razlog za zadnjo vrstico: `netsh wlan add profile` sporoči „uspešno“ tudi, kadar iz tega ne
nastane nič uporabnega, in njegova izhodna koda je nezanesljiva. `Import/Ok` torej ni dokaz.
Končano pomeni `Verify/Ok` na ciljnem adapterju **in** `Verify/Ok` na vsakem drugem.

**Zamenjava profila — in kaj gumb v glavnem oknu naredi drugače.** Gumb v nastavitvah
nadomesti obstoječi profil; delujoči Wi-Fi kamere se za kratek čas prekine. Utemeljitev:
geslo iz kamere je merodajno, profil iz prejšnjega seznanjanja nosi stari ključ in spodleti
s „ni mogoče vzpostaviti povezave“, medtem ko je videti, kot da je vse nastavljeno. Gumb
**Poveži Wi-Fi** v glavnem oknu deluje drugače: ustvari **manjkajoči** profil (isto zaporedje,
nato znova vzpostavi povezavo), obstoječega pa pusti pri miru — tako klik ne pretrga delujoče
povezave. Nastavi karkoli šele, ko je adapter tisti, ki je **vezan v nastavitvah**: le
takrat SSID, adapter in GUID adapterja dokazljivo spadajo skupaj. Za drugo kamero njen
adapter pozna le storitev — tam se ne zapiše nič, namesto da bi profil prve kamere postavili na napačni adapter.

**Seznam izbire prikaže le kartice, ki lahko nosijo profil.** Navidezni adapterji `LAN-Verbindung*`,
ki jih Windows postavijo ob vsako kartico Wi-Fi (Wi-Fi Direct), se javljajo kot brezžični, a jih
na seznamu ni: profil na takšnem adapterju ni nikoli uporabljen. Kar ostane na seznamu, je
tisto, kar šteje — vgrajena kartica in ključki USB.

**Česa gumb ne naredi.** Ne namesti gonilnika, ne preimenuje adapterja in se ne dotakne
seznanjanja BLE. **Storitev** prevzame izbrani adapter šele, ko nastavitve **shranite**
(veže se prek `--if-guid`, glej §8).

**Stanje preverjanja.** Zaporedje je preizkušeno proti simuliranemu `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): vrstni red, čiščenje drugih adapterjev,
zamenjava in koraki preverjanja. Izmerjeno na resnični postavitvi (2026-12-05, trije brezžični
adapterji): po vezavi nosi kamera 1 (`WLAN 3`) natanko `Luna Ultra XXXXXX.OSC`, kamera 2
(`WLAN 4`) natanko `Luna Ultra 9SVKRS.OSC`, internetna kartica (`WLAN 2`) pa **nobenega**
profila Luna; po tem obe storitvi sporočata `connected=True` pri 30 fps. Neizmerjen ostaja
primer „zamenjaj kartico in veži takoj“ — tam je dokazan **vrstni red**, obnašanje sistema
Windows pri uvažanju na **na novo priključen** adapter USB pa ne.

## 22. Prenos posnetkov s pomnilniške kartice kamere

Gumb **Posnetki…** v glavi glavnega okna (ob **Nastavitvah**) odpre brskalnik posnetkov:
videoposnetki, ki ležijo na kartici **v kameri** — ogledate si jih in jih prenesete v računalnik,
ne da bi kartico odstranili.

| Stolpec | Vir |
|---|---|
| `Datoteka` | `GET_FILE_LIST` (cmd 13) — **ena** vrstica na posnetek, čeprav na kartici ležita dve datoteki (glej spodaj) |
| `Posneto` | `GET_FILEINFO_LIST` (cmd 38); če kamera molči, vzeto iz **imena datoteke** kamere — označeno z `(from the file name)` |
| `Trajanje` | samo cmd 38 — sicer `–`, nikoli ugibano |
| `Velikost` | odgovor glave datotečne storitve kamere, izpolnjen po prikazu seznama |

**Seznam pride prek storitve; prenos gre neposredno v kamero.** Kamera dovoli natanko
**enega** krmilnega odjemalca: če bi se brskalnik povezal drugič, bi kamera opustila delujočo
sejo v živo (izmerjeno 2026-12-06 — slika je zamrla). Seznam zato pridobi **storitev** v svoji
seji (cmd 13/38 po krmilnem kanalu); neposredno v kamero gredo le same datoteke, in sicer prek
njene datotečne storitve HTTP (`192.168.42.1`).
Ta storitev podpira tudi bajtovne obsege (Range).

**Dve datoteki, en posnetek.** Ob vsakem posnetku kamera shrani `VID_*.mp4` in njegovo
nizko-ločljivostno kopijo `LRV_*.lrv` (gradivo za predogled v telefonski aplikaciji) — enak
časovni žig na obeh. Brskalnik ju združi v **eno** vrstico; prikaže in prenese se resnična datoteka `VID_*.mp4`.

**Zakaj velikost zahteva ovinek.** `HEAD` je odgovorjen z `405 Not Allowed` (nginx 1.24.0) —
poizvedba o velikosti samo po glavi tam ne obstaja. Zato se pošlje zahteva za **en** bajt
(`Range: bytes=0-0`); kamera odgovori `206 Partial Content` z `Content-Range: bytes 0-0/<skupna
velikost>`. Telesa se nikoli ne prebere — po žici potujejo le glave. Velikosti se pridobijo
**potem**, ko je seznam prikazan (po šest naenkrat), tako da kamera, ki ne sporoča dolžine, ne
zadrži seznama; brez odgovora velikost ostane `neznano`.

**Prenašanje.** Izberite ciljno mapo (privzeto: uporabnikova mapa z videoposnetki), nato
**Prenesi vse…** ali **Prenesi izbor…**. Če ni izbrano nič, **Prenesi izbor…** prenese vse.
Datoteke se shranjujejo **ena za drugo** — kamera naj med pisanjem še naprej pretaka sliko:

- Datoteka se najprej zapiše v `<target>.part` in preimenuje šele po zadnjem bajtu. Prekinitev
  (izginotje kamere) tako pusti očitno **nedokončano** datoteko `.part` in nikoli polovičnega
  MP4, ki bi bil videti popoln. **Prekliči** naredi natanko to — datoteka `.part` ostane kot dokaz.
- Zasedenemu imenu se doda ` (1)`: prenos nikoli ne prepiše obstoječega posnetka.
- Vsaka datoteka se sporoči posebej, nikoli kot paket: datoteka, ki spodleti sredi seznama, ne
  velja za uspeh. Na koncu se v vrstici izpiše `x of y saved to <folder>` in število
  spodletelih.

**Na kartici se nič ne spremeni.** Tu ni brisanja, preimenovanja ali prepisovanja — le branje
in prenašanje.

**Stanje preverjanja.** Izmerjeno proti resnični kameri (2026-12-06, kamera 1, resnična kartica
z 39 posnetki): `cmd 13` vrne 78 vnosov (`VID_*.mp4` + `LRV_*.lrv` na posnetek), `cmd 38` molči —
zato datum prihaja iz imen datotek, **dolžina** pa ostaja odprta. Prenos po isti poti je bil
izveden v živo: **53.4 MB**, bajtno natančno velikost, ki jo je kamera sporočila v `Content-Range`.
Pokrito z enotnimi testi (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: združevanje, sestavljanje imen, trk imen, potek `.part`) in stikali
`--filelist`, `--filesize`, `--download` v `LunaBridge.Probe`.

**Kaj namenoma še manjka.** **Sličice** iz razširitvene cevovodne obdelave **niso** izvedene —
seznam prikazuje ime, datum, dolžino in velikost, brez posamezne sličice. In dokler kamera ne
odgovori na cmd 38, stolpec `Trajanje` ostane prazen; to je lastnost kamere,
ne opustitev.

---

## 23. Nihanje in odmik sledenja

Dva dela slike, ki spadata skupaj: kamera naj se **premika sama** (sem in tja med dvema
položajema) — in medtem ko sledi osebi, naj ta oseba ne sedi **točno na sredini**, ampak
pravilno kadrirana v sliki. Oba živita na zavihku **Kamera** glavnega okna (v razporeditvi
Pomočnik pod *Več*).

### Nihanje („gladko nihanje“)

Dva shranjena položaja, sem in tja med njima — počasi in enakomerno, brez skokov. Končni točki
sta **slota prednastavitev**: izberite *od* in *do* (1–6), poleg tega `speed` v stopinjah na
sekundo in `dwell per end` v sekundah. **Začni nihanje** ga začne, **Ustavi nihanje** ga konča.

| Polje | Obseg | Privzeto |
|---|---|---|
| Hitrost | 0.5 … 60 °/s (pod tem stoji, nad tem je skok) | 6 |
| Postanek na koncih | 0 … 3600 s | 3 |

**Zakaj ne zatika.** Nihanje poganja **navidezno palico** kamere (ukaz `cmd 226 MOVE` z
vsebino `VirtualRC`, sproščeno s praznim `VirtualRC`), namesto da bi verižilo ciljne kote.
Veriga ciljev zažene novo postopno pospeševanje/zaviranje za vsak posamezni korak in je
videti kot koračni motor; potisk palice je ukaz **hitrosti**, in glava potuje gladko, dokler ni
sproščena. Razmerje se je izmerilo na napravi (2026-12-07): palica 10 → **0.68 °/s**, palica
30 → **2.05 °/s**, palica 60 → **4.13 °/s**, torej linearno pri **0.0688 °/s na enoto palice**.
Če kamera zavrne pogon, dnevnik to pove (`Nihanje: kamera je zavrnila ukaz za pogon (<reason>) — nihanje teče, a ne gladko.`), namesto da bi se pretvarjal, da je nihanje gladko.

**Zadržanje namesto boja.** Vsak ročni premik glave — **sredina**, priklic prednastavitve,
poteg na drsnika osi — **zadrži** nihanje, namesto da bi dve mesti regulirali druga proti drugi.
Enako se zgodi takoj, ko se vklopi **globoko sledenje**: tedaj je glava potrebna. V obeh primerih
vrstica stanja pove, *zakaj* je bilo zadržano („ročni premik“, „sledenje deluje“). En klik na
**Ustavi nihanje** nadaljuje na istem mestu, drugi ga dokončno konča.

**Kaj ne deluje.** Med delovanjem nihanja so končne točke, hitrost in postanek **zaklenjeni**
(njihova sprememba med delovanjem bi delujočo regulacijsko zanko ukrivila na pol poti). *Od* in
*do* ne smeta biti isto mesto, prazen slot pa se sporoči, namesto da bi se vanj tiho zapeljalo.
Nihanje pripada **kameri** — njegova nastavitev živi v `settings.json` pod imenom kanala storitve,
zamenjava kanala pa jo prevzame (in zadrži delujoče nihanje).

### Odmik sledenja (kadriranje med globokim sledenjem)

Globoko sledenje sledeno osebo centrira samo. Za pravilo tretjin pa naj bi oseba stala **ob**
sredini. Potrditveno polje **Osebo zadrži na tem mestu** to vklopi, drsnika `X` (desno/levo) in
`Y` (gor/dol) nastavita mesto, **Fiksni položaji** pa ponudijo istih devet mest kot aplikacija
Insta360.

**Mesto se nastavi enkrat; kamera ga drži sama.** Sprememba pošlje `cmd 244 SET_PRESET_COMPOSITION`
**enkrat** — ukaz nosi **točko**, na kateri naj sedi središče osebe (razmerje slike, glej spodaj),
skupaj z geometrijo **markerja** aplikacije (`0.0591 × 0.1051`); od takrat naprej sledi kamerina
lastna regulacijska zanka. V računalniku ni več nobene zaprte zanke: starejša različica je
pošiljala majhne kotne korake v taktu 250 ms, ti tiki pa so se kameri zdeli kot nov zagon njenega
lastnega krmilnika in so povzročili tresenje slike. Kamera kadriranja nikoli ne sporoči nazaj
(sporočila `8318` ni), zato vmesnik sam opazuje sledilni pravokotnik `0x85`, da vidi, ali je
mesto zares pristalo.

**Odmik je v razmerjih slike, ne v stopinjah.** `X = 0.15` pomeni „v desno za 0.15 širine slike“ —
in to ostane isto kadriranje, ne glede na to, ali ste na širokokotnem objektivu ali pri 22× tele;
v stopinjah bi bila ista vrednost pri povečavi povsem druga slika. Drsnika tečeta ±0.45 (pri 0.45
oseba sedi skoraj na robu) in sta privzeto 0. **Fiksni položaji** nastavijo drsnika na eno od
devetih mest; nato se pošlje po povsem istem izračunu
kot prosto fino nastavljanje.

| Fiksni položaj | x | y |
|---|---|---|
| Levo | 0.267 | 0.447 |
| Sredina | 0.470 | 0.447 |
| Desno | 0.674 | 0.447 |
| Zgoraj levo | 0.267 | 0.224 |
| Zgoraj | 0.470 | 0.224 |
| Zgoraj desno | 0.674 | 0.224 |
| Spodaj levo | 0.267 | 0.671 |
| Spodaj | 0.470 | 0.671 |
| Spodaj desno | 0.674 | 0.671 |

(x v desno, y navzdol; to je devet mrežnih točk aplikacije kot razmerja slike.)

**Vrstica stanja** pod blokom pove, kje stoji mesto:

| Vrstica | Pomen |
|---|---|
| `Odmik izklopljen.` | potrditveno polje ni označeno. |
| `Brez odmika — kamera centrira sama.` | vklopljeno, a X in Y sta 0. |
| `Čakanje na globoko sledenje (pravokotnik mora biti prikazan).` | vklopljeno, a sledilnega pravokotnika še ni. |
| `Mesto se nastavlja …` | ukaz je na poti. |
| `Zadrževanje <spot> — kamera je ponovno kadrirala (<n>× nastavljeno).` | sledilni pravokotnik se je premaknil na mesto. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | poslano, a pravokotnik se še ni premaknil. |
| `Kamera ni potrdila mesta — kmalu poskus znova (ne v ritmu zanke, da slika ostane mirna).` | neuspela nastavitev se poskusi znova z naraščajočimi premori (0,6 s, nato do 4 s), ne v taktu zanke. |

**Izmerjeno na napravi (2026-12-07).** S ciljem pri `x 0.267 / y 0.447` se je pravokotnik
subjekta premaknil z `0.400 / 0.191` na `0.149 / 0.111` in se umiril s središčem pri
`0.295 / 0.454` — zahtevano mesto, znotraj stotinke slike. Zgornja vrstica (`y 0.223`) se pri
visokem pravokotniku osebe omeji na rob slike: marker ga ne more doseči in kamera ga pritrdi na
vrh — to je vedenje kamere same, ne napaka v odjemalcu, in prav to prikazuje tudi aplikacija.
Ker kamera kadriranja nikoli ne sporoči nazaj (brez `8318`), „sprejeto“ ni „zadržano“, zato
vmesnik sam opazuje sledilni pravokotnik in zapiše „je ponovno kadriral“ ali „še ni opazno
ponovno kadriral“. In levi rob ni mesto: ukaz hoče **središčno** točko — pošiljanje velikosti
osebe namesto markerja naredi, da je videti, kot da ukaz ne naredi ničesar.

### Prek lokalne nadzorne končne točke

`POST /api/patrol/start`, `/api/patrol/stop` in `/api/patrol/toggle` preklapljajo nihanje (§19).
V `GET /api/status` se njihovo stanje pojavi kot polji **`Patrol`** („Pendelt Slot 1 ↔ Slot 3 …“,
odsotno, ko je nihanje izklopljeno) in **`TrackingOffset`** („X +0.15 / Y 0“, odsotno brez
delujočega odmika) — tako lahko nadzorna soba razlikuje „izklopljeno“ od „storitev tega polja ne pozna“.

### Stanje preverjanja

Oba sta pokrita z **enotnimi testi** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): enakomernost in časovni potek nihanja, obračanje in postanek,
vsiljeni premor ter izračun mesta odmika in prehodi stanj.

**Izmerjeno na napravi (2026-12-07).** Razmerje palice pri nihanju je linearno pri **0.0688 °/s na
enoto palice** (palica 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), odmik pa se je meril proti resnični
osebi: s ciljem pri `x 0.267 / y 0.447` se je pravokotnik umiril s središčem pri `0.295 / 0.454`.
Odprto ostaja, da so to posamične meritve — ali enako velja za vsako kadriranje in vsako osebo,
je naslednji merilni korak, ne dokončan rezultat.

---

## 24. Takojšnja ponovitev v računalniku

Zadnje sekunde kamere ležijo v pomnilniku storitve in se lahko ob pritisku gumba zapišejo na
disk kot posnetek — ne da bi se dotaknili kamere in ne da bi prekinili snemanje.

### Vklop

Medpomnilnik je **privzeto izklopljen** (stane pomnilnik; kdor ga ne potrebuje, naj zanj ne plača).
Storitev ga vklopi z dvema stikaloma:

| Stikalo | Pomen |
|---|---|
| `--replay-seconds <n>` | dolžina okna v sekundah; `0` (privzeto) pomeni **izklopljeno** |
| `--replay-dir <folder>` | ciljna mapa; privzeto `Clips` ob datoteki exe storitve |

V medpomnilnik se shranijo **kodirani** podatki slike (HEVC), ne dekodirane sličice: 30 sekund
je nekaj megabajtov namesto več gigabajtov. Shranjevanje le prepakira, saj **ne kodira znova** —
posnetek je bit za bit to, kar je dostavila kamera.

### Shranjevanje

Trije načini za isto stvar:

* Gumb **Shrani Replay** v bloku *Snemanje* aplikacije (viden takoj, ko storitev teče z
  medpomnilnikom; brez medpomnilnika se blok sploh ne prikaže).
* Bližnjica **`Ctrl+Shift+R`** (sam `Ctrl+R` še vedno preklaplja snemanje).
* `POST /api/replay/save` prek lokalne nadzorne končne točke (§19) — npr. iz Stream Decka ali Companion.

Posnetek se vedno začne pri **ključni sliki**, zato je dekodirljiv že od svoje prve sličice. Ime
datoteke nosi trenutek shranjevanja (`Replay_2026-12-06_11-04-33.mp4`) — kar je tisto, kar ljudje
mislijo z „pravkar“. Medpomnilnik se ob shranjevanju **ne** izprazni: dve ponovitvi ena za
drugo sta običajna poteza, druga ne sme ostati prazna.

Pod gumbom aplikacija prikazuje, koliko je trenutno v medpomnilniku (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), pot nazadnje zapisanega posnetka — ali razlog, da je zadnji poskus spodletel
(npr. „medpomnilnik je prazen“, takoj po začetku).

### Stanje preverjanja

Medpomnilnik in remux sta pokrita z **enotnimi testi** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
okno in zgornja meja bajtov, rez pri ključni sliki, krajša zahteva in posnetek brez ključne
slike (ta je nato tako označen). En test poganja remux **z resničnim ffmpeg** nad testno
datoteko in datoteko nato preveri nazaj (ffprobe sporoči HEVC 1280×720, popoln dekodirni tek se zaključi).

**Ponovitev še ni bila sprožena proti resnični kameri** — to je naslednji merilni korak.

---

## 25. Vmesnik, barvni svet in ponastavitev

### Tri razporeditve

Odjemalca lahko preuredite pod **Vmesnik** v glavi — **Pomočnik**, **Kokpit** in **Studio**. Vsi
trije kličejo **iste funkcije**; razlikuje se le razporeditev,
izbira pa se zapomni.

| Razporeditev | Kaj prikaže |
|---|---|
| **Pomočnik** | tri najpogostejša dejanja spredaj — **Začni snemanje** (podnaslov *na kartico kamere*, ali **Ustavi snemanje**, *teče — ustavi tukaj*), **Shrani zadnje sekunde** (*takojšnja ponovitev iz slike v živo*) in **Poravnaj glavo** (*centriraj, zbudi ali prikliči prednastavitev*). Vrstica stanja spremlja kamero (`Preverjanje kamere …`, `Kamera <name> je pripravljena — slika teče pri <n> fps.`, `Kamera <name> je povezana — slika še čaka.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Vse drugo je pod razširitvijo **Več — glava, prednastavitve, slikovna pot, povezava, diagnostika**. |
| **Kokpit** | celotna plošča — vsebina za zavihki **Kamera**, **Slika**, **Diagnostika** in **Dnevnik**. To je razporeditev, ki jo opisuje §5. |
| **Studio** | krmiljenje na levi, velik predogled v živo na desni. |

### Barvni svet

Stikalo **barvni svet** je v glavi (namig `Preklop barvne sheme (trenutno: …)`) in kroži med
**Kot Windows**, **Svetlo** in **Temno**. V temnem svetu se skupaj z oknom pobarvajo tudi
**naslovne vrstice** sistema Windows — sicer bi nad temnim oknom stal svetel pas. Tema se
uporabi, preden se izriše prvo okno, tako da ob zagonu nič ne poblisne belo.

### Ponastavitev po oknih

Vsako okno z nastavitvami ima gumb **Ponastavi**. Ta povrne **polja tega okna** na njihove
privzete vrednosti — nič drugega. Najprej vpraša: *„Povrniti vsa polja v tem oknu na privzete
vrednosti? Seznanjanje s kamero se ohrani.“* Povezava s kamero se **ohrani** (ključ Wi-Fi,
seznanjena kamera, izbrani adapter) in **nič se ne zapiše, dokler ne pritisnete Shrani** —
dnevnik nato zapiše *„Polja povrnjena na privzete vrednosti — še ni shranjeno.“* Ponastavitev,
ki si je niste želeli, lahko še vedno zavržete tako, da okno zaprete brez shranjevanja.

Za glavno okno glej §5; za nihanje in kadriranje sledenja glej §23.

---

LunaBridge je neodvisen projekt, ki ni povezan s podjetjem Insta360 (Arashi Vision Inc.).
„Insta360“ in „Luna“ sta blagovni znamki družbe Arashi Vision Inc., tu uporabljeni zgolj za
identifikacijo. Licenca: Apache-2.0.
