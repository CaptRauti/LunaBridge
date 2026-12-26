# LunaBridge roadmap

## Available

- **Capture:** Luna Ultra over Wi-Fi, virtual camera and optional NDI output. Two cameras use separate adapters and services.
- **Framing:** save six pan, tilt, zoom and lens presets per camera; recall with Ctrl+1 through Ctrl+6.
- **Studio:** check exposure with zebra and histogram, check focus with peaking. Guides stay in the preview. The default output remains unfiltered 720p.

See [implementation history](../README.md#status), [Studio overview](../README.md) and [compatibility evidence](COMPATIBILITY.md). A feature being available does not certify every receiving app.

## Proposed next checks — no release dates

1. **Receiver tests:** record OS build, receiver version, selected device and live video after reopening Teams and OBS. Promote only the combinations actually tested.
2. **Two-camera checks:** verify preset recall independently on each camera while both feeds run. Check whether each camera's own display preview can be enabled without interrupting its stream.

These are validation goals, not promised features or completed measurements. [Report a result](https://github.com/CaptRauti/LunaBridge/issues/new) with the details in the matrix. Omit credentials and personal information.
