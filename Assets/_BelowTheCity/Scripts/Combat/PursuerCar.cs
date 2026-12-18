using System;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 9: black SUV that hunts the courier. Follows over the NavMesh (kinematic body), keeps a few car
    /// lengths behind a driving player or stops near one on foot, and a gunman fires out of the window.
    /// Shoot it (from the car: left click) or ram it hard to wreck it: it blows up and rolls to a stop.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(Rigidbody), typeof(Health))]
    public sealed class PursuerCar : MonoBehaviour
    {
        [SerializeField] private WeaponDefinition weapon;
        [SerializeField, Range(0f, 1f)] private float accuracy = 0.25f;
        [SerializeField] private Transform gunPoint;
        [SerializeField] private LayerMask sightMask = ~0;
        [SerializeField, Min(1f)] private float speed = 16f;
        [SerializeField, Min(1f)] private float shootRange = 38f;
        [SerializeField, Min(1f)] private float giveUpDistance = 280f;
        [SerializeField, Min(0f)] private float ramDamagePerMs = 7f;
        [Tooltip("PART 10.3: waits parked until the courier comes this close (or shoots it) - no more ambush inside the garage.")]
        [SerializeField, Min(5f)] private float engageDistance = 65f;
        [Tooltip("Joins the chase anyway after this many seconds (the courier may take another road).")]
        [SerializeField, Min(0f)] private float engageAfterSeconds = 25f;
        private float enabledAt;

        private bool engaged, disengaged;
        public bool Engaged => engaged && !disengaged;

        /// <summary>PART 10.4: the fight is over - stop chasing and shooting.</summary>
        public void Disengage()
        {
            disengaged = true;
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
        }

        /// <summary>When a parked pursuer joins the chase (pure, unit-tested).</summary>
        public static bool ShouldEngage(bool already, float distance, float engageDistance, bool playerDriving, bool wasShot) =>
            already || wasShot || distance <= (playerDriving ? engageDistance : engageDistance * 0.45f);

        private NavMeshAgent agent;
        private Rigidbody body;
        private Health health;
        private float nextPath, nextShot, burstPause, lastRam = -10f;
        private int burstLeft, shotsThisBurst;
        private Vector3 startPos;
        private Quaternion startRot;
        private bool init;

        public bool IsWrecked { get; private set; }
        public static event Action<PursuerCar> Wrecked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Wrecked = null;

        private void Awake() => EnsureInit();

        private void EnsureInit()
        {
            if (init) return;
            init = true;
            agent = GetComponent<NavMeshAgent>();
            body = GetComponent<Rigidbody>();
            health = GetComponent<Health>();
            startPos = transform.position;
            startRot = transform.rotation;
        }

        private void OnEnable()
        {
            EnsureInit();
            health.Died += OnDied;
            health.Damaged += OnShot;
            enabledAt = Time.time;
            if (!IsWrecked) StartDriving();
        }

        private void OnDisable()
        {
            if (health == null) return;
            health.Died -= OnDied;
            health.Damaged -= OnShot;
        }

        private bool shot;
        private void OnShot(float amount, Vector3 point, GameObject source) => shot = true;

        private void StartDriving()
        {
            body.isKinematic = true;
            if (!agent.enabled && NavMesh.SamplePosition(transform.position, out var hit, 6f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                agent.enabled = true;
            }
            if (!agent.enabled) return;
            agent.speed = speed;
            agent.acceleration = 14f;
            agent.angularSpeed = 160f;
            agent.autoBraking = true;
            agent.stoppingDistance = 9f;
        }

        public void ResetPursuer()
        {
            EnsureInit();
            IsWrecked = false;
            engaged = false;
            disengaged = false;
            shot = false;
            health.ResetHealth();
            if (agent.enabled) agent.enabled = false;
            body.isKinematic = true;
            transform.SetPositionAndRotation(startPos, startRot);
            var dmg = GetComponent<BelowTheCity.Vehicles.VehicleDamage>();
            if (dmg != null) dmg.Repair();
            if (isActiveAndEnabled) StartDriving();
        }

        private void Update()
        {
            if (IsWrecked || disengaged || !agent.enabled || !agent.isOnNavMesh || !PlayerLocator.Exists) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            Vector3 target = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position : PlayerLocator.Position;
            float dist = Vector3.Distance(transform.position, target);
            if (!engaged)
            {
                engaged = ShouldEngage(false, dist, engageDistance, PlayerLocator.IsDriving, shot) ||
                          (engageAfterSeconds > 0f && Time.time - enabledAt > engageAfterSeconds);
                if (!engaged) return;   // parked, engine idling, waiting for the courier
                GameNotifications.Toast("Siyah SUV peşine düştü!");
            }
            if (dist > giveUpDistance) { if (agent.hasPath) agent.ResetPath(); return; }

            if (Time.time >= nextPath)
            {
                nextPath = Time.time + 0.4f;
                agent.stoppingDistance = PlayerLocator.IsDriving ? 7f : 13f;
                agent.SetDestination(target);
            }
            if (dist < shootRange && weapon != null) Gun(target + Vector3.up * (PlayerLocator.IsDriving ? 0.9f : 1.2f), dist);
        }

        private void Gun(Vector3 aim, float dist)
        {
            Vector3 from = gunPoint != null ? gunPoint.position : transform.position + Vector3.up * 1.6f;
            if (NpcGun.FirstBlocker(gameObject, from, aim - from, sightMask, out _)) return;   // no line of fire
            if (burstLeft <= 0)
            {
                if (Time.time < burstPause) return;
                int shots = UnityEngine.Random.Range(3, 6);
                if (!NpcGun.RequestBurst(gameObject, shots * weapon.fireInterval * 1.4f + 0.6f))
                {
                    burstPause = Time.time + UnityEngine.Random.Range(0.4f, 0.9f);
                    return;
                }
                burstLeft = shots;
                shotsThisBurst = 0;
            }
            if (Time.time < nextShot) return;
            nextShot = Time.time + weapon.fireInterval * 1.4f;
            burstLeft--;
            shotsThisBurst++;
            if (burstLeft <= 0) burstPause = Time.time + UnityEngine.Random.Range(0.9f, 1.8f);
            NpcGun.Fire(gameObject, from, aim, dist, accuracy, shotsThisBurst, weapon, sightMask);
        }

        private void OnCollisionEnter(Collision c)
        {
            if (IsWrecked || Time.time - lastRam < 0.5f || !PlayerLocator.IsDriving) return;
            if (c.rigidbody == null || c.rigidbody.transform != PlayerLocator.VehicleTransform) return;
            float v = c.relativeVelocity.magnitude;
            if (v < 6f) return;
            lastRam = Time.time;
            health.TakeDamage((v - 4f) * ramDamagePerMs, c.GetContact(0).point, PlayerLocator.Player.gameObject);
            Sfx.Play(SoundId.CarCrash, c.GetContact(0).point, 1f);
        }

        private void OnDied(Health h)
        {
            if (IsWrecked) return;
            IsWrecked = true;
            Vector3 v = agent.enabled ? agent.velocity : Vector3.zero;
            if (agent.enabled) { if (agent.isOnNavMesh) agent.ResetPath(); agent.enabled = false; }
            body.isKinematic = false;                         // physics takes over: it rolls on and stops
            body.linearVelocity = v;
            body.AddTorque(transform.forward * UnityEngine.Random.Range(-3f, 3f), ForceMode.VelocityChange);
            var dmg = GetComponent<BelowTheCity.Vehicles.VehicleDamage>();
            if (dmg != null) { dmg.ApplyHit(transform.position + transform.forward * 1.8f, 1f); dmg.ApplyHit(transform.position - transform.right, 1f); }
            Explosion.Explode(transform.position + Vector3.up * 0.8f, 5.5f, 70f, 6f, h.LastAttacker);
            GameNotifications.Toast("Takipçi araç imha edildi!");
            Wrecked?.Invoke(this);
        }
    }
}
