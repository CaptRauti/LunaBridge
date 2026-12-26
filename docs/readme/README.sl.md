# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [**Slovenščina**](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Izberite enega od šestih vgrajenih slogov ali uvozite datoteko .cube. Nastavite jakost učinka (0–100 %) in uporabite slog za navidezno kamero in izhod NDI.

**Vaš Insta360 Luna Ultra kot običajna kamera Windows — prek omrežja Wi-Fi, brez kartice za zajem, brez HDMI, brez
telefona v verigi.** Slika *in* krmiljenje hkrati na računalniku, v programski opremi, ki jo že
uporabljate: gimbal, zoom z izbiro objektiva, osvetlitev, ravnovesje beline, snemanje, globoko sledenje, predogled v živo.

> Samostojni projekt. Ni povezan s podjetjem Insta360 (Arashi Vision Inc.), ga to ne podpira niti odobrava.
> „Insta360“ in „Luna“ sta blagovni znamki družbe Arashi Vision Inc.,
> tukaj uporabljeni zgolj za identifikacijo. SDK Insta360 se ne uporablja.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge v sistemu Windows" width="640">
</p>

## Kaj vam ponuja

**Vaša kamera v vsakem programu, ki ga že uporabljate.** Slika v živo se oddaja kot navidezna kamera
(Media Foundation in DirectShow) in kot vir NDI — Teams, Zoom, OBS, aplikacija Kamera v sistemu Windows,
Chrome/Edge, vMix. Brez kartice za zajem, brez HDMI, brez telefona.

**Popoln nadzor z mize.** Gimbal (pan/tilt), drsnik zooma z izbiro objektiva (širokokotno 1–15×, tele
4,5–22,5×), tele okno, osvetlitev in ravnovesje beline, začetek/ustavitev snemanja in globoko sledenje — iz
odjemalca, ne iz telefonske aplikacije kamere.

**Fiksni položaji na en pritisk.** Šest prednastavitev na kamero (zasuk, nagib, stopnja zooma in objektiv v enem) na
`Ctrl+1` … `Ctrl+6`, poleg tega pa lokalna končna točka HTTP, ki jo lahko poganjata Stream Deck ali Bitfocus Companion.

**Snemanje poteka v kameri, ne na računalniku.** Začetek in ustavitev iz odjemalca; datoteka pristane na
kamerini lastni kartici z nastavitvami, določenimi tam, slika v živo pa teče naprej
(izmerjeno: nespremenjenih ~30 fps).

**Zadnje sekunde niso izgubljene.** **Shrani Replay** (`Ctrl+Shift+R`) zapiše zadnje sekunde iz
pomnilnika na disk — brez poseganja v kamero in brez prekinitve snemanja.

**Sledenje, ki ga lahko preverite — in mesto, ki se ga kamera drži sama.** Začetek/ustavitev deluje kot pritisk
na gumb joysticka, predogled v aplikaciji pa nariše pravokotnik sledenja rdeče. Med globokim sledenjem se
sledena oseba postavi na eno od **devetih fiksnih položajev** aplikacije Insta360 — ali na katero koli mesto,
ki ga nastavite **v razmerjih slike** (`±0.45`) — in **kamera jih tam zadrži s svojo lastno regulacijsko
zanko**. **Nihanje** gladko vrti med dvema shranjenima položajema; ročni premik ali vklop sledenja
ga ustavi, isti gumb ga nadaljuje.

**Baterija, kartica in temperatura na prvi pogled.** Vrstica stanja prikazuje, kar je kamera resnično
sporočila — napolnjenost, napajanje iz omrežja, prosti prostor, preostali čas snemanja, temperaturo senzorja — ali „še ni sporočila
iz kamere“ namesto izmišljenih 0 %, in se obarva oranžno pri bateriji pod 15 %, na skoraj polni
kartici ali ob vročem senzorju.

**Posnetki s kartice brez njenega vlečenja.** Brskalnik posnetkov (**Posnetki…**) navaja videe na
spominski kartici kamere — datum, dolžino, velikost — in jih prenese prek kamerine lastne datotečne storitve
Wi-Fi. Na kartici se nič ne dotakne: brez brisanja, brez prepisovanja.

**Ostrejša slika tam, kjer se odločite.** Povečevanje Lanczos, strojno dekodiranje GPU, izostritev in odpravljanje šuma
se vklopijo kot profil na kamero (Storitve & povezava → Kakovost slike). Kamera pošilja 720p prek
omrežja Wi-Fi; če jo enkrat, pravilno, povečate, preden jo aplikacija vidi, je videti bolje in porabi manj CPU.

**Trije razporeditve — en za vsako opravilo.** *Pomočnik* postavi spredaj tri stvari, ki jih v resnici
počnete (snemanje, shranjevanje zadnjih sekund, usmerjanje glave), vse drugo pa zloži pod *Več*; *Kokpit* je
polna tabla z zavihki za kamero, sliko, diagnostiko in dnevnik; *Studio* ohrani krmiljenje na levi
in velik predogled na desni. **Barvni svet** (Kot Windows, Svetlo, Temno) ostane shranjen, vključno s temnimi
naslovnimi vrsticami.

**Deluje brez nadzora.** Storitev se ob zagonu pridruži shranjenemu omrežju Wi-Fi kamere in prehod ponovi enkrat
na minuto, dokler ne prispe slika; če sličice za več minut obstanejo, znova zgradi sejo, parkirana
glava pa se prebudi samodejno.

**Dve kameri, dva adapterja, dva vira.** Vsak Luna Ultra dobi svoj adapter Wi-Fi in svojo
storitev — dve navidezni kameri in dva vira NDI, zajeta neodvisno. Dva zorna kota brez
mešalnika in brez drugega računalnika.

**Brezplačno in odprto.** Apache-2.0, brez SDK Insta360, brez računa, brez telemetrije. Windows 10 2004+ ali
Windows 11, 64-bit, **brez namestitve .NET** — paket prinaša svoj izvajalnik. **Pomoč** v aplikaciji
deluje brez interneta (navsezadnje ste v omrežju Wi-Fi kamere), **Izvozi dnevnike (ZIP)** pa zbere
vse, kar zahteva zahteva za podporo, v eno datoteko.

## Zakaj je vredno podpreti

Luna Ultra je odlična kamera, ki sicer komunicira le s telefonsko aplikacijo Insta360 — ta projekt
jo podari računalniku. Vse tukaj je bilo izmerjeno na resnični strojni opremi, ne ugibano: pretok je bil
razstavljen, ukazi preverjeni na kameri, številke v tem README pa so tisto, kar se je vrnilo
(glejte [Status](#status)). Projekt dela ena oseba, za njim ni nobenega proizvajalca in namenoma ostaja
neodvisen.

Če vam prihrani kartico za zajem, drugo osebo pri glavi ali uničen posnetek, lahko nekaj
vrnete:

- **[Kupi mi kavo](https://buymeacoffee.com/captrauti)** — povezava na domačo stran tega repozitorija.
- **Označi z zvezdico in povej naprej.** Za takšno orodje je zvezdica reklama.
- **Prijavi, kaj se pokvari in kako teče vaša oprema.** ZIP dnevnika in opis sta boljša od ugibanja — poročila
  z druge strojne opreme so edini način, da številke tukaj ostanejo poštene.

Vse tehnično — namestitev, protokol, arhitektura, meritve — je spodaj.


## Prenos in namestitev

Windows 10 2004+ ali Windows 11, 64-bit. **Namestitev .NET ni potrebna** — paket
prinaša svoj izvajalnik.

1. Prenesite `LunaBridge-<version>-win-x64.zip` z
   [najnovejše izdaje](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Razpakirajte ga v trajno mapo in zaženite **`Install.cmd`** (en poziv UAC).
3. Pridružite se dostopni točki Wi-Fi kamere (`Luna Ultra … OSC`) in zaženite **LunaBridge Client** — ali pritisnite
   **Poveži Wi-Fi** v odjemalcu. Če je kamera že shranjen profil Wi-Fi, se ji storitev
   pridruži sama takoj ob zagonu in rezultat zapiše v dnevnik.

> **Pomembno: ena povezava Wi-Fi na kamero.** LunaBridge se veže na **en** adapter Wi-Fi
> (`--if-index`) in svojo povezavo z dostopno točko kamere vzdržuje trajno. Za to uporabite
> **drugi** adapter (USB ključek Wi-Fi) in ga prepustite samo kameri. Kdor
> kamero seznani prek edinega adapterja Wi-Fi računalnika, izgubi internet tega adapterja: Windows
> ne more biti hkrati v vašem domačem/pisarniškem omrežju in v omrežju kamere na istem adapterju.
> Glejte [Dve kameri, dva adapterja](#two-cameras-two-adapters).

V svojem programu izberite kamero:

| Odjemalec | Naprava |
| --- | --- |
| Teams, aplikacija Kamera, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, starejše aplikacije Win32 | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` za kamero 2 (NDI; potrebuje brezplačni izvajalnik NDI, glejte [izhod NDI](#ndi-output)) |

V odjemalcu: **Izvozi dnevnike (ZIP)** zbere dnevnik GUI, nastavitve, stanje obeh
kamer, podatke o adapterju/omrežju in dnevnike storitve v eno datoteko za zahteve za podporo.
**Ob zagonu preveri posodobitve** (in *Preveri zdaj*) pridobi nove izdaje z GitHub, **Odstrani…**
pa znova odstrani storitev in navidezno kamero. Možnost
**Premakni glavo v živo, medtem ko držite drsnik** poskrbi, da gimbal sledi drsniku neposredno —
brez tega se glava premakne šele, ko drsnik spustite.

**Dobro je vedeti:** storitev se ob zagonu sama pridruži shranjenemu profilu Wi-Fi kamere in prehod
ponovi enkrat na minuto, dokler ne prispe slika — kamera je torej lahko vklopljena dolgo za računalnikom.
**Poveži Wi-Fi** v odjemalcu stori isto na zahtevo, **Pomoč** pa odpre šeststopenjski vodnik znotraj
aplikacije; deluje v omrežju Wi-Fi kamere, kjer ni interneta.

Izvršne datoteke niso podpisane, zato bo SmartScreen enkrat opozoril — pričakovano.
Navodila po korakih, diagnostika in odstranitev: [navodila za namestitev (angleško)](../../packaging/install/README-INSTALL.en.md) · [Deutsch](../../packaging/install/README-INSTALL.md).
Celoten priročnik za uporabo (od namestitve do odstranitve, vsako okno in sporočilo):
[**Uporabniški priročnik (PDF)**](../User-Manual.pdf) · [**Priročnik za uporabo (PDF, nemško)**](../Bedienungsanleitung.pdf) —
oba sta priložena v arhivu izdaje in ob odjemalcu v `help\\`.

Če arhiv izdaje zgradite sami:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\\build-release.ps1 -Version 1.2.9
```

## Dve kameri, dva adapterja

Vsak Luna Ultra dobi **svoj adapter Wi-Fi** in **svojo storitev**. Obe kameri se odzivata na
`192.168.42.1` — edino, kar ju razlikuje, je adapter (`ifIndex`), na katerega je storitev
vezana.

1. Pridružite prvo kamero prvemu adapterju, zaženite `Install.cmd` (kamera 1 → navidezna kamera
   `LunaBridge Virtual Camera`).
2. Pridružite drugo kamero drugemu adapterju, nato zaženite
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **s povišanimi pravicami**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. V odjemalcu LunaBridge izberite kamero na vrhu: vrstica **Adapter Wi-Fi** pokaže, v katerem
   omrežju *ta* kamera sedi (`WLAN 4 (ifIndex 46)`), da dveh kamer ni mogoče zamešati.

Če si dve kameri delita en adapter, seznanjanje spodleti ali video povezava pade — vsaka kamera potrebuje
svojo lastno povezavo.

## Izhod NDI

Vsaka storitev svojo sliko v omrežju objavi tudi kot **vir NDI** — brez dodatne programske opreme, brez
drugega pretoka iz kamere:

    MACHINENAME (LunaBridge)      kamera 1
    MACHINENAME (LunaBridge 2)    kamera 2

Predpona z imenom računalnika prihaja iz izvajalnika NDI, ne iz LunaBridge. Potrebuje brezplačni izvajalnik
NDI (NDI 5 ali 6, z ndi.video) na računalniku, ki poganja storitev; brez njega storitev teče
nespremenjeno, vrstica **NDI:** v odjemalcu pa javi `runtime not found` — gumb **Prenesi runtime NDI**
ob tej vrstici odpre uradno stran. Če ni priklopljen noben sprejemnik,
storitev ne kopira nobene sličice in ničesar ne pošilja — obroč se bere šele, ko se poveže sprejemnik.
`--no-ndi` izklopi izhod, `--ndi-name` ga preimenuje (namestitveni program: `-NoNdi`, `-NdiName`). Podrobnosti:
priročnik, razdelek 17. Sprejemniki NDI morajo iskati v običajnem omrežju LAN/WLAN — ne znotraj kamerinega lastnega
izoliranega podomrežja AP `192.168.42.0/24`.

## Kakovost slike (povečevanje, strojno dekodiranje, izostritev)

Zasnova, meritve in kaj je bilo izpuščeno: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera pošilja 720p prek omrežja Wi-Fi; storitev dekodira HEVC in v skupni obroč, ki ga bereta navidezna
kamera in NDI, zapisuje sličice NV12. **Kako** se to zgodi, je nastavitev storitve, ne
fiksna pot kode:

| Stikalo storitve | Vrednosti | Privzeto |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= staro vedenje) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | objavljena geometrija (obroč, navidezna kamera, NDI) | `1280` / `720` |

**Praktična opomba o `--hwdec cuda`:** pri strojnem dekodiranju se dekodirane sličice najprej prekopirajo nazaj iz
VRAM v sistemski RAM (`hwdownload`), preden dosežejo skupni obroč `LunaBridgeFrames` in NDI. Na
šibkem iGPU pomenita dve kameri z `--hwdec`, da to branje nazaj teče dvakrat po istem vodilu PCIe — za
720p30 lahko čisto dekodiranje CPU (`off`) da manjšo obremenitev vodila in bolj enakomerne hitrosti sličic kot `--hwdec`.

Vse se zgodi znotraj podrejenega procesa ffmpeg (veriga `-vf` in možnosti hwaccel). Brez nove
izvorne odvisnosti, brez pomnilnika GPU v obroču: ffmpeg še vedno zapiše natanko eno sličico NV12
ciljne velikosti v `pipe:1`.

**Privzete vrednosti poustvarijo staro vedenje do bajta natančno.** Enotski test primerja celoten
seznam argumentov `VideoPipelineOptions.Default` s prejšnjim, trdo vgrajenim, zato „nič
izbranega“ ne more tiho spremeniti slike.

### Kaj to prinese (izmerjeno na razvojnem računalniku, HEVC 720p → 1080p, čas CPU na sličico)

| Pot | CPU/sličico |
|---|---|
| prehod 720p (brez skaliranja) | ~1.2 ms |
| CPU `scale` bilinearno *(stara pot)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ nalaganje/prenos) | 0.9 ms |
| dekodiranje NVDEC + `scale_cuda` | 0.53 ms |
| programsko dekodiranje + CPU lanczos | 8.5 ms |

Dve pošteni opombi. Povečevanje ne izmisli nobene podrobnosti — vir ostane 720p, dobiček pa je *en* dober
korak skaliranja z Lanczosom namesto drugega, cenenega znotraj Teams ali OBS, poleg izostritve CAS
proti mehkobi, ki jo za seboj pusti stiskanje Wi-Fi. In izhod 1440p/2160p naredi sliko
večjo, ne boljše.

### Preklapljanje

* **V odjemalcu:** *Storitve & povezava → Kakovost slike storitve*, izberite profil, **Uporabi**. Gumb
  pokliče `Set-LunaBridgeQuality.ps1`, ki prepiše samo zastavice kakovosti v registraciji
  storitve (`sc.exe config`) in znova zažene storitev. Registracije navidezne kamere se
  nikoli ne dotakne — ponovno ustvarjanje bi pustilo podvojene vnose v Teams in Zoom. Kartica stanja
  pod **Kakovost slike:** pokaže, kar sporoči storitev; storitev, prestara, da bi poznala to polje,
  ne sporoči ničesar in aplikacija to pove, namesto da bi ugibala.
* **V terminalu:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` odstrani vse zastavice, `-DryRun` samo izpiše, `-NoRestart` zapiše brez ponovnega zagona.
* **Ob namestitvi ali posodobitvi:** `Install-LunaBridge.ps1` sprejme ista stikala (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); posodobitev
  brez njih obdrži, kar je storitev že imela.

Windows za spremembo profila zahteva pravice (UAC), ker registracija storitve živi v
`HKLM\\SYSTEM\\CurrentControlSet\\Services`. Tudi profil je tam, zato preživi posodobitve in
izgine skupaj s storitvijo ob odstranitvi.

### Zakaj navidezna kamera sledi

`--width/--height` je bila včasih past: obroč in filter DirectShow sta bila trdo vgrajena na 1280x720, zato je
večji obroč pomenil, da se vsaka sličica prebere kot premaknjen izsek (diagonalne stopnice, slike duhov, barvnost
v ravnini svetilnosti = sivina). Tako filter DirectShow kot vir Media Foundation zdaj vzameta
geometrijo iz **glave obroča** in objavita natanko to, kar proizvede storitev, z vrnitvijo
na 1280x720, dokler ne teče noben obroč.

## Zakaj je to mogoče

Kamera govori svoj lasten protokol Bluetooth in Wi-Fi. Ta projekt gradi
**stran Windows**: storitev v ozadju, ki ima v lasti povezavo s kamero, in napravo navidezne kamere,
ki jo uporablja.

## Arhitektura

```
[Luna Ultra] --BLE (BE80/81/82)--> [Krmilna storitev]   prebudi / seznani / dešifriraj poverilnice Wi-Fi
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Krmilna storitev]  TCP 6666: rokovanje UCD2 + v živo
                                          |
                                demultipleksiranje UCD2 -> dostopne enote HEVC Annex-B
                                          |
                                dekodiraj (podrejeni ffmpeg: CPU ali NVDEC) -> sličice NV12,
                                neobvezno skaliranje Lanczos + izostritev CAS (glejte "Kakovost slike")
                                          |
                                obročni medpomnilnik v skupnem pomnilniku  <----+
                                                                 |
[OBS / Zoom / Chrome] --naštej--> [Vtičnik DLL filtra DirectShow]  bere sličice, predstavi napravo za zajem
```

* **Krmilna storitev** — proizvajalec. Ima v lasti radijsko povezavo, opravi rokovanje
  UCD2, demultipleksira medijske sličice tipa 1, dekodira, zapisuje sličice v skupni
  obročni medpomnilnik.
* **Filter navidezne kamere** — tanek izvorni filter DirectShow, registriran z
  `regsvr32`. Teče znotraj procesa aplikacije, ki ga troši, in bere sličice iz
  obročnega medpomnilnika. To je isti model, kot ga uporablja OBS Virtual Camera, in zato se
  kamera pokaže v vsakem porabniku DirectShow.
* **Video cevovod** — korak dekodiranja je podrejeni proces ffmpeg, konfiguriran z
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Njegove zastavice so nastavitve storitve
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); privzete vrednosti so
  prejšnji trdo vgrajeni cevovod, preverjen z enotskim testom. Odjemalec jih preklaplja v
  *Storitve & povezava → Kakovost slike storitve* prek `Set-LunaBridgeQuality.ps1`.

**Omrežje:** **namenski drugi adapter Wi-Fi** se pridruži dostopni točki kamere in
nosi pot `192.168.42.0/24`, tako da glavni adapter obdrži internet/LAN.

## Stanje

| Faza | Obseg | Stanje |
| --- | --- | --- |
| 0 | kodek UCD2, kontrolna vsota, lažni strežnik kamere, testi protokola | ✅ končano |
| 1 | zagon BLE (prebujanje, rokovanje P-256/AES-GCM, poverilnice Wi-Fi) | ✅ preverjeno (resnična kamera) |
| 2 | pridružitev Wi-Fi na 2. adapterju + seja TCP | ✅ preverjeno (resnična kamera) |
| 3 | zagon v živo, demultipleksiranje HEVC, preverjanje z resnično kamero | ✅ preverjeno (resnična kamera) |
| 4 | dekodiranje v sličice, obroč v skupnem pomnilniku | ✅ preverjeno (resnična kamera, 720p30) |
| 5 | filter navidezne kamere DirectShow | ✅ preverjeno (resnična kamera, zajem ffmpeg) |
| 6 | pakiranje storitve, konfiguracija, krmilni kanal | ✅ nameščena storitev Windows, v živo 720p30 |
| 7 | predelava GUI, samodejno v živo ob povezavi, drsniki gimbala, namestitveni program | ✅ končano (izdaja paketa 0.1.0) |
| 8 | druga kamera (ena storitev na adapter), izvoz dnevnika (ZIP), samodejna posodobitev, odstranitev iz GUI, drsnik v živo | ✅ končano (paket 1.1.0) |
| 9 | samodejna pridružitev Wi-Fi ob zagonu storitve, gumb za ponovno povezavo Wi-Fi, pomoč v aplikaciji, priročniki kot PDF v arhivu | ✅ končano (1.1.5) |
| 10 | ponovi pridružitev Wi-Fi vsako minuto, dokler ne prispe slika (kamero je mogoče vklopiti pozneje) | ✅ končano (1.1.6) |
| 11 | pokvarjena slika iz navidezne kamere: storitev skalira na velikost obroča, filter preveri glavo obroča in vrne črno namesto premaknjene slike | ✅ končano (1.1.7) |
| 12 | zastoj se pozdravi sam: več minut brez sličic, storitev sama znova zgradi sejo | ✅ končano (1.1.8) |
| 13 | namestitveni program: `-WlanSsid` s presledki ne pokvari več kamere 1 in `--if-index` preživi registracijo storitve | ✅ končano (1.1.9) |
| 14 | skaliranje v obroč z ohranitvijo razmerja stranic (črni pasovi namesto raztegnjene slike) | ✅ končano (1.1.10) |
| 15 | seznanjanje BLE se zaključi, namesto da bi se prekinilo z `napaka` | ✅ končano (1.1.11) |
| 16 | vezava adapterja preživi ponovni zagon (GUID vmesnika namesto številke adapterja) | ✅ končano (1.1.12) |
| 17 | drsnik zooma in izbira objektiva (širokokotno 1–15×, tele 4,5–22,5×), tele okno | ✅ končano (1.1.13) |
| 18 | krmiljenje kamere z računalnika: snemanje, globoko sledenje, predogled v živo v aplikaciji in ime datoteke posnetka | ✅ končano (1.1.14) |
| 19 | navidezna kamera preživi ponovni zagon storitve (zastareli obroč se zamenja, namesto da bi naprava umrla) | ✅ končano (1.1.15) |
| 20 | izhod NDI: vsaka storitev objavi svojo sliko kot svoj vir NDI (OBS/DistroAV, vMix) | ✅ končano (1.1.15) |
| 21 | kakovost slike v storitvi: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometrija iz glave obroča, profili v odjemalcu | ✅ končano (1.2.3) |
| 22 | krmiljenje studia: šest prednastavitev PTZ (odjemalec, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, snemanje in tally sličice NDI | ✅ končano (1.2.4) |
| 23 | strojna telemetrija: baterija, delovanje iz napajanja, prostor na kartici, preostali čas snemanja in temperatura v vrstici stanja in v `/api/status` | ✅ končano (1.2.4) |
| 24 | vezava adapterja, drugi krog: povezava znova razreši GUID vmesnika pred **vsakim** poskusom povezave (izmerjeno 2026-12-05: isti ključek se je preselil z ifIndex 19 na 20, povezava mrtva, dokler se storitev ni znova zagnala); `--if-index` brez adapterja Wi-Fi je zavrnjen, namesto da bi umrl z „An invalid argument“ | ✅ končano (1.2.4) |
| 25 | vezava profila v čarovniku za nastavitev: **Profil poveži samo s tem adapterjem** zapiše profil Wi-Fi kamere izključno na izbrani adapter (`interface=`, `user=all`, `autoSwitch=false`) in ga izbriše z vsakega drugega brezžičnega adapterja (izmerjeno 2026-12-05: internetni adapter pozneje nima profila Luna, oba pretoka znova pri 30 fps) | ✅ končano (1.2.4) |
| 26 | navidezni adapterji Wi-Fi Direct se v seznamu adapterjev ne ponujajo več (sporočajo se kot brezžični, a nikoli ne morejo nositi profila), vezava profila pa čisti glede na **izbrani** adapter namesto shranjenega GUID — sicer bi prej vezani adapter obdržal profil kamere | ✅ končano (1.2.4) |
| 27 | stikala geometrije delujejo na svoj gumb **Uporabi geometrijo** (prej niso zapisala nič, dokler ni bil pritisnjen Uporabi v bloku kakovosti, kar je izgledalo kot „brez funkcije“), poimenovani slot prednastavitve pa ne zapre več odjemalca (`{}` v vzorcu oblikovanja je vrgel izjemo med risanjem) | ✅ končano (1.2.5) |
| 28 | brskalnik posnetkov: gumb **Posnetki…** navaja videe na spominski kartici kamere (`GET_FILE_LIST` cmd 13 prek **tekoče** seje storitve, `.mp4` + `.lrv` združena v en posnetek), pridobi velikost prek glave obsega (`HEAD` odgovori `405`), prenaša enega za drugim prek datotečne storitve kamere in prekinjeno datoteko pusti kot `.part`, namesto da bi polovičen MP4 izdal za celovitega (izmerjeno 2026-12-06: 53,4 MB bajtno natančno, `cmd 38` je molčal → datum iz imena datoteke) | ✅ končano (1.2.6) |
| 29 | nihanje in odmik sledenja: gladko premikanje med dvema slotoma prednastavitev (koraki 100 ms iz časa, ki je resnično pretekel, vsiljen premor se zavrže, nihanje se ustavi ob vsakem ročnem premiku in ob vklopu sledenja) poleg odmika kadriranja v **razmerjih slike** (±0,45) med globokim sledenjem (`/api/patrol/*`, `Patrol`/`TrackingOffset` v `/api/status`) | 🟡 nihanje izmerjeno na kameri (2026-12-06: glava se enakomerno premika 0 ↔ 47° v ~9 s = 6°/s, 3 s postanka na obeh koncih, en cikel 22 s, `/api/patrol/start` in `/stop` oba `200`) — odmik sledenja je bil **predelan v 1.2.8**: mesta ne sledi več kotna zanka na strani odjemalca (ta se je tresla), ampak se nastavi na sami kameri (`cmd 244 SET_PRESET_COMPOSITION`, točka za **sredino** osebe plus oznaka aplikacije `0.0591 × 0.1051`), ki ga nato zadrži s svojo lastno zanko; devet fiksnih položajev kot v aplikaciji, prosti drsniki v razmerjih slike; izmerjeno na napravi 2026-12-07 (cilj `0.267/0.447` → sredina subjekta `0.295/0.454`, zgornja vrstica obrezana ob robu slike za visoko osebo) (1.2.8) |
| 30 | takojšnja ponovitev na računalniku: zadnje sekunde sedijo v pomnilniku storitve in se ob pritisku na gumb zapišejo v posnetek (`--replay-seconds`, gumb **Shrani Replay** ali `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` v `/api/status`); ponovno pretvarjanje v MP4/hvc1 brez ponovnega kodiranja | ✅ sproženo na kameri (2026-12-06, `--replay-seconds 15`): posnetek drži 14,95 s / 448 sličic in se dekodira brez napak (hvc1, 1280×720, 29,97 fps); ob tem se je pokazala napaka v logiki medpomnilnika, ki je zdaj odpravljena — `Take()` se je začel pri najnovejši ključni sličici namesto pri najstarejši znotraj okna, zato je posnetek držal le 0,0 s / 1,3 s (1.2.8) |

| 31 | vmesnik: trije razporeditve (**Pomočnik** — trije veliki gumbi spredaj, vse drugo pod *Več* —, **Kokpit** — polna tabla z zavihki kamera/slika/diagnostika/dnevnik —, **Studio** — krmiljenje na levi, velik predogled na desni), **barvni svet** (sistem/svetlo/temno, temne naslovne vrstice, uporabljen pred prvim oknom) in **Ponastavi na privzeto** v vsakem oknu z nastavitvami (samo polja tega okna, povezava s kamero se ohrani, zapisano šele ob *Shrani*) | ✅ končano (1.2.8) |
| 32 | seznanjanje in vezava WLAN: po seznanjanju je profil WLAN kamere v sistemu Windows vezan na **natanko en** adapter in odstranjen z vseh drugih; tuj profil kamere na ciljnem adapterju se prijavi, namesto da bi se tiho uporabil (obe kameri sta `192.168.42.1`, razlikuje ju le adapter); o uspehu se odloči s ponovnim branjem shrambe profilov, ker netsh javi „uspešno“ tudi, kadar ni bilo nič shranjeno. Z njim sta odpravljeni dve napaki vmesnika: preklop kamere znova veže predogled (prej je prejšnja kamera še naprej slikala v skupno sliko, medtem ko nova še ni imela stanja — slika kamere 2 v profilu kamere 1, medtem ko je bila njena storitev ustavljena), **Izvoz dnevnikov** pa je zdaj tudi v nogi poleg *Preveri posodobitve* in *Odstrani…* (dosegljivo v vseh treh razporeditvah) | ✅ končano (1.2.9) |

Faze 0–5 so preverjene na resničnem Luna Ultra: zagon BLE in pridružitev Wi-Fi na
resnični strojni opremi, nato demultipleksiranje HEVC v živo, dekodiranje (720p30) v
skupni obroč in zajem ffmpeg iz navidezne kamere DirectShow.

**Več kamer deluje:** vsaka s svojo storitvijo na svojem adapterju — glejte
[Dve kameri, dva adapterja](#two-cameras-two-adapters); zasnova v
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Ko slika prispe poševna ali brez barv

Diagonalne stopnice, večkrat premaknjeni duhovi, sivina z barvnim odtenkom: to ni težava
formata v OBS in je pogovorno okno za lastnosti kamere ne more odpraviti. Vzrok je **neujemanje geometrije
med obročem in tistim, ki ga bere**: bralnik, ki predpostavi drugo velikost (ali korak vrstice), kot jo obroč
resnično zapisuje, prebere vsako sličico kot napačen izsek.

Od popravka skaliranja:

- ffmpeg skalira pretok **z ohranitvijo razmerja stranic** na velikost obroča
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), tako da slika ostane
  pravilna tudi, ko kamera pošilja kaj drugega. Pretok, ki ni 16:9, dobi **črni pasovi**
  dodane; do 1.1.8 je bil namesto tega raztegnjen (popačena slika, javljeno 1. dec. 2026). Ostrina
  sledi velikosti pretoka; storitev ob prvem odstopanju v dnevnik zapiše `Hinweis` z obema velikostima in smerjo
  pasov.
- Filter bere glavo obroča in od 1.2.1 objavi **natanko velikost, ki jo obroč zapisuje**
  (z vrnitvijo na 1280×720, dokler ne teče noben obroč). Če se glava še vedno ne ujema s tem, kar filter
  ponuja, ta vrne **črno** in zapiše razlog, namesto da bi prikazal premaknjeno sliko. Velikost, spremenjena
  prek `--width/--height`, zato začne veljati brez ponovne namestitve kamere.

Preverite na računalniku preizkuševalca:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Dva procesa `lunabridge-service.exe` (eden v seji 0 kot storitev, eden ročno zagnan v
seji 1) pišeta v isti obroč in proizvedeta raztrgane sličice s premaknjenimi pasovi — to ni
težava geometrije, ampak dvojno delovanje.

## Gradnja in testiranje

```bash
dotnet build
dotnet test          # 574 testov, vključno s pravim krogom HEVC, preverjenim s ffprobe
```

## Higiena seje (zakaj gimbal ostane buden)

Glava se parkira — obrne navzdol, ravna/siva slika — kadar je nič ne drži: to je
stanje pripravljenosti kamere, na trenutni vdelani programski opremi pa je sam zagon v živo ne
razpre več. Zato storitev

* pošlje **cmd 118 `{1:5}`** pred vsakim zagonom v živo (znova po vsaki ponovni povezavi) in
  nikoli ne pošlje **118 `{1:1}`**, ki je aplikacijin signal „zloži za album“;
* parkirano stanje zazna iz dekodiranih sličic sam: `ParkedFrameDetector` opazuje
  razpon svetilnosti in po ~50 ravnih sličicah znova prebudi glavo ter ponovno zažene sliko v živo
  (omejeno na en poskus na 15 s; `--no-rewake` to izklopi);
* ob čistem zaustavljanju pošlje **cmd 2** (ustavi sliko v živo), tako kot aplikacija zapusti sejo.

Kamera se še vedno parkira po svojem lastnem časovniku **Auto Power Off**, ko ne teče nobena seja —
na napravi to nastavite na *Nikoli*, če mora glava ostati iztegnjena.

## Zaženite lažno kamero (brez strojne opreme)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# podaj pravi elementarni pretok in ga razdeli v dostopne enote:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Zaženite navidezno kamero (brez strojne opreme)

```bash
# 1. lažna kamera: predvajaj pritrditev HEVC v zanki kot dostopne enote UCD2
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. proizvajalec: povezava s kamero -> demultipleksiranje HEVC -> dekodiranje -> obroč NV12 v skupnem pomnilniku
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. zgradi + registriraj filter (za posameznega uporabnika, brez skrbniških pravic)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. porabi jo
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Filter bere obroč (`LunaBridgeFrames`) in ponavlja najnovejšo sličico pri
25 fps; kadar ne teče noben proizvajalec, oddaja črno, namesto da bi ustavil graf.
Pogodba med obema stranema: `[0..4096)` glave + sloti × (korak × višina × 3/2)
bajtov, magija `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` in
struktura `RingHeader` v filtru morata ostati usklajena.

**Matrika porabnikov (kaj napravo resnično vidi):** ffmpeg/DirectShow ✅ preverjeno.
Porabniki, ki poznajo samo Media Foundation (Chrome, Kamera v sistemu Windows 11), filtra, ki pozna samo
DirectShow, ne vidijo — za to je namenjena pot navidezne kamere MF.

## Razporeditev

```
src/LunaBridge.Core/      kodek UCD2, kontrolna vsota, protobuf, Annex-B, vrste protokola
src/LunaBridge.Mock/      lažni strežnik Luna Ultra (UCD2 + pretakanje medijev)
src/LunaBridge.Mock.Cli/  izvedljiva lažna različica
src/LunaBridge.Probe/     CLI za zagon: preveri resnično kamero (TCP 6666, zajem v živo)
src/LunaBridge.Service/   storitev Windows: povezava s kamero, dekodiranje, obroč sličic, krmilna cev
src/LunaBridge.Client/    krmilna aplikacija WPF (stanje, slika v živo, gimbal)
native/                   filter navidezne kamere DirectShow (C++) + vir Media Foundation
packaging/install/        namestitveni program, posodabljalnik, Set-LunaBridgeQuality.ps1 (kakovost slike storitve)
tests/LunaBridge.Core.Tests/
scripts/                  pomožne skripte za namestitev/odstranitev (storitve, samodejni zagon)
```

## Zasluge

Znanje o protokolu in javni viri:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — kodek BLE/TCP, rokovanje P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — priročnik o protokolu, dokumentacija o sliki v živo in medijih (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — izmerjeni ID-ji ukazov in zajemi.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — shema protobuf skupnosti.

## Podpora

LunaBridge je brezplačen in bo ostal brezplačen. Če vam je prihranil telefon v verigi, mi lahko
kupite kavo — to poganja delo na protokolu:

[![Kupi mi kavo](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licenca

Apache-2.0 — glejte [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
