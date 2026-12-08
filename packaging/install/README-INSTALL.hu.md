# LunaBridge — Telepítés Windows PC-re

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [Deutsch](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [**Magyar**](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

A LunaBridge egy **Insta360 Luna Ultra** kamerát normál Windows-kamerává alakít. A PC
Wi-Fi-n keresztül szerzi be az élő képet a kameráról, a GPU-n dekódolja, és **két**
helyen teszi közzé:

| Kamerapálya | Név az alkalmazásokban | rendeltetés |
|---|---|---|
| **Media Foundation** (modern virtuális kamera) | `LunaBridge (Windows Virtual Camera)` | Teams, Kamera alkalmazás, Chrome/Edge, Windows Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, régebbi Win32-alkalmazások |

Mindkettő ugyanazt a képet mutatja. Azt válassza, amelyiket az alkalmazása felkínálja.

---

## 1. Követelmények

* Windows 10 **2004 vagy újabb** (19041 build) vagy Windows 11 — a régebbi buildekben nincs
  virtuális Media Foundation kamera
* 64 bites PC, ~1 GB szabad hely a C: meghajtón
* Rendszergazdai jogok **csak a telepítéshez** (Windows-szolgáltatás + COM-regisztráció)
* A kamera bekapcsolva, a PC a kamera **saját Wi-Fi** hálózatához csatlakoztatva (`Luna Ultra … OSC`)
* Nem szükséges .NET — az alkalmazások saját futtatókörnyezetet hoznak magukkal

> **A Windows figyelmeztet indításkor:** a fájlok nincsenek aláírva (nincs kódaláíró
> tanúsítvány). A SmartScreen „ismeretlen kiadót” jelez — „További információ” →
> „Futtatás mindenképp”. Ez várható.

## 2. Telepítés

1. Csomagolja ki a ZIP-et egy **állandó** mappába, pl. `C:\Temp\LunaBridge-<Version>`
   (a közvetlenül a ZIP-ből való telepítés is működik, de akkor az eltávolítási információ
   az ideiglenes mappára mutat).
2. Kattintson duplán az **`Install.cmd`** fájlra → erősítse meg az UAC-kérést.
3. Várjon, amíg befejeződik (`=== installation succeeded ===`). A napló ide íródik:
   `C:\ProgramData\LunaBridge\install.log`.

Mit tesz a telepítő:

| Lépés | Cél |
|---|---|
| Másolás | `C:\ProgramData\LunaBridge` (`app\` szolgáltatás, `client\` felület, `bin\ffmpeg.exe`, szűrő, MF DLL) |
| Regisztrálás | Media Foundation kamera + DirectShow szűrő, gépszinten a `HKLM\SOFTWARE\Classes\CLSID` alatt |
| Szolgáltatás | Windows-szolgáltatás `LunaBridge`, automatikus indítás, újraindítás összeomlás esetén, napló: `service.log` |
| Parancsikonok | Start menü + asztal → `LunaBridge-Client` |
| Bejegyzés | „Alkalmazások és szolgáltatások”, a Windows beállításaiból eltávolítható |

Nem `192.168.42.1` a kamera IP-je? Akkor egy parancssorban:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

Minden üzenet a Windows megjelenítési nyelvét követi. Kényszerítse a
`-Language de` vagy `-Language en` kapcsolóval. Ugyanez érvényes az ellenőrzésre:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun -Language en
```

### Képminőség (opcionális)

Alapértelmezés szerint a szolgáltatás **720p-t szűrők nélkül** szolgáltat — pontosan azt a képet, amilyen
korábban volt. Ha többre vágyik, ezt már a telepítéskor megadhatja (ez csak a szolgáltatás minőségi kapcsolóit
állítja be):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Kapcsolók: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. A **frissítés e kapcsolók nélkül megtartja a meglévő beállítást.** Későbbi
módosítása bármikor lehetséges a kliensben a **Szolgáltatások és kapcsolat → A szolgáltatás képminősége** útvonalon (ugyanaz a
`Set-LunaBridgeQuality.ps1` szkript, egy UAC-kérés, a szolgáltatás újraindul). Részletek: kézikönyv 18. §.

### Második kamera (opcionális)

Minden kamerához **saját Wi-Fi-adapter** kell — a Windows nem lehet egyszerre az otthoni/irodai hálózatban
és a kamera hálózatában ugyanazon az adapteren. Aki a kamerát a PC egyetlen Wi-Fi-adapterén keresztül
párosítja, elveszíti annak az adapternek az internetkapcsolatát.

1. Csatlakoztassa a második Wi-Fi-adaptert a második kamera hálózatához (`Luna Ultra … OSC`).
2. Futtassa az **`Zweite-Kamera.cmd`** fájlt ebből a mappából (egy UAC-kérés). Bekéri az adapter indexét
   — az Enter a 46-ot veszi. A kliens a **Wi-Fi adapter** sorban mutatja az indexet, vagy futtassa
   a `netsh interface ipv4 show interfaces` parancsot.
3. A 2. kamera **`LunaBridge 2 Virtual Camera`** (DirectShow), illetve `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation) néven jelenik meg. Válassza ki a kamerát a kliens tetején —
   a **Wi-Fi adapter** sor ekkor *annak* a kamerának a hálózatát mutatja (`WLAN 4 (ifIndex 46)`).

A kliensben továbbá: **Súgó** (rövid útmutató az alkalmazásban, valamint a csomag PDF-jei — internet
nélkül is működik, azaz a kamera Wi-Fi-jében is), **Naplók exportálása (ZIP)** támogatási esetekhez (napló,
beállítások, mindkét kamera állapota, adapter-/hálózati adatok, szolgáltatásnaplók), **Frissítések keresése
indításkor** az *Ellenőrzés most* lehetőséggel, és **Eltávolítás** a szolgáltatáshoz és a virtuális kamerához.

## 3. A kamera csatlakoztatása

1. Kapcsolja be a kamerát (az OSC Wi-Fi csak ekkor indul el). Csatlakoztassa a PC-t a
   `Luna Ultra … OSC` Wi-Fi hálózathoz **egyszer manuálisan** — ekkor hozza létre a Windows a profilt, és a
   szolgáltatás később csak egy meglévő profilt tud használni.
2. Indítsa el a **`LunaBridge-Client`** programot (asztali parancsikon). **A szolgáltatás indításkor magától
   csatlakozik a mentett kamera Wi-Fi-hez**, és az eredményt a naplóba írja, pl.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Ha ez nem
   sikerül, a napló figyelmeztetést tartalmaz közérthető utalással, pl.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` vagy
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig` (a szolgáltatás üzenetei németül vannak).
3. Ha a kapcsolat **később megszakad**, nyomja meg a kliensben a **`Wi-Fi csatlakoztatása`** gombot — a Windows Wi-Fi-
   beállításai nélkül. Ehhez továbbra is olyan hálózat kell, amelyet **egyszer manuálisan párosítottak**. Mégsem
   kell semmit megnyomnia: **amíg nem érkezik kép, a szolgáltatás percenként megismétli a csatlakozást**
   (kapcsolja ki a `--wlan-retry-sec 0` beállítással). Így később is bekapcsolhatja a kamerát — a
   szolgáltatás magától megszerzi, és ezt naplózza:
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. A felső sorok az állapotot mutatják: **Szolgáltatás**, **Vezérlőcsatorna**, **Kép** (fps, képkockák),
   **Fejszög**, **Wi-Fi adapter** (`WLAN 4 (ifIndex 46)`) és **Kamera**. Mellettük a
   gombok: **Csatlakozás**, **Szolgáltatás indítása/leállítása**, **Kép újraindítása/leállítása**, a kamerafej csúszkái és
   a **Súgó** (rövid útmutató az alkalmazásban, valamint a csomag PDF-jei).

## 4. A kamera kiválasztása egy alkalmazásban

* **Teams / Kamera alkalmazás / böngésző:** kamera: `LunaBridge (Windows Virtual Camera)`
* **OBS:** „Video Capture Device” forrás → `LunaBridge Virtual Camera`

Alapértelmezések (a DirectShow tulajdonságai párbeszédablakban állíthatók): fényerő 116,
kontraszt 128, telítettség 128. Az értékek a
`C:\ProgramData\LunaBridge\procamp.txt` fájlban élnek, és túlélik az újraindításokat.

Az **OBS**-ben létezik egy „Configure Video” is formátum/sebesség beállítással — a LunaBridge-nél
felesleges: az egyeztetés mindig NV12-t ad a kamera méretében (ezért a formátum- és
sebességlegördülők 0 elemet mutatnak). A kép a beállított módon érkezik.

## 5. Ellenőrzés és diagnosztika

```bat
Diagnose.cmd        :: status report, needs no admin rights, changes nothing
```

A szolgáltatás állapotát, a regisztrációkat, a fájlokat és a szolgáltatásnapló utolsó sorait
mutatja. A teljes tartalomellenőrzéshez, SHA256-tal együtt:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Hasznos helyek, ha valami hibás:

* `C:\ProgramData\LunaBridge\install.log` — mit tett a telepítő
* `C:\ProgramData\LunaBridge\service.log` — állapot, csatlakozási kísérletek, hibák
* Eseménynapló → Windows-naplók → Rendszer → forrás: `Service Control Manager`

**Nem jelenik meg a kamera?** Indítsa újra a szolgáltatást
(`Restart-Service LunaBridge` rendszergazdai parancssorban), és indítsa újra az
alkalmazást. A Teams/Chrome néha kilépés után is zárolva tartja a virtuális kamerát.

## 6. Eltávolítás

`Uninstall.cmd` (rendszergazdai megerősítés) vagy Windows beállítások → Alkalmazások → „LunaBridge”.
Eltávolítja a szolgáltatást, mindkét regisztrációt és a parancsikonokat.

```bat
Uninstall.cmd purge      :: also delete logs and settings
```

A naplók, a `procamp.txt` és a beállítások alapértelmezés szerint megmaradnak — kényelmes, ha csak
újra szeretné telepíteni.

## 7. A verzió ismert korlátai

* Nincs kódaláírás → a telepítőnél SmartScreen-figyelmeztetés, és az alkalmazások ismeretlen
  gyártó alatt sorolják fel a kamerát.
* **Az élő kép és a kamera kijelzőjének egyidejű előnézete** továbbra is nyitott projektcél
  (a kamera Android-alkalmazása mindkettőt tudja); Wi-Fi módban a LunaBridge csak streamel.
* Csak 64 bites Windows; a virtuális kamerához Windows 10 2004+ kell.
* A **képminőség** beolvasása a **szolgáltatás indításakor** történik: a módosítása egy
  szolgáltatás-újraindítást igényel (néhány másodperc kép nélkül). A felskálázási/GPU-számok a
  jelölt folyamatok ffmpeg-mérései, nem a ringen keresztül mérve; a `vulkan` meg van
  valósítva, de egy NVIDIA-gépen nincs megmérve.
* Egy PC kameramunkamenetenként: amíg a LunaBridge fut, a telefonos alkalmazás ne
  streameljen egyidejűleg.
