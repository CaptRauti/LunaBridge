# LunaBridge — diegimas „Windows“ kompiuteryje

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [**Lietuvių**](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge paverčia **Insta360 Luna Ultra** įprasta Windows kamera. Kompiuteris
per Wi-Fi iš kameros ima tiesioginį vaizdą, dekoduoja jį grafiniame procesoriuje ir
skelbia **dviejose** vietose:

| Kameros kelias | Pavadinimas programose | skirta |
|---|---|---|
| **Media Foundation** (moderni virtualioji kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, Camera app, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, senesnės Win32 programos |

Abu rodo tą patį vaizdą. Rinkitės tą, kurį siūlo jūsų programa.

---

## 1. Reikalavimai

* Windows 10 **2004 arba naujesnė** (rinkinys 19041) arba Windows 11 — senesniuose
  rinkiniuose nėra virtualiosios Media Foundation kameros
* 64 bitų kompiuteris, ~1 GB laisvos vietos diske C:
* Administratoriaus teisės **tik diegimui** („Windows“ tarnyba + COM registracija)
* Kamera įjungta, kompiuteris prijungtas prie **kameros Wi-Fi** (`Luna Ultra … OSC`)
* .NET nereikia — programos turi savo vykdymo aplinką

> **„Windows“ įspėja paleidžiant:** failai nepasirašyti (nėra kodų pasirašymo
> sertifikato). „SmartScreen“ praneša „nežinomas leidėjas“ — „Daugiau informacijos“ →
> „Vis tiek paleisti“. Tai tikėtina.

## 2. Diegimas

1. Išpakuokite ZIP į **nuolatinį** aplanką, pvz., `C:\Temp\LunaBridge-<Version>`
   (diegimas tiesiai iš ZIP veikia, bet tada šalinimo informacija
   nurodo į laikinąjį aplanką).
2. Dukart spustelėkite **`Install.cmd`** → patvirtinkite UAC užklausą.
3. Palaukite, kol baigs (`=== installation succeeded ===`). Žurnalas įrašomas
   į `C:\ProgramData\LunaBridge\install.log`.

Ką daro diegimo programa:

| Veiksmas | Paskirtis |
|---|---|
| Kopijuoti | `C:\ProgramData\LunaBridge` (`app\` tarnyba, `client\` sąsaja, `bin\ffmpeg.exe`, filtras, MF DLL) |
| Registruoti | Media Foundation kamera + DirectShow filtras, visai mašinai `HKLM\SOFTWARE\Classes\CLSID` |
| Tarnyba | „Windows“ tarnyba `LunaBridge`, automatinis paleidimas, paleidimas iš naujo po strigties, žurnalas `service.log` |
| Nuorodos | „Start“ meniu + darbalaukis → `LunaBridge-Client` |
| Įrašas | „Programos ir funkcijos“, galima pašalinti iš „Windows“ nustatymų |

Kameros IP kitas nei `192.168.42.1`? Tada komandų eilutėje:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Visi pranešimai atitinka „Windows“ sąsajos kalbą. Priverstinai nustatykite su
`-Language de` arba `-Language en`. Tas pats galioja patikrai:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Vaizdo kokybė (nebūtina)

Pagal numatytuosius nustatymus tarnyba pateikia **720p be filtrų** — tiksliai tokį vaizdą, kokį
turėjote anksčiau. Jei norite daugiau, galite tai nurodyti diegimo metu (taip nustatomi tik tarnybos kokybės parametrai):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Parametrai: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Atnaujinimas be šių parametrų išsaugo esamą nustatymą.** Vėliau jį
pakeisti galima bet kada programoje per **Paslaugos ir ryšys → Paslaugos vaizdo kokybė** (tas pats
`Set-LunaBridgeQuality.ps1` scenarijus, viena UAC užklausa, tarnyba paleidžiama iš naujo). Išsamiau: vadovas §18.

### Antra kamera (nebūtina)

Kiekvienai kamerai reikia **atskiro Wi-Fi adapterio** — „Windows“ negali vienu metu tame pačiame
adapteryje būti namų/biuro tinkle ir kameros tinkle. Kas susieja kamerą per
vienintelį kompiuterio Wi-Fi adapterį, praranda to adapterio internetą.

1. Prijunkite antrą Wi-Fi adapterį prie antros kameros tinklo (`Luna Ultra … OSC`).
2. Paleiskite **`Zweite-Kamera.cmd`** iš šio aplanko (viena UAC užklausa). Jis prašo adapterio indekso
   — paspaudus „Enter“ imama 46. Programa rodo indeksą eilutėje **Wi-Fi adapteris** arba paleiskite
   `netsh interface ipv4 show interfaces`.
3. 2-oji kamera rodoma kaip **`LunaBridge 2 Virtual Camera`** (DirectShow) arba `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Pasirinkite kamerą programos viršuje —
   eilutė **Wi-Fi adapteris** tada rodo *tos* kameros tinklą (`WLAN 4 (ifIndex 46)`).

Programoje taip pat: **Pagalba** (trumpas vadovas pačioje programoje ir paketo PDF failai — veikia
be interneto, t. y. ir kameros Wi-Fi tinkle), **Eksportuoti žurnalus (ZIP)** palaikymo atvejams (žurnalas,
nustatymai, abiejų kamerų būsena, adapterio/tinklo duomenys, tarnybos žurnalai), **Tikrinti naujinimus
paleidžiant** su *Tikrinti dabar*, ir **Pašalinti** tarnybai bei virtualiajai kamerai.

## 3. Kameros prijungimas

1. Įjunkite kamerą (jos OSC Wi-Fi įsijungia tik tada). **Vieną kartą rankiniu būdu** prijunkite kompiuterį prie Wi-Fi
   `Luna Ultra … OSC` — tada „Windows“ sukuria profilį, o tarnyba vėliau gali naudoti tik
   esamą profilį.
2. Paleiskite **`LunaBridge-Client`** (darbalaukio nuoroda). **Tarnyba paleidimo metu pati prisijungia
   prie išsaugoto kameros Wi-Fi** ir į žurnalą įrašo rezultatą, pvz.,
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Jei
   nepavyksta, žurnale įrašomas įspėjimas su paprasta užuomina, pvz.,
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` arba
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (tarnybos pranešimai yra vokiečių kalba).
3. Jei ryšys **vėliau nutrūksta**, programoje spauskite **`Prisijungti prie Wi-Fi`** — be „Windows“ Wi-Fi
   nustatymų. Tam vis tiek reikia tinklo, kuris buvo **vieną kartą susietas rankiniu būdu**. Vis dėlto nieko
   spausti nereikia: **kol neateina vaizdas, tarnyba kiekvieną minutę kartoja jungimąsi**
   (išjunkite jį su `--wlan-retry-sec 0`). Taigi kamerą galite įjungti vėliau — tarnyba
   ją pati paima ir įrašo
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Viršuje esančios eilutės rodo būseną: **Tarnyba**, **Valdymo kanalas**, **Vaizdas** (fps, kadrai),
   **Galvutės kampas**, **Wi-Fi adapteris** (`WLAN 4 (ifIndex 46)`) ir **Kamera**. Šalia jų yra
   mygtukai **Prisijungti**, **Paleisti / stabdyti tarnybą**, **Paleisti vaizdą iš naujo / stabdyti vaizdą**, kameros galvutės slankikliai ir
   **Pagalba** (trumpas vadovas programoje ir šio paketo PDF failai).

## 4. Kameros pasirinkimas programoje

* **Teams / Camera app / naršyklė:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** šaltinis "Video Capture Device" → `LunaBridge Virtual Camera`

Numatytosios reikšmės (keičiamos DirectShow ypatybių dialoge): ryškumas 116,
kontrastas 128, sodrumas 128. Reikšmės saugomos
`C:\ProgramData\LunaBridge\procamp.txt` ir išlieka po paleidimo iš naujo.

**OBS** taip pat yra „Configure Video“ su formatu/sparta — LunaBridge nereikalinga:
derinant visada gaunamas NV12 kameros dydžiu (todėl formato ir spartos
išskleidžiamieji sąrašai rodo 0 įrašų). Vaizdas ateina taip, kaip nustatyta.

## 5. Patikra ir diagnostika

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Rodo tarnybos būseną, registracijas, failus ir paskutines tarnybos žurnalo eilutes.
Norėdami patikrinti visą turinį, įskaitant SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Naudingos vietos, kai kas nors negerai:

* `C:\ProgramData\LunaBridge\install.log` — ką darė diegimo programa
* `C:\ProgramData\LunaBridge\service.log` — būsena, ryšio bandymai, klaidos
* Event Viewer → Windows Logs → System → šaltinis `Service Control Manager`

**Kamera nerodoma?** Paleiskite tarnybą iš naujo
(`Restart-Service LunaBridge` administratoriaus komandų eilutėje) ir paleiskite
programą iš naujo. Teams/Chrome po išėjimo kartais palieka virtualiąją kamerą užrakintą.

## 6. Šalinimas

`Uninstall.cmd` (patvirtinkite administratoriaus teises) arba „Windows“ nustatymai → Programos → „LunaBridge“.
Pašalina tarnybą, abi registracijas ir nuorodas.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Žurnalai, `procamp.txt` ir nustatymai pagal numatytuosius nustatymus lieka — patogu, jei norite tik
įdiegti iš naujo.

## 7. Žinomi šios versijos apribojimai

* Nėra kodų pasirašymo → „SmartScreen“ įspėjimas diegimo programai, o programos
  nurodo kamerą su nežinomu gamintoju.
* **Tiesioginis vaizdas ir kameros ekrano peržiūra tuo pačiu metu** vis dar yra atviras projekto
  tikslas (kameros „Android“ programėlė gali abu); Wi-Fi režimu LunaBridge tik
  transliuoja vaizdą.
* Tik 64 bitų „Windows“; virtualiajai kamerai reikia Windows 10 2004+.
* **Vaizdo kokybė** nuskaitoma **paleidžiant tarnybą**: ją pakeitus reikia paleisti tarnybą iš naujo
  (kelias sekundes be vaizdo). Didinimo/GPU skaičiai yra ffmpeg kandidatinių
  grandinių matavimai, o ne išmatuoti per ring; `vulkan` įdiegtas, bet neišmatuotas „NVIDIA“ kompiuteryje.
* Vienas kompiuteris vienai kameros sesijai: kol veikia LunaBridge, telefono programėlė neturėtų
  transliuoti tuo pačiu metu.
