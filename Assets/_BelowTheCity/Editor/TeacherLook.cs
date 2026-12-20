using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// Makes the MetaPerson teacher avatar match the teacher's reference sheet:
    ///  - open black denim jacket over the T-shirt (shell built from the shirt part of the outfit mesh, front left open,
    ///    sleeves built from the arm part of the body mesh), both skinned to the same bones so they move with him,
    ///  - fuller curly hair (a slightly lifted shell of the dark-hair area of the head mesh, using the head texture),
    ///  - white T-shirt, black jeans and white sneakers come from the recoloured outfit texture (KARI_Color).
    /// Measures everything relative to the avatar's own height and front, so units and axis flips do not matter.
    /// </summary>
    internal static class TeacherLook
    {
        private const string GeneratedFolder = BTCAssetFactory.TeacherFolder + "/Generated";

        public static void Apply(GameObject model)
        {
            var smrs = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var outfit = smrs.FirstOrDefault(r => r.sharedMesh != null && r.name.ToLowerInvariant().Contains("outfit"));
            var body = smrs.FirstOrDefault(r => r.sharedMesh != null && r.name.ToLowerInvariant().Contains("body"));
            var head = smrs.Where(r => r.sharedMesh != null && r.name.ToLowerInvariant().Contains("head"))
                           .OrderByDescending(r => r.sharedMesh.vertexCount).FirstOrDefault();
            var eye = smrs.FirstOrDefault(r => r.sharedMesh != null && r.name.ToLowerInvariant().Contains("eyeball"));
            if (outfit == null || head == null) { Debug.LogWarning("[BTC Setup] Teacher look: outfit/head mesh not found, skipped."); return; }

            float feet = outfit.sharedMesh.bounds.min.y;
            float height = head.sharedMesh.bounds.max.y - feet;
            if (height <= 0f) return;
            float front = eye != null && eye.sharedMesh.bounds.center.z < head.sharedMesh.bounds.center.z ? -1f : 1f;

            EditorUtil.EnsureFolder(GeneratedFolder);
            var denim = DenimMaterial();

            var kari = ReadTexture("KARI_", "_Color");
            if (kari != null)
            {
                var torso = JacketTorso(outfit.sharedMesh, kari, height, feet, front);
                if (torso != null) AddSkinned(outfit, "Jacket_Torso", torso, denim);
            }
            if (body != null)
            {
                var sleeves = JacketSleeves(body, height);
                if (sleeves != null) AddSkinned(body, "Jacket_Sleeves", sleeves, denim);
            }
            var headTex = ReadTexture("AvatarHead", "_Color");
            if (headTex != null)
            {
                var hair = HairVolume(head.sharedMesh, headTex, height, feet, front);
                if (hair != null) AddSkinned(head, "Hair_Volume", hair, head.sharedMaterial);
            }
            Debug.Log("[BTC Setup] Teacher look: open black denim jacket, curly hair volume, white tee / black jeans / white sneakers.");
        }

        // ---------------------------------------------------------------- pieces

        private static Mesh JacketTorso(Mesh src, Color32[] tex, float h, float feet, float front)
        {
            var v = src.vertices; var n = src.normals; var uv = src.uv; var tris = src.triangles;
            int tw = texW, th = texH;
            var keep = new List<int>();
            var used = new HashSet<int>();
            float open = 0.036f * h;
            for (int t = 0; t < tris.Length; t += 3)
            {
                int a = tris[t], b = tris[t + 1], c = tris[t + 2];
                Vector2 cuv = (uv[a] + uv[b] + uv[c]) / 3f;
                if (cuv.y <= 0.5f) continue;                         // shirt lives in the upper half of the texture
                var col = Sample(tex, tw, th, cuv);
                float luma = 0.299f * col.r + 0.587f * col.g + 0.114f * col.b;
                bool shirt = col.b > col.r + 6 && luma > 110;        // light-blue fabric in the original texture
                bool white = luma > 185 && Mathf.Abs(col.r - col.b) < 22 && Mathf.Abs(col.g - col.b) < 22;   // recoloured white tee
                if (!shirt && !white) continue;
                Vector3 m = (v[a] + v[b] + v[c]) / 3f;
                bool frontOpen = m.z * front > 0f && Mathf.Abs(m.x) < open && (m.y - feet) > 0.5f * h;
                if (frontOpen) continue;
                keep.Add(a); keep.Add(b); keep.Add(c);
                used.Add(a); used.Add(b); used.Add(c);
            }
            if (keep.Count == 0) return null;
            var nv = Inflate(v, n, 0.009f * h);
            foreach (int i in used)   // straight jacket edge down the front
                if (v[i].z * front > 0f && Mathf.Abs(v[i].x) < open && (v[i].y - feet) > 0.5f * h)
                    nv[i].x = (nv[i].x >= 0f ? 1f : -1f) * open;
            return Copy(src, "Teacher_JacketTorso", nv, keep, 6f);
        }

        private static Mesh JacketSleeves(SkinnedMeshRenderer body, float h)
        {
            var src = body.sharedMesh;
            var v = src.vertices; var n = src.normals; var tris = src.triangles; var bw = src.boneWeights;
            if (bw == null || bw.Length != v.Length) return null;
            var armBones = new HashSet<int>();
            for (int i = 0; i < body.bones.Length; i++)
            {
                var b = body.bones[i];
                if (b == null) continue;
                string nm = b.name;
                if (nm.EndsWith("Arm") || nm.Contains("ForeArm")) armBones.Add(i);
            }
            float Arm(BoneWeight w) =>
                (armBones.Contains(w.boneIndex0) ? w.weight0 : 0f) + (armBones.Contains(w.boneIndex1) ? w.weight1 : 0f) +
                (armBones.Contains(w.boneIndex2) ? w.weight2 : 0f) + (armBones.Contains(w.boneIndex3) ? w.weight3 : 0f);
            bool Good(int i) => Arm(bw[i]) > 0.5f && Mathf.Abs(v[i].x) < 0.335f * h && Mathf.Abs(v[i].x) > 0.1f * h;
            var keep = new List<int>();
            for (int t = 0; t < tris.Length; t += 3)
                if (Good(tris[t]) && Good(tris[t + 1]) && Good(tris[t + 2])) { keep.Add(tris[t]); keep.Add(tris[t + 1]); keep.Add(tris[t + 2]); }
            if (keep.Count == 0) return null;
            return Copy(src, "Teacher_JacketSleeves", Inflate(v, n, 0.011f * h), keep, 6f);
        }

        private static Mesh HairVolume(Mesh src, Color32[] tex, float h, float feet, float front)
        {
            var v = src.vertices; var n = src.normals; var uv = src.uv; var tris = src.triangles;
            var keep = new List<int>();
            for (int t = 0; t < tris.Length; t += 3)
            {
                int a = tris[t], b = tris[t + 1], c = tris[t + 2];
                var col = Sample(tex, texW, texH, (uv[a] + uv[b] + uv[c]) / 3f);
                float luma = 0.299f * col.r + 0.587f * col.g + 0.114f * col.b;
                if (luma >= 70f) continue;                                    // only the painted hair
                Vector3 m = (v[a] + v[b] + v[c]) / 3f;
                float y = (m.y - feet) / h;
                if (y > 0.935f || (m.z * front < 0.011f * h && y > 0.9f)) { keep.Add(a); keep.Add(b); keep.Add(c); }
            }
            if (keep.Count == 0) return null;
            var rng = new System.Random(1);
            var nv = new Vector3[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                // Volume on top for the curls, tapering to nothing toward the nape so there is no ledge at the hairline.
                float taper = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.9f, 0.95f, (v[i].y - feet) / h));
                nv[i] = v[i] + n[i] * ((0.006f * h + (float)rng.NextDouble() * 0.004f * h) * taper);
            }
            return Copy(src, "Teacher_HairVolume", nv, keep, 1f);
        }

        // ---------------------------------------------------------------- helpers

        private static Vector3[] Inflate(Vector3[] v, Vector3[] n, float d)
        {
            var o = new Vector3[v.Length];
            for (int i = 0; i < v.Length; i++) o[i] = v[i] + (i < n.Length ? n[i] : Vector3.zero) * d;
            return o;
        }

        private static Mesh Copy(Mesh src, string name, Vector3[] verts, List<int> tris, float uvScale)
        {
            string path = $"{GeneratedFolder}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
            var m = new Mesh { name = name, indexFormat = verts.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.vertices = verts;
            m.normals = src.normals;
            var uv = src.uv;
            if (!Mathf.Approximately(uvScale, 1f)) uv = uv.Select(u => u * uvScale).ToArray();
            m.uv = uv;
            if (src.tangents != null && src.tangents.Length == verts.Length) m.tangents = src.tangents;
            m.boneWeights = src.boneWeights;
            m.bindposes = src.bindposes;
            m.triangles = tris.ToArray();
            m.RecalculateBounds();
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static void AddSkinned(SkinnedMeshRenderer like, string name, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(like.transform.parent, false);
            go.transform.localPosition = like.transform.localPosition;
            go.transform.localRotation = like.transform.localRotation;
            go.transform.localScale = like.transform.localScale;
            go.layer = like.gameObject.layer;
            var r = go.AddComponent<SkinnedMeshRenderer>();
            r.sharedMesh = mesh;
            r.bones = like.bones;
            r.rootBone = like.rootBone;
            r.sharedMaterial = mat;
            var b = like.localBounds;
            b.Expand(b.size.magnitude * 0.05f);
            r.localBounds = b;
            r.updateWhenOffscreen = false;
            r.shadowCastingMode = ShadowCastingMode.On;
        }

        private static Material DenimMaterial()
        {
            const string texPath = BTCAssetFactory.TeacherFolder + "/Textures/T_TeacherDenim.png";
            var m = BTCAssetFactory.LitMaterial("Teacher_BlackDenim", new Color(0.85f, 0.85f, 0.88f), 0.16f, 0f);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) m.SetTexture("_BaseMap", tex);
            else m.SetColor("_BaseColor", new Color(0.12f, 0.12f, 0.13f));
            m.SetFloat("_Cull", (float)CullMode.Off);   // the open front shows the lining
            EditorUtility.SetDirty(m);
            return m;
        }

        private static int texW, texH;

        /// <summary>Reads a texture file of the teacher straight from disk (the imported copy may not be readable).</summary>
        private static Color32[] ReadTexture(string prefix, string kind)
        {
            string dir = BTCAssetFactory.TeacherFolder + "/Textures";
            if (!Directory.Exists(dir)) return null;
            string file = Directory.GetFiles(dir)
                .Where(p => !p.EndsWith(".meta"))
                .Select(Path.GetFileName)
                .FirstOrDefault(f => f.StartsWith(prefix) && f.Contains(kind));
            if (file == null) return null;
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!t.LoadImage(File.ReadAllBytes(Path.Combine(dir, file)))) { Object.DestroyImmediate(t); return null; }
            texW = t.width; texH = t.height;
            var px = t.GetPixels32();
            Object.DestroyImmediate(t);
            return px;
        }

        private static Color32 Sample(Color32[] px, int w, int h, Vector2 uv)
        {
            float u = uv.x - Mathf.Floor(uv.x), v = uv.y - Mathf.Floor(uv.y);
            int x = Mathf.Clamp((int)(u * w), 0, w - 1), y = Mathf.Clamp((int)(v * h), 0, h - 1);   // GetPixels32: row 0 = bottom
            return px[y * w + x];
        }
    }
}
