# LunaBridge — Namestitev na računalnik z Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [**Slovenščina**](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge spremeni **Insta360 Luna Ultra** v običajno kamero Windows. Računalnik
prenese živi pretok s kamere prek omrežja Wi-Fi, ga dekodira na grafični procesni enoti in
objavi na **dveh** mestih:

| Pot kamere | Ime v programih | namenjeno za |
|---|---|---|
| **Media Foundation** (sodobna navidezna kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, aplikacija Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, starejši programi Win32 |

Obe prikazujeta isto sliko. Izberite tisto, ki jo ponuja vaš program.

---

## 1. Zahteve

* Windows 10 **2004 ali novejši** (build 19041) ali Windows 11 — starejše različice ne
  podpirajo navidezne kamere Media Foundation
* 64-bitni računalnik, ~1 GB prostora na C:
* Skrbniške pravice **samo za namestitev** (storitev Windows + registracija COM)
* Kamera vklopljena, računalnik povezan z **lastnim omrežjem Wi-Fi** kamere (`Luna Ultra … OSC`)
* .NET ni potreben — programi prinašajo svoje izvajalno okolje

> **Windows ob zagonu opozori:** datoteke niso podpisane (ni certifikata za
> podpisovanje kode). SmartScreen javi »neznan založnik« — »Več informacij« →
> »Zaženi vseeno«. To je pričakovano.

## 2. Namestitev

1. Razpakirajte ZIP v **trajno** mapo, npr. `C:\Temp\LunaBridge-<Version>`
   (namestitev naravnost iz ZIP-a deluje, vendar potem podatki za odstranitev
   kažejo v začasno mapo).
2. Dvokliknite **`Install.cmd`** → potrdite poziv UAC.
3. Počakajte, da se konča (`=== installation succeeded ===`). Dnevnik se zapiše
   v `C:\ProgramData\LunaBridge\install.log`.

Kaj naredi namestitveni program:

| Korak | Cilj |
|---|---|
| Kopiranje | `C:\ProgramData\LunaBridge` (`app\` storitev, `client\` vmesnik, `bin\ffmpeg.exe`, filter, DLL MF) |
| Registracija | Kamera Media Foundation + filter DirectShow, sistemsko v `HKLM\SOFTWARE\Classes\CLSID` |
| Storitev | Storitev Windows `LunaBridge`, samodejni zagon, ponovni zagon ob sesutju, dnevnik `service.log` |
| Bližnjice | meni Start + namizje → `LunaBridge-Client` |
| Vnos | »Aplikacije in funkcije«, odstranljivo iz nastavitev Windows |

IP kamere drugačen od `192.168.42.1`? Potem v ukaznem pozivu:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Vsa sporočila sledijo jeziku prikaza sistema Windows. Prisilite ga z
`-Language de` ali `-Language en`. Enako za preverjanje:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Kakovost slike (izbirno)

Storitev privzeto zagotavlja **720p brez filtrov** — natanko taka slika, kot ste jo imeli prej. Če
želite več, lahko to nastavite ob namestitvi (to nastavi samo zastavice kakovosti storitve):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Stikala: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Posodobitev brez teh stikal ohrani obstoječo nastavitev.** Spreminjanje
pozneje je mogoče kadarkoli v odjemalcu prek **Storitve in povezava → Kakovost slike storitve** (ista
skripta `Set-LunaBridgeQuality.ps1`, en poziv UAC, storitev se znova zažene). Podrobnosti: priročnik §18.

### Druga kamera (izbirno)

Vsaka kamera potrebuje **svoj adapter Wi-Fi** — Windows ne more biti hkrati v vašem domačem/pisarniškem omrežju
in v omrežju kamere na istem adapterju. Kdor kamero seznani prek
edinega adapterja Wi-Fi na računalniku, izgubi internet tega adapterja.

1. Povežite drugi adapter Wi-Fi z omrežjem druge kamere (`Luna Ultra … OSC`).
2. Zaženite **`Zweite-Kamera.cmd`** iz te mape (en poziv UAC). Vpraša za indeks adapterja
   — Enter prevzame 46. Odjemalec prikaže indeks v vrstici **Adapter Wi-Fi**, ali pa zaženite
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 se prikaže kot **`LunaBridge 2 Virtual Camera`** (DirectShow) oz. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Izberite kamero na vrhu odjemalca —
   vrstica **Adapter Wi-Fi** nato prikaže omrežje *te* kamere (`WLAN 4 (ifIndex 46)`).

V odjemalcu je tudi: **Pomoč** (kratek vodnik v programu in PDF-i iz paketa — deluje
brez interneta, torej tudi v omrežju Wi-Fi kamere), **Izvozi dnevnike (ZIP)** za primere podpore (dnevnik,
nastavitve, stanje obeh kamer, podatki o adapterju/omrežju, dnevniki storitve), **Ob zagonu preveri
posodobitve** z *Preveri zdaj* in **Odstrani** za storitev in navidezno kamero.

## 3. Povezovanje kamere

1. Vklopite kamero (njeno omrežje Wi-Fi OSC se zažene šele tedaj). Povežite računalnik z omrežjem Wi-Fi
   `Luna Ultra … OSC` **enkrat ročno** — tedaj Windows ustvari profil in le
   obstoječi profil lahko storitev pozneje uporabi.
2. Zaženite **`LunaBridge-Client`** (bližnjica na namizju). **Storitev se ob zagonu sama
   poveže s shranjenim omrežjem Wi-Fi kamere** in izid zapiše v dnevnik, npr.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Če
   ne uspe, je v dnevniku opozorilo s preprostim namigom, npr.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` ali
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (sporočila storitve so v nemščini).
3. Če povezava **pozneje pade**, pritisnite **`Poveži Wi-Fi`** v odjemalcu — brez
   nastavitev Wi-Fi v sistemu Windows. To še vedno zahteva omrežje, ki je bilo **enkrat seznanjeno ročno**. Ni pa
   treba pritisniti ničesar: **dokler ne prispe slika, storitev ponovi povezovanje vsako
   minuto** (izklopite z `--wlan-retry-sec 0`). Tako lahko kamero vklopite pozneje —
   storitev jo sama pridobi in zapiše
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Vrstice na vrhu prikazujejo stanje: **Storitev**, **Krmilni kanal**, **Slika** (fps, sličice),
   **Kot glave**, **Adapter Wi-Fi** (`WLAN 4 (ifIndex 46)`) in **Kamera**. Poleg njih so
   gumbi **Poveži**, **Zaženi/Ustavi storitev**, **Znova zaženi/Ustavi sliko**, drsniki glave kamere in
   **Pomoč** (kratek vodnik v programu in PDF-i iz tega paketa).

## 4. Izbira kamere v programu

* **Teams / aplikacija Camera / brskalnik:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** vir »Video Capture Device« → `LunaBridge Virtual Camera`

Privzete vrednosti (nastavljive v pogovornem oknu za lastnosti DirectShow): svetilnost 116,
kontrast 128, nasičenost 128. Vrednosti so v datoteki
`C:\ProgramData\LunaBridge\procamp.txt` in preživijo ponovne zagone.

V programu **OBS** je tudi »Configure Video« s formatom/hitrostjo — nepotrebno za
LunaBridge: dogovarjanje vedno vrne NV12 v velikosti kamere (zato spustna seznama za format in
hitrost prikazujeta 0 vnosov). Slika prispe tako, kot je nastavljena.

## 5. Preverjanje in diagnostika

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Prikaže stanje storitve, registracije, datoteke in zadnje vrstice dnevnika storitve.
Za celotno preverjanje vsebine vključno s SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Uporabna mesta, ko gre kaj narobe:

* `C:\ProgramData\LunaBridge\install.log` — kaj je naredil namestitveni program
* `C:\ProgramData\LunaBridge\service.log` — stanje, poskusi povezave, napake
* Ogled dogodkov → Dnevniki sistema Windows → Sistem → vir `Service Control Manager`

**Kamera se ne prikaže?** Znova zaženite storitev
(`Restart-Service LunaBridge` v skrbniškem ukaznem pozivu) in znova zaženite
program. Teams/Chrome včasih po izhodu obdržijo navidezno kamero zaklenjeno.

## 6. Odstranjevanje

`Uninstall.cmd` (potrdite skrbništvo) ali Nastavitve sistema Windows → Aplikacije → »LunaBridge«.
Odstrani storitev, obe registraciji in bližnjice.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Dnevniki, `procamp.txt` in nastavitve se privzeto ohranijo — priročno, če želite le
znova namestiti.

## 7. Znane omejitve te različice

* Ni podpisovanja kode → opozorilo SmartScreen za namestitveni program, programi pa
  navajajo kamero pod neznanim proizvajalcem.
* **Hkratno pretakanje in predogled na zaslonu kamere** je še vedno odprt projektni
  cilj (aplikacija kamere za Android zmore oboje); v načinu Wi-Fi LunaBridge le
  pretaka.
* Samo 64-bitni Windows; navidezna kamera potrebuje Windows 10 2004+.
* **Kakovost slike** se prebere ob **zagonu storitve**: njena sprememba terja ponovni zagon storitve
  (nekaj sekund brez slike). Številke povečevanja/grafične procesne enote so meritve ffmpeg
  kandidatnih cevovodov, ne izmerjene skozi obroč; `vulkan` je implementiran, a neizmerjen na
  napravi NVIDIA.
* En računalnik na sejo kamere: dokler teče LunaBridge, aplikacija na telefonu ne sme
  hkrati pretakati.
