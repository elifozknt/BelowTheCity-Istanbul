using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// SİLAH DÜKKÂNI pictures: each shop item is built as a small 3D model (the real rifle from BuildGun,
    /// a frag grenade, a vest, a first-aid kit, golden rounds, magazines, an itibar coin), photographed by a
    /// temporary camera far below the scene and saved as a sprite in UI/Shop. Rebuilt on every Full Setup.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        internal const string ShopIconFolder = BTCPaths.Root + "/UI/Shop";
        internal static readonly string[] ShopIconNames = { "Rifle", "Ammo", "Grenades", "Armor", "Medkit", "GoldenRounds" };
        internal const string ShopCoinIcon = ShopIconFolder + "/Icon_Coin.png";

        private const int IconLayer = 30;
        private static readonly Vector3 StudioPos = new Vector3(0f, -3000f, 0f);

        private static void CreateShopIcons(BTCAssets a)
        {
            EditorUtil.EnsureFolder(ShopIconFolder);
            var brass = Lit("Shop_Brass", new Color(0.86f, 0.62f, 0.25f), 0.85f, 1f, null);
            var gold = Lit("Shop_Gold", new Color(1f, 0.78f, 0.25f), 0.9f, 1f, new Color(0.6f, 0.4f, 0.05f));
            var olive = Lit("Shop_Olive", new Color(0.27f, 0.31f, 0.17f), 0.35f, 0f, null);
            var vest = Lit("Shop_Vest", new Color(0.16f, 0.18f, 0.2f), 0.3f, 0f, null);
            var white = Lit("Shop_White", new Color(0.92f, 0.92f, 0.9f), 0.5f, 0f, null);
            var red = Lit("Shop_Red", new Color(0.85f, 0.08f, 0.1f), 0.5f, 0f, new Color(0.5f, 0.02f, 0.02f));
            var metal = a.M("Gun_Metal");
            var steel = a.M("Gun_Steel");

            var side = new Vector3(-1f, -0.22f, 0.12f);   // camera on the gun's right side, a little above
            Snap("Rifle", root => { BuildGun(a, root, true, out _); }, side);
            // the five guns for the HUD bar and the SİLAH SEÇ cards (keys 1-5)
            Snap("W0", root => { BuildGun(a, root, false, out _); }, side);
            Snap("W1", root => { BuildGun(a, root, true, out _); }, side);
            Snap("W2", root => { BuildSniper(a, root, out _); }, side);
            Snap("W3", root => { BuildShotgun(a, root, out _); }, side);
            Snap("W4", root => { BuildSMG(a, root, out _); }, side);
            Snap("Ammo", root =>
            {
                var t = root;
                EditorUtil.Box("MagA", t, new Vector3(-0.05f, 0f, 0f), new Vector3(0.05f, 0.2f, 0.09f), metal, false, Quaternion.Euler(0f, 0f, 12f));
                EditorUtil.Box("MagB", t, new Vector3(0.05f, 0f, 0.02f), new Vector3(0.05f, 0.2f, 0.09f), metal, false, Quaternion.Euler(0f, 0f, -8f));
                for (int i = 0; i < 5; i++)
                    Bullet(t, new Vector3(-0.14f + i * 0.07f, -0.11f, -0.1f), brass, steel, 0.6f);
            }, new Vector3(0.25f, -0.35f, 1f));
            Snap("Grenades", root =>
            {
                for (int k = 0; k < 2; k++)
                {
                    var g = EditorUtil.Empty("Grenade" + k, root, new Vector3(k * 0.12f - 0.06f, 0f, k * 0.04f)).transform;
                    g.localRotation = Quaternion.Euler(0f, 0f, k == 0 ? 10f : -14f);
                    EditorUtil.Prim(PrimitiveType.Sphere, "Body", g, Vector3.zero, new Vector3(0.1f, 0.13f, 0.1f), olive, false);
                    for (int i = 0; i < 3; i++)   // segment grooves
                        EditorUtil.Prim(PrimitiveType.Cylinder, "Ring" + i, g, new Vector3(0f, -0.035f + i * 0.035f, 0f),
                            new Vector3(0.104f, 0.004f, 0.104f), metal, false);
                    EditorUtil.Cylinder("Cap", g, new Vector3(0f, 0.06f, 0f), 0.022f, 0.03f, steel, false);
                    EditorUtil.Box("Spoon", g, new Vector3(0.03f, 0.04f, 0f), new Vector3(0.012f, 0.1f, 0.025f), steel, false, Quaternion.Euler(0f, 0f, -12f));
                    EditorUtil.Prim(PrimitiveType.Cylinder, "Pin", g, new Vector3(-0.03f, 0.08f, 0f), new Vector3(0.035f, 0.002f, 0.035f), brass, false,
                        Quaternion.Euler(0f, 0f, 90f));
                }
            }, new Vector3(0.3f, -0.35f, 1f));
            Snap("Armor", root =>
            {
                var t = root;
                EditorUtil.Box("Front", t, new Vector3(0f, 0f, 0f), new Vector3(0.42f, 0.5f, 0.12f), vest, false);
                EditorUtil.Box("Plate", t, new Vector3(0f, 0.04f, -0.065f), new Vector3(0.3f, 0.3f, 0.02f), steel, false);
                EditorUtil.Box("StrapL", t, new Vector3(-0.13f, 0.3f, 0f), new Vector3(0.09f, 0.14f, 0.1f), vest, false);
                EditorUtil.Box("StrapR", t, new Vector3(0.13f, 0.3f, 0f), new Vector3(0.09f, 0.14f, 0.1f), vest, false);
                for (int i = 0; i < 3; i++)
                    EditorUtil.Box("Pouch" + i, t, new Vector3(-0.13f + i * 0.13f, -0.17f, -0.075f), new Vector3(0.11f, 0.12f, 0.05f), olive, false);
                EditorUtil.Box("Badge", t, new Vector3(0f, 0.15f, -0.078f), new Vector3(0.12f, 0.035f, 0.005f), a.M("Gun_Accent"), false);
            }, new Vector3(0.35f, -0.2f, 1f));
            Snap("Medkit", root =>
            {
                var t = root;
                EditorUtil.Box("Case", t, Vector3.zero, new Vector3(0.36f, 0.26f, 0.12f), white, false);
                EditorUtil.Box("CrossV", t, new Vector3(0f, 0f, -0.062f), new Vector3(0.06f, 0.18f, 0.01f), red, false);
                EditorUtil.Box("CrossH", t, new Vector3(0f, 0f, -0.062f), new Vector3(0.18f, 0.06f, 0.01f), red, false);
                EditorUtil.Box("Handle", t, new Vector3(0f, 0.16f, 0f), new Vector3(0.14f, 0.03f, 0.03f), metal, false);
                EditorUtil.Box("Latch", t, new Vector3(0f, 0.1f, -0.062f), new Vector3(0.05f, 0.025f, 0.012f), steel, false);
            }, new Vector3(0.3f, -0.3f, 1f));
            Snap("GoldenRounds", root =>
            {
                for (int i = 0; i < 5; i++)
                    Bullet(root, new Vector3(-0.1f + i * 0.05f, 0f, (i % 2) * 0.03f), gold, gold, 1f);
            }, new Vector3(0.15f, -0.45f, 1f));
            Snap("Coin", root =>
            {
                var c = EditorUtil.Prim(PrimitiveType.Cylinder, "Coin", root, Vector3.zero, new Vector3(0.2f, 0.012f, 0.2f), gold, false,
                    Quaternion.Euler(80f, 0f, 0f));
                EditorUtil.Prim(PrimitiveType.Cylinder, "Rim", c.transform, new Vector3(0f, 1.1f, 0f), new Vector3(0.75f, 0.3f, 0.75f), brass, false);
            }, new Vector3(0f, -0.1f, 1f), 128, true);
        }

        private static void Bullet(Transform parent, Vector3 basePos, Material casing, Material tip, float scale)
        {
            float r = 0.012f * scale / 0.6f, h = 0.05f * scale / 0.6f;
            EditorUtil.Cylinder("Case", parent, basePos, r, h, casing, false);
            EditorUtil.Prim(PrimitiveType.Capsule, "Tip", parent, basePos + Vector3.up * (h + r * 0.4f),
                new Vector3(r * 1.9f, r * 1.8f, r * 1.9f), tip, false);
        }

        /// <summary>Builds the subject, frames it from <paramref name="viewDir"/> and saves a sprite.</summary>
        private static void Snap(string name, Action<Transform> build, Vector3 viewDir, int size = 256, bool clear = false)
        {
            var studio = new GameObject("ShopIconStudio");
            studio.transform.position = StudioPos;
            var subject = EditorUtil.Empty("Subject", studio.transform, Vector3.zero).transform;
            RenderTexture rt = null;
            (AmbientMode mode, Color light) ambient = default;
            bool restoreAmbient = false;
            try
            {
                build(subject);
                foreach (var tr in subject.GetComponentsInChildren<Transform>(true)) tr.gameObject.layer = IconLayer;
                foreach (var r in subject.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off;
                foreach (var l in subject.GetComponentsInChildren<Light>(true)) l.enabled = false;

                var renderers = subject.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0) return;
                var b = renderers[0].bounds;
                foreach (var r in renderers) b.Encapsulate(r.bounds);

                var camGo = new GameObject("IconCamera");
                camGo.transform.SetParent(studio.transform, false);
                var cam = camGo.AddComponent<Camera>();
                cam.enabled = false;
                cam.cullingMask = 1 << IconLayer;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = clear ? new Color(0f, 0f, 0f, 0f) : new Color(0.2f, 0.17f, 0.27f, 1f);
                cam.allowHDR = false;
                cam.fieldOfView = 24f;
                var data = cam.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = false;
                data.renderShadows = false;
                float radius = Mathf.Max(0.05f, b.extents.magnitude);
                Vector3 dir = viewDir.normalized;   // viewDir points from the camera towards the subject
                var look = Quaternion.LookRotation(dir, Vector3.up);
                // Tight framing: the distance at which every corner of the bounds just fits the view (+8% margin).
                float tan = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                float dist = 0.05f;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    Vector3 local = Quaternion.Inverse(look) * (corner - b.center);
                    dist = Mathf.Max(dist, Mathf.Abs(local.x) / tan - local.z, Mathf.Abs(local.y) / tan - local.z);
                }
                dist *= 1.08f;
                camGo.transform.position = b.center - dir * dist;
                camGo.transform.rotation = look;
                cam.nearClipPlane = Mathf.Max(0.01f, dist - radius * 2f);
                cam.farClipPlane = dist + radius * 2f;

                AddLight(studio.transform, Quaternion.LookRotation(Quaternion.Euler(0f, 35f, 0f) * dir + Vector3.down * 0.6f), new Color(1f, 0.93f, 0.85f), 3.4f);   // key
                AddLight(studio.transform, Quaternion.LookRotation(-dir + Vector3.down * 0.5f), new Color(0.55f, 0.75f, 1f), 2.6f);   // rim from behind
                AddLight(studio.transform, Quaternion.LookRotation(dir + Vector3.up * 0.3f), new Color(1f, 0.8f, 0.9f), 1.2f);      // soft fill from below the camera
                ambient = (RenderSettings.ambientMode, RenderSettings.ambientLight);
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.5f);
                restoreAmbient = true;

                rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                cam.targetTexture = rt;
                var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
                if (RenderPipeline.SupportsRenderRequest(cam, request)) RenderPipeline.SubmitRenderRequest(cam, request);
                else cam.Render();

                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, size, size), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                cam.targetTexture = null;

                string path = $"{ShopIconFolder}/Icon_{name}.png";
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                if (AssetImporter.GetAtPath(path) is TextureImporter ti)
                {
                    ti.textureType = TextureImporterType.Sprite;
                    ti.spriteImportMode = SpriteImportMode.Single;
                    ti.alphaIsTransparency = clear;
                    ti.mipmapEnabled = false;
                    ti.SaveAndReimport();
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[BTC Setup] Shop icon '{name}' could not be rendered: {e.Message}");
            }
            finally
            {
                if (restoreAmbient) { RenderSettings.ambientMode = ambient.mode; RenderSettings.ambientLight = ambient.light; }
                if (rt != null) { rt.Release(); Object.DestroyImmediate(rt); }
                Object.DestroyImmediate(studio);
            }
        }

        private static void AddLight(Transform parent, Quaternion rotation, Color color, float intensity)
        {
            var go = new GameObject("IconLight");
            go.transform.SetParent(parent, false);
            go.transform.rotation = rotation;
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            l.cullingMask = 1 << IconLayer;
        }
    }
}
