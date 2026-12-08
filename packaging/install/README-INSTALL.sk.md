# LunaBridge — Inštalácia na počítači s Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [**Slovenčina**](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge premení **Insta360 Luna Ultra** na bežnú kameru Windows. Počítač
odoberá živý obraz z kamery cez Wi-Fi, dekóduje ho na GPU a
publikuje ho na **dvoch** miestach:

| Cesta kamery | Názov v aplikáciách | určené pre |
|---|---|---|
| **Media Foundation** (moderná virtuálna kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, aplikácia Kamera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, staršie aplikácie Win32 |

Obe zobrazujú rovnaký obraz. Vyberte tú, ktorú ponúka vaša aplikácia.

---

## 1. Požiadavky

* Windows 10 **2004 alebo novší** (build 19041) alebo Windows 11 — staršie
  buildy nemajú virtuálnu kameru Media Foundation
* 64-bitový počítač, ~1 GB voľného miesta na C:
* Práva správcu **len na inštaláciu** (služba Windows + registrácia COM)
* Zapnutá kamera, počítač pripojený k **vlastnej Wi-Fi** kamery (`Luna Ultra … OSC`)
* Nie je potrebný .NET — aplikácie si prinášajú vlastný runtime

> **Windows pri spustení varuje:** súbory nie sú podpísané (žiadny
> certifikát na podpisovanie kódu). SmartScreen hlási „neznámy vydavateľ“ — „Ďalšie informácie“ →
> „Napriek tomu spustiť“. To je očakávané.

## 2. Inštalácia

1. Rozbaľte ZIP do **trvalej** zložky, napr. `C:\Temp\LunaBridge-<Version>`
   (inštalácia priamo zo ZIP funguje, ale informácie o odinštalovaní potom
   ukazujú do dočasnej zložky).
2. Dvojkliknite na **`Install.cmd`** → potvrďte výzvu UAC.
3. Počkajte, kým sa dokončí (`=== installation succeeded ===`). Protokol sa zapisuje
   do `C:\ProgramData\LunaBridge\install.log`.

Čo inštalátor robí:

| Krok | Cieľ |
|---|---|
| Kopírovanie | `C:\ProgramData\LunaBridge` (`app\` služba, `client\` UI, `bin\ffmpeg.exe`, filter, MF DLL) |
| Registrácia | Kamera Media Foundation + filter DirectShow, pre celý počítač v `HKLM\SOFTWARE\Classes\CLSID` |
| Služba | Služba Windows `LunaBridge`, automatické spustenie, reštart pri zlyhaní, protokol `service.log` |
| Zástupcovia | Ponuka Štart + plocha → `LunaBridge-Client` |
| Záznam | „Aplikácie a funkcie“, odinštalovateľné z nastavení Windows |

Iná IP kamery ako `192.168.42.1`? Potom v príkazovom riadku:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Všetky správy sa riadia jazykom zobrazenia Windows. Vynúťte ho pomocou
`-Language de` alebo `-Language en`. Rovnako pri kontrole:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Kvalita obrazu (nepovinné)

Štandardne služba poskytuje **720p bez filtrov** — presne obraz, aký ste mali doteraz. Ak
chcete viac, môžete to zadať pri inštalácii (nastaví to len príznaky kvality služby):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Prepínače: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Aktualizácia bez týchto prepínačov zachová existujúce nastavenie.** Zmena je
neskôr kedykoľvek možná v klientovi cez **Služby a pripojenie → Kvalita obrazu služby** (rovnaký
skript `Set-LunaBridgeQuality.ps1`, jedna výzva UAC, služba sa reštartuje). Podrobnosti: manuál §18.

### Druhá kamera (nepovinné)

Každá kamera potrebuje **vlastný adaptér Wi-Fi** — Windows nemôže byť zároveň v domácej/kancelárskej
sieti a v sieti kamery na tom istom adaptéri. Kto spáruje kameru cez
jediný adaptér Wi-Fi počítača, príde pri tomto adaptéri o internet.

1. Pripojte druhý adaptér Wi-Fi k sieti druhej kamery (`Luna Ultra … OSC`).
2. Spustite **`Zweite-Kamera.cmd`** z tejto zložky (jedna výzva UAC). Vyžiada index adaptéra
   — Enter vezme 46. Klient zobrazuje index v riadku **Wi-Fi adaptér**, alebo spustite
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 sa zobrazí ako **`LunaBridge 2 Virtual Camera`** (DirectShow), resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Vyberte kameru v hornej časti klienta —
   riadok **Wi-Fi adaptér** potom zobrazuje sieť *tejto* kamery (`WLAN 4 (ifIndex 46)`).

V klientovi tiež: **Pomocník** (rýchly návod priamo v aplikácii plus PDF z balíčka — funguje
bez internetu, teda aj vo Wi-Fi kamery), **Exportovať logy (ZIP)** pre prípady podpory (protokol,
nastavenia, stav oboch kamier, údaje o adaptéri/sieti, protokoly služby), **Pri spustení kontrolovať aktualizácie**
so *Skontrolovať teraz* a **Odinštalovať** pre službu a virtuálnu kameru.

## 3. Pripojenie kamery

1. Zapnite kameru (jej Wi-Fi OSC sa spustí až vtedy). Pripojte počítač k Wi-Fi
   `Luna Ultra … OSC` **raz manuálne** — vtedy Windows vytvorí profil, a len
   existujúci profil môže služba neskôr použiť.
2. Spustite **`LunaBridge-Client`** (zástupca na ploche). **Služba sa pri spustení sama
   pripojí k uloženej Wi-Fi kamery** a výsledok zapíše do protokolu, napr.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Ak
   zlyhá, protokol obsahuje upozornenie s jednoduchou nápovedou, napr.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` alebo
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (správy služby sú v nemčine).
3. Ak spojenie **neskôr vypadne**, stlačte v klientovi **`Pripojiť Wi-Fi`** — bez nastavení Wi-Fi
   v Windows. Stále to vyžaduje sieť, ktorá bola **raz manuálne spárovaná**. Nič ale
   nemusíte stláčať: **dokým neprichádza obraz, služba opakuje pripojenie každú
   minútu** (vypnete to pomocou `--wlan-retry-sec 0`). Kameru teda môžete zapnúť neskôr —
   služba si ju sama vyzdvihne a zapíše
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Riadky hore zobrazujú stav: **Služba**, **Riadiaci kanál**, **Obraz** (fps, snímky),
   **Uhol hlavy**, **Wi-Fi adaptér** (`WLAN 4 (ifIndex 46)`) a **Kamera**. Vedľa nich
   tlačidlá **Pripojiť**, **Spustiť/Zastaviť službu**, **Reštartovať/Zastaviť obraz**, jazdce hlavy kamery a
   **Pomocník** (rýchly návod priamo v aplikácii plus PDF z tohto balíčka).

## 4. Výber kamery v aplikácii

* **Teams / aplikácia Kamera / prehliadač:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** zdroj „Video Capture Device“ → `LunaBridge Virtual Camera`

Predvolené hodnoty (nastaviteľné v dialógu vlastností DirectShow): jas 116,
kontrast 128, sýtosť 128. Hodnoty sú v
`C:\ProgramData\LunaBridge\procamp.txt` a prežijú reštart.

V **OBS** je tiež „Configure Video“ s formátom/rýchlosťou — pre
LunaBridge zbytočné: vyjednávanie vždy vráti NV12 vo veľkosti kamery (takže rozbaľovacie zoznamy
formátu a rýchlosti zobrazujú 0 položiek). Obraz prichádza tak, ako bol nastavený.

## 5. Kontrola a diagnostika

```bat
Diagnose.cmd        :: zpráva o stave, nevyžaduje práva správcu, nič nemení
```

Zobrazuje stav služby, registrácie, súbory a posledné riadky protokolu služby.
Pre úplnú kontrolu obsahu vrátane SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Užitočné miesta, keď niečo nefunguje:

* `C:\ProgramData\LunaBridge\install.log` — čo robil inštalátor
* `C:\ProgramData\LunaBridge\service.log` — stav, pokusy o pripojenie, chyby
* Prehliadač udalostí → Protokoly Windows → Systém → zdroj `Service Control Manager`

**Kamera sa nezobrazuje?** Reštartujte službu
(`Restart-Service LunaBridge` v príkazovom riadku správcu) a reštartujte
aplikáciu. Teams/Chrome niekedy po ukončení držia virtuálnu kameru zamknutú.

## 6. Odinštalovanie

`Uninstall.cmd` (potvrďte správcu) alebo Nastavenia Windows → Aplikácie → „LunaBridge“.
Odstráni službu, obe registrácie a zástupcov.

```bat
Uninstall.cmd purge      :: zmazať aj protokoly a nastavenia
```

Protokoly, `procamp.txt` a nastavenia štandardne zostávajú — praktické, ak chcete len
znova nainštalovať.

## 7. Známe obmedzenia tejto verzie

* Žiadne podpisovanie kódu → varovanie SmartScreen pri inštalátore a aplikácie uvádzajú
  kameru pod neznámym výrobcom.
* **Súčasné streamovanie a náhľad displeja kamery** je stále otvorený cieľ
  projektu (aplikácia kamery pre Android zvládne oboje); v režime Wi-Fi LunaBridge iba
  streamuje.
* Iba 64-bitový Windows; virtuálna kamera potrebuje Windows 10 2004+.
* **Kvalita obrazu** sa načíta pri **spustení služby**: zmena si vyžiada reštart služby
  (niekoľko sekúnd bez obrazu). Čísla škálovania/GPU sú merania ffmpeg
  kandidátskych ciest, nie merania cez ring; `vulkan` je implementované, ale nemerané na
  stroji NVIDIA.
* Jeden počítač na reláciu kamery: dokým LunaBridge beží, aplikácia v telefóne by
  nemala zároveň streamovať.
