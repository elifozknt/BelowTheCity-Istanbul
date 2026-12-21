# ASSET_CREDITS and Asset Plan

**Budget: 0 TL.** Only free assets that allow commercial use are used. An asset with an unclear license is **not used**.

## A. Assets in the project (final, PART 4)
The only third-party asset is the main character (**Microsoft Rocketbox, MIT**, below). Every other asset was generated in this project; the project releases them as **CC0**.

| Asset | How it was made | Path in the project | License |
|---|---|---|---|
| **Main character (courier)**: model + 10 animations | Microsoft Rocketbox Avatar Library — `Male_Adult_04` and the `m_*` animations. https://github.com/microsoft/Microsoft-Rocketbox · The albedo texture was recolored with `tools/recolor_courier.py` (white T-shirt, black jeans, white sneakers); the lanyard and sunglasses are added by code | `Art/Characters/Courier`, `Art/Animations/Rocketbox` | **MIT** (© 2020 Microsoft). License text in the folders: `LICENSE_Microsoft_Rocketbox_MIT.md` |
| **Civilians and enemies (PART 8)**: 11 models + 8 female animations | Microsoft Rocketbox Avatar Library — `Male_Adult_02/06/10`, `Female_Adult_01/05/09`, `Business_Male_02`, `Business_Female_01`, `Security_Male_01`, `Security_Female_01`, `Military_Male_01` and the `f_*` animations. Textures downscaled to 1024 px | `Art/Characters/People`, `Art/Animations/Rocketbox/RB_f_*` | **MIT** (© 2020 Microsoft). License text: `Art/Characters/People/LICENSE_Microsoft_Rocketbox_MIT.md` |
| Weapons, crates, race gates (PART 8); explosive barrels, pursuer SUV, explosion effect (PART 9) | Editor code (`BTCAssetFactory.Part8.cs`, `SideJobsBuilder.cs`) | prefabs | CC0 (project) |
| All geometry (city, metro, District Zero, vehicles, NPC bodies) | Editor code (`Editor/*Builder*.cs`, `BTCAssetFactory*.cs`). Cubes with world-scale UVs (`BoxMeshLibrary`) | scenes, `Models/Generated` | CC0 (project) |
| 11 texture sets: albedo, normal, emission | `tools/gen_textures.py`: procedural noise, Voronoi and brick patterns with numpy | `Art/Textures/T_*.png` | CC0 (project) |
| 4 music loops | `tools/gen_audio.py`: Karplus-Strong strings, synth pad, drums. Melody inspired by the Hicaz makam | `Audio/Music/*.ogg` | CC0 (project) |
| 4 ambience loops | `tools/gen_audio.py`: filtered noise + synthesized events | `Audio/Ambience/*.ogg` | CC0 (project) |
| 51 sound effects (PART 9: explosion ×2, slow motion; PART 8: gunshot, reload, hit, bullet whizz, job start/finish) | `tools/gen_audio.py` | `Audio/SFX/*.wav` | CC0 (project) |
| Skybox, post-process profiles, materials | Editor code | `Materials/Generated`, `Settings/Rendering` | CC0 (project) |
| Font: LiberationSans SDF | Comes with TextMeshPro | Unity package | SIL OFL 1.1 |
| Unity packages (URP, Input System, Cinemachine, AI Navigation, TMP) | Unity Package Manager | `Packages/` | Unity Companion License |

If you add a new asset as an optional improvement (e.g. Mixamo animations or CC0 models), write it in table **D** below with its real link.

## B. Source license check (7 December 2026)
| Source | License | Commercial | Attribution | Verification | Note |
|---|---|---|---|---|---|
| Poly Haven — https://polyhaven.com | CC0 | Yes | Not required | ✅ polyhaven.com/license | Only restriction: you may not claim to be the asset's author or relicense it. HDRIs, textures, models. |
| ambientCG — https://ambientcg.com | CC0 1.0 | Yes | Not required (recommended) | ✅ docs.ambientcg.com/license | PBR materials (asphalt, stone, concrete). |
| Quaternius — https://quaternius.com | CC0 | Yes | Not required | 🟡 secondary sources | Check the License.txt inside each pack. Low-poly, so use only for distant/decor props and robot prototypes. |
| Kenney — https://kenney.nl | CC0 | Yes | Not required | 🟡 secondary source | Prototypes, UI icons, sound effects. Check the license file inside the pack. |
| Mixamo — https://www.mixamo.com | Adobe terms | Yes (in games) | Not required | ✅ helpx.adobe.com Mixamo FAQ | **Raw FBX files may not be redistributed on their own.** The repo must be private. |
| Unity Asset Store (free) | Standard Unity Asset Store EULA | Yes | — | 🟡 on each asset page | **Rubric: ready-made game templates/kits are NOT allowed.** Single models/textures only. |
| Sketchfab | Differs per asset (CC0 / CC-BY / CC-BY-NC…) | Depends | Required for CC-BY | ⚠️ per asset | **CC0 or CC-BY** only. Do not use NC/ND assets. |
| OpenGameArt | Differs per asset | Depends | Required for most | ⚠️ per asset | If you take CC-BY-SA, consider the derivative-work obligation. |
| OpenStreetMap | ODbL | Yes | **Required** ("© OpenStreetMap contributors") | 🟡 | Add to the Credits when the data is embedded. |
| Blender | GPL (tool) | The output is yours | — | — | Original models (Galata, bridge, metro). |

✅ = official page read · 🟡 = verified through a secondary source; check the pack's license when downloading · ⚠️ = every asset must be checked separately

## C. Placeholder → final replacement plan
| Placeholder (PART 1) | Final target | Suggested source | Part |
|---|---|---|---|
| Capsule player | Rigged humanoid + Idle/Walk/Run/Jump | Mixamo | 2 |
| Box van/taxi | Low/mid-poly vehicle (separate wheel meshes) | Poly Haven / Quaternius vehicles / Blender | 4 |
| Flat-color asphalt, stone, plaster | 2K PBR texture sets (wet asphalt, paving stone, plaster, concrete) | ambientCG, Poly Haven | 2–4 |
| Procedural skybox | Sunset HDRI (pink/orange) | Poly Haven HDRI → *Sunrise/Sunset* category | 4 |
| Box palm tree | Palm tree model | Poly Haven models / Quaternius nature packs | 4 |
| Galata greybox | Original Blender model (STUDENT_GUIDE §5) | Blender | 4 |
| Box building | Modular facade kits + window atlas | Quaternius/Kenney modular city packs + ambientCG textures | 4 |
| No audio | Music, engine loop, city ambience, ferry horn, UI | Kenney Audio (CC0), Freesound **CC0 only** | 4 |

> Specific asset names are not invented here. When you pick an asset, add it to the table below **with its real link**. Saving a screenshot of the license page under `Docs/licenses/` is the safest answer to questions that may come up in the demo.

## D. Assets used (final table)
| Asset | Author | Link | License | Path in the project | Changes |
|---|---|---|---|---|---|
| Male_Adult_04 + 10 animations | Microsoft (Rocketbox) | https://github.com/microsoft/Microsoft-Rocketbox | MIT | `Art/Characters/Courier`, `Art/Animations/Rocketbox` | Recolor, accessories, Generic rig import |
| 11 characters + 8 female animations (PART 8) | Microsoft (Rocketbox) | https://github.com/microsoft/Microsoft-Rocketbox | MIT | `Art/Characters/People`, `Art/Animations/Rocketbox/RB_f_*` | Texture downscaling, Generic rig import, URP materials |
| Luxury sedan, VIP minibus, 21" wheel (LOD0/LOD1) | This project | `tools/gen_cars_blender.py` | CC0 (generated in the project) | `Art/Vehicles` | — |
| Building facade textures (4 styles, albedo/normal/emission) | This project | `tools/gen_facades.py` | CC0 (generated in the project) | `Art/Textures/T_Facade*` | — |
| Crash, scrape and glass sounds | This project | `tools/gen_audio.py` | CC0 (generated in the project) | `Audio/SFX/car_*`, `glass_break` | — |
| Teacher avatar | The team, made with MetaPerson Creator | https://avatarsdk.com | Avatar SDK terms of use; with the person's consent | `Art/Characters/Teacher` | Humanoid import, URP materials |
| Teacher animations (Idle, Walking, Running) | Adobe Mixamo | https://www.mixamo.com | Mixamo terms (royalty-free use in games) | `Art/Animations/Mixamo` | Humanoid, root motion baked into pose |
| Istanbul map data (streets, building footprints, coastline, bridges, trees) | OpenStreetMap contributors | https://www.openstreetmap.org/copyright | ODbL 1.0 — "© OpenStreetMap contributors" is shown in the game and on the Credits screen | `Map/istanbul.osm` (downloaded by the user) | Projection, fitting to the terrain, facade materials |
| Grass texture (terrain) | This project | `tools/gen_grass.py` | CC0 (generated in the project) | `Art/Textures/T_Grass_*` | — |
