# LunaBridge — Entwürfe für den Umbau (Stand 2026-12-06)

Ziel: eine **steuerbare Zentrale**, die ab 1920×1080 ohne Scrollen und ohne Verwirrung funktioniert,
mit moderner Fläche und Hell/Dunkel. Alle echten Funktionen der heutigen App kommen vor — nichts
erfunden, nichts weggelassen. Jeder Entwurf ist klickbar (Hell/Dunkel-Umschalter, Kamerawechsel,
Aufnahme-Zustand).

Heutiger Ist-Zustand (die Referenz, gegen die die Entwürfe antreten): 1060×1000, GroupBox-Stapel
Status(10 Zeilen) → Vorschau (fest 230 px) → Video → Aufnahme → Tracking → Replay →
„Erweitert"-Expander (IP, Dienst, Qualität, Geometrie, Bild) → Kopf → Protokoll (fest 120 px) →
Fußzeile. Keine Stile, keine Themes, Farben fest verdrahtet (`#101010`, `#C62828`, `#2E7D32`, `#666`).

## Variante 1 — Cockpit (`001-cockpit/`)
**Haltung:** Werkzeug. Alles auf einem Bildschirm, drei Spalten, kein Scrollen.
- Links: Kameras als Karten mit Mini-Vorschau + Ausgabe (virtuelle Kamera, NDI).
- Mitte: große Vorschau, darunter zwei Reihen Griffe (Aufnahme/Replay/Tracking/Standbild,
  Pendelfahrt/Zentrieren/Wecken/Zoom zurück).
- Rechts: Kopfsteuerung (Zieh-Fläche, Gier/Nick/Zoom, Presets 1–4).
- Unten: Statusband als Pillen (Dienst, Verbindung, Adapter, Akku, SD, Temperatur) + Version/Credit.
- Stärke: maximaler Überblick, alles einen Klick weit. Schwäche: dicht, verzeiht keine 100 %-Skalierung
  an kleinen Displays.

## Variante 2 — Studio (`002-studio/`)
**Haltung:** Sendeplatz. Vorschau dominiert, Funktionen in einem unteren Deck mit Reitern.
- Oben: fünf Kennzahlen-Karten (Dienst, Verbindung, Bildweg, virtuelle Kamera, NDI).
- Mitte: Vorschau + Filmstreifen der letzten Aufnahmen; rechts Inspektor (Aufnahme, Kopf, Presets/Pendel).
- Unten: Reiter „Ausgabe & Qualität | Bildweg | Verbindung | Diagnose" — dort landen alle
  Verwaltungsfunktionen (Qualität, Geometrie, WLAN, Dienst starten/stoppen, Protokoll), die heute den
  „Erweitert"-Expander füllen.
- Stärke: wächst mit (Reiter statt Expander), wirkt professionell. Schwäche: mehr Klicks bis zur Tiefe.

## Variante 3 — Assistent (`003-assistent/`)
**Haltung:** Helfer. Erst Zustand im Klartext, dann drei große Griffe, alles andere unter „Mehr".
- Begrüßung: „Kamera 1 ist startklar — Bild läuft mit 30 Bildern/s." + Zustands-Chips.
- Kameras als zwei große Karten; die aktive ist farblich geführt.
- „Was möchtest du tun?" mit genau drei Aktionen (Aufnahme, Replay, Kopf ausrichten) + Hinweiszeile,
  die erklärt, wie man die virtuelle Kamera in Teams/OBS/Zoom wählt.
- Aufklappbar: „Mehr — Kopf, Presets, Bildweg, Verbindung, Diagnose" inkl. Klartext-Hilfe bei Störungen.
- Stärke: erklärt sich selbst, schwer zu verwirren, hell führt. Schwäche: für den täglichen Power-Gebrauch
  einen Klick zu tief.

## Vergleich

| Kriterium | Cockpit | Studio | Assistent |
|---|---|---|---|
| Dichte | hoch | mittel | niedrig |
| Überblick ohne Klick | sehr gut | gut | mittel |
| Selbst­erklärung | schwach | mittel | sehr gut |
| Eignung 1920×1080 | sehr gut | gut | sehr gut |
| Verwaltungsfunktionen | Statusband | Reiter-Deck | „Mehr" |
| Erstes Gefühl | Kontrollpult | Senderegler | freundlich |

Farbwelten: Cockpit = Schiefer/Teal, Studio = Graphit/Indigo, Assistent = warmes Papier/Orange mit
Petrol-Akzent. Alle drei mit Hell **und** Dunkel über dieselben Token-Namen.

## Nächster Schritt nach der Wahl
Die gewählte Richtung wird in WPF gegossen: ein `Themes/`-Wörterbuch mit Farb-/Abstands-/Form-Token
(Hell + Dunkel), Stile für Button/ComboBox/GroupBox/TextBlock (abgerundet, flach, Akzentfarbe statt
3D-Rahmen), Umbau von `MainWindow.xaml` auf das neue Raster **ohne** Änderung an `x:Name` oder
Handlern (das Code-Behind bleibt gültig), neue Texte in `Localization/Strings.de.xaml` **und**
`Strings.en.xaml`, Umschalter für Hell/Dunkel mit Merken in den Einstellungen, und in der Fußzeile
neben der Version: „Crafted by Rautenbach Fotografie + Medienproduktion".
