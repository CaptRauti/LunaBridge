# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [**Latviešu**](README.lv.md) | [Lietuvių](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Izvēlieties kādu no sešiem iebūvētajiem attēla stiliem vai importējiet .cube failu. Pielāgojiet efekta intensitāti (0–100 %) virtuālās kameras un NDI izvadei.

**Jūsu Insta360 Luna Ultra kā parasta Windows kamera — pa Wi-Fi, bez uztveršanas kartes, bez HDMI, bez
telefona ķēdē.** Attēls *un* vadība vienlaikus datorā, programmatūrā, ko jau lietojat: gimbals, tālummaiņa
ar objektīva izvēli, ekspozīcija, baltā balanss, ieraksts, Deep Tracking, tiešraides priekšskatījums.

> Neatkarīgs projekts. Nav saistīts ar, apstiprināts vai atbalstīts no Insta360
> (Arashi Vision Inc.) puses. „Insta360“ un „Luna“ ir Arashi Vision Inc. preču zīmes,
> kas šeit izmantotas tikai identifikācijai. Netiek izmantots neviens Insta360 SDK.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge uz Windows" width="640">
</p>

## Ko tas jums dod

**Jūsu kamera katrā programmā, ko jau lietojat.** Tiešraides attēls tiek izvadīts kā virtuālā kamera
(Media Foundation un DirectShow) un kā NDI avots — Teams, Zoom, OBS, Windows kameras programma,
Chrome/Edge, vMix. Bez uztveršanas kartes, bez HDMI, bez telefona.

**Pilnīga vadība no galda.** Gimbals (panoramēšana/slīpums), tālummaiņas josla ar objektīva izvēli (platais 1–15×, tele
4.5–22.5×), tele logs, ekspozīcija un baltā balanss, ieraksta sākšana/apturēšana un Deep Tracking — no
klienta, nevis no kameras tālruņa lietotnes.

**Fiksētas pozīcijas ar vienu spiedienu.** Seši preseti katrai kamerai (panoramēšana, slīpums, tālummaiņas solis un objektīvs vienā) uz
`Ctrl+1` … `Ctrl+6`, kā arī lokāls HTTP endpoint, ko var vadīt Stream Deck vai Bitfocus Companion.

**Ieraksts notiek kamerā, nevis datorā.** Sākšana un apturēšana no klienta; fails nonāk
kameras pašas kartē ar tur iestatītajām vērtībām, un tiešraides attēls turpina darboties
(mērīts: nemainīgi ~30 fps).

**Pēdējās sekundes nav pazudušas.** **Saglabāt atkārtojumu** (`Ctrl+Shift+R`) ieraksta pēdējās sekundes no
atmiņas diskā — nepieskaroties kamerai un nepārtraucot ierakstu.

**Izsekošana, ko varat pārbaudīt — un vieta, ko kamera notur pati.** Sākšana/apturēšana darbojas kā kursorsviras pogas nospiešana,
un lietotnē iebūvētais priekšskatījums zīmē izsekošanas taisnstūri sarkanā krāsā. Deep Tracking laikā
izsekotā persona tiek novietota uz vienas no Insta360 lietotnes **deviņām fiksētajām pozīcijām** — vai uz jebkuru vietu,
ko iestatāt **kadra daļās** (`±0.45`) — un **kamera notur tās tur ar savu pašas vadības
cilpu**. **Patrola** vienmērīgi panoramē starp divām saglabātām pozīcijām; manuāla kustība vai izsekošanas ieslēgšana
to aptur, tā pati poga to turpina.

**Akumulators, karte un temperatūra vienā acu uzmetienā.** Statusa rinda rāda to, ko kamera patiešām
ziņoja — uzlādi, barošanu no elektrotīkla, brīvo vietu, atlikušo ierakstīšanas laiku, sensora temperatūru — vai „vēl nav
ziņojuma no kameras“ nevis izdomātu 0 %, un kļūst oranža, ja akumulators ir zem 15 %, karte gandrīz pilna
vai sensors karsts.

**Klipi no kartes, to neizņemot.** Klipu pārlūks (**Ieraksti…**) uzskaita videoklipus kameras
atmiņas kartē — datums, garums, izmērs — un lejupielādē tos pa kameras pašas Wi-Fi failu
pakalpojumu. Kartē nekas netiek aiztikts: ne dzēšana, ne pārrakstīšana.

**Asāks attēls tur, kur jūs to izlemjat.** Lanczos mērogošana uz augšu, GPU dekodēšana, asināšana un trokšņu slāpēšana
ieslēdzas kā profils katrai kamerai (Pakalpojumi un savienojums → Attēla kvalitāte). Kamera sūta 720p pa
Wi-Fi; vienreiz pareizi nomērogot to, pirms to ierauga lietotne, attēls izskatās labāk un patērē mazāk CPU.

**Trīs izkārtojumi — pa vienam katram uzdevumam.** *Palīgs* priekšplānā izvirza trīs lietas, ko patiešām darāt
(ierakstīšana, pēdējo sekunžu saglabāšana, galvas vēršana), un visu pārējo saliek zem *Vairāk*; *Kokpits* ir
pilnā panelis ar cilnēm kamerai, attēlam, diagnostikai un žurnālam; *Studija* patur vadību kreisajā pusē
un lielu priekšskatījumu labajā. **Krāsu shēma** (Kā Windows, Gaišs, Tumšs) tiek atcerēta, tostarp tumšas
virsrakstu joslas.

**Tas darbojas bez uzraudzības.** Pakalpojums startā pievienojas kameras saglabātajam Wi-Fi un atkārto pievienošanos reizi
minūtē, kamēr vien attēls netiek saņemts; ja kadri uz minūtēm apstājas, tas pārbūvē sesiju, un aizmigušā
galva tiek automātiski pamodināta.

**Divas kameras, divi adapteri, divi avoti.** Katra Luna Ultra iegūst savu Wi-Fi adapteri un savu
pakalpojumu — divas virtuālās kameras un divus NDI avotus, kas uztverti neatkarīgi. Divi leņķi bez
pārslēdzēja un bez otra datora.

**Bezmaksas un atvērts.** Apache-2.0, nav Insta360 SDK, nav konta, nav telemetrijas. Windows 10 2004+ vai
Windows 11, 64 bitu, **nav nepieciešama .NET instalācija** — pakotne sevī ietver savu izpildlaika vidi. Lietotnē iebūvētā **Palīdzība**
darbojas bez interneta (galu galā jūs esat kameras Wi-Fi tīklā), un **Eksportēt žurnālus (ZIP)** savāc
visu, kas nepieciešams atbalsta pieprasījumam, vienā failā.

## Kāpēc ir vērts atbalstīt

Luna Ultra ir lieliska kamera, kas citādi runā tikai ar Insta360 tālruņa lietotni — šis projekts
piešķir to datoram. Viss šeit tika mērīts uz īstas aparatūras, nevis minēts: straume tika
izjaukta, komandas tika pārbaudītas pašā kamerā, un skaitļi šajā README ir tas, kas atgriezās
(sk. [Statuss](#status)). Tas ir vienas personas projekts, aiz tā nav ražotāja, un tas apzināti paliek
neatkarīgs.

Ja tas ietaupa jums uztveršanas karti, otru cilvēku pie galvas vai sabojātu uzņemšanu, varat kaut ko
atdot pretī:

- **[Buy me a coffee](https://buymeacoffee.com/captrauti)** — šī repozitorija sākumlapas saite.
- **Pievieno zvaigzni un pastāsti citiem.** Šādam rīkam zvaigzne ir reklāma.
- **Ziņo, kas lūzt, un kā darbojas tava iekārta.** Žurnāla ZIP un apraksts pārspēj minējumu — ziņojumi
  no citas aparatūras ir vienīgais veids, kā skaitļi šeit paliek godīgi.

Viss tehniskais — instalācija, protokols, arhitektūra, mērījumi — ir zemāk.


## Lejupielāde un instalācija

Windows 10 2004+ vai Windows 11, 64 bitu. **Nav nepieciešama .NET instalācija** — pakotne
sevī ietver savu izpildlaika vidi.

1. Lejupielādējiet `LunaBridge-<version>-win-x64.zip` no
   [jaunākā laidiena](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Izpakojiet to pastāvīgā mapē un palaidiet **`Install.cmd`** (viens UAC pieprasījums).
3. Pievienojieties kameras Wi-Fi piekļuves punktam (`Luna Ultra … OSC`) un palaidiet **LunaBridge Client** — vai nospiediet
   **Savienot Wi-Fi** klientā. Ja kamera jau ir saglabāts Wi-Fi profils, pakalpojums
   tam pievienojas pats, tiklīdz sāk darboties, un ieraksta rezultātu žurnālā.

> **Svarīgi: viens Wi-Fi savienojums uz kameru.** LunaBridge piesaistās **vienam** Wi-Fi adapterim
> (`--if-index`) un pastāvīgi uztur savu saiti ar kameras piekļuves punktu. Šim nolūkam izmantojiet
> **otru** adapteri (USB Wi-Fi moduli) un atstājiet to tikai kamerai. Kas sapāro
> kameru pa datora vienīgo Wi-Fi adapteri, zaudē šī adaptera internetu: Windows
> nevar vienlaikus būt jūsu mājas/biroja tīklā un kameras tīklā uz viena adaptera. Sk.
> [Divas kameras, divi adapteri](#two-cameras-two-adapters).

Izvēlieties kameru savā programmā:

| Patērētājs | Ierīce |
| --- | --- |
| Teams, kameras programma, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, vecākas Win32 programmas | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` otrajai kamerai (NDI; nepieciešama bezmaksas NDI izpildlaika vide, sk. [NDI izvade](#ndi-output)) |

Klientā: **Eksportēt žurnālus (ZIP)** apkopo GUI žurnālu, iestatījumus, abu
kameru statusu, adaptera/tīkla datus un pakalpojuma žurnālus vienā failā atbalsta pieprasījumiem.
**Pārbaudīt atjauninājumus palaišanas laikā** (plus *Pārbaudīt tagad*) iegūst jaunus laidienus no GitHub, un
**Atinstalēt** atkal noņem pakalpojumu un virtuālo kameru. Opcija
**Kustina galvu tiešraidē, kamēr slīdnis tiek turēts** liek gimbalam tieši sekot slīdnim —
bez tās galva kustas tikai tad, kad to atlaižat.

**Noderīgi zināt:** pakalpojums startā pats pievienojas kameras saglabātajam Wi-Fi profilam un atkārto
pievienošanos reizi minūtē, kamēr vien attēls netiek saņemts — tāpēc kamera var tikt ieslēgta ilgi pēc datora.
**Savienot Wi-Fi** klientā dara to pašu pēc pieprasījuma, un **Palīdzība** atver sešu soļu pamācību
lietotnē; tā darbojas kameras Wi-Fi tīklā, kur nav interneta.

Binārie faili nav parakstīti, tāpēc SmartScreen vienreiz brīdinās — tas ir sagaidāms.
Soli pa solim instrukcijas, diagnostika un atinstalēšana: [instalācijas pamācība (angļu)](../../packaging/install/README-INSTALL.en.md) · [vācu](../../packaging/install/README-INSTALL.md).
Pilnā lietošanas rokasgrāmata (no instalācijas līdz atinstalēšanai, katrs logs un ziņojums):
[**Lietotāja rokasgrāmata (PDF)**](../User-Manual.pdf) · [**Rokasgrāmata (PDF, vācu)**](../Bedienungsanleitung.pdf) —
abas tiek piegādātas laidiena arhīvā un blakus klientam mapē `help\`.

Laidiena arhīva pārbūve pašam:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Divas kameras, divi adapteri

Katra Luna Ultra iegūst **savu Wi-Fi adapteri** un **savu pakalpojumu**. Abas kameras atbild uz
`192.168.42.1` — vienīgais, kas tās atšķir, ir adapteris (`ifIndex`), kam pakalpojums ir
piesaistīts.

1. Pievienojiet pirmo kameru ar pirmo adapteri, izpildiet `Install.cmd` (kamera 1 → virtuālā kamera
   `LunaBridge Virtual Camera`).
2. Pievienojiet otro kameru ar otro adapteri, pēc tam izpildiet
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **ar paaugstinātām tiesībām**
   (kamera 2 → `LunaBridge 2 Virtual Camera`).
3. LunaBridge klientā augšpusē izvēlieties kameru: rinda **Wi-Fi adapteris** parāda, kurā
   tīklā atrodas *šī* kamera (`WLAN 4 (ifIndex 46)`), lai divas kameras nevarētu sajaukt.

Ja divas kameras dala vienu adapteri, sapārošana neizdodas vai video saite pārtrūkst — katrai kamerai
nepieciešams savs savienojums.

## NDI izvade

Katrs pakalpojums savu attēlu papildus paziņo tīklā kā **NDI avotu** — bez papildu programmatūras, bez
otras straumes no kameras:

    MACHINENAME (LunaBridge)      kamera 1
    MACHINENAME (LunaBridge 2)    kamera 2

Datora nosaukuma prefikss nāk no NDI izpildlaika vides, nevis no LunaBridge. Nepieciešama bezmaksas NDI
izpildlaika vide (NDI 5 vai 6, no ndi.video) datorā, kurā darbojas pakalpojums; bez tās pakalpojums darbojas
nemainīgi, un klienta rinda **NDI:** rāda `runtime not found` — poga **Lejupielādēt NDI runtime**
blakus šai rindai atver oficiālo lapu. Ja nav pievienots neviens uztvērējs,
pakalpojums nekopē nevienu kadru un neko nesūta — gredzens tiek nolasīts tikai tad, kad uztvērējs pievienojas.
`--no-ndi` izslēdz izvadi, `--ndi-name` to pārdēvē (instalētājs: `-NoNdi`, `-NdiName`). Detaļas:
rokasgrāmatas 17. sadaļa. NDI uztvērējiem jāmeklē parastajā LAN/WLAN tīklā — nevis pašas kameras
izolētajā AP apakštīklā `192.168.42.0/24`.

## Attēla kvalitāte (mērogošana uz augšu, GPU dekodēšana, asināšana)

Dizains, mērījumi un tas, kas tika izlaists: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera sūta 720p pa Wi-Fi; pakalpojums dekodē HEVC un ieraksta NV12 kadrus koplietotajā
gredzenā, ko nolasa virtuālā kamera un NDI. **Kā** tas notiek, ir pakalpojuma iestatījums, nevis
fiksēts koda ceļš:

| Pakalpojuma slēdzis | Vērtības | Noklusējums |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= vecā uzvedība) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | publicētā ģeometrija (gredzens, virtuālā kamera, NDI) | `1280` / `720` |

**Praktiska piezīme par `--hwdec cuda`:** ar aparatūras dekodēšanu dekodētie kadri tiek nokopēti atpakaļ no
VRAM sistēmas RAM (`hwdownload`), pirms tie nonāk koplietotajā gredzenā `LunaBridgeFrames` un NDI. Uz
vāja iGPU divas kameras ar `--hwdec` nozīmē, ka šī atpakaļlasīšana notiek divreiz pa to pašu PCIe kopni — 720p30 gadījumā
tīra CPU dekodēšana (`off`) var dot mazāku kopnes noslodzi un vienmērīgāku kadru ātrumu nekā `--hwdec`.

Viss notiek ffmpeg apakšprocesa iekšienē (`-vf` ķēde un hwaccel opcijas). Nekādas jaunas
vietējās atkarības, nekādas GPU atmiņas gredzenā: ffmpeg joprojām ieraksta tieši vienu NV12 kadru
mērķa izmērā uz `pipe:1`.

**Noklusējuma vērtības atveido veco uzvedību baitu pa baitam.** Vienības tests salīdzina pilnu
argumentu sarakstu `VideoPipelineOptions.Default` ar iepriekš cieti iekodēto, tāpēc „nekas nav
atlasīts“ nevar klusi mainīt attēlu.

### Ko tas dod (mērīts izstrādes datorā, HEVC 720p → 1080p, CPU laiks uz kadru)

| Ceļš | CPU/kadrs |
|---|---|
| caurlaide 720p (bez mērogošanas) | ~1.2 ms |
| CPU `scale` bilinear *(vecais ceļš)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ augšupielāde/lejupielāde) | 0.9 ms |
| NVDEC dekodēšana + `scale_cuda` | 0.53 ms |
| programmatūras dekodēšana + CPU lanczos | 8.5 ms |

Divas godīgas piezīmes. Mērogošana uz augšu neizdomā detaļas — avots paliek 720p, un ieguvums ir *viens* labs
mērogošanas solis ar Lanczos, nevis otrs, lēts solis Teams vai OBS iekšienē, plus CAS asināšana
pret mīkstumu, ko atstāj Wi-Fi saspiešana. Un 1440p/2160p izvade padara attēlu
lielāku, nevis labāku.

### Kā to pārslēgt

* **Klientā:** *Pakalpojumi un savienojums → Servisa attēla kvalitāte*, izvēlieties profilu, **Lietot**. Poga
  izsauc `Set-LunaBridgeQuality.ps1`, kas pārraksta tikai kvalitātes slēdžus pakalpojuma
  reģistrācijā (`sc.exe config`) un restartē pakalpojumu. Virtuālās kameras reģistrācija
  netiek aiztikta — tās atkārtota izveide atstātu dublējošus ierakstus Teams un Zoom. Statusa karte
  sadaļā **Attēla kvalitāte:** rāda to, ko ziņo pakalpojums; pakalpojums, kas ir pārāk vecs, lai zinātu šo lauku,
  neziņo neko, un lietotne to pasaka, nevis min.
* **Terminālī:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` noņem visus slēdžus, `-DryRun` tikai izdrukā, `-NoRestart` ieraksta bez restartēšanas.
* **Instalācijas vai atjaunināšanas laikā:** `Install-LunaBridge.ps1` pieņem tos pašus slēdžus (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); atjauninājums
  bez tiem patur to, kas pakalpojumam jau bija.

Windows pieprasa tiesības (UAC) profila maiņai, jo pakalpojuma reģistrācija atrodas
`HKLM\SYSTEM\CurrentControlSet\Services`. Profils arī atrodas tur, tāpēc tas pārdzīvo atjauninājumus un
pazūd kopā ar pakalpojumu atinstalēšanas laikā.

### Kāpēc virtuālā kamera seko līdzi

`--width/--height` agrāk bija slazds: gredzens un DirectShow filtrs bija cieti piesaistīti 1280x720, tāpēc
lielāks gredzens nozīmēja, ka katrs kadrs tika nolasīts kā nobīdīts fragments (diagonālas kāpnes, spoku attēli, hroma
lumas plaknē = pelēktoņi). Gan DirectShow filtrs, gan Media Foundation avots tagad ņem
ģeometriju no **gredzena galvenes** un paziņo tieši to, ko ražo pakalpojums, atkāpjoties
uz 1280x720, kamēr neviens gredzens nedarbojas.

## Kāpēc tas ir iespējams

Kamera runā savā Bluetooth un Wi-Fi protokolā. Tas, ko šis projekts būvē, ir
**Windows puse**: fona pakalpojums, kam pieder kameras saite, un virtuālās kameras
ierīce, kas to patērē.

## Arhitektūra

```
[Luna Ultra] --BLE (BE80/81/82)--> [Vadības pakalpojums]   pamodināt / sapārot / atšifrēt Wi-Fi akreditācijas datus
[Luna Ultra] --Wi-Fi AP 192.168.42.x--> [Vadības pakalpojums]  TCP 6666: UCD2 rokasspiediens + tiešraide
                                          |
                                UCD2 demukss -> HEVC Annex-B piekļuves vienības
                                          |
                                dekodēšana (ffmpeg apakšprocess: CPU vai NVDEC) -> NV12 kadri,
                                neobligāta Lanczos mērogošana + CAS asināšana (sk. "Attēla kvalitāte")
                                          |
                                koplietotās atmiņas gredzena buferis  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow filtra DLL]  nolasa kadrus, uzrāda uztveršanas ierīci
```

* **Vadības pakalpojums** — producents. Tam pieder radio saite, tas veic UCD2
  rokasspiedienu, demuksē 1. tipa mediju kadrus, dekodē un ieraksta kadrus koplietotā
  gredzena buferī.
* **Virtuālās kameras filtrs** — plāns DirectShow avota filtrs, reģistrēts ar
  `regsvr32`. Tas darbojas patērējošās programmas procesā un nolasa kadrus no
  gredzena bufera. Tas ir tas pats modelis, ko izmanto OBS Virtual Camera, un tāpēc
  kamera parādās katrā DirectShow patērētājā.
* **Video konveijers** — dekodēšanas solis ir ffmpeg apakšprocess, ko konfigurē
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Tā slēdži ir pakalpojuma iestatījumi
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); noklusējuma vērtības ir
  iepriekšējais cieti iekodētais konveijers, pārbaudīts ar vienības testu. Klients tos pārslēdz
  *Pakalpojumi un savienojums → Servisa attēla kvalitāte* caur `Set-LunaBridgeQuality.ps1`.

**Tīklošana:** **īpašs otrs Wi-Fi adapteris** pievienojas kameras piekļuves punktam un
uztur `192.168.42.0/24` maršrutu, tāpēc galvenais adapteris saglabā internetu/LAN.

## Statuss

| Fāze | Apjoms | Statuss |
| --- | --- | --- |
| 0 | UCD2 kodeks, kontrolsumma, viltus kameras serveris, protokola testi | ✅ pabeigts |
| 1 | BLE sāknēšana (pamodināšana, P-256/AES-GCM rokasspiediens, Wi-Fi akreditācijas dati) | ✅ pārbaudīts (īsta kamera) |
| 2 | Wi-Fi pievienošanās uz 2. adaptera + TCP sesija | ✅ pārbaudīts (īsta kamera) |
| 3 | Tiešraides starts, HEVC demukss, pārbaude pret īsto kameru | ✅ pārbaudīts (īsta kamera) |
| 4 | Dekodēšana kadros, koplietotās atmiņas gredzens | ✅ pārbaudīts (īsta kamera, 720p30) |
| 5 | DirectShow virtuālās kameras filtrs | ✅ pārbaudīts (īsta kamera, ffmpeg uztveršana) |
| 6 | Pakalpojuma iepakošana, konfigurācija, vadības kanāls | ✅ instalēts Windows pakalpojums, tiešraide 720p30 |
| 7 | GUI pārstrāde, automātiska tiešraide pieslēgšanās laikā, gimbala slīdņi, instalētājs | ✅ pabeigts (izlaista 0.1.0 pakotne) |
| 8 | Otrā kamera (viens pakalpojums uz adapteri), žurnālu eksports (ZIP), automātiska atjaunināšana, atinstalēšana no GUI, tiešraides slīdnis | ✅ pabeigts (1.1.0 pakotne) |
| 9 | Automātiska Wi-Fi pievienošanās pakalpojuma startā, Wi-Fi atkārtotas savienošanas poga, palīdzība lietotnē, rokasgrāmatas kā PDF arhīvā | ✅ pabeigts (1.1.5) |
| 10 | Wi-Fi pievienošanās atkārtošana reizi minūtē, kamēr vien attēls netiek saņemts (kamera var tikt ieslēgta vēlāk) | ✅ pabeigts (1.1.6) |
| 11 | Attēla bojājumi no virtuālās kameras: pakalpojums mērogo uz gredzena izmēru, filtrs pārbauda gredzena galveni un atgriež melnu, nevis nobīdītu attēlu | ✅ pabeigts (1.1.7) |
| 12 | Aizture sadziedē sevi: kadri neparādās minūtēm, pakalpojums pats pārbūvē sesiju | ✅ pabeigts (1.1.8) |
| 13 | Instalētājs: `-WlanSsid` ar atstarpēm vairs nesabojā 1. kameru, un `--if-index` pārdzīvo pakalpojuma reģistrāciju | ✅ pabeigts (1.1.9) |
| 14 | Malu attiecību saglabājoša mērogošana gredzenā (melnas joslas, nevis izstiepts attēls) | ✅ pabeigts (1.1.10) |
| 15 | BLE sapārošana pabeidzas, nevis tiek pārtraukta ar `kļūda` | ✅ pabeigts (1.1.11) |
| 16 | Adaptera piesaiste pārdzīvo pārstartēšanu (saskarnes GUID, nevis adaptera numurs) | ✅ pabeigts (1.1.12) |
| 17 | Tālummaiņas josla un objektīva izvēle (platais 1–15×, tele 4.5–22.5×), tele logs | ✅ pabeigts (1.1.13) |
| 18 | Kameras vadība no datora: ieraksts, Deep Tracking, tiešraides priekšskatījums lietotnē, un ieraksta faila nosaukums | ✅ pabeigts (1.1.14) |
| 19 | Virtuālā kamera pārdzīvo pakalpojuma restartu (novecojis gredzens tiek aizstāts, nevis ierīce pārstāj darboties) | ✅ pabeigts (1.1.15) |
| 20 | NDI izvade: katrs pakalpojums savu attēlu paziņo kā savu NDI avotu (OBS/DistroAV, vMix) | ✅ pabeigts (1.1.15) |
| 21 | Attēla kvalitāte pakalpojumā: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, ģeometrija no gredzena galvenes, profili klientā | ✅ pabeigts (1.2.3) |
| 22 | Studijas vadība: seši PTZ preseti (klients, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, ieraksta un NDI tally kadri | ✅ pabeigts (1.2.4) |
| 23 | Aparatūras telemetrija: akumulators, barošana no elektrotīkla, kartes vieta, atlikušais ierakstīšanas laiks un temperatūra statusa rindā un `/api/status` | ✅ pabeigts (1.2.4) |
| 24 | Adaptera piesaiste, otrais raunds: saite pirms **katra** savienojuma mēģinājuma no jauna atrisina saskarnes GUID (mērīts 2026-12-05: tas pats dongls pārvietojās no ifIndex 19 uz 20, saite mirusi, līdz pakalpojums tika restartēts); `--if-index` bez Wi-Fi adaptera tiek noraidīts, nevis iet bojā ar „An invalid argument“ | ✅ pabeigts (1.2.4) |
| 25 | Profila piesaiste iestatīšanas vednī: **Piesaistīt profilu tikai šim adapterim** ieraksta kameras Wi-Fi profilu tikai atlasītajā adapterī (`interface=`, `user=all`, `autoSwitch=false`) un notīra to no visiem citiem bezvadu adapteriem (mērīts 2026-12-05: interneta adapterim pēc tam nav Luna profila, abas straumes atpakaļ pie 30 fps) | ✅ pabeigts (1.2.4) |
| 26 | Wi-Fi Direct virtuālie adapteri vairs netiek piedāvāti adapteru sarakstā (tie ziņojas kā bezvadu, bet nekad nevar pārnēsāt profilu), un profila piesaiste tīra attiecībā pret **atlasīto** adapteri, nevis saglabāto GUID — citādi iepriekš piesaistītais adapteris paturēja kameras profilu | ✅ pabeigts (1.2.4) |
| 27 | Ģeometrijas slēdži darbojas ar savu atsevišķu pogu **Lietot ģeometriju** (agrāk tie neko neierakstīja, līdz tika nospiesta kvalitātes bloka poga Lietot, kas izklausījās pēc „nav funkcijas“), un nosaukts preseta slots vairs neaizver klientu (`{}` formāta paraugā meta kļūdu zīmēšanas laikā) | ✅ pabeigts (1.2.5) |
| 28 | Klipu pārlūks: poga **Ieraksti…** uzskaita videoklipus kameras atmiņas kartē (`GET_FILE_LIST` cmd 13 caur **darbojošos** pakalpojuma sesiju, `.mp4` + `.lrv` apvienoti vienā ierakstā), iegūst izmēru caur range galveni (`HEAD` atbild `405`), lejupielādē vienu pēc otra pa kameras failu pakalpojumu un atstāj pārtrauktu failu kā `.part`, nevis uzdod pus MP4 par pabeigtu (mērīts 2026-12-06: 53.4 MB baitu precizitātē, `cmd 38` klusēja → datums no faila nosaukuma) | ✅ pabeigts (1.2.6) |
| 29 | Patrola un izsekošanas nobīde: vienmērīga kustība starp diviem preseta slotiem (100 ms soļi no faktiski pagājušā laika, piespiedu pauze tiek atmesta, patrola apstājas pie jebkuras manuālas kustības un kad tiek ieslēgta izsekošana) plus kompozīcijas nobīde **kadra daļās** (±0.45) Deep Tracking laikā (`/api/patrol/*`, `Patrol`/`TrackingOffset` `/api/status`) | 🟡 patrola mērīta pret kameru (2026-12-06: galva vienmērīgi kustas 0 ↔ 47° ~9 s laikā = 6°/s, 3 s pietura abos galos, viens cikls 22 s, `/api/patrol/start` un `/stop` abi `200`) — izsekošanas nobīde tika **pārstrādāta 1.2.8 versijā**: vietu vairs neizseko klienta puses leņķa cilpa (tā raustījās), bet tā tiek iestatīta pašā kamerā (`cmd 244 SET_PRESET_COMPOSITION`, punkts personas **centram** plus lietotnes marķieris `0.0591 × 0.1051`), kas pēc tam to notur ar savu cilpu; deviņas fiksētas pozīcijas kā lietotnē, brīvi slīdņi kadra daļās; mērīts ierīcē 2026-12-07 (mērķis `0.267/0.447` → subjekta centrs `0.295/0.454`, augšējā rinda iegriezta kadra malā garam cilvēkam) (1.2.8) |
| 30 | Tūlītējs atkārtojums datorā: pēdējās sekundes atrodas pakalpojuma atmiņā un tiek ierakstītas klipā ar pogas nospiešanu (`--replay-seconds`, poga **Saglabāt atkārtojumu** vai `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` `/api/status`); remukss uz MP4/hvc1 bez pārkodēšanas | ✅ iedarbināts pret kameru (2026-12-06, `--replay-seconds 15`): klips satur 14.95 s / 448 kadrus un dekodējas bez kļūdām (hvc1, 1280×720, 29.97 fps); tas atklāja kļūdu bufera loģikā, kas tagad ir izlabota — `Take()` sākās pie jaunākā atslēgkadra, nevis vecākā loga ietvaros, tāpēc klips saturēja tikai 0.0 s / 1.3 s (1.2.8) |

| 31 | Saskarne: trīs izkārtojumi (**Palīgs** — trīs lielas pogas priekšplānā, pārējais zem *Vairāk* —, **Kokpits** — pilnā panelis ar kameru/attēlu/diagnostikas/žurnāla cilnēm —, **Studija** — vadība kreisajā pusē, liels priekšskatījums labajā), **krāsu shēma** (sistēma/gaišs/tumšs, tumšas virsrakstu joslas, lietota pirms pirmā loga) un **Atiestatīt uz noklusējuma vērtībām** katrā iestatījumu logā (tikai šī loga lauki, kameras saite tiek paturēta, ieraksta tikai ar *Saglabāt*) | ✅ pabeigts (1.2.8) |
| 32 | Sapārošana un WLAN piesaiste: pēc sapārošanas kameras Windows WLAN profils tiek piesaistīts **tieši vienam** adapterim un noņemts no visiem citiem; svešs kameras profils mērķa adapterī tiek ziņots, nevis klusi izmantots (abas kameras ir `192.168.42.1`, tās atšķir tikai adapteris); panākumus nosaka, atkārtoti nolasot profilu krātuvi, jo netsh ziņo „veiksmīgi“ arī tad, ja nekas netika saglabāts. Ar to tika izlabotas divas saskarnes kļūdas: kameras pārslēgšana no jauna piesaista priekšskatījumu (agrāk iepriekšējā kamera turpināja zīmēt koplietotajā attēlā, kamēr jaunajai vēl nebija statusa — 2. kameras attēls 1. kameras profilā, kamēr tās pakalpojums bija izslēgts), un **Žurnālu eksports** tagad atrodas arī kājenē blakus *Pārbaudīt atjauninājumus* un *Atinstalēt* (sasniedzams visos trīs izkārtojumos) | ✅ pabeigts (1.2.9) |

Fāzes 0–5 ir pārbaudītas pret īstu Luna Ultra: BLE sāknēšana un Wi-Fi pievienošanās uz
īstās aparatūras, pēc tam tiešraides HEVC demukss, dekodēšana (720p30) uz
koplietoto gredzenu un ffmpeg uztveršana no DirectShow virtuālās kameras.

**Vairākas kameras darbojas:** katra ar savu pakalpojumu uz sava adaptera — sk.
[Divas kameras, divi adapteri](#two-cameras-two-adapters); dizains —
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Kad attēls pienāk šķībs vai bezkrāsains

Diagonālas kāpnes, vairākkārt nobīdīti spoki, pelēktoņi ar krāsas nokrāsu: tā nav OBS
formāta problēma, un kameras rekvizītu dialogs to nevar novērst. Cēlonis ir **ģeometrijas nesakritība
starp gredzenu un to, kas to nolasa**: lasītājs, kas pieņem citu izmēru (vai rindas soli) nekā gredzens
faktiski ieraksta, nolasa katru kadru kā nepareizu fragmentu.

Kopš mērogošanas labojuma:

- ffmpeg mērogo straumi **saglabājot malu attiecību** uz gredzena izmēru
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), tāpēc attēls paliek
  pareizs arī tad, ja kamera piegādā ko citu. Straume, kas nav 16:9, iegūst **melnas joslas**
  papildinātas; līdz 1.1.8 tā tika izstiepta (izkropļots attēls, ziņots 1 dec. 2026). Asums
  seko straumes izmēram; pakalpojums pirmajā reizē, kad tie atšķiras, žurnālā ieraksta `Hinweis` ar abiem izmēriem un
  joslas virzienu.
- Filtrs nolasa gredzena galveni un kopš 1.2.1 paziņo **tieši to izmēru, ko ieraksta gredzens**
  (atkāpjoties uz 1280×720, kamēr neviens gredzens nedarbojas). Ja galvene tomēr neatbilst tam, ko filtrs
  uzrāda, tas atgriež **melnu** un žurnālā ieraksta iemeslu, nevis rāda nobīdītu attēlu. Tāpēc izmērs, kas mainīts
  ar `--width/--height`, stājas spēkā bez kameras pārinstalēšanas.

Pārbaude testētāja datorā:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Divi `lunabridge-service.exe` procesi (viens 0. sesijā kā pakalpojums, otrs palaists ar roku
1. sesijā) raksta vienā gredzenā un rada saplēstus kadrus ar nobīdītām joslām — tā nav
ģeometrijas problēma, bet gan dubulta darbība.

## Būvēšana un testēšana

```bash
dotnet build
dotnet test          # 574 testi, t.sk. īsts HEVC apļveida ceļš, pārbaudīts ar ffprobe
```

## Sesijas higiēna (kāpēc gimbals paliek nomodā)

Galva novietojas parkošanās stāvoklī - rāda lejup, plakans/pelēkans attēls - ikreiz, kad nekas to netur: tas ir
kameras gaidīšanas stāvoklis, un pašreizējā aparātprogrammatūrā vienkārša tiešraides palaišana to vairs
neizvērš. Tāpēc pakalpojums

* pirms katras tiešraides palaišanas nosūta **cmd 118 `{1:5}`** (atkal pēc katras atkārtotas savienošanās), un
  nekad nenosiūta **118 `{1:1}`**, kas ir lietotnes signāls „salocīt albumam“;
* pats nosaka parkošanās stāvokli pēc dekodētajiem kadriem: `ParkedFrameDetector` vēro
  lumas izplatību un pēc ~50 plakaniem kadriem no jauna pamodina galvu un restartē tiešraidi
  (ierobežots līdz vienam mēģinājumam 15 s laikā; `--no-rewake` to izslēdz);
* tīras izslēgšanas laikā nosūta **cmd 2** (apturēt tiešraidi), tāpat kā lietotne pamet sesiju.

Kamera tomēr novietojas parkošanās stāvoklī pēc sava **Auto Power Off** taimera, tiklīdz neviena sesija nedarbojas -
iestatiet to uz *Nekad* ierīcē, ja galvai jāpaliek izvērstā.

## Viltus kameras palaišana (bez aparatūras)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# padod īstu elementāro straumi un sadali to piekļuves vienībās:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Virtuālās kameras palaišana (bez aparatūras)

```bash
# 1. viltus kamera: atkārto HEVC paraugu kā UCD2 piekļuves vienības
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. producents: kameras saite -> HEVC demukss -> dekodēšana -> NV12 koplietotās atmiņas gredzens
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. būvē + reģistrē filtru (uz lietotāju, nav nepieciešamas administratora tiesības)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <path-to-ax printed by build>

# 4. patērē to
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Filtrs nolasa gredzenu (`LunaBridgeFrames`) un atkārto jaunāko kadru ar
25 fps; ja neviens producents nedarbojas, tas piegādā melnu, nevis apstādina grafiku.
Līgums starp abām pusēm: `[0..4096) header + slots × (stride × height × 3/2)`
baiti, maģiskais skaitlis `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` un
`RingHeader` struktūra filtrā ir jāsaglabā sinhronizētas.

**Patērētāju matrica (kas patiešām redz ierīci):** ffmpeg/DirectShow ✅ pārbaudīts.
Tikai Media Foundation lietojoši patērētāji (Chrome, Windows 11 kamera) neredz
tikai DirectShow filtru — tam ir paredzēts MF virtuālās kameras ceļš.

## Izkārtojums

```
src/LunaBridge.Core/      UCD2 kodeks, kontrolsumma, protobuf, Annex-B, protokola tipi
src/LunaBridge.Mock/      viltus Luna Ultra serveris (UCD2 + mediju straumēšana)
src/LunaBridge.Mock.Cli/  palaižams viltus
src/LunaBridge.Probe/     palaišanas CLI: pārbauda īstu kameru (TCP 6666, tiešraides uztveršana)
src/LunaBridge.Service/   Windows pakalpojums: kameras saite, dekodēšana, kadru gredzens, vadības pipe
src/LunaBridge.Client/    WPF vadības lietotne (statuss, tiešraide, gimbals)
native/                   DirectShow virtuālās kameras filtrs (C++) + Media Foundation avots
packaging/install/        instalētājs, atjauninātājs, Set-LunaBridgeQuality.ps1 (pakalpojuma attēla kvalitāte)
tests/LunaBridge.Core.Tests/
scripts/                  instalēšanas/atinstalēšanas palīgi (pakalpojumi, automātiskā palaišana)
```

## Pateicības

Protokola zināšanas un publiskas atsauces:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP kodeks, P-256 + AES-GCM rokasspiediens (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokola rokasgrāmata, tiešraides skata un mediju dokumentācija (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — izmērīti komandu ID un uztveršanas.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — kopienas protobuf shēma.

## Atbalsts

LunaBridge ir bezmaksas un paliks bezmaksas. Ja tas ietaupīja jums telefonu ķēdē, varat
nopirkt man kafiju — tas ir tas, kas uztur protokola darbu:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licence

Apache-2.0 — sk. [LICENSE](../../LICENSE). Copyright 2026 CaptRauti.
