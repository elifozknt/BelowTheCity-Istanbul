using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 10.2 (Chapter 2): the drone that carries the unknown signal. It flees through the streets a few metres
    /// above the road (following NavMesh paths between its waypoints), waits when you fall behind, speeds up when you
    /// close in and fires short bursts back. Shoot it down (on foot or out of the car window): it crashes, burns,
    /// and its memory core can be taken (E).
    /// </summary>
    [RequireComponent(typeof(Health), typeof(Rigidbody))]
    public sealed class SignalDrone : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform[] route = new Transform[0];
        [SerializeField, Min(1f)] private float altitude = 7f;
        [SerializeField, Min(1f)] private float cruiseSpeed = 11f;
        [SerializeField, Min(1f)] private float fleeSpeed = 15f;
        [SerializeField, Min(0f)] private float waitSpeed = 3f;
        [SerializeField, Min(5f)] private float farDistance = 70f;
        [SerializeField, Min(2f)] private float nearDistance = 28f;
        [SerializeField] private string defeatId = "drone_down";
        [SerializeField] private string coreId = "drone_core";
        [Header("Guns")]
        [SerializeField] private WeaponDefinition weapon;
        [SerializeField, Range(0f, 1f)] private float accuracy = 0.2f;
        [SerializeField] private Transform gunPoint;
        [SerializeField] private LayerMask sightMask = ~0;
        [Header("Visuals")]
        [SerializeField] private Transform[] rotors = new Transform[0];
        [SerializeField] private Transform body;
        [SerializeField] private GameObject aliveFx;
        [SerializeField] private ParticleSystem wreckSmoke;

        private Health health;
        private Rigidbody rb;
        private NavMeshPath navPath;
        private Vector3[] corners = new Vector3[0];
        private int cornerIndex, waypoint;
        private float nextPath, nextShot, burstPause;
        private int burstLeft, shotsThisBurst;
        private Vector3 startPos;
        private Quaternion startRot;
        private bool init, coreTaken;

        public bool Down { get; private set; }

        public string InteractionPrompt => "Dronun hafıza çekirdeğini al";
        public bool CanInteract(GameObject interactor) => Down && !coreTaken;

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            coreTaken = true;
            Sfx.Play2D(SoundId.Pickup, 1f);
            if (wreckSmoke != null) wreckSmoke.Stop();
            MissionEvents.Report(ObjectiveType.Interact, coreId);
        }

        private void Awake() => EnsureInit();

        private void EnsureInit()
        {
            if (init) return;
            init = true;
            health = GetComponent<Health>();
            rb = GetComponent<Rigidbody>();
            navPath = new NavMeshPath();
            startPos = transform.position;
            startRot = transform.rotation;
        }

        private void OnEnable() { EnsureInit(); health.Died += OnDied; }
        private void OnDisable() { if (health != null) health.Died -= OnDied; }

        /// <summary>StoryEncounter restart.</summary>
        public void ResetDrone()
        {
            EnsureInit();
            Down = false;
            coreTaken = false;
            health.ResetHealth();
            rb.isKinematic = true;
            rb.useGravity = false;
            transform.SetPositionAndRotation(startPos, startRot);
            waypoint = 0;
            corners = new Vector3[0];
            cornerIndex = 0;
            nextPath = 0f;
            if (aliveFx != null) aliveFx.SetActive(true);
            if (wreckSmoke != null) wreckSmoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        /// <summary>Speed for the chase: waits when the courier is far, runs when he is close. Unit-tested.</summary>
        public static float ChaseSpeed(float distance, float near, float far, float wait, float cruise, float flee)
        {
            if (distance >= far) return wait;
            if (distance <= near) return flee;
            return Mathf.Lerp(flee, cruise, Mathf.InverseLerp(near, far * 0.7f, distance));
        }

        private void Update()
        {
            if (rotors.Length > 0 && !Down)
                foreach (var r in rotors) if (r != null) r.Rotate(Vector3.up, 1800f * Time.deltaTime, Space.Self);
            if (Down || route.Length == 0) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            float dist = PlayerLocator.Exists ? Vector3.Distance(transform.position, PlayerLocator.Position) : 999f;
            float speed = ChaseSpeed(dist, nearDistance, farDistance, waitSpeed, cruiseSpeed, fleeSpeed);

            if (cornerIndex >= corners.Length || Time.time >= nextPath && corners.Length == 0) PlanNext();
            if (cornerIndex < corners.Length)
            {
                Vector3 goal = corners[cornerIndex] + Vector3.up * altitude;
                Vector3 to = goal - transform.position;
                if (to.magnitude < 1.5f) cornerIndex++;
                else
                {
                    Vector3 step = Vector3.ClampMagnitude(to, speed * Time.deltaTime);
                    transform.position += step;   // kinematic body follows the transform
                    Vector3 flat = Vector3.ProjectOnPlane(to, Vector3.up);
                    if (flat.sqrMagnitude > 0.01f)
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 1f - Mathf.Exp(-4f * Time.deltaTime));
                    if (body != null) body.localRotation = Quaternion.Euler(Mathf.Clamp(speed * 1.4f, 0f, 22f), 0f, 0f);   // nose down when fast
                }
            }
            if (weapon != null && dist < 32f) Gun(dist);
        }

        private void PlanNext()
        {
            nextPath = Time.time + 1f;
            var target = route[waypoint % route.Length];
            waypoint++;
            if (target == null) return;
            Vector3 ground = transform.position - Vector3.up * altitude;
            if (NavMesh.SamplePosition(ground, out var a, 25f, NavMesh.AllAreas) &&
                NavMesh.SamplePosition(target.position, out var b, 25f, NavMesh.AllAreas) &&
                NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, navPath) && navPath.corners.Length > 1)
                corners = navPath.corners;
            else
                corners = new[] { target.position };   // no NavMesh: fly straight
            cornerIndex = 0;
        }

        private void Gun(float dist)
        {
            Vector3 aim = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position + Vector3.up * 0.9f : PlayerLocator.Position + Vector3.up * 1.2f;
            Vector3 from = gunPoint != null ? gunPoint.position : transform.position - Vector3.up * 0.4f;
            if (NpcGun.FirstBlocker(gameObject, from, aim - from, sightMask, out _)) return;
            if (burstLeft <= 0)
            {
                if (Time.time < burstPause) return;
                int shots = Random.Range(3, 6);
                if (!NpcGun.RequestBurst(gameObject, shots * weapon.fireInterval * 1.5f + 0.5f)) { burstPause = Time.time + 0.6f; return; }
                burstLeft = shots;
                shotsThisBurst = 0;
            }
            if (Time.time < nextShot) return;
            nextShot = Time.time + weapon.fireInterval * 1.5f;
            burstLeft--;
            shotsThisBurst++;
            if (burstLeft <= 0) burstPause = Time.time + Random.Range(1.2f, 2.2f);
            NpcGun.Fire(gameObject, from, aim, dist, accuracy, shotsThisBurst, weapon, sightMask);
        }

        private void OnDied(Health h)
        {
            if (Down) return;
            Down = true;
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.AddForce(transform.forward * 4f + Vector3.up * 2f, ForceMode.VelocityChange);
            rb.AddTorque(Random.insideUnitSphere * 6f, ForceMode.VelocityChange);
            if (aliveFx != null) aliveFx.SetActive(false);
            if (wreckSmoke != null) wreckSmoke.Play();
            Explosion.Explode(transform.position, 3f, 20f, 3f, h.LastAttacker);
            GameNotifications.Toast("DRON DÜŞÜRÜLDÜ!");
            SlowMotion.Trigger(0.3f, 0.9f);
            MissionEvents.Report(ObjectiveType.Defeat, defeatId);
        }
    }
}
