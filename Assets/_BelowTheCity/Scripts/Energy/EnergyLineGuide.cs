using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Energy
{
    /// <summary>Chapter 4: which small step comes next for one energy line, and where it is.</summary>
    [RequireComponent(typeof(EnergyNode))]
    public sealed class EnergyLineGuide : ObjectiveGuide
    {
        public enum Step { Default, TakeCell, PullLever, WakeMender, CallMender, LeadMender, Repairing, Recharging, RideLift }

        [SerializeField] private Transform lever;
        [SerializeField] private Transform lift;
        [SerializeField] private MenderBrain mender;

        private EnergyNode node;
        private EnergyCell[] cells = new EnergyCell[0];
        private PlayerInteractor hands;

        private void Awake() => node = GetComponent<EnergyNode>();

        private void Start()
        {
            if (node.Mode == NodeRepairMode.EnergyCell)
                cells = FindObjectsByType<EnergyCell>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        }

        // ---------------------------------------------------------------- pure rules (unit-tested)

        public static Step CellStep(bool holdingCell, bool bridgeOut) =>
            !holdingCell ? Step.TakeCell : !bridgeOut ? Step.PullLever : Step.Default;

        public static Step MenderStep(bool awake, string state)
        {
            if (!awake) return Step.WakeMender;
            switch (state)
            {
                case "Idle": return Step.CallMender;
                case "Recharge": return Step.Recharging;
                case "Repair":
                case "NavigateToFault": return Step.Repairing;
                default: return Step.LeadMender;
            }
        }

        public static Step LiftStep(float playerY, float nodeY) => playerY < nodeY - 2f ? Step.RideLift : Step.Default;

        public static string TextOf(Step step)
        {
            switch (step)
            {
                case Step.TakeCell: return "Batı hattı: raftan enerji hücresini al (E)";
                case Step.PullLever: return "Batı hattı: köprü kolunu çek (E)";
                case Step.WakeMender: return "Robot Mender'ı uyandır (E)";
                case Step.CallMender: return "Mender bekliyor: yanına git, çağır (E)";
                case Step.LeadMender: return "Mender'ı doğu hattına götür";
                case Step.Repairing: return "Mender onarıyor: yaklaşan robota ateş et";
                case Step.Recharging: return "Mender şarj oluyor, biraz bekle";
                case Step.RideLift: return "Kuzey hattı: asansöre bin, yukarı çık";
                default: return null;
            }
        }

        // ----------------------------------------------------------------

        /// <summary>In steps of ten percent, so the text does not change every frame.</summary>
        public static string RepairText(float progress) => $"{TextOf(Step.Repairing)} (%{Mathf.FloorToInt(Mathf.Clamp01(progress) * 10f) * 10})";

        protected override bool TryGetStep(string objectiveId, out string text, out Vector3 marker)
        {
            text = null;
            marker = default;
            if (node == null || objectiveId != node.NodeId || node.IsRepaired || !PlayerLocator.Exists) return false;

            Step step;
            Transform at;
            switch (node.Mode)
            {
                case NodeRepairMode.EnergyCell:
                    if (hands == null) hands = PlayerLocator.Player.GetComponent<PlayerInteractor>();
                    bool holding = hands != null && hands.Held != null && hands.Held.GetComponent<EnergyCell>() != null;
                    step = CellStep(holding, WorldStateManager.Instance != null && WorldStateManager.Instance.HasFlag(WorldFlags.BridgeExtended));
                    at = step == Step.TakeCell ? NearestCell() : lever;
                    break;
                case NodeRepairMode.Mender:
                    if (mender == null) return false;
                    step = MenderStep(mender.IsAwake, mender.StateName);
                    at = step == Step.LeadMender || step == Step.Repairing ? null : mender.transform;
                    break;
                default:
                    step = LiftStep(PlayerLocator.Position.y, transform.position.y);
                    at = lift;
                    break;
            }
            if (step == Step.Default || (at == null && step != Step.LeadMender && step != Step.Repairing)) return false;
            text = TextOf(step);
            if (step == Step.Repairing && node.RepairProgress01 > 0f) text = RepairText(node.RepairProgress01);
            marker = at != null ? at.position + Vector3.up * 1.8f : transform.position + Vector3.up * 3.5f;
            return true;
        }

        private Transform NearestCell()
        {
            Transform best = null;
            float bestSqr = float.MaxValue;
            foreach (var c in cells)
            {
                if (c == null || c.IsLocked || c.transform.position.y < -3f) continue;   // fell into the chasm
                float d = (c.transform.position - PlayerLocator.Position).sqrMagnitude;
                if (d < bestSqr) { bestSqr = d; best = c.transform; }
            }
            return best;
        }
    }
}
