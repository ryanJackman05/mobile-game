14-09-2026

I had struggled with getting Unity 6 to install
I was stuck trying to get the build to run on my phone, and had to enable ARMv7 build support.
The game eventually succesfully installed and can now run on its own on my phone.

Selected Idea:
# 2 - Endless Runner
### Core Verb (?) - Drive

## Including:
- Procedural Biomes
- chunk generator 
- difficulty curves
- pooling. 

### Vertical-slice by W6: 1 biome, 10+ chunks, mission system, Android device build.

The main cut list of this project will be (in increasing order of importance):
- difficulty curves

16-09-2026

 CPU main thread ms: 6ms
 SetPass calls: 0 (?)
 GC allocated in frame: 4, 36B

21-09-2026
Checklist
| Test | Expected | |
|------|----------|-|
| Press Home, wait 10 s, return | Paused, panel visible, audio silent, progress saved | |
| Pull the notification shade down and up | Paused | |
| Neighbour calls you, you hang up | Paused, game resumes only on Resume | |
| Screen off with the power button, back on | Paused | |
| Force stop from Settings, relaunch | Progress restored from the save | |

25-09-26

did a little bit more. getting the car moving and trying to test on mobile was taking too long, so once I knew the touch detection was working as expected, I attached a KeyboardInput script and a PLayerInput Component to allow testing the game on my PC with rudimentary controls. This will speed up development a lot. Haptics are ready to be wired in later once things are added.

commented out main game loop methods, may need further additions but looks good for now

28-05

created car test model

created ramp, rudimentary jumps work

game props will use new MoveWithWorld component to "scroll" to emulate the car driving.

29-09

introduced & implemented basic object Pool

improved the car handling, this is likely how it wil stay for the final project

added terrain

30-09
 worst-frame main-thread ms = 38ms
 the tallest marker name = PostLateUpdate.FinishFramerendering
 top three hierarchy entries = PostLateUpdate.FinishFramerendering, PhysicsFixedUpdate, PresentAfterDraw
  GC.Collect no

03-10 
worked a lot today on the CA1 spec requirements.
I used a privacy policy generator website to make a Privacy Policy and Data Safety statemet for the game. I was dissatisfied with the unclear wording, so changed it to a ChatGPT-generated version.

04-10
actually continued the labs today. Did not realise the labs contained so much work on the CA1 files.

For the Part D: RenderScaleProbe test, here are the values
Before Toggle
Main Thread CPU time: between 17 - 33 ms
Gfx.WaitForPresentOnGfxThread: wild jumping between 8 - 25 ms

After toggle
Main Thread CPU time: early hovered around 16.7, before spikes started appearing again, less frequently than before.
Gfx.WaitForPresentOnGfxThread: average of 8-10 ms

Conclusion: more consistent time ms and less spikes on both CPU and GPU at low res, but minimum frame time did not drop very far. First conclusion is GPU-bound, but it may also point to not enough happening in game as of this version (no textures, simple models, etc)

REST (no menu yet)
2026/10/04 18:02:38.984 25221 25241 Info Unity [Baseline] avg 18.85 ms  p99 33.69 ms
GAMEPLAY (no high intensity case for this build, as the SpawnMany button is hidden)
2026/10/04 18:04:19.375 25221 25241 Info Unity [Baseline] avg 18.93 ms  p99 33.63 ms

5-10
Optimisations noted to focus on for Lab 5A:
- One manager ticks a List<ITickable>; hundreds of Update methods cost call overhead​
- Disable components that have nothing to do this frame​
- Never GetComponent, Find or Camera.main in a loop; cache in Awake​
- Use FixedUpdate only for physics; keep it light​

- Awaitable: Implement basic timers for reference, so they can be used instead of Coroutines if needed later.
    (Ask Pino if suitable for project)

- Ensure that Prewarm to the worst wave in Awake, behind the loading screen​
- add comment: Reset state on SPAWN: health, velocity, trails, timers​
- Cap the pool and log if you exceed it (compare to lab implementation)

Potential issues/checks:
  - Stale references: a released enemy is still targeted by another script​
  - Particle systems and trail renderers need Clear() on release​ (unlikely for this project)
  - A Rigidbody keeps its velocity; be sure to zero it on spawn​

***No coroutines in project***

1-11
Finally returned to working on game by continuing lab 5

3-11
added models for lab 5A and credited sources

Finished Lab 5A:

No coroutines found, as I had already implemented the Pool and spawn intervals with a rudimentary timer.

GC Alloc per-spawn: 2.3KB -> 0B

Surprising was that Debug.Log calls created such large memory allocation. Maybe using just a print() call would be smaller.

4-11
Finished Lab 5B
Need to revist part C & E

5-11
Finished Lab 6A

Skipped the last step to make up for lost time. I've decided that gameplay balancing and pacing can be handled at a later date.

I have added the Part E instructions to the Gamemanager as a TODO

9-11

2026/11/09 00:02:31.279 3417 3477 Info Unity [telemetry] 2.47 51e6c34c session_start app_version=0.3.1 device_model=samsung SM-A137F android=Android OS 14 / API-34 (UP1A.231005.007/A137FXXSCEZB1)

[telemetry] 1.77 7fe1094d level_start level_id=Game attempt=2 coins=0
UnityEngine.Debug:Log (object)
Telemetry:Log (string,System.ValueTuple`2<string, object>[]) (at Assets/Scripts/Telemetry/Telemetry.cs:18)
GameManager:NewGame () (at Assets/Scripts/GameManager.cs:96)
GameManager:Awake () (at Assets/Scripts/GameManager.cs:47)

[telemetry] 8.93 2a82a623 level_gameOver level_id=Game time_s=5.899941 coins_earned=0 score=60.0206277668476
UnityEngine.Debug:Log (object)
Telemetry:Log (string,System.ValueTuple`2<string, object>[]) (at Assets/Scripts/Telemetry/Telemetry.cs:18)
GameManager:GameOver () (at Assets/Scripts/GameManager.cs:127)
PlayerCarController:Crash (bool) (at Assets/Scripts/Player/PlayerCarController.cs:88)
UnityEngine.Component:SendMessageUpwards (string,object)
CrashDetector:OnTriggerEnter (UnityEngine.Collider) (at Assets/Scripts/Player/CrashDetector.cs:27)


[telemetry] 51.60 af133ca9 upgrade_purchased upgrade_id=speed level=4 cost=337 coins_left=388
UnityEngine.Debug:Log (object)
Telemetry:Log (string,System.ValueTuple`2<string, object>[]) (at Assets/Scripts/Telemetry/Telemetry.cs:18)
Wallet:TryUpgrade () (at Assets/Scripts/Economy/Wallet.cs:22)
UI_WalletHUD:Upgrade () (at Assets/Scripts/UI/UI_WalletHUD.cs:20)
UnityEngine.EventSystems.EventSystem:Update () (at ./Library/PackageCache/com.unity.ugui@23caec89ae27/Runtime/UGUI/EventSystem/EventSystem.cs:527)

11-11
Lab 6B Part D: Save and resume proof:
1. Background and resume - Success
2. Force-stop and relaunch - Success
3. Low-memory kill while backgrounded - Success
4. Log pull - Success

***Reflection due on Due Sun 1 Nov 2026, 23:59 (missed)***

12-11
LAb 7A Part D:
Perfmode flip working
```
2026/11/12 13:36:22.747 5232 5267 Info Unity perf_mode=Balanced, high=False
2026/11/12 13:39:21.081 5232 5267 Info Unity perf_mode=HighFPS, high=True
```

Balanced:
```
2026/11/13 00:28:18.249 20738 20813 Info Unity [AP] bottleneck=Unknown
2026/11/13 00:28:19.907 20738 20813 Info Unity [AP] bottleneck=GPU
2026/11/13 00:28:25.619 20738 20813 Info Unity [AP] bottleneck=Unknown
2026/11/13 00:28:27.115 20738 20813 Info Unity [AP] bottleneck=GPU
2026/11/13 00:28:35.990 20738 20813 Info Unity [AP] bottleneck=Unknown
2026/11/13 00:28:39.657 20738 20813 Info Unity [AP] bottleneck=TargetFrameRate
```

[![Balanced Profile Summary](CA2/baseline/perf-modes/high-fps.png)](target-url)

HighFPS:
```
2026/11/13 00:30:20.307 20738 20813 Info Unity [AP] bottleneck=Unknown
2026/11/13 00:30:22.002 20738 20813 Info Unity [AP] bottleneck=TargetFrameRate
```

[![HighFPS Profile Summary](CA2/baseline/perf-modes/balanced.png)](target-url)

The lack of logs in HighFPS - when both modes had a similar playtime - is likely due to the 60FPS cap caused by my phone's 60Hz screen. The change is essentially just a resolution reduction
No thermal warnings were triggered during this test, but were confirmed to appear at an earlier time of day

13-11

Lab7B:

sustained budget for my phone: 60FPS is not feasable, and 30FPS will be a better target.

Review of requirements for CA2 (not including Labs)
TODO DONE (15-11) I will add a new graphics mode for best performance that caps at 30, at a slightly lower resolution
TODO DONE (15-11) Move Upgrade button to MainMenu, make it upgrade player's health OR damage resistance, link player health to fail condition, and make zombies damage the car
TODO SO Zombies - DONE (behaviour in, see 15-11; animations + tuning left)
TODO CUT (29-11) Fuel Meter; new player lose condition. If fuel is not collected often enough, player car Die()
TODO Fuel item and Repair kit item. (Repair kit DONE 15-11; fuel CUT 29-11)

14-11

TODO Skipping Lab 8B, part CDE, need to return later after more is added to base game
TODO Async Pack 3: Peer APK Distribution & Survey is now live. It runs to Sun 29 Nov 2026 and feeds the CA3 QA evidence pack:
TODO DONE (15-11) add haptic feedback to actions
TODO DONE (15-11) Move PlayerCarController force code (AddForceAtPosition) from Update() to FixedUpdate().

TODO Lab9A Part C needs to be revisted for future changes and for audio, materials, and UI. Was required for demo, now should be part of the CA2 entirely

15-11

Car prep for zombies. Drive and steer forces now run in FixedUpdate, using the Rigidbody's pose rather than the transform. 
Rigidbody interpolation is switched on (in Awake) so zombies attached to the window triggers (FL/FR/BL/BR) move smoothly with the car instead of stepping at the physics rate.

Zombies (first pass, code only). EnemyController is now a state machine: Waiting -> Chasing -> Leaping -> Attached -> Falling -> Down (or GaveUp if it passes the car with no free window).
- Chasing: runs out to the car's flank and forward with the car, on top of MoveWithWorld's scroll.
- Leaping: claims a free window trigger (FL/FR/BL/BR) on its side, max one zombie per window, then arcs onto it, re-aiming every frame so steering mid-leap doesn't make it miss. Its collider is off so it can't set off the Top crash trigger.
- Attached: parented to the window, drains car health, haptic pulse on landing. Holding a hard turn for ~0.6s throws it off.
- Supporting changes: MoveWithWorld now moves in world space (zombies rotate), Pool.spawn unparents objects, ResetCar refills health, zombie collider is a trigger.
- Still needed: run/jump/cling animations (Animator int parameter "State"), remove the placeholder capsule mesh, tune numbers in play.


Zombie scraping. While a zombie hangs on a window its trigger collider is switched back on. Because it's now a child of the car's Rigidbody it can't set off the car's own Top/Front triggers, but it does report obstacles it brushes past, which throws it off harder than shaking does (plus a haptic pulse). An obstacle is anything on the "Obstacle" layer; until that layer exists, it's any solid collider that has MoveWithWorld and isn't a zombie or the car. The car's ground-check raycast now ignores triggers.
TODO DONE (15-11) Set up layers: Player, Enemy, Obstacle, and the Enemy row in the physics collision matrix (see priorities.md).

Health, health bar and variable speed.
- Health is the fail condition (as before, health 0 -> Die -> GameOver). Low speed is a penalty only, not a fail state (decision recorded in priorities.md).
- Bug fixed: UpgradeHealth ran on every Wallet.Changed, including coins earned, and healed 40 each time, so running over a zombie also healed the car. It now only recalculates maxHealth; ResetCar fills health each round.
- PlayerCarController.HealthChanged event + UI_HealthBar (filled Image, colour gradient, optional "64/110" label).
- Speed: GameManager now has baseSpeed (the difficulty ramp) and currentSpeed (what the world scrolls at). ApplySpeedPenalty knocks a share off currentSpeed (never below 35% of base) and it recovers toward baseSpeed at 2/s. The ramp no longer runs during GameOver, which was making the world creep after the slowdown finished.
- Penalties: side scrapes on obstacles 20% (0.5s cooldown, ramps excluded by contact normal), SlowArea hazards 25% once per spawn, head-on zombie hits 15% (coins kept, plus a haptic pulse).
- Upgrade is now "Max health +10", telemetry upgrade_id "health". UI_WalletHUD fields are optional so the button can move to the main menu.
- Shared Obstacles.IsObstacle() used by zombie scraping and car scrapes.

Front hitbox split. The wide Front trigger was crashing on obstacles beside the car. 
CrashDetector now has Kills Enemies and Crashes options (both on by default), and no CrashDetector crashes on other triggers any more (slow areas used to end the run via Front). 
Setup: Front = wide, Crashes off (rams zombies only). New FrontCrash = slim, bonnet-width, Kills Enemies off (obstacle crashes only). Top = Ground Only. Watch: FrontCrash touching a ramp slope ends the run, so keep it above the slope's leading edge.

Rest of P1: game over cause and presentation, haptics.
- GameOver takes a DeathCause (Crashed, Flipped, OutOfBounds, Overrun). Front crash = Crashed, Top (Ground Only) = Flipped, Game Over zones = OutOfBounds, health 0 = Overrun. Logged as `cause` in level_gameOver.
- Bug fixed: coins_earned in telemetry was always 0 (roundCoinsEarned was never added to). Zombie coins now go through GameManager.EarnCoins.
- Results panel waits 1.2s (realtime) so the crash or stall is visible, then shows the cause and distance (optional labels on UI_ResultsMenu).
- Overrun death: the car no longer has its constraints released, so it stalls and coasts to a stop with zombies still on it instead of tumbling like a crash.
- Haptic pulse on crashes added; zombie hit, scrape and knock-off were already in. Pickups wait for the repair pickup.

Repair pickup.
- RepairPickup: trigger, scrolls with MoveWithWorld, heals 30 when the car drives through it (only while playing), haptic pulse, returns to the pool. A zombie hanging on the car can't collect it for you. Optional "visual" child spins and bobs.
- Placement follows the MDA's "hard-to-reach spots": obstacle prefabs can have PickupSpot children (empty child, green gizmo). When an obstacle spawns there's a 30% chance a pickup appears on one of its spots. Without chunks yet, there's also an occasional pickup in the open road every 200-350 units.
- GameManager: itemPool (4, uncapped) created only if repairPickupPrefab is assigned, reset in NewGame (closes the old itemPool TODO).

Repair pickup, reworked. Pooling pickups separately didn't work: with MoveWithWorld on a pickup parented to an obstacle it scrolled twice as fast, and a collected box stayed off when the obstacle came back from the pool.
- Pickups are now children of obstacle prefabs. ObstaclePickups on the obstacle root re-rolls them in OnEnable on every spawn (30% chance, max 1 shown by default), so collected boxes come back.
- RepairPickup no longer requires MoveWithWorld. PickupSpot and the GameManager pickup pool/free spawning are removed.
- Open-road pickups need no code: a "pickup only" obstacle prefab (empty root + MoveWithWorld + ObstaclePickups + a Repair Box child) in the obstacle list.

Audio system.
- AudioManager (Assets/Scripts/Audio) lives in the Boot scene and persists (DontDestroyOnLoad). Static calls: AudioManager.Play(Sfx.X), SetEngine(running, speed), SetSkid(0..1). All are no-ops if there's no AudioManager, so the Game scene still runs on its own.
- One-shots use a pre-made pool of 8 AudioSources (no allocation per sound), random clip and pitch jitter per sound, and a per-sound minimum interval so bursts (many zombies groaning) don't stack. UI clicks use 2 sources that ignore AudioListener.pause, so the pause menu still clicks.
- Loops: engine pitch follows world speed, tyre screech volume follows yaw rate, both fade out at game over. Music is picked per scene by name with a fade, using unscaled time (no coroutines).
- Music/SFX volume are PlayerPrefs settings like Haptics, with UI_VolumeSlider for a settings menu. UI_ButtonSound adds a click to any Button/Toggle without OnClick wiring.
- 15 sound calls hooked into zombies, car, slow areas, pickups, coins, upgrades and the results panel. Shopping list and import settings in docs/audio.md.

High score. Best distance is saved in PlayerPrefs (`highscore.distance`, HighScore.cs) at game over, and the results panel shows "Best 1234" or "New best!" through an optional Best Label on UI_ResultsMenu. Distance now only counts while playing, so the coast after a crash no longer adds to the score and the panel matches what was saved. level_gameOver logs `new_best`.

26-11

TODO Lab 10B skipped (A/B critique, revised assets, adaptive launcher icon, Pack 3 survey check). Return to it once the store assets exist.
TODO Lab 10A screenshots not taken yet. The game doesn't have enough assets in to look its best, and the shots won't take long once it's ready for display (StoreShot + DebugShotButton, 4 to 6 shots at 9:16 or 16:9, crop the Development Build watermark).

marking Tuesday 1st Dec as the "Asset Freeze". from this date on, there will be no new visuals (models, textures). This will leave enough time to tweak the game for performance, bugs, and to return to skipped lab steps.
29-11

CA3 planning. Compared the CA3 spec and the CA2 marking feedback with the project and wrote ActionList.md: a deadline-ordered checklist that links to KnownIssues.md. QA evidence pack issues are noted in KnownIssues and deferred until the survey is done. (Planning and the audit were done with Claude Code.)
- About / Build Info screen: BuildStamp now shows the game title and the build date. The date is written to Resources/build_date.txt by an editor pre-build script (Assets/Editor/BuildDateStamp.cs), so no build settings change.
- README AI disclosure rewritten: it said no AI was used for code, which no longer matched credits.md. It now lists ChatGPT (privacy statement template) and Claude Code (gameplay code, bug fixes, planning docs).
- Fuel meter CUT. Health stays the only fail condition.
- Asset cleanup: removed the three model .zip files from Assets, the old zombie1 model and its textures, two unused truck textures, and two leftover zombie models parked in the Game scene. One of those ran an Animator every frame while off-screen, which was wasted CPU in every performance capture so far.
- Playtest bug fixed: press and hold to steer only worked if the finger moved. TapSwipeInput timed the hold with Touch.time, which only updates when the touch sends an event, so a still finger never reached holdMinTime. It now uses InputState.currentTime. Also removed a Debug.Log that allocated garbage on every frame of a hold. Checked in Play mode with a simulated stationary touch (steers while held, stops on release).
- Found: pressing Play with the Game scene open (without Boot) disables GameManager, because NewGame() reads Wallet.wallet before it exists. Builds are fine because Boot loads first. Noted in KnownIssues.
- Planned a high-priority rework: replace the box and capsule-wheel car with the PROMETEO car controller, after the graphics pass and before tuning.

30-11

Graphics pass prep. Claude Code wrote docs/art.md, an asset shopping list in the same style as docs/audio.md: obstacle replacements (Must), desert dressing, and a new rural biome (grass, trees, hedges, guard rails, signs, a few buildings, overcast sky), with a mobile budget (props under 1-2k triangles, larger pieces under 5k, textures 512-1024, little alpha foliage, since the A13 is GPU-bound). I found, downloaded and imported most of the assets myself the same evening.
TODO (low priority) the privacy statement should explain the INTERNET permission, or better, the permission should be removed from the build.

01-12

Asset import pass (asset freeze day). Done with Claude Code: it installed glTFast, extracted the archives, made the URP materials, converted the built-in shaders and set the texture caps. I made the glTF prefabs, picked the tree pack and darkened its material, and cut the farmhouse.
- Several downloads didn't show up as models. Unity has no built-in glTF importer, so the barn, police sign and ramp (.glb/.gltf) needed the glTFast package. The jersey barrier and both rusty cars were still inside .zip/.rar archives. The desert pack's .blend files import empty without Blender, so they were removed in favour of the OBJ versions.
- Made URP materials for the props (Assets/Materials/Props) and set import scales (rusty cars, barrier). The barn rendered black because its glTF material was fully metallic with no metal map.
- 95 materials in the Asset Store packs (Polygon Trees, Urban American vehicles) used built-in-pipeline shaders and rendered magenta in URP. Converted them to URP Lit / Simple Lit.
- Capped 47 new textures for Android (512 for guardrail, tyres and barrier, 1024 for the rest). The guardrail came with three 4K maps for a 524-triangle rail.
- Trees: Polygon Trees looked good but was far too heavy for the A13 (15k-90k triangles per tree, still 4k-25k at the lowest LOD). Switched to the Free Trees pack (0.9-2k triangles, one shared material, darkened to a muted olive) and removed the leafy Polygon Trees trees (pack went from 47 MB to 16 MB). Kept its rocks, shrubs and dead trees.
- Cut the farmhouse (about 250 separate meshes, so about 250 draw calls) to save time. It can be replaced later.
- Removed the package sample scenes (PROMETEO and Urban American demos).
- Remaining asset work (prefabs, scales, skyboxes, fog, signs) is listed in ActionList 2a.

Obstacle rebuild (graphics pass, phase 1, implemented by Claude Code under my direction; I set up the kicker ramp and asked to keep the upturned car on the ramp & container). Every obstacle now keeps its art under a "Visual" child with no colliders, and collision is simple boxes on the Obstacle layer, so swapping art can't change how the game plays.
- wall: pair of jersey barriers. The collision box is 1.4 m tall even though the barrier is 0.8 m, so the front crash trigger can't pass over it.
- gap1: two angled rusty wrecks with the same ~2.9 m gap as before, and the repair box in the middle. Their transparent drop-shadow quads are switched off for now.
- ramp: the upturned-car ramp is replaced by the wooden kicker ramp, and the slope collider is fitted under it. The ramp & container keeps the upturned car (it's distinct from the front, and it looks great).
- New obstacles: the police "road closed" sign (narrow, like the old barrel wall) and two tyre stacks, built from just the stack mesh instead of the whole 8k-triangle tyre sheet.
- Checked in Play mode: all six spawn and sit on the road at the right height, and there are no new errors.

Sky and fog (graphics pass, phase 2, implemented by Claude Code; I tilted the camera and adjusted the skybox myself).
- Skyboxes from the Poly Haven HDRIs, moved to Textures/Sky, Android max 1024, panoramic skybox materials in Materials/Sky. The HDRIs are ground-level photos with real scenery below the horizon (a palace, a lake, a road), but the game only ever looks forward, so each sky is rotated to put its best part ahead: goegap at 240 degrees (open desert plain, distant mountains) and soliltude at 0 degrees (overcast, tree line) for the rural biome.
- Ambient light switched from Skybox to Gradient (trilight), with colours sampled from the sky. The scenes had never had lighting baked, so Skybox ambient was still using Unity's default sky. Gradient needs no bake and can be changed at runtime when the biome switches.
- Linear fog in the Game scene (start 30 m, end 110 m, sand-coloured haze) to fade objects in near the spawn distance (about 92 m from the camera).
- Fog is optional: FogSetting (PlayerPrefs "fog", on by default) switches it off on scene load, with a "Fog" toggle on the main menu above High FPS Mode.
- Found while testing: the gameplay camera is tilted down so far that the horizon is off screen, so the sky isn't visible during play. It only affects the ambient colours.

Roadside dressing (graphics pass, phase 3, implemented by Claude Code: BiomeDefinition, RoadsideSpawner and the prop prefabs).
- New BiomeDefinition asset (Data/Biomes/Desert and Rural): the biome's look (sky, fog, ambient colours, ground and road materials) plus "roadside bands", each a list of prefabs with a distance from the road edge, spacing, chance per side, scale range, and whether it lines up with the road.
- New RoadsideSpawner in the Game scene spawns the bands on both sides from pools, pre-fills the visible stretch at the start of every round, and has SetBiome() ready for the biome switch. Telephone poles moved out of GameManager into this system (the poles band).
- 21 roadside prop prefabs in Prefabs/Props/Shared, Desert and Rural, all wrapped the same way: MoveWithWorld on the root, model grounded and centred, colliders and LOD groups stripped. Polygon Trees shrubs and bare trees use a single low LOD mesh (2.3-3k triangles). Far props don't cast shadows.
- Desert: poles, scrub (cacti, dead trees, rocks), occasional wrecks/tyre piles/bones, far rocks and palms. Rural: poles, a continuous guardrail (10 m segments every 10 m), shrubs, trees, debris, a far tree line and an occasional barn. New grass ground material from ambientCG Grass004.
- About 23 props are active at once in the desert. Editor frame time was unchanged (~17-18 ms); still needs measuring on the A13.
- Bug on the way: the spawner's biome reference didn't save when it was set in the same step that created the asset, so the first desert test spawned nothing. Fixed by assigning it again in a separate step.

Desert re-dress (my call; I found the cactus pack and imported Kyle's Rock Pack, and Claude Code built the prefabs, updated the biome bands and removed the old assets). The first desert set looked toy-like next to the photo-textured road, sky and wrecks: the OpenGameArt low-poly desert pack (bright flat palette colours) plus Polygon Trees' flat-coloured rocks.
- Replaced with a realistic cactus pack (9 saguaro variants, 350-820 triangles, textures capped at 512) and Kyle's Rock Pack: sandstone boulder_5/rock_5 (bl and tl colourways) for the desert, and mossy boulder_2/rock_2 for the rural biome. Kyle's rocks are only 36-64 triangles each; their 2048 atlases are capped at 1024.
- Desert bands now: poles, cacti, small sandstone rocks, sparse bare trees, wrecks/tyres/fallen trunks, and large far boulders. The rural debris band uses mossy rocks, plus a new "field boulders" band.
- Removed the desert pack, the Polygon Trees rocks, and Kyle's unused snowy/arid/mossy-2 textures (Kyle's pack went from 64 MB to 15 MB). A dependency check caught that two new cactus prefabs reused old file names, so those weren't deleted.

Biome switch (graphics pass, phase 4, implemented by Claude Code; I chose the tunnel model).
- New BiomeManager in the Game scene. Every 1500 m it sends a tunnel hill down the road. The biome changes while the camera is inside the tunnel: sky, ground and road materials, and the roadside set swap there, and fog and ambient colours blend over about 1.2 s. Desert and rural loop, and every new round starts in the desert.
- The tunnel model (american_road_through_tunnel.glb, about 8.7k triangles, 12 parts): its road is a 6 m hump, but our road is flat, so the model is lowered until the tunnel floor sits at road level and its own road surfaces are hidden. It's scaled x0.038 so the ceiling (7.4 m) clears the camera (5.5 m). URP Lit copies of its materials, no shadows. 7 parts and about 6.2k triangles are visible.
- The cutting's banks run about 100 m either side of the tunnel, so roadside props are held off for that whole stretch (nothing clips into the banks). Obstacles and zombies are only held off for the tunnel itself, so the cutting still has gameplay. BiomeManager moves the tunnel itself rather than using MoveWithWorld, which would switch the 200 m object off while half of it was still in view.
- RoadsideSpawner now keeps one set of pools per biome, so switching back and forth reuses objects instead of creating new ones every time. ScrollWithWorld can swap its material without the texture jumping.
- Tested by forcing the switch and running at 30 m/s: 7 clean switches in about 10.5 km, no errors.

Tunnel polish and tidy-up.
- My own work: I spent some time modifying the tunnel. I added rock faces to hide the seams where the hill meets the flat ground, and re-enabled some tunnel objects that Claude (Claude Code) had disabled when it built the prefab. The result is a clean, satisfying transition between the biomes.
- I recoloured the bare tree material, which rendered white and ghostly after the shader conversion. Rock and tree density hasn't been tuned yet (each band's spacing and chance in the biome assets).
- Claude Code trimmed Kyle's Rock Pack at my request: it removed the flat plane and the tiny pebble models (rock_3, rock_6, rock_7), and the br/tr colourways of everything else. 26 models remain (bl and tl). rock_5 stays because the desert's small rocks use it.
- Note: Claude Code built the prop prefabs from fully unpacked copies of the pack prefabs, so they only depend on the pack's FBX meshes, materials and textures, not on the pack's own prefabs.

6-12

Icons added. underestimated just how much would be cut off, so the icon doesn't present very well on the home screen
Lab 11A: quality evaluation (traces and resume robustness). Write-ups and code changes done with Claude Code; I recorded the trace and the profiler captures and ran the resume tests on the phone.
- Perfetto trace (`docs/CA3/perf/pace.pftrace`, release build on the A13, heavy section): the Lab B frame-time sampler gave an average of 27.07 ms (~37 fps) and a p99 of 33.64 ms over the trace window, settling to about 25 ms average afterwards. An average between 16.7 and 33.3 ms with p99 right on 33.3 ms means frames alternate between 60 fps and 30 fps pacing instead of holding either: uneven pacing. Adaptive Performance had already reported ThrottlingImminent (thermal level 0.88) just before recording. A 30 fps cap would likely give steadier frames on this phone.
- AGI: the captures were taken but AGI crashed opening them on this device, so the Unity Profiler (attached to the Development Build) was used instead. Rendering module: 18 SetPass calls, 134.5k triangles, with batching done by the SRP Batcher. One camera. In a heavy 42.6 ms frame the main thread waited 15.8 ms in Gfx.WaitForPresentOnGfxThread, and the render thread was blocked 25.6 ms in GfxDeviceVK.Present, while URP's own CPU work was only 10.5 ms. Adaptive Performance agreed (GPU ~26-33 ms vs CPU ~21 ms). Bottleneck named: the GPU, roughly double the 16.7 ms budget. Fixes to try in Lab B: render scale, shadow casters, foliage and fog cost.
- ResumeGuard pattern: added Assets/Scripts/Lifecycle/ResumeGuard.cs (the lab's boss-timer test, used for the Home-button test and then removed from the scene). Applied the same shape to my own timers: the game-over slow-down in GameManager now cancels on LifecycleGuard.PausedChanged(true), saves player data (wallet and PlayerPrefs, since Back and the notification shade never reach OnApplicationPause), and restarts only if it hadn't finished, with its token linked to Application.exitCancellationToken. The results-panel delay now holds while paused instead of counting through it. Both stop and resume correctly.
- Resume matrix (`docs/CA3/qa/resume-tests.md`): Home, incoming call, notification shade, screen lock, rotation and process death all pass (6/6). "Saved data" means player data (coins, upgrade level, best distance, settings). Runs are not saved mid-play by design, so after process death the game restarts to the main menu with player data intact. Nothing broke, so there are no S1 or S2 entries for Lab B from this matrix.
