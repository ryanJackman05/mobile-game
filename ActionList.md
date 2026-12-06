# CA3 Action List

Built 29-11-2026 from the CA3 spec, the CA2 marking feedback and the current project. Ordered by deadline. Items marked **(CA2)** were raised in the CA2 marking. KI links point to the matching entry in [KnownIssues.md](KnownIssues.md).

**Key dates:** Survey closes Sun 29 Nov · Asset freeze Tue 1 Dec · Showcase Wed 2 Dec (Lab B) · Submission Sun 6 Dec, 23:59

---

## 1. Survey (by Sun 6 Dec)

The Async Pack 3 survey isn't finished yet. It has no separate submission and feeds the CA3 QA pack, so it just needs to be done before Sunday.

- [ ] Export the survey responses from the Microsoft Form (need **at least 10**). Chase peers if short.
- [ ] Fill in [device-matrix.md](docs/CA3/qa/device-matrix.md): SoC, RAM, Android, panel Hz, tier, owner and build for each tester. → [KI: QA](KnownIssues.md#qa)
- [ ] Tidy [form-link.md](docs/CA3/qa/survey/form-link.md): remove the `// TODO`, list the form's fields and fix the QR link (`target-url` placeholder). → [KI: QA](KnownIssues.md#qa)

## 2. Before asset freeze (Mon 30 Nov to Tue 1 Dec): gameplay and content

The 40-mark section (A) wants a complete loop, a bug-free session, content variety and polish on feedback. These were the CA2 core-loop gaps.

- [ ] Pick 5 to 8 survey insights and decide which changes to make **before** the freeze. The QA pack needs to show these were implemented.
- [ ] **(CA2)** Death feedback: camera shake, a cause flash ("CRASHED" / "OVERRUN"), a crash sound or slow-mo during the 1.2s delay. Otherwise set the delay to 0. → [KI: Gameplay](KnownIssues.md#gameplay)
- [ ] **(CA2)** Difficulty curve: ramp spawn rates (and maybe road width) with distance, and cap the speed ramp. → [KI: Gameplay](KnownIssues.md#gameplay)
- [ ] **(CA2)** Jumps: implement `PlayerCarController.Jump` / `StopJump`, or formally cut them in the MDA and journal. → [KI: Gameplay](KnownIssues.md#gameplay)
- [x] Biome switch (01-12): desert and rural alternate every 1500 m through a tunnel hill (BiomeManager); see journal.
- [ ] **(CA2)** Chunk-based spawning: build a handful of hand-made chunks, or cut it and say why. → [KI: Gameplay](KnownIssues.md#gameplay)
- [x] Fuel meter: **cut** (29-11). Health stays the only fail condition. Mention the cut in the journal's timeline of decisions.
- [ ] Open-road repair pickups (a "pickup only" obstacle prefab). → [KI: Gameplay](KnownIssues.md#gameplay)
- [ ] Missing zombie SFX: Notice, Leap, Land, Claw, KnockedOff, RunOver. → [KI: Audio](KnownIssues.md#audio)
- [ ] Lab 9A Part C materials and UI pass. → [KI: Art and UI](KnownIssues.md#art-and-ui)
- [ ] Find the art in [docs/art.md](docs/art.md), starting with the **Must** rows: obstacle replacements, then the rural biome (grass, trees, hedges, guard rails, signs, sky).
- [ ] Credit any new assets in [credits.md](docs/credits.md) as you add them.
- [x] Asset import pass (01-12): glTFast added for the `.glb`/`.gltf` models, the barrier and rusty-car FBXs extracted, URP materials made for all props (`Assets/Materials/Props`), built-in shaders in the Asset Store packs converted to URP, Android texture caps set, and package sample scenes removed.
- [x] Trees (01-12): switched to Free Trees (Darth_Artisan): 0.9–2k triangles each, one shared, darkened material. The Polygon Trees leafy trees (15k–90k triangles) are removed. Its rocks, shrubs, grass, `deadTree` / `dryBranches` and `dryFallenBranchesTree` stay.
- [x] Asset cleanup (29-11): the three model `.zip` files, the old `zombie1` model and textures, two unused truck textures, and two leftover zombie models in the Game scene (one ran an Animator every frame) are removed. The `zombieNew` textures are the live zombie and stay.

## 2a. Asset import follow-ups (do during the graphics pass)

Suggestions from the import that aren't done yet. Most happen when the assets are turned into prefabs.

**Prefab setup**
- [ ] The glTF models (barn, police sign, ramp) keep glTFast's own shader. Assign the URP materials in `Assets/Materials/Props` on their prefabs, because glTFast ignores material remaps.
- [ ] Fix the scale on the prefabs: the police sign imports about 110 m tall (scale it to about 0.01), and the bike ramp is 0.6 m (scale it up to car size, roughly 3 m wide by 7 m long).
- [ ] `tires.fbx` is one sheet of 10 tyre objects. Make prefabs from the individual children (`TireStack1`, `TirePile1/2`, `Tire1–5`) rather than the whole sheet (8k triangles).
- [ ] Rusty cars: keep or drop the transparent drop-shadow quad (`Plane001`). It looks nicer, but it's a transparent layer over the road.
- [ ] Polygon Trees leftovers are heavy. Use the lowest LOD for shrubs (`shrubL`, about 2.3k) and `dryFallenBranchesTree` (about 2.7k). Grass clumps are 3.4k each, so use them sparingly or skip them. Rocks are fine (about 400).
- [ ] Spawn roadside props through pools, like the telephone poles: one set per biome, with random scale (0.8–1.3×) and yaw so repeats aren't obvious.

**Look and mood**
- [x] Skyboxes (01-12): panoramic materials made (`Materials/Sky`), desert `goegap` at 240° in Game and MainMenu, rural `soliltude` at 0° ready for the biome switch.
- [ ] Later: swap the photo skyboxes for sky-only ones. The ground-level photos show seams and scenery that doesn't match the low-poly world. Options: Unity's Procedural skybox (no texture, cheap, easy to tint per biome), a simple gradient skybox shader, or sky-only HDRIs (cloud domes with no ground). Match the fog colour to the new horizon.
- [ ] Fog: desert haze, and pale grey-green for the rural biome (you noted it should be an optional setting). Check the cost on the A13.
- [ ] Horizon: `treeline.png` billboard strip behind the fog for the rural biome (2 triangles per tree line).
- [ ] Re-check the Free Trees colour in the scene with fog and the sky, and nudge `Free_Tree.mat` if it's too bright or dark.
- [ ] Desert pack and Awbme cars are bright and cartoony. Desaturate `Desert_Palette` and the others, or use the Free Trees palm instead of the desert-pack palms.

**Missing Must items (no asset needed)**
- [ ] Slow areas: oil slick as a flat quad with a dark, glossy material.
- [ ] Hedges: `shrubL` lowest LOD in rows, or stretched boxes with the Grass004 material.
- [ ] Road signs and marker posts: a simple post made from basic shapes, plus sign-face textures ("EVACUATION ROUTE", "QUARANTINE ZONE", bends, speed limits).

**Tidy and measure**
- [ ] Before the final build, remove pack content you don't use (e.g. Awbme `Air Plane_1`, `Free_Trees/.../No Name.mat`, unused Urban American vehicles) so the project matches what's measured.
- [ ] Optional: shrink the 4K guardrail source PNGs to 1024 to cut repo size. The build is already capped at 512. History still keeps the old copies, and `.git` is about 805 MB.
- [ ] Profile on device after the art is placed: frame time, batches/SetPass calls and memory, before and after, for the CA3 performance page.

## 2b. Player car controller rework (HIGH PRIORITY: after the graphics pass, before tuning and playtesting)

The current car is a rough box with low-friction capsule-collider "wheels". Replace it with the imported **PROMETEO Car Controller** package (WheelColliders).

- [ ] Rebuild the player car on PROMETEO: truck model on its rig, WheelColliders, suspension and friction tuned for a straight-road runner.
- [ ] Drive it from the existing inputs (touch hold left/right, keyboard) instead of PROMETEO's own input, keeping `currentTurn`.
- [ ] Keep what hangs off the current car working: window triggers (FL/FR/BL/BR) for zombies, Front / FrontCrash / Top crash triggers, scrape detection and speed penalties, `ResetCar()`, the Overrun stall, health, haptics, engine and skid audio.
- [ ] Reconcile with world scrolling: the world moves, not the car (`MoveWithWorld`), so the car's forward speed must stay pinned while the wheels handle steering and grip.
- [ ] Re-check ramps, the flip detection and the "car bounces when reset while falling" fix with the new physics.
- [ ] Profile it on device. WheelColliders cost more physics time than the current setup.

## 3. After the freeze (Tue 1 Dec to Wed 2 Dec): tuning, UX and device readiness

- [ ] Tune player control, zombies and difficulty values (moved from CA2). → [KI: Gameplay](KnownIssues.md#gameplay)
- [ ] Lab 6A Part E economy tuning: first upgrade inside 2 minutes. Steps are in the `// TODO s` block in `GameManager.cs`. → [KI: Gameplay](KnownIssues.md#gameplay)
- [ ] **(CA2)** Volume settings UI: place `UI_VolumeSlider` (Music and SFX) in a settings menu. → [KI: Audio](KnownIssues.md#audio)
- [ ] **(CA2)** Complete the accessibility pass ([accessibility-pass.md](docs/CA1/accessibility-pass.md)). It covers the spec's guardrails: touch targets of at least 48 dp, safe areas, readable fonts, no UI drift on rotation. → [KI: Art and UI](KnownIssues.md#art-and-ui)
- [ ] Check that `TextScale` is on every TMP text, then remove the bare TODO. → [KI: Art and UI](KnownIssues.md#art-and-ui)
- [ ] Add feedback to the performance mode toggle (toast or label change). → [KI: Art and UI](KnownIssues.md#art-and-ui)
- [ ] Fix the health bar label string (`"${health}/${max}"` prints literally). → [KI: Art and UI](KnownIssues.md#art-and-ui)
- [ ] Lifecycle check (spec guardrail): incoming call, notification shade and loss of focus during play, as well as Home/Back.

## 4. Technical practices (CA2 feedback)

- [ ] **(CA2)** Prewarm pools while the loader holds at 0.9 (`SceneLoader.cs` TODO). Show 0 `Instantiate` calls on the first `Game` frame in the profiler. → [KI: Code](KnownIssues.md#code)
- [ ] **(CA2)** `GameState.Paused`: either use it from LifecycleGuard or remove it along with `GameManager.Pause()`. → [KI: Code](KnownIssues.md#code)
- [x] Playtest fix (29-11): press and hold now steers when the finger is held still. `TapSwipeInput` timed the hold with `Touch.time`, which only updates on touch movement. It now uses `InputState.currentTime`, and the per-frame `Debug.Log` is gone.
- [ ] Resolve the `TapSwipeInput.cs` end-of-hold swipe question and remove the TODO. → [KI: Code](KnownIssues.md#code)
- [ ] Pressing Play with the Game scene open disables `GameManager`: `NewGame()` uses `Wallet.wallet`, which only exists after Boot. Add a null guard, or always play from Boot. → [KI: Code](KnownIssues.md#code)
- [ ] Check `ResetCar()` for a one-frame smear (teleport with interpolation on). Use `Rigidbody.position` if it smears. → [KI: Code](KnownIssues.md#code)
- [ ] Turn off Adaptive Performance logging for the final build.
- [x] **(CA2)** APKs in the repo: only the latest build for each CA is tracked (`RideOrDie-0.2.0.apk` for CA1, `RideOrDie-0.9.0-CA2.apk` for CA2). The other `releases/` APKs are ignored and stay on disk. Add the CA3 final APK the same way.
- [ ] **(CA2)** Repo size: most of the history weight is profiler captures (`.data`, about 230 MB), thermal-soak zips (about 87 MB), a 46 MB logcat, zombie textures, and an older copy of the 0.2.0 APK. Shrinking it would mean rewriting history and force-pushing, so only do this deliberately.
- [ ] Update the MDA one-pager: health is the fail condition and speed is a penalty only. Mark cut features. → [KI: Code](KnownIssues.md#code)

## 5. Final build (target Wed 2 Dec, before the showcase)

Build settings are yours to change. Claude won't edit them.

- [ ] **Architecture:** `ProjectSettings` currently has `AndroidTargetArchitectures: 1` (ARMv7 only). The spec requires **ARM64** with IL2CPP (IL2CPP is already set). Check the build profile and tick ARM64.
- [ ] Optional: set `productName` to "Ride or Die" (currently "Mobile Game"). The About screen already shows the title without this.
- [x] **About / Build Info screen:** `BuildStamp` now shows the game title, version, build ID, **build date** and device. The date is written by `Assets/Editor/BuildDateStamp.cs` at build time.
- [ ] Check that the About label is big enough for the extra lines (`BuildStamp` in the Game scene), then confirm in the next device build.
- [ ] Bump `bundleVersion` to 1.0.0 and `versionCode`, release-sign the build and record its SHA256 hash and `dumpsys` version as in [builds.md](docs/CA3/qa/builds.md).
- [ ] Lab 10A store screenshots (after the freeze, using StoreShot).
- [ ] Lab 10B, if time allows: A/B critique, revised assets, adaptive icon.
- [ ] **(CA2)** Tag the final commit, attach **the exact submitted APK** to the release, and check that the download works.

## 6. Showcase (Wed 2 Dec)

- [ ] 5 to 6 slides (PDF): hook/pitch, core loop, one polished lane/level, performance/thermals, 1 to 2 tough problems and their fixes, lessons learned.
- [ ] Rehearse to 10 minutes plus 2 to 3 minutes of Q&A. Have a backup demo video ready in case the live demo fails.
- [ ] Prepare the code walkthrough (good candidates: the pool, the zombie state machine, AudioManager, Awaitable loading).
- [ ] Record the showcase: slides plus live demo plus code walkthrough, **20 minutes max**.
- [ ] Record a gameplay capture: MP4, **90 seconds max**, one complete run.

## 7. QA evidence pack (by Sun 6 Dec)

*Deferred for now (29-11). Outstanding QA issues are recorded in [KI: QA](KnownIssues.md#qa).*

- [ ] Re-run the [test plan](docs/CA3/qa/test-plan.md) on the **final build**: resume/background, no network, rotation, battery saver, low RAM, cold/warm start.
- [ ] **(CA2)** Scenarios 1 and 2: explain the errors (the `AssetPackManager` ClassNotFound comes from Unity's Play Asset Delivery probe on a sideloaded APK, and the `ActivityManager` lines are Samsung system logs, not the game). Mark clear Pass/Fail instead of "Pass ?". → [KI: QA](KnownIssues.md#qa)
- [ ] Bug list: give every entry in [KnownIssues.md](KnownIssues.md) a **severity, repro steps, resolution or workaround, and owner**, as the spec asks.
- [ ] Survey write-up: response count, 5 to 8 insights, the change made for each, with before/after where possible.
- [ ] **(CA2)** One-page performance sheet:
  - [ ] Device SoC, RAM and battery health (missing in CA2)
  - [ ] Average frame time (ms), 99th percentile, GC allocs per frame, memory footprint (PSS)
  - [ ] Thermal soak notes on the final build
  - [ ] APK size of the **ARM64 final build** (CA2 quoted an old ARM32 build)
  - [ ] A confirmed batch / SetPass count (CA2 said it was uncertain)
  - [ ] Before/after for each optimisation (Debug.Log GC fix, pool prewarm, frame cap)

## 8. Reflective journal (by Sun 6 Dec)

CA2 scored 4/10 here: "no structured reflection, no reflective model and no references". The current `journal.md` is about 2,600 words of lab diary. Keep that as an appendix and write a separate reflective piece.

- [ ] Write **1,500 to 2,000 words** using a reflective model (e.g. Gibbs' cycle) and cite it.
- [ ] Timeline of decisions: scope cuts (missions, zombie variants, speed power-up, menu stack, jumps or chunks), the lose-condition pivot, risks addressed.
- [ ] 1 to 2 technical deep-dives (e.g. the zombie state machine and window attachment, pooling with pickups on obstacles, the FixedUpdate physics move, the Awaitable loader).
- [ ] Performance story with before/after metrics.
- [ ] **AI statement:** Claude Code helped with zombies, audio and bug fixing (per `credits.md`). Say what it did, where you corrected it and why.
- [ ] Harvard references for external code, ideas and assets, including Unity docs and the reflective model.

## 9. Admin, hygiene and submission (by Sun 6 Dec)

- [ ] **(CA2)** Rewrite the README:
  - [ ] Controls (touch and keyboard)
  - [ ] Real build steps for this project (profile name, package ID, output path)
  - [ ] Device targets (Samsung A13 as primary, plus peer devices)
  - [x] AI note updated (ChatGPT and Claude Code, with what each was used for). Check it matches your memory of what you used, and make it consistent with the journal's AI statement.
- [ ] Keystore: confirm no passwords are committed (`*.keystore` is ignored). Consider removing the keystore path from the README.
- [ ] Build the submission folder layout: `/Builds/Final/RideOrDie.apk`, `/Docs/QA/`, `/Docs/Journal/`, `/Docs/Slides/`. Use the ZIP only, or also restructure `docs/`.
- [ ] Clean up stray files: `replay_pid*.log`, old `Builds/` APKs and `_BackUpThisFolder` folders.
- [ ] Run the spec's quick checklist (section 5) against the ZIP, then submit to Moodle.

## 10. Low priority: last step if time allows

- [ ] **Network permission in the privacy statement.** The build requests `android.permission.INTERNET`. In CA1 this couldn't be removed because a package depends on it. [privacy-statement.md](docs/CA1/privacy-statement.md) lists it as "used by Analyser and Unity Web Request libraries" and says the game never connects.
  - [ ] First choice: remove the permission. Find which package adds it (likely the `unitywebrequest` module, analytics or Adaptive Performance), remove or disable it, rebuild, and confirm with `adb shell dumpsys package com.ryanJackman.coolMobileGame | findstr permission`. Removal may mean changing the manifest or package setup, which counts as build settings, so you do this part yourself.
  - [ ] Otherwise: state the network permissions clearly in the privacy statement. Say INTERNET is requested by an engine package, no data leaves the device, and telemetry is written to a local file only. Also explain or remove the `DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` "unknown permission" (it's added automatically by AndroidX on newer target SDKs).
  - [ ] Update the store data-safety notes in `docs/store/` to match.
