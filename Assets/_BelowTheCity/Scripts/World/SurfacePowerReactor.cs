using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Dual World hook on the surface: toggles objects when District Zero restores power.
    /// PART 3 uses it for street lights, metro gates, tram, NPC routines.
    /// </summary>
    public sealed class SurfacePowerReactor : MonoBehaviour
    {
        [SerializeField] private GameObject[] activeWhenPowered = new GameObject[0];
        [SerializeField] private GameObject[] activeWhenUnpowered = new GameObject[0];
        [SerializeField] private Behaviour[] enabledWhenPowered = new Behaviour[0];

        private void OnEnable()
        {
            var world = WorldStateManager.Instance;
            if (world == null) return;
            world.SurfacePowerChanged += Apply;
            Apply(world.SurfacePowerRestored);
        }

        private void OnDisable()
        {
            if (WorldStateManager.Instance != null) WorldStateManager.Instance.SurfacePowerChanged -= Apply;
        }

        private void Apply(bool powered)
        {
            foreach (var go in activeWhenPowered) if (go) go.SetActive(powered);
            foreach (var go in activeWhenUnpowered) if (go) go.SetActive(!powered);
            foreach (var b in enabledWhenPowered) if (b) b.enabled = powered;
        }
    }
}
