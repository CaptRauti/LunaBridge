# Auflösung & Audio — Testplan (Stand 27.11.2026)

## Ausgangslage (belegt)

- Unser Stream ist **HEVC 1280×720, ~25–30 fps**, gemeldet von der Kamera selbst über
  Notification **8234** `CAMERA_NOTIFICATION_UPDATE_LIVE_STREAM_PARAMS` →
  `LiveStreamParamsUpdate{res_width, res_height, res_fps}` (`08 01 10 80 0A 18 D0 05 20 1D 28 01`
  = `{1:1, 2:1280, 3:720, 4:29, 5:1}`).
- Unser `LunaCommands.LiveStartBody()` ist **byte-identisch** mit dem aus dem offiziellen
  App-Capture gewonnenen Body:
  `10 01 20 80 f7 02 38 2b 50 0e 60 01`
  → `field 2=1` (enableVideo), `field 4=48000` (audioSampleRate), **`field 7=43`
  (`resolution` etc.)**, `field 10=14` (`resolution1`), `field 12=1` (enableRotate).
- **Wert 43 im Enum `VideoResolution` = `RES_1280_720P30`.** Feld 10 = 14 = `RES_960_480P30`
  (Zweitstream). Die App fordert also **absichtlich 720p30** an — 720p ist keine
  Zwangsgrenze unseres Clients, sondern das, was die App (und wir) anfragen.
- Das Enum hat **68 Werte**. Kandidaten oberhalb 720p:
  | Wert | Konstante | Auflösung |
  |---:|---|---|
  | 29 | `RES_1920_1080P30` | 1920×1080 @30 |
  | 40 | `RES_1920_1080P60` | 1920×1080 @60 |
  | 52 | `RES_1920_1080P25` | 1920×1080 @25 |
  | 60 | `RES_2560_1440P30` | 2560×1440 @30 |
  | 24 | `RES_3840_2160P30` | 3840×2160 @30 |
  | 48 | `RES_3840_2160P25` | 3840×2160 @25 |
  | 23 | `RES_3840_2160P60` | 3840×2160 @60 |
  | 43 | `RES_1280_720P30` | **heute** |
- **Der Client ist fest verdrahtet:** `lunabridge-service --width/--height` (Default 1280×720)
  bestimmt Ring **und** Decoder *vor* dem Start; eine 8234-Meldung mit anderer Geometrie ändert
  daran nichts (`FrameRing.Create(ringName, width, height, width)` + `new FfmpegHevcDecoder(width,
  height)`). Für eine höhere Auflösung muss also `--width/--height` passend gesetzt werden — und
  die DirectShow-Filter-Formate sind gegen 1280×720 verifiziert.

## Werkzeuge

- **Service-Injector** (bewährt): `lunabridge-service.exe --width W --height H --inject <ctl>`
  und in `<ctl>` Zeilen `"<code> <hexbody>"` anhängen (`Program.cs`, Parser `line.Split(' ')`:
  Code, optional Hex-Body — **jeder** Code, also auch `1`).
  Für den Auflösungs-Sweep mit **`--no-stall --no-rewake`** fahren, sonst schickt der
  Stall-Watchdog nach 5 s ohne Video selbst ein `cmd 1` mit dem **Default-Body (720p)** und
  überschreibt den Versuch.
- **8234 ist das Messignal:** jede akzeptierte `cmd 1` → neue `stream geometry: WxH @ fps`-Zeile.
- **Ground truth:** `ffprobe` über den mit `lunabridge-probe --out x.hevc` aufgenommenen Stream
  bzw. der Decoder (läuft er bei der angeforderten Größe mit ~30 fps, ist das Bild wirklich so groß).
- Ein Client zur Zeit: Service **oder** Probe, nie beides.

## Bodies (Feld 7 = Auflösung, Rest unverändert)

`10 01 20 80 f7 02 38 2b 50 0e 60 01` ist die Basis; geändert wird nur das Body-Byte des Feldes 7.

| Zweck | Hex-Body | Feld 7 |
|---|---|---|
| Baseline 720p30 | `10012080f702382b500e6001` | 43 |
| 1080p30 | `10012080f702381d500e6001` | 29 |
| 1080p25 | `10012080f7023834500e6001` | 52 |
| 1080p60 | `10012080f7023828500e6001` | 40 |
| 1440p30 | `10012080f702383c500e6001` | 60 |
| 4K30 | `10012080f7023818500e6001` | 24 |
| 4K25 | `10012080f7023830500e6001` | 48 |
| **Audio an** (Feld 1=1, Feld 3=1 ADTS) | `080110011801 20 80 f7 02 38 2b 50 0e 60 01` | 43 |

Reihenfolge im Sweep: 720p (Baseline) → 1080p30 → 1080p25 → 1440p30 → 4K30. Nach jedem
`cmd 1` die nächste `stream geometry:`-Zeile abwarten, dann erst den nächsten Body.

## Ablauf

1. Kamera-WLAN aktivieren (manuell am Gerät), `netsh wlan show networks` prüfen, `netsh wlan
   connect name="Luna Ultra 9SVKRS.OSC" interface="WLAN 3"`, `ping 192.168.42.1`.
2. **Sweep A — was akzeptiert die Kamera?** Service mit Default-Geometrie und
   `--no-stall --no-rewake`, die Body-Varianten nacheinander injecten, `stream geometry:`-Zeilen
   lesen. Erwartung offen: entweder die 8234-Geometrie ändert sich (Kamera folgt), oder sie
   bleibt 1280×720 (Kamera ignoriert/klemmt den Wunsch).
3. **Sweep B — liefert sie es wirklich?** Für jede von A akzeptierte Auflösung einen Lauf mit
   passendem `--width/--height` + `cmd 1`-Body: Decoder-Framerate prüfen
   (`decoded ~30 fps`, sonst bricht der Decoder bei falscher Größe ab), `--ring-snapshot`
   ansehen (echtes Bild? per `signalstats`/`swift`), und zum Gegenbeweis `ffprobe` über einen
   `--out`-Capture.
4. **Audio:** `cmd 1` mit `08 01 18 01 …` (enableAudio + ADTS) und, falls nötig, **cmd 251
   `SET_AUDIO_STREAM`**. Nachweis: taucht im Capture ein **neuer UCD2-Subtyp** auf? Bislang
   gesehen: `0x20` Video, `0x30` IMU, `0x40` Shutter — **kein Audio-Subtyp** beim Default-Body
   (konsistent: der App-Body setzt `enableAudio` nicht). Also Subtypen im Log mitzählen und die
   AUs des neuen Subtyps separat ablegen + `ffprobe` (AAC/ADTS, 48 kHz?).

## Ergebnisse 27.11.2026

### Auflösung — `resolution` (Feld 7) in cmd 1 wird ignoriert

Sweep mit dem Service (`--no-stall --no-rewake`), 6 `cmd 1`-Bodies nacheinander injiziert:

| Body-Feld 7 | Wunsch | Reaktion der Kamera |
|---:|---|---|
| 43 | 720p30 | 8234: `1280x720 @ 29` |
| 29 | 1080p30 | **keine neue 8234** |
| 52 | 1080p25 | **keine neue 8234** |
| 60 | 1440p30 | **keine neue 8234** |
| 24 | 4K30 | **keine neue 8234** |
| 48 | 4K25 | **keine neue 8234** |

Alle 6 wurden angenommen (Kamera antwortete), aber es kam **genau eine** Geometrie-Meldung —
`1280x720 @ 29` — und der Decoder lief durchgehend mit 29,6–30,6 fps (2988 Frames, 115 s,
kein Abriss). Die Kamera beantwortet `cmd 1` also, **wertet das `resolution`-Feld auf diesem
Pfad aber nicht aus**.

**Und die App macht es genauso.** Im App-Catalog (`luna-command-catalog.md`) steht:
- Zeile 95: Feld 7 = 43 = `RES_1280_720P30`, „**measured** HEVC 1280×720 @ 25 fps, BT.709"
- Zeile 145: `RECORD_RESOLUTION` = 48 = `RES_3840_2160P25` … „**preview is a different stream**"
- Zeilen 296-301: das Auflösungs-Menü der App schreibt `RECORD_RESOLUTION` (cmd **9**, types
  **31, 63**) — 1080P/4K/30FPS/9:16/16:9 sind dort Werte desselben Enums.
- Zeile 306: „Ratio / resolution / fps are one enum (`record_resolution`), not three opcodes."

⇒ Die Auflösungswahl in der App betrifft die **Aufnahme**, nicht die Live-Vorschau. Unsere
**720p sind das Maximum dieses Vorschau-Pfads**, nicht eine Grenze unseres Clients.

**Kandidat für mehr:** der **Live-Broadcast-/RTMP-Pfad** (`LIVEBROADCAST_OPTION_RESOLUTION` = 1,
`LIVEBROADCAST_OPTION_PREFER_AUDIO_BITRATE` = 4, `PHONE_COMMAND_LIVE_CTRL` = 189,
`LiveBroadCastStatus` = 165). Dort sind Auflösung **und** Audiobitrate als Optionen vorgesehen —
das ist der einzige Ort im Protokoll, an dem ein Live-Stream mit Auflösung + Audio konfigurierbar
ist. Prüfen, ob die Kamera RTMP an einen PC im gleichen WLAN pushen kann.

### Audio — `enableAudio` (Feld 1) ebenfalls ohne Wirkung (Nachforderung)

`cmd 1` mit `08 01` (enableAudio) + `18 01` (audioType = ADTS) + 48000 Hz an einen **laufenden**
Stream: nur Subtypen **0x20** (Video) und **0x40** (Shutter), kein Audio-Subtyp; `ffprobe` auf
dem 31-MB-Capture kennt nur einen Video-Stream (hevc, 1280×720, 25 fps). Die Probe hat den Body
nachweislich gesendet (Log: „GESENDET freier Befehl cmd 1 body 0801100118012080F702382B500E6001").
`LunaMediaSubtype` kennt gar kein Audio (0x20/0x30/0x40/0x85).

⚠️ Dieser Audio-Test war eine **Nachforderung an einen laufenden Stream** — die Kamera ignoriert
Änderungen an einem laufenden Stream (s. o.). Dafür gibt es jetzt
`lunabridge-probe --live-body <hex>` und das Skript `res-audio-test.sh`.

### Bestätigt 27.11.: First-Request-Tests (sauber)

Wunsch im **ersten** `cmd 1`, je 35 s, mit Beweis-Log und `ffprobe`-Gegenprobe:

| Lauf | Body (Feld 7 = resolution) | 8234 der Kamera | ffprobe des Captures | Subtypen |
|---|---|---|---|---|
| Baseline | `… 38 2b …` (43 = 720p30) | `1280x720 @ 29` | hevc **1280×720**, 25 fps | 0x20, 0x40 |
| 1080p30 | `… 38 1d …` (29 = `RES_1920_1080P30`) | **identisch** `1280x720 @ 29` | hevc **1280×720**, 25 fps | 0x20, 0x40 |
| Audio an | `08 01 10 01 18 01 …` (+ enableAudio, ADTS, 48 kHz) | **identisch** `1280x720 @ 29` | hevc 1280×720, **kein Audio-Stream** | 0x20, 0x40 |

**Damit entschieden:**
- `resolution` (Feld 7) ist auf dem Vorschau-Pfad **wirkungslos** — 720p ist der Deckel des
  Pfads, nicht die Grenze unseres Clients. Die App fragt in ihrem Capture exakt 720p30 an.
- `enableAudio` (Feld 1) + `audioType` (Feld 3) sind **wirkungslos** — der Pfad trägt kein Audio.
- Verbleibende Hebel für beides: **cmd 251 `SET_AUDIO_STREAM`** (Body unbekannt) und der
  **RTMP-/Live-Broadcast-Pfad** (Auflösung *und* Audiobitrate als Optionen).

## Beantwortet / offen

- ~~Folgt die Kamera dem `resolution`-Feld?~~ **Beantwortet: nein.** Auch im ersten `cmd 1`
  bleibt es bei 1280×720@29. (Erledigt.)
- ~~Reicht bei höherem Modus die Bandbreite?~~ **Hinfällig** — es kommt kein höherer Modus.
- Trägt der Preview-Pfad Audio, oder braucht es dazu den separaten `SET_AUDIO_STREAM`-Weg?
