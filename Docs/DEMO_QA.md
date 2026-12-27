# Live demo — likely code questions and short answers

Rubric: "a feature you cannot explain in the demo is scored as Missing." Each answer names the file to open.

### NPC & AI
1. **How does the FSM work?**
   - `AI/StateMachine.cs`: every state is an `IState` (`Enter/Tick/Exit`); `ChangeState` calls `Exit` first, then `Enter`, and resets `TimeInState`.
   - The brain classes (`SentinelBrain`, `CivilianBrain`, `MenderBrain`) make the decisions; the state classes stay small.
   - This logic is unit tested (`StateMachineTests`).
2. **How does a Sentinel see the player?**
   - `NPCPerception.CheckSight` makes three checks: distance ≤ `viewDistance`, angle ≤ `viewAngle/2`, and a `Physics.Linecast` from the eyes to the player does not hit a wall (LOS).
   - When the player is seen, the suspicion meter fills; at 100% it switches to Chase.
3. **Hearing?**
   - `NoiseSystem.Emit` publishes every noise (footsteps, landing, thrown box, horn, scanner) with a radius.
   - `NoiseSystem.CanHear` checks distance ≤ radius × hearing multiplier (unit tested). A Sentinel that hears a noise switches to Investigate.
   - `AlertNetwork` passes the alert on to other nearby Sentinels.
4. **Why don't NPCs get stuck?**
   - `NPCMotor.DetectStuck`: after 1.5 s without movement it samples a new target and recalculates the path.
   - The `UnstuckCount` counter shows on the F3 label.
5. **What does the Mender do differently?** It is an ally with 5 states: Idle, Follow, NavigateToFault, Repair, Recharge.
   - It finds a fault near the player through `EnergyNode.FaultRegistry` and repairs it.
   - When its battery is low it goes to recharge (`MenderStates.cs`).

### Player, camera, physics
6. **Why a CharacterController?** `stepOffset` and `slopeLimit` come ready for stairs and ramps. Coyote time and the jump buffer are in `PlayerController`.
7. **Why doesn't the camera go through walls?** On foot, `CinemachineThirdPersonFollow.AvoidObstacles`; in a vehicle, `CinemachineDeoccluder`. The player and water layers are excluded from this check.
8. **Physics interactions?**
   - `EnergyCell` is a Rigidbody: it can be picked up and thrown; it locks in place when it enters the `EnergySocket` trigger.
   - `MovingPlatform` is kinematic and moves the CharacterController on top of it by the same amount.
   - Vehicles use `WheelCollider`.

### Architecture
9. **How do systems talk without knowing each other?**
   - ScriptableObject event channels (`Events/*ChannelSO`), C# events and `MissionEvents.Report(type, id)`.
   - Example: the audio code never touches game code; `GameAudioDirector` listens to events and plays sounds.
10. **How does Dual World work?**
    - `WorldStateManager` keeps the repaired nodes and flags (written to the save).
    - `WorldCondition` is pure data: flag, forbidden flag, power state and minimum node count (unit tested).
    - `WorldConditionActivator` updates the surface lights and the tram only when an event arrives.
11. **Is the save system safe?** `SaveManager` writes to a `.tmp` file first, then replaces the real file; if writing is cut off, the old save is not corrupted. The JSON round trip is tested.
12. **Do missions come from data?** Yes: `MissionDefinition` (ScriptableObject) holds the objectives and `MissionManager` matches them. Nodes repaired out of order are skipped automatically with `MissionLogic.IsAlreadySatisfied`.
    - The two dragon steps of chapter 3 are `optional`: `MissionLogic.FindMatch` looks past them, so walking into the metro is always possible. `DragonGuide` (an `ObjectiveGuide`) gives the text and the marker of the next generator.

### UI, audio, performance
13. **Does the HUD update every frame?** No. Mission, health and speed update through events. Only fading effects and the 5 Hz distance text run per frame.
14. **3D sound?** `AudioManager` uses a pool of 16 voices; `Sfx.Play(id, position)` is a one-line call. The engine, horn, spark and elevator loops use `spatialBlend = 1`.
15. **How did you measure performance?**
    - The F2 counter reads draw call and batch counts with ProfilerRecorder. F10 measures for 30 s and writes a CSV (average and 1% low FPS); `FrameStats` is unit tested.
    - There are also Profiler screenshots (`Docs/BUILD.md` section C).
16. **Which optimizations are there?**
    - Static batching, SRP Batcher and GPU instancing.
    - No shadows on point lights; per-layer culling distances.
    - Quality presets; code without per-frame allocations (checked by an automatic lint).
17. **Where do the assets come from?** Textures and sounds were generated in the project with Python (`tools/gen_textures.py`, `tools/gen_audio.py`, CC0). No ready-made template (`Docs/ASSET_CREDITS.md`).
