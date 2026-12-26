# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [**Română**](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Alege unul dintre cele șase stiluri integrate sau importă un fișier .cube. Reglează intensitatea (0–100 %) și aplică stilul camerei virtuale și ieșirii NDI.

**Insta360 Luna Ultra a ta ca o cameră Windows obișnuită — prin Wi-Fi, fără placă de captură, fără HDMI, fără
telefon în buclă.** Imagine *și* control pe PC în același timp, în software-ul pe care îl folosești deja:
gimbal, zoom cu alegerea obiectivului, expunere, balans de alb, înregistrare, urmărire profundă, previzualizare live.

> Proiect independent. Nu este afiliat, susținut sau aprobat de Insta360
> (Arashi Vision Inc.). „Insta360" și „Luna" sunt mărci comerciale ale Arashi Vision Inc.,
> folosite aici doar pentru identificare. Nu se folosește niciun Insta360 SDK.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge pe Windows" width="640">
</p>

## Ce îți oferă

**Camera ta în fiecare aplicație pe care o folosești deja.** Imaginea live este transmisă ca o cameră virtuală
(Media Foundation și DirectShow) și ca sursă NDI — Teams, Zoom, OBS, aplicația Cameră din Windows,
Chrome/Edge, vMix. Fără placă de captură, fără HDMI, fără telefon.

**Control complet de la birou.** Gimbal (panoramare/înclinare), o bară de zoom cu alegerea obiectivului
(grandangular 1–15×, teleobiectiv 4.5–22.5×), o fereastră tele, expunere și balans de alb, pornire/oprire
înregistrare și urmărire profundă — din client, nu din aplicația de telefon a camerei.

**Poziții fixe la o singură apăsare.** Șase presete pe cameră (panoramare, înclinare, pas de zoom și obiectiv
într-unul) pe `Ctrl+1` … `Ctrl+6`, plus un endpoint HTTP local pe care îl pot controla Stream Deck sau Bitfocus Companion.

**Înregistrarea rulează pe cameră, nu pe PC.** Pornire și oprire din client; fișierul ajunge pe cardul propriu
al camerei cu setările configurate acolo, iar imaginea live continuă să ruleze
(măsurat: neschimbat ~30 fps).

**Ultimele secunde nu se pierd.** **Salvează reluarea** (`Ctrl+Shift+R`) scrie pe disc ultimele secunde din
memorie — fără a atinge camera și fără a întrerupe înregistrarea.

**Urmărire verificabilă — și un punct pe care camera îl menține singură.** Pornirea/oprirea se comportă ca o
apăsare pe butonul joystick-ului, iar previzualizarea din aplicație desenează dreptunghiul de urmărire în roșu.
În timpul urmăririi profunde, persoana urmărită este plasată pe una dintre cele **nouă poziții fixe** ale
aplicației Insta360 — sau pe orice punct pe care îl stabilești **în fracțiuni de cadru** (`±0.45`) — iar
**camera le menține acolo cu propria buclă de reglaj**. **Patrularea** panoramează lin între două poziții
salvate; o deplasare manuală sau activarea urmăririi o întrerupe, același buton o reia.

**Baterie, card și temperatură dintr-o privire.** Linia de stare arată ce a raportat cu adevărat camera —
nivel de încărcare, alimentare de la rețea, spațiu liber, timp de înregistrare rămas, temperatura senzorului —
sau „încă nicio raportare de la cameră" în loc de un 0 % inventat, și devine portocalie sub 15 % baterie,
pe un card aproape plin sau un senzor fierbinte.

**Clipuri de pe card fără a-l scoate.** Navigatorul de clipuri (**Înregistrări…**) listează videoclipurile de pe
cardul de memorie al camerei — dată, durată, dimensiune — și le descarcă prin propriul serviciu de fișiere
Wi-Fi al camerei. Nimic de pe card nu este atins: fără ștergere, fără suprascriere.

**O imagine mai clară acolo unde decizi tu.** Scalarea (upscaling) Lanczos, decodarea pe GPU, claritatea
(sharpening) și reducerea zgomotului (denoise) se activează ca profil pe fiecare cameră
(Servicii și conexiune → Calitatea imaginii). Camera trimite 720p prin Wi-Fi; scalarea o singură dată, corect,
înainte ca aplicația să o vadă arată mai bine și consumă mai puțin CPU.

**Trei aranjări — una pentru fiecare sarcină.** *Asistent* pune în față cele trei lucruri pe care le faci de fapt
(înregistrare, salvarea ultimelor secunde, orientarea capului) și pliază tot restul sub *Mai multe*; *Cockpit* este
tabloul complet cu file pentru cameră, imagine, diagnosticare și jurnal; *Studio* păstrează controlul în stânga
și o previzualizare mare în dreapta. **Schema de culori** (Ca Windows, Luminos, Întunecat) este memorată, inclusiv
barele de titlu întunecate.

**Rulează nesupravegheat.** Serviciul se conectează la Wi-Fi-ul salvat al camerei la pornire și repetă conectarea
o dată pe minut cât timp nu sosește nicio imagine; dacă cadrele se blochează minute în șir, reconstruiește sesiunea,
iar un cap parcat este trezit automat.

**Două camere, două adaptoare, două surse.** Fiecare Luna Ultra primește propriul adaptor Wi-Fi și propriul
serviciu — două camere virtuale și două surse NDI, capturate independent. Două unghiuri fără un comutator și
fără un al doilea PC.

**Gratuit și deschis.** Apache-2.0, fără Insta360 SDK, fără cont, fără telemetrie. Windows 10 2004+ sau
Windows 11, 64 biți, **fără instalare .NET** — pachetul își cară propriul runtime. **Ajutorul** din aplicație
funcționează fără internet (ești pe Wi-Fi-ul camerei, până la urmă), iar **Export jurnale (ZIP)** colectează
tot ce are nevoie o cerere de suport într-un singur fișier.

## De ce merită susținut

Luna Ultra este o cameră bună care altfel vorbește doar cu aplicația de telefon a Insta360 — acest proiect
o aduce pe PC. Totul aici a fost măsurat pe hardware real în loc să fie ghicit: fluxul a fost descompus,
comenzile au fost sondate pe cameră, iar cifrele din acest README sunt ceea ce a rezultat (vezi
[Stare](#status)). Este un proiect al unei singure persoane, nu are niciun producător în spate și rămâne
independent în mod intenționat.

Dacă îți economisește o placă de captură, o a doua persoană la cap sau o dublă ratată, poți da ceva înapoi:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — linkul de pe pagina principală a acestui repo.
- **Dă-i o stea și spune altora.** Pentru un astfel de instrument, o stea este reclama.
- **Raportează ce se strică și cum rulează configurația ta.** Un ZIP de jurnale și o descriere bat o
  presupunere — rapoartele de pe alt hardware sunt singurul mod în care cifrele de aici rămân oneste.

Orice aspect tehnic — instalare, protocol, arhitectură, măsurători — este mai jos.


## Descărcare și instalare

Windows 10 2004+ sau Windows 11, 64 biți. **Nu este necesară instalarea .NET** — pachetul
își cară propriul runtime.

1. Descarcă `LunaBridge-<version>-win-x64.zip` din
   [cea mai recentă versiune](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Dezarhivează-l într-un folder permanent și rulează **`Install.cmd`** (o singură solicitare UAC).
3. Conectează-te la punctul de acces Wi-Fi al camerei (`Luna Ultra … OSC`) și pornește **LunaBridge Client** —
   sau apasă **Conectare Wi-Fi** în client. Dacă camera este deja un profil Wi-Fi salvat, serviciul
   se conectează singur la ea de îndată ce pornește și scrie rezultatul în jurnal.

> **Important: o singură conexiune Wi-Fi pe cameră.** LunaBridge se leagă de **un** adaptor Wi-Fi
> (`--if-index`) și menține permanent legătura cu punctul de acces al camerei. Folosește un
> **al doilea** adaptor (un stick Wi-Fi USB) pentru asta și lasă-l exclusiv camerei. Cine
> împerecherează camera prin singurul adaptor Wi-Fi al PC-ului pierde internetul acelui adaptor: Windows
> nu poate fi în același timp în rețeaua ta de acasă/birou și în rețeaua camerei pe același adaptor.
> Vezi [Două camere, două adaptoare](#two-cameras-two-adapters).

Alege camera în aplicația ta:

| Consumator | Dispozitiv |
| --- | --- |
| Teams, aplicația Cameră, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, aplicații Win32 mai vechi | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` pentru camera 2 (NDI; necesită runtime-ul NDI gratuit, vezi [Ieșire NDI](#ndi-output)) |

În client: **Export jurnale (ZIP)** colectează jurnalul interfeței grafice, setările, starea ambelor
camere, informații despre adaptor/rețea și jurnalele serviciului într-un singur fișier pentru cereri de suport.
**Caută actualizări la pornire** (plus *Verifică acum*) preia versiuni noi de pe GitHub, iar
**Dezinstalează** elimină serviciul și camera virtuală. Opțiunea
**Mișcă capul în timp real cât timp este ținut cursorul** face gimbalul să urmeze cursorul direct —
fără ea, capul se mișcă doar când dai drumul.

**Bine de știut:** serviciul se conectează singur la profilul Wi-Fi salvat al camerei la pornire și repetă
conectarea o dată pe minut cât timp nu sosește nicio imagine — astfel camera poate fi pornită mult după PC.
**Conectare Wi-Fi** în client face același lucru la cerere, iar **Ajutor** deschide un ghid în șase pași
în interiorul aplicației; funcționează pe Wi-Fi-ul camerei, unde nu există internet.

Binarele nu sunt semnate, așa că SmartScreen va avertiza o dată — de așteptat.
Instrucțiuni pas cu pas, diagnosticare și dezinstalare: [ghid de instalare (engleză)](../../packaging/install/README-INSTALL.en.md) · [Germană](../../packaging/install/README-INSTALL.md).
Manual de utilizare complet (de la instalare până la dezinstalare, fiecare fereastră și mesaj):
[**Manual de utilizare (PDF)**](../User-Manual.pdf) · [**Bedienungsanleitung (PDF, Deutsch)**](../Bedienungsanleitung.pdf) —
ambele sunt incluse în arhiva de versiune și lângă client în `help\`.

Reconstruirea arhivei de versiune pe cont propriu:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Două camere, două adaptoare

Fiecare Luna Ultra primește **propriul adaptor Wi-Fi** și **propriul serviciu**. Ambele camere răspund pe
`192.168.42.1` — singurul lucru care le deosebește este adaptorul (`ifIndex`) de care este legat serviciul.

1. Conectează prima cameră cu primul adaptor, rulează `Install.cmd` (camera 1 → camera virtuală
   `LunaBridge Virtual Camera`).
2. Conectează a doua cameră cu al doilea adaptor, apoi rulează
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **cu drepturi de administrator**
   (camera 2 → `LunaBridge 2 Virtual Camera`).
3. În clientul LunaBridge alege camera în partea de sus: rândul **Adaptor Wi-Fi** arată pe ce
   rețea se află *această* cameră (`WLAN 4 (ifIndex 46)`), astfel încât două camere nu pot fi confundate.

Dacă două camere împart un singur adaptor, împerecherea eșuează sau legătura video cade — fiecare cameră are nevoie
de propria conexiune.

## Ieșire NDI

Fiecare serviciu își anunță imaginea și ca **sursă NDI** în rețea — fără software suplimentar, fără
un al doilea flux de la cameră:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Prefixul cu numele mașinii provine din runtime-ul NDI, nu din LunaBridge. Necesită runtime-ul NDI
gratuit (NDI 5 sau 6, de la ndi.video) pe mașina care rulează serviciul; fără el, serviciul rulează
neschimbat, iar linia **NDI:** din client afișează `runtime not found` — un buton **Descarcă runtime-ul NDI**
de lângă acea linie deschide pagina oficială. Fără niciun receptor conectat,
serviciul nu copiază niciun cadru și nu trimite nimic — inelul este citit abia după ce se conectează un receptor.
`--no-ndi` dezactivează ieșirea, `--ndi-name` o redenumește (programul de instalare: `-NoNdi`, `-NdiName`). Detalii:
secțiunea 17 din manual. Receptorii NDI trebuie să caute în LAN/WLAN-ul normal — nu în subrețeaua AP izolată a camerei
`192.168.42.0/24`.

## Calitatea imaginii (scalare, decodare pe GPU, claritate)

Proiectare, măsurători și ce a fost lăsat deoparte: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Camera trimite 720p prin Wi-Fi; serviciul decodează HEVC și scrie cadre NV12 în inelul
partajat din care citesc camera virtuală și NDI. **Cum** se întâmplă asta este o setare a serviciului, nu o
cale de cod fixă:

| Comutator de serviciu | Valori | Implicit |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamentul vechi) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | geometrie publicată (inel, cameră virtuală, NDI) | `1280` / `720` |

**Notă practică despre `--hwdec cuda`:** cu decodare hardware, cadrele decodate sunt copiate înapoi din
VRAM în RAM-ul sistemului (`hwdownload`) înainte de a ajunge în inelul partajat `LunaBridgeFrames` și la NDI. Pe un
iGPU slab, două camere care rulează `--hwdec` înseamnă că această recitire se face de două ori pe același bus PCIe — pentru
720p30, decodarea pur CPU (`off`) poate da o încărcare mai mică a bus-ului și rate de cadre mai constante decât `--hwdec`.

Totul se întâmplă în interiorul procesului copil ffmpeg (lanțul `-vf` și opțiunile hwaccel). Nicio
dependență nativă nouă, nicio memorie GPU în inel: ffmpeg scrie în continuare exact un cadru NV12 de
dimensiunea țintă în `pipe:1`.

**Valorile implicite reproduc comportamentul vechi octet cu octet.** Un test unitar compară lista completă
de argumente a `VideoPipelineOptions.Default` cu cea fixată anterior, astfel încât „nimic
selectat" nu poate schimba în tăcere imaginea.

### Ce aduce (măsurat pe mașina de dezvoltare, HEVC 720p → 1080p, timp CPU pe cadru)

| Cale | CPU/cadru |
|---|---|
| passthrough 720p (fără scalare) | ~1.2 ms |
| CPU `scale` bilinear *(calea veche)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ upload/download) | 0.9 ms |
| Decodare NVDEC + `scale_cuda` | 0.53 ms |
| decodare software + CPU lanczos | 8.5 ms |

Două note oneste. Scalarea nu inventează detalii — sursa rămâne 720p, iar câștigul este *un* pas bun
de scalare cu Lanczos în loc de un al doilea, ieftin, în interiorul Teams sau OBS, plus claritate CAS
împotriva moliciunii pe care o lasă compresia Wi-Fi. Iar ieșirea 1440p/2160p face imaginea
mai mare, nu mai bună.

### Comutarea

* **În client:** *Servicii și conexiune → Calitatea imaginii serviciului*, alege un profil, **Aplică**. Butonul
  apelează `Set-LunaBridgeQuality.ps1`, care rescrie doar indicatorii de calitate din înregistrarea
  serviciului (`sc.exe config`) și repornește serviciul. Înregistrarea camerei virtuale nu este
  niciodată atinsă — recrearea ei ar lăsa intrări duplicate în Teams și Zoom. Cardul de stare
  arată sub **Calitate imagine:** ce raportează serviciul; un serviciu prea vechi pentru a cunoaște câmpul
  nu raportează nimic, iar aplicația spune asta în loc să ghicească.
* **Într-un terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` elimină toate opțiunile, `-DryRun` doar afișează, `-NoRestart` scrie fără a reporni.
* **În momentul instalării sau actualizării:** `Install-LunaBridge.ps1` acceptă aceiași parametri (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); o
  actualizare fără ei păstrează ce avea deja serviciul.

Windows solicită drepturi (UAC) pentru schimbarea profilului, deoarece înregistrarea serviciului se află în
`HKLM\SYSTEM\CurrentControlSet\Services`. Profilul se află și el acolo, așa că supraviețuiește actualizărilor și
dispare odată cu serviciul la dezinstalare.

### De ce camera virtuală urmează

`--width/--height` era odată o capcană: inelul și filtrul DirectShow erau fixate la 1280x720, așa că un
inel mai mare însemna că fiecare cadru era citit ca o felie deplasată (scări diagonale, imagini-fantomă, crominanță
în planul de luminanță = tonuri de gri). Atât filtrul DirectShow, cât și sursa Media Foundation preiau acum
geometria din **antetul inelului** și anunță exact ce produce serviciul, cu revenire
la 1280x720 cât timp nu rulează niciun inel.

## De ce este posibil

Camera vorbește propriul protocol Bluetooth și Wi-Fi. Ceea ce construiește acest proiect este
**partea Windows**: un serviciu de fundal care deține legătura cu camera și un dispozitiv
cameră virtuală care o consumă.

## Arhitectură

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

* **Serviciu de control** — producătorul. Deține legătura radio, face handshake-ul UCD2,
  demultiplexează cadrele media de tip 1, decodează, scrie cadrele într-un buffer
  inelar partajat.
* **Filtrul camerei virtuale** — un filtru sursă DirectShow subțire înregistrat cu
  `regsvr32`. Rulează în procesul aplicației consumatoare și citește cadrele din
  bufferul inelar. Este același model folosit de OBS Virtual Camera și de aceea
  camera apare în fiecare consumator DirectShow.
* **Pipeline video** — pasul de decodare este un proces copil ffmpeg, configurat de
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Indicatorii săi sunt setări ale serviciului
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); valorile implicite sunt
  pipeline-ul fixat anterior, verificat de un test unitar. Clientul le comută în
  *Servicii și conexiune → Calitatea imaginii serviciului* prin `Set-LunaBridgeQuality.ps1`.

**Rețea:** un **al doilea adaptor Wi-Fi dedicat** se conectează la AP-ul camerei și
poartă o rută `192.168.42.0/24`, astfel încât adaptorul principal păstrează internetul/LAN-ul.

## Stare

| Fază | Domeniu | Stare |
| --- | --- | --- |
| 0 | Codec UCD2, sumă de control, server mock de cameră, teste de protocol | ✅ finalizat |
| 1 | Bootstrap BLE (trezire, handshake P-256/AES-GCM, credențiale Wi-Fi) | ✅ verificat (cameră reală) |
| 2 | Conectare Wi-Fi pe al 2-lea adaptor + sesiune TCP | ✅ verificat (cameră reală) |
| 3 | Pornire live, demux HEVC, verificare cu camera reală | ✅ verificat (cameră reală) |
| 4 | Decodare în cadre, inel în memorie partajată | ✅ verificat (cameră reală, 720p30) |
| 5 | Filtru de cameră virtuală DirectShow | ✅ verificat (cameră reală, captură ffmpeg) |
| 6 | Împachetare serviciu, configurare, canal de control | ✅ serviciu Windows instalat, live 720p30 |
| 7 | Refacere GUI, live automat la conectare, glisoare gimbal, program de instalare | ✅ finalizat (pachet 0.1.0 lansat) |
| 8 | A doua cameră (un serviciu pe adaptor), export jurnale (ZIP), actualizare automată, dezinstalare din GUI, glisor live | ✅ finalizat (pachet 1.1.0) |
| 9 | Conectare Wi-Fi automată la pornirea serviciului, buton de reconectare Wi-Fi, ajutor în aplicație, manuale ca PDF în arhivă | ✅ finalizat (1.1.5) |
| 10 | Repetarea conectării Wi-Fi la fiecare minut cât timp nu sosește nicio imagine (camera poate fi pornită mai târziu) | ✅ finalizat (1.1.6) |
| 11 | Coruperea imaginii de la camera virtuală: serviciul scalează la dimensiunea inelului, filtrul verifică antetul inelului și returnează negru în loc de o imagine deplasată | ✅ finalizat (1.1.7) |
| 12 | Blocajul se vindecă singur: minute fără cadre, serviciul reconstruiește singur sesiunea | ✅ finalizat (1.1.8) |
| 13 | Program de instalare: `-WlanSsid` cu spații nu mai strică camera 1, iar `--if-index` supraviețuiește înregistrării serviciului | ✅ finalizat (1.1.9) |
| 14 | Scalare care păstrează raportul de aspect în inel (bare negre în loc de o imagine întinsă) | ✅ finalizat (1.1.10) |
| 15 | Împerecherea BLE se finalizează în loc să se întrerupă cu `eroare` | ✅ finalizat (1.1.11) |
| 16 | Legarea adaptorului supraviețuiește unei reporniri (GUID de interfață în loc de numărul adaptorului) | ✅ finalizat (1.1.12) |
| 17 | Bară de zoom și alegerea obiectivului (grandangular 1–15×, teleobiectiv 4.5–22.5×), fereastră tele | ✅ finalizat (1.1.13) |
| 18 | Controlul camerei de pe PC: înregistrare, urmărire profundă, previzualizare live în aplicație și numele fișierului unei înregistrări | ✅ finalizat (1.1.14) |
| 19 | Camera virtuală supraviețuiește unei reporniri a serviciului (inelul învechit este înlocuit în loc ca dispozitivul să moară) | ✅ finalizat (1.1.15) |
| 20 | Ieșire NDI: fiecare serviciu își anunță imaginea ca proprie sursă NDI (OBS/DistroAV, vMix) | ✅ finalizat (1.1.15) |
| 21 | Calitatea imaginii la serviciu: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometrie din antetul inelului, profiluri în client | ✅ finalizat (1.2.3) |
| 22 | Control studio: șase presete PTZ (client, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, cadre tally de înregistrare și NDI | ✅ finalizat (1.2.4) |
| 23 | Telemetrie hardware: baterie, funcționare de la rețea, spațiu pe card, timp de înregistrare rămas și temperatură în linia de stare și în `/api/status` | ✅ finalizat (1.2.4) |
| 24 | Legarea adaptorului, runda a doua: legătura re-rezolvă GUID-ul interfeței înainte de **fiecare** tentativă de conectare (măsurat 2026-12-05: același dongle s-a mutat de la ifIndex 19 la 20, legătură moartă până la repornirea serviciului); un `--if-index` fără adaptor Wi-Fi este respins în loc să moară cu "An invalid argument" | ✅ finalizat (1.2.4) |
| 25 | Legarea profilului în asistentul de configurare: **Leagă profilul doar de această placă** scrie profilul Wi-Fi al camerei exclusiv pe adaptorul selectat (`interface=`, `user=all`, `autoSwitch=false`) și îl șterge de pe toate celelalte adaptoare wireless (măsurat 2026-12-05: adaptorul de internet nu mai are niciun profil Luna după aceea, ambele fluxuri din nou la 30 fps) | ✅ finalizat (1.2.4) |
| 26 | Adaptoarele virtuale Wi-Fi Direct nu mai sunt oferite în lista de adaptoare (se raportează ca wireless, dar nu pot purta niciodată un profil), iar legarea profilului curăță raportat la adaptorul **selectat** în loc de GUID-ul stocat — altfel adaptorul legat anterior păstra profilul camerei | ✅ finalizat (1.2.4) |
| 27 | Comutatoarele de geometrie acționează prin propriul buton **Aplică geometria** (înainte nu scriau nimic până nu apăsai Aplică din blocul de calitate, ceea ce părea „fără funcție"), iar un slot de preset cu nume nu mai închide clientul (un `{}` într-un model de format arunca o excepție la desenare) | ✅ finalizat (1.2.5) |
| 28 | Navigator de clipuri: butonul **Înregistrări…** listează videoclipurile de pe cardul de memorie al camerei (`GET_FILE_LIST` cmd 13 prin sesiunea **activă** a serviciului, `.mp4` + `.lrv` comasate într-o singură înregistrare), preia dimensiunea printr-un antet range (`HEAD` răspunde `405`), descarcă unul după altul prin serviciul de fișiere al camerei și lasă un fișier întrerupt ca `.part` în loc să dea un MP4 pe jumătate drept complet (măsurat 2026-12-06: 53.4 MB exact la nivel de octet, `cmd 38` a rămas tăcut → dată din numele fișierului) | ✅ finalizat (1.2.6) |
| 29 | Patrulare și decalaj de urmărire: mișcare lină între două sloturi de preset (pași de 100 ms din timpul efectiv scurs, o pauză forțată este ignorată, patrularea se oprește la orice deplasare manuală și când urmărirea se activează) plus un decalaj de încadrare în **fracțiuni de cadru** (±0.45) în timpul urmăririi profunde (`/api/patrol/*`, `Patrol`/`TrackingOffset` în `/api/status`) | 🟡 patrularea măsurată pe cameră (2026-12-06: capul se mișcă constant 0 ↔ 47° în ~9 s = 6°/s, 3 s staționare la fiecare capăt, un ciclu 22 s, `/api/patrol/start` și `/stop` ambele `200`) — decalajul de urmărire a fost **refăcut în 1.2.8**: punctul nu mai este urmărit de o buclă de unghi pe partea clientului (care tremura), ci este setat pe camera însăși (`cmd 244 SET_PRESET_COMPOSITION`, un punct pentru **centrul** persoanei plus marcajul aplicației `0.0591 × 0.1051`), pe care apoi camera îl menține cu propria buclă; nouă poziții fixe ca în aplicație, glisoare libere în fracțiuni de cadru; măsurat pe dispozitiv 2026-12-07 (țintă `0.267/0.447` → centrul subiectului `0.295/0.454`, rândul de sus limitat la marginea cadrului pentru o persoană înaltă) (1.2.8) |
| 30 | Reluare instantanee pe PC: ultimele secunde stau în memoria serviciului și sunt scrise într-un clip la apăsarea unui buton (`--replay-seconds`, butonul **Salvează reluarea** sau `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` în `/api/status`); remux la MP4/hvc1 fără re-codare | ✅ declanșat pe cameră (2026-12-06, `--replay-seconds 15`): clipul are 14.95 s / 448 cadre și se decodează fără erori (hvc1, 1280×720, 29.97 fps); făcând asta a apărut o defecțiune în logica bufferului, acum corectată — `Take()` începea de la cel mai nou keyframe în loc de cel mai vechi din fereastră, așa că clipul avea doar 0.0 s / 1.3 s (1.2.8) |

| 31 | Interfață: trei aranjări (**Asistent** — trei butoane mari în față, restul sub *Mai multe* —, **Cockpit** — tabloul complet cu file pentru cameră/imagine/diagnosticare/jurnal —, **Studio** — control în stânga, previzualizare mare în dreapta), o **schemă de culori** (sistem/luminos/întunecat, bare de titlu întunecate, aplicată înainte de prima fereastră) și **Resetare la valorile implicite** în fiecare fereastră de setări (doar câmpurile acelei ferestre, legătura cu camera păstrată, scrisă doar la *Salvare*) | ✅ finalizat (1.2.8) |
| 32 | Cuplare și legare WLAN: după împerechere, profilul WLAN Windows al camerei este legat de **exact un** adaptor și eliminat de pe toate celelalte; un profil de cameră străin pe adaptorul țintă este raportat în loc să fie folosit în tăcere (ambele camere sunt `192.168.42.1`, doar adaptorul le deosebește); succesul este decis prin recitirea depozitului de profiluri, deoarece netsh raportează „cu succes" chiar și când nu s-a salvat nimic. Două defecte de interfață corectate odată cu asta: schimbarea camerei re-leagă previzualizarea (înainte, camera anterioară continua să deseneze în imaginea partajată în timp ce cea nouă nu avea încă stare — imaginea camerei 2 în profilul camerei 1 în timp ce serviciul ei era oprit), iar **Export jurnale** se află acum și în subsol lângă *Caută actualizări* și *Dezinstalează* (accesibil în toate cele trei aranjări) | ✅ finalizat (1.2.9) |

Fazele 0–5 sunt verificate pe un Luna Ultra real: bootstrap BLE și conectare Wi-Fi pe
hardware real, apoi demux HEVC live, decodare (720p30) în
inelul partajat și o captură ffmpeg de la camera virtuală DirectShow.

**Mai multe camere funcționează:** fiecare cu propriul serviciu pe propriul adaptor — vezi
[Două camere, două adaptoare](#two-cameras-two-adapters); proiectare în
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Când imaginea sosește strâmbă sau fără culoare

Scări diagonale, imagini-fantomă deplasate de mai multe ori, tonuri de gri cu o nuanță de culoare: aceasta nu este
o problemă de format OBS, iar dialogul de proprietăți al camerei nu o poate rezolva. Cauza este o **neconcordanță
de geometrie între inel și cine îl citește**: un cititor care presupune altă dimensiune (sau alt pas de rând)
decât scrie de fapt inelul citește fiecare cadru ca o felie greșită.

De la corectarea scalării:

- ffmpeg scalează fluxul **păstrând raportul de aspect** la dimensiunea inelului
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), astfel încât imaginea rămâne
  corectă chiar când camera livrează altceva. Un flux care nu este 16:9 primește **bare negre**
  adăugate; până la 1.1.8 era întins în schimb (imagine distorsionată, raportat 1 dec 2026). Claritatea
  urmează dimensiunea fluxului; serviciul înregistrează în jurnal un `Hinweis` cu ambele dimensiuni și direcția barelor prima
  dată când acestea diferă.
- Filtrul citește antetul inelului și, începând cu 1.2.1, anunță **exact dimensiunea pe care o scrie inelul**
  (cu revenire la 1280×720 cât timp nu rulează niciun inel). Dacă antetul tot nu corespunde cu ce oferă filtrul,
  acesta returnează **negru** și înregistrează în jurnal motivul în loc să afișeze o imagine deplasată. O dimensiune schimbată
  prin `--width/--height` intră astfel în vigoare fără a reinstala camera.

Verificare pe mașina testerului:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Două procese `lunabridge-service.exe` (unul în sesiunea 0 ca serviciu, unul pornit manual în
sesiunea 1) scriu în același inel și produc cadre rupte cu benzi deplasate — aceasta nu este o
problemă de geometrie, ci o funcționare dublă.

## Compilare și testare

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Igiena sesiunii (de ce gimbalul rămâne treaz)

Capul se parchează - privește în jos, imagine plată/gri - ori de câte ori nimic nu îl ține: acesta este
starea de așteptare a camerei, iar pe firmware-ul actual un simplu start-live nu îl mai
desfășoară. Așa că serviciul

* trimite **cmd 118 `{1:5}`** înainte de fiecare start-live (din nou după fiecare reconectare) și nu
  trimite niciodată **118 `{1:1}`**, care este semnalul „fold for album" al aplicației;
* detectează singur starea parcată din cadrele decodate: `ParkedFrameDetector` urmărește
  dispersia luminanței și, după ~50 de cadre plate, trezește din nou capul și repornește live
  (limitat la o încercare la 15 s; `--no-rewake` îl dezactivează);
* trimite **cmd 2** (stop live) la o închidere curată, așa cum părăsește aplicația o sesiune.

Camera se parchează totuși singură pe baza temporizatorului propriu **Auto Power Off** de îndată ce nu rulează
nicio sesiune — setează-l la *Niciodată* pe dispozitiv dacă capul trebuie să rămână afară.

## Rulează camera mock (fără hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Rulează camera virtuală (fără hardware)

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

Filtrul citește inelul (`LunaBridgeFrames`) și repetă cel mai nou cadru la
25 fps; fără niciun producător care rulează, livrează negru în loc să blocheze graficul.
Contractul dintre cele două părți: `[0..4096) header + slots × (stride × height × 3/2)`
octeți, magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` și
structura `RingHeader` din filtru trebuie să rămână sincronizate.

**Matrice de consumatori (ce vede de fapt dispozitivul):** ffmpeg/DirectShow ✅ verificat.
Consumatorii doar Media Foundation (Chrome, Camera din Windows 11) nu văd un
filtru doar DirectShow — pentru asta există calea de cameră virtuală MF.

## Structură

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

## Credite

Cunoștințe de protocol și referințe publice:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — codec BLE/TCP, handshake P-256 + AES-GCM (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — manual de protocol, documentație live-view și media (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — ID-uri de comandă măsurate și capturi.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — schemă protobuf comunitară.

## Suport

LunaBridge este gratuit și va rămâne gratuit. Dacă te-a scutit de un telefon în buclă, îmi poți
cumpăra o cafea — asta ține munca de protocol în mișcare:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licență

Apache-2.0 — vezi [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.