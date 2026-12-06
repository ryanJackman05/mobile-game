# Release checklist (Week 12 Lab A, Part A)

*QA evidence pack: [1. Test plan](test-plan.md) · [2. Performance](performance.md) · [3. Bugs](bugs.md) · [4. Survey](survey.md) · [5. Release checklist](release-checklist.md)*

Walked on 06-12-2026 against **Edit > Project Settings > Player > Android** and the **Android™ Release** build profile. Values were read from `ProjectSettings.asset` and the profile asset. ✅ = ready, ❌ = fix before Part C. Every item must be ✅ before the final build.

| # | Item | Value seen | State |
|---|------|------------|-------|
| 1 | **versionCode bumped**, versionName set | versionCode **13**, versionName **0.9.4**. Higher than every build installed so far (CA2 was 0.9.0 / 10, the Lab 11 builds were 11 to 13). | ❌ Bump to **1.0.0 / 14** for the final build |
| 2 | **Release keystore**, Custom Keystore ticked | Custom Keystore **on**. Keystore `mygame-release.keystore` (the CA1 file, outside the repo, `*.keystore` is git-ignored), alias `coolmobilegame`. Passwords aren't stored in the project. | ✅ |
| 3 | **No Development Build** | Release profile: Development Build **off**, Script Debugging **off**, Deep Profiling **off**. **Autoconnect Profiler is still ticked** (it has no effect without Development Build, but the lab says untick it). Game scene still has `DebugShotButton`, `FrameTimeSampler` and `RenderScaleProbe` objects. | ❌ Untick Autoconnect Profiler. Remove or disable the three debug objects. |
| 4 | **No Quit or Exit button** | No `Application.Quit()` anywhere in `Assets/Scripts`, and no Quit button in any scene. Back pauses the game during a run (`PauseMenu`). In the menus Back does nothing, because the menu stack was cut (KnownIssues); the Settings and About panels close by tapping outside them. | ✅ (Back in menus is a known limitation) |
| 5 | **About / Build Info screen reachable from the main menu** | Main menu > **Settings** > **ⓘ** opens the About panel: title, version, build ID, build date, device, Android version and API level, RAM and screen (`BuildStamp`). Tap outside it to close. Checked in Play mode from Boot (06-12-2026). | ✅ |
| 6 | **Permissions minimal** | `INTERNET` (added by the Unity engine's web request module and engine statistics; the game never connects) and `VIBRATE` (haptics). Both are explained in [privacy-statement.md](../privacy-statement.md). Confirm the merged list with `dumpsys` in Part D. | ✅ (re-check in Part D) |
| 7 | **Target API current** | Target API Level **Automatic (highest installed)**. The highest installed SDK platform is **android-37** (36 is also installed). Minimum API Level **26** (Android 8.0), as agreed in Week 4. Play's current target API floor: ______ (fill in from the policy page). | ✅ once the floor is noted |
| 8 | **Adaptive launcher icon set** | Player > Android > Icon > Adaptive: the **432×432** slot has both layers (`launcher-background`, `launcher-foreground` from Week 10 Lab B). The smaller slots are empty, and Unity scales them down from the 432 slot. Check the home screen after install in Part D. | ✅ (re-check in Part D) |

**Also required by CA3, not one of the lab's eight points:**

| Item | Value seen | State |
|------|------------|-------|
| Scripting backend IL2CPP | IL2CPP | ✅ |
| Target architecture **ARM64** | `AndroidTargetArchitectures: 1` = **ARMv7 only** | ❌ Tick ARM64 (untick ARMv7 to keep the APK small) |
| Output path | `Builds/Final/RideOrDie.apk` (README) | Set in Part C |
