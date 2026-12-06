# Priorities (15-11-2026)

Built by comparing the [MDA one-pager](CA1/mda-onepager.md) with the TODOs in `Assets/Scripts` and the [journal](journal.md).

## Open decision: lose condition

The MDA, the code and the journal each describe a different way to lose:

| Source     | How you lose                                                                                                     |
|------------|------------------------------------------------------------------------------------------------------------------|
| MDA        | Speed drops below a threshold after too many scrapes or zombie hits. Also crashing or flipping.                  |
| Code (now) | Health reaches 0, drained by zombies on the windows. Also crashing (Front/Top triggers) and going out of bounds. |
| Journal    | Fuel meter: lose if fuel isn't collected often enough.                                                           |

**Decided (15-11): health is the fail condition. Speed is a penalty only (scrapes, slow areas, head-on zombie hits).** **Fuel meter cut (29-11).** Still to do: update the MDA to match.

Original recommendation: keep **health**. It's already wired to zombies and to the upgrade (`maxHealth` grows with level), and the MDA's repair pickup fits it. Drop fuel. Speed could become a penalty (scrapes slow you down) rather than a fail state. Once decided, update the MDA so the doc and the game agree.

Smaller conflicts with the MDA:
- [x] Hitting a zombie head-on slows you down in the MDA, but the code gives +25 coins. (Resolved: it now does both.)
- [x] The MDA knocks zombies off by driving into obstacles. (Resolved: scraping obstacles knocks them off, as well as hard steering.)

## P0: has a deadline or blocks a build

- [x] **Async Pack 3 survey (closes Sun 29 Nov).** Fill in [device-matrix.md](CA3/qa/device-matrix.md) and [form-link.md](CA3/qa/survey/form-link.md), which the CA3 QA evidence pack depends on.
- [ ] **Before the CA2 build:** turn off Adaptive Performance logging (`GameManager.cs:209`).

## P1: the core loop works and is readable

- [x] **Zombies finished:** animations, remove the placeholder capsule, tuning, knock-off by scraping obstacles.
- [x] **Health bar on screen** (`UI_HealthBar` in the Game scene).
- [x] **Health as the fail condition, plus the Upgrade button on the main menu** (journal).
- [x] **Variable speed:** slowdowns on scrapes, slow areas and head-on zombie hits, recovering to the base ramp.
- [x] **Game over presentation and cause:** cause in telemetry and on the results panel, panel delayed 1.2s, overrun death stalls instead of tumbling. Results labels wired.
- [x] **Haptics:** zombie landing, hit and scraped off, car scrapes, crashes, repair pickups.
- [ ] **Death feels off.** The 1.2s results delay (`UI_ResultsMenu.showDelay`) only works if the death itself reads clearly: add feedback during it (e.g. crash sound, camera shake, a "CRASHED" / "OVERRUN" flash, slow-mo) or set the delay to 0.

## P2: content from the MDA's mechanics

- [x] **Repair pickup.** Repair Box children on obstacle prefabs, re-rolled each spawn by `ObstaclePickups` on gap1, ramp and ramp & container (15-11). Pickup haptics included.
- [x] **Basic audio**, plus revisiting Lab 9A Part C for audio, materials and UI. AudioManager is in Boot and all sound calls are done (15-11). Still to do: the remaining clips and music in [audio.md](audio.md), plus materials and UI from Lab 9A Part C.
- [ ] **Chunk-based spawning** (vertical slice: 10+ chunks). Pickups in hard-to-reach spots depend on chunks. This also covers per-type obstacle pools (`GameManager.cs:37`).
- [x] **Lab 8B parts C–E.**

## P3: cut list (MDA order, first to go at the top)

- [x] Missions: recommend cutting now and marking them X in the MDA.
- [ ] Difficulty curves (speed already ramps up forever, which covers "gradual acceleration").
- [ ] Jumps
- [x] Unique zombie variants
- [x] Speed power-up

## Probably done already: confirm and remove

- [x] 30 FPS graphics mode (journal): `DeviceTier.cs` already caps Low tier at 30.
- [x] Menu stack (`PauseMenu.cs:23`): marked as cuttable. (not in CA2)

## TODOs with no detail: rewrite or delete

- [x] `GameManager.cs`: `NewGame() //TODO` (NewGame now resets pools, speed, car and health; comment removed)
- [x] `GameManager.cs:122`: is the `Paused` state used?
- [ ] `TextScale.cs:6`
- [ ] `SceneLoader.cs:37`: pool prewarm
- [ ] `UI_PerformanceModeToggle.cs:25`
- [ ] `TapSwipeInput.cs:41`
- [ ] `CA1/accessibility-pass.md`: "STILL TODO"

## Labs to return to

Unfinished lab steps as of 06-12-2026 (after the asset freeze), in week order. The output each lab expects is in brackets.

- [x] **Lab 10A Part C:** store screenshots (StoreShot + DebugShotButton). The asset freeze has passed, so this is ready to do.
- [ ] **Lab 10B** (all parts, A–E) (`docs/store/critique-notes.md`):
  - [ ] A/B pairs
  - [ ] Three critique rounds
  - [ ] Two revised assets
  - [x] Two-layer adaptive launcher icon (also needed for W12 checklist item 8)
  - [ ] Pack 3 survey check
- [x] **W11 Lab A** (all parts, A–E) (`docs/CA3/perf/`, `docs/CA3/qa/resume-tests.md`):
  - [x] A: Perfetto trace
  - [x] B: AGI capture of one heavy frame
  - [x] C: ResumeGuard on every timed Awaitable
  - [x] D: six-case resume matrix
  - [x] E: file the evidence
- [ ] **W11 Lab B** (all parts, A–E) (`docs/QA/`: `bugs.md`, `survey.md`, `performance.md`, `test-plan.md`):
  - [x] A: export and tag the survey
  - [x] B: ranked fix list
  - [x] C: fix the top two (B1 GPU load, B2 steady 30 fps cap) and re-test with FrameTimeSampler. The "After" cells in `docs/QA/performance.md` are empty.
  - [x] D: privacy statement check
  - [x] E: QA pack skeleton
- [ ] **W12 Lab A** (Part B, About screen, should be repeated on the Main Menu) (`/Builds/Final/`, `docs/QA/release-checklist.md`):
  - [ ] A: eight-point release checklist
  - [ ] B: additional simple UI about panel, in home screen, 
  - [ ] C: final release-signed APK (ARM64, Development Build off)
  - [ ] D: sideload on two phones and verify with `dumpsys`
  - [ ] E: 90-second play-through capture

## Moved to CA3

- [ ] Fine tuning of values for player control, zombies, difficulty, etc