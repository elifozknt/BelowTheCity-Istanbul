# Technical Architecture

## Folders (`Assets/_BelowTheCity`)
```
Scenes/            BTC_MainMenu, BTC_Istanbul (generated), BTC_DistrictZero (PART 3)
Scripts/
  Core/            GameManager, GameStateMachine, WorldStateManager, SceneTransitionManager, GameBootstrap, GameSettings
  Events/          EventChannelSO<T> + Void/Float/Int/Bool/String channels
  Interfaces/      IInteractable, IDamageable, IDrivable
  Input/           PlayerInputReader (the single Input System access point)
  Camera/          CameraLookController, CameraModeSwitcher
  Player/          PlayerController*, PlayerMotorSettings, PlayerAnimatorBridge, PlayerSpawner
  Vehicles/        VehicleController*, Vehicle, VehicleEnterExit*, DriverModeSwitcher, WheelVisual, VehicleEngineAudio, VehicleSettings
  UI/              MainMenu, Pause, Settings, Credits, EndScreen, SpeedometerHUD
  Audio/           AudioManager, AudioMath
  Save/            SaveManager, SaveData, SaveSerializer
  World/           WaypointLoopMover, NeonFlicker, SurfacePowerReactor
  Debug/           DevQuickSave (namespace DevTools)
Editor/            One-click setup (BTCSetupMenu → AssetFactory → Scene builders)
Settings/          Input actions, Volume profile, Lighting settings
Tests/EditMode/    15 unit tests
Resources/         BTC_Bootstrap.prefab (generated)
(*) = contains student TODOs
```
Asmdefs: `BelowTheCity.Runtime`, `BelowTheCity.Editor`, `BelowTheCity.Tests.EditMode`.

## Services and lifecycle
`GameBootstrap` (`RuntimeInitializeOnLoadMethod.BeforeSceneLoad`) creates the `Resources/BTC_Bootstrap` prefab before the scene loads and marks it `DontDestroyOnLoad`. So the services are ready whichever scene Play is pressed in:

```mermaid
flowchart LR
  Boot[BTC_Bootstrap] --> GM[GameManager]
  Boot --> WS[WorldStateManager]
  Boot --> SM[SaveManager]
  Boot --> ST[SceneTransitionManager]
  Boot --> AM[AudioManager]
  GM -- StateChanged --> Input[PlayerInputReader]
  GM -- StateChanged --> Pause[PauseMenu] & End[EndScreen]
  GM --> ST
  GM --> SM --> WS
  WS -- SurfacePowerChanged --> Reactor[SurfacePowerReactor]
```

## Game state
`GameStateMachine` is a plain C# class and is unit tested. Allowed transitions:
`Boot→{MainMenu,Loading,Playing}` · `MainMenu→Loading` · `Loading→{Playing,MainMenu}` · `Playing→{Paused,GameOver,Victory,Loading}` · `Paused→{Playing,Loading}` · `GameOver/Victory→Loading`.
`GameManager` ties a side effect to each state: `timeScale` (Paused/GameOver/Victory = 0), cursor lock (Playing only) and scene flow.

## Player ↔ vehicle
```mermaid
sequenceDiagram
  participant In as PlayerInputReader
  participant EE as VehicleEnterExit (student)
  participant V as Vehicle (IDrivable)
  participant DM as DriverModeSwitcher
  In->>EE: EnterVehiclePressed (F)
  EE->>V: TryEnter(player)
  V->>V: VehicleController.SetDriven(true)
  EE->>DM: EnterDrivingMode(vehicle)
  DM->>In: SetMode(Driving)  (Player map off, Vehicle map on)
  DM->>DM: CameraModeSwitcher.SetVehicle, EVT_PlayerDriving=true
```
The HUD only listens to event channels (`EVT_VehicleSpeedKmh` is published with a 0.5 km/h threshold). It holds no reference to vehicle code.

## Dual World Energy System (foundation ready in PART 1)
- State: `WorldStateData` (flags, repaired nodes, `surfacePowerRestored`), kept across scene changes and written to the save.
- Written by: the energy nodes in District Zero → `WorldStateManager.RepairEnergyNode(id)` (PART 3).
- Read by: `SurfacePowerReactor` components on the surface (lights, metro doors, tram), NPC routines and mission conditions in PARTS 2–3.

## Save
`persistentDataPath/btc_save_0.json`, atomic write (first `.tmp`, then move). A version field rejects incompatible saves. Load flow: `ContinueGame → WorldState.Restore → SetPendingLoad → scene loads → PlayerSpawner.TryConsumePendingLoad`.

## Rules
- In gameplay code, `Find*`/`GetComponent` are called only in `Awake`/`OnEnable`, never in `Update`.
- Tunable values live in ScriptableObjects or `[SerializeField]` fields.
- Systems are connected through events or interfaces; the UI holds no direct references to game objects.
- Namespace `BelowTheCity.*`. No namespace that clashes with Unity names such as `Debug`, `Input` or `Camera`.

## PART 2 — AI
```
NPC = NPCMotor (NavMeshAgent, stuck recovery, speed→animation)
    + NPCPerception (vision cone, LOS raycast, listening to NoiseSystem)
    + Brain (CivilianBrain / SentinelBrain) → StateMachine → small state classes
```
```mermaid
stateDiagram-v2
  [*] --> Patrol
  Patrol --> Idle: reached point
  Idle --> Patrol: wait over
  Patrol --> Investigate: noise / brief sighting / team alert
  Investigate --> Return: area clear
  Return --> Patrol
  Patrol --> Chase: suspicion 100%
  Investigate --> Chase: seen (suspicion ≥ 50%)
  Chase --> Capture: in range
  Capture --> Chase: escaped
  Chase --> Search: lost sight (2 s)
  Search --> Return: time up
  Search --> Chase: seen
```
Civilian: `Idle ⇄ Wander → Return`, `Observe` (watches the player), `React` (horn, thrown box, fast car → flees), `Interact` (talk with E / missions).

## PART 2 — Missions
`MissionDatabase` (SO) → `MissionDefinition` (SO) → `ObjectiveDefinition` (ReachLocation, Interact, EnterVehicle, Scan, EnterScene).
Game objects only call `MissionEvents.Report(type, id)`; `MissionManager` (on the Bootstrap, across scenes) matches them and writes progress to `WorldStateData` (stored with the save). Named `MissionTarget` locations are used for the GPS, the marker and the light pillar.

## PART 2 — HUD and map
Minimap: orthographic camera → `RT_Minimap` → round minimap + full-screen map (M). Icons and the GPS line are on the `MinimapIcon` layer; the main camera does not see them. Ceilings are on the `MapHidden` layer; the minimap sees below them. GPS: `NavMesh.CalculatePath`, twice per second.

## PART 3 — Dual World Energy System
```
EnergyNode (node_A/B/C) --Repair()--> WorldStateManager.RepairEnergyNode --> EnergyChanged / SurfacePowerChanged
        \--> MissionEvents.Report(PowerNode, id)                              |
EnergySocket (physics)   MenderBrain (AI)   Console (E)                       v
                                                      WorldConditionActivator (surface: lamps, neon, tram, fireworks)
                                                      SentinelPowerLink (core guards)  EnergyCore (barrier)
```
- `WorldCondition` is pure data + logic (flag, forbidden flag, surface power, node count) and is unit tested. Scene objects only listen to events; they do not query every frame.
- The state is stored with the save in `WorldStateData`, so it still applies after returning to Istanbul.
- `MissionManager.AdvanceAndSkipSatisfied`: nodes repaired out of order are skipped automatically when their turn comes.

## PART 3 — Mender
```mermaid
stateDiagram-v2
  [*] --> Idle: asleep
  Idle --> Follow: wake with E
  Follow --> NavigateToFault: faulty node nearby (Mender mode)
  NavigateToFault --> Repair: reached repair point
  Repair --> Follow: node repaired
  Follow --> Recharge: battery < 15%
  Recharge --> Follow: battery full
  Follow --> Idle: "wait" with E
```
An `Offline` state was added to the Sentinel: without power, vision/hearing/alerts are off and its vision light goes dark.

## PART 3 — Finale
`EnergyCore` → `CoreActivated` flag → ring speeds up + explosion → `CityLightWave` (delayed by distance). The last objective of Mission 5 is `EnterScene Istanbul` → `MissionManager.AllMissionsCompleted` → `CampaignEnding` (6 s message) → victory channel → `GameManager` → Victory screen.

## PART 4 — Audio, feedback, quality, build
```
Game events ──► GameAudioDirector (Bootstrap) ──► Sfx.Play(id, pos) ──► AudioManager voice pool (16, 3D)
  NoiseSystem (footsteps, landing, impact, scanner)   │                  ▲
  GameNotifications, MissionManager, GameManager      └─ CameraShake ────┘ (Cinemachine Impulse)
  WorldStateManager (line repair, core, Mender)
SceneAudio (scene) ── WorldCondition rules ──► AudioManager.PlayMusic / PlayAmbience (crossfade)
AudioLibrary (Resources SO) ◄── tools/gen_audio.py output (wired by the setup)
```
- **Audio channels:** with BTC_Mixer present they work in dB. Without it, `ChannelGain` is applied directly to the source volume, so the 4 sliders always work.
- **Quality:** `GraphicsQuality` → `QualityPreset.For(level)` (pure data, tested) → URP asset (build only) + camera post-processing + LOD bias.
- **Measurement:** `PerformanceOverlay` (F2/F10) → `FrameStats` (pure, tested) → CSV.
- **Visuals:**
  - `BoxMeshLibrary`: unit cubes with UVs in meters; sub-assets created during setup.
  - `BTCAssetFactory.Part4`: binds textures to materials; `SurfaceScroll` scrolls the water with a MaterialPropertyBlock.
- **ScenePolish:** runs before every scene is saved. Adds audio rules, impulse listeners, loop sounds, water, the light shadow budget and culling distances.
- **BuildTools:** `Validate` (project + 4 scenes), build from the menu and the command line, `build_report.txt`.
- **tools/compilecheck:** compiling, testing, API verification and lint without Unity.
