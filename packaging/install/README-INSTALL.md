# LunaBridge — Installation auf einem Windows-PC

[Български](README-INSTALL.bg.md) | [Hrvatski](README-INSTALL.hr.md) | [Čeština](README-INSTALL.cs.md) | [Dansk](README-INSTALL.da.md) | [Nederlands](README-INSTALL.nl.md) | [English](README-INSTALL.en.md) | [Eesti](README-INSTALL.et.md) | [Suomi](README-INSTALL.fi.md) | [Français](README-INSTALL.fr.md) | [**Deutsch**](README-INSTALL.md) | [Ελληνικά](README-INSTALL.el.md) | [Magyar](README-INSTALL.hu.md) | [Gaeilge](README-INSTALL.ga.md) | [Italiano](README-INSTALL.it.md) | [Latviešu](README-INSTALL.lv.md) | [Lietuvių](README-INSTALL.lt.md) | [Malti](README-INSTALL.mt.md) | [Polski](README-INSTALL.pl.md) | [Português](README-INSTALL.pt.md) | [Română](README-INSTALL.ro.md) | [Slovenčina](README-INSTALL.sk.md) | [Slovenščina](README-INSTALL.sl.md) | [Español](README-INSTALL.es.md) | [Svenska](README-INSTALL.sv.md)

LunaBridge macht die **Insta360 Luna Ultra** zu einer normalen Windows-Kamera.
Der PC holt den Livestream über WLAN von der Kamera, dekodiert ihn auf der GPU
und veröffentlicht ihn an **zwei** Stellen:

| Kamerapfad | Name in Programmen | gedacht für |
|---|---|---|
| **Media Foundation** (moderne virtuelle Kamera) | `LunaBridge (Windows virtuelle Kamera)` | Teams, Kamera-App, Chrome/Edge, Windows-Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ältere Win32-Programme |

Beide zeigen dasselbe Bild. Nimm das, was dein Programm anbietet.

---

## 1. Voraussetzungen

* Windows 10 **2004 oder neuer** (Build 19041) bzw. Windows 11 — ältere Builds
  haben keine virtuelle Media-Foundation-Kamera
* 64-Bit-PC, ~1 GB frei auf C:
* Administratorrechte **nur für die Installation** (Windows-Dienst + COM-Registrierung)
* Kamera eingeschaltet, PC im **eigenen WLAN der Kamera** (`Luna Ultra … OSC`)
* Kein .NET nötig — die Anwendungen bringen ihre Laufzeit mit

> **Windows warnt beim Start:** Die Dateien sind nicht signiert (kein
> Code-Signing-Zertifikat). SmartScreen meldet „unbekannter Herausgeber“ —
> „Weitere Informationen“ → „Trotzdem ausführen“. Das ist erwartet.

## 2. Installation

1. ZIP in einen **dauerhaften** Ordner entpacken, z. B. `C:\Temp\LunaBridge-<Version>`
   (aus dem ZIP heraus installieren geht, aber dann liegen die Deinstallations-
   angaben im Temp-Ordner).
2. **`Install.cmd`** doppelklicken → UAC-Abfrage bestätigen.
3. Warten, bis „Fertig“ erscheint. Das Protokoll steht in
   `C:\ProgramData\LunaBridge\install.log`.

Der Installer macht:

| Schritt | Ziel |
|---|---|
| Kopieren | `C:\ProgramData\LunaBridge` (`app\` Dienst, `client\` Oberfläche, `bin\ffmpeg.exe`, Filter, MF-DLL) |
| Registrieren | Media-Foundation-Kamera + DirectShow-Filter, maschinenweit in `HKLM\SOFTWARE\Classes\CLSID` |
| Dienst | Windows-Dienst `LunaBridge`, Autostart, Neustart bei Absturz, Protokoll `service.log` |
| Verknüpfungen | Startmenü + Desktop → `LunaBridge-Client` |
| Eintrag | „Apps & Features“, Deinstallation über die Windows-Einstellungen möglich |

Andere Kamera-IP als `192.168.42.1`? Dann in der Eingabeaufforderung:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Ip 192.168.42.2
```

### Bildqualität (optional)

Der Dienst liefert standardmäßig **720p ohne Filter** — genau das bisherige Bild. Wer mehr will,
kann das schon bei der Installation mitgeben (es werden nur die Qualitäts-Flags des Dienstes
gesetzt):

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080
```

Schalter: `-Upscale off|cpu|cuda|vulkan`, `-UpscaleAlgo lanczos|ewa_lanczos|bicubic|bilinear|spline|nearest`,
`-Hwdec off|cuda`, `-Sharpen off|cas|unsharp`, `-SharpenStrength 0.1…2.0`, `-Denoise off|hqdn3d`,
`-Width` / `-Height`. Ein **Update ohne diese Schalter behält die vorhandene Einstellung.** Später
umstellen geht jederzeit im Client über **Dienste & Verbindung → Bildqualität des Dienstes** (dasselbe Skript
`Set-LunaBridgeQuality.ps1`, eine UAC-Abfrage, Dienst startet dabei neu). Details: Handbuch §18.

### Zweite Kamera (optional)

Jede Kamera braucht ihren **eigenen WLAN-Adapter** — Windows kann auf einem Adapter nicht
gleichzeitig im Heim-/Büro-Netz und im Kamera-Netz sein. Wer den einzigen WLAN-Adapter des PCs
zum Koppeln benutzt, verliert darüber das Internet.

1. Zweiten WLAN-Adapter mit dem WLAN der zweiten Kamera verbinden (`Luna Ultra … OSC`).
2. **`Zweite-Kamera.cmd`** aus diesem Ordner starten (eine UAC-Abfrage). Sie fragt nach dem
   Adapter-Index — Enter nimmt 46. Den Index zeigt der LunaBridge-Client in der Zeile
   **WLAN-Adapter** oder `netsh interface ipv4 show interfaces`.
3. Kamera 2 erscheint als **`LunaBridge 2 Virtual Camera`** (DirectShow) bzw. `LunaBridge 2
   (Windows virtuelle Kamera)` (Media Foundation). Im Client oben die Kamera wählen — die
   Zeile **WLAN-Adapter** zeigt dann das Netz *dieser* Kamera (`WLAN 4 (ifIndex 46)`).

Im Client außerdem: **Hilfe** (Kurzanleitung in der App plus die PDFs aus dem Paket — funktioniert
auch ohne Internet im Kamera-WLAN), **Logs exportieren (ZIP)** für Supportfälle (Protokoll,
Einstellungen, Status beider Kameras, Adapter-/Netzangaben, Dienst-Logs),
**Beim Start nach Updates suchen** mit *Jetzt prüfen* und **Deinstallieren** für Dienst und
virtuelle Kamera.

## 3. Kamera verbinden

1. Kamera einschalten (das OSC-WLAN sendet erst dann). Am PC **einmal von Hand** mit dem WLAN
   `Luna Ultra … OSC` verbinden — Windows legt dabei das Profil an, und nur ein vorhandenes Profil
   kann der Dienst später selbst nutzen.
2. **`LunaBridge-Client`** starten (Desktop-Verknüpfung). Der Dienst **verbindet das gespeicherte
   Kamera-WLAN beim Start selbst** und schreibt das Ergebnis ins Protokoll, z. B.
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (0.8 s, Profil 'Luna Ultra …OSC').` Klappt es
   nicht, steht dort eine Warnung mit Klartext-Hinweis, z. B.
   `[wlan ] WARNUNG: kein gespeichertes Windows-Profil '…'` oder
   `mehrere Kamera-WLANs gespeichert (…) - nicht eindeutig`.
3. **Reißen** die Verbindung später ab, im Client **`WLAN verbinden`** drücken — ohne die
   Windows-WLAN-Einstellungen. Das setzt weiterhin ein **einmal manuell gekoppeltes** Netz voraus.
   Ohne Drücken ist das nicht nötig: **solange kein Bild ankommt, versucht der Dienst den Join jede
   Minute erneut** (abschaltbar mit `--wlan-retry-sec 0`). Du kannst die Kamera also später
   einschalten — der Dienst holt sie sich selbst und schreibt
   `[wlan ] 'Luna Ultra …OSC' auf 'WLAN 4' verbunden (…, Profil '…').`
4. Die Zeilen oben zeigen den Zustand: **Dienst**, **Steuerkanal**, **Bild** (Bilder/s, Frames),
   **Kopfwinkel**, **WLAN-Karte** (`WLAN 4 (ifIndex 46)`) und **Kamera**. Daneben die Knöpfe
   **Verbinden**, **Dienst starten/stoppen**, **Bild neu starten/stoppen**, die Kamera-Kopf-Regler
   und **Hilfe** (Kurzanleitung in der App, dazu die PDFs aus diesem Paket).

## 4. Kamera im Programm auswählen

* **Teams / Kamera-App / Browser:** Kamera `LunaBridge (Windows virtuelle Kamera)`
* **OBS:** Quelle „Videoaufnahmegerät“ → `LunaBridge Virtual Camera`

Standardwerte (können im DirectShow-Eigenschaftendialog justiert werden):
Helligkeit 116, Kontrast 128, Sättigung 128. Die Werte liegen in
`C:\ProgramData\LunaBridge\procamp.txt` und überleben Neustarts.

Bei **OBS** gibt es zusätzlich „Video konfigurieren“ mit Format/Rate — für
LunaBridge unnötig: die Aushandlung liefert immer NV12 in Kameragröße
(Format- und Rate-Regler zeigen deshalb 0 Einträge). Das Bild kommt so, wie es
konfiguriert ist.

## 5. Prüfen und Diagnose

```bat
Diagnose.cmd        :: Zustandsbericht, braucht keine Adminrechte, aendert nichts
```

Zeigt Dienststatus, Registrierungen, Dateien und die letzten Zeilen des
Dienstprotokolls. Für die volle Payload-Prüfung inkl. SHA256:

```bat
powershell -ExecutionPolicy Bypass -File Install-LunaBridge.ps1 -DryRun
```

Nützliche Orte bei Problemen:

* `C:\ProgramData\LunaBridge\install.log` — was der Installer getan hat
* `C:\ProgramData\LunaBridge\service.log` — Zustand, Verbindungsversuche, Fehler
* Ereignisanzeige → Windows-Protokolle → System → Quelle `Service Control Manager`

**Kamera taucht nicht auf?** Dienst neu starten
(`Restart-Service LunaBridge` in einer Admin-Eingabeaufforderung) und das
Programm neu starten. Teams/Chrome halten die virtuelle Kamera beim Beenden
manchmal noch fest.

## 6. Deinstallieren

`Uninstall.cmd` (Admin bestätigen) oder Windows-Einstellungen → Apps →
„LunaBridge“. Entfernt Dienst, beide Registrierungen und die Verknüpfungen.

```bat
Uninstall.cmd purge      :: zusaetzlich Logs und Einstellungen loeschen
```

Logs, `procamp.txt` und Einstellungen bleiben standardmäßig liegen — praktisch,
wenn man nur neu installieren will.

## 7. Bekannte Grenzen dieser Version

* Kein Code-Signing → SmartScreen-Warnung beim Installer, Kamera wird in
  Programmen als Hersteller unbekannt geführt.
* **Stream und Vorschau am Kamera-Display gleichzeitig** ist noch offenes
  Projektziel (die Android-App der Kamera kann beides); im WLAN-Betrieb streamt
  LunaBridge nur.
* Nur 64-Bit-Windows; die virtuelle Kamera braucht Windows 10 2004+.
* Die **Bildqualität** wird beim **Dienststart** gelesen: Umstellen kostet einen Dienst-Neustart
  (einige Sekunden kein Bild). Die Zahlen zu Hochskalierung und GPU-Dekodierung sind
  ffmpeg-Messungen der Pfade, nicht durch den Ring gemessen; `vulkan` ist implementiert, aber auf
  einer NVIDIA-Box nicht gemessen.
* Ein PC pro Kamera-Session: während LunaBridge läuft, sollte die Handy-App
  nicht gleichzeitig streamen.
