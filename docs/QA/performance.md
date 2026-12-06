# Performance

*QA evidence pack: [1. Test plan](test-plan.md) · [2. Performance](performance.md) · [3. Bugs](bugs.md) · [4. Survey](survey.md)*

## Devices tested

| Device                                       | SoC / GPU                         | RAM                  | Android | Panel | Battery health |
|----------------------------------------------|-----------------------------------|----------------------|---------|-------|----------------|
| Samsung Galaxy A13 (SM-A137F), target device | MediaTek MT6769V/CT, Mali-G52 GPU | 4 GB (3.6 GB usable) | 14      | 60 Hz | Good           |

Survey testers also ran the game on a Galaxy S23, S24, S24 Ultra, A55 and an Honor (see [survey.md](survey.md)). All five rated heat great and four of five rated smoothness fine or great, but they're far faster phones, so all numbers below are from the A13.

## Current build: 0.9.3 (versionCode 11)

| Measure                    | Value                                                                                                  | Source                                                                   |
|----------------------------|--------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------|
| Average frame time         | **25–27 ms** (~37–40 fps) in a heavy section                                                           | [Perfetto notes](../CA3/perf/perfetto-2026-11-23.md), `FrameTimeSampler` |
| 99th percentile frame time | **33.6 ms**, with occasional 50 ms windows                                                             | [Perfetto notes](../CA3/perf/perfetto-2026-11-23.md)                     |
| Frame pacing               | Alternates between 60 fps and 30 fps pacing (trace: [`pace.pftrace`](../CA3/perf/pace.pftrace))        | [Perfetto screenshot](../CA3/perf/perfetto_screenshot.png)               |
| Bottleneck                 | **GPU**: ~26–33 ms GPU vs ~21 ms CPU; the main thread waits 15.8 ms in `Gfx.WaitForPresentOnGfxThread` | [Profiler notes](../CA3/perf/agi-2026-11-23.md)                          |
| SetPass calls              | 18 per frame; batching done by the SRP Batcher                                                         | [Profiler notes](../CA3/perf/agi-2026-11-23.md)                          |
| Triangles / vertices       | 134.5k / 110.3k per frame                                                                              | [Profiler notes](../CA3/perf/agi-2026-11-23.md)                          |
| Memory footprint           | **221 MB** total PSS (build 0.8.0); textures 4.7 MB, audio 5.7 MB, managed heap 16.4 MB                | [Baseline](../CA2/baseline/Performance_Baseline.md)                      |
| GC allocations per frame   | **0 B** in gameplay (pools; no per-frame `Debug.Log` or string building)                               | [Baseline](../CA2/baseline/Performance_Baseline.md)                      |
| Cold / warm start          | ~3.5 s to interactive / 99 ms                                                                          | [Test plan](test-plan.md)                                                |
| Cold start, final build    | **349 ms** TotalTime on the A13 (1.0.0, ARMv7 APK, versionCode 15, 06-12-2026). **372 ms** on the Galaxy A12 (SM-A127F, Android 13, ARM64 APK, versionCode 15) | [Release checklist](release-checklist.md#part-d-sideload-and-verify) |

## Thermal notes

- **Lab 11A (0.9.3):** Adaptive Performance reported `ThrottlingImminent` at thermal level 0.88 just before the Perfetto trace, after a few minutes of play.
- **CA2 thermal soak (0.4.0, 10 minutes, Balanced mode):** frame time went from 19.8 ms mean / 37.1 ms p99 to 20.2 ms / 45.3 ms. `ThrottlingImminent` first appeared after the 10-minute window, at thermal level 0.85 ([soak data](../CA2/baseline/thermal-soak/)).
- **Scaling options:** `DeviceTier` picks a quality level per device (30 fps cap on the Low tier), and High FPS mode uses a 0.75 render scale ([perf modes](../CA2/baseline/perf-modes.md)). Adaptive Performance thermal events are logged (`AdaptiveBootstrap`).

## Before and after per fix

Same phone, same heavy section, 30 seconds per run, `FrameTimeSampler` numbers. Bug IDs refer to [bugs.md](bugs.md).

| Fix                                                      | Before (avg / p99)                     | After (avg / p99)                                                           | Build |
|----------------------------------------------------------|----------------------------------------|-----------------------------------------------------------------------------|-------|
| CA2: removed per-spawn `Debug.Log` and string building   | GC 2.3 KB per spawn                    | GC 0 B                                                                      | 0.4.x |
| Week 3 → Lab 9A optimisation pass (pooling, downscaling) | Week 3: SetPass 125 at start, 9 stable | Lab 9A: SetPass ~12 average, 18 peak; frame time 17 ms average, p99 39.2 ms | 0.8.x |
| B1: Low tier render scale 1.0 → 0.8                     | 25–27 ms / 33.6 ms (50 ms windows)     | 33.45 ms / 33.70 ms and 33.51 ms / 33.69 ms (06-12-2026, 30 fps cap, no 50 ms windows) | 0.9.3 |
| B2: steady 30 fps cap on the low tier                    | 25–27 ms / 33.6 ms, 60/30 fps alternating | 33.45 ms / 33.70 ms and 33.51 ms / 33.69 ms (06-12-2026): locked to 33.3 ms pacing | 0.9.3 |

## Evidence

- [`docs/CA3/perf/`](../CA3/perf/): Perfetto trace and notes, profiler notes and screenshots, AGI attempt.
- [`docs/CA2/baseline/`](../CA2/baseline/): Week 3–9 baseline, thermal soak, performance modes.
