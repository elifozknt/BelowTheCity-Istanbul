using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 8: pooled gunfire visuals for everybody: bullet tracers (LineRenderer), muzzle flash light,
    /// impact sparks/dust. One per scene (built by the setup; created on demand otherwise).
    /// </summary>
    public sealed class ShotEffects : MonoBehaviour
    {
        [SerializeField] private Material tracerMaterial;
        [SerializeField] private ParticleSystem impactSparks;
        [Tooltip("PART 9: particle material for explosions (URP default particle material).")]
        [SerializeField] private Material explosionMaterial;
        [SerializeField, Min(1)] private int tracerPool = 24;
        [SerializeField, Min(1)] private int flashPool = 6;

        private static ShotEffects instance;
        private readonly List<(LineRenderer line, float until)> tracers = new List<(LineRenderer, float)>();
        private readonly List<(Light light, float until)> flashes = new List<(Light, float)>();
        private readonly List<LineRenderer> flames = new List<LineRenderer>();   // the visible muzzle flash, one per flash light
        private int nextTracer, nextFlash;

        public static ShotEffects Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<ShotEffects>();
                    if (instance == null) instance = new GameObject("ShotEffects (auto)").AddComponent<ShotEffects>();
                }
                return instance;
            }
        }

        private void Awake()
        {
            instance = this;
            if (explosionMaterial != null) Explosion.sharedFireMaterial = explosionMaterial;
            if (tracerMaterial == null)
            {
                // scenes without a placed ShotEffects (metro, District Zero): a built-in shader that is always in builds
                var sh = Shader.Find("Sprites/Default");
                if (sh != null) tracerMaterial = new Material(sh) { color = new Color(1f, 0.85f, 0.55f) };
            }
            for (int i = 0; i < tracerPool; i++)
            {
                var go = new GameObject("Tracer");
                go.transform.SetParent(transform, false);
                var l = go.AddComponent<LineRenderer>();
                l.positionCount = 2;
                l.widthMultiplier = 0.035f;
                l.numCapVertices = 2;
                l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                l.receiveShadows = false;
                if (tracerMaterial != null) l.sharedMaterial = tracerMaterial;
                l.enabled = false;
                tracers.Add((l, 0f));
            }
            for (int i = 0; i < flashPool; i++)
            {
                var go = new GameObject("MuzzleFlash");
                go.transform.SetParent(transform, false);
                var l = go.AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 7f;
                l.intensity = 6f;
                l.color = new Color(1f, 0.75f, 0.35f);
                l.shadows = LightShadows.None;
                l.enabled = false;
                flashes.Add((l, 0f));

                var flame = new GameObject("Flame").AddComponent<LineRenderer>();
                flame.transform.SetParent(go.transform, false);
                flame.positionCount = 2;
                flame.widthCurve = new AnimationCurve(new Keyframe(0f, 0.05f), new Keyframe(0.35f, 0.2f), new Keyframe(1f, 0f));
                flame.startColor = new Color(1f, 0.95f, 0.7f);
                flame.endColor = new Color(1f, 0.55f, 0.15f, 0.6f);
                flame.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                flame.receiveShadows = false;
                if (tracerMaterial != null) flame.sharedMaterial = tracerMaterial;
                flame.enabled = false;
                flames.Add(flame);
            }
        }

        private void OnDestroy() { if (instance == this) instance = null; }

        public void Shot(Vector3 muzzle, Vector3 end, bool hit, Vector3 normal, Color tint)
        {
            if (tracers.Count > 0)
            {
                var (l, _) = tracers[nextTracer];
                l.SetPosition(0, muzzle);
                l.SetPosition(1, end);
                l.startColor = tint;
                l.endColor = new Color(tint.r, tint.g, tint.b, 0.1f);
                l.enabled = true;
                tracers[nextTracer] = (l, Time.time + 0.05f);
                nextTracer = (nextTracer + 1) % tracers.Count;
            }
            if (flashes.Count > 0)
            {
                var (f, _) = flashes[nextFlash];
                f.transform.position = muzzle;
                f.enabled = true;
                var flame = flames[nextFlash];
                flame.SetPosition(0, muzzle);
                flame.SetPosition(1, muzzle + (end - muzzle).normalized * 0.45f);
                flame.enabled = true;
                flashes[nextFlash] = (f, Time.time + 0.05f);
                nextFlash = (nextFlash + 1) % flashes.Count;
            }
            if (hit && impactSparks != null)
            {
                impactSparks.transform.SetPositionAndRotation(end, Quaternion.LookRotation(normal.sqrMagnitude > 0.01f ? normal : Vector3.up));
                impactSparks.Emit(8);
            }
        }

        private void LateUpdate()
        {
            float now = Time.time;
            for (int i = 0; i < tracers.Count; i++) if (tracers[i].line.enabled && now > tracers[i].until) tracers[i].line.enabled = false;
            for (int i = 0; i < flashes.Count; i++) if (flashes[i].light.enabled && now > flashes[i].until) flashes[i].light.enabled = flames[i].enabled = false;
        }
    }
}
