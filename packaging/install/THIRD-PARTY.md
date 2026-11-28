# Fremdkomponenten in diesem Archiv

[English](THIRD-PARTY.en.md) | **Deutsch**

## ffmpeg (`payload\bin\ffmpeg.exe`)

* Zweck: Dekodiert den H.265-Stream der Kamera. Der Dienst läuft als
  LocalSystem-Konto und sieht keinen Benutzer-PATH — deshalb wird die Datei
  mitgeliefert statt vorausgesetzt.
* Herkunft: freier Static-Build für Windows x64 (gyan.dev / BtbN-Build).
* Lizenz: **GPL** (der Build enthält u. a. x265). Weitergabe ist erlaubt,
  solange Lizenz und Quellcode-Verweis mitgegeben werden.
* Quellcode: <https://ffmpeg.org/download.html> · Lizenztext: <https://ffmpeg.org/legal.html>
* Diese Datei fällt nur unter die GPL; der Rest von LunaBridge ist davon
  unabhängig (der Dienst ruft ffmpeg als eigenes Programm auf).

Bei Weitergabe außerhalb dieses Projekts bitte Lizenztext und Quellenangabe
mitnehmen.

## Laufzeitumgebungen (in `payload\app` und `payload\client`)

Die .NET-8-Laufzeit ist self-contained eingebettet (MIT-Lizenz, Microsoft).
Dadurch braucht der Ziel-PC keine .NET-Installation.

## Windows-SDK-Projektionen

`Microsoft.Windows.SDK.NET.dll` und `WinRT.Runtime.dll` stammen aus den
C#/WinRT-Projektionen (MIT, Microsoft) und sind Teil der veröffentlichten
Anwendung.
