using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// The light strips on a gun (renderers named "Accent...") glow in the colour of the chosen look
    /// (Gün batımı orange, Gündüz gold, Gece blue, Neon pink, Sisli sabah mint). Uses a property block:
    /// the shared material asset is never changed.
    /// </summary>
    public sealed class GunAccent : MonoBehaviour
    {
        [Tooltip("Emission strength of the strips.")]
        [SerializeField, Min(0f)] private float glow = 4f;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        private Renderer[] strips;
        private MaterialPropertyBlock block;

        private void Awake()
        {
            var list = new System.Collections.Generic.List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r.name.StartsWith("Accent")) list.Add(r);
            strips = list.ToArray();
            block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            WorldLook.Changed += OnLook;
            Paint(WorldLook.Accent);
        }

        private void OnDisable() => WorldLook.Changed -= OnLook;

        private void OnLook(int index) => Paint(WorldLook.Presets[index].accent);

        private void Paint(Color c)
        {
            if (strips == null) return;
            foreach (var r in strips)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(BaseColor, c);
                block.SetColor(EmissionColor, c * glow);
                r.SetPropertyBlock(block);
            }
        }
    }
}
