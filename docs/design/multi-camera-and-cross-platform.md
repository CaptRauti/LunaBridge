# Design note: multiple cameras & cross-platform (Linux / macOS)

Status: **evaluation** — companion to `station-mode-multi-device.md` (which covers the
Wi-Fi/station-mode side in detail). This note covers the software architecture for
"several Lunas on one PC" **and** for taking LunaBridge off Windows.

Community feedback drove this: people run more than one camera, and people ask for
Linux / macOS. Both requests multiply the same thing — a capture pipeline and a
virtual device that must exist **once per camera**, on **more than one OS**.

Nothing here is committed. It is a proposal to argue about.

---

## 1. The two axes

| Axis | What multiplies | Hardest part |
|---|---|---|
| **A. Many cameras, one host** | capture session + virtual camera, ×N | the camera APs all sit at `192.168.42.1`; the host must route each socket to the *right* adapter |
| **B. Many platforms** | the presentation layer (virtual cam) and the adapter/BLE control | Windows APIs (MF, DirectShow, netsh, WinRT BLE) are not portable |

They are not independent: if the camera inventory and the ring-naming are done right
for axis A, the same abstraction carries axis B (each OS just supplies a different
"presentation" backend per inventory entry).

---

## 2. Constraints (already measured — do not relitigate)

- **Camera AP = one client at a time, fixed `192.168.42.1`, SSID `Insta360 Luna Ultra.OSC`.**
  A PC associated with a camera's AP locks the operator's phone out of *that* camera.
  The rule is **per camera**, so it does not get worse with N cameras — but it means
  each camera still needs its own dedicated adapter.
- **Station mode is unconfirmed and probably absent** on the Luna (see the sibling
  note). Work on the assumption **N cameras ⇒ N Wi-Fi adapters, N isolated AP links.**
  Re-verify against firmware before designing anything around a shared LAN.
- **Live preview is HEVC 1280×720 @ ~30 fps, no audio** on the Wi-Fi path. Two links
  on two *separate* radios do **not** share airtime — the earlier "measure the shared
  AP" concern only applied to the (probably impossible) station-mode-on-one-LAN case.
- **Decode is an ffmpeg child process** (`FfmpegHevcDecoder` pipes Annex-B HEVC in,
  NV12 out). That is **already portable** — Linux and macOS ship ffmpeg. There is no
  need to port an MF/Media-Foundation decoder.
- **USB is file-transfer only** on the Luna (closed, measured). Live stays on WiFi/TCP 6666.

### 2.1 Measured with two cameras (hardware test)

Two adapters, two Lunas, both associated:

| Interface | Adapter | ifIndex | SSID | local IP | gateway |
|---|---|---|---|---|---|
| WLAN 3 | TP-Link USB | 39 | `Luna Ultra 9SVKRS.OSC` | 192.168.42.193 | 192.168.42.1 |
| WLAN 4 | Realtek 8812AU | 46 | `Luna Ultra XXXXXX.OSC` | 192.168.42.248 | 192.168.42.1 |

Confirmed on hardware:

- **Both cameras are `192.168.42.1`** — as predicted. The host address *happened* to
  differ this time (`.193` / `.248`) but it is DHCP-assigned per camera and **may
  collide** after a reconnect, so the address must never be the key.
- **Interface pinning works and is the answer.** `setsockopt(IPPROTO_IP,
  IP_UNICAST_IF, htonl(ifIndex))` routes the socket out the selected adapter with no
  reference to the (possibly colliding) local address: ifIndex 39 → `.193` (camera A),
  ifIndex 46 → `.248` (camera B). A plain `bind(sourceIP)` also works *while the
  addresses differ*; `IP_UNICAST_IF` is the collision-proof form. **Use ifIndex.**
- **The TCP 6666 greeting carries no identity.** Both cameras (and repeated connects
  to the same one) return the byte-identical banner
  `55 44 43 44 32 01 0c 05 01 00 00 00 00 11 28 34 b2` (`"UCD2"…`). So the socket
  stream alone cannot say *which* camera answered — the adapter is the only transport
  level discriminator.
- **Identity source = the SSID tail = the serial tail.** The camera's BLE serial is
  e.g. `BTLA3ABD9SVKRS` and the AP SSID is `Luna Ultra 9SVKRS.OSC` — the SSID carries
  the serial's last 6 characters. Read the associated SSID per adapter (or the serial
  over BLE) to label each session; never trust the IP.
- **Co-channel note:** both camera APs currently sit on **5 GHz channel 36** (the
  cameras choose their channel; we cannot set it). The two adapters therefore contend
  for the same channel even though the links are separate — contrary to the earlier
  "separate radios ⇒ separate airtime" assumption. Verify throughput under two
  simultaneous previews, and treat the channel as not under our control.
- Port 80 is an nginx instance on both cameras (`/osc/info` → 404); no useful identity
  there either. Identity comes from SSID/BLE.

### 2.2 Operational findings from the two-camera run

- **The camera serves exactly ONE TCP client.** A probe that connected to the camera the
  running service was already using made the camera drop the *service* and then drop the
  probe again in turn — both sides kept kicking each other out, the probe got only ~13 AUs
  and the service logged a reconnect loop. Two cameras are fine (one client each); two
  clients on the *same* camera are not. Never point a second tool at a camera that a
  service session already holds.
- **The camera's AP switches itself off, and Windows then silently roams the spare
  adapter.** Luna 2's AP disappeared (its WiFi was off again) and WLAN 4 immediately
  joined `RTBNETAX` — same channel 36, saved profile, so nothing looked wrong on the
  surface while `.42.1` became unreachable. Fix: give the Luna profile priority on its
  interface — `netsh wlan set profileorder name="Luna Ultra XXXXXX.OSC" interface="WLAN 4"
  priority=1` — and treat "camera AP present?" as a precondition before every session.
- **Two adapters on `192.168.42.x` produce duplicate routes, and the cameras hand out
  default gateways.** With both links up, `192.168.42.0/24` existed twice (Idx 39 *and* 46,
  same metric) plus **two `0.0.0.0/0` routes via 192.168.42.1** — the camera's DHCP
  advertises itself as gateway. An unpinned connect to `192.168.42.1` therefore picks an
  interface by OS preference, and internet traffic can be offered a camera as next hop.
  Consequences: pin every camera socket (`IP_UNICAST_IF`, ifIndex) and do not let the
  camera links install default routes. This is why the same IP on both cameras works at
  all — the interface, not the address, chooses the camera.
- **`FrameRing.Create` stalled ~80 s** when the service was started as an ordinary console
  process (no `--service`): an unprivileged process cannot create a `Global\` mapping, and
  `MemoryMappedFile.CreateOrOpen` took **82,033 ms** on the *absent* global name before
  throwing `InvalidOperationException: Cannot create file mapping.` (the session-local
  candidate then succeeded in 0 ms).
  Fixed in `FrameRing.Create` — probe with `MemoryMappedFile.OpenExisting` first and skip
  the global candidate when it is neither present nor creatable.
- Port 80 is an nginx instance on both cameras (`/osc/info` → 404); no useful identity
  there either. Identity comes from SSID/BLE.

---

## 3. Axis A — several cameras on one PC

### 3.1 The real crux: addressing, not decoding

Every Luna is the AP at `192.168.42.1`. Two adapters both join a `192.168.42.0/24`
link to their own camera — so **both host interfaces can end up with an identical
local address** (both cameras hand "the first client" the same `.193` from their own
independent pool). A plain `connect("192.168.42.1")` is then ambiguous: routing may
pick either interface.

**The socket must be pinned to its interface, not left to the routing table.**

- Windows: `setsockopt(IPPROTO_IP, IP_UNICAST_IF, ifIndex)` (or bind to the adapter's
  local address when the addresses happen to differ). `IP_UNICAST_IF` is the reliable
  lever when the addresses collide.
- This is the **first thing to measure** (§8, Q1). Until a two-adapter test shows
  each socket reaches *its* camera, nothing else in axis A is worth building.

### 3.2 Session model

Today the service is single-session: `LunaBridgeEngine.RunAsync` owns one
`CameraLink`, one `FfmpegHevcDecoder`, one `FrameRing`, one `VirtualCameraHost`.
Refactor to:

```
LunaBridgeService
 ├─ CameraSession(serial=A)         CameraSession(serial=B)
 │   ├─ adapter  : "WLAN 3"          ├─ adapter  : "WLAN 4"
 │   ├─ Wi-Fi    : join A's AP       ├─ Wi-Fi    : join B's AP
 │   ├─ socket   : pinned to ifIndex ├─ socket   : pinned to ifIndex
 │   ├─ Link     : TCP 6666 UCD2     ├─ Link     : TCP 6666 UCD2
 │   ├─ Decode   : ffmpeg → NV12     ├─ Decode   : ffmpeg → NV12
 │   ├─ Ring     : …Frames.A         ├─ Ring     : …Frames.B
 │   ├─ Vcam(MF) : "LunaBridge A"    ├─ Vcam(MF) : "LunaBridge B"
 │   └─ DShow    : CLSID_A           └─ DShow    : CLSID_B
```

**Identity is the serial** (reported by BLE *and* by the TCP 6666 session) — never the
IP, because all cameras are `192.168.42.1`. Settings become a list of camera profiles
keyed by serial (§6.4).

> **Decided (Stefan):** parallel inputs are distinguished by **network adapter**, plus
> the **camera serial** where available. Both cameras *will* have identical IPs, so no
> design may key on the address. The original app builds strictly **1:1 connections**
> (one camera ↔ one link ↔ one decode) — which is exactly why the engine must be
> wrapped into a per-camera session that can be instantiated N times rather than
> reusing a single global link.

**Key = (adapter ifIndex, camera serial).** The adapter selects the route; the serial
identifies the camera and is what settings/labels are stored against, so a camera may
move between adapters without losing its profile.

### 3.3 Endpoints that must "move along"

Every hard-coded single-camera name in the codebase becomes per-camera:

| Today (single) | Multi-camera |
|---|---|
| `FrameRing.DefaultName = "LunaBridgeFrames"` | `LunaBridgeFrames.<serial-or-slot>` |
| `RingFrameSource.cpp kRingNames[]` (hard-coded) | ring name passed in, chosen per instance |
| `LunaBridgeVirtualCam.cpp kRingName = "LunaBridgeFrames"` (hard-coded) | same |
| MF `DefaultFriendlyName = "LunaBridge"` | `LunaBridge (Luna A)` / `(Luna B)` |
| MF `DefaultSourceClsid` (one CLSID) | see §4.1 |
| DShow one `CLSID_LunaBridgeVirtualCam` + `LBCAM_FRIENDLY_NAME` | one CLSID + name per camera |
| control pipe `"lunabridge-control"` | one pipe carrying a camera id (preferred), or `…-A/-B` |
| `LunaBridgeSettings` flat single-camera | `List<CameraProfile>` |

The rings live in the **global** namespace (`Global\…`) today because the MF Frame
Server runs in session 0. Per-camera rings keep that; the name is the only change.

---

## 4. Multi virtual-camera / multi-endpoint mechanisms

There are **two** presentation mechanisms on Windows today, and they multiply
differently. Both must be solved for "all apps to see all cameras".

### 4.1 Media Foundation virtual camera (Teams, Chrome, Win11 Camera)

`MFCreateVirtualCamera(type, lifetime, access, friendlyName, sourceId, …)` — the docs
say the camera is **"keyed off the parameters passed in"** and `sourceId` is *"the
unique CLSID of the custom media source to be activated for this virtual camera"*.
That leaves two designs:

- **(A) One CLSID, N cameras.** Register `CLSID_VCam` once; call `MFCreateVirtualCamera`
  N times with distinct `friendlyName` + the same `sourceId`. The Frame Server then
  instantiates the media source once per camera, and the source picks its ring from a
  per-instance attribute. The source already `CopyAllItems`-copies its attributes in
  `MediaSource::Initialize`, so there is a natural hook — **but whether the per-camera
  identity actually reaches the source must be verified** (§8, Q2).
- **(B) One CLSID per camera.** Register `CLSID_A → "LunaBridge (Luna A)"`,
  `CLSID_B → "LunaBridge (Luna B)"` — same DLL, `DllGetClassObject` maps each CLSID to a
  source bound to its own ring. Matches the "unique CLSID … for this virtual camera"
  wording literally, and is deterministic. Cost: N registry entries.

**Recommendation: build (B), keep (A) as an option.** The DirectShow side (§4.2)
*requires* per-CLSID registration anyway, so a small **camera inventory** table — one
row per camera: `{ serial, display name, ring name, MF CLSID, DShow CLSID }` — drives
both mechanisms uniformly. Also confirm a single process may hold N concurrent
`IMFVirtualCamera` objects (expected; assert with a probe).

### 4.2 DirectShow source filter (OBS, Zoom, ffmpeg, DS-only apps)

DirectShow device enumeration is **strictly per CLSID** registered in
`CLSID_VideoInputDeviceCategory`. One filter class = one device; there is no way to
expose N devices from a single registration. **M = N CLSIDs, one DLL, each instance
opens its own ring.** No alternative — today's single `CLSID_LunaBridgeVirtualCam` +
single `kRingName` becomes one pair per inventory row.

So Windows multi-cam converges on: **one DLL, a table of camera instances, N MF
cameras + N DShow devices, N rings.**

---

## 5. Service topology: one multi-session service vs N process instances

| | **one multi-session service** | **N process instances** |
|---|---|---|
| install | one Windows service | N services (`LunaBridge-A`, `-B`) |
| control pipe | one pipe, commands carry a camera id | one pipe per instance (name must be suffixed) |
| MF vcam host | one process holds N virtual cameras (MF lifetime is per-process — fine) | each process holds its own |
| BLE + adapter coordination | one owner | duplicated, racy over shared adapters |
| blast radius | one bad session could take the process down → *all* cameras | a crashed camera only kills itself |
| code today | needs the `CameraSession` refactor | reuses today's single-camera service nearly as-is |

**Recommendation:** treat **one multi-session service** as the target (single install,
single client, one place to coordinate adapters and BLE). Take the **N-process route
only as a fast MVP** to ship multi-cam *now* — the parameterisation it needs (ring,
pipe, vcam name/CLSID, adapter, camera IP via CLI/settings) is the exact groundwork the
multi-session refactor later builds on, so nothing is wasted.

---

## 6. What has to become parametric

### 6.1 Ring name
`LunaBridgeFrames.<serial>` (serial, not slot — survives reordering). Both native
readers stop hard-coding it and read it from a per-instance attribute / registry value.

### 6.2 Control pipe
One pipe, every command carries a `cameraId`; `status` returns a list. Better UX than
per-instance pipes and it matches the multi-session target. (If N-process MVP is taken
first, suffix the pipe per instance.)

### 6.3 Device names
`LunaBridge (Luna A)` / `(Luna B)`, stable per serial.

### 6.4 Settings schema

```jsonc
{
  "language": "en",
  "cameras": [
    { "serial": "9SVKRS…", "label": "Luna A",
      "wifiAdapterId": "…", "cameraHost": "192.168.42.1",
      "cameraSsid": "Insta360 Luna Ultra…OSC",
      "ring": "LunaBridgeFrames.9SVKRS",
      "vcamName": "LunaBridge (Luna A)",
      "mediaSourceClsid": "{…A…}", "dshowClsid": "{…A…}" },
    { "serial": "9SXXXX…", "label": "Luna B", "…": "…" }
  ]
}
```
Backwards-compatible migration: a legacy flat `settings.json` becomes a one-entry list.

---

## 7. Axis B — Linux & macOS

Split the code into a **portable core** and **per-OS backends**. The decode path being
an ffmpeg child is the big win — it is shared across all three OSes.

```
                 LunaBridge.Core  (net8.0, portable)
   UCD2 codec • checksum • protobuf • Annex-B • protocol link (TCP 6666)
   BLE codec • FrameRing (abstract) • ffmpeg decode (child process)
        │
  ┌─────┴─────────────┬──────────────────────────┬─────────────────────────┐
  ▼                   ▼                          ▼
Windows backend   Linux backend             macOS backend
 MF vcam           v4l2loopback writer       CoreMediaIO DAL plugin
 + DShow filter    (raw NV12 → /dev/videoN)  or CMIO Camera Extension
 netsh adapter     nmcli / iw                networksetup / airport
 WinRT BLE         BlueZ (D-Bus)             CoreBluetooth
```

### 7.1 Portable already
`LunaBridge.Core` protocol/UCD2/checksum/Annex-B, the `FfmpegHevcDecoder`, and
`CameraLink` (plain TCP sockets). `FrameRing` needs an abstraction: today it is
Windows named shared memory (`CreateFileMapping` + `Global\` prefix needed only for the
session-0 Frame Server). On Linux/macOS the consumer is a normal user process, so a
POSIX shared-memory region (`shm_open`/`mmap`) behind the same interface is enough.

### 7.2 Per-OS layers (behind interfaces)

| Concern | Windows | Linux | macOS |
|---|---|---|---|
| **virtual cam** | MF vcam + DShow filter | **v4l2loopback** (`video_nr=10,11`, write NV12) | **CoreMediaIO DAL plugin** (simple, in-process) or **CMIO Camera Extension** (modern, needs system-extension + user approval + notarization) |
| **Wi-Fi adapter** | `netsh wlan` | `nmcli` / `iw` | `networksetup` / `airport` |
| **BLE** | WinRT (`LunaWinRtBleTransport`) | BlueZ over D-Bus | CoreBluetooth |
| **ring** | `Global\` named mapping | `shm_open`/`mmap` | `shm_open`/`mmap` |

- **Linux multi-cam is easy on the presentation side:** v4l2loopback supports multiple
  devices in one module load (`video_nr=10,11,…`); each session writes its own
  `/dev/videoN`. The `IP_UNICAST_IF` trick has a Linux analogue (`SO_BINDTODEVICE`).
- **macOS multi-cam** mirrors DirectShow: one DAL-plugin / Camera-Extension device per
  camera, selected by an identifier. Budget time for the extension install/approval
  flow — that, not the video plumbing, is the gate on macOS.
- The existing interfaces help: `IPairingService` already abstracts BLE, so BlueZ and
  CoreBluetooth are new *implementations*, not a redesign.

---

## 8. Suggested phasing

**M1 — Windows multi-cam MVP (small diff).** Parameterise the single-camera service
(ring/pipe/vcam name/CLSID/adapter/ip via CLI or settings array); register a second
DShow CLSID + second MF camera. Two Lunas, two adapters, two devices. *DoD:* OBS shows
"Luna A" and "Luna B", each a live independent feed, no cross-talk; `ffmpeg -f dshow`
captures both.

**M2 — Foundations.** Camera inventory (§4.1/§6.4); interface-pinned sockets
(`IP_UNICAST_IF`) proven with two adapters; per-camera rings/pipe; migration of the
flat settings file.

**M3 — Multi-session service.** `CameraSession` loop, one control pipe with camera ids,
client UI multi-camera.

**P1 — Portability.** Extract the platform interfaces (pairing transport, Wi-Fi adapter
service, presentation backend, ring). Get Linux + v4l2loopback working with **one**
camera end-to-end.

**P2 — macOS.** CMIO DAL plugin or Camera Extension; one camera first, then multi.

Each phase's DoD is measurable: two devices enumerate, two feeds are independent, and a
named app (OBS / ffmpeg / Teams) sees each.

---

## 9. Measure before designing around it (open questions)

1. ~~**Address collision (blocking).**~~ **ANSWERED (hardware, §2.1).** Both cameras
   are `192.168.42.1`; `IP_UNICAST_IF(ifIndex)` pins each socket to the right adapter
   regardless of the (possibly colliding) local address. ifIndex 39 → camera A,
   ifIndex 46 → camera B. **Key the session on the adapter, not the IP.**
2. **MF multiplicity.** Does one `sourceId` support N concurrently-started virtual
   cameras with distinct friendly names (design A), or is a distinct CLSID per camera
   required (design B)? And may one process hold N `IMFVirtualCamera` objects?
3. **DirectShow multi-registration.** Confirm two CLSIDs of the same DLL enumerate as
   two independent video-input devices and each reads its own ring.
4. **macOS path choice.** CMIO DAL plugin vs Camera Extension — the extension needs
   notarization + user approval; decide by how much friction the community will accept.
5. **Two feeds, one host CPU.** Two ffmpeg HEVC decodes + two NV12 rings + two virtual
   cameras on one machine — measure CPU/GPU before promising smooth dual preview.

---

## 10. Not decided / open

- Does the camera keep station mode across power cycles (only matters if it turns out
  to exist at all)?
- Serial vs slot as the durable key when a camera is swapped between adapters.
- Whether one multi-session service or N instances ships as the *first* multi-cam
  release (MVP speed vs target cleanliness — see §5).
