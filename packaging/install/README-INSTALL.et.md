# LunaBridge — paigaldamine Windowsi arvutisse

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [**Eesti**](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge muudab **Insta360 Luna Ultra** tavaliseks Windowsi kaameraks. Arvuti
tõmbab kaamerast otsepildi Wi-Fi kaudu, dekodeerib selle GPU-l ja
avaldab selle **kahes** kohas:

| Kaamera tee | Nimi rakendustes | Ette nähtud |
|---|---|---|
| **Media Foundation** (kaasaegne virtuaalkaamera) | `LunaBridge (Windowsi virtuaalkaamera)` | Teams, Camera app, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, vanemad Win32-rakendused |

Mõlemad näitavad sama pilti. Vali see, mida sinu rakendus pakub.

---

## 1. Nõuded

* Windows 10 **2004 või uuem** (build 19041) või Windows 11 — vanematel buildidel
  pole virtuaalset Media Foundationi kaamerat
* 64-bitine arvuti, ~1 GB vaba kettal C:
* Administraatori õigused **ainult paigaldamiseks** (Windowsi teenus + COM-registreerimine)
* Kaamera sisse lülitatud, arvuti ühendatud kaamera **enda Wi-Fi**ga (`Luna Ultra … OSC`)
* .NET pole vajalik — rakendused toovad oma runtime'i ise kaasa

> **Windows hoiatab käivitamisel:** failid pole allkirjastatud (koodiallkirja
> sertifikaati pole). SmartScreen teatab „tundmatu avaldaja“ — „Rohkem teavet“ →
> „Käivita ikkagi“. See on ootuspärane.

## 2. Paigaldamine

1. Pakenda ZIP lahti **püsivasse** kausta, nt `C:\Temp\LunaBridge-<Version>`
   (otse ZIP-ist paigaldamine töötab, aga siis osutab desinstallimisteave
   temp-kausta).
2. Topeltklõps **`Install.cmd`** → kinnita UAC-küsimus.
3. Oota, kuni see lõpeb (`=== installation succeeded ===`). Logi kirjutatakse
   faili `C:\ProgramData\LunaBridge\install.log`.

Mida paigaldaja teeb:

| Samm | Siht |
|---|---|
| Kopeeri | `C:\ProgramData\LunaBridge` (`app\` teenus, `client\` kasutajaliides, `bin\ffmpeg.exe`, filter, MF DLL) |
| Registreeri | Media Foundationi kaamera + DirectShow filter, masinaüleselt asukohas `HKLM\SOFTWARE\Classes\CLSID` |
| Teenus | Windowsi teenus `LunaBridge`, autostart, kokkujooksmisel taaskäivitus, logi `service.log` |
| Otseteed | Start-menüü + töölaud → `LunaBridge-Client` |
| Kirje | „Rakendused ja funktsioonid“, desinstallitav Windowsi seadetest |

Kaamera IP, mis pole `192.168.42.1`? Siis käsureal:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Kõik teated järgivad Windowsi kuvakeelt. Seda saab määrata
valikuga `-Language de` või `-Language en`. Sama kehtib kontrolli kohta:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Pildikvaliteet (valikuline)

Vaikimisi edastab teenus **720p ilma filtriteta** — täpselt sama pilt, mis sul varem oli. Kui
soovid enamat, saad selle paigaldamise ajal kaasa anda (see määrab ainult teenuse kvaliteedilipud):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Valikud: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Värskendus ilma nende valikuteta jätab kehtiva seade puutumata.** Hiljem saab seda
igal ajal kliendis muuta jaotises **Teenused & ühendus → Teenuse pildikvaliteet** (sama
`Set-LunaBridgeQuality.ps1` skript, üks UAC-küsimus, teenus taaskäivitub). Üksikasjad: juhendi §18.

### Teine kaamera (valikuline)

Iga kaamera vajab **omaette Wi-Fi-adapterit** — Windows ei saa olla korraga sinu kodu-/kontori-
võrgus ja kaamera võrgus sama adapteri peal. Kes seob kaamera arvuti ainsa Wi-Fi-adapteri
kaudu, kaotab selle adapteri internetiühenduse.

1. Ühenda teine Wi-Fi-adapter teise kaamera võrku (`Luna Ultra … OSC`).
2. Käivita sellest kaustast **`Zweite-Kamera.cmd`** (üks UAC-küsimus). See küsib adapteri indeksit
   — Enter võtab 46. Klient näitab indeksit real **Wi-Fi adapter** või käivita
   `netsh interface ipv4 show interfaces`.
3. Kaamera 2 ilmub nimega **`LunaBridge 2 Virtual Camera`** (DirectShow) või `LunaBridge 2
   (Windowsi virtuaalkaamera)` (Media Foundation). Vali kaamera kliendi ülaosas —
   rida **Wi-Fi adapter** näitab siis *selle* kaamera võrku (`WLAN 4 (ifIndex 46)`).

Kliendis on ka: **Abi** (lühijuhend rakenduse sees pluss paketis olevad PDF-id — töötab
ilma internetita, st ka kaamera Wi-Fi-s), **Ekspordi logid (ZIP)** tugijuhtumite jaoks (logi,
seaded, mõlema kaamera olek, adapteri-/võrguandmed, teenuse login), **Otsi käivitamisel värskendusi**
koos *Kontrolli kohe*-ga ja **Desinstalli** teenuse ja virtuaalkaamera jaoks.

## 3. Kaamera ühendamine

1. Lülita kaamera sisse (selle OSC-Wi-Fi käivitub alles siis). Ühenda arvuti Wi-Fi-võrku
   `Luna Ultra … OSC` **ühe korra käsitsi** — just siis loob Windows profiili ja hiljem saab
   teenus kasutada ainult olemasolevat profiili.
2. Käivita **`LunaBridge-Client`** (töölaua otsetee). **Teenus ühendub käivitumisel ise
   salvestatud kaamera Wi-Fi-ga** ja kirjutab tulemuse logisse, nt
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Kui see
   ebaõnnestub, on logis hoiatus koos lihtsas keeles vihjega, nt
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` või
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (teenuse teated on saksa keeles).
3. Kui ühendus **hiljem katkeb**, vajuta kliendis **`Ühenda Wi-Fi`** — ilma Windowsi Wi-Fi
   seadeteta. See eeldab siiski võrku, mis oli **ühe korra käsitsi seotud**. Midagi ei pea
   siiski vajutama: **nii kaua kui pilti ei saabu, kordab teenus ühendumist iga minut**
   (lülita see välja valikuga `--wlan-retry-sec 0`). Nii võid kaamera hiljem sisse lülitada —
   teenus toob selle ise ja logib
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Ülaosas olevad read näitavad olekut: **Teenus**, **Juhtkanal**, **Pilt** (fps, kaadrid),
   **Pea nurk**, **Wi-Fi adapter** (`WLAN 4 (ifIndex 46)`) ja **Kaamera**. Nende kõrval on nupud
   **Ühenda**, **Käivita/Peata teenus**, **Taaskäivita/Peata pilt**, kaamera pea liugurid ja
   **Abi** (lühijuhend rakenduse sees, pluss selle paketi PDF-id).

## 4. Kaamera valimine rakenduses

* **Teams / Camera app / brauser:** kaamera `LunaBridge (Windowsi virtuaalkaamera)`
* **OBS:** allikas „Video Capture Device“ → `LunaBridge Virtual Camera`

Vaikeväärtused (muudetavad DirectShow atribuudidialoogis): heledus 116,
kontrast 128, küllastus 128. Väärtused asuvad failis
`C:\ProgramData\LunaBridge\procamp.txt` ja jäävad alles ka pärast taaskäivitust.

**OBS-is** on ka „Configure Video“ formaadi/sagedusega — LunaBridge'i jaoks mittevajalik:
läbirääkimine annab alati NV12 kaamera suuruses (seega formaadi ja sageduse rippmenüüd näitavad 0
kirjet). Pilt saabub nii, nagu seadistatud.

## 5. Kontroll ja diagnostika

```bat
Diagnose.cmd        :: olekuaruanne, ei vaja administraatori õigusi, ei muuda midagi
```

Näitab teenuse olekut, registreeringuid, faile ja teenuse logi viimaseid ridu.
Kogu sisu kontrollimiseks, sealhulgas SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Kasulikud kohad, kui midagi on valesti:

* `C:\ProgramData\LunaBridge\install.log` — mida paigaldaja tegi
* `C:\ProgramData\LunaBridge\service.log` — olek, ühenduskatsed, vead
* Sündmusevaatur → Windowsi logid → Süsteem → allikas `Service Control Manager`

**Kaamera ei ilmu?** Taaskäivita teenus
(`Restart-Service LunaBridge` administraatori käsureal) ja taaskäivita
rakendus. Teams/Chrome hoiavad vahel virtuaalkaamerat pärast sulgemist lukus.

## 6. Desinstallimine

`Uninstall.cmd` (kinnita administraatori küsimus) või Windowsi seaded → Rakendused → „LunaBridge“.
Eemaldab teenuse, mõlemad registreeringud ja otseteed.

```bat
Uninstall.cmd purge      :: kustutab ka logid ja seaded
```

Logid, `procamp.txt` ja seaded jäävad vaikimisi alles — mugav, kui soovid ainult
uuesti paigaldada.

## 7. Selle versiooni teadaolevad piirangud

* Koodiallkiri puudub → paigaldaja kohta SmartScreeni hoiatus ja rakendused loetlevad
  kaamera tundmatu tootja all.
* **Otsepilt ja kaamera kuvari eelvaade korraga** on endiselt lahtine projekti
  eesmärk (kaamera Androidi rakendus suudab mõlemat); Wi-Fi režiimis edastab
  LunaBridge ainult.
* Ainult 64-bitine Windows; virtuaalkaamera vajab Windows 10 2004+.
* **Pildikvaliteeti** loetakse **teenuse käivitumisel**: selle muutmine eeldab teenuse taaskäivitust
  (mõned sekundid ilma pildita). Suurendamise/GPU arvud on ffmpeg mõõtmised
  kandidaatorustike kohta, mitte mõõdetud läbi ringi; `vulkan` on juurutatud, kuid mõõtmata NVIDIA
  masinas.
* Üks arvuti kaamera seansi kohta: kui LunaBridge töötab, ei tohiks telefoni rakendus
  samal ajal edastada.
