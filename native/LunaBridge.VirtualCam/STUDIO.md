# Optionale DirectShow-Ausgaenge (Windows x64)

`build-studio.bat` nutzt dieselben VS-2019-BuildTools und lokalen DirectShow-BaseClasses (`native/baseclasses`) wie `build.bat`. Separate Dateien unter `build/studio/`; keine Installation oder Registrierung. Die Standardkamera bleibt separat.

| Filter | Datei | Ring (nur lesend) |
| --- | --- | --- |
| LunaBridge Program | lunabridge_PROGRAM.ax | `Local\LunaBridgeProgram` |
| LunaBridge Background | lunabridge_BACKGROUND.ax | `Local\LunaBridgeBackgroundFrames` |

Die Filter haben eigene CLSIDs. Ohne spaetere explizite Registrierung erscheinen sie nicht in der Kameraauswahl. Kein Media-Foundation- oder Session-0-Pfad. Erzeuger und Verbraucher in derselben interaktiven Windows-Sitzung ausfuehren. Ein ausschliesslich global publizierter Director ist absichtlich nicht sichtbar. Keine globale Ersatzquelle, keine ACL-Aenderungen, keine gemeinsamen ProcAmp- oder Rotationswerte.

Zuerst Erzeuger starten, dann Quelle verbinden. FrameRing v2 mit vier Slots, NV12 ohne Padding. Ohne Bild oder bei geaenderter Geometrie schwarz; fuer eine neue Aufloesung Quelle neu verbinden. Die Leser halten den Ring zwischen Samples nicht offen.

`build-studio.bat test` baut beide Filter und laedt sie direkt per `DllGetClassObject` in Testgraphen mit eigenem Renderer. Nur bei gestoppten Studio-Erzeugern und geschlossenen Studio-Verbrauchern ausfuehren: Der Test legt beide lokalen Ausgaben temporaer mit synthetischen Bildern an und bricht bei bereits belegtem Namen ab. Kein Zugriff auf Kameras, Dienst oder Standardring.
