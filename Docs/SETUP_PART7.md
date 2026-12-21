# PART 7 — Real Istanbul map (OpenStreetMap)

## What changed?
`BTC_Istanbul` can now be built from the **real Istanbul map**. The data comes from the `.osm` file you download from OpenStreetMap.

| What | How |
|---|---|
| **Real streets** | Every street is in its real place and at its real width. Main roads have lane markings. Pedestrian streets such as İstiklal are cobblestone. The tram tracks are on the real line too. |
| **Real buildings** | Every building rises from its real footprint with the floor count in OSM. Historic facades are used around Galata, apartment facades further away and glass towers for tall buildings. Ground floors facing the street have lit shop windows. Some of the tall buildings have neon crowns and neon signs. |
| **Real coastline and Bosphorus** | The sea is computed from the OSM coastline: the Golden Horn, the Bosphorus and the Marmara. The shores have stone quay walls. |
| **Hills** | Istanbul climbs up from the shore: Karaköy at sea level, Galata ~35 m, Taksim ~60–75 m. Streets and buildings sit on this slope. |
| **Bridges** | Every bridge over the sea is drawn as a raised, drivable road. The Galata Bridge is ~7 m above the water. If the 15 July Martyrs Bridge is in the file, it is built with its towers, LED cables and hangers. The cable color keeps changing. |
| **Mosques** | The mosques on the map are in their real places. The large ones are built as models with domes and minarets (the 30 nearest); the small ones get a dome on top. |
| **Maiden's Tower** | In its real place, lit. |
| **Parks and trees** | Parks are grassy; the trees in OSM and park interiors are planted with trees. |
| **Street lamps** | Placed along the main roads; the nearby ones really emit light. |
| **Tram and ferry** | The nostalgic tram runs back and forth on the longest tram line on the map (T1: Kabataş–Karaköy–Galata Bridge–Eminönü). The ferry runs between Karaköy and Üsküdar. |
| **Missions** | The garage, Karaköy Pier, Galata square + tower and Taksim square + metro are moved to **their real places** and turned toward the sea. Mission points, checkpoints, spawn points, Kemal Usta and the signals move with them, so all 5 chapters are played on the real map. |

If the file is missing or **Gerçek haritayı kullan** (Use the real map) is off, the old hand-made map (PARTS 1–6) is built unchanged.

## Setup (step by step)
1. Close Unity. Copy the `Assets\_BelowTheCity` folder from the ZIP into `C:\projeler\EG6-Istanbul\Assets\` and choose **"Replace the files in the destination"**.
   > If your project has "PART 7 / OsmMapSettings" files from another chat, delete them first. Two pieces of code doing the same job cause a compile error. This ZIP replaces them.
2. Open Unity and wait for compilation to finish.
3. **Below The City → Gerçek Harita (PART 7) → 1 - Harita klasörünü ve ayarları oluştur** (create the map folder and settings)
4. **Below The City → Gerçek Harita (PART 7) → 2 - OSM haritasını indir (tarayıcı)** (download the OSM map in the browser)
   - The browser downloads a file called `map`. This takes 1–3 minutes and the file is 100–250 MB.
   - Rename it to **`istanbul.osm`** and put it in the `Assets\_BelowTheCity\Map\` folder.
   - If it fails or takes too long, try the small area. The link is in `Map\HARITA_BURAYA.txt`; this area does not include the 15 July Bridge or Sultanahmet.
5. **3 - OSM dosyasını kontrol et** (check the OSM file): shows the street, building and bridge counts and the sea percentage. It also draws a **bird's-eye preview** named `Map/Generated/map_preview.png`:
   - blue = sea
   - yellow = coastline
   - white = streets
   - gray = buildings
   - red dot = mission locations

   **If the sea is 0% or above 90%**, stop and report it.
6. Run **4 - İstanbul sahnesini gerçek haritayla kur** (build the Istanbul scene with the real map). It can take 3–10 minutes for a large area. When it finishes, the Console shows a summary and `Map/Generated/import_report.txt` is written.
7. Recalculate the lighting in the Lighting window (**Generate Lighting**) and press **Play**.

Later **Run Full Setup** runs use the real map automatically.

## Settings (`Assets/_BelowTheCity/Map/RealMapSettings.asset`)
| Setting | Default | What it does |
|---|---|---|
| Scale | 1 | 1 = real distances. At 0.6 everything shrinks to 60% and drives get shorter. |
| Hills / Max Hill Height | on / 70 m | To turn the hills off or soften them. |
| Max Buildings / Building Radius | 30000 / 5 km | **If the game is slow, lower these first** (e.g. 12000 / 2500 m). |
| Max Trees, Max Street Lamps, Real Lamp Lights | 5000, 2500, 24 | Detail and light counts |
| Neon Signs, Full Mosque Models | 70, 30 | Number of neon signs and fully modeled mosques |
| Origin Lat/Lon | Karaköy Pier | The world's (0,0,0) point |
| Water Seeds | empty | If the sea comes out incomplete, add the latitude/longitude of a point you know is in the sea |

## Troubleshooting
| Symptom | Fix |
|---|---|
| No "Gerçek Harita (PART 7)" in the menu | There is a red compile error in the Console; report its first line. |
| No sea, land everywhere | The file has no coastline. The area may be too small or the download incomplete; download again. |
| The sea floods the land | Check `import_report.txt` and the `map_preview.png` preview. If needed, fix it with the Water Seeds setting. |
| The game is slow | Max Buildings → 12000, Building Radius → 2500, Max Trees → 2000. Then repeat step 6. |
| Going back to the old map | **Gerçek haritayı kullan (açık - kapalı)** (toggle the real map) → step 6 |

## Technical notes
- **Reading:** `OsmData` reads the file line by line (`XmlReader`), so even a 250 MB file is fine.
- **Projection:** WGS84 local tangent plane. The Karaköy→Galata Tower 460 m and Karaköy→Taksim 1.83 km distances are verified by tests.
- **Sea:**
  - Coastlines are drawn onto a 2 m grid so that nothing leaks diagonally.
  - The sea is flood-filled from known sea points: the waypoints of the ferry lines and points in the Bosphorus/Golden Horn/Marmara.
  - A fill that spills into an area with buildings is rejected.
- **Hills:** computed from the distance to the shore with `h = 70·(1−e^(−d/450))`, then smoothed. The steepest place is 17% (like Yüksek Kaldırım).
- **Bridge height:** climbs at 6.5% from each land end and levels off at the clearance height (64 m / 6 m).
- **Performance:**
  - Geometry is merged into one mesh per material in 256 m tiles.
  - Every tile has a LODGroup; distant tiles are hidden.
  - Meshes are kept in `Map/Generated/RealMapMeshes.asset`, so the scene file does not bloat.
  - The NavMesh is baked only in the mission core (about 2.5 × 2.5 km).
- **License:** OpenStreetMap data is licensed under ODbL. The Credits screen shows "Harita verisi © OpenStreetMap katkıcıları" (Map data © OpenStreetMap contributors).
