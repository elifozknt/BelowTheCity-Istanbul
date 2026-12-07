using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// Unit cubes whose UVs are measured in metres of the box's real size, so tiling textures keep the
    /// same density on every wall, slab and kerb instead of stretching with the scale.
    /// The mesh stays a 1 x 1 x 1 cube (transform scale and colliders unchanged); only the UVs differ.
    /// Meshes are shared per size (rounded to 25 cm) and saved as sub-assets of one container asset,
    /// so prefabs can reference them too.
    /// </summary>
    internal static class BoxMeshLibrary
    {
        private const string ContainerPath = BTCPaths.Models + "/BoxMeshes_WorldUV.asset";
        private const float Quantum = 0.25f;

        private static Dictionary<string, Mesh> cache;
        private static Mesh container;

        public static Mesh Get(Vector3 size)
        {
            if (cache == null) Load();
            var q = new Vector3(Snap(size.x), Snap(size.y), Snap(size.z));
            string key = $"Box_{q.x:0.##}_{q.y:0.##}_{q.z:0.##}";
            if (cache.TryGetValue(key, out var mesh) && mesh != null) return mesh;

            mesh = Build(q);
            mesh.name = key;
            if (container == null)
            {
                EditorUtil.EnsureFolder(BTCPaths.Models);
                AssetDatabase.CreateAsset(mesh, ContainerPath);
                container = mesh;
            }
            else
            {
                AssetDatabase.AddObjectToAsset(mesh, container);
            }
            cache[key] = mesh;
            return mesh;
        }

        /// <summary>Forget the in-memory cache (the asset stays). Called at the start of every setup run.</summary>
        public static void Reset()
        {
            cache = null;
            container = null;
        }

        private static float Snap(float v) => Mathf.Max(Quantum, Mathf.Round(Mathf.Abs(v) / Quantum) * Quantum);

        private static void Load()
        {
            cache = new Dictionary<string, Mesh>();
            container = AssetDatabase.LoadAssetAtPath<Mesh>(ContainerPath);
            if (container == null) return;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(ContainerPath))
                if (o is Mesh m && !cache.ContainsKey(m.name)) cache[m.name] = m;
        }

        // 6 faces x 4 vertices, same winding and normals as Unity's built-in cube.
        private static Mesh Build(Vector3 s)
        {
            var v = new List<Vector3>(24);
            var n = new List<Vector3>(24);
            var uv = new List<Vector2>(24);
            var tri = new List<int>(36);

            // face: normal, u axis, v axis, size along u, size along v
            void Face(Vector3 normal, Vector3 uAxis, Vector3 vAxis, float su, float sv)
            {
                int start = v.Count;
                Vector3 c = normal * 0.5f;
                v.Add(c - uAxis * 0.5f - vAxis * 0.5f);
                v.Add(c + uAxis * 0.5f - vAxis * 0.5f);
                v.Add(c + uAxis * 0.5f + vAxis * 0.5f);
                v.Add(c - uAxis * 0.5f + vAxis * 0.5f);
                for (int i = 0; i < 4; i++) n.Add(normal);
                uv.Add(new Vector2(0f, 0f));
                uv.Add(new Vector2(su, 0f));
                uv.Add(new Vector2(su, sv));
                uv.Add(new Vector2(0f, sv));
                tri.Add(start); tri.Add(start + 2); tri.Add(start + 1);
                tri.Add(start); tri.Add(start + 3); tri.Add(start + 2);
            }

            // u x v must point along -normal for this winding (Unity is clockwise = front face)
            Face(Vector3.forward, Vector3.left, Vector3.up, s.x, s.y);   // +Z
            Face(Vector3.back, Vector3.right, Vector3.up, s.x, s.y);     // -Z
            Face(Vector3.right, Vector3.forward, Vector3.up, s.z, s.y);  // +X
            Face(Vector3.left, Vector3.back, Vector3.up, s.z, s.y);      // -X
            Face(Vector3.up, Vector3.right, Vector3.forward, s.x, s.z);  // +Y
            Face(Vector3.down, Vector3.right, Vector3.back, s.x, s.z);   // -Y

            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }
    }
}
