using System;
using BelowTheCity.AI;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Player;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.Combat
{
    public enum EnemyState { Guard, Alert, Combat, Dead }

    /// <summary>
    /// PART 8: armed thug / private-security guard.
    ///  Guard  - stands at its post, looks around; sees (cone + line of sight) or hears gunshots -> Alert/Combat.
    ///  Combat - keeps 8-16 m from the courier, strafes to new spots, shoots in short bursts when it has a line
    ///           of sight (hit chance falls with distance and when the courier sprints), chases when it loses him.
    ///  Dead   - falls, drops ammo sometimes, reports the kill to the side jobs.
    /// Allies within 25 m join the fight when one of them is shot.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(NavMeshAgent))]
    public sealed class EnemyBrain : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        [SerializeField] private string groupId = "enemies";
        [SerializeField] private WeaponDefinition weapon;
        [SerializeField, Range(0f, 1f)] private float accuracy = 0.5f;
        [SerializeField] private Animator animator;
        [SerializeField] private ArmAim arms;
        [SerializeField] private Transform muzzle;
        [SerializeField] private Transform eye;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private LayerMask sightMask = ~0;
        [SerializeField, Min(1f)] private float viewDistance = 32f;
        [SerializeField, Range(10f, 360f)] private float viewAngle = 140f;
        [SerializeField, Min(0.5f)] private float walkSpeed = 1.6f, runSpeed = 4.2f;
        [SerializeField] private GameObject dropOnDeath;
        [SerializeField, Range(0f, 1f)] private float dropChance = 0.8f;

        private Health health;
        private NavMeshAgent agent;
        private Collider[] colliders;
        private Vector3 post;
        private Quaternion postRot;
        private float nextThink, nextMove, lastSeen = -100f, burstPause, deadSince;
        private int burstLeft, shotsThisBurst;
        private float nextShot;
        private Vector3 lastKnown;
        private bool snapshotTaken;
        private Quaternion visualRotAlive;
        private Vector3 visualPosAlive;

        public EnemyState State { get; private set; } = EnemyState.Guard;
        public string GroupId => groupId;
        public bool IsAlive => health != null && health.IsAlive;

        public static event Action<EnemyBrain> Killed;
        private static event Action<Vector3, EnemyBrain> AllyShot;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Killed = null; AllyShot = null; }

        private void Awake() => EnsureInit();

        // side jobs reset enemies that were never active yet (Awake has not run)
        private void EnsureInit()
        {
            if (health != null) return;
            health = GetComponent<Health>();
            agent = GetComponent<NavMeshAgent>();
            colliders = GetComponentsInChildren<Collider>(true);
            Snapshot();
        }

        private void Snapshot()
        {
            if (snapshotTaken) return;
            snapshotTaken = true;
            post = transform.position;
            postRot = transform.rotation;
            if (visualRoot != null) { visualRotAlive = visualRoot.localRotation; visualPosAlive = visualRoot.localPosition; }
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
            health.Died += OnDied;
            AllyShot += OnAllyShot;
            NoiseSystem.NoiseEmitted += OnNoise;
            // enable the agent only on the NavMesh (avoids "not close enough to the NavMesh" errors)
            if (agent != null && State != EnemyState.Dead && NavMesh.SamplePosition(transform.position, out var hit, 4f, NavMesh.AllAreas))
            {
                if (!agent.enabled) { transform.position = hit.position; agent.enabled = true; }
                else agent.Warp(hit.position);
            }
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;
            health.Died -= OnDied;
            AllyShot -= OnAllyShot;
            NoiseSystem.NoiseEmitted -= OnNoise;
        }

        /// <summary>PART 10.1: go after the courier (the last enemies of an encounter never hide forever).</summary>
        public void Hunt()
        {
            if (State == EnemyState.Dead || !PlayerLocator.Exists) return;
            lastKnown = PlayerLocator.Position;
            if (State != EnemyState.Combat) { State = EnemyState.Combat; lastSeen = Time.time - 2f; }
            else if (Time.time - lastSeen > 1.2f) lastKnown = PlayerLocator.Position;
        }

        /// <summary>PART 10.1: safety for enemies that fell out of the world.</summary>
        public void ForceKill()
        {
            EnsureInit();
            if (health.IsAlive) health.TakeDamage(health.Max * 10f, transform.position, null);
        }

        /// <summary>Back to the post, full health (side job restart).</summary>
        private void SetMapIcon(bool on)
        {
            foreach (var icon in GetComponentsInChildren<BelowTheCity.UI.MapIcon>(true))
                if (icon.gameObject != gameObject) icon.gameObject.SetActive(on);
        }

        /// <summary>PART 10.4: a straggler that cannot reach the courier is moved (out of sight) near him.</summary>
        public bool BringTo(Vector3 near)
        {
            EnsureInit();
            if (State == EnemyState.Dead || agent == null) return false;
            for (int i = 0; i < 8; i++)
            {
                Vector2 r = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(14f, 20f);
                if (!NavMesh.SamplePosition(near + new Vector3(r.x, 0f, r.y), out var hit, 4f, NavMesh.AllAreas)) continue;
                if (agent.enabled && agent.isOnNavMesh) agent.Warp(hit.position); else transform.position = hit.position;
                Hunt();
                return true;
            }
            return false;
        }

        public void ResetEnemy()
        {
            EnsureInit();
            SetMapIcon(true);
            health.ResetHealth();
            State = EnemyState.Guard;
            foreach (var c in colliders) if (c != null) c.enabled = true;
            if (animator != null) animator.enabled = true;
            if (visualRoot != null) { visualRoot.localRotation = visualRotAlive; visualRoot.localPosition = visualPosAlive; }
            transform.SetPositionAndRotation(post, postRot);
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.Warp(post);
            if (arms != null) arms.Aiming = false;
        }

        private void OnNoise(NoiseEvent n)
        {
            if (State == EnemyState.Dead || State == EnemyState.Combat || n.Type != NoiseType.Gunshot) return;
            if (!NoiseSystem.CanHear(transform.position, n, 1.2f)) return;
            lastKnown = n.Position;
            State = EnemyState.Alert;
        }

        private void OnDamaged(float amount, Vector3 point, GameObject source)
        {
            if (State == EnemyState.Dead) return;
            lastKnown = PlayerLocator.Position;
            lastSeen = Time.time;
            State = EnemyState.Combat;
            AllyShot?.Invoke(transform.position, this);
        }

        private void OnAllyShot(Vector3 where, EnemyBrain who)
        {
            if (who == this || State == EnemyState.Dead || State == EnemyState.Combat) return;
            if ((where - transform.position).sqrMagnitude > 25f * 25f) return;
            lastKnown = PlayerLocator.Position;
            State = EnemyState.Combat;
        }

        private void OnDied(Health h)
        {
            State = EnemyState.Dead;
            deadSince = Time.time;
            if (agent != null && agent.enabled) { if (agent.isOnNavMesh) agent.ResetPath(); agent.enabled = false; }
            if (animator != null) animator.enabled = false;
            if (arms != null) arms.Aiming = false;
            foreach (var c in colliders) if (c != null) c.enabled = false;
            SetMapIcon(false);   // PART 10.4: only living enemies stay on the map
            if (dropOnDeath != null && UnityEngine.Random.value < dropChance)
                Instantiate(dropOnDeath, transform.position + Vector3.up * 0.4f, Quaternion.identity);
            Killed?.Invoke(this);
        }

        private void Update()
        {
            if (State == EnemyState.Dead) { Fall(); return; }
            if (!PlayerLocator.Exists || agent == null || !agent.enabled) return;

            Vector3 target = TargetPoint();
            float dist = Vector3.Distance(transform.position, target);
            bool sees = Time.time >= nextThink ? Look(target, dist) : Time.time - lastSeen < 0.3f;
            if (Time.time >= nextThink) nextThink = Time.time + 0.15f;
            if (sees) { lastSeen = Time.time; lastKnown = target; if (State != EnemyState.Combat) State = EnemyState.Combat; }

            switch (State)
            {
                case EnemyState.Guard:
                    if (agent.isOnNavMesh && (transform.position - post).sqrMagnitude > 4f) Move(post, walkSpeed);
                    else transform.rotation = Quaternion.Slerp(transform.rotation, postRot * Quaternion.Euler(0f, Mathf.Sin(Time.time * 0.4f) * 50f, 0f), Time.deltaTime);
                    if (arms != null) arms.Aiming = false;
                    break;
                case EnemyState.Alert:
                    Move(lastKnown, runSpeed);
                    if (arms != null) { arms.Aiming = true; arms.AimPoint = lastKnown + Vector3.up * 1.3f; }
                    if (agent.isOnNavMesh && !agent.pathPending && agent.remainingDistance < 1.5f) State = EnemyState.Guard;
                    break;
                case EnemyState.Combat:
                    Combat(target, dist, sees);
                    break;
            }
            if (animator != null) animator.SetFloat(SpeedHash, agent.enabled ? agent.velocity.magnitude : 0f, 0.1f, Time.deltaTime);
        }

        private Vector3 TargetPoint()
        {
            var v = PlayerLocator.VehicleTransform;
            return v != null ? v.position + Vector3.up * 1.0f : PlayerLocator.Position + Vector3.up * 1.2f;
        }

        private bool Look(Vector3 target, float dist)
        {
            if (dist > viewDistance) return false;
            Vector3 e = eye != null ? eye.position : transform.position + Vector3.up * 1.6f;
            Vector3 to = target - e;
            if (State == EnemyState.Guard && Vector3.Angle(transform.forward, to) > viewAngle * 0.5f && dist > 4f) return false;
            if (Physics.Raycast(e, to.normalized, out var hit, dist, sightMask, QueryTriggerInteraction.Ignore))
                return PlayerLocator.IsPlayerCollider(hit.collider, out _);
            return true;
        }

        private void Combat(Vector3 target, float dist, bool sees)
        {
            // keep the gun on the courier
            if (arms != null) { arms.Aiming = true; arms.AimPoint = sees ? target : lastKnown; }
            Vector3 flat = Vector3.ProjectOnPlane((sees ? target : lastKnown) - transform.position, Vector3.up);
            if (flat.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 1f - Mathf.Exp(-10f * Time.deltaTime));
            agent.updateRotation = false;

            if (Time.time >= nextMove)
            {
                nextMove = Time.time + UnityEngine.Random.Range(1.8f, 3.6f);
                Vector3 goal;
                if (!sees && Time.time - lastSeen > 1.2f) goal = lastKnown;                                   // chase
                else if (dist > 17f) goal = Vector3.MoveTowards(transform.position, target, dist - 12f);     // close in
                else if (dist < 7f) goal = transform.position - flat.normalized * 5f;                          // back off
                else goal = transform.position + Vector3.Cross(Vector3.up, flat.normalized) * UnityEngine.Random.Range(-6f, 6f); // strafe
                if (NavMesh.SamplePosition(goal, out var hit, 4f, NavMesh.AllAreas)) Move(hit.position, sees ? walkSpeed * 1.4f : runSpeed);
            }

            if (!sees || weapon == null) return;
            if (burstLeft <= 0)
            {
                if (Time.time < burstPause) return;
                int shots = UnityEngine.Random.Range(2, 5);
                if (!NpcGun.RequestBurst(gameObject, shots * weapon.fireInterval * 1.7f + 0.6f))
                {
                    burstPause = Time.time + UnityEngine.Random.Range(0.4f, 0.9f);   // someone else is shooting: wait, keep moving
                    return;
                }
                burstLeft = shots;
                shotsThisBurst = 0;
            }
            if (Time.time < nextShot) return;
            nextShot = Time.time + weapon.fireInterval * 1.7f;
            burstLeft--;
            shotsThisBurst++;
            if (burstLeft <= 0) burstPause = Time.time + UnityEngine.Random.Range(0.7f, 1.6f);
            Shoot(target, dist);
        }

        private void Shoot(Vector3 target, float dist)
        {
            Vector3 from = muzzle != null && muzzle.gameObject.activeInHierarchy ? muzzle.position : transform.position + Vector3.up * 1.4f;
            NpcGun.Fire(gameObject, from, target, dist, accuracy, shotsThisBurst, weapon, sightMask);
        }

        private void Move(Vector3 to, float speed)
        {
            if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;
            agent.speed = speed;
            agent.updateRotation = State != EnemyState.Combat;
            agent.SetDestination(to);
        }

        /// <summary>Procedural fall (no ragdoll): tip over backwards in 0.45 s.</summary>
        private void Fall()
        {
            if (visualRoot == null) return;
            float t = Mathf.Clamp01((Time.time - deadSince) / 0.45f);
            float e = t * t;
            visualRoot.localRotation = visualRotAlive * Quaternion.Euler(-88f * e, 0f, 0f);
            visualRoot.localPosition = visualPosAlive + Vector3.up * (0.12f * e);
        }
    }
}
