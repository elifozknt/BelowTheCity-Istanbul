# PART 1 — Setup (steps in the Unity Editor)

> This package was prepared **without opening the Unity Editor**. The code passed a syntax check but had not yet been compiled or run in Unity. Check the Console on first open; if you see errors, see the "Known risks" section in `PROGRESS.md`.

## 1. Create the project
1. Unity Hub → **New project** → Unity **6.3 LTS** → template **Universal 3D** (URP) → name: `BelowTheCity`.
2. Close the project. Copy the contents of this ZIP (`Assets/_BelowTheCity`, `Docs/`, `README.md`, `PROGRESS.md`, `.gitignore`, `.gitattributes`, `.git/`) to the project root. They must sit next to `Assets/`, `Packages/` and `ProjectSettings/` in the root folder.
3. Open the project from Unity Hub.

## 2. Packages (Window → Package Manager → Unity Registry)
| Package | Note |
|---|---|
| Input System | Usually installed with the Universal 3D template. If the installer asks to "enable backends", say **Yes** (the Editor restarts). |
| Cinemachine (3.x) | Required. **Do not install** 2.x: the code uses the `Unity.Cinemachine` (v3) API. |
| AI Navigation | For PART 2 (NavMeshSurface); install it now. |
| ProBuilder | The rubric says "ProBuilder, Terrain or modular assets"; to be used for scene improvements in PART 2. |
| Test Framework | Comes with the template (for EditMode tests). |

**Project Settings → Player → Active Input Handling** = `Input System Package (New)` (or `Both`).

## 3. TextMeshPro
**Window → TextMeshPro → Import TMP Essential Resources**. The setup tool does not run until this step is done (a dialog warns you).

## 4. Audio Mixer (manual, ~2 min)
Unity offers no public API for creating an AudioMixer from code.
1. `Assets/_BelowTheCity/Audio` → right click → **Create → Audio Mixer** → name: `BTC_Mixer`.
2. In the Audio Mixer window, add 3 groups under Master: `Music`, `SFX`, `Environment`.
3. Right click the Volume of each group (including Master) → **Expose to script**.
4. In the Exposed Parameters list, rename them **exactly** to: `MasterVolume`, `MusicVolume`, `SFXVolume`, `EnvironmentVolume`.
5. Run the setup again (step 5). The Bootstrap prefab connects the mixer automatically.

> Without the mixer the game still runs: the Master volume is set through `AudioListener.volume`, and the other sliders have no effect.

## 5. One-click setup
**Menu: Below The City → Part 1 → Run Full Setup**

This command creates or refreshes:
- Layers: Player, Vehicle, Interactable, NPC, Water, Ground · Tag: Vehicle
- ScriptableObjects: `SO_PlayerMotor`, `SO_Vehicle_Van`, `SO_Vehicle_Taxi`, 4 event channels
- ~45 URP Lit **placeholder** materials, a sunset Skybox, a Volume Profile (Bloom, ACES, Color Adjustments, White Balance, SMH, Vignette), Lighting Settings
- Prefabs: `Resources/BTC_Bootstrap`, `Player`, `Vehicle_DeliveryVan`, `Vehicle_Taxi`
- `AC_Player` Animator (Speed blend tree + Jump)
- Scenes: `BTC_MainMenu`, `BTC_Istanbul` · Build Settings (0: MainMenu, 1: Istanbul)

The command can be run again. The scenes are rebuilt **from scratch** each time; keep any scene edits you make by hand in separate prefabs.

## 6. Light baking
With `BTC_Istanbul` open: **Window → Rendering → Lighting → Generate Lighting** (GPU lightmapper; the first bake can take a few minutes). Reflection Probes are baked too. Lightmap output is in `.gitignore`; it is re-baked on every machine.

## 7. SSAO
Screen Space Ambient Occlusion is usually on in the PC Renderer of the Universal 3D template. Check: `Assets/Settings/PC_Renderer` (or the project's URP Renderer asset) → Renderer Features → if **Screen Space Ambient Occlusion** is missing, add it with **Add Renderer Feature**.

## 8. Test
1. `BTC_Istanbul` → Play. You start in the garage. **Until the student TODOs are filled in, the character does not walk and the vehicle does not move.** Camera rotation, the pause menu and settings work.
2. `Window → General → Test Runner → EditMode → Run All` (15 tests).
3. `BTC_MainMenu` → Play → New Game → Istanbul loads.

For quick testing, F5 saves and F9 continues from the save (Editor/Development build only).
