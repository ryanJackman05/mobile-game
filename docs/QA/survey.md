# Player survey (Async Pack 3)

*QA evidence pack: [1. Test plan](test-plan.md) · [2. Performance](performance.md) · [3. Bugs](bugs.md) · [4. Survey](survey.md)*

- **Responses:** 5 (16–18 Nov 2026), all on build ID `78edcd4f` (one typed `78ecdc4f`, the same build with a typo).
- **Raw export:** [`docs/CA3/survey/responses-2026-11-25.csv`](../CA3/survey/responses-2026-11-25.csv), untouched.
- **Tagged working copy:** [`docs/CA3/survey/responses-2026-11-25-tagged.csv`](../CA3/survey/responses-2026-11-25-tagged.csv), with names and emails removed and a tag column for each free-text comment.

## Tag counts

Every free-text comment tagged with one word (bug, UX, difficulty, performance, wish):

| Tag         | Count | Comments                                                                                                  |
|-------------|-------|-----------------------------------------------------------------------------------------------------------|
| **UX**      | **5** | Four "one thing to fix" comments about the controls, plus one install comment ("blocked by auto blocker") |
| **wish**    | **1** | "Add a joystick"                                                                                          |
| bug         | 0     | No respondent reported an issue (all answered "None")                                                     |
| performance | 0     |                                                                                                           |
| difficulty  | 0     |                                                                                                           |

The "one thing to keep" comments are praise rather than problems, so they're grouped by theme instead: **zombies climbing on or attaching to the car: 3/5**, **the truck ("the Toyota"): 2/5** (one response mentions both the zombie and car models).

## Ratings cross-check

| Question                   | Great | Fine / acceptable | Poor  | Terrible |
|----------------------------|-------|-------------------|-------|----------|
| Smoothness                 | 3     | 1                 | 1     | 0        |
| Heat                       | 5     | 0                 | 0     | 0        |
| Battery drain              | 3     | 2                 | 0     | 0        |
| **Control responsiveness** | 1     | 1                 | **2** | **1**    |

| Statement             | Agree | Somewhat agree | Neutral |
|-----------------------|-------|----------------|---------|
| I understood the goal | 4     | 1              | 0       |
| I wanted one more go  | 4     | 1              | 0       |
| Difficulty felt fair  | 1     | 3              | 1       |

The low scores are from **control responsiveness**, while smoothness, heat and battery are rated well. Only one respondent rated smoothness poor, and the same person rated the controls poor and wrote "controls too hard", which points the same way.

## Insights

### 1. Steering is the main source of friction
- **Insight:** players find the car hard to control, especially correcting big movements, and the controls aren't obvious at first.
- **Evidence:** 4 of 5 "one thing to fix" comments are about the controls; 3 of 5 rated control responsiveness poor or terrible. One comment pins it down: "large movements in the game are hard to correct, though small movements are fine".
- **Change:** a press-and-hold steering bug was fixed after the survey: holding a finger still didn't steer, because the hold timer only updated when the finger moved (landed 29 Nov 2026, commit `ce3d4be`). The car controller is being rebuilt on the PROMETEO controller (ActionList section 2b), with steering tuned so large corrections settle instead of overshooting.
- **Build:** the hold-to-steer fix is in the current build; the controller rework is planned for the final build.

### 2. Zombies on the car are the hook
- **Insight:** the feature players remember is the zombies leaping on and clinging to the car, followed by the truck itself.
- **Evidence:** 3 of 5 "keep" comments name the zombies on the car, and 2 of 5 name the truck. 4 of 5 agreed they wanted one more go.
- **Change:** protect both from cuts and make them the centre of the store screenshots and the showcase demo.
- **Build:** no code change needed; a priority for the presentation.

### 3. Players want a clearer or alternative control scheme
- **Insight:** some players would rather steer with an on-screen control than hold on either half of the screen.
- **Evidence:** 1 of 5 asked for a joystick; 1 of 5 said the controls "aren't immediately obvious".
- **Change:** to be decided: either an on-screen left/right hint at the start of a run, or an optional joystick or steering slider in settings.
- **Build:** not landed yet.

### Further candidates (towards 5–8 by Week 12)
- **Sideloading on Samsung phones:** 1 of 5 needed help installing because Samsung's Auto Blocker blocks sideloaded APKs. Add a one-line install note (turn Auto Blocker off temporarily) to the README and the tester instructions.
- **Performance is fine on the testers' phones but not on the target phone:** heat was rated great by all 5 and smoothness great or fine by 4. But all testers used recent mid-range or flagship phones, while the A13 is GPU-bound at about 25–27 ms per frame (see [`docs/CA3/perf/`](../CA3/perf/)). Performance work should target the low tier.

## Bias note
- **Small sample:** 5 responses, below the target of 10.
- **Same group:** three of the five responses were submitted within ten minutes of each other on 16 Nov, so they most likely came from the same session of course peers, who are more familiar with games than a typical player.
- **High-end devices:** the respondents' phones are mostly recent Samsung flagships (S23, S24, S24 Ultra) and an Honor, on Android 14–17, so they aren't representative of the low-end target device.
