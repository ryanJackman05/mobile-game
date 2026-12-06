## Timeline of decisions
(scope cuts, pivots, risks addressed).

The final version of the game ended up alighning with the orignal MDA in most aspects. Below are the choices made to cut certain features, and when.

### Cuts
- TODO

### Pivots and risks
TODO Talk about when the pivots happened and why

It's clear to me that many of these cuts came from a lack of persistent development throughout the semester. Had I been able to stay on course and doing the labs when they were assigned, I may have had a better final project. I'm still satisfied with the result, and learned a lot about game development with AI workflows.

## Technical deep-dives
(one or two), for example pooling, async/await/Awaitables, frame pacing, save integrity.
Pooling is one of the features in this product I'm proud of, having coded it myself entirely. I got to use my existing knowledge of Unity coding practices and techniques to make a Pool system that worked well for what I needed. The changes made to it by Claude in later commits were done to fit the requirements of the growing number of props, and were done so with my supervision.

## Performance story
what you measured, what you changed, before/after metrics.

Much of the game's assets came into the project at the later stage, which affected performance evaluation early on by biasing higher frame rates when that was not realistic. The final performance evaluation numbers (those captured for CA3) correctly reflect the final version of the game.

### The metrics (Before > After)
These performance metrics capture the data for the project After the final art pass (asset freeze), and "Before" which will consist of data from Labs captured on various dates (labelled in the Before cells)
All "Before" values are on the Samsung A13 (SM-A137F). Each is the latest capture made before the asset freeze, dated from the commit that recorded it.

| Metric                                                   | Before                                             | After |
|----------------------------------------------------------|----------------------------------------------------|-------|
| Frame time, mean (Balanced)                              | (Nov 15)<br>17ms                                   |       |
| Frame time, 99th percentile (Balanced)                   | (Nov 15)<br>39.2ms                                 |       |
| Frame time, mean (High FPS mode, 0.75 render scale)      | (Nov 13)<br>16.74ms                                |       |
| Frame time, 99th percentile (High FPS mode)              | (Nov 13)<br>38.75ms                                |       |
| GPU frame time (Adaptive Performance)                    | (Nov 13)<br>19.30ms                                |       |
| CPU frame time (Adaptive Performance)                    | (Nov 13)<br>9.32ms                                 |       |
| GC allocations per frame (gameplay)                      | (Nov 15)<br>0B                                     |       |
| GC allocations per spawn                                 | (Nov 03)<br>2.3KB, then 0B after the Debug.Log fix |       |
| SetPass calls (average)                                  | (Nov 15)<br>12                                     |       |
| SetPass calls (peak)                                     | (Nov 15)<br>18                                     |       |
| Batches                                                  | (Nov 15)<br>0 (profiler reading, not trusted)      |       |
| Total PSS                                                | (Nov 14)<br>220.8MB                                |       |
| Managed heap                                             | (Nov 15)<br>16.4MB                                 |       |
| Texture memory                                           | (Nov 15)<br>4.7MB                                  |       |
| Audio memory                                             | (Nov 15)<br>5.7MB                                  |       |
| Cold start (`am start -W` TotalTime)                     | (Nov 14)<br>674ms                                  |       |
| Hot start (`am start -W` TotalTime)                      | (Nov 14)<br>99ms                                   |       |
| Time to interactive                                      | (Nov 04)<br>2.83s                                  |       |
| Time to main menu                                        | (Nov 04)<br>737ms                                  |       |
| APK size                                                 | (Nov 13)<br>35.0MB (ARM32)                         |       |
| 10-minute soak: battery temperature                      | (Nov 13)<br>28.1°C to 31.0°C (+2.9°C)              |       |
| 10-minute soak: frame time mean, start to end            | (Nov 13)<br>19.78ms to 20.23ms                     |       |
| 10-minute soak: frame time 99th percentile, start to end | (Nov 13)<br>37.05ms to 45.34ms                     |       |
| Under ThrottlingImminent: FPS                            | (Nov 13)<br>47.81fps                               |       |

Notes on the "Before" sources:
- Frame time, SetPass, GC, heap, texture and audio memory: Lab 9A, in [Performance_Baseline.md](CA2/baseline/Performance_Baseline.md).
- High FPS mode rows: [perf-modes.md](CA2/baseline/perf-modes.md) (Lab 7A). Balanced on the same day measured 20.07ms mean and 39.15ms 99th percentile.
- Soak and AP rows: Lab 7B thermal soak on build 0.4.0, Balanced mode. The logcat is in [thermal-soak/logcat-soak.txt](CA2/baseline/thermal-soak/logcat-soak.txt). Temperatures are the logged battery values (281 and 310, in tenths of a degree). The 99th percentiles are the Profile Analyzer max, so they overstate the real 99th percentile. The ThrottlingImminent reading came after the soak, not during it.
- Start times and PSS: Lab 8B on build 0.8.0. Time to interactive and time to menu: Lab 5B.
- The batch count reads 0 for the whole capture, which can't be right, so CA2 called it unconfirmed. The final capture needs the Rendering module or the Frame Debugger. Earliest figures, for the timeline: (Sep/16) 6ms main thread, and (Oct/04) 18.93ms mean and 33.63ms 99th percentile during gameplay.
- APK size was an ARMv7 build. The final build has to be ARM64, so the "After" APK size isn't a like-for-like comparison.

## AI-assisted coding statement
***what you used (Copilot, ChatGPT and similar),where it helped, where you corrected it and why (see the expectations in the AI in Coding handout).**

A number of features in this project were developed with the help of Claude code (using the Unity pipeline package). These features were refined and playtested by me, and I made sure that they aligned with the original intention of the game (MDA). I found Claude to be very helpful at handling many nitty gritty parts of working in the Unity editor. During the imports before the "asset freeze", Claude was able to apply appropriate import settings to every asset that was imported(texture max resolution, etc), and advise on the performance costs of certain assets. It was able to use gameplay screenshots to critically evaluate nature props to determine whether they were a good art fit for the game.

I would have liked to use less AI for this assignment. I was unhappy with my game submissions for previous years/modules, so I was determined to make a well-polished game and see it through to a completed state. Having to rely on AI to get it to that point was disappointing.

## Citations