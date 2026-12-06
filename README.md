# Ride or Die

An endless runner for Android (Mobile Game Development module, option 2: Endless Runner). Drive a pickup truck down a road overrun by zombies: dodge wrecks, barriers and ramps, shake off zombies that leap onto the car, and see how far you get. The road alternates between a desert and a rural countryside every 1,500 m, through a tunnel.

**Engine:** Unity 6.6 (6000.6.0f1), URP · **Platform:** Android (sideloaded APK) · **Package:** `com.ryanJackman.coolMobileGame`

## Controls

| Action             | Touch (phone)                                                                | Keyboard (Editor and Development Builds only) |
|--------------------|------------------------------------------------------------------------------|-----------------------------------------------|
| Steer left / right | Press and hold the left or right half of the screen                          | A / D or Left / Right arrows                  |
| Pause              | Pause button (top centre), or the Android Back button                        | Esc                                           |
| Shake off zombies  | Hold a hard turn for about half a second, or scrape them against an obstacle | Same as touch                                 |

- **Main menu:** RIDE starts a run. The button top left buys the "Max health +10" upgrade with coins. Toggles for **High FPS Mode** and **Fog** are bottom left.
- **Pause menu:** Resume, settings (haptics, graphics tier, text size) and Menu.
- **Losing:** a run ends when the car crashes head-on, flips, leaves the road, or its health hits 0 from zombie attacks. Repair boxes restore health.

## Device targets

|                 |                                                                                                    |
|-----------------|----------------------------------------------------------------------------------------------------|
| Primary target  | Samsung Galaxy A13 (SM-A137F): MediaTek MT6769V/CT, Mali-G52 GPU, 4 GB RAM, Android 14, 60 Hz      |
| Minimum Android | 8.0 (API 26)                                                                                       |
| Graphics API    | Vulkan                                                                                             |
| Orientation     | Landscape (left and right)                                                                         |
| Also tested     | Samsung Galaxy A12; survey testers on Galaxy S23, S24, S24 Ultra, A55 and an Honor (Android 14–17) |

Quality is picked per device by `DeviceTier` (Low / Mid / High, with a manual override in the pause menu settings). Low caps the game at 30 fps.

## Build steps

1. Clone the repo:
   ```bash
   git clone https://github.com/ryanJackman05/mobile-game.git
   ```
2. Open the folder in Unity **6000.6.0f1** (Unity Hub > Add project from disk).
3. **File > Build Profiles** and select **Android™ Release**. For profiling, use **Android™ Dev** (Development Build).
4. Check the profile's Player Settings:
   - Scripting Backend: **IL2CPP**
   - Target Architectures: **ARM64**
   - Increase **versionCode** for every build you hand out.
   - Signing: release builds use the project keystore (see [Signing](#signing)).
5. Press **Build** and save the APK as `Builds/Final/RideOrDie.apk`.

## Install and run

With USB debugging enabled on the phone:

```bash
adb devices
```
```bash
adb install -r Builds/Final/RideOrDie.apk
```
```bash
adb shell monkey -p com.ryanJackman.coolMobileGame 1
```

The game can also be launched from the app drawer ("Ride or Die"). To see the game's log:

```bash
adb logcat -s Unity
```

To uninstall:

```bash
adb uninstall com.ryanJackman.coolMobileGame
```

**Samsung phones:** if the install is blocked, turn off **Auto Blocker** temporarily (Settings > Security and privacy > Auto Blocker), install, then turn it back on.

## Project layout

| Folder          | Contents                                                                                                                                         |
|-----------------|--------------------------------------------------------------------------------------------------------------------------------------------------|
| `Builds/Final/` | Final release APK                                                                                                                                |
| `docs/QA/`      | QA evidence pack: [test plan](docs/QA/test-plan.md), [performance](docs/QA/performance.md), [bugs](docs/QA/bugs.md), [survey](docs/QA/survey.md) |
| `docs/CA3/`     | Lab evidence: Perfetto trace, profiler notes, resume tests, survey export                                                                        |
| `docs/`         | [Journal](docs/journal.md), [credits](docs/credits.md), [privacy statement](docs/privacy-statement.md), [known issues](KnownIssues.md)           |

## Signing

Release builds are signed with the project keystore (alias `coolmobilegame`). The keystore and its passwords are kept outside the repository and are never committed (`*.keystore` is in `.gitignore`).

Certificate SHA-256 fingerprint:
`64:03:0A:C1:8D:48:CB:ED:FD:72:BB:AE:84:22:11:7A:78:56:25:11:90:3B:8E:0D:3F:CD:36:4E:B6:76:55:C9`

## AI assistance

AI tools were used during development. I reviewed, tested on device and corrected all AI output, and I'm responsible for the code that ships. A fuller statement (where it helped, where I corrected it and why) is in the reflective journal.

| Tool                    | Used for                                                                                                                                                                                                                                                                                                                                                                                                                         |
|-------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| ChatGPT                 | CA1 Data Privacy Statement template. Most of it was cut except the top and bottom info sections.                                                                                                                                                                                                                                                                                                                                 |
| Claude Code (Anthropic) | From mid-November (CA2 onwards): writing and debugging gameplay code, including the zombie state machine and car attachment, health, speed penalties and game over causes, repair pickups, the AudioManager and sound hooks, and the high score. Also bug fixing (e.g. physics moved to FixedUpdate, upgrade healing bug, telemetry coin count, still-finger steering, graphics tier offsets) and the About / Build Info screen. |
| Claude Code (Anthropic) | CA3 graphics pass, under my direction: asset import and URP material setup, obstacle prefabs, the roadside spawner and biome data, and the desert / rural biome switch. I chose and sourced the assets and polished the tunnel transition myself.                                                                                                                                                                                |
| Claude Code (Anthropic) | Planning and documentation: reviewing TODOs, [priorities.md](docs/priorities.md), [KnownIssues.md](KnownIssues.md), [ActionList.md](ActionList.md), Lab 11 write-ups (Perfetto and profiler notes, QA pack, privacy statement) and the pause-safe timers (ResumeGuard pattern).                                                                                                                                                  |

Assets are credited separately in [docs/credits.md](docs/credits.md).
