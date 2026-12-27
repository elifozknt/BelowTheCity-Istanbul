using System.Collections.Generic;
using BelowTheCity.AI;
using BelowTheCity.Interaction;
using BelowTheCity.Missions;
using BelowTheCity.Player;
using BelowTheCity.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 2 assets: AI profiles, missions, map icons, NPC / throwable prefabs, player additions.</summary>
    internal static partial class BTCAssetFactory
    {
        private const string AIFolder = BTCPaths.ScriptableObjects + "/AI";
        internal const string ShopkeeperProfilePath = AIFolder + "/SO_Civilian_Stationary.asset";
        private const string MissionFolder = BTCPaths.ScriptableObjects + "/Missions";

        // ================================================================ data

        private static void CreatePart2Data(BTCAssets a)
        {
            EditorUtil.EnsureFolder(AIFolder);
            EditorUtil.EnsureFolder(MissionFolder);

            a.CivilianProfile = EditorUtil.GetOrCreateSO<CivilianProfile>(AIFolder + "/SO_Civilian.asset");
            bool newShop = AssetDatabase.LoadAssetAtPath<CivilianProfile>(ShopkeeperProfilePath) == null;
            var shopkeeper = EditorUtil.GetOrCreateSO<CivilianProfile>(ShopkeeperProfilePath);
            if (newShop)
            {
                shopkeeper.stationary = true;
                shopkeeper.observeDistance = 4f;
                EditorUtility.SetDirty(shopkeeper);
            }
            a.SentinelProfile = EditorUtil.GetOrCreateSO<SentinelProfile>(AIFolder + "/SO_Sentinel.asset");

            a.Missions = CreateMissions();

            foreach (var (n, c) in new[]
                     {
                         ("Icon_Player", new Color(0.3f, 0.95f, 1f)), ("Icon_Vehicle", new Color(1f, 0.6f, 0.15f)),
                         ("Icon_Civilian", new Color(0.85f, 0.85f, 0.9f)), ("Icon_Sentinel", new Color(1f, 0.15f, 0.15f)),
                         ("Icon_Objective", new Color(1f, 0.82f, 0.2f)), ("GPS_Line", new Color(0.3f, 0.95f, 1f)),
                         ("Scan_Pulse", new Color(0.35f, 0.85f, 1f))
                     })
                a.Mat[n] = Unlit(n, c);

            foreach (var (n, c) in new[]
                     {
                         ("Civ_1", new Color(0.75f, 0.2f, 0.25f)), ("Civ_2", new Color(0.2f, 0.35f, 0.7f)),
                         ("Civ_3", new Color(0.85f, 0.65f, 0.2f)), ("Civ_4", new Color(0.25f, 0.55f, 0.35f)),
                         ("Civ_5", new Color(0.55f, 0.3f, 0.6f)), ("Civ_6", new Color(0.9f, 0.88f, 0.82f)),
                         ("Skin", new Color(0.86f, 0.66f, 0.52f)), ("Robot_Metal", new Color(0.18f, 0.2f, 0.24f)),
                         ("Metro_Tile", new Color(0.62f, 0.64f, 0.66f)), ("Metro_Wall", new Color(0.32f, 0.36f, 0.38f)),
                         ("Train_Body", new Color(0.55f, 0.58f, 0.6f)), ("Cistern_Stone", new Color(0.55f, 0.46f, 0.36f))
                     })
                a.Mat[n] = Lit(n, c, n == "Robot_Metal" || n == "Train_Body" ? 0.7f : 0.35f, n == "Robot_Metal" ? 0.8f : 0f, null);

            a.Mat["Visor"] = Lit("Visor", new Color(0.05f, 0.1f, 0.12f), 0.9f, 0f, new Color(0.6f, 3.5f, 4.5f));
            a.Mat["Beacon"] = Lit("Beacon", new Color(0.3f, 0.2f, 0.05f), 0.5f, 0f, new Color(5f, 3.6f, 0.8f));
            a.Mat["Signal_Glow"] = Lit("Signal_Glow", new Color(0.05f, 0.15f, 0.2f), 0.5f, 0f, new Color(0.5f, 4f, 6f));
            a.Mat["Cistern_Gold"] = Lit("Cistern_Gold", new Color(0.3f, 0.2f, 0.05f), 0.6f, 0f, new Color(4f, 2.6f, 0.7f));

            a.Arrow = CreateArrowMesh();
            a.MinimapTexture = CreateMinimapTexture();
            a.MetroVolume = CreateMetroVolume();
        }

        private static Material Unlit(string name, Color color)
        {
            string path = $"{BTCPaths.Materials}/M_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null) shader = Shader.Find("Unlit/Color");
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", color);
            m.color = color;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Mesh CreateArrowMesh()
        {
            string path = BTCPaths.Models + "/Mesh_MapArrow.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;
            // Flat arrow in the XY plane pointing +Y (rotated 90° on X by MapIcon so +Y becomes forward).
            var mesh = new Mesh { name = "BTC_MapArrow" };
            mesh.vertices = new[] { new Vector3(0f, 0.5f, 0f), new Vector3(0.4f, -0.5f, 0f), new Vector3(0f, -0.25f, 0f), new Vector3(-0.4f, -0.5f, 0f) };
            // Both windings so it shows from either side.
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static RenderTexture CreateMinimapTexture()
        {
            string path = BTCPaths.Rendering + "/RT_Minimap.renderTexture";
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt != null) return rt;
            rt = new RenderTexture(512, 512, 16) { name = "RT_Minimap", antiAliasing = 2 };
            AssetDatabase.CreateAsset(rt, path);
            return rt;
        }

        private static VolumeProfile CreateMetroVolume()
        {
            string path = BTCPaths.Rendering + "/VP_Metro.asset";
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
            bloom.intensity.Override(1.3f);
            bloom.threshold.Override(0.9f);
            bloom.scatter.Override(0.75f);
            Get<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var color = Get<ColorAdjustments>();
            color.postExposure.Override(0.4f);
            color.contrast.Override(18f);
            color.colorFilter.Override(new Color(0.85f, 0.98f, 1f));
            var vignette = Get<Vignette>();
            vignette.intensity.Override(0.38f);
            vignette.smoothness.Override(0.5f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        // ================================================================ missions

        private static MissionDefinition Mission(string file, string id, string title, string giver, string summary,
            string start, string complete, string flag, params ObjectiveDefinition[] objectives)
        {
            var m = EditorUtil.GetOrCreateSO<MissionDefinition>($"{MissionFolder}/{file}.asset");
            m.missionId = id;
            m.title = title;
            m.giverName = giver;
            m.summary = summary;
            m.startMessage = start;
            m.completeMessage = complete;
            m.completionFlag = flag;
            m.objectives = new List<ObjectiveDefinition>(objectives);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static ObjectiveDefinition Obj(ObjectiveType type, string target, string text, string marker = null,
            bool vehicle = false, string message = null, bool optional = false) => new ObjectiveDefinition
        {
            type = type, targetId = target, description = text, markerTargetId = marker, requireVehicle = vehicle, optional = optional, onCompleteMessage = message
        };

        private static MissionDatabase CreateMissions()
        {
            var m1 = Mission("MS_01_LastDelivery", "m1_last_delivery", "Son Teslimat", "Karaköy Kargo — Şef",
                "Mesainin son paketi. Alıcı: Kemal Usta, Karaköy İskelesi.",
                "Deniz, son paket seninle. Önce bacaklarını aç, sonra yarış arabana bin. Kemal Usta iskelede bekliyor.",
                "Teslimat kaydedildi. İyi akşamlar Deniz.",
                BelowTheCity.Core.WorldFlags.PackageDelivered,
                // PART 11: a calm start - walk, run, drive; the chase and the clock begin half way
                Obj(ObjectiveType.ReachLocation, "warmup_walk", "İşarete yürü (W A S D, fareyle bak)", optional: true),
                Obj(ObjectiveType.ReachLocation, "warmup_run", "Shift'e basılı tut, garajın arkasına koş", optional: true),
                Obj(ObjectiveType.EnterVehicle, "delivery_van", "Yarış arabana bin (F)",
                    message: "Sahil tarafı kapalı, garajdan çıkınca sağdan dolan. Acele etme, yol sakin."),
                Obj(ObjectiveType.ReachLocation, "calm_drive", "Haritadaki yolu takip et", vehicle: true, optional: true),
                Obj(ObjectiveType.ReachLocation, "pier_dropoff", "Paketi Karaköy İskelesi'ne götür", vehicle: true),
                // PART 9: the package is wanted - ambush at the pier, reinforcements after the hand-over
                Obj(ObjectiveType.Defeat, "pier_ambush", "Pusu! İskeledeki iki silahlıyı durdur",
                    marker: "pier_dropoff", message: "Şef: Deniz?! Silah sesleri duyduk! İyi misin? Paketi Kemal Usta'ya ver, hemen!"),
                Obj(ObjectiveType.Interact, "receiver", "Paketi Kemal Usta'ya ver (E)",
                    message: "Kemal Usta: Bu paket bana değil evlat… Bak, titriyor. İçinden bir sinyal geliyor."),
                Obj(ObjectiveType.Defeat, "pier_reinforcements", "Kemal Usta'yı koru, gelenleri durdur",
                    marker: "receiver", message: "Kemal Usta: Allah razı olsun evlat. Bunlar sıradan hırsız değil… O paket önemli bir şey."));

            var m2 = Mission("MS_02_UnknownSignal", "m2_unknown_signal", "Bilinmeyen Sinyal", "Bilinmeyen Numara",
                "Paketteki cihaz bir sinyale cevap veriyor. Kaynak hareket ediyor: bir dron! Düşür onu, çekirdeğini al, Galata'daki kuşatmayı kır.",
                "…sinyali duyuyor musun? Galata'ya git. Tarayıcıyı kullan: Q. Ama dikkat — sinyal yerinde durmuyor.",
                "Kaynak bulundu. Koordinatlar: TAKSİM. Haritada olmayan bir hat.",
                BelowTheCity.Core.WorldFlags.SignalTraced,
                // PART 10.2: one scan sets the hook, then it is a chase and a gunfight
                Obj(ObjectiveType.Scan, "signal_1", "İşarete git, yaya olarak sinyali tara (Q)",
                    message: "Bilinmeyen Numara: Sinyal HAREKET EDİYOR. Bir dron! Kaçmasına izin verme!"),
                Obj(ObjectiveType.Defeat, "drone_down", "Dronu kovala ve vur",
                    marker: "signal_drone", message: "Bilinmeyen Numara: Düştü! Hafıza çekirdeği hâlâ sağlam olmalı."),
                Obj(ObjectiveType.Interact, "drone_core", "Düşen dronun çekirdeğini al (E)", marker: "signal_drone",
                    message: "Bilinmeyen Numara: Çekirdek Galata Kulesi'ni gösteriyor… Dikkat et, seni bekliyorlar."),
                Obj(ObjectiveType.Defeat, "galata_siege", "Galata Kulesi'nin önündeki silahlıları durdur",
                    marker: "galata_core"),
                Obj(ObjectiveType.ReachLocation, "galata_core", "Galata Kulesi'nin dibine git"));

            var m3 = Mission("MS_03_StationZero", "m3_station_zero", "Station Zero", "Bilinmeyen Numara",
                "Taksim metrosunun kapalı peronu. Güvenlik robotlarına görünme, gürültü yapma. Kutu fırlatıp dikkatlerini dağıt.",
                "Taksim metrosuna ineceksin. Ama önce taş ejderhayı uyandır: üç jeneratör, turkuaz ışıklar (N: fener). Acelen varsa doğrudan metroya in.",
                "Burası… İstanbul'un altında başka bir şehir var. (Devamı PART 3)",
                BelowTheCity.Core.WorldFlags.StationZeroFound,
                // PART 20: optional, so the metro can be entered at once
                Obj(ObjectiveType.Interact, BelowTheCity.Story.DragonMount.AwakeFlag, "Taş ejderhayı uyandır: üç jeneratörü çalıştır", optional: true),
                Obj(ObjectiveType.Interact, BelowTheCity.Story.DragonMount.RiddenFlag, "Taksim'de uyanan ejderhaya bin (F), Space ile havalan", optional: true),
                Obj(ObjectiveType.EnterScene, BelowTheCity.Core.SceneIds.Metro, "Taksim metrosuna in", marker: "metro_entrance", message: "Kapalı peron. Robotlar sesi duyar, koşma. Teneke kutu fırlatıp (Sol tık) dikkat dağıt."),
                Obj(ObjectiveType.ReachLocation, "platform_zone", "Servis kapısını aç (E), kapalı perona gir"),
                Obj(ObjectiveType.Interact, "hidden_panel", "Robotlara görünme, peronun sonundaki paneli aç (E)"),
                Obj(ObjectiveType.ReachLocation, "station_zero_deep", "Gizli geçitten aşağı in"));

            var db = EditorUtil.GetOrCreateSO<MissionDatabase>($"{MissionFolder}/MS_Database.asset");
            db.missions = new List<MissionDefinition> { m1, m2, m3 };
            EditorUtility.SetDirty(db);
            return db;
        }

        // ================================================================ prefabs

        internal static GameObject AddMapIcon(BTCAssets a, Transform parent, string material, float size, Mesh mesh, bool rotate)
        {
            GameObject icon;
            if (mesh != null)
            {
                icon = new GameObject("MapIcon", typeof(MeshFilter), typeof(MeshRenderer));
                icon.GetComponent<MeshFilter>().sharedMesh = mesh;
                icon.GetComponent<MeshRenderer>().sharedMaterial = a.M(material);
                icon.transform.SetParent(parent, false);
            }
            else
            {
                icon = EditorUtil.Prim(PrimitiveType.Quad, "MapIcon", parent, Vector3.zero, Vector3.one, a.M(material), false);
            }
            icon.transform.localScale = Vector3.one * size;
            var r = icon.GetComponent<MeshRenderer>();
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            var mi = icon.AddComponent<MapIcon>();
            EditorUtil.SetBool(mi, "rotateWithTarget", rotate);
            icon.layer = EditorUtil.Layer("MinimapIcon");
            return icon;
        }

        private static TextMeshPro WorldText(Transform parent, string name, Vector3 localPos, float size, Color color, string text = "")
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var t = go.AddComponent<TextMeshPro>();
            t.font = TMP_Settings.defaultFontAsset;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.rectTransform.sizeDelta = new Vector2(4f, 1f);
            return t;
        }

        private static int SightMask() =>
            ~((1 << EditorUtil.Layer("NPC")) | (1 << 2) | (1 << EditorUtil.Layer("MinimapIcon")) | (1 << EditorUtil.Layer("Interactable")));

        private static void AddPlayerPart2(BTCAssets a, GameObject root, PlayerController pc, BelowTheCity.Input.PlayerInputReader input)
        {
            var health = root.AddComponent<PlayerHealth>();
            EditorUtil.SetRef(health, "diedChannel", a.PlayerDiedChannel);
            EditorUtil.SetRef(health, "controller", pc);

            var noise = root.AddComponent<PlayerNoiseEmitter>();
            EditorUtil.SetRef(noise, "controller", pc);
            EditorUtil.SetLayerMask(noise, "groundMask", ~(1 << EditorUtil.Layer("Player")));

            var hold = EditorUtil.Empty("HoldPoint", root.transform, new Vector3(0.35f, 1.25f, 0.55f));
            var interactor = root.AddComponent<PlayerInteractor>();
            EditorUtil.SetRef(interactor, "input", input);
            EditorUtil.SetRef(interactor, "holdPoint", hold.transform);
            EditorUtil.SetLayerMask(interactor, "interactMask",
                (1 << 0) | (1 << EditorUtil.Layer("Interactable")) | (1 << EditorUtil.Layer("NPC")));

            var pulseGo = EditorUtil.Empty("ScanPulse", root.transform);
            var line = pulseGo.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.sharedMaterial = a.M("Scan_Pulse");
            line.widthMultiplier = 0.4f;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.enabled = false;
            var scanner = root.AddComponent<SignalScanner>();
            EditorUtil.SetRef(scanner, "input", input);
            EditorUtil.SetRef(scanner, "pulse", line);
        }

        private static void CreatePart2Prefabs(BTCAssets a)
        {
            a.Civilian = CreateCivilianPrefab(a);
            a.Sentinel = CreateSentinelPrefab(a);
            a.ThrowableCan = CreateThrowablePrefab(a);
        }

        private static NavMeshAgent AddAgent(GameObject root, float radius, float height, float speed)
        {
            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = radius;
            agent.height = height;
            agent.speed = speed;
            agent.angularSpeed = 400f;
            agent.acceleration = 10f;
            agent.stoppingDistance = 0.35f;
            agent.autoBraking = true;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.enabled = false; // NPCMotor enables it once the NPC stands on the NavMesh
            var col = root.AddComponent<CapsuleCollider>();
            col.radius = radius;
            col.height = height;
            col.center = new Vector3(0f, height * 0.5f, 0f);
            return agent;
        }

        private static GameObject CreateCivilianPrefab(BTCAssets a)
        {
            var root = new GameObject("NPC_Civilian");
            AddAgent(root, 0.3f, 1.8f, 1.3f);

            // PLACEHOLDER body - swap for a rigged Mixamo/Quaternius character (Animator "Speed" is already driven).
            var visual = EditorUtil.Empty("Visual", root.transform);
            EditorUtil.Prim(PrimitiveType.Capsule, "Body", visual.transform, new Vector3(0f, 0.82f, 0f), new Vector3(0.55f, 0.8f, 0.5f), a.M("Civ_1"), false);
            EditorUtil.Prim(PrimitiveType.Sphere, "Head", visual.transform, new Vector3(0f, 1.6f, 0f), Vector3.one * 0.32f, a.M("Skin"), false);
            var eye = EditorUtil.Empty("Eye", root.transform, new Vector3(0f, 1.62f, 0.12f));

            var motor = root.AddComponent<NPCMotor>();
            EditorUtil.SetRef(motor, "bobTarget", visual.transform);
            var perception = root.AddComponent<NPCPerception>();
            EditorUtil.SetRef(perception, "eye", eye.transform);
            EditorUtil.SetLayerMask(perception, "obstacleMask", SightMask());

            var speech = root.AddComponent<SpeechBubble>();
            EditorUtil.SetRef(speech, "text", WorldText(root.transform, "Speech", new Vector3(0f, 2.25f, 0f), 2.2f, Color.white));

            var brain = root.AddComponent<CivilianBrain>();
            EditorUtil.SetRef(brain, "profile", a.CivilianProfile);
            EditorUtil.SetRef(brain, "speech", speech);

            var label = root.AddComponent<NPCDebugLabel>();
            EditorUtil.SetRef(label, "source", brain);
            EditorUtil.SetRef(label, "label", WorldText(root.transform, "StateLabel", new Vector3(0f, 2.6f, 0f), 2f, new Color(0.6f, 1f, 1f)));

            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("NPC"));
            AddMapIcon(a, root.transform, "Icon_Civilian", 2.2f, null, false);
            return SavePrefab(root, BTCPaths.Prefabs + "/NPC_Civilian.prefab");
        }

        private static GameObject CreateSentinelPrefab(BTCAssets a)
        {
            var root = new GameObject("NPC_Sentinel");
            AddAgent(root, 0.4f, 2f, 1.6f);

            // PLACEHOLDER robot - swap for a CC0 robot model later.
            var visual = EditorUtil.Empty("Visual", root.transform);
            EditorUtil.Prim(PrimitiveType.Capsule, "Body", visual.transform, new Vector3(0f, 0.95f, 0f), new Vector3(0.8f, 0.85f, 0.7f), a.M("Robot_Metal"), false);
            EditorUtil.Box("Shoulders", visual.transform, new Vector3(0f, 1.35f, 0f), new Vector3(1.05f, 0.25f, 0.5f), a.M("Robot_Metal"), false);
            var head = EditorUtil.Prim(PrimitiveType.Sphere, "Head", visual.transform, new Vector3(0f, 1.78f, 0f), Vector3.one * 0.55f, a.M("Robot_Metal"), false);
            var visor = EditorUtil.Box("Visor", head.transform, new Vector3(0f, 0.02f, 0.42f), new Vector3(0.85f, 0.2f, 0.25f), a.M("Visor"), false);
            var eye = EditorUtil.Empty("Eye", root.transform, new Vector3(0f, 1.78f, 0.3f));

            var lightGo = EditorUtil.Empty("VisionLight", eye.transform);
            lightGo.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
            var spot = lightGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.intensity = 7f;
            spot.range = 13f;
            spot.spotAngle = 95f;
            spot.innerSpotAngle = 60f;
            spot.shadows = LightShadows.None;
            spot.color = new Color(0.3f, 0.9f, 1f);

            var motor = root.AddComponent<NPCMotor>();
            EditorUtil.SetRef(motor, "bobTarget", visual.transform);
            EditorUtil.SetFloat(motor, "bobAmplitude", 0.025f);
            var perception = root.AddComponent<NPCPerception>();
            EditorUtil.SetRef(perception, "eye", eye.transform);
            EditorUtil.SetLayerMask(perception, "obstacleMask", SightMask());

            var brain = root.AddComponent<SentinelBrain>();
            EditorUtil.SetRef(brain, "profile", a.SentinelProfile);
            EditorUtil.SetRef(brain, "visionLight", spot);
            EditorUtil.SetRef(brain, "eyeRenderer", visor.GetComponent<Renderer>());

            var alert = root.AddComponent<SentinelAlertIcon>();
            EditorUtil.SetRef(alert, "brain", brain);
            var icon = WorldText(root.transform, "AlertIcon", new Vector3(0f, 2.55f, 0f), 7f, Color.yellow, "?");
            icon.fontStyle = FontStyles.Bold;
            EditorUtil.SetRef(alert, "icon", icon);

            var label = root.AddComponent<NPCDebugLabel>();
            EditorUtil.SetRef(label, "source", brain);
            EditorUtil.SetRef(label, "label", WorldText(root.transform, "StateLabel", new Vector3(0f, 3.1f, 0f), 2f, new Color(1f, 0.8f, 0.6f)));

            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("NPC"));
            AddMapIcon(a, root.transform, "Icon_Sentinel", 3.5f, a.Arrow, true);
            return SavePrefab(root, BTCPaths.Prefabs + "/NPC_Sentinel.prefab");
        }

        private static GameObject CreateThrowablePrefab(BTCAssets a)
        {
            var go = EditorUtil.Prim(PrimitiveType.Cylinder, "Throwable_Can", null, Vector3.zero, new Vector3(0.14f, 0.09f, 0.14f), a.M("Vehicle_Red"));
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = 0.35f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            go.AddComponent<Throwable>();
            go.layer = EditorUtil.Layer("Interactable");
            return SavePrefab(go, BTCPaths.Prefabs + "/Throwable_Can.prefab");
        }
    }
}
