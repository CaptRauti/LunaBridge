# LunaBridge compatibility

**Measured** means the linked project record reports a hardware result. **Documented** identifies an installation target or route, not a passing test in every application or version. Missing entries are unknown, not failures.

| Setup | Evidence | Scope and source |
| --- | --- | --- |
| Insta360 Luna Ultra over Wi-Fi | Measured | [Status, steps 2–6](../README.md#status): decoded 720p30, installed service. Optional scaling does not change the input resolution. |
| Two Luna Ultra cameras | Measured | [Status, step 25](../README.md#status): both streams at 30 fps after adapter binding. [One adapter per camera](../README.md#two-cameras-two-adapters). Not a test of every control on both cameras. |
| ffmpeg / DirectShow | Measured | [Status, step 5](../README.md#status): real-camera capture through the virtual filter. |
| Windows 10 version 2004+ or Windows 11, x64 | Documented | [Installer requirements](../README.md#download--install). Not a per-build test list. |
| OBS / DirectShow | Documented | [Device selection](../README.md#download--install): LunaBridge Virtual Camera. The ffmpeg test does not verify OBS. |
| Teams, Windows Camera, Chrome, Edge / Media Foundation | Documented | [Device selection](../README.md#download--install): LunaBridge (Windows virtuelle Kamera). Do not assume DirectShow alone is sufficient. |
| OBS with DistroAV, vMix, NDI Studio Monitor | Documented | [NDI output](../README.md#ndi-output): install NDI 5 or 6 runtime on the service PC. Look for MACHINENAME (LunaBridge). |

## Add evidence

[Open an issue](https://github.com/CaptRauti/LunaBridge/issues/new) with LunaBridge version, camera model and firmware, Windows build, adapter, receiver version, device name, steps and observed result. For two cameras report each separately. Remove network identifiers and secrets. See [planned checks](ROADMAP.md).
