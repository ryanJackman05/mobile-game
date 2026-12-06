# Bug list

Ranked: S1 first, then S2 by frequency, then S3 batched at the bottom. Severity as defined in Lab 11B:
- **S1 blocker:** crash, data loss, can't progress, can't resume.
- **S2 major:** a feature is broken but there's a workaround, or frame-time spikes over 33 ms in normal play.
- **S3 minor:** visual glitch, text overflow, wrong or missing sound.

**Target device:** Samsung Galaxy A13 (SM-A137F, Android 14). **Current build:** 0.9.3, versionCode 11.

Sources: Lab 11A ([Perfetto](../CA3/perf/perfetto-2026-11-23.md), [profiler](../CA3/perf/agi-2026-11-23.md), [resume matrix](../CA3/qa/resume-tests.md)), the [Pack 3 survey](survey.md) and the project backlog ([KnownIssues.md](../../KnownIssues.md)). Missing or cut features (jumps, chunk spawning, difficulty curve and so on) are tracked in KnownIssues.md and the ActionList, not here.

## S1: blockers

None open. The resume matrix passed 6/6 (Home, call, notification shade, screen lock, rotation, process death) with no exceptions in Logcat, and no tester reported a crash.

## Open

| ID | Severity | Frequency | Repro steps | Device / versionCode | Status | Resolution |
|---|---|---|---|---|---|---|
| B1 | S2 | Every run on the target device | Play the release build into a dense section (roadside props plus obstacles and zombies) for 30 s with `FrameTimeSampler` logging. Frame time averages 25–27 ms with 50 ms p99 windows; the profiler shows the main thread waiting 15.8 ms in `Gfx.WaitForPresentOnGfxThread` and the render thread blocked 25.6 ms in `GfxDeviceVK.Present`. Adaptive Performance: GPU ~26–33 ms vs CPU ~21 ms. | A13 / 11 | **In progress (06-12-2026)** | Reduce GPU load on the A13's tier: lower render scale, fewer shadow casters and shadow distance, cheaper foliage. Before/after `FrameTimeSampler` numbers go here. |
| B2 | S2 | Every run on the target device | Same section and sampler as B1. Average sits between 16.7 and 33.3 ms with p99 at ~33.6 ms: frames alternate between 60 fps and 30 fps pacing, so motion judders even when the average is fine. | A13 / 11 | **In progress (06-12-2026)** | Cap the frame rate at a steady 30 fps on this tier (or whenever the device can't hold 60), instead of letting it alternate. Check the A13 is detected as the Low tier. Before/after numbers go here. |
| B3 | S2 | 4 of 5 testers | Steer with press-and-hold, then make a large correction (e.g. dodge across the road and straighten up). The car overshoots and is hard to settle; small corrections are fine. New players also don't see how to steer. | Testers' phones (S23, S24, S24 Ultra, Galaxy A55, Honor) / survey build `78edcd4f` | Open | Planned: rebuild the car on the PROMETEO controller with steering tuned for large corrections (ActionList 2b), plus a "hold left / right to steer" hint at the start of a run. The still-finger hold bug is already fixed (see R1). |
| B4 | S3 | 1 of 5 testers | Sideload the APK on a Samsung phone with Auto Blocker turned on. The install is blocked. | Galaxy S23 / survey build `78edcd4f` | Open | Workaround: turn Auto Blocker off temporarily (Settings > Security and privacy > Auto Blocker). Add this line to the README and the tester instructions. |
| B5 | S3 | Every death | Die in a run. The results panel waits 1.2 s (`UI_ResultsMenu.showDelay`) with no feedback during that time, so the death reads as a freeze. | Any / 11 | Open | Add a crash sound, camera shake or a "CRASHED" / "OVERRUN" flash during the delay, or set the delay to 0. |
| B6 | S3 | Every zombie encounter | Let zombies notice, leap at, land on, claw at, get knocked off or get run over by the car. Those six events play no sound. | Any / 11 | Open | Source and assign the six clips in `AudioManager` (see `docs/audio.md`). |
| B7 | S3 | Every visit to the main menu | Open the main menu. The road texture behind the menu keeps scrolling. | Any / 11 | Open | Stop `ScrollWithWorld` on the menu (or use a static material there). |
| B8 | S3 | Whenever the setting is changed | Toggle High FPS Mode on the main menu. Nothing confirms the change. | Any / 11 | Open | Show a short label or toast with the new mode (`UI_PerformanceModeToggle.cs`). |
| B9 | S3 | Not visible yet | `UI_HealthBar` formats its label as `"${health}/${max}"`, which would print literally. No label is assigned, so players never see it. | Any / 11 | Open | Change it to an interpolated string `$"{health}/{max}"` before assigning a label. |
| B10 | S3 | Unconfirmed | Restart a run. `ResetCar()` moves the car through its transform while its Rigidbody is interpolated, which may show a one-frame smear. | A13 / 11 | Open (not reproduced) | Move the car with `Rigidbody.position` if it's ever seen. |
| B11 | S3 | Editor only | Press Play in the Editor with the Game scene open (without Boot). `GameManager.NewGame()` throws a NullReferenceException (`Wallet.wallet` is null), so nothing spawns. | Editor / n/a | Open | Builds are unaffected because Boot always loads first. Workaround: play from Boot, or add a null check. |

## Resolved

| ID | Severity | Repro steps | Device / versionCode | Resolution |
|---|---|---|---|---|
| R1 | S2 | Press and hold one side of the screen without moving the finger: the car doesn't steer. | A13 / before 11 | Fixed 29-11-2026: the hold timer used `Touch.time`, which only updates when the finger moves; it now uses `InputState.currentTime`. Commit `ce3d4be`. |
| R2 | S2 | Die, then pause (Home, Back or the notification shade) during the game-over slow-down or the results delay. Both kept running in the background, and Back or the shade didn't save player data. | A13 / 11 | Fixed in Lab 11A (ResumeGuard pattern): both now stop on pause and restart once on Resume, and player data saves on every pause. Commit `0816c62`. Verified on device. |
| R3 | S3 | Lab 8A test-plan scenarios 1 and 2 showed exceptions in Logcat. | A13 / 0.8.0 | Not a game error: the lines were Samsung system logs and Unity's Play Asset Delivery check on a sideloaded APK. The Lab 11A resume matrix showed no game exceptions. Closed. |
| R4 | S3 | The car bounced wildly when `ResetCar()` ran while it was falling at speed. | A13 / 0.8.x | Fixed 14-11-2026 ("car bounce fix"). |
