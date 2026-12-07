using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Slowly scrolls a URP Lit surface's texture coordinates (water ripples) through a MaterialPropertyBlock,
    /// so the shared material asset is never modified at runtime.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public sealed class SurfaceScroll : MonoBehaviour
    {
        private static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");

        [SerializeField] private Vector2 speed = new Vector2(0.012f, 0.02f);

        private Renderer target;
        private MaterialPropertyBlock block;
        private Vector2 scale = Vector2.one;

        private void Awake()
        {
            target = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
            var m = target.sharedMaterial;
            if (m != null && m.HasProperty("_BaseMap")) scale = m.GetTextureScale("_BaseMap");
        }

        private void Update()
        {
            float t = Time.time;
            target.GetPropertyBlock(block);
            block.SetVector(BaseMapST, new Vector4(scale.x, scale.y, Mathf.Repeat(t * speed.x, 1f), Mathf.Repeat(t * speed.y, 1f)));
            target.SetPropertyBlock(block);
        }
    }
}
