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

        [Header("Driving")]
        [Tooltip("Metres kept behind a driving courier (centre to centre). Each further SUV adds one car length.")]
        [SerializeField, Min(5f)] private float followGap = 9f;
        [SerializeField, Min(4f)] private float carSpacing = 7.5f;
        [SerializeField, Min(5f)] private float stopDistanceOnFoot = 13f;

        private static readonly System.Collections.Generic.List<PursuerCar> Active = new System.Collections.Generic.List<PursuerCar>();
        private float pushedUntil = -1f;
        private Rigidbody targetBody;
        private NavMeshObstacle wreckObstacle;

        /// <summary>Speed that closes the gap and then matches the courier instead of ramming into him (pure, unit-tested).</summary>
        public static float FollowSpeed(float distance, float gap, float courierSpeed, float maxSpeed) =>
            Mathf.Clamp(courierSpeed + (distance - gap) * 0.8f, 0f, maxSpeed);

        private bool engaged, disengaged;
        public bool Engaged => engaged && !disengaged;

        /// <summary>PART 10.4: the fight is over - stop chasing and shooting.</summary>
        public void Disengage()
        {
            disengaged = true;
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
        }

        /// <summary>Give up and drive back to where it came from.</summary>
        public void Retreat()
        {
            if (IsWrecked) return;
            disengaged = true;
            if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;
            agent.speed = 12f;
            agent.angularSpeed = 160f;
            agent.stoppingDistance = 2f;
            agent.SetDestination(startPos);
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
        private static void ResetStatics() { Wrecked = null; Active.Clear(); }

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
            if (!Active.Contains(this)) Active.Add(this);
            if (!IsWrecked) StartDriving();
        }

        private void OnDisable()
        {
            Active.Remove(this);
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
            agent.stoppingDistance = followGap;
            agent.radius = 1.5f;
            BelowTheCity.World.RoadNav.UseRoads(agent);
        }

        public void ResetPursuer()
        {
            EnsureInit();
            IsWrecked = false;
            engaged = false;
            disengaged = false;
            shot = false;
            pushedUntil = -1f;
            if (wreckObstacle != null) wreckObstacle.enabled = false;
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

            Drive(target, dist);
            if (dist < shootRange && weapon != null) Gun(target + Vector3.up * (PlayerLocator.IsDriving ? 0.9f : 1.2f), dist);
        }

        private void Drive(Vector3 target, float dist)
        {
            // how many other SUVs are closer: each one gets its own place in the queue
            int place = 0;
            bool blocked = false;
            foreach (var other in Active)
            {
                if (other == this || other == null || other.IsWrecked || !other.Engaged) continue;
                float theirs = Vector3.Distance(other.transform.position, target);
                bool first = theirs < dist - 0.01f || (Mathf.Abs(theirs - dist) <= 0.01f && other.GetInstanceID() < GetInstanceID());
                if (!first) continue;
                place++;
                Vector3 to = other.transform.position - transform.position;
                if (to.magnitude < carSpacing && Vector3.Dot(to.normalized, transform.forward) > 0.2f) blocked = true;
            }

            bool driving = PlayerLocator.IsDriving;
            Vector3 velocity = Vector3.zero;
            if (driving)
            {
                var vehicle = PlayerLocator.VehicleTransform;
                if (targetBody == null || targetBody.transform != vehicle) targetBody = vehicle.GetComponent<Rigidbody>();
                if (targetBody != null) velocity = targetBody.linearVelocity;
                velocity.y = 0f;
            }
            float gap = (driving ? followGap : stopDistanceOnFoot) + place * carSpacing;

            float wanted = FollowSpeed(dist, gap, velocity.magnitude, speed);
            // in front of a moving courier: let him pass, then fall in behind
            if (velocity.magnitude > 4f && dist < 22f && Vector3.Dot(transform.position - target, velocity.normalized) > 2f)
                wanted = Mathf.Min(wanted, 2f);
            if (blocked || Time.time < pushedUntil) wanted = 0f;
            agent.speed = Mathf.MoveTowards(agent.speed, wanted, 18f * Time.deltaTime);
            // a car turns while it rolls, it does not spin on the spot
            agent.angularSpeed = Mathf.Lerp(25f, 160f, agent.velocity.magnitude / 6f);

            if (Time.time < nextPath) return;
            nextPath = Time.time + 0.3f;
            agent.stoppingDistance = gap;
            agent.SetDestination(target);
        }

        /// <summary>The body is kinematic (it would be an immovable wall), so the courier's car shoves it aside here.</summary>
        private void OnCollisionStay(Collision c)
        {
            if (IsWrecked || !PlayerLocator.IsDriving || !agent.enabled || !agent.isOnNavMesh) return;
            if (c.rigidbody == null || c.rigidbody.transform != PlayerLocator.VehicleTransform) return;
            Vector3 away = transform.position - c.rigidbody.position;
            away.y = 0f;
            pushedUntil = Time.time + 0.8f;
            agent.velocity = Vector3.zero;
            agent.Move(away.normalized * (5f * Time.fixedDeltaTime));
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
            wreckObstacle = BelowTheCity.World.RoadNav.AddParkedCar(gameObject);
            wreckObstacle.enabled = true;
            GameNotifications.Toast("Takipçi araç imha edildi!");
            Wrecked?.Invoke(this);
        }
    }
}
