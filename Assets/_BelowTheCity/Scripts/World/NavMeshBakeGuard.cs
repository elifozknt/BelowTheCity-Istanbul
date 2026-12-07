using Unity.AI.Navigation;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Safety net: the setup tool bakes the NavMesh into an asset. If that data is missing
    /// (e.g. the asset was deleted), build it once at load so NPCs still work, and warn.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    [RequireComponent(typeof(NavMeshSurface))]
    public sealed class NavMeshBakeGuard : MonoBehaviour
    {
        private void Awake()
        {
            var surface = GetComponent<NavMeshSurface>();
            if (surface.navMeshData != null) return;
            Debug.LogWarning("[BTC] NavMesh data missing - building at runtime. Re-run the setup or press Bake on the NavMeshSurface.", this);
            surface.BuildNavMesh();
        }
    }
}
