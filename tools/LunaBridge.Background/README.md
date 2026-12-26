# LunaBridge.Background (optional, Windows x64)

Separater Python-Prozess, kein Dienst, kein Kamera-Treiber. Nur die Einrichtung braucht Netz. Keine Bilder werden hochgeladen. PowerShell in diesem Ordner:

```powershell
py -3.11 -m venv .venv
$py = '.\.venv\Scripts\python.exe'
& $py -m pip install numpy==1.26.4 opencv-python==4.11.0.86 onnxruntime
curl.exe -fL https://media.githubusercontent.com/media/opencv/opencv_zoo/48b10fa505aeb51fbd127fc60a5c660040e823b7/models/human_segmentation_pphumanseg/human_segmentation_pphumanseg_2023mar.onnx -o pp.onnx
& $py background.py --blur --auto
# alternativ: --replace .\studio.jpg oder --auto allein
```

PPHumanSeg, PaddlePaddle Authors (2021), [OpenCV Zoo, Apache-2.0](https://github.com/opencv/opencv_zoo/blob/48b10fa505aeb51fbd127fc60a5c660040e823b7/models/human_segmentation_pphumanseg/LICENSE). Kein Modell im Repo. SHA-256 vor jeder Inferenzsitzung geprueft: `552d8a984054e59b5d773d24b9b12022b22046ceb2bbc4c9aaeaceb36a9ddf24`. Optional in eigener Umgebung `onnxruntime-gpu` statt `onnxruntime`, passende CUDA/cuDNN-Laufzeit und `--cuda`; Provider-Ausgabe beachten (CPU-Fallback moeglich). Nur Inferenz GPU-faehig.

Eingang `Global\LunaBridgeFrames` muss laufen; `--source LunaBridgeFrames` fuer lokalen Ring. Nur lesend, neuestes Bild. Ausgabe ausschliesslich `LunaBridgeBackgroundFrames` in derselben Windows-Sitzung (FrameRing v2, NV12, vier Slots, Originalgroesse, Zeit und Index). Leser z.B. `Ring('LunaBridgeBackgroundFrames').read()` bei gehaltenem Ring; kein automatisches Routing zu OBS/NDI. Beenden mit Strg+C. Bei belegtem Ausgang zuerst alte Leser schliessen. Nach Geometriewechsel oder 5 s Stillstand neu starten.

## CPU-Test ohne Kamera

```powershell
curl.exe -fL https://raw.githubusercontent.com/scikit-image/scikit-image/v0.24.0/skimage/data/astronaut.png -o astronaut.png
& $py check.py pp.onnx astronaut.png
```

NASA-Portrait: Personenscore Gesicht 0.9998, Wand 0.0019. Tests pruefen Erhalt des Gesichtspixels, Hintergrundersetzung und reduzierte Kantenenergie. Zehn Wiederholungen links im 720p-Bild durch zwei isolierte Test-Ringe: Ausschnittbreite nach Glaettung 83 %, Zentrum bei 26 % von links. Kein Test an Kameras, bewegten Motiven oder GPU; keine FPS-Zusage. Langsame Verarbeitung ueberspringt Bilder.

192x192-Maske: Haare, schnelle Bewegung und Gegenlicht koennen Fehler verursachen. Unschaerfe kann Saeume zeigen, Ersatzbild wird gestreckt. Kein verlaesslicher Sichtschutz. Digitalzoom folgt der groessten zusammenhaengenden Person, kann zwischen Personen wechseln, bei bildfuellendem Motiv bleibt Vollbild. Ohne Erkennung gleitet der Ausschnitt zurueck. Keine Gimbal-Steuerung.
