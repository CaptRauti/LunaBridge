# LunaBridge — Instalare pe un PC Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [**Română**](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge transformă **Insta360 Luna Ultra** într-o cameră Windows normală. PC-ul
preia fluxul live de la cameră prin Wi-Fi, îl decodează pe GPU și
îl publică în **două** locuri:

| Calea camerei | Nume în aplicații | destinat pentru |
|---|---|---|
| **Media Foundation** (cameră virtuală modernă) | `LunaBridge (Windows Virtual Camera)` | Teams, aplicația Cameră, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, aplicații Win32 mai vechi |

Ambele afișează aceeași imagine. Alegeți-o pe cea pe care o oferă aplicația dvs.

---

## 1. Cerințe

* Windows 10 **2004 sau mai nou** (build 19041) sau Windows 11 — versiunile mai vechi nu au
  cameră virtuală Media Foundation
* PC pe 64 de biți, ~1 GB liber pe C:\
* Drepturi de administrator **doar pentru instalare** (serviciu Windows + înregistrare COM)
* Camera pornită, PC-ul conectat la **propriul Wi-Fi** al camerei (`Luna Ultra … OSC`)
* Nu este necesar .NET — aplicațiile își aduc propriul runtime

> **Windows avertizează la pornire:** fișierele nu sunt semnate (fără
> certificat de semnare a codului). SmartScreen raportează un „editor necunoscut” — „Mai multe informații” →
> „Executați oricum”. Acest lucru este de așteptat.

## 2. Instalare

1. Dezarhivați ZIP-ul într-un folder **permanent**, de ex. `C:\Temp\LunaBridge-<Version>`
   (instalarea direct din ZIP funcționează, dar atunci informațiile de dezinstalare
   indică spre folderul temporar).
2. Faceți dublu clic pe **`Install.cmd`** → confirmați solicitarea UAC.
3. Așteptați până se termină (`=== installation succeeded ===`). Jurnalul este scris
   în `C:\ProgramData\LunaBridge\install.log`.

Ce face programul de instalare:

| Pas | Țintă |
|---|---|
| Copiere | `C:\ProgramData\LunaBridge` (`app\` serviciu, `client\` interfață, `bin\ffmpeg.exe`, filtru, MF DLL) |
| Înregistrare | Camera Media Foundation + filtrul DirectShow, la nivel de sistem în `HKLM\SOFTWARE\Classes\CLSID` |
| Serviciu | Serviciul Windows `LunaBridge`, pornire automată, repornire în caz de defectare, jurnal `service.log` |
| Scurtături | Meniul Start + desktop → `LunaBridge-Client` |
| Intrare | „Aplicații și caracteristici”, dezinstalabilă din setările Windows |

O altă adresă IP a camerei decât `192.168.42.1`? Atunci, într-o fereastră de comandă:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Toate mesajele urmează limba de afișare a Windows. Forțați-o cu
`-Language de` sau `-Language en`. La fel și pentru verificare:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Calitatea imaginii (opțional)

În mod implicit, serviciul livrează **720p fără filtre** — exact imaginea pe care ați avut-o înainte. Dacă
doriți mai mult, puteți transmite asta la momentul instalării (se setează doar indicatorii de calitate ai serviciului):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Comutatoare: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. O **actualizare fără aceste comutatoare păstrează setarea existentă.** Modificarea ei
ulterior funcționează oricând în client prin **Servicii și conexiune → Calitatea imaginii a serviciului** (același
script `Set-LunaBridgeQuality.ps1`, o solicitare UAC, serviciul repornește). Detalii: manual §18.

### A doua cameră (opțional)

Fiecare cameră are nevoie de **propriul adaptor Wi-Fi** — Windows nu poate fi în același timp în rețeaua dvs. de acasă/birou
și în rețeaua camerei pe același adaptor. Cine împerechează camera prin
singurul adaptor Wi-Fi al PC-ului pierde internetul acelui adaptor.

1. Conectați al doilea adaptor Wi-Fi la rețeaua celei de-a doua camere (`Luna Ultra … OSC`).
2. Rulați **`Zweite-Kamera.cmd`** din acest folder (o solicitare UAC). Acesta cere indexul adaptorului
   — Enter preia 46. Clientul afișează indexul în rândul **Adaptor Wi-Fi**, sau rulați
   `netsh interface ipv4 show interfaces`.
3. Camera 2 apare ca **`LunaBridge 2 Virtual Camera`** (DirectShow), respectiv `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Alegeți camera din partea de sus a clientului —
   rândul **Adaptor Wi-Fi** afișează apoi rețeaua *acelei* camere (`WLAN 4 (ifIndex 46)`).

De asemenea, în client: **Ajutor** (ghid rapid în aplicație plus PDF-urile din pachet — funcționează
fără internet, adică și în Wi-Fi-ul camerei), **Exportă logurile (ZIP)** pentru cazuri de asistență (jurnal,
setări, starea ambelor camere, date despre adaptor/rețea, jurnalele serviciului), **Caută actualizări la
pornire** cu *Verifică acum*, și **Dezinstalează** pentru serviciu și camera virtuală.

## 3. Conectarea camerei

1. Porniți camera (Wi-Fi-ul ei OSC pornește abia atunci). Conectați PC-ul **o dată manual** la Wi-Fi-ul
   `Luna Ultra … OSC` — atunci Windows creează profilul, iar doar un
   profil existent poate fi folosit ulterior de serviciu.
2. Porniți **`LunaBridge-Client`** (scurtătură pe desktop). **Serviciul se conectează singur la Wi-Fi-ul salvat al camerei la
   pornire** și scrie rezultatul în jurnal, de ex.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Dacă
   eșuează, jurnalul conține un avertisment cu o indicație în limbaj simplu, de ex.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` sau
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (mesajele serviciului sunt în germană).
3. Dacă legătura **cade ulterior**, apăsați **`Conectează Wi-Fi`** în client — fără
   setările Wi-Fi din Windows. Acest lucru necesită totuși o rețea care a fost **împerecheată manual o dată**. Nu trebuie să
   apăsați nimic, totuși: **atât timp cât nu sosește nicio imagine, serviciul repetă conectarea în
   fiecare minut** (dezactivați-o cu `--wlan-retry-sec 0`). Astfel puteți porni camera mai târziu —
   serviciul o preia singur și înregistrează în jurnal
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Rândurile din partea de sus arată starea: **Serviciu**, **Canal de control**, **Imagine** (fps, cadre),
   **Unghi cap**, **Adaptor Wi-Fi** (`WLAN 4 (ifIndex 46)`) și **Cameră**. Lângă ele se află
   butoanele **Conectare**, **Pornește/Oprește serviciul**, **Repornește/Oprește imaginea**, glisoarele capului camerei și
   **Ajutor** (ghid rapid în aplicație, plus PDF-urile din acest pachet).

## 4. Selectarea camerei într-o aplicație

* **Teams / aplicația Cameră / browser:** camera `LunaBridge (Windows Virtual Camera)`
* **OBS:** sursa „Video Capture Device” → `LunaBridge Virtual Camera`

Valorile implicite (ajustabile în dialogul de proprietăți DirectShow): luminozitate 116,
contrast 128, saturație 128. Valorile se află în
`C:\ProgramData\LunaBridge\procamp.txt` și supraviețuiesc repornirilor.

În **OBS** există și „Configure Video” cu format/rată — inutil pentru
LunaBridge: negocierea produce întotdeauna NV12 la dimensiunea camerei (astfel încât listele derulante de format și rată
arată 0 intrări). Imaginea sosește așa cum este configurată.

## 5. Verificare și diagnosticare

```bat
Diagnose.cmd        :: raport de stare, nu necesită drepturi de administrator, nu schimbă nimic
```

Afișează starea serviciului, înregistrările, fișierele și ultimele linii ale jurnalului serviciului.
Pentru verificarea completă a pachetului, inclusiv SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Locuri utile când ceva nu merge:

* `C:\ProgramData\LunaBridge\install.log` — ce a făcut programul de instalare
* `C:\ProgramData\LunaBridge\service.log` — stare, încercări de conectare, erori
* Event Viewer → Windows Logs → System → sursa `Service Control Manager`

**Camera nu apare?** Reporniți serviciul
(`Restart-Service LunaBridge` într-o fereastră de comandă de administrator) și reporniți
aplicația. Teams/Chrome păstrează uneori camera virtuală blocată după închidere.

## 6. Dezinstalare

`Uninstall.cmd` (confirmați ca administrator) sau Setările Windows → Aplicații → „LunaBridge”.
Elimină serviciul, ambele înregistrări și scurtăturile.

```bat
Uninstall.cmd purge      :: de asemenea, șterge jurnalele și setările
```

Jurnalele, `procamp.txt` și setările rămân în mod implicit — utile dacă doriți doar să
reinstalați.

## 7. Limitări cunoscute ale acestei versiuni

* Fără semnare de cod → avertisment SmartScreen pentru programul de instalare, iar aplicațiile listează
  camera sub un producător necunoscut.
* **Fluxul și previzualizarea afișajului camerei în același timp** este încă un obiectiv de proiect
  deschis (aplicația Android a camerei le poate face pe amândouă); în modul Wi-Fi, LunaBridge doar
  transmite fluxul.
* Doar Windows pe 64 de biți; camera virtuală necesită Windows 10 2004+.
* **Calitatea imaginii** este citită la **pornirea serviciului**: modificarea ei necesită o repornire a serviciului
  (câteva secunde fără imagine). Valorile de upscaling/GPU sunt măsurători ffmpeg ale
  pipeline-urilor candidate, nu măsurate prin ring; `vulkan` este implementat dar nemăsurat pe o
  placă NVIDIA.
* Un PC per sesiune de cameră: cât timp rulează LunaBridge, aplicația de pe telefon nu ar trebui să
  transmită fluxul în același timp.
