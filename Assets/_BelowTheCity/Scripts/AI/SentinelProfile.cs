using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>Tuning for the Sentinel security robot. Duplicate the asset for variants (heavy, fast...).</summary>
    [CreateAssetMenu(menuName = "Below The City/AI/Sentinel Profile", fileName = "SO_Sentinel")]
    public sealed class SentinelProfile : ScriptableObject
    {
        [Header("Speeds (m/s)")]
        [Min(0f)] public float patrolSpeed = 1.6f;
        [Min(0f)] public float investigateSpeed = 2.6f;
        [Min(0f)] public float chaseSpeed = 4.8f;

        [Header("Perception")]
        [Min(1f)] public float viewDistance = 13f;
        [Range(20f, 180f)] public float viewAngle = 95f;
        [Min(0f)] public float hearingMultiplier = 1f;

        [Header("Suspicion (0..1)")]
        [Tooltip("Per second while the player is visible (x up to 2 when close).")]
        [Min(0f)] public float suspicionRise = 0.9f;
        [Min(0f)] public float suspicionDecay = 0.25f;
        [Tooltip("Calm sentinel starts investigating at this level.")]
        [Range(0f, 1f)] public float investigateThreshold = 0.3f;
        [Tooltip("Already-alert sentinel (Investigate/Search) chases from this level.")]
        [Range(0f, 1f)] public float alertChaseThreshold = 0.5f;

        [Header("Timings")]
        [Min(0f)] public float waypointWait = 2.5f;
        [Min(0f)] public float investigateLookTime = 3f;
        [Min(0f)] public float lostSightGrace = 2f;
        [Min(0f)] public float searchDuration = 8f;
        [Min(1f)] public float searchRadius = 6f;

        [Header("Capture")]
        [Min(0.5f)] public float captureDistance = 1.5f;
        [Min(0f)] public float captureTime = 0.7f;
        [Min(0f)] public float captureDamage = 100f;

        [Header("Stun (only robots that can be stunned)")]
        [Tooltip("Damage that shuts the robot down for a while. It never dies.")]
        [Min(1f)] public float stunDamage = 80f;
        [Min(1f)] public float stunTime = 12f;

        [Header("Team")]
        [Min(0f)] public float alertRadius = 25f;
    }
}
