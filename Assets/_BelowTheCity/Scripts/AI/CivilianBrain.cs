using System;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>
    /// CIVILIAN — people of Istanbul. 6-state FSM:
    ///
    ///   Idle ⇄ Wander ──(too far)──▶ Return ──▶ Idle
    ///     │      │
    ///     │      └─(player close & visible)─▶ Observe ──▶ Idle
    ///     └──(horn / thrown object / speeding car)──▶ React (flee) ──▶ Return
    ///   any calm state ──(player presses E)──▶ Interact (talk / mission) ──▶ Idle
    ///
    /// Also an IInteractable: talking to a civilian can complete a mission objective.
    /// </summary>
    [RequireComponent(typeof(NPCMotor), typeof(NPCPerception))]
    public sealed class CivilianBrain : MonoBehaviour, INPCStateSource, IInteractable
    {
        [SerializeField] private CivilianProfile profile;
        [SerializeField] private string displayName = "Vatandaş";
        [Tooltip("If set, talking to this person reports an Interact objective with this id.")]
        [SerializeField] private string missionTargetId;
        [Tooltip("Optional custom lines (override the profile).")]
        [SerializeField, TextArea] private string[] customLines = Array.Empty<string>();
        [SerializeField] private SpeechBubble speech;

        private readonly StateMachine fsm = new StateMachine();
        private float lastObserveTime = float.NegativeInfinity;

        internal CivilianIdleState Idle;
        internal CivilianWanderState Wander;
        internal CivilianObserveState Observe;
        internal CivilianReactState React;
        internal CivilianReturnState Return;
        internal CivilianInteractState Interact;

        internal NPCMotor Motor { get; private set; }
        internal NPCPerception Perception { get; private set; }
        internal CivilianProfile Profile => profile;
        internal Vector3 Home { get; private set; }
        internal Vector3 ThreatPosition { get; set; }
        internal Transform TalkPartner { get; private set; }
        internal float TimeInState => fsm.TimeInState;

        public string StateName => fsm.Current != null ? fsm.Current.Name : "-";
        public string DebugInfo => StateName;
        public string DisplayName => displayName;

        // ---------------- IInteractable ----------------
        public string InteractionPrompt => $"{displayName} ile konuş";
        public bool CanInteract(GameObject interactor) =>
            !fsm.IsIn(React) && !fsm.IsIn(Interact) && BelowTheCity.Missions.StoryEncounter.Current == null;   // no small talk in a gunfight

        void IInteractable.Interact(GameObject interactor)
        {
            TalkPartner = interactor.transform;
            fsm.ChangeState(Interact);
            if (!string.IsNullOrEmpty(missionTargetId))
                MissionEvents.Report(ObjectiveType.Interact, missionTargetId);
        }

        private void Awake()
        {
            Motor = GetComponent<NPCMotor>();
            Perception = GetComponent<NPCPerception>();
            Home = transform.position;

            Idle = new CivilianIdleState(this);
            Wander = new CivilianWanderState(this);
            Observe = new CivilianObserveState(this);
            React = new CivilianReactState(this);
            Return = new CivilianReturnState(this);
            Interact = new CivilianInteractState(this);

            if (profile == null)
            {
                // Keep the NPC alive with default values instead of freezing it.
                Debug.LogWarning($"[BTC] {name}: CivilianProfile missing - using defaults. Assign one in the Inspector.", this);
                profile = ScriptableObject.CreateInstance<CivilianProfile>();
                profile.stationary = !string.IsNullOrEmpty(missionTargetId); // mission NPCs wait in place
            }
            Perception.Configure(profile.viewDistance, profile.viewAngle, profile.hearingMultiplier);
        }

        private void OnEnable() => Perception.NoiseHeard += OnNoiseHeard;
        private void OnDisable() => Perception.NoiseHeard -= OnNoiseHeard;

        private void Start()
        {
            fsm.ChangeState(Idle);
        }

        private void Update()
        {
            CheckDanger();
            CheckCuriosity();
            fsm.Tick(Time.deltaTime);
        }

        internal void ChangeState(IState next) => fsm.ChangeState(next);

        // ------------------------------------------------------------ global transitions

        private bool IsCalm => fsm.IsIn(Idle) || fsm.IsIn(Wander) || fsm.IsIn(Return) || fsm.IsIn(Observe);

        private void CheckDanger()
        {
            if (!IsCalm || !PlayerLocator.IsDriving) return;
            var vehicle = PlayerLocator.Vehicle;
            float distance = Vector3.Distance(transform.position, PlayerLocator.VehicleTransform.position);
            if (vehicle.SpeedKmh >= profile.vehicleDangerSpeedKmh && distance <= profile.vehicleDangerDistance)
                StartReact(PlayerLocator.VehicleTransform.position);
        }

        private void CheckCuriosity()
        {
            if (!(fsm.IsIn(Idle) || fsm.IsIn(Wander))) return;
            if (Time.time - lastObserveTime < profile.observeCooldown) return;
            if (!Perception.CanSeePlayer || Perception.DistanceToPlayer > profile.observeDistance) return;
            lastObserveTime = Time.time;
            fsm.ChangeState(Observe);
        }

        private void OnNoiseHeard(NoiseEvent noise)
        {
            if (!IsCalm || !noise.IsAlarming) return;
            StartReact(noise.Position);
        }

        private static readonly string[] ShoveLines = { "Ah! Ne yapıyorsun?!", "Hey! Dikkat et!", "Polis çağıracağım!", "Of! Delirdin mi?" };

        /// <summary>Punched by the courier: a cry, then the civilian backs away from the threat (same React state a speeding car causes).</summary>
        public void Shove(Vector3 from)
        {
            Say(ShoveLines[UnityEngine.Random.Range(0, ShoveLines.Length)], 2.5f);
            if (IsCalm) StartReact(from);
        }

        private void StartReact(Vector3 threat)
        {
            ThreatPosition = threat;
            fsm.ChangeState(React);
        }

        // ------------------------------------------------------------ helpers

        internal void Say(string text, float seconds)
        {
            if (speech != null) speech.Show(text, seconds);
        }

        internal string RandomLine(bool panic)
        {
            var pool = panic ? profile.panicLines : (customLines != null && customLines.Length > 0 ? customLines : MoodLines());
            return pool != null && pool.Length > 0 ? pool[UnityEngine.Random.Range(0, pool.Length)] : "...";
        }

        /// <summary>Dual World: what people talk about depends on the city's state.</summary>
        private string[] MoodLines()
        {
            var w = WorldStateManager.Instance;
            if (w != null)
            {
                if (w.HasFlag(WorldFlags.CoreActivated) && profile.restoredLines.Length > 0) return profile.restoredLines;
                if (WorldCondition.Blackout.Evaluate(w.Data) && profile.blackoutLines.Length > 0) return profile.blackoutLines;
            }
            return profile.lines;
        }

        private void OnDrawGizmosSelected()
        {
            if (profile == null) return;
            Vector3 home = Application.isPlaying ? Home : transform.position;
            Gizmos.color = new Color(0.4f, 0.7f, 1f, 0.5f);
            Gizmos.DrawWireSphere(home, profile.wanderRadius);
            Gizmos.color = new Color(1f, 0.4f, 0.4f, 0.4f);
            Gizmos.DrawWireSphere(home, profile.homeRadius);
#if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2.3f, $"{displayName}: {StateName}");
#endif
        }
    }
}
