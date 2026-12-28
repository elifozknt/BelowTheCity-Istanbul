# Below The City: İstanbul
*Every city has another city beneath it.*


**Developers:** Elif Özkanat, Gülsüm Ceylan

![Scenes from the game: Istanbul, race car, dragon flight, metro robots, District Zero, victory screen, driving, gunmen, blackout](Docs/images/SCREENSHOTS.jpg)

Full report: [PDF](Docs/BelowTheCity_Final_Report.pdf) · [Word](Docs/BelowTheCity_Final_Report.docx)

Final project for CSE 4213 Game Programming. Track: **3D**. Engine: Unity **6.3 LTS**. Packages: URP, Input System, Cinemachine 3, AI Navigation.

A delivery courier in Istanbul follows a mysterious signal. It leads to a metro station that is on no map, and from there to District Zero, a high-tech city beneath Istanbul. **Dual World Energy System:** energy lines repaired underground change the Istanbul on the surface.
- After the delivery, the city goes dark.
- Repairing the energy lines brings the lights back.
- When the core wakes up, fireworks go off over the Bosphorus.

## Status: PART 20
The game can be played from start to finish: 5 missions, 4 NPC types, 4 scenes, win and lose conditions. Audio, VFX, quality settings and build tools are included.
- The code was compiled outside Unity with the real C# compiler. **161/161 tests pass.** The Unity API symbols the code uses were checked against the Unity source (`Docs/TEST_REPORT.md`).
- The build is made with one menu command: `Docs/BUILD.md`.
- **PART 20: the dragon is part of the story**
  - Chapter 3 starts with two new steps: "wake the stone dragon" (three generators) and "ride it". The text, the marker and the GPS lead to the next battery, generator, valve and then to the dragon (`DragonGuide.cs`).
  - Both steps are optional: walking into the metro skips them. The win condition is unchanged.
  - The flight keys stay in one small row at the top of the screen while the player rides the dragon.
- **PART 19: frame rate and dragon camera**
  - The rider can be seen on the dragon: closer camera, two warm lights, no camera stuck in the plinth.
  - Frame rate checked with the Unity Profiler (`Docs/TEST_REPORT.md`, `Docs/PROFILER_CHAPTER1.jpg`): prepared pipeline states, no more garbage in the power-cut wave, F2 panel without a stall.
  - The phone booths ring twice when the player comes near, then only their light calls him.
  - `DragonMusic.cs` plays the player's own `Muzik/ejderha.mp3` (folder next to the .exe) during the flight, if there is one. The song is not in this repository; the folder that is handed in holds one (`Docs/ASSET_CREDITS.md`).
- **PART 18: demo video, filmed in the .exe** (`Scripts/Film/`, `Editor/FilmBuild.cs`)
  - `Below The City → Film` builds the same game with a small film tool, which presses the keys and records every scene. The submitted build does not contain it.
  - Fixed: a Sentinel no longer stands still after its first grab, the speedometer is gone after restarting while driving, Turkish capital letters.
- **PART 17: race car, scarf and flight tune** (`Editor/RaceCarBuilder.cs`, `Scripts/Story/DragonMusic.cs`)
  - The courier drives an open-wheel race car instead of the van. Own model without any team or sponsor; the mission, the WheelColliders and the driving code are the same, with its own settings asset and engine sound.
  - The teacher avatar wears a yellow and red striped scarf (own model, no club emblem). Clothes and hair are unchanged.
  - An original tune plays while the dragon flies; on the ground the music of the scene comes back.
- **PART 16: "Kerem nerede?" - darkness, phones and a dragon** (`Scripts/Story/`, placed by `Editor/StoryBuilder.cs`)
  - **A real power cut** (`CityBlackout.cs`, `WorldConditionActivator.cs`): after the delivery the sky turns to moonlight and the lamps, windows and signs go out in a wave. A torch (N) switches itself on.
  - **Ringing phone booths** (`PhoneBooth.cs`): Kerem calls, the talk is shown as subtitles.
  - **Three backup generators** (`BackupGenerator.cs`): carry a battery, follow a running light over the roofs, reach a valve in time. Each one lights its own district again.
  - **Hidden writing** (`HiddenWriting.cs`): Kerem's hints show only in the light of the torch.
  - **The dragon of Taksim** (`DragonMount.cs`): a stone statue that wakes up when all three generators run. It can be ridden and flown over the whole map. Optional quest "Işığın Halkaları": ten rings of light (`DragonQuest.cs`).
  - **Last scene** (`StoryFinale.cs`): Kerem at the Galata tower, the dragon circling above. The win condition is unchanged.
  - Modelled tram; real palms and the flying dragon behind the main menu.
- **PART 15: more freedom and a mystery case**
  - New moves (`ExplorerMoves.cs`): double jump, glide (hold Space in the air), grappling hook (Z), ground slam (X in the air), echo vision (H).
  - The case **"Kerem'in Son Gecesi"** (`CaseFile.cs`): find five echoes of the past, then accuse one of three suspects. The right answer gives reputation, equipment and a longer hook.
- **PART 14: a more modern Istanbul**
  - Contemporary facades with 3D balconies and lobbies, lit shop windows, remodelled cars, palms, trees and bus stops.
  - Talking street vendors, fishermen and tea guests. The vendors' clues solve the four-stone riddle in the metro cistern (`SymbolPuzzle.cs`). A ghost tram runs during the blackout.
- **PART 13: "Kayıp Kurye"** (`LostCourier.cs`): six voice logs of a lost courier across the three playable scenes; own Blender props (simit cart, fruit stall, fishing sets, cats, seagulls).
- **PART 11–12** (teammate):
  - Free-look camera while driving, seated pose for the driver.
  - Difficulty setting.
  - Drive-by shooting rework and a combat HUD.
  - Guidance for the drone chase, the energy lines and every objective; road navigation for the sat-nav.
  - Optional warm-up objectives at the start of chapter 1 (walk, run, drive calmly).
  - Teacher avatar (MetaPerson Creator) with Mixamo idle/walk/run animations.
- **PART 10.1–10.5:** chapter 2 is now a drone chase + Galata Tower siege (the scanning round was removed). Fixes for chapter 1 getting stuck; easier hits, aim assist and enemy health bars; markers for the last gunmen.
- **PART 10** (`Docs/SETUP_PART10.md`):
  - Abilities: dodge (C), focus / slow motion (V), grenade (G), weapon switch (1–5), adrenaline, armor.
  - **Supply crates:** opening animation with a spinning reward reel (common / rare / legendary).
  - **Readable minimap** rendered from the scene.
  - **Mission panel** with large text.
- **PART 9** (`Docs/SETUP_PART9.md`): **chapter 1 is now action-packed.**
  - SUV chase; you can shoot from the car.
  - Ambush at the pier and a wave of reinforcements.
  - Red barrels that explode in chains.
  - Slow motion, damage direction indicator.
- **PART 8** (`Docs/SETUP_PART8.md`):
  - **Every parked car can be driven.**
  - **8 real human models** (Rocketbox, MIT) instead of capsule figures, with separate female and male animations.
  - **6 side jobs**: Galata Raid, Pier Defense, Runaway Van chase, Bosphorus Race, Lost Cargo, Taxi Master. Every job earns reputation (★).
  - **Gunfights**: aim (right click), fire (left click), reload (R). Headshots; enemies that take cover and fire in bursts (security guards, mercenaries).
- **PART 7** (`Docs/SETUP_PART7.md`): optional importer that can build the city from an OpenStreetMap file. **It is not used in the submitted game:** the playable Istanbul is our own hand-made map inspired by Karaköy, Galata and Taksim.
- **PART 6** (`Docs/SETUP_PART6.md`):
  - Original **luxury vehicles**: clear-coat paint, LED strips, neon underglow.
  - **Crash damage**: dents, sparks, broken headlights, smoke and crash sounds.
  - **A flipped car** rights itself, or press **R**.
  - **Drivable Bosphorus bridge**, with **Üsküdar** on the other side.
  - **Realistic building facades** with floor-aligned windows that light up at night; the neon look is kept.

## Setup
1. Open the project with Unity **6.3 LTS** (6000.3.x) from Unity Hub (**Add → Add project from disk**, choose the folder that contains `Assets`, `Packages` and `ProjectSettings`).
2. Optional: **Below The City → Run Full Setup (All Parts)** rebuilds every asset and scene from code, then **Below The City → Build → Validate Project**.
3. Open `Assets/_BelowTheCity/Scenes/BTC_MainMenu` → Play. Always start from the main menu.
4. Build: **Below The City → Build → Windows (64-bit)**.

Detailed steps: `Docs/SETUP_PART1.md` … `Docs/SETUP_PART10.md`

## Controls
| Action | Keyboard/Mouse | Gamepad |
|---|---|---|
| Move / camera | WASD / mouse, touchpad or arrow keys | Left / right stick |
| Camera zoom | Wheel / two-finger scroll | — |
| Run / jump | Shift / Space | Left stick press / A |
| Double jump / glide | Space again in the air / hold Space in the air | — |
| Grappling hook (up to 35 m; Space lets go) | Z | — |
| Ground slam | X in the air | — |
| Echo vision | H (on foot) | — |
| Torch | N | — |
| Enter–exit vehicle / dragon | F | Y |
| Fly the dragon: up / down | Space / C | — |
| Dragon: faster, slower / turn / sprint | W, S / A, D / Shift | — |
| Dragon: breath of light | E | — |
| Aim / fire / reload | Right click / Left click / R | LT / RT / B |
| Crouch (sneak) / dodge roll | X / C | — |
| Punch (no ammo, quiet) | B | — |
| Five guns: pistol / rifle / sniper / shotgun / SMG | 1 – 5; T opens the weapon menu; or Esc → SİLAH SEÇ | — |
| Focus (slow motion) / grenade | V / G | — |
| Sunglasses on / off | STİL panel → KARAKTER | — |
| Weapon shop (pay with reputation) | K, or the left side of the pause screen | — |
| Look: sunset / day / night / neon / fog | L, or the STİL panel on the main menu and pause screen | — |
| Gun finish: black / chrome / gold / camo / neon | STİL panel | — |
| Shoot from vehicle | Left click | RB |
| Dodge / Focus / Grenade | C / V / G | R3 / D-pad left / LB |
| Weapon 1-2 | 1 / 2 | D-pad right |
| Controls help | F1 | — |
| Throttle / brake–reverse / steering | W / S / A–D | RT / LT / left stick |
| Handbrake / horn | Space / H | B / left stick press |
| Right a flipped vehicle | R | D-pad ↓ |
| Interact, pick up–drop / throw | E / Left click | X / RT |
| Scanner / phone / map | Q / Tab / M | RB / D-pad ↑ / Select |
| Pause | Esc / P | Start |
| FPS counter / 30 s benchmark | F2 / F10 | — |
| NPC AI state labels | F3 | — |
| Developer: quick save / load (Editor only) | F5 / F9 | — |

## Rubric mapping
Full table and honest status: `Docs/RUBRIC_CHECKLIST.md`

| Criterion | Points | Main systems |
|---|---|---|
| NPC & AI | 25 | Civilian (6 states), Sentinel (9 states: vision cone + LOS + hearing + team alert), Mender (5 states, ally), armed enemies (`EnemyBrain`, 4 states), NavMesh, stuck recovery |
| Player & camera | 15 | `PlayerController` (CharacterController), Input System (keyboard, mouse, touchpad, gamepad), Cinemachine ThirdPersonFollow + Deoccluder |
| Core loop | 10 | `GameManager` + `GameStateMachine`, 5 chapters (unlocking), timed objectives, checkpoints, Game Over (with cause) / Victory, menus |
| Level design | 10 | Hand-made Istanbul inspired by the real districts: Karaköy, Galata, Taksim, garage, metro, cistern, District Zero (4 islands + upper level); procedural PBR textures |
| Physics | 8 | WheelCollider vehicles, throwable energy cell and socket, lever/bridge, moving platform, explosive barrels, pickups, supply crates, triggers, raycasts |
| UI | 7 | Event-driven HUD, step list, directions, countdown, chapter card, minimap + GPS, phone, world-space prompts and enemy health bars, ?/! icons, settings |
| Animation/VFX | 8 | Rocketbox courier: speed blend tree, airborne, driving, phone, cheer; sparks, explosions, fireworks, light wave, camera shake, damage flash, post-processing |
| Audio | 5 | 4 music + 4 ambience loops (by Dual World state), 50+ effects, 3D sources, 4-channel volume settings |
| Code | 7 | Small components, ScriptableObject data and event channels, interfaces, asmdefs, 161 unit tests |
| Build | 5 | `BuildTools` (validation + build + report), quality presets, F2/F10 measurement, SRP Batcher, shadow budget |

## Documents
- Setup: `Docs/SETUP_PART1.md` … `Docs/SETUP_PART10.md`
- Build and tests: `Docs/BUILD.md` · `Docs/TEST_REPORT.md` · `Docs/RUBRIC_CHECKLIST.md`
- Design: `Docs/ARCHITECTURE.md` · `Docs/GDD.md`
- Setting up on another PC + finishing the submission (Turkish): `Docs/ARKADAS_KURULUM.md`
- Submission: `Docs/VIDEO_PLAN.md` · `Docs/DEMO_QA.md` · `Docs/ASSET_CREDITS.md` · `Docs/STUDENT_GUIDE_PART1.md` · `PROGRESS.md`
- Tools: `tools/gen_textures.py`, `tools/gen_audio.py`, `tools/gen_inputactions.py`, `tools/compilecheck/`

## Rules, state machines, who made what
Main character movement, game rules, weapons (one-shot sniper, three-shot pistol), every state machine and the contribution list: `Docs/OYUN_KURALLARI_VE_DURUMLAR.md` (Turkish).

## Copyright
Copyright © 2026 Elif Özkanat and Gülsüm Ceylan. All rights reserved. Terms and the work of other people: `LICENSE.md`.

## Credits
- Characters and their animations: Microsoft Rocketbox Avatar Library (MIT, © 2020 Microsoft).
- Teacher avatar: made with MetaPerson Creator (Avatar SDK), with the teacher's consent. Teacher animations: Adobe Mixamo.
- Map: hand-made, no map data is included. If the optional PART 7 importer is used: © OpenStreetMap contributors (ODbL 1.0).
- Font: LiberationSans (SIL OFL).
- Song during the dragon flight: "Gamsız Hayat", Candan Erçetin. All rights belong to their owners. It is not in this repository, only in the submitted build folder (`Muzik/`) and in the video.
- Trailer music in the video: own piece, played with FluidSynth and the Fluid (R3) GM sound set (MIT).
- Unity packages (URP, Input System, Cinemachine, AI Navigation, TextMesh Pro): Unity Companion License.
- Buildings, cars, props, textures, the other music and the sound effects were made in this project, most of them with the scripts in `tools/` (Python and Blender).
- No ready-made game template or kit was used. Details: `Docs/ASSET_CREDITS.md`.
