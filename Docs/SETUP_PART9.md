# PART 9 — More action: gunfights, a chase and explosions in chapter 1

## Chapter 1 "Son Teslimat" (The Last Delivery) now goes like this
1. **Get in the van.**
2. **Chase:** as soon as you leave the garage, two black SUVs come after you. The man in the sunroof fires a rifle.
   - Escape, or fire through the window with **Left click while in the vehicle**.
   - Ramming them at speed also damages them.
   - An SUV that takes enough damage explodes, rolls over and stops.
   - The 5-minute delivery timer keeps running.
3. **Ambush at the pier:** 5 armed men are waiting.
   - Get out of the car, aim with **Right click**, fire with **Left click**.
   - Shoot the **red barrels**: one bullet makes them leak and catch fire, two bullets or an explosion blow them up at once.
   - Explosions chain and also hit nearby men and cars.
4. **Give the package to Kemal Usta (E).**
5. **Reinforcements:** 5 more men and an SUV arrive. Protect Kemal Usta.

**Extras:**
- **Slow motion** kicks in when the last enemy falls. It also happens when a single explosion takes down two or more enemies.
- When you are hit, **red markers** appear around the crosshair and show the direction the fire came from.
- Explosions have a fireball, a flash of light, smoke, camera shake and a new explosion sound.
- The side jobs changed too:
  - Explosive barrels were added to Galata Raid and Pier Defense.
  - In the Runaway Van job, an SUV protects the van.

## Controls
| Action | Keyboard/Mouse | Gamepad |
|---|---|---|
| Aim / fire / reload (on foot) | Right click / Left click / R | LT / RT / B |
| **Shoot from the vehicle** | **Left click** (turn the camera to the target with the mouse) | **RB** |

In a vehicle, **R** still rights a flipped vehicle. The magazine refills by itself when it is empty.

## Setup
1. **Close Unity.**
2. Right click `BelowTheCity_PART9.zip` → **Extract All…** → enter `C:\temp\part9` as the destination → **Extract**.
   - It contains a single folder: `_BelowTheCity`.
3. Rename the `_BelowTheCity` folder in `C:\projeler\EG6-Istanbul\Assets\` to `ESKI_BelowTheCity_8` and move it to the **desktop**.
4. Move the `C:\temp\part9\_BelowTheCity` folder into `C:\projeler\EG6-Istanbul\Assets\`.
5. If you added the teacher's files or the map, move them from the old folder to the same place in the new one:
   - `Art\Characters\Teacher`
   - `Art\Animations\Mixamo`
   - `Map\istanbul.osm`
6. Open Unity. If the "Input Actions" question appears, choose **Reimport**.
7. Run **Below The City → Run Full Setup (All Parts)**.
8. In the main menu, start with **Bölüm Seç → 1. Son Teslimat** (Select chapter → 1. The Last Delivery).

## Quick test
| # | Do | You should see | ☐ |
|---|---|---|---|
| 1 | Get in the van in chapter 1 | A message from the boss; two black SUVs chasing you, fire from the sunroof | ☐ |
| 2 | Left click while driving | A bullet trail through the window; sparks and dents when the SUV is hit | ☐ |
| 3 | Hit an SUV enough | Explosion, fireball, roll-over, "Takipçi araç imha edildi!" (pursuer destroyed) | ☐ |
| 4 | Reach the pier | "PUSU!" (ambush) and 5 armed men; the mission text changes | ☐ |
| 5 | Shoot a red barrel twice | A big explosion; nearby men go down | ☐ |
| 6 | Beat the last one | Slow motion; the mission switches to "deliver to Kemal Usta" | ☐ |
| 7 | Deliver | Reinforcement wave + SUV; beating them ends the chapter and chapter 2 starts | ☐ |
| 8 | Look around while being shot | A red marker shows where the fire is coming from | ☐ |
| 9 | Die in a gunfight | You restart from the checkpoint and the enemies come back | ☐ |

## PART 9.1 — Balance (player feedback: "I die right after 2 men")
- **Health:** 100 → **150**. After 3.5 s without taking damage, 15 health per second regenerates (you recover quickly behind cover).
- **At most 2 enemies fire at the same time.** The others move around and wait for their turn.
- **Enemy damage:** pistol 9 → 6, rifle 7 → 5.
- **Enemy accuracy:** about 25% lower.
- **Enemy count in chapter 1:** ambush 5 → **4**, reinforcements 5 → **4**. 2 more first-aid boxes were added at the pier.
- **Death screen:** **VURULDUN** (you were shot) when shot, **AĞIR YARALANDIN** (badly injured) after a fall or crash. **YAKALANDIN** (caught) stays when the robots catch you.
- **Fix:** the stray `</alpha>` text in the mission list was removed.
