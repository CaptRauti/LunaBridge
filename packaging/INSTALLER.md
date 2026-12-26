# Windows-Setup (zusaetzlich zum ZIP)

Windows x64, Windows PowerShell 5.1, .NET Framework 4.8 und winget. Vom Repo aus nach `build-release.ps1` mit einem vertrauenswuerdigen ZIP und dessen `.zip.sha256`:

```powershell
.\packaging\build-installer.ps1 -Version 1.3.0
.\packaging\test-installer.ps1 -From 1.2.9 -To 1.3.0
```

Optional `-Zip <Pfad>` fuer ein abweichend benanntes Archiv. `-Output <neuer Ordner>` fuer Wiederholungen: vorhandene Versionsverzeichnisse werden nicht ersetzt. Fuer Authenticode `-Thumbprint $thumbprint -TimestampServer $tsa` angeben (eigenes Code-Signing-Zertifikat mit privatem Schluessel in CurrentUser\My; Authenticode-kompatibler Zeitstempeldienst). Bei Signaturfehler kein Fallback. Ohne diese Parameter ist die EXE unsigniert. Das ZIP wird unveraendert eingebettet, nicht nachsigniert.

`packaging/out/setup/<Version>/` enthaelt Setup, SHA256 und ein lokales Singleton-Manifest. `winget validate --manifest <yaml>` prueft die Struktur; `Get-FileHash <exe>` muss InstallerSha256 entsprechen. Die URL setzt das exakt benannte Asset unter dem GitHub-Tag `v<Version>` voraus. Keine Online-Pruefung, kein Upload, kein Community-PR. ZIP und `.zip.sha256` bleiben fuer den Client erforderlich.

Setup ohne Argumente oder mit `/quiet` fordert bei Bedarf UAC an, ruft den enthaltenen PowerShell-Installer auf und reicht den Exitcode durch. Client vorher schliessen. `/extract <neuer Pfad>` nur ohne Erhoehung, keine Installation.

Der Test baut zwei lokale Releases, entpackt sie ohne UAC und nutzt nur `Copy-Payload` aus dem Arbeitsbaum in einem temporaeren Ordner unter `packaging/out`. Rollback bedeutet erneutes Einspielen der Vorversion, keine automatische Transaktion. Geprueft werden die erwarteten Dateien, nicht das Entfernen zusaetzlicher Dateien. Dienste, Registrierung, ACLs und UAC sind nicht Gegenstand dieses Tests.
