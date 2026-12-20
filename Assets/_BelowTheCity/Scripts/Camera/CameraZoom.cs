using BelowTheCity.Input;
using BelowTheCity.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace BelowTheCity.CameraSystem
{
    /// <summary>Mouse wheel / two-finger touchpad scroll changes the third-person camera distance.</summary>
    public sealed class CameraZoom : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CinemachineThirdPersonFollow follow;
        [SerializeField] private Vector2 distanceRange = new Vector2(2.2f, 7.5f);
        [Tooltip("Metres per wheel notch.")]
        [SerializeField, Min(0.01f)] private float step = 0.6f;
        [SerializeField, Min(0.1f)] private float smoothing = 10f;

        private float targetDistance;
        [Tooltip("PART 8: camera distance while aiming a gun (over the shoulder).")]
        [SerializeField, Min(0.5f)] private float aimDistance = 1.7f;
        public bool Aiming { get; set; }

        [Tooltip("Wider view while running (Shift), so the speed is felt.")]
        [SerializeField, Range(0f, 20f)] private float runFovKick = 9f;
        private CinemachineCamera cm;
        private PlayerController player;
        private float baseFov;

        private void Start()
        {
            if (follow != null) targetDistance = follow.CameraDistance;
            cm = GetComponent<CinemachineCamera>();
            if (cm != null) baseFov = cm.Lens.FieldOfView;
            if (input != null) player = input.GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (input == null || follow == null) return;

            float raw = input.Zoom;
            if (Mathf.Abs(raw) > 0.001f)
            {
                // Windows mouse wheels report ±120 per notch, touchpads send many small values.
                float notches = Mathf.Abs(raw) >= 10f ? raw / 120f : raw;
                targetDistance = Mathf.Clamp(targetDistance - notches * step, distanceRange.x, distanceRange.y);
            }

            float goal = Aiming ? Mathf.Min(aimDistance, targetDistance) : targetDistance;
            follow.CameraDistance = Mathf.Lerp(follow.CameraDistance, goal, 1f - Mathf.Exp(-smoothing * 1.5f * Time.deltaTime));

            if (cm == null || player == null) return;
            bool running = !Aiming && player.IsSprinting && player.PlanarSpeed > player.Settings.walkSpeed + 1f;
            cm.Lens.FieldOfView = Mathf.Lerp(cm.Lens.FieldOfView, baseFov + (running ? runFovKick : 0f), 1f - Mathf.Exp(-6f * Time.deltaTime));
        }
    }
}
