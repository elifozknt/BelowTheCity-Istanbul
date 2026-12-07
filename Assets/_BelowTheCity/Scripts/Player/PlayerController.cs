using System;
using BelowTheCity.CameraSystem;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>
    /// Third-person CharacterController movement.
    ///
    /// ┌──────────────────────────────────────────────────────────────────────────┐
    /// │ STUDENT-OWNED GAMEPLAY CODE (rubric: "Gameplay code must be written by   │
    /// │ you"). The plumbing (fields, events, Update order, Teleport) is ready.   │
    /// │ Fill every method marked TODO(STUDENT) following                          │
    /// │ Docs/STUDENT_GUIDE_PART1.md §1. Until then the player stands still but   │
    /// │ the project compiles and runs.                                            │
    /// └──────────────────────────────────────────────────────────────────────────┘
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMotorSettings settings;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CameraLookController cameraLook;

        private CharacterController controller;

        // --- runtime state (read these in your TODO methods) ---
        private Vector3 planarVelocity;      // world-space XZ velocity
        private float verticalVelocity;      // Y velocity
        private bool isGrounded;
        private float lastGroundedTime = float.NegativeInfinity;
        private float lastJumpPressedTime = float.NegativeInfinity;
        private float turnVelocity;          // ref value for Mathf.SmoothDampAngle
        private bool controlEnabled = true;

        public Vector3 Velocity => planarVelocity + Vector3.up * verticalVelocity;
        public float PlanarSpeed => planarVelocity.magnitude;
        public bool IsGrounded => isGrounded;
        public bool IsSprinting { get; private set; }
        public PlayerMotorSettings Settings => settings;

        /// <summary>Raise when a jump actually starts (animation, audio listen to this).</summary>
        public event Action Jumped;
        /// <summary>Raise on the frame the player touches the ground after being airborne.</summary>
        public event Action Landed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            if (input != null) input.JumpPressed += OnJumpPressed;
        }

        private void OnDisable()
        {
            if (input != null) input.JumpPressed -= OnJumpPressed;
        }

        private void OnJumpPressed() => lastJumpPressedTime = Time.time;

        private void Update()
        {
            if (!controlEnabled || settings == null || input == null || !controller.enabled) return;

            float dt = Time.deltaTime;

            UpdateGrounding();
            Vector3 desired = ComputeDesiredPlanarVelocity();
            planarVelocity = Accelerate(planarVelocity, desired, dt);
            RotateTowards(desired, dt);
            HandleJumpAndGravity(dt);

            controller.Move(Velocity * dt);
        }

        // =====================================================================
        // TODO(STUDENT) 1 — Grounding
        // Guide §1.2. Steps:
        //   a) bool wasGrounded = isGrounded;  isGrounded = controller.isGrounded;
        //   b) if grounded: lastGroundedTime = Time.time;
        //   c) if (!wasGrounded && isGrounded) -> Landed?.Invoke();
        // =====================================================================
        private void UpdateGrounding()
        {
            isGrounded = controller.isGrounded; // placeholder: replace with the full version
        }

        // =====================================================================
        // TODO(STUDENT) 2 — Camera-relative target velocity
        // Guide §1.3. Steps:
        //   a) Vector2 move = input.Move; clamp its magnitude to 1.
        //   b) Build a yaw-only rotation from cameraLook.Yaw
        //      (Quaternion.Euler(0, yaw, 0)) and rotate (move.x, 0, move.y) by it.
        //   c) IsSprinting = input.SprintHeld && move.sqrMagnitude > 0.01f;
        //   d) speed = IsSprinting ? settings.runSpeed : settings.walkSpeed;
        //   e) return direction * speed * move.magnitude;   (analog stick = partial speed)
        // =====================================================================
        private Vector3 ComputeDesiredPlanarVelocity()
        {
            return Vector3.zero;
        }

        // =====================================================================
        // TODO(STUDENT) 3 — Acceleration
        // Guide §1.4. Use settings.groundAcceleration when grounded, else airAcceleration.
        //   return Vector3.MoveTowards(current, target, accel * dt);
        // =====================================================================
        private Vector3 Accelerate(Vector3 current, Vector3 target, float dt)
        {
            return current;
        }

        // =====================================================================
        // TODO(STUDENT) 4 — Face the movement direction
        // Guide §1.5. If desired.sqrMagnitude > 0.01:
        //   targetYaw = Mathf.Atan2(desired.x, desired.z) * Mathf.Rad2Deg;
        //   yaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetYaw,
        //                               ref turnVelocity, settings.rotationSmoothTime);
        //   transform.rotation = Quaternion.Euler(0, yaw, 0);
        // =====================================================================
        private void RotateTowards(Vector3 desired, float dt)
        {
        }

        // =====================================================================
        // TODO(STUDENT) 5 — Jump (with coyote time + jump buffer) and gravity
        // Guide §1.6. Steps:
        //   a) bool buffered = Time.time - lastJumpPressedTime <= settings.jumpBufferTime;
        //      bool coyote   = Time.time - lastGroundedTime   <= settings.coyoteTime;
        //   b) if (buffered && coyote):
        //        verticalVelocity = Mathf.Sqrt(settings.jumpHeight * -2f * settings.gravity);
        //        lastJumpPressedTime = lastGroundedTime = float.NegativeInfinity;  (consume)
        //        Jumped?.Invoke(); return;
        //   c) if (isGrounded && verticalVelocity < 0) verticalVelocity = settings.groundedStickVelocity;
        //      else verticalVelocity += settings.gravity * dt;
        //   d) clamp: verticalVelocity = Mathf.Max(verticalVelocity, -settings.maxFallSpeed);
        //   Slopes: CharacterController.slopeLimit (prefab, 45°) and stepOffset (0.35 m)
        //   already block too-steep walls; the stick velocity keeps you glued on ramps.
        // =====================================================================
        private void HandleJumpAndGravity(float dt)
        {
            if (isGrounded && verticalVelocity < 0f) verticalVelocity = -2f; // placeholder
            else verticalVelocity += -20f * dt;                               // placeholder
        }

        // ---------------- Plumbing (provided) ----------------

        /// <summary>Safe teleport: CharacterController must be disabled while moving the transform.</summary>
        public void Teleport(Vector3 position, Quaternion rotation)
        {
            bool wasEnabled = controller.enabled;
            controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            controller.enabled = wasEnabled;
            planarVelocity = Vector3.zero;
            verticalVelocity = 0f;
            if (cameraLook != null) cameraLook.SetYaw(rotation.eulerAngles.y);
        }

        /// <summary>Used by DriverModeSwitcher when entering/leaving vehicles and by cutscenes.</summary>
        public void SetControlEnabled(bool value)
        {
            controlEnabled = value;
            if (!value)
            {
                planarVelocity = Vector3.zero;
                verticalVelocity = 0f;
                IsSprinting = false;
            }
        }
    }
}
