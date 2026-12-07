# LunaBridge

[English](README.md) | **Deutsch**

Verwandelt eine **Insta360 Luna Ultra** in eine **Windows-Webcam** — über WLAN, ohne
Handy dazwischen. Bild **und** Kamerasteuerung vom PC: Gimbal, Zoom und Objektiv,
Belichtung und Weissabgleich, **Aufnahme**, **Deep Tracking**, Live-Vorschau.

Der Live-Stream der Kamera ist ein reverse-engineerter HEVC-Stream auf dem eigenen
WLAN-Access-Point der Kamera (`192.168.42.1`, TCP `6666`, UCD2-Framing). LunaBridge
verbindet sich mit diesem Stream und veröffentlicht ihn als **virtuelle Kamera** und als
**NDI-Quelle**. DirectShow-Konsumenten (OBS, das mitgelieferte ffmpeg, die meisten Win32-Capture-
Programme) und NDI-Empfänger (OBS über DistroAV, vMix, NDI Studio Monitor) sehen sie als normales
Aufnahmegerät. Programme, die **ausschließlich über
Media Foundation** aufnehmen (Chrome, die Windows-11-Kamera-App), brauchen den
Media-Foundation-Weg; siehe [Status](#status).

> Unabhängiges Projekt. Nicht mit Insta360 (Arashi Vision Inc.) verbunden, von dort
> weder unterstützt noch empfohlen. „Insta360" und „Luna" sind Marken der Arashi
> Vision Inc. und werden hier nur zur Identifikation genannt. Es wird kein
> Insta360-SDK verwendet.

<p align="center">
  <img src="docs/images/lunabridge-client.png" alt="LunaBridge unter Windows" width="640">
</p>

## Highlights

**Die Luna Ultra als normale Windows-Webcam — über WLAN, ohne Handy dazwischen.**
Das Live-Bild der Kamera wird als virtuelle Kamera neu veröffentlicht; OBS, Teams, Zoom, die
Windows-Kamera-App und Chrome/Edge sehen sie als ganz normales Aufnahmegerät.
*Warum man das braucht:* Die Luna Ultra ist eine hervorragende Kamera — aber sie spricht sonst nur
mit der Insta360-Handy-App. LunaBridge macht daraus eine Kamera, die die Software erkennt, die Sie
ohnehin benutzen: keine Capture-Karte, kein HDMI, kein Handy.

**Feste Positionen, Tasten und Stream-Deck-Knöpfe.**
Sechs Presets je Kamera — Pan, Tilt, Zoomstufe und Objektiv in einem — mit `Strg+1` … `Strg+6` und
einem lokalen HTTP-Endpoint (`127.0.0.1`), den Stream Deck oder Bitfocus Companion direkt ansprechen.
*Warum man das braucht:* Die immer gleichen Einstellungen (Rednerpult, Totale, Kanzel) sollen auf
einen Druck sitzen, nicht auf ein Nachführen von Hand — und ein Regiepult neben dem Rechner soll den
Kopf bewegen können, ohne die Maus zu übernehmen.

**Aufnahme und NDI-Tally auf einen Blick.**
Roter Rahmen und `REC` am Vorschaubild, sobald die Kamera aufnimmt; grüner oder oranger Rahmen mit
`PROGRAM`/`PREVIEW`, sobald ein NDI-Empfänger (OBS DistroAV, vMix, TriCaster) das Bild abgreift.
*Warum man das braucht:* „Läuft die Aufnahme?" und „bin ich auf Sendung?" sind die zwei Fragen, bei
denen ein Blick reichen muss — nachgefragt wird zu spät.

**Akku, Karte und Temperatur in der Statuszeile.**
Die Kamera meldet ihre eigene Hardware: Ladestand, Netzbetrieb, freien Platz auf der Speicherkarte,
verbleibende Aufnahmezeit und Sensortemperatur. Gezeigt wird nur, was sie wirklich gemeldet hat —
„noch keine Meldung der Kamera" statt erfundener 0 % — und die Zeile wird orange, wenn der Akku
unter 15 % fällt, die Karte fast voll ist oder der Sensor heiß läuft.
*Warum man das braucht:* Der Akku stirbt mitten in der Sitzung, die Karte läuft voll — beides ist
vorhersehbar, die Kamera weiß es längst, sie sagt es am PC nur nie.

**Aufnahmen von der Karte holen, ohne sie herauszunehmen.**
Der Clip-Browser (**Aufnahmen…**) listet die Videos auf der Kamera-Speicherkarte — Datum, Länge und
Größe — und lädt sie direkt auf den Rechner, über den Dateidienst der Kamera im eigenen WLAN. Auf der
Karte wird dabei nichts verändert: kein Löschen, kein Überschreiben.
*Warum man das braucht:* Die Speicherkarte sitzt in der Kamera, und die Kamera hängt am Galgen — sie
herauszunehmen hieße: Aufnahme unterbrechen, Kamera abbauen, Karte suchen.

**Die letzten Sekunden sind nicht weg.**
Der Dienst hält die letzten Sekunden der Kamera im Speicher; ein Knopfdruck (**Replay speichern**,
`Strg+Umschalt+R`) schreibt sie als Clip auf die Festplatte — ohne die Kamera anzufassen und ohne die
Aufnahme zu unterbrechen. Geschnitten wird am Schlüsselbild, neu verpackt statt neu kodiert.
*Warum man das braucht:* Der beste Moment der Sitzung ist der, für den man nicht auf Aufnahme
gedrückt hat.

**Überkopf und Spiegel.**
`--flip` dreht das Bild um 180° für Galgen- und Überkopfmontage, `--mirror` spiegelt waagerecht;
die App kehrt die Pan/Tilt-Richtung passend um, damit „links" auch links bleibt.
*Warum man das braucht:* Eine hängende Kamera liefert sonst ein kopfstehendes Bild, und die
Steuerung läuft in die falsche Richtung.

**Komplette Kamerasteuerung vom PC.**
Gimbal (Pan/Tilt), Zoom-Leiste mit Objektivwahl (Weitwinkel 1–15×, Tele 4,5–22,5×), Tele-Fenster,
Belichtung und Weißabgleich, Aufnahme Start/Stop und Deep Tracking — alles aus dem Client.
*Warum man das braucht:* Der Kopf steht auf dem Schreibtisch oder Stativ, meist außer Reichweite.
Für jede Bildänderung hinlaufen — oder zum Handy greifen — ruiniert die Aufnahme.

**Die Aufnahme läuft auf der Kamera, nicht auf dem PC.**
Start/Stop aus dem Client; die Datei landet auf der Speicherkarte der Kamera, mit den dort
eingestellten Werten, und das Live-Bild läuft weiter (gemessen: unverändert ~30 fps).
*Warum man das braucht:* Sie behalten die kameraeigene Qualität und Stabilisierung, der PC hat keine
zusätzliche Aufnahmelast, und die Datei liegt dort, wo Sie sie erwarten.

**Deep Tracking, das man prüfen kann.**
Start/Stop wirkt wie der Druck auf den Joystick-Knopf an der Kamera, und die Live-Vorschau in der
App zeichnet das Tracking-Rechteck als roten Kasten ein.
*Warum man das braucht:* Sie sehen, ob der Tracker wirklich auf Ihrem Motiv sitzt — vor der
Aufnahme, nicht danach.

**Pendelfahrt und eine Stelle, die die Kamera selbst hält.**
Die Kamera pendelt weich zwischen zwei gespeicherten Positionen (Tempo und Halt je Ende einstellbar);
jeder Eingriff am Kopf und das Einschalten des Trackings halten die Fahrt an, derselbe Knopf setzt
fort. Beim Deep Tracking wird die verfolgte Person auf eine der **neun festen Positionen** der
Insta360-App gesetzt — oder auf jede Stelle, die Sie **in Bildanteilen** einstellen (`±0,45`, dieselbe
Komposition, ob weit oder tele) — und die **Kamera hält sie dort mit ihrer eigenen Regelschleife**.
Der PC gibt die Stelle einmal je Änderung vor; ein zweiter Regler auf derselben Achse war das, was das
Bild wackeln ließ.
*Warum man das braucht:* Ein festes Stativbild wird nach zwei Minuten langweilig, eine mittig gefolgte
Person ist die langweiligste Bildmitte der Welt, und eine Bauchbinde braucht eine freie Ecke. Alles
läuft ohne zweite Person am Kopf.

**Drei Layouts — eines für jede Aufgabe.**
*Assistent* stellt die drei Dinge nach vorn, die man in einer Sitzung wirklich tut (aufnehmen, letzte
Sekunden sichern, Kopf ausrichten) und klappt alles andere unter *Mehr*; *Cockpit* ist das volle
Brett mit Reitern für Kamera, Bild, Diagnose und Protokoll; *Studio* lässt die Steuerung links und ein
großes Vorschaubild rechts. Alle drei zeigen dieselben Funktionen, die Wahl wird gemerkt — ebenso die
**Farbwelt** (Wie Windows, Hell, Dunkel) samt dunkler Titelleiste.
*Warum man das braucht:* Wer am Rednerpult steht, will drei Knöpfe; wer im Regieraum sitzt, will alles
gleichzeitig auf dem Schirm; und ein dunkles Studio will ein dunkles Fenster.

**NDI-Ausgabe — jede Kamera ihre eigene NDI-Quelle.**
Jeder Dienst meldet sein Bild zusätzlich als NDI-Quelle im Netz an (`RECHNERNAME (LunaBridge)`);
OBS (DistroAV), vMix und jeder andere NDI-Empfänger greifen es direkt ab — ohne virtuelle Kamera,
ohne zweiten Stream von der Kamera, ohne Zusatzsoftware.
*Warum man das braucht:* NDI ist der Standard in der Live-Produktion, es ist ein zweiter,
unabhängiger Weg zum Bild auf derselben Maschine — und es kostet nichts, solange niemand zusieht:
ohne Empfänger kopiert der Dienst kein einziges Bild.

**Zwei Kameras, zwei Adapter, zwei Quellen.**
Jede Luna Ultra bekommt ihren eigenen WLAN-Adapter und ihren eigenen Dienst — zwei virtuelle Kameras
und zwei NDI-Geräte, die sich getrennt abgreifen lassen.
*Warum man das braucht:* zwei Perspektiven ohne Switcher und ohne zweiten PC.

**Schärferes Bild — am Dienst entschieden, im Betrieb umschaltbar.**
Dekodieren und Skalieren sind nicht mehr fest verdrahtet: `--upscale`, `--hwdec`, `--sharpen` und
`--denoise` schalten Lanczos-Skalierung, GPU-Dekodierung und kontrastadaptive Schärfe ein — und die
App stellt es pro Kamera um (**Erweitert → Bildqualität des Dienstes**) über eine Profilliste, die
zeigt, was *wirklich* läuft.
*Warum man das braucht:* Die Kamera liefert 720p über WLAN, und Teams/OBS skalieren das selbst —
billig. Einmal richtig skalieren, bevor das Bild überhaupt in der Anwendung ankommt, sieht besser
aus und kostet weniger CPU; die Dekodierung auf der GPU macht die CPU für den Rest der Maschine
frei.

**WLAN, das sich selbst heilt.**
Der Dienst verbindet sich beim Start selbst mit dem gespeicherten WLAN-Profil der Kamera und
wiederholt den Verbindungsversuch einmal pro Minute, solange kein Bild ankommt.
*Warum man das braucht:* Die Kamera darf lange nach dem PC eingeschaltet werden — Sie müssen die
Verbindung nicht beaufsichtigen und bekommen einen klaren Hinweis im Log statt eines stillen
schwarzen Bildes.

**Eine Sitzung, die sich selbst heilt.**
Kommen minutenlang keine Bilder, baut der Dienst die Sitzung von selbst neu auf; parkt der Kopf
(flaches, graues Bild), weckt er ihn wieder und startet Live neu.
*Warum man das braucht:* unbeaufsichtigter Betrieb — ein Stream, der sich erholt, statt eines
schwarzen Fensters, das man erst bemerken muss.

**Hilfe, die ohne Internet funktioniert.**
Der Knopf **Hilfe** in der App öffnet eine Kurzanleitung in sechs Schritten mit WLAN-Hilfe und
Fehlersuche.
*Warum man das braucht:* Solange Sie im WLAN der Kamera sind, haben Sie kein Internet — die Hilfe
muss lokal sein.

**Eine Datei für den Support.**
**Logs exportieren (ZIP)** sammelt GUI-Log, Einstellungen, den Status beider Kameras,
Adapter- und Netzwerkdaten und die Dienst-Logs in einer einzigen Datei.
*Warum man das braucht:* ein Anhang statt zehn Rückfragen.

**Kein .NET nötig, eine UAC-Abfrage.**
Das Paket bringt seine Laufzeit mit; `Install.cmd` braucht eine einzige UAC-Abfrage.
*Warum man das braucht:* Es läuft auf einem frischen Windows.

**Frei und offen.**
Apache-2.0, kein Insta360-SDK, kein Konto, keine Telemetrie.

## Herunterladen und installieren

Windows 10 2004+ bzw. Windows 11, 64 Bit. **Kein .NET nötig** — das Paket bringt
seine Laufzeit mit.

1. `LunaBridge-<Version>-win-x64.zip` aus dem
   [neuesten Release](https://github.com/CaptRauti/LunaBridge/releases/latest) laden.
2. In einen dauerhaften Ordner entpacken und **`Install.cmd`** starten (eine UAC-Abfrage).
3. PC mit dem WLAN der Kamera verbinden (`Luna Ultra … OSC`) und den
   **LunaBridge-Client** starten — oder dort **WLAN verbinden** drücken. Ist die Kamera schon
   ein gespeichertes WLAN-Profil, verbindet sich der Dienst beim Start von selbst und schreibt
   das Ergebnis ins Protokoll.

> **Wichtig: eine eigene WLAN-Verbindung pro Kamera.** LunaBridge bindet sich an **einen**
> WLAN-Adapter (`--if-index`) und hält dessen Verbindung zum Kamera-Access-Point dauerhaft.
> Nimm dafür einen **zweiten** Adapter (USB-WLAN-Stick) und lass ihn ausschließlich für die
> Kamera arbeiten. Wer den einzigen WLAN-Adapter des PCs zum Koppeln benutzt, verliert dessen
> Internetverbindung: Windows kann auf einem Adapter nicht gleichzeitig im Heim-/Büro-Netz und
> im Kamera-Netz sein. Siehe [Zwei Kameras, zwei Adapter](#zwei-kameras-zwei-adapter).

Danach in den Programmen die Kamera wählen:

| Programm | Gerät |
| --- | --- |
| Teams, Kamera-App, Chrome/Edge | `LunaBridge (Windows virtuelle Kamera)` (Media Foundation) |
| OBS, ffmpeg, ältere Win32-Programme | `LunaBridge Virtual Camera` (DirectShow) |
| OBS (DistroAV), vMix, NDI Studio Monitor | `RECHNERNAME (LunaBridge)` — bei Kamera 2 `RECHNERNAME (LunaBridge 2)` (NDI; Voraussetzung ist die kostenlose NDI-Runtime, siehe [NDI-Ausgabe](#ndi-ausgabe)) |

Im Client: **Logs exportieren (ZIP)** sammelt GUI-Protokoll, Einstellungen, Status beider
Kameras, Adapter-/Netzangaben und die Dienst-Protokolle in eine Datei für Supportfälle.
**Beim Start nach Updates suchen** (mit *Jetzt prüfen*) holt neue Fassungen von GitHub,
**Deinstallieren** entfernt Dienst und virtuelle Kamera wieder. Die Option
**Kopf live bewegen, während der Regler gehalten wird** lässt den Gimbal direkt mit dem Regler
mitfahren — ohne sie fährt er erst beim Loslassen auf die Position.

**WLAN ohne Handarbeit (1.1.5/1.1.6):** Der Dienst **verbindet sich beim Start selbst mit dem
gespeicherten WLAN-Profil der Kamera** und protokolliert das Ergebnis — schlägt es fehl, steht
ein klarer Hinweis im Protokoll statt eines stillen schwarzen Bildes. **Solange kein Bild ankommt,
wiederholt er den Join jede Minute** (1.1.6): die Kamera darf also später eingeschaltet werden,
der Dienst holt sie sich selbst. **WLAN verbinden** im
Client macht dasselbe auf Knopfdruck (z. B. nachdem die Kamera aus war), und **Hilfe** öffnet
eine Kurzanleitung direkt in der App — sechs Schritte zum Bild, WLAN-Hilfe, Fehlersuche — mit
Knopf zur vollständigen PDF. Das funktioniert auch im Kamera-WLAN, wo es kein Internet gibt.

**Kamera vom PC steuern (1.1.13/1.1.14):** Der Client bedient die **Kamera** über den Dienst, nicht
über die App der Kamera. **Gimbal** (Schwenk/Neige, mit der Option oben), **Zoom-Leiste mit
Objektivwahl** (Weitwinkel 1–15×, Tele 4,5–22,5×) und ein **Tele-Fenster**, das die Telelinse aus dem
Stream herausschneidet (1.1.13). **Aufnahme starten/stoppen** läuft **in der Kamera mit den dort
eingestellten Werten**, und **das Live-Bild läuft während der Aufnahme weiter** (gemessen: unverändert
~30 fps); die Datei bleibt auf der Karte der Kamera, die App zeigt ihren Namen (1.1.14). **Deep
Tracking starten/stoppen** wirkt wie ein Tastendruck am Joystick der Kamera, und die **Live-Vorschau
in der App** zeigt das Bild mit dem Tracking-Rechteck als roten Rahmen darüber (1.1.14).

Die Dateien sind nicht signiert, SmartScreen warnt deshalb einmal — das ist erwartet.
Schritt-für-Schritt-Anleitung, Diagnose und Deinstallation:
[Installationsanleitung](packaging/install/README-INSTALL.md) · [English](packaging/install/README-INSTALL.en.md).
Vollständige Bedienungsanleitung (Installation bis Deinstallation, jedes Fenster, jede Meldung):
[**Bedienungsanleitung (PDF)**](docs/Bedienungsanleitung.pdf) · [**User Manual (PDF, English)**](docs/User-Manual.pdf) —
beide liegen auch im Release-Archiv und neben dem Client in `help\`.

Das Release-Archiv selbst bauen:

```powershell
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.2.8
```

## Zwei Kameras, zwei Adapter

Jede Luna Ultra bekommt **einen eigenen WLAN-Adapter** und **einen eigenen Dienst**. Beide
Kameras sind im Netz unter `192.168.42.1` erreichbar — unterscheidbar sind sie nur über den
Adapter (`ifIndex`), an den der Dienst gebunden ist.

1. Ersten Adapter mit der ersten Kamera verbinden, `Install.cmd` ausführen (Kamera 1 →
   virtuelle Kamera `LunaBridge Virtual Camera`).
2. Zweiten Adapter mit der zweiten Kamera verbinden, dann
   [`scripts/install-lunabridge2.ps1`](scripts/install-lunabridge2.ps1) **erhöht** starten
   (Kamera 2 → `LunaBridge 2 Virtual Camera`).
3. Im LunaBridge-Client oben die Kamera wählen: die Zeile **WLAN-Adapter** zeigt, auf welchem
   Netz *diese* Kamera sitzt (`WLAN 4 (ifIndex 46)`), damit zwei Kameras nicht verwechselt
   werden.

Teilen sich zwei Kameras einen Adapter, schlägt das Koppeln fehl oder die Videoverbindung
bricht ab — jede Kamera braucht ihre eigene Verbindung.

## NDI-Ausgabe

Jeder Dienst meldet sein Bild zusätzlich als **NDI-Quelle** im Netz an — ohne Zusatzsoftware und
ohne einen zweiten Stream von der Kamera:

    RECHNERNAME (LunaBridge)        Kamera 1
    RECHNERNAME (LunaBridge 2)      Kamera 2

Der Name vor der Klammer ist der Windows-Rechnername; er kommt von der NDI-Runtime, nicht von
LunaBridge. Voraussetzung ist die kostenlose NDI-Runtime (NDI 5 oder 6, von ndi.video) auf dem
Rechner, auf dem der Dienst läuft; fehlt sie, läuft der Dienst unverändert weiter und die Zeile
**NDI:** im Client meldet `runtime not found` — daneben öffnet ein Knopf
**NDI-Runtime herunterladen** die offizielle Seite. Ohne Empfänger kopiert der Dienst kein
einziges Bild und sendet nichts — der Ring wird erst gelesen, wenn sich ein Empfänger verbindet.
`--no-ndi` schaltet die Ausgabe ab, `--ndi-name` benennt sie um (Installer: `-NoNdi`, `-NdiName`).
Details: Handbuch Abschnitt 17. NDI-Empfänger suchen im normalen LAN/WLAN — nicht im isolierten
Kamera-AP-Subnetz `192.168.42.0/24`.

## Bildqualität (Hochskalieren, GPU-Dekodierung, Schärfe)

Entwurf, Messungen und was bewusst nicht gebaut wurde: [`docs/design/upscaling-and-image-quality.md`](docs/design/upscaling-and-image-quality.md).

Die Kamera liefert 720p über WLAN; der Dienst dekodiert HEVC und schreibt NV12-Bilder in den
gemeinsamen Ring, aus dem die virtuelle Kamera und NDI lesen. **Wie** das passiert, ist eine
Einstellung des Dienstes und kein fest verdrahteter Pfad:

| Schalter des Dienstes | Werte | Vorgabe |
|---|---|---|
| `--upscale` | `off`, `cpu`, `cuda`, `vulkan` | `off` (= bisheriges Verhalten) |
| `--upscale-algo` | `lanczos`, `ewa_lanczos`, `bicubic`, `bilinear`, `spline`, `nearest` | `lanczos` |
| `--hwdec` | `off`, `cuda` | `off` |
| `--sharpen` / `--sharpen-strength` | `off`, `cas`, `unsharp` / `0.1 … 2.0` | `off` / `0.5` |
| `--denoise` | `off`, `hqdn3d` | `off` |
| `--width` / `--height` | angesagte Geometrie (Ring, virtuelle Kamera, NDI) | `1280` / `720` |

**Praxishinweis zu `--hwdec cuda`:** Bei Hardware-Decoding werden die decodierten Bilder vor dem
Shared-Memory-Ring `LunaBridgeFrames` und NDI aus dem VRAM zurück in den System-RAM kopiert
(`hwdownload`). Auf einer schwachen iGPU muss diese GPU-Readback bei zwei Kameras doppelt über dieselbe
PCIe-Strecke laufen — für 720p30 kann reines CPU-Decoding (`off`) daher geringere Bus-Last und
stabilere Frameraten liefern als `--hwdec`.

Alles passiert im ffmpeg-Kindprozess (die `-vf`-Kette und die hwaccel-Optionen). Keine neue native
Abhängigkeit, kein GPU-Speicher im Ring: ffmpeg schreibt weiterhin genau ein NV12-Bild der
Zielgröße nach `pipe:1`.

**Die Vorgaben ergeben Zeichen für Zeichen das bisherige Verhalten.** Ein Unit-Test vergleicht die
komplette Argumentliste von `VideoPipelineOptions.Default` mit der früher fest verdrahteten, damit
„nichts ausgewählt" das Bild nicht still verändern kann.

### Was es bringt (gemessen auf dem Entwicklungsrechner, HEVC 720p → 1080p, CPU-Zeit pro Bild)

| Pfad | CPU/Bild |
|---|---|
| Durchreichen 720p (ohne Skalierung) | ~1,2 ms |
| CPU `scale` bilinear *(der alte Pfad)* | 4,4 ms |
| CPU `scale` lanczos | 5,4 ms |
| CUDA `scale_cuda` lanczos (+ Hoch-/Herunterladen) | 0,9 ms |
| NVDEC-Dekodierung + `scale_cuda` | 0,53 ms |
| Software-Dekodierung + CPU-Lanczos | 8,5 ms |

Zwei ehrliche Anmerkungen. Hochskalieren erfindet keine Details — die Quelle bleibt 720p, und der
Gewinn ist *ein* guter Skalierungsschritt mit Lanczos statt eines zweiten, billigen in Teams oder
OBS, dazu CAS-Schärfe gegen die Weichheit, die die WLAN-Kompression hinterlässt. Und 1440p/2160p
machen das Bild größer, nicht besser.

### Umstellen

* **In der App:** **Erweitert → Bildqualität des Dienstes**, Profil wählen, **Anwenden**. Der Knopf
  ruft `Set-LunaBridgeQuality.ps1` auf; das Skript schreibt nur die Qualitätsflags in die
  Dienst-Registrierung (`sc.exe config`) und startet den Dienst neu. Die Registrierung der
  virtuellen Kamera bleibt unangetastet — ein Neuanlegen hinterließe Doppel-Einträge in Teams und
  Zoom. Die Statuskarte zeigt unter **Bildqualität:** das, was der Dienst meldet; ein zu alter
  Dienst kennt das Feld nicht, meldet nichts, und die App sagt das, statt zu raten.
* **Im Terminal:**
  `powershell -ExecutionPolicy Bypass -File Set-LunaBridgeQuality.ps1 -Upscale cuda -Hwdec cuda -Width 1920 -Height 1080`
  — `-ResetQuality` entfernt alle Flags, `-DryRun` druckt nur, `-NoRestart` schreibt ohne Neustart.
* **Bei Installation und Update:** `Install-LunaBridge.ps1` nimmt dieselben Schalter (`-Upscale`,
  `-UpscaleAlgo`, `-Hwdec`, `-Sharpen`, `-SharpenStrength`, `-Denoise`, `-Width`, `-Height`); ein
  Update ohne diese Schalter behält, was der Dienst schon hatte.

Windows fragt für das Profil nach Rechten (UAC), weil die Dienst-Registrierung in
`HKLM\SYSTEM\CurrentControlSet\Services` liegt. Dort liegt auch das Profil — es übersteht Updates
und verschwindet beim Deinstallieren mit dem Dienst.

### Warum die virtuelle Kamera mitzieht

`--width/--height` war früher eine Falle: Ring und DirectShow-Filter waren auf 1280x720 verdrahtet,
ein größerer Ring bedeutete also, dass jedes Bild als verschobener Ausschnitt gelesen wurde
(diagonale Treppen, Geisterbilder, Chroma in der Luma-Ebene = Graustufen). Sowohl der
DirectShow-Filter als auch die Media-Foundation-Quelle lesen die Geometrie jetzt aus dem
**Ring-Header** und sagen genau das an, was der Dienst erzeugt — mit Rückfall auf 1280x720, solange
kein Ring läuft.

## Warum das überhaupt geht

Die Kamera spricht ihr eigenes Bluetooth- und WLAN-Protokoll. Was dieses Projekt baut,
ist die **Windows-Seite**: ein Hintergrunddienst, der die Kamerabindung hält, und ein
Gerät für die virtuelle Kamera, das sie konsumiert.

## Aufbau

```
[Luna Ultra] --BLE (BE80/81/82)--> [Dienst]   Aufwecken / Pairen / WLAN-Zugangsdaten entschlüsseln
[Luna Ultra] --WLAN-AP 192.168.42.x--> [Dienst]  TCP 6666: UCD2-Handshake + Live
                                          |
                                UCD2-Demux -> HEVC Annex-B Access Units
                                          |
                                Dekodieren (ffmpeg-Kindprozess: CPU oder NVDEC) ->
                                NV12-Bilder, optional Lanczos-Skalierung + CAS-Schaerfe
                                          |
                                Shared-Memory-Ringpuffer  <----+
                                                                 |
[OBS / Zoom / Chrome] --enumerate--> [DirectShow-Filter-DLL]  liest Frames, stellt Aufnahmegerät bereit
```

* **Dienst** — der Erzeuger. Hält die Funkverbindung, macht den UCD2-Handshake,
  demuxt Typ-1-Medienframes, dekodiert und schreibt Frames in einen
  Shared-Memory-Ringpuffer. Läuft als Windows-Dienst — die Kamera steht also bereit,
  bevor irgendeine Anwendung startet.
* **Filter für die virtuelle Kamera** — ein schlanker DirectShow-Source-Filter,
  registriert per `regsvr32`. Er läuft im Prozess der konsumierenden Anwendung und
  liest die Frames aus dem Ringpuffer. Das ist dasselbe Modell, das OBS Virtual Camera
  verwendet — deshalb taucht die Kamera in jedem DirectShow-Konsumenten auf.
* **Videopfad** — Das Dekodieren läuft in einem ffmpeg-Kindprozess, konfiguriert über
  `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`). Seine Schalter sind Einstellungen des
  Dienstes (`--upscale`, `--hwdec`, `--sharpen`, `--denoise`, `--width/--height`); die Vorgaben
  ergeben genau den früheren, fest verdrahteten Pfad — ein Unit-Test prüft das. Die App stellt sie
  in *Erweitert → Bildqualität des Dienstes* über `Set-LunaBridgeQuality.ps1` um.
* **Steuerkanal** — eine Named Pipe (`lunabridge-control`) mit einem kleinen
  JSON-Befehlssatz (Live starten/stoppen, Status, Gimbal-Winkel). Die WPF-Oberfläche
  ist nur ein schmales Frontend über dieser Pipe; alles funktioniert auch ohne GUI.

**Netzwerk:** Ein **zweiter, dedizierter WLAN-Adapter** verbindet sich mit dem
Kamera-AP und trägt die Route `192.168.42.0/24`, damit der Hauptadapter Internet und
LAN behält.

## Status

| Phase | Umfang | Stand |
| --- | --- | --- |
| 0 | UCD2-Codec, Checksumme, Mock-Kamera-Server, Protokolltests | ✅ fertig |
| 1 | BLE-Bootstrap (Aufwecken, P-256/AES-GCM-Handshake, WLAN-Zugangsdaten) | ✅ verifiziert (echte Kamera) |
| 2 | WLAN-Beitritt am 2. Adapter + TCP-Session | ✅ verifiziert (echte Kamera) |
| 3 | Live-Start, HEVC-Demux, Abgleich mit der echten Kamera | ✅ verifiziert (echte Kamera) |
| 4 | Decode in Frames, Shared-Memory-Ring | ✅ verifiziert (echte Kamera, 720p30) |
| 5 | DirectShow-Filter für die virtuelle Kamera | ✅ verifiziert (echte Kamera, ffmpeg-Capture) |
| 6 | Dienst-Paketierung, Konfiguration, Steuerkanal | ✅ installierter Windows-Dienst, Live 720p30 |
| 7 | GUI-Überarbeitung, Auto-Live beim Verbinden, Gimbal-Regler, Installer | ✅ fertig (Paket 0.1.0 veröffentlicht) |
| 8 | Zweite Kamera (eigener Dienst je Adapter), Log-Export (ZIP), Auto-Update, Deinstallation aus der GUI, Live-Regler | ✅ fertig (Paket 1.1.0) |
| 9 | WLAN-Auto-Verbindung beim Dienststart, WLAN-Reconnect-Knopf, Hilfe in der App, Handbücher als PDF im Archiv | ✅ fertig (1.1.5) |
| 10 | WLAN-Join im Betrieb jede Minute wiederholen, solange kein Bild ankommt (Kamera später einschaltbar) | ✅ fertig (1.1.6) |
| 11 | Bildfehler aus der virtuellen Kamera: Dienst skaliert auf die Ringgröße, Filter prüft den Ring-Header und liefert schwarz statt eines versetzten Bildes | ✅ fertig (1.1.7) |
| 12 | Stillstand behebt sich selbst: kommen minutenlang keine Frames, baut der Dienst die Sitzung selbst neu auf | ✅ fertig (1.1.8) |
| 13 | Installer: `-WlanSsid` mit Leerzeichen nimmt Kamera 1 den Dienst nicht mehr, und `--if-index` überlebt die Dienst-Registrierung | ✅ fertig (1.1.9) |
| 14 | Seitenverhältnis-treue Skalierung in den Ring (schwarze Balken statt gestrecktem Bild) | ✅ fertig (1.1.10) |
| 15 | BLE-Kopplung läuft durch statt mit `error` abzubrechen | ✅ fertig (1.1.11) |
| 16 | Adapterbindung überlebt den Neustart (Interface-GUID statt Adapternummer) | ✅ fertig (1.1.12), nachgebessert in 24 |
| 17 | Zoom-Leiste und Objektivwahl (Weitwinkel 1–15×, Tele 4,5–22,5×), Tele-Fenster | ✅ fertig (1.1.13) |
| 18 | Kamera vom PC steuern: Aufnahme, Deep Tracking, Live-Vorschau in der App und der Dateiname einer Aufnahme | ✅ fertig (1.1.14) |
| 19 | Virtuelle Kamera überlebt den Dienst-Neustart (der stehende Ring wird ersetzt statt das Gerät zu verlieren) | ✅ fertig (1.1.15) |
| 20 | NDI-Ausgabe: Jeder Dienst meldet sein Bild als eigene NDI-Quelle an (OBS/DistroAV, vMix) | ✅ fertig (1.1.15) |
| 21 | Bildqualität am Dienst: `--upscale`/`--hwdec`/`--sharpen`/`--denoise`, Geometrie aus dem Ring-Header, Profile in der App | ✅ fertig (1.2.3) |
| 22 | Studio-Steuerung: sechs PTZ-Presets (App, `Strg+1`–`Strg+6`, `/api/preset/*`), `--flip`/`--mirror`, Aufnahme- und NDI-Tally-Rahmen | ✅ fertig (1.2.4) |
| 23 | Hardware-Telemetrie: Akku, Ladebetrieb, SD-Platz, Restaufnahmezeit und Temperatur in der Statuszeile und in `/api/status` | ✅ fertig (1.2.4) |
| 24 | Adapterbindung, zweite Runde: der Link löst die Interface-GUID vor **jedem** Verbindungsversuch neu auf (gemessen 2026-12-05: derselbe Stick von ifIndex 19 auf 20, Link tot bis zum Dienst-Neustart), ein `--if-index` ohne WLAN-Adapter wird abgelehnt statt mit „Ein ungültiges Argument" zu sterben | ✅ fertig (1.2.4) |
| 25 | Profilbindung im Einrichtungsassistenten: **Profil nur auf diesen Adapter binden** schreibt das Kamera-WLAN-Profil exklusiv auf den gewählten Adapter (`interface=`, `user=all`, `autoSwitch=false`) und räumt es von allen anderen Funkadaptern ab (gemessen 2026-12-05: der Internet-Adapter hat danach kein Luna-Profil mehr, beide Streams wieder 30 fps) | ✅ fertig (1.2.4) |
| 26 | Wi-Fi-Direct-Virtualadapter stehen nicht mehr in der Adapterauswahl (sie melden sich als WLAN, können aber kein Profil tragen), und die Profilbindung räumt relativ zum **gewählten** Adapter auf statt zur gespeicherten GUID — sonst behielt der zuletzt gebundene Adapter das Kamera-Profil | ✅ fertig (1.2.4) |
| 27 | Die Geometrieschalter wirken mit eigenem Knopf **Geometrie anwenden** (vorher schrieben sie nichts, bis der Anwenden-Knopf des Qualitätsblocks gedrückt wurde — das las sich wie „keine Funktion"), und ein benannter Preset-Slot schließt die App nicht mehr (ein `{}` im Formatmuster warf beim Zeichnen) | ✅ fertig (1.2.5) |
| 28 | Clip-Browser: der Knopf **Aufnahmen…** listet die Videos auf der Kamera-Speicherkarte (`GET_FILE_LIST` cmd 13 über die **laufende** Dienst-Sitzung, `.mp4` + `.lrv` zu einer Aufnahme zusammengefasst), holt die Größe per Range-Kopf (`HEAD` antwortet `405`), lädt nacheinander über den Dateidienst der Kamera und lässt eine abgebrochene Datei als `.part` stehen, statt eine halbe MP4 als fertig auszugeben (gemessen 06.12.2026: 53,4 MB byte-genau, `cmd 38` schwieg → Datum aus dem Dateinamen) | ✅ fertig (1.2.6) |
| 29 | Pendelfahrt und Tracking-Versatz: weiche Fahrt zwischen zwei Preset-Slots (100-ms-Schritte aus der tatsächlichen Zeit, Zwangspause verworfen, Fahrt hält bei Eingriff und beim Einschalten des Trackings an) und ein Kompositions-Versatz in **Bildanteilen** (±0,45) beim Deep Tracking (`/api/patrol/*`, `Patrol`/`TrackingOffset` in `/api/status`) | 🟡 Pendelfahrt am Gerät gemessen (06.12.2026: Kopf fährt stetig 0 ↔ 47° in ~9 s = 6°/s, 3 s Halt an beiden Enden, Zyklus 22 s, `/api/patrol/start` und `/stop` je `200`) — Tracking-Versatz in 1.2.8 **neu gebaut**: die Stelle wird nicht mehr von einer Winkel-Schleife im Client nachgeführt (das ruckelte), sondern der Kamera selbst vorgegeben (`cmd 244 SET_PRESET_COMPOSITION`, ein Punkt für die **Mitte** der Person plus der Marker der App `0,0591 × 0,1051`), die sie mit ihrer eigenen Regelschleife hält; neun feste Positionen wie in der App, freie Regler in Bildanteilen; am 07.12.2026 am Gerät gemessen (Ziel `0,267/0,447` → Boxmitte `0,295/0,454`, obere Reihe bei hoher Person am Bildrand geklemmt) (1.2.8) |
| 30 | Instant-Replay am PC: die letzten Sekunden liegen im Speicher des Dienstes und werden auf Knopfdruck als Clip geschrieben (`--replay-seconds`, Knopf **Replay speichern** oder `Strg+Umschalt+R`, `POST /api/replay/save`, `Replay` in `/api/status`); Remux nach MP4/hvc1 ohne Neukodieren | ✅ am Gerät ausgelöst (06.12.2026, `--replay-seconds 15`): der Clip hat 14,95 s / 448 Frames und dekodiert fehlerfrei (hvc1, 1280×720, 29,97 fps); dabei ein Fehler in der Pufferlogik gefunden und behoben — `Take()` begann am neuesten Keyframe statt am ältesten im Fenster, der Clip enthielt dadurch nur 0,0 s bzw. 1,3 s (1.2.8) |

| 31 | Oberfläche: drei Layouts (**Assistent** — drei große Knöpfe vorn, der Rest unter *Mehr* —, **Cockpit** — das volle Brett mit Reitern Kamera/Bild/Diagnose/Protokoll —, **Studio** — Steuerung links, großes Vorschaubild rechts), eine **Farbwelt** (Wie Windows/Hell/Dunkel, dunkle Titelleiste, vor dem ersten Fenster angewandt) und **Zurücksetzen** in jedem Einstellungsfenster (nur die Felder dieses Fensters, die Kopplung mit der Kamera bleibt, geschrieben wird erst mit *Speichern*) | ✅ fertig (1.2.8) |

Die Phasen 0–5 sind gegen eine echte Luna Ultra verifiziert: BLE-Bootstrap und
WLAN-Beitritt an der echten Hardware, danach Live-HEVC-Demux, Decode
(720p30) in den Shared Ring und ein ffmpeg-Capture von der virtuellen DirectShow-Kamera.

**Mehrere Kameras laufen:** jede mit eigenem Dienst auf eigenem Adapter — siehe
[Zwei Kameras, zwei Adapter](#zwei-kameras-zwei-adapter); Entwurf in
[`docs/design/multi-camera-and-cross-platform.md`](docs/design/multi-camera-and-cross-platform.md).

## Wenn das Bild versetzt oder farblos ankommt

Diagonale Treppen, mehrfach versetzte Geisterbilder, Graustufen mit Farbstich: das ist kein
OBS-Formatfehler, und in den Eigenschaften der Kamera lässt sich dafür auch nichts einstellen —
Ursache ist eine **Geometrie-Abweichung zwischen Ring und Leser**: wer eine andere Größe
(oder Zeilenlänge) annimmt als der Ring tatsächlich schreibt, liest jedes Bild als falschen
Ausschnitt.

Seit dem Skalierungs-Fix:

- ffmpeg skaliert den Stream **seitenverhältnis-treu** auf die Ring-Größe
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`) — das Bild bleibt
  korrekt, auch wenn die Kamera anders liefert. Ein Stream, der nicht 16:9 ist, bekommt **schwarze
  Balken** aufgefüllt; bis 1.1.8 wurde er stattdessen gestreckt (verzogenes Bild, gemeldet 1.12.2026).
  Die Schärfe folgt der Stream-Größe; der Dienst schreibt beim ersten Abweichen einen `Hinweis` mit
  beiden Größen und der Balkenrichtung ins Log.
- Der Filter liest den Ring-Header und kündigt seit 1.2.1 **genau die Größe an, die der Ring
  schreibt** (Rückfall 1280×720, solange kein Ring läuft). Passt der Header trotzdem nicht zu dem,
  was der Filter anbietet, liefert er **schwarz** und schreibt den Grund ins Kamera-Log, statt ein
  versetztes Bild zu zeigen. Eine per `--width/--height` geänderte Größe wirkt daher ohne
  Neuinstallation der Kamera.

Prüfen beim Tester:

```powershell
Select-String -Path C:\ProgramData\LunaBridge\service.log -Pattern 'geometry=|WARNUNG' | Select-Object -Last 5
Get-CimInstance Win32_Process -Filter "Name='lunabridge-service.exe'" | Select-Object ProcessId,SessionId,CommandLine
```

Zwei `lunabridge-service.exe`-Prozesse (einer in Session 0 als Dienst, einer in Session 1 von Hand
gestartet) schreiben in denselben Ring und erzeugen zerrissene Frames mit Versatzbändern — das ist
kein Geometrie-Problem, sondern Doppelbetrieb.

## Bauen & testen

```bash
dotnet build
dotnet test          # 547 Tests, inkl. echter HEVC-Roundtrip, mit ffprobe verifiziert
```

## Session-Hygiene (warum der Gimbal wach bleibt)

Der Kopf parkt ein — zeigt nach unten, flaches/graues Bild — sobald ihn nichts hält.
Das ist der Standby der Kamera, und mit aktueller Firmware fährt ein bloßer
Start-Live ihn nicht mehr aus. Deshalb

* sendet der Dienst **cmd 118 `{1:5}`** vor jedem Start-Live (und erneut nach jedem
  Reconnect) und sendet **niemals 118 `{1:1}`** — das ist das „für Album einklappen"
  der App;
* erkennt er den Parkzustand selbst aus den dekodierten Frames: `ParkedFrameDetector`
  beobachtet die Luma-Streuung und weckt nach ~50 flachen Frames den Kopf wieder und
  startet Live neu (gedrosselt auf einen Versuch pro 15 s; `--no-rewake` schaltet es ab);
* sendet er **cmd 2** (Live stoppen) beim sauberen Beenden — so, wie die App eine
  Session verlässt.

Die Kamera parkt trotzdem über ihren eigenen **Auto-Power-Off**-Timer ein, solange
keine Session läuft — auf *Nie* stellen, wenn der Kopf draußen bleiben soll.

## Mock-Kamera starten (ohne Hardware)

```bash
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop
# echten Elementary Stream einspeisen und in Access Units zerlegen:
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc
```

## Virtuelle Kamera betreiben (ohne Hardware)

```bash
# 1. Mock-Kamera: den HEVC-Fixture als UCD2-Access-Units loopen
dotnet run --project src/LunaBridge.Mock.Cli -- --port 6666 --loop \
    --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc

# 2. Erzeuger: Kameralink -> HEVC-Demux -> Decode -> NV12-Shared-Memory-Ring
dotnet run --project src/LunaBridge.Service -- --ip 127.0.0.1 --seconds 0

# 3. Filter bauen + registrieren (pro Benutzer, kein Admin nötig)
native/LunaBridge.VirtualCam/build.bat
native/LunaBridge.VirtualCam/register-user.bat <Pfad-zur-ax-aus-dem-Build>

# 4. konsumieren
ffmpeg -f dshow -list_options true -i "video=LunaBridge Virtual Camera"
ffmpeg -f dshow -i "video=LunaBridge Virtual Camera" -frames:v 1 out.png
```

Der Filter liest den Ring (`LunaBridgeFrames`) und wiederholt das neueste Frame mit
25 fps; ohne laufenden Erzeuger liefert er Schwarz, statt den Graphen zu blockieren.
Vertrag zwischen beiden Seiten: `[0..4096) Header + Slots × (Stride × Höhe × 3/2)`
Bytes, Magic `'LBR1'` — `src/LunaBridge.Core/Video/FrameRing.cs` und die
`RingHeader`-Struktur im Filter müssen synchron bleiben.

**Konsumenten-Matrix (wer das Gerät wirklich sieht):** ffmpeg/DirectShow ✅ verifiziert.
Reine Media-Foundation-Konsumenten (Chrome, Windows-11-Kamera) sehen einen
DirectShow-only-Filter nicht — dafür ist der Media-Foundation-Weg da.

## Projektstruktur

```
src/LunaBridge.Core/      UCD2-Codec, Checksumme, Protobuf, Annex-B, Protokolltypen
src/LunaBridge.Mock/      Fake-Luna-Ultra-Server (UCD2 + Medienstrom)
src/LunaBridge.Mock.Cli/  ausführbarer Mock
src/LunaBridge.Probe/     Bring-up-CLI: echte Kamera prüfen (TCP 6666, Live-Capture)
src/LunaBridge.Service/   Windows-Dienst: Kameralink, Decode, Frame-Ring, Steuer-Pipe
src/LunaBridge.Client/    WPF-Steueroberfläche (Status, Live, Gimbal)
native/                   DirectShow-Filter der virtuellen Kamera (C++)
scripts/                  Installations-/Deinstallationshelfer (Dienste, Autostart)
tests/LunaBridge.Core.Tests/
```

## Danksagung

Protokollwissen und öffentliche Quellen:

* [`diamondfsd/luna-ai-cut`](https://github.com/diamondfsd/luna-ai-cut) — BLE/TCP-Codec, P-256- + AES-GCM-Handshake (MIT).
* [`erik-sutton95/OpenInstaCine`](https://github.com/erik-sutton95/OpenInstaCine) — Protokoll-Handbuch, Live-View- und Medien-Dokumentation (Apache-2.0).
* [`Ripwords/insta360-luna-ultra-desktop`](https://github.com/Ripwords/insta360-luna-ultra-desktop) — gemessene Kommando-IDs und Mitschnitte.
* [`iliakonnov/insta360-nas`](https://github.com/iliakonnov/insta360-nas) — Community-Protobuf-Schema.

## Unterstützen

LunaBridge ist kostenlos und bleibt kostenlos. Wenn es dir ein Handy aus der Kette
gespart hat, kannst du mir einen Kaffee spendieren — das hält die Protokollarbeit am Laufen:

[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-captrauti-FFDD00?logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/captrauti)

## Lizenz

Apache-2.0 — siehe [LICENSE](LICENSE). Copyright 2026 CaptRauti.
