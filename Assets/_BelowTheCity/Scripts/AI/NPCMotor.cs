using System;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.AI
{
    /// <summary>
    /// NavMeshAgent wrapper shared by all NPCs:
    ///   • safe placement on the NavMesh (waits until one exists),
    ///   • destination sampling, arrival test, facing,
    ///   • stuck detection and recovery,
    ///   • animation follows agent velocity (Animator "Speed") + placeholder body bob.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NPCMotor : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        [Header("Animation")]
        [SerializeField] private Animator animator;
        [Tooltip("Placeholder body bobbing with speed (remove when a rigged model is used).")]
        [SerializeField] private Transform bobTarget;
        [SerializeField, Min(0f)] private float bobAmplitude = 0.05f;
        [SerializeField, Min(0f)] private float bobStepLength = 0.7f;

        [Header("Stuck detection")]
        [SerializeField, Min(0.01f)] private float stuckSpeed = 0.15f;
        [SerializeField, Min(0.1f)] private float stuckTime = 1.5f;
        [SerializeField, Min(0.1f)] private float sampleRadius = 4f;

        private NavMeshAgent agent;
        private float stuckTimer;
        private float retryTimer;
        private Vector3 bobBase;
        private float bobPhase;

        public NavMeshAgent Agent => agent;
        public bool IsReady => agent != null && agent.enabled && agent.isOnNavMesh;
        public float CurrentSpeed => IsReady ? agent.velocity.magnitude : 0f;
        public int UnstuckCount { get; private set; }

        public event Action Unstuck;

        public bool HasArrived =>
            IsReady && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.15f;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.enabled = false; // enabled only once we are on a NavMesh (no console errors)
            if (bobTarget != null) bobBase = bobTarget.localPosition;
        }

        private void Start() => TryPlaceOnNavMesh();

        private bool TryPlaceOnNavMesh()
        {
            if (!NavMesh.SamplePosition(transform.position, out var hit, sampleRadius, NavMesh.AllAreas)) return false;
            agent.enabled = true;
            agent.Warp(hit.position);
            return true;
        }

        public void SetSpeed(float speed) => agent.speed = speed;

        public bool MoveTo(Vector3 target)
        {
            if (!IsReady && !TryPlaceOnNavMesh()) return false;
            if (!NavMesh.SamplePosition(target, out var hit, sampleRadius, NavMesh.AllAreas)) return false;
            agent.isStopped = false;
            stuckTimer = 0f;
            return agent.SetDestination(hit.position);
        }

        public void Stop()
        {
            if (!IsReady) return;
            agent.isStopped = true;
            agent.ResetPath();
        }

        /// <summary>Turns in place toward a point (used while stopped: observe, talk, capture).</summary>
        public void FaceTowards(Vector3 point, float degreesPerSecond = 360f)
        {
            Vector3 dir = point - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f) return;
            var target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, degreesPerSecond * Time.deltaTime);
        }

        /// <summary>Random reachable point within radius around center (for wander / search).</summary>
        public static bool RandomPointNear(Vector3 center, float radius, out Vector3 point)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 r = UnityEngine.Random.insideUnitCircle * radius;
                if (NavMesh.SamplePosition(center + new Vector3(r.x, 0f, r.y), out var hit, 2f, NavMesh.AllAreas))
                {
                    point = hit.position;
                    return true;
                }
            }
            point = center;
            return false;
        }

        private void Update()
        {
            if (!IsReady)
            {
                retryTimer += Time.deltaTime;
                if (retryTimer > 1f) { retryTimer = 0f; TryPlaceOnNavMesh(); }
                return;
            }

            DetectStuck(Time.deltaTime);
            SyncAnimation(Time.deltaTime);
        }

        private void DetectStuck(float dt)
        {
            bool shouldMove = agent.hasPath && !agent.isStopped && !agent.pathPending &&
                              agent.remainingDistance > agent.stoppingDistance + 0.5f;
            if (shouldMove && agent.velocity.magnitude < stuckSpeed) stuckTimer += dt;
            else stuckTimer = 0f;

            if (stuckTimer < stuckTime) return;
            stuckTimer = 0f;

            // Recovery: hop to a nearby free NavMesh point and repath to the same destination.
            Vector3 destination = agent.destination;
            if (RandomPointNear(transform.position, 1.5f, out var free)) agent.Warp(free);
            agent.SetDestination(destination);
            UnstuckCount++;
            Unstuck?.Invoke();
        }

        private void SyncAnimation(float dt)
        {
            float speed = agent.velocity.magnitude;
            if (animator != null && animator.runtimeAnimatorController != null)
                animator.SetFloat(SpeedHash, speed, 0.1f, dt);

            if (bobTarget == null) return;
            bobPhase += speed / Mathf.Max(0.1f, bobStepLength) * Mathf.PI * dt;
            float amp = Mathf.Clamp01(speed) * bobAmplitude;
            bobTarget.localPosition = bobBase + Vector3.up * (Mathf.Abs(Mathf.Sin(bobPhase)) * amp);
        }
    }
}
