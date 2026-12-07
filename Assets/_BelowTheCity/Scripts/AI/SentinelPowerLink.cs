using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>
    /// Ties Sentinels to the energy network. Example in District Zero: the core guards are Offline
    /// until 2 lines are repaired - restoring power also reboots security ("doors open, guards wake").
    /// </summary>
    public sealed class SentinelPowerLink : MonoBehaviour
    {
        [SerializeField] private SentinelBrain[] sentinels = new SentinelBrain[0];
        [Tooltip("Sentinels are powered while this condition holds.")]
        [SerializeField] private WorldCondition poweredWhen;
        [SerializeField] private string onlineMessage = "UYARI: Güvenlik sistemi yeniden başlatıldı.";

        private bool? last;

        private void OnEnable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.EnergyChanged += OnEnergy;
            w.FlagChanged += OnFlag;
            Apply(silent: true);
        }

        private void OnDisable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.EnergyChanged -= OnEnergy;
            w.FlagChanged -= OnFlag;
        }

        private void OnEnergy(int a, int b) => Apply(false);
        private void OnFlag(string id, bool v) => Apply(false);

        private void Apply(bool silent)
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            bool powered = poweredWhen.Evaluate(w.Data);
            if (last == powered) return;
            bool wasKnown = last.HasValue;
            last = powered;
            foreach (var s in sentinels) if (s != null) s.SetPowered(powered);
            if (powered && wasKnown && !silent) GameNotifications.Toast(onlineMessage);
        }
    }
}
