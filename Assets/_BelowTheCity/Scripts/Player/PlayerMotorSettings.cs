using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>All movement tuning in one asset (rubric: tunable from the Inspector / data in ScriptableObjects).</summary>
    [CreateAssetMenu(menuName = "Below The City/Player/Motor Settings", fileName = "SO_PlayerMotor")]
    public sealed class PlayerMotorSettings : ScriptableObject
    {
        [Header("Speeds (m/s)")]
        [Min(0f)] public float walkSpeed = 1.9f;
        [Min(0f)] public float runSpeed = 6.2f;

        [Header("Responsiveness")]
        [Tooltip("How fast planar velocity reaches the target speed on the ground (m/s^2).")]
        [Min(0f)] public float groundAcceleration = 20f;
        [Tooltip("Same, but while airborne (lower = less air control).")]
        [Min(0f)] public float airAcceleration = 10f;
        [Tooltip("Seconds to turn toward the movement direction.")]
        [Range(0.01f, 0.5f)] public float rotationSmoothTime = 0.1f;

        [Header("Jump & gravity")]
        [Min(0f)] public float jumpHeight = 1.2f;
        [Tooltip("Negative value, m/s^2.")]
        public float gravity = -20f;
        [Tooltip("Small downward speed while grounded so the controller stays snapped to slopes.")]
        public float groundedStickVelocity = -2f;
        [Min(0f)] public float maxFallSpeed = 40f;

        [Header("Game feel")]
        [Tooltip("Jump still allowed this long after walking off a ledge.")]
        [Range(0f, 0.3f)] public float coyoteTime = 0.12f;
        [Tooltip("A jump pressed this long before landing still fires.")]
        [Range(0f, 0.3f)] public float jumpBufferTime = 0.12f;

        [Header("Crouch / sneak (X)")]
        [Min(0f)] public float crouchSpeed = 1.3f;
        [Tooltip("Robots see a crouching player only this far (x their view distance).")]
        [Range(0.1f, 1f)] public float crouchVisibility = 0.55f;
        [Tooltip("Footstep noise while crouching (x the walking radius).")]
        [Range(0f, 1f)] public float crouchNoise = 0.3f;
    }
}
