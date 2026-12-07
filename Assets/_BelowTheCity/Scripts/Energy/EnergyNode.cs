using System;
using System.Collections.Generic;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Energy
{
    public enum NodeRepairMode
    {
        EnergyCell,   // bring an EnergyCell to the EnergySocket (physics puzzle)
        Mender,       // the Mender robot must repair it (AI companion)
        Console       // the player uses the console (E)
    }

    /// <summary>
    /// One of District Zero's three energy lines. Repairing it:
    ///   -> WorldStateManager.RepairEnergyNode (Dual World: 3 nodes = surface power back)
    ///   -> MissionEvents PowerNode report, visuals turn from red sparks to turquoise light.
    /// State is read back from the save, so a repaired node stays repaired.
    /// </summary>
    public sealed class EnergyNode : MonoBehaviour, IInteractable
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private string nodeId = "node_A";
        [SerializeField] private NodeRepairMode mode = NodeRepairMode.Console;
        [SerializeField] private string displayName = "Enerji düğümü";
        [Tooltip("Where the Mender stands while repairing.")]
        [SerializeField] private Transform repairPoint;
        [SerializeField, Min(0.5f)] private float menderRepairTime = 7f;

        [Header("Visuals")]
        [SerializeField] private Renderer[] coreRenderers = Array.Empty<Renderer>();
        [SerializeField] private Light nodeLight;
        [SerializeField] private ParticleSystem faultSparks;
        [SerializeField] private LineRenderer powerLine;
        [ColorUsage(false, true)] [SerializeField] private Color brokenColor = new Color(3f, 0.3f, 0.1f);
        [ColorUsage(false, true)] [SerializeField] private Color repairedColor = new Color(0.4f, 3.5f, 4.5f);

        private MaterialPropertyBlock block;
        private float repairProgress;

        public string NodeId => nodeId;
        public NodeRepairMode Mode => mode;
        public bool IsRepaired { get; private set; }
        public float RepairProgress01 => repairProgress;
        public float MenderRepairTime => menderRepairTime;
        public Transform RepairPoint => repairPoint != null ? repairPoint : transform;

        public event Action<EnergyNode> Repaired;

        // ---------------- IInteractable (Console mode only) ----------------
        public string InteractionPrompt => $"{displayName}: sistemi başlat";
        public bool CanInteract(GameObject interactor) => mode == NodeRepairMode.Console && !IsRepaired;
        public void Interact(GameObject interactor) => Repair();

        private void Awake() => block = new MaterialPropertyBlock();

        private void OnEnable()
        {
            if (mode == NodeRepairMode.Mender) FaultRegistry.Register(this);
        }

        private void OnDisable() => FaultRegistry.Unregister(this);

        private void Start()
        {
            var world = WorldStateManager.Instance;
            IsRepaired = world != null && world.IsNodeRepaired(nodeId);
            ApplyVisuals();
        }

        /// <summary>Mender repair progress (0..1). Returns true when finished.</summary>
        public bool AddRepairProgress(float deltaTime)
        {
            if (IsRepaired) return true;
            repairProgress = Mathf.Clamp01(repairProgress + deltaTime / menderRepairTime);
            if (repairProgress >= 1f) Repair();
            return IsRepaired;
        }

        public void Repair()
        {
            if (IsRepaired) return;
            IsRepaired = true;
            repairProgress = 1f;
            WorldStateManager.Instance?.RepairEnergyNode(nodeId);
            MissionEvents.Report(ObjectiveType.PowerNode, nodeId);
            var w = WorldStateManager.Instance;
            if (w != null) GameNotifications.Toast($"ENERJİ HATTI ONARILDI  {w.EnergyNodesRepaired}/{w.EnergyNodesRequired}");
            ApplyVisuals();
            Repaired?.Invoke(this);
        }

        private void ApplyVisuals()
        {
            Color c = IsRepaired ? repairedColor : brokenColor;
            foreach (var r in coreRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(EmissionId, c);
                r.SetPropertyBlock(block);
            }
            if (nodeLight != null) nodeLight.color = IsRepaired ? new Color(0.3f, 0.9f, 1f) : new Color(1f, 0.3f, 0.1f);
            if (faultSparks != null)
            {
                if (IsRepaired) faultSparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                else if (!faultSparks.isPlaying) faultSparks.Play();
            }
            if (powerLine != null) powerLine.enabled = IsRepaired;
        }
    }

    /// <summary>Faulty nodes the Mender can fix. Static registry, no Find calls.</summary>
    public static class FaultRegistry
    {
        private static readonly List<EnergyNode> nodes = new List<EnergyNode>();

        public static void Register(EnergyNode node) { if (!nodes.Contains(node)) nodes.Add(node); }
        public static void Unregister(EnergyNode node) => nodes.Remove(node);

        public static bool TryGetNearestFault(Vector3 position, float radius, out EnergyNode node)
        {
            node = null;
            float best = radius * radius;
            foreach (var n in nodes)
            {
                if (n == null || n.IsRepaired) continue;
                float d = (n.RepairPoint.position - position).sqrMagnitude;
                if (d <= best) { best = d; node = n; }
            }
            return node != null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => nodes.Clear();
    }
}
