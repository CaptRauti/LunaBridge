# Design note: Station mode & multi-device (2+ Lunas)

Status: **evaluation** — revisit once single-device live view works against real
hardware. Not scheduled yet.

## Why this exists

Two Lunas both default to **AP mode** with the *same* address (`192.168.42.1`).
That collides: you cannot reach two of them at once, and each camera AP needs its
own Wi-Fi adapter to talk to.

## The lever: station mode

> **Likely not available on the Luna.** OpenInstaCine's support page states the
> Luna **"only connects over its own Wi-Fi: router and hotspot setups are not
> supported"**. Cross-checked 2026-11: treat infrastructure/station mode as
> **unconfirmed and probably absent**. If that holds, two Lunas cannot share one
> network — each needs its own adapter (and its own AP at `192.168.42.1`), so
> multi-device becomes "N adapters, N isolated AP links", not "N cameras on one
> LAN". Re-verify against firmware before designing around it.

The camera *can* reportedly join an existing network as a **client** on some
Insta360 models (documented for OpenCine apps generally). If the Luna turns out to
support it, the consequences would be:

- The camera gets a **DHCP address on the infrastructure LAN** instead of being
  the AP, so **no dedicated second adapter per camera** and multiple cameras can
  coexist on one network.
- The controller service reaches each camera at its own `IP:6666`.
- Bluetooth LE is still **per camera** (identity + credentials + wake).

## Metal consequences for the service

The service must become **multi-session**, not single-camera:

```
CameraSession (per device)            x N
  ├─ link:      BLE (pair/wake)  +  TCP 6666 (UCD2 control + live)
  ├─ identity:  serial (compare BLE serial vs TCP serial — do NOT trust IP)
  ├─ demux:     type-1 media frames -> HEVC Annex-B AUs (substream 0x20)
  ├─ decode:    Media Foundation -> NV12
  └─ ring:      shared-memory ring buffer ("LunaA", "LunaB", ...)
Virtual camera (per device)            x N
  └─ DirectShow filter instance reading its own ring
```

Key questions to settle when we get there:

1. **Discovery / addressing** — manual IP per camera, or scan the LAN. BLE gives
   the serial + credentials; the LAN address comes from DHCP. Cache both, keyed
   by serial.
2. **Virtual-camera multiplicity** — a DirectShow CLSID is a single filter
   registration. To expose *two* cameras, either
   (a) instantiate the filter once per device and let the app pick, or
   (b) register multiple CLSIDs ("LunaBridge — Luna A" / "— Luna B"), or
   (c) one filter that enumerates its rings. Decide in Phase 5.
3. **Bandwidth / airtime** — each preview is HEVC 720p25. Two streams is small in
   *bitrate* terms but real in Wi-Fi airtime; measure on the target AP before
   promising smooth dual preview.
4. **Hybrid fallback** — one camera in station mode on the LAN, the other kept on
   the dedicated second adapter in AP mode. The service should not assume a single
   transport model.

## Not decided / open

- Does the camera keep station mode across power cycles, or re-pair per session?
- Does it accept a fixed/static address, or DHCP only?
- Any per-camera preview-format control (unconfirmed — the live-start body is
  fixed; see `PROTOCOL-NOTES.md`).
