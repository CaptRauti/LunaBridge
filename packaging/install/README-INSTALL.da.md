# LunaBridge — Installation på en Windows-pc

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [**Dansk**](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge gør **Insta360 Luna Ultra** til et almindeligt Windows-kamera. Pc'en
henter live-streamen fra kameraet over Wi-Fi, afkoder den på GPU'en og
udstiller den på **to** steder:

| Kameravej | Navn i programmer | beregnet til |
|---|---|---|
| **Media Foundation** (moderne virtuelt kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, Kamera-app, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ældre Win32-programmer |

Begge viser det samme billede. Vælg den, som dit program tilbyder.

---

## 1. Krav

* Windows 10 **2004 eller nyere** (build 19041) eller Windows 11 — ældre builds har
  ikke et virtuelt Media Foundation-kamera
* 64-bit-pc, ~1 GB fri på C:
* Administratorrettigheder **kun til installationen** (Windows-tjeneste + COM-registrering)
* Kameraet tændt, pc'en forbundet til kameraets **eget Wi-Fi** (`Luna Ultra … OSC`)
* .NET ikke nødvendigt — programmerne medbringer deres egen runtime

> **Windows advarer ved start:** filerne er ikke signerede (intet code-signing-
> certifikat). SmartScreen melder en "ukendt udgiver" — "Mere info" →
> "Kør alligevel". Det er forventet.

## 2. Installation

1. Udpak ZIP-filen til en **permanent** mappe, f.eks. `C:\Temp\LunaBridge-<Version>`
   (installation direkte fra ZIP-filen virker, men så peger
   afinstallationsoplysningerne ind i temp-mappen).
2. Dobbeltklik på **`Install.cmd`** → bekræft UAC-meddelelsen.
3. Vent, til den er færdig (`=== installation succeeded ===`). Loggen skrives
   til `C:\ProgramData\LunaBridge\install.log`.

Hvad installationsprogrammet gør:

| Trin | Mål |
|---|---|
| Kopiér | `C:\ProgramData\LunaBridge` (`app\`-tjeneste, `client\`-UI, `bin\ffmpeg.exe`, filter, MF-DLL) |
| Registrér | Media Foundation-kamera + DirectShow-filter, maskinvidt i `HKLM\SOFTWARE\Classes\CLSID` |
| Tjeneste | Windows-tjeneste `LunaBridge`, automatisk start, genstart ved nedbrud, log `service.log` |
| Genveje | Startmenu + skrivebord → `LunaBridge-Client` |
| Post | "Apps og funktioner", kan afinstalleres fra Windows-indstillingerne |

Kamera-IP forskellig fra `192.168.42.1`? Så i en kommandoprompt:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Alle meddelelser følger Windows' visningssprog. Gennemtving det med
`-Language de` eller `-Language en`. Det samme gælder kontrollen:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Billedkvalitet (valgfrit)

Som standard leverer tjenesten **720p uden filtre** — præcis det billede, du havde før. Hvis
du vil have mere, kan du angive det ved installationen (det sætter kun tjenestens kvalitetsflag):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Parametre: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **En opdatering uden disse parametre bevarer den eksisterende indstilling.** Du kan
ændre den senere når som helst i klienten via **Tjenester og forbindelse → Tjenestens billedkvalitet** (det samme
`Set-LunaBridgeQuality.ps1`-script, én UAC-meddelelse, tjenesten genstarter). Detaljer: vejledning §18.

### Andet kamera (valgfrit)

Hvert kamera har brug for **sin egen Wi-Fi-adapter** — Windows kan ikke være på dit hjemme-/kontornetværk
og kameraets netværk på den samme adapter samtidig. Den, der parrer kameraet via
pc'ens eneste Wi-Fi-adapter, mister den adapters internet.

1. Forbind den anden Wi-Fi-adapter til det andet kameras netværk (`Luna Ultra … OSC`).
2. Kør **`Zweite-Kamera.cmd`** fra denne mappe (én UAC-meddelelse). Den spørger om adapterindekset
   — Enter tager 46. Klienten viser indekset i rækken **Wi-Fi-adapter**, eller kør
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 vises som **`LunaBridge 2 Virtual Camera`** (DirectShow) hhv. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Vælg kameraet øverst i klienten —
   rækken **Wi-Fi-adapter** viser derefter *det* kameras netværk (`WLAN 4 (ifIndex 46)`).

Også i klienten: **Hjælp** (kort vejledning i appen plus PDF'erne fra pakken — virker
uden internet, altså også i kameraets Wi-Fi), **Eksportér logs (ZIP)** til supportsager (log,
indstillinger, status for begge kameraer, adapter-/netværksdata, tjenestelogs), **Søg efter opdateringer ved
start** med *Tjek nu*, og **Afinstallér** for tjenesten og det virtuelle kamera.

## 3. Tilslutning af kameraet

1. Tænd kameraet (dets OSC-Wi-Fi starter først da). Forbind pc'en til Wi-Fi'et
   `Luna Ultra … OSC` **manuelt én gang** — det er dér, Windows opretter profilen, og kun en
   eksisterende profil kan senere bruges af tjenesten.
2. Start **`LunaBridge-Client`** (skrivebordsgenvej). **Tjenesten forbinder selv til det gemte kamera-Wi-Fi ved
   start** og skriver resultatet til loggen, f.eks.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Hvis det
   mislykkes, indeholder loggen en advarsel med et hint i almindeligt sprog, f.eks.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` eller
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (tjenestemeddelelser er på tysk).
3. Hvis forbindelsen **falder ud senere**, tryk på **`Forbind Wi-Fi`** i klienten — uden Windows'
   Wi-Fi-indstillinger. Det kræver stadig et netværk, der blev **parret manuelt én gang**. Du behøver
   dog ikke trykke på noget: **så længe der ikke kommer et billede, gentager tjenesten forbindelsen hvert
   minut** (slå det fra med `--wlan-retry-sec 0`). Så du kan tænde kameraet senere — tjenesten
   henter det selv og logger
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Rækkerne øverst viser tilstanden: **Tjeneste**, **Styringskanal**, **Billede** (fps, billeder),
   **Hovedvinkel**, **Wi-Fi-adapter** (`WLAN 4 (ifIndex 46)`) og **Kamera**. Ved siden af dem
   knapperne **Forbind**, **Start/stop tjeneste**, **Genstart/stop billedet**, kamerahovedets skydere og
   **Hjælp** (kort vejledning i appen, plus PDF'erne fra denne pakke).

## 4. Valg af kameraet i et program

* **Teams / Kamera-app / browser:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** kilde "Video Capture Device" → `LunaBridge Virtual Camera`

Standardværdier (kan justeres i DirectShow-egenskabsdialogen): lysstyrke 116,
kontrast 128, mætning 128. Værdierne ligger i
`C:\ProgramData\LunaBridge\procamp.txt` og overlever genstart.

I **OBS** findes også "Configure Video" med format/hastighed — unødvendigt for
LunaBridge: forhandlingen giver altid NV12 i kameraets størrelse (så rullelisterne for
format og hastighed viser 0 poster). Billedet kommer, som det er konfigureret.

## 5. Kontrol og diagnostik

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

Viser tjenestestatus, registreringer, filer og de sidste linjer af tjenesteloggen.
For den fulde indholdskontrol inklusive SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Nyttige steder, når noget er galt:

* `C:\ProgramData\LunaBridge\install.log` — hvad installationsprogrammet gjorde
* `C:\ProgramData\LunaBridge\service.log` — tilstand, forbindelsesforsøg, fejl
* Hændelsesfremviser → Windows-logbøger → System → kilde `Service Control Manager`

**Vises kameraet ikke?** Genstart tjenesten
(`Restart-Service LunaBridge` i en administrator-kommandoprompt), og genstart
programmet. Teams/Chrome holder nogle gange det virtuelle kamera låst efter afslutning.

## 6. Afinstallation

`Uninstall.cmd` (bekræft administrator) eller Windows-indstillinger → Apps → "LunaBridge".
Fjerner tjenesten, begge registreringer og genvejene.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

Logs, `procamp.txt` og indstillinger bevares som standard — praktisk, hvis du kun vil
geninstallere.

## 7. Kendte begrænsninger i denne version

* Ingen code-signing → SmartScreen-advarsel for installationsprogrammet, og programmer viser
  kameraet under en ukendt producent.
* **Stream og kamera-display-forhåndsvisning samtidig** er stadig et åbent projektmål
  (kameraets Android-app kan begge dele); i Wi-Fi-tilstand streamer LunaBridge kun.
* Kun 64-bit Windows; det virtuelle kamera kræver Windows 10 2004+.
* **Billedkvalitet** læses, når **tjenesten starter**: at ændre den koster en genstart af tjenesten
  (nogle sekunder uden billede). Upscaling-/GPU-tallene er ffmpeg-målinger af de
  pågældende pipelines, ikke målt gennem ringen; `vulkan` er implementeret, men ikke målt på en
  NVIDIA-maskine.
* Én pc pr. kamerasession: mens LunaBridge kører, bør telefonappen ikke
  streame samtidig.
