# PART 3 — Setup (simple steps)

> This code had not yet been compiled in Unity. It passed a syntax check outside Unity (see `TEST_REPORT.md`). If you see a red error in the Console, send a screenshot.

## 1. Replace the files
1. Close Unity.
2. Extract the ZIP. Copy the `BelowTheCity\Assets\_BelowTheCity` folder inside it.
3. Paste it into `C:\projeler\EG6-Istanbul\Assets\` and choose **"Replace the files in the destination"**.
   - Right place: `C:\projeler\EG6-Istanbul\Assets\_BelowTheCity\Scripts\...`
   - Wrong place: `Assets\BelowTheCity\Assets\_BelowTheCity` (there must be no nested folder).
4. (Optional) Copy `Docs`, `README.md` and `PROGRESS.md` to the project root.

## 2. Open the project
Open the project from Unity Hub and wait until compilation finishes.

## 3. Run the setup
Top menu: **Below The City → Run Full Setup (Part 1 + 2 + 3)** → **Build**.
- 2 new missions, the Mender robot, the energy cell and new materials are created.
- Four scenes are rebuilt: `BTC_MainMenu`, `BTC_Istanbul`, `BTC_Metro` and the new **`BTC_DistrictZero`**.
- The four scenes are added to Build Settings.

When the setup finishes, the Console should show `[BTC Setup] BTC_DistrictZero built.` and `PART 1 + 2 + 3 setup complete.`

To rebuild only the underground scene: **Below The City → Part 3 → Rebuild District Zero Scene**.

## 4. Quick test (without playing the missions from the start)
1. Open the `BTC_DistrictZero` scene and press **Play**.
2. **Click the Game window once** first. Otherwise the keyboard does not work.
3. If Mission 4 is not active at that moment, the objectives do not advance. You can still try the mechanics. For the full flow, start with `BTC_MainMenu` → **New Game**.

## 5. What to do in District Zero
| Place | What to do | Key |
|---|---|---|
| Arrival hall | Go to the sleeping robot **Mender M-7** and wake it. Pressing E again switches between "wait / follow". | E |
| Plaza, left | There is an **energy cell** on the shelf. Take it and carry it to the west bridge. | E (take), Left click (throw) |
| Plaza, west edge | Pull the **BRIDGE** lever; the bridge extends over the chasm. | E |
| West island | Put the cell in the node's socket (E) or throw it into the socket. **node_A** is repaired. | E |
| East island | While the Mender follows you, it repairs the faulty node (with sparks) itself. Two Sentinels patrol; stay out of sight. | — |
| North elevator | The platform goes down and up by itself. Use the console on the upper level: **node_C**. | E |
| Core | Once 3 lines are repaired, the barrier lifts. Wake the core from the console. | E |
| Surface elevator | The elevator on the right of the plaza takes you up to Istanbul. Fireworks go off and you win. | — |

**Watch out:**
- When two lines are repaired, security turns back on and the 2 Sentinels next to the core start patrolling.
- If you fall into the chasm, you continue from the last checkpoint.
- When the Mender's battery runs low, it returns to the charging station.

## 6. What changes on the surface? (Dual World)
- **After the delivery:** Istanbul goes dark. Street lamps and neon signs go off, the tram stops, citizens talk about the power cut.
- **When 3 lines are repaired:** the power comes back.
- **When the core wakes up:** fireworks go off over the Bosphorus and festival lights come on. The citizens' lines change.

## 7. Lighting (optional)
With `BTC_DistrictZero` open: Window → Rendering → Lighting → **Generate Lighting**.
