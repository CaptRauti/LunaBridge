# Gimbal-Ansteuerung — Befundlage und Testplan (27.11.2026)

## ERGEBNIS 27.11.2026 — Gimbal-Steuerung bewiesen (`sG2.log`)

Gemessen am Gerät (fw 1.1.15), eine Session, alle Befehle per `--inject`:

| Zeit | Befehl | Wirkung / Beleg |
|---|---|---|
| Stream-Start | — | `8302` → `GimbalStatus` **Feld 5 `sleep = 1`** (Kopf geparkt) |
| +10 s | `[park]` #1 | Park-Detektor, Rewake `226 {2:2}` wirkungslos |
| +22 s | `248 0801` | REQUEST_WAKEUP (WakeupTrigger 1 = ALBUM_PAGE), `code=200` |
| +28 s | `118 0805` | `code=200` |
| +30 s | — | **`8302` → `28 00` = `sleep = 0`** (Kopf wach); danach **kein** weiteres Park-Ereignis |
| | `226 0806` (GET_ANGLE) | Antwort `200` **mit 17-Byte-Body** → `{grf=0, roll=0, pitch=0, **yaw=0,000**} ` |
| | `226 08052a051d0000f041` (**SET_ANGLE yaw=30°**) | `code=200` |
| | `226 0806` | Antwort-Body **yaw = 30,014°** ← Befehl ausgeführt, 0,014° = Sensorrauschen (echte Bewegung) |
| | `226 080112021064` (MOVE-Stick LR) | — |
| | `226 0806` | Antwort-Body **yaw = 68,381°** (Kopf weiter gedreht) |

**Fazit:** Der funktionierende Stellweg ist `226` **action 5 `SET_ANGLE`** (Feld 5 `Angle{roll=1,
pitch=2, yaw=3}` als Floats in Grad, handle-relativ) mit `226` action 6 `GET_ANGLE` als
Positionsrückmeldung (`GimbalControlResp{grf, roll, pitch, yaw}`). Homing auf Startpose =
alle drei Achsen 0,0:
`226 0805 2A 0F 0D 00000000 15 00000000 1D 00000000`.
`code=200` heißt *akzeptiert*, nie *ausgeführt* — Beweis ist nur der Rücklesewert oder Stefans Auge.
Details: Skill `insta360-luna-bridge`, `references/gimbal-angle-control.md`.

Noch offen: — (erledigt, siehe unten)

### Nachtrag 27.11.2026, Lauf `sI` — Wake ist Pflicht, Sichtbeweis erbracht

- **`SET_ANGLE` am schlafenden Kopf wirkt nicht:** yaw=30° vor dem Wecken → alle Rücklesungen
  0,000°. Derselbe Befehl nach dem Wecken (`sG2`) → 30,014°. Der Wake (248+118) ist Voraussetzung.
- Nach dem Wake wirkt der Stick: `MOVE 08 01 12 02 10 64` → yaw **0,000° → 7,639°**.
- `GimbalControlResp.grf = 1` kam als Antwort auf das Homing-SET (0/0/0).
- **Sichtbeweis ohne Vision-Modell:** `f1.png` (t≈22 s, geparkt) `YMIN=46 YAVG=69 YMAX=116`,
  80 Grauwerte; `f2.png` (t≈67 s, nach Wecken) `YMIN=16 YAVG=96 **YMAX=235**`, **248 Grauwerte**
  → echtes Bild. Über LiteLLM-`swift` bestätigt: „echtes Kamerabild" (Studio-Monitorbox,
  PC-Monitor im Hintergrund). Lauf lieferte durchgehend ~30 fps, kein weiteres Park-Ereignis.
- **Kamera-Hotspot:** schaltet sich ab, wenn kein Client verbunden ist; kommt nach **Neustart der
  Kamera** wieder. BLE (`lunabridge-probe --ble --show-credentials`) lief **ohne Bestätigungstap**
  durch (Identität registriert).

### Visuell bestätigt (Stefan am Gerät, Lauf `sJ`)

Verbindung → (10–20 s) → Kopf fährt in Startpose → Live-Bild sichtbar → `SET_ANGLE` yaw=60°
dreht **nach rechts** → Homing 0/0/0 → **zurück in die Mitte** → nach Sitzungsende fiel die
Verbindung wieder weg (Hotspot-Timeout). Damit ist das Vorzeichen geklärt: **+yaw = rechts**.

## Ausgangsbefund

## Befundlage heute (fw 1.1.15, AP „Luna Ultra 9SVKRS.OSC", Kamera 192.168.42.1:6666)

1. **`8302` = `CAMERA_NOTIFICATION_PTZ_STATE`**, Body ist `GimbalStatus` (9 Booleans).
   Beobachtet direkt nach Stream-Start:
   `08 00 10 00 18 00 20 00 28 01 30 00 38 00 40 00 48 00` → **Feld 5 = `sleep = true`**.
   Spätere Meldung derselben Art: Feld 5 = 0 (`sleep = false`).
   → Das flache/graue Bild ist die Kamera-Sicht auf einen **schlafenden, geparkten Kopf**,
   nicht ein Stream- oder Decoderproblem. `ParkedFrameDetector` erkennt das korrekt.

2. **Unser Service sendet nie `cmd 118`** (sG/sW/sP/sN: 0 Treffer), obwohl README §
   „Session hygiene" `118 {1:5}` vor jedem Start-Live vorschreibt. Der `[park]`-Rewake-Pfad
   schickt stattdessen `226 {2:2}` (BACK_CENTER) + `cmd 1` — ohne Wirkung.

3. **Befehlsinjektion war bisher wirkungslos**: `--inject "$PWD/ctl.txt"` übergibt einen
   MSYS-Pfad (`/c/...`) an ein natives .NET-Programm → `File.Exists` false, keine Zeile
   gesendet. **Fix: nativer Pfad** `C:/Users/stefa/source/repos/LunaBridge/ctl_*.txt`.
   Verifiziert: `[inject] -> cmd 118, body 2 B` usw.

4. **Unser früherer MOVE-Frame war fehlkodiert.** Richtig ist Feld 2 als verschachtelte Blob
   (siehe `OpenInstaCine/tools/luna_wire.py: gimbal_control`):
   `integer(1, action) + blob(2, signed32(1, up_down) + signed32(2, left_right))`.
   Falsch war `08 01 10 c6 01` (Feld 2 als Varint).

5. **Referenz-Wissen** (`OpenInstaCine/docs/research/luna-head-tracker-and-gimbal-angle.md`,
   auf fw 1.1.15 hardware-verifiziert): **`226` action 5 `SET_ANGLE`** mit Feld 5 =
   `{roll=1, pitch=2, yaw=3}` als **float in Grad, handle-relativ** ist der eigentliche
   Stellweg; `226` action 6 `GET_ANGLE` liefert `GimbalControlResp {1:grf INT32, 2:roll, 3:pitch, 4:yaw}`.
   Die App selbst sendet SET/GET_ANGLE nie — deshalb blieben unsere App-Mitschnitte leer.

6. **Weitere Kandidaten aus der APK-Map** (noch ungetestet):
   - `118 {1:5}` = Kopf wecken/ausfahren (unsere Notizen), `118 {1:1}` = einfalten (nie senden)
   - `248 REQUEST_WAKEUP {1:1}` (`WakeupTrigger{0=unknown, 1=ALBUM_PAGE}`) / `249 RELEASE_WAKEUP`
   - `72 SET_PTZ_OPTION` / `73 GET_PTZ_OPTION` (Body: wiederholte `PTZFactoryType`-Werte)
   - `39 CHECK_AUTHORIZATION {1:id STRING, 2:initiator_type, 3:device_id STRING}` — wir senden
     **ohne Body**. Referenz (`luna_tcp.py`) verlangt `authorization_status == 0`; Identität wird
     vorher per BLE registriert (`.local/luna-client-identity.json`, Bootstrap-Doku 2026-09-11).
     Ob Gimbal über den AP überhaupt eine Identität braucht, ist **offen** — Video/200er-Acks
     laufen ohne.

## Testablauf (sobald die Kamera an ist)

```bash
cd /c/Users/stefa/source/repos/LunaBridge
# 1) verbinden, AP abwarten
MSYS2_ARG_CONV_EXCL='*' netsh wlan connect name="Luna Ultra 9SVKRS.OSC" interface="WLAN 3"
until ping -n 1 -w 1500 192.168.42.1 >/dev/null 2>&1; do sleep 3; done
# 2) Begleitprozess (separater background-Aufruf) haengt zeitversetzt Zeilen an ctl_g.txt an
#    WICHTIG: Service bekommt den NATIVEN Pfad.
: > ctl_g.txt
svc=src/LunaBridge.Service/bin/Debug/net8.0-windows10.0.19041.0/lunabridge-service.exe
"$svc" --seconds 90 --inject "C:/Users/stefa/source/repos/LunaBridge/ctl_g.txt" > sG2.log 2>&1
```

Zeitversetzte Injekt-Zeilen (Takt wie 27.11. getestet):

| t (s) | Zeile | Bedeutung |
|---:|---|---|
| 26 | `248 0801` | REQUEST_WAKEUP, Trigger 1 = ALBUM_PAGE |
| 32 | `118 0805` | Kopf wecken/ausfahren |
| 38 | `226 0806` | GET_ANGLE (Rückmeldung erwartet) |
| 44 | `226 08052a051d0000f041` | SET_ANGLE, yaw = +30° |
| 50 | `226 0806` | GET_ANGLE |
| 56 | `226 080112021064` | MOVE, Stick left_right = +50 |
| 62 | `226 0801120210c601` | MOVE, Stick left_right = +99 (~volle Auslenkung, ~1 s halten) |
| 68 | `226 0806` | GET_ANGLE |
| 74 | `118 0805` | nochmal wecken, falls wieder eingeschlafen |

## Erfolgskriterium / Evidenz

- **Kopfbewegung sichtbar** (Stefan beobachtet) **und**
- `8302 PTZ_STATE` mit **`sleep = false`** nach `118 {1:5}` bzw. `248`,
- `226`-Antworten mit **`grf = 1`** (Body beginnt `08 01`) — `grf = 0`/leer = abgelehnt,
- `GET_ANGLE`-Rückmeldung mit plausiblen Winkeln, die nach `SET_ANGLE yaw 30` ≈ 30° zeigt.

Falls alles quittiert wird, aber `grf = 0` bleibt und der Kopf schläft → **Identität/Autorisierung**
ist der nächste Hebel (39 mit UUID-Body → 86 `REQUEST_AUTHORIZATION` → Bestätigung am Kamera-Display).

## Erwartungshaltung

Der Gimbal bleibt laut README auf dem **Auto Power Off**-Timer der Kamera geparkt, wenn keine
Session läuft. Für Dauerbetrieb am Gerät **Auto Power Off = Nie** setzen.
