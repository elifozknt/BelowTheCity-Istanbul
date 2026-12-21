# PART 1 — Student Development Guide

The rubric sets two rules: **"Gameplay code, especially NPC and AI logic, must be written by you"** and **"Anything you cannot explain in the demo scores as Missing."**

So the work was split like this:

| Layer | Whose | Files |
|---|---|---|
| Infrastructure: state machine, save, scene transitions, audio, UI, event channels, input reading, editor automation | Ready-made (AI-assisted). **You need to be able to read and explain it.** | `Scripts/Core`, `Save`, `Audio`, `UI`, `Events`, `Input`, `Editor` |
| Gameplay: walking, jumping, driving, entering/exiting, safe exit | **You write it.** The method skeletons and steps are ready. | `PlayerController.cs`, `VehicleController.cs`, `VehicleEnterExit.cs`, `Vehicle.TryGetExitPose` |
| PARTS 2–3: NPC FSM, perception, missions | **You write all of it.** Architecture, interfaces and code review are provided. | — |

Every method marked `TODO(STUDENT)` in the code is yours. You can list them all in the project with `Ctrl+Shift+F → TODO(STUDENT)` (13 in total).

Each section has, in order: **what to do**, **hints**, **acceptance test** and **questions that may come up in the demo**. When you finish a section, make your own Git commit (example: `feat(player): camera-relative movement`). The rubric asks for a "Clean Git history with meaningful commits".

---

## §1 PlayerController (`Scripts/Player/PlayerController.cs`)

### 1.1 Flow (ready)
`Update()` order: `UpdateGrounding → ComputeDesiredPlanarVelocity → Accelerate → RotateTowards → HandleJumpAndGravity → controller.Move(Velocity * dt)`. The horizontal speed is kept in `planarVelocity` and the vertical speed in `verticalVelocity`, separately. This way jumping does not break walking.

### 1.2 TODO 1 — Grounding
`controller.isGrounded` reports the result of the last `Move` call. Compare it with the previous frame to catch the moment of "landing" and fire the `Landed` event. In PART 4 the landing sound and dust VFX listen to this event.

### 1.3 TODO 2 — Camera-relative direction
W should move toward **where the camera is looking**, not toward world +Z. `cameraLook.Yaw` is only the horizontal angle; do not include the pitch, otherwise the character slows down when you look up.
- Acceptance: turn the camera 90°, press W → the character moves forward on screen.
- Acceptance: push the gamepad stick halfway → about half speed.

### 1.4 TODO 3 — Acceleration
`Vector3.MoveTowards` gives constant acceleration; `Lerp` depends on the frame rate. You should be able to explain why you chose MoveTowards. Low acceleration in the air = little air control.

### 1.5 TODO 4 — Rotation
`Mathf.SmoothDampAngle` wraps angles correctly across 359°→0°. If you write it with `Lerp`, the character turns the long way round; explain why.

### 1.6 TODO 5 — Jumping and gravity
- Jump velocity formula: `v = sqrt(2·g·h)`. Since `gravity` is negative here, it is written as `Sqrt(h * -2 * g)`.
- **Coyote time:** allows a jump for a short time after walking off an edge. **Jump buffer:** remembers a jump pressed just before landing. The rubric counts these as "game feel" in the 2D track; in 3D they also clearly improve the feel.
- A small negative velocity while grounded (`groundedStickVelocity`) keeps the character stuck to ramps. If you set it to 0, the character bounces down ramps; try it and watch.
- **Slopes:** Galata has two 14° ramps and 0.25 m steps. `CharacterController.slopeLimit` (45°) and `stepOffset` (0.35 m) are set on the prefab.
- Acceptance: walk and run up and down the ramps; climb the stairs without getting stuck; no jitter when running into the garage wall.

**Demo questions:** Why does `isGrounded` sometimes flicker? Where is `Time.deltaTime` multiplied in, and why? Why did you use a CharacterController and not a Rigidbody?

---

## §2 VehicleController (`Scripts/Vehicles/VehicleController.cs`)

### 2.1 What you need to know
- A **WheelCollider** is not a real cylinder collider; it is a downward raycast with a spring-damper system. Torque is in Newton·meters.
- If the center of mass (`centerOfMassOffset`) is not pulled down, the vehicle rolls over in corners. It is drawn as a yellow sphere in the scene view (Gizmo).
- Rear-wheel drive: `motor` is false on the front wheels and true on the rear wheels. You can try front-wheel drive by changing the `Axles` array in the Inspector.

### 2.2 TODO A — Steering
The maximum angle shrinks as speed increases (`highSpeedSteerFactor`); otherwise the vehicle flips at 100 km/h. With `MoveTowards`, the steering turns gradually rather than instantly when a key is pressed.

### 2.3 TODO B — Throttle / brake / reverse
You are building a single-axis state machine:

| Input | Moving forward | ~0 km/h | Moving backward |
|---|---|---|---|
| W | throttle | throttle | **brake** |
| S | **brake** | reverse | reverse throttle |
| none | engine braking (idle brake) | engine braking (idle brake) | engine braking (idle brake) |

Speed limit: set `motorTorque = 0` when over the limit.
- Acceptance: leave the garage and reach 100+ km/h; stop with S; hold S to reverse; when you release the key the vehicle slowly stops.

### 2.4 TODO C — Handbrake
Runs **after** `ApplyDriveAndBrakes` and overwrites the brake value of the rear wheels. Optional drift: `sidewaysFriction` is a struct, so copy it first, change it, then assign it back. You should be able to explain why you cannot write `wheel.sidewaysFriction.stiffness = x` directly.

### 2.5 TODO D — Downforce
A downward force proportional to speed. Why do we call `AddForce` in `FixedUpdate`?

**Demo questions:** How does a WheelCollider interact with the Rigidbody? Why `FixedUpdate`? Why is the speedometer updated through an event and not every frame?

---

## §3 Entering / exiting a vehicle

### 3.1 TODO F — Find the nearest vehicle (`VehicleEnterExit.FindNearestVehicle`)
`OverlapSphereNonAlloc` does not create a new array every frame, so it produces no garbage. The rubric gives "Find calls every frame" as a bad example at the Basic level. Thanks to the interface (`IDrivable`), the taxi and the van work with the same code.

### 3.2 TODO G — Enter
`TryEnter` can fail (the vehicle is occupied). The mode change is done by `DriverModeSwitcher`: it hides the player, attaches them to the seat, switches the input map and the camera, and publishes the HUD event.

### 3.3 TODO H + E — Exit and safe exit
`Vehicle.TryGetExitPose`: for each exit point in turn, a `CheckCapsule` (is something there?) and a downward `Raycast` (is there ground, and is it not water?) are done. The Gizmos show green capsules on the selected vehicle.
- Acceptance: park the vehicle with its left side against a wall → F → you exit on the right. If both sides are blocked, you cannot exit. You cannot exit above 8 km/h. You cannot exit into the water at the edge of the pier.

**Demo questions:** What is the difference between `CheckCapsule` and `OverlapSphere`? Why is the CharacterController turned off while the player is in the vehicle?

---

## §4 Character model and animation (Mixamo)
1. https://www.mixamo.com → free Adobe account → choose a character → **Download**: FBX for Unity, **With Skin**.
2. Animations: `Idle`, `Walking`, `Running`, `Jump` → each **Without Skin**, with **In Place** ticked.
3. Put the files in `Assets/_BelowTheCity/Models/Characters/`. To keep the raw downloads, use the `_RawMixamo/` subfolder; it is in `.gitignore`.
4. Each FBX → Inspector → **Rig: Humanoid** → Apply. On the animation FBXs: Avatar Definition = *Copy From Other Avatar* (the character's avatar), and **Loop Time** on in the Animation tab (except Jump). The clip names must contain `idle`, `walk`, `run`, `jump`.
5. Menu: **Below The City → Animation → Assign Locomotion Clips (Mixamo)**. The clips are placed in the blend tree; the thresholds are read from the walk/run speeds in `SO_PlayerMotor`.
6. Open the `Player` prefab → delete `Body_Placeholder` and `Facing_Placeholder` under `Visual` → drag the character model under `Visual` → remove the model's Animator → assign the model's avatar as the **Avatar** of the Animator on `Visual`.

> **Mixamo license:** according to Adobe's FAQ, the characters and animations can be used royalty-free in commercial games, but you may not redistribute the raw files on their own. Keep the Git repository **private**. If the repo becomes public, do not keep the FBXs in it, not even in LFS.

## §5 Galata Tower — original Blender model (optional, PART 4 polish)
The `GalataTower_Greybox` in the scene is made of cylinder and cone pieces. For a better model, follow these steps (stylized and original, not an exact copy):
1. Blender → Cylinder (32 sides, r=4.5, h=22) → a balcony ring at the top with **Inset + Extrude**.
2. Windows: select 16 rectangular faces in the upper part → Inset → Extrude −0.2. Give the window faces a separate material slot (for emission).
3. Roof: Cone (32 sides, r=5, h=9) + a small sphere on top.
4. UV: Smart UV Project → a CC0 stone texture from ambientCG (see ASSET_CREDITS).
5. Export: FBX, Apply Transform, +Y Up / −Z Forward. In Unity: Scale Factor 1, Generate Colliders off. Keep the greybox Capsule as the collider.

## §6 Code review checklist (after every TODO)
- [ ] No errors or warnings in the Console.
- [ ] No `Find`, `GetComponent` or `new` in `Update`.
- [ ] No magic numbers: the values live in `SO_PlayerMotor` / `SO_Vehicle_*`.
- [ ] No method longer than 30 lines; split it if it is.
- [ ] The acceptance tests pass and a short video was recorded (for the demo).
- [ ] The commit message says what was done.
- [ ] I can answer "why did I write this line?" for every line.
