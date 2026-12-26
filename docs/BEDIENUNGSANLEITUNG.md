# LunaBridge — Bedienungsanleitung

**Director 2.0.0 — das nächste Bild vorbereiten.** Öffnen Sie Director und wählen Sie A, B, Split oder PiP. Ziehen Sie in Preview den grünen Rahmen mit der Maus oder nutzen Sie die Eckpfeile. Der Rahmen erscheint nicht in Program. Im aktiven Director-Fenster schneidet C sofort, F blendet eine halbe Sekunde und G eine Sekunde lang über.

Ist nur eine Kamera live, zeigt Program bei Auto ON diese Kamera im Vollbild. Preview behält das gewählte Layout. Bei Auto OFF können schwarze Flächen auf Sendung gehen. Aktivieren Sie NDI LAN nur in vertrauenswürdigen Netzen. Der Mixer sendet Video ohne Ton und benötigt die NDI-Laufzeitumgebung.

[Български](USER-MANUAL.bg.md) | [Hrvatski](USER-MANUAL.hr.md) | [Čeština](USER-MANUAL.cs.md) | [Dansk](USER-MANUAL.da.md) | [Nederlands](USER-MANUAL.nl.md) | [English](USER-MANUAL.md) | [Eesti](USER-MANUAL.et.md) | [Suomi](USER-MANUAL.fi.md) | [Français](USER-MANUAL.fr.md) | [**Deutsch**](BEDIENUNGSANLEITUNG.md) | [Ελληνικά](USER-MANUAL.el.md) | [Magyar](USER-MANUAL.hu.md) | [Gaeilge](USER-MANUAL.ga.md) | [Italiano](USER-MANUAL.it.md) | [Latviešu](USER-MANUAL.lv.md) | [Lietuvių](USER-MANUAL.lt.md) | [Malti](USER-MANUAL.mt.md) | [Polski](USER-MANUAL.pl.md) | [Português](USER-MANUAL.pt.md) | [Română](USER-MANUAL.ro.md) | [Slovenčina](USER-MANUAL.sk.md) | [Slovenščina](USER-MANUAL.sl.md) | [Español](USER-MANUAL.es.md) | [Svenska](USER-MANUAL.sv.md)

**Studio 1.3.0 — einen Look vor der Übertragung testen.** Wählen Sie die Kamera und öffnen Sie die Studiofarben. Wählen Sie Studio Natural, Warm Portrait, Product Pop, Teal Amber, Soft Light oder Noir oder laden Sie eine .cube-Datei. Beginnen Sie mit 50 % LUT-Stärke und vergleichen Sie mit dem Original. Bei 0 % entfällt nur die LUT. Helligkeit, Kontrast und Sättigung wirken weiterhin.

Schalten Sie den Originalvergleich aus und wählen Sie „Auf virtuelle Kamera und NDI anwenden“. Bleibt die Schaltfläche grau, wählen Sie eine sichtbare Änderung und prüfen Sie die Verbindung zum aktualisierten Dienst. „Ausgabe ausschalten und bearbeiten“ stellt das Original für beide Ausgänge wieder her. Beim Schließen speichert die App die Vorschau pro Kamera. Nach einem Dienstneustart ist die Farbkorrektur der Ausgabe aus. Histogramm, Zebra, Drittelraster, Fokus-Peaking und Fokuslupe erscheinen nur in der Vorschau.

Diese Anleitung beschreibt den **kompletten Weg von der Installation bis zum laufenden Bild**:
Kamera koppeln, WLAN verbinden, Bild an OBS/Teams geben, Kopf steuern, zweite Kamera,
Auto-Update, Fehlersuche und Deinstallation. Sie gilt für LunaBridge **1.1.5** und neuer.

* Kurzfassung zum Ausdrucken/Weitergeben: `Bedienungsanleitung.pdf` (liegt im ZIP neben dieser Datei)
* Installation in Kurzform: [`packaging/install/README-INSTALL.md`](../packaging/install/README-INSTALL.md)
* Technischer Aufbau und Stand der Phasen: [`README.md`](../README.md)

---

## 1. Was LunaBridge ist

Die **Insta360 Luna Ultra** überträgt ihr Live-Bild als HEVC-Stream über ihr **eigenes WLAN**
(`192.168.42.1`, TCP `6666`). LunaBridge holt diesen Stream über einen **zweiten WLAN-Adapter**
am PC, dekodiert ihn auf der GPU und veröffentlicht ihn als **virtuelle Kamera**.

| Kamerapfad | Name in Programmen | gedacht für |
|---|---|---|
| **Media Foundation** | `LunaBridge (Windows virtuelle Kamera)` | Teams, Kamera-App (Windows 11), Chrome/Edge, Windows-Studio |
| **DirectShow** | `LunaBridge Virtual Camera` | OBS, VLC, ffmpeg, ältere Win32-Programme |

Beide Wege zeigen dasselbe Bild. Wähle im jeweiligen Programm das Gerät, das dort angeboten wird.

Beteiligt sind zwei Programme:

* **Windows-Dienst** (`lunabridge-service.exe`) — hält die Kameraverbindung dauerhaft. Läuft ohne
  angemeldeten Benutzer, startet automatisch beim Booten.
* **Steuer-GUI** (`LunaBridge.Client`) — Status, Kopplung, Kopf-Regler, Logs, Updates. Das Fenster
  darf jederzeit geschlossen werden — **das Bild bleibt**, weil der Dienst weiterläuft.

---

## 2. Voraussetzungen

| | |
|---|---|
| Betriebssystem | Windows 10 **2004 oder neuer** (Build 19041) oder Windows 11, 64-Bit |
| Platz | ~1 GB frei auf `C:` (Programm, ffmpeg, Laufzeit) |
| Rechte | **Administrator nur für die Installation** (Dienst + virtuelle Kamera) |
| WLAN | **zwei** WLAN-Adapter — siehe Hinweis unten |
| .NET | **nicht nötig** — die Anwendungen bringen ihre Laufzeit mit |

> **Wichtig: ein WLAN-Adapter pro Kamera.** LunaBridge bindet sich an **einen** Adapter
> (`--if-guid`, mit `--if-index` als Rückfall) und hält dessen Verbindung zum Kamera-AP dauerhaft.
> Nimm dafür einen **zweiten** Adapter (USB-WLAN-Stick) und überlasse ihn der Kamera allein.
> Koppelst du die Kamera über den einzigen WLAN-Adapter des PCs, verliert dieser Adapter sein
> Internet — Windows kann nicht gleichzeitig im Haus-/Firmennetz und im Kameranetz sein.
>
> **Die Bindung ist an die Interface-GUID des Adapters gekoppelt, nicht an seine Nummer.** Die
> Nummer (`--if-index`) vergibt Windows bei jedem Start neu — nach einem Reboot, einer
> Treiberneuinstallation oder einem Umstecken des USB-Sticks kann derselbe Adapter plötzlich eine
> andere haben, und der Dienst findet ihn dann nicht mehr („kein Adapter mit ifIndex …“, Bild
> bleibt schwarz). Die GUID bleibt gleich. Der Installer schreibt deshalb beides in den Dienst;
> eine ältere Installation, die nur `--if-index` kennt, stellt er beim nächsten Lauf selbst um.

---

## 3. Installation

1. `LunaBridge-<Version>-win-x64.zip` von der
   [Release-Seite](https://github.com/CaptRauti/LunaBridge/releases/latest) laden.
2. ZIP in einen **dauerhaften** Ordner entpacken, z. B. `C:\Tools\LunaBridge-1.1.5`
   (nicht in `Temp` — sonst zeigt die Deinstallations-Info dorthin).
3. **`Install.cmd`** doppelklicken und die **UAC-Abfrage** bestätigen.

Der Installer prüft zuerst das Paket (SHA256), kopiert die Dateien nach `C:\ProgramData\LunaBridge`
(Unterordner `app`, `client`, `bin`; dort liegen auch Einstellungen und Logs), registriert den
Windows-Dienst und die virtuelle Kamera und legt Startmenü- und Desktop-Verknüpfung an.
Ein Eintrag in **Apps & Features** entsteht ebenfalls. Einen zweiten Ort gibt es nicht: das
Programm läuft vollständig aus `C:\ProgramData\LunaBridge`, auch die Verknüpfungen zeigen dorthin.

> **SmartScreen.** Die Dateien sind nicht signiert (kein Code-Signing-Zertifikat). Windows meldet
> beim ersten Start „unbekannter Herausgeber“ → **Weitere Informationen → Trotzdem ausführen**.
> Das ist erwartet.

Der Installer ist mehrsprachig (deutsch/englisch, je nach Windows-Anzeigesprache) und
wiederholbar: **über das ZIP erneut installieren ist der Update-Weg** (siehe §12).

---

## 4. Erste Inbetriebnahme

Reihenfolge: **Adapter → Kopplung → Verbinden → Bild**. Das Bild erscheint automatisch, sobald
die Verbindung steht.

### 4.1 WLAN-Karte für die Kamera wählen

1. Kamera einschalten (Akku, nicht im Lade-Only-Modus).
2. **LunaBridge Client** starten (Startmenü) → **Einstellungen…**
3. Im Block **„WLAN-Karte für die Kamera-Verbindung“** den **zweiten** Adapter auswählen.
   „Nur WLAN-Adapter anzeigen“ blendet LAN/Bluetooth aus, „Neu laden“ liest die Liste erneut ein.
4. **Speichern**. Im Hauptfenster zeigt die Zeile **WLAN-Karte** jetzt den gewählten Adapter
   samt `ifIndex` — das ist die Zuordnung „diese Kamera hängt an diesem Adapter“.

Im selben Fenster unten stellt **Sprache** die Oberfläche um (Deutsch/English); die Änderung wirkt
nach dem erneuten Öffnen des Fensters.

Ohne gewählte WLAN-Karte wird nichts verbunden: die Statuszeile bleibt auf
„(keine WLAN-Karte gewaehlt — Einstellungen oeffnen)“.

### 4.2 Kamera koppeln (Bluetooth LE)

In den **Einstellungen**, Block **„Kamera & Kopplung (Bluetooth LE)“**:

| Feld/Knopf | Bedeutung |
|---|---|
| **BLE-Name** | optional. Die Kamera meldet nur das Ende ihrer Seriennummer, z. B. `9SVKRS`. Leer lassen = stärkstes Gerät mit Dienst `BE80` wird genommen und über die Geräteinfo geprüft. |
| **Kamera-SSID** | Name des Kamera-WLANs, z. B. `Luna Ultra 9SVKRS.OSC`. Wird beim Koppeln gesetzt. |
| **Kopplung starten** | sucht die Kamera per BLE, liest **SSID und WLAN-Passwort** aus und speichert beides. |
| **Abbrechen** | bricht einen laufenden Kopplungsversuch ab. |
| **Simulation (ohne Kamera)** | Testlauf ohne Funk — nur für die Fehlersuche. |

**Die Kamera fragt die Freigabe am eigenen Display ab — dort bestätigen.** Danach steht im
Kopplungs-Protokoll z. B. `Gekoppelt: … · S/N … · WLAN „Luna Ultra …OSC“ (Passwort gelesen, 12 Zeichen)`.
Das Passwort landet in den Einstellungen und wird **nicht** protokolliert.

### 4.3 Verbinden

1. Im Hauptfenster **Verbinden** (passiert beim Start automatisch).
2. Ist das Kamera-WLAN noch nicht verbunden, **verbindet der Dienst es beim Start selbst**
   (siehe §7) — oder du drückst **WLAN verbinden**.
3. **Steuerkanal: verbunden (Pipe '…')** und **Bild: läuft … fps** bestätigen den Betrieb.
4. In OBS/Teams/Chrome die virtuelle Kamera auswählen (§1) — das Bild ist da.

---

## 5. Das Hauptfenster

Das Fenster lässt sich in **drei Anordnungen** bedienen: **Assistent**, **Cockpit** und **Studio**.
Umgeschaltet wird über die Auswahl **Oberfläche** (Tooltip „Anordnung der Oberfläche wechseln —
alle drei zeigen dieselben Funktionen"). Alle drei zeigen **dieselben Funktionen**, nur anders
geordnet — die Wahl wird gemerkt. Dazu kommt die **Farbwelt**: ein Knopf mit dem Tooltip
„Farbwelt umschalten (aktuell: …)" stellt zwischen **Wie Windows**, **Hell** und **Dunkel** um.
Die drei Layouts, die Farbwelt und das Zurücksetzen im Einzelnen beschreibt Kapitel 25.

### Die drei Layouts

* **Assistent** — die drei häufigsten Griffe stehen groß vorn: **Aufnahme starten**,
  **Letzte Sekunden sichern** und **Kopf ausrichten**. Alles Weitere — Kopf, Presets, Bildweg,
  Verbindung, Diagnose, Protokoll — steckt im aufklappbaren Bereich
  **„Mehr — Kopf, Presets, Bildweg, Verbindung, Diagnose"**. Eine Begrüßungszeile meldet den
  Kamerazustand.
* **Cockpit** — die volle Übersicht mit den Reitern **Kamera**, **Bild**, **Diagnose** und
  **Protokoll**.
* **Studio** — Regler links, große Vorschau rechts.

### Der Assistent im Einzelnen

| Großer Knopf | Untertitel | Wirkung |
|---|---|---|
| **Aufnahme starten** | auf die Karte der Kamera | startet die Aufnahme **in der Kamera**; läuft sie schon, steht dort **Aufnahme beenden** mit dem Untertitel „läuft — hier beenden" |
| **Letzte Sekunden sichern** | Instant-Replay vom laufenden Bild | schreibt die letzten Sekunden als Clip auf die Festplatte (§24) |
| **Kopf ausrichten** | zentrieren, wecken oder Preset anfahren | führt zu den Kopf-Funktionen (Zentrieren, Wecken, Preset anfahren) |

Die **Begrüßungszeile** je Kamerazustand:

| Zeile | Zustand |
|---|---|
| `Kamera wird geprüft …` | der Client liest gerade den Status |
| `Kamera {0} ist startklar — Bild läuft mit {1}.` | verbunden, Bild läuft (`{0}` = Kamera, `{1}` = z. B. Bildrate) |
| `Kamera {0} ist verbunden — das Bild steht noch aus.` | Steuerkanal steht, Bild fehlt noch |
| `Kamera {0} ist nicht verbunden — „WLAN verbinden" liegt unter „Mehr".` | keine Verbindung |

Unter der Begrüßung steht der Hinweis „Nur die drei häufigsten Griffe stehen vorn …", darunter der
aufklappbare Bereich **„Mehr"**.

### Status

Die Statuszeilen sitzen im **Cockpit** unter dem Reiter **Kamera**.

| Zeile | Bedeutung |
|---|---|
| **Dienst** | Zustand des Windows-Dienstes: `Windows-Dienst läuft` / `Windows-Dienst gestoppt` / `Windows-Dienst startet …` / `Windows-Dienst stoppt …` / `kein Windows-Dienst (Entwicklungsbuild)` |
| **Steuerkanal** | Verbindung dieses Fensters zum Dienst: `verbunden (Pipe '…')` oder `nicht verbunden — Dienst starten, dann „Verbinden“` |
| **Bild** | Ringgröße, Bildrate und geschriebene Frames des aktiven Kamerapfads (`Ring 3×720 · @ 30 fps · 1234 Frames geschrieben`) |
| **Kopfwinkel** | zuletzt gelesene Stellung (`roll 0,0° · pitch 0,0° · yaw 0,0°`); vor dem ersten „Winkel lesen“ steht dort `(nicht im Status — mit „Winkel lesen“ abfragen)` |
| **WLAN-Karte** | der gebundene Adapter + `ifIndex` — das unterscheidet zwei Kameras; ohne Auswahl `(keine WLAN-Karte gewaehlt — Einstellungen oeffnen)` |
| **Kamera** | gekoppelte Kamera (Name/Seriennummer) oder `(nicht gekoppelt)` |
| **NDI** | Zustand der NDI-Ausgabe: `active (1 receiver)` / `active (waiting for receivers)` / `off` / `runtime not found` / `unbekannt`. Fehlt die Runtime, öffnet ein Knopf **NDI-Runtime herunterladen** neben der Zeile die offizielle Seite (ndi.video). Details: §17. |
| **Hardware** | was die **Kamera selbst** meldet: `Akku 99 % · SD frei 100 GB von 128 GB · aufnehmbar 1:30 · Kamera 38 °C`. Gezeigt wird nur Gemeldetes — hat die Kamera noch nichts geschickt, steht dort `noch keine Meldung der Kamera` statt einer 0. Die Zeile wird **orange** bei Akku unter 15 %, fast voller Karte oder hoher Sensortemperatur (Aufnahme ist rot, Hinweis orange — nicht verwechseln). Dieselben Werte stehen in `GET /api/status`, wenn der lokale Steuer-Endpoint an ist. Details: §18a. |
| **Bildqualität** | was der Dienst **wirklich** rechnet: `off` oder z. B. `upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`. Die Flags stehen in der Dienst-Registrierung, nur der Dienst kennt sie — die App spiegelt sie hier nur. Kennt ein älterer Dienst das Feld nicht, steht dort `unbekannt (älterer Dienst)` statt einer geratenen Zeile. Details: §18. |

### Bild

Diese Griffe sitzen im **Cockpit** im Reiter **Bild** (im Bereich **Bildeinstellungen**).

* **Display zurückgeben** — gibt das Display der Kamera zurück; das Live-Bild pausiert dabei.
* **Bild wieder holen** — holt das Live-Bild nach einer Display-Freigabe zurück.
* Hinweis im Fenster: Kamera-Display und Live-Bild schließen sich in der aktuellen
  LunaBridge-Fassung gegenseitig aus. Ob beides **gleichzeitig** möglich ist, ist ein
  **offener Prüfpunkt** dieser Projektphase (die Android-App der Kamera kann beides zugleich;
  für LunaBridge ist es noch nicht gemessen). Details: §9.

### Aufnahme & Tracking

Aufnahme und Deep Tracking stehen im **Cockpit** im Bereich **Kamera & Aufnahme**; im
**Assistenten** liegt die Aufnahme vorn unter den großen Knöpfen, das Deep Tracking unter „Mehr".

| Element | Wirkung |
|---|---|
| **Aufnahme starten** / **Aufnahme stoppen** | Aufnahme **in der Kamera** mit deren Aufnahmewerten — das Live-Bild läuft weiter. Die Zeile **Aufnahme:** zeigt `bereit`, `Aufnahme läuft: <Name>, <n> s` (Lampe rot) und nach dem Stopp `Aufnahme gespeichert: <Pfad>` — dieser Pfad liegt **auf der Kamera**, nicht auf dem PC. |
| **Deep Tracking starten** / **Deep Tracking stoppen** | wie ein Tastendruck am Joystick der Kamera: sie sucht das Motiv selbst und hält es. Die Zeile **Deep Tracking:** zeigt `aus` oder `aktiv <Werte>`. |

### Live-Vorschau in der App

Die Vorschau steht im **Cockpit** im Reiter **Bild**.

* **Vorschau zeigen** blendet das Kamerabild **im Fenster** ein (dieselbe Bildfolge wie in OBS, aber
  ohne Übertragung nach außen). Die Vorschau liest denselben Bildspeicher wie die virtuelle Kamera,
  deshalb laufen Stream, Vorschau und Aufnahme gleichzeitig; das Tracking-Rechteck wird rot
  darübergezeichnet. Ohne Bild steht dort `noch kein Bildspeicher vom Dienst`.

Aufnahme, Deep Tracking und Vorschau im Detail: §10.

### Dienst, Verbindung, Diagnose

Diese Knöpfe und Felder sitzen im **Cockpit** und im **Studio** in der aufklappbaren Gruppe
**„Dienste & Verbindung — Dienst, Verbindung, Bildqualität, Geometrie"** unterhalb der Reiter; im
**Assistenten** liegen sie unter „Mehr". Der Reiter **Diagnose** zeigt daneben den Zustand von Bild
und Stream.

| Knopf/Feld | Wirkung |
|---|---|
| **Kamera-IP** | Standard `192.168.42.1` — nur ändern, wenn die Kamera anders antwortet. |
| **Verbinden** | verbindet das Fenster mit dem laufenden Dienst (passiert beim Start automatisch). |
| **WLAN verbinden** | bringt den Adapter dieser Kamera auf das Kamera-WLAN, ohne die Windows-WLAN-Einstellungen zu öffnen (nutzt das gespeicherte Windows-Profil). Der Dienst versucht das schon beim Start — der Knopf ist für den Fall, dass die Verbindung später abreißt. |
| **Dienst starten** / **Dienst stoppen** | startet bzw. stoppt den Windows-Dienst (Starten braucht ggf. Administratorrechte). Läuft er bereits, passiert nichts. |
| **Bild neu starten** | Notfallhilfe, wenn das Bild steht. |
| **Bild stoppen** | beendet die Live-Übertragung sauber — die Kamera bekommt ihr Display zurück. |
| **Bildqualität des Dienstes** | Auswahlliste mit fertigen Profilen (720p wie bisher, 1080p Lanczos, mit/ohne CAS-Schärfe, mit/ohne GPU, 1440p) und der Knopf **Anwenden**. Die Liste ist auf den **IST-Zustand** des Dienstes gestellt: nur wenn Rechenweg *und* Bildgröße genau zu einem Profil passen, ist es vorausgewählt; sonst bleibt sie leer und darunter steht, was der Dienst meldet — ein falsch vorausgewähltes Profil wäre eine Behauptung über eine Einstellung, die so nicht läuft. **Anwenden** fragt nach Administratorrechten (UAC), startet den Dienst neu (Bild setzt kurz aus) und ist nur für die **installierte** Fassung vorhanden. Details: §18. |

**Nur eine Instanz pro Kamera.** Der Dienst läuft normalerweise automatisch im Hintergrund.

### Kamera-Kopf

Der Kopf liegt im **Cockpit** im Reiter **Kamera**, im **Assistenten** unter „Mehr".
Regler ziehen und loslassen — der Kopf fährt die Position an. Die Regler halten die **Vorgabe**,
die Winkel-Zeile oben zeigt die **tatsächliche** Stellung.

| Element | Bedeutung |
|---|---|
| **Schwenk** | −180° … +180°. 0° ist nach vorne, ±180° nach hinten. Zwischen ca. −58° und −120° liegt ein **Sperrsektor** (Anschlag); Werte dahinter (bis −180°, linke Rückseite) sind per Klick direkt erreichbar. |
| **Neigung** | −60° … +90°. Unter −60° läuft der Kopf gegen den Anschlag, deshalb endet der Regler dort. |
| **Objektiv** | **Weitwinkel** oder **Telelinse** — was aufgesetzt ist. Die Telelinse verschiebt das **ganze** Zoom-Fenster: 4,5× … 22,5× statt 1× … 15×. Reglerbereich und Sprungpunkte richten sich danach. Die Anzeige bleibt in der Skala des Objektivs; der Dienst rechnet sie auf die Kamera um (Tele 4,5× / 9× / 13,5× / 18× / 22,5× → 3× / 6× / 9× / 12× / 15×), sonst nimmt die Kamera den Wert nicht an. |
| **Zoom** | 1× … 15× am Weitwinkel, 4,5× … 22,5× mit der Telelinse. Die Kamera hat feste Sprungpunkte (Weitwinkel 1× / 2× / 3× / 6× / 12× / 15×, Tele 4,5× / 9× / 13,5× / 18× / 22,5×), dazwischen ist der Bereich **stufenlos**. Derselbe Befehl wie die Zoom-Leiste der App (cmd 9). Das Objektiv fährt weich an (Rampe) — die Zeile darunter zeigt den **von der Kamera zurückgelesenen** Wert, gelesen bis er steht. Werte außerhalb des Fensters werden von der Kamera **ignoriert**, nicht begrenzt — deshalb endet der Regler dort. |
| **Zoom 1×** (mit Telelinse **Zoom 4,5×**) | zurück auf den Anfang des Zoom-Fensters — der Wert, auf den die Kamera bei einem Moduswechsel selbst fällt. |
| **Winkel lesen** | liest die aktuelle Stellung von der Kamera zurück. |
| **Mitte (0°/0°/0°)** | Mittelstellung anfahren. |
| **Kopf wecken** | weckt einen schlafenden Kopf. Ein schlafender Kopf **ignoriert Positionsbefehle** und meldet Fantasiewerte — erst wecken, dann lesen. |
| **Kopf live bewegen, während der Regler gehalten wird** | der Kopf folgt schon beim Ziehen (max. ~20 Befehle/s), ohne Häkchen erst beim Loslassen. |

Die Drehung (roll) ist am Gerät **ohne Funktion**.

### Protokoll

Der Reiter **Protokoll** (im **Assistenten** unter „Mehr").
Alle Aktionen und Antworten des Dienstes, inklusive der WLAN-Automatik. **Leeren** räumt das
Fenster, **Automatisch scrollen** hält die neueste Zeile sichtbar.

### Version, Update, Logs, Deinstallation, Hilfe

| Element | Wirkung |
|---|---|
| **Version** | installierte Fassung (aus der Datei `VERSION` neben der EXE). |
| **Beim Start nach Updates suchen** / **Jetzt prüfen** | sucht die neueste Fassung auf GitHub und installiert sie auf Wunsch (§12). |
| **Hilfe** | öffnet die Kurzanleitung in der App: sechs Schritte zum Bild, WLAN-Hilfe, Fehlersuche — dazu Knöpfe für diese Anleitung als PDF und für den Ordner, in dem sie liegt. Funktioniert ohne Internet, also auch im Kamera-WLAN. |
| **Logs exportieren (ZIP)…** | sammelt GUI-Protokoll, Einstellungen, Kamera-Status, Adapter-/Netzangaben und die Dienst-Logs in **eine ZIP-Datei** — das ist der Anhang für eine Support-Anfrage. |
| **Deinstallieren…** | entfernt Dienst und virtuelle Kamera; die Einstellungen in `C:\ProgramData\LunaBridge` bleiben erhalten. |

---

## 6. Zweite Kamera (eigener Adapter, eigener Dienst)

Jede Luna Ultra bekommt **eigenen WLAN-Adapter** und **eigenen Dienst**; beide Kameras sind
`192.168.42.1`, unterscheidbar ist nur der Adapter (`ifIndex`).

1. Zweite Kamera mit dem **zweiten** Adapter koppeln (Einstellungen, §4.1/§4.2).
2. **`Zweite-Kamera.cmd`** aus dem ZIP **als Administrator** starten.
   Abgefragt werden nur **Adapter-Index** (Standard `46` = `WLAN 4`) und die **SSID der zweiten Kamera**
   (Enter = aus den gespeicherten Windows-Profilen ableiten). Daraus entsteht der Dienst **`LunaBridge 2`**
   mit der virtuellen Kamera `LunaBridge 2 Virtual Camera`.
3. Im Client oben über **Kamera steuern:** zwischen den Kameras wechseln — die Zeile **WLAN-Karte**
   zeigt, welche Kamera auf welchem Adapter sitzt.

> Zwei Kameras auf **einem** Adapter funktionieren nicht: Windows kann pro Adapter nur in einem
> Netz sein. Dann reißt die Verbindung ab oder die Kopplung läuft ins Leere.

Aus dem Repo (Entwicklung) entspricht das
[`scripts/install-lunabridge2.ps1`](../scripts/install-lunabridge2.ps1) mit `-IfIndex` und `-WlanSsid`.

---

## 7. WLAN-Automatik und Verbindungsabbrüche

Der Dienst hält die Kameraverbindung — auch nach einem Neustart des PCs.

**Beim Start des Dienstes:**

1. Ist das Kamera-WLAN **schon verbunden** → nichts zu tun, das Log sagt es
   („… ist auf 'WLAN 3' bereits verbunden.“).
2. Ist es **nicht verbunden** und die SSID bekannt (`--wlan-ssid`, vom Installer aus der
   Kopplung gesetzt) → das **gespeicherte Windows-Profil** wird gejoint und der Dienst wartet,
   bis die Verbindung steht (Standard bis 20 s, `--wlan-timeout-ms`).
3. Ist **keine** SSID eingetragen → der Dienst leitet sie aus den gespeicherten
   Windows-Profilen ab. Sind **zwei** Kamera-Netze gespeichert, wird **nicht geraten** —
   das Log listet beide und nennt den Schalter:

   ```
   [wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
           nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
   ```

**Im Betrieb — die Automatik wiederholt sich:**

Der Join beim Start ist nur der erste Versuch. **Solange kein Bild ankommt**, versucht es der
Dienst **jede Minute erneut** (`--wlan-retry-sec`, Standard `60`, `--no-wlan-retry` schaltet es ab) —
du kannst die Kamera also später einschalten, ohne etwas zu drücken. Läuft das Bild, fragt der
Dienst nichts ab und schreibt auch nichts.

```
[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt
[wlan ] WARNUNG: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4'). Hinweis: …
[wlan ] Wiederholung #2: 'Luna Ultra 9SVKRS.OSC' nach 20 s nicht verbunden (Adapter 'WLAN 4')
[wlan ] Wiederholung #3: kein gespeichertes Windows-Profil 'Luna Ultra 9SVKRS.OSC' (Adapter 'WLAN 4')
[wlan ] 'Luna Ultra 9SVKRS.OSC' auf 'WLAN 4' verbunden (1.2 s, Profil 'Luna Ultra 9SVKRS.OSC').
```

Den ausführlichen Hinweis trägt nur der **erste** Fehlschlag einer Serie; die Wiederholungen nennen
nur noch den Grund (die Anleitung wiederholt sich nicht jede Minute). Klappt es, steht die
Verbunden-Zeile im Log — dann kann das Bild kommen.

**Reißt die Verbindung später ab**, verbindet der Knopf **WLAN verbinden** im Hauptfenster neu —
ohne Windows-WLAN-Einstellungen. Dafür muss das Netz **einmal manuell verbunden gewesen** sein:
Windows speichert das Profil beim ersten Koppeln, und nur solche Profile kann der Dienst joinen.

**Meldungen im Protokoll** (die wichtigsten — so, wie sie im Fenster stehen):

| Meldung | Bedeutung / was tun |
|---|---|
| `WLAN: verbinde '<ssid>' ueber <Adresse> …` | Join läuft. |
| `WLAN: '<ssid>' war auf <Adresse> bereits verbunden.` | alles in Ordnung, kein Eingriff nötig. |
| `WLAN: '<ssid>' verbunden auf <Adresse> (x,x s).` | Join hat funktioniert. |
| `WLAN nicht verbunden: kein gespeichertes Windows-Profil '<ssid>'. Vorhanden: … — die Kamera einmal manuell verbinden.` | die Kamera wurde auf diesem Adapter nie manuell verbunden (oder die SSID ist falsch geschrieben). Die genannten Netze müssen zur Kamera passen — sonst ist die falsche WLAN-Karte gewählt. |
| `WLAN nicht verbunden: kein WLAN-Adapter gefunden (Schnittstellen: …).` | Adapter fehlt/deaktiviert oder sitzt an einem anderen PC. |
| `WLAN '<ssid>' nach x s nicht verbunden — ist die Kamera eingeschaltet und in Reichweite?` | Kamera aus, zu weit weg, oder sie hat ihr AP noch nicht aufgespannt. |
| `WLAN: keine Kamera-SSID eingestellt — bitte in den Einstellungen hinterlegen.` | koppeln (§4.2) oder SSID eintragen. |
| `WLAN-Verbindung fehlgeschlagen: <Grund>` | Windows hat den Join abgelehnt (z. B. Profil defekt) — Netz einmal manuell verbinden, dann wiederholen. |

Der **Dienst** meldet dieselbe Automatik in seinem eigenen Log (`C:\ProgramData\LunaBridge\logs`,
mit `[wlan ]` davor). Zwei Zeilen daraus sind für die Einrichtung wichtig, weil sie beim Start
auftreten und **nicht** im Fenster erscheinen:

```
[wlan ] kein gespeichertes Kamera-WLAN-Profil gefunden - die Kamera einmal in den
        Windows-WLAN-Einstellungen verbinden, danach laeuft es hier automatisch.
[wlan ] mehrere Kamera-WLANs gespeichert (Luna Ultra XXXXXX.OSC, Luna Ultra 9SVKRS.OSC) -
        nicht eindeutig, bitte dem Dienst die SSID mitgeben: --wlan-ssid "<ssid>".
```

Weitere Dienst-Zeilen: `[wlan ] verbinde '<ssid>' auf '<adapter>' …`,
`[wlan ] Wiederholung: alle 60 s, solange kein Bild ankommt` (bei `--wlan-retry-sec 0` statt dessen
`[wlan ] WLAN-Wiederholung aus (--wlan-retry-sec 0)`),
`[wlan ] Wiederholung #<n>: <Grund>` (ab dem zweiten Fehlversuch in Folge),
`[wlan ] WARNUNG: kein Adapter mit ifIndex <n> - WLAN-Verbindung uebersprungen.`,
`[wlan ] automatische WLAN-Verbindung aus (--no-wlan)`.

Die Automatik ist **kein Ersatz für die Windows-Einstellungen**: sie nutzt vorhandene Profile,
legt aber keine an. Nach dem ersten Koppeln brauchst du die Windows-WLAN-Liste nicht mehr.
Abschalten lässt sie sich mit `--no-wlan`.

---

## 8. Betrieb ohne GUI (Dienst von Hand)

Der Dienst ist eine reguläre Windows-Anwendung und kann auch direkt gestartet werden:

```powershell
& "C:\ProgramData\LunaBridge\app\lunabridge-service.exe" `
    --service --ip 192.168.42.1 --if-guid "e076d542-5cb9-4781-b498-a8702205fd78" --if-index 19 `
    --wlan-ssid "Luna Ultra 9SVKRS.OSC" `
    --ffmpeg "C:\ProgramData\LunaBridge\bin\ffmpeg.exe" `
    --vcam-name "LunaBridge (Windows virtuelle Kamera)" `
    --vcam-lifetime session --vcam-access all `
    --log "C:\ProgramData\LunaBridge\logs\service.log"
```

Die wichtigsten Schalter:

| Schalter | Bedeutung |
|---|---|
| `--ip` | Kamera-Adresse, Standard `192.168.42.1` |
| `--if-index` | **WLAN-Adapter für diese Kamera** — ohne ihn ist bei zwei Kameras nicht klar, welche gemeint ist. Nur der Rückfall: die Nummer kann sich nach einem Reboot ändern |
| `--if-guid` | **stabile Adapterbindung** — Interface-GUID desselben Adapters (`Get-NetAdapter \| fl InterfaceGuid`). Gewinnt gegen `--if-index`; fehlt der Adapter, greift der Index |
| `--wlan-ssid` / `--wlan-profile` | Kamera-Netz(-profil) beim Start verbinden |
| `--wlan-timeout-ms` (Standard 20000) / `--no-wlan` | Wartezeit des Joins / Automatik aus |
| `--wlan-retry-sec` (Standard 60) / `--no-wlan-retry` | Join im Betrieb wiederholen / Wiederholung aus |
| `--ffmpeg` | Pfad zu `ffmpeg.exe` (H.265) |
| `--vcam-name`, `--vcam-clsid`, `--vcam-lifetime session|system`, `--vcam-access user|all` | virtuelle Kamera |
| `--no-vcam` | nur Stream/Dekodierung, ohne virtuelle Kamera (Diagnose) |
| `--log <Datei>` | Logdatei |
| `--no-rewake` | Kopf-Aufwachautomatik aus (§11) |
| `--no-stall` / `--no-stall-wake` | Stillstands-Watchdog aus / nur ohne Wake-Leiter (§9) |
| `--stall-rebuild <n>` | nach n erfolglosen Versuchen die TCP-Sitzung neu aufbauen (Standard 6 ≈ 30 s, `0` = aus) |
| `--seconds <n>` | nach n Sekunden beenden (0 = laufen bleiben) — für Tests |

Ohne `--service` läuft dieselbe EXE als Konsolenprozess und ist für die GUI weiter bedienbar.

---

## 9. Display und Live-Bild

* **Display zurückgeben** gibt das Display der Kamera frei, **Bild wieder holen** nimmt es zurück.
* Der Dienst sendet beim Start-live den Befehl **118 `{1:5}`** (Kopf aufklappen) und **nie**
  118 `{1:1}` („für Album einklappen“).
* **Parkt der Kopf trotzdem** (Standby, flaches/graues Bild), erkennt der Dienst das an den
  dekodierten Bildern selbst (`ParkedFrameDetector`) und weckt den Kopf neu — höchstens ein
  Versuch pro 15 s. Mit `--no-rewake` abschaltbar.
* **Bleibt das Bild stehen, obwohl der Steuerkanal weiter antwortet** (der `frames=`-Zähler in
  `service.log` steigt nicht mehr, `connected=True`, und die Kamera bestätigt jeden Befehl), dann
  hängt der Live-Pfad **in der Kamera** — nicht der Ring, nicht die virtuelle Kamera, nicht das
  WLAN. Der Dienst eskaliert in diesem Fall selbst, eine Stufe alle 5 s: `cmd 1`, ab dem dritten
  Versuch zusätzlich die Wake-Leiter (226/248/118), und ab `--stall-rebuild` (Standard: sechster
  Versuch, also nach rund 30 s) wird die **TCP-Sitzung verworfen und neu aufgebaut**. Nur eine neue
  Sitzung baut den Live-Pfad der Kamera wieder auf (gemessen am 01.12.2026: ein Stillstand von
  sechs Minuten endete, sobald eine frische Sitzung stand). Jede Stufe steht als `[stall]`-Zeile
  im Log (§14), abschaltbar mit `--no-stall` / `--no-stall-wake` / `--stall-rebuild 0`.
* Die Kamera parkt zusätzlich über ihren eigenen **Auto Power Off**-Timer, wenn keine Sitzung
  läuft — auf dem Gerät auf *Never* stellen, wenn der Kopf draußen bleiben soll.
* **Offener Prüfpunkt:** ob Kamera-Display und Live-Bild **gleichzeitig** möglich sind. Belegt
  ist, dass die Android-App der Kamera beides zugleich kann; für LunaBridge ist das noch nicht
  gemessen. Der Hinweistext im Client formuliert das als **Geräteeigenschaft** („… das ist bei der
  Kamera so gebaut, die offizielle App verhält sich genauso“) — belastbar ist bisher nur der
  **LunaBridge**-Befund; die Aussage über das Gerät selbst ist bis zur Messung offen.

---

## 10. Aufnahme, Deep Tracking und Live-Vorschau

Diese drei Funktionen bedienen die **Kamera**, nicht den PC. Sie laufen über den Dienst (§5,
„Steuerkanal“) — die App der Kamera wird dafür **nicht** gebraucht. Bei zwei Kameras gilt immer die
oben gewählte: erst die Kamera wählen, **Verbinden**, dann die Knöpfe benutzen.

### Aufnahme

| Element | Wirkung |
|---|---|
| **Aufnahme starten** | startet die Aufnahme **in der Kamera**; das Live-Bild läuft dabei weiter |
| **Aufnahme stoppen** | beendet sie und meldet den Dateinamen; die Datei bleibt auf der Kamera |
| **Aufnahme:** | Zustandszeile mit Lampe: `bereit` (Lampe grau), `Aufnahme läuft: <Name>, <n> s` (Lampe **rot**), nach dem Stopp `Aufnahme gespeichert: <Pfad>` (Lampe grau) |

* **Die Aufnahme läuft in der Kamera, mit den dort eingestellten Werten** (Auflösung, Bildrate,
  Format). LunaBridge sendet nur „aufnehmen“/„stoppen“ — in der App gibt es dafür **keine**
  Einstellungen. Wer 4K oder eine andere Bildrate will, stellt das auf der Kamera ein.
* **Live-Bild und Aufnahme schließen sich nicht aus** (gemessen am 04.12.2026: unverändert ~30 fps
  bei laufender Aufnahme, Sitzung bleibt bestehen). Das Bild an OBS läuft also weiter.
* **Die Datei liegt auf der Speicherkarte der Kamera, nicht auf dem PC.** Der angezeigte Pfad ist
  `/DCIM/Camera01/VID_<Datum>_<Zeit>_<Nr>.mp4` — im Windows-Dateisystem gibt es ihn absichtlich
  nicht. Herunterladen: Kamera per USB anschließen oder die App der Kamera benutzen.
* **Der Dateiname kommt als eigene Meldung**, rund drei Sekunden **nach** dem Stopp-Befehl — nicht
  als dessen Antwort. Bleibt die Zeile kurz leer, ist das kein Fehler.
* Läuft keine Aufnahme, meldet der Stopp `Aufnahme läuft nicht (…)`; der Befehl ist dann
  wirkungslos.

### Deep Tracking

| Element | Wirkung |
|---|---|
| **Deep Tracking starten** | wie **ein Tastendruck am Joystick** der Kamera: sie sucht das Motiv selbst und hält es |
| **Deep Tracking stoppen** | beendet das Nachführen |
| **Deep Tracking:** | `aus` oder `aktiv <Werte>` mit den von der Kamera gemeldeten Werten (`x=0,43 y=0,32 w=0,11 h=0,25`, alle 0…1, relativ zum Bild) |

* **Erkennung, nicht Handauswahl.** Die Kamera sucht das Motiv per Objekt-/Gesichtserkennung. Ein
  von Hand aufgezogenes Rechteck (Auswahl eines Ziels) ist etwas anderes und wird hier nicht benutzt.
* **Nach dem Stoppen erkennt die Kamera weiter** und meldet ein Rechteck — sie **folgt dem Motiv
  aber nicht mehr**. Die Zustandszeile steht dann wieder auf `aus`. Wer nur „es kommt ein Rechteck“
  auswertet, hält ein beendetes Tracking für ein laufendes.
* Direkt nach dem Verbinden kann der Start **zu früh** kommen; die Kamera lehnt ihn mit Begründung
  ab (`Tracking greift nicht (…)`). Einfach erneut drücken.
* Das verfolgte Rechteck erscheint als **roter Rahmen** in der Live-Vorschau (unten) — nur solange
  das Tracking läuft.

### Live-Vorschau in der App

* **Vorschau zeigen** blendet das Kamerabild **im Fenster** ein (rund 230 px hoch) — zum Prüfen von
  Bildausschnitt, Schärfe und Tracking, ohne nach OBS zu wechseln.
* Die Vorschau liest **denselben Bildspeicher, den die virtuelle Kamera füllt**; sie fragt bei der
  Kamera **kein zweites Bild** an (die Kamera würde eine zweite Anforderung verwerfen). Deshalb
  laufen Stream, Vorschau und Aufnahme gleichzeitig.
* Steht dort `noch kein Bildspeicher vom Dienst`, ist noch kein Bild gebaut — Vorschau und Stream
  kommen zusammen. Das Bild wird nur angezeigt, **nicht** gespeichert und nicht nach außen gegeben;
  was OBS/Teams bekommen, ist dieselbe Bildfolge.

---

## 11. Alltag mit dem Kopf

* Schlafender Kopf: erst **Kopf wecken**, dann **Winkel lesen** — der **zurückgelesene Wert** ist
  der Beweis, nicht die Antwort auf den Befehl.
* Nach längerem Stillstand parkt die Kamera von selbst; der Dienst weckt sie beim nächsten
  Bildaufbau wieder (§9).
* Positionen werden in Grad vorgegeben; erreichbar sind Schwenk −180…+180° (Sperrsektor
  −58…−120°), Neigung −60…+90°, Drehung ohne Funktion.

---

## 12. Update

* **Automatisch:** „Beim Start nach Updates suchen“ (Standard) prüft die Release-Seite auf GitHub.
  Ist eine neuere Fassung da, wird sie heruntergeladen, die **SHA256-Prüfsumme** verglichen, das
  Archiv entpackt und der Installer mit UAC gestartet. Vorher wird LunaBridge beendet, danach
  startet es neu. Die Einstellungen in `C:\ProgramData\LunaBridge` bleiben erhalten.
* **Manuell:** neues ZIP laden, entpacken, `Install.cmd` — der Installer erkennt die vorhandene
  Installation und übernimmt Adapterbindung (`--if-guid`, dazu `--if-index` als Rückfall) und
  WLAN-Ziel (`--wlan-ssid`). Kennt die vorhandene Installation nur `--if-index`, leitet der
  Installer die GUID daraus ab, solange der Adapter noch unter dieser Nummer läuft.
  Byte-gleiche Dateien werden nicht angefasst, deshalb kann über eine laufende Installation
  aktualisiert werden.
* **Prüfsumme stimmt nicht** → es wird **nichts** installiert (Sicherung gegen defekte Downloads).
  Dann das ZIP von der Release-Seite erneut laden.

---

## 13. Deinstallation

* Über **Deinstallieren…** im Client (entfernt Dienst und virtuelle Kamera) **oder**
* **`Uninstall.cmd`** aus dem entpackten ZIP **als Administrator** **oder**
* **Apps & Features** → *LunaBridge*.

Einstellungen, Logs und die gespeicherte Kamera-Kopplung liegen in `C:\ProgramData\LunaBridge`
und bleiben absichtlich erhalten — für eine restlose Entfernung diesen Ordner manuell löschen.

---

## 14. Logs, Diagnose, Support

**`Diagnose.cmd`** (im ZIP) sammelt einen Statusbericht des PCs (Windows-Build, Dienste,
Adapter, virtuelle Kamera) und legt ihn neben das Skript. **Logs exportieren (ZIP)…** im Client
sammelt zusätzlich GUI-Protokoll, Einstellungen, Kamera-Status und Dienst-Logs.

Für eine Support-Anfrage bitte **ein** Export-ZIP anhängen und darin nennen:

1. welcher Schritt nicht klappt (Installation / Kopplung / WLAN / Bild / virtuelle Kamera),
2. welche Kamera-Fassung (Seriennummer) und welcher Adapter (`WLAN-Karte`-Zeile),
3. die Meldung aus dem Protokoll **wörtlich** — bei WLAN-Problemen die Zeile aus §7.

---

## 15. Fehlersuche

| Symptom | Wahrscheinliche Ursache | Abhilfe |
|---|---|---|
| `Steuerkanal: nicht verbunden` | Dienst läuft nicht | **Dienst starten** (Administrator), dann **Verbinden**. |
| Kein Bild in OBS/Teams | falsches Gerät gewählt, oder Dienst steht | Geräteliste prüfen (§1), **Bild neu starten**. |
| Bild bleibt schwarz, Kopf eingeklappt | Kamera im Standby | **Kopf wecken**, ggf. `Auto Power Off` auf *Never*. |
| Kopplung findet nichts | Kamera aus / BLE belegt / falscher Name | Kamera einschalten, BLE-Name leer lassen, erneut **Kopplung starten**. |
| Kopplung meldet Erfolg, aber kein Bild | Kameranetz nicht verbunden | **WLAN verbinden** drücken, Log-Zeilen aus §7 prüfen. |
| WLAN reißt nach Standby ab | Adapter spart Strom | Adapter-Manager → **Energieverwaltung**: „Computer kann Gerät ausschalten“ **abwählen**. |
| Internet weg, solange Kamera läuft | Kamera auf dem einzigen WLAN-Adapter | **zweiten Adapter** verwenden (§2). |
| Zweite Kamera liefert kein Bild | gleicher Adapter, gleicher Ring | eigener Adapter + eigener Dienst (§6). |
| Virtuelle Kamera fehlt nach Update | Filter nicht registriert | `Install.cmd` erneut (Administrator). |
| Bild versetzt, mehrfach doppelt, grau (OBS/Teams/Zoom) | Kamera-Stream und Ring hatten verschiedene Größe — der Filter ist fest auf 1280×720 gebaut | **Update einspielen** (§12): ab 1.1.7 skaliert der Dienst den Stream auf die Ringgröße (bis 1.1.8 gestreckt — siehe nächste Zeile). Passt der Ring trotzdem nicht, zeigt der Filter **schwarz** statt eines versetzten Bildes und `service.log` nennt beide Größen („WARNUNG: Ring liefert …“) — Log exportieren (§14). |
| Bild steht, Steuerkanal antwortet, `frames=` in `service.log` steigt nicht | Kamera liefert auf dieser Sitzung kein Video — Live-Pfad in der Kamera hängt (kein WLAN-, Ring- oder Filterproblem) | Ab **1.1.8** wartet der Dienst rund 30 s und baut die TCP-Sitzung selbst neu auf (§9); vorher **Bild neu starten** oder Dienst neu starten. Prüfspur: `[stall]`-Zeilen im Log (§14). |
| Bild in die Breite gezogen oder in die Höhe gestaucht (Seitenverhältnis verzogen, OBS/Teams/Zoom) | Die Kamera streamt nicht 16:9 (z. B. 4:3 oder hochkant), Ring und Filter sind aber fest auf 1280×720 gebaut. Bis **1.1.8** hat ffmpeg den Stream hart auf 1280×720 **gestreckt** | **Update auf 1.1.10** (§12): der Dienst skaliert seitenverhältnis-treu und füllt den Rest mit **schwarzen Balken** auf — das Bild ist dann korrekt, links/rechts (oder oben/unten) bleibt schwarz. Prüfspur: `[stat ] Hinweis: Kamera streamt WxH …` in `service.log` (§14). |
| Alles unklar | — | **Logs exportieren (ZIP)…** und §14. |

---

## 16. Dateien im Paket

| Datei | Zweck |
|---|---|
| `Install.cmd` / `Uninstall.cmd` | Installation / Deinstallation (Administrator) |
| `Install-LunaBridge.ps1` | der Installer, den `Install.cmd` aufruft |
| `Zweite-Kamera.cmd` | zweiten Dienst für die zweite Kamera anlegen |
| `install-lunabridge2.ps1` | das Skript dahinter (`-IfIndex`, `-WlanSsid`) |
| `Diagnose.cmd` | Statusbericht des PCs |
| `Set-LunaBridgeQuality.ps1` | Bildqualität eines Dienstes umstellen (Flags + Neustart); ruft auch der Knopf **Anwenden** in der App auf (§18) |
| `VERSION` | Fassung des Pakets (zeigt auch der Client an) |
| `Bedienungsanleitung.pdf` / `User-Manual.pdf` | diese Anleitung als PDF |
| `README-INSTALL.md` / `.en.md` | Installations-Kurzfassung |
| `THIRD-PARTY.md` / `.en.md` | Lizenzen der mitgelieferten Fremdkomponenten |
| `payload\` | Programme, ffmpeg, virtuelle Kamera; `payload\client\help\` enthält die PDFs, die der Hilfe-Knopf öffnet |
| `payload\checksums.sha256` | Prüfsummen aller Paketdateien (der Installer prüft dagegen) |

## 17. NDI-Ausgabe (OBS, vMix, DistroAV)

Jeder Dienst meldet sein Bild zusätzlich als **NDI-Quelle** im Netz an — ohne Zusatzsoftware und
ohne einen zweiten Stream von der Kamera. Die Quelle heißt

    RECHNERNAME (LunaBridge)        Kamera 1
    RECHNERNAME (LunaBridge 2)      Kamera 2

Der Name vor der Klammer ist der Windows-Rechnername; er kommt von der NDI-Runtime, nicht von
LunaBridge. Genau diese Zeichenkette wählen Sie in OBS (DistroAV/NDI) oder vMix als Quelle aus.

**Kosten:** keine, solange niemand zusieht. Ohne Empfänger kopiert der Dienst kein einziges Bild
und sendet nichts; erst wenn ein Empfänger verbunden ist, wird der Ring gelesen. Abzulesen im
Hauptfenster an der Zeile **NDI:**

| Anzeige | Bedeutung |
|---|---|
| `active (1 receiver)` | ein Empfänger hängt dran, Bilder fließen |
| `active (waiting for receivers)` | Quelle ist angemeldet, es sieht gerade niemand zu |
| `off` | NDI-Ausgabe abgeschaltet (`--no-ndi`) |
| `runtime not found` | NDI-Runtime fehlt auf dem PC (kostenlos von ndi.video) |
| `unbekannt` | der Dienst ist älter als diese Funktion |

**Voraussetzung:** die kostenlose NDI-Runtime (NDI 5 oder 6, „NDI Runtime“ von ndi.video) auf dem
Rechner, auf dem der Dienst läuft. Fehlt sie, läuft LunaBridge unverändert weiter — nur die
NDI-Zeile meldet dann `runtime not found`. Solange das so ist, zeigt das Hauptfenster neben der
NDI-Zeile einen Knopf **NDI-Runtime herunterladen**; er öffnet die offizielle Downloadseite
(ndi.video). Die NDI Tools enthalten die Runtime und sind kostenlos. NDI-Empfänger suchen im
normalen LAN/WLAN — nicht im isolierten Kamera-AP-Subnetz `192.168.42.0/24`.

**Abschalten oder umbenennen** — wie der Name der virtuellen Kamera eine Einstellung der
Installation:

```powershell
.\install-lunabridge.ps1 -NoNdi                    # keine NDI-Quelle
.\install-lunabridge.ps1 -NdiName "Luna Studio"    # anderer Quellname
```

Ohne Angabe ist NDI **an** und trägt den Namen der virtuellen Kamera (`--vcam-name`), also
`LunaBridge` bzw. `LunaBridge 2`. Die Einstellung steckt in der Dienstregistrierung; nachträgliches
Ändern braucht einen erneuten Lauf des Installationsskripts als Administrator.

**Zwei Kameras, zwei Quellen:** Kamera 1 und Kamera 2 laufen als getrennte Dienste mit getrennten
Ringen (`LunaBridgeFrames`, `LunaBridgeFrames2`) — deshalb erscheinen in OBS zwei unabhängige
NDI-Geräte, die sich getrennt abgreifen lassen.

## 18. Bildqualität (Skalieren, GPU, Schärfe)

Die Kamera liefert **720p über WLAN**. Der Dienst dekodiert HEVC und legt NV12-Bilder in den
gemeinsamen Bildspeicher (Ring), aus dem virtuelle Kamera, Vorschau und NDI lesen. Wie er das tut,
ist eine Einstellung des Dienstes: Standard ist genau das bisherige Verhalten, auf Wunsch skaliert
er mit Lanczos, dekodiert auf der GPU und schärft kontrastadaptiv.

| Schalter | Werte | Vorgabe |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= bisheriges Verhalten) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--flip` | `on`, `off` | `off` |
| `--mirror` | `on`, `off` | `off` |
| `--width` / `--height` | angesagte Größe (Ring, virtuelle Kamera, NDI) | `1280` / `720` |

**Überkopf und Spiegel (`--flip`, `--mirror`).** `--flip on` dreht das Bild um 180° — für Kameras,
die über Kopf an Traverse oder Galgen hängen. Es ist eine echte Drehung, keine Achsenspiegelung:
der Dienst rechnet `hflip,vflip`. `--mirror on` spiegelt waagerecht (`hflip`), für Teleprompter-
und Spiegelaufbauten. Beides steckt **vor** dem Shared-Memory-Ring, also einmal gerechnet und
danach für virtuelle Kamera, NDI und Vorschau gemeinsam richtig — nicht dreimal.

In der App stehen die beiden Schalter unter **Dienste & Verbindung → Bild-Geometrie** („180° drehen
(Überkopf)" und „Waagerecht spiegeln"), direkt darunter der Knopf **Geometrie anwenden**. Sie
gehören wie Skalierung und Schärfe zur Dienst-Registrierung, haben aber ihren eigenen Knopf:
**Geometrie anwenden** schreibt **nur** `--flip`/`--mirror` und startet den Dienst neu (UAC) —
Größe, Skalierung und Schärfe bleiben, wie sie sind, denn das Skript übernimmt nicht angegebene
Schalter aus der vorhandenen Registrierung. Der Knopf **Anwenden** im Qualitätsblock darüber
schreibt die Geometrie zusätzlich mit dem gewählten Profil. Beide Knöpfe starten den Dienst neu
und brauchen Administratorrechte. Solange die Geometrie des laufenden Dienstes unbekannt ist,
sind die Schalter gesperrt — lieber nicht anfassen als versehentlich eine bestehende Drehung
aufheben.

**Pan/Tilt folgen der Drehung.** Bei gedrehtem Bild kehrt die App die Regler- und Preset-Richtung
automatisch um, damit „nach links" auch nach links führt. Bei gespiegeltem Bild ist die
Waagerechte umgekehrt; bei 180° beide Achsen. Das gilt für die Regler, für die Pfeiltasten und für
die Presets — ein gespeichertes Preset fährt immer an dieselbe Stelle im Bild, egal welche
Geometrie gerade läuft.

**Praxishinweis zu `--hwdec cuda`:** Bei Hardware-Decoding werden die decodierten Bilder vor dem
Shared-Memory-Ring `LunaBridgeFrames` und NDI aus dem VRAM zurück in den System-RAM kopiert
(`hwdownload`). Auf einer schwachen iGPU muss diese GPU-Readback bei zwei Kameras doppelt über dieselbe
PCIe-Strecke laufen — für 720p30 kann reines CPU-Decoding (`off`) daher geringere Bus-Last und
stabilere Frameraten liefern als `--hwdec`.

**Umstellen in der App:** **Dienste & Verbindung → Bildqualität des Dienstes** → Profil wählen → **Anwenden**.
Die Liste ist auf den **IST-Zustand** gestellt (siehe §5): passt Rechenweg *und* Bildgröße zu keinem
Profil, ist nichts vorausgewählt und darunter steht, was der Dienst tatsächlich meldet. **Anwenden**
braucht Administratorrechte (UAC) und startet den Dienst neu — das Bild setzt dabei einige Sekunden
aus. **Danach übernehmen Vorschau, virtuelle Kamera und NDI die neue Bildgröße von selbst** — die
App muss dafür nicht neu gestartet werden; die Vorschau baut sich auf die neue Größe um. Der
Kameraeintrag in Teams/OBS bleibt bestehen; die virtuelle Kamera wird **nicht** neu
angelegt, denn ein Neuanlegen hinterließe Doppel-Einträge.

**Umstellen im Terminal** (dasselbe Skript, das der Knopf aufruft):

```powershell
# 1080p, Lanczos, GPU-Dekodierung
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080

# 1080p, CPU-Lanczos + CAS-Schärfe
.\Set-LunaBridgeQuality.ps1 -Upscale cpu -UpscaleAlgo lanczos -Sharpen cas -SharpenStrength 0.5

# nachsehen, nichts ändern
.\Set-LunaBridgeQuality.ps1 -DryRun

# alles zurück auf die Vorgabe (720p, keine Filter)
.\Set-LunaBridgeQuality.ps1 -ResetQuality

# ohne Neustart (die neuen Flag greifen erst beim nächsten Dienststart)
.\Set-LunaBridgeQuality.ps1 -Upscale cuda -NoRestart
```

Das Skript braucht **Administratorrechte** (es schreibt in die Dienstregistrierung). Es ändert
ausschließlich die Qualitäts-Flags; Kameraname, WLAN-Karte, NDI-Name und alles andere an der
Registrierung bleiben, wie sie waren. Ein Protokoll steht in
`C:\ProgramData\LunaBridge\quality.log`.

**Bei Installation und Update** nimmt `Install-LunaBridge.ps1` dieselben Einstellungen entgegen
(`-Upscale`, `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`,
`-Height`). Ein Update **ohne** diese Schalter behält, was der Dienst schon hatte — die Einstellung
übersteht Updates; die Deinstallation entfernt sie mit dem Dienst.

**Zwei ehrliche Anmerkungen.** Hochskalieren erfindet keine Details: die Quelle bleibt 720p, der
Gewinn ist *ein* guter Skalierungsschritt mit Lanczos statt eines zweiten, billigen in Teams oder
OBS, plus CAS-Schärfe gegen die Weichheit der WLAN-Kompression. 1440p/2160p machen das Bild größer,
nicht besser. Und die Flags **müssen** zur Bildgröße im Ring passen — deshalb liest die virtuelle
Kamera die Größe aus dem Ring-Header und sagt genau die an, die der Dienst erzeugt; eine von Hand
verstellte Größe ohne Dienst-Neustart ergibt kein Bild.

**Zwei Kameras:** Die Einstellung gehört jeweils zu *einem* Dienst. Für Kamera 2 den Dienst
`LunaBridge2` wählen (`-ServiceName LunaBridge2`) bzw. in der App die Kamera in der Kamera-Liste
umschalten — die Liste zeigt dann deren Werte.

---

## 19. Presets, Stream Deck/Companion und Tally

### Presets (feste Kamerapositionen)

Sechs Plätze je Kamera. In der Leiste über den Achsen steht jeder Platz als Knopf: **Linksklick
fährt an**, **Rechtsklick** öffnet das Menü (anfahren, speichern/überschreiben, umbenennen,
leeren). Der Knopf **Position speichern** speichert die aktuelle Position auf einen gewählten
Platz.

Ein Preset merkt sich **Pan, Tilt, Zoomstufe und Objektiv** (Weitwinkel oder Tele). Das Objektiv
wird vor dem Winkel angefahren, denn die Telelinse verschiebt das ganze Zoom-Fenster — ein „6×" aus
dem Weitwinkel ist hinterher eine andere Bildgröße. Die Zoomstufe wird nur gesetzt, wenn sie in den
Bereich des angesagten Objektivs passt; sonst bleibt der Zoom, wie er ist, und die Fahrt ist
trotzdem richtig.

**Was gespeichert wird, ist eine Messung.** Beim Speichern liest die App den Winkel von der Kamera
zurück, statt den Reglerstand zu übernehmen: der Regler ist der letzte *Befehl*, und ein
schlafender Kopf hat ihn nie ausgeführt. Nach einer Handbewegung am Gimbal passt kein Preset mehr
zum Ist-Winkel — die Hervorhebung des Platzes fällt dann von selbst weg, statt weiterzuleuchten.

Die Presets gehören **zur Kamera**, nicht zur Liste: gespeichert wird unter dem Kanalnamen des
Dienstes. Zwei Kameras haben also getrennte Sätze, und ein Umbenennen der Kamera in der Oberfläche
verliert sie nicht. Sie stehen in `settings.json` neben den übrigen Einstellungen.

| Taste | Wirkung |
|---|---|
| `Strg+1` … `Strg+6` | Preset 1–6 anfahren (auch Ziffernblock) |
| `Strg+R` | Aufnahme starten/stoppen |

Die Kürzel greifen, solange das Hauptfenster den Fokus hat — unabhängig davon, welches Feld gerade
ausgewählt ist.

### Lokaler Steuer-Endpoint (Stream Deck, Companion)

Ein kleiner HTTP-Dienst auf **`127.0.0.1`**, standardmäßig **aus**. Einschalten in den
**Einstellungen** („Lokaler Steuer-Endpoint", Vorgabe-Port **17823**). Er lauscht nur auf der
lokalen Schleife, ist also von außen nicht erreichbar; ein Programm, das einen Port öffnet, tut das
nur auf ausdrücklichen Wunsch.

| Aufruf | Wirkung |
|---|---|
| `POST /api/preset/1` … `/api/preset/6` | Preset anfahren |
| `POST /api/recording/start` | Aufnahme starten |
| `POST /api/recording/stop` | Aufnahme stoppen |
| `POST /api/recording/toggle` | Aufnahme umschalten |
| `POST /api/tracking/toggle` | Deep Tracking umschalten |
| `POST /api/patrol/start` | Pendelfahrt starten (Endpunkte und Tempo aus den Einstellungen) |
| `POST /api/patrol/stop` | Pendelfahrt beenden (nicht pausieren — eine Fernsteuerung hat keinen Fortsetzen-Knopf) |
| `POST /api/patrol/toggle` | Pendelfahrt umschalten |
| `POST /api/replay/save` | Instant-Replay-Puffer speichern |
| `GET /api/status` | Zustand als JSON |

Die Antworten sind JSON — auch die Fehler, damit `curl | jq` nicht an einer HTML-Seite scheitert.
Unbekannter Pfad ergibt `404`, falsches Verb `405` (ein `GET /api/recording/start` schaltet nichts),
ein Preset außerhalb 1–6 `400`. Der Status kommt aus demselben Statuslauf, den das Fenster zeigt;
Befehle ziehen ihn sofort nach, damit die Abfrage direkt nach einem `POST` nicht den Stand von
vorher meldet. Felder, die der Dienst nicht kennt, **fehlen** im JSON statt `0` zu sagen —
„unbekannt" und „0 %" sind verschiedene Aussagen.

```powershell
# nachsehen
curl.exe -s http://127.0.0.1:17823/api/status | jq

# Preset 3 anfahren, Aufnahme umschalten
curl.exe -s -X POST http://127.0.0.1:17823/api/preset/3
curl.exe -s -X POST http://127.0.0.1:17823/api/recording/toggle

# Pendelfahrt an und wieder aus
curl.exe -s -X POST http://127.0.0.1:17823/api/patrol/toggle
```

In **Bitfocus Companion** genügt ein *Generic HTTP*-Knopf mit `POST` auf
`http://127.0.0.1:17823/api/preset/3`; ein Status-Feld liest `GET /api/status` und zeigt z. B.
`Recording` oder `Tally`. **Hinweis:** `/api/replay/save` schreibt die gepufferten Sekunden als Clip
auf die Festplatte — dafür muss der **Dienst** mit `--replay-seconds <Sekunden>` laufen. Ohne Puffer
antwortet der Aufruf ehrlich mit `409` und einem Grund (`der Dienst läuft ohne Instant-Replay-Puffer`),
statt einen Erfolg zu melden; der geschriebene Pfad steht in `Detail`. Siehe Kapitel 24.

### Aufnahme- und Tally-Anzeige

Am Vorschaubild zeigt die App, was die Kamera und der NDI-Empfänger melden:

| Anzeige | Bedeutung |
|---|---|
| Roter Rahmen + `REC` | die Kamera nimmt auf |
| Grüner Rahmen + `PROGRAMM` | ein NDI-Empfänger hat das Bild auf Sendung (OBS DistroAV, vMix, TriCaster) |
| Oranger Rahmen + `VORSCHAU` | ein NDI-Empfänger zeigt es in der Vorschau |

Der Tally kommt aus `NDIlib_send_get_tally` im NDI-Sender des Dienstes und steht auch in
`GET /api/status` (Feld `Tally`). Fehlt das NDI-Laufzeitpaket oder sagt der Dienst nichts über den
Tally, zeigt die App **keinen** Rahmen: ein grüner Rahmen wäre hier eine Behauptung, und „niemand
greift ab" und „weiß ich nicht" sind nicht dasselbe.

---

## 20. Hardware-Telemetrie der Kamera (Akku, SD-Karte, Temperatur)

Die Statuszeile **Hardware:** zeigt, was die Kamera über sich selbst meldet — nicht, was LunaBridge
annimmt:

| Anzeige | Quelle in der Kamera |
|---|---|
| `Akku 99 %` | Meldung 8195/8196 (`BatteryInfo.level`); ohne eigenes Maß-Feld ist der Wert bereits Prozent |
| `am Netz` | `power_type = ADAPTER_` in derselben Meldung — das ist der Ladebetrieb |
| `Akku 31 °C` | `BatteryInfo.temperature`, falls die Kamera ihn mitschickt |
| `SD frei 100 GB von 128 GB` | Antwort auf `cmd 166` (`GetStorageResp`) bzw. Meldung 8198 |
| `keine SD-Karte`, `SD-Karte voll`, `SD-Karte unformatiert`, … | `card_state` aus derselben Antwort |
| `aufnehmbar 1:30` | Meldung 8225 (`StorageEncRemainInfo.record_time`, Feld 1) |
| `Kamera 38 °C` | Meldung 8214 (`TempState.value`), mit `heiß!` bei `HIGH`/`HIGH_SHUTDOWN` |

**Was hier bewusst nicht steht.** Hat die Kamera noch nichts gemeldet, schreibt die Zeile
`noch keine Meldung der Kamera` — und keine 0. Der Unterschied ist wichtig: eine gemeldete 0 %
Akku heißt „gleich aus", eine fehlende Meldung heißt „ich weiß es nicht". Eine Anzeige, die beides
gleich darstellt, würde eine Aufnahme abbrechen, die noch läuft. Aus demselben Grund lässt
`GET /api/status` unbekannte Felder **ganz weg**, statt sie als 0 oder `null`-Ersatz zu senden.

**Farbe.** Die Zeile wird **orange**, wenn der Akku unter 15 % fällt, weniger als 5 % der Karte frei
sind, der Kartenzustand kein Aufnehmen erlaubt oder die Temperatur `HIGH` meldet. Orange ist ein
Hinweis; die Aufnahme selbst ist **rot** (siehe §19). Ein Regie-Skript kann dieselben Werte über
`/api/status` abfragen (`BatteryPercent`, `BatteryCharging`, `SdFreeBytes`, `SdTotalBytes`,
`SdRemainingSeconds`, `Temperature`).

**Warum der Kartenfüllstand nachgefragt wird.** Der Akku kommt von selbst (8195), der Kartenstand
nicht: Meldung 8198 feuert nur beim Wechsel (Karte rein/raus, Formatieren) — beim Aufnehmen wächst
die Datei aber ständig. Der Dienst fragt `cmd 166` deshalb alle 30 Sekunden nach, solange die
Verbindung steht. Der Wert ist damit höchstens eine halbe Minute alt.

**Stand der Prüfung.** Die Feldnummern und Aufzählungswerte stammen aus dem APK-Dump; die
Auswertung ist gegen einen byte-genauen Mitschnitt einer echten Akku-Meldung abgesichert und durch
Unit-Tests abgedeckt (`tests/LunaBridge.Core.Tests/LunaTelemetryTests.cs`). Ein Abgleich der
**angezeigten** Werte gegen eine laufende Kamera (Akku, Karte, Temperatur) steht noch aus — bis
dahin gilt: die Zeile zeigt nur Gemeldetes, aber ob die Kamera alle Werte überhaupt schickt, ist
nicht gemessen.

## 21. Kamera-WLAN an genau einen Adapter binden

Unter **WLAN-Karte** in den Einstellungen sitzt der Knopf **Profil nur auf diesen Adapter binden**.
Er schreibt das Windows-WLAN-Profil der Kamera auf den gewählten Adapter und **entfernt es von allen
anderen WLAN-Adaptern** — der Schritt, den man sonst von Hand in der Windows-WLAN-Liste tippt: SSID
suchen, Passwort eintragen, und hoffen, dass die eingebaute Karte die Kamera nicht zuerst findet.

**Warum das Aufräumen der eigentliche Punkt ist.** Ein Profil, das ohne `interface=` gespeichert
wurde, wird auf **jedem** WLAN-Adapter angeboten. Windows bevorzugt dann das Kamera-AP (192.168.42.x)
gegenüber dem Heimnetz, sobald es in Reichweite ist — die Internetverbindung bricht mitten in der
Aufnahme ab, ohne sichtbare Ursache. Auf einem Rechner mit drei WLAN-Adaptern (eingebaut, zwei USB)
liegt das Kamera-Profil deshalb schnell dreimal, obwohl es nur auf einen gehört. Genau das ist der
Normalfall nach einem Umstecken.

**Woher SSID und Passwort kommen.** Aus der **Kopplung** (§4). Ohne sie schreibt der Knopf kein
Profil, sondern sagt das. Ein LAN-Adapter kann kein WLAN-Profil tragen — ist er in der Liste, lehnt
der Knopf ab, statt einen netsh-Fehler zu produzieren, der nach einem echten Problem aussieht.

**Protokoll lesen.** Jede Zeile trägt Art und Ergebnis:

| Art | bedeutet |
|---|---|
| `Preflight` | geprüft bzw. aufgeräumt, **bevor** geschrieben wird (dazu gehört das Ersetzen eines alten Profils) |
| `OtherAdapter` | Profil von einem anderen Adapter entfernt (oder: war dort nicht vorhanden) |
| `Import` | Profil auf den gewählten Adapter geschrieben — für alle Benutzer, damit der Dienst joinen kann |
| `Verify` | Profillisten **nachgelesen** — nur diese Zeile entscheidet |

Der Grund für die letzte Zeile: `netsh wlan add profile` meldet „erfolgreich" auch dann, wenn nichts
Nutzbares dabei herauskommt, und sein Exit-Code ist unzuverlässig. Ein `Import/Ok` ist deshalb kein
Beleg. Fertig heißt: `Verify/Ok` auf dem Zieladapter **und** `Verify/Ok` auf allen anderen.

**Profil ersetzen — und was der Hauptfenster-Knopf anders macht.** Der Einstellungs-Knopf ersetzt ein
vorhandenes Profil; das laufende Kamera-WLAN reißt dabei kurz ab. Die Begründung: das Passwort von
der Kamera ist maßgeblich, ein Profil aus einer früheren Kopplung trägt den alten Schlüssel und
scheitert mit „keine Verbindung", während alles eingerichtet aussieht. Der Knopf **WLAN verbinden**
im Hauptfenster macht es anders: er legt ein **fehlendes** Profil an (gleicher Ablauf, dann Join
erneut), fasst ein **vorhandenes** aber nicht an — damit ein laufender Link nicht durch einen Klick
abreißt. Er richtet nur ein, wenn der Adapter der in den Einstellungen **gebundene** ist: nur dann
gehören SSID, Adapter und Adapter-GUID nachweislich zusammen. Bei einer zweiten Kamera kennt allein
der Dienst seinen Adapter — dort wird nichts geschrieben, statt das Profil der ersten Kamera auf den
falschen Adapter zu legen.

**Die Auswahlliste zeigt nur Karten, die ein Profil tragen können.** Die virtuellen
`LAN-Verbindung*`-Adapter, die Windows neben jede WLAN-Karte legt (Wi-Fi Direct), melden sich als
WLAN, stehen aber nicht in der Liste: ein Profil auf einem solchen Adapter wird nie benutzt. In der
Liste bleibt damit, was zählt — die eingebaute Karte und die USB-Sticks.

**Was der Knopf nicht tut.** Er installiert keinen Treiber, benennt keinen Adapter um und rührt die
BLE-Kopplung nicht an. Den gewählten Adapter übernimmt der **Dienst** erst beim **Speichern** der
Einstellungen (er bindet per `--if-guid`, siehe §8).

**Stand der Prüfung.** Der Ablauf ist gegen ein simuliertes `netsh` durchgetestet
(`tests/LunaBridge.Core.Tests/WlanAdapterSetupTests.cs`): Reihenfolge, Aufräumen der anderen Adapter,
Ersetzen und die Prüfschritte. Am echten Setup gemessen (05.12.2026, drei WLAN-Adapter): nach dem
Binden trägt Kamera 1 (`WLAN 3`) genau `Luna Ultra XXXXXX.OSC`, Kamera 2 (`WLAN 4`) genau
`Luna Ultra 9SVKRS.OSC`, und die Internet-Karte (`WLAN 2`) trägt **kein** Luna-Profil mehr; beide
Dienste melden danach `connected=True` bei 30 fps. Nicht gemessen bleibt der Fall „Karte umstecken
und sofort binden" — dort ist die **Reihenfolge** belegt, das Verhalten von Windows beim Import auf
einen **frisch gesteckten** USB-Adapter nicht.

## 22. Aufnahmen von der Kamera-Speicherkarte holen

Der Knopf **Aufnahmen…** im Kopf des Hauptfensters (neben **Einstellungen**) öffnet den
Clip-Browser: die Videos, die auf der Karte **in der Kamera** liegen — ansehen und auf den Rechner
holen, ohne die Karte herauszunehmen.

| Spalte | Quelle |
|---|---|
| `Datei` | `GET_FILE_LIST` (cmd 13) — je Aufnahme **eine** Zeile, obwohl auf der Karte zwei Dateien liegen (siehe unten) |
| `Aufgenommen` | `GET_FILEINFO_LIST` (cmd 38); schweigt die Kamera, aus dem **Dateinamen** der Kamera — dann steht `(aus dem Dateinamen)` dabei |
| `Länge` | nur cmd 38 — sonst `–`, nicht geraten |
| `Größe` | Kopfzeile des Dateidienstes, nach dem Anzeigen der Liste nachgereicht |

**Die Liste kommt über den Dienst, der Download direkt zur Kamera.** Die Kamera lässt genau **einen**
Steuerclient zu: verbindet sich der Browser selbst ein zweites Mal, wirft sie die laufende
Live-Sitzung raus (gemessen am 06.12.2026 — das Bild brach ab). Die Liste holt deshalb der **Dienst**
in seiner eigenen Sitzung (cmd 13/38 über den Steuerkanal); nur die Dateien selbst gehen direkt zur
Kamera, über ihren Dateidienst per HTTP (`192.168.42.1`). Dort sind auch Bereichs-Downloads (Range)
möglich.

**Zwei Dateien, eine Aufnahme.** Die Kamera legt neben jede Aufnahme `VID_*.mp4` ihre
Low-Resolution-Kopie `LRV_*.lrv` (das Vorschaumaterial der Handy-App) — beide mit demselben
Zeitstempel. Der Browser fasst sie zu **einer** Zeile zusammen; gezeigt und heruntergeladen wird die
Nutzdatei `VID_*.mp4`.

**Warum die Größe einen Sonderweg braucht.** `HEAD` beantwortet der Dateidienst der Kamera mit
`405 Not Allowed` (nginx 1.24.0) — eine Größenabfrage per Kopf gibt es dort nicht. Gefragt wird
deshalb nach **einem** Byte (`Range: bytes=0-0`); die Kamera antwortet `206 Partial Content` mit
`Content-Range: bytes 0-0/<Gesamtgröße>`. Der Körper wird nie gelesen, es gehen nur die Kopfzeilen
über die Leitung. Die Größen werden **nach** dem Aufbau der Liste geholt (sechs gleichzeitig) — eine
Kamera, die keine Länge nennt, hält die Liste nicht auf; ohne Antwort bleibt `unbekannt`.

**Herunterladen.** Zielordner wählen (Vorgabe: der Videos-Ordner des Benutzers), dann **Alle
herunterladen…** oder **Auswahl herunterladen…**. Ohne Auswahl lädt **Auswahl herunterladen…** alles.
Gespeichert wird **nacheinander** — die Kamera soll weiter streamen können, während geschrieben wird:

- Geschrieben wird zuerst nach `<Ziel>.part` und erst nach dem letzten Byte umbenannt. Ein Abbruch
  (Kamera weg) lässt damit eine erkennbar **unfertige** `.part` liegen und keine vollständig
  aussehende, halbe MP4. **Abbrechen** tut genau das — die `.part` bleibt als Beweis stehen.
- Ein Name, der schon belegt ist, bekommt ` (1)` angehängt: ein Download überschreibt nie eine
  vorhandene Aufnahme.
- Gemeldet wird je Datei, nicht gesammelt: eine Datei, die mitten in der Liste scheitert, geht nicht
  als Erfolg durch. Am Ende steht `x von y gespeichert nach <Ordner>` plus die Zahl der Fehlschläge.

**Auf der Karte wird nichts geändert.** Es gibt hier kein Löschen, kein Umbenennen und kein
Überschreiben — nur lesen und herunterladen.

**Stand der Prüfung.** Gemessen an der echten Kamera (06.12.2026, Kamera 1, echte Karte mit 39
Aufnahmen): `cmd 13` liefert 78 Einträge (je Aufnahme `VID_*.mp4` + `LRV_*.lrv`), `cmd 38` bleibt
stumm — Datum daher aus den Dateinamen, **Länge** offen. Ein Download über denselben Weg wurde live
durchgeführt: **53,4 MB**, byte-genau die Größe, die die Kamera in `Content-Range` angekündigt hatte.
Abgesichert durch Unit-Tests (`tests/LunaBridge.Core.Tests/ClipBrowserTests.cs`,
`LunaClipDownloadTests.cs`: Gruppierung, Namensbildung, Namenskollision, `.part`-Ablauf) und die
`LunaBridge.Probe`-Schalter `--filelist`, `--filesize`, `--download`.

**Was hier bewusst noch fehlt.** Die **Miniaturbilder** aus der Erweiterungspipeline sind **nicht**
umgesetzt — die Liste zeigt Name, Datum, Länge und Größe, kein Standbild. Und solange die Kamera
cmd 38 nicht beantwortet, bleibt die Spalte `Länge` leer; das ist eine Eigenschaft der Kamera, keine
Auslassung.

---

## 23. Pendelfahrt und Tracking-Versatz

Zwei Bausteine fürs Bild, die zusammengehören: die Kamera soll sich **von selbst bewegen** (zwischen
zwei Positionen pendeln) — und wenn sie einer Person folgt, soll die Person **nicht mittig**, sondern
kompositorisch sauber im Bild stehen. Beide sitzen im Reiter **Kamera** — im **Assistenten**
unter „Mehr".

### Pendelfahrt („Smooth Patrol")

Zwei gespeicherte Positionen, dazwischen hin und her — langsam und gleichmäßig, nicht in Sprüngen.
Die Endpunkte sind **Preset-Slots**: *Von* und *bis* wählen (1–6), dazu `Tempo` in Grad je Sekunde
und `Halt je Ende` in Sekunden. Der Knopf **Fahrt starten** beginnt, **Fahrt stoppen** beendet.

| Feld | Bereich | Vorgabe |
|---|---|---|
| Tempo | 0,5 … 60 Grad/s (darunter Stillstand, darüber ein Sprung) | 6 |
| Halt je Ende | 0 … 3600 s | 3 |

**Warum das nicht ruckelt.** Die Fahrt schiebt den **virtuellen Stick** der Kamera (`cmd 226 MOVE`
mit einem `VirtualRC`-Wert) statt eine Kette von Sollwinkeln zu schicken. Eine Kette von
Sollstellungen sieht aus wie ein Schrittmotor: jede einzelne fährt ihre eigene Rampe an und wieder
ab. Ein Stickstoß ist dagegen ein **Rate-Befehl** — der Kopf fährt gleichmäßig, solange der Stick
gehalten wird, und hält beim Loslassen an (leerer `VirtualRC` = loslassen). Am Gerät gemessen
(07.12.2026): Stick 10 ergibt 0,68 °/s, Stick 30 ergibt 2,05 °/s, Stick 60 ergibt 4,13 °/s — also
linear **0,0688 °/s je Stick-Einheit**. Lehnt die Kamera den Fahrbefehl ab, steht das im Protokoll:
„Fahrt: die Kamera hat den Fahrbefehl abgelehnt ({0}) — die Fahrt läuft, aber nicht flüssig." Statt
es als ruckelfrei auszugeben, sagt das Log, was los ist.

**Anhalten statt kämpfen.** Jeder Eingriff am Kopf — **Zentrieren**, ein Preset anfahren, ein Zug am
Achsenregler — hält die Fahrt **an**, statt dass zwei Stellen gegeneinander regeln. Dasselbe gilt,
sobald das **Deep Tracking** einschaltet: der Kopf wird dann gebraucht. In beiden Fällen steht in der
Zustandszeile, *warum* angehalten wurde („Eingriff am Kopf", „Tracking läuft"). Ein Klick auf
**Fahrt stoppen** setzt an derselben Stelle fort, ein zweiter beendet ganz.

**Was nicht geht.** Während die Fahrt läuft, sind Endpunkte, Tempo und Halt **gesperrt** (ein
Umstellen mitten in der Fahrt würde den laufenden Regelkreis auf halber Strecke umlenken). `Von` und
`bis` dürfen nicht dieselbe Stelle sein, und ein leerer Slot wird gemeldet statt still angefahren.
Die Fahrt gehört **zur Kamera** — ihre Einstellung liegt in `settings.json` unter dem Kanalnamen des
Dienstes, und ein Kanalwechsel holt sie sich (und hält eine laufende Fahrt an).

### Tracking-Versatz (Komposition beim Deep Tracking)

Das Deep Tracking zentriert die verfolgte Person von sich aus. Für die Drittel-Regel soll sie aber
**neben** der Mitte stehen — mit Rand für Bauchbinden oder Overlays. Die Gruppe **„Bildkomposition
beim Tracking"** (im Bereich Deep Tracking) schaltet das ein. Es ist derselbe Weg, den die
Insta360-App geht: du gibst die Stelle **einmal** vor, die Kamera hält sie mit ihrer **eigenen
Regelschleife**.

| Element | Bedeutung |
|---|---|
| Haken **Person auf dieser Stelle halten** | schaltet die Komposition ein: die Kamera hält die verfolgte Person an der gewählten Stelle, statt sie zu zentrieren. Die Kamera führt selbst nach; der Rechner gibt nur die Stelle vor. |
| Regler **X** | Versatz nach rechts, als Anteil der Bildbreite — negativ heißt nach links |
| Regler **Y** | Versatz nach unten, als Anteil der Bildhöhe — negativ heißt nach oben |
| Knopfreihe **Feste Positionen** | neun Stellen: **Mitte**, **Links**, **Rechts**, **Oben links**, **Oben**, **Oben rechts**, **Unten links**, **Unten**, **Unten rechts** (dieselben neun wie in der Insta360-App). Ein Klick stellt die Regler; gesendet wird danach aus derselben Rechnung. |

**Die Stelle ist in Bildanteilen, nicht in Grad.** Der Reglerbereich ist ±0,45 (bei 0,45 sitzt die
Person schon fast am Rand); Vorgabe ist 0. Weil die Stelle in Bildanteilen angegeben wird, bleibt
dieselbe Komposition erhalten, ob gerade weit oder tele gefahren wird — in Grad wäre derselbe Wert
im Tele ein völlig anderes Bild. Es gibt **keine** Grad-Umrechnung mehr.

**Die Stelle wird einmal gesetzt.** Die App schickt `cmd 244 SET_PRESET_COMPOSITION` **je Änderung
einmal** — nicht viermal in der Sekunde. Der Befehl trägt den **Punkt**, auf dem die Mitte der
Person sitzen soll, plus die **Markergeometrie** der App (0,0591 × 0,1051). Von da an führt die
eigene Regelschleife der Kamera nach; der Rechner gibt nur die Stelle vor. (Die frühere Notiz
„`cmd 244` ist nicht umgesetzt" war falsch: der Befehl will den **Mittelpunkt** der Person, nicht
ihren linken Rand, und nicht die Personengröße statt des Markers — mit den richtigen Werten tut er,
was er soll.)

**Gemessene Gitterpunkte der Kamera** (Firmware 1.1.15), in Bildanteilen:

| | x 0,267 | x 0,470 | x 0,674 |
|---|---|---|---|
| **y 0,224** | Oben links | Oben | Oben rechts |
| **y 0,447** | Links | Mitte | Rechts |
| **y 0,671** | Unten links | Unten | Unten rechts |

**Was die Kamera zurückschickt — und was nicht.** Auf hohen Personen wird die **obere Gitterreihe**
(y ≈ 0,223) am **Bildrand geklemmt**: der Marker reicht nicht so hoch, die Kamera pinnt die Person
an den oberen Rand. Das ist Verhalten der Kamera, kein Fehler der App — die Insta360-App zeigt
dasselbe. Die Kamera **meldet die Komposition nie zurück** (es gibt keine 8318-Nachricht). Deshalb
prüft die Oberfläche das **Tracking-Rechteck selbst** und vergleicht es mit der Vorgabe.

Gemessen am Gerät (07.12.2026): bei Ziel `x 0,267 / y 0,447` sprang die Person-Box von
`0,400 / 0,191` auf `0,149 / 0,111` und pendelte sich mit ihrer Mitte bei **0,295 / 0,454** ein — die
angesagte Stelle, auf ein Hundertstel genau.

**Die Zustandszeile** sagt, was gerade gilt:

| Text | heißt |
|---|---|
| `Versatz aus.` | die Komposition ist nicht eingeschaltet |
| `Kein Versatz — die Kamera zentriert selbst.` | eingeschaltet, X und Y auf 0 |
| `Wartet auf das Deep Tracking (Rechteck muss stehen).` | noch kein Rechteck — erst Deep Tracking starten |
| `Stelle wird gesetzt …` | der Befehl ist raus, die Kamera hat noch nicht reagiert |
| `Hält {0} — die Kamera hat neu ausgerichtet ({1}× gesetzt).` | das Rechteck steht an der Stelle (`{0}` = Name, `{1}` = Zahl der Sendungen) |
| `Gesetzt: {0} ({1}×) — die Kamera hat noch nicht merklich neu ausgerichtet.` | der Befehl ist angenommen, das Rechteck hat sich aber noch nicht bewegt |
| `Die Kamera hat die Stelle nicht bestätigt — nächster Versuch in Kürze (nicht im Takt der Schleife, damit das Bild nicht ruckelt).` | ein Versuch ging daneben |

**Wiederholung mit wachsender Pause.** Ein misslungener Versuch wird **nicht** im Schleifentakt
wiederholt, sondern mit einer Pause, die von **0,6 s bis 4 s** wächst — sonst würde die Kamera bei
jedem Tick ihre eigene Regelung von vorn starten, und genau das ließ das Bild früher ruckeln. Der
Hinweis im Fenster sagt das: „Wirkt nur, während das Deep Tracking läuft. Die Stelle wird einmal
gesetzt; das Nachführen macht die Kamera mit ihrer eigenen Regelschleife — ein zweiter Regler auf
derselben Achse ließe das Bild wackeln." Ohne Tracking läuft nichts: es gibt dann kein Rechteck und
keine Person.

### Über den lokalen Steuer-Endpoint

`POST /api/patrol/start`, `/api/patrol/stop` und `/api/patrol/toggle` schalten die Fahrt (§19). In
`GET /api/status` stehen ihre Zustände als die Felder **`Patrol`** („Pendelt Slot 1 ↔ Slot 3 …",
fehlt, wenn die Fahrt aus ist) und **`TrackingOffset`** („X +0,15 / Y 0", fehlt ohne laufenden
Versatz) — so kann eine Regie „aus" von „das Feld kennt der Dienst nicht" unterscheiden.

### Stand der Prüfung

Beides ist durch **Unit-Tests** abgesichert (`tests/LunaBridge.Core.Tests/PatrolRunnerTests.cs`,
`TrackingOffsetTests.cs`): Geradlinigkeit und Zeitverlauf der Fahrt, Wenden und Verweilen, die
Richtung des Versatzes und die Wiederholung mit wachsender Pause.

**Beides ist am Gerät gemessen (07.12.2026).** Bei der Fahrt war die Frage, ob der Gimbal den
Stick-Stoß so annimmt, dass das Bild weich läuft — der lineare Zusammenhang **0,0688 °/s je
Stick-Einheit** ist gemessen. Beim Versatz war es die Reaktion der Kamera auf die Vorgabe: bei Ziel
`x 0,267 / y 0,447` siedelte sich die Boxmitte bei **0,295 / 0,454** ein — die Stelle links der Mitte
wird also auch links abgebildet, die Richtung ist damit belegt; und die obere Gitterreihe
(y ≈ 0,223) wird bei hoher Person am Bildrand geklemmt. Offen bleibt, ob das für jede Brennweite und
jede Personengröße gleich gilt — das sind Einzelmessungen, kein fertiges Ergebnis.

---

## 24. Instant-Replay am PC

Die letzten Sekunden der Kamera liegen im Speicher des Dienstes und lassen sich auf Knopfdruck als
Clip auf die Festplatte schreiben — ohne die Kamera anzufassen und ohne die Aufnahme zu unterbrechen.

### Einschalten

Der Puffer ist **standardmäßig aus** (er kostet Speicher, wer ihn nicht braucht, soll ihn nicht
zahlen). Der Dienst schaltet ihn mit zwei Schaltern ein:

| Schalter | Bedeutung |
|---|---|
| `--replay-seconds <n>` | Fensterlänge in Sekunden; `0` (Vorgabe) heißt **aus** |
| `--replay-dir <Ordner>` | Zielordner; Vorgabe ist `Clips` neben der Dienst-EXE |

Gepuffert werden die **codierten** Bilddaten (HEVC), nicht die dekodierten Bilder: 30 Sekunden sind
wenige Megabyte statt mehrerer Gigabyte. Beim Speichern wird nur neu verpackt, **nicht neu
kodiert** — der Clip ist Bit für Bit das, was die Kamera geliefert hat.

### Speichern

Drei Wege, dasselbe zu tun:

* Der Knopf **Replay speichern** im Block *Aufnahme* der App (sichtbar, sobald der Dienst mit Puffer
  läuft; ohne Puffer wird der Block gar nicht erst angezeigt).
* Das Tastenkürzel **`Strg+Umschalt+R`** (`Strg+R` allein schaltet weiterhin die Aufnahme um).
* `POST /api/replay/save` über den lokalen Steuer-Endpoint (§19) — z. B. von Stream Deck oder
  Companion.

Der Clip beginnt immer an einem **Schlüsselbild**, damit er ab dem ersten Bild dekodierbar ist. Der
Dateiname trägt den Speicherzeitpunkt (`Replay_2026-12-06_11-04-33.mp4`) — das ist, was man mit
„gerade eben" meint. Der Puffer wird beim Speichern **nicht geleert**: zwei Replays hintereinander
sind ein normaler Handgriff, das zweite darf nicht leer ausgehen.

Unter dem Knopf zeigt die App, wie viel gerade im Speicher liegt (`28,4 s / 41,2 MB gepuffert
(Fenster 30 s)`), den Pfad des zuletzt geschriebenen Clips — oder den Grund, warum der letzte
Versuch danebenging (z. B. „der Puffer ist leer", direkt nach einem Start).

### Stand der Prüfung

Der Puffer und der Remux sind durch **Unit-Tests** abgesichert
(`tests/LunaBridge.Core.Tests/ReplayBufferTests.cs`): Fenster und Byte-Deckel, der Schnitt am
Schlüsselbild, ein kürzerer Wunsch und ein Clip ohne Schlüsselbild (dann wird er als solcher
gekennzeichnet). Ein Test fährt den Remux **mit echtem ffmpeg** über die Testdatei und prüft die
Datei zurück (ffprobe erkennt HEVC 1280×720, ein vollständiger Decode-Lauf läuft durch).

**Mit einer echten Kamera wurde noch kein Replay ausgelöst** — das ist der nächste Messschritt.

---

## 25. Oberfläche, Farbwelt und Zurücksetzen

Kapitel 5 zeigt das Hauptfenster als Ganzes; dieses Kapitel erklärt die drei Anordnungen, die
Farbwelt und das Zurücksetzen im Einzelnen. Alle drei Layouts zeigen **dieselben Funktionen** — nur
anders geordnet —, und die Wahl wird gemerkt.

### Die drei Layouts

Umgeschaltet wird über die Auswahl **Oberfläche** (Tooltip „Anordnung der Oberfläche wechseln — alle
drei zeigen dieselben Funktionen"). Zur Wahl stehen **Assistent**, **Cockpit** und **Studio**.

**Assistent.** Die drei häufigsten Griffe stehen groß vorn:

| Knopf | Untertitel | Wirkung |
|---|---|---|
| **Aufnahme starten** | auf die Karte der Kamera | startet die Aufnahme in der Kamera; während sie läuft, steht dort **Aufnahme beenden** mit dem Untertitel „läuft — hier beenden" |
| **Letzte Sekunden sichern** | Instant-Replay vom laufenden Bild | schreibt die letzten Sekunden als Clip auf die Festplatte (§24) |
| **Kopf ausrichten** | zentrieren, wecken oder Preset anfahren | führt zu den Kopf-Funktionen |

Darüber meldet eine **Begrüßungszeile** den Kamerazustand: `Kamera wird geprüft …`, `Kamera {0} ist
startklar — Bild läuft mit {1}.`, `Kamera {0} ist verbunden — das Bild steht noch aus.` oder
`Kamera {0} ist nicht verbunden — „WLAN verbinden" liegt unter „Mehr".` Alles Weitere — Kopf,
Presets, Bildweg, Verbindung, Diagnose, Protokoll — steckt im aufklappbaren Bereich
**„Mehr — Kopf, Presets, Bildweg, Verbindung, Diagnose"**.

**Cockpit.** Die volle Übersicht mit den Reitern **Kamera**, **Bild**, **Diagnose** und
**Protokoll**.

**Studio.** Regler links, große Vorschau rechts.

Der Aufbau der einzelnen Bereiche steht in Kapitel 5; Pendelfahrt und Tracking-Versatz — beides im
Reiter **Kamera** (im Assistenten unter „Mehr") — in Kapitel 23.

### Farbwelt

Ein Knopf mit dem Tooltip **„Farbwelt umschalten (aktuell: …)"** stellt die Farbwelt um; die drei
Werte heißen **Wie Windows** (folgt der Windows-Einstellung), **Hell** und **Dunkel**. In der
dunklen Farbwelt werden die **Windows-Titelleisten mitgefärbt** — sonst säße über einem dunklen
Fenster ein heller Streifen. Die Farbwelt wird **vor dem ersten Fenster** angewandt, damit beim
Start nichts weiß aufblitzt.

### Zurücksetzen je Einstellungsfenster

Jedes Einstellungsfenster hat einen Knopf **Zurücksetzen**. Er fragt zuerst zurück: „Alle Felder in
diesem Fenster auf die Vorgabewerte zurücksetzen? Die Kopplung mit der Kamera bleibt erhalten." Nach
dem Bestätigen steht im Protokoll „Felder auf die Vorgabewerte gestellt — noch nicht gespeichert."

* Zurückgesetzt werden **nur die Felder des jeweiligen Fensters** — nicht die anderen.
* **Die Kopplungsgeheimnisse bleiben erhalten**: der WLAN-Schlüssel, die gekoppelte Kamera und der
  ausgewählte Adapter werden nicht angetastet.
* Geschrieben wird **erst mit „Speichern"** — ein versehentliches Zurücksetzen lässt sich also noch
  verwerfen.

---

LunaBridge ist ein unabhängiges Projekt, nicht mit Insta360 (Arashi Vision Inc.) verbunden.
„Insta360“ und „Luna“ sind Marken von Arashi Vision Inc. und werden hier nur zur Bezeichnung
verwendet. Lizenz: Apache-2.0.
