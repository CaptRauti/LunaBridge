# LunaBridge am Stream Deck

Ein eigenes Stream-Deck-Plugin, das den LunaBridge-Client über dessen HTTP-Steuerendpunkt
(`http://127.0.0.1:17823/api/…`) bedient — Aufnahme, Deep Tracking, Pendelfahrt, Instant-Replay,
die Presets 1–6, eine Statuskachel und den Start des Clients.

**Anleitungen für Anwender** (Installation und die sieben Tasten) liegen daneben in sieben Sprachen:
[English](README.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) ·
[Italiano](README.it.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md).
Diese Datei hier ist die Entwicklerseite: Bauen, Testen, Freigeben.

## Installation (Entwicklerseite)

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1
```

Das Skript kopiert `com.lunabridge.control.sdPlugin` nach
`%APPDATA%\Elgato\StreamDeck\Plugins\` und startet die Stream-Deck-App neu.

**Der Neustart ist nicht optional:** Stream Deck liest den Plugins-Ordner nur beim Start.
Danach taucht in der App die Kategorie **LunaBridge** mit den sieben Aktionen auf.

Das Skript beendet die App und ihren Node-Host **vor** dem Kopieren. Ohne das ist der
Zielordner gesperrt, `Remove-Item` bricht ab und lässt ihn halb geleert zurück — genau das ist beim
ersten Versuch passiert. Der Zielordner wird deshalb mit Wiederholungen und Prüfung gelöscht, statt
sich auf einen einzelnen `Remove-Item` zu verlassen.

## Tasten

| Taste | Wirkung | Zustandsbild |
|---|---|---|
| **Aufnahme** | Aufnahme starten/stoppen | rot, solange die Kamera aufnimmt |
| **Tracking** | Deep Tracking an/aus | blau, solange Tracking läuft |
| **Pendel** | Pendelfahrt an/aus | gelb, solange sie läuft |
| **Replay** | Instant-Replay speichern | blinkt 2 s |
| **Preset 1–6** | Position abrufen | — (Preset-Nummer im Eigenschaftsfenster) |
| **Status** | reine Anzeige | Titel `86% REC TRK`, Warnbild bei Akku < 15 % oder wenn die Kamera nicht verbunden ist |
| **Luna** | Client-Fenster nach vorn holen; startet den Client, wenn er nicht läuft | — (Pfad im Eigenschaftsfenster) |

Klick auf eine Aktion in der App öffnet rechts das Eigenschaftsfenster: dort stehen **Endpoint**
(Vorgabe `http://127.0.0.1:17823`) und **Client-Pfad** (global für alle Tasten) sowie die
Preset-Nummer.

Zustand und Titel kommen aus dem laufenden Betrieb: das Plugin liest den Endpunkt zügig nach jedem
Tastendruck und danach im Sekundentakt, solange eine Aktion sichtbar ist. Ist der Client nicht
erreichbar, wird der Statusknopf grau und die Titel bleiben stehen.

## Testen ohne Kamera

```bash
cd com.lunabridge.control.sdPlugin
node test/plugin.test.js
```

Der Test fährt einen Mock-Endpunkt und einen WebSocket-Server, der die Stream-Deck-App spielt, und
prüft alle Sendepfade und Zustandswechsel. Er rührt Kamera und Dienst nicht an.

## Dateien

```
com.lunabridge.control.sdPlugin/
  manifest.json          Aktionen, Zustände, Nodejs-Laufzeit, Eigenschaftsfenster
  bin/plugin.js          Host: WebSocket der App <-> HTTP-Polling des Clients
  bin/focus.ps1          holt das Fenster eines laufenden Clients nach vorn
  ui/inspector.html      Eigenschaftsfenster
  imgs/                  Symbole, **nur PNG** (72 px und @2x 144 px)
  test/plugin.test.js    Integrationstest gegen den Mock
icons/                   SVG-Quellen (gehören NICHT ins Plugin, s. u.)
make_icons.py            erzeugt die SVG-Quellen in icons/
install.ps1              kopiert das Plugin und startet die App neu
release.js               validiert und baut die .streamDeckPlugin-Datei
```

**Die SVG-Quellen liegen bewusst außerhalb** von `com.lunabridge.control.sdPlugin`. Läge dort neben
`record.png` auch `record.svg`, meldet der Validator `multiple files named 'record' found` und greift
zum SVG — die Auflösung `imgs/actions/record` wäre dann nicht mehr eindeutig.

### Die Taste **Luna**

Sie verhält sich wie ein Taskbar-Klick auf die laufende App, nicht wie ein zweiter Start:

1. `bin/focus.ps1` sucht den Prozess `LunaBridge.Client`.
2. Läuft er **mit Fenster**, wird das Fenster wiederhergestellt und in den Vordergrund geholt
   (`ShowWindow` + `SetForegroundWindow`, notfalls über `AttachThreadInput` / `SwitchToThisWindow`,
   weil Windows sonst das Vordergrundrecht verweigert).
3. Läuft er **nicht**, startet das Plugin den Client. Der Pfad kommt aus dem Eigenschaftsfenster;
   ist dort keiner eingetragen, sucht es der Reihe nach
   `%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (Ziel des Installers) und
   `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. Findet es nichts, zeigt die Taste
   **`Pfad fehlt`** statt still nichts zu tun.
4. Läuft er **ohne Fenster** (ins Tray gelegt), passiert nichts — bewusst, damit keine zweite
   Instanz entsteht, die der laufenden die Kamera wegzieht.

Exitcodes von `focus.ps1`: `0` fokussiert, `3` läuft nicht (Aufrufer startet), `4` läuft ohne Fenster.

### Symbole neu erzeugen

```bash
python make_icons.py
# danach jedes imgs/**/*.svg mit Inkscape nach <name>.png (72 px) und <name>@2x.png (144 px)
```

## Hinweis zum Manifest

Der Block

```json
"CodePath": "bin/plugin.js",
"Nodejs": { "Version": "20" }
```

ist Pflicht. Fehlt `Nodejs`, schreibt die App `Plugin has no runnable` und startet den Host nicht —
die Aktionen erscheinen dann gar nicht.

Drei Dinge, die die App toleriert, der Validator aber nicht — ohne sie gibt es keine Freigabe:

| Feld | Regel | Beispiel |
|---|---|---|
| `UUID` | muss **im Manifest** stehen, nicht nur im Ordnernamen | `com.lunabridge.control` |
| `Version` | **vier** Teile, `major.minor.patch.build` | `1.0.0.0` |
| `States[].FontSize` | Zahl, kein String | `12` statt `"12"` |

## Freigabe (Release)

```bash
npm i -g @elgato/cli          # einmalig, offizielle CLI von Elgato
node release.js               # validieren -> packen -> Prüfsumme
node release.js --version 1.0.1.0   # vorher die Version setzen
```

Ergebnis: `dist/com.lunabridge.control.streamDeckPlugin` — **das ist der Installer.** Es braucht
kein eigenes Setup-Programm und keine Signatur: ein Doppelklick auf die Datei installiert das Plugin
in Stream Deck. Das Skript bricht ab, wenn die Validierung Fehler meldet, und baut dann nichts.

Die Datei wird an ein GitHub-Release gehängt, nicht ins Repo committet
(`tools/streamdeck/dist/` ist in `.gitignore`).

**Zwei Wege, das Plugin zu verbreiten:**

1. **GitHub-Release** — Datei anhängen, fertig. Läuft ohne Elgato-Konto.
2. **Elgato Marketplace** — am 08.12.2026 bewusst *nicht* beschritten; GitHub bleibt der Weg.
   Das ist keine Formalität: Node-Plugins müssen `@elgato/streamdeck` v2+ nutzen (DRM ist ab CLI 1.6
   standardmäßig an), alles muss englisch sein, `Author` muss die Maker-Organisation sein, die UUID ist
   vor der ersten Freigabe festzulegen und danach eingefroren; dazu App-Icon 288 × 288, Thumbnail
   1920 × 960, drei Galerie-Bilder und bei Hardware-Abhängigkeit ein Pflichtvideo. Der Maker-Vertrag
   lässt zusichern, dass man die Rechte hat, und stellt Elgato frei — bei einem Plugin, das einen
   undokumentierten Endpunkt einer fremden App steuert, ist das die eigentliche Abwägung, nicht die
   Checkliste. Freigabe 4–10 Werktage.

## Wohin die Datei gehört: `/releases/latest` ist für die App reserviert

Die Datei hängt an **dem App-Release, das die Startseite zeigt** (`v1.2.10`), nicht an einem eigenen
Release. Grund: `src/LunaBridge.Core/Update/UpdateChecker.cs` holt
`https://api.github.com/repos/CaptRauti/LunaBridge/releases/latest`, und GitHub gibt dort **nur den
neuesten Nicht-Pre-Release** zurück — ebenso der Download-Knopf in allen 24 READMEs.

Steht dort ein Plugin-Release, ergibt `LunaVersion.Normalize("streamdeck-v1.0.0")` den Wert `0.0.0`,
und `CheckLatestAsync` steigt mit `if (version == "0.0.0") return null` aus. Folge: **jeder installierte
Client bekommt still kein Update mehr angeboten**, ohne Fehler im Protokoll. Das ist die eigentliche
Falle an der Trennung der beiden Versionsreihen.

Also für jedes künftige Plugin-Release: entweder `prerelease: true` setzen (dann übergeht GitHub es
bei `latest`, wird aber im UI als „Pre-release" abgezeichnet) **oder** ein App-Release mitziehen.

Zusätzliche Assets am App-Release sind unschädlich: der Updater sucht erst exakt
`LunaBridge-{version}-win-x64.zip`, dann irgendein `-win-x64.zip`, und ignoriert alles andere.

Die Prüfsumme im Release-Text ist die des jeweiligen Builds. Sie ist **nicht** über mehrere Builds
reproduzierbar, weil das ZIP die Dateizeitstempel mitschreibt.
