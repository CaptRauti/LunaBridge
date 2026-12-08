# LunaBridge — Instalēšana Windows datorā

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [**Latviešu**](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge pārvērš **Insta360 Luna Ultra** par parastu Windows kameru. Dators
saņem tiešraides attēlu no kameras pa Wi-Fi, dekodē to GPU un
publicē to **divās** vietās:

| Kameras ceļš | Nosaukums programmās | paredzēts |
|---|---|---|
| **Media Foundation** (mūsdienīga virtuālā kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, Kamera lietotne, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, vecākas Win32 programmas |

Abi rāda vienu un to pašu attēlu. Izvēlieties to, ko piedāvā jūsu programma.

---

## 1. Prasības

* Windows 10 **2004 vai jaunāka** (būvējums 19041) vai Windows 11 — vecākos būvējumos nav
  virtuālās Media Foundation kameras
* 64 bitu dators, ~1 GB brīvas vietas uz C:
* Administratora tiesības **tikai instalēšanai** (Windows pakalpojums + COM reģistrācija)
* Kamera ieslēgta, dators savienots ar kameras **savējo Wi-Fi** (`Luna Ultra … OSC`)
* .NET nav nepieciešams — programmas piegādā savu izpildlaiku

> **Windows brīdina palaišanas laikā:** faili nav parakstīti (nav koda
> parakstīšanas sertifikāta). SmartScreen ziņo par „nezināmu izdevēju“ — „Vairāk informācijas“ →
> „Palaist jebkurā gadījumā“. Tas ir gaidīts.

## 2. Instalēšana

1. Izpakot ZIP **pastāvīgā** mapē, piem., `C:\Temp\LunaBridge-<Version>`
   (instalēšana tieši no ZIP darbojas, bet tad atinstalēšanas informācija
   norāda uz pagaidu mapi).
2. Veiciet dubultklikšķi uz **`Install.cmd`** → apstipriniet UAC pieprasījumu.
3. Pagaidiet, līdz tas beidzas (`=== installation succeeded ===`). Žurnāls tiek ierakstīts
   uz `C:\ProgramData\LunaBridge\install.log`.

Ko dara instalētājs:

| Solis | Mērķis |
|---|---|
| Kopēt | `C:\ProgramData\LunaBridge` (`app\` pakalpojums, `client\` saskarne, `bin\ffmpeg.exe`, filtrs, MF DLL) |
| Reģistrēt | Media Foundation kamera + DirectShow filtrs, visā datorā sadaļā `HKLM\SOFTWARE\Classes\CLSID` |
| Pakalpojums | Windows pakalpojums `LunaBridge`, automātiska palaišana, restartēšana pēc avārijas, žurnāls `service.log` |
| Īsceļi | Sākuma izvēlne + darbvirsma → `LunaBridge-Client` |
| Ieraksts | „Programmas un līdzekļi“, atinstalējams no Windows iestatījumiem |

Kameras IP nav `192.168.42.1`? Tad komandu uzvednē:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Visas ziņas seko Windows displeja valodai. Piespiediet to ar
`-Language de` vai `-Language en`. Tāpat pārbaudei:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Attēla kvalitāte (neobligāta)

Pēc noklusējuma pakalpojums nodrošina **720p bez filtriem** — tieši tādu attēlu, kāds jums bija iepriekš. Ja
vēlaties vairāk, to varat norādīt instalēšanas laikā (tas iestata tikai pakalpojuma kvalitātes karodziņus):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Slēdži: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Atjauninājums bez šiem slēdžiem saglabā esošo iestatījumu.** Tā
mainīšana vēlāk darbojas jebkurā laikā klientā, izvēloties **Pakalpojumi un savienojums → Servisa attēla kvalitāte** (tas pats
`Set-LunaBridgeQuality.ps1` skripts, viens UAC pieprasījums, pakalpojums tiek restartēts). Detaļas: rokasgrāmata §18.

### Otrā kamera (neobligāta)

Katrai kamerai nepieciešams **savs Wi-Fi adapteris** — Windows nevar vienlaikus būt jūsu mājas/biroja tīklā
un kameras tīklā ar vienu un to pašu adapteri. Kas sapāro kameru, izmantojot
datora vienīgo Wi-Fi adapteri, zaudē šī adaptera internetu.

1. Pievienojiet otro Wi-Fi adapteri otrās kameras tīklam (`Luna Ultra … OSC`).
2. Palaidiet **`Zweite-Kamera.cmd`** no šīs mapes (viens UAC pieprasījums). Tas jautā adaptera indeksu
   — Enter izvēlas 46. Klients rāda indeksu rindā **Wi-Fi adapteris**, vai palaidiet
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 parādās kā **`LunaBridge 2 Virtual Camera`** (DirectShow) resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Izvēlieties kameru klienta augšdaļā —
   rindā **Wi-Fi adapteris** tad redzams *tās* kameras tīkls (`WLAN 4 (ifIndex 46)`).

Arī klientā: **Palīdzība** (īsa pamācība lietotnē plus PDF no pakotnes — darbojas
bez interneta, t. i., arī kameras Wi-Fi), **Eksportēt žurnālus (ZIP)** atbalsta gadījumiem (žurnāls,
iestatījumi, abu kameru statuss, adaptera/tīkla dati, pakalpojuma žurnāli), **Pārbaudīt atjauninājumus
palaišanas laikā** ar *Pārbaudīt tagad*, un **Atinstalēt** pakalpojumam un virtuālajai kamerai.

## 3. Kameras savienošana

1. Ieslēdziet kameru (tās OSC Wi-Fi sāk darboties tikai tad). Savienojiet datoru ar Wi-Fi
   `Luna Ultra … OSC` **vienu reizi manuāli** — tieši tad Windows izveido profilu, un tikai
   esošu profilu pakalpojums vēlāk varēs izmantot.
2. Palaidiet **`LunaBridge-Client`** (darbvirsmas saīsne). **Pakalpojums palaišanas laikā pats pievienojas saglabātajam kameras Wi-Fi**
   un rezultātu ieraksta žurnālā, piem.,
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Ja
   tas neizdodas, žurnālā ir brīdinājums ar vienkāršā valodā formulētu mājienu, piem.,
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` vai
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (pakalpojuma ziņas ir vācu valodā).
3. Ja saite **vēlāk pārtrūkst**, klientā nospiediet **`Savienot Wi-Fi`** — bez Windows Wi-Fi
   iestatījumiem. Tam joprojām nepieciešams tīkls, kas **reiz manuāli sapārots**. Tomēr nekas nav
   jāspiež: **kamēr vien attēls netiek saņemts, pakalpojums atkārto pievienošanos katru
   minūti** (izslēdziet to ar `--wlan-retry-sec 0`). Tā kameru varat ieslēgt vēlāk — pakalpojums
   to pats paņem un ieraksta žurnālā
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Rindas augšpusē rāda stāvokli: **Pakalpojums**, **Vadības kanāls**, **Attēls** (fps, kadri),
   **Galvas leņķis**, **Wi-Fi adapteris** (`WLAN 4 (ifIndex 46)`) un **Kamera**. Blakus tām
   pogas **Savienot**, **Palaist/Apturēt pakalpojumu**, **Restartēt/Apturēt attēlu**, kameras galvas slīdņi un
   **Palīdzība** (īsa pamācība lietotnē, plus PDF no šīs pakotnes).

## 4. Kameras izvēle programmā

* **Teams / Kamera lietotne / pārlūkprogramma:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** avots „Video Capture Device“ → `LunaBridge Virtual Camera`

Noklusējuma vērtības (regulējamas DirectShow rekvizītu dialogā): spilgtums 116,
kontrasts 128, piesātinājums 128. Vērtības atrodas
`C:\ProgramData\LunaBridge\procamp.txt` un pārdzīvo pārstartēšanas.

**OBS** ir arī „Configure Video“ ar formātu/ātrumu — LunaBridge nav nepieciešams:
saskaņošana vienmēr dod NV12 kameras izmērā (tāpēc formāta un ātruma
nolaižamie saraksti rāda 0 ierakstus). Attēls pienāk tā, kā konfigurēts.

## 5. Pārbaude un diagnostika

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Rāda pakalpojuma statusu, reģistrācijas, failus un pakalpojuma žurnāla pēdējās rindas.
Pilnai satura pārbaudei, ieskaitot SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Noderīgas vietas, ja kaut kas nav kārtībā:

* `C:\ProgramData\LunaBridge\install.log` — ko instalētājs izdarīja
* `C:\ProgramData\LunaBridge\service.log` — stāvoklis, savienošanās mēģinājumi, kļūdas
* Notikumu skatītājs → Windows žurnāli → Sistēma → avots `Service Control Manager`

**Kamera neparādās?** Restartējiet pakalpojumu
(`Restart-Service LunaBridge` administratora komandu uzvednē) un restartējiet
programmu. Teams/Chrome dažkārt pēc aizvēršanas tur virtuālo kameru aizņemtu.

## 6. Atinstalēšana

`Uninstall.cmd` (apstipriniet administratora tiesības) vai Windows iestatījumi → Programmas → „LunaBridge“.
Noņem pakalpojumu, abas reģistrācijas un saīsnes.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Žurnāli, `procamp.txt` un iestatījumi pēc noklusējuma paliek — ērti, ja vēlaties tikai
pārinstalēt.

## 7. Šīs versijas zināmie ierobežojumi

* Nav koda parakstīšanas → SmartScreen brīdinājums instalētājam, un programmas norāda
  kameru ar nezināmu ražotāju.
* **Straume un kameras displeja priekšskatījums vienlaikus** joprojām ir atvērts projekta
  mērķis (kameras Android lietotne prot abus); Wi-Fi režīmā LunaBridge tikai
  straumē.
* Tikai 64 bitu Windows; virtuālajai kamerai nepieciešams Windows 10 2004+.
* **Attēla kvalitāte** tiek nolasīta, kad **pakalpojums palaižas**: tās maiņa prasa pakalpojuma restartu
  (dažas sekundes bez attēla). Mērogošanas/GPU skaitļi ir ffmpeg mērījumi
  kandidātkonveijeriem, nevis mērīti caur gredzenu; `vulkan` ir ieviests, bet neizmērīts
  uz NVIDIA datora.
* Viens dators uz katru kameras sesiju: kamēr darbojas LunaBridge, tālruņa lietotnei nevajadzētu
  straumēt vienlaikus.
