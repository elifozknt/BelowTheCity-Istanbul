using BelowTheCity.Core;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.CameraSystem
{
    /// <summary>
    /// Rotates the on-foot camera target (yaw/pitch). Cinemachine ThirdPersonFollow follows
    /// this target's position AND rotation, and its built-in obstacle avoidance prevents clipping.
    ///
    /// Three ways to look around (any combination):
    ///   • Mouse / laptop touchpad (delta)
    ///   • Gamepad right stick (rate)
    ///   • Arrow keys (rate) - handy on a touchpad while holding WASD
    /// Plus "auto camera": when you walk without touching the camera, it slowly swings behind you.
    /// </summary>
    public sealed class CameraLookController : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraTarget;

        [Header("Sensitivity")]
        [Tooltip("Degrees per mouse-delta unit (touchpad uses the same path).")]
        [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
        [Tooltip("Degrees per second at full stick.")]
        [SerializeField, Min(0f)] private float gamepadSensitivity = 160f;
        [Tooltip("Degrees per second while an arrow key is held.")]
        [SerializeField, Min(0f)] private float keySensitivity = 110f;

        [Header("Limits")]
        [SerializeField, Range(-89f, 0f)] private float minPitch = -35f;
        [SerializeField, Range(0f, 89f)] private float maxPitch = 70f;

        [Header("Auto camera (follow behind)")]
        [Tooltip("Seconds without manual look input before the camera starts to recenter.")]
        [SerializeField, Min(0f)] private float recenterDelay = 1.2f;
        [SerializeField, Min(0f)] private float recenterSpeed = 80f;
        [Tooltip("Only recenter while moving faster than this (m/s).")]
        [SerializeField, Min(0f)] private float recenterMinSpeed = 1.2f;
        [Tooltip("Do not recenter if the character faces more than this away from the camera (walking toward the camera).")]
        [SerializeField, Range(30f, 180f)] private float recenterMaxAngle = 110f;
        [SerializeField] private float defaultPitch = 10f;

        private float yaw;
        private float pitch;
        private float lastManualLookTime;
        private Vector3 lastBodyPosition;

        public float Yaw => yaw;
        public Transform CameraTarget => cameraTarget;

        private void Start()
        {
            yaw = transform.eulerAngles.y;
            pitch = defaultPitch;
            lastBodyPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (input == null || cameraTarget == null) return;
            float dt = Time.deltaTime;
            float scale = GameSettings.MouseSensitivity;

            Vector2 delta = input.Look;
            delta *= input.LookIsMouse ? mouseSensitivity * scale : gamepadSensitivity * scale * dt;
            delta += input.LookKeys * (keySensitivity * scale * dt);

            if (delta.sqrMagnitude > 0.0001f) lastManualLookTime = Time.time;

            yaw += delta.x;
            pitch += GameSettings.InvertY ? delta.y : -delta.y;

            AutoRecenter(dt);

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cameraTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        private void AutoRecenter(float dt)
        {
            Vector3 moved = transform.position - lastBodyPosition;
            lastBodyPosition = transform.position;
            if (dt <= 0f || !GameSettings.AutoCamera) return;
            if (Time.time - lastManualLookTime < recenterDelay) return;

            moved.y = 0f;
            if (moved.magnitude / dt < recenterMinSpeed) return;

            float bodyYaw = transform.eulerAngles.y;
            if (Mathf.Abs(Mathf.DeltaAngle(yaw, bodyYaw)) > recenterMaxAngle) return;

            yaw = Mathf.MoveTowardsAngle(yaw, bodyYaw, recenterSpeed * dt);
            pitch = Mathf.MoveTowards(pitch, defaultPitch, recenterSpeed * 0.25f * dt);
        }

        public void SetYaw(float newYaw)
        {
            yaw = newYaw;
            lastBodyPosition = transform.position;
        }
    }
}
