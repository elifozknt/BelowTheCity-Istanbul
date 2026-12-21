# PART 8 — Every vehicle, real people, side jobs and gunfights

## What's new?
1. **Every parked car can be driven.** Walk up to a car, press **F** and drive.
   - There are 11 cars on the hand-made map.
   - On the real map (PART 7), up to 32 cars are parked along the streets.
   - The headlights of parked cars are on only while you drive (for performance).
   - The tram and the ferry cannot be driven; they are the city's moving scenery.
2. **The stick figures are gone, real people took their place.** There are 8 different Rocketbox characters: women, men, people in suits. Women walk with female animations and men with male animations. Kemal Usta is an old man model.
3. **6 side jobs (Yan İşler).** There are yellow light pillars in the city. Go to one and press **E**:

| # | Job (in-game title) | Place | What you do |
|---|---|---|---|
| 1 | **Galata Baskını** (Galata Raid) 🔫 | Galata | Take down 5 armed smugglers, take the stolen bag, bring it to the pier |
| 2 | **İskele Savunması** (Pier Defense) 🔫 | Karaköy Pier | Protect Kemal Usta from two attack waves (4 + 5 enemies) |
| 3 | **Kaçak Kamyonet** (Runaway Van) 🚗🔫 | Taksim | Ram the fleeing van 4 times with a car; when it stops, fight the 3-person crew that gets out |
| 4 | **Boğaz Yarışı** (Bosphorus Race) 🏁 | Garage | Drive through 4 neon gates before time runs out (time is computed from the distance) |
| 5 | **Kayıp Kargolar** (Lost Cargo) 📦 | Garage | Collect the 8 packages scattered around the city in 15 minutes and bring them to the garage |
| 6 | **Taksi Ustası** (Taxi Master) 🚕 | Garage | Drop off two customers with the yellow taxi before time runs out |

   - Every job earns **reputation** (★). The total reputation shows at the bottom right and is saved.
   - If time runs out or the van escapes, the job fails. Go back to the pillar to start again.
   - While a side job is running, the GPS, the marker and the map arrows point to that job. When the job ends, they return to the main mission.
   - Side jobs are independent of the main story and do not break it.
4. **Gunfights (requested by the teacher).**
   - **Right click:** aim (the camera moves to the shoulder, the character turns to the target with both hands).
   - **Left click:** fire.
   - **R:** reload.
   - Gamepad: LT aim, RT fire, B reload.
   - A headshot does 2.5× damage. Long-range shots do less damage.
   - Enemies attack when they see you or hear a gunshot.
     - They stay at 8–16 m and strafe.
     - They fire in short bursts. They hit less if you run or are far away. The first bullet of every burst is a warning shot.
     - When one is hit, its friends within 25 m join the fight.
   - While you are in a vehicle, enemy bullets damage the car and hurt you much less.
   - Dead enemies sometimes drop ammo. The jobs also contain ammo and first-aid boxes.
   - Civilians cannot be shot; they flee when they hear gunshots. The metro robots hear gunshots too.

## Setup (step by step)
1. **Copy** the `Assets/_BelowTheCity` folder in this ZIP **over** the same folder in your project. Choose "Replace".
   - New folders arrive: `Art/Characters/People` (11 characters), `Scripts/Combat`, `Scripts/SideJobs`.
   - New audio files: `Audio/SFX/gunshot_*` etc.
2. Go back to Unity. Wait a few minutes while the files are imported (about 20 MB of new character data).
3. Run **Below The City → Run Full Setup (All Parts)** from the menu.
   - Characters, enemies, weapons, parked cars and side jobs are set up automatically.
   - If the real map (`Map/istanbul.osm`) is there, everything is placed in the real Istanbul.
4. Open the `BTC_MainMenu` scene → **Play**.

> **Note:** New controls were added (Fire/Aim/Reload). If Unity says the "Input Actions" file changed, choose **Yes / Reimport**.

## Quick test list
| # | Do | You should see | ☐ |
|---|---|---|---|
| 1 | Leave the garage and walk | Women and men in different clothes walk the streets; their feet do not slide | ☐ |
| 2 | **F** next to a parked car | You get in, the headlights turn on, you can drive | ☐ |
| 3 | Hold **right click** | The camera moves to the shoulder, the character raises the pistol with both hands, a crosshair in the middle | ☐ |
| 4 | **Left click** | Sound, muzzle flash, bullet trail, sparks on the wall; the ammo count at the bottom right goes down | ☐ |
| 5 | **R** | Reload sound; the count goes back to 12 | ☐ |
| 6 | **E** at the yellow pillar in Galata | "YAN İŞ · Galata Baskını" panel; enemies fire; an X marker when you hit | ☐ |
| 7 | Beat the 5 enemies → take the bag → bring it to the pier | "İŞ TAMAM +250 ★" (job done); reputation goes up at the bottom right | ☐ |
| 8 | The job in Taksim: Runaway Van | The van flees; after 4 rams it stops and 3 people get out | ☐ |
| 9 | Bosphorus Race at the garage | Only the next neon gate is visible; the timer counts | ☐ |
| 10 | Try Taxi Master with a car that is not a taxi | A "come with the right vehicle for this job" warning | ☐ |

## Troubleshooting
- **The characters look pink:** the `Art/Characters/People/<name>/Textures` folder was not fully copied. Copy the folder again → Run Full Setup.
- **The characters stand in a T-pose:** the `RB_f_*.fbx` files in `Art/Animations/Rocketbox` are missing. Copy them again → Run Full Setup.
- **The enemies do not move:** the NavMesh was not built. Run Full Setup again. Check the Console for a "NavMesh" warning.
- **Left click both throws and fires:** it should not. With a box in hand, the first click throws and the gun waits 0.25 s.

## License
New characters: Microsoft Rocketbox Avatar Library (MIT, © 2020 Microsoft). Weapons, crates, gates, sounds and code were made in this project (CC0).
