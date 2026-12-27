using System.Collections.Generic;
using System.Linq;
using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Events;
using BelowTheCity.Input;
using BelowTheCity.Player;
using BelowTheCity.Save;
using BelowTheCity.Vehicles;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BelowTheCity.EditorTools
{
    /// <summary>Everything the scenes need, created (or refreshed) idempotently.</summary>
    internal sealed class BTCAssets
    {
        public InputActionAsset Input;
        public PlayerMotorSettings Motor;
        public VehicleSettings VanSettings, TaxiSettings;
        // Loaded by path when used: a new scene can unload an asset that only this C# object holds (the speedometer lost it).
        public FloatEventChannelSO SpeedChannel
        {
            get => AssetDatabase.LoadAssetAtPath<FloatEventChannelSO>(BTCPaths.Events + "/EVT_VehicleSpeedKmh.asset");
            set { }
        }
        public BoolEventChannelSO DrivingChannel
        {
            get => AssetDatabase.LoadAssetAtPath<BoolEventChannelSO>(BTCPaths.Events + "/EVT_PlayerDriving.asset");
            set { }
        }
        public VoidEventChannelSO PlayerDiedChannel, VictoryChannel;
        public VolumeProfile Volume;
        public Material Skybox;
        public Mesh Cone;
        public AnimatorController PlayerAnimator;
        public GameObject Bootstrap, Player, Van, Taxi;
        public GameObject Executive;                    // PART 6: free-roam luxury sedan
        public VehicleSettings ExecutiveSettings;
        public TextAsset Credits;

        // PART 2
        public BelowTheCity.AI.CivilianProfile CivilianProfile;
        // Loaded when used: opening a new scene unloads assets that only this C# object points at.
        public BelowTheCity.AI.CivilianProfile ShopkeeperProfile =>
            AssetDatabase.LoadAssetAtPath<BelowTheCity.AI.CivilianProfile>(BTCAssetFactory.ShopkeeperProfilePath);
        public BelowTheCity.AI.SentinelProfile SentinelProfile;
        public BelowTheCity.Missions.MissionDatabase Missions;
        public RenderTexture MinimapTexture;
        public Mesh Arrow;
        public VolumeProfile MetroVolume;
        public GameObject Civilian, Sentinel, ThrowableCan;

        // PART 3
        public BelowTheCity.AI.MenderProfile MenderProfile;
        public VolumeProfile DistrictVolume;
        public GameObject Mender, EnergyCellPrefab;

        // PART 4
        public BelowTheCity.Audio.AudioLibrary AudioLib;

        // PART 5
        public GameObject CourierModel;
        public AnimatorController CourierController;
        public GameObject TeacherModel;                 // PART 6
        public AnimatorController TeacherController;
        public BelowTheCity.Missions.ChapterDatabase Chapters;

        // PART 8
        public BelowTheCity.Combat.WeaponDefinition PlayerPistol, GuardPistol, Rifle;
        public AnimatorController FemaleController;
        public GameObject[] CivilianVariants = new GameObject[0];
        public readonly Dictionary<string, GameObject> PeopleModels = new Dictionary<string, GameObject>();
        public GameObject EnemyGuardMale, EnemyGuardFemale, EnemySoldier;
        public GameObject AmmoPickup, HealthPickup, PackagePickup;
        public GameObject[] ParkedCars = new GameObject[0];
        public GameObject Barrel, Pursuer;              // PART 9
        public BelowTheCity.Combat.WeaponDefinition PlayerRifle;   // PART 10
        /// <summary>Key 3: one-shot sniper. Loaded by path (a new scene can unload an asset only this object holds).</summary>
        public BelowTheCity.Combat.WeaponDefinition PlayerSniper
        {
            get => AssetDatabase.LoadAssetAtPath<BelowTheCity.Combat.WeaponDefinition>(BTCPaths.ScriptableObjects + "/Combat/WPN_PlayerSniper.asset");
            set { }
        }
        /// <summary>Key 4: shotgun (8 pellets). Loaded by path like the sniper.</summary>
        public BelowTheCity.Combat.WeaponDefinition PlayerShotgun =>
            AssetDatabase.LoadAssetAtPath<BelowTheCity.Combat.WeaponDefinition>(BTCPaths.ScriptableObjects + "/Combat/WPN_PlayerShotgun.asset");
        /// <summary>Key 5: SMG (very fast, weak).</summary>
        public BelowTheCity.Combat.WeaponDefinition PlayerSMG =>
            AssetDatabase.LoadAssetAtPath<BelowTheCity.Combat.WeaponDefinition>(BTCPaths.ScriptableObjects + "/Combat/WPN_PlayerSMG.asset");
        public GameObject Grenade, Crate, GoldenCrate, Drone;
        public readonly Dictionary<string, Material> Mat = new Dictionary<string, Material>();

        public Material M(string name) => Mat.TryGetValue(name, out var m) ? m : null;
    }

    internal static partial class BTCAssetFactory
    {
        public static BTCAssets CreateAll()
        {
            foreach (var f in BTCPaths.AllFolders) EditorUtil.EnsureFolder(f);
            BoxMeshLibrary.Reset();
            foreach (var l in new[] { "Player", "Vehicle", "Interactable", "NPC", "Water", "Ground", "MinimapIcon", "MapHidden" }) EditorUtil.EnsureLayer(l);
            EditorUtil.EnsureTag("Vehicle");

            var a = new BTCAssets
            {
                Input = AssetDatabase.LoadAssetAtPath<InputActionAsset>(BTCPaths.InputActions),
                Credits = AssetDatabase.LoadAssetAtPath<TextAsset>(BTCPaths.Credits)
            };
            if (a.Input == null) Debug.LogError($"[BTC Setup] Missing {BTCPaths.InputActions}. Is the Input System package installed?");

            CreateData(a);
            CreateMaterials(a);
            a.Volume = CreateVolumeProfile();
            a.Skybox = CreateSkybox(a);
            a.Cone = CreateConeMesh();
            a.PlayerAnimator = CreatePlayerAnimator();
            CreateLightingSettings();
            CreatePart2Data(a);      // profiles, missions, icons, minimap texture (BTCAssetFactory.Part2.cs)
            CreatePart3Data(a);      // Mender, District Zero materials, missions 4-5 (BTCAssetFactory.Part3.cs)
            CreatePart4Data(a);      // surface textures, audio library, render quality (BTCAssetFactory.Part4.cs)
            CreateCityPart6(a);      // PART 6: realistic facades + bridge/mosque materials (BTCAssetFactory.Part6City.cs)
            a.CourierModel = ImportCourier(a);   // PART 5: realistic courier (BTCAssetFactory.Part5.cs)
            a.TeacherModel = ImportTeacher(a);   // PART 6: teacher avatar from photos, if provided (BTCAssetFactory.Part6Teacher.cs)
            a.Chapters = ChapterBuilder.CreateChapters(a);   // PART 5: chapter menu data
            ChapterBuilder.ApplyMissionTimers(a);

            a.Bootstrap = CreateBootstrapPrefab(a);
            CreateWeapons(a);                    // PART 8: before the player (pistol)
            a.Player = CreatePlayerPrefab(a);
            CreateLuxVehicleAssets(a);   // PART 6: luxury models + paints (BTCAssetFactory.Part6.cs)
            bool lux = HasLuxCars;
            a.Van = CreateCarPrefab(a, "Vehicle_DeliveryVan", a.VanSettings, lux ? a.M("CarPaint_Pearl") : a.M("Vehicle_White"),
                a.M("Vehicle_Orange"), true, "delivery_van", a.M("Car_Underglow_Pink"));
            a.Taxi = CreateCarPrefab(a, "Vehicle_Taxi", a.TaxiSettings, lux ? a.M("CarPaint_Taxi") : a.M("Vehicle_Taxi"),
                lux ? a.M("Car_Trim") : a.M("Metal_Dark"), false, "taxi", a.M("Car_Underglow_Gold"));
            a.Executive = CreateCarPrefab(a, "Vehicle_Executive", a.ExecutiveSettings, lux ? a.M("CarPaint_Black") : a.M("Vehicle_Blue"),
                a.M("Neon_Cyan"), false, "executive", a.M("Car_Underglow"));
            CreatePart2Prefabs(a);
            CreatePart3Prefabs(a);
            CreatePart8Prefabs(a);               // PART 8: people, enemies, pickups, drivable parked cars
            CreatePart9Prefabs(a);               // PART 9: explosive barrels, pursuit SUV
            CreateShopIcons(a);                  // weapon shop pictures, photographed from 3D models (Part11Shop)

            AssetDatabase.SaveAssets();
            return a;
        }

        // ---------------------------------------------------------------- data

        private static void CreateData(BTCAssets a)
        {
            a.Motor = EditorUtil.GetOrCreateSO<PlayerMotorSettings>(BTCPaths.ScriptableObjects + "/SO_PlayerMotor.asset");
            if (Mathf.Approximately(a.Motor.walkSpeed, 2.2f) && Mathf.Approximately(a.Motor.runSpeed, 5.5f))
            {
                // the first version's values: walking looked like a jog, so running was hard to notice
                a.Motor.walkSpeed = 1.9f;
                a.Motor.runSpeed = 6.2f;
                a.Motor.groundAcceleration = 20f;
                EditorUtility.SetDirty(a.Motor);
            }
            a.VanSettings = EditorUtil.GetOrCreateSO<VehicleSettings>(BTCPaths.ScriptableObjects + "/SO_Vehicle_Van.asset");

            bool newExec = AssetDatabase.LoadAssetAtPath<VehicleSettings>(BTCPaths.ScriptableObjects + "/SO_Vehicle_Executive.asset") == null;
            a.ExecutiveSettings = EditorUtil.GetOrCreateSO<VehicleSettings>(BTCPaths.ScriptableObjects + "/SO_Vehicle_Executive.asset");
            if (newExec)
            {
                a.ExecutiveSettings.motorTorque = 1500f;
                a.ExecutiveSettings.maxForwardSpeedKmh = 165f;
                a.ExecutiveSettings.maxSteerAngle = 32f;
                EditorUtility.SetDirty(a.ExecutiveSettings);
            }

            bool newTaxi = AssetDatabase.LoadAssetAtPath<VehicleSettings>(BTCPaths.ScriptableObjects + "/SO_Vehicle_Taxi.asset") == null;
            a.TaxiSettings = EditorUtil.GetOrCreateSO<VehicleSettings>(BTCPaths.ScriptableObjects + "/SO_Vehicle_Taxi.asset");
            if (newTaxi)
            {
                a.TaxiSettings.motorTorque = 1000f;
                a.TaxiSettings.maxForwardSpeedKmh = 130f;
                a.TaxiSettings.maxSteerAngle = 34f;
                EditorUtility.SetDirty(a.TaxiSettings);
            }

            a.SpeedChannel = EditorUtil.GetOrCreateSO<FloatEventChannelSO>(BTCPaths.Events + "/EVT_VehicleSpeedKmh.asset");
            a.DrivingChannel = EditorUtil.GetOrCreateSO<BoolEventChannelSO>(BTCPaths.Events + "/EVT_PlayerDriving.asset");
            a.PlayerDiedChannel = EditorUtil.GetOrCreateSO<VoidEventChannelSO>(BTCPaths.Events + "/EVT_PlayerDied.asset");
            a.VictoryChannel = EditorUtil.GetOrCreateSO<VoidEventChannelSO>(BTCPaths.Events + "/EVT_Victory.asset");
        }

        // ---------------------------------------------------------------- materials (PLACEHOLDER PBR)

        private static void CreateMaterials(BTCAssets a)
        {
            void L(string n, float r, float g, float b, float smooth = 0.3f, float metal = 0f) =>
                a.Mat[n] = Lit(n, new Color(r, g, b), smooth, metal, null);
            void E(string n, float r, float g, float b, float er, float eg, float eb) =>
                a.Mat[n] = Lit(n, new Color(r, g, b), 0.5f, 0f, new Color(er, eg, eb));

            L("Asphalt_Wet", 0.15f, 0.15f, 0.16f, 0.45f);
            L("Road_Marking", 0.85f, 0.82f, 0.72f, 0.5f);
            L("Sidewalk", 0.36f, 0.34f, 0.35f, 0.35f);
            L("Cobblestone", 0.33f, 0.28f, 0.27f, 0.45f);
            L("Quay_Stone", 0.46f, 0.41f, 0.37f, 0.3f);
            L("Water", 0.05f, 0.07f, 0.26f, 0.97f, 0.2f);
            L("Facade_Stone", 0.62f, 0.52f, 0.42f, 0.25f);
            L("Facade_Pink", 0.72f, 0.50f, 0.52f, 0.25f);
            L("Facade_Cream", 0.78f, 0.70f, 0.58f, 0.25f);
            L("Facade_Teal", 0.30f, 0.46f, 0.48f, 0.3f);
            L("Facade_Brick", 0.48f, 0.27f, 0.22f, 0.2f);
            L("Glass_Tower", 0.11f, 0.15f, 0.23f, 0.93f, 0.7f);
            L("Backdrop_Silhouette", 0.10f, 0.08f, 0.13f, 0.2f);
            L("Hill_Dark", 0.08f, 0.09f, 0.12f, 0.1f);
            L("Roof_Dark", 0.17f, 0.15f, 0.17f, 0.3f);
            L("Galata_Stone", 0.60f, 0.53f, 0.45f, 0.2f);
            L("Galata_Roof", 0.20f, 0.24f, 0.32f, 0.5f, 0.3f);
            L("Concrete", 0.42f, 0.42f, 0.44f, 0.25f);
            L("Metal_Dark", 0.14f, 0.14f, 0.16f, 0.6f, 0.8f);
            L("Palm_Trunk", 0.36f, 0.26f, 0.18f, 0.2f);
            L("Palm_Leaf", 0.12f, 0.30f, 0.16f, 0.35f);
            L("Vehicle_White", 0.90f, 0.90f, 0.92f, 0.8f, 0.3f);
            L("Vehicle_Orange", 0.95f, 0.42f, 0.08f, 0.75f, 0.3f);
            L("Vehicle_Taxi", 0.95f, 0.74f, 0.08f, 0.8f, 0.3f);
            L("Vehicle_Red", 0.60f, 0.06f, 0.08f, 0.8f, 0.4f);
            L("Vehicle_Blue", 0.10f, 0.20f, 0.50f, 0.8f, 0.4f);
            L("Glass_Dark", 0.04f, 0.05f, 0.07f, 0.95f, 0.5f);
            L("Tire", 0.05f, 0.05f, 0.05f, 0.25f);
            L("Tram_Red", 0.70f, 0.08f, 0.08f, 0.6f, 0.2f);
            L("Ferry_White", 0.88f, 0.88f, 0.86f, 0.5f);
            L("Ferry_Hull", 0.13f, 0.16f, 0.28f, 0.5f, 0.2f);
            L("Awning_Red", 0.65f, 0.12f, 0.12f, 0.3f);
            L("Awning_Green", 0.12f, 0.40f, 0.25f, 0.3f);
            L("Player_Placeholder", 0.20f, 0.55f, 0.85f, 0.4f);

            E("Window_Warm", 0.08f, 0.06f, 0.04f, 3.2f, 2.0f, 0.9f);
            E("Window_Cool", 0.05f, 0.06f, 0.08f, 0.6f, 1.5f, 2.6f);
            E("Neon_Pink", 0.2f, 0.02f, 0.1f, 6f, 0.6f, 3.4f);
            E("Neon_Cyan", 0.02f, 0.15f, 0.2f, 0.4f, 3.8f, 4.8f);
            E("Neon_Orange", 0.2f, 0.08f, 0.0f, 6f, 2.0f, 0.3f);
            E("Neon_Gold", 0.2f, 0.15f, 0.0f, 5f, 3.6f, 0.8f);
            E("Lamp_Head", 0.2f, 0.15f, 0.1f, 5f, 3.2f, 1.6f);
            E("Headlight", 0.3f, 0.3f, 0.3f, 6f, 6f, 5f);
            E("Taillight", 0.3f, 0.0f, 0.0f, 5f, 0.2f, 0.2f);
            E("Bridge_Lights", 0.1f, 0.0f, 0.2f, 2.5f, 0.6f, 5f);
            E("Bridge_Red", 0.4f, 0.02f, 0.05f, 3.5f, 0.25f, 0.45f);
            E("Window_Pink", 0.08f, 0.02f, 0.06f, 3.5f, 0.6f, 2.6f);
        }

        private static Material Lit(string name, Color baseColor, float smoothness, float metallic, Color? emission)
        {
            string path = $"{BTCPaths.Materials}/M_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                {
                    Debug.LogError("[BTC Setup] URP Lit shader not found. Is URP the active render pipeline?");
                    shader = Shader.Find("Standard");
                }
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", baseColor);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            if (emission.HasValue)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission.Value);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            }
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        // ---------------------------------------------------------------- rendering

        private static VolumeProfile CreateVolumeProfile()
        {
            string path = BTCPaths.Rendering + "/VP_IstanbulSunset.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            T Get<T>() where T : VolumeComponent
            {
                if (profile.TryGet(out T c)) return c;
                c = profile.Add<T>(true);
                c.name = typeof(T).Name;
                AssetDatabase.AddObjectToAsset(c, profile);
                return c;
            }

            var bloom = Get<Bloom>();
            bloom.intensity.Override(0.45f);
            bloom.threshold.Override(1.0f);
            bloom.scatter.Override(0.72f);
            bloom.tint.Override(new Color(1f, 0.96f, 0.92f));

            Get<Tonemapping>().mode.Override(TonemappingMode.ACES);

            var color = Get<ColorAdjustments>();
            color.postExposure.Override(0.45f);
            color.contrast.Override(12f);
            color.saturation.Override(4f);
            color.colorFilter.Override(new Color(1f, 0.98f, 0.96f));

            var wb = Get<WhiteBalance>();
            wb.temperature.Override(6f);
            wb.tint.Override(0f);

            var smh = Get<ShadowsMidtonesHighlights>();
            smh.shadows.Override(new Vector4(0.98f, 0.99f, 1.04f, 0f)); // slightly cool shadows
            smh.highlights.Override(new Vector4(1.03f, 1f, 0.96f, 0f)); // warm highlights

            var vignette = Get<Vignette>();
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.45f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static Material CreateSkybox(BTCAssets a)
        {
            string path = $"{BTCPaths.Materials}/M_Sky_IstanbulSunset.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Skybox/Procedural"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetFloat("_SunSize", 0.045f);
            m.SetFloat("_SunSizeConvergence", 3f);
            m.SetFloat("_AtmosphereThickness", 1.0f);   // thicker air + a pink tint turned the whole sky green
            m.SetColor("_SkyTint", new Color(0.6f, 0.5f, 0.5f));
            m.SetColor("_GroundColor", new Color(0.66f, 0.62f, 0.66f));   // PART 19: haze under the horizon instead of a black band
            m.SetFloat("_Exposure", 1.3f);
            EditorUtility.SetDirty(m);
            a.Mat["Sky"] = m;
            return m;
        }

        private static void CreateLightingSettings()
        {
            string path = BTCPaths.Rendering + "/LS_Istanbul.lighting";
            if (AssetDatabase.LoadAssetAtPath<LightingSettings>(path) != null) return;
            var ls = new LightingSettings
            {
                name = "LS_Istanbul",
                bakedGI = true,
                realtimeGI = false,
                lightmapper = LightingSettings.Lightmapper.ProgressiveGPU,
                lightmapResolution = 6f,
                lightmapMaxSize = 1024,
                mixedBakeMode = MixedLightingMode.Shadowmask
            };
            AssetDatabase.CreateAsset(ls, path);
        }

        // ---------------------------------------------------------------- meshes

        /// <summary>Flat-shaded cone (radius 0.5, height 1, base at y=0) for Galata's roof.</summary>
        private static Mesh CreateConeMesh()
        {
            string path = BTCPaths.Models + "/Mesh_Cone.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            const int segments = 24;
            var verts = new List<Vector3>();
            var tris = new List<int>();
            var apex = Vector3.up;

            void Tri(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 outward)
            {
                // Unity front faces: normal = Cross(b-a, c-a) must point outward.
                if (Vector3.Dot(Vector3.Cross(p1 - p0, p2 - p0), outward) < 0f) (p1, p2) = (p2, p1);
                int i = verts.Count;
                verts.Add(p0); verts.Add(p1); verts.Add(p2);
                tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
            }

            for (int s = 0; s < segments; s++)
            {
                float a0 = s * Mathf.PI * 2f / segments, a1 = (s + 1) * Mathf.PI * 2f / segments;
                var r0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * 0.5f;
                var r1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * 0.5f;
                Tri(r0, apex, r1, (r0 + r1).normalized + Vector3.up * 0.5f);
                Tri(r0, Vector3.zero, r1, Vector3.down);
            }

            var mesh = new Mesh { name = "BTC_Cone" };
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        // ---------------------------------------------------------------- animation

        private static AnimatorController CreatePlayerAnimator()
        {
            string path = BTCPaths.Animations + "/AC_Player.controller";
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (existing != null) return existing; // keep student edits

            var ac = AnimatorController.CreateAnimatorControllerAtPath(path);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ac.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            ac.AddParameter("Jump", AnimatorControllerParameterType.Trigger);

            var sm = ac.layers[0].stateMachine;
            var locomotion = ac.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            sm.defaultState = locomotion;

            var jump = sm.AddState("Jump", new Vector3(300f, 120f, 0f));
            var toJump = sm.AddAnyStateTransition(jump);
            toJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
            toJump.duration = 0.1f;
            toJump.canTransitionToSelf = false;

            var land = jump.AddTransition(locomotion);
            land.hasExitTime = true;
            land.exitTime = 0.5f;
            land.duration = 0.15f;
            land.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");

            MixamoClipAssigner.TryAssign(ac, quiet: true);
            return ac;
        }

        // ---------------------------------------------------------------- prefabs

        private static GameObject SavePrefab(GameObject temp, string path)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        private static GameObject CreateBootstrapPrefab(BTCAssets a)
        {
            var root = new GameObject("BTC_Bootstrap");
            var gm = root.AddComponent<GameManager>();
            root.AddComponent<WorldStateManager>();
            root.AddComponent<SaveManager>();
            root.AddComponent<SceneTransitionManager>();
            var audio = root.AddComponent<AudioManager>();
            var missions = root.AddComponent<BelowTheCity.Missions.MissionManager>();
            EditorUtil.SetRef(missions, "database", a.Missions);
            var ending = root.AddComponent<CampaignEnding>();
            EditorUtil.SetRef(ending, "victoryChannel", a.VictoryChannel);
            root.AddComponent<GameAudioDirector>();                                   // PART 4: event -> sound
            root.AddComponent<BelowTheCity.Missions.ChapterTracker>();               // PART 5: unlock chapters
            root.AddComponent<BelowTheCity.Performance.GraphicsQuality>();            // PART 4: quality presets
            root.AddComponent<BelowTheCity.Performance.PerformanceOverlay>();         // PART 4: F2 stats, F10 benchmark

            EditorUtil.SetRef(gm, "inputActions", a.Input);
            EditorUtil.SetRef(gm, "playerDiedChannel", a.PlayerDiedChannel);
            EditorUtil.SetRef(gm, "victoryChannel", a.VictoryChannel);

            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(BTCPaths.Mixer);
            if (mixer != null)
            {
                EditorUtil.SetRef(audio, "mixer", mixer);
                EditorUtil.SetRef(audio, "musicGroup", mixer.FindMatchingGroups("Music").FirstOrDefault());
                EditorUtil.SetRef(audio, "sfxGroup", mixer.FindMatchingGroups("SFX").FirstOrDefault());
            }
            else
            {
                Debug.Log("[BTC Setup] BTC_Mixer not found yet (manual step, see Docs/SETUP_PART1.md). AudioManager falls back to AudioListener.volume.");
            }

            return SavePrefab(root, BTCPaths.Resources + "/BTC_Bootstrap.prefab");
        }

        private static GameObject CreatePlayerPrefab(BTCAssets a)
        {
            var root = new GameObject("Player") { tag = "Player" };

            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.slopeLimit = 45f;
            cc.stepOffset = 0.35f;
            cc.skinWidth = 0.03f;
            cc.minMoveDistance = 0f;

            // PLACEHOLDER visual - replace with a Mixamo humanoid (Docs/STUDENT_GUIDE_PART1.md §4).
            var visual = EditorUtil.Empty("Visual", root.transform);
            EditorUtil.Prim(PrimitiveType.Capsule, "Body_Placeholder", visual.transform, new Vector3(0f, 0.9f, 0f),
                new Vector3(0.6f, 0.9f, 0.6f), a.M("Player_Placeholder"), false);
            EditorUtil.Box("Facing_Placeholder", visual.transform, new Vector3(0f, 1.45f, 0.28f),
                new Vector3(0.3f, 0.12f, 0.12f), a.M("Neon_Cyan"), false);
            var animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = a.PlayerAnimator;
            animator.applyRootMotion = false;

            var cameraTarget = EditorUtil.Empty("CameraTarget", root.transform, new Vector3(0f, 1.55f, 0f));

            var input = root.AddComponent<PlayerInputReader>();
            EditorUtil.SetRef(input, "actions", a.Input);

            var look = root.AddComponent<CameraLookController>();
            EditorUtil.SetRef(look, "input", input);
            EditorUtil.SetRef(look, "cameraTarget", cameraTarget.transform);

            var pc = root.AddComponent<PlayerController>();
            EditorUtil.SetRef(pc, "settings", a.Motor);
            EditorUtil.SetRef(pc, "input", input);
            EditorUtil.SetRef(pc, "cameraLook", look);

            var bridge = root.AddComponent<PlayerAnimatorBridge>();
            EditorUtil.SetRef(bridge, "player", pc);
            EditorUtil.SetRef(bridge, "animator", animator);

            var switcher = root.AddComponent<DriverModeSwitcher>();
            EditorUtil.SetRef(switcher, "player", pc);
            EditorUtil.SetRef(switcher, "characterController", cc);
            EditorUtil.SetRef(switcher, "input", input);
            EditorUtil.SetRef(switcher, "visualRoot", visual);
            EditorUtil.SetRef(switcher, "drivingChannel", a.DrivingChannel);

            var enterExit = root.AddComponent<VehicleEnterExit>();
            EditorUtil.SetRef(enterExit, "input", input);
            EditorUtil.SetRef(enterExit, "modeSwitcher", switcher);
            EditorUtil.SetLayerMask(enterExit, "vehicleLayers", 1 << EditorUtil.Layer("Vehicle"));

            if (!InstallTeacherVisual(a, visual, bridge, new DriverModeSwitchSettings(switcher, bridge)))   // PART 6: the teacher, if imported
                InstallCourierVisual(a, visual, bridge, new DriverModeSwitchSettings(switcher, bridge));     // PART 5: Rocketbox courier
            AddPlayerPart2(a, root, pc, input);
            AddPlayerWeapon(a, root, pc, input, visual);   // PART 8: pistol (aim RMB, fire LMB, reload R)
            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("Player"));
            AddMapIcon(a, root.transform, "Icon_Player", 7f, a.Arrow, true);   // after the layer pass
            return SavePrefab(root, BTCPaths.Prefabs + "/Player.prefab");
        }

        private static GameObject CreateCarPrefab(BTCAssets a, string name, VehicleSettings settings, Material body,
            Material accent, bool van, string vehicleId, Material underglow = null, bool mapIcon = true)
        {
            var root = new GameObject(name) { tag = "Vehicle" };
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = van ? 1500f : 1250f;
            rb.linearDamping = 0.05f;
            rb.angularDamping = 0.6f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var lux = LuxSpecFor(van);                 // PART 6: original luxury model (BTCAssetFactory.Part6.cs)
            GameObject luxModel = null;
            var luxWheels = new List<GameObject>();
            Light beamL = null, beamR = null;
            if (lux != null && luxWheel != null)
            {
                rb.automaticCenterOfMass = false;      // low centre of mass: harder to roll, still possible in big crashes
                rb.centerOfMass = new Vector3(0f, 0.42f, 0.1f);
                luxModel = BuildLuxShell(a, root.transform, lux, body, accent, underglow, vehicleId == "taxi");
                foreach (float side in new[] { -1f, 1f })
                {
                    var lamp = EditorUtil.Empty(side < 0f ? "HeadlightBeam_L" : "HeadlightBeam_R", root.transform,
                        new Vector3(lux.Headlight.x * side, lux.Headlight.y, lux.Headlight.z));
                    lamp.transform.localRotation = Quaternion.Euler(7f, 0f, 0f);
                    var l = lamp.AddComponent<Light>();
                    l.type = LightType.Spot;
                    l.range = 34f;
                    l.spotAngle = 58f;
                    l.intensity = 5f;
                    l.color = new Color(0.9f, 0.95f, 1f);
                    l.shadows = LightShadows.None;
                    if (side < 0f) beamL = l; else beamR = l;
                }
            }
            else
            {
            // PLACEHOLDER body (used only when the Art/Vehicles models are missing).
            var shell = EditorUtil.Empty("Shell", root.transform);
            EditorUtil.Box("Chassis", shell.transform, new Vector3(0f, 0.95f, 0f), new Vector3(1.9f, 0.8f, 4.5f), body);
            if (van)
            {
                EditorUtil.Box("Cargo", shell.transform, new Vector3(0f, 1.95f, -0.7f), new Vector3(1.92f, 1.3f, 3.0f), body);
                EditorUtil.Box("Stripe_L", shell.transform, new Vector3(-0.97f, 1.6f, -0.7f), new Vector3(0.02f, 0.35f, 3.0f), accent, false);
                EditorUtil.Box("Stripe_R", shell.transform, new Vector3(0.97f, 1.6f, -0.7f), new Vector3(0.02f, 0.35f, 3.0f), accent, false);
                EditorUtil.Box("Cabin", shell.transform, new Vector3(0f, 1.7f, 1.35f), new Vector3(1.85f, 0.8f, 1.5f), a.M("Glass_Dark"));
            }
            else
            {
                EditorUtil.Box("Cabin", shell.transform, new Vector3(0f, 1.62f, -0.2f), new Vector3(1.7f, 0.6f, 2.3f), a.M("Glass_Dark"));
                EditorUtil.Box("RoofSign", shell.transform, new Vector3(0f, 2.0f, -0.2f), new Vector3(0.6f, 0.18f, 0.25f), a.M("Neon_Gold"), false);
            }
            AddVisibleCabin(a, shell.transform, van, body);   // PART 5: see-through glass, seat, wheel
            foreach (float x in new[] { -0.6f, 0.6f })
            {
                EditorUtil.Box("Headlight", shell.transform, new Vector3(x, 1.0f, 2.26f), new Vector3(0.4f, 0.15f, 0.04f), a.M("Headlight"), false);
                EditorUtil.Box("Taillight", shell.transform, new Vector3(x, 1.05f, -2.26f), new Vector3(0.35f, 0.15f, 0.04f), a.M("Taillight"), false);
                var lamp = EditorUtil.Empty("HeadlightBeam", shell.transform, new Vector3(x, 1.0f, 2.3f));
                lamp.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
                var l = lamp.AddComponent<Light>();
                l.type = LightType.Spot;
                l.range = 28f;
                l.spotAngle = 55f;
                l.intensity = 4f;
                l.color = new Color(1f, 0.95f, 0.85f);
                l.shadows = LightShadows.None;
                if (x < 0f) beamL = l; else beamR = l;
            }
            }

            // Wheels
            float wheelZ = lux != null ? lux.WheelZ : 1.45f;
            float wheelR = lux != null ? LuxWheelRadius : 0.38f;
            var wheels = new Dictionary<string, WheelCollider>();
            var wheelRoot = EditorUtil.Empty("Wheels", root.transform);
            foreach (var (id, x, z) in new[] { ("FL", -0.85f, wheelZ), ("FR", 0.85f, wheelZ), ("RL", -0.85f, -wheelZ), ("RR", 0.85f, -wheelZ) })
            {
                var wcGo = EditorUtil.Empty("WC_" + id, wheelRoot.transform, new Vector3(x, wheelR + 0.22f, z));
                var wc = wcGo.AddComponent<WheelCollider>();
                wc.radius = wheelR;
                wc.mass = 25f;
                wc.suspensionDistance = 0.28f;
                wc.forceAppPointDistance = 0.1f;
                var spring = wc.suspensionSpring;
                spring.spring = 38000f;
                spring.damper = 4500f;
                spring.targetPosition = 0.5f;
                wc.suspensionSpring = spring;
                wheels[id] = wc;

                GameObject mesh;
                if (lux != null && luxWheel != null)
                {
                    mesh = LuxWheel(wheelRoot.transform, "Wheel_" + id, new Vector3(x, wheelR, z), x < 0f);
                    luxWheels.Add(mesh);
                }
                else
                {
                    mesh = EditorUtil.Prim(PrimitiveType.Cylinder, "Wheel_" + id, wheelRoot.transform, new Vector3(x, 0.38f, z),
                        new Vector3(0.76f, 0.15f, 0.76f), a.M("Tire"), false, Quaternion.Euler(0f, 0f, 90f));
                }
                var wv = mesh.AddComponent<WheelVisual>();
                EditorUtil.SetRef(wv, "wheel", wc);
                if (lux != null && luxWheel != null)
                    EditorUtil.SetVector3(wv, "meshRotationOffset", x < 0f ? new Vector3(0f, 180f, 0f) : Vector3.zero);
            }

            var seat = EditorUtil.Empty("SeatPoint", root.transform,
                lux != null ? new Vector3(-0.42f, lux.SeatY, lux.SeatZ) : new Vector3(-0.4f, 0.9f, van ? 1.3f : 0.2f));
            var camTarget = EditorUtil.Empty("CameraTarget", root.transform, new Vector3(0f, lux != null ? lux.CameraY : 1.7f, 0f));
            var exitL = EditorUtil.Empty("ExitPoint_Left", root.transform, new Vector3(-1.9f, 0f, 0.8f));
            var exitR = EditorUtil.Empty("ExitPoint_Right", root.transform, new Vector3(1.9f, 0f, 0.8f));

            var controller = root.AddComponent<VehicleController>();
            EditorUtil.SetRef(controller, "settings", settings);
            EditorUtil.SetRef(controller, "speedChannel", a.SpeedChannel);
            var so = new SerializedObject(controller);
            var axles = so.FindProperty("axles");
            axles.arraySize = 2;
            void Axle(int i, WheelCollider l, WheelCollider r, bool steer, bool motor, bool hand)
            {
                var e = axles.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("left").objectReferenceValue = l;
                e.FindPropertyRelative("right").objectReferenceValue = r;
                e.FindPropertyRelative("steering").boolValue = steer;
                e.FindPropertyRelative("motor").boolValue = motor;
                e.FindPropertyRelative("handbrake").boolValue = hand;
            }
            Axle(0, wheels["FL"], wheels["FR"], true, false, false);
            Axle(1, wheels["RL"], wheels["RR"], false, true, true); // rear-wheel drive
            so.ApplyModifiedPropertiesWithoutUndo();

            var vehicle = root.AddComponent<Vehicle>();
            EditorUtil.SetString(vehicle, "vehicleId", vehicleId);
            EditorUtil.SetRef(vehicle, "controller", controller);
            EditorUtil.SetRef(vehicle, "seatPoint", seat.transform);
            EditorUtil.SetRef(vehicle, "cameraTarget", camTarget.transform);
            EditorUtil.SetRefs(vehicle, "exitPoints", new[] { exitL.transform, exitR.transform });
            EditorUtil.SetLayerMask(vehicle, "exitBlockers", ~(1 << EditorUtil.Layer("Player")));

            var audioSource = root.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            if (a.AudioLib != null) audioSource.clip = a.AudioLib.engineLoop;
            audioSource.minDistance = 3f;
            var engine = root.AddComponent<VehicleEngineAudio>();
            EditorUtil.SetRef(engine, "controller", controller);

            var hornGo = EditorUtil.Empty("Horn", root.transform, new Vector3(0f, 1f, 2f));
            var hornSource = hornGo.AddComponent<AudioSource>();
            hornSource.playOnAwake = false;
            hornSource.spatialBlend = 1f;
            hornSource.minDistance = 4f;
            hornSource.maxDistance = 70f;
            hornSource.rolloffMode = AudioRolloffMode.Linear;
            if (a.AudioLib != null)
            {
                var horn = a.AudioLib.Find(SoundId.Horn);
                if (horn != null && horn.clips.Length > 0) hornSource.clip = horn.clips[0];
            }
            root.AddComponent<VehicleImpactFeedback>();          // PART 4: crash sound + shake
            var noise = root.AddComponent<VehicleNoise>();
            EditorUtil.SetRef(noise, "hornSource", hornSource);
            if (luxModel != null)
            {
                AddDamageAndRecovery(root, luxModel, lux, beamL, beamR);   // PART 6: dents, sparks, smoke, flip recovery
                var sign = root.transform.Find("Shell/RoofSign");
                AddVehicleLods(root, luxModel, luxWheels, sign != null ? sign.GetComponent<Renderer>() : null);
            }
            else root.AddComponent<VehicleFlipRecovery>();

            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("Vehicle"));
            if (mapIcon) AddMapIcon(a, root.transform, "Icon_Vehicle", 6f, a.Arrow, true);
            else if (beamL != null || beamR != null)   // PART 8: parked, drivable cars: lights on only while driven
                EditorUtil.SetRefs(root.AddComponent<HeadlightsWhenDriven>(), "lights", new[] { beamL, beamR }.Where(l => l != null).ToList());
            return SavePrefab(root, $"{BTCPaths.Prefabs}/{name}.prefab");
        }
    }
}
