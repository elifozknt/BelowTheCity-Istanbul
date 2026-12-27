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
            FindChanges(on);
            if (pending.Count == 0) return;
            if (first || waveSpeed <= 0f) foreach (var c in pending) Apply(c);
            else wave = StartCoroutine(Wave());
        }

        private struct Change
        {
            public int Index;
            public bool IsLight, On;
            public float Distance;
        }

        private readonly List<Change> pending = new List<Change>();

        /// <summary>
        /// Which lamps and windows differ from the new state, nearest first. PART 19: worked out once when the state changes;
        /// before, every frame of the wave looked at all of them (1.2 ms and 74 KB a frame in the Profiler).
        /// </summary>
        private void FindChanges(bool on)
        {
            var data = WorldStateManager.Instance.Data;
            Vector3 start = PlayerLocator.Position;
            pending.Clear();
            for (int i = 0; i < lights.Count; i++)
            {
                if (lights[i] == null) continue;
                Vector3 p = lights[i].transform.position;
                bool want = on || (districtAware && CityDistricts.IsPowered(data, p));
                if (want != lightOn[i] || lights[i].enabled != want) pending.Add(new Change { Index = i, IsLight = true, On = want, Distance = Vector3.Distance(p, start) });
            }
            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] == null) continue;
                Vector3 p = renderers[i].bounds.center;
                bool want = on || (districtAware && CityDistricts.IsPowered(data, p));
                if (want != rendererOn[i]) pending.Add(new Change { Index = i, On = want, Distance = Vector3.Distance(p, start) });
            }
            pending.Sort((x, y) => x.Distance.CompareTo(y.Distance));
        }

        /// <summary>Lamps change one after the other, starting where the player is, with a short flicker at the front.</summary>
        private IEnumerator Wave()
        {
            int done = 0;
            for (float reach = 0f; done < pending.Count; reach += waveSpeed * Time.deltaTime)
            {
                for (; done < pending.Count && pending[done].Distance < reach - FlickerWidth; done++) Apply(pending[done]);
                for (int i = done; i < pending.Count && pending[i].Distance < reach; i++)
                {
                    var c = pending[i];
                    if (!c.IsLight) { if (rendererOn[c.Index] != c.On) Apply(c); }
                    else if (lights[c.Index] != null) lights[c.Index].enabled = Mathf.PerlinNoise(Time.time * 18f, c.Index * 3.7f) > 0.5f;
                }
                yield return null;
            }
            wave = null;
        }

        private void Apply(Change c)
        {
            if (c.IsLight)
            {
                if (lights[c.Index] != null) lights[c.Index].enabled = c.On;
                lightOn[c.Index] = c.On;
                return;
            }
            rendererOn[c.Index] = c.On;
            var r = renderers[c.Index];
            if (r == null) return;
            if (c.On) { r.SetPropertyBlock(null); return; }
            r.GetPropertyBlock(block);
            block.SetColor(EmissionId, Color.black);
            r.SetPropertyBlock(block);
        }

        private const float FlickerWidth = 14f;
    }
}
