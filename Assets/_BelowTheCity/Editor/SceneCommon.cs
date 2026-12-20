using BelowTheCity.CameraSystem;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BelowTheCity.EditorTools
{
    /// <summary>Lighting, post-processing, cameras and the distant skyline shared by MainMenu and Istanbul.</summary>
    internal static class SceneCommon
    {
        public static readonly string[] NeonTexts =
        {
            "BALIK EKMEK", "ECZANE", "ÇAY • SİMİT", "BÜFE", "DÖNER", "LOKANTA", "KUAFÖR", "TERZİ",
            "OTEL", "MEYHANE", "KAHVE", "BAKKAL", "SAHAF", "PLAK", "BOĞAZ CAFE", "KUMPİR"
        };

        public static readonly (string mat, Color light)[] NeonStyles =
        {
            ("Neon_Pink", new Color(1f, 0.25f, 0.7f)),
            ("Neon_Cyan", new Color(0.2f, 0.9f, 1f)),
            ("Neon_Orange", new Color(1f, 0.5f, 0.1f)),
            ("Neon_Gold", new Color(1f, 0.8f, 0.3f))
        };

        private static int neonLightBudget;

        public static void ResetBudgets(int neonLights) => neonLightBudget = neonLights;

        // ---------------------------------------------------------------- lighting

        public static Light SunsetLighting(BTCAssets a, Transform parent)
        {
            RenderSettings.skybox = a.Skybox;

            var sunGo = EditorUtil.Empty("Sun", parent);
            sunGo.transform.rotation = Quaternion.Euler(16f, 115f, 0f); // late afternoon, from the west
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.82f, 0.64f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            sun.lightmapBakeType = LightmapBakeType.Mixed;
            RenderSettings.sun = sun;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.60f, 0.65f, 0.78f);
            RenderSettings.ambientEquatorColor = new Color(0.64f, 0.59f, 0.54f);
            RenderSettings.ambientGroundColor = new Color(0.26f, 0.25f, 0.25f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.66f, 0.66f, 0.70f);   // same tone as the horizon
            RenderSettings.fogDensity = 0.003f;   // PART 6: thinner haze so the bridge and the Asian shore read from Karaköy

            var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(BTCPaths.Rendering + "/LS_Istanbul.lighting");
            if (ls != null) Lightmapping.lightingSettings = ls;
            return sun;
        }

        public static Volume GlobalVolume(BTCAssets a, Transform parent)
        {
            var go = EditorUtil.Empty("GlobalVolume", parent);
            var v = go.AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = a.Volume;
            return v;
        }

        public static Camera MainCamera(Transform parent, Vector3 pos, Quaternion rot, bool withBrain)
        {
            var go = EditorUtil.Empty("Main Camera", parent, pos);
            go.transform.rotation = rot;
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.nearClipPlane = 0.15f;
            cam.farClipPlane = 1500f;
            cam.fieldOfView = 55f;
            go.AddComponent<AudioListener>();
            cam.cullingMask = ~(1 << EditorUtil.Layer("MinimapIcon")); // map icons only on the minimap

            var urp = cam.GetUniversalAdditionalCameraData();
            urp.renderPostProcessing = true;
            urp.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            if (withBrain)
            {
                var brain = go.AddComponent<CinemachineBrain>();
                EditorUtil.SetFloat(brain, "DefaultBlend.Time", 0.6f, warn: false);
            }
            return cam;
        }

        /// <summary>On-foot ThirdPersonFollow camera (with obstacle avoidance) + vehicle follow camera (with Deoccluder).</summary>
        public static CameraModeSwitcher GameplayCameras(Transform parent, Transform playerCameraTarget, GameObject player)
        {
            int ignore = (1 << EditorUtil.Layer("Player")) | (1 << EditorUtil.Layer("Water")) | (1 << 2 /*Ignore Raycast*/);
            int collide = ~ignore;

            // ---- On foot
            var footGo = EditorUtil.Empty("CM_OnFoot", parent);
            var foot = footGo.AddComponent<CinemachineCamera>();
            foot.Follow = playerCameraTarget;
            var lens = foot.Lens;
            lens.FieldOfView = 55f;
            lens.NearClipPlane = 0.15f;
            lens.FarClipPlane = 1500f;
            foot.Lens = lens;
            var tpf = footGo.AddComponent<CinemachineThirdPersonFollow>();
            EditorUtil.SetVector3(tpf, "ShoulderOffset", new Vector3(0.55f, 0.15f, 0f), false);
            EditorUtil.SetFloat(tpf, "VerticalArmLength", 0.35f, false);
            EditorUtil.SetFloat(tpf, "CameraDistance", 4.2f, false);
            EditorUtil.SetFloat(tpf, "CameraSide", 0.75f, false);
            bool obstacles = EditorUtil.SetBool(tpf, "AvoidObstacles.Enabled", true, false);
            EditorUtil.SetLayerMask(tpf, "AvoidObstacles.CollisionFilter", collide, false);
            EditorUtil.SetString(tpf, "AvoidObstacles.IgnoreTag", "Player", false);
            EditorUtil.SetFloat(tpf, "AvoidObstacles.CameraRadius", 0.25f, false);
            if (!obstacles)
                Debug.LogWarning("[BTC Setup] Could not enable ThirdPersonFollow obstacle avoidance automatically. " +
                                 "Select CM_OnFoot > Third Person Follow > Avoid Obstacles: Enabled, Collision Filter: everything except Player/Water, Ignore Tag: Player.");

            var zoom = footGo.AddComponent<CameraZoom>();
            EditorUtil.SetRef(zoom, "input", player.GetComponent<BelowTheCity.Input.PlayerInputReader>());
            EditorUtil.SetRef(zoom, "follow", tpf);

            // ---- Vehicle
            var vehGo = EditorUtil.Empty("CM_Vehicle", parent);
            var veh = vehGo.AddComponent<CinemachineCamera>();
            var vlens = veh.Lens;
            vlens.FieldOfView = 62f;
            vlens.NearClipPlane = 0.2f;
            vlens.FarClipPlane = 1500f;
            veh.Lens = vlens;
            var follow = vehGo.AddComponent<CinemachineFollow>();
            EditorUtil.SetVector3(follow, "FollowOffset", new Vector3(0f, 3.2f, -8.5f), false);
            EditorUtil.SetEnumByName(follow, "TrackerSettings.BindingMode", "LockToTargetNoRoll", false);
            EditorUtil.SetVector3(follow, "TrackerSettings.PositionDamping", new Vector3(0.1f, 0.2f, 0.25f), false);
            EditorUtil.SetVector3(follow, "TrackerSettings.RotationDamping", Vector3.zero, false);   // the pivot already smooths the turn
            var composer = vehGo.AddComponent<CinemachineRotationComposer>();
            composer.Composition.ScreenPosition = new Vector2(0f, 0.2f);   // car below the centre: the crosshair looks past it
            composer.Damping = new Vector2(0.1f, 0.1f);
            var look = vehGo.AddComponent<VehicleCameraLook>();
            EditorUtil.SetRef(look, "input", player.GetComponent<BelowTheCity.Input.PlayerInputReader>());
            EditorUtil.SetRef(look, "pivot", EditorUtil.Empty("VehicleCameraPivot", parent).transform);
            var deocc = vehGo.AddComponent<CinemachineDeoccluder>();
            EditorUtil.SetLayerMask(deocc, "CollideAgainst", collide & ~(1 << EditorUtil.Layer("Vehicle")), false);
            EditorUtil.SetString(deocc, "IgnoreTag", "Player", false);
            vehGo.SetActive(false);

            var switcher = EditorUtil.Empty("CameraModeSwitcher", parent).AddComponent<CameraModeSwitcher>();
            EditorUtil.SetRef(switcher, "onFootCamera", foot);
            EditorUtil.SetRef(switcher, "vehicleCamera", veh);
            return switcher;
        }

        // ---------------------------------------------------------------- props

        public static void WindowBands(BTCAssets a, Transform parent, Vector3 baseCenter, Vector3 size,
            System.Random rng, float density)
        {
            for (float y = 3.2f; y < size.y - 1.2f; y += 3.2f)
            {
                if (rng.NextDouble() > density) continue;
                double pick = rng.NextDouble();
                var mat = pick < 0.6 ? a.M("Window_Warm") : pick < 0.85 ? a.M("Window_Cool") : a.M("Window_Pink");
                EditorUtil.Box("Windows", parent, baseCenter + Vector3.up * y,
                    new Vector3(size.x + 0.06f, 0.55f, size.z + 0.06f), mat, false);
            }
        }

        /// <summary>Neon sign. <paramref name="facing"/> = direction the readable side faces.</summary>
        public static GameObject NeonSign(BTCAssets a, Transform parent, Vector3 pos, Vector3 facing, string text,
            int style, float width = 4f, float height = 1.1f)
        {
            var (matName, lightColor) = NeonStyles[style % NeonStyles.Length];
            var root = EditorUtil.Empty("Neon_" + text, parent, pos);
            root.transform.rotation = Quaternion.LookRotation(facing, Vector3.up);

            EditorUtil.Box("Backing", root.transform, Vector3.zero, new Vector3(width, height, 0.12f), a.M("Metal_Dark"), false);
            var neon = a.M(matName);
            EditorUtil.Box("Tube_Top", root.transform, new Vector3(0f, height * 0.5f, 0.08f), new Vector3(width, 0.06f, 0.06f), neon, false);
            EditorUtil.Box("Tube_Bottom", root.transform, new Vector3(0f, -height * 0.5f, 0.08f), new Vector3(width, 0.06f, 0.06f), neon, false);

            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(root.transform, false);
            textGo.transform.localPosition = new Vector3(0f, 0f, 0.08f);
            textGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // TMP 3D is read from its -Z side
            var tmp = textGo.AddComponent<TextMeshPro>();
            tmp.font = TMP_Settings.defaultFontAsset;
            tmp.text = text;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 1f;
            tmp.fontSizeMax = 14f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.Lerp(lightColor, Color.white, 0.55f);
            tmp.rectTransform.sizeDelta = new Vector2(width - 0.3f, height - 0.15f);

            if (neonLightBudget > 0)
            {
                neonLightBudget--;
                var lightGo = EditorUtil.Empty("NeonLight", root.transform, new Vector3(0f, 0f, 1.2f));
                var l = lightGo.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = lightColor;
                l.range = 7f;
                l.intensity = 2.5f;
                l.shadows = LightShadows.None;
                l.lightmapBakeType = LightmapBakeType.Mixed;
            }
            return root;
        }

        public static GameObject Palm(BTCAssets a, Transform parent, Vector3 pos, System.Random rng)
        {
            // PLACEHOLDER palm - replace with a CC0 palm model (Docs/ASSET_CREDITS.md).
            var root = EditorUtil.Empty("Palm_Placeholder", parent, pos);
            float h = 5.5f + (float)rng.NextDouble() * 2f;
            EditorUtil.Cylinder("Trunk", root.transform, Vector3.zero, 0.18f, h, a.M("Palm_Trunk"));
            for (int i = 0; i < 6; i++)
            {
                var leaf = EditorUtil.Box("Leaf", root.transform, new Vector3(0f, h, 0f), new Vector3(0.5f, 0.06f, 3.2f), a.M("Palm_Leaf"), false);
                leaf.transform.localRotation = Quaternion.Euler(18f + (float)rng.NextDouble() * 10f, i * 60f + (float)rng.NextDouble() * 15f, 0f);
                leaf.transform.localPosition += leaf.transform.localRotation * new Vector3(0f, 0f, 1.4f);
            }
            return root;
        }

        public static GameObject StreetLamp(BTCAssets a, Transform parent, Vector3 pos, Vector3 armDir)
        {
            var root = EditorUtil.Empty("StreetLamp", parent, pos);
            root.transform.rotation = Quaternion.LookRotation(armDir, Vector3.up);
            EditorUtil.Cylinder("Pole", root.transform, Vector3.zero, 0.08f, 5.2f, a.M("Metal_Dark"));
            EditorUtil.Box("Arm", root.transform, new Vector3(0f, 5.1f, 0.6f), new Vector3(0.08f, 0.08f, 1.2f), a.M("Metal_Dark"), false);
            EditorUtil.Box("Head", root.transform, new Vector3(0f, 5.0f, 1.15f), new Vector3(0.35f, 0.12f, 0.55f), a.M("Lamp_Head"), false);
            var lightGo = EditorUtil.Empty("Light", root.transform, new Vector3(0f, 4.6f, 1.15f));
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(1f, 0.74f, 0.45f);
            l.range = 13f;
            l.intensity = 3.2f;
            l.shadows = LightShadows.None;
            l.lightmapBakeType = LightmapBakeType.Mixed;
            return root;
        }

        public static GameObject GalataTower(BTCAssets a, Transform parent, Vector3 basePos)
        {
            // Original stylised tower inspired by the silhouette (not a replica). See STUDENT_GUIDE §5 for the Blender version.
            var root = EditorUtil.Empty("GalataTower_Greybox", parent, basePos);
            EditorUtil.Cylinder("Base", root.transform, Vector3.zero, 4.5f, 22f, a.M("Galata_Stone"));
            EditorUtil.Cylinder("Balcony", root.transform, new Vector3(0f, 22f, 0f), 5.3f, 0.6f, a.M("Galata_Stone"));
            EditorUtil.Cylinder("Upper", root.transform, new Vector3(0f, 22.6f, 0f), 4.6f, 4f, a.M("Galata_Stone"));
            EditorUtil.Cylinder("WindowRing", root.transform, new Vector3(0f, 23.8f, 0f), 4.65f, 1.2f, a.M("Window_Warm"), false);
            for (float y = 5f; y < 21f; y += 4f)
                EditorUtil.Cylinder("SlitRing", root.transform, new Vector3(0f, y, 0f), 4.52f, 0.35f, a.M("Window_Warm"), false);

            var roof = new GameObject("Roof", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            roof.transform.SetParent(root.transform, false);
            roof.transform.localPosition = new Vector3(0f, 26.6f, 0f);
            roof.transform.localScale = new Vector3(10f, 9f, 10f);
            roof.GetComponent<MeshFilter>().sharedMesh = a.Cone;
            roof.GetComponent<MeshRenderer>().sharedMaterial = a.M("Galata_Roof");
            roof.GetComponent<MeshCollider>().sharedMesh = a.Cone;

            var up = EditorUtil.Empty("Uplight", root.transform, new Vector3(0f, 0.5f, -7f));
            up.transform.rotation = Quaternion.Euler(-70f, 0f, 0f);
            var l = up.AddComponent<Light>();
            l.type = LightType.Spot;
            l.spotAngle = 50f;
            l.range = 40f;
            l.intensity = 9f;
            l.color = new Color(1f, 0.35f, 0.75f); // magenta wash (reference: Galata at dusk)
            l.lightmapBakeType = LightmapBakeType.Mixed;

            var up2 = EditorUtil.Empty("Uplight_Gold", root.transform, new Vector3(0f, 0.5f, 7f));
            up2.transform.rotation = Quaternion.Euler(-70f, 180f, 0f);
            var l2 = up2.AddComponent<Light>();
            l2.type = LightType.Spot;
            l2.spotAngle = 50f;
            l2.range = 40f;
            l2.intensity = 6f;
            l2.color = new Color(1f, 0.72f, 0.4f);
            l2.lightmapBakeType = LightmapBakeType.Mixed;

            var top = EditorUtil.Empty("BeaconLight", root.transform, new Vector3(0f, 24.4f, 0f)).AddComponent<Light>();
            top.type = LightType.Point;
            top.range = 18f;
            top.intensity = 3f;
            top.color = new Color(1f, 0.72f, 0.4f);
            top.lightmapBakeType = LightmapBakeType.Mixed;
            return root;
        }

        // ---------------------------------------------------------------- distant city (no colliders)

        /// <param name="distantBridge">Menu: unreachable bridge in the east. BTC_Istanbul (PART 6) passes false: it has a
        /// drivable bridge, the strait is wider (far shore at z ≈ 660+) and keepClearX0..X1 is left free for the Asian district.</param>
        public static void Backdrop(BTCAssets a, Transform parent, int seed, bool includeSea = true, bool distantBridge = true,
            float keepClearX0 = 0f, float keepClearX1 = 0f)
        {
            float shoreZ = distantBridge ? 240f : 665f;
            var rng = new System.Random(seed);
            var root = EditorUtil.Empty("Backdrop_Distant", parent).transform;

            if (includeSea)
            {
                float seaEnd = shoreZ + 340f;
                var sea = EditorUtil.Box("Sea_Bosphorus", root, new Vector3(0f, -1.6f, (20f + seaEnd) * 0.5f), new Vector3(1600f, 0.2f, seaEnd - 20f), a.M("Water"));
                sea.layer = EditorUtil.Layer("Water");
            }

            // Far shore across the water
            for (int i = 0; i < 95; i++)
            {
                float x = -480f + i * 10f + (float)rng.NextDouble() * 6f;
                float z = shoreZ + (float)rng.NextDouble() * 80f;
                if (!distantBridge && x > keepClearX0 - 15f && x < keepClearX1 + 15f) continue;
                var size = new Vector3(8f + (float)rng.NextDouble() * 12f, 6f + (float)rng.NextDouble() * 26f, 8f + (float)rng.NextDouble() * 12f);
                var c = new Vector3(x, -1.5f + size.y * 0.5f, z);
                EditorUtil.Box("FarShore", root, c, size, a.M("Backdrop_Silhouette"), false);
                WindowBands(a, root, new Vector3(x, -1.5f, z), size, rng, 0.25f);
            }
            for (int i = 0; i < 7; i++)
                EditorUtil.Prim(PrimitiveType.Sphere, "Hill", root, new Vector3(-420f + i * 140f, -25f, shoreZ + 140f + (float)rng.NextDouble() * 40f),
                    new Vector3(220f, 90f, 110f), a.M("Hill_Dark"), false);

            // Skyline ring behind the playable area (south / west / east)
            int placed = 0;
            for (int tries = 0; tries < 600 && placed < 120; tries++)
            {
                float x = -340f + (float)rng.NextDouble() * 680f;
                float z = -340f + (float)rng.NextDouble() * 380f;
                if (Mathf.Abs(x) < 125f && z > -125f) continue;
                placed++;
                var size = new Vector3(12f + (float)rng.NextDouble() * 20f, 15f + (float)rng.NextDouble() * 60f, 12f + (float)rng.NextDouble() * 20f);
                var mat = rng.NextDouble() < 0.25 ? a.M("Glass_Tower") : a.M("Backdrop_Silhouette");
                EditorUtil.Box("Skyline", root, new Vector3(x, size.y * 0.5f, z), size, mat, false);
                WindowBands(a, root, new Vector3(x, 0f, z), size, rng, 0.35f);
            }

            if (!distantBridge) return;
            // Generic suspension bridge far to the east (original design, not a replica)
            var bridge = EditorUtil.Empty("DistantBridge", root, new Vector3(330f, 0f, 0f)).transform;
            const float deckY = 38f, towerH = 78f, zA = 105f, zB = 225f, zStart = 40f, zEnd = 300f;
            foreach (float tz in new[] { zA, zB })
            {
                foreach (float lx in new[] { -12f, 12f })
                    EditorUtil.Box("TowerLeg", bridge, new Vector3(lx, towerH * 0.5f - 2f, tz), new Vector3(3f, towerH, 3f), a.M("Bridge_Red"), false);
                EditorUtil.Box("TowerBeam", bridge, new Vector3(0f, towerH - 6f, tz), new Vector3(27f, 3f, 3f), a.M("Bridge_Red"), false);
                EditorUtil.Box("TowerBeamLow", bridge, new Vector3(0f, deckY - 3f, tz), new Vector3(27f, 2f, 3f), a.M("Bridge_Red"), false);
            }
            EditorUtil.Box("Deck", bridge, new Vector3(0f, deckY, (zStart + zEnd) * 0.5f), new Vector3(22f, 2f, zEnd - zStart), a.M("Backdrop_Silhouette"), false);
            foreach (float lx in new[] { -11.5f, 11.5f })
            {
                EditorUtil.Box("DeckLights", bridge, new Vector3(lx, deckY - 0.6f, (zStart + zEnd) * 0.5f), new Vector3(0.4f, 0.4f, zEnd - zStart), a.M("Bridge_Lights"), false);
                Vector3 Cable(float z)
                {
                    float y;
                    if (z < zA) y = Mathf.Lerp(deckY + 1f, towerH - 4f, (z - zStart) / (zA - zStart));
                    else if (z > zB) y = Mathf.Lerp(towerH - 4f, deckY + 1f, (z - zB) / (zEnd - zB));
                    else { float t = (z - zA) / (zB - zA); y = deckY + 3f + (towerH - 7f - deckY) * (4f * (t - 0.5f) * (t - 0.5f)); }
                    return new Vector3(lx, y, z);
                }
                for (float z = zStart; z < zEnd; z += 10f)
                {
                    Vector3 p0 = Cable(z), p1 = Cable(Mathf.Min(z + 10f, zEnd));
                    var seg = EditorUtil.Box("Cable", bridge, (p0 + p1) * 0.5f, new Vector3(0.5f, 0.5f, (p1 - p0).magnitude + 0.2f), a.M("Bridge_Lights"), false);
                    seg.transform.localRotation = Quaternion.LookRotation(p1 - p0, Vector3.up);
                }
            }
        }
    }
}
