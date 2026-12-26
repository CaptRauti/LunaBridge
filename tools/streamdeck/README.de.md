# LunaBridge am Stream Deck

[**Deutsch**](README.de.md) | [English](README.md) | [Español](README.es.md) | [Français](README.fr.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md)

**Director (Quellversion):** Director öffnen oder Mixer mit `--live` starten (gleicher Benutzer, gleiche Rechte). Pro Taste Director hinzufügen und Preview (A/B/Split/Pip/ReversePip), Cut, Fade (100–5000 ms), Position (gerade PiP-Koordinaten der Vorschau, X 0–960, Y 0–540) oder Auto (on/off) wählen. Die lokale Pipe `lunabridge-director` braucht kein HTTP. Eine Warnung bedeutet fehlende Bestätigung oder Ablehnung, etwa bei Preview während Fade.

Tasten für den LunaBridge-Client: Aufnahme, Deep Tracking, Pendelfahrt, Replay speichern, die
sechs PTZ-Presets, eine Zustandstaste und eine, die das Fenster des Clients nach vorn holt. Alles
geht über den lokalen Steuerendpunkt des Clients auf `http://127.0.0.1:17823` — keine Wolke, kein
Konto, kein zweites Programm.

> Unabhängiges Projekt. Weder verbunden mit Elgato oder Insta360 (Arashi Vision Inc.), noch von ihnen
> unterstützt oder gebilligt. Die Namen sind Marken ihrer Inhaber und stehen hier nur zur
> Kennzeichnung.

## Was du brauchst

- Windows 10 oder 11, 64 Bit.
- Elgato **Stream-Deck-Software 6.5 oder neuer**, mit angeschlossenem Deck.
- LunaBridge installiert **und am Laufen** auf demselben Rechner — mit dem Client redet dieses
  Plugin. Die Kamera spielt hier keine Rolle, der Client schon.

## Installation

1. `com.lunabridge.control.streamDeckPlugin` von der
   [Release-Seite](https://github.com/CaptRauti/LunaBridge/releases) herunterladen.
2. **Die Datei doppelklicken.** Stream Deck bietet die Installation des Plugins an — bestätigen.
3. Rechts in der Aktionsliste taucht die Kategorie **LunaBridge** auf. Die gewünschten Tasten aufs
   Deck ziehen.

Das ist die ganze Installation: es gibt kein eigenes Setup-Programm und es braucht keine
Administratorrechte, die Datei installiert sich selbst. **Sie ist nicht signiert**, darum warnt
Windows SmartScreen einmalig — *Weitere Informationen* → *Trotzdem ausführen* ist die erwartete
Antwort.

Wer den Ordner von Hand hineinkopiert, muss **Stream Deck vollständig beenden und neu starten**: die
App liest den Plugins-Ordner nur beim Start.

## Die sieben Tasten

| Taste | Ein Druck bewirkt | Zustand |
| --- | --- | --- |
| **Aufnahme** | Aufnahme auf der Kamera starten / stoppen | rot, solange die Kamera aufnimmt |
| **Tracking** | Deep Tracking an / aus | blau, solange Tracking läuft |
| **Pendelfahrt** | Pendeln zwischen den zwei gespeicherten Positionen an / aus | gelb, solange sie läuft |
| **Replay speichern** | die letzten Sekunden aus dem Speicher des Dienstes als Clip schreiben | blinkt 2 s |
| **Preset** | Preset N anfahren | — (N steht in den Einstellungen) |
| **Szene speichern** | Platz 1–6 der im Client gewählten Kamera überschreiben. Winkel und Bildwerte kommen von der Kamera, Objektiv und Zoom vom Client. | Haken bei Erfolg, Warnsymbol bei Fehler |
| **Szene abrufen** | Dieselbe Nummer wie auf der Speichertaste wählen. Stellt PTZ, Objektiv und Bildwerte wie Belichtung, Weißabgleich und Schärfe wieder her. PTZ-Presets bleiben separat. | Bei Fehler können einzelne Schritte bereits ausgeführt sein. |
| **Status** | reine Anzeige; ein Druck aktualisiert sofort | Titel `86% REC TRK`; Warnbild unter 15 % Akku oder solange die Kamera nicht verbunden ist |
| **LunaBridge öffnen** | Fenster des Clients nach vorn holen; startet den Client, wenn er nicht läuft | — (Pfad in den Einstellungen) |

Zustand und Titel kommen aus dem laufenden Client: das Plugin liest den Endpunkt gleich nach jedem
Druck und danach im Sekundentakt, solange eine Taste sichtbar ist. Ist der Client nicht erreichbar,
wird die Statustaste grau und die Titel behalten ihren letzten Wert.

Ein Klick auf eine Taste in der App öffnet rechts ihr **Eigenschaftsfenster**: dort stehen
**Endpoint** (Vorgabe `http://127.0.0.1:17823`) und **Client-Pfad** (eine Einstellung für alle
Tasten) sowie die Preset-Nummer für die Presettaste.

## Einstellungen

- **Endpoint** — nur ändern, wenn der Client woanders lauscht. Ohne Schrägstrich am Ende.
- **Client-Pfad** — die Taste *LunaBridge öffnen* braucht ihn nur, wenn der Client an einer
  ungewöhnlichen Stelle installiert ist.

Ohne eingetragenen Client-Pfad sucht das Plugin
`%ProgramData%\LunaBridge\client\LunaBridge.Client.exe` (dorthin legt es der LunaBridge-Installer),
danach `%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. Findet es nichts, zeigt die Taste
**`Pfad fehlt`** statt still nichts zu tun.

## Wenn etwas nicht geht

| Was du siehst | Ursache und Abhilfe |
| --- | --- |
| die Statustaste zeigt **offline** | der Client läuft nicht, oder der Endpunkt stimmt nicht. LunaBridge starten, Taste erneut drücken. |
| die Kategorie **LunaBridge** fehlt | Stream Deck hat den Plugins-Ordner nicht gelesen. Stream Deck vollständig beenden und neu starten. |
| eine Taste zeigt `Pfad fehlt` | kein Client-Pfad eingetragen und keiner gefunden. Im Eigenschaftsfenster eintragen. |
| die Tasten reagieren, die Kamera tut nichts | der Client läuft, ist aber nicht mit der Kamera verbunden. Dort nachsehen, nicht am Deck. |
| eine Presettaste tut nichts | keine Preset-Nummer gesetzt, oder das Preset ist auf der Kamera leer. |

## Deinstallation

Das Plugin in der Plugin-Liste von Stream Deck entfernen, oder — bei beendetem Stream Deck — den
Ordner `%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin` löschen.

## Gut zu wissen

- Die Tastenbeschriftungen sind in jeder Sprache **deutsch**, weil das Plugin deutsche Beschriftungen
  mitbringt; die Tabelle oben ordnet jede ein. Übersetzte Beschriftungen sind ein Nachziehen, kein
  Versprechen.
- Bauen, testen und freigeben des Plugins: [DEVELOPMENT.md](DEVELOPMENT.md).

## Lizenz

Apache-2.0 wie LunaBridge selbst — siehe [LICENSE](../../LICENSE).