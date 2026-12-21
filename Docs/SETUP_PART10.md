# PART 10 — Character abilities, supply crates, a readable map and mission panel
(Includes the PART 9.1 balance changes.)

## New abilities
| Key | Gamepad | Ability | What it does |
|---|---|---|---|
| **C** / Left Ctrl | R3 | **Dodge** | A quick dash in the direction you move (backwards if you press no direction). Bullets do not hurt you during the dash. 2.2 s cooldown. |
| **V** | D-pad left | **Focus** | Time slows down (slow motion) until the meter runs out. Takedowns and headshots fill the meter. Press V again to turn it off. |
| **G** | LB | **Grenade** | Thrown where the camera looks. Explodes after 2.2 s and sets off barrels too. You start with 2 and can carry at most 6. |
| **1 / 2** | D-pad right | **Switch weapon** | 1 pistol, 2 rifle. The rifle is fully automatic and strong; it comes from supply crates. |
| — | — | **Adrenaline** (passive) | Every takedown gives back 12 health. |
| — | — | **Armor** | Comes from crates. Armor absorbs 70% of incoming damage and shows as a blue bar above the health bar. |

The ability bar at the bottom center shows the Dodge charge, the Focus meter and the grenade count.

## Supply crates ("crate opening")
- There are 11 blue **supply crates** and 2 **gold crates** in the city. They show as blue dots on the map.
- Go to a crate and press **E**: the lid opens, light bursts out, and a **reward reel** spins on screen and stops on a card.
- **Common (60%):** ammo, 1 grenade, armor, first aid.
- **Rare (30%):** lots of ammo, 2 grenades, heavy armor, focus refill.
- **Legendary (10%):** **RIFLE**, **gold ammo** (+25% damage, permanent), **full loadout**, +150 reputation.
- A gold crate never gives a common reward.
- The **second crate you open guarantees the rifle** (if you do not have it).
- Crates refill after 5 minutes.

## The minimap is now readable
- During setup, the map is **drawn from the scene as a street map**: light gray roads, buildings with purple outlines, blue sea and coastline, green parks. It no longer looks muddy at night.
- A **K (kuzey = north)** marker turns at the edge.
- If the target is off the map, a **yellow arrow** at the edge points to it. Below it reads **"HEDEF 240 m"** (target 240 m).
- **In a vehicle the map zooms out automatically**, so you see the next turns.
- The big map opened with **M** uses the same drawing.

## The mission panel (top left) is now readable
- A darker, wider panel with a turquoise stripe on the left.
- Bigger text (23 pt).
- The current step is white, bold and large. Finished steps are green. The next ones are light gray; no longer faded or struck through.
- The long controls line at the bottom disappears after 35 s. **F1** shows it again.

## Setup (same as before)
1. **Close Unity.**
2. Right click `BelowTheCity_PART10.zip` → **Extract All** → enter `C:\temp\part10` as the destination.
3. Rename the `_BelowTheCity` folder in `Assets` to `ESKI_BelowTheCity_9` and move it to the **desktop**.
4. Move the `C:\temp\part10\_BelowTheCity` folder into `C:\projeler\EG6-Istanbul\Assets\`.
5. If you added the teacher's files or the map, move them from the old folder to the new one: `Art\Characters\Teacher`, `Art\Animations\Mixamo`, `Map\istanbul.osm`.
6. Open Unity. If the **Input Actions** question appears, choose **Reimport** (new keys were added).
7. Run **Below The City → Run Full Setup (All Parts)**. Drawing the map takes a few seconds; the Console shows "minimap baked".

## Quick test
| # | Do | You should see | ☐ |
|---|---|---|---|
| 1 | Enter the game | A clear street map at the top right, K at the edge, "HEDEF … m" below it | ☐ |
| 2 | Get in a car | The map slowly zooms out | ☐ |
| 3 | Look at the top-left panel | Large white text, finished steps in green, no `</alpha>` | ☐ |
| 4 | **E** at the blue crate in front of the garage | The lid opens, the reel spins and stops on a reward | ☐ |
| 5 | Open a second crate | Legendary **RIFLE**; switch to it with **2** | ☐ |
| 6 | **C** in a gunfight | A quick dash; bullets do not hurt at that moment | ☐ |
| 7 | **V** | Slow motion and a blue screen tint; the meter goes down | ☐ |
| 8 | **G** next to barrels | The grenade blinks and explodes; the barrels blow up in a chain | ☐ |

## PART 10.1 — Fixes (player feedback)
- **The reinforcement wave did not start and the game got stuck → fixed.**
  - Cause: the damage system (`VehicleDamage`) of the SUV that is hidden at the start was being reset before it was ready, which threw a NullReferenceException. Because of this, the reinforcement men, the SUV and **the red barrels never appeared**.
  - The same error also blocked the **SUV chase** at the start; it works now too.
  - Extra safety: even if resetting an object throws an error, the fight still starts. The last 2 enemies come toward you after 20 s, so they cannot hide and lock the game. An enemy that falls off the map counts as dead.
- **"The men don't die no matter how much you shoot" → hitting made easier.**
  - Pistol hip spread went from 3.5° to 1.6°, and from 0.8° to 0.35° while aiming.
  - The body hit area was widened.
  - **Aim assist:** while the crosshair is over an enemy, spread is reduced by 65%.
  - Enemies have a **red health bar** above their heads, so you can see your hits.
  - Note: **civilians** (unarmed citizens) on the street cannot be shot, on purpose. They flee when they hear gunshots.
- **Men were shown with female names → fixed.** The name is now chosen from the character's model.

## PART 10.2 — Chapter 2 is now action-packed ("Bilinmeyen Sinyal" / Unknown Signal)
Instead of scanning three signals one by one:
1. **Scan the signal (Q):** in front of the Galata cafés. The scan shows that the signal is on **a drone**.
2. **DRONE CHASE (3.5 min):**
   - The drone flees into the city ~7 m above the streets; it shines a searchlight down and fires a rifle at you.
   - It speeds up as you get close and waits for you if you fall behind.
   - An SUV is also after you.
   - **Aim and shoot on foot**, or **fire through the window with Left click from a vehicle**.
   - Slow motion when the drone goes down; it crashes to the ground trailing smoke.
3. **Take the memory core (E):** where the drone crashed. The marker shows the crash site.
4. **GALATA SIEGE:** 5 armed men and 1 SUV in front of the tower. 4 explosive barrels in the middle of the square, health and ammo at the edges.
5. **Go to the signal source at the foot of the tower.** Chapter 3 unlocks.

Chapter 2 now has 5 steps. Total: **5 chapters, 21 story steps** and 6 side jobs.

## PART 10.3 — SUVs and the men in the sunroof
- **The armed man in the sunroof can now be shot.** He has a hit area on his body, and a hit there does **4× damage** to the SUV: 2 pistol hits blow up the SUV. Before, the man had no hit area and bullets passed through him.
- SUV health 260 → 180.
- **SUVs no longer spawn in the garage.** In chapter 1 they wait parked on the Galata road. They come after you when your car gets within 65 m or when you shoot at them, and set off after 25 s at the latest. No more getting boxed in at the garage.

## PART 10.4 — Getting stuck in the Galata siege
- **The SUV in the siege was removed.** It stayed on the road below the square and fired from below, and it was unclear where you were being shot from.
- When a fight is won, **every SUV in that area stops chasing and firing**.
- **"KALAN SİLAHLI: n"** (armed remaining: n) shows at the top center of the screen until the fight ends.
- **Dead enemies' map markers disappear.** Only the living stay on the map.
- **Stuck enemies:** if you cannot reach the last 1–2 enemies for 40 s, an enemy left in a place you cannot reach is brought to within 15–20 m of you, out of your line of sight. If that fails, it counts as dead. The fight can no longer lock up.
- **Ammo no longer stays at 0/0.**
  - When the rifle is empty you switch to the pistol.
  - When the pistol is completely empty, a 12-round spare magazine appears within 4 s.
  - Enemies drop ammo with an 80% chance. 2 more ammo boxes were added to the siege.

## PART 10.5 — The last enemy stayed on a roof
- If the last 1–2 enemies **cannot be reached on foot** (on a roof, more than 3.5 m above or below you, or no path), they are brought down near you **after 8 s**.
- The positions of the last 3 enemies show on screen with **red markers and their distance**. If one is off screen, its marker stays at the edge of the screen.
