# PART 5 — Realistic courier, chapters, directions, final escape

![Courier preview](images/courier_preview.png)
*Blender render. The poses were computed with Unity's Generic rig rules (`tools/compilecheck/audit/anim_binding_check.py`).*

## What changed?
| Topic | Details |
|---|---|
| **Main character** | Microsoft Rocketbox `Male_Adult_04` (MIT): curly hair, beard, black jacket, white T-shirt, black jeans, white sneakers. A red lanyard + badge and sunglasses on top of the hair were added. |
| **Animations** | Idle, walk, fast walk, run, sprint (blended by speed), airborne, **driving (seated)**, phone, cheer. |
| **Driver** | The courier is now visible in the vehicle. The glass is transparent, there is a seat and a steering wheel; getting in switches to the seated pose. |
| **Chapters** | Main menu → **BÖLÜMLER** (Chapters): 5 chapters. Finishing a chapter unlocks the next one. Every chapter starts with a cinematic title card. |
| **Step-by-step mission** | Mission list at the top left: finished steps are struck through, the current step is highlighted, the next one is faded. |
| **Directions** | Works like a sat-nav under the map: "turn RIGHT in 120 m", "Keep straight — target 340 m", "Turn back". An arrow shows the turn direction. |
| **Excitement** | Chapter 1: deliver the package in **5 minutes**. Chapter 5: the core is unstable, run to the surface elevator in **150 seconds** (red alarm lights, siren, shaking). If time runs out it is Game Over and the cause is shown on screen. |

## Setup
1. Close Unity. Paste the `Assets\_BelowTheCity` folder from the ZIP into `C:\projeler\EG6-Istanbul\Assets\` and choose **"Replace the files in the destination"**.
   - New folders: `Art\Characters\Courier` (model + textures) and `Art\Animations\Rocketbox` (10 animations).
2. Open Unity. The first import can take a few minutes.
3. **Below The City → Run Full Setup (All Parts)** → **Build**. During setup:
   - the model is set to a Generic rig with `Bip01` as the root bone;
   - the URP materials are bound to the model;
   - the `AC_Courier` animator is built;
   - the vehicles are regenerated.
4. **Below The City → Build → Validate Project** → 0 errors.

## To see the underground right away
Chapters unlock as you finish them. To try right away:
- **Below The City → Dev → Unlock All Chapters** → Play → main menu → **BÖLÜMLER → 4. Makinelerin Altında** (Machines Below).
- To lock them again: **Dev → Lock Chapters (fresh player)**.

## Chapters
| # | Chapter (in-game title) | Where it starts | Highlights |
|---|---|---|---|
| 1 | Son Teslimat (The Last Delivery) | Garage | Timed delivery (5 min), driving, directions |
| 2 | Bilinmeyen Sinyal (Unknown Signal) | Karaköy Pier | Power cut, signal scan |
| 3 | Station Zero | Taksim metro exit | Stealth, Sentinels |
| 4 | Makinelerin Altında (Machines Below) | District Zero arrival | Mender, 3 energy lines, bridge, elevator |
| 5 | Şehri Uyandır (Wake the City) | Core plaza | Core, 150 s escape, fireworks finale |

## Troubleshooting
| Symptom | Fix |
|---|---|
| The character is still a capsule | Check the Console for a `Courier model not found` warning. `Art/Characters/Courier/Courier_Rocketbox_M04.fbx` must be in place; then run Full Setup again. |
| The character slides forward and snaps back while walking | In the model's Inspector → Animation tab, the Root Node must be `Bip01`. The `RootBonePin` component already prevents this; if the problem continues, send a screenshot. |
| The hair looks like a box | **Alpha Clipping** must be on in the `M_Courier_Hair` material (the setup turns it on). |
| The character floats or sinks in the vehicle | Change the Y of `Player → DriverModeSwitcher → Seated Visual Offset` by ±0.05. |
