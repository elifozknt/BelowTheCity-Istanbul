# PART 4 — Setup (simple steps)

> The code was compiled outside Unity with the real compiler and 43 tests passed (see `TEST_REPORT.md`). Still, check the Console on first open in Unity. If there is a red error, send a screenshot.

## 1. Replace the files
1. Close Unity.
2. Extract the ZIP. Copy the `BelowTheCity\Assets\_BelowTheCity` folder inside it.
3. Paste it into `C:\projeler\EG6-Istanbul\Assets\` and choose **"Replace the files in the destination"**.
   - New folders: `Art\Textures` (textures) and `Audio\Music`, `Audio\Ambience`, `Audio\SFX` (sounds).
4. Copy `Docs`, `tools`, `README.md` and `PROGRESS.md` to the `C:\projeler\EG6-Istanbul\` root. They are needed for the submission.

## 2. Open the project
Open the project from Unity Hub. On first open, 22 textures and 43 audio files are imported. This can take a few minutes.

## 3. Run the setup
**Below The City → Run Full Setup (All Parts)** → **Build**
- Textures are bound to materials. Normal maps are marked as "Normal map" automatically.
- The audio library `Resources/BTC_AudioLibrary` is created. Music is set to streaming, effects to mono.
- URP settings are applied: SRP Batcher, 110 m shadows.
- 4 scenes are rebuilt: music, ambience, camera shake and water animation are added.

When it finishes, the Console should show `Full setup (PART 1-4) complete`.

## 4. Validate the project
**Below The City → Build → Validate Project**
- You should see `0 errors`.
- `warn` lines do not stop the build. Example: a warning if the NavMesh was not baked.

## 5. Lighting (recommended)
For every game scene: `Window → Rendering → Lighting → Generate Lighting`. Istanbul can take a few minutes.

## 6. Play and try
`BTC_MainMenu` → Play → **New Game**. Click the game window once.

| Key | New |
|---|---|
| **F2** | FPS / draw call counter |
| **F10** | 30-second performance measurement. The result is shown on screen and a CSV file is saved. |
| Settings | Graphics quality (Low/Medium/High), Camera Shake, FPS counter |

The full path of the CSV file is written to the Console (to `Player.log` in a build). It is usually under `C:\Users\<your name>\AppData\LocalLow\BelowTheCity Team\...`.

## 7. Make a build
Detailed guide: `Docs/BUILD.md`. In short:
1. **Below The City → Build → Windows (64-bit)**
2. When it finishes, the `Builds\Windows\` folder opens. Run `BelowTheCity.exe`.
3. The `build_report.txt` file in the same folder is your submission evidence.
