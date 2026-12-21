# PART 6 — The teacher's character, luxury vehicles, crash damage, Bosphorus bridge, realistic buildings

![Luxury vehicles](images/cars_preview.jpg)
*Luxury sedan (black), luxury VIP minibus (pearl white, the delivery vehicle) and sedan taxi. Rendered with Cycles in Blender. The models were drawn by reading the FBX back in, so the export was checked with this image too.*

![Bridge layout](images/bridge_layout.jpg)
*Layout check of the bridge: ramp, towers, LED cables, hangers and piers drawn with the in-game dimensions. The in-game lighting and materials are richer than this.*

![Facade textures](images/facades_preview.jpg)
*The new building facades. Color texture on the left, windows lit at night on the right. From top to bottom: historic Beyoğlu, brick, apartment, office glass.*

## What changed?
| Request | What was done |
|---|---|
| **A character that looks exactly like the teacher** | Free asset packs do not contain a specific person's face. So a **photo-to-avatar** pipeline was built: MetaPerson Creator builds the face from the teacher's photo. The game **automatically** makes the FBX you put in the `Art/Characters/Teacher` folder the player and the driver. Steps below. |
| **Luxury cars** | 3 original vehicle models were made from scratch (`tools/gen_cars_blender.py`). Each has glossy clear-coat paint (URP Complex Lit), chrome, an LED headlight strip and rear brake strip, neon underglow, 21" rims, an interior and two LODs. The **black sedan** waits on the Karaköy coast road and can be driven freely. The delivery vehicle and the taxi also use the luxury models. 11 parked luxury cars are physics-driven; they are pushed and dented when hit. |
| **It stays upside down** | `VehicleFlipRecovery`: if the car flips and almost stops for about 2.5 seconds, it rolls back onto its wheels by itself. You can also press **R** (D-pad ↓ on a gamepad) to right it at once. A hint appears on screen. The center of mass was lowered too, so the car flips less easily. |
| **Damage + crash sound** | `VehicleDamage`: depending on the impact speed, the body **dents in** at the contact point and sparks fly. A hard frontal hit **breaks the headlight** on that side: the light goes out and a glass sound plays. As damage grows, **smoke** comes from the engine and the car loses some power. New sounds: 3 heavy crashes, 2 light scrapes, glass breaking. A light hit plays a small sound, a hard one a big sound. |
| **Let us drive to the bridge** | A **drivable suspension bridge** to the Asian side was added at the east end of the Karaköy promenade (**x = 90**). Dimensions: road at 14 m height, 75 m towers, color-changing LED cables, lamp posts, railings and invisible safety walls. On the other side is a small **Üsküdar** district: a viewing terrace, a lit mosque with minarets, streets and buildings. If the car or the player falls into the water, they are put back on the nearest shore. |
| **Istanbul view** | The Bosphorus is wider. There is a lit **island tower** in the sea and mosque silhouettes on the horizon. The fog is thinner, so the bridge and the far shore can be seen from a distance. The ferry passes under the bridge. |
| **More realistic buildings** | Instead of box buildings and strip windows, there are **real facade textures** aligned to the floors: windows, frames, shutters, cornices, balconies, air conditioners. Some windows light up at night. There are also lit **shop windows** on the ground floor, **bay windows** on historic buildings, and water tanks, antennas and dishes on the roofs. |
| **Neon atmosphere** | Neon was kept and increased: neon LED crowns and corner strips on modern towers, rooftop signs, the bridge LED show and neon lights under the cars. During the power cut, windows and shop windows go dark too. |

## Setup (step by step)
1. **Close Unity.**
2. Copy the `Assets\_BelowTheCity` folder from the ZIP into `C:\projeler\EG6-Istanbul\Assets\`. Choose **"Replace the files in the destination"**.
   - The new files are:
     - `Art\Vehicles` (3 vehicle models)
     - `Art\Textures\T_Facade*` (12 facade textures)
     - `Audio\SFX\car_*.wav` and `glass_break.wav`
3. Open Unity and wait for the import to finish.
4. **Below The City → Run Full Setup (All Parts)** → **Build**.
5. **Below The City → Build → Validate Project** → must show 0 errors.
6. Open the `BTC_Istanbul` scene and press **Play**.
   - After leaving the garage, go down to the shore. The black sedan waits on the coast road (get in with **F**).
   - Go east along the coast road. The bridge ramp starts under the **"ÜSKÜDAR • ASYA"** sign.

## The teacher's character — step by step
> The teacher gave permission to use their photo. Use the avatar and the photos **only for this project**.

### A) Photo (2 min)
- Use a clear **front-facing** photo of the teacher in good light, without glasses, with a neutral expression. The hair and ears must be visible.

### B) Avatar with MetaPerson Creator (10 min, the first avatar is free)
1. Open **MetaPerson Creator** in the browser (avatarsdk.com → *Create avatar*) and sign in with an email.
2. **Create from selfie / photo** → upload the photo. A full-body avatar is made in about 1 minute.
3. To improve the likeness, adjust:
   - **Face**: face, nose and chin sliders;
   - **Hair**: hairstyle and color;
   - **Outfit**: black jacket, white T-shirt, dark trousers, white sneakers (as in the concept photo).
4. **Export** → format **FBX** → default settings (the free export uses these). Unzip the ZIP you downloaded.

### C) Put it into Unity
1. In Unity, run **Below The City → Part 6 → 1 - Create Teacher Folders**. Two folders are created:
   - `Assets/_BelowTheCity/Art/Characters/Teacher/`
   - `Assets/_BelowTheCity/Art/Animations/Mixamo/`
2. Copy **everything** from the MetaPerson ZIP into the `Teacher` folder: the `.fbx` and the texture folder.

### D) Mixamo animations (10 min, free Adobe account)
1. **mixamo.com** → sign in. The default character (Y Bot) is enough, because the animations are transferred to the teacher as Humanoid.
2. Search for the animations below. In the **Download** window choose:
   - Format **FBX for Unity (.fbx)**
   - Skin **Without Skin**
   - Tick **In Place** for walking and running.

   | Search | Must appear in the file name | Required? |
   |---|---|---|
   | Idle | `idle` | ✔ |
   | Walking | `walk` | ✔ |
   | Running | `run` | ✔ |
   | Jump | `jump` | optional |
   | Driving | `driv` (seated pose holding a steering wheel) | optional, recommended |
   | Texting | `text` | optional |
   | Victory / Cheering | `cheer` or `victory` | optional |
3. Put the downloaded files in the `Art/Animations/Mixamo/` folder.
4. **Below The City → Part 6 → 2 - Check Teacher Files**. The window should show ✔ next to the three required ones.
5. **Below The City → Run Full Setup (All Parts)**. The setup does these itself:
   - Humanoid rig and avatar;
   - alpha clipping on the hair and eyelashes;
   - the `AC_Teacher` animator;
   - placing it as the player and the driver.

   You will see a `[BTC Setup] Teacher character: ...` line in the Console. If files are missing, the game keeps running with the Rocketbox courier.

### Fine-tuning the teacher
| Symptom | Fix |
|---|---|
| The red lanyard and glasses are in the wrong place | Turn them off with **Below The City → Part 6 → Teacher Accessories** (the ✔ disappears) and run Full Setup again. |
| Floats or sinks in the vehicle | Change the Y of `Player → DriverModeSwitcher → Seated Visual Offset` by ±0.05. |
| The hair is transparent or looks like a box | The `M_Teacher_<hair>` material must have **Alpha Clipping** on and **Render Face = Both**. The setup sets these. If it did not stick, extract the materials in the model's Inspector → **Materials → Extract Materials**. |
| The character stands in a T-pose | The Mixamo files must have **Rig = Humanoid** (the setup does this). The `Check Teacher Files` window must show ✔ for the 3 required clips. |
| The height is very different | The setup scales models outside 1.3–2.3 m to 1.78 m. For a different height, change the Scale of `Player/Visual/Teacher`. |

## Controls (new)
| Key | Action |
|---|---|
| **R** / D-pad ↓ | Right a flipped or stuck vehicle |
| **H** | Horn |

## Troubleshooting
| Symptom | Fix |
|---|---|
| The vehicles are still boxes | If the Console shows a `Luxury vehicle models missing` warning, the `Art/Vehicles/*.fbx` files were not copied. Copy them and run Full Setup again. |
| The vehicle model is sideways or upside down | `Car_LuxSedan.fbx` → Inspector → **Model** → tick *Bake Axis Conversion* → Apply → Full Setup. |
| No windows on buildings, old strips instead | `Art/Textures/T_FacadeHistoric_A.png` and the other facade files are missing. Copy them and run Full Setup again. |
| FPS drops on the bridge | Settings → Graphics quality **Medium**. The LOD system already simplifies distant vehicles. |
| Dents do not show | `Car_LuxSedan.fbx` → Inspector → **Read/Write** must be on (the setup turns it on). |

## Technical notes
- **Vehicles**:
  - LOD0: sedan about 17k, minibus 18k, wheel 2k triangles; LOD1 is about a fifth of these.
  - `LODGroup` thresholds 14% (LOD0 → LOD1) and 1.2% (hide).
  - Invisible boxes are used for collisions. Wheel radius 0.40 m.
- **Damage**:
  - `Mesh.vertices` is updated only at the moment of a crash, and the normals are recalculated.
  - Every vehicle has its own mesh copy, so the original asset is not changed.
  - The dent pushes vertices split at hard edges with noise **based on position**, so no cracks open in the surface. This behaviour is verified by a test.
- **Bridge**: the ramp grade is at most 13%. The `BridgeGeometry` test checks the grade every 0.5 m.
- **Tests**: 69/69 EditMode tests pass (14 new). Unity API usage was compared with Unity's real sources.
- **Licenses**:
  - The vehicles, facades and sounds were generated in the project (CC0).
  - The teacher avatar is content the user made with MetaPerson Creator. The Avatar SDK terms of use apply and the teacher has consented.
  - The Mixamo animations are used under Adobe's Mixamo terms.
