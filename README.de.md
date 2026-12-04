# LunaBridge

[English](README.md) | **Deutsch**

Verwandelt eine **Insta360 Luna Ultra** in eine **Windows-Webcam** — über WLAN, ohne
Handy dazwischen. Bild **und** Kamerasteuerung vom PC: Gimbal, Zoom und Objektiv,
Belichtung und Weissabgleich, **Aufnahme**, **Deep Tracking**, Live-Vorschau.

Der Live-Stream der Kamera ist ein reverse-engineerter HEVC-Stream auf dem eigenen
WLAN-Access-Point der Kamera (`192.168.42.1`, TCP `6666`, UCD2-Framing). LunaBridge
verbindet sich mit diesem Stream und veröffentlicht ihn als **virtuelle Kamera**.
DirectShow-Konsumenten — OBS, das mitgelieferte ffmpeg, die meisten Win32-Capture-
Programme — sehen sie als normales Aufnahmegerät. Programme, die **ausschließlich über
Media Foundation** aufnehmen (Chrome, die Windows-11-Kamera-App), brauchen den
Media-Foundation-Weg; siehe [Status](#status).

> Unabhängiges Projekt. Nicht mit Insta360 (Arashi Vision Inc.) verbunden, von dort
> weder unterstützt noch empfohlen. „Insta360" und „Luna" sind Marken der Arashi
> Vision Inc. und werden hier nur zur Identifikation genannt. Es wird kein
> Insta360-SDK verwendet.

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
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.1.14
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
                              Decode (Media Foundation / GPU) -> NV12-Frames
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
| 16 | Adapterbindung überlebt den Neustart (Interface-GUID statt Adapternummer) | ✅ fertig (1.1.12) |
| 17 | Zoom-Leiste und Objektivwahl (Weitwinkel 1–15×, Tele 4,5–22,5×), Tele-Fenster | ✅ fertig (1.1.13) |
| 18 | Kamera vom PC steuern: Aufnahme, Deep Tracking, Live-Vorschau in der App und der Dateiname einer Aufnahme | ✅ fertig (1.1.14) |

Die Phasen 0–5 sind gegen eine echte Luna Ultra verifiziert: BLE-Bootstrap und
WLAN-Beitritt an der echten Hardware, danach Live-HEVC-Demux, Media-Foundation-Decode
(720p30) in den Shared Ring und ein ffmpeg-Capture von der virtuellen DirectShow-Kamera.

**Mehrere Kameras laufen:** jede mit eigenem Dienst auf eigenem Adapter — siehe
[Zwei Kameras, zwei Adapter](#zwei-kameras-zwei-adapter); Entwurf in
[`docs/design/multi-camera-and-cross-platform.md`](docs/design/multi-camera-and-cross-platform.md).

**Offen (Evaluierung):** die Luna als **Client in einem Infrastruktur-WLAN** betreiben
(Station-Mode) — siehe
[`docs/design/station-mode-multi-device.md`](docs/design/station-mode-multi-device.md).

## Wenn das Bild versetzt oder farblos ankommt

Diagonale Treppen, mehrfach versetzte Geisterbilder, Graustufen mit Farbstich: das ist kein
OBS-Formatfehler, und in den Eigenschaften der Kamera lässt sich dafür auch nichts einstellen —
der Filter bietet nur 1280×720 (NV12/RGB32) an. Ursache ist eine **Geometrie-Abweichung zwischen
Ring und Filter**: der Filter kündigt fest 1280×720 (Stride 1280) an, und wenn der Kamerastream in
einer anderen Größe ankommt (Firmware, Ausrichtung, anderes Modell), wird jedes Bild als falscher
Ausschnitt gelesen.

Seit dem Skalierungs-Fix:

- ffmpeg skaliert den Stream **seitenverhältnis-treu** auf die Ring-Größe
  (`-vf scale=W:H:force_original_aspect_ratio=decrease,pad=W:H:(ow-iw)/2:(oh-ih)/2`) — das Bild bleibt
  korrekt, auch wenn die Kamera anders liefert. Ein Stream, der nicht 16:9 ist, bekommt **schwarze
  Balken** aufgefüllt; bis 1.1.8 wurde er stattdessen gestreckt (verzogenes Bild, gemeldet 1.12.2026).
  Die Schärfe folgt der Stream-Größe; der Dienst schreibt beim ersten Abweichen einen `Hinweis` mit
  beiden Größen und der Balkenrichtung ins Log.
- Der Filter liest jetzt den Ring-Header. Passt er nicht zu dem, was der Filter ankündigt, liefert
  er **schwarz** und schreibt den Grund ins Kamera-Log, statt ein versetztes Bild zu zeigen.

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
dotnet test          # 239 Tests, inkl. echter HEVC-Roundtrip, mit ffprobe verifiziert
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
