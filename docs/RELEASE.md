# Release bauen und veroeffentlichen

## 1. Version setzen

- `Directory.Build.props` auf die neue Fassung heben (Anzeigeversion fuer Dev-Builds).
- Massgeblich fuer das Release ist `-Version` von `build-release.ps1`.

## 2. Bauen

```
powershell -ExecutionPolicy Bypass -File packaging\build-release.ps1 -Version 1.1.2
```

Ergebnis in `packaging\out\`:

| Datei | Zweck |
|---|---|
| `LunaBridge-1.1.2-win-x64.zip` | das Installationsarchiv |
| `LunaBridge-1.1.2-win-x64.zip.sha256` | Pruefsumme, **Pflicht** (siehe unten) |

Das Skript legt die `.sha256` seit 1.1.1 selbst an. Es stempelt ausserdem die Assembly-Version
(`-p:Version`) und schreibt `VERSION` in die Nutzlast, in `app\` und in `client\`.

## 3. Veroeffentlichen — immer ZWEI Assets

Der Selbst-Update-Weg im Client laedt **`<Archiv>.sha256`** als eigenes Release-Asset herunter und
bricht ab, wenn es fehlt (`UpdateChecker.VerifyAsync` → „Checksumme fehlt oder stimmt nicht").
Ein Release ohne Pruefsummen-Asset kann sich also nicht selbst aktualisieren.

```
TOK=<GitHub-Token>
TAG=v1.1.2
REL=$(curl -s -H "Authorization: token $TOK" \
  https://api.github.com/repos/CaptRauti/LunaBridge/releases | python -c \
  "import sys,json;print([r['id'] for r in json.load(sys.stdin) if r['tag_name']=='$TAG'][0])")

# Archiv (gross, ggf. mit --retry)
curl -X POST -H "Authorization: token $TOK" -H "Content-Type: application/zip" \
  --data-binary @packaging/out/LunaBridge-1.1.2-win-x64.zip \
  "https://uploads.github.com/repos/CaptRauti/LunaBridge/releases/$REL/assets?name=LunaBridge-1.1.2-win-x64.zip"

# Pruefsumme (klein, nicht vergessen!)
curl -X POST -H "Authorization: token $TOK" -H "Content-Type: text/plain" \
  --data-binary @packaging/out/LunaBridge-1.1.2-win-x64.zip.sha256 \
  "https://uploads.github.com/repos/CaptRauti/LunaBridge/releases/$REL/assets?name=LunaBridge-1.1.2-win-x64.zip.sha256"
```

Release-Notes mit demselben Token setzen (`PATCH /repos/.../releases/$REL`, Feld `body`).

## 4. Pruefen

```
curl -s -H "Authorization: token $TOK" \
  https://api.github.com/repos/CaptRauti/LunaBridge/releases/latest \
  | grep -E '"tag_name"|"name"'
curl -sL https://github.com/CaptRauti/LunaBridge/releases/download/v1.1.2/LunaBridge-1.1.2-win-x64.zip.sha256
```

Beide Assets muessen `"state": "uploaded"` zeigen, und die Pruefsumme muss zum Archiv passen
(`sha256sum packaging/out/LunaBridge-1.1.2-win-x64.zip`).
