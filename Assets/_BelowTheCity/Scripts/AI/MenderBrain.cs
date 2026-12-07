using BelowTheCity.Core;
using BelowTheCity.Energy;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>
    /// MENDER — maintenance robot companion. 5-state FSM:
    ///
    ///   Idle (dormant / told to wait) ──E──▶ Follow ──(faulty node near player)──▶ NavigateToFault ──▶ Repair ──▶ Follow
    ///                                          │                                                     │
    ///                                          └──────────(battery low)──────▶ Recharge ◀─────────────┘
    ///
    /// Battery drains while working, so the player must sometimes wait for it: a gameplay rhythm,
    /// and the repair is the moment Sentinels are most dangerous.
    /// </summary>
    [RequireComponent(typeof(NPCMotor))]
    public sealed class MenderBrain : MonoBehaviour, INPCStateSource, IInteractable
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private MenderProfile profile;
        [SerializeField] private Transform chargeStation;
        [SerializeField] private string wakeTargetId = "mender_wake";
        [SerializeField] private SpeechBubble speech;
        [SerializeField] private ParticleSystem repairSparks;
        [SerializeField] private Renderer eyeRenderer;

        private readonly StateMachine fsm = new StateMachine();
        private MaterialPropertyBlock block;

        internal MenderIdleState Idle;
        internal MenderFollowState Follow;
        internal MenderNavigateState NavigateToFault;
        internal MenderRepairState Repair;
        internal MenderRechargeState Recharge;

        internal NPCMotor Motor { get; private set; }
        internal MenderProfile Profile => profile;
        internal Transform ChargeStation => chargeStation;
        internal EnergyNode TargetNode { get; set; }
        internal ParticleSystem RepairSparks => repairSparks;
        internal float TimeInState => fsm.TimeInState;
        internal bool IsAwake { get; private set; }
        internal bool Waiting { get; set; }

        public float Battery { get; internal set; }
        public float Battery01 => profile != null ? Battery / profile.maxBattery : 0f;
        public string StateName => fsm.Current != null ? fsm.Current.Name : "-";
        public string DebugInfo => $"{StateName}  {Mathf.RoundToInt(Battery01 * 100f)}%";

        // ---------------- IInteractable ----------------
        public string InteractionPrompt =>
            !IsAwake ? "Mender'ı uyandır" : fsm.IsIn(Follow) ? "Mender: burada bekle" : "Mender: beni takip et";

        public bool CanInteract(GameObject interactor) =>
            !fsm.IsIn(Repair) && !fsm.IsIn(NavigateToFault) && !fsm.IsIn(Recharge);

        public void Interact(GameObject interactor)
        {
            if (!IsAwake)
            {
                WakeUp();
                MissionEvents.Report(ObjectiveType.Interact, wakeTargetId);
                return;
            }
            Waiting = fsm.IsIn(Follow);
            if (Waiting) { Say(profile.waitLine); ChangeState(Idle); }
            else ChangeState(Follow);
        }

        private void Awake()
        {
            Motor = GetComponent<NPCMotor>();
            block = new MaterialPropertyBlock();
            if (profile == null) profile = ScriptableObject.CreateInstance<MenderProfile>();
            Battery = profile.maxBattery;

            Idle = new MenderIdleState(this);
            Follow = new MenderFollowState(this);
            NavigateToFault = new MenderNavigateState(this);
            Repair = new MenderRepairState(this);
            Recharge = new MenderRechargeState(this);
        }

        private void Start()
        {
            // Saved state: already woken earlier?
            IsAwake = WorldStateManager.Instance != null && WorldStateManager.Instance.HasFlag(WorldFlags.MenderAwake);
            SetEye(IsAwake);
            ChangeState(IsAwake ? (IState)Follow : Idle);
        }

        private void Update() => fsm.Tick(Time.deltaTime);

        internal void ChangeState(IState next) => fsm.ChangeState(next);

        private void WakeUp()
        {
            IsAwake = true;
            WorldStateManager.Instance?.SetFlag(WorldFlags.MenderAwake);
            SetEye(true);
            Say(profile.wakeLine);
            ChangeState(Follow);
        }

        internal void Drain(float perSecond, float dt) => Battery = Mathf.Max(0f, Battery - perSecond * dt);
        internal bool BatteryLow => Battery <= profile.lowBattery;

        internal void Say(string line)
        {
            if (speech != null && !string.IsNullOrEmpty(line)) speech.Show(line, 3.5f);
        }

        private void SetEye(bool on)
        {
            if (eyeRenderer == null) return;
            eyeRenderer.GetPropertyBlock(block);
            block.SetColor(EmissionId, on ? new Color(4f, 3f, 0.6f) : new Color(0.1f, 0.08f, 0.02f));
            eyeRenderer.SetPropertyBlock(block);
        }

        private void OnDrawGizmosSelected()
        {
            if (profile == null) return;
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.4f);
            Gizmos.DrawWireSphere(Application.isPlaying && PlayerLocator.Exists ? PlayerLocator.Position : transform.position, profile.assistRadius);
            if (TargetNode != null) Gizmos.DrawLine(transform.position, TargetNode.RepairPoint.position);
#if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, DebugInfo);
#endif
        }
    }
}
