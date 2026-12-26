# LunaBridge 2.0 – macOS development build

Unverified on macOS. Target: macOS 13+, native architecture. Build from the repository root with Xcode command line tools, Python 3, .NET 8 SDK and FFmpeg. Runtime requires the matching .NET 8 runtime and `/opt/homebrew/bin/ffmpeg` or `/usr/local/bin/ffmpeg`.

```sh
dotnet test tests/LunaBridge.Portable.Tests -c Release
dotnet build src/LunaBridge.Mock.Cli -c Release
dotnet build macos/Feed -c Release
python3 macos/smoke.py
bash macos/build.sh
```

The smoke test uses the TCP mock, repository HEVC fixture, shared CameraLink and FFmpeg decoder. The Mac build separately tests NV12 packing and timestamps and builds `macos/out/LunaBridge.app`. CI packages a development artifact without provisioning; it cannot activate the system extension. No camera or signing credentials are required for these checks.

For a local signed build set `SIGN_ID` (codesign identity), `TEAM_ID`, `APP_PROFILE` and `EXT_PROFILE` (absolute profile paths) before running `bash macos/build.sh`. Use a clean output directory when changing signing modes. Profiles must match `org.lunabridge.Client` (system extension installation) and `org.lunabridge.Client.Camera` (sandbox and application group `TEAM_ID.org.lunabridge.Client.Camera`). Replace these identifiers consistently in Swift, build.sh and bundle.py if using other registrations. Signing, provisioning and notarization are not verified; no distribution package is provided.

Copy the signed app to /Applications. Enable camera, approve the request in System Settings, then Start. Join the camera Wi-Fi manually first. For a local test instead run `dotnet run -c Release --project src/LunaBridge.Mock.Cli -- --loop --hevc tests/LunaBridge.Core.Tests/TestData/preview.hevc` and enter `127.0.0.1`. Select LunaBridge in a separate video application and confirm moving video, stop/restart, reconnect and removal. Preview alone does not prove virtual camera output. Repeat on each physical camera including simultaneous camera-display preview.

After the first frame, click Left/Right/Up/Down for a short stick pulse with automatic release, Center to recenter, or 1x/2x/4x for zoom. `Feed HOST PORT FFMPEG --ptz` accepts these exact button labels, one per stdin line; EOF stops the helper. Commands share the video CameraLink. Diagnostics go to stderr, only NV12 to stdout. The smoke test checks stick and center sends (not physical motion), mock zoom readback, invalid input and shutdown while streaming.

Scope: one host on TCP 6666, unfiltered 1280x720 NV12, nominal 30 fps. No audio, BLE/Wi-Fi onboarding, interface pinning, multi-camera, NDI, recording, camera display toggle, background daemon or Windows feature parity. No frames are generated when the feed is absent.
