using System.Collections.Generic;
using System.IO;
using BelowTheCity.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 10: bakes a clean, GTA-style street map of the open scene: every static mesh's upward-facing triangles are
    /// rasterized top-down; the highest surface per pixel decides its colour (road / pavement / water / park / building).
    /// Buildings get outlines and a light shade by height, water a lighter shoreline. The minimap then draws this picture
    /// (rotated with the camera) under a camera that only renders icons and the GPS line, so the map reads at a glance.
    /// </summary>
    internal static class MinimapBaker
    {
        private enum Cat : byte { None, Ground, Pavement, Road, Water, Green, Building }

        private static readonly Color32 CNone = new Color32(30, 33, 46, 255);
        private static readonly Color32 CGround = new Color32(38, 42, 57, 255);
        private static readonly Color32 CPave = new Color32(52, 57, 74, 255);
        private static readonly Color32 CRoad = new Color32(118, 126, 150, 255);
        private static readonly Color32 CRoadEdge = new Color32(82, 88, 108, 255);
        private static readonly Color32 CWater = new Color32(18, 62, 102, 255);
        private static readonly Color32 CShore = new Color32(48, 112, 156, 255);
        private static readonly Color32 CGreen = new Color32(34, 74, 52, 255);
        private static readonly Color32 CBuild = new Color32(60, 50, 82, 255);
        private static readonly Color32 CBuildEdge = new Color32(150, 110, 190, 255);

        /// <summary>Bakes the map for the scene's MinimapController and wires it in. Safe to call when there is none.</summary>
        public static void BakeActiveScene(string fileName, int maxRes = 3072, float metersPerPixel = 0.7f)
        {
            var ctrl = Object.FindFirstObjectByType<MinimapController>();
            if (ctrl == null) return;
            var so = new SerializedObject(ctrl);
            Vector3 center = so.FindProperty("fullMapCenter").vector3Value;
            float fullSize = so.FindProperty("fullMapSize").floatValue;

            // area: everything static that is not water, clamped to a sensible square around the play area
            var renderers = Collect();
            Bounds? content = null;
            foreach (var (r, _) in renderers)
            {
                if (IsWater(r)) continue;
                var b = r.bounds;
                if (b.size.x > 3000f || b.size.z > 3000f) continue;
                if (content == null) content = b; else { var c = content.Value; c.Encapsulate(b); content = c; }
            }
            float half = fullSize * 1.3f;
            if (content != null)
            {
                var c = content.Value;
                half = Mathf.Max(half, Mathf.Abs(c.min.x - center.x), Mathf.Abs(c.max.x - center.x), Mathf.Abs(c.min.z - center.z), Mathf.Abs(c.max.z - center.z));
            }
            half = Mathf.Clamp(half + 40f, 120f, 1800f);
            var area = new Rect(center.x - half, center.z - half, half * 2f, half * 2f);
            int res = Mathf.Clamp(Mathf.CeilToInt(area.width / metersPerPixel), 512, maxRes);

            var tex = Rasterize(renderers, area, res);
            string folder = BTCPaths.Root + "/Map/Generated";
            EditorUtil.EnsureFolder(folder);
            string path = $"{folder}/{fileName}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureType = TextureImporterType.Default;
            ti.mipmapEnabled = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Trilinear;
            ti.anisoLevel = 2;
            ti.maxTextureSize = 4096;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.SaveAndReimport();
            var asset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            EditorUtil.SetRef(ctrl, "bakedMap", asset);
            so = new SerializedObject(ctrl);
            var areaProp = so.FindProperty("bakedArea");
            areaProp.rectValue = area;
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log($"[BTC Setup] PART 10 minimap baked: {path} ({res}x{res}, {area.width / res:0.00} m/px, {renderers.Count} meshes).");
        }

        private static List<(MeshRenderer r, MeshFilter f)> Collect()
        {
            var list = new List<(MeshRenderer, MeshFilter)>();
            var skipLayers = new HashSet<int> { 2, 5, EditorUtil.Layer("MinimapIcon"), EditorUtil.Layer("MapHidden"), EditorUtil.Layer("NPC"),
                EditorUtil.Layer("Player"), EditorUtil.Layer("Vehicle") };
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(false))
            {
                if (!r.enabled || !r.gameObject.isStatic || skipLayers.Contains(r.gameObject.layer)) continue;
                string n = r.gameObject.name;
                if (n.Contains("Skyline") || n.Contains("Beam") || n.Contains("Beacon") || n.Contains("Cloud") || n.Contains("Sky")) continue;
                var f = r.GetComponent<MeshFilter>();
                if (f == null || f.sharedMesh == null) continue;
                list.Add((r, f));
            }
            return list;
        }

        private static string MatNames(Renderer r)
        {
            var sb = new System.Text.StringBuilder(r.gameObject.name).Append('|');
            foreach (var m in r.sharedMaterials) if (m != null) sb.Append(m.name).Append('|');
            return sb.ToString();
        }

        private static bool IsWater(Renderer r)
        {
            string s = MatNames(r);
            return s.Contains("Water") || s.Contains("Sea_") || s.Contains("Bosphorus");
        }

        /// <summary>Category from a material/object name (pure, EditMode-tested).</summary>
        internal static int Classify(string objectName, string materialName)
        {
            string s = (objectName ?? "") + "|" + (materialName ?? "");
            if (s.Contains("Water") || s.Contains("Sea_") || s.Contains("Bosphorus")) return (int)Cat.Water;
            if (s.Contains("Asphalt") || s.Contains("Road") || s.Contains("BridgeDeck") || s.Contains("Cobble")) return (int)Cat.Road;
            if (s.Contains("Grass") || s.Contains("Leaves") || s.Contains("Park") || s.Contains("Tree") || s.Contains("Hedge")) return (int)Cat.Green;
            if (s.Contains("Sidewalk") || s.Contains("Paving") || s.Contains("Quay") || s.Contains("Plaza") || s.Contains("Pier") || s.Contains("Kerb")) return (int)Cat.Pavement;
            return (int)Cat.Ground;   // decided per triangle: high above its object's base = building roof
        }

        private static Texture2D Rasterize(List<(MeshRenderer r, MeshFilter f)> list, Rect area, int res)
        {
            int n = res * res;
            var top = new float[n];
            var cat = new byte[n];
            for (int i = 0; i < n; i++) top[i] = float.NegativeInfinity;
            float sx = res / area.width, sz = res / area.height;

            foreach (var (r, f) in list)
            {
                var b = r.bounds;
                if (b.max.x < area.xMin || b.min.x > area.xMax || b.max.z < area.yMin || b.min.z > area.yMax) continue;
                bool small = b.size.x < 1.2f && b.size.z < 1.2f;
                var mesh = f.sharedMesh;
                Vector3[] v;
                try { v = mesh.vertices; } catch { continue; }
                var m = r.localToWorldMatrix;
                var w = new Vector3[v.Length];
                for (int i = 0; i < v.Length; i++) w[i] = m.MultiplyPoint3x4(v[i]);
                var mats = r.sharedMaterials;
                for (int sub = 0; sub < mesh.subMeshCount; sub++)
                {
                    var mat = sub < mats.Length ? mats[sub] : null;
                    int baseCat = Classify(r.gameObject.name, mat != null ? mat.name : "");
                    if (small && baseCat != (int)Cat.Road) continue;   // lamps, bollards, signs
                    int[] tris;
                    try { tris = mesh.GetTriangles(sub); } catch { continue; }
                    for (int t = 0; t + 2 < tris.Length; t += 3)
                    {
                        Vector3 a = w[tris[t]], c1 = w[tris[t + 1]], c2 = w[tris[t + 2]];
                        Vector3 nrm = Vector3.Cross(c1 - a, c2 - a);
                        float len = nrm.magnitude;
                        if (len < 1e-6f || Mathf.Abs(nrm.y) / len < 0.35f) continue;   // walls do not show from above
                        byte c = (byte)baseCat;
                        if (baseCat == (int)Cat.Ground && Mathf.Max(a.y, c1.y, c2.y) > b.min.y + 2.5f) c = (byte)Cat.Building;
                        Tri(top, cat, res, area, sx, sz, a, c1, c2, c);
                    }
                }
            }

            // terrain (real map): parks from the grass splat where nothing else was drawn
            var terrain = Terrain.activeTerrain;
            if (terrain != null) PaintTerrain(terrain, cat, res, area);

            var px = new Color32[n];
            for (int z = 0; z < res; z++)
            for (int x = 0; x < res; x++)
            {
                int i = z * res + x;
                var k = (Cat)cat[i];
                Color32 col;
                switch (k)
                {
                    case Cat.Road: col = Edge(cat, res, x, z, Cat.Road) ? CRoadEdge : CRoad; break;
                    case Cat.Water: col = Edge(cat, res, x, z, Cat.Water, 2) ? CShore : CWater; break;
                    case Cat.Green: col = CGreen; break;
                    case Cat.Pavement: col = CPave; break;
                    case Cat.Building:
                        if (Edge(cat, res, x, z, Cat.Building)) col = CBuildEdge;
                        else
                        {
                            float h = Mathf.Clamp01((top[i] - 6f) / 60f);   // taller = lighter
                            col = Color32.Lerp(CBuild, new Color32(92, 80, 124, 255), h);
                        }
                        break;
                    case Cat.Ground: col = CGround; break;
                    default: col = CNone; break;
                }
                px[i] = col;
            }
            var tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
            tex.SetPixels32(px);
            tex.Apply(false);
            return tex;
        }

        private static bool Edge(byte[] cat, int res, int x, int z, Cat self, int r = 1)
        {
            for (int dz = -r; dz <= r; dz++)
            for (int dx = -r; dx <= r; dx++)
            {
                if (dx == 0 && dz == 0) continue;
                int xx = x + dx, zz = z + dz;
                if (xx < 0 || zz < 0 || xx >= res || zz >= res) continue;
                if (cat[zz * res + xx] != (byte)self) return true;
            }
            return false;
        }

        private static void Tri(float[] top, byte[] cat, int res, Rect area, float sx, float sz, Vector3 a, Vector3 b, Vector3 c, byte k)
        {
            float ax = (a.x - area.xMin) * sx, az = (a.z - area.yMin) * sz;
            float bx = (b.x - area.xMin) * sx, bz = (b.z - area.yMin) * sz;
            float cx = (c.x - area.xMin) * sx, cz = (c.z - area.yMin) * sz;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(ax, Mathf.Min(bx, cx))));
            int x1 = Mathf.Min(res - 1, Mathf.CeilToInt(Mathf.Max(ax, Mathf.Max(bx, cx))));
            int z0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(az, Mathf.Min(bz, cz))));
            int z1 = Mathf.Min(res - 1, Mathf.CeilToInt(Mathf.Max(az, Mathf.Max(bz, cz))));
            if (x0 > x1 || z0 > z1) return;
            float den = (bz - cz) * (ax - cx) + (cx - bx) * (az - cz);
            if (Mathf.Abs(den) < 1e-8f)
            {
                // degenerate in plan (thin): mark the cells it touches
                int ix = Mathf.Clamp(Mathf.RoundToInt(ax), 0, res - 1), iz = Mathf.Clamp(Mathf.RoundToInt(az), 0, res - 1);
                Put(top, cat, iz * res + ix, Mathf.Max(a.y, b.y, c.y), k);
                return;
            }
            for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f, pz = z + 0.5f;
                float l1 = ((bz - cz) * (px - cx) + (cx - bx) * (pz - cz)) / den;
                float l2 = ((cz - az) * (px - cx) + (ax - cx) * (pz - cz)) / den;
                float l3 = 1f - l1 - l2;
                const float e = -0.02f;
                if (l1 < e || l2 < e || l3 < e) continue;
                Put(top, cat, z * res + x, l1 * a.y + l2 * b.y + l3 * c.y, k);
            }
        }

        private static void Put(float[] top, byte[] cat, int i, float y, byte k)
        {
            // roads painted on a slab win over the slab itself (same height, drawn on top)
            if (y > top[i] + 0.02f || (k == (byte)Cat.Road && y > top[i] - 0.15f && cat[i] != (byte)Cat.Building))
            {
                top[i] = Mathf.Max(top[i], y);
                cat[i] = k;
            }
        }

        private static void PaintTerrain(Terrain terrain, byte[] cat, int res, Rect area)
        {
            var td = terrain.terrainData;
            if (td == null || td.alphamapLayers == 0) return;
            int grass = -1;
            var layers = td.terrainLayers;
            for (int i = 0; i < layers.Length; i++)
                if (layers[i] != null && layers[i].name.ToLowerInvariant().Contains("grass")) grass = i;
            var tp = terrain.transform.position;
            float[,,] alpha = grass >= 0 ? td.GetAlphamaps(0, 0, td.alphamapWidth, td.alphamapHeight) : null;
            for (int z = 0; z < res; z++)
            for (int x = 0; x < res; x++)
            {
                int i = z * res + x;
                if (cat[i] != (byte)Cat.None) continue;
                float wx = area.xMin + (x + 0.5f) / res * area.width, wz = area.yMin + (z + 0.5f) / res * area.height;
                float u = (wx - tp.x) / td.size.x, v = (wz - tp.z) / td.size.z;
                if (u < 0f || v < 0f || u > 1f || v > 1f) continue;
                cat[i] = (byte)Cat.Ground;
                if (alpha == null) continue;
                int ax = Mathf.Clamp((int)(u * (td.alphamapWidth - 1)), 0, td.alphamapWidth - 1);
                int az = Mathf.Clamp((int)(v * (td.alphamapHeight - 1)), 0, td.alphamapHeight - 1);
                if (alpha[az, ax, grass] > 0.5f) cat[i] = (byte)Cat.Green;
            }
        }
    }
}
