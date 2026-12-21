using System;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>
    /// Senses of an NPC:
    ///   Sight   = in range AND inside the vision cone AND a line-of-sight raycast is not blocked.
    ///   Hearing = NoiseSystem events within (noise radius x hearing multiplier).
    /// Sight is checked on an interval (not every frame) for performance.
    /// </summary>
    public sealed class NPCPerception : MonoBehaviour
    {
        [SerializeField] private Transform eye;
        [SerializeField, Min(0.5f)] private float viewDistance = 14f;
        [SerializeField, Range(10f, 360f)] private float viewAngle = 110f;
        [Tooltip("Layers that block sight (walls, columns...). Exclude NPC/Ignore Raycast.")]
        [SerializeField] private LayerMask obstacleMask = ~0;
        [SerializeField, Min(0f)] private float hearingMultiplier = 1f;
        [SerializeField, Min(0.02f)] private float checkInterval = 0.1f;
        [Tooltip("Aim point on the player (chest height).")]
        [SerializeField] private float targetHeight = 1.2f;

        private float timer;

        public bool CanSeePlayer { get; private set; }
        public Vector3 LastSeenPosition { get; private set; }
        public float LastSeenTime { get; private set; } = float.NegativeInfinity;
        public float DistanceToPlayer { get; private set; } = float.PositiveInfinity;
        public float ViewDistance => viewDistance;
        public float ViewAngle => viewAngle;
        public Vector3 EyePosition => eye != null ? eye.position : transform.position + Vector3.up * 1.6f;

        public event Action<NoiseEvent> NoiseHeard;

        public void Configure(float distance, float angle, float hearing)
        {
            viewDistance = distance;
            viewAngle = angle;
            hearingMultiplier = hearing;
        }

        private void OnEnable() => NoiseSystem.NoiseEmitted += OnNoise;
        private void OnDisable() => NoiseSystem.NoiseEmitted -= OnNoise;

        private void OnNoise(NoiseEvent noise)
        {
            if (noise.Source != null && noise.Source.transform.IsChildOf(transform)) return;
            if (NoiseSystem.CanHear(transform.position, noise, hearingMultiplier)) NoiseHeard?.Invoke(noise);
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer < checkInterval) return;
            timer = 0f;

            CanSeePlayer = CheckSight(out var point);
            if (!CanSeePlayer) return;
            LastSeenPosition = point;
            LastSeenTime = Time.time;
        }

        private bool CheckSight(out Vector3 point)
        {
            point = default;
            var player = PlayerLocator.Player;
            if (player == null) { DistanceToPlayer = float.PositiveInfinity; return false; }

            Vector3 origin = EyePosition;
            point = player.position + Vector3.up * targetHeight;
            Vector3 toTarget = point - origin;
            float distance = toTarget.magnitude;
            DistanceToPlayer = distance;

            // 1) Range
            if (distance > viewDistance * PlayerLocator.Visibility) return false;   // crouching: seen from closer only

            // 2) Vision cone (horizontal angle)
            Vector3 flatTo = new Vector3(toTarget.x, 0f, toTarget.z);
            Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z);
            if (Vector3.Angle(flatForward, flatTo) > viewAngle * 0.5f) return false;

            // 3) Line of sight: the first thing hit must be the player (or the car they drive)
            if (Physics.Raycast(origin, toTarget / distance, out var hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
                return PlayerLocator.IsPlayerCollider(hit.collider, out _);
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = EyePosition;
            Gizmos.color = CanSeePlayer ? Color.red : new Color(0.2f, 1f, 0.4f);
            float half = viewAngle * 0.5f;
            Vector3 left = Quaternion.Euler(0f, -half, 0f) * transform.forward * viewDistance;
            Vector3 right = Quaternion.Euler(0f, half, 0f) * transform.forward * viewDistance;
            Gizmos.DrawLine(origin, origin + left);
            Gizmos.DrawLine(origin, origin + right);
            const int segments = 16;
            Vector3 prev = origin + left;
            for (int i = 1; i <= segments; i++)
            {
                Vector3 next = origin + Quaternion.Euler(0f, -half + viewAngle * i / segments, 0f) * transform.forward * viewDistance;
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
            if (CanSeePlayer) Gizmos.DrawLine(origin, LastSeenPosition);

            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, 3f * hearingMultiplier); // footstep hearing reference
        }
    }
}
