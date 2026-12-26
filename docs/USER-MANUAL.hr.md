# LunaBridge — Korisnički priručnik

[Български](USER-MANUAL.bg.md) | [**Hrvatski**](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Odaberite jedan od šest ugrađenih stilova ili uvezite datoteku .cube. Prilagodite intenzitet efekta (0–100 %) za virtualnu kameru i NDI.

Odaberite stil, isključite usporedbu i kliknite „Apply to virtual camera and NDI”. Za uređivanje kliknite „Disable output and edit”. Stil ostaje aktivan na izlazu do ponovnog pokretanja servisa ako ga prije toga ne isključite. Pomagala za nadzor slike vidljiva su samo u pretpregledu.

Ovaj priručnik pokriva **cijeli put od instalacije do slike koja radi**: uparivanje kamere,
povezivanje s njezinim Wi-Fi-jem, dovođenje slike u OBS/Teams, pomicanje glave, drugu kameru,
automatsko ažuriranje, rješavanje problema i deinstalaciju. Odnosi se na LunaBridge **1.1.5** i novije.

* Verzija za ispis: `User-Manual.pdf` (isporučuje se u ZIP-u pokraj ove datoteke)
* Kratki vodič za instalaciju: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arhitektura i status faze: [`README.md`](../README.md)

---

## 1. Što je LunaBridge

**Insta360 Luna Ultra** šalje svoju sliku uživo kao HEVC stream preko **vlastitog Wi-Fi-ja**
(`192.168.42.1`, TCP `6666`). LunaBridge prima taj stream na **drugom Wi-Fi adapteru**,
dekodira ga na GPU-u i objavljuje kao **virtualnu kameru**.

| Put kamere | Naziv prikazan aplikacijama | namijenjeno za |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, starije Win32 aplikacije |

Oba puta prikazuju istu sliku. Odaberite onaj uređaj koji aplikacija nudi.

Uključena su dva programa:

* **Windows usluga** (`lunabridge-service.exe`) — trajno drži vezu s kamerom. Radi bez prijavljenog
  korisnika i automatski se pokreće pri podizanju sustava.
* **Upravljačko sučelje** (`LunaBridge.Client`) — status, uparivanje, klizači glave, zapisi, ažuriranja.
  Prozor smijete zatvoriti u bilo kojem trenutku — **slika ostaje**, jer usluga nastavlja raditi.

---

## 2. Zahtjevi

| | |
|---|---|
| OS | Windows 10 **2004 ili noviji** (build 19041) ili Windows 11, 64-bitni |
| Disk | ~1 GB slobodno na `C:` (program, ffmpeg, runtime) |
| Prava | **Administrator samo za instalaciju** (usluga + virtualna kamera) |
| Wi-Fi | **dva** Wi-Fi adaptera — vidi napomenu ispod |
| .NET | **nije potreban** — aplikacije isporučuju vlastiti runtime |

> **Važno: jedan Wi-Fi adapter po kameri.** LunaBridge se veže na **jedan** adapter (`--if-guid`,
> s `--if-index` kao rezervom) i trajno održava vezu s pristupnom točkom kamere. Upotrijebite
> **drugi** adapter (USB Wi-Fi stick) i prepustite ga isključivo kameri. Ako kameru uparite preko
> jedinog Wi-Fi adaptera računala, taj adapter gubi internet — Windows istovremeno ne može biti u
> kućnoj/uredskoj mreži i u mreži kamere.
>
> **Vezanje slijedi GUID sučelja adaptera, a ne njegov broj.** Windows dodjeljuje broj
> (`--if-index`) iznova pri svakom pokretanju — nakon ponovnog pokretanja, ponovne instalacije
> upravljačkog programa ili ponovnog priključivanja USB sticka isti adapter može odjednom nositi
> drugi broj i usluga ga više ne pronalazi ("kein Adapter mit ifIndex …", slika ostaje crna). GUID
> se ne mijenja. Instalater stoga u uslugu zapisuje oboje; starija instalacija koja poznaje samo
> `--if-index` sama se nadograđuje pri sljedećem pokretanju.

---

## 3. Instalacija

1. Preuzmite `LunaBridge-<version>-win-x64.zip` sa
   [stranice izdanja](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Raspakirajte u **trajnu** mapu, npr. `C:\Tools\LunaBridge-1.1.5`
   (ne u `Temp` — informacije za deinstalaciju pokazuju tamo).
3. Dvokliknite **`Install.cmd`** i potvrdite **UAC** upit.

Instalater provjerava paket (SHA256), kopira datoteke u `C:\ProgramData\LunaBridge`
(podmape `app`, `client`, `bin`; ondje se nalaze i postavke i zapisi), registrira Windows uslugu
i virtualnu kameru te stvara prečace u izborniku Start i na radnoj površini. Pojavljuje se i unos
u **Aplikacije i značajke**. Ne postoji drugo mjesto: program se u cijelosti izvodi iz
`C:\ProgramData\LunaBridge`, a i prečaci pokazuju tamo.

> **SmartScreen.** Binarne datoteke nisu potpisane (nema certifikata za potpisivanje koda). Windows
> pri prvom pokretanju prijavljuje "nepoznatog izdavača" → **Više informacija → Pokreni svejedno**.
> To je očekivano.

Instalater je dvojezičan (njemački/engleski, prema jeziku prikaza sustava Windows) i može se ponoviti:
**ponovna instalacija iz ZIP-a put je ažuriranja** (vidi §12).

---

## 4. Prvo pokretanje

Redoslijed: **adapter → uparivanje → povezivanje → slika**. Slika se pojavljuje čim je veza uspostavljena.

### 4.1 Odaberite Wi-Fi karticu za kameru

1. Uključite kameru (na bateriju, ne samo na punjenje).
2. Pokrenite **LunaBridge Client** (izbornik Start) → **Postavke…**
3. U bloku **"Wi-Fi adapter za vezu s kamerom"** odaberite **drugi** adapter.
   "Prikaži samo bežične adaptere" skriva LAN/Bluetooth, "Ponovno učitaj" ponovno čita popis.
4. **Spremi**. Redak **Wi-Fi adapter** u glavnom prozoru sada prikazuje odabrani adapter, uključujući
   njegov `ifIndex` — to je mapiranje "ova kamera nalazi se na ovom adapteru".

Na dnu istog prozora **Jezik** mijenja sučelje (njemački/engleski); promjena
stupa na snagu nakon ponovnog otvaranja prozora.

Bez odabrane Wi-Fi kartice ništa nije povezano: statusni redak ostaje na
"(nije odabran Wi-Fi adapter — otvorite postavke)".

### 4.2 Uparivanje kamere (Bluetooth LE)

U **Postavkama**, blok **"Kamera i uparivanje (Bluetooth LE)"**:

| Polje/gumb | Značenje |
|---|---|
| **BLE naziv** | neobavezno. Kamera oglašava samo kraj svog serijskog broja, npr. `9SVKRS`. Ostavite prazno = uzima se najjači uređaj koji nudi uslugu `BE80` i provjerava se prema svojim podacima o uređaju. |
| **SSID kamere** | naziv Wi-Fi mreže kamere, npr. `Luna Ultra 9SVKRS.OSC`. Postavlja se tijekom uparivanja. |
| **Započni uparivanje** | pronalazi kameru preko BLE-a i čita **SSID i Wi-Fi lozinku** iz nje te oboje pohranjuje. |
| **Odustani** | otkazuje uparivanje koje je u tijeku. |
| **Simulacija (bez kamere)** | probno pokretanje bez radija — samo za rješavanje problema. |

**Kamera traži odobrenje na vlastitom zaslonu — potvrdite tamo.** Zapisnik uparivanja tada prikazuje npr.
`Paired: … · S/N … · Wi-Fi "Luna Ultra …OSC" (password read, 12 characters)`. Lozinka se pohranjuje
u postavkama i **ne** zapisuje se u zapisnik.

### 4.3 Povezivanje

1. U glavnom prozoru pritisnite **Poveži** (dogodi se automatski pri pokretanju).
2. Ako Wi-Fi kamere još nije povezan, **usluga se sama povezuje pri pokretanju** (vidi §7) —
   ili pritisnete **Poveži Wi-Fi**.
3. **Upravljački kanal: povezano (pipe '…')** i **Video: radi … fps** potvrđuju rad.
4. Odaberite virtualnu kameru u OBS-u/Teamsu/Chromeu (§1) — slika je tu.

---

## 5. Glavni prozor

Prozor se može urediti na tri načina pod **Sučeljem** u zaglavlju — **Asistent**, **Kokpit**
i **Studio** (sva tri nude iste funkcije; §25 prolazi kroz njih). Pokraj njega prekidač **shema
boja** kruži kroz **Prilagodi Windowsu** / **Svijetlo** / **Tamno** i ponovno iscrtava naslovne trake
sustava Windows zajedno s prozorom.

Ostatak ovog poglavlja opisuje raspored **Kokpit**. Njegov se sadržaj nalazi iza četiri kartice —
kartica **Kamera** sadrži kontrole kamere (status, video, snimanje, praćenje i glavu), kartica
**Slika** postavke slike (§18), kartica **Dijagnostika** stanje slike i
streama, a kartica **Log** zapisnik. Polja usluge i veze nalaze se u zasebnoj sklopivoj grupi
**ispod kartica** (u rasporedu **Asistent** sve je osim tri velika
gumba pod *Više*).

### Raspored Asistent

**Asistent** stavlja tri najčešće radnje sprijeda:

| Gumb | Podnaslov |
|---|---|
| **Pokreni snimanje** (ili **Zaustavi snimanje**, dok traje) | *na karticu kamere* / *radi — zaustavi ovdje* |
| **Sačuvaj posljednje sekunde** | *instant replay iz slike uživo* |
| **Poravnaj glavu** | *centriraj, probudi ili dohvati preset* |

Iznad njih statusni redak prati kameru — `Kamera se provjerava …`, `Kamera <name> je spremna — slika radi s <n> fps.`, `Kamera <name> je povezana — slika još nije stigla.` ili
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Sve ostalo — glava, preseti,
put slike, veza, dijagnostika i zapisnik — sklopljeno je pod proširivačem **Više — glava,
preseti, put slike, veza, dijagnostika**. **Kokpit** je raspored koji opisuje ostatak ovog
poglavlja; **Studio** stavlja upravljanje lijevo, a veliki pretpregled desno.

### Status

| Redak | Značenje |
|---|---|
| **Usluga** | stanje usluge: `Windows usluga radi` / `Windows usluga zaustavljena` / `Windows usluga se pokreće …` / `Windows usluga se zaustavlja …` / `nema Windows usluge (razvojna verzija)` |
| **Upravljački kanal** | veza ovog prozora s uslugom: `povezano (pipe '…')` ili `nije povezano — pokrenite uslugu, zatim kliknite Poveži` |
| **Video** | veličina prstena, brzina kadrova i zapisane sličice aktivnog puta kamere (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Kut glave** | posljednje očitana pozicija glave (`roll 0,0° · pitch 0,0° · yaw 0,0°`); prije prvog "Čitaj kutove" piše `(not in status — query with "Read angles")` |
| **Wi-Fi adapter** | vezani adapter + `ifIndex` — upravo to razlikuje dvije kamere; bez odabira `(nije odabran Wi-Fi adapter — otvorite postavke)` |
| **Kamera** | uparena kamera (naziv/serijski broj) ili `(nije uparen)` |
| **NDI** | stanje NDI izlaza: `aktivno (1 receiver)` / `aktivno (waiting for receivers)` / `off` / `runtime not found` / `nepoznato`. Dok runtime nedostaje, gumb **Preuzmi NDI runtime** pokraj retka otvara službenu stranicu (ndi.video). Pojedinosti: §17. |
| **Hardver** | što **sama kamera** prijavljuje: `baterija 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Prikazuju se samo prijavljene vrijednosti — ako kamera još ništa nije poslala, ondje piše `još nema izvještaja kamere` umjesto 0. Redak postaje **narančast** pri bateriji ispod 15 %, gotovo punoj kartici ili visokoj temperaturi senzora (snimanje je crveno, upozorenje narančasto — ne miješajte ih). Iste vrijednosti pojavljuju se u `GET /api/status` dok je lokalni kontrolni endpoint uključen. Pojedinosti: §20. |
| **Kvaliteta slike** | što usluga **doista** izračunava: `off`, ili npr. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Zastavice se nalaze u registraciji usluge i zna ih samo usluga — aplikacija ih ovdje samo preslikava. Usluga prestara da poznaje to polje prijavljuje `nepoznato (starija usluga)` umjesto nagađanog retka. Pojedinosti: §18. |

### Video

* **Vrati zaslon** — vraća zaslon kamere natrag; live video se pritom pauzira.
* **Vrati video** — vraća live video nakon što je zaslon vraćen kameri.
* Napomena u prozoru: zaslon kamere i live slika međusobno se isključuju u trenutačnoj
  verziji LunaBridge. Je li **oboje istovremeno** moguće, **otvorena je kontrolna točka** ove faze
  projekta (Android aplikacija kamere može oboje; za LunaBridge to još nije izmjereno). Pojedinosti: §9.

### Snimanje i praćenje

| Element | Učinak |
|---|---|
| **Pokreni snimanje** / **Zaustavi snimanje** | snimanje **na kameri** s tamo postavljenim vrijednostima — live slika nastavlja raditi. Redak **Snimanje:** prikazuje `spremno`, `Snimanje u tijeku: <name>, <n> s` (kontrolna lampica crvena) i nakon zaustavljanja `Snimanje spremljeno: <path>` — ta putanja je **na kameri**, ne na računalu. |
| **Pokreni Deep tracking** / **Zaustavi Deep tracking** | kao jedan pritisak na joystick kamere: kamera sama traži motiv i prati ga. Redak **Deep tracking:** prikazuje `off` ili `aktivno <values>`. |

### Live pretpregled u aplikaciji

* **Prikaži pretpregled** prikazuje sliku kamere **unutar prozora** (iste sličice kao u OBS-u, ali
  bez slanja bilo čega van). Pretpregled čita istu memoriju slike kao virtualna kamera,
  zbog čega stream, pretpregled i snimanje rade istovremeno; praćeni pravokutnik crta se povrh
  u crvenoj boji. Bez slike piše `još nema memorije slike od usluge`.

Snimanje, Deep tracking i pretpregled u pojedinostima: §10.

### Usluge i veza (usluga, veza, kvaliteta slike, geometrija)

Ovi gumbi i polja nalaze se u rasporedima **Kokpit** i **Studio** u sklopivoj grupi
**Usluge i veza — usluga, veza, kvaliteta slike, geometrija** ispod kartica; u
**Asistentu** nalaze se pod *Više*. Kartica **Dijagnostika** pokraj njih prikazuje stanje
slike i streama.

| Gumb/polje | Učinak |
|---|---|
| **IP kamere** | zadano `192.168.42.1` — promijenite samo ako kamera odgovara na drugoj adresi. |
| **Poveži** | povezuje ovaj prozor s pokrenutom uslugom (automatski pri pokretanju). |
| **Poveži Wi-Fi** | vraća adapter ove kamere ponovno na Wi-Fi kamere bez otvaranja Windowsovih Wi-Fi postavki (koristi spremljeni Windows profil). Usluga to već pokušava pri pokretanju — gumb je za vezu koja je kasnije prekinuta. |
| **Pokreni uslugu** / **Zaustavi uslugu** | pokreće/zaustavlja Windows uslugu (pokretanje može zahtijevati administratorska prava). Ako već radi, ništa se ne događa. |
| **Ponovno pokreni video** | prva pomoć kad se slika zamrzne. |
| **Zaustavi video** | čisto završava live prijenos — kamera dobiva svoj zaslon natrag. |
| **Kvaliteta slike usluge** | padajući popis gotovih profila (720p kao i prije, 1080p Lanczos, s/bez CAS izoštravanja, s/bez GPU-a, 1440p) plus gumb **Primijeni**. Popis se postavlja prema **stvarnom** stanju usluge: samo kada pipeline *i* veličina slike točno odgovaraju profilu, on je predodabran; inače ništa nije odabrano i redak ispod piše što usluga prijavljuje — pogrešno predodabran profil bio bi tvrdnja o postavci koja ne radi. **Primijeni** traži administratorska prava (UAC), ponovno pokreće uslugu (slika na nekoliko sekundi prekida) i dostupno je samo za **instaliranu** verziju. Pojedinosti: §18. |

**Jedna instanca po kameri.** Usluga se u pravilu automatski izvodi u pozadini.

### Glava kamere

Povucite klizač i pustite — glava se pomiče na tu poziciju. Klizači drže **zatražene**
vrijednosti, a redak s kutovima iznad prikazuje **stvarni** položaj.

| Element | Značenje |
|---|---|
| **Zakret** | −180° … +180°. 0° je naprijed, ±180° natrag. Između otprilike −58° i −120° nalazi se **blokirani sektor** (graničnik); vrijednosti iza njega (do −180°, stražnja lijeva strana) dostupne su izravnim klikom. |
| **Nagib** | −60° … +90°. Ispod −60° glava nailazi na graničnik, zato klizač ondje završava. |
| **Objektiv** | **Širokokutni** ili **Teleobjektiv** — koji je postavljen. Teleobjektiv pomiče **cijeli** zoom raspon: 4,5× … 22,5× umjesto 1× … 15×. Raspon i sidrišne točke klizača slijede taj odabir. Očitanje ostaje u vlastitoj skali objektiva; usluga ga pretvara za kameru (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), inače kamera vrijednost ne prihvaća. |
| **Zoom** | 1× … 15× na širokokutnom objektivu, 4,5× … 22,5× s teleobjektivom. Kamera ima fiksne točke skoka (širokokutni 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); između njih je raspon **neprekinut**. Ista naredba kao traka za zoom u aplikaciji (cmd 9). Objektiv se kreće postupno, a ne skokovito — redak ispod prikazuje vrijednost **očitanu natrag s kamere**, čitanu dok se ne ustali. Vrijednosti izvan raspona kamera **ignorira**, ne ograničava ih — zato klizač ondje završava. |
| **Zoom 1×** (**Zoom 4,5×** s teleobjektivom) | natrag na početak zoom raspona — vrijednost na koju kamera sama pada pri promjeni načina rada. |
| **Čitaj kutove** | čita trenutačni položaj natrag s kamere. |
| **Sredina (0°/0°/0°)** | pomiče glavu u srednji položaj. |
| **Probudi glavu** | budi uspavanu glavu. Uspavana glava **ignorira naredbe za položaj** i prijavljuje besmislice — najprije probudite, zatim čitajte. |
| **Pomicanje glave uživo dok je klizač držan** | glava slijedi dok povlačite (maks. ~20 naredbi/s); bez kvačice pomiče se samo kada pustite. |

Roll (rotacija) na ovom uređaju **nema funkciju**.

### Log

Svaka radnja i svaki odgovor usluge, uključujući Wi-Fi automatizaciju. **Očisti** prazni plohu,
**Automatsko pomicanje** drži najnoviji redak vidljivim.

### Verzija, ažuriranje, zapisi, deinstalacija, pomoć

| Element | Učinak |
|---|---|
| **Verzija** | instalirana verzija (iz datoteke `VERSION` pokraj EXE-a). |
| **Provjeri ažuriranja pri pokretanju** / **Provjeri sada** | traži najnoviju verziju na GitHubu i na zahtjev je instalira (§12). |
| **Pomoć** | otvara kratki vodič unutar aplikacije: šest koraka do slike, pomoć za Wi-Fi, rješavanje problema — plus gumbi za ovaj priručnik kao PDF i za mapu u kojoj se nalazi. Radi bez interneta, dakle i u WLAN-u kamere. |
| **Izvezi zapise (ZIP)…** | prikuplja GUI zapis, postavke, status kamere, podatke o adapteru/mreži i zapise usluge u **jednu ZIP datoteku** — to je privitak za zahtjev za podršku. |
| **Deinstaliraj…** | uklanja uslugu i virtualnu kameru; postavke u `C:\ProgramData\LunaBridge` ostaju sačuvane. |

---

## 6. Druga kamera (vlastiti adapter, vlastita usluga)

Svaka Luna Ultra dobiva **vlastiti Wi-Fi adapter** i **vlastitu uslugu**; obje kamere su
`192.168.42.1`, razlikuje ih samo adapter (`ifIndex`).

1. Uparite drugu kameru s **drugim** adapterom (postavke, §4.1/§4.2).
2. Pokrenite **`Zweite-Kamera.cmd`** iz ZIP-a **kao administrator**.
   Traži samo **indeks adaptera** (zadano `46` = `WLAN 4`) i **SSID druge
   kamere** (Enter = izvedi iz spremljenih Windows profila). Time nastaje usluga
   **`LunaBridge 2`** s virtualnom kamerom `LunaBridge 2 Virtual Camera`.
3. U klijentu prebacujte između kamera na vrhu (**Upravljanje kamerom:**) — redak **Wi-Fi adapter**
   pokazuje koja se kamera nalazi na kojem adapteru.

> Dvije kamere na **jednom** adapteru ne rade: Windows može na jednom adapteru biti samo u jednoj mreži.
> Veza tada puca ili uparivanje ne vodi nikamo.

Iz repozitorija (razvoj) to je
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) s `-IfIndex` i `-WlanSsid`.

---

## 7. Wi-Fi automatizacija i prekinute veze

Usluga drži vezu s kamerom — i kroz ponovna pokretanja računala.

**Pri pokretanju usluge:**

1. Wi-Fi kamere je **već povezan** → nema što raditi, zapisnik to prijavljuje
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. Nije **povezan**, a SSID je poznat (`--wlan-ssid`, postavlja instalater iz
   uparivanja) → povezuje se **spremljeni Windows profil** i usluga čeka vezu
   (zadano do 20 s, `--wlan-timeout-ms`).
3. **Nije** postavljen SSID → usluga ga izvodi iz spremljenih Windows profila. Ako su spremljene **dvije**
   mreže kamere, **ne nagađa** — zapisnik navodi obje i imenuje prekidač:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Za vrijeme rada — automatizacija se ponavlja:**

Povezivanje pri pokretanju samo je prvi pokušaj. **Dok ne stigne slika**, usluga pokušava
ponovno **jednom u minuti** (`--wlan-retry-sec`, zadano `60`; `--no-wlan-retry` to isključuje) — tako
kameru možete uključiti kasnije bez pritiskanja bilo čega. Dok slika radi, usluga
ne pita ništa i ne zapisuje ništa.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Puni naputak nosi samo **prvo** neuspješno pokretanje jednog ciklusa; ponavljanja navode samo
razlog (ovaj se priručnik ne ponavlja svake minute). Čim proradi, u zapisniku se pojavi redak
o povezivanju — slika sada može stići.

**Ako veza kasnije pukne**, gumb **Poveži Wi-Fi** u glavnom prozoru ponovno je uspostavlja —
bez Windowsovih Wi-Fi postavki. Mreža je morala biti **jednom ručno povezana**: Windows
sprema profil pri prvom uparivanju i samo takve profile usluga može povezati.

**Poruke u zapisniku** (one važne — točno kako se prikazuju u prozoru):

| Poruka | Značenje / što učiniti |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | povezivanje je u tijeku. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | sve u redu, nije potrebna nikakva radnja. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | povezivanje je uspjelo. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | kamera nikada nije ručno povezana na ovom adapteru (ili je SSID pogrešno napisan). Navedene mreže moraju pripadati kameri — inače je odabrana pogrešna Wi-Fi kartica. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adapter nedostaje/isključen ili je priključen u drugo računalo. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | kamera isključena, izvan dosega ili njezin AP još nije podignut. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | uparite (§4.2) ili unesite SSID. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows je odbio povezivanje (npr. oštećen profil) — povežite mrežu jednom ručno, zatim pokušajte ponovno. |

**Usluga** prijavljuje istu automatizaciju u vlastitom zapisniku (`C:\ProgramData\LunaBridge\logs`,
s prefiksom `[wlan ]`). Dva od tih redaka važna su za postavljanje jer nastaju pri pokretanju i
**ne** pojavljuju se u prozoru:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Ostali retci usluge: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatizacija **nije zamjena za Windowsove postavke**: koristi postojeće profile, ali ih
ne stvara. Nakon prvog uparivanja Windowsov popis Wi-Fi mreža više vam ne treba.
Isključite je pomoću `--no-wlan`.

---

## 8. Rad bez GUI-a (usluga ručno)

Usluga je obična Windows aplikacija i može se pokrenuti izravno:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Glavni prekidači:

| Prekidač | Značenje |
|---|---|
| `--ip` | adresa kamere, zadano `192.168.42.1` |
| `--if-index` | **Wi-Fi adapter za ovu kameru** — bez njega se dvije kamere ne mogu razlikovati. Samo rezerva: broj se može promijeniti nakon ponovnog pokretanja |
| `--if-guid` | **stabilno vezanje adaptera** — GUID sučelja istog adaptera (`Get-NetAdapter \| fl InterfaceGuid`). Ima prednost pred `--if-index`; ako adapter nedostaje, primjenjuje se indeks |
| `--wlan-ssid` / `--wlan-profile` | poveži mrežu kamere (profil) pri pokretanju |
| `--wlan-timeout-ms` (zadano 20000) / `--no-wlan` | vrijeme čekanja na povezivanje / isključi automatizaciju |
| `--wlan-retry-sec` (zadano 60) / `--no-wlan-retry` | ponavljaj povezivanje za vrijeme rada / bez ponavljanja |
| `--ffmpeg` | putanja do `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtualna kamera |
| `--no-vcam` | samo stream/dekodiranje, bez virtualne kamere (dijagnostika) |
| `--log <file>` | datoteka zapisnika |
| `--no-rewake` | isključi automatizaciju ponovnog buđenja glave (§11) |
| `--no-stall` / `--no-stall-wake` | watchdog zastoja isključen / bez ljestava buđenja (§9) |
| `--stall-rebuild <n>` | nakon n neuspješnih pokušaja ponovno izgradi TCP sesiju (zadano 6 ≈ 30 s, `0` = isključeno) |
| `--seconds <n>` | izađi nakon n sekundi (0 = nastavi raditi) — za testove |

Bez `--service` isti EXE radi kao konzolni proces i ostaje upravljiv preko GUI-a.

---

## 9. Zaslon i slika uživo

* **Vrati zaslon** oslobađa zaslon kamere, **Vrati video** ga preuzima natrag.
* Pri pokretanju slike uživo usluga šalje naredbu **118 `{1:5}`** (razvijanje glave) i **nikada**
  118 `{1:1}` (aplikacijino „sklapanje za album").
* **Ako se glava ipak parkira** (stanje pripravnosti, ravna/siva slika), usluga to sama prepoznaje iz
  dekodiranih sličica (`ParkedFrameDetector`) i ponovno budi glavu — najviše jedan pokušaj svakih 15 s.
  Isključi s `--no-rewake`.
* **Ako se slika zaglavi dok upravljački kanal dalje odgovara** (brojač `frames=` u
  `service.log` prestane rasti, `connected=True`, a kamera potvrđuje svaku naredbu), put slike uživo
  zaglavio se **unutar kamere** — nije prsten, nije virtuaalna kamera, nije Wi-Fi. Usluga
  sama pojačava korake, svakih 5 s po jedan: `cmd 1`, od trećeg pokušaja i ljestve buđenja
  (226/248/118), a od `--stall-rebuild` (zadano: šesti pokušaj, tj. nakon otprilike 30 s)
  **TCP sesija se prekida i ponovno uspostavlja**. Samo nova sesija ponovno uspostavlja kamerin
  put slike uživo (mjereno 2026-12-01: šestominutno zaglavljenje završilo je čim je nova sesija bila
  uspostavljena). Svaki se korak bilježi kao redak `[stall]` (§14); isključi s `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* Kamera se osim toga sama parkira prema vlastitom mjeraču **Auto Power Off** kada nijedna sesija ne
  radi — na uređaju to postavi na *Never* ako glava mora ostati izvučena.
* **Otvorena točka provjere:** je li istovremeno moguć zaslon kamere i slika uživo.
  Utvrđeno je da aplikacija kamere za Android može oboje odjednom; za LunaBridge to nije
  izmjereno. Napomena u klijentu to formulira kao **svojstvo uređaja** („Kamerin vlastiti zaslon
  i live video na uređaju se međusobno isključuju — tako je kamera napravljena, a i
  službena aplikacija ponaša se jednako.") — za sada je potkrijepljen samo nalaz za
  **LunaBridge**; tvrdnja o samom uređaju ostaje otvorena dok se ne izmjeri.

---

## 10. Snimanje, Deep tracking i pretpregled uživo

Ove tri kontrole upravljaju **kamerom**, a ne računalom. Idu preko usluge (§5, „upravljački
kanal") — kamerina vlastita aplikacija **nije** potrebna. Kod dvije kamere uvijek se odnose na onu
odabranu na vrhu: odaberi kameru, pritisni **Poveži**, zatim koristi gumbe.

### Snimanje

| Element | Učinak |
|---|---|
| **Pokreni snimanje** | pokreće snimanje **na kameri**; slika uživo nastavlja s radom |
| **Zaustavi snimanje** | završava ga i prijavljuje naziv datoteke; datoteka ostaje na kameri |
| **Snimanje:** | statusni redak sa žaruljicom: `spremno` (žaruljica siva), `Snimanje u tijeku: <name>, <n> s` (žaruljica **crvena**), nakon zaustavljanja `Snimanje spremljeno: <path>` (žaruljica siva) |

* **Snimanje se izvodi na kameri, s tamo postavljenim vrijednostima** (rezolucija, broj
  sličica u sekundi, format). LunaBridge šalje samo „start"/„stop" — u aplikaciji **nema** postavki
  snimanja. Ako želiš 4K ili drugi broj sličica u sekundi, postavi to na kameri.
* **Slika uživo i snimanje ne isključuju se međusobno** (mjereno 2026-12-04: nepromijenjenih ~30 fps
  tijekom snimanja, sesija ostaje aktivna). Slika koja ide u OBS nastavlja teći.
* **Datoteka je na memorijskoj kartici kamere, a ne na računalu.** Prikazani put je
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — namjerno ne postoji u datotečnom sustavu Windowsa.
  Da je dobiješ: poveži kameru preko USB-a ili koristi kamerinu vlastitu aplikaciju.
* **Naziv datoteke stiže kao zasebna poruka**, otprilike tri sekunde **nakon** naredbe za
  zaustavljanje — ne kao njezin odgovor. Kratkotrajno prazan redak nije pogreška.
* Ako snimanje ne radi, zaustavljanje prijavljuje `Snimanje ne radi (…)`; naredba tada ne
  čini ništa.

### Deep tracking

| Element | Učinak |
|---|---|
| **Pokreni Deep tracking** | kao **jedan pritisak na joystick kamere**: kamera sama traži motiv i prati ga |
| **Zaustavi Deep tracking** | zaustavlja praćenje |
| **Deep tracking:** | `off` ili `aktivno <values>` s vrijednostima koje prijavljuje kamera (`x=0.43 y=0.32 w=0.11 h=0.25`, sve 0…1, relativno na sliku) |

* **Prepoznavanje, a ne ručni odabir.** Kamera pronalazi motiv prepoznavanjem objekata/lica.
  Ručno crtanje okvira (odabir cilja) nešto je drugo i ovdje se ne koristi.
* **Nakon zaustavljanja kamera nastavlja prepoznavati** i prijavljuje okvir — ali **više ne prati
  motiv**. Statusni se redak vraća na `off`. Shvaćanje da „okvir stiže" znači „praćenje radi"
  pogrešno tumači zaustavljeno praćenje.
* Neposredno nakon povezivanja pokretanje može doći **prerano**; kamera ga odbija s razlogom
  (`Praćenje ne djeluje (…)`). Jednostavno pritisni ponovno.
* Praćeni se okvir crta kao **crveni okvir** u pretpregledu uživo (u nastavku) — samo dok praćenje
  radi.

### Pretpregled uživo u aplikaciji

* **Prikaži pretpregled** prikazuje sliku kamere **unutar prozora** (visine oko 230 px) — za provjeru
  kadra, fokusa i praćenja bez prebacivanja na OBS.
* Pretpregled čita **istu memoriju slike koju puni virtuaalna kamera**; ne šalje **nikakav drugi
  zahtjev za videom** kameri (kamera bi drugi zahtjev odbacila). Zato stream, pretpregled
  i snimanje rade istovremeno.
* Ako piše `još nema memorije slike od usluge`, slika još nije izgrađena — pretpregled i
  stream stižu zajedno. Slika se samo prikazuje, **ne** sprema se i ne šalje se nigdje; ono što
  OBS/Teams primaju isti je niz sličica.
* Retci zapisa usluge ostaju **njemački** čak i u engleskoj aplikaciji (`service.log`), npr.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Život s glavom

* Uspavana glava: najprije pritisni **Probudi glavu**, zatim **Čitaj kutove** — **pročitana
  vrijednost** je dokaz, a ne odgovor na naredbu.
* Nakon duljeg mirovanja kamera se sama parkira; usluga je budi pri sljedećoj slici (§9).
* Položaji se navode u stupnjevima; dostižni su zakret −180…+180° (blokirani sektor −58…−120°),
  nagib −60…+90°, rotacija bez funkcije.

---

## 12. Ažuriranje

* **Automatski:** „Provjeri ažuriranja pri pokretanju" (zadano) provjerava stranicu izdanja na GitHubu. Ako
  postoji novija verzija, preuzima se, provjerava se njezin **SHA256 kontrolni zbroj**, arhiva se raspakirava i
  instalater se pokreće s UAC-om. LunaBridge se prethodno zaustavlja i nakon toga ponovno pokreće. Postavke u
  `C:\ProgramData\LunaBridge` ostaju sačuvane.
* **Ručno:** preuzmi novi ZIP, raspakiraj, pokreni `Install.cmd` — instalater prepoznaje postojeću
  instalaciju i zadržava povezivanje adaptera (`--if-guid`, uz `--if-index` kao rezervu) i Wi-Fi
  cilj (`--wlan-ssid`). Ako postojeća instalacija poznaje samo `--if-index`, instalater iz njega izvodi
  GUID dok adapter još odgovara pod tim brojem.
  Bajt-identične datoteke ne diraju se, zato ažuriranje preko pokrenute instalacije funkcionira.
* **Neispravan kontrolni zbroj** → **ništa** se ne instalira (zaštita od neispravnih preuzimanja). Ponovno preuzmi
  ZIP sa stranice izdanja.

---

## 13. Deinstalacija

* **Deinstaliraj…** u klijentu (uklanja uslugu i virtuaalnu kameru) **ili**
* **`Uninstall.cmd`** iz raspakirane arhive **kao administrator** **ili**
* **Aplikacije i značajke** → *LunaBridge*.

Postavke, zapisi i spremljeno uparivanje s kamerom nalaze se u `C:\ProgramData\LunaBridge` i namjerno se
zadržavaju — za potpuno uklanjanje tu mapu obriši ručno.

---

## 14. Zapisi, dijagnostika, podrška

**`Diagnose.cmd`** (u arhivi) prikuplja izvještaj o statusu računala (verzija Windowsa, usluge,
adapteri, virtualna kamera) i zapisuje ga uz skriptu. **Izvezi zapise (ZIP)…** u klijentu
dodatno prikuplja zapis sučelja, postavke, status kamere i zapise usluge.

Za zahtjev za podršku priloži **jedan** izvezeni ZIP i navedi:

1. koji korak ne uspijeva (instalacija / uparivanje / Wi-Fi / slika / virtualna kamera),
2. koja verzija kamere (serijski broj) i koji adapter (redak `Wi-Fi adapter`),
3. poruku zapisa **doslovno** — za probleme s Wi-Fi-jem redak iz §7 (usluga bilježi na njemačkom).

---

## 15. Rješavanje problema

| Simptom | Vjerojatni uzrok | Rješenje |
|---|---|---|
| `Control channel: not connected` | usluga ne radi | **Pokreni uslugu** (administrator), zatim **Poveži**. |
| Nema slike u OBS-u/Teamsu | odabran pogrešan uređaj ili je usluga zaustavljena | provjeri popis uređaja (§1), **Ponovno pokreni video**. |
| Slika ostaje crna, glava sklopljena | kamera u stanju pripravnosti | **Probudi glavu**, postavi `Auto Power Off` na *Never*. |
| Uparivanje ne pronalazi ništa | kamera isključena / BLE zauzet / pogrešan naziv | uključi kameru, obriši BLE naziv, **Započni uparivanje** ponovno. |
| Uparivanje uspije, ali nema slike | mreža kamere nije povezana | pritisni **Poveži Wi-Fi**, provjeri retke zapisa u §7. |
| Wi-Fi se prekida nakon stanja pripravnosti | ušteda energije adaptera | Upravitelj uređajima → **Upravljanje napajanjem**: odznači „Dopusti računalu da isključi ovaj uređaj". |
| Internet nestane dok kamera radi | kamera na jedinom Wi-Fi adapteru | koristi **drugi adapter** (§2). |
| Druga kamera ne daje sliku | isti adapter, isti prsten | vlastiti adapter + vlastita usluga (§6). |
| Virtuaalna kamera nestala nakon ažuriranja | filtar nije registriran | ponovno pokreni `Install.cmd` (administrator). |
| Slika iskošena, višestruko udvostručena, siva (OBS/Teams/Zoom) | stream kamere i prsten imali su različite veličine — filtar je napravljen za fiksni 1280×720 | **Instaliraj ažuriranje** (§12): od 1.1.7 usluga skalira stream na veličinu prstena (razvučeno do 1.1.8 — vidi sljedeći redak). Ako se prsten ni tada ne poklapa, filtar prikazuje **crno** umjesto pomaknute slike, a `service.log` navodi obje veličine („WARNUNG: Ring liefert …") — izvezi zapise (§14). |
| Slika se zaglavi, upravljački kanal odgovara, `frames=` u `service.log` prestane rasti | kamera ne dostavlja video u ovoj sesiji — njezin put slike uživo je zaglavljen (nije problem s Wi-Fi-jem, prstenom ni filtrom) | Od **1.1.8** usluga čeka oko 30 s i sama ponovno uspostavlja TCP sesiju (§9); prije toga **Ponovno pokreni video** ili ponovno pokreni uslugu. Trag: retci `[stall]` u zapisu (§14). |
| Slika razvučena po širini ili stisnuta po visini (pogrešan omjer stranica u OBS-u/Teamsu/Zoomu) | kamera ne streama 16:9 (npr. 4:3 ili uspravno), dok su prsten i filtar fiksirani na 1280×720. Do **1.1.8** ffmpeg je stream snažno **razvlačio** na 1280×720 | **Instaliraj 1.1.10** (§12): usluga skalira uz očuvanje omjera stranica i ostatak dopunjuje **crnim trakama** — slika je tada ispravna, s crnim sa strane (ili gore/dolje). Trag: `[stat ] Hinweis: Kamera streamt WxH …` u `service.log` (§14). |
| Ništa nije jasno | — | **Izvezi zapise (ZIP)…** i §14. |

---

## 16. Datoteke u paketu

| Datoteka | Namjena |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalacija / deinstalacija (administrator) |
| `Install-LunaBridge.ps1` | instalater koji poziva `Install.cmd` |
| `Zweite-Kamera.cmd` | stvara drugu uslugu za drugu kameru |
| `install-lunabridge2.ps1` | skripta u pozadini toga (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | izvještaj o statusu računala |
| `Set-LunaBridgeQuality.ps1` | mijenja kvalitetu slike usluge (zastavice + ponovno pokretanje); također ono što poziva gumb **Primijeni** u aplikaciji (§18) |
| `VERSION` | verzija paketa (prikazuje je i klijent) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | ovaj priručnik kao PDF |
| `README-INSTALL.md` / `.en.md` | kratki vodič za instalaciju |
| `THIRD-PARTY.md` / `.en.md` | licence uključenih komponenti trećih strana |
| `payload\` | programi, ffmpeg, virtualna kamera; `payload\client\help\` sadrži PDF-ove koje otvara gumb Pomoć |
| `payload\checksums.sha256` | kontrolni zbrojevi svih datoteka paketa (instalater provjerava prema njima) |

## 17. NDI izlaz (OBS, vMix, DistroAV)

Svaka usluga dodatno najavljuje svoju sliku na mreži kao **NDI izvor** — bez dodatnog
softvera, bez drugog streama s kamere. Izvor se zove

    IME_RACUNALA (LunaBridge)        kamera 1
    IME_RACUNALA (LunaBridge 2)      kamera 2

Naziv ispred zagrada je naziv Windows računala; dolazi iz NDI runtimea, a ne iz
LunaBridgea. Upravo taj niz odabireš u OBS-u (DistroAV/NDI) ili vMixu.

**Trošak:** nikakav, sve dok nitko ne gleda. Bez priključenog prijamnika usluga ne
kopira nijednu sličicu i ništa ne šalje; tek kad se prijamnik poveže, prsten se čita. Promatraj
redak **NDI:** u glavnom prozoru:

| Prikaz | Značenje |
|---|---|
| `aktivno (1 receiver)` | prijamnik je priključen, sličice teku |
| `aktivno (waiting for receivers)` | izvor je najavljen, nitko ne gleda |
| `off` | NDI izlaz isključen (`--no-ndi`) |
| `runtime not found` | NDI runtime nedostaje na ovom računalu (besplatno na ndi.video) |
| `nepoznato` | usluga je starija od ove funkcije |

**Preduvjet:** besplatni NDI runtime (NDI 5 ili 6, „NDI Runtime" s ndi.video) na računalu koje
izvodi uslugu. Bez njega LunaBridge nastavlja raditi nepromijenjeno — samo NDI redak prijavljuje
`runtime not found`. Dok je to slučaj, glavni prozor pokazuje gumb **Preuzmi NDI runtime**
pokraj NDI retka; on otvara službenu stranicu za preuzimanje (ndi.video). NDI Tools sadrže runtime
i besplatni su. NDI prijamnici moraju tražiti na uobičajenoj LAN/WLAN mreži — ne unutar
vlastite izolirane AP podmreže kamere `192.168.42.0/24`.

**Isključivanje ili preimenovanje** — kao i naziv virtuaalne kamere, postavka u vrijeme instalacije:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # bez NDI izvora
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # drugi naziv izvora
```

Bez argumenata NDI je **uključen** i nosi naziv virtuaalne kamere (`--vcam-name`), tj.
`LunaBridge` ili `LunaBridge 2`. Postavka se nalazi u registraciji usluge; kasnija promjena
znači ponovno pokretanje instalacijske skripte kao administrator.

**Dvije kamere, dva izvora:** kamera 1 i kamera 2 rade kao odvojene usluge s odvojenim prstenovima
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — zato se u OBS-u pojavljuju dva neovisna NDI uređaja,
od kojih se svaki može zasebno snimati.

## 18. Kvaliteta slike (skaliranje, GPU, izoštravanje)

Kamera šalje **720p preko Wi-Fi-ja**. Usluga dekodira HEVC i stavlja NV12 sličice u dijeljeni
prsten iz kojeg čitaju virtuaalna kamera, pretpregled i NDI. *Kako* to čini, postavka je usluge:
zadano je točno onakvo ponašanje kakvo si imao, a na zahtjev skalira s Lanczos,
dekodira na GPU-u i izoštrava prilagodljivo kontrastu.

| Prekidač | Vrijednosti | Zadano |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staro ponašanje) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | najavljena veličina (prsten, virtuaalna kamera, NDI) | `1280` / `720` |

**Montaža odozgo i zrcaljenje (`--flip`, `--mirror`).** `--flip on` zakreće sliku za 180° — za
kamere koje vise naopako s nosača ili dizalice. To je stvarno zakretanje, a ne zrcaljenje osi:
usluga računa `hflip,vflip`. `--mirror on` zrcali vodoravno (`hflip`), za teleprompter i
zrcalne postavke. Oboje se nalazi **prije** dijeljenog prstena, pa se računa jednom i tada je
istodobno ispravno za virtuaalnu kameru, NDI i pretpregled — a ne tri puta.

U aplikaciji se dva prekidača nalaze pod **Usluge i veza → Geometrija slike** („Zakreni 180° (montaža odozgo)" i
„Zrcali vodoravno"), a gumb **Primijeni geometriju** odmah ispod njih. Kao i skaliranje i
izoštravanje, pripadaju registraciji usluge, ali imaju vlastiti gumb: **Primijeni
geometriju** zapisuje **samo** `--flip`/`--mirror` i ponovno pokreće uslugu (UAC) — veličina, skaliranje i
izoštravanje ostaju kako jesu, jer skripta preuzima prekidače koji nisu zadani iz
postojeće registracije. Gumb **Primijeni** u bloku kvalitete iznad zapisuje geometriju zajedno
s odabranim profilom. Oba gumba ponovno pokreću uslugu i trebaju administratorska prava. Dokle god je
geometrija pokrenute usluge nepoznata, prekidači su zaključani — bolje ih ostaviti na miru
nego slučajno poništiti postojeće zakretanje.

**Zakret i nagib slijede zakretanje.** Kod zakrenute slike aplikacija automatski obrće smjer klizača i preseta,
pa „lijevo" doista ide lijevo. Kod zrcaljene slike obrnuta je vodoravna os;
kod 180° obje osi. To obuhvaća klizače, tipke sa strelicama i presete — spremljeni
preset uvijek vozi na isto mjesto u slici, neovisno o tome koja geometrija radi.

**Praktična napomena o `--hwdec cuda`:** kod hardverskog dekodiranja dekodirane se sličice kopiraju natrag iz
VRAM-a u sistemski RAM (`hwdownload`) prije nego stignu do dijeljenog prstena `LunaBridgeFrames` i NDI-ja. Na
slabom iGPU-u, dvije kamere koje rade s `--hwdec` znače da to vraćanje čitanja ide dvaput preko iste PCIe sabirnice — za
720p30 čisto CPU dekodiranje (`off`) može dati manje opterećenje sabirnice i stabilniji broj sličica od `--hwdec`.

**Promjena u aplikaciji:** *Usluge i veza → Kvaliteta slike usluge* → odaberi profil → **Primijeni**.
Popis je postavljen na **stvarno** stanje (vidi §5): ako se i pipeline *i* veličina ne poklapaju ni s
jednim profilom, ništa nije predodabrano i redak ispod navodi što usluga doista prijavljuje. **Primijeni** treba administratorska
prava (UAC) i ponovno pokreće uslugu — slika se na nekoliko sekundi prekida. **Nakon toga pretpregled,
virtuaalna kamera i NDI sami preuzimaju novu veličinu slike** — aplikaciju nije potrebno
ponovno pokretati; pretpregled se sam izgrađuje na novu veličinu. Unos kamere u
Teamsu/OBS-u ostaje; virtuaalna kamera se **ne** stvara ponovno, jer bi njezino ponovno stvaranje ostavilo
dvostruke unose.

**Promjena u terminalu** (ista skripta koju poziva gumb):

```powershell
# 1080p, Lanczos, GPU dekodiranje
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU Lanczos + CAS izoštravanje
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# pogledaj, ne mijenjaj ništa
.\Set-LunaBridgeQuality.ps1 -DryRun

# natrag na zadano (720p, bez filtera)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# bez ponovnog pokretanja (nove zastavice primjenjuju se pri sljedećem pokretanju usluge)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Skripta treba **administratorska prava** (zapisuje u registraciju usluge). Mijenja samo
zastavice kvalitete; naziv kamere, Wi-Fi adapter, NDI naziv i sve ostalo u registraciji ostaje
kako je bilo. Bilježi u `C:\ProgramData\LunaBridge\quality.log`.

**Pri instalaciji ili ažuriranju** `Install-LunaBridge.ps1` prihvaća iste postavke (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). Ažuriranje
**bez** tih prekidača zadržava ono što je usluga već imala — postavka preživljava ažuriranja,
a deinstalacija je uklanja zajedno s uslugom.

**Dvije iskrene napomene.** Skaliranje ne izmišlja detalje: izvor ostaje 720p, a dobitak je *jedan* dobar
korak skaliranja s Lanczos umjesto drugog, jeftinog unutar Teamsa ili OBS-a, plus CAS izoštravanje
protiv mekoće koju ostavlja Wi-Fi kompresija. 1440p/2160p čine sliku većom, ne
boljom. A zastavice se **moraju** poklapati s veličinom slike prstena — zato virtuaalna kamera čita
veličinu iz zaglavlja prstena i najavljuje točno ono što usluga proizvodi; veličina promijenjena
ručno bez ponovnog pokretanja usluge ne daje sliku.

**Dvije kamere:** postavka pripada *po jednoj* usluzi. Za kameru 2 odaberi uslugu `LunaBridge2`
(`-ServiceName LunaBridge2`) ili prebaci kameru na popisu kamera u aplikaciji — popis tada
prikazuje vrijednosti te kamere.

---

## 19. Preseti, Stream Deck/Companion i tally

### Preseti (fiksne pozicije kamere)

Šest slotova po kameri. Svaki je slot gumb u traci iznad osi: **lijevi klik dohvaća**,
**desni klik** otvara izbornik (dohvati, spremi/prepiši, preimenuj, očisti). Gumb **Spremi poziciju**
sprema trenutni položaj na odabrani slot.

Preset pamti **zakret, nagib, korak zooma i objektiv** (širokokutni ili tele). Objektiv se vozi prvi,
jer teleobjektiv pomiče cijeli zoom raspon — „6×" sa širokokutnog objektiva nakon toga je drugačija
veličina slike. Korak zooma primjenjuje se samo kad se uklapa u raspon najavljenog objektiva;
inače zoom ostaje kako jest, a potez je i dalje točan.

**Ono što se sprema jest mjerenje.** Pri spremanju aplikacija očitava kut natrag s kamere
umjesto da uzme položaj klizača: klizač je zadnja *naredba*, a uspavana ju glava nikad
nije izvršila. Nakon ručnog pomicanja na gimbalu nijedan preset više ne odgovara stvarnom kutu —
tada samo nestaje isticanje slota umjesto da nastavi svijetliti.

Preseti pripadaju **kameri**, a ne popisu: spremaju se pod nazivom pipea usluge.
Dvije kamere stoga imaju odvojene skupove, a preimenovanje kamere u sučelju ne gubi ih. Nalaze se
u `settings.json` uz ostale postavke.

| Tipka | Učinak |
|---|---|
| `Ctrl+1` … `Ctrl+6` | dohvati preset 1–6 (i numerička tipkovnica) |
| `Ctrl+R` | pokreni/zaustavi snimanje |

Prečaci rade sve dok glavni prozor ima fokus — bez obzira na to koje je polje odabrano.

### Lokalni kontrolni endpoint (Stream Deck, Companion)

Mala HTTP usluga na **`127.0.0.1`**, **isključena** prema zadanim postavkama. Uključi je u **Postavkama**
(„Lokalni kontrolni endpoint", zadani port **17823**). Sluša isključivo na loopbacku, pa nije
dostupna izvana; program koji otvara port čini to samo na izričit zahtjev.

| Poziv | Učinak |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | dohvati preset |
| `POST /api/recording/start` | pokreni snimanje |
| `POST /api/recording/stop` | zaustavi snimanje |
| `POST /api/recording/toggle` | uključi/isključi snimanje |
| `POST /api/tracking/toggle` | uključi/isključi Deep tracking |
| `POST /api/patrol/start` | pokreni patrolu (krajnje točke i brzina iz postavki) |
| `POST /api/patrol/stop` | završi patrolu (ne pauza — daljinski upravljač nema gumb za nastavak) |
| `POST /api/patrol/toggle` | uključi/isključi patrolu |
| `POST /api/replay/save` | spremi međuspremnik instant replaya |
| `GET /api/status` | stanje kao JSON |

Odgovori su JSON — i pogreške, pa se `curl | jq` ne guši na HTML stranici. Nepoznat put daje
`404`, pogrešan glagol `405` (`GET /api/recording/start` ne mijenja ništa), preset izvan 1–6
`400`. Status dolazi iz istog anketiranja koje prikazuje prozor; naredbe ga ažuriraju odmah, pa
upit odmah nakon `POST`-a ne prijavljuje stanje od prije. Polja koja usluga ne poznaje
**izostavljaju se** iz JSON-a umjesto da prijave `0` — „nepoznato" i „0 %" različite su
tvrdnje.

```powershell
# pogledaj
curl.exe -s http://127.0.0.1:17823/api/status | jq

# dohvati preset 3, uključi/isključi snimanje
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrola uključena i ponovno isključena
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

U **Bitfocus Companionu** dovoljan je gumb *Generic HTTP* s `POST` na
`http://127.0.0.1:17823/api/preset/3`; statusno polje čita `GET /api/status` i prikazuje
npr. `Recording` ili `Tally`. **Napomena:** `/api/replay/save` zapisuje međuspremljene sekunde kao isječak na
disku — za to **usluga** mora raditi s `--replay-seconds <seconds>`. Bez međuspremnika poziv
iskreno odgovara `409` s razlogom (`der Dienst läuft ohne Instant-Replay-Puffer`) umjesto da
prijavi uspjeh; zapisani put nalazi se u `Detail`. Vidi poglavlje 24.

### Prikaz snimanja i tally

Na slici pretpregleda aplikacija prikazuje što javljaju kamera i NDI prijemnik:

| Oznaka | Značenje |
|---|---|
| crveni okvir + `REC` | kamera snima |
| zeleni okvir + `PROGRAM` | NDI prijemnik ima sliku na programu (u eteru) (OBS DistroAV, vMix, TriCaster) |
| narančasti okvir + `PREVIEW` | NDI prijemnik prikazuje je u pretpregledu |

Tally dolazi iz `NDIlib_send_get_tally` u NDI pošiljatelju usluge i pojavljuje se i u
`GET /api/status` (polje `Tally`). Ako NDI runtime nedostaje ili usluga ne govori ništa o
tallyju, aplikacija ne prikazuje **nijedan** okvir: zeleni okvir bio bi ovdje tvrdnja, a „nitko
ne snima" i „ne znam" nisu ista stvar.

---

## 20. Telemetrija hardvera kamere (baterija, SD kartica, temperatura)

Redak **Hardver:** u statusnoj traci prikazuje ono što kamera javlja o sebi — a ne ono što
LunaBridge pretpostavlja:

| Očitanje | Izvor unutar kamere |
|---|---|
| `baterija 99 %` | notifikacija 8195/8196 (`BatteryInfo.level`); bez polja skale vrijednost je već postotak |
| `na napajanju` | `power_type = ADAPTER_` u istoj poruci — to je rad na napajanju |
| `baterija 31 °C` | `BatteryInfo.temperature`, ako ga kamera šalje |
| `SD slobodno 100 GB od 128 GB` | odgovor na `cmd 166` (`GetStorageResp`) ili notifikacija 8198 |
| `nema SD kartice`, `SD kartica puna`, `SD kartica neformatirana`, … | `card_state` iz istog odgovora |
| `može snimati 1:30` | notifikacija 8225 (`StorageEncRemainInfo.record_time`, polje 1) |
| `kamera 38 °C` | notifikacija 8214 (`TempState.value`), s `vruće!` na `HIGH`/`HIGH_SHUTDOWN` |

**Što se namjerno ne prikazuje.** Ako kamera još nije javila, redak glasi
`još nema izvještaja kamere` — a ne 0. Razlika je važna: prijavljenih 0 % baterije znači „pred
gašenjem", a nedostajuće izvješće znači „ne znam". Prikaz koji brka to dvoje prekinuo bi
snimanje koje još traje. Iz istog razloga `GET /api/status` **izostavlja** nepoznata polja
posve, umjesto da ih šalje kao 0 ili zamjenu null.

**Boja.** Redak postaje **narančast** kad baterija padne ispod 15 %, kad je slobodno manje od 5 %
kartice, kad stanje kartice ne dopušta snimanje ili kad temperatura javlja `HIGH`. Narančasto je
upozorenje; samo snimanje je **crveno** (vidi §19). Kontrolna skripta može čitati iste vrijednosti iz
`/api/status` (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Zašto se razina kartice anketira.** Baterija dolazi sama od sebe (8195); razina kartice ne —
notifikacija 8198 aktivira se samo pri promjeni (kartica unutra/vani, formatiranje), a datoteka
tijekom snimanja neprestano raste. Usluga stoga pita `cmd 166` svakih 30 sekundi dok je veza
aktivna, pa vrijednost nije starija od pola minute.

**Stanje provjere.** Brojevi polja i vrijednosti enuma potječu iz APK dumpa; dekoder je vezan na
bajt-precizan snimak stvarne poruke o bateriji i pokriven jediničnim testovima
(`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Usporedba **prikazanih** vrijednosti s kamerom
koja radi (baterija, kartica, temperatura) još je neobavljena — do tada: redak prikazuje samo ono
što je javljeno, ali je li kamera doista poslala svaku vrijednost, nije izmjereno.

## 21. Vezanje Wi-Fi mreže kamere na točno jedan adapter

Pod **Wi-Fi adapter** u postavkama nalazi se gumb **Poveži profil samo s ovim adapterom**. On
zapisuje Windows Wi-Fi profil kamere na odabrani adapter i **uklanja ga sa svakog drugog
bežičnog adaptera** — korak koji biste inače ručno upisivali u Windows popis Wi-Fi mreža: tražili
SSID, upisivali lozinku i nadali se da ugrađena kartica neće prva pronaći kameru.

**Zašto je čišćenje pravi smisao.** Profil spremljen bez `interface=` nudi se na **svakom**
bežičnom adapteru. Windows tada daje prednost pristupnoj točki kamere (192.168.42.x) pred kućnom
mrežom čim je u dosegu — internetska veza pada usred snimanja bez vidljiva razloga. Na računalu s
tri bežična adaptera (ugrađeni, dva USB) profil kamere tako završi na sva tri, iako pripada na
jedan. To je uobičajen slučaj nakon zamjene.

**Odakle dolaze SSID i lozinka.** Iz **uparivanja** (§4). Bez njega gumb ne zapisuje nikakav
profil i to i kaže. LAN adapter ne može nositi Wi-Fi profil; ako se takav nađe na popisu, gumb
odbija, umjesto da proizvede netsh pogrešku koja izgleda kao stvarni problem.

**Čitanje zapisnika.** Svaki redak nosi vrstu i ishod:

| Vrsta | znači |
|---|---|
| `Preflight` | provjereno ili očišćeno **prije** zapisivanja (uključuje zamjenu starog profila) |
| `OtherAdapter` | profil uklonjen s drugog adaptera (ili: ondje nije bio prisutan) |
| `Import` | profil zapisan na odabrani adapter — za sve korisnike, da se usluga može povezati |
| `Verify` | popisi profila **pročitani natrag** — samo ovaj redak odlučuje |

Razlog za posljednji redak: `netsh wlan add profile` javlja „uspješno" čak i kad iz toga nije
proizašlo ništa upotrebljivo, a njegov izlazni kod je nepouzdan. `Import/Ok` stoga nije dokaz.
Gotovo znači `Verify/Ok` na ciljanom adapteru **i** `Verify/Ok` na svakom drugom.

**Zamjena profila — i što gumb u glavnom prozoru čini drukčije.** Gumb u postavkama zamjenjuje
postojeći profil; Wi-Fi kamere koja radi nakratko pada. Obrazloženje: lozinka s kamere je
mjerodavna, profil iz ranijeg uparivanja nosi stari ključ i ne uspijeva s „ne može se povezati"
dok sve izgleda podešeno. Gumb **Poveži Wi-Fi** u glavnom prozoru radi drukčije: stvara
**nedostajući** profil (isti slijed, pa se zatim ponovno povezuje), ali **postojeći** ostavlja na
miru — tako se veza koja radi ne ruši jednim klikom. Nešto postavlja samo kad je adapter onaj
**vezan u postavkama**: tek tada SSID, adapter i GUID adaptera dokazivo pripadaju zajedno. Za
drugu kameru samo usluga zna njezin adapter — ondje se ništa ne zapisuje, umjesto da se profil
prve kamere stavi na pogrešan adapter.

**Popis za odabir prikazuje samo kartice koje mogu nositi profil.** Virtualni `LAN-Verbindung*`
adapteri koje Windows stavlja uz svaku Wi-Fi karticu (Wi-Fi Direct) prijavljuju se kao bežični,
ali nisu na popisu: profil na takvom adapteru nikad se ne koristi. Ono što ostaje na popisu je
važno — ugrađena kartica i USB dongleovi.

**Što gumb ne čini.** Ne instalira nikakav upravljački program, ne preimenuje nijedan adapter i
ne dira BLE uparivanje. **Usluga** preuzima odabrani adapter tek kad **spremite** postavke (veže
se preko `--if-guid`, vidi §8).

**Stanje provjere.** Slijed je testiran protiv simuliranog `netsh`
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): redoslijed, čišćenje ostalih adaptera,
zamjena i koraci provjere. Izmjereno na stvarnom postavu (2026-12-05, tri bežična adaptera): nakon
vezanja kamera 1 (`WLAN 3`) nosi točno `Luna Ultra XXXXXX.OSC`, kamera 2 (`WLAN 4`) točno
`Luna Ultra 9SVKRS.OSC`, a internetska kartica (`WLAN 2`) ne nosi **nijedan** Luna profil; obje
usluge nakon toga javljaju `connected=True` pri 30 fps. Ono što ostaje neizmjereno jest slučaj
„zamijeni karticu i veži odmah" — ondje je dokazan **redoslijed**, ali ne i ponašanje Windowsa pri
uvozu na **tek priključeni** USB adapter.

## 22. Prijenos snimki s memorijske kartice kamere

Gumb **Snimke…** u zaglavlju glavnog prozora (pokraj **Postavke**) otvara preglednik isječaka:
videozapise koji se nalaze na kartici **unutar kamere** — pogledajte ih i povucite ih na računalo
bez vađenja kartice.

| Stupac | Izvor |
|---|---|
| `Datoteka` | `GET_FILE_LIST` (cmd 13) — **jedan** redak po snimci, iako se na kartici nalaze dvije datoteke (vidi dolje) |
| `Snimljeno` | `GET_FILEINFO_LIST` (cmd 38); ako kamera ostane nijema, uzeto iz **naziva datoteke** kamere — označeno `(from the file name)` |
| `Trajanje` | samo cmd 38 — inače `–`, nikad se ne pogađa |
| `Veličina` | odgovor zaglavlja datotečne usluge kamere, popunjava se nakon što se popis prikaže |

**Popis dolazi preko usluge; preuzimanje ide izravno na kameru.** Kamera dopušta točno **jednog**
kontrolnog klijenta: kad bi se preglednik povezao drugi put, kamera bi prekinula pokrenutu live
sesiju (izmjereno 2026-12-06 — slika je umrla). Popis stoga dohvaća **usluga** u vlastitoj sesiji
(cmd 13/38 preko upravljačkog kanala); samo datoteke idu izravno na kameru, preko njezine HTTP
datotečne usluge (`192.168.42.1`). Ta usluga podržava i bajt-raspone (Range).

**Dvije datoteke, jedna snimka.** Uz svaku snimku kamera sprema `VID_*.mp4` i njezinu
niskorezolucijsku kopiju `LRV_*.lrv` (materijal pretpregleda telefonske aplikacije) — isti
vremenski žig na objema. Preglednik ih spaja u **jedan** redak; stvarna datoteka `VID_*.mp4` je
ono što se prikazuje i preuzima.

**Zašto veličina zahtijeva zaobilazni put.** Na `HEAD` se odgovara s `405 Not Allowed`
(nginx 1.24.0) — upit za veličinu samo iz zaglavlja ondje ne postoji. Zato se šalje zahtjev za
**jedan** bajt (`Range: bytes=0-0`); kamera odgovara `206 Partial Content` s
`Content-Range: bytes 0-0/<total size>`. Tijelo se nikad ne čita — preko žice prelaze samo
zaglavlja. Veličine se dohvaćaju **nakon** što je popis prikazan (po šest odjednom), pa kamera
koja ne javlja trajanje ne blokira popis; bez odgovora veličina ostaje `nepoznato`.

**Preuzimanje.** Odaberite ciljnu mapu (zadano: korisnikova mapa Videozapisi), zatim **Preuzmi sve…** ili
**Preuzmi odabrano…**. Bez odabira, **Preuzmi odabrano…** preuzima sve. Datoteke se spremaju
**jedna za drugom** — kamera bi trebala nastaviti strujati dok se piše:

- Datoteka se najprije zapisuje u `<target>.part` i preimenuje tek nakon posljednjeg bajta. Prekid (kamera
  je nestala) zato ostavlja očito **nedovršen** `.part` i nikad polovičan MP4 koji izgleda dovršeno.
  **Odustani** čini upravo to — `.part` ostaje kao dokaz.
- Zauzetom nazivu dodaje se ` (1)`: preuzimanje nikad ne prepisuje postojeću snimku.
- Svaka se datoteka javlja zasebno, nikad kao skupina: datoteka koja ne uspije usred popisa ne prolazi kao
  uspjeh. Na kraju redak glasi `x of y saved to <folder>` plus broj neuspjeha.

**Na kartici se ništa ne mijenja.** Nema brisanja, nema preimenovanja i nema prepisivanja — samo čitanje i
preuzimanje.

**Stanje provjere.** Izmjereno na stvarnoj kameri (2026-12-06, kamera 1, stvarna kartica s 39 snimki):
`cmd 13` vraća 78 unosa (`VID_*.mp4` + `LRV_*.lrv` po snimci), `cmd 38` ostaje nijem — pa datum
dolazi iz naziva datoteka, a **trajanje** ostaje otvoreno. Preuzimanje istim putem obavljeno je uživo:
**53.4 MB**, bajt-precizno veličina koju je kamera najavila u `Content-Range`.
Pokriveno jediničnim testovima (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: grupiranje, izgradnja naziva, kolizija naziva, `.part` tijek) i
preklopnicima `LunaBridge.Probe` `--filelist`, `--filesize`, `--download`.

**Što namjerno još nedostaje.** **Minijature** iz ekstenzijskog cjevovoda **nisu** implementirane —
popis prikazuje naziv, datum, trajanje i veličinu, bez pojedinačne sličice. I dokle god kamera
ne odgovara na cmd 38, stupac `Trajanje` ostaje prazan; to je svojstvo kamere, a ne propust.

---

## 23. Patrola i pomak praćenja

Dva dijela za sliku koja pripadaju zajedno: kamera bi se trebala **kretati sama** (zakretati amo-tamo
između dviju pozicija) — a dok prati osobu, ta osoba ne bi smjela sjediti **točno u sredini**,
nego pravilno komponirana u kadru. Oboje se nalazi na kartici **Kamera** glavnog prozora (pod
*Više* u rasporedu Asistent).

### Patrola („glatka patrola")

Dvije spremljene pozicije, amo-tamo između njih — polako i ravnomjerno, bez skokova. Krajnje točke
su **preset slotovi**: odaberite *od* i *do* (1–6), uz `speed` u stupnjevima u sekundi i
`dwell per end` u sekundama. **Pokreni patrolu** počinje, **Zaustavi patrolu** je završava.

| Polje | Raspon | Zadano |
|---|---|---|
| Brzina | 0.5 … 60 °/s (ispod toga miruje, iznad toga je skok) | 6 |
| Zadržavanje na krajevima | 0 … 3600 s | 3 |

**Zašto ne trza.** Patrola pokreće **virtualnu palicu** kamere (`cmd 226 MOVE` s
`VirtualRC` teretom, otpuštenu praznim `VirtualRC`) umjesto da niže ciljne kutove. Nizanje
ciljeva pokreće novi ramp-in/ramp-out za svaki pojedini korak i izgleda kao koračni motor;
pritisak palice je naredba **brzine**, a glava putuje glatko dok se ne otpusti. Brzina izmjene
izmjerena je na uređaju (2026-12-07): palica 10 → **0.68 °/s**, palica 30 → **2.05 °/s**, palica 60 →
**4.13 °/s**, tj. linearno pri **0.0688 °/s po jedinici palice**. Ako kamera odbije naredbu vožnje,
zapisnik to i kaže (`Patrola: kamera je odbila naredbu vožnje (<reason>) — patrola radi, ali ne glatko.`) umjesto da se pretvara da je patrola glatka.

**Zadržavanje umjesto sukoba.** Svaki ručni pomak glave — **sredina**, dohvaćanje preseta, povlačenje
klizača osi — **zaustavlja** patrolu, umjesto da se dva mjesta reguliraju jedno protiv drugoga. Isto
se događa čim se uključi **Deep tracking**: glava je tada potrebna. U oba slučaja statusni redak
kaže *zašto* je zaustavljena („ručni pomak", „praćenje radi"). Jedan klik na **Zaustavi patrolu** nastavlja
na istom mjestu, drugi je završava zauvijek.

**Što ne radi.** Dok patrola radi, krajnje točke, brzina i zadržavanje su **zaključani** (mijenjanje
ih usred rada savilo bi kontrolnu petlju na pola puta). *Od* i *do* ne smiju biti isto mjesto, a prazan
slot se prijavljuje, umjesto da se u njega tiho vozi. Patrola pripada **kameri** — njezina postavka
živi u `settings.json` pod nazivom kanala usluge, a promjena kanala je preuzima (i zaustavlja
pokrenutu patrolu).

### Pomak praćenja (kadriranje tijekom deep trackinga)

Deep tracking sam centrira praćenu osobu. No za pravilo trećina osoba bi trebala stajati **pokraj**
sredine. Potvrdni okvir **Zadrži osobu na ovom mjestu** to uključuje, klizači `X` (desno/lijevo) i
`Y` (gore/dolje) postavljaju mjesto, a **Fiksne pozicije** nude istih devet mjesta kao
Insta360 aplikacija.

**Mjesto se postavlja jednom; kamera ga zatim sama drži.** Promjena šalje `cmd 244 SET_PRESET_COMPOSITION`
**jednom** — naredba nosi **točku** na kojoj bi trebalo sjediti središte osobe (udio kadra, vidi
dolje) zajedno s **marker** geometrijom aplikacije (`0.0591 × 0.1051`); od tada slijeđenje obavlja vlastita
kontrolna petlja kamere. U računalu više nema zatvorene petlje: ranija verzija slala je
male kutne korake na otkucaj od 250 ms, a ti su otkucaji za kameru čitali kao novi početak njezina vlastitog
regulatora i činili sliku trzajućom. Kamera nikad ne javlja kadriranje natrag (nema
poruke `8318`), pa sučelje samo prati okvir praćenja `0x85` kako bi vidjelo je li mjesto doista
sjelo.

**Pomak je u udjelima kadra, ne u stupnjevima.** `X = 0.15` znači „udesno za 0.15 širine
kadra" — i to ostaje ista kompozicija bilo da ste na širokokutnom objektivu ili na 22× tele; u
stupnjevima bi ista vrijednost bila posve drukčija slika pri zumiranju. Klizači idu ±0.45 (pri 0.45
osoba sjedi gotovo na rubu) i zadano su 0. **Fiksne pozicije** postavlja klizače na jedno od devet
mjesta; zatim se šalje kroz posve isti izračun kao slobodno fino podešavanje.

| Fiksna pozicija | x | y |
|---|---|---|
| Lijevo | 0.267 | 0.447 |
| Sredina | 0.470 | 0.447 |
| Desno | 0.674 | 0.447 |
| Gore lijevo | 0.267 | 0.224 |
| Gore | 0.470 | 0.224 |
| Gore desno | 0.674 | 0.224 |
| Dolje lijevo | 0.267 | 0.671 |
| Dolje | 0.470 | 0.671 |
| Dolje desno | 0.674 | 0.671 |

(x udesno, y prema dolje; to su devet mrežnih točaka aplikacije kao udjeli kadra.)

**Statusni redak** ispod bloka kaže gdje mjesto stoji:

| Redak | Značenje |
|---|---|
| `Pomak isključen.` | potvrdni okvir nije označen. |
| `Nema pomaka — kamera sama centrira.` | uključeno, ali X i Y su 0. |
| `Čeka Deep Tracking (okvir mora biti prikazan).` | uključeno, ali još nema okvira praćenja. |
| `Mjesto se postavlja …` | naredba je na putu. |
| `Drži <spot> — kamera je ponovno kadrirala (<n>× postavljeno).` | okvir praćenja pomaknuo se na mjesto. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | poslano, ali se okvir još nije pomaknuo. |
| `Kamera nije potvrdila mjesto — novi pokušaj uskoro (ne tempom petlje, da slika ostane mirna).` | neuspjelo postavljanje ponavlja se s rastućim stankama (0.6 s, zatim do 4 s), ne na otkucaj petlje. |

**Izmjereno na uređaju (2026-12-07).** S ciljem na `x 0.267 / y 0.447` okvir subjekta pomaknuo
se s `0.400 / 0.191` na `0.149 / 0.111` i smirio se sa središtem na `0.295 / 0.454` — traženo
mjesto, unutar stotinke kadra. Gornji redak (`y 0.223`) prikvačen je na rub kadra kad je
okvir osobe visok: marker ga ne može dosegnuti i kamera ga prikiva na vrh — to je
ponašanje same kamere, a ne greška u klijentu, i to je ono što prikazuje i aplikacija. Budući da
kamera nikad ne javlja kadriranje natrag (nema `8318`), „prihvaćeno" nije „zadržano", zato
sučelje samo prati okvir praćenja i piše „ponovno je kadrirala" ili „još nije vidljivo ponovno
kadrirala".
A lijevi rub nije mjesto: naredba želi **središnju** točku — slanje veličine osobe
umjesto markera čini da naredba izgleda kao da ne čini ništa.

### Preko lokalnog kontrolnog endpointa

`POST /api/patrol/start`, `/api/patrol/stop` i `/api/patrol/toggle` uključuju patrolu (§19). U
`GET /api/status` njihovo se stanje pojavljuje kao polja **`Patrol`** („Pendelt Slot 1 ↔ Slot 3 …", izostaje
kad je patrola isključena) i **`TrackingOffset`** („X +0.15 / Y 0", izostaje bez pomaka koji radi) —
tako kontrolna soba može razlikovati „isključeno" od „usluga ne poznaje to polje".

### Stanje provjere

Oboje je pokriveno **jediničnim testovima** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): ravnomjernost i mjerenje vremena patrole, okretanje i zadržavanje, prisilna
stanka te izračun mjesta pomaka i prijelazi stanja.

**Izmjereno na uređaju (2026-12-07).** Izmjena palice patrole linearna je pri **0.0688 °/s po
jedinici palice** (palica 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), a pomak je izmjeren prema stvarnoj
osobi: s ciljem na `x 0.267 / y 0.447` okvir se smirio sa središtem na `0.295 / 0.454`.
Ono što ostaje otvoreno jest da su to pojedinačna mjerenja — vrijedi li isto za svako kadriranje i
svaku osobu, sljedeći je mjerni korak, a ne dovršen rezultat.

---

## 24. Instant replay na računalu

Posljednje sekunde kamere nalaze se u memoriji usluge i mogu se jednim pritiskom gumba zapisati na
disk kao isječak — bez diranja kamere i bez prekidanja snimanja.

### Uključivanje

Međuspremnik je **zadano isključen** (troši memoriju; kome ne treba, ne bi trebao za njega plaćati).
Usluga ga uključuje dvama preklopnicima:

| Preklopnik | Značenje |
|---|---|
| `--replay-seconds <n>` | duljina prozora u sekundama; `0` (zadano) znači **isključeno** |
| `--replay-dir <folder>` | ciljna mapa; zadano je `Clips` pokraj izvršne datoteke usluge |

Pohranjuju se **kodirani** podaci slike (HEVC), a ne dekodirane sličice: 30 sekundi je nekoliko
megabajta umjesto nekoliko gigabajta. Spremanje samo prepakira, **ne kodira ponovno** — isječak
je bit za bit ono što je kamera dostavila.

### Spremanje

Tri načina za istu stvar:

* Gumb **Spremi replay** u bloku *Snimanje* aplikacije (vidljiv čim usluga radi
  s međuspremnikom; bez međuspremnika blok se uopće ne prikazuje).
* Prečac **`Ctrl+Shift+R`** (`Ctrl+R` sam još uvijek uključuje/isključuje snimanje).
* `POST /api/replay/save` preko lokalnog kontrolnog endpointa (§19) — npr. sa Stream Decka ili iz Companionа.

Isječak uvijek počinje od **ključnog kadra**, pa je dekodirljiv od svoje prve sličice. Naziv datoteke
nosi trenutak spremanja (`Replay_2026-12-06_11-04-33.mp4`) — a to ljudi i misle pod „upravo
sad". Međuspremnik se spremanjem **ne** prazni: dva replaja jedan za drugim normalan su potez, drugi
ne smije ostati prazan.

Ispod gumba aplikacija prikazuje koliko je trenutačno u međuspremniku (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), putanju zadnjeg zapisanog isječka — ili razlog zašto je zadnji pokušaj neuspio (npr.
„međuspremnik je prazan", odmah nakon pokretanja).

### Stanje provjere

Međuspremnik i remux pokriveni su **jediničnim testovima** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
prozor i gornja granica bajtova, rez na ključnom kadru, kraći zahtjev te isječak bez ključnog kadra (tada
se označava kao takav). Jedan test pokreće remux **sa stvarnim ffmpegom** nad testnom datotekom i ispituje
datoteku natrag (ffprobe javlja HEVC 1280×720, puni tijek dekodiranja završava).

**Nijedan replay još nije pokrenut prema stvarnoj kameri** — to je sljedeći mjerni korak.

---

## 25. Sučelje, svijet boja i reset

### Tri rasporeda

Klijent se može presložiti pod **Sučelje** u zaglavlju — **Asistent**, **Kokpit** i
**Studio**. Sva tri pozivaju **iste funkcije**; razlikuje se samo raspored, a odabir se
pamti.

| Raspored | Što prikazuje |
|---|---|
| **Asistent** | tri najčešće radnje stoje sprijeda — **Pokreni snimanje** (podnaslov *na karticu kamere*, ili **Zaustavi snimanje**, *radi — zaustavi ovdje*), **Sačuvaj posljednje sekunde** (*instant replay iz slike uživo*) i **Poravnaj glavu** (*centriraj, probudi ili dohvati preset*). Statusni redak prati kameru (`Kamera se provjerava …`, `Kamera <name> je spremna — slika radi s <n> fps.`, `Kamera <name> je povezana — slika još nije stigla.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Sve ostalo nalazi se pod raširivim odjeljkom **Više — glava, preseti, put slike, veza, dijagnostika**. |
| **Kokpit** | puna ploča — sadržaj iza kartica **Kamera**, **Slika**, **Dijagnostika** i **Log**. To je raspored opisan u §5. |
| **Studio** | upravljanje lijevo, veliki live pretpregled desno. |

### Svijet boja

Prekidač **svijeta boja** nalazi se u zaglavlju (opis alata `Promijeni shemu boja (trenutačno: …)`) i
kruži kroz **Prilagodi Windowsu**, **Svijetlo** i **Tamno**. U tamnom svijetu Windows
**naslovne trake** bojaju se zajedno s prozorom — inače bi svijetla pruga stajala iznad tamnog
prozora. Tema se primjenjuje prije nego što se prvi prozor iscrta, pa ništa ne bljesne bijelo pri
pokretanju.

### Reset po prozoru

Svaki prozor postavki ima gumb **Vrati na zadano**. On vraća **polja toga prozora** na njihove
zadane vrijednosti — ništa drugo. Najprije pita: *„Vratiti sva polja u ovom prozoru na zadane
vrijednosti? Uparivanje s kamerom ostaje."* Veza s kamerom se **zadržava** (Wi-Fi ključ, uparena
kamera, odabrani adapter), a **ništa se ne zapisuje dok ne pritisnete Spremi** — zapisnik tada
glasi *„Polja vraćena na zadane vrijednosti — još nije spremljeno."* Reset koji niste željeli još
uvijek možete odbaciti zatvaranjem prozora bez spremanja.

Za glavni prozor vidi §5; za patrolu i kadriranje praćenja vidi §23.

---

LunaBridge je neovisni projekt i nije povezan s Insta360 (Arashi Vision Inc.).
„Insta360" i „Luna" zaštitni su znakovi tvrtke Arashi Vision Inc. i ovdje se koriste samo radi
identifikacije. Licencija: Apache-2.0.
