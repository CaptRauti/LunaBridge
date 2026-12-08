# LunaBridge — Instalace na počítači s Windows

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [**Čeština**](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge promění **Insta360 Luna Ultra** v běžnou kameru Windows. Počítač
odebírá živý obraz z kamery přes Wi-Fi, dekóduje jej na GPU a
publikuje jej na **dvou** místech:

| Cesta kamery | Název v aplikacích | určeno pro |
|---|---|---|
| **Media Foundation** (moderní virtuální kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, aplikace Kamera, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, starší aplikace Win32 |

Obě zobrazují stejný obraz. Zvolte tu, kterou vaše aplikace nabízí.

---

## 1. Požadavky

* Windows 10 **2004 nebo novější** (build 19041) nebo Windows 11 — starší
  buildy nemají virtuální kameru Media Foundation
* 64bitový počítač, ~1 GB volného místa na C:
* Práva správce **pouze pro instalaci** (služba Windows + registrace COM)
* Zapnutá kamera, počítač připojený k **vlastnímu Wi-Fi** kamery (`Luna Ultra … OSC`)
* Není potřeba .NET — aplikace si přinášejí vlastní runtime

> **Windows při spuštění varuje:** soubory nejsou podepsané (žádný
> certifikát pro podepisování kódu). SmartScreen hlásí „neznámý vydavatel“ — „Další informace“ →
> „Přesto spustit“. To je očekávané.

## 2. Instalace

1. Rozbalte ZIP do **trvalé** složky, např. `C:\Temp\LunaBridge-<Version>`
   (instalace přímo ze ZIPu funguje, ale informace o odinstalaci pak
   ukazuje do dočasné složky).
2. Dvakrát klikněte na **`Install.cmd`** → potvrďte dotaz UAC.
3. Počkejte, dokud nedokončí (`=== installation succeeded ===`). Protokol se zapisuje
   do `C:\ProgramData\LunaBridge\install.log`.

Co instalátor dělá:

| Krok | Cíl |
|---|---|
| Kopírování | `C:\ProgramData\LunaBridge` (`app\` služba, `client\` UI, `bin\ffmpeg.exe`, filtr, DLL MF) |
| Registrace | Kamera Media Foundation + filtr DirectShow, pro celý počítač v `HKLM\SOFTWARE\Classes\CLSID` |
| Služba | Služba Windows `LunaBridge`, automatické spuštění, restart při selhání, protokol `service.log` |
| Zástupci | Nabídka Start + plocha → `LunaBridge-Client` |
| Záznam | „Aplikace a funkce“, odinstalovatelné z nastavení Windows |

Jiná IP kamery než `192.168.42.1`? Pak v příkazovém řádku:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Všechny zprávy se řídí jazykem zobrazení Windows. Vynuťte jej pomocí
`-Language de` nebo `-Language en`. Stejně tak u kontroly:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Kvalita obrazu (nepovinné)

Standardně služba poskytuje **720p bez filtrů** — přesně obraz, jaký jste měli dosud. Pokud
chcete více, můžete to předat při instalaci (nastavuje to pouze příznaky kvality služby):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Přepínače: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. **Aktualizace bez těchto přepínačů zachová stávající nastavení.** Změna je
později kdykoli možná v klientu přes **Služby a připojení → Kvalita obrazu služby** (stejný
skript `Set-LunaBridgeQuality.ps1`, jeden dotaz UAC, služba se restartuje). Podrobnosti: manuál §18.

### Druhá kamera (nepovinné)

Každá kamera potřebuje **vlastní adaptér Wi-Fi** — Windows nemůže být zároveň v domácí/kancelářské
síti a v síti kamery na stejném adaptéru. Kdo spáruje kameru přes
jediný adaptér Wi-Fi počítače, přijde u tohoto adaptéru o internet.

1. Připojte druhý adaptér Wi-Fi k síti druhé kamery (`Luna Ultra … OSC`).
2. Spusťte **`Zweite-Kamera.cmd`** z této složky (jeden dotaz UAC). Vyžádá index adaptéru
   — Enter vezme 46. Klient zobrazuje index v řádku **Adaptér Wi-Fi**, nebo spusťte
   `netsh interface ipv4 show interfaces`.
3. Kamera 2 se objeví jako **`LunaBridge 2 Virtual Camera`** (DirectShow), resp. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Zvolte kameru v horní části klientu —
   řádek **Adaptér Wi-Fi** pak zobrazuje síť *této* kamery (`WLAN 4 (ifIndex 46)`).

V klientu také: **Nápověda** (stručný průvodce přímo v aplikaci plus PDF z balíčku — funguje
bez internetu, tedy i ve Wi-Fi kamery), **Exportovat protokoly (ZIP)** pro případy podpory (protokol,
nastavení, stav obou kamer, údaje o adaptéru/síti, protokoly služby), **Při spuštění hledat aktualizace**
s *Zkontrolovat nyní* a **Odinstalovat** pro službu a virtuální kameru.

## 3. Připojení kamery

1. Zapněte kameru (její Wi-Fi OSC se spustí teprve tehdy). Připojte počítač k Wi-Fi
   `Luna Ultra … OSC` **jednou ručně** — tehdy Windows vytvoří profil, a teprve
   existující profil může služba později použít.
2. Spusťte **`LunaBridge-Client`** (zástupce na ploše). **Služba se při spuštění sama
   připojí k uloženému Wi-Fi kamery** a výsledek zapíše do protokolu, např.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Pokud
   selže, protokol obsahuje upozornění s jednoduchou nápovědou, např.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` nebo
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (zprávy služby jsou v němčině).
3. Pokud spojení **později vypadne**, stiskněte v klientu **`Připojit Wi-Fi`** — bez nastavení Wi-Fi
   v Windows. Stále to vyžaduje síť, která byla **jednou ručně spárována**. Nic ale
   stisknout nemusíte: **dokud nedorazí obraz, služba opakuje připojení každou
   minutu** (vypněte to pomocí `--wlan-retry-sec 0`). Kameru tedy můžete zapnout později —
   služba si ji sama vyzvedne a zapíše
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Řádky nahoře zobrazují stav: **Služba**, **Řídicí kanál**, **Obraz** (fps, snímky),
   **Úhel hlavy**, **Adaptér Wi-Fi** (`WLAN 4 (ifIndex 46)`) a **Kamera**. Vedle nich
   tlačítka **Připojit**, **Spustit/Zastavit službu**, **Restartovat/Zastavit obraz**, jezdce hlavy kamery a
   **Nápověda** (stručný průvodce přímo v aplikaci plus PDF z tohoto balíčku).

## 4. Výběr kamery v aplikaci

* **Teams / aplikace Kamera / prohlížeč:** kamera `LunaBridge (Windows Virtual Camera)`
* **OBS:** zdroj „Video Capture Device“ → `LunaBridge Virtual Camera`

Výchozí hodnoty (nastavitelné v dialogu vlastností DirectShow): jas 116,
kontrast 128, sytost 128. Hodnoty jsou v
`C:\ProgramData\LunaBridge\procamp.txt` a přežijí restart.

V **OBS** je také „Configure Video“ s formátem/rychlostí — pro
LunaBridge zbytečné: vyjednávání vždy vrací NV12 ve velikosti kamery (takže rozevírací seznamy
formátu a rychlosti zobrazují 0 položek). Obraz dorazí tak, jak byl nastaven.

## 5. Kontrola a diagnostika

```bat
Diagnose.cmd        :: zpráva o stavu, nevyžaduje práva správce, nic nemění
```

Zobrazuje stav služby, registrace, soubory a poslední řádky protokolu služby.
Pro úplnou kontrolu obsahu včetně SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Užitečná místa, když něco nefunguje:

* `C:\ProgramData\LunaBridge\install.log` — co dělal instalátor
* `C:\ProgramData\LunaBridge\service.log` — stav, pokusy o připojení, chyby
* Prohlížeč událostí → Protokoly Windows → Systém → zdroj `Service Control Manager`

**Kamera se nezobrazuje?** Restartujte službu
(`Restart-Service LunaBridge` v příkazovém řádku správce) a restartujte
aplikaci. Teams/Chrome někdy po ukončení drží virtuální kameru zamčenou.

## 6. Odinstalace

`Uninstall.cmd` (potvrďte správce) nebo Nastavení Windows → Aplikace → „LunaBridge“.
Odebere službu, obě registrace a zástupce.

```bat
Uninstall.cmd purge      :: smazat také protokoly a nastavení
```

Protokoly, `procamp.txt` a nastavení standardně zůstávají — praktické, pokud chcete jen
znovu nainstalovat.

## 7. Známá omezení této verze

* Žádné podepisování kódu → varování SmartScreen u instalátoru a aplikace uvádějí
  kameru pod neznámým výrobcem.
* **Současné streamování a náhled displeje kamery** je stále otevřený cíl
  projektu (aplikace kamery pro Android umí obojí); v režimu Wi-Fi LunaBridge pouze
  streamuje.
* Pouze 64bitový Windows; virtuální kamera vyžaduje Windows 10 2004+.
* **Kvalita obrazu** se načítá při **spuštění služby**: její změna stojí restart služby
  (několik sekund bez obrazu). Čísla škálování/GPU jsou měření ffmpeg
  kandidátních cest, nikoli měření přes ring; `vulkan` je implementováno, ale nezměřeno na
  stroji NVIDIA.
* Jeden počítač na relaci kamery: dokud LunaBridge běží, aplikace v telefonu by
  neměla zároveň streamovat.
