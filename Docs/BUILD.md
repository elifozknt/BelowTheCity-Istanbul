# Standalone build and performance evidence

Without a build, the rubric gives the "Build & performance" criterion **0 points**. This document walks through the build and the Profiler evidence step by step.

## A. Build from the menu (easiest)
1. `Below The City → Build → Validate Project` → must show **0 errors**.
2. `Below The City → Build → Windows (64-bit)` (`macOS` on a Mac).
   - Validation runs again first. If there is an error, the build does not start and the failing check is printed.
   - Build location: `Builds/Windows/BelowTheCity.exe`. `Builds/` is not committed (`.gitignore`).
   - Report: `Builds/Windows/build_report.txt`. It contains the result, error/warning counts, size, duration, steps and the validation list.
3. Run the build and check:
   - Does the main menu open?
   - New Game → garage → does the van work?
   - Does the Esc menu open?
   - Settings → does changing Graphics Quality change the image?
   - Does F2 show the FPS counter?

> A Windows build needs the **Windows Build Support (Mono)** module in Unity Hub. It is installed by default. If not: Unity Hub → Installs → 6.3 → ⚙ → Add modules.

## B. Build from the command line
Open PowerShell in the project folder and adjust the Unity version path to yours:
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe" -batchmode -quit -projectPath . `
  -executeMethod BelowTheCity.EditorTools.BuildTools.BuildWindowsBatch -logFile Builds\unity_build.log
echo $LASTEXITCODE   # 0 = success
```
Validation only: `-executeMethod BelowTheCity.EditorTools.BuildTools.ValidateBatch`

> Close the Unity Editor before running this command. The same project cannot be open twice.

## C. Profiler evidence (rubric 10b)
1. In Build Settings, tick **Development Build** and **Autoconnect Profiler**. The menu build keeps these off; for the measurement use Unity's `File → Build Profiles` window.
2. Open the build. In `Window → Analysis → Profiler` the player connects automatically.
3. Play for 30 seconds in each of these three scenes and take a measurement with **F10** in each:
   - Driving to Karaköy in Istanbul
   - A Sentinel chase in the metro
   - The District Zero plaza
4. Keep as evidence:
   - A screenshot of the Profiler CPU timeline
   - The `benchmark_*.csv` files made by F10. The full path is written in `Player.log` on the `[BTC] Benchmark` line; the folder is usually `AppData\LocalLow\BelowTheCity Team\...`.
   - Write the results in the "Performance measurements" table in `Docs/TEST_REPORT.md`.

### Targets
| Metric | Target (High, 1080p) | If it drops |
|---|---|---|
| Average FPS | ≥ 60 | Switch quality to Medium. If the problem stays, check `ScenePolish.LightBudget` and the shadow distance. |
| 1% low FPS | ≥ 40 | Look at the GC Alloc column in the Profiler. The code should not allocate memory every frame (`tools/compilecheck/audit/PerfLint.cs` checks this). |
| Batches | < 1,500 | Static batching must be on (Player Settings). The setup turns on the SRP Batcher. |

## D. Common problems
| Symptom | Fix |
|---|---|
| "URP asset assigned" error | Drag `PC_RPAsset` into `Project Settings → Graphics → Default Render Pipeline`. |
| "TextMeshPro essentials" error | `Window → TextMeshPro → Import TMP Essential Resources` |
| No sound in the build | `Validate Project` must pass the "Audio library" check. If it does not, run Full Setup again. |
| Pink materials | URP is not active. Check the Graphics settings. |
| NPCs do not walk in the build | If Validate shows a NavMesh warning, rebuild that scene with `Part 2 → Rebuild ...`. |
