using System;
using BelowTheCity.Audio;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.SideJobs
{
    /// <summary>
    /// PART 8: the runaway van. Drives a loop of waypoints over the NavMesh; ram it with your car
    /// (relative speed above <see cref="minRamSpeed"/>) - after enough hits it stops and the crew jumps out.
    /// Gets away if you fall more than <see cref="escapeDistance"/> behind.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(Rigidbody))]
    public sealed class ChaseTarget : MonoBehaviour
    {
        [SerializeField] private string targetId = "runaway_van";
        [SerializeField] private Transform[] route = new Transform[0];
        [SerializeField, Min(1f)] private float speed = 13f;
        [SerializeField, Min(1f)] private float minRamSpeed = 4f;
        [SerializeField, Min(1)] private int hitsToStop = 4;
        [SerializeField, Min(20f)] private float escapeDistance = 260f;
        [SerializeField] private EnemyBrain[] crew = new EnemyBrain[0];
        [SerializeField] private BelowTheCity.Vehicles.VehicleDamage damage;   // dents itself on impact

        private NavMeshAgent agent;
        private int next, hits;
        private float lastHit = -10f;
        private Vector3 startPos;
        private Quaternion startRot;
        private bool started;

        public string TargetId => targetId;
        public int Hits => hits;
        public bool Stopped { get; private set; }

        public static event Action<ChaseTarget> Rammed;
        public static event Action<ChaseTarget> Escaped;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Rammed = null; Escaped = null; }

        private void Awake() => EnsureInit();

        private void EnsureInit()
        {
            if (started) return;
            agent = GetComponent<NavMeshAgent>();
            GetComponent<Rigidbody>().isKinematic = true;
            startPos = transform.position;
            startRot = transform.rotation;
            started = true;
        }

        private void OnEnable()
        {
            if (!agent.enabled && NavMesh.SamplePosition(transform.position, out var hit, 5f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                agent.enabled = true;   // created disabled: enabled only on the NavMesh
            }
            if (agent.enabled && agent.isOnNavMesh)
            {
                agent.speed = speed;
                BelowTheCity.World.RoadNav.UseRoads(agent);
                agent.acceleration = 9f;
                agent.angularSpeed = 140f;
                agent.autoBraking = false;
                GoNext();
            }
            foreach (var c in crew) if (c != null) c.gameObject.SetActive(false);
        }

        public void ResetChase()
        {
            EnsureInit();
            hits = 0;
            Stopped = false;
            next = 0;
            if (started) transform.SetPositionAndRotation(startPos, startRot);
            if (agent != null && agent.enabled && agent.isOnNavMesh) { agent.isStopped = false; agent.Warp(startPos); }
            if (damage != null) damage.Repair();
            foreach (var c in crew) if (c != null) { c.gameObject.SetActive(false); c.ResetEnemy(); }
        }

        private void GoNext()
        {
            if (route.Length == 0 || !agent.isOnNavMesh) return;
            agent.SetDestination(route[next].position);
            next = (next + 1) % route.Length;
        }

        private void Update()
        {
            if (Stopped || !agent.enabled || !agent.isOnNavMesh) return;
            if (!agent.pathPending && agent.remainingDistance < 6f) GoNext();
            if (PlayerLocator.Exists && (transform.position - PlayerLocator.Position).sqrMagnitude > escapeDistance * escapeDistance)
            {
                Escaped?.Invoke(this);
            }
        }

        private void OnCollisionEnter(Collision c)
        {
            if (Stopped || Time.time - lastHit < 0.6f) return;
            if (!PlayerLocator.IsDriving || c.rigidbody == null || c.rigidbody.transform != PlayerLocator.VehicleTransform) return;
            if (c.relativeVelocity.magnitude < minRamSpeed) return;
            lastHit = Time.time;
            hits++;
            Sfx.Play(SoundId.CarCrash, c.GetContact(0).point, 1f);
            GameNotifications.Toast($"Çarptın! {hits}/{hitsToStop}");
            if (hits >= hitsToStop) Stop();
            Rammed?.Invoke(this);
        }

        private void Stop()
        {
            Stopped = true;
            if (agent.enabled && agent.isOnNavMesh) { agent.isStopped = true; agent.velocity = Vector3.zero; }
            GameNotifications.Toast("Kamyonet durdu - ekip dışarı çıkıyor!");
            for (int i = 0; i < crew.Length; i++)
            {
                if (crew[i] == null) continue;
                Vector3 side = transform.right * (i % 2 == 0 ? 2.6f : -2.6f) - transform.forward * (i * 1.2f);
                crew[i].transform.position = transform.position + side;
                crew[i].gameObject.SetActive(true);
            }
        }
    }
}
