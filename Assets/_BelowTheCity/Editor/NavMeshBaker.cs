using BelowTheCity.World;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.EditorTools
{
    /// <summary>Bakes a NavMeshSurface over the static environment children and stores it as an asset.</summary>
    internal static class NavMeshBaker
    {
        public static NavMeshSurface Bake(GameObject environmentRoot, string assetPath)
        {
            var surface = EditorUtil.GetOrAdd<NavMeshSurface>(environmentRoot);
            surface.collectObjects = CollectObjects.Children;          // only static level geometry (not cars, tram, NPCs)
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = ~((1 << EditorUtil.Layer("Player")) | (1 << EditorUtil.Layer("Vehicle")) |
                                  (1 << EditorUtil.Layer("NPC")) | (1 << EditorUtil.Layer("Water")) |
                                  (1 << EditorUtil.Layer("MinimapIcon")) | (1 << 2));
            surface.BuildNavMesh();

            if (surface.navMeshData != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
                AssetDatabase.CreateAsset(surface.navMeshData, assetPath);
                Debug.Log($"[BTC Setup] NavMesh baked -> {assetPath}");
            }
            else
            {
                Debug.LogWarning("[BTC Setup] NavMesh bake produced no data. Select the ENVIRONMENT object and press Bake on NavMeshSurface.");
            }

            if (environmentRoot.GetComponent<NavMeshBakeGuard>() == null) environmentRoot.AddComponent<NavMeshBakeGuard>();
            return surface;
        }
    }
}
