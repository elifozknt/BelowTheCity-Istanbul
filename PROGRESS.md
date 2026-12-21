# PROGRESS

## PART 11–12 — Teammate's changes · 20 December 2026
- **Driving:** free-look camera while driving (`VehicleCameraLook`), seated driver pose (`SeatedPose`), reworked drive-by shooting (`DriveBy`).
- **Difficulty** setting (`Difficulty`) and a combat HUD (`HudCombat`).
- **Guidance:** `DroneGuide`, `EnergyLineGuide`, `ObjectiveGuide`; road-based navigation for the sat-nav (`RoadNav`).
- **Chapter 1 warm-up:** optional objectives at the start (walk, run, drive calmly).
- **Teacher avatar** (MetaPerson Creator) with Mixamo Idle/Walking/Running; the setup now drops stale material remaps so the model is not pink.
- **Tests:** 120/120 (including `Part11Tests` and `Part12Tests`).

## PART 10.3–10.5 — Fixes · 18 December 2026
- **SUVs:** the sunroof gunman has a hitbox (4× damage to the SUV); SUV health 180; SUVs wait parked on the Galata street and engage by distance, shot or a 25 s timer instead of crowding the garage.
- **Galata siege:** no SUV in the siege; SUVs disengage when a fight is won; "KALAN SİLAHLI" (armed remaining) counter; dead enemies leave the map; unreachable stragglers are brought in (after 8 s if they are on a roof or have no path); markers for the last 3 enemies; spare pistol ammo.

## PART 10.2 — Action in chapter 2 · 18 December 2026
- **`SignalDrone`:** flies 7 m above street level along NavMesh paths; waits when you are far, flees when you are close (`ChaseSpeed`); fires bursts; falls when shot, and its core is picked up with E. The `MissionTarget "signal_drone"` marker is attached to the drone.
- **Mission 2 steps:** scan → bring down the drone (210 s timer) → take the core → Galata siege (5 enemies, SUV, 4 barrels) → source. `signal_2/3` were removed.
- **Tests:** 104/104.

## PART 10.1 — Bug fixes · 18 December 2026
- **`VehicleDamage`:** initialization is now lazy (`EnsureInit`). On SUVs that start hidden, `Repair`/`ApplyHit` threw an NRE; this is why the chase and the reinforcement wave in Chapter 1 never started.
- **`StoryEncounter`:** every reset is in a try/catch; the last 2 enemies `Hunt()` after 20 s; an enemy that falls out of the world is `ForceKill()`ed.
- **Hitting:** pistol spread 1.6° / 0.35°; aim assist; enemy body radius 0.45; `EnemyHealthBar`.
- **Civilians:** names follow the model's gender.

## PART 10 — Abilities, crates, map, readability · 17 December 2026
- **`PlayerAbilities`:** dodge (invulnerability window), focus (`SlowMotion.Hold`), grenade (`Grenade` → `Explosion`), adrenaline.
- **`PlayerHealth`:** armor (70% absorption) and invulnerability.
- **`PlayerWeapon`:** 2 weapon slots (pistol / rifle), ammo per slot, permanent damage bonus.
- **Crates:** `SupplyCrate` and gold crate; `CrateRewards` (weighted draw, rifle guaranteed in the second crate), `CrateRewardUI` (spinning reel). 11 + 2 crates placed in the city.
- **`MinimapBaker`:** the static scene is rasterized from above into a street-map PNG. `MinimapController` rotates this image with the camera; the camera only draws the icons (HDR off, alpha kept). North marker, target arrow at the edge, distance; automatic zoom-out in a vehicle.
- **`MissionHUD`:** high-contrast list, large text, dark panel. `HintFader` (F1).
- **Input:** Dodge, Focus, Grenade, Weapon1, Weapon2, NextWeapon actions.
- **Tests:** 103/103.

## PART 9.1 — Gunfight balance · 17 December 2026
- **Player:** 150 health; regeneration starts after 3.5 s, at 15 per second.
- **Enemies:**
  - Attack token system: at most 2 enemies fire at the same time (`NpcGun.RequestBurst`).
  - Less damage (pistol 6, rifle 5); accuracy ~25% lower.
- **Chapter 1:** 4 enemies in the ambush and 4 in the reinforcements; +2 first-aid boxes.
- **UI:** VURULDUN / AĞIR YARALANDIN on the death screen; the invalid `</alpha>` tag in MissionHUD was fixed.
- **Tests:** 96/96.

## PART 9 — Action in chapter 1 · 15 December 2026 · ✅ Code delivered / ⏳ to be verified by playing in Unity

### Added
- **Story:**
  - Two combat objectives added to Mission 1: `ObjectiveType.Defeat` (appended at the end, saves are not broken).
  - `StoryEncounter`: turns its content on while the story is at a given objective and starts it from scratch each time. Completes the objective when everyone is down.
  - Chapter 1 order: SUV chase → pier ambush → delivery → reinforcements.
- **Vehicles and weapons:**
  - `PursuerCar`: an SUV that follows on the NavMesh; a man with a rifle in the sunroof (`PursuerGunmanAim`). Takes damage from rams and bullets; explodes and comes to rest with physics.
  - Shooting from a vehicle: a `Shoot` action was added to the vehicle map. `PlayerWeapon` uses a ray that ignores the player and their vehicle.
- **Explosions and effects:**
  - `ExplosiveBarrel` (leak → fuse → explosion), `Explosion` (area damage, push, vehicle dents, chaining, fireball, light, shake).
  - `SlowMotion` (does not conflict with the pause menu), `DamageIndicatorHUD`, `NpcGun` (shared firing for enemies on foot and in vehicles).
- **Side job additions:** barrels (Galata, Pier) and an SUV escort (Runaway Van).

### Real tests
- Compilation 0 errors. NUnit **95/95**. API 1,268 symbols. Lint clean.


## PART 8 — Every vehicle, real people, side jobs, gunfights · 15 December 2026 · ✅ Code delivered / ⏳ to be verified by playing in Unity

### Added
- **Vehicles:**
  - 8 new drivable parked-car prefabs (6 sedan colors, 2 minibuses).
  - 11 parking spots on the hand-made map, up to 32 cars along the streets on the real map. Building overlap is checked.
  - `HeadlightsWhenDriven`: a parked car's headlights are on only while it is driven.
- **People:**
  - 8 Rocketbox civilians, 3 enemy models (URP materials, cutout hair cards).
  - Female animation controller `AC_PersonFemale`.
  - Civilians use the different models in turn; Kemal Usta = `Male_Adult_10`.
- **Combat (`Scripts/Combat`):**
  - `PlayerWeapon`: aim, fire, reload, headshot multiplier, damage falloff, camera shake, noise.
  - `ArmAim`: spine tilt, two-bone arm IK, two-handed grip. Works on Rocketbox Generic and on the Humanoid teacher model.
  - `EnemyBrain`: guard → alert → combat (keep distance, strafe, fire bursts, call friends) → death; reduced damage to a player in a vehicle.
  - Others: `Health`, `DamageZone`, `ShotEffects` (pooled tracer, muzzle flash, sparks), `Pickup` (ammo, first aid, package).
- **Side jobs (`Scripts/SideJobs`):**
  - `SideJob` data, `SideJobManager` (independent of the story; timer, failure, reset, reputation, taking over the GPS), `SideJobStarter`, `ChaseTarget` (the fleeing van).
  - `SideJobsBuilder` sets up the 6 jobs; on the real map every object moves with its location.
- **HUD:** `CombatHUD` (crosshair, hit marker, ammo, side-job panel and timer, reputation).
- **Input:** Fire / Aim / Reload actions (mouse + gamepad).
- **Audio:** 13 new effects (`tools/gen_audio.py --part8`).

### Real tests
- Compilation 0 errors. NUnit: **90/90** (10 new tests).
- Unity API: 1,256 symbols verified (16 known exceptions, same as PART 7).
- Lint clean.

### Known limits
- Not yet tested by playing in Unity.
- No ragdolls on enemies: a procedural fall instead.
- The tram and the ferry cannot be driven.


## PART 7 — Real Istanbul map (OpenStreetMap) · 15 December 2026 · ✅ Code delivered / ⏳ to be verified in Unity with real data

### Added
- **Data reading:** `OsmData` reads `.osm` / `.osm.gz` files line by line (XML). It joins multipolygon rings.
- **Terrain and sea:**
  - `RealMapWorld`: coast grid and sea fill (with leak protection).
  - Hills from the distance to the shore; flattening for the mission locations.
- **`RealMapBuilder`, which builds the scene:**
  - Unity Terrain (pavement, park grass, shore stone layers), sea, quay walls.
  - Real streets (width, surface, lanes), pedestrian areas.
  - Real building footprints (height and floors, PART 6 facades), shop windows, neon crowns and signs.
  - Drivable bridges (sloped ramps, railings, safety walls, piers); towers, LED cables and hangers on the Bosphorus bridge.
  - Mosques, trees, street lamps, tram tracks, a skyline at the map edge.
- **`RealMapScene`:**
  - The garage, Karaköy Pier, Galata and Taksim are moved to their real places and rotated.
  - All mission objects move with them.
  - The tram runs on the real T1 line, the ferry between Karaköy and Üsküdar; water rescue, an Üsküdar spawn point.
- **Menu:** Gerçek Harita (PART 7) → folder/settings, download from the browser, check + bird's-eye preview, build the scene, toggle.
- If the file is missing, the old map is built unchanged.

### Real tests
- Compilation 0 errors. NUnit: **80/80** (11 new map tests).
- Unity API: 1,228 symbols; all the new ones (Terrain, TerrainData, TerrainLayer, ImageConversion…) verified against the source.
- **End-to-end run with a synthetic Istanbul coastline** (Golden Horn, Bosphorus, Historic Peninsula, Asian shore, 7 × 5 km):
  - Sea 36%, a single fill, no leaks, 1 s.
  - Karaköy pier on the shore; Galata at ~40 m, Taksim at ~57 m; the Maiden's Tower in the sea.

### Known limits
- This environment has no access to OpenStreetMap, so **building with real data had not been tried yet**. On the first build, check `import_report.txt` and `map_preview.png`.
- The hills are estimated from the distance to the shore, not from real elevation data (roughly right).


## PART 6 — Teacher character, luxury vehicles, damage, Bosphorus bridge, realistic facades · 8 December 2026 · ✅ Code delivered / ⏳ to be verified in Unity

### Added
- **Luxury vehicles:**
  - A sedan, a VIP minibus and a 21" wheel modeled from scratch with `tools/gen_cars_blender.py`. Each has LOD0/LOD1.
  - Complex Lit clear-coat paint, chrome, LED headlight and brake strips, neon underglow, interior.
  - The taxi, the delivery vehicle and the new **Vehicle_Executive** (black sedan) use these models.
  - 11 parked cars are physics-driven and dent.
- **Damage** (`VehicleDamage`): mesh dents, sparks, broken headlights, smoke and power loss. New sounds: `car_crash_1-3`, `car_bump_1-2`, `glass_break`, `car_scrape`.
- **Flip recovery** (`VehicleFlipRecovery`): automatic after 2.5 s, or **R** / D-pad ↓. Center of mass lowered.
- **Bosphorus bridge:**
  - Drivable: road at 14 m height, 75 m towers, 290 m main span.
  - `BridgeLightShow` keeps changing the color of the LED cables.
  - Safety walls; `WaterRescue` puts a car or player that falls into the water back on the shore.
- **Üsküdar:** viewing terrace, mosque (4 minarets), streets, blocks, signs.
- **View:**
  - The Bosphorus was widened; an island tower and mosque silhouettes were added.
  - Thinner fog; the ferry passes under the bridge.
- **Facades:**
  - `tools/gen_facades.py`: 4 styles, aligned to the floor grid, windows lit at night.
  - Shop windows, bay windows, rooftop tanks, antennas and dishes.
  - Neon crowns and corner strips on modern towers, rooftop signs.
  - Windows go dark during the power cut too.
- **Teacher character pipeline:**
  - MetaPerson FBX → Humanoid; Mixamo clips are found by name.
  - `AC_Teacher` animator, automatic setup as the player and the driver.
  - Menus: **Part 6 → Create Teacher Folders / Check Teacher Files / Accessories**.

### Real tests
- Compilation: 4 assemblies, 0 errors. NUnit: **69/69** (14 new).
- 1,170 Unity API symbols verified against the Unity source, including the new APIs: LODGroup, Mesh.isReadable, ModelImporter, Complex Lit clear coat, HumanBodyBones.
- The vehicle FBXs were read with assimp: front is +Z, node transforms are identity matrices. They were read back into Blender and rendered.
- The bridge grade was tested every 0.5 m (at most 13%). The cable stays above the road everywhere. A layout render was made.

### Known limits
- The teacher's face can only be made from their photo. The user does this step in MetaPerson Creator (`Docs/SETUP_PART6.md`).
- Not tested by playing in Unity. Risky points:
  - FBX axis conversion (fix: *Bake Axis Conversion*);
  - Complex Lit (clear-coat paint) is a standard URP shader; it is drawn with a forward pass even on the Deferred path.


## PART 5 — Realistic courier, chapters, directions, final escape · 8 December 2026 · ✅ Code delivered / ⏳ to be verified in Unity

### Added
- **Main character:**
  - Microsoft Rocketbox `Male_Adult_04` (MIT), recolored to match the concept image.
  - A red lanyard, badge and sunglasses were added.
  - 10 Rocketbox animations, `AC_Courier` (speed blend, airborne, driving, phone, cheer).
  - `RootBonePin`: stops the forward drift in the animations.
- **Visible driver:** transparent glass, seat, steering wheel; seated pose in the vehicle.
- **5 chapters:**
  - `ChapterDatabase`, **BÖLÜMLER** (Chapters) in the main menu, unlocked as you finish them (`ChapterTracker`).
  - Every chapter starts with its own world state (`ChapterLogic`).
  - Cinematic chapter card.
- **Step-by-step mission list** and **sat-nav-style directions** ("turn RIGHT in 120 m").
- **Timed objectives:**
  - Chapter 1: 5 min delivery.
  - Chapter 5: 150 s escape (`EscapeSequence`: alarm lights, siren, shaking).
  - If time runs out, the Game Over screen shows the cause.
- **Tests:** 43 → 55 (chapter rules, timer, directions, mission list, root pin).

### Real tests
- Compilation: 4 assemblies, 0 errors. NUnit: **55/55**.
- **1,100 Unity API symbols** verified against the Unity source, including the new APIs: ModelImporter, AddRemap, clip settings.
- **Animation binding test:** Python computed and rendered how the Rocketbox clips apply to the model under Unity's Generic rules (bone name + local transform). Result: idle, walk, run and sitting are correct. Blender's own FBX importer gave a wrong pose; this does not affect Unity.
- The accessory positions were computed from the model's real dimensions: chest surface ~0.14 m, forehead ~0.11 m.

### Known limits
- The other NPCs (citizens, Sentinels, Mender) still have placeholder bodies. Rocketbox has 100+ characters; more can be added the same way if wanted.
- The vehicles still have box bodies.
- No dedicated jump animation; the run pose is slowed down in the air.
- Not tested by playing in Unity, and the standalone build could not be made in this environment.

---

## PART 4 — Polish, Audio, Performance, Build · 7 December 2026 · ✅ Code delivered / ⏳ waiting for verification and a build in Unity

### Real tests (done in this environment)
- **Compilation:** the whole project was compiled with Roslyn (C# 9) following the asmdef split. Scripts were compiled twice (like a player build and with `UNITY_EDITOR`); Editor and Tests were compiled too. All **0 errors**. Details: `tools/compilecheck/`.
- **Tests:** 43 EditMode tests were really run with NUnit: **43/43 passed** (35 from earlier parts + 8 new in PART 4).
- **API verification:** the **1,024 Unity API symbols** the code uses were compared with Unity's real C# sources (UnityCsReference 6000.3, Cinemachine 3.1.8, Input System 1.20, URP 6000.3, uGUI/TMP). The automatic tool could not find 15 symbols; all were found in the source by hand.
- **Unity lint:** no misspelled message signatures. 1 use with a fake-null risk (`Shader.Find ?? ...`) was fixed. The remaining 24 `?.` uses are on singletons that null their `Instance` field on shutdown; these are safe.
- **Performance lint:** no `GetComponent`/`Find`/LINQ/`new` in per-frame code. Only the F2 overlay built text; reduced to 4 times per second.
- **Mission graph:** each of the 18 objectives in the 5 missions has an object in the scene that triggers it and a GPS target.
- **Audio QA:** 43 clips checked: peak level, RMS, loop seam and clipping measured.

### Added
- **Audio (generated from scratch, CC0):**
  - 4 music loops: Galata Sunset (hicaz), Station Zero, Machine City, Wake the City.
  - 4 ambience loops: city, sea, metro, District Zero.
  - 35 effects: footsteps ×4, UI, phone, scanner, Sentinel alarms, energy line, core, fireworks, horn, engine loop, etc.
  - Code: `AudioLibrary` (ScriptableObject), a pooled 3D `Sfx` system, `GameAudioDirector` (events → sounds).
  - `SceneAudio`: the music follows the Dual World state. A tense theme plays during the blackout, and fireworks sound with the finale theme.
  - The 4 volume sliders work even without BTC_Mixer.
- **Feedback:**
  - Camera shake with Cinemachine Impulse: core, energy line, getting caught, hard landing, vehicle crash. Can be turned off in the settings.
  - Damage sound, UI hover/click sounds, vehicle crash feedback.
- **Graphics:**
  - 11 procedural, tileable texture sets: asphalt, cobblestone, tile, plaster, brick, cut stone, concrete, metal panel, DZ floor (glowing joints), rock, water normal map.
  - **Cube meshes with world-scale UVs:** textures do not stretch on walls and have the same density on every surface.
  - Animated water ripples.
- **Performance:**
  - Quality presets (Low/Medium/High: render scale, shadow distance and cascades, light limit, post-processing, LOD).
  - URP settings: SRP Batcher, HDR, 110 m shadows, 8 additional lights.
  - Point-light shadow budget and per-layer culling distances.
  - **F2** FPS/draw call counter; **F10** 30 s benchmark → CSV file.
- **Build:**
  - `Below The City → Build → Windows / macOS / Linux`.
  - `Validate Project`: scenes, Build Settings, URP, TMP, Resources, layers, missing scripts, camera and audio listener, NavMesh, shadow budget.
  - Command-line build (`-executeMethod ...BuildWindowsBatch`) and `build_report.txt`.
- **Settings menu:** two columns; graphics quality, camera shake and the FPS counter were added.

### Not done (honest status)
1. **The standalone build could not be made.** There is no Unity Editor in this environment, and access to Unity's download servers is blocked. The build is made on the user's computer with one menu command (`Docs/BUILD.md`).
2. Playtesting in Unity and the Profiler measurement are pending (list in `Docs/TEST_REPORT.md`).
3. The characters are still capsules/boxes. Mixamo animations need a user account (`Docs/STUDENT_GUIDE_PART1.md` §4). This puts rubric 7a at the "Good" boundary.
4. Music and effects are procedural synthesis. They can be replaced with CC0 recordings one by one through `AudioLibrary` if wanted.

---

## PART 3 — District Zero & Finale · 7 December 2026 · ✅ Code delivered / ⏳ waiting for verification in Unity

### Added
- **New scene `BTC_DistrictZero`:** 4 islands and an upper level above a chasm.
  - Areas: arrival hall (from the cistern), central plaza and the energy core, west island (drawbridge), east island (machine block + 2 Sentinels), north upper level (elevator).
  - Visuals: a skyline of 70 towers, turquoise/gold light, fog, `VP_DistrictZero` post-processing.
- **Mender (3rd NPC type):** an ally robot with a 5-state FSM: Idle, Follow, NavigateToFault, Repair, Recharge.
  - It has a battery; when the battery is low it goes to the charging station.
  - It finds a fault near the player with `EnergyNode.FaultRegistry`.
  - E: wake it, then wait/follow.
- **Sentinel power system:** an Offline state (8 states in total) and `SentinelPowerLink`. The core guards switch on once 2 lines are repaired.
- **Dual World Energy System (complete):** 3 nodes, 3 different ways to repair them:
  - physics: carry or throw the cell → socket
  - AI: the Mender repairs it
  - console
- **Surface reactions** (`WorldCondition` + `WorldConditionActivator`):
  - Blackout after the delivery: lamps, neon and the tram stop.
  - Everything lights up again when the power comes back.
  - Fireworks and festival lights when the core wakes up.
  - The citizens' lines change.
- **Physics and interaction:** `EnergyCell` (carry/throw/lock into a socket), `EnergySocket` (trigger), `Lever`, `FlagMover` (bridge, saved), `MovingPlatform` (kinematic Rigidbody, carries the player), `Spinner`.
- **Missions 4–5:** Machines Below (enter the area → wake the Mender → node_A/B/C in any order) and Wake the City (console → surface elevator).
  - Nodes repaired earlier are skipped automatically (`MissionLogic.IsAlreadySatisfied`).
- **Finale:** the `EnergyCore` sequence: barrier, the rings speed up, explosion VFX, the city lights come on in a wave with `CityLightWave`.
  - Then the return to the surface, fireworks and `CampaignEnding` → Victory screen.
- **VFX:** `VFXFactory`: sparks, explosion, fireworks (URP default particle material).
- **Connections:**
  - A sealed "DISTRICT ZERO" door at the end of the metro cistern (opens once Station Zero is found), a return point.
  - A `surface_return` spawn point in Istanbul (Galata).
- **Tests:** 25 → 35 EditMode tests.

### Known risks
1. **Not compiled in Unity.** The riskiest parts:
   - Setting struct sub-fields with `SerializedObject` (`condition.requiredFlag`).
   - Carrying the CharacterController on a kinematic platform.
   - Finding the URP default particle material.
2. The bridge and the elevator are not part of the NavMesh. The Mender does not come to the west island or the upper level; this is by design, because those nodes do not need it.
3. The robots still have placeholder bodies. Sounds are added in PART 4.

### Next step: PART 4
Audio (music + 3D), rigged models, camera shake, light baking, Profiler, standalone build, video plan, final documents.

---

## PART 2 — Living City · 7 December 2026 · ✅ Code delivered / ⏳ waiting for verification in Unity

### Added
- **NPC AI:** a shared `StateMachine`, `NPCMotor` (NavMesh, stuck recovery, speed→animation), `NPCPerception` (vision cone + LOS + hearing).
  - **Civilian**, 6 states: Idle, Wander, Observe, React, Return, Interact. 16 citizens and the mission NPC Kemal Usta.
  - **Sentinel**, 7 states: Idle, Patrol, Investigate, Chase, Capture, Search, Return. Suspicion meter, team alert, state-colored vision light, ?/! icons.
- **Noise mechanic:** running/landing/metal floors, thrown box, horn, scanner → `NoiseSystem`. A noise meter on the HUD.
- **Mission system (ScriptableObject):** 3 missions, 11 objectives. The Last Delivery → Unknown Signal → Station Zero. Progress is written to the save.
- **Interaction:** talk/open/take with E, throw with Left click, signal scanner with Q, doors, hidden panel.
- **HUD:** mission panel, phone (Tab), notifications, health + noise, minimap + full-screen map (M), GPS route, on-screen marker, light pillar at the target, world-space prompts.
- **Metro (BTC_Metro):** a stealth level; platform, train, columns, metal grates, 3 Sentinels, hidden panel, cistern entrance for PART 3. Istanbul ⇄ Metro transition; the world state is kept.
- **Checkpoints (6) + losing:** getting caught or falling into the sea → Game Over → continue from the checkpoint.
- **Camera:** touchpad support; camera with the arrow keys, two-finger zoom, automatic follow from behind (can be turned on/off in Settings).
- **Visuals:** magenta + gold lighting for Galata, red bridge towers, pink window lights, a bluer sea.
- **Tests:** 15 → 25 EditMode tests.

### Known risks (check on the first compile)
1. **Not compiled in Unity.** The riskiest APIs: baking NavMeshSurface in the editor + saving the asset, turning off fog in the minimap with `RenderPipelineManager`, TMP world-space texts.
2. If the bake fails, `NavMeshBakeGuard` builds the NavMesh at game start and writes a warning to the Console.
3. NPCs and vehicles are still **placeholders** (capsules and boxes). The Animator "Speed" parameter is wired; it works once a rigged model is added.
4. The minimap needs the `MinimapIcon` and `MapHidden` layers; the setup adds them automatically (within the 32-layer limit).

### Next step: PART 3 — District Zero
The underground city scene, the Mender (3rd NPC type, 5 states), energy nodes and Dual World effects (lights coming on at the surface, the tram running), moving platforms and bridges, physics puzzles, Missions 4–5, the Victory finale.

---

## PART 1 — Foundation & Istanbul · ✅ (the setup ran in Unity: user screenshots)
Architecture, Bootstrap services, input, camera, player and vehicle (full code), menus, save system, Istanbul greybox, editor automation, 15 tests.
