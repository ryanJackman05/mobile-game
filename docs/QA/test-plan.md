# Test plan and results

*QA evidence pack: [1. Test plan](test-plan.md) · [2. Performance](performance.md) · [3. Bugs](bugs.md) · [4. Survey](survey.md)*

**Device:** Samsung Galaxy A13 (SM-A137F), Android 14, 60 Hz panel.
**Builds:** 0.8.0 (Week 8 run, [`docs/CA3/qa/test-plan.md`](../CA3/qa/test-plan.md)) and 0.9.3, versionCode 11 (Lab 11A re-test, [`docs/CA3/qa/resume-tests.md`](../CA3/qa/resume-tests.md)).

Each row shows the latest build it was tested on.

| Test | Trigger | Expected | Device | Build | Pass / Fail | Notes |
|---|---|---|---|---|---|---|
| Resume and background | Home for 30 s and reopen; incoming call; notification shade; screen lock for 1 min; process death (`adb shell am kill`) | Paused on return, audio silent, run resumes once; player data intact after process death | A13 | 0.9.3 (11) | Pass | All five interruption cases pass in the [resume matrix](../CA3/qa/resume-tests.md). Timers (game-over slow-down, results delay) stop on pause and resume once. |
| No network | Flight mode on before launch, and again mid-play | No hang, no exception; game identical offline | A13 | 0.9.3 (11) | Pass | The game makes no network calls, so behaviour is identical (also confirmed for the [privacy statement](../privacy-statement.md)). The Week 8 "Pass ?" was Samsung system logs, not game errors (closed as R3 in [bugs.md](bugs.md)). |
| Rotation | Rotate 180° (landscape left ↔ right) mid-play | Safe areas respected, no stretched UI, no restart | A13 | 0.9.3 (11) | Pass | Re-tested in the resume matrix. Week 8 screenshots: [left](../CA3/qa/screens/screenshot-orientation-left.jpg), [right](../CA3/qa/screens/screenshot-orientation-right.jpg). |
| Battery saver | Enable, play 2 minutes | Frame cap respected, playable, overlay shows the change | A13 | 0.8.0 | Pass | No major drop from normal mode. Screenshots: [on](../CA3/qa/screens/screenshot-ps-on.jpg), [off](../CA3/qa/screens/screenshot-ps-off.jpg). |
| Low RAM | Trim memory (`RUNNING_CRITICAL`), background, use other apps, return | Returns without a black screen; if killed, relaunch restores player data | A13 | 0.8.0 | Pass | Took a photo, browsed Chrome, watched YouTube; game returned normally. [Screenshot](../CA3/qa/screens/screenshot-low-mem.jpg). |
| Cold start | `adb shell am start -W` from a killed process | Loading screen never hangs; time recorded | A13 | 0.8.0 | Pass | TotalTime 674 ms + 2.83 s to interactive = **~3.5 s** ([baseline](../CA2/baseline/Performance_Baseline.md)). |
| Warm start | `adb shell am start -W` with the app in the background | Back in under 1 s, no reload | A13 | 0.8.0 | Pass | TotalTime **99 ms** (LaunchState HOT) ([baseline](../CA2/baseline/Performance_Baseline.md)). |
