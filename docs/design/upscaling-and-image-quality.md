# Design note: image quality & upscaling (post-decode video pipeline)

Status: **partly built** — the parts that survived the argument shipped as 1.2.1, corrected in 1.2.2;
the rest is still a proposal. Companion to `multi-camera-and-cross-platform.md`. That note covers *getting the
frames out* on more OSes; this one covers *making the frames look better* and *what resolution we
publish*, without breaking the portability goal.

Everything below was measured on the dev box (2026-12-05). §11 records what is now in the code,
what stayed a proposal and why.

---

## 0. What was proposed, and what actually holds

A separate agent proposed a "modular, toggleable upscaler" with tiers
(fast CPU → fast GPU → AI super-resolution), a re-entrant decode stage that tolerates
mid-stream size changes, and zero-copy GPU buffers.

| Proposal item | Verdict against this codebase |
|---|---|
| Modular, toggleable upscaler stage | **Right idea, right place** — but it belongs *inside the existing ffmpeg child*, not as new native code (see §5). |
| "Frames already live on the GPU before the NDI sink" | **Does not apply.** Every frame is CPU RAM today: ffmpeg writes raw NV12 to `pipe:1`, the service reads it into a `byte[]` and copies it into shared memory. No D3D/CUDA surface is ever involved. The zero-copy scoreboard item is a *hypothetical* future, not a current cost. |
| Re-entrant decode that tolerates mid-stream size changes | **Already handled one layer down.** The ring carries its geometry in its header and both native readers follow it (see §3). The only fixed things are the two consumers' *announced* format. |
| AI super-resolution as a separate process | **Agreed** — it cannot live inside ffmpeg (no dnn filter in this build); it must be its own stage/process (see §6.3). |

The one thing the proposal missed that matters more than any upscaler: **the source
is 720p and cannot be made larger on this path** (§2), so "4K" is synthesis, and the
real quality win is *undoing WiFi-compression softness*, not adding pixels.

---

## 1. The pipeline as it actually is (verified in code)

```
[Luna Ultra] --TCP 6666 / UCD2--> CameraLink            src/LunaBridge.Core/Link/CameraLink.cs
        --HEVC access units--> FfmpegHevcDecoder        src/LunaBridge.Core/Video/FfmpegHevcDecoder.cs
              ffmpeg child:  -f hevc -i pipe:0
                             -vf scale=W:H:force_original_aspect_ratio=decrease:flags=bilinear,pad=...
                             -pix_fmt nv12 -f rawvideo pipe:1
        --NV12 (CPU RAM)--> FrameRing (shared memory)   src/LunaBridge.Core/Video/FrameRing.cs
                                   │
        ┌──────────────────┬───────┴────────┬──────────────────────┐
        ▼                  ▼                ▼                      ▼
  DShow filter       MF virtual cam     NDI output           WPF client preview
  native/…VirtualCam native/…MediaSource src/…/Ndi           (reads ring)
```

Everything between the camera and a consumer is **CPU-side NV12**; there is no GPU
stage anywhere.

---

## 2. Hard facts to design around (do not relitigate)

- **The camera's live stream is 1280×720 @ ~30 fps and stays there.** `cmd 1`
  (`START_LIVE_STREAM`) carries the resolution in **field 7** (enum 43 = 1280×720P30);
  six bodies were swept against a live session and nothing larger was honoured. So the
  *source* cannot be raised — see `skills/insta360-luna-bridge/references/live-stream-params.md`.
- **The ring geometry is whatever the writer chose**, and it is written into the ring
  header (`width/height/stride/frameBytes/slots`) — `FrameRing.cs:227-234`.
- **Both native readers already follow the header** for stride/frameBytes/geometry
  (`native/common/RingFrameReader.h:369-397`). The only fixed numbers are the
  *announced* format:
  - DirectShow filter: `kWidth=1280, kHeight=720, kFps=25` — `LunaBridgeVirtualCam.cpp:129-131`,
    used verbatim in `FillVideoCaps` (`biWidth/biHeight/biSizeImage`, lines 862-891).
  - MF media source: `NUM_IMAGE_COLS 1280 / NUM_IMAGE_ROWS 720` — `MediaStream.cpp:37-38`.
  A mismatch is *detected and logged* (`LunaBridgeVirtualCam.cpp:779-790`) but not
  adopted — the filter announces 720p and would then show black.
- **The engine already sets the ring geometry from `--width/--height`** (default
  1280×720) and ffmpeg scales the camera stream to it — `LunaBridgeEngine.cs:27,132,170`.
  So "the output resolution" is already one knob; there is no new concept to invent.

---

## 3. The real constraint for >720p output

Publishing 1080p/4K means the *consumers* must announce the new geometry. Two options:

- **(a) Build-time constants.** Pass `--width/--height` into the two native projects'
  build and recompile. Works, but the DLL then only ever speaks one size, and every size
  change is a native rebuild + `Install.cmd` (the "1.2-Thema" already noted in the skill).
- **(b) Header-driven announcement (recommended).** At `CheckMediaType`/stream-connect
  time, read `width/height` from the ring header and build the `VIDEOINFOHEADER` /
  MF media type from *that*, caching it for the stream's lifetime. The read path already
  does this for stride/frameBytes; this extends the same idea to the announced format.
  Then the ring geometry is the single source of truth, and `--width 3840 --height 2160`
  reaches OBS/Teams/NDI with **no native rebuild and no reinstall**.

(b) is also the portability-friendly form: the presentation backends stop hard-coding a
camera geometry that, on other OSes, may differ anyway.

---

## 4. Where quality can actually be improved (ranked by leverage)

1. **Compression artifacts on the wire.** The dominant visible defect is softness /
   blocking from HEVC-over-WiFi at a modest bitrate. *Open question §9 Q1*: does `cmd 1`
   expose a bitrate/quality field? If yes, that is the single highest-value lever and
   costs nothing downstream. If not, it must be handled post-decode.
2. **Post-decode restoration inside the existing ffmpeg child** (§5) — cheap, portable,
   no new code beyond the argument list: sharper resampling (`lanczos` instead of
   `bilinear`), mild sharpening / contrast-adaptive sharpening (`cas`, `unsharp`),
   optional light denoise (`hqdn3d`, `nlmeans`).
3. **Output resolution** (1080p / 1440p / 4K). Does not add detail the camera never
   captured, but it removes double-scaling and gives crisp edges on 4K displays, and
   pairs naturally with (1)+(2).
4. **AI super-resolution.** The only way to *add* plausible detail; heaviest, least
   real-time, NVIDIA-or-ONNX — separate stage (§6.3).

---

## 5. The integration point (one place, no new native code)

`FfmpegHevcDecoder` already owns the entire filter chain — `ScaleFilter()` and the
`-vf` argument (`FfmpegHevcDecoder.cs:36-50,65-67`). Replace the fixed
`ScaleFilter(width,height)` with a **`VideoPipelineOptions`** that the engine fills from
new CLI flags, and let that object emit the ffmpeg argument list. Defaults reproduce
today's behaviour **byte-for-byte** (so nothing regresses), with quality backends opt-in.

Proposed surface (names indicative):

```
--upscale <backend>[:<algo>]      off | cpu | cuda | vulkan | d3d11 | qsv | vaapi | amf
                                  (default: off = today's bilinear)
--hwdec   <backend>               off | cuda | d3d11va | dxva2 | vulkan | qsv | vaapi
--sharpen <backend>               off | cas | unsharp
--denoise <backend>               off | hqdn3d | nlmeans
--width / --height                (already exist) = the published/ring geometry, up to 3840x2160
```

Backends map to ffmpeg filter graphs **inside the existing child**, e.g.:

| `--upscale` | emitted `-vf` (after the aspect-preserving scale/pad) |
|---|---|
| `off` | `scale=W:H:…:flags=bilinear,pad=…` *(today)* |
| `cpu` | `…:flags=lanczos` + optional `cas`/`unsharp` |
| `cuda` | `-hwaccel cuda -hwaccel_output_format cuda -vf scale_cuda=W:H:interp_algo=lanczos:format=nv12,hwdownload,format=nv12` |
| `vulkan` | `-init_hw_device vulkan -vf format=nv12,hwupload=derive_device=vulkan,libplacebo=w=W:h=H:upscaler=ewa_lanczos,hwdownload,format=nv12` |
| `d3d11`/`qsv`/`vaapi`/`amf` | the matching `scale_*`/`*_scale` filter |

This is portable by construction: the *same* option maps to `cuda` on Windows/Linux,
`vulkan` everywhere (incl. AMD/Intel, and macOS via MoltenVK), `vaapi` on Linux,
`d3d11`/`qsv`/`amf` on Windows.

---

## 6. Options matrix (backends), with measured cost

Measured on the dev box (RTX 3070 Laptop, ffmpeg 9.0.1 gyan "full" build; 300 frames of
synthetic 720p = 10 s of 30 fps video, and a real 120-frame HEVC sample). Figure is
**CPU time per frame (utime+stime)** — GPU time is not in these numbers and is cheap for
a 3070; see §7.

| Path | 720p→1080p CPU/frame | 720p→2160p CPU/frame | Portability |
|---|---|---|---|
| passthrough (720p, no scale) | ~1.2 ms (null overhead) | — | universal |
| CPU `scale` bilinear *(today)* | 4.4 ms | — | universal |
| CPU `scale` lanczos | 5.4 ms | **16.0 ms** | universal |
| **CUDA** `scale_cuda` lanczos (+up/download) | **0.9 ms** | **1.3 ms** | NVIDIA only (Win/Linux) |
| **Vulkan** `scale_vulkan` | 3.6 ms | — | **any GPU** (Win/Linux/macOS*) |
| Vulkan `libplacebo` ewa_lanczos | 5.2 ms | 5.5 ms | any GPU; adds FSR/CAS/EASU shaders |
| **NVDEC decode + `scale_cuda`** (real HEVC, 120f) | **0.53 ms** | — | NVIDIA only |
| `-hwaccel cuda` (decode GPU, scale CPU) | 5.9 ms | — | NVIDIA only |
| software decode + CPU lanczos (real HEVC) | 8.5 ms | — | universal |

Readings:

- The GPU paths are **not just faster — they free the CPU**, which is exactly what the
  multi-camera note (§8, Q5) worries about: two Lunas with CPU decode+scale is ~17 ms
  CPU/frame each; with the full NVDEC path it is ~0.5 ms each.
- **4K output is effectively free on NVIDIA** (1.3 ms CPU/frame) and affordable on
  Vulkan (5.5 ms) — 4K is *not* a performance problem; the only real blocker is §3
  (announcing the larger format to the consumers).
- CPU-only 4K (16 ms/frame) is possible but wasteful and does not scale to two cameras.
- `libplacebo` is the lever for *quality beyond resampling* (EASU/FSR sharpening, CAS)
  and is the most portable "good GPU" option.

\* `libplacebo`/`scale_vulkan` on macOS needs Vulkan via MoltenVK; native macOS would use
`videotoolbox` for decode and fall back to CPU/Vulkan for scale.

### 6.1 Verified environment (dev box)

- ffmpeg **9.0.1 full build**: `--enable-cuda-llvm --enable-cuvid --enable-nvdec
  --enable-nvenc --enable-vulkan --enable-libplacebo --enable-opencl --enable-d3d11va
  --enable-d3d12va --enable-vaapi --enable-libvpl --enable-amf --enable-libzimg`.
- Filters present: `scale_cuda`, `scale_vulkan`, `scale_d3d11`, `scale_qsv`,
  `scale_vaapi`, `libplacebo`, `cas`, `unsharp`, `nlmeans`(+`_vulkan`,`_opencl`),
  `hqdn3d`, `sr_amf`, `xbr`, `zscale`.
- GPU: **RTX 3070 Laptop (8 GB), driver 616.56**; CUDA toolkit 13.4 present.
- **No NVIDIA Maxine "Video Effects" SDK installed** (needs a separate download +
  license; NVIDIA-only). So Maxine VSR is an *option to evaluate*, not a given.

### 6.2 Recommended default

**`--upscale cuda` with `--width 1920 --height 1080` on NVIDIA**, `--upscale vulkan`
elsewhere, `off` as the always-safe fallback. Add `--hwdec cuda` because decoding on the
GPU is a bigger CPU win than the scaling itself (5.9→0.5 ms/frame in the table) and is
what makes multi-cam viable.

### 6.3 AI super-resolution (later, separate stage)

- Cannot run as an ffmpeg filter in this build. Implement as a **decode-loop stage**
  (the proposal's "separate process/isolated stage"): NV12 in → model → NV12 out, between
  `FfmpegHevcDecoder` and `FrameRing`.
- Runtime: **ONNX Runtime** (one API, many providers) is the portable choice —
  CUDA/TensorRT EP (NVIDIA), DirectML EP (any Windows GPU), CoreML EP (macOS), ROCm
  (Linux AMD). NVIDIA-native alternative: Maxine VSR (needs the SDK) or TensorRT directly.
- Models: compact Real-ESRGAN x2 / a lightweight VSR net; FP16 on the 3070.
- **Reality check:** real-time budget is 33 ms/frame. 720p→1080p with a small model is
  borderline but plausible; **720p→4K AI is not real-time on a 3070** and would run at a
  fraction of 30 fps. Treat AI as a 1080p-class option, gated behind measurement.

---

## 7. Latency, memory & CPU budget

- **Target: added latency < 15 ms/frame.** All §6 paths are inside that: the CUDA chain
  is ~1 ms CPU + a GPU pass (sub-ms on a 3070); the full NVDEC chain is ~0.5 ms CPU. Only
  AI models can blow the budget.
- **Ring memory scales with resolution**: 720p ≈ 1.4 MB/frame, 1080p ≈ 3.1 MB,
  4K ≈ 12.4 MB; ×4 slots → ring is 5.5 MB / 12 MB / **50 MB**. Fine, but note each
  consumer copy is now 12 MB/frame (×30 fps = 373 MB/s through shared memory) — measure
  the DirectShow filter's CPU NV12→RGB32 conversion at 4K before committing to it as the
  default (the MF path already has a D3D render target, `FrameGenerator.cpp:92-129`).
- **Zero-copy (true, GPU-to-GPU) is out of scope here.** It would require the ring and
  every consumer to become D3D-aware and is not needed to hit the targets above.

---

## 8. Portability (ties into `multi-camera-and-cross-platform.md`)

- The upscaler lives in **the ffmpeg argument list**, which is already part of the
  portable `.NET` core — so this feature is **portable for free**, with per-OS backend
  *selection* (cuda on Win/Linux-NVIDIA, vulkan everywhere, vaapi Linux, d3d11/qsv/amf Win).
- The two things still Windows-bound are the **fillVideoCaps/native presentation**
  (§3) and the ring's `Global\` mapping — both already tracked as per-OS backends in the
  sibling note (§7). Making the announced format header-driven (§3b) helps both.
- **Non-Windows path today = NDI** (`NdiSender` is already cross-platform) plus
  v4l2loopback on Linux; the upscaled frames flow through the same ring, so portability
  of *this* feature rides on the portability work already planned there.

---

## 9. Open questions (measure/decide before building)

1. **Live bitrate/quality field.** Does `cmd 1` (or a sibling) accept a bitrate/quality
   field? If yes, raising source quality beats any post-processing. One body, one session
   to find out — cheap, and it changes the whole plan.
2. **`kFps` 25 vs the real ~30.** The DShow filter advertises 25 fps
   (`LunaBridgeVirtualCam.cpp:131`) while the stream is ~30. Harmless today but interacts
   with any timing work.
3. **4K in the DShow filter's CPU path.** Measure NV12→RGB32 at 3840×2160 per frame; if it
   is heavy, make NV12 the default subtype for OBS (many apps take NV12 directly) rather
   than paying a 4K RGB conversion per frame.
4. **Native rebuild availability.** Is the Visual Studio C++ toolchain available on the
   build host (needed for §3a, and for any change to the two native readers)?
5. **Vulkan vs CUDA on this box.** CUDA is faster here; confirm the Vulkan path renders
   *identically* (no colour-shift from YUV↔RGB on upload) before offering it as the
   portable default.

---

## 10. Suggested phasing

- **Q1 — Quality knobs in the ffmpeg child (no native change).** `VideoPipelineOptions`
  + `--upscale/--hwdec/--sharpen` flags, default = today. Ship `cpu` (lanczos) and `cuda`
  first. *DoD:* `--upscale cuda --width 1920 --height 1080` on NVIDIA emits 1080p NV12 into
  the ring at <5 ms/frame CPU, default output unchanged; unit test asserts the default
  argument list is byte-identical to today's.
- **Q2 — Header-driven announced format (§3b).** Both native readers announce the ring
  geometry. *DoD:* `--width 1920 --height 1080` gives OBS/Teams/NDI a real 1080p signal
  with no reinstall; `--width 0`/auto still falls back to 720p.
- **Q3 — Resolution presets & default.** Decide 1080p default vs opt-in 4K; wire the WPF
  client's preview and the status line to the real geometry.
- **Q4 — AI stage (optional).** ONNX Runtime stage, 1080p-class, gated behind a measured
  fps ≥ target.

Each phase is measurable: the ring header, the announced format in OBS, `ffmpeg -f dshow`
output size, and CPU/frame from the existing `[stat ]` line.

---

## 11. As built (1.2.2)

| Phase | State |
|---|---|
| **Q1** quality knobs in the ffmpeg child | **built.** `VideoPipelineOptions` (`src/LunaBridge.Core/Video/`), parsed from `--upscale/--upscale-algo/--hwdec/--sharpen/--sharpen-strength/--denoise/--width/--height`; unit test `Defaults_match_previous_hard_wired_arguments` compares the full argument list of `Default` against the old one, so "nothing selected" is provably the old picture. Backends: `off/cpu/cuda/vulkan` (vulkan via libplacebo, code path present, not measured here — the dev box is NVIDIA). |
| **Q2** header-driven announced format | **built.** The DirectShow filter *and* the Media Foundation source read the geometry from the ring header and announce the ring's size; 1280x720 is the fallback while no ring runs. |
| **Q3** presets & default | **built, decision changed.** The client has a profile list (*Services & connection → Image quality of the service*) and a status line that reports the service's real pipeline. The default stays **720p/off**, not 1080p: the source is 720p, so a bigger default would only burn CPU without adding a single detail for users who never asked. 1080p/1440p are opt-in. |
| **Q4** AI super-resolution stage | **not built.** Unchanged from §6.3: needs its own ONNX Runtime stage and a measured fps gate; nothing in this release depends on it. |

**What is different from the proposal.** No separate process, no extra native dependency, no
zero-copy GPU surfaces: the whole chain stays inside the existing ffmpeg child (`-vf` + hwaccel
options), which is why the change needed no new runtime and no installer rework. Geometry reaches
the consumers through the ring header instead of a fixed constant.

**How it is switched.** `Set-LunaBridgeQuality.ps1` (also called by the client's **Apply** button)
rewrites *only* the quality flags in the service registration and restarts the service. It deliberately
does not touch the virtual camera registration — recreating that would leave duplicate camera entries
in Teams/Zoom. The installer takes the same switches and, when they are omitted, keeps what is already
registered.

The new `ImagePath` goes into `HKLM\SYSTEM\CurrentControlSet\Services\<name>` directly (a registry
write of `REG_EXPAND_SZ`, exactly the type `sc.exe` would have written), and the script only reports
success after reading the value back and comparing it. `sc.exe config` cannot be used for this: the
path contains quoted values of its own (`--wlan-ssid "Luna Ultra …OSC"`, for the second camera also
`--vcam-name "LunaBridge 2"`), PowerShell 5.1 does not escape embedded quotes when it calls a native
program, so sc.exe received split arguments, printed its syntax help and exited non-zero while the
service came back on the **unchanged** path. The adapter binding is written the same way.

**The promise "an update without switches keeps the setting" was wrong in 1.2.0.** The archive was
built and installed the same day and the service came back as 720p passthrough while the client still
showed the applied profile: both installers called their `Resolve-Quality` **after** they had deleted
the old service registration, and that function reads the existing switches out of the deleted
`ImagePath` — so every update silently dropped `--width/--height/--upscale/...`. 1.2.0 was withdrawn
(no downloads, nothing announced) and republished as 1.2.1, where both installers resolve the adapter
binding *and* the quality flags before they touch the registration. `InstallerQualityCarryOverTests`
pins that order so it cannot come back. Measured after the fix: install without switches over a
registration of `--width 1920 --height 1080 --upscale cpu` → the `ImagePath` still carries all three.

**1.2.2 fixed what the switch itself got wrong — both were measured on the installed 1.2.1.** (a) Every
switch ended in `sc.exe config fehlgeschlagen`: the file was never written, the service came back on
the old `ImagePath` (the operator sees "the service starts up cleanly again" and a warning box) and
the profile never changed — see above for the quoting reason. (b) The client's profiles only named the
switches they wanted, and the script keeps switches it is not given, so a profile applied after another
one inherited its filters: switching from the CUDA+CAS profile to "1080p, Lanczos, CPU" left
`upscale=cpu(lanczos)+hwdec=cuda+sharpen=cas` running. That chain matched no profile, so the list
showed "not applied yet" although the service *had* restarted, and the machine kept decoding on the
GPU. Every profile now states its complete chain (explicit `off`), which is what the labels promise.
Measured after the fix, both switches through the client: `quality.exit` 0, then
`upscale=cuda(lanczos)+hwdec=cuda+sharpen=cas`, then back to exactly `upscale=cpu(lanczos)`.
`QualityProfileTests` pins the registry write, the `off` values and the completeness of every profile.

**The default stays 720p/off.** Unchanged by 1.2.2 and pinned by a test: both installers default every
quality switch to "not given", so an installation nobody touches keeps running the original path.

**Open, honestly.** (a) The flags are read when the service starts, so a change costs a service
restart (a few seconds of no picture); a live switch would need a re-init on the control channel.
(b) The numbers in §6 are **ffmpeg-level** measurements of the candidate chains, not through-the-ring
numbers from a live call; the unit tests cover the argument construction, not the GPU in a real
session. (c) `vulkan` is implemented but unmeasured — no AMD/Intel box here.
