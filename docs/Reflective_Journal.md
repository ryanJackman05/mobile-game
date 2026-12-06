# Reflective Development Journal: Ride or Die

This journal reflects on developing *Ride or Die*, a zombie road endless runner, using Gibbs' reflective cycle (Gibbs, 1988). The day-to-day lab diary is in [journal.md](journal.md).

## Timeline of decisions

The final version of the game ended up aligning with the original MDA in most aspects. Below are the choices made to cut certain features, and when.

### Cuts

| Date   | Feature                                                      | Decision and reason                                                                                                                                                                                                       |
|--------|--------------------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 14 Sep | Difficulty curves                                            | Put at the bottom of the cut list on day one. The speed ramp (+3 per minute) is the only difficulty curve in the final game.                                                                                              |
| 15 Nov | Missions, unique zombie variants, speed power-up, menu stack | Cut during the CA2 push. The core loop (drive, dodge, shake zombies off) wasn't working yet, and none of these would matter without it.                                                                                   |
| 29 Nov | Fuel meter                                                   | Cut. It would have been a second fail condition on top of health, and the survey showed players were already struggling with the controls.                                                                                |
| 1 Dec  | Procedural biomes and chunk spawning                         | Replaced by two hand-dressed biomes (desert and rural) that alternate through a tunnel every 1500 m. Obstacles and zombies still spawn at random positions on distance timers.                                            |
| 1 Dec  | Farmhouse prop                                               | Cut at the asset freeze: about 250 separate meshes, so roughly 250 extra draw calls.                                                                                                                                      |
| 6 Dec  | Jumps, PROMETEO car rework, death feedback                   | Not delivered. Ramps exist but there is no jump handling, the car still uses its original box-and-capsule physics, and the 1.2 s pause before the results panel has no feedback during it. All three are in the bug list. |

### Pivots and risks

**The lose condition (15 Nov).** By mid-November the MDA, the code and my journal each described a different way to lose: the MDA said speed dropping below a threshold, the journal said running out of fuel, and the code used health. I chose health, because it was already wired to the zombies and the upgrade, and made speed a penalty that recovers instead of a fail state. It was the right call, but late: for two months the design and the game disagreed.

**The 30 fps target (13 Nov).** The Lab 7B soak showed the Samsung A13 couldn't hold 60 fps: frame time sat around 20 ms and the 99th percentile climbed from 37 ms to 45 ms over ten minutes. I decided a steady 30 fps was the honest target for this phone and added a Low tier that caps at 30. It turned out the cap was never actually applied (see the second deep-dive), so this risk was only properly closed in the final week.

**The asset freeze (1 Dec).** Before the art pass the game was grey boxes, so every performance number I had was optimistic. I set a freeze date to leave time to measure the real game. At import, the Polygon Trees pack (15,000 to 90,000 triangles per tree) was too heavy for the A13, so I swapped it for one at 900 to 2,000.

**Other risks addressed:** per-spawn garbage collection from `Debug.Log` (fixed in Lab 5A), resume and focus loss (Lab 11A, six cases passed), Samsung's Auto Blocker stopping peers from sideloading (workaround in the README), and the A13 turning out to have a 32-bit-only Android install, so the final release ships an ARMv7 APK alongside the required ARM64 one.

It's clear to me that many of these cuts came from a lack of persistent development throughout the semester. Had I been able to stay on course and doing the labs when they were assigned, I may have had a better final project. I'm still satisfied with the result, and learned a lot about game development with AI workflows.

## Technical deep-dives

### 1. Object pooling

Pooling is one of the features in this product I'm proud of, having coded it myself entirely. I got to use my existing knowledge of Unity coding practices and techniques to make a Pool system that worked well for what I needed. The changes made to it by Claude in later commits were done to fit the requirements of the growing number of props, and were done so with my supervision.

Two bugs taught me the most. First, a zombie that is hanging off the car is parented to the car's window slot. When it was pooled and spawned again it kept that parent and appeared stuck to the truck, so `spawn()` now unparents every object before placing it. Second, repair pickups were first given their own pool and parented to obstacles. They then scrolled at double speed (moved by both the obstacle and their own scroll script), and a collected pickup stayed disabled when its obstacle came back out of the pool. Making pickups children of the obstacle prefabs, re-rolled by `ObstaclePickups` every time the obstacle spawns, removed the second pool entirely. The lesson: a pooled object's whole state must be reset on spawn, as Lab 5A warned.

The payoff was measurable: once the per-spawn `Debug.Log` was removed, gameplay allocated 0 B per frame.

### 2. Frame pacing on the low tier

The Week 11 Perfetto trace showed the A13 averaging 25 to 27 ms per frame with a 99th percentile of 33.6 ms. Neither number holds 60 fps or 30 fps, so the frames were alternating between 16.7 ms and 33.3 ms pacing. The profiler put the bottleneck on the GPU: 15.8 ms of every frame was the main thread waiting in `Gfx.WaitForPresentOnGfxThread`, and Vulkan's present call took 25.6 ms.

I had already capped the Low tier at 30 fps, so I traced every place that sets `Application.targetFrameRate`. `DeviceTier` set 30 in `Awake`, then `PerformanceMode.Start()` in the same Boot scene set it back to 60, and `MobileBootstrap` set 60 again every time the Game scene loaded. `PerformanceMode` was also forcing render scale back to 1.0. Three scripts from three different labs were fighting over one setting, and the last one to run won.

The fix was to make `PerformanceMode` the only place that sets the frame rate and render scale, reading the tier that `DeviceTier` detects. On the Low tier it now gives 30 fps at 0.8 render scale (60 fps at 0.7 in High FPS mode), and the other tiers keep 60 or 120. After the fix the A13 measured 33.45 ms and 33.51 ms average,

## Performance story

Much of the game's assets came into the project at the later stage, which affected performance evaluation early on by biasing higher frame rates when that was not realistic. The final performance evaluation numbers (those captured for CA3) correctly reflect the final version of the game.

The "Before" numbers below were taken on a near-empty greybox, and the "After" numbers on the finished game with two biomes, roughly 23 roadside props on screen and 134,500 triangles per frame. So the average frame time got worse (17 ms to 33.5 ms) while the game actually became smoother to play: the 99th percentile dropped from 39.2 ms to 33.7 ms, and the frame time no longer jumps between two rates.

The other big change is APK size, which went from 35 MB to about 122 MB. Almost all of that is art-pass textures. I capped 47 textures at import but didn't measure the APK either side of it. Memory and the thermal soak weren't re-measured on the final build, which is a gap in this comparison.

### The metrics (Before > After)
These performance metrics capture the data for the project After the final art pass (asset freeze), and "Before" which will consist of data from Labs captured on various dates (labelled in the Before cells).
All values are on the Samsung A13 (SM-A137F) unless noted. Each "Before" value is the latest capture made before the asset freeze, dated from the commit that recorded it. "After" values come from the Week 11 and 12 labs on the final builds ([performance.md](QA/performance.md)).

| Metric                                              | Before                                             | After                                                                            |
|-----------------------------------------------------|----------------------------------------------------|----------------------------------------------------------------------------------|
| Frame time, mean (Balanced)                         | (Nov 15)<br>17ms                                   | (Dec 06)<br>33.45ms (30 fps cap, Low tier)                                       |
| Frame time, 99th percentile (Balanced)              | (Nov 15)<br>39.2ms                                 | (Dec 06)<br>33.70ms                                                              |
| Frame time, mean (High FPS mode, 0.75 render scale) | (Nov 13)<br>16.74ms                                | Not re-measured                                                                  |
| Frame time, 99th percentile (High FPS mode)         | (Nov 13)<br>38.75ms                                | Not re-measured                                                                  |
| GPU frame time (Adaptive Performance)               | (Nov 13)<br>19.30ms                                | (Dec 06)<br>25.7–33.2ms (before the render scale fix)                            |
| CPU frame time (Adaptive Performance)               | (Nov 13)<br>9.32ms                                 | (Dec 06)<br>20.6–21.6ms (before the render scale fix)                            |
| GC allocations per frame (gameplay)                 | (Nov 15)<br>0B                                     | Not re-measured                                                                  |
| GC allocations per spawn                            | (Nov 03)<br>2.3KB, then 0B after the Debug.Log fix |                                                                                  |
| SetPass calls (average)                             | (Nov 15)<br>12                                     | (Dec 06)<br>18 (heavy frame)                                                     |
| SetPass calls (peak)                                | (Nov 15)<br>18                                     |                                                                                  |
| Batches                                             | (Nov 15)<br>0 (profiler reading, not trusted)      | (Dec 06)<br>Done by the SRP Batcher; static, dynamic and instanced batches all 0 |
| Triangles per frame                                 | Not recorded                                       | (Dec 06)<br>134.5k                                                               |
| Total PSS                                           | (Nov 14)<br>220.8MB                                | Not re-measured                                                                  |
| Managed heap                                        | (Nov 15)<br>16.4MB                                 | Not re-measured                                                                  |
| Texture memory                                      | (Nov 15)<br>4.7MB                                  | Not re-measured                                                                  |
| Audio memory                                        | (Nov 15)<br>5.7MB                                  | Not re-measured                                                                  |
| Cold start (`am start -W` TotalTime)                | (Nov 14)<br>674ms                                  | (Dec 06)<br>349ms (A13, ARMv7)<br>372ms (A12, ARM64)                             |
| Hot start (`am start -W` TotalTime)                 | (Nov 14)<br>99ms                                   | Not re-measured                                                                  |
| Time to interactive                                 | (Nov 04)<br>2.83s                                  | Not re-measured                                                                  |
| Time to main menu                                   | (Nov 04)<br>737ms                                  | Not re-measured                                                                  |
| APK size                                            | (Nov 13)<br>35.0MB (ARM32)                         | (Dec 06)<br>121.9MB (ARMv7)<br>123.4MB (ARM64)                                   |
| 10-minute soak: battery temperature                 | (Nov 13)<br>28.1°C to 31.0°C (+2.9°C)              | Not re-run                                                                       |
| 10-minute soak: frame time mean, start to end       | (Nov 13)<br>19.78ms to 20.23ms                     | Not re-run                                                                       |
| 10-minute soak: frame time 99th percentile, start to end | (Nov 13)<br>37.05ms to 45.34ms                     | Not re-run                                                                       |
| Under ThrottlingImminent: FPS                       | (Nov 13)<br>47.81fps                               | (Dec 06)<br>ThrottlingImminent at thermal level 0.88 after a few minutes of play |

Notes on the "Before" sources:
- Frame time, SetPass, GC, heap, texture and audio memory: Lab 9A, in [Performance_Baseline.md](CA2/baseline/Performance_Baseline.md).
- High FPS mode rows: [perf-modes.md](CA2/baseline/perf-modes.md) (Lab 7A). Balanced on the same day measured 20.07ms mean and 39.15ms 99th percentile.
- The batch count reads 0 for the whole capture, which can't be right, so CA2 called it unconfirmed. 
- APK size was an ARMv7 build. The final build has to be ARM64, so the "After" APK size isn't a like-for-like comparison.

Notes on the "After" sources:
- Frame time after the fix: `FrameTimeSampler`, two 10-second windows on the A13, Lab 11B Part C. GPU and CPU frame time, SetPass, batches and triangles: the Lab 11A profiler capture ([agi-2026-11-23.md](CA3/perf/agi-2026-11-23.md)) and the Perfetto trace ([perfetto-2026-11-23.md](CA3/perf/perfetto-2026-11-23.md)), both taken before the render scale and frame cap fix.
- Cold starts and APK sizes: the Week 12 sideload on two phones ([release-checklist.md](QA/release-checklist.md)).

## Lessons learned and action plan

Following Gibbs' final two stages, here is what I'd take into the next project.

1. **Work steadily, not in bursts.** I fell behind in October and built most of the game in two pushes; most of the cuts trace back to that.
2. **Keep the design and the game in sync.** Check the MDA against the code at every milestone.
3. **Measure on the real game early.** A rough art pass in October would have shown the GPU problem six weeks sooner.
4. **Give global settings one owner.**
5. **Collect player feedback earlier.** The survey said steering is hard to correct, and the controller rework didn't make it in.

## AI-assisted coding statement
***what you used (Copilot, ChatGPT and similar),where it helped, where you corrected it and why (see the expectations in the AI in Coding handout).**

A number of features in this project were developed with the help of Claude Code (Anthropic, 2026), using the Unity Pipeline package. These features were refined and playtested by me, and I made sure that they aligned with the original intention of the game (MDA). I found Claude to be very helpful at handling many nitty-gritty parts of working in the Unity editor. During the imports before the "asset freeze", Claude was able to apply appropriate import settings to every asset that was imported (texture max resolution, etc.), and advise on the performance costs of certain assets. It was able to use gameplay screenshots to critically evaluate nature props to determine whether they were a good art fit for the game.

**Where it helped:** the zombie state machine and window attachment, health and speed penalties, game-over causes, the AudioManager, the high score, the biome switch, the frame pacing fix, and the About screen. It also helped with planning documents (priorities, known issues, the CA3 action list) and the QA pack write-ups. ChatGPT was used once, for the CA1 privacy statement template, and most of that output was cut.

**Where I corrected it:**
- It first used an `IEnumerator` coroutine for the results-panel delay. The project avoids coroutines after the optimisation labs, so I had it rewritten as a `deltaTime` timer.
- It gave repair pickups their own pool with a scroll script, which made them move at double speed and stay disabled after being collected. I suggested making them part of each obstacle instead, which is the design that shipped.
- It disabled several tunnel parts when it built the tunnel prefab. I re-enabled them and added rock faces to hide the seams.
- It made the hitbox fix one wide trigger. I asked for a wide box for ramming zombies and a separate slim box for crashing into obstacles, because the wide one was ending runs on obstacles beside the car.

**Drafting this journal:** Claude Code produced the first draft of the timeline and performance tables from my development notes, QA documents and commit history. I reviewed and edited it, and the opinions in it are my own.

I would have liked to use less AI for this assignment. I was unhappy with my game submissions for previous years/modules, so I was determined to make a well-polished game and see it through to a completed state. Having to rely on AI to get it to that point was disappointing.

## Citations

Anthropic (2026) *Claude Code* [Software]. Available at: https://claude.com/claude-code (Accessed: 6 December 2026).

Gibbs, G. (1988) *Learning by Doing: A Guide to Teaching and Learning Methods*. Oxford: Further Education Unit, Oxford Polytechnic.

Google (2026) *Perfetto: System profiling, app tracing and trace analysis*. Available at: https://perfetto.dev/docs/ (Accessed: 6 December 2026).

Nystrom, R. (2014) *Game Programming Patterns*. Genever Benning. Chapter 19: Object Pool. Available at: https://gameprogrammingpatterns.com/object-pool.html (Accessed: 6 December 2026).

OpenAI (2026) *ChatGPT* [Software]. Available at: https://chatgpt.com (Accessed: 3 October 2026).

Unity Technologies (2026a) *Awaitable*. Unity 6 Scripting API. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Awaitable.html (Accessed: 6 December 2026).

Unity Technologies (2026b) *Application.targetFrameRate*. Unity 6 Scripting API. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Application-targetFrameRate.html (Accessed: 6 December 2026).

Unity Technologies (2026c) *Adaptive Performance*. Available at: https://docs.unity3d.com/Packages/com.unity.adaptiveperformance@latest (Accessed: 6 December 2026).

Third-party art and audio assets are credited separately in [credits.md](credits.md).
