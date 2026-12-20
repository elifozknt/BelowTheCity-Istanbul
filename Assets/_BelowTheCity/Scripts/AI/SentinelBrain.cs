using System;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>
    /// SENTINEL — security robot. 7-state FSM (+ Offline when its power is cut):
    ///
    ///   Idle ⇄ Patrol ──(noise / suspicion / team alert)──▶ Investigate ──▶ Return ──▶ Patrol
    ///     │                                                    │
    ///     └──────────(suspicion full)──────▶ Chase ◀───────────┘
    ///                                        │  ├─(in reach)──▶ Capture ──▶ player caught (Game Over)
    ///                                        │  └─(lost sight)─▶ Search ──(time out)──▶ Return
    ///
    /// Suspicion meter: seeing the player fills it (faster when close), so a quick glimpse makes the
    /// robot curious, a long look makes it chase. This brain decides global transitions
    /// (suspicion, noise, alerts); each state class handles its own behaviour.
    /// </summary>
    [RequireComponent(typeof(NPCMotor), typeof(NPCPerception))]
    public sealed class SentinelBrain : MonoBehaviour, INPCStateSource, IDamageable
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private SentinelProfile profile;
        [SerializeField] private Transform[] patrolPoints = Array.Empty<Transform>();
        [Tooltip("Unpowered sentinels stay Offline until SetPowered(true) (see SentinelPowerLink).")]
        [SerializeField] private bool startPowered = true;

        [Tooltip("Gunfire shuts this robot down for a while (District Zero). Off = bullets do nothing: stealth level.")]
        [SerializeField] private bool stunnable;

        [Header("Feedback")]
        [Tooltip("Spot light that visualises the vision cone; colour follows the state.")]
        [SerializeField] private Light visionLight;
        [SerializeField] private Renderer eyeRenderer;
        [SerializeField] private Color calmColor = new Color(0.3f, 0.9f, 1f);
        [SerializeField] private Color suspiciousColor = new Color(1f, 0.75f, 0.1f);
        [SerializeField] private Color hostileColor = new Color(1f, 0.1f, 0.1f);

        private readonly StateMachine fsm = new StateMachine();
        private MaterialPropertyBlock block;

        internal SentinelIdleState Idle;
        internal SentinelPatrolState Patrol;
        internal SentinelInvestigateState Investigate;
        internal SentinelChaseState Chase;
        internal SentinelCaptureState Capture;
        internal SentinelSearchState Search;
        internal SentinelReturnState Return;
        internal SentinelOfflineState Offline;
        internal SentinelStunnedState Stunned;

        internal NPCMotor Motor { get; private set; }
        internal NPCPerception Perception { get; private set; }
        internal SentinelProfile Profile => profile;
        internal Transform[] PatrolPoints => patrolPoints;
        internal int PatrolIndex { get; set; }
        internal Vector3 HomePosition { get; private set; }
        internal Vector3 PointOfInterest { get; set; }
        internal float Suspicion { get; private set; }

        public string StateName => fsm.Current != null ? fsm.Current.Name : "-";
        public string DebugInfo => Suspicion > 0.01f ? $"{StateName}  {Mathf.RoundToInt(Suspicion * 100f)}%" : StateName;
        public float SuspicionLevel => Suspicion;
        public bool IsHostile => fsm.IsIn(Chase) || fsm.IsIn(Capture);
        public bool IsAlert => fsm.IsIn(Investigate) || fsm.IsIn(Search);
        public bool IsPowered { get; private set; } = true;
        public bool IsStunned => fsm.IsIn(Stunned);

        /// <summary>State name changes (alert icon, audio).</summary>
        public event Action<string> StateChanged;

        private void Awake()
        {
            Motor = GetComponent<NPCMotor>();
            Perception = GetComponent<NPCPerception>();
            block = new MaterialPropertyBlock();
            HomePosition = transform.position;

            Idle = new SentinelIdleState(this);
            Patrol = new SentinelPatrolState(this);
            Investigate = new SentinelInvestigateState(this);
            Chase = new SentinelChaseState(this);
            Capture = new SentinelCaptureState(this);
            Search = new SentinelSearchState(this);
            Return = new SentinelReturnState(this);
            Offline = new SentinelOfflineState(this);
            Stunned = new SentinelStunnedState(this);
            IsPowered = startPowered;

            if (profile != null) Perception.Configure(profile.viewDistance, profile.viewAngle, profile.hearingMultiplier);
            if (visionLight != null && profile != null)
            {
                visionLight.spotAngle = profile.viewAngle;
                visionLight.range = profile.viewDistance;
            }
            fsm.Changed += OnStateChanged;
        }

        private void OnEnable()
        {
            Perception.NoiseHeard += OnNoiseHeard;
            AlertNetwork.AlertRaised += OnTeamAlert;
        }

        private void OnDisable()
        {
            Perception.NoiseHeard -= OnNoiseHeard;
            AlertNetwork.AlertRaised -= OnTeamAlert;
        }

        private void Start()
        {
            if (profile == null) { Debug.LogError("[BTC] SentinelBrain needs a SentinelProfile.", this); enabled = false; return; }
            if (!IsPowered) { ChangeState(Offline); return; }
            ChangeState(patrolPoints.Length > 0 ? (IState)Patrol : Idle);
        }

        /// <summary>Energy system hook: "when power is cut, the robot goes passive".</summary>
        public void SetPowered(bool powered)
        {
            if (powered == IsPowered && fsm.Current != null) return;
            IsPowered = powered;
            Suspicion = 0f;
            if (!powered) ChangeState(Offline);
            else if (fsm.IsIn(Offline) || fsm.Current == null) ChangeState(Return);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (IsPowered && !IsStunned) UpdateSuspicion(dt);
            fsm.Tick(dt);
        }

        // ------------------------------------------------------------ gunfire

        private static float nextHint;
        private float damageTaken;

        public bool IsAlive => true;   // robots reboot, they never die

        public void TakeDamage(float amount, Vector3 hitPoint, GameObject source)
        {
            if (profile == null || !IsPowered || IsStunned || amount <= 0f) return;
            if (!stunnable)
            {
                if (Time.time < nextHint) return;
                nextHint = Time.time + 6f;
                GameNotifications.Toast("Kurşun bu robotlara işlemiyor. Saklan ya da kutu fırlat!");
                return;
            }
            damageTaken += amount;
            if (damageTaken < profile.stunDamage) return;
            damageTaken = 0f;
            Suspicion = 0f;
            ChangeState(Stunned);
            BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Impact, transform.position);
            GameNotifications.Toast($"Robot kapandı: {Mathf.RoundToInt(profile.stunTime)} saniyen var");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => nextHint = 0f;

        internal float TimeInState => fsm.TimeInState;
        internal void ChangeState(IState next, bool reenter = false) => fsm.ChangeState(next, reenter);

        // ------------------------------------------------------------ global transitions

        private void UpdateSuspicion(float dt)
        {
            if (Perception.CanSeePlayer)
            {
                float closeness = 1f - Mathf.Clamp01(Perception.DistanceToPlayer / profile.viewDistance);
                float rate = profile.suspicionRise * (0.5f + 1.5f * closeness);
                if (PlayerLocator.IsDriving) rate *= 1.5f; // a car is hard to miss
                Suspicion = Mathf.Min(1f, Suspicion + rate * dt);
            }
            else
            {
                Suspicion = Mathf.Max(0f, Suspicion - profile.suspicionDecay * dt);
            }

            if (IsHostile) return;

            if (IsAlert)
            {
                if (Perception.CanSeePlayer && Suspicion >= profile.alertChaseThreshold) ChangeState(Chase);
                return;
            }

            // Calm (Idle / Patrol / Return)
            if (Suspicion >= 1f) ChangeState(Chase);
            else if (Perception.CanSeePlayer && Suspicion >= profile.investigateThreshold)
                InvestigateAt(Perception.LastSeenPosition);
        }

        private void OnNoiseHeard(NoiseEvent noise)
        {
            if (IsHostile || !IsPowered || IsStunned) return;
            // Louder noises make the robot more suspicious immediately.
            Suspicion = Mathf.Max(Suspicion, noise.Type == NoiseType.Footstep ? 0.2f : 0.35f);
            InvestigateAt(noise.Position);
        }

        private void OnTeamAlert(Vector3 position, float radius, GameObject source)
        {
            if (source == gameObject || IsHostile || !IsPowered || IsStunned) return;
            if ((position - transform.position).sqrMagnitude > radius * radius) return;
            Suspicion = Mathf.Max(Suspicion, 0.45f);
            InvestigateAt(position);
        }

        internal void InvestigateAt(Vector3 position)
        {
            PointOfInterest = position;
            ChangeState(Investigate, reenter: true);
        }

        internal void BroadcastAlert() => AlertNetwork.Raise(Perception.LastSeenPosition, profile.alertRadius, gameObject);

        internal void CatchPlayer()
        {
            var player = PlayerLocator.Player;
            if (player == null) return;
            var damageable = player.GetComponent<IDamageable>();
            damageable?.TakeDamage(profile.captureDamage, player.position, gameObject);
        }

        internal int NearestPatrolIndex()
        {
            int best = 0;
            float bestSqr = float.MaxValue;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] == null) continue;
                float sqr = (patrolPoints[i].position - transform.position).sqrMagnitude;
                if (sqr < bestSqr) { bestSqr = sqr; best = i; }
            }
            return best;
        }

        // ------------------------------------------------------------ feedback

        private void OnStateChanged(IState from, IState to)
        {
            bool on = IsPowered && !IsStunned;
            Color c = !on ? Color.black : IsHostile ? hostileColor : IsAlert ? suspiciousColor : calmColor;
            if (visionLight != null)
            {
                visionLight.color = c;
                visionLight.enabled = on;
            }
            if (eyeRenderer != null)
            {
                eyeRenderer.GetPropertyBlock(block);
                block.SetColor(EmissionId, c * 4f);
                eyeRenderer.SetPropertyBlock(block);
            }
            StateChanged?.Invoke(to.Name);
        }

        private void OnDrawGizmosSelected()
        {
            if (patrolPoints == null) return;
            Gizmos.color = Color.magenta;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                var a = patrolPoints[i];
                var b = patrolPoints[(i + 1) % patrolPoints.Length];
                if (a != null && b != null) Gizmos.DrawLine(a.position + Vector3.up * 0.2f, b.position + Vector3.up * 0.2f);
            }
            if (Application.isPlaying && IsAlert)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(PointOfInterest, 0.5f);
            }
#if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2.6f, DebugInfo);
#endif
        }
    }
}
