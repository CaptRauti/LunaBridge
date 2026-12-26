# LunaBridge — Manual de utilizare

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [Deutsch](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [**Română**](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0** — Alege unul dintre cele șase stiluri integrate sau importă un fișier .cube. Reglează intensitatea (0–100 %) și aplică stilul camerei virtuale și ieșirii NDI.

Alege un stil, dezactivează comparația și apasă pe „Apply to virtual camera and NDI”. Pentru a edita stilul, apasă pe „Disable output and edit”. Stilul rămâne activ la ieșire până la repornirea serviciului. Instrumentele de monitorizare apar doar în previzualizare.

Acest manual acoperă **întregul parcurs de la instalare până la o imagine funcțională**: împerecherea camerei,
conectarea la Wi-Fi-ul acesteia, alimentarea imaginii către OBS/Teams, mișcarea capului, o a doua cameră,
actualizarea automată, depanarea și dezinstalarea. Se aplică pentru LunaBridge **1.1.5** și versiunile mai noi.

* Copie printabilă: `User-Manual.pdf` (livrat în arhiva ZIP alături de acest fișier)
* Ghid scurt de instalare: [`packaging/install/README-INSTALL.en.md`](../packaging/install/README-INSTALL.en.md)
* Arhitectură și starea fazelor: [`README.md`](../README.md)

---

## 1. Ce este LunaBridge

**Insta360 Luna Ultra** trimite imaginea sa live ca flux HEVC prin **propriul Wi-Fi**
(`192.168.42.1`, TCP `6666`). LunaBridge primește acel flux pe un **al doilea adaptor Wi-Fi**,
îl decodează pe GPU și îl publică ca **cameră virtuală**.

| Cale cameră | Nume afișat aplicațiilor | destinat pentru |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Windows Camera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, aplicații Win32 mai vechi |

Ambele căi afișează aceeași imagine. Alegeți dispozitivul pe care îl oferă aplicația.

Sunt implicate două programe:

* **Serviciul Windows** (`lunabridge-service.exe`) — deține permanent legătura cu camera. Rulează fără un
  utilizator conectat și pornește automat la boot.
* **Interfața grafică de control** (`LunaBridge.Client`) — stare, împerechere, glisoare pentru cap, jurnale, actualizări. Puteți închide
  fereastra oricând — **imaginea rămâne**, pentru că serviciul continuă să ruleze.

---

## 2. Cerințe

| | |
|---|---|
| SO | Windows 10 **2004 sau mai nou** (build 19041) sau Windows 11, pe 64 de biți |
| Disc | ~1 GB liber pe `C:` (program, ffmpeg, runtime) |
| Drepturi | **Administrator doar pentru instalare** (serviciu + cameră virtuală) |
| Wi-Fi | **două** adaptoare Wi-Fi — vezi nota de mai jos |
| .NET | **nu este necesar** — aplicațiile își livrează împreună runtime-ul |

> **Important: un adaptor Wi-Fi per cameră.** LunaBridge se leagă de **un** singur adaptor (`--if-guid`,
> cu `--if-index` ca soluție de rezervă) și păstrează permanent conexiunea cu punctul de acces al camerei. Folosiți un
> **al doilea** adaptor (stick USB Wi-Fi) și lăsați-l exclusiv camerei. Dacă împerecheați camera prin
> singurul adaptor Wi-Fi al PC-ului, acel adaptor își pierde internetul — Windows nu poate fi simultan în
> rețeaua de acasă/birou și în rețeaua camerei.
>
> **Legătura urmează GUID-ul de interfață al adaptorului, nu numărul acestuia.** Windows atribuie numărul
> (`--if-index`) din nou la fiecare pornire — după o repornire, o reinstalare a driverului sau reconectarea stick-ului USB,
> același adaptor poate purta brusc un altul, iar serviciul nu îl mai găsește
> ("kein Adapter mit ifIndex …", imaginea rămâne neagră). GUID-ul nu se schimbă. De aceea, programul de instalare
> scrie ambele în serviciu; o instalare mai veche care cunoaște doar `--if-index` este
> actualizată singură la următoarea rulare.

---

## 3. Instalare

1. Descărcați `LunaBridge-<version>-win-x64.zip` de pe
   [pagina de lansări](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Dezarhivați într-un folder **permanent**, de ex. `C:\Tools\LunaBridge-1.1.5`
   (nu în `Temp` — informațiile de dezinstalare indică acolo).
3. Faceți dublu clic pe **`Install.cmd`** și confirmați solicitarea **UAC**.

Programul de instalare verifică pachetul (SHA256), copiază fișierele în `C:\ProgramData\LunaBridge`
(subfolderele `app`, `client`, `bin`; setările și jurnalele se află tot acolo), înregistrează serviciul Windows
și camera virtuală și creează scurtături în meniul Start și pe desktop. Apare și o intrare în **Aplicații și caracteristici**. Nu există o a doua locație: programul rulează în întregime din
`C:\ProgramData\LunaBridge`, iar scurtăturile indică tot acolo.

> **SmartScreen.** Binarele nu sunt semnate (fără certificat de semnare a codului). Windows raportează un
> "editor necunoscut" la prima pornire → **Mai multe informații → Executați oricum**. Acest lucru este așteptat.

Programul de instalare este bilingv (germană/engleză, în funcție de limba de afișare a Windows) și poate fi repetat:
**instalarea din nou din arhiva ZIP este calea de actualizare** (vezi §12).

---

## 4. Prima rulare

Ordinea: **adaptor → împerechere → conectare → imagine**. Imaginea apare de îndată ce legătura este stabilită.

### 4.1 Alegeți placa Wi-Fi pentru cameră

1. Porniți camera (pe baterie, nu doar în modul de încărcare).
2. Porniți **LunaBridge Client** (meniul Start) → **Setări…**
3. În blocul **„Placă Wi-Fi pentru legătura cu camera”** alegeți **al doilea** adaptor.
   „Afișează doar plăcile Wi-Fi” ascunde LAN/Bluetooth, „Reîncarcă” recitește lista.
4. **Salvați**. Rândul **Adaptor Wi-Fi** din fereastra principală afișează acum adaptorul ales, inclusiv
   `ifIndex` — aceasta este maparea „această cameră se află pe acest adaptor”.

În partea de jos a aceleiași ferestre, **Limbă** comută interfața (germană/engleză); modificarea
se aplică după redeschiderea ferestrei.

Fără o placă Wi-Fi aleasă nu se conectează nimic: rândul de stare rămâne la
„(nicio placă Wi-Fi selectată — deschide setările)”.

### 4.2 Împerecheați camera (Bluetooth LE)

În **Setări**, blocul **„Camera și împerecherea (Bluetooth LE)”**:

| Câmp/buton | Semnificație |
|---|---|
| **Nume BLE** | opțional. Camera anunță doar terminația numărului de serie, de ex. `9SVKRS`. Lăsați gol = se ia dispozitivul cel mai puternic care oferă serviciul `BE80` și se verifică după informațiile sale de dispozitiv. |
| **SSID cameră** | numele Wi-Fi-ului camerei, de ex. `Luna Ultra 9SVKRS.OSC`. Se setează la împerechere. |
| **Începe împerecherea** | găsește camera prin BLE și citește din ea **SSID-ul și parola Wi-Fi**, stocându-le pe ambele. |
| **Anulează** | anulează o încercare de împerechere în curs. |
| **Simulare (fără cameră)** | rulare de test fără radio — doar pentru depanare. |

**Camera cere aprobarea pe propriul ecran — confirmați acolo.** Jurnalul de împerechere arată apoi de ex.
`Împerecheat: … · S/N … · Wi-Fi „Luna Ultra …OSC” (parolă citită, 12 caractere)`. Parola este stocată
în setări și **nu** este scrisă în jurnal.

### 4.3 Conectare

1. În fereastra principală apăsați **Conectare** (se întâmplă automat la pornire).
2. Dacă Wi-Fi-ul camerei nu este încă conectat, **serviciul se conectează singur la pornire** (vezi §7) —
   sau apăsați **Conectează Wi-Fi**.
3. **Canal de control: conectat (pipe „…”)** și **Imagine: rulează … fps** confirmă funcționarea.
4. Selectați camera virtuală în OBS/Teams/Chrome (§1) — imaginea este acolo.

---

## 5. Fereastra principală

Fereastra poate fi aranjată în trei moduri sub **Suprafață** în antet — **Asistent**, **Cockpit**
și **Studio** (toate trei oferă aceleași funcții; §25 le parcurge). Alături, comutatorul **schema de culori**
ciclează **Ca Windows** / **Luminos** / **Întunecat** și recolorează barele de titlu Windows odată cu fereastra.

Restul acestui capitol descrie aranjarea **Cockpit**. Conținutul său se află în spatele a patru file —
fila **Cameră** conține controalele camerei (stare, imagine, înregistrare, urmărire și cap), fila
**Imagine** setările de imagine (§18), fila **Diagnosticare** starea imaginii și a
fluxului, iar fila **Jurnal** jurnalul. Câmpurile pentru serviciu și conexiune se află într-un grup pliabil propriu
**sub file** (în aranjarea **Asistent**, totul, cu excepția celor trei butoane mari, se află sub *Mai multe*).

### Aranjarea Asistent

**Asistent** aduce în față cele trei acțiuni cele mai frecvente:

| Buton | Subtitlu |
|---|---|
| **Pornire înregistrare** (sau **Oprire înregistrare**, cât timp rulează) | *pe cardul camerei* / *rulează — oprește aici* |
| **Salvează ultimele secunde** | *reluare instantanee din imaginea live* |
| **Aliniază capul** | *centrează, trezește sau adu un preset* |

Deasupra lor, o linie de stare urmărește camera — `Se verifică camera …`, `Camera <name> este pregătită — imaginea rulează la <n> fps.`, `Camera <name> este conectată — imaginea este încă în așteptare.` sau
`Camera <name> is not connected — "Connect Wi-Fi" is under "More".` Tot restul — cap, presete,
calea imaginii, conexiune, diagnosticare și jurnalul — este pliat sub expanderul **Mai multe — cap,
presete, calea imaginii, conexiune, diagnosticare**. **Cockpit** este aranjarea descrisă în restul
acestui capitol; **Studio** pune controlul în stânga și o previzualizare mare în dreapta.

### Stare

| Rând | Semnificație |
|---|---|
| **Serviciu** | starea serviciului: `Serviciul Windows rulează` / `Serviciul Windows oprit` / `se pornește serviciul Windows …` / `se oprește serviciul Windows …` / `niciun serviciu Windows (build de dezvoltare)` |
| **Canal de control** | legătura acestei ferestre cu serviciul: `conectat (pipe '…')` sau `neconectat — pornește serviciul, apoi apasă „Conectare”` |
| **Imagine** | dimensiunea inelului, rata de cadre și cadrele scrise ale căii de cameră active (`Ring 3×720 · @ 30 fps · 1234 frames written`) |
| **Unghi cap** | ultima poziție citită a capului (`roll 0,0° · pitch 0,0° · yaw 0,0°`); înainte de prima „Citește unghiurile” afișează `(not in status — query with "Read angles")` |
| **Adaptor Wi-Fi** | adaptorul legat + `ifIndex` — aceasta este ceea ce distinge două camere; fără o selecție `(nicio placă Wi-Fi selectată — deschide setările)` |
| **Cameră** | camera împerecheată (nume/serie) sau `(neîmperechet)` |
| **NDI** | starea ieșirii NDI: `activ (1 receiver)` / `activ (waiting for receivers)` / `off` / `runtime not found` / `necunoscut`. Cât timp runtime-ul lipsește, un buton **Descarcă runtime-ul NDI** de lângă linie deschide pagina oficială (ndi.video). Detalii: §17. |
| **Hardware** | ce raportează **camera însăși**: `baterie 99 % · SD free 100 GB of 128 GB · can record 1:30 · camera 38 °C`. Sunt afișate doar valorile raportate — dacă camera nu a trimis încă nimic, acolo scrie `încă nicio raportare de la cameră` în loc de 0. Linia devine **portocalie** la o baterie sub 15 %, un card aproape plin sau o temperatură ridicată a senzorului (o înregistrare este roșie, un avertisment este portocaliu — nu le confundați). Aceleași valori apar în `GET /api/status` cât timp endpoint-ul local de control este activat. Detalii: §20. |
| **Calitate imagine** | ceea ce calculează **efectiv** serviciul: `off`, sau de ex. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Indicatorii se află în înregistrarea serviciului și doar serviciul îi cunoaște — aplicația doar îi oglindește aici. Un serviciu prea vechi care nu cunoaște câmpul raportează `necunoscut (serviciu mai vechi)` în loc de o linie presupusă. Detalii: §18. |

### Imagine

* **Returnare display** — returnează display-ul camerei; imaginea live se pauzează.
* **Recuperează imaginea** — readuce imaginea live după ce display-ul a fost returnat.
* Notă în fereastră: display-ul camerei și imaginea live se exclud reciproc în versiunea actuală
  LunaBridge. Dacă este posibil **ambele simultan** reprezintă un **punct de verificare deschis** al acestei faze
  de proiect (aplicația Android a camerei poate ambele; pentru LunaBridge nu a fost încă măsurat). Detalii: §9.

### Înregistrare & Tracking

| Element | Efect |
|---|---|
| **Pornire înregistrare** / **Oprire înregistrare** | înregistrare **pe cameră** cu setările făcute acolo — imaginea live continuă să ruleze. Linia **Înregistrare:** afișează `pregătit`, `înregistrare <name>, <n> s` (lampă roșie) și după oprire `Înregistrare salvată: <path>` — acel path este **pe cameră**, nu pe PC. |
| **Pornire Deep Tracking** / **Oprire Deep Tracking** | ca o apăsare pe joystick-ul camerei: camera caută singură subiectul și îl urmărește. Linia **Deep Tracking:** afișează `off` sau `activ <values>`. |

### Previzualizare live în aplicație

* **Afișează previzualizarea** afișează imaginea camerei **în interiorul ferestrei** (aceleași cadre ca în OBS, dar
  fără a trimite nimic în exterior). Previzualizarea citește aceeași memorie de imagine ca și camera virtuală,
  motiv pentru care fluxul, previzualizarea și înregistrarea rulează simultan; dreptunghiul urmărit este desenat deasupra
  în roșu. Fără o imagine, afișează `încă nicio memorie de imagine de la serviciu`.

Înregistrarea, urmărirea profundă și previzualizarea în detaliu: §10.

### Servicii și conexiune (serviciu, conexiune, calitatea imaginii, geometrie)

Aceste butoane și câmpuri se află în aranjările **Cockpit** și **Studio** în grupul pliabil
**Servicii și conexiune — serviciu, conexiune, calitatea imaginii, geometrie** sub file; în
**Asistent** ele se află sub *Mai multe*. Fila **Diagnosticare** de lângă ele arată starea
imaginii și a fluxului.

| Buton/câmp | Efect |
|---|---|
| **IP cameră** | implicit `192.168.42.1` — schimbați doar dacă camera răspunde la altă adresă. |
| **Conectare** | conectează această fereastră la serviciul care rulează (automat la pornire). |
| **Conectează Wi-Fi** | readuce adaptorul acestei camere pe Wi-Fi-ul camerei fără a deschide setările Wi-Fi din Windows (folosește profilul Windows salvat). Serviciul încearcă deja acest lucru la pornire — butonul este pentru o legătură care s-a pierdut ulterior. |
| **Pornește serviciul** / **Oprește serviciul** | pornește/oprește serviciul Windows (pornirea poate necesita drepturi de administrator). Dacă rulează deja, nu se întâmplă nimic. |
| **Repornește imaginea** | ajutor de urgență când imaginea se blochează. |
| **Oprește imaginea** | încheie curat transmisiunea live — camera își primește înapoi display-ul. |
| **Calitatea imaginii a serviciului** | o listă derulantă de profiluri gata făcute (720p ca înainte, 1080p Lanczos, cu/fără claritate CAS, cu/fără GPU, 1440p) plus butonul **Aplică**. Lista este setată pe starea **reală** a serviciului: doar când pipeline-ul *și* dimensiunea imaginii corespund exact unui profil acesta este preselectat; altfel nu este selectat nimic și linia de mai jos spune ce raportează serviciul — un profil preselectat greșit ar fi o afirmație despre o setare care nu rulează. **Aplică** solicită drepturi de administrator (UAC), repornește serviciul (imaginea cade câteva secunde) și este disponibil doar pentru versiunea **instalată**. Detalii: §18. |

**O singură instanță per cameră.** Serviciul rulează de obicei automat în fundal.

### Capul camerei

Trageți un glisor și eliberați — capul se deplasează în acea poziție. Glisoarele păstrează valorile **țintă**,
rândul de unghiuri de deasupra arată poziția **reală**.

| Element | Semnificație |
|---|---|
| **Panoramare** | −180° … +180°. 0° privește înainte, ±180° înapoi. Între aproximativ −58° și −120° există un **sector blocat** (opritor); valorile de dincolo (până la −180°, spatele stâng) sunt accesibile prin clic direct. |
| **Înclinare** | −60° … +90°. Sub −60° capul lovește opritorul, de aceea glisorul se termină acolo. |
| **Obiectiv** | **Grandangular** sau **Teleobiectiv** — care este montat. Teleobiectivul deplasează **întreaga** fereastră de zoom: 4,5× … 22,5× în loc de 1× … 15×. Intervalul și punctele de ancorare ale glisorului depind de această alegere. Afișajul rămâne în scara proprie a obiectivului; serviciul îl convertește pentru cameră (tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), altfel camera nu acceptă valoarea. |
| **Zoom** | 1× … 15× pe grandangular, 4,5× … 22,5× cu teleobiectivul. Camera are puncte fixe de salt (grandangular 1× / 2× / 3× / 6× / 12× / 15×, tele 4,5× / 9× / 13,5× / 18× / 22,5×); între ele intervalul este **continuu**. Aceeași comandă ca bara de zoom a aplicației (cmd 9). Obiectivul urcă lin (rampă) în loc să sară — linia de mai jos arată valoarea **citită invers din cameră**, citită până se stabilizează. Valorile din afara ferestrei sunt **ignorate** de cameră, nu limitate — de aceea glisorul se termină acolo. |
| **Zoom 1×** (**Zoom 4,5×** cu teleobiectivul) | înapoi la începutul ferestrei de zoom — valoarea la care cade singură camera la o schimbare de mod. |
| **Citește unghiurile** | citește poziția curentă invers din cameră. |
| **Centru (0°/0°/0°)** | se deplasează în poziția centrală. |
| **Trezește capul** | trezește un cap adormit. Un cap adormit **ignoră comenzile de poziție** și raportează valori imaginare — treziți mai întâi, apoi citiți. |
| **Mișcă capul în timp real cât timp este ținut glisorul** | capul urmărește cât timp trageți (max. ~20 comenzi/s); fără bifă se mișcă doar când eliberați. |

Rotirea (roll) **nu are nicio funcție** pe acest dispozitiv.

### Jurnal

Fiecare acțiune și fiecare răspuns al serviciului, inclusiv automatizarea Wi-Fi. **Golește** golește panoul,
**Derulare automată** menține vizibilă cea mai nouă linie.

### Versiune, actualizare, jurnale, dezinstalare, ajutor

| Element | Efect |
|---|---|
| **Versiune** | build-ul instalat (din fișierul `VERSION` de lângă EXE). |
| **Caută actualizări la pornire** / **Verifică acum** | caută cea mai nouă versiune pe GitHub și o instalează la cerere (§12). |
| **Ajutor** | deschide ghidul rapid din interiorul aplicației: șase pași până la imagine, ajutor pentru Wi-Fi, depanare — plus butoane pentru acest manual ca PDF și pentru folderul în care se află. Funcționează fără internet, deci și în WLAN-ul camerei. |
| **Exportă jurnalele (ZIP)…** | colectează jurnalul GUI, setările, starea camerei, datele despre adaptor/rețea și jurnalele serviciului într-**un singur fișier ZIP** — acesta este atașamentul pentru o cerere de asistență. |
| **Dezinstalează…** | elimină serviciul și camera virtuală; setările din `C:\ProgramData\LunaBridge` sunt păstrate. |

---

## 6. O a doua cameră (adaptor propriu, serviciu propriu)

Fiecare Luna Ultra primește **propriul adaptor Wi-Fi** și **propriul serviciu**; ambele camere sunt
`192.168.42.1`, doar adaptorul (`ifIndex`) le distinge.

1. Împerecheați a doua cameră cu **al doilea** adaptor (setări, §4.1/§4.2).
2. Rulați **`Zweite-Kamera.cmd`** din arhiva ZIP **ca administrator**.
   Cere doar **indexul adaptorului** (implicit `46` = `WLAN 4`) și **SSID-ul celei de-a doua
   camere** (Enter = derivat din profilurile Windows salvate). Astfel se creează serviciul
   **`LunaBridge 2`** cu camera virtuală `LunaBridge 2 Virtual Camera`.
3. În client, comutați între camere în partea de sus (**Gestionează camera:**) — rândul **Adaptor Wi-Fi**
   arată care cameră se află pe care adaptor.

> Două camere pe **un** adaptor nu funcționează: Windows poate fi într-o singură rețea per adaptor.
> Legătura cade atunci sau împerecherea nu duce nicăieri.

Din depozit (dezvoltare), acesta este
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) cu `-IfIndex` și `-WlanSsid`.

---

## 7. Automatizarea Wi-Fi și legăturile pierdute

Serviciul deține legătura cu camera — inclusiv peste repornirile PC-ului.

**La pornirea serviciului:**

1. Wi-Fi-ul camerei este **deja conectat** → nimic de făcut, jurnalul spune acest lucru
   ("… ist auf 'WLAN 3' bereits verbunden.").
2. **Nu este conectat** și SSID-ul este cunoscut (`--wlan-ssid`, setat de programul de instalare din
   împerechere) → se stabilește legătura cu **profilul Windows salvat** și serviciul așteaptă legătura
   (implicit până la 20 s, `--wlan-timeout-ms`).
3. **Nu** este setat niciun SSID → serviciul îl derivă din profilurile Windows salvate. Dacă sunt salvate **două** rețele
   de cameră, **nu ghicește** — jurnalul le enumeră pe ambele și indică comutatorul:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**În timpul rulării — automatizarea se repetă:**

Conectarea la pornire este doar prima încercare. **Cât timp nu sosește nicio imagine**, serviciul încearcă
din nou **o dată pe minut** (`--wlan-retry-sec`, implicit `60`; `--no-wlan-retry` o dezactivează) — astfel
puteți porni camera mai târziu fără să apăsați nimic. Cât timp imaginea rulează, serviciul
nu întreabă nimic și nu scrie nimic.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Doar **prima** eroare a unei rulări poartă indiciul complet; repetările numesc doar motivul
(acest manual nu se repetă în fiecare minut). Odată ce funcționează, linia de conectare apare în
jurnal — imaginea poate veni acum.

**Dacă legătura se pierde ulterior**, butonul **Conectează Wi-Fi** din fereastra principală o reconectează —
fără setările Wi-Fi din Windows. Rețeaua trebuie să fi fost **conectată manual o dată**: Windows
salvează profilul la prima împerechere, și doar astfel de profiluri pot fi conectate de serviciu.

**Mesaje în jurnal** (cele importante — exact așa cum sunt afișate în fereastră):

| Mesaj | Semnificație / ce de făcut |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | conectare în curs. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | totul în regulă, nicio acțiune necesară. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | conectare reușită. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | camera nu a fost niciodată conectată manual pe acest adaptor (sau SSID-ul este scris greșit). Rețelele enumerate trebuie să aparțină camerei — altfel este selectată placa Wi-Fi greșită. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | adaptorul lipsește/dezactivat sau este conectat la alt PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | camera oprită, în afara razei de acoperire, sau punctul său de acces nu este încă pornit. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | împerecheați (§4.2) sau introduceți SSID-ul. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows a refuzat conectarea (de ex. profil defect) — conectați rețeaua manual o dată, apoi reîncercați. |

**Serviciul** raportează aceeași automatizare în propriul jurnal (`C:\ProgramData\LunaBridge\logs`,
prefixat cu `[wlan ]`). Două dintre aceste linii contează pentru configurare, pentru că apar la pornire și
**nu** apar în fereastră:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Alte linii ale serviciului: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Automatizarea **nu înlocuiește setările Windows**: folosește profiluri existente, dar
nu creează niciunul. După prima împerechere nu mai aveți nevoie de lista Wi-Fi din Windows.
O dezactivați cu `--no-wlan`.

---

## 8. Rularea fără interfața grafică (serviciul manual)

Serviciul este o aplicație Windows obișnuită și poate fi pornit direct:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Comutatoarele principale:

| Comutator | Semnificație |
|---|---|
| `--ip` | adresa camerei, implicit `192.168.42.1` |
| `--if-index` | **adaptorul Wi-Fi pentru această cameră** — fără el, două camere nu pot fi distinse. Doar soluție de rezervă: numărul se poate schimba după o repornire |
| `--if-guid` | **legătură stabilă la adaptor** — GUID-ul de interfață al aceluiași adaptor (`Get-NetAdapter \| fl InterfaceGuid`). Are prioritate față de `--if-index`; dacă adaptorul lipsește, se aplică indexul |
| `--wlan-ssid` / `--wlan-profile` | conectează rețeaua camerei (profil) la pornire |
| `--wlan-timeout-ms` (implicit 20000) / `--no-wlan` | timpul de așteptare la conectare / dezactivarea automatizării |
| `--wlan-retry-sec` (implicit 60) / `--no-wlan-retry` | repetarea conectării în timpul rulării / fără repetare |
| `--ffmpeg` | calea către `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | camera virtuală |
| `--no-vcam` | doar stream/decodare, fără cameră virtuală (diagnosticare) |
| `--log <file>` | fișierul de jurnal |
| `--no-rewake` | dezactivează automatizarea de retrezire a capului (§11) |
| `--no-stall` / `--no-stall-wake` | watchdog-ul de blocare oprit / fără scara de trezire (§9) |
| `--stall-rebuild <n>` | după n încercări eșuate, reconstruiește sesiunea TCP (implicit 6 ≈ 30 s, `0` = oprit) |
| `--seconds <n>` | ieșire după n secunde (0 = continuă rularea) — pentru teste |

Fără `--service`, același EXE rulează ca proces de consolă și rămâne controlabil prin interfața grafică.

---

## 9. Display și imaginea live

* **Returnare display** eliberează display-ul camerei, **Recuperează imaginea** îl reia.
* La pornirea imaginii live serviciul trimite comanda **118 `{1:5}`** (desface capul) și **niciodată**
  118 `{1:1}` („pliere pentru album" a aplicației).
* **Dacă totuși capul se retrage** (standby, imagine plată/gri) serviciul îl detectează singur din
  cadrele decodate (`ParkedFrameDetector`) și trezește capul din nou — cel mult o încercare la fiecare 15 s.
  Se dezactivează cu `--no-rewake`.
* **Dacă imaginea se blochează în timp ce canalul de control continuă să răspundă** (contorul `frames=`
  din `service.log` nu mai crește, `connected=True`, iar camera confirmă fiecare comandă), calea live
  este blocată **în interiorul camerei** — nu inelul, nu camera virtuală, nu Wi-Fi. Serviciul
  escaladează singur, câte un pas la fiecare 5 s: `cmd 1`, de la a treia încercare și scara de trezire
  (226/248/118), iar de la `--stall-rebuild` (implicit: a șasea încercare, adică după aproximativ 30 s)
  **sesiunea TCP este închisă și reconstruită**. Doar o sesiune nouă reconstruiește calea live a camerei
  (măsurat 2026-12-01: o blocare de șase minute s-a încheiat de îndată ce o sesiune nouă a fost activă).
  Fiecare pas este înregistrat ca o linie `[stall]` (§14); se dezactivează cu `--no-stall` / `--no-stall-wake` /
  `--stall-rebuild 0`.
* În plus, camera se retrage singură pe temporizatorul **Auto Power Off** atunci când nu rulează nicio
  sesiune — setați-l pe *Niciodată* pe dispozitiv dacă capul trebuie să rămână scos.
* **Punct de verificare deschis:** dacă display-ul camerei și imaginea live sunt posibile **în același timp**.
  Este stabilit că aplicația Android a camerei poate face ambele simultan; pentru LunaBridge acest lucru nu
  a fost măsurat. Nota clientului o formulează ca o **proprietate a dispozitivului** („Display-ul camerei
  și imaginea live se exclud reciproc pe dispozitiv — așa este construită camera, iar
  aplicația oficială se comportă la fel.") — doar constatarea privind **LunaBridge** este susținută până
  acum; afirmația despre dispozitivul în sine rămâne deschisă până când este măsurată.

---

## 10. Înregistrare, Deep Tracking și previzualizare live

Aceste trei comenzi acționează **camera**, nu PC-ul. Ele trec prin serviciu (§5, „canal de
control") — aplicația proprie a camerei **nu** este necesară. Cu două camere, ele se aplică întotdeauna
celei selectate sus: selectați camera, apăsați **Conectare**, apoi folosiți butoanele.

### Înregistrare

| Element | Efect |
|---|---|
| **Începe înregistrarea** | pornește înregistrarea **pe cameră**; imaginea live continuă să ruleze |
| **Oprește înregistrarea** | o încheie și raportează numele fișierului; fișierul rămâne pe cameră |
| **Înregistrare:** | linie de stare cu o lampă: `pregătit` (lampă gri), `înregistrare <name>, <n> s` (lampă **roșie**), după oprire `Înregistrare salvată: <path>` (lampă gri) |

* **Înregistrarea rulează pe cameră, cu setările făcute acolo** (rezoluție, rată de cadre,
  format). LunaBridge trimite doar „start”/„stop” — nu există **setări** de înregistrare în aplicație.
  Dacă doriți 4K sau o altă rată de cadre, setați-o pe cameră.
* **Imaginea live și înregistrarea nu se exclud reciproc** (măsurat 2026-12-04: ~30 fps
  neschimbat în timpul înregistrării, sesiunea rămâne activă). Imaginea care merge spre OBS continuă să ruleze.
* **Fișierul se află pe cardul de memorie al camerei, nu pe PC.** Calea afișată este
  `/DCIM/Camera01/VID_<date>_<time>_<no>.mp4` — în mod deliberat nu există în sistemul de fișiere
  Windows. Pentru a-l obține: conectați camera prin USB sau folosiți aplicația proprie a camerei.
* **Numele fișierului sosește ca un mesaj separat**, la aproximativ trei secunde **după** comanda de oprire —
  nu ca răspuns al acesteia. O linie scurt goală nu este o eroare.
* Fără nicio înregistrare în curs, oprirea raportează `Înregistrarea nu rulează (…)`; comanda nu face apoi
  nimic.

### Deep Tracking

| Element | Efect |
|---|---|
| **Începe Deep Tracking** | ca o **apăsare pe joystick-ul camerei**: camera caută singură subiectul și îl urmărește |
| **Oprește Deep Tracking** | oprește urmărirea |
| **Deep Tracking:** | `off` sau `activ <values>` cu valorile raportate de cameră (`x=0.43 y=0.32 w=0.11 h=0.25`, toate 0…1, raportate la imagine) |

* **Detectare, nu selecție manuală.** Camera găsește subiectul prin detectarea obiectelor/fețelor.
  Desenarea manuală a unui dreptunghi (alegerea unei ținte) este altceva și nu este folosită aici.
* **După oprire camera continuă să detecteze** și raportează un dreptunghi — dar **nu mai urmărește
  subiectul**. Linia de stare revine la `off`. A interpreta „vine un dreptunghi” ca „urmărirea rulează”
  înțelege greșit o urmărire oprită.
* Imediat după conectare, pornirea poate veni **prea devreme**; camera o refuză cu un motiv
  (`Tracking nu se activează (…)`). Apăsați din nou.
* Dreptunghiul urmărit este desenat ca un **cadru roșu** în previzualizarea live (mai jos) — doar cât timp
  rulează urmărirea.

### Previzualizare live în aplicație

* **Afișează previzualizarea** afișează imaginea camerei **în interiorul ferestrei** (aproximativ 230 px înălțime) — pentru a verifica
  încadrarea, focalizarea și urmărirea fără a trece la OBS.
* Previzualizarea citește **aceeași memorie de imagine pe care o umple camera virtuală**; nu face **nicio a doua cerere
  de imagine** către cameră (camera ar elimina o a doua cerere). De aceea fluxul, previzualizarea
  și înregistrarea rulează în același timp.
* Dacă afișează `încă nicio memorie de imagine de la serviciu`, încă nu a fost construită nicio imagine — previzualizarea și
  fluxul sosesc împreună. Imaginea este doar afișată, **nu** salvată și nu trimisă nicăieri; ceea ce
  primesc OBS/Teams este aceeași secvență de cadre.
* Liniile din jurnalul serviciului rămân **în germană** chiar și în aplicația în engleză (`service.log`), de ex.
  `Aufnahme gestoppt. gespeichert: …`.

---

## 11. Viața cu capul

* Cap adormit: apăsați mai întâi **Trezește capul**, apoi **Citește unghiurile** — **valoarea citită înapoi** este
  dovada, nu răspunsul la comandă.
* După o perioadă mai lungă de inactivitate camera se retrage singură; serviciul o trezește la următoarea imagine (§9).
* Pozițiile sunt date în grade; accesibile sunt panoramare −180…+180° (sector blocat −58…−120°),
  înclinare −60…+90°, rotire fără funcție.

---

## 12. Actualizare

* **Automată:** „Caută actualizări la pornire” (implicit) verifică pagina de versiuni GitHub. Dacă
  există o versiune mai nouă, aceasta este descărcată, **suma de control SHA256** verificată, arhiva dezarhivată și
  programul de instalare pornit cu UAC. LunaBridge este oprit înainte și repornit după aceea. Setările din
  `C:\ProgramData\LunaBridge` sunt păstrate.
* **Manuală:** descărcați noul ZIP, dezarhivați, rulați `Install.cmd` — programul de instalare recunoaște instalarea
  existentă și păstrează legarea adaptorului (`--if-guid`, plus `--if-index` ca rezervă) și ținta
  Wi-Fi (`--wlan-ssid`). Dacă instalarea existentă cunoaște doar `--if-index`, programul de instalare
  derivă GUID-ul din el atâta timp cât adaptorul răspunde încă sub acel număr.
  Fișierele identice octet cu octet nu sunt atinse, motiv pentru care actualizarea peste o instalare care rulează funcționează.
* **Nepotrivire a sumei de control** → **nimic** nu este instalat (protecție împotriva descărcărilor defecte). Descărcați
  din nou ZIP-ul de pe pagina de versiuni.

---

## 13. Dezinstalare

* **Dezinstalează…** în client (elimină serviciul și camera virtuală) **sau**
* **`Uninstall.cmd`** din ZIP-ul dezarhivat **ca administrator** **sau**
* **Aplicații și caracteristici** → *LunaBridge*.

Setările, jurnalele și împerecherea stocată a camerei se află în `C:\ProgramData\LunaBridge` și sunt păstrate
intenționat — pentru o eliminare completă ștergeți manual acel folder.

---

## 14. Jurnale, diagnosticare, asistență

**`Diagnose.cmd`** (din ZIP) colectează un raport de stare al PC-ului (build Windows, servicii,
adaptoare, cameră virtuală) și îl scrie lângă script. **Exportă logurile (ZIP)…** în client
colectează suplimentar jurnalul GUI, setările, starea camerei și jurnalele serviciului.

Pentru o solicitare de asistență atașați **un singur** ZIP de export și indicați:

1. care pas eșuează (instalare / împerechere / Wi-Fi / imagine / cameră virtuală),
2. ce versiune de cameră (număr de serie) și ce adaptor (rândul `Wi-Fi adapter`),
3. mesajul din jurnal **cuvânt cu cuvânt** — pentru probleme Wi-Fi linia din §7 (serviciul înregistrează în germană).

---

## 15. Depanare

| Simptom | Cauză probabilă | Soluție |
|---|---|---|
| `Control channel: not connected` | serviciul nu rulează | **Pornește serviciul** (administrator), apoi **Conectare**. |
| Nicio imagine în OBS/Teams | dispozitiv greșit selectat sau serviciu oprit | verificați lista de dispozitive (§1), **Repornește imaginea**. |
| Imaginea rămâne neagră, capul pliat | camera în standby | **Trezește capul**, setați `Auto Power Off` pe *Niciodată*. |
| Împerecherea nu găsește nimic | camera oprită / BLE ocupat / nume greșit | porniți camera, goliți numele BLE, **Începe împerecherea** din nou. |
| Împerecherea reușește dar fără imagine | rețeaua camerei nu este conectată | apăsați **Conectează Wi-Fi**, verificați liniile din jurnal din §7. |
| Wi-Fi cade după standby | economisire de energie a adaptorului | Administratorul de dispozitive → **Gestionarea energiei**: debifați „Permite computerului să închidă acest dispozitiv”. |
| Internetul dispare în timp ce rulează camera | camera pe singurul adaptor Wi-Fi | folosiți **un al doilea adaptor** (§2). |
| A doua cameră nu livrează nicio imagine | același adaptor, același inel | adaptor propriu + serviciu propriu (§6). |
| Camera virtuală lipsește după o actualizare | filtrul nu este înregistrat | rulați `Install.cmd` din nou (administrator). |
| Imagine distorsionată, multiplicată, gri (OBS/Teams/Zoom) | fluxul camerei și inelul au avut dimensiuni diferite — filtrul este construit pentru un 1280×720 fix | **Instalați actualizarea** (§12): de la 1.1.7 serviciul scalează fluxul la dimensiunea inelului (întins până la 1.1.8 — vezi rândul următor). Dacă inelul tot nu corespunde, filtrul afișează **negru** în loc de o imagine deplasată, iar `service.log` numește ambele dimensiuni („WARNUNG: Ring liefert …”) — exportați logurile (§14). |
| Imaginea se blochează, canalul de control răspunde, `frames=` din `service.log` nu mai crește | camera nu livrează video pe această sesiune — calea sa live este blocată (nu o problemă de Wi-Fi, inel sau filtru) | De la **1.1.8** serviciul așteaptă aproximativ 30 s și reconstruiește singur sesiunea TCP (§9); înainte de asta **Repornește imaginea** sau reporniți serviciul. Urmărire: liniile `[stall]` din jurnal (§14). |
| Imagine întinsă lateral sau comprimată vertical (raport de aspect greșit în OBS/Teams/Zoom) | camera nu transmite 16:9 (de ex. 4:3 sau portret), în timp ce inelul și filtrul sunt fixate la 1280×720. Până la **1.1.8** ffmpeg **întindea** puternic fluxul la 1280×720 | **Instalați 1.1.10** (§12): serviciul scalează păstrând raportul de aspect și umple restul cu **bare negre** — imaginea este atunci corectă, cu negru pe laterale (sau sus/jos). Urmărire: `[stat ] Hinweis: Kamera streamt WxH …` în `service.log` (§14). |
| Nimic nu este clar | — | **Exportă logurile (ZIP)…** și §14. |

---

## 16. Fișierele din pachet

| Fișier | Scop |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | instalare / dezinstalare (administrator) |
| `Install-LunaBridge.ps1` | programul de instalare pe care îl apelează `Install.cmd` |
| `Zweite-Kamera.cmd` | creează al doilea serviciu pentru a doua cameră |
| `install-lunabridge2.ps1` | scriptul din spatele lui (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | raport de stare al PC-ului |
| `Set-LunaBridgeQuality.ps1` | schimbă calitatea imaginii unui serviciu (comutatoare + repornire); de asemenea ce apelează butonul **Aplică** din aplicație (§18) |
| `VERSION` | versiunea pachetului (o afișează și clientul) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | acest manual ca PDF |
| `README-INSTALL.md` / `.en.md` | scurt ghid de instalare |
| `THIRD-PARTY.md` / `.en.md` | licențele componentelor terțe incluse |
| `payload\` | programe, ffmpeg, cameră virtuală; `payload\client\help\` conține PDF-urile pe care le deschide butonul Ajutor |
| `payload\checksums.sha256` | sumele de control ale tuturor fișierelor din pachet (programul de instalare verifică față de ele) |

## 17. Ieșire NDI (OBS, vMix, DistroAV)

Fiecare serviciu își anunță în plus imaginea în rețea ca o **sursă NDI** — fără software
suplimentar, fără un al doilea flux de la cameră. Sursa se numește

    MACHINENAME (LunaBridge)        camera 1
    MACHINENAME (LunaBridge 2)      camera 2

Numele dinaintea parantezelor este numele de mașină Windows; el provine de la runtime-ul NDI, nu de la
LunaBridge. Exact acel șir este ceea ce alegeți în OBS (DistroAV/NDI) sau vMix.

**Cost:** niciunul, atâta timp cât nimeni nu urmărește. Fără niciun receptor atașat serviciul nu copiază niciun cadru
și nu trimite nimic; inelul este citit abia când se conectează un receptor. Urmăriți linia **NDI:** din
fereastra principală:

| Afișaj | Semnificație |
|---|---|
| `activ (1 receiver)` | un receptor este atașat, cadrele circulă |
| `activ (waiting for receivers)` | sursa este anunțată, nimeni nu urmărește |
| `off` | ieșirea NDI dezactivată (`--no-ndi`) |
| `runtime not found` | runtime-ul NDI lipsește pe acest PC (gratuit de la ndi.video) |
| `necunoscut` | serviciul este mai vechi decât această funcție |

**Cerință:** runtime-ul NDI gratuit (NDI 5 sau 6, „NDI Runtime” de la ndi.video) pe mașina care
rulează serviciul. Fără el LunaBridge continuă să funcționeze neschimbat — doar linia NDI raportează
`runtime not found`. Cât timp este așa, fereastra principală afișează un buton **Descarcă runtime-ul NDI**
lângă linia NDI; acesta deschide pagina oficială de descărcare (ndi.video). NDI Tools includ runtime-ul
și sunt gratuite. Receptorii NDI trebuie să caute în LAN/WLAN-ul normal — nu în subrețeaua AP izolată proprie
a camerei `192.168.42.0/24`.

**Dezactivare sau redenumire** — ca și numele camerei virtuale, o setare de la momentul instalării:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # fără sursă NDI
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # alt nume de sursă
```

Fără argumente, NDI este **pornit** și preia numele camerei virtuale (`--vcam-name`), adică
`LunaBridge` sau `LunaBridge 2`. Setarea se află în înregistrarea serviciului; modificarea ei ulterioară
înseamnă rularea din nou a scriptului de instalare ca administrator.

**Două camere, două surse:** camera 1 și camera 2 rulează ca servicii separate cu inele separate
(`LunaBridgeFrames`, `LunaBridgeFrames2`) — motiv pentru care în OBS apar două dispozitive NDI independente,
fiecare putând fi capturat separat.

## 18. Calitatea imaginii (scalare, GPU, claritate)

Camera trimite **720p prin Wi-Fi**. Serviciul decodează HEVC și pune cadrele NV12 în inelul partajat
din care citesc camera virtuală, previzualizarea și NDI. *Cum* face asta este o setare a serviciului:
valoarea implicită este exact comportamentul pe care îl aveați, iar la cerere scalează cu Lanczos,
decodează pe GPU și accentuează claritatea adaptiv la contrast.

| Comutator | Valori | Implicit |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= comportamentul vechi) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | dimensiunea anunțată (inel, cameră virtuală, NDI) | `1280` / `720` |

**Montaj deasupra și oglindire (`--flip`, `--mirror`).** `--flip on` rotește imaginea cu 180° — pentru
camere montate cu capul în jos pe un braț sau pe o prăjină. Este o rotire reală, nu o oglindire de axă:
serviciul calculează `hflip,vflip`. `--mirror on` oglindește orizontal (`hflip`), pentru teleprompter și
instalații cu oglindă. Ambele se află **înaintea** inelului partajat, deci sunt calculate o singură dată și sunt apoi corecte
simultan pentru camera virtuală, NDI și previzualizare — nu de trei ori.

În aplicație, cele două comutatoare se află sub **Servicii și conexiune → Geometria imaginii** („Rotește 180° (montaj deasupra sau pe braț)” și
„Oglindește orizontal”), cu butonul **Aplică geometria** imediat sub ele. Ca și scalarea și
claritatea, ele aparțin înregistrării serviciului, dar au propriul buton: **Aplică
geometria** scrie **doar** `--flip`/`--mirror` și repornește serviciul (UAC) — dimensiunea, scalarea și
claritatea rămân așa cum sunt, pentru că scriptul preia comutatoarele care nu sunt date din
înregistrarea existentă. Butonul **Aplică** din blocul de calitate de mai sus scrie geometria împreună
cu profilul selectat. Ambele butoane repornesc serviciul și necesită drepturi de administrator. Cât timp
geometria serviciului care rulează este necunoscută, comutatoarele sunt blocate — mai bine să le lăsați în pace
decât să anulați din greșeală o rotire existentă.

**Pan și tilt urmează rotirea.** Cu o imagine rotită, aplicația inversează automat direcția glisorului și a
presetului, astfel încât „stânga” chiar merge la stânga. Cu o imagine oglindită, axa orizontală este
inversată; cu 180°, ambele axe. Aceasta acoperă glisoarele, tastele săgeți și preseturile — un preset stocat
conduce întotdeauna în același loc din imagine, indiferent ce geometrie rulează.

**Notă practică despre `--hwdec cuda`:** cu decodare hardware, cadrele decodate sunt copiate înapoi din
VRAM în RAM-ul sistemului (`hwdownload`) înainte de a ajunge în inelul partajat `LunaBridgeFrames` și la NDI. Pe un
iGPU slab, două camere care rulează `--hwdec` înseamnă că această citire inversă rulează de două ori pe aceeași magistrală PCIe — pentru
720p30, decodarea pur CPU (`off`) poate da o încărcare a magistralei mai mică și rate de cadre mai stabile decât `--hwdec`.

**Modificarea în aplicație:** *Servicii și conexiune → Calitatea imaginii a serviciului* → alegeți un profil → **Aplică**.
Lista este setată pe starea **reală** (vezi §5): dacă pipeline-ul *și* dimensiunea nu corespund niciunui profil, nimic nu este
preselectat, iar linia de dedesubt spune ce raportează de fapt serviciul. **Aplică** necesită drepturi de administrator
(UAC) și repornește serviciul — imaginea cade pentru câteva secunde. **După aceea, previzualizarea,
camera virtuală și NDI preiau singure noua dimensiune a imaginii** — aplicația nu are nevoie de o
repornire; previzualizarea se reconstruiește singură la noua dimensiune. Intrarea camerei din
Teams/OBS rămâne; camera virtuală **nu** este recreată, pentru că recrearea ar lăsa
intrări duplicate.

**Modificarea într-un terminal** (același script pe care îl apelează butonul):

```powershell
# 1080p, Lanczos, decodare pe GPU
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, Lanczos pe CPU + claritate CAS
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# doar vizualizare, nu schimbă nimic
.\Set-LunaBridgeQuality.ps1 -DryRun

# înapoi la implicit (720p, fără filtre)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# fără repornire (noile comutatoare se aplică la următoarea pornire a serviciului)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Scriptul are nevoie de **drepturi de administrator** (scrie în înregistrarea serviciului). Schimbă doar
comutatoarele de calitate; numele camerei, adaptorul Wi-Fi, numele NDI și orice altceva din înregistrare rămân
așa cum erau. Scrie în jurnal la `C:\ProgramData\LunaBridge\quality.log`.

**La instalare sau actualizare** `Install-LunaBridge.ps1` acceptă aceleași setări (`-Upscale`,
`-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`). O
actualizare **fără** acele comutatoare păstrează ceea ce avea deja serviciul — setarea supraviețuiește actualizărilor,
iar dezinstalarea o elimină odată cu serviciul.

**Două note oneste.** Scalarea nu inventează detalii: sursa rămâne 720p, iar câștigul este *un* pas
bun de scalare cu Lanczos în locul unui al doilea, ieftin, în interiorul Teams sau OBS, plus claritate CAS
împotriva moliciunii pe care o lasă compresia Wi-Fi. 1440p/2160p fac imaginea mai mare,
nu mai bună. Iar comutatoarele **trebuie** să corespundă dimensiunii imaginii din inel — motiv pentru care camera virtuală citește
dimensiunea din antetul inelului și anunță exact ce produce serviciul; o dimensiune schimbată
manual fără repornirea serviciului nu vă dă nicio imagine.

**Două camere:** setarea aparține *câte unui* serviciu. Pentru camera 2 alegeți serviciul `LunaBridge2`
(`-ServiceName LunaBridge2`) sau schimbați camera în lista de camere a aplicației — lista arată atunci
valorile acelei camere.

---

## 19. Preseturi, Stream Deck/Companion și tally

### Preseturi (poziții fixe ale camerei)

Șase sloturi per cameră. Fiecare slot este un buton în bara de deasupra axelor: **clic stânga aduce**,
**clic dreapta** deschide meniul (aduce, salvează/suprascrie, redenumește, șterge). Butonul **Salvează poziția**
salvează poziția curentă pe un slot ales.

Un preset reține **pan, tilt, pasul de zoom și obiectivul** (grandangular sau tele). Obiectivul este acționat primul,
pentru că teleobiectivul deplasează întreaga fereastră de zoom — un „6×” de la obiectivul grandangular este o altă
dimensiune a imaginii după aceea. Pasul de zoom este aplicat doar când se potrivește în intervalul obiectivului anunțat;
altfel zoomul rămâne așa cum este și mișcarea este totuși corectă.

**Ce este stocat este o măsurătoare.** La salvare, aplicația citește unghiul înapoi de la cameră
în loc să ia poziția glisorului: glisorul este ultima *comandă*, iar un cap adormit nu a executat-o niciodată. După o mișcare manuală pe
gimbal, niciun preset nu mai corespunde unghiului real — evidențierea slotului dispare atunci
de la sine în loc să rămână aprinsă.

Preseturile aparțin **camerei**, nu listei: ele sunt stocate sub numele pipe al serviciului.
Două camere au prin urmare seturi separate, iar redenumirea unei camere în interfață nu le pierde.
Ele se află în `settings.json` lângă celelalte setări.

| Tastă | Efect |
|---|---|
| `Ctrl+1` … `Ctrl+6` | aduce presetul 1–6 (și tastatura numerică) |
| `Ctrl+R` | pornește/oprește înregistrarea |

Scurtăturile funcționează cât timp fereastra principală are focus — indiferent ce câmp este selectat.

### Endpoint local de control (Stream Deck, Companion)

Un mic serviciu HTTP pe **`127.0.0.1`**, **oprit** implicit. Porniți-l în **Setări**
(„Endpoint local de control”, port implicit **17823**). Ascultă exclusiv pe bucla locală (loopback), deci nu este
accesibil din exterior; un program care deschide un port face asta doar la o cerere explicită.

| Apel | Efect |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | aduce presetul |
| `POST /api/recording/start` | pornește înregistrarea |
| `POST /api/recording/stop` | oprește înregistrarea |
| `POST /api/recording/toggle` | comută înregistrarea |
| `POST /api/tracking/toggle` | comută Deep Tracking |
| `POST /api/patrol/start` | pornește patrularea (punctele finale și viteza din setări) |
| `POST /api/patrol/stop` | încheie patrularea (nu pauză — o telecomandă nu are buton de reluare) |
| `POST /api/patrol/toggle` | comută patrularea |
| `POST /api/replay/save` | salvează bufferul de reluare instantanee |
| `GET /api/status` | starea ca JSON |

Răspunsurile sunt JSON — și erorile, așa că `curl | jq` nu se împiedică de o pagină HTML. O cale necunoscută dă
`404`, un verb greșit `405` (un `GET /api/recording/start` nu comută nimic), un preset în afara intervalului 1–6
`400`. Starea provine din aceeași interogare pe care o afișează fereastra; comenzile o actualizează imediat, așa că o
interogare imediat după un `POST` nu raportează starea de dinainte. Câmpurile pe care serviciul nu le cunoaște
sunt **omise** din JSON în loc să raporteze `0` — „necunoscut” și „0 %” sunt afirmații diferite.

```powershell
# vizualizare
curl.exe -s http://127.0.0.1:17823/api/status | jq

# aduce presetul 3, comută înregistrarea
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# patrulare pornită și oprită din nou
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

În **Bitfocus Companion**, un buton *Generic HTTP* cu `POST` către
`http://127.0.0.1:17823/api/preset/3` este suficient; un câmp de stare citește `GET /api/status` și afișează
de ex. `Recording` sau `Tally`. **Notă:** `/api/replay/save` scrie secundele din buffer ca un clip pe
disc — pentru asta **serviciul** trebuie să ruleze cu `--replay-seconds <seconds>`. Fără buffer, apelul
răspunde onest `409` cu un motiv (`der Dienst läuft ohne Instant-Replay-Puffer`) în loc să
raporteze succes; calea scrisă se află în `Detail`. Vezi capitolul 24.

### Indicarea înregistrării și a tally-ului

Pe imaginea de previzualizare, aplicația arată ce raportează camera și receptorul NDI:

| Indicație | Semnificație |
|---|---|
| cadru roșu + `REC` | camera înregistrează |
| cadru verde + `PROGRAM` | un receptor NDI are imaginea pe program (OBS DistroAV, vMix, TriCaster) |
| cadru portocaliu + `PREVIZUALIZARE` | un receptor NDI o afișează în previzualizare |

Tally-ul provine din `NDIlib_send_get_tally` în emițătorul NDI al serviciului și apare de
asemenea în `GET /api/status` (câmpul `Tally`). Dacă runtime-ul NDI lipsește sau serviciul nu
spune nimic despre tally, aplicația nu afișează **niciun** cadru: un cadru verde ar fi aici o
afirmație, iar „nimeni nu captează” și „nu știu” nu sunt același lucru.

---

## 20. Telemetria hardware a camerei (baterie, card SD, temperatură)

Linia **Hardware:** din bara de stare arată ce raportează camera despre sine — nu ce presupune
LunaBridge:

| Valoare | Sursă în interiorul camerei |
|---|---|
| `baterie 99 %` | notificarea 8195/8196 (`BatteryInfo.level`); fără un câmp de scală, valoarea este deja un procent |
| `la rețea` | `power_type = ADAPTER_` în același mesaj — aceasta înseamnă alimentare de la rețea |
| `baterie 31 °C` | `BatteryInfo.temperature`, dacă camera îl trimite |
| `SD liber 100 GB din 128 GB` | răspunsul la `cmd 166` (`GetStorageResp`) sau notificarea 8198 |
| `fără card SD`, `card SD plin`, `card SD neformatat`, … | `card_state` din același răspuns |
| `poate înregistra 1:30` | notificarea 8225 (`StorageEncRemainInfo.record_time`, câmpul 1) |
| `camera 38 °C` | notificarea 8214 (`TempState.value`), cu `fierbinte!` la `HIGH`/`HIGH_SHUTDOWN` |

**Ce nu este afișat în mod deliberat.** Dacă camera nu a raportat încă, linia afișează `încă nicio raportare de la cameră` — nu 0. Diferența contează: o baterie raportată la 0 % înseamnă „pe
cale de a muri”, o raportare lipsă înseamnă „nu știu”. O afișare care ar confunda cele două ar
întrerupe o înregistrare care încă rulează. Din același motiv, `GET /api/status` **omite**
complet câmpurile necunoscute, în loc să le trimită drept 0 sau drept un substitut null.

**Culoare.** Linia devine **portocalie** când bateria scade sub 15 %, mai puțin de 5 % din card
este liber, starea cardului nu permite înregistrarea sau temperatura raportează `HIGH`.
Portocaliul este un avertisment; o înregistrare în sine este **roșie** (vezi §19). Un script de
control poate citi aceleași valori din `/api/status` (`BatteryPercent`, `BatteryCharging`,
`SdFreeBytes`, `SdTotalBytes`, `SdRemainingSeconds`, `Temperature`).

**De ce este interogat nivelul cardului.** Bateria sosește de la sine (8195); nivelul cardului nu
— notificarea 8198 se declanșează doar la o schimbare (card introdus/scos, formatare), în timp ce
fișierul crește continuu în timpul unei înregistrări. Serviciul întreabă deci `cmd 166` la fiecare
30 de secunde cât timp legătura este activă, astfel încât valoarea are cel mult jumătate de minut.

**Stadiul verificării.** Numerele câmpurilor și valorile enum provin din dump-ul APK; decodorul este
fixat pe o captură exactă la nivel de octeți a unui mesaj real de baterie și este acoperit de teste
unitare (`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Compararea valorilor **afișate** cu o
cameră în funcțiune (baterie, card, temperatură) este încă în curs — până atunci: linia arată doar
ce a fost raportat, dar dacă camera trimite într-adevăr fiecare valoare nu este măsurat.

## 21. Legarea Wi-Fi-ului camerei de exact o singură placă

În setări, sub **Placă Wi-Fi**, există un buton **Leagă profilul doar de această placă**.
Acesta scrie profilul Wi-Fi Windows al camerei pe placa selectată și **îl elimină de pe orice
altă placă wireless** — pasul pe care altfel l-ai tasta manual în lista Wi-Fi din Windows:
caută SSID-ul, introdu parola și speră că placa integrată nu găsește camera mai repede.

**De ce curățarea este de fapt esențială.** Un profil salvat fără `interface=` este oferit pe
**fiecare** placă wireless. Windows preferă atunci AP-ul camerei (192.168.42.x) în fața rețelei de
acasă de îndată ce acesta este în rază — conexiunea la internet cade în mijlocul unei înregistrări
fără o cauză vizibilă. Pe o mașină cu trei plăci wireless (integrată, două USB), profilul camerei
ajunge deci pe toate trei, deși îi aparține doar uneia. Acesta este cazul normal după o schimbare.

**De unde provin SSID-ul și parola.** Din **împerechere** (§4). Fără aceasta, butonul nu scrie
niciun profil și spune acest lucru. O placă LAN nu poate purta un profil Wi-Fi; dacă una se
află în listă, butonul refuză, în loc să producă o eroare netsh care pare o problemă reală.

**Citirea jurnalului.** Fiecare linie poartă un tip și un rezultat:

| Tip | înseamnă |
|---|---|
| `Preflight` | verificat sau curățat **înainte** de scriere (include înlocuirea unui profil vechi) |
| `OtherAdapter` | profil eliminat de pe altă placă (sau: nu era prezent acolo) |
| `Import` | profil scris pe placa aleasă — pentru toți utilizatorii, astfel încât serviciul se poate conecta |
| `Verify` | listele de profiluri **recitite** — doar această linie decide |

Motivul ultimei linii: `netsh wlan add profile` raportează „succes” chiar și atunci când nu a
rezultat nimic utilizabil, iar codul său de ieșire este nesigur. Un `Import/Ok` nu este deci o
dovadă. Finalizat înseamnă `Verify/Ok` pe placa țintă **și** `Verify/Ok` pe oricare alta.

**Înlocuirea unui profil — și ce face diferit butonul din fereastra principală.** Butonul din setări
înlocuiește un profil existent; Wi-Fi-ul camerei care rulează cade scurt. Raționamentul: parola de la
cameră este autoritativă, un profil dintr-o împerechere anterioară poartă cheia veche și eșuează cu
„nu se poate conecta” în timp ce totul pare configurat. Butonul **Conectează Wi-Fi** din fereastra
principală funcționează diferit: creează un profil **absent** (aceeași secvență, apoi se conectează
din nou), dar îl lasă neatins pe cel **existent** — astfel o legătură activă nu este întreruptă de un
clic. El configurează ceva doar atunci când placa este cea **legată în setări**: doar atunci SSID-ul,
placa și GUID-ul plăcii aparțin demonstrabil împreună. Pentru o a doua cameră, doar serviciul îi
cunoaște placa — acolo nu se scrie nimic, în loc să se pună profilul primei camere pe placa greșită.

**Lista de selecție afișează doar plăcile care pot purta un profil.** Plăcile virtuale
`LAN-Verbindung*` pe care Windows le pune lângă fiecare placă Wi-Fi (Wi-Fi Direct) se
raportează ca wireless, dar nu sunt în listă: un profil pe o astfel de placă nu este niciodată
folosit. Ce rămâne în listă este ceea ce contează — placa integrată și dongle-urile USB.

**Ce nu face butonul.** Nu instalează niciun driver, nu redenumește nicio placă și nu atinge
împerecherea BLE. **Serviciul** preia placa aleasă doar când **salvezi** setările (se leagă
prin `--if-guid`, vezi §8).

**Stadiul verificării.** Secvența este testată împotriva unui `netsh` simulat
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): ordinea, curățarea celorlalte plăci,
înlocuirea și pașii de verificare. Măsurat pe o configurație reală (2026-12-05, trei plăci
wireless): după legare, camera 1 (`WLAN 3`) poartă exact `Luna Ultra XXXXXX.OSC`, camera 2
(`WLAN 4`) exact `Luna Ultra 9SVKRS.OSC`, iar placa de internet (`WLAN 2`) nu poartă **niciun**
profil Luna; ambele servicii raportează `connected=True` la 30 fps după aceea. Ce rămâne
nemăsurat este cazul „schimbă placa și leagă imediat” — acolo **ordinea** este dovedită,
comportamentul Windows la importul pe o placă USB **tocmai conectată** nu.

## 22. Preluarea înregistrărilor de pe cardul de memorie al camerei

Butonul **Înregistrări…** din antetul ferestrei principale (lângă **Setări**) deschide
browserul de clipuri: videoclipurile care se află pe cardul **din interiorul camerei** —
privește-le și trage-le pe PC fără a scoate cardul.

| Coloană | Sursă |
|---|---|
| `Fișier` | `GET_FILE_LIST` (cmd 13) — **un** rând per înregistrare, deși pe card se află două fișiere (vezi mai jos) |
| `Înregistrat` | `GET_FILEINFO_LIST` (cmd 38); dacă camera rămâne mută, preluat din **numele de fișier** al camerei — marcat `(from the file name)` |
| `Durată` | doar cmd 38 — altfel `–`, niciodată ghicit |
| `Dimensiune` | răspunsul de antet al serviciului de fișiere al camerei, completat după afișarea listei |

**Lista vine prin serviciu; descărcarea merge direct la cameră.** Camera permite exact **un**
client de control: dacă browserul s-ar conecta a doua oară, camera ar renunța la sesiunea live
care rulează (măsurat 2026-12-06 — imaginea a murit). Lista este deci preluată de **serviciu**
în propria sa sesiune (cmd 13/38 pe canalul de control); doar fișierele în sine merg direct la
cameră, prin serviciul său de fișiere HTTP (`192.168.42.1`). Acel serviciu acceptă și intervale
de octeți (Range).

**Două fișiere, o înregistrare.** Lângă fiecare înregistrare, camera stochează `VID_*.mp4` și copia sa de
rezoluție redusă `LRV_*.lrv` (materialul de previzualizare al aplicației de telefon) — același marcaj temporal
pe ambele. Browserul le combină într-**un** singur rând; fișierul real `VID_*.mp4` este cel afișat și descărcat.

**De ce dimensiunea necesită un ocol.** La `HEAD` se răspunde cu `405 Not Allowed` (nginx 1.24.0) —
o interogare de dimensiune doar pe antet nu există acolo. Se trimite deci o cerere pentru **un**
octet (`Range: bytes=0-0`); camera răspunde `206 Partial Content` cu `Content-Range: bytes
0-0/<total size>`. Corpul nu este niciodată citit — doar anteturile traversează rețeaua.
Dimensiunile sunt preluate **după** ce lista este afișată (câte șase o dată), astfel încât o cameră
care nu raportează nicio lungime nu blochează lista; fără un răspuns, dimensiunea rămâne `necunoscut`.

**Descărcarea.** Alege un folder țintă (implicit: folderul Videoclipuri al utilizatorului), apoi
**Descarcă tot…** sau **Descarcă selecția…**. Cu nimic selectat, **Descarcă selecția…** descarcă tot.
Fișierele sunt salvate **unul după altul** — camera ar trebui să continue să transmită în timpul scrierii:

- Fișierul este scris mai întâi în `<target>.part` și este redenumit doar după ultimul octet. O
anulare (camera dispărută) lasă astfel un `.part` evident **neterminat** și niciodată un MP4 pe
jumătate care pare complet. **Anulează** face exact acest lucru — `.part` rămâne ca dovadă.
- Unui nume deja luat i se adaugă ` (1)`: o descărcare nu suprascrie niciodată o înregistrare
existentă.
- Fiecare fișier este raportat separat, niciodată ca lot: un fișier care eșuează la mijlocul listei
nu trece drept succes. La final, linia afișează `x of y saved to <folder>` plus numărul de eșecuri.

**Nimic de pe card nu este modificat.** Aici nu există ștergere, redenumire sau suprascriere —
doar citire și descărcare.

**Stadiul verificării.** Măsurat pe camera reală (2026-12-06, camera 1, card real cu 39 de înregistrări):
`cmd 13` returnează 78 de intrări (`VID_*.mp4` + `LRV_*.lrv` per înregistrare), `cmd 38` rămâne mut — de
aceea data provine din numele de fișiere, iar **lungimea** rămâne deschisă. O descărcare pe aceeași cale
a fost efectuată live: **53.4 MB**, exact la nivel de octeți dimensiunea pe care camera a anunțat-o în
`Content-Range`. Acoperit de teste unitare (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: grupare, construirea numelui, coliziune de nume, fluxul `.part`) și de
comutatoarele `LunaBridge.Probe` `--filelist`, `--filesize`, `--download`.

**Ce lipsește în mod deliberat încă.** **Miniaturile** din conducta de extensie **nu** sunt
implementate — lista arată nume, dată, lungime și dimensiune, fără cadru fix. Și cât timp
camera nu răspunde la cmd 38, coloana `Durată` rămâne goală; aceasta este o proprietate a
camerei, nu o omisiune.

---

## 23. Patrularea și decalajul de urmărire

Două piese pentru imagine care aparțin împreună: camera ar trebui să se **mişte singură**
(panoramare înainte și înapoi între două poziții) — iar în timp ce urmărește o persoană, acea
persoană ar trebui să stea **nu exact în centru**, ci compusă corect în cadru. Ambele se află
în fila **Cameră** a ferestrei principale (sub *Mai multe* în aranjarea Asistent).

### Patrularea („patrulare lină”)

Două poziții salvate, înainte și înapoi între ele — lent și uniform, nu în salturi. Punctele finale
sunt **sloturi de preset**: alege *de la* și *până la* (1–6), plus `speed` în grade pe secundă și
`dwell per end` în secunde. **Pornire patrulare** începe, **Oprire patrulare** o încheie.

| Câmp | Interval | Implicit |
|---|---|---|
| Viteză | 0.5 … 60 °/s (sub aceasta stă pe loc, peste este un salt) | 6 |
| Staționare la capete | 0 … 3600 s | 3 |

**De ce nu tremură.** Patrularea acționează **maneta virtuală** a camerei (`cmd 226 MOVE` cu o
încărcătură `VirtualRC`, eliberată cu un `VirtualRC` gol) în loc să înlănțuie unghiuri țintă. Un lanț
de ținte pornește o nouă rampă de intrare/ieșire pentru fiecare pas în parte și arată ca un motor pas
cu pas; o împingere a manetei este o comandă de **viteză**, iar capul se deplasează lin până când este
eliberat. Rata de schimb a fost măsurată pe dispozitiv (2026-12-07): maneta 10 → **0.68 °/s**, maneta
30 → **2.05 °/s**, maneta 60 → **4.13 °/s**, adică liniar la **0.0688 °/s per unitate de manetă**.
Dacă camera respinge comanda de deplasare, jurnalul o spune (`Patrulare: camera a refuzat comanda de deplasare (<reason>) — patrularea rulează, dar nu lin.`) în loc să prefacă că patrularea este lină.

**Suspendare în loc de luptă.** Orice mișcare manuală a capului — **centrează**, aducerea unui preset, o
tragere a unui glisor de axă — **suspendă** patrularea, în loc ca două locuri să regleze una împotriva
celeilalte. La fel se întâmplă de îndată ce se activează **urmărirea profundă**: capul este necesar
atunci. În ambele cazuri, linia de stare spune *de ce* a fost suspendată („mișcare manuală”, „urmărirea
rulează”). Un clic pe **Oprire patrulare** o reia din același loc, un al doilea o încheie definitiv.

**Ce nu funcționează.** Cât timp patrularea rulează, punctele finale, viteza și staționarea sunt
**blocate** (modificarea lor în timpul rulării ar îndoi bucla de control care rulează la jumătatea
drumului). *De la* și *până la* nu trebuie să fie același loc, iar un slot gol este raportat în loc să
fie condus în tăcere spre el. Patrularea aparține **camerei** — setarea sa se află în `settings.json` sub
numele de canal al serviciului, iar o schimbare de canal o preia (și suspendă o patrulare care rulează).

### Decalajul de urmărire (încadrare în timpul urmăririi profunde)

Urmărirea profundă centrează singură persoana urmărită. Pentru regula treimilor însă, persoana
ar trebui să stea **lângă** centru. Caseta de selectare **Ține persoana în acest loc**
activează acest lucru, glisoarele `X` (dreapta/stânga) și `Y` (sus/jos) setează locul, iar
**Poziții fixe** oferă aceleași nouă locuri ca aplicația Insta360.

**Locul este setat o singură dată; camera îl ține singură.** O modificare trimite `cmd 244
SET_PRESET_COMPOSITION` **o singură dată** — comanda poartă **punctul** pe care ar trebui să stea
centrul persoanei (o fracțiune de cadru, vezi mai jos) împreună cu geometria **markerului** aplicației
(`0.0591 × 0.1051`); de atunci, propria buclă de control a camerei face urmărirea. Nu mai există nicio
buclă închisă în PC: o versiune anterioară trimitea pași mici de unghi la un interval de 250 ms, iar
acele tick-uri erau citite de cameră ca o nouă pornire a propriului controller și făceau imaginea să
tremure. Camera nu raportează niciodată încadrarea înapoi (nu există mesajul `8318`), așa că interfața
supraveghează singură dreptunghiul de urmărire `0x85` pentru a vedea dacă locul a ajuns într-adevăr.

**Decalajul este în fracțiuni de cadru, nu în grade.** `X = 0.15` înseamnă „spre dreapta cu
0.15 din lățimea cadrului” — iar aceasta rămâne aceeași încadrare indiferent dacă ești pe
obiectivul grandangular sau la 22× tele; în grade, aceeași valoare ar fi o imagine complet
diferită la zoom. Glisoarele merg de la −0.45 la +0.45 (la 0.45 persoana stă aproape de
margine) și implicit la 0. **Poziții fixe** setează glisoarele pe unul dintre nouă locuri;
acesta este apoi trimis prin exact același calcul ca ajustarea fină liberă.

| Poziție fixă | x | y |
|---|---|---|
| Stânga | 0.267 | 0.447 |
| Centru | 0.470 | 0.447 |
| Dreapta | 0.674 | 0.447 |
| Sus stânga | 0.267 | 0.224 |
| Sus | 0.470 | 0.224 |
| Sus dreapta | 0.674 | 0.224 |
| Jos stânga | 0.267 | 0.671 |
| Jos | 0.470 | 0.671 |
| Jos dreapta | 0.674 | 0.671 |

(x spre dreapta, y în jos; acestea sunt cele nouă puncte de grilă ale aplicației ca fracțiuni de cadru.)

**Linia de stare** de sub bloc spune unde se află locul:

| Linie | Semnificație |
|---|---|
| `Decalaj oprit.` | caseta de selectare este debifată. |
| `Fără decalaj — camera centrează singură.` | activat, dar X și Y sunt 0. |
| `Se așteaptă urmărirea profundă (dreptunghiul trebuie să fie activ).` | activat, dar încă niciun dreptunghi de urmărire. |
| `Se setează locul …` | comanda este pe drum. |
| `Ține <spot> — camera a reîncadrat (<n>× setat).` | dreptunghiul de urmărire s-a mutat pe loc. |
| `Set: <spot> (<n>×) — the camera has not visibly re-framed yet.` | trimis, dar dreptunghiul nu s-a mișcat (încă). |
| `Camera nu a confirmat locul — reîncearcă în scurt timp (nu în ritmul buclei, ca imaginea să rămână stabilă).` | o setare eșuată este reîncercată cu pauze crescânde (0.6 s, apoi până la 4 s), nu la tick-ul buclei. |

**Măsurat pe dispozitiv (2026-12-07).** Cu ținta la `x 0.267 / y 0.447`, dreptunghiul subiectului s-a
mutat de la `0.400 / 0.191` la `0.149 / 0.111` și s-a stabilizat cu centrul la `0.295 / 0.454` — locul
solicitat, într-o sutime de cadru. Rândul de sus (`y 0.223`) este limitat la marginea cadrului când
dreptunghiul persoanei este înalt: markerul nu îl poate atinge, iar camera îl fixează în partea de sus —
acesta este comportamentul camerei înseși, nu o eroare în client, și este ceea ce arată și aplicația.
Deoarece camera nu raportează niciodată încadrarea înapoi (fără `8318`), „acceptat” nu înseamnă „ținut”,
motiv pentru care interfața supraveghează singură dreptunghiul de urmărire și scrie „a reîncadrat” sau
„nu a reîncadrat încă vizibil”. Iar marginea din stânga nu este locul: comanda vrea punctul **central**
— trimiterea dimensiunii persoanei în locul markerului face ca comanda să pară că nu face nimic.

### Prin endpoint-ul local de control

`POST /api/patrol/start`, `/api/patrol/stop` și `/api/patrol/toggle` comută patrularea (§19). În
`GET /api/status`, starea lor apare ca câmpurile **`Patrol`** („Patrulează slotul 1 ↔ slotul 3 …”,
absent când patrularea este oprită) și **`TrackingOffset`** („X +0.15 / Y 0”, absent fără un decalaj
activ) — astfel o sală de control poate distinge „oprit” de „serviciul nu cunoaște acel câmp”.

### Stadiul verificării

Ambele sunt acoperite de **teste unitare** (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): linearitatea și sincronizarea patrulării, întoarcerea și
staționarea, pauza forțată și calculul locului decalajului și tranzițiile de stare.

**Măsurat pe dispozitiv (2026-12-07).** Schimbul manetei de patrulare este liniar la **0.0688 °/s per
unitate de manetă** (maneta 10 → 0.68 °/s, 30 → 2.05, 60 → 4.13), iar decalajul a fost măsurat față de
o persoană reală: cu ținta la `x 0.267 / y 0.447`, dreptunghiul s-a stabilizat cu centrul la `0.295 /
0.454`. Ce rămâne deschis este că acestea sunt măsurări singulare — dacă același lucru este valabil
pentru fiecare încadrare și fiecare persoană este următorul pas de măsurare, nu un rezultat finalizat.

---

## 24. Reluarea instantanee pe PC

Ultimele secunde ale camerei se află în memoria serviciului și pot fi scrise pe disc ca un clip
la apăsarea unui buton — fără a atinge camera și fără a întrerupe înregistrarea.

### Activarea

Bufferul este **oprit implicit** (costă memorie; cine nu are nevoie de el nu ar trebui să
plătească pentru el). Serviciul îl activează cu două comutatoare:

| Comutator | Semnificație |
|---|---|
| `--replay-seconds <n>` | lungimea ferestrei în secunde; `0` (implicit) înseamnă **oprit** |
| `--replay-dir <folder>` | folderul țintă; implicit este `Clips` lângă executabilul serviciului |

Ce este stocat în buffer sunt datele de imagine **codificate** (HEVC), nu cadrele decodate: 30
de secunde sunt câțiva megaocteți în loc de câțiva gigaocteți. Salvarea doar reîmpachetează,
**nu recodează** — clipul este bit cu bit ceea ce a livrat camera.

### Salvarea

Trei moduri de a face același lucru:

* Butonul **Salvează reluarea** din blocul *Înregistrare* al aplicației (vizibil de îndată ce
serviciul rulează cu un buffer; fără un buffer, blocul nu este afișat deloc).
* Scurtătura **`Ctrl+Shift+R`** (`Ctrl+R` singur comută în continuare înregistrarea).
* `POST /api/replay/save` prin endpoint-ul local de control (§19) — de ex. de pe Stream Deck sau Companion.

Clipul începe întotdeauna la un **cadru cheie**, astfel încât este decodabil de la primul său
cadru. Numele de fișier poartă momentul salvării (`Replay_2026-12-06_11-04-33.mp4`) — care este
ceea ce oamenii înțeleg prin „chiar acum”. Bufferul **nu** este golit la salvare: două reluări
una după alta sunt o acțiune normală, a doua nu trebuie să vină goală.

Sub buton, aplicația arată cât este în prezent în buffer (`28,4 s / 41,2 MB gepuffert (Fenster
30 s)`), calea ultimului clip scris — sau motivul pentru care ultima încercare a eșuat (de ex.
„bufferul este gol”, imediat după o pornire).

### Stadiul verificării

Bufferul și remux-ul sunt acoperite de **teste unitare** (`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`):
fereastra și plafonul de octeți, tăierea la cadrul cheie, o cerere mai scurtă și un clip fără cadru cheie
(este apoi marcat ca atare). Un test rulează remux-ul **cu ffmpeg real** pe fișierul de test și reverifică
fișierul (ffprobe raportează HEVC 1280×720, o rulare completă de decodare se încheie).

**Nicio reluare nu a fost declanșată încă împotriva unei camere reale** — acesta este următorul pas de măsurare.

---

## 25. Interfața, universul de culori și resetarea

### Cele trei aranjamente

Clientul poate fi rearanjat sub **Suprafață** în antet — **Asistent**, **Cockpit** și
**Studio**. Toate trei apelează aceleași **funcții**; doar aranjarea diferă, iar alegerea este
reținută.

| Aranjament | Ce afișează |
|---|---|
| **Asistent** | cele trei acțiuni frecvente în față — **Pornire înregistrare** (subtitlu *pe cardul camerei*, sau **Oprire înregistrare**, *rulează — oprește aici*), **Salvează ultimele secunde** (*reluare instantanee din imaginea live*) și **Aliniază capul** (*centrează, trezește sau adu un preset*). O linie de stare urmărește camera (`Se verifică camera …`, `Camera <name> este pregătită — imaginea rulează la <n> fps.`, `Camera <name> este conectată — imaginea este încă în așteptare.`, `Camera <name> is not connected — "Connect Wi-Fi" is under "More".`). Tot restul se află sub expanderul **Mai multe — cap, presete, calea imaginii, conexiune, diagnosticare**. |
| **Cockpit** | tabloul complet — conținutul din spatele filelor **Cameră**, **Imagine**, **Diagnosticare** și **Jurnal**. Acesta este aranjamentul descris în §5. |
| **Studio** | control în stânga, o previzualizare live mare în dreapta. |

### Universul de culori

Comutatorul **universul de culori** se află în antet (tooltip `Comută schema de culori (actuală: …)`) și
parcurge **Ca Windows**, **Luminos** și **Întunecat**. În universul întunecat, **barele de titlu** Windows
sunt pictate împreună cu fereastra — altfel o bandă luminoasă ar sta deasupra unei ferestre întunecate. Tema
este aplicată înainte ca prima fereastră să fie desenată, astfel încât nimic nu clipește în alb la pornire.

### Resetarea per fereastră

Fiecare fereastră de setări are un buton **Resetează**. Acesta readuce **câmpurile acelei ferestre**
la valorile lor implicite — nimic altceva. Întreabă mai întâi: *„Readuci toate câmpurile din această
fereastră la valorile implicite? Împerecherea cu camera se păstrează.”* Cuplarea camerei este
**păstrată** (cheia Wi-Fi, camera împerecheată, placa aleasă), iar **nimic nu este scris până nu
apeși Salvează** — jurnalul afișează apoi *„Câmpuri readuse la valorile implicite — încă nesalvate.”*
O resetare pe care nu ai intenționat-o poate fi totuși aruncată închizând fereastra fără a salva.

Pentru fereastra principală vezi §5; pentru patrulare și încadrarea în timpul urmăririi vezi §23.

---

LunaBridge este un proiect independent, neafiliat cu Insta360 (Arashi Vision Inc.). „Insta360”
și „Luna” sunt mărci comerciale ale Arashi Vision Inc., folosite aici doar pentru identificare.
Licență: Apache-2.0.
