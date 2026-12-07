using BelowTheCity.Core;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.CameraSystem
{
    /// <summary>
    /// Rotates the on-foot camera target (yaw/pitch). Cinemachine ThirdPersonFollow follows
    /// this target's position AND rotation, and its built-in obstacle avoidance prevents clipping.
    /// PlayerController reads Yaw to make movement camera-relative.
    /// </summary>
    public sealed class CameraLookController : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraTarget;

        [Header("Sensitivity")]
        [Tooltip("Degrees per mouse-delta unit.")]
        [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
        [Tooltip("Degrees per second at full stick.")]
        [SerializeField, Min(0f)] private float gamepadSensitivity = 160f;

        [Header("Limits")]
        [SerializeField, Range(-89f, 0f)] private float minPitch = -35f;
        [SerializeField, Range(0f, 89f)] private float maxPitch = 70f;

        private float yaw;
        private float pitch = 10f;

        public float Yaw => yaw;
        public Transform CameraTarget => cameraTarget;

        private void Start()
        {
            yaw = transform.eulerAngles.y;
        }

        private void LateUpdate()
        {
            if (input == null || cameraTarget == null) return;

            Vector2 delta = input.Look;
            float scale = GameSettings.MouseSensitivity;
            delta *= input.LookIsMouse ? mouseSensitivity * scale : gamepadSensitivity * scale * Time.deltaTime;

            yaw += delta.x;
            pitch += GameSettings.InvertY ? delta.y : -delta.y;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            cameraTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        public void SetYaw(float newYaw) => yaw = newYaw;
    }
}
