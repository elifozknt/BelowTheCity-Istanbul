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
        private static readonly int Metallic = Shader.PropertyToID("_Metallic");
        private static readonly int Smoothness = Shader.PropertyToID("_Smoothness");
        private Renderer[] strips;
        private Renderer[] body;   // "Gun_Metal" parts take the chosen finish (GunSkin)
        private MaterialPropertyBlock block;

        private void Awake()
        {
            var list = new System.Collections.Generic.List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r.name.StartsWith("Accent")) list.Add(r);
            strips = list.ToArray();
            var metal = new System.Collections.Generic.List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r.sharedMaterial != null && r.sharedMaterial.name.Contains("Gun_Metal")) metal.Add(r);
            body = metal.ToArray();
            block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            WorldLook.Changed += OnLook;
            GunSkin.Changed += OnSkin;
            Paint(WorldLook.Accent);
            OnSkin(GunSkin.Current);
        }

        private void OnDisable()
        {
            WorldLook.Changed -= OnLook;
            GunSkin.Changed -= OnSkin;
        }

        private void OnSkin(int index)
        {
            if (body == null) return;
            var f = GunSkin.Finishes[index];
            foreach (var r in body)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(BaseColor, f.color);
                block.SetFloat(Metallic, f.metallic);
                block.SetFloat(Smoothness, f.smoothness);
                r.SetPropertyBlock(block);
            }
        }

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
