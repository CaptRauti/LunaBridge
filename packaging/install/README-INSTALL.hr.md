# LunaBridge — instalacija na Windows računalu

[Български](README-INSTALL.bg.md) | [**Hrvatski**](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge pretvara **Insta360 Luna Ultra** u običnu Windows kameru. Računalo
povlači prijenos uživo s kamere preko Wi-Fi-ja, dekodira ga na GPU-u i
objavljuje na **dva** mjesta:

| Put kamere | Naziv u aplikacijama | namijenjeno za |
|---|---|---|
| **Media Foundation** (moderna virtualna kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, aplikacija Kamera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, starije Win32 aplikacije |

Oba prikazuju istu sliku. Odaberite onaj koji vaša aplikacija nudi.

---

## 1. Preduvjeti

* Windows 10 **verzija 2004 ili novija** (build 19041) ili Windows 11 — starije verzije nemaju
  virtualnu Media Foundation kameru
* 64-bitno računalo, ~1 GB slobodno na C:
* Administratorska prava **samo za instalaciju** (Windows usluga + COM registracija)
* Kamera uključena, računalo povezano s **vlastitim Wi-Fi-jem** kamere (`Luna Ultra … OSC`)
* .NET nije potreban — aplikacije donose vlastiti runtime

> **Windows upozorava pri pokretanju:** datoteke nisu potpisane (nema
> certifikata za potpisivanje koda). SmartScreen prijavljuje „nepoznatog izdavača“ — „Više informacija“ →
> „Ipak pokreni“. To je očekivano.

## 2. Instalacija

1. Raspakirajte ZIP u **trajnu** mapu, npr. `C:\Temp\LunaBridge-<Version>`
   (instalacija izravno iz ZIP-a radi, ali tada podaci za deinstalaciju
   pokazuju u privremenu mapu).
2. Dvokliknite **`Install.cmd`** → potvrdite UAC upit.
3. Pričekajte dok ne završi (`=== installation succeeded ===`). Zapisnik se ispisuje
   u `C:\ProgramData\LunaBridge\install.log`.

Što instalater radi:

| Korak | Cilj |
|---|---|
| Kopiranje | `C:\ProgramData\LunaBridge` (`app\` usluga, `client\` sučelje, `bin\ffmpeg.exe`, filtar, MF DLL) |
| Registracija | Media Foundation kamera + DirectShow filtar, za cijelo računalo u `HKLM\SOFTWARE\Classes\CLSID` |
| Usluga | Windows usluga `LunaBridge`, automatsko pokretanje, ponovno pokretanje nakon pada, zapisnik `service.log` |
| Prečaci | Izbornik Start + radna površina → `LunaBridge-Client` |
| Unos | „Aplikacije i značajke“, moguće deinstalirati iz Windows postavki |

IP kamere nije `192.168.42.1`? Tada u naredbenom retku:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Sve poruke prate jezik prikaza sustava Windows. Prisilno ga postavite s
`-Language de` ili `-Language en`. Isto vrijedi za provjeru:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Kvaliteta slike (neobavezno)

Prema zadanim postavkama usluga isporučuje **720p bez filtara** — točno onakvu sliku kakvu ste imali prije. Ako
želite više, to možete navesti tijekom instalacije (time se postavljaju samo zastavice kvalitete usluge):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Preklopke: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Ažuriranje bez ovih preklopki zadržava postojeću postavku.** Promjena
kasnije radi u svakom trenutku u klijentu putem **Usluge i veza → Kvaliteta slike usluge** (ista
skripta `Set-LunaBridgeQuality.ps1`, jedan UAC upit, usluga se ponovno pokreće). Pojedinosti: priručnik §18.

### Druga kamera (neobavezno)

Svaka kamera treba **vlastiti Wi-Fi adapter** — Windows ne može istovremeno biti u vašoj kućnoj/uredskoj mreži
i u mreži kamere na istom adapteru. Tko kameru upari preko
jedinog Wi-Fi adaptera računala, gubi internet tog adaptera.

1. Povežite drugi Wi-Fi adapter s mrežom druge kamere (`Luna Ultra … OSC`).
2. Pokrenite **`Zweite-Kamera.cmd`** iz ove mape (jedan UAC upit). Pita za indeks adaptera
   — Enter uzima 46. Klijent prikazuje indeks u retku **Wi-Fi adapter**, ili pokrenite
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 pojavljuje se kao **`LunaBridge 2 Virtual Camera`** (DirectShow) odn. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Odaberite kameru na vrhu klijenta —
   redak **Wi-Fi adapter** tada prikazuje mrežu *te* kamere (`WLAN 4 (ifIndex 46)`).

Također u klijentu: **Pomoć** (kratki vodič unutar aplikacije plus PDF-ovi iz paketa — radi
bez interneta, tj. i u Wi-Fi-ju kamere), **Izvezi zapise (ZIP)** za slučajeve podrške (zapisnik,
postavke, status obiju kamera, podaci o adapteru/mreži, zapisnici usluge), **Provjeri ažuriranja pri
pokretanju** s *Provjeri sada*, i **Deinstaliraj** za uslugu i virtualnu kameru.

## 3. Povezivanje kamere

1. Uključite kameru (njezin OSC Wi-Fi pokreće se tek tada). Povežite računalo s Wi-Fi-jem
   `Luna Ultra … OSC` **jednom ručno** — tada Windows stvara profil, a samo
   postojeći profil usluga kasnije može koristiti.
2. Pokrenite **`LunaBridge-Client`** (prečac na radnoj površini). **Usluga se pri
   pokretanju sama povezuje sa spremljenim Wi-Fi-jem kamere** i ishod zapisuje u zapisnik, npr.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Ako
   ne uspije, zapisnik sadrži upozorenje s objašnjenjem jednostavnim jezikom, npr.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` ili
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (poruke usluge su na njemačkom).
3. Ako veza **kasnije prekine**, pritisnite **`Poveži Wi-Fi`** u klijentu — bez Windowsovih Wi-Fi
   postavki. To ipak zahtijeva mrežu koja je **jednom ručno uparena**. No ne morate
   pritiskati ništa: **sve dok ne stigne slika, usluga ponavlja povezivanje svake
   minute** (isključite to s `--wlan-retry-sec 0`). Tako kameru možete uključiti kasnije — usluga
   je sama dohvaća i zapisuje
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Redci na vrhu prikazuju stanje: **Usluga**, **Upravljački kanal**, **Video** (fps, sličice),
   **Kut glave**, **Wi-Fi adapter** (`WLAN 4 (ifIndex 46)`) i **Kamera**. Pokraj njih nalaze se
   gumbi **Poveži**, **Pokreni/Zaustavi uslugu**, **Ponovno pokreni/Zaustavi video**, klizači glave kamere i
   **Pomoć** (kratki vodič unutar aplikacije, plus PDF-ovi iz ovog paketa).

## 4. Odabir kamere u aplikaciji

* **Teams / aplikacija Kamera / preglednik:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** izvor „Video Capture Device“ → `LunaBridge Virtual Camera`

Zadane vrijednosti (mogu se podesiti u dijalogu svojstava DirectShow): svjetlina 116,
kontrast 128, zasićenje 128. Vrijednosti se nalaze u
`C:\ProgramData\LunaBridge\procamp.txt` i preživljavaju ponovna pokretanja.

U **OBS-u** postoji i „Configure Video“ s formatom/brzinom — nepotrebno za
LunaBridge: pregovaranje uvijek daje NV12 u veličini kamere (pa padajući izbornici za format i brzinu
prikazuju 0 unosa). Slika stiže onako kako je konfigurirana.

## 5. Provjera i dijagnostika

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Prikazuje status usluge, registracije, datoteke i posljednje retke zapisnika usluge.
Za potpunu provjeru sadržaja uključujući SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Korisna mjesta kada nešto nije u redu:

* `C:\ProgramData\LunaBridge\install.log` — što je instalater učinio
* `C:\ProgramData\LunaBridge\service.log` — stanje, pokušaji povezivanja, pogreške
* Preglednik događaja → Windows zapisnici → Sustav → izvor `Service Control Manager`

**Kamera se ne pojavljuje?** Ponovno pokrenite uslugu
(`Restart-Service LunaBridge` u naredbenom retku s administratorskim pravima) i ponovno pokrenite
aplikaciju. Teams/Chrome ponekad drže virtualnu kameru zaključanom nakon izlaza.

## 6. Deinstalacija

`Uninstall.cmd` (potvrdite administratorska prava) ili Windows postavke → Aplikacije → „LunaBridge“.
Uklanja uslugu, obje registracije i prečace.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Zapisnici, `procamp.txt` i postavke prema zadanim postavkama ostaju — praktično ako želite samo
ponovno instalirati.

## 7. Poznata ograničenja ove verzije

* Nema potpisivanja koda → SmartScreen upozorenje za instalater, a aplikacije navode
  kameru pod nepoznatim proizvođačem.
* **Istovremeni prijenos i pretpregled zaslona kamere** još je otvoreni cilj
  projekta (Android aplikacija kamere može oboje); u Wi-Fi načinu rada LunaBridge samo
  prenosi.
* Samo 64-bitni Windows; virtualna kamera zahtijeva Windows 10 2004+.
* **Kvaliteta slike** čita se pri **pokretanju usluge**: njezina promjena zahtijeva ponovno pokretanje usluge
  (nekoliko sekundi bez slike). Brojke za upscaling/GPU jesu ffmpeg mjerenja na
  kandidatskim lancima obrade, ne mjerene kroz prsten; `vulkan` je implementiran, ali nemjeren na
  NVIDIA računalu.
* Jedno računalo po sesiji kamere: dok LunaBridge radi, aplikacija na telefonu ne bi trebala
  istovremeno prenositi.
