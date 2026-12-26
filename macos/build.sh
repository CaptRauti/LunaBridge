#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"
case $(uname -m) in
  arm64) rid=osx-arm64 ;;
  x86_64) rid=osx-x64 ;;
  *) exit 2 ;;
esac
export MACOSX_DEPLOYMENT_TARGET=13.0
app=out/LunaBridge.app/Contents
ext=$app/Library/SystemExtensions/org.lunabridge.Client.Camera.systemextension/Contents
mkdir -p "$app/MacOS" "$ext/MacOS" "$app/Helpers"
python3 bundle.py "$app" "$ext" "${TEAM_ID:-UNSIGNED}"
dotnet publish Feed -c Release -r "$rid" --self-contained true -p:PublishSingleFile=true -p:DebugType=None -o "$PWD/$app/Helpers"
xcrun swiftc -swift-version 5 -O Video.swift Camera/main.swift -o "$ext/MacOS/Camera"
xcrun swiftc -swift-version 5 -O Video.swift Client/*.swift -o "$app/MacOS/LunaBridge"
xcrun swiftc -swift-version 5 Video.swift Tests/main.swift -o out/video-tests
out/video-tests
plutil -lint "$app/Info.plist" "$ext/Info.plist" out/*.entitlements
test -x "$app/Helpers/Feed"
if [[ -n ${SIGN_ID:-} ]]; then
  : "${TEAM_ID:?}" "${APP_PROFILE:?}" "${EXT_PROFILE:?}"
  cp "$APP_PROFILE" "$app/embedded.provisionprofile"
  cp "$EXT_PROFILE" "$ext/embedded.provisionprofile"
  codesign -f -s "$SIGN_ID" --options runtime --entitlements out/Feed.entitlements "$app/Helpers/Feed"
  codesign -f -s "$SIGN_ID" --options runtime --entitlements out/Camera.entitlements "$ext/.."
  codesign -f -s "$SIGN_ID" --options runtime --entitlements out/Client.entitlements "$app/.."
  codesign --verify --deep --strict "$app/.."
else
  rm -rf "$app/Library/SystemExtensions/org.lunabridge.Client.Camera.systemextension"
  codesign -f -s - "$app/Helpers/Feed"
  codesign -f -s - "$app/.."
  codesign --verify --deep --strict "$app/.."
fi
