# TEST_REPORT

## PART 20 — 27 December 2026 (the dragon as mission steps of chapter 3)
| # | Test | Result |
|---|---|---|
| 1 | NUnit EditMode, run outside Unity with the API stubs | ✅ **161/161** |
| 2 | Film take 28 in the .exe, real keys, order Taksim → Galata → Karaköy (the player is moved between the places by the tool) | ✅ text and marker were right at each step: generator, valve, roof, battery, generator, dragon, take-off |
| 3 | Run from the Taksim generator to its valve | ✅ 7.8 s of the 16 s |
| 4 | Short way: new chapter 3, straight into the metro | ✅ both dragon steps are skipped, the next step is the service door |
| 5 | Validate Project | ✅ 0 errors, 0 warnings, 44 checks |
| 6 | Windows build to hand in (`Builds/Windows_Yeni`) | ✅ Succeeded, 0 errors, 0 warnings, 236.4 MB, 30 s (not played through) |
| 7 | Row with the flight keys, film take 7 in the .exe | ✅ visible during the whole flight, does not cover the ring line or the minimap |
| 8 | Own song in the .exe | ✅ found and loaded (185 s) |
| 9 | Own song in Play mode of the Editor | ✅ found and loaded from `Builds/Windows_Yeni/Muzik` (before this it was missing there and the other tune played) |

Not tested: climbing to the Galata roof and walking between the three districts in one go by a person.

## PART 19 — 27 December 2026 (frame rate, Profiler, dragon camera, new video)
| # | Test | Result |
|---|---|---|
| 1 | NUnit EditMode, run outside Unity with the API stubs | ✅ **153/153** |
| 2 | Rider visible on the dragon, seen in the .exe while mounting and flying | ✅ the flight camera is about 7 m behind him, two warm lights are on while he rides |
| 3 | Camera stuck inside the dragon's neck while it stands on its plinth | ✅ fixed: the flat plinth had a capsule collider, which is a ball of 3 m |
| 4 | Phone booth bell | changed: two calls of 3 s when the player is within 22 m, then silence; the lamp and the beam of light stay on (unit-tested, not listened to by a person yet) |
| 5 | Validate Project | ✅ 0 errors, 0 warnings, 44 checks |
| 6 | Windows build to hand in (`Builds/Windows_Yeni`) | ✅ Succeeded, 0 errors, 0 warnings, 236.4 MB, 38 s (not played through) |
| 7 | Own song in `Muzik/ejderha.mp3`, tested in the film build | ✅ starts at take-off, without the slow fade-in (compared with the recorded sound) |

**Unity Profiler** (development build of the game, 1920x1080, RTX 3050 6GB Laptop, about 600 frames each; recordings `Builds/Film/profile_chapterN.raw`, picture `Docs/PROFILER_CHAPTER1.jpg`):

| Scene | Average frame | 99 % of the frames under | Garbage per frame |
|---|---|---|---|
| Istanbul, chapter 1 | 11.37 → **9.99 ms** | 21.85 → **16.09 ms** | **1.3 KB** |
| Istanbul, chapter 3 | 13.35 → **11.12 ms** | 24.34 → **19.90 ms** | 74 → **1.6 KB** |
| District Zero | 8.01 → 9.10 ms | 16.21 → **14.82 ms** | **1.9 KB** |

(before → after the changes below. The largest part is waiting for the graphics card; no script of the game takes more than 0.3 ms.)

**Frame rate** (the game's own 30 s F10 measurement, .exe, 1920x1080, same laptop, 27 December):

| Scene | Average | 1 % low | Worst frame |
|---|---|---|---|
| Istanbul, chapter 1 (first scene after start) | 93.7 FPS | 34.3 FPS | 44.5 ms |
| Istanbul, chapter 3 (dark city) | 88.6 FPS | 33.5 FPS | 41.9 ms |
| District Zero | 108.7 FPS | 40.1 FPS | 34.8 ms |
| Istanbul, chapter 1 again | 96.9 FPS | 40.3 FPS | 31.1 ms |

What the Profiler led to:
- The 2.4 s stall of PART 18 was the F2/F10 panel itself: `OnGUI` loads the fonts of Windows on its first draw. The panel now uses the game's own font.
- `WorldConditionActivator` sorted a new list in every frame of the power-cut wave (74 KB of garbage per frame). It sorts once now.
- 219 pipeline states are prepared while the menu is open (`ShaderWarmup.cs`).
- The minimap is drawn every second frame, soft shadows are medium, ambient occlusion runs at half size.

**Not yet done:** the whole story from chapter 1 to 5 in one go by a person, the last five rings, the Metro frame rate, a gamepad.

## PART 18 — 26 December 2026 (demo video, played in the .exe)
All tests in this part ran in a **Windows standalone build**, not in the Editor. The film build (`Builds/Film_Oyun`) is the same game plus the film tool (`Scripts/Film`, compiled only with `BTC_FILM`); a virtual keyboard and mouse press the real keys. Between scenes the player is moved to the next place and mission steps are skipped, so this is **not** a full play-through.

| # | Test | Result |
|---|---|---|
| 1 | NUnit EditMode, run outside Unity with the API stubs | ✅ **145/145** |
| 2 | Windows build to hand in (`Builds/Windows_Yeni`) | ✅ Succeeded, 0 errors, 0 warnings, 236.3 MB, 36 s |
| 3 | Menu, settings, world look, New Game | ✅ |
| 4 | Walk, run, double jump, roll, crouch, stairs, camera with the back to a wall | ✅ the camera stays in front of the wall |
| 5 | Race car through the city (34 s), traffic and tram | ✅ |
| 6 | Civilians: Wander, Observe, Interact, React (gunshot), Return | ✅ |
| 7 | Gunfight, focus, grenade, pause and shop | ✅ |
| 8 | Power cut, phone, hidden writing, Karaköy generator | ✅ |
| 9 | Dragon: wakes up, mount, flight, first 5 of 10 rings | ✅ |
| 10 | Metro: door, box thrown, Sentinel Patrol → Investigate → Return; sight → Chase → Capture → Game Over → Restart | ✅ |
| 11 | District Zero: Mender, bridge lever, energy cell, repair under attack, Sentinels Stunned, lift | ✅ |
| 12 | Core, countdown, lift, last scene, Victory screen | ✅ |
| 13 | Exceptions in the game's own code in the log files | ✅ none (one exception came from the film tool itself, fixed) |

**Frame rate** (the game's own 30 s F10 measurement, .exe, 1920x1080, RTX 3050 6GB Laptop):

| Scene | Average | 1 % low | Worst frame |
|---|---|---|---|
| Istanbul, chapter 1 (first scene after start) | 89.2 FPS | 8.3 FPS | 2379.4 ms: one long stall, cause not found yet |
| Istanbul, chapter 3 (dark city) | 92.3 FPS | 33.8 FPS | 41.6 ms |
| District Zero | 116.0 FPS | 66.2 FPS | 20.8 ms |

Found and fixed: a Sentinel stood still for ever after its first grab if the player survived it (now it grabs again after 1.1 s); the speedometer stayed on screen after restarting while driving; Turkish capital letters ("ALTıNDA"); a kinematic body warning when an energy cell is delivered.

**Not yet done:** a Unity Profiler recording, the whole story from chapter 1 to 5 in one go by a person, the last five rings, the Metro frame rate, a gamepad.


## PART 17 — 26 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation in Unity 6000.3.31f1 | ✅ no compile errors |
| 2 | NUnit EditMode, run outside Unity with the API stubs | ✅ **141/141** |
| 3 | Unity: Build → Validate Project | ✅ 0 errors, 0 warnings, 44 checks passed |
| 4 | Windows build | ✅ Succeeded, 0 errors, 0 warnings, 236.3 MB, 53 s (`Builds/Windows_Yeni`, 26 Dec 2026 19:24). The finished .exe has not been played yet |
| 5 | Race car, Play mode in the Editor | ✅ get in, the mission step counts, drive, brake, stands still. About 1.5 s of throttle: 31 km/h with the final tyres (27 km/h took about 3 s before) |
| 6 | Scarf | ✅ visible while walking and while sitting in the car |
| 7 | Music (developer menu: Name the music) | ✅ `music_dragon` in the air, `music_istanbul` again after landing and getting off |

Found and fixed: the phone booth in the metro had no free place and was left out in PART 16; it now stands at the start of the platform (placed without a warning, not yet used by playing).

**Not yet tested by playing:** all of chapter 1 with the race car (chase, ambush, bridge, rolling over).


## PART 16 — 26 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation in Unity 6000.3.31f1 | ✅ no compile errors |
| 2 | NUnit EditMode, run outside Unity with the API stubs | ✅ **139/139** |
| 3 | Unity: Build → Validate Project | ✅ 0 errors, 0 warnings, 44 checks passed |
| 4 | Windows build | ✅ Succeeded, 0 errors, 0 warnings, 235.1 MB, 74 s (`Builds/Windows_Yeni`, 26 Dec 2026 18:35). The finished .exe has not been played yet |
| 5 | Play mode in the Editor, with the developer menu (Below The City → Dev) to jump to the places | ✅ power cut, torch, second phone call with subtitles, hidden writings, running light on the roofs; Karaköy generator with the battery, Galata generator on the roof, Taksim generator with the valve; districts light up one by one |
| 6 | Dragon, Play mode in the Editor | ✅ wakes up, mount, take off, fly, sprint, breath, first ring, landing on a roof, getting off |
| 7 | Last scene, started from the developer menu | ✅ light is back, Kerem speaks, the dragon circles the tower |
| 8 | Main menu | ✅ new palms, the dragon flies behind the menu |
| 9 | FPS counter in the Editor, "Orta" quality, laptop on battery, spot readings (not the 30 s benchmark) | dark city on foot 35–59 FPS, flying 33–69 FPS, main menu 90–111 FPS |

Found and fixed during this test: light strips and café windows stayed lit in the dark, the torch blinded near walls, the dragon's wing skin was visible from one side only, the weapon chip covered the speedometer, the first ring was hard to find.

**Not yet tested by playing:** all ten rings in one go, the first and third phone calls, the phone in the metro, the whole story from chapter 1 to 5 in one run, saving and loading during the power cut.


## PART 13–15 — 26 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation in Unity 6000.3.31f1 | ✅ no compile errors |
| 2 | NUnit EditMode, run outside Unity with the API stubs | ✅ **130/130** |
| 3 | Unity: Build → Validate Project (after the new content was placed) | ✅ 0 errors, 0 warnings, 44 checks passed |
| 4 | Play mode in the Editor, BTC_Istanbul | ✅ double jump, grappling hook (and its "35 m" message), echo vision, talking to Balıkçı Rıza and his clue |
| 5 | FPS counter in the Editor, "Orta" quality, spot readings (not the 30 s benchmark) | garage 106–121 FPS, waterfront 66–84 FPS, widest street views 46–64 FPS. Read before the last optimisation (people beyond about 70 m and palm leaf shadows left out) |

**Not yet tested by playing:** glide and ground slam as separate moves, the case "Kerem'in Son Gecesi" from start to finish, the cistern riddle, the ghost tram, the six voice logs, and the finished Windows build. The F10 benchmark still has to be measured.


## PART 11–12 (teammate's changes) — 20 December 2026
- The teammate's changes (72 C# files) were merged on top of PART 10.5. The compile-check stubs were extended for the new APIs they use (humanoid leg/shoulder bones, NavMesh area costs and carving, `NavMeshModifierVolume`, Cinemachine `ScreenComposerSettings`, model importer material remaps, skinned mesh bones/bind poses, `Texture2D.LoadImage`).
- Compilation 0 errors. NUnit **120/120** (including the teammate's `Part11Tests` and `Part12Tests`).
- Teacher model: stale material remaps from another computer made it render pink; the setup now drops them before building the URP materials.


## PART 10.1 — 18 December 2026
- Bug found by the player: NullReferenceException in the reinforcement wave; the game got stuck. The code was reviewed: `PursuerCar.ResetPursuer` → `VehicleDamage.Repair` was called before the object's `Awake` ran (`meshes == null`). Fixed; the `StoryEncounter` resets were also isolated from each other.
- Compilation 0 errors. NUnit **103/103**. **Not re-verified by playing in Unity.**


## PART 10 — 17 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation (4 compilations) | ✅ 0 errors |
| 2 | NUnit | ✅ **103/103**. 7 new tests: crate rarity bands and the rifle rule, every rarity has rewards, armor absorbs 70%, full dodge-curve distance, reward reel deceleration, minimap UV window, camera-relative rotation. The checklist test was updated for the new format |
| 3 | Map baker (MinimapBaker) | ✅ Run outside Unity with mono (synthetic scene): ground, road (including a road painted at the same height), building roof and sea classified correctly; name/material classification correct |
| 4 | Unity API | ✅ 1,313 symbols. The only new finding is `Mathf.Max(params float[])` (a real signature; the verifier does not count params). `enableWordWrapping` → fixed to `textWrappingMode` |
| 5 | New sounds | ✅ crate opening + reel ticking |

### Manual test
`Docs/SETUP_PART10.md` → 8 steps. **Not yet tested by playing in Unity.**


## PART 9 — 15 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation: Scripts ×2, Editor, Tests | ✅ 0 errors |
| 2 | NUnit EditMode | ✅ **95/95**. 5 new tests: explosion damage and falloff; which objective a story encounter is active in; Defeat objective matching and enum order; damage direction angle; SoundId order |
| 3 | Unity API verification | ✅ 1,268 symbols (AddExplosionForce, ParticleSystem modules, RaycastNonAlloc…). The remaining 16 items are known exceptions |
| 4 | New sounds | ✅ 2 explosions + slow-motion sound; peak ≤ 0.9 |
| 5 | Lint | ✅ no new findings |

### Manual test (PART 9)
`Docs/SETUP_PART9.md` → "Quick test" (9 steps). **Not yet tested by playing in Unity.**


## PART 8 — 15 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation: Scripts ×2, Editor, Tests | ✅ 0 errors |
| 2 | NUnit EditMode | ✅ **90/90**. 10 new tests: magazine math, enemy hit probability (distance, running, first bullet), damage falloff with distance, two-bone arm IK (bone lengths kept), perpendicular vector, health, side-job step matching (vehicle / taxi rule), route time, reputation stars, SoundId order |
| 3 | Unity API verification | ✅ 1,256 symbols verified. The remaining 16 items are the known cases from PART 7 (URP members behind `#if`, multidimensional array counting, the `EncodeToPNG` extension) |
| 4 | Animation binding | ✅ the female clips (f_*) drive the skeletons of the 4 female models (F05: 178 bones). The male clips drive the security guard. The IK bones were found in every model (`Bip01 R UpperArm/Forearm/Hand`, `Spine2`, `Head`) |
| 5 | New sounds | ✅ 13 effects generated; peak ≤ 0.9, no NaN |
| 6 | Lint | ✅ no new findings (two fake-null findings fixed; per-frame string building in the HUD removed) |

### Manual test (PART 8)
`Docs/SETUP_PART8.md` → "Quick test list" (10 steps). **Not yet tested by playing in Unity.**


## PART 7 — 15 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation: Scripts ×2, Editor, Tests | ✅ 0 errors |
| 2 | NUnit EditMode | ✅ **80/80**. 11 new tests: OSM reading, multipolygons, units, projection (Karaköy→Galata 460 m, →Taksim 1.83 km), coast fill without diagonal leaks, distance field, hills, polygon triangulation, road offsets, road styles, bridge profile |
| 3 | Unity API verification | ✅ 1,228 symbols. The Terrain APIs were compared with the Unity source by hand (the automatic tool miscounts multidimensional arrays) |
| 4 | End-to-end map analysis with a synthetic Istanbul coastline (mono, the editor code itself) | ✅ 3533×2499 grid in 1 s. Sea 36%, Karaköy on the shore, Galata 41 m, Taksim 57 m, Maiden's Tower in the sea, Üsküdar shore found |
| 5 | Lint | ✅ no new findings |

### Manual test (PART 7)
| # | Step | Expected | ☐ |
|---|---|---|---|
| 1 | 3 - Check the OSM file | Sea 25–45%; the Golden Horn, the Bosphorus and both shores correct in the preview | ☐ |
| 2 | 4 - Build the scene → Play | Real Tophane streets after leaving the garage; the Bosphorus below, Üsküdar across | ☐ |
| 3 | Drive to Karaköy Pier | The pier is on the shore, facing the sea; Kemal Usta is there | ☐ |
| 4 | Go up to Galata | Uphill; the tower on the square, the signals in place | ☐ |
| 5 | Go up to Taksim | The square and the metro entrance; going down into the metro works | ☐ |
| 6 | Cross the Galata Bridge | Drivable, the railings block, the tram passes | ☐ |
| 7 | Power cut (Chapter 2) | Lamps, neon, windows and shop windows go dark | ☐ |


## PART 6 — 8 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation (`tools/compilecheck/build.sh`): Scripts ×2, Editor, Tests | ✅ 0 errors |
| 2 | NUnit EditMode | ✅ **69/69**. 14 new tests: impact strength, health and power, dent (near/far, boundary, split vertices), crash sound choice, flipping, timer, manual righting, heading preservation, bridge ramp grade, cable height, LED show |
| 3 | Unity API verification | ✅ 1,157 of 1,170 symbols verified automatically. The remaining 13 are URP and Cinemachine APIs behind `#if`, verified by hand earlier |
| 4 | Lint and performance lint | ✅ no findings in the new files |
| 5 | Vehicle FBXs: vertices and nodes read with assimp | ✅ LED_Head z = +2.3 (front +Z), LED_Tail z = −2.4, identity node matrices, meter scale |
| 6 | Vehicle visual check: the FBXs were loaded back into Blender and rendered with Cycles (`Docs/images/cars_preview.jpg`) | ✅ |
| 7 | Facade textures: floor grid 3.2 m, tile 25.6 × 12.8 m; lit window ratio 6–9% (office 29%) | ✅ `Docs/images/facades_preview.jpg` |
| 8 | Bridge layout: Blender render with the same formulas as `BridgeGeometry` (`Docs/images/bridge_layout.jpg`) | ✅ the cables sit on the towers, the hangers reach the road, the ferry route passes through the main span |
| 9 | Crash sounds: duration, peak and RMS measured | ✅ peak 0.9, RMS −20…−22 dBFS (same level as the existing sounds) |

### Manual test (PART 6)
| # | Step | Expected | ☐ |
|---|---|---|---|
| 1 | Get in the black sedan on the Karaköy coast road | Luxury model, LED headlights, the driver visible through the glass | ☐ |
| 2 | Hit a parked car at 40 km/h | Crash sound, sparks, dents on both cars; the parked car is pushed | ☐ |
| 3 | Hit a wall hard head-on | The headlight on that side goes out, glass sound; smoke from the engine after a few crashes | ☐ |
| 4 | Flip the car off a ramp | "Araç devrildi! R…" (vehicle flipped) hint; the car is back on its wheels with R or after 2.5 s | ☐ |
| 5 | Drive east → ÜSKÜDAR sign → bridge | The ramp is easy to climb, the LED cables change color, it lands in Üsküdar | ☐ |
| 6 | Üsküdar viewing terrace | Mosque, minaret lights, Karaköy and Galata across | ☐ |
| 7 | Chapter 2 (power cut) | Neon, windows and shop windows go dark; the bridge LEDs stay on | ☐ |
| 8 | Full Setup after adding the teacher files | The player is the teacher; walking, running and sitting in the car work | ☐ |


## PART 5 — 8 December 2026
| # | Test | Result |
|---|---|---|
| 1 | Compilation (`tools/compilecheck/build.sh`): Scripts ×2, Editor, Tests | ✅ 0 errors |
| 2 | NUnit EditMode | ✅ **55/55** (12 new: chapter rules, timer, directions, mission list, root pin) |
| 3 | Unity API verification | ✅ 1,100 symbols. 15 known symbols the automatic tool could not find were verified by hand |
| 4 | Serialized field paths (212) | ✅ all resolved |
| 5 | Lint and performance lint | ✅ no new problems |
| 6 | **Animation binding:** the Rocketbox clips were applied to the `Male_Adult_04` model with Unity's Generic rules and the skinning was computed (`audit/anim_binding_check.py`) | ✅ idle, walk, sprint and sitting poses correct. The root bone moves forward → `RootBonePin` + Root Node `Bip01` |
| 7 | Clip speeds measured from the root: walk 1.01 · fast walk 1.50 · run 2.41 · sprint 5.84 m/s | The blend tree thresholds and time scales were set from these values |
| 8 | Accessory placement: model dimensions (chest surface 0.137 m, forehead ~0.11 m) | ✅ the lanyard and glasses do not sink into the body |
| 9 | Visual check: Blender Cycles render (`Docs/images/courier_preview.png`) | ✅ |

### Manual test (PART 5)
| # | Step | Expected | ☐ |
|---|---|---|---|
| 1 | New Game | "BÖLÜM 1 — SON TESLİMAT" card; the courier in the garage, lanyard and glasses visible | ☐ |
| 2 | Walk / run | The feet do not slide; the body does not separate from the collision capsule | ☐ |
| 3 | Get in the van | The courier sits in the seat, visible through the glass; the 5:00 countdown starts | ☐ |
| 4 | Drive | "turn RIGHT/LEFT in … m" changes under the map | ☐ |
| 5 | Let time run out | Game Over: "Teslimat gecikti…" (delivery late) → continue from checkpoint → timer back at 5:00 | ☐ |
| 6 | Finish Chapter 1 | "YENİ BÖLÜM AÇILDI" (new chapter unlocked) → Chapter 2 open in the menu | ☐ |
| 7 | Dev → Unlock All → Chapter 5 | Starts at the core plaza; console → 2:30 timer, red alarm, siren, shaking | ☐ |
| 8 | Make it to the elevator | Fireworks in Istanbul, Victory | ☐ |

---


## PART 4 — 7 December 2026 (final)

### Environment
The Unity Editor is not available in this cloud environment. Network access to Unity's download and package servers is blocked, so **running in Unity and making a standalone build could not be done here.** Every test that could be done was done with real tools:
- Roslyn C# compiler (.NET SDK 8.0.134), C# 9 (the same language version as Unity 6)
- NUnit 2.6.3, mono 6.8
- Unity's real C# sources (fetched with git):
  - UnityCsReference `6000.3` branch
  - Unity-Technologies/InputSystem (1.20.3)
  - com.unity.cinemachine (3.1.8)
  - Graphics `6000.3/staging` (URP + Core RP)
  - uGUI (including TMP)
  - NavMeshComponents

### Tests actually run
| # | Test | Tool | Result |
|---|---|---|---|
| 1 | Compiling all C# code with the asmdef split: Scripts (like a player build), Scripts (`UNITY_EDITOR`, `DEVELOPMENT_BUILD`), Editor, Tests | Roslyn + `tools/compilecheck/stubs` | ✅ 4 assemblies, **0 errors** |
| 2 | EditMode tests | NUnit console | ✅ **43/43 passed** (35 from earlier parts + 8 new in PART 4) |
| 3 | Every Unity API symbol used really exists (name + parameter count) | Roslyn semantic model + `verify_api.py` | ✅ **1,024 symbols**: 1,009 verified automatically. The tool could not find 15 because of `#if` blocks; all were found in the source by hand (e.g. `UniversalRenderPipelineAsset.shadowDistance`, line 1463) |
| 4 | Cinemachine field paths (`DefaultBlend.Time`, `AvoidObstacles.*`, `TrackerSettings.BindingMode`, `CollideAgainst`, Impulse fields) | Cinemachine 3.1.8 source | ✅ |
| 5 | Do the 197 serialized field paths wired by the editor exist at runtime? | Python | ✅ no unresolved path |
| 6 | Unity lint: message signatures, `?.` / `??` on `UnityEngine.Object`, string `StartCoroutine` | Roslyn (`Lint.cs`) | ✅ 1 real risk fixed (`Shader.Find ?? ...`). The remaining 24 `?.` are on singletons that are nulled on shutdown; safe |
| 7 | Performance lint: lookups, LINQ, `new`, strings in `Update`/`LateUpdate`/`OnGUI`/`Tick` | Roslyn (`PerfLint.cs`) | ✅ only the F2 overlay text; reduced to 4 times per second |
| 8 | Mission graph: the trigger and GPS target of all 18 objectives | Python | ✅ all wired |
| 9 | Audio QA: peak level, RMS, loop seam and clipping of 43 clips | numpy + ffmpeg | ✅ no clipping; effects normalized to −17 dB RMS; engine/elevator/spark loop seams < 0.01 |
| 10 | Textures: visual check of 22 PNGs (contact sheet) | PIL | ✅ |
| 11 | Syntax + class name = file name (141 files) | tree-sitter | ✅ |

Re-run: `tools/compilecheck/build.sh` (README in the same folder).

### Limits (what cannot be tested with stubs)
- Scene/prefab references, shaders, physics and NavMesh behaviour, real audio playback, the feel of Cinemachine impulses.
- PlayMode behaviour.

For these, in Unity: **Below The City → Build → Validate Project** (automatic) and the manual list below.

### Manual playtest (PART 4)
| # | Step | Expected | ☐ |
|---|---|---|---|
| 1 | Validate Project | 0 errors | ☐ |
| 2 | Main menu | Istanbul music + city ambience; hover/click sounds on the buttons | ☐ |
| 3 | Settings → Music 0 | The music stops, effects continue | ☐ |
| 4 | Settings → Graphics Low | Post-processing turns off (the image also softens in a build) | ☐ |
| 5 | Walk / run / jump | Footstep sounds (louder when running), jump and landing sounds | ☐ |
| 6 | Van | 3D engine sound changes with RPM; H horn; metal sound + shake when hitting a wall | ☐ |
| 7 | After the delivery | Tense music + sea ambience (blackout) | ☐ |
| 8 | Metro Sentinel | ? → beep, ! → alarm; when caught, zap + Game Over music | ☐ |
| 9 | District Zero | The spark sound stops when a line is repaired; the elevator hums only while moving | ☐ |
| 10 | Core | Explosion sound + strong shake; the music switches to the finale theme | ☐ |
| 11 | Galata finale | 3D firework bursts; Victory music | ☐ |
| 12 | Walls and roads | Textures do not stretch; realistic brick/stone scale; the water ripples | ☐ |
| 13 | F2 / F10 | The counter opens; after 30 s a result notification + CSV file | ☐ |
| 14 | Settings → Camera Shake off | No shaking at all | ☐ |
| 15 | Standalone build | Opens, menu → game → Esc → Main menu; no errors in the Console/Player.log | ☐ |

### Performance measurements (to be filled in by the user, F10)
| Scene | Quality | Average FPS | 1% low | Batches | Hardware |
|---|---|---|---|---|---|
| Istanbul (driving) | High | | | | |
| Metro | High | | | | |
| District Zero | High | | | | |

---


## PART 3 — 7 December 2026

### Actually done (outside Unity)
| Test | Tool | Result |
|---|---|---|
| Syntax of 124 C# files | tree-sitter C# | ✅ 0 errors |
| MonoBehaviour / SO class name = file name | Python | ✅ |
| Do the 170 serialized field names wired by the editor exist at runtime? | Python regex | ✅ (only Cinemachine/TagManager fields excluded, as expected) |
| Real compilation + run of the PART 3 pure logic (`WorldCondition`, `MissionLogic`) | Mono `mcs` + a small NUnit stand-in, without Unity | ✅ 9/10. The 10th test (`Clone`) needs Unity's `JsonUtility`, so it did not run there; it must be run in the Unity Test Runner |

### Not done (needs the Unity Editor)
Compilation, 35 EditMode tests, NavMesh bake (3 scenes), gameplay, build.

### Manual playtest (PART 3)
| # | Step | Expected | ☐ |
|---|---|---|---|
| 1 | Finish Mission 1, look at Galata | Lamps and neon off, the tram stopped, citizens talk about the outage | ☐ |
| 2 | The door at the end of the metro cistern | "Sealed" before Mission 3, then District Zero loads | ☐ |
| 3 | E on the Mender | Wakes up and follows; E again → waits | ☐ |
| 4 | Take the cell, pull the lever, cross the bridge, put it in the socket | node_A repaired; the power line lights up; the mission objective advances | ☐ |
| 5 | Go to the east island with the Mender | The Mender goes to the fault, repair sparks, node_B repaired | ☐ |
| 6 | After 2 lines are repaired | "Güvenlik sistemi yeniden başlatıldı" (security system restarted); the core guards start patrolling | ☐ |
| 7 | Elevator → upper-level console | node_C; the barrier lifts | ☐ |
| 8 | Repair a node early by throwing the cell | The mission objective is skipped automatically when its turn comes | ☐ |
| 9 | Core console | The rings speed up, explosion, the city lights come on in a wave | ☐ |
| 10 | Surface elevator | Spawn in Galata; fireworks; Victory after ~6 s | ☐ |
| 11 | Fall into the chasm | Game Over → last DZ checkpoint | ☐ |
| 12 | Save (F5), main menu, Continue | Repaired nodes, the bridge and the core state are kept | ☐ |


## PART 2 — 7 December 2026

### Actually done (outside Unity)
| Test | Tool | Result |
|---|---|---|
| Syntax of 104 C# files | tree-sitter C# | ✅ 0 errors |
| Does every serialized field name wired by the editor code exist in a runtime script? | Python regex check | ✅ no unresolved names (Cinemachine fields deliberately "optional") |
| MonoBehaviour / ScriptableObject class name = file name | Python | ✅ no mismatch |
| Material name references | Python | ✅ all defined |
| Validity of `BTC_Controls.inputactions` | Python json | ✅ 3 maps, 20 actions, 59 bindings |

### Happened in Unity (user screenshots, PART 1)
- The project compiled and the "Below The City" menu appeared.
- The setup created the two scenes, and Play worked.

### Not done (needs the Unity Editor)
| Test | How |
|---|---|
| PART 2 compilation | Open the project → 0 red in the Console |
| 25 EditMode tests | Test Runner → EditMode → Run All |
| NavMesh bake | Setup log: `NavMesh baked -> ...` (twice) |
| Gameplay | The list below |
| Standalone build + Profiler | PART 4 |

### Manual playtest (PART 2)
| # | Step | Expected | ☐ |
|---|---|---|---|
| 1 | Main menu → New Game | Garage; message: "Deniz, son paket seninle…" (Deniz, the last package is yours…); mission panel | ☐ |
| 2 | Walk to the van | "F Sür" (F Drive) prompt above the van | ☐ |
| 3 | F | Mission objective: take it to the pier; GPS line on the minimap; golden light pillar | ☐ |
| 4 | Drive to the pier | Objective: Kemal Usta; citizens flee from a fast car, horn with H | ☐ |
| 5 | Get out, E on Kemal | Speech bubble + message; Mission 2 starts | ☐ |
| 6 | Q in Galata | Blue ring; the signal sphere appears; 3 scans + core | ☐ |
| 7 | Taksim metro entrance | "Closed" message before Mission 2; then BTC_Metro loads | ☐ |
| 8 | Metro: step into a Sentinel's view | ? → ! icon, light yellow → red, the other robots come | ☐ |
| 9 | Hide behind a column | Search → Return | ☐ |
| 10 | Take a box (E), throw it (Left click) | The robot goes to the noise (Investigate) | ☐ |
| 11 | Get caught | Game Over → Try again → platform checkpoint | ☐ |
| 12 | Hidden panel (E), ramp | Mission 3 completes; the cistern entrance appears | ☐ |
| 13 | M / Tab / F3 | Full map / phone / AI state labels | ☐ |
| 14 | Touchpad + arrow keys + two fingers | The camera turns, zoom works | ☐ |
| 15 | Wait 5 min (Istanbul) | No citizen gets stuck | ☐ |

## PART 1
See the Git history; 15 tests, syntax check, the setup ran in Unity.
