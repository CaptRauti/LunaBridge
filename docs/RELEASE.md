# Release bauen und veroeffentlichen

## 1. Version setzen

- `Directory.Build.props` auf die neue Fassung heben (Anzeigeversion fuer Dev-Builds).
- Massgeblich fuer das Release ist `-Version` von `build-release.ps1`.

## 2. Bauen

```
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.1.5
```

Ergebnis in `packaging\out\`:

| Datei | Zweck |
|---|---|
| `LunaBridge-1.1.5-win-x64.zip` | das Installationsarchiv |
| `LunaBridge-1.1.5-win-x64.zip.sha256` | Pruefsumme, **Pflicht** (siehe unten) |

Das Skript legt die `.sha256` seit 1.1.1 selbst an. Es stempelt ausserdem die Assembly-Version
(`-p:Version`) und schreibt `VERSION` in die Nutzlast, in `app\` und in `client\`.

Vor dem Upload das **fertige Archiv** pruefen, nicht nur den Build-Exit: die drei `VERSION`-Dateien
mussen die neue Fassung tragen, `VersionInfo.ProductVersion` der Client-EXE muss `<Version>+<sha>`
sein, und der Installer im Archiv muss byteweise `packaging\install\Install-LunaBridge.ps1`
entsprechen — sonst verteilt man das alte Staging.

## 3. Erst pushen, dann Release anlegen — immer ZWEI Assets

**Die Reihenfolge ist Pflicht.** Das Tag entsteht serverseitig am aktuellen Remote-Tip. Erst
`git ls-remote origin refs/heads/main` gegen `git rev-parse HEAD` stellen; erst wenn beide gleich
sind, das Release mit `target_commitish=<sha>` anlegen — ein waehrend laufendem Push angelegtes
Release taggt den vorherigen Commit.

Haengt `git push` (Kindprozess `git-credential-manager.exe`, oft ~20 Minuten unsichtbar), nicht
warten: mit Token-URL ohne Helper pushen und danach `git fetch origin`, sonst meldet `git status`
weiter „ahead".

```
git -c credential.helper= push "https://x-access-token:$TOK@github.com/CaptRauti/LunaBridge.git" main
```

Release anlegen (Notes im Feld `body`; Token aus `hermes\.env` als `GITHUB_TOKEN` oder aus
`git credential fill`):

```
curl -s -X POST -H "Authorization: token ***" -H "Content-Type: application/json" \
  -d '{"tag_name":"v1.1.5","target_commitish":"<sha>","name":"LunaBridge 1.1.5","body":"...","draft":false,"prerelease":false}' \
  https://api.github.com/repos/CaptRauti/LunaBridge/releases
```

Der Selbst-Update-Weg im Client laedt **`<Archiv>.sha256`** als eigenes Release-Asset herunter und
bricht ab, wenn es fehlt (`UpdateChecker.VerifyAsync` → „Checksumme fehlt oder stimmt nicht").
Ein Release ohne Pruefsummen-Asset kann sich also nicht selbst aktualisieren.

```
TOK=<GitHub-Token>
TAG=v1.1.5
REL=$(curl -s -H "Authorization: token ***" \
  https://api.github.com/repos/CaptRauti/LunaBridge/releases | python -c \
  "import sys,json;print([r['id'] for r in json.load(sys.stdin) if r['tag_name']=='$TAG'][0])")

# Archiv (gross) - nativer Pfad, MSYS-Pfade schlagen hier still fehl
curl -X POST -H "Authorization: token ***" -H "Content-Type: application/zip" \
  --data-binary @packaging/out/LunaBridge-1.1.5-win-x64.zip \
  "https://uploads.github.com/repos/CaptRauti/LunaBridge/releases/$REL/assets?name=LunaBridge-1.1.5-win-x64.zip"

# Pruefsumme (klein, nicht vergessen!)
curl -X POST -H "Authorization: token ***" -H "Content-Type: text/plain" \
  --data-binary @packaging/out/LunaBridge-1.1.5-win-x64.zip.sha256 \
  "https://uploads.github.com/repos/CaptRauti/LunaBridge/releases/$REL/assets?name=LunaBridge-1.1.5-win-x64.zip.sha256"
```

Die Upload-Antwort traegt `digest: sha256:…` — gegen das lokale `sha256sum` stellen. Das ist der
einzige Beleg, welches Paket oben liegt; die Groesse allein sagt nichts.

## 4. Pruefen — anonym, genau der Weg des Clients

```
curl -s https://api.github.com/repos/CaptRauti/LunaBridge/releases/latest
curl -sL https://github.com/CaptRauti/LunaBridge/releases/download/v1.1.5/LunaBridge-1.1.5-win-x64.zip.sha256
curl -sL -o /dev/null -w '%{http_code} %{size_download}\n' -r 0-3 \
  https://github.com/CaptRauti/LunaBridge/releases/download/v1.1.5/LunaBridge-1.1.5-win-x64.zip
```

`-L` ist beim Range-Request Pflicht: die Download-URL antwortet zuerst mit **302** auf den CDN, und
ohne `-L` liest man „302, 0 Bytes" — das sieht wie ein kaputtes Paket aus, ist aber nur der
Redirect. Mit `-L` kommt 206 (nicht 200) und die ersten vier Bytes sind `PK\x03\x04`.

Antwortet `releases/latest` mit **HTTP 403 „API rate limit exceeded"**, ist das die anonyme
Stundengrenze pro IP (60 Anfragen) — kein Release-Fehler. Der ZIP-Download ueber
`github.com/.../releases/download/...` ist davon nicht betroffen. Dann mit Token wiederholen
(5000 Anfragen/Stunde) und das Ergebnis als „authentifiziert geprueft" berichten.

Abnahmekriterien: `tag_name` ist die neue Fassung, **beide** Assets `state = uploaded` und in der
Groesse passend, `digest` gleich dem lokalen SHA256, der **Inhalt** der heruntergeladenen `.sha256`
ist `<sha>  <archivname>` (genau diese Datei liest `UpdateChecker`), und der Range-Request auf das
ZIP liefert HTTP 206 mit der Signatur `PK\x03\x04`. Ein `POST /releases` allein beweist nichts —
erst diese Kontrolle zeigt, was ein fremder Rechner wirklich zieht.

Ist ein Paket defekt und noch **ohne Downloads**, das alte Release samt Tag entfernen
(`DELETE /releases/<id>`, `DELETE /git/refs/tags/<tag>`), `-Version <patch>` neu bauen und neu
veroeffentlichen — eine einzige, korrekte Fassung im Umlauf ist besser als eine defekte mit Hinweis.
