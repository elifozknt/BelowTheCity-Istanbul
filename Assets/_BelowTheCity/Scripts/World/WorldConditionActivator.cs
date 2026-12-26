using System;
using System.Collections;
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
        [Header("PART 16: power cut")]
        [Tooltip("Metres per second a change runs through the city (0 = everything at once).")]
        [SerializeField, Min(0f)] private float waveSpeed;
        [Tooltip("A running backup generator lights the lamps of its own district again.")]
        [SerializeField] private bool districtAware;

        private bool? lastState;
        private readonly List<bool> lightOn = new List<bool>(), rendererOn = new List<bool>();
        private Coroutine wave;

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
            if (lastState == on && !districtAware) return;
            bool first = lastState == null;
            if (lastState != on)
            {
                foreach (var go in objects) if (go != null) go.SetActive(on);
                foreach (var b in behaviours) if (b != null) b.enabled = on;
            }
            lastState = on;
            while (lightOn.Count < lights.Count) lightOn.Add(true);
            while (rendererOn.Count < renderers.Count) rendererOn.Add(true);

            if (wave != null) StopCoroutine(wave);
            wave = null;
            if (first || waveSpeed <= 0f) SetItems(on, float.MaxValue, Vector3.zero);
            else wave = StartCoroutine(Wave(on));
        }

        /// <summary>Lamps change one after the other, starting where the player is, with a short flicker at the front.</summary>
        private IEnumerator Wave(bool on)
        {
            Vector3 start = PlayerLocator.Position;
            for (float reach = 0f; reach < 600f; reach += waveSpeed * Time.deltaTime)
            {
                SetItems(on, reach, start);
                yield return null;
            }
            SetItems(on, float.MaxValue, start);
            wave = null;
        }

        private void SetItems(bool on, float reach, Vector3 start)
        {
            var data = WorldStateManager.Instance != null ? WorldStateManager.Instance.Data : null;
            for (int i = 0; i < lights.Count; i++)
            {
                var l = lights[i];
                if (l == null) continue;
                Vector3 p = l.transform.position;
                bool want = on || (districtAware && CityDistricts.IsPowered(data, p));
                if (want == lightOn[i] && l.enabled == want) continue;
                float ahead = reach - Vector3.Distance(p, start);
                if (ahead < 0f) continue;
                bool settled = ahead > FlickerWidth || reach == float.MaxValue;
                l.enabled = settled ? want : Mathf.PerlinNoise(Time.time * 18f, i * 3.7f) > 0.5f;
                if (settled) lightOn[i] = want;
            }
            for (int i = 0; i < renderers.Count; i++)
            {
                var r = renderers[i];
                if (r == null) continue;
                Vector3 p = r.bounds.center;
                bool want = on || (districtAware && CityDistricts.IsPowered(data, p));
                if (want == rendererOn[i]) continue;
                if (reach - Vector3.Distance(p, start) < 0f) continue;
                rendererOn[i] = want;
                if (want) r.SetPropertyBlock(null);
                else
                {
                    r.GetPropertyBlock(block);
                    block.SetColor(EmissionId, Color.black);
                    r.SetPropertyBlock(block);
                }
            }
        }

        private const float FlickerWidth = 14f;
    }
}
