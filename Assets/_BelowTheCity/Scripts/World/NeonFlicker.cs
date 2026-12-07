using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>Neon sign flicker: drives emission via MaterialPropertyBlock (no material instances) and an optional Light.</summary>
    public sealed class NeonFlicker : MonoBehaviour
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer[] renderers = new Renderer[0];
        [SerializeField] private Light neonLight;
        [ColorUsage(false, true)] [SerializeField] private Color emission = new Color(4f, 0.6f, 2.5f);
        [SerializeField, Range(0f, 1f)] private float flickerChancePerSecond = 0.15f;
        [SerializeField, Min(0.01f)] private float flickerDuration = 0.12f;

        private MaterialPropertyBlock block;
        private float baseLightIntensity;
        private float offTimer;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            if (neonLight != null) baseLightIntensity = neonLight.intensity;
            Apply(1f);
        }

        private void Update()
        {
            if (offTimer > 0f)
            {
                offTimer -= Time.deltaTime;
                if (offTimer <= 0f) Apply(1f);
                return;
            }
            if (Random.value < flickerChancePerSecond * Time.deltaTime)
            {
                offTimer = flickerDuration * Random.Range(0.5f, 1.5f);
                Apply(0.15f);
            }
        }

        private void Apply(float k)
        {
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(EmissionId, emission * k);
                r.SetPropertyBlock(block);
            }
            if (neonLight != null) neonLight.intensity = baseLightIntensity * k;
        }
    }
}
