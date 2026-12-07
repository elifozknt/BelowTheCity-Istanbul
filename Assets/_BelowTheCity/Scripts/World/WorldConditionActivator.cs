using System;
using System.Collections.Generic;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// DUAL WORLD reactor: whenever the world state changes, evaluates a condition and switches
    /// objects / behaviours / lights / emissive renderers. Examples in BTC_Istanbul:
    ///   • Blackout (package delivered, power off) -> street lamps and neon go dark, tram stops.
    ///   • City awake (core activated)            -> fireworks, bridge and Galata celebration lights.
    /// </summary>
    public sealed class WorldConditionActivator : MonoBehaviour
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private WorldCondition condition;
        [Tooltip("true: targets ON while the condition holds. false: targets OFF while it holds.")]
        [SerializeField] private bool activeWhenTrue = true;

        [Header("Targets")]
        [SerializeField] private GameObject[] objects = Array.Empty<GameObject>();
        [SerializeField] private Behaviour[] behaviours = Array.Empty<Behaviour>();
        [Tooltip("All Lights / Renderers under these roots whose name contains the filter.")]
        [SerializeField] private Transform[] roots = Array.Empty<Transform>();
        [SerializeField] private string lightNameFilter = "";
        [SerializeField] private string rendererNameFilter = "";

        private readonly List<Light> lights = new List<Light>();
        private readonly List<Renderer> renderers = new List<Renderer>();
        private MaterialPropertyBlock block;
        private bool? lastState;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            foreach (var root in roots)
            {
                if (root == null) continue;
                foreach (var l in root.GetComponentsInChildren<Light>(true))
                    if (l.name.Contains(lightNameFilter)) lights.Add(l);
                if (string.IsNullOrEmpty(rendererNameFilter)) continue;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                    if (r.name.Contains(rendererNameFilter)) renderers.Add(r);
            }
        }

        private void OnEnable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.FlagChanged += OnFlag;
            w.SurfacePowerChanged += OnPower;
            w.EnergyChanged += OnEnergy;
            w.Restored += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.FlagChanged -= OnFlag;
            w.SurfacePowerChanged -= OnPower;
            w.EnergyChanged -= OnEnergy;
            w.Restored -= Refresh;
        }

        private void OnFlag(string id, bool value) => Refresh();
        private void OnPower(bool on) => Refresh();
        private void OnEnergy(int repaired, int required) => Refresh();

        public void Refresh()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            bool on = condition.Evaluate(w.Data) == activeWhenTrue;
            if (lastState == on) return;
            lastState = on;

            foreach (var go in objects) if (go != null) go.SetActive(on);
            foreach (var b in behaviours) if (b != null) b.enabled = on;
            foreach (var l in lights) if (l != null) l.enabled = on;
            foreach (var r in renderers)
            {
                if (r == null) continue;
                if (on) r.SetPropertyBlock(null);
                else
                {
                    r.GetPropertyBlock(block);
                    block.SetColor(EmissionId, Color.black);
                    r.SetPropertyBlock(block);
                }
            }
        }
    }
}
