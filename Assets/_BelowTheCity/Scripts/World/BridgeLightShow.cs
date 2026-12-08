using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// PART 6: colour-cycling LED show on the Bosphorus bridge cables and towers (neon city at night).
    /// All target renderers share one runtime copy of their material, so the asset is never modified
    /// and the cost is a single SetColor per frame.
    /// </summary>
    public sealed class BridgeLightShow : MonoBehaviour
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer[] targets = new Renderer[0];
        [SerializeField] private Gradient colours = DefaultGradient();
        [SerializeField, Min(1f)] private float cycleSeconds = 24f;
        [SerializeField, Min(0f)] private float intensity = 3.2f;
        [Tooltip("Gentle breathing on top of the colour cycle (0 = off).")]
        [SerializeField, Range(0f, 1f)] private float pulse = 0.25f;

        private Material runtime;

        private void Awake()
        {
            if (targets.Length == 0 || targets[0] == null) { enabled = false; return; }
            runtime = new Material(targets[0].sharedMaterial) { name = targets[0].sharedMaterial.name + " (LightShow)" };
            runtime.EnableKeyword("_EMISSION");
            foreach (var r in targets) if (r != null) r.sharedMaterial = runtime;
        }

        private void OnDestroy()
        {
            if (runtime != null) Destroy(runtime);
        }

        private void Update()
        {
            if (runtime == null) return;
            runtime.SetColor(EmissionId, Evaluate(colours, Time.time, cycleSeconds, intensity, pulse));
        }

        /// <summary>Emission colour at time t (pure, EditMode-testable).</summary>
        public static Color Evaluate(Gradient g, float t, float cycleSeconds, float intensity, float pulse)
        {
            float phase = Mathf.Repeat(t / Mathf.Max(0.01f, cycleSeconds), 1f);
            float breathe = 1f - pulse * 0.5f * (1f + Mathf.Sin(t * 1.7f));
            Color c = g != null ? g.Evaluate(phase) : Color.white;
            return c * (intensity * breathe);
        }

        public static Gradient DefaultGradient()
        {
            var g = new Gradient();
            g.SetKeys(new[]
                {
                    new GradientColorKey(new Color(0.55f, 0.2f, 1f), 0f),     // violet
                    new GradientColorKey(new Color(0.1f, 0.85f, 1f), 0.25f),  // cyan
                    new GradientColorKey(new Color(1f, 0.2f, 0.65f), 0.5f),   // pink
                    new GradientColorKey(new Color(1f, 0.7f, 0.25f), 0.75f),  // gold
                    new GradientColorKey(new Color(0.55f, 0.2f, 1f), 1f),
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }
    }
}
