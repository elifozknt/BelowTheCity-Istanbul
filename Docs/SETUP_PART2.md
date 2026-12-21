# PART 2 — Setup (simple steps)

> This code had not yet been compiled in Unity. It passed a syntax check outside Unity (see TEST_REPORT.md). If you see a red error in the Console on first open, send a screenshot.

## 1. Replace the files
1. Close Unity.
2. Extract the ZIP. Copy the `BelowTheCity\Assets\_BelowTheCity` folder inside it.
3. Paste it into `C:\Projeler\BelowTheCity\Assets\` → choose **"Replace the files in the destination"**.
4. (Optional) Copy `Docs`, `README.md` and `PROGRESS.md` to the project root too.

## 2. Open the project
Unity Hub → your project. Wait until compilation finishes (spinning icon at the bottom right).
The **AI Navigation** package must be installed. If not: Window → Package Manager → Unity Registry → AI Navigation → Install.

## 3. Run the setup again
Top menu: **Below The City → Run Full Setup (Part 1 + 2)** → **Build**.
This command:
- Adds new layers: `MinimapIcon`, `MapHidden`
- Creates 3 missions, AI profiles and NPC prefabs
- Bakes the NavMesh for Istanbul and the Metro (automatically)
- Rebuilds the `BTC_MainMenu`, `BTC_Istanbul` and **`BTC_Metro`** scenes

It can take a few minutes. When it finishes, the Console should show `[BTC Setup] PART 1 + 2 setup complete.`

## 4. Lighting (optional but nice)
For both `BTC_Istanbul` and `BTC_Metro`: Window → Rendering → Lighting → **Generate Lighting**.

## 5. Play
`BTC_MainMenu` → Play → **New Game**. You start in the garage; a phone message gives you the first mission.

## Camera with a touchpad
- Sliding a finger on the touchpad turns the camera like a mouse.
- The **arrow keys** also turn the camera. Use them if the touchpad does not work while you hold WASD.
- **Two-finger scrolling** zooms the camera in and out.
- **Camera auto follow** (on/off in Settings): if you do not touch the camera while walking, it slowly turns behind you.
- The Windows "turn off the touchpad while typing" feature may stop the touchpad while you hold WASD:
  **Settings → Bluetooth & devices → Touchpad → Touchpad sensitivity → "Most sensitive"**. On most laptops this option removes the delay while typing.
- The **Mouse Sensitivity** in the Settings menu also applies to the touchpad.
