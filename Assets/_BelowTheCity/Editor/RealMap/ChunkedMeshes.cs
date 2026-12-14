using System.Collections.Generic;
using BelowTheCity.World.RealMap;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools.RealMap
{
    /// <summary>Growing mesh data (one material).</summary>
    internal sealed class MeshData
    {
        public readonly List<Vector3> V = new List<Vector3>();
        public readonly List<Vector2> UV = new List<Vector2>();
        public readonly List<int> T = new List<int>();
        public int Count => V.Count;

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
        {
            int i = V.Count;
            V.Add(a); V.Add(b); V.Add(c); V.Add(d);
            UV.Add(ua); UV.Add(ub); UV.Add(uc); UV.Add(ud);
            T.Add(i); T.Add(i + 1); T.Add(i + 2);
            T.Add(i); T.Add(i + 2); T.Add(i + 3);
        }

        /// <summary>Axis-aligned or rotated box (centre, half extents along right/up/forward).</summary>
        public void Box(Vector3 c, Vector3 right, Vector3 up, Vector3 fwd, float uvScale = 1f)
        {
            Vector3[] p =
            {
                c - right - up - fwd, c + right - up - fwd, c + right + up - fwd, c - right + up - fwd,
                c - right - up + fwd, c + right - up + fwd, c + right + up + fwd, c - right + up + fwd,
            };
            float w = right.magnitude * 2f * uvScale, h = up.magnitude * 2f * uvScale, d = fwd.magnitude * 2f * uvScale;
            Quad(p[0], p[3], p[2], p[1], new Vector2(0, 0), new Vector2(0, h), new Vector2(w, h), new Vector2(w, 0)); // -fwd
            Quad(p[5], p[6], p[7], p[4], new Vector2(0, 0), new Vector2(0, h), new Vector2(w, h), new Vector2(w, 0)); // +fwd
            Quad(p[4], p[7], p[3], p[0], new Vector2(0, 0), new Vector2(0, h), new Vector2(d, h), new Vector2(d, 0)); // -right
            Quad(p[1], p[2], p[6], p[5], new Vector2(0, 0), new Vector2(0, h), new Vector2(d, h), new Vector2(d, 0)); // +right
            Quad(p[3], p[7], p[6], p[2], new Vector2(0, 0), new Vector2(0, d), new Vector2(w, d), new Vector2(w, 0)); // top
            Quad(p[4], p[0], p[1], p[5], new Vector2(0, 0), new Vector2(0, d), new Vector2(w, d), new Vector2(w, 0)); // bottom
        }
    }

    /// <summary>
    /// Collects geometry into tiles (256 m) per material, then makes one GameObject per tile+material
    /// with optional MeshCollider. Meshes are stored as sub-assets of Map/Generated/RealMapMeshes.asset.
    /// </summary>
    internal sealed class ChunkedMeshes
    {
        public const float Tile = 256f;
        private readonly Dictionary<(string mat, int tx, int tz), MeshData> chunks = new Dictionary<(string, int, int), MeshData>();
        private readonly string prefix;
        private readonly bool colliders;
        private readonly int layer;
        private readonly ShadowCastingMode shadows;

        public ChunkedMeshes(string prefix, bool colliders, int layer = 0, ShadowCastingMode shadows = ShadowCastingMode.On)
        {
            this.prefix = prefix;
            this.colliders = colliders;
            this.layer = layer;
            this.shadows = shadows;
        }

        public MeshData For(string material, Vector3 at)
        {
            var key = (material, Mathf.FloorToInt(at.x / Tile), Mathf.FloorToInt(at.z / Tile));
            if (!chunks.TryGetValue(key, out var m) || m.Count > 60000)
            {
                if (m != null) { Flushed.Add((key, m)); }
                m = new MeshData();
                chunks[key] = m;
            }
            return m;
        }

        private readonly List<((string mat, int tx, int tz) key, MeshData data)> Flushed = new List<((string, int, int), MeshData)>();

        public int Emit(BTCAssets a, Transform parent, RealMapAssetStore store, float cullScreenSize = 0.01f)
        {
            var all = new List<((string mat, int tx, int tz) key, MeshData data)>(Flushed);
            foreach (var kv in chunks) all.Add((kv.Key, kv.Value));
            int n = 0;
            foreach (var (key, data) in all)
            {
                if (data.Count == 0) continue;
                var mesh = new Mesh { name = $"{prefix}_{key.mat}_{key.tx}_{key.tz}_{n}", indexFormat = IndexFormat.UInt32 };
                mesh.SetVertices(data.V);
                mesh.SetUVs(0, data.UV);
                mesh.SetTriangles(data.T, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                if (store != null) AssetDatabase.AddObjectToAsset(mesh, store);

                var go = new GameObject(mesh.name) { layer = layer };
                go.transform.SetParent(parent, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = a.M(key.mat);
                r.shadowCastingMode = shadows;
                if (colliders) go.AddComponent<MeshCollider>().sharedMesh = mesh;
                if (cullScreenSize > 0f)
                {
                    var lod = go.AddComponent<LODGroup>();
                    lod.SetLODs(new[] { new LOD(cullScreenSize, new Renderer[] { r }) });
                    lod.RecalculateBounds();
                }
                n++;
            }
            return n;
        }
    }
}
