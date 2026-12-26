# LunaBridge

[Български](README.bg.md) | [**Hrvatski**](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Odaberite jedan od šest ugrađenih stilova ili uvezite datoteku .cube. Prilagodite intenzitet efekta (0–100 %) za virtualnu kameru i NDI.

**Vaša Insta360 Luna Ultra kao obična Windows kamera — preko Wi-Fi mreže, bez capture kartice, bez HDMI-a, bez
telefona u lancu.** Slika *i* upravljanje istovremeno na računalu, u softveru koji već
koristite: gimbal, zoom s odabirom objektiva, ekspozicija, balans bijele, snimanje, deep tracking, live pretpregled.

> Neovisni projekt. Nije povezan s tvrtkom Insta360, niti je od nje odobren ili podržan
> (Arashi Vision Inc.). „Insta360" i „Luna" zaštitni su znakovi tvrtke Arashi Vision Inc.,
> ovdje navedeni isključivo radi identifikacije. Ne koristi se nikakav Insta360 SDK.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge na Windowsu" width="640">
</p>

## Što vam pruža

**Vaša kamera u svakoj aplikaciji koju već koristite.** Live slika izlazi kao virtualna kamera
(Media Foundation i DirectShow) i kao NDI izvor — Teams, Zoom, OBS, aplikacija Kamera u Windowsu,
Chrome/Edge, vMix. Bez capture kartice, bez HDMI-a, bez telefona.

**Potpuna kontrola s radnog stola.** Gimbal (pan/tilt), traka za zoom s odabirom objektiva (širokokutni 1–15×, tele
4.5–22.5×), tele prozor, ekspozicija i balans bijele, pokretanje/zaustavljanje snimanja i deep tracking — iz
klijenta, a ne iz telefonske aplikacije kamere.

**Fiksni položaji na jedan pritisak.** Šest preseta po kameri (pan, tilt, korak zooma i objektiv u jednom) na
`Ctrl+1` … `Ctrl+6`, plus lokalna HTTP krajnja točka koju mogu pokretati Stream Deck ili Bitfocus Companion.

**Snimanje se odvija na kameri, a ne na računalu.** Pokretanje i zaustavljanje iz klijenta; datoteka završava na
vlastitoj kartici kamere s ondje postavljenim postavkama, a live slika nastavlja teći
(izmjereno: nepromijenjenih ~30 fps).

**Posljednje sekunde nisu izgubljene.** **Spremi replay** (`Ctrl+Shift+R`) zapisuje posljednje sekunde iz
memorije na disk — bez dodirivanja kamere i bez prekidanja snimanja.

**Praćenje koje možete provjeriti — i točka koju kamera sama drži.** Pokretanje/zaustavljanje ponaša se kao pritisak
na gumb joysticka, a pretpregled u aplikaciji crta okvir praćenja crvenom bojom. Tijekom deep trackinga
praćena osoba postavlja se na jedan od **devet fiksnih položaja** aplikacije Insta360 — ili na bilo koju točku
koju odredite **u udjelima kadra** (`±0.45`) — i **kamera ih ondje drži vlastitom regulacijskom
petljom**. **Patrola** glatko se kreće između dvaju spremljenih položaja; ručni zahvat ili uključivanje praćenja
je zaustavlja, isti gumb je nastavlja.

**Baterija, kartica i temperatura na prvi pogled.** Statusna linija prikazuje ono što je kamera doista
prijavila — napunjenost, mrežno napajanje, slobodan prostor, preostalo vrijeme snimanja, temperaturu senzora — ili „nema
izvješća od kamere" umjesto izmišljenih 0 %, i postaje narančasta ispod 15 % baterije, na gotovo punoj
kartici ili vrućem senzoru.

**Isječci s kartice bez njezina vađenja.** Preglednik isječaka (**Snimke…**) navodi videozapise na
memorijskoj kartici kamere — datum, trajanje, veličinu — i preuzima ih preko vlastite Wi-Fi datotečne
usluge kamere. Ništa na kartici ne dira se: bez brisanja, bez prepisivanja.

**Oštrija slika tamo gdje vi odlučite.** Lanczos povećanje rezolucije, GPU dekodiranje, izoštravanje i uklanjanje šuma
uključuju se kao profil po kameri (Usluge i veza → Kvaliteta slike). Kamera šalje 720p preko
Wi-Fi mreže; skalirati to jednom, kvalitetno, prije nego što ga aplikacija vidi, izgleda bolje i troši manje CPU-a.

**Tri rasporeda — po jedan za svaki posao.** *Asistent* stavlja tri stvari koje zapravo radite u prvi
plan (snimanje, spremanje posljednjih sekundi, usmjeravanje glave) i sve ostalo sklapa pod *Više*; *Kokpit* je
puna ploča s karticama za kameru, sliku, dijagnostiku i log; *Studio* drži upravljanje lijevo
i veliki pretpregled desno. **Svijet boja** (Prilagodi Windowsu, Svijetlo, Tamno) pamti se, uključujući tamne
naslovne trake.

**Radi bez nadzora.** Usluga se pri pokretanju pridružuje spremljenoj Wi-Fi mreži kamere i ponavlja pridruživanje jednom
u minuti dok ne stigne slika; ako se kadrovi zaglave minutama, ponovno gradi sesiju, a parkirana
glava automatski se budi.

**Dvije kamere, dva adaptera, dva izvora.** Svaka Luna Ultra dobiva vlastiti Wi-Fi adapter i vlastitu
uslugu — dvije virtualne kamere i dva NDI izvora, snimljena neovisno. Dva kuta bez
preklopnika i bez drugog računala.

**Besplatno i otvoreno.** Apache-2.0, bez Insta360 SDK-a, bez računa, bez telemetrije. Windows 10 2004+ ili
Windows 11, 64-bitni, **bez instalacije .NET-a** — paket nosi vlastiti runtime. **Pomoć** u aplikaciji
radi bez interneta (naposljetku ste na Wi-Fi mreži kamere), a **Izvezi zapise (ZIP)** prikuplja
sve što je potrebno za zahtjev za podršku u jednu datoteku.

## Zašto je vrijedno podrške

Luna Ultra izvrsna je kamera koja inače razgovara samo s telefonskom aplikacijom tvrtke Insta360 — ovaj projekt
daje je računalu. Sve je ovdje izmjereno na stvarnom hardveru umjesto nagađanja: stream je
razložen, naredbe su ispitane na kameri, a brojke u ovom README-u su ono što je
vraćeno (vidi [Status](#status)). To je projekt jedne osobe, nema proizvođača iza njega i ostaje
namjerno neovisan.

Ako vam uštedi capture karticu, drugu osobu za glavom ili uništen snimak, možete nešto
vratiti:

- **[Kupi mi kavu](https://buymeacoffee.com/captrauti)** — veza na početnu stranicu ovog repozitorija.
- **Označi zvjezdicom i reci drugima.** Za ovakav alat zvjezdica je oglašavanje.
- **Prijavi što se kvari i kako radi tvoja oprema.** ZIP s zapisima i opis bolji su od nagađanja — izvješća
  s drugog hardvera jedini su način da brojke ovdje ostanu iskrene.

Sve tehničko — instalacija, protokol, arhitektura, mjerenja — nalazi se ispod.


## Preuzimanje i instalacija

Windows 10 2004+ ili Windows 11, 64-bitni. **Nije potrebna instalacija .NET-a** — paket
nosi vlastiti runtime.

1. Preuzmite `LunaBridge-<version>-win-x64.zip` s
   [najnovijeg izdanja](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Raspakirajte ga u trajnu mapu i pokrenite **`Install.cmd`** (jedan UAC upit).
3. Pridružite se Wi-Fi pristupnoj točki kamere (`Luna Ultra … OSC`) i pokrenite **LunaBridge Client** — ili pritisnite
   **Poveži Wi-Fi** u klijentu. Ako je kamera već spremljeni Wi-Fi profil, usluga
   pridružuje joj se sama čim se pokrene i rezultat zapisuje u zapisnik.

> **Važno: jedna Wi-Fi veza po kameri.** LunaBridge veže se na **jedan** Wi-Fi adapter
> (`--if-index`) i trajno održava vezu s pristupnom točkom kamere. Za to koristite
> **drugi** adapter (USB Wi-Fi stick) i prepustite ga samo kameri. Tko
> upari kameru preko jedinog Wi-Fi adaptera računala, gubi internet tog adaptera: Windows
> ne može istovremeno biti u vašoj kućnoj/poslovnoj mreži i mreži kamere na istom
> adapteru. Vidi [Dvije kamere, dva adaptera](#two-cameras-two-adapters).

Odaberite kameru u svojoj aplikaciji:

| Potrošač | Uređaj |
| --- | --- |
| Teams, aplikacija Kamera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, starije Win32 aplikacije | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` za kameru 2 (NDI; potreban je besplatni NDI runtime, vidi [NDI izlaz](#ndi-output)) |

U klijentu: **Izvezi zapise (ZIP)** prikuplja GUI zapisnik, postavke, status obiju
kamere, podatke o adapteru/mreži i zapisnike usluge u jednu datoteku za zahtjeve za podršku.
**Provjeri ažuriranja pri pokretanju** (plus *Provjeri sada*) dohvaća nova izdanja s GitHuba, a
**Deinstaliraj** ponovno uklanja uslugu i virtualnu kameru. Opcija
**Pomicanje glave uživo dok je klizač držan** čini da gimbal slijedi klizač izravno —
bez nje glava se pomiče samo kad pustite.

**Dobro je znati:** usluga se pri pokretanju sama pridružuje spremljenom Wi-Fi profilu kamere i ponavlja
pridruživanje jednom u minuti dok ne stigne slika — pa kamera može biti uključena davno nakon računala.
**Poveži Wi-Fi** u klijentu čini isto na zahtjev, a **Pomoć** otvara vodič u šest koraka unutar
aplikacije; radi na Wi-Fi mreži kamere, gdje nema interneta.

Binarni zapisi nisu potpisani, pa će SmartScreen upozoriti jednom — očekivano.
Upute korak po korak, dijagnostika i deinstalacija: [vodič za instalaciju (engleski)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Potpuni priručnik za uporabu (od instalacije do deinstalacije, svaki prozor i poruka):
[**Korisnički priručnik (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
oba se isporučuju u arhivi izdanja i pokraj klijenta u `help\`.

Ponovno sastavljanje arhive izdanja sami:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dvije kamere, dva adaptera

Svaka Luna Ultra dobiva **vlastiti Wi-Fi adapter** i **vlastitu uslugu**. Obje kamere odgovaraju na
`192.168.42.1` — jedino što ih razlikuje jest adapter (`ifIndex`) na koji je usluga
vezana.

1. Pridružite prvu kameru s prvim adapterom, pokrenite `Install.cmd` (kamera 1 → virtualna kamera
   `LunaBridge Virtual Camera`).
2. Pridružite drugu kameru s drugim adapterom, zatim pokrenite
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **s povišenim pravima**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. U klijentu LunaBridge odaberite kameru na vrhu: redak **Wi-Fi adapter** prikazuje na kojoj
   mreži *ta* kamera sjedi (`WLAN 4 (ifIndex 46)`) tako da se dvije kamere ne mogu zamijeniti.

Ako dvije kamere dijele jedan adapter, uparivanje ne uspijeva ili video veza pada — svaka kamera treba
vlastitu vezu.

## NDI izlaz

Svaka usluga također najavljuje svoju sliku kao **NDI izvor** na mreži — bez dodatnog softvera, bez
drugog streama s kamere:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Prefiks naziva stroja dolazi iz NDI runtimea, a ne iz LunaBridgea. Zahtijeva besplatni NDI
runtime (NDI 5 ili 6, s ndi.video) na stroju koji pokreće uslugu; bez njega usluga radi
nepromijenjeno a klijentov redak **NDI:** prikazuje `runtime not found` — gumb **Preuzmi NDI runtime**
pokraj tog retka otvara službenu stranicu. Bez priključenog prijemnika
usluga ne kopira ni jedan kadar i ne šalje ništa — ring se čita tek kad se prijemnik poveže.
`--no-ndi` isključuje izlaz, `--ndi-name` ga preimenuje (instalater: `-NoNdi`, `-NdiName`). Pojedinosti:
priručnik, odjeljak 17. NDI prijemnici moraju tražiti na uobičajenom LAN-u/WLAN-u — ne unutar kamerine vlastite
izolirane podmreže pristupne točke `192.168.42.0/24`.

## Kvaliteta slike (povećanje rezolucije, GPU dekodiranje, izoštravanje)

Dizajn, mjerenja i što je izostavljeno: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera šalje 720p preko Wi-Fi mreže; usluga dekodira HEVC i zapisuje NV12 kadrove u dijeljeni
ring koji čitaju virtualna kamera i NDI. **Kako** se to događa postavka je usluge, a ne
fiksni put kroz kod:

| Prekidač usluge | Vrijednosti | Zadano |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staro ponašanje) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | objavljena geometrija (ring, virtualna kamera, NDI) | `1280` / `720` |

**Praktična napomena o `--hwdec cuda`:** uz hardversko dekodiranje dekodirani kadrovi kopiraju se natrag iz
VRAM-a u sistemski RAM (`hwdownload`) prije nego stignu do dijeljenog ringa `LunaBridgeFrames` i NDI-ja. Na
slaboj iGPU, dvije kamere koje rade s `--hwdec` znače da se to čitanje natrag izvodi dvaput preko iste PCIe sabirnice — za
720p30, čisto CPU dekodiranje (`off`) može dati manje opterećenje sabirnice i stabilniju brzinu kadrova od `--hwdec`.

Sve se događa unutar ffmpeg potomka (lanac `-vf` i hwaccel opcije). Bez nove
nativne ovisnosti, bez GPU memorije u ringu: ffmpeg i dalje zapisuje točno jedan NV12 kadar
ciljne veličine u `pipe:1`.

**Zadane vrijednosti reproduciraju staro ponašanje bajt po bajt.** Jedinični test uspoređuje potpunu
listu argumenata `VideoPipelineOptions.Default` s prethodno tvrdo kodiranom, pa „ništa
odabrano" ne može neprimjetno promijeniti sliku.

### Što donosi (izmjereno na razvojnom stroju, HEVC 720p → 1080p, CPU vrijeme po kadru)

| Put | CPU/kadar |
|---|---|
| passthrough 720p (bez skaliranja) | ~1.2 ms |
| CPU `scale` bilinearno *(stari put)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| NVDEC dekodiranje + `scale_cuda` | 0.53 ms |
| softversko dekodiranje + CPU lanczos | 8.5 ms |

Dvije iskrene napomene. Povećanje rezolucije ne izmišlja pojedinosti — izvor ostaje 720p, a dobitak je *jedan* dobar
korak skaliranja s Lanczosom umjesto drugog, jeftinog unutar Teamsa ili OBS-a, plus CAS izoštravanje
protiv mekoće koju Wi-Fi kompresija ostavlja. A 1440p/2160p izlaz čini sliku
većom, ne boljom.

### Uključivanje

* **U klijentu:** *Usluge i veza → Kvaliteta slike usluge*, odaberite profil, **Primijeni**. Gumb
  poziva `Set-LunaBridgeQuality.ps1`, koji prepisuje samo zastavice kvalitete u
  registraciji usluge (`sc.exe config`) i ponovno pokreće uslugu. Registracija virtualne kamere
  nikada se ne dira — ponovno stvaranje ostavilo bi dvostruke unose u Teamsu i Zoomu. Kartica statusa
  prikazuje pod **Kvaliteta slike:** ono što usluga prijavljuje; usluga prestara da poznaje to polje
  ne prijavljuje ništa i aplikacija to kaže umjesto da nagađa.
* **U terminalu:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` uklanja sve zastavice, `-DryRun` samo ispisuje, `-NoRestart` zapisuje bez ponovnog pokretanja.
* **Pri instalaciji ili ažuriranju:** `Install-LunaBridge.ps1` prihvaća iste prekidače (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); 
  ažuriranje bez njih zadržava ono što je usluga već imala.

Windows traži prava (UAC) za promjenu profila, jer registracija usluge živi u
`HKLM\SYSTEM\CurrentControlSet\Services`. Profil se nalazi ondje također, pa preživljava ažuriranja i
nestaje zajedno s uslugom pri deinstalaciji.

### Zašto virtualna kamera prati promjene

`--width/--height` nekoć je bio zamka: ring i DirectShow filtar bili su tvrdo kodirani na 1280x720, pa je
veći ring značio da se svaki kadar čita kao pomaknuti isječak (dijagonalne stepenice, duhovi slike, kroma
u luma ravnini = sivo). I DirectShow filtar i Media Foundation izvor sada preuzimaju
geometriju iz **zaglavlja ringa** i najavljuju točno ono što usluga proizvodi, s povratkom
na 1280x720 dok nijedan ring ne radi.

## Zašto je to moguće

Kamera govori vlastiti Bluetooth i Wi-Fi protokol. Ono što ovaj projekt gradi jest
**Windows strana**: pozadinska usluga koja posjeduje vezu s kamerom i uređaj virtualne
kamere koji je konzumira.

## Arhitektura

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

* **Upravljačka usluga** — producent. Posjeduje radijsku vezu, obavlja UCD2
  handshake, demultipleksira medijske kadrove tipa 1, dekodira, zapisuje kadrove u dijeljeni
  ring međuspremnik.
* **Filtar virtualne kamere** — tanki DirectShow izvorni filtar registriran putem
  `regsvr32`. Radi unutar procesa aplikacije potrošača i čita kadrove iz
  ring međuspremnika. To je isti model koji koristi OBS Virtual Camera i zato se
  kamera pojavljuje kod svakog DirectShow potrošača.
* **Video pipeline** — korak dekodiranja je ffmpeg potomak, konfiguriran putem
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Njegove zastavice su postavke usluge
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); zadane vrijednosti su
  prethodni tvrdo kodirani pipeline, provjeren jediničnim testom. Klijent ih prebacuje u
  *Usluge i veza → Kvaliteta slike usluge* putem `Set-LunaBridgeQuality.ps1`.

**Umrežavanje:** **namjenski drugi Wi-Fi adapter** pridružuje se pristupnoj točki kamere i
nosi rutu `192.168.42.0/24`, pa glavni adapter zadržava internet/LAN.

## Status

| Faza | Opseg | Stanje |
| --- | --- | --- |
| 0 | UCD2 kodek, kontrolni zbroj, mock poslužitelj kamere, testovi protokola | ✅ gotovo |
| 1 | BLE bootstrap (buđenje, P-256/AES-GCM handshake, Wi-Fi podaci za prijavu) | ✅ provjereno (stvarna kamera) |
| 2 | Pridruživanje Wi-Fi mreži na 2. adapteru + TCP sesija | ✅ provjereno (stvarna kamera) |
| 3 | Pokretanje live videa, HEVC demux, provjera prema stvarnoj kameri | ✅ provjereno (stvarna kamera) |
| 4 | Dekodiranje u kadrove, ring u dijeljenoj memoriji | ✅ provjereno (stvarna kamera, 720p30) |
| 5 | DirectShow filtar virtualne kamere | ✅ provjereno (stvarna kamera, ffmpeg snimanje) |
| 6 | Pakiranje usluge, konfiguracija, upravljački kanal | ✅ instalirana Windows usluga, live 720p30 |
| 7 | Prepravak GUI-a, automatski live pri povezivanju, klizači gimbala, instalater | ✅ gotovo (izdan paket 0.1.0) |
| 8 | Druga kamera (jedna usluga po adapteru), izvoz zapisa (ZIP), automatsko ažuriranje, deinstalacija iz GUI-a, live klizač | ✅ gotovo (paket 1.1.0) |
| 9 | Automatsko pridruživanje Wi-Fi mreži pri pokretanju usluge, gumb za ponovno povezivanje Wi-Fi mreže, pomoć u aplikaciji, priručnici kao PDF u arhivi | ✅ gotovo (1.1.5) |
| 10 | Ponavljanje pridruživanja Wi-Fi mreži svake minute dok ne stigne slika (kamera se može uključiti kasnije) | ✅ gotovo (1.1.6) |
| 11 | Izobličenje slike iz virtualne kamere: usluga skalira na veličinu ringa, filtar provjerava zaglavlje ringa i vraća crno umjesto pomaknute slike | ✅ gotovo (1.1.7) |
| 12 | Zastoj se sam iscjeljuje: nema kadrova minutama, usluga sama ponovno gradi sesiju | ✅ gotovo (1.1.8) |
| 13 | Instalater: `-WlanSsid` s razmacima više ne razbija kameru 1, a `--if-index` preživljava registraciju usluge | ✅ gotovo (1.1.9) |
| 14 | Skaliranje u ring uz zadržavanje omjera stranica (crne trake umjesto razvučene slike) | ✅ gotovo (1.1.10) |
| 15 | BLE uparivanje završava umjesto prekida s `greška` | ✅ gotovo (1.1.11) |
| 16 | Vezanje adaptera preživljava ponovno pokretanje (GUID sučelja umjesto broja adaptera) | ✅ gotovo (1.1.12) |
| 17 | Traka za zoom i odabir objektiva (širokokutni 1–15×, tele 4.5–22.5×), tele prozor | ✅ gotovo (1.1.13) |
| 18 | Upravljanje kamerom s računala: snimanje, deep tracking, live pretpregled u aplikaciji i naziv datoteke snimke | ✅ gotovo (1.1.14) |
| 19 | Virtualna kamera preživljava ponovno pokretanje usluge (zastarjeli ring zamjenjuje se umjesto da uređaj prestane raditi) | ✅ gotovo (1.1.15) |
| 20 | NDI izlaz: svaka usluga najavljuje svoju sliku kao vlastiti NDI izvor (OBS/DistroAV, vMix) | ✅ gotovo (1.1.15) |
| 21 | Kvaliteta slike u usluzi: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometrija iz zaglavlja ringa, profili u klijentu | ✅ gotovo (1.2.3) |
| 22 | Upravljanje studijem: šest PTZ preseta (klijent, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, snimanje i NDI tally kadrovi | ✅ gotovo (1.2.4) |
| 23 | Hardverska telemetrija: baterija, rad na mrežnom napajanju, prostor na kartici, preostalo vrijeme snimanja i temperatura u statusnoj liniji i u `/api/status` | ✅ gotovo (1.2.4) |
| 24 | Vezanje adaptera, druga runda: veza ponovno razrješava GUID sučelja prije **svakog** pokušaja povezivanja (izmjereno 2026-12-05: isti dongle premješten s ifIndex 19 na 20, veza mrtva dok se usluga nije ponovno pokrenula); `--if-index` bez Wi-Fi adaptera odbija se umjesto da završi s „An invalid argument" | ✅ gotovo (1.2.4) |
| 25 | Vezanje profila u čarobnjaku za postavljanje: **Poveži profil samo s ovim adapterom** zapisuje Wi-Fi profil kamere isključivo na odabrani adapter (`interface=`, `user=all`, `autoSwitch=false`) i uklanja ga sa svakog drugog bežičnog adaptera (izmjereno 2026-12-05: internetski adapter nakon toga nema Luna profil, oba streama ponovno na 30 fps) | ✅ gotovo (1.2.4) |
| 26 | Virtualni adapteri Wi-Fi Direct više se ne nude u popisu adaptera (prijavljuju se kao bežični, ali nikada ne mogu nositi profil), a vezanje profila čisti relativno prema **odabranom** adapteru umjesto prema pohranjenom GUID-u — inače bi prethodno vezani adapter zadržao profil kamere | ✅ gotovo (1.2.4) |
| 27 | Prekidači geometrije reagiraju na vlastiti gumb **Primijeni geometriju** (prije nisu zapisivali ništa dok se nije pritisnuo Primijeni u bloku kvalitete, što je izgledalo kao „bez funkcije"), a imenovani slot preseta više ne zatvara klijenta (`{}` u uzorku formata bacao je iznimku tijekom crtanja) | ✅ gotovo (1.2.5) |
| 28 | Preglednik isječaka: gumb **Snimke…** navodi videozapise na memorijskoj kartici kamere (`GET_FILE_LIST` cmd 13 preko **pokrenute** sesije usluge, `.mp4` + `.lrv` spojeni u jednu snimku), dohvaća veličinu preko range zaglavlja (`HEAD` odgovara `405`), preuzima jedan za drugim preko datotečne usluge kamere i prekinutu datoteku ostavlja kao `.part` umjesto da pola MP4-a izdaje za dovršeno (izmjereno 2026-12-06: 53.4 MB točno u bajt, `cmd 38` je šutio → datum iz naziva datoteke) | ✅ gotovo (1.2.6) |
| 29 | Patrola i pomak praćenja: glatko kretanje između dvaju slotova preseta (koraci od 100 ms iz stvarno proteklog vremena, prisilna pauza se odbacuje, patrola se zaustavlja pri svakom ručnom zahvatu i kad se praćenje uključi) plus kompozicijski pomak u **udjelima kadra** (±0.45) tijekom deep trackinga (`/api/patrol/*`, `Patrol`/`TrackingOffset` u `/api/status`) | 🟡 patrola izmjerena prema kameri (2026-12-06: glava se kreće ravnomjerno 0 ↔ 47° u ~9 s = 6°/s, zadržavanje od 3 s na oba kraja, jedan ciklus 22 s, `/api/patrol/start` i `/stop` oba `200`) — pomak praćenja bio je **prerađen u 1.2.8**: točku više ne prati petlja kuta na strani klijenta (ona je podrhtavala), nego se postavlja na samoj kameri (`cmd 244 SET_PRESET_COMPOSITION`, točka za **središte** osobe plus marker aplikacije `0.0591 × 0.1051`), koja je potom drži vlastitom petljom; devet fiksnih položaja kao u aplikaciji, slobodni klizači u udjelima kadra; izmjereno na uređaju 2026-12-07 (cilj `0.267/0.447` → središte subjekta `0.295/0.454`, gornji redak prikovan uz rub kadra za visoku osobu) (1.2.8) |
| 30 | Instant replay na računalu: posljednje sekunde sjede u memoriji usluge i pritiskom na gumb zapisuju se u isječak (`--replay-seconds`, gumb **Spremi replay** ili `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` u `/api/status`); remux u MP4/hvc1 bez ponovnog kodiranja | ✅ pokrenuto protiv kamere (2026-12-06, `--replay-seconds 15`): isječak sadrži 14.95 s / 448 kadrova i dekodira se bez pogrešaka (hvc1, 1280×720, 29.97 fps); pritom se pojavila greška u logici međuspremnika koja je sada ispravljena — `Take()` započinjao je na najnovijem ključnom kadru umjesto najstarijeg unutar prozora, pa je isječak sadržavao samo 0.0 s / 1.3 s (1.2.8) |

| 31 | Sučelje: tri rasporeda (**Asistent** — tri velika gumba sprijeda, ostalo pod *Više* —, **Kokpit** — puna ploča s karticama kamera/slika/dijagnostika/log —, **Studio** — upravljanje lijevo, veliki pretpregled desno), **svijet boja** (sustav/svijetlo/tamno, tamne naslovne trake, primijenjeno prije prvog prozora) i **Vrati na zadano** u svakom prozoru postavki (samo polja tog prozora, veza s kamerom zadržana, zapisuje se tek na *Spremi*) | ✅ gotovo (1.2.8) |
| 32 | Spajanje i vezanje WLAN-a: nakon uparivanja, Windows WLAN profil kamere veže se na **točno jedan** adapter i uklanja sa svakog drugog; strani profil kamere na ciljnom adapteru prijavljuje se umjesto da se tiho koristi (obje kamere su `192.168.42.1`, razlikuje ih samo adapter); o uspjehu odlučuje ponovno čitanje pohrane profila, jer netsh prijavljuje „uspjeh" i kad se ništa nije spremilo. S time su ispravljene dvije greške sučelja: prebacivanje kamere ponovno veže pretpregled (prije je prethodna kamera nastavljala crtati u dijeljenu sliku dok nova još nije imala status — slika kamere 2 u profilu kamere 1 dok je njezina usluga bila isključena) i **Izvoz zapisa** sada se nalazi i u podnožju pokraj *Provjeri ažuriranja* i *Deinstaliraj* (dostupno u sva tri rasporeda) | ✅ gotovo (1.2.9) |

Faze 0–5 provjerene su na stvarnoj Luna Ultra: BLE bootstrap i pridruživanje Wi-Fi mreži na
stvarnom hardveru, zatim live HEVC demux, dekodiranje (720p30) u
dijeljeni ring i ffmpeg snimanje iz DirectShow virtualne kamere.

**Više kamera radi:** svaka s vlastitom uslugom na vlastitom adapteru — vidi
[Dvije kamere, dva adaptera](#two-cameras-two-adapters); dizajn u
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Kada slika stigne iskrivljena ili bez boje

Dijagonalne stepenice, nekoliko puta pomaknuti duhovi, sivo s obojenošću: to nije
problem OBS-ova formata i dijalog svojstava kamere to ne može popraviti. Uzrok je **nesklad geometrije
između ringa i onoga koji ga čita**: čitatelj koji pretpostavlja drugu veličinu (ili korak retka) nego što ring
doista zapisuje, čita svaki kadar kao pogrešan isječak.

Od ispravka skaliranja:

- ffmpeg skalira stream **uz zadržavanje omjera stranica** na veličinu ringa
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), pa slika ostaje
  ispravna čak i kad kamera dostavi nešto drugo. Stream koji nije 16:9 dobiva **crne trake**
  dopunjene unutra; do 1.1.8 bio je umjesto toga razvučen (izobličena slika, prijavljeno 1. prosinca 2026.). Oštrina
  slijedi veličinu streama; usluga zapisuje `Hinweis` s obje veličine i smjerom traka pri prvom
  razlikovanju.
- Filtar čita zaglavlje ringa i od verzije 1.2.1 najavljuje **točno onu veličinu koju ring zapisuje**
  (s povratkom na 1280×720 dok ring ne radi). Ako se zaglavlje ipak ne podudara s onim što filtar
  nudi, vraća **crno** i zapisuje razlog umjesto da prikaže pomaknutu sliku. Veličina promijenjena
  preko `--width/--height` stoga stupa na snagu bez ponovne instalacije kamere.

Provjera na računalu testera:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dva procesa `lunabridge-service.exe` (jedan u sesiji 0 kao usluga, jedan ručno pokrenut u
sesiji 1) zapisuju u isti ring i proizvode poderane kadrove s pomaknutim pojasevima — to nije
problem geometrije, nego dvostruki rad.

## Sastavljanje i test

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Higijena sesije (zašto gimbal ostaje budan)

Glava se parkira - usmjeri prema dolje, ravna/siva slika - kad god je ništa ne drži: to je
stanje mirovanja kamere, a na aktualnom firmveru puko pokretanje live videa više je
ne razvija. Zato usluga

* šalje **cmd 118 `{1:5}`** prije svakog pokretanja live videa (opet nakon svakog ponovnog povezivanja) i
  nikada ne šalje **118 `{1:1}`**, što je signal aplikacije „sklopi za album";
* sama otkriva parkirano stanje iz dekodiranih kadrova: `ParkedFrameDetector` prati
  raspon luma i, nakon ~50 ravnih kadrova, ponovno budi glavu i ponovno pokreće live
  (ograničeno na jedan pokušaj u 15 s; `--no-rewake` to isključuje);
* pri čistom zatvaranju šalje **cmd 2** (zaustavi live), kao što aplikacija napušta sesiju.

Kamera se ipak parkira prema vlastitom mjeraču **Auto Power Off** čim nijedna sesija ne radi -
postavite to na uređaju na *Never* ako glava mora ostati vani.

## Pokretanje mock kamere (bez hardvera)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Pokretanje virtualne kamere (bez hardvera)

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

Filtar čita ring (`LunaBridgeFrames`) i ponavlja najnoviji kadar na
25 fps; kad nijedan producent ne radi, daje crno umjesto da blokira graf.
Ugovor između dviju strana: `[0..4096) header + slots × (stride × height × 3/2)`
bajtova, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` i
struktura `RingHeader` u filtru moraju ostati sinkronizirane.

**Matrica potrošača (što uređaj zapravo vidi):** ffmpeg/DirectShow ✅ provjereno.
Potrošači samo s Media Foundation (Chrome, Kamera Windows 11) ne vide
filtar samo s DirectShow — zato postoji put virtualne kamere MF.

## Raspored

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

## Zasluge

Znanje o protokolu i javne reference:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP kodek, P-256 + AES-GCM handshake (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — priručnik protokola, dokumentacija live-prikaza i medija (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — izmjerene oznake naredbi i snimke.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — protobuf shema zajednice.

## Podrška

LunaBridge je besplatan i ostaje besplatan. Ako vam je uštedio telefon u lancu, možete
mi kupiti kavu — to je ono što održava rad na protokolu:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licenca

Apache-2.0 — vidi [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.