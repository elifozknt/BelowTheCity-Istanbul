using UnityEngine;

namespace BelowTheCity.World.RealMap
{
    /// <summary>PART 7: container asset whose sub-assets are the generated city meshes (keeps the scene file small).</summary>
    public sealed class RealMapAssetStore : ScriptableObject
    {
        [TextArea] public string source;
        public int buildings, roads, trees;
    }
}
