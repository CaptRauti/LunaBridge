# LunaBridge

[Български](README.bg.md) | [Hrvatski](README.hr.md) | [Čeština](README.cs.md) | [Dansk](README.da.md) | [Nederlands](README.nl.md) | [English](../../README.md) | [Eesti](README.et.md) | [Suomi](README.fi.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Ελληνικά](README.el.md) | [Magyar](README.hu.md) | [Gaeilge](README.ga.md) | [Italiano](README.it.md) | [Latviešu](README.lv.md) | [**Lietuvių**](README.lt.md) | [Malti](README.mt.md) | [Polski](README.pl.md) | [Português](README.pt.md) | [Română](README.ro.md) | [Slovenčina](README.sk.md) | [Slovenščina](README.sl.md) | [Español](README.es.md) | [Svenska](README.sv.md)

**Studio 1.3.0** — Pasirinkite vieną iš šešių integruotų vaizdo stilių arba importuokite .cube failą. Nustatykite virtualiosios kameros ir NDI išvesties efekto stiprumą (0–100 %).

**Jūsų Insta360 Luna Ultra kaip įprasta Windows kamera — per Wi-Fi, be vaizdo fiksavimo plokštės, be HDMI, be
telefono tarpininko.** Vaizdas *ir* valdymas vienu metu kompiuteryje, tose programose, kurias jau
naudojate: stabilizatorius, priartinimas su objektyvo parinkimu, ekspozicija, baltos spalvos balansas, įrašymas, giluminis sekimas, tiesioginė peržiūra.

> Nepriklausomas projektas. Nesusijęs su „Insta360“
> (Arashi Vision Inc.), jos neremiamas ir nepatvirtintas. „Insta360“ ir „Luna“ yra „Arashi Vision Inc.“
> prekių ženklai, naudojami čia tik identifikavimui. Insta360 SDK nenaudojamas.

<p align="center">
  <img src="../images/lunabridge-client.png" alt="LunaBridge sistemoje Windows" width="640">
</p>

## Ką tai duoda

**Jūsų kamera kiekvienoje programoje, kurią jau naudojate.** Tiesioginis vaizdas išeina kaip virtuali kamera
(Media Foundation ir DirectShow) ir kaip NDI šaltinis — Teams, Zoom, OBS, „Windows“ kameros programėlė,
Chrome/Edge, vMix. Jokios vaizdo fiksavimo plokštės, jokio HDMI, jokio telefono.

**Visiška kontrolė nuo stalo.** Stabilizatorius (paslinkimas/pakreipimas), zoom juosta su objektyvo parinkimu (plačiakampis 1–15×, tele
4.5–22.5×), tele langas, ekspozicija ir baltos spalvos balansas, įrašymo pradžia/stabdymas ir giluminis sekimas — iš
kliento, o ne iš kameros telefono programėlės.

**Fiksuotos padėtys vienu paspaudimu.** Šeši Preset vienai kamerai (paslinkimas, pakreipimas, zoom žingsnis ir objektyvas viename) ant
`Ctrl+1` … `Ctrl+6`, be to, vietinis HTTP Endpoint, kurį gali valdyti Stream Deck arba Bitfocus Companion.

**Įrašymas vyksta kameroje, o ne kompiuteryje.** Pradžia ir stabdymas iš kliento; failas atsiduria
pačios kameros kortelėje su ten nustatytais parametrais, o tiesioginis vaizdas tęsiasi
(matuota: nepakitusiu ~30 fps).

**Paskutinės sekundės nedingsta.** **Išsaugoti kartojimą** (`Ctrl+Shift+R`) įrašo paskutines sekundes iš
atminties į diską — neliečiant kameros ir nenutraukiant įrašymo.

**Sekimas, kurį galite patikrinti — ir vieta, kurią kamera išlaiko pati.** Pradžia/stabdymas veikia kaip
vairalazdės mygtuko paspaudimas, o peržiūra programėlėje nubrėžia sekimo stačiakampį raudonai. Vykstant giluminiam sekimui
sekamas asmuo patalpinamas vienoje iš **devynių fiksuotų padėčių**, kaip „Insta360“ programėlėje — arba bet kurioje vietoje,
kurią nustatote **kadro dalimis** (`±0.45`) — ir **kamera išlaiko juos ten savo valdymo
kilpa**. **Automatinis sukiojimas** švelniai sukiojasi tarp dviejų išsaugotų padėčių; rankinis pasukimas arba sekimo įjungimas
jį pristabdo, tas pats mygtukas tęsia.

**Baterija, kortelė ir temperatūra vienu žvilgsniu.** Būsenos eilutė rodo, ką kamera iš tikrųjų
pranešė — įkrovą, maitinimą iš tinklo, laisvą vietą, likusį įrašymo laiką, jutiklio temperatūrą — arba „kol kas
nėra kameros pranešimo“ vietoj išgalvotų 0 %, ir pasidaro oranžinė, kai baterija žemiau 15 %, kai
kortelė beveik pilna arba jutiklis įkaitęs.

**Klipai iš kortelės jos neišimant.** Klipų naršyklė (**Įrašymai…**) išvardija vaizdo įrašus
kameros atminties kortelėje — datą, trukmę, dydį — ir atsisiunčia juos per pačios kameros Wi-Fi failų
tarnybą. Kortelėje nieko neliečiama: nei trynimo, nei perrašymo.

**Ryškesnis vaizdas ten, kur jį nuspręsite.** Lanczos didinimas, GPU dekodavimas, ryškinimas ir triukšmo slopinimas
įjungiami kaip profilis vienai kamerai (Paslaugos ir ryšys → Vaizdo kokybė). Kamera siunčia 720p per
Wi-Fi; vienkartinis tinkamas jo didinimas prieš programai jį pamatant atrodo geriau ir sunaudoja mažiau CPU.

**Trys sąsajos — po vieną kiekvienam darbui.** *Asistentas* iškelia į priekį tris dalykus, kuriuos iš tikrųjų darote
(įrašymą, paskutinių sekundžių išsaugojimą, galvutės nukreipimą), o visa kita sulenkia po *Daugiau*; *Cockpit* yra
visa lenta su kortelėmis kamerai, vaizdui, diagnostikai ir žurnalui; *Studija* palieka valdymą kairėje,
o didelę peržiūrą dešinėje. **Spalvų schema** (Kaip Windows, Šviesi, Tamsi) įsimenama, įskaitant
tamsias pavadinimo juostas.

**Jis veikia be priežiūros.** Tarnyba paleidimo metu prisijungia prie išsaugoto kameros Wi-Fi ir kartoja prisijungimą
kartą per minutę, kol neateina vaizdas; jei kadrai nebegaunami kelias minutes, ji atkuria sesiją, o sustojusi
galvutė pažadinama automatiškai.

**Dvi kameros, du adapteriai, du šaltiniai.** Kiekviena Luna Ultra gauna savo Wi-Fi adapterį ir savo
tarnybą — dvi virtualios kameros ir du NDI šaltiniai, fiksuojami nepriklausomai. Du kampai be
komutatoriaus ir be antro kompiuterio.

**Nemokama ir atvira.** Apache-2.0, jokio Insta360 SDK, jokios paskyros, jokios telemetrijos. Windows 10 2004+ arba
Windows 11, 64 bitų, **nereikia diegti .NET** — pakete yra sava vykdymo aplinka. Programėlėje esanti **Pagalba**
veikia be interneto (juk esate kameros Wi-Fi tinkle), o **Eksportuoti žurnalus (ZIP)** surenka
viską, ko reikia paramos užklausai, į vieną failą.

## Kodėl verta paremti

Luna Ultra yra puiki kamera, kuri kitu atveju kalba tik su „Insta360“ telefono programėle — šis projektas
atiduoda ją kompiuteriui. Viskas čia buvo matuota realioje techninėje įrangoje, o ne spėliojama: srautas buvo
išardytas, komandos buvo tikrinamos kameroje, o skaičiai šiame README yra tai, ką
gavome atgal (žr. [Būsena](#status)). Tai vieno žmogaus projektas, už jo nėra gamintojo, ir jis sąmoningai
lieka nepriklausomas.

Jei jis sutaupo jums vaizdo fiksavimo plokštę, antrą žmogų prie galvutės ar sugadintą dublį, galite ką nors
duoti atgal:

- **[Nupirk man kavos](https://buymeacoffee.com/captrauti)** — šios saugyklos pagrindinio puslapio nuoroda.
- **Pažymėkite žvaigžde ir papasakokite kitiems.** Tokiam įrankiui žvaigždė yra reklama.
- **Praneškite, kas lūžta, ir kaip veikia jūsų sąranka.** Žurnalo ZIP ir aprašymas geriau už spėlionę — pranešimai
  iš kitos techninės įrangos yra vienintelis būdas, kad skaičiai čia liktų sąžiningi.

Viskas techninio pobūdžio — diegimas, protokolas, architektūra, matavimai — yra žemiau.


## Atsisiuntimas ir diegimas

Windows 10 2004+ arba Windows 11, 64 bitų. **Nereikia diegti .NET** — pakete
yra sava vykdymo aplinka.

1. Atsisiųskite `LunaBridge-<version>-win-x64.zip` iš
   [naujausios laidos](https://github.com/CaptRauti/LunaBridge/releases/latest).
2. Išpakuokite jį į nuolatinį aplanką ir paleiskite **`Install.cmd`** (viena UAC užklausa).
3. Prisijunkite prie kameros Wi-Fi prieigos taško (`Luna Ultra … OSC`) ir paleiskite **LunaBridge Client** — arba paspauskite
   **Prijungti prie Wi-Fi** kliente. Jei kamera jau yra išsaugotas Wi-Fi profilis, tarnyba
   prie jo prisijungia pati, kai tik paleidžiama, ir įrašo rezultatą į žurnalą.

> **Svarbu: vienas Wi-Fi ryšys vienai kamerai.** LunaBridge prisiriša prie **vieno** Wi-Fi adapterio
> (`--if-index`) ir visam laikui palaiko savo ryšį su kameros prieigos tašku. Tam naudokite
> **antrą** adapterį (USB Wi-Fi raktą) ir palikite jį vien kamerai. Kas susieja
> kamerą per vienintelį kompiuterio Wi-Fi adapterį, praranda to adapterio internetą: Windows
> negali vienu metu tame pačiame adapteryje būti ir jūsų namų/biuro tinkle, ir kameros tinkle.
> Žr. [Dvi kameros, du adapteriai](#two-cameras-two-adapters).

Pasirinkite kamerą savo programoje:

| Naudotojas | Įrenginys |
| --- | --- |
| Teams, kameros programėlė, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, senesnės Win32 programos | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `MACHINENAME (LunaBridge)` — `MACHINENAME (LunaBridge 2)` 2-ajai kamerai (NDI; reikia nemokamos NDI vykdymo aplinkos, žr. [NDI išvestis](#ndi-output)) |

Kliente: **Eksportuoti žurnalus (ZIP)** surenka GUI žurnalą, nustatymus, abiejų kamerų
būseną, adapterio/tinklo duomenis ir tarnybos žurnalus į vieną failą paramos užklausoms.
**Tikrinti naujinimus paleidžiant** (be to, *Tikrinti dabar*) atsiunčia naujas laidas iš GitHub, o
**Pašalinti** vėl pašalina tarnybą ir virtualią kamerą. Parinktis
**Judinti galvutą tiesiogiai, kol laikomas slankiklis** verčia stabilizatorių sekti slankiklį tiesiogiai —
be jos galvutė juda tik tada, kai atleidžiate.

**Naudinga žinoti:** tarnyba paleidimo metu pati prisijungia prie išsaugoto kameros Wi-Fi profilio ir kartoja
prisijungimą kartą per minutę, kol neateina vaizdas — taigi kamera gali būti įjungta gerokai po kompiuterio.
**Prijungti prie Wi-Fi** kliente tą patį padaro pagal poreikį, o **Pagalba** atidaro šešių žingsnių vadovą
programėlėje; jis veikia kameros Wi-Fi tinkle, kur nėra interneto.

Binariniai failai nepasirašyti, todėl SmartScreen perspės vieną kartą — tai normalu.
Nuosekli instrukcija, diagnostika ir pašalinimas: [diegimo vadovas (anglų k.)](../../packaging/install/README-INSTALL.en.md) · [vokiečių k.](../../packaging/install/README-INSTALL.md).
Visas naudojimo vadovas (nuo diegimo iki pašalinimo, kiekvienas langas ir pranešimas):
[**Naudotojo vadovas (PDF)**](../User-Manual.pdf) · [**Naudojimo instrukcija (PDF, vokiečių k.)**](../Bedienungsanleitung.pdf) —
abu pateikiami laidos archyve ir šalia kliento kataloge `help\`.

Laidos archyvo perrinkimas savo jėgomis:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.9
```

## Dvi kameros, du adapteriai

Kiekviena Luna Ultra gauna **savo Wi-Fi adapterį** ir **savo tarnybą**. Abi kameros atsako adresu
`192.168.42.1` — vienintelis dalykas, skiriantis jas, yra adapteris (`ifIndex`), prie kurio tarnyba
yra prisirišusi.

1. Prisijunkite prie pirmosios kameros su pirmuoju adapteriu, paleiskite `Install.cmd` (1-oji kamera → virtuali kamera
   `LunaBridge Virtual Camera`).
2. Prisijunkite prie antrosios kameros su antruoju adapteriu, tada paleiskite
   [`scripts/install-lunabridge2.ps1`](../../scripts/install-lunabridge2.ps1) **su administratoriaus teisėmis**
   (2-oji kamera → `LunaBridge 2 Virtual Camera`).
3. LunaBridge kliente viršuje pasirinkite kamerą: eilutė **Wi-Fi adapteris** rodo, kuriame
   tinkle *ta* kamera yra (`WLAN 4 (ifIndex 46)`), kad dvi kameros nebūtų supainiotos.

Jei dvi kameros dalijasi vienu adapteriu, susiejimas nepavyksta arba vaizdo ryšys nutrūksta — kiekvienai kamerai reikia
savo ryšio.

## NDI išvestis

Kiekviena tarnyba papildomai skelbia savo vaizdą tinkle kaip **NDI šaltinį** — jokios papildomos programinės įrangos, jokio
antro srauto iš kameros:

    MACHINENAME (LunaBridge)      camera 1
    MACHINENAME (LunaBridge 2)    camera 2

Kompiuterio vardo priešdėlis ateina iš NDI vykdymo aplinkos, o ne iš LunaBridge. Reikia nemokamos NDI
vykdymo aplinkos (NDI 5 arba 6, iš ndi.video) kompiuteryje, kuriame veikia tarnyba; be jos tarnyba veikia
nepakitusiai, o kliento eilutė **NDI:** rodo `runtime not found` — šalia tos eilutės esantis mygtukas
**Atsisiųsti NDI runtime** atidaro oficialų puslapį. Neprijungus jokio imtuvo,
tarnyba nenukopijuoja jokio kadro ir nieko nesiunčia — žiedas nuskaitomas tik tada, kai prisijungia imtuvas.
`--no-ndi` išjungia išvestį, `--ndi-name` ją pervadina (diegėjas: `-NoNdi`, `-NdiName`). Išsamiau:
vadovo 17 skyrius. NDI imtuvai turi ieškoti įprastame LAN/WLAN — o ne pačios kameros atskirame
prieigos taško potinkyje `192.168.42.0/24`.

## Vaizdo kokybė (didinimas, GPU dekodavimas, ryškinimas)

Dizainas, matavimai ir tai, ko buvo atsisakyta: [`docs/design/upscaling-and-image-quality.md`](../design/upscaling-and-image-quality.md).

Kamera per Wi-Fi siunčia 720p; tarnyba dekoduoja HEVC ir rašo NV12 kadrus į bendrą
žiedą, kurį skaito virtuali kamera ir NDI. **Kaip** tai vyksta, yra tarnybos nustatymas, o ne
fiksuotas kodo kelias:

| Tarnybos jungiklis | Reikšmės | Numatytoji |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= sena veiksena) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | paskelbta geometrija (žiedas, virtuali kamera, NDI) | `1280` / `720` |

**Praktinė pastaba apie `--hwdec cuda`:** naudojant aparatinį dekodavimą, dekoduoti kadrai nukopijuojami atgal iš
VRAM į sistemos RAM (`hwdownload`) prieš jiems pasiekiant bendrą žiedą `LunaBridgeFrames` ir NDI. Silpname
integruotame GPU dvi kameros su `--hwdec` reiškia, kad šis nuskaitymas atgal vyksta du kartus per tą pačią PCIe magistralę — esant
720p30, grynai CPU dekodavimas (`off`) gali duoti mažesnį magistralės krūvį ir tolygesnį kadrų dažnį nei `--hwdec`.

Viskas vyksta ffmpeg antriniame procese (`-vf` grandinė ir hwaccel parinktys). Jokios naujos
vietinės priklausomybės, jokios GPU atminties žiede: ffmpeg vis tiek rašo tiksliai vieną tikslinio dydžio
NV12 kadrą į `pipe:1`.

**Numatytosios reikšmės atkuria seną veikseną baitas į baitą.** Vienetų testas lygina visą
argumentų sąrašą `VideoPipelineOptions.Default` su anksčiau įtaisytuoju, taigi „nieko
nepasirinkta“ negali tyliai pakeisti vaizdo.

### Ką tai duoda (matuota kūrėjo kompiuteryje, HEVC 720p → 1080p, CPU laikas kadrui)

| Kelias | CPU/kadrui |
|---|---|
| perdavimas 720p (be didinimo) | ~1.2 ms |
| CPU `scale` bilinear *(senasis kelias)* | 4.4 ms |
| CPU `scale` lanczos | 5.4 ms |
| CUDA `scale_cuda` lanczos (+ įkėlimas/atsisiuntimas) | 0.9 ms |
| NVDEC dekodavimas + `scale_cuda` | 0.53 ms |
| programinis dekodavimas + CPU lanczos | 8.5 ms |

Dvi sąžiningos pastabos. Didinimas neišgalvoja detalių — šaltinis lieka 720p, o laimėjimas yra *vienas* geras
didinimo žingsnis su Lanczos, o ne antras, pigus, „Teams“ ar „OBS“ viduje, be to, CAS ryškinimas
prieš minkštumą, kurį palieka Wi-Fi suspaudimas. O 1440p/2160p išvestis daro vaizdą
didesnį, o ne geresnį.

### Kaip tai įjungti

* **Kliente:** *Paslaugos ir ryšys → Paslaugos vaizdo kokybė*, pasirinkite profilį, **Taikyti**. Mygtukas
  iškviečia `Set-LunaBridgeQuality.ps1`, kuris perrašo tik kokybės požymius tarnybos
  registracijoje (`sc.exe config`) ir paleidžia tarnybą iš naujo. Virtualios kameros registracija
  niekada neliečiama — ją sukūrus iš naujo atsirastų dublikuoti įrašai „Teams“ ir „Zoom“. Būsenos kortelė
  po **Vaizdo kokybė:** rodo, ką praneša tarnyba; per sena tarnyba, nežinanti šio lauko,
  nieko nepraneša, ir programėlė taip ir pasako, o ne spėlioja.
* **Terminale:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` pašalina visus požymius, `-DryRun` tik parodo, `-NoRestart` įrašo nepaleisdamas iš naujo.
* **Diegimo arba naujinimo metu:** `Install-LunaBridge.ps1` priima tuos pačius jungiklius (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); naujinimas
  be jų išlaiko tai, ką tarnyba jau turėjo.

„Windows“ prašo teisių (UAC) profilio pakeitimui, nes tarnybos registracija yra
`HKLM\SYSTEM\CurrentControlSet\Services`. Profilis ten irgi yra, todėl jis išlieka po naujinimų ir
išnyksta kartu su tarnyba ją pašalinus.

### Kodėl virtuali kamera seka iš paskos

`--width/--height` kadaise buvo spąstai: žiedas ir DirectShow filtras buvo įtaisyti 1280x720, taigi
didesnis žiedas reiškė, kad kiekvienas kadras buvo nuskaitomas kaip paslinkta atkarpa (įstrižos pakopos, vaiduokliški atvaizdai, chroma
luma plokštumoje = pilkos spalvos). Dabar ir DirectShow filtras, ir Media Foundation šaltinis ima
geometriją iš **žiedo antraštės** ir skelbia tiksliai tai, ką sukuria tarnyba, o kol žiedas neveikia,
atsargiai grįžta prie 1280x720.

## Kodėl tai įmanoma

Kamera kalba savo pačios Bluetooth ir Wi-Fi protokolu. Tai, ką kuria šis projektas, yra
**Windows pusė**: fone veikianti tarnyba, kuri valdo kameros ryšį, ir virtualios kameros
įrenginys, kuris jį naudoja.

## Architektūra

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

* **Valdiklio tarnyba** — gamintojas. Valdo radijo ryšį, atlieka UCD2
  susitarimo procedūrą, išskaido 1 tipo medijos kadrus, dekoduoja, rašo kadrus į bendrą
  žiedo buferį.
* **Virtualios kameros filtras** — plonas DirectShow šaltinio filtras, registruojamas su
  `regsvr32`. Jis veikia naudojančios programos procese ir skaito kadrus iš
  žiedo buferio. Tai tas pats modelis, kurį naudoja OBS Virtual Camera, ir būtent todėl
  kamera matoma kiekvienoje DirectShow naudojančioje programoje.
* **Vaizdo kelias** — dekodavimo žingsnis yra ffmpeg antrinis procesas, konfigūruojamas
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Jo požymiai yra tarnybos nustatymai
  (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); numatytosios reikšmės yra
  ankstesnis įtaisytasis kelias, patvirtintas vienetų testu. Klientas juos perjungia
  *Paslaugos ir ryšys → Paslaugos vaizdo kokybė* per `Set-LunaBridgeQuality.ps1`.

**Tinklas:** **atskiras antras Wi-Fi adapteris** jungiasi prie kameros prieigos taško ir
turi `192.168.42.0/24` maršrutą, todėl pagrindinis adapteris išlaiko internetą/LAN.

## Būsena

| Etapas | Apimtis | Būsena |
| --- | --- | --- |
| 0 | UCD2 kodekas, kontrolinė suma, imituotos kameros serveris, protokolo testai | ✅ baigta |
| 1 | BLE paleistis (pažadinimas, P-256/AES-GCM susitarimo procedūra, Wi-Fi duomenys) | ✅ patvirtinta (tikra kamera) |
| 2 | Wi-Fi prisijungimas su 2-uoju adapteriu + TCP sesija | ✅ patvirtinta (tikra kamera) |
| 3 | Tiesioginio paleidimas, HEVC demux, patikra su tikra kamera | ✅ patvirtinta (tikra kamera) |
| 4 | Dekodavimas į kadrus, bendros atminties žiedas | ✅ patvirtinta (tikra kamera, 720p30) |
| 5 | DirectShow virtualios kameros filtras | ✅ patvirtinta (tikra kamera, ffmpeg fiksavimas) |
| 6 | Tarnybos pakavimas, konfigūracija, valdymo kanalas | ✅ įdiegta Windows tarnyba, tiesioginis 720p30 |
| 7 | GUI perdirbimas, automatinis tiesioginio paleidimas jungiantis, stabilizatoriaus slankikliai, diegėjas | ✅ baigta (išleistas 0.1.0 paketas) |
| 8 | Antra kamera (po vieną tarnybą vienam adapteriui), žurnalo eksportas (ZIP), automatinis naujinimas, pašalinimas iš GUI, tiesioginis slankiklis | ✅ baigta (1.1.0 paketas) |
| 9 | Automatinis Wi-Fi prisijungimas paleidžiant tarnybą, Wi-Fi prisijungimo iš naujo mygtukas, pagalba programėlėje, vadovai kaip PDF archyve | ✅ baigta (1.1.5) |
| 10 | Wi-Fi prisijungimo kartojimas kas minutę, kol neateina vaizdas (kamera gali būti įjungta vėliau) | ✅ baigta (1.1.6) |
| 11 | Vaizdo iškraipymas iš virtualios kameros: tarnyba didina iki žiedo dydžio, filtras tikrina žiedo antraštę ir grąžina juodą, o ne paslinktą vaizdą | ✅ baigta (1.1.7) |
| 12 | Užšalimas išsigydo pats: kelias minutes nėra kadrų, tarnyba pati atkuria sesiją | ✅ baigta (1.1.8) |
| 13 | Diegėjas: `-WlanSsid` su tarpais nebelaužo 1-osios kameros, o `--if-index` išlieka po tarnybos registracijos | ✅ baigta (1.1.9) |
| 14 | Proporcijas išlaikantis didinimas į žiedą (juodos juostos, o ne ištemptas vaizdas) | ✅ baigta (1.1.10) |
| 15 | BLE susiejimas užbaigiamas, o ne nutraukiamas su `klaida` | ✅ baigta (1.1.11) |
| 16 | Adapterio susiejimas išlieka po perkrovimo (sąsajos GUID, o ne adapterio numeris) | ✅ baigta (1.1.12) |
| 17 | Zoom juosta ir objektyvo pasirinkimas (plačiakampis 1–15×, tele 4.5–22.5×), tele langas | ✅ baigta (1.1.13) |
| 18 | Kameros valdymas iš kompiuterio: įrašymas, giluminis sekimas, tiesioginė peržiūra programėlėje ir įrašo failo vardas | ✅ baigta (1.1.14) |
| 19 | Virtuali kamera išlieka po tarnybos paleidimo iš naujo (pasenęs žiedas pakeičiamas, o ne įrenginys tampa nebeveiksmingas) | ✅ baigta (1.1.15) |
| 20 | NDI išvestis: kiekviena tarnyba skelbia savo vaizdą kaip savo NDI šaltinį (OBS/DistroAV, vMix) | ✅ baigta (1.1.15) |
| 21 | Vaizdo kokybė tarnyboje: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, geometrija iš žiedo antraštės, profiliai kliente | ✅ baigta (1.2.3) |
| 22 | Studijos valdymas: šeši PTZ Preset (klientas, `Ctrl+1`–`Ctrl+6`, `/api/preset/*`), `--flip`/`--mirror`, įrašymo ir NDI Tally kadrai | ✅ baigta (1.2.4) |
| 23 | Techninės įrangos telemetrija: baterija, maitinimas iš tinklo, vietos kortelėje, likęs įrašymo laikas ir temperatūra būsenos eilutėje ir `/api/status` | ✅ baigta (1.2.4) |
| 24 | Adapterio susiejimas, antras turas: ryšys iš naujo nustato sąsajos GUID prieš **kiekvieną** prisijungimo bandymą (matuota 2026-12-05: tas pats raktas persikėlė iš ifIndex 19 į 20, ryšys neveikė, kol tarnyba nebuvo paleista iš naujo); `--if-index` be Wi-Fi adapterio atmetamas, o ne numiršta su „An invalid argument“ | ✅ baigta (1.2.4) |
| 25 | Profilio susiejimas sąrankos vedlyje: **Susieti profilį tik su šiuo adapteriu** įrašo kameros Wi-Fi profilį tik į pasirinktą adapterį (`interface=`, `user=all`, `autoSwitch=false`) ir pašalina jį iš visų kitų belaidžių adapterių (matuota 2026-12-05: interneto adapteris po to neturi Luna profilio, abu srautai vėl 30 fps) | ✅ baigta (1.2.4) |
| 26 | Wi-Fi Direct virtualūs adapteriai nebepasiūlomi adapterių sąraše (jie praneša esą belaidžiai, bet niekada negali turėti profilio), o profilio susiejimas tvarkomas pagal **pasirinktą** adapterį, o ne išsaugotą GUID — kitaip anksčiau susietas adapteris išlaikydavo kameros profilį | ✅ baigta (1.2.4) |
| 27 | Geometrijos jungikliai veikia per savo mygtuką **Taikyti geometriją** (anksčiau jie nieko neįrašydavo, kol nebuvo paspaustas kokybės bloko Taikyti, o tai atrodė kaip „be funkcijos“), o pavadintas Preset lizdas nebeužveria kliento (formatavimo šablone esantis `{}` mesdavo klaidą piešiant) | ✅ baigta (1.2.5) |
| 28 | Klipų naršyklė: mygtukas **Įrašymai…** išvardija vaizdo įrašus kameros atminties kortelėje (`GET_FILE_LIST` cmd 13 per **veikiančią** tarnybos sesiją, `.mp4` + `.lrv` sujungiami į vieną įrašą), gauna dydį per range antraštę (`HEAD` atsako `405`), atsisiunčia vieną po kito per kameros failų tarnybą ir nutrauktą failą palieka kaip `.part`, o ne pateikia pusę MP4 kaip užbaigtą (matuota 2026-12-06: 53.4 MB tiksliai, `cmd 38` tylėjo → data iš failo vardo) | ✅ baigta (1.2.6) |
| 29 | Automatinis sukiojimas ir sekimo poslinkis: sklandus judėjimas tarp dviejų Preset lizdų (100 ms žingsniai nuo faktiškai praėjusio laiko, priverstinis sustojimas atmetamas, sukiojimas laikosi bet kokio rankinio pasukimo ir sekimo įjungimo metu) ir kadro komponavimo poslinkis **kadro dalimis** (±0.45) vykstant giluminiam sekimui (`/api/patrol/*`, `Patrol`/`TrackingOffset` `/api/status`) | 🟡 sukiojimas išmatuotas su kamera (2026-12-06: galvutė tolygiai juda 0 ↔ 47° per ~9 s = 6°/s, 3 s sustojimas abiejuose galuose, vienas ciklas 22 s, `/api/patrol/start` ir `/stop` abu `200`) — sekimo poslinkis buvo **perdirbtas 1.2.8**: vietos nebefiksuoja kliento pusės kampo kilpa (kuri virpėjo), o nustatoma pačioje kameroje (`cmd 244 SET_PRESET_COMPOSITION`, taškas asmens **centrui** ir programėlės žymeklis `0.0591 × 0.1051`), kuri tada ją išlaiko savo kilpa; devynios fiksuotos padėtys kaip programėlėje, laisvi slankikliai kadro dalimis; matuota įrenginyje 2026-12-07 (tikslas `0.267/0.447` → objekto centras `0.295/0.454`, viršutinė eilutė, esant aukštam asmeniui, prispaudžiama prie kadro krašto) (1.2.8) |
| 30 | Momentinis kartojimas kompiuteryje: paskutinės sekundės yra tarnybos atmintyje ir mygtuko paspaudimu įrašomos į klipą (`--replay-seconds`, mygtukas **Išsaugoti kartojimą** arba `Ctrl+Shift+R`, `POST /api/replay/save`, `Replay` `/api/status`); remux į MP4/hvc1 be pakartotinio kodavimo | ✅ paleista su kamera (2026-12-06, `--replay-seconds 15`): klipas talpina 14.95 s / 448 kadrus ir dekoduojasi be klaidų (hvc1, 1280×720, 29.97 fps); tai atskleidė buferio logikos gedimą, kuris dabar ištaisytas — `Take()` pradėdavo nuo naujausio raktinio kadro, o ne nuo seniausio lango viduje, todėl klipas talpindavo tik 0.0 s / 1.3 s (1.2.8) |

| 31 | Sąsaja: trys išdėstymai (**Asistentas** — trys dideli mygtukai priekyje, visa kita po *Daugiau* —, **Cockpit** — visa lenta su kameros/vaizdo/diagnostikos/žurnalo kortelėmis —, **Studija** — valdymas kairėje, didelė peržiūra dešinėje), **spalvų schema** (Kaip Windows/šviesi/tamsi, tamsios pavadinimo juostos, pritaikoma prieš pirmąjį langą) ir **Atkurti numatytuosius** kiekviename nustatymų lange (tik to lango laukai, kameros ryšys išlaikomas, įrašoma tik paspaudus *Išsaugoti*) | ✅ baigta (1.2.8) |
| 32 | Susiejimas ir WLAN priskyrimas: po susiejimo kameros „Windows“ WLAN profilis priskiriamas **tik vienam** adapteriui ir pašalinamas iš visų kitų; svetimas kameros profilis tiksliname adapteryje pranešamas, o ne tyliai naudojamas (abi kameros yra `192.168.42.1`, jas skiria tik adapteris); sėkmė nustatoma iš naujo perskaičius profilių saugyklą, nes netsh praneša „successful“ net tada, kai nieko nebuvo įrašyta. Su tuo pataisyti du sąsajos gedimai: perjungiant kamerą iš naujo susiejama peržiūra (anksčiau ankstesnė kamera toliau piešdavo į bendrą vaizdą, kol naujoji dar neturėjo būsenos — 2-osios kameros vaizdas 1-osios kameros profilyje, kol jos tarnyba neveikė), ir **Žurnalų eksportas** dabar taip pat yra poraštėje šalia *Tikrinti naujinimus* ir *Pašalinti* (pasiekiamas visuose trijuose išdėstymuose) | ✅ baigta (1.2.9) |

Etapai 0–5 patvirtinti su tikra Luna Ultra: BLE paleistis ir Wi-Fi prisijungimas
realioje techninėje įrangoje, tada tiesioginio HEVC demux, dekodavimas (720p30) į
bendrą žiedą ir ffmpeg fiksavimas iš DirectShow virtualios kameros.

**Veikia kelios kameros:** kiekviena su sava tarnyba savo adapteryje — žr.
[Dvi kameros, du adapteriai](#two-cameras-two-adapters); dizainas
[`docs/design/multi-camera-and-cross-platform.md`](../design/multi-camera-and-cross-platform.md).

## Kai vaizdas ateina pasviręs arba be spalvų

Įstrižos pakopos, kelis kartus paslinkti vaiduokliai, pilkos spalvos su spalvų atspalviu: tai ne OBS
formato problema, ir kameros savybių dialogo langas to nepataisys. Priežastis yra **geometrijos neatitikimas
tarp žiedo ir jo skaitytojo**: skaitytojas, numatantis kitą dydį (arba eilutės žingsnį), nei žiedas
iš tikrųjų rašo, kiekvieną kadrą nuskaito kaip neteisingą atkarpą.

Po didinimo pataisymo:

- ffmpeg didina srautą **išlaikydamas proporcijas** iki žiedo dydžio
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`), todėl vaizdas lieka
  teisingas net tada, kai kamera pateikia ką nors kita. Srautas, kuris nėra 16:9, gauna **juodas juostas**;
  iki 1.1.8 jis buvo ištempiamas (iškraipytas vaizdas, pranešta 2026 m. gruodžio 1 d.). Ryškumas
  seka srauto dydį; tarnyba pirmą kartą jiems besiskiriant į žurnalą įrašo `Hinweis` su abiem dydžiais ir juostų kryptimi.
- Filtras skaito žiedo antraštę ir nuo 1.2.1 skelbia **tiksliai tokį dydį, kokį rašo žiedas**
  (kol žiedas neveikia, grįžtama prie 1280×720). Jei antraštė vis tiek neatitinka to, ką siūlo filtras,
  jis grąžina **juodą** ir įrašo priežastį, o ne rodo paslinktą vaizdą. Taigi dydis, pakeistas
  per `--width/--height`, įsigalioja iš naujo neįdiegus kameros.

Patikra testerio kompiuteryje:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Du `lunabridge-service.exe` procesai (vienas sesijoje 0 kaip tarnyba, kitas paleistas rankiniu būdu
sesijoje 1) rašo į tą patį žiedą ir sukuria suplėšytus kadrus su paslinktomis juostomis — tai ne
geometrijos problema, o dvigubas darbas.

## Kūrimas ir testavimas

```bash
dotnet build
dotnet test          # 574 tests, incl. a real HEVC round trip verified with ffprobe
```

## Sesijos higiena (kodėl galvutė lieka pabudusi)

Galvutė nusileidžia - nukreipta žemyn, plokščias/pilkas vaizdas - kai tik niekas jos nelaiko: tai yra
kameros budėjimo būsena, ir su dabartine programine įranga vien tiesioginio paleidimas jos
nebeišskleidžia. Taigi tarnyba

* prieš kiekvieną tiesioginio paleidimą siunčia **cmd 118 `{1:5}`** (vėl po kiekvieno prisijungimo iš naujo) ir
  niekada nesiunčia **118 `{1:1}`**, kuris yra programėlės „suskleisti albumui“ signalas;
* pati nustato nusileidusią būseną iš dekoduotų kadrų: `ParkedFrameDetector` stebi
  luma sklaidą ir po ~50 plokščių kadrų vėl pažadina galvutę bei paleidžia tiesioginį iš naujo
  (apribota iki vieno bandymo per 15 s; `--no-rewake` tai išjungia);
* švariai uždarant siunčia **cmd 2** (stabdyti tiesioginį), taip, kaip programėlė palieka sesiją.

Kamera vis tiek nusileidžia pagal savo **Auto Power Off** laikmatį, kai tik nevyksta jokia sesija —
nustatykite jį įrenginyje į *Never*, jei galvutė turi likti išskleista.

## Imituotos kameros paleidimas (be techninės įrangos)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# feed a real elementary stream and split it into access units:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Virtualios kameros paleidimas (be techninės įrangos)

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

Filtras skaito žiedą (`LunaBridgeFrames`) ir kartoja naujausią kadrą
25 fps; kai gamintojas neveikia, jis pateikia juodą, o ne užstingdo grafą.
Dviejų pusių sutartis: `[0..4096) header + slots × (stride × height × 3/2)`
baitų, magija `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` ir
`RingHeader` struktūra filtre turi likti sinchronizuotos.

**Naudotojų matrica (kas iš tikrųjų mato įrenginį):** ffmpeg/DirectShow ✅ patvirtinta.
Tik Media Foundation naudojančios programos (Chrome, „Windows 11“ kamera) nemato
vien DirectShow filtro — tam ir skirta MF virtualios kameros kelias.

## Struktūra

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

## Padėka

Protokolo žinios ir viešos nuorodos:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP kodekas, P-256 + AES-GCM susitarimo procedūra (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — protokolo vadovas, tiesioginio vaizdo ir medijos dokumentacija (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — išmatuoti komandų ID ir fiksavimai.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — bendruomenės protobuf schema.

## Parama

LunaBridge yra nemokama ir tokia išliks. Jei ji išgelbėjo jus nuo telefono tarpininko, galite
nupirkti man kavos — būtent tai leidžia tęsti protokolo darbą:

[![Nupirk man kavos](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Licencija

Apache-2.0 — žr. [LICENSE](../../LICENSE). Autorių teisės 2026 CaptRauti.
