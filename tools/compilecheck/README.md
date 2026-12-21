# compilecheck — real compilation and tests without Unity

This folder is used to compile the project **with the real C# compiler (Roslyn, C# 9 — the same language version as Unity 6)** without the Unity Editor, and to run the EditMode tests with **NUnit**. The goal is to catch compile errors and wrong API usage before the code goes into Unity.

| File | What it does |
|---|---|
| `build.sh` | Compiles the Unity API stubs. Then compiles `Scripts` twice: like a player build, then with `UNITY_EDITOR`. Then `Editor` and `Tests` are compiled (same split as the asmdefs) and the tests are run. |
| `stubs/Engine`, `stubs/Editor` | Hand-written signatures of the UnityEngine / UnityEditor / package APIs the project uses. The math types (`Vector3`, `Mathf`, `Quaternion`) and `JsonUtility` really work, so the logic tests produce real results. |
| `audit/Audit.cs` | Lists **every** Unity API symbol the code uses, with the Roslyn semantic model. |
| `audit/verify_api.py` | Compares that list with Unity's real C# sources: UnityCsReference 6000.3, InputSystem, Cinemachine 3, Graphics 6000.3, uGUI+TMP, NavMeshComponents. This verifies that no made-up API got into the stubs. |
| `audit/Lint.cs` | Looks for Unity-specific mistakes: `?.` / `??` on `UnityEngine.Object`, misspelled message signatures such as `OnTriggerEnter`, `StartCoroutine` with a string. |
| `audit/anim_binding_check.py` | Applies the Rocketbox clips to the model with Unity's Generic rules and renders the result (needs assimp JSON output). |
| `audit/PerfLint.cs` | Finds per-frame memory allocations, `GetComponent`/`Find`, LINQ and string concatenation inside `Update`, `LateUpdate`, `OnGUI` and `Tick`. |

Setup (Ubuntu 24.04): `sudo apt install dotnet-sdk-8.0 mono-mcs nunit-console libnunit-cil-dev`

Run (from the repo root): `tools/compilecheck/build.sh`

Limits:
- The stubs cannot check scene, prefab and asset references.
- They cannot test Unity's runtime behaviour.
- They cannot check shader compilation.

For those, use the `Below The City → Build → Validate Project` menu in Unity and the manual playtest list in `Docs/TEST_REPORT.md`.
