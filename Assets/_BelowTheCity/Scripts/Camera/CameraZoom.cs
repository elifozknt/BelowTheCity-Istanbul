using BelowTheCity.Input;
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

        private void Start()
        {
            if (follow != null) targetDistance = follow.CameraDistance;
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
        }
    }
}
