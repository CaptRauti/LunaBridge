# LunaBridge Mixer (optional, Windows x64)

.NET 8 SDK; nur fuer NDI die separat installierte Runtime (ndi.video). Keine Registrierung als weitere virtuelle Kamera. Das Tool liest die beiden vorhandenen NV12-Ringe und bietet **Video ohne Ton** als eigene NDI-Quelle im LAN an. Nur in einem vertrauenswuerdigen Netz starten.

Aus dem Repo-Stamm:

```powershell
dotnet run -c Release --project tools/LunaBridge.Mixer -- --live Split LunaBridgeFrames LunaBridgeFrames2
```

`--live` allein nutzt dieselben Vorgaben. In OBS/DistroAV oder Studio Monitor auf der LAN-Schnittstelle die ausgegebene Quelle `RECHNER (LunaBridge Mixer)` waehlen. Ohne Empfaenger ruht nur der NDI-Versand; der Program-Ring bleibt aktiv. Im Konsolenfenster live umschalten:

- A / B: Vollbild
- S: Split, beide Bilder nebeneinander mit schwarzen Balken
- P: Pip, B rechts unten in A; R: ReversePip, A in B
- Q / Strg+C: beenden

Ausgabe 1280x720, 30 fps. Erwartet 16:9, skaliert per Nearest Neighbor. Jeweils neuestes Bild, keine Synchronisation. Mit Auto ON (Standard) erscheint die verbleibende Kamera nach 1,5 s Stillstand der anderen auf beiden Bussen bildfuellend. Nach Rueckkehr gilt wieder die gespeicherte Auswahl. Ohne beide Signale bleibt das Bild schwarz. Auto OFF zeigt fehlende Quellen schwarz und laesst fehlende Einblendungen weg.

## Director und Stream Deck

Entweder im Client Director oeffnen (Program A, NDI aus) oder `--live` starten (Program Split, NDI an). Schliessen beendet den jeweiligen Produzenten. Layout und PiP-Ecke im Fenster betreffen Preview; CUT oder Fade tauscht die Busse. In der Konsole sind A/B/S/P/R direkte Schnitte, Leertaste = CUT, F = Fade.

Stream Deck: pro Taste `LunaBridge.Mixer.exe --control preview Pip` bzw. `--control cut` ausfuehren. Alternativ direkt `\\.\pipe\lunabridge-director` (gleicher Benutzer, gleiche Rechte): eine UTF-8-Zeile mit LF pro Verbindung, max. 127 Zeichen vor LF. Antwort `OK Preview=... Program=... Fade=... Auto=... A=... B=... Ring=... NDI=...` oder `ERR ...`. Exit 0/2 bzw. 1 bei Verbindungsfehler. Status zeigt gewaehlte Szenen und Eingangsverfuegbarkeit separat. NDI-Status nach dem naechsten Bild abfragen.

- `status`, `preview A|B|Split|Pip|ReversePip`, `position X Y` (gerade Pixel, links oben, X 0..960 / Y 0..540, 320x180)
- `cut`, `fade [ms]` (100..5000, Standard 500); waehrend Fade ist Preview gesperrt, Cut schliesst sofort ab.
- `auto on|off`, `ndi on|off`

## Virtuelle Kamera

`FrameRing.Open(DirectorHost.ProgramRing)` liest `Local\LunaBridgeProgram` (LBR1, NV12 1280x720, Stride 1280, Ziel 30 fps, TickCount64 in ms). Auch bei erhoehten Rechten bleibt die Ausgabe in der interaktiven Sitzung. Der optionale [DirectShow-Filter](../../native/LunaBridge.VirtualCam/STUDIO.md) muss dort separat registriert werden. Kein Zugriff ueber den Frame Server in Sitzung 0. `TryReadLatest` und Sequenz auf Stillstand pruefen.

```powershell
dotnet test tests/LunaBridge.Core.Tests --filter FullyQualifiedName~Mixer720Tests
dotnet run -c Release --project tools/LunaBridge.Mixer -- --synthetic Split
```

Der zweite Befehl erzeugt nur eine kurzlebige NDI-Testquelle und uebergibt 30 synthetische Rot/Blau-Bilder ohne Zugriff auf Kameraringe. Das prueft den Senderaufruf, nicht den Empfang. NDI ist ein eingetragenes Warenzeichen von Vizrt Group.
