# LunaBridge on the Stream Deck

[Deutsch](README.de.md) | [**English**](README.md) | [Español](README.es.md) | [Français](README.fr.md) | [Italiano](README.it.md) | [Nederlands](README.nl.md) | [Polski](README.pl.md)

Seven keys for the LunaBridge client: recording, deep tracking, patrol, save replay, the six PTZ
presets, a live status key, and one that brings the client's window forward. Everything drives the
client's local control endpoint at `http://127.0.0.1:17823` — no cloud, no account, no second program.

> Independent project. Not affiliated with, endorsed by or supported by Elgato or Insta360
> (Arashi Vision Inc.). The names are trademarks of their owners, used here for identification only.

## What you need

- Windows 10 or 11, 64-bit.
- Elgato **Stream Deck software 6.5 or newer**, with a deck connected.
- LunaBridge installed **and running** on the same PC — the client is what this plugin talks to. The
  camera itself does not matter here; the client does.

## Install

1. Download `com.lunabridge.control.streamDeckPlugin` from the
   [release page](https://github.com/CaptRauti/LunaBridge/releases).
2. **Double-click the file.** Stream Deck offers to install the plugin — confirm.
3. The category **LunaBridge** appears in the action list on the right. Drag the keys you want onto
   the deck.

That is the whole installation: there is no separate installer and no admin rights are needed, the
file installs itself. **It is not code-signed**, so Windows SmartScreen may warn once —
*More info* → *Run anyway* is the expected answer.

If you copy the folder in by hand instead, **quit Stream Deck completely and start it again**: the
app reads the plugins folder only on start.

## The seven keys

The key names in the app are German; this table says what each one does.

| Key in the app | A press does | State |
| --- | --- | --- |
| **Aufnahme** (recording) | start / stop the recording on the camera | red while the camera records |
| **Tracking** | deep tracking on / off | blue while tracking runs |
| **Pendelfahrt** (patrol) | patrol between the two saved positions on / off | yellow while it runs |
| **Replay speichern** | write the last seconds from the service's memory to a clip | flashes for 2 s |
| **Preset** | drive preset N | — (N is set in the settings) |
| **Status** | display only; a press refreshes at once | title `86% REC TRK`; warning face below 15 % battery or while the camera is not connected |
| **LunaBridge öffnen** | bring the client's window forward; starts the client if it is not running | — (path in the settings) |

State and titles come from the running client: the plugin polls the endpoint right after every press
and then once a second while a key is visible. If the client cannot be reached, the status key turns
grey and the titles keep their last value.

Press a key in the app and its **property inspector** opens on the right: **Endpoint** (default
`http://127.0.0.1:17823`) and **Client path** (one setting for all keys), plus the preset number for
the preset key.

## Settings

- **Endpoint** — change it only if the client listens somewhere else. No trailing slash.
- **Client path** — the *LunaBridge öffnen* key needs it only when the client is installed in an
  unusual place.

With no client path set, the plugin looks for `%ProgramData%\LunaBridge\client\LunaBridge.Client.exe`
(where the LunaBridge installer puts it), then for
`%LOCALAPPDATA%\LunaBridge\LunaBridge.Client.exe`. If it finds neither, the key shows **`Pfad fehlt`**
instead of quietly doing nothing.

## When something does not work

| What you see | Cause and fix |
| --- | --- |
| the status key reads **offline** | the client is not running, or the endpoint is wrong. Start LunaBridge, press the key again. |
| there is no **LunaBridge** category | Stream Deck did not read the plugins folder. Quit Stream Deck completely and start it again. |
| a key shows `Pfad fehlt` | no client path set and none found. Set it in the property inspector. |
| the keys react but the camera does nothing | the client is up but not connected to the camera. Look at the LunaBridge client itself, not at the deck. |
| a preset key does nothing | no preset number set, or that preset is empty on the camera. |

## Uninstall

Remove the plugin in Stream Deck's own plugin list, or — with Stream Deck closed — delete the folder
`%APPDATA%\Elgato\StreamDeck\Plugins\com.lunabridge.control.sdPlugin`.

## Good to know

- The key labels are currently **German** in every language, because the plugin ships German labels;
  the table above maps each one. Localised labels are a follow-up, not a promise.
- Building, testing and releasing the plugin: [DEVELOPMENT.md](DEVELOPMENT.md) (German).

## License

Apache-2.0, like LunaBridge itself — see [LICENSE](../../LICENSE).