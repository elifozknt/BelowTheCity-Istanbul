using System.Collections.Generic;
using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.Missions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BelowTheCity.EditorTools
{
    /// <summary>PART 3 assets: Mender profile + prefab, energy cell, District Zero materials/volume, missions 4-5.</summary>
    internal static partial class BTCAssetFactory
    {
        private static void CreatePart3Data(BTCAssets a)
        {
            a.MenderProfile = EditorUtil.GetOrCreateSO<MenderProfile>(AIFolder + "/SO_Mender.asset");

            foreach (var (n, c, s, m) in new[]
                     {
                         ("DZ_Rock", new Color(0.09f, 0.1f, 0.12f), 0.2f, 0f), ("DZ_Metal", new Color(0.2f, 0.23f, 0.26f), 0.75f, 0.8f),
                         ("DZ_Floor", new Color(0.16f, 0.18f, 0.2f), 0.6f, 0.4f), ("DZ_Tower", new Color(0.06f, 0.07f, 0.09f), 0.5f, 0.3f),
                         ("Mender_Shell", new Color(0.85f, 0.62f, 0.18f), 0.6f, 0.5f)
                     })
                a.Mat[n] = Lit(n, c, s, m, null);

            a.Mat["Core_Glow"] = Lit("Core_Glow", new Color(0.05f, 0.2f, 0.25f), 0.9f, 0f, new Color(0.2f, 1.2f, 1.6f));
            a.Mat["Barrier"] = Lit("Barrier", new Color(0.05f, 0.2f, 0.25f), 0.9f, 0f, new Color(0.3f, 2.5f, 3.5f));
            a.Mat["Node_Core"] = Lit("Node_Core", new Color(0.2f, 0.05f, 0.02f), 0.8f, 0f, new Color(3f, 0.3f, 0.1f));
            a.Mat["Energy_Cell"] = Lit("Energy_Cell", new Color(0.1f, 0.3f, 0.35f), 0.9f, 0f, new Color(0.5f, 4f, 5f));
            a.Mat["DZ_Window_Teal"] = Lit("DZ_Window_Teal", new Color(0.02f, 0.08f, 0.1f), 0.5f, 0f, new Color(0.3f, 3f, 3.6f));
            a.Mat["DZ_Window_Gold"] = Lit("DZ_Window_Gold", new Color(0.1f, 0.07f, 0.02f), 0.5f, 0f, new Color(4f, 2.6f, 0.6f));
            a.Mat["Power_Line"] = Unlit("Power_Line", new Color(0.4f, 1f, 1f));

            a.DistrictVolume = CreateDistrictVolume();
            AddPart3Missions(a.Missions);
        }

        private static VolumeProfile CreateDistrictVolume()
        {
            string path = BTCPaths.Rendering + "/VP_DistrictZero.asset";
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
            bloom.intensity.Override(1.6f);
            bloom.threshold.Override(0.85f);
            bloom.scatter.Override(0.8f);
            bloom.tint.Override(new Color(0.75f, 1f, 1f));
            Get<Tonemapping>().mode.Override(TonemappingMode.ACES);
            var color = Get<ColorAdjustments>();
            color.postExposure.Override(0.5f);
            color.contrast.Override(20f);
            color.saturation.Override(20f);
            var smh = Get<ShadowsMidtonesHighlights>();
            smh.shadows.Override(new Vector4(0.85f, 1f, 1.15f, 0f));
            smh.highlights.Override(new Vector4(1.1f, 1f, 0.85f, 0f));
            var v = Get<Vignette>();
            v.intensity.Override(0.32f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static void AddPart3Missions(MissionDatabase db)
        {
            var m4 = Mission("MS_04_MachinesBelow", "m4_machines_below", "Makinelerin Altında", "Bilinmeyen Numara",
                "İstanbul'un elektriği buradan, District Zero'dan geliyor. Üç enerji hattı kopuk, şehir bu yüzden karanlık. Mender'ı uyandır, üç hattı onar.",
                "Burası District Zero: İstanbul'un elektriği buradan geliyor. Üç hat kopmuş: batı, doğu, kuzey. Önce Mender'ı uyandır, o dost bir robot.",
                "Üç hat çevrimiçi. İstanbul'a enerji akıyor… ama şehri asıl uyandıracak olan çekirdek.",
                WorldFlags.MachinesDone,
                Obj(ObjectiveType.EnterScene, SceneIds.DistrictZero, "Geçitten District Zero'ya in", marker: "district_entrance"),
                Obj(ObjectiveType.Interact, "mender_wake", "Robot Mender'ı uyandır (E)",
                    message: "Mender: Nöbetçi robotların kodunu çözdüm. Yaklaşırlarsa ateş et, 12 saniye kapanırlar."),
                Obj(ObjectiveType.PowerNode, "node_A", "Batı hattı: enerji hücresini yuvaya koy (E)",
                    message: "Batı tamam. Doğu hattını yalnız Mender onarabilir: onu oraya götür, çalışırken robotları durdur."),
                Obj(ObjectiveType.PowerNode, "node_B", "Doğu hattı: Mender onarırken robotlara ateş et",
                    message: "Doğu tamam. Son hat kuzeyde, yukarıda. Asansöre bin."),
                Obj(ObjectiveType.PowerNode, "node_C", "Kuzey hattı: asansörle çık, konsolu çalıştır (E)"));

            var m5 = Mission("MS_05_WakeTheCity", "m5_wake_the_city", "Şehri Uyandır", "Bilinmeyen Numara",
                "Bariyer açıldı. Çekirdeği uyandır ve yüzeye dön.",
                "Bariyer düştü. Çekirdeğe git. İstanbul'u yeniden aydınlat.",
                "",
                WorldFlags.CoreActivated + ".done",
                Obj(ObjectiveType.Interact, "core_console", "Enerji çekirdeğini uyandır (E)"),
                Obj(ObjectiveType.EnterScene, SceneIds.Istanbul, "Yüzey asansörüyle İstanbul'a dön", marker: "surface_lift"));

            db.missions.RemoveAll(m => m == null || m.missionId == m4.missionId || m.missionId == m5.missionId);
            db.missions.Add(m4);
            db.missions.Add(m5);
            EditorUtility.SetDirty(db);
        }

        private static void CreatePart3Prefabs(BTCAssets a)
        {
            a.Mender = CreateMenderPrefab(a);
            a.EnergyCellPrefab = CreateEnergyCellPrefab(a);
        }

        private static GameObject CreateMenderPrefab(BTCAssets a)
        {
            var root = new GameObject("NPC_Mender");
            AddAgent(root, 0.35f, 1.3f, 3.6f);

            // PLACEHOLDER maintenance robot: round shell, single eye, tool arm.
            var visual = EditorUtil.Empty("Visual", root.transform);
            EditorUtil.Prim(PrimitiveType.Sphere, "Shell", visual.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.9f, 0.8f, 0.9f), a.M("Mender_Shell"), false);
            EditorUtil.Box("Base", visual.transform, new Vector3(0f, 0.25f, 0f), new Vector3(0.6f, 0.35f, 0.6f), a.M("DZ_Metal"), false);
            var eye = EditorUtil.Prim(PrimitiveType.Sphere, "Eye", visual.transform, new Vector3(0f, 0.85f, 0.38f), Vector3.one * 0.22f, a.M("Visor"), false);
            EditorUtil.Box("ToolArm", visual.transform, new Vector3(0.45f, 0.7f, 0.25f), new Vector3(0.1f, 0.1f, 0.6f), a.M("DZ_Metal"), false);

            var sparks = VFXFactory.Sparks("RepairSparks", root.transform, new Vector3(0.45f, 0.7f, 0.6f), new Color(0.4f, 0.9f, 1f), false);

            var motor = root.AddComponent<NPCMotor>();
            EditorUtil.SetRef(motor, "bobTarget", visual.transform);
            EditorUtil.SetFloat(motor, "bobAmplitude", 0.06f);

            var speech = root.AddComponent<SpeechBubble>();
            EditorUtil.SetRef(speech, "text", WorldText(root.transform, "Speech", new Vector3(0f, 1.8f, 0f), 2f, new Color(1f, 0.9f, 0.6f)));

            var brain = root.AddComponent<MenderBrain>();
            EditorUtil.SetRef(brain, "profile", a.MenderProfile);
            EditorUtil.SetRef(brain, "speech", speech);
            EditorUtil.SetRef(brain, "repairSparks", sparks);
            EditorUtil.SetRef(brain, "eyeRenderer", eye.GetComponent<Renderer>());

            var label = root.AddComponent<NPCDebugLabel>();
            EditorUtil.SetRef(label, "source", brain);
            EditorUtil.SetRef(label, "label", WorldText(root.transform, "StateLabel", new Vector3(0f, 2.2f, 0f), 2f, new Color(1f, 0.85f, 0.4f)));

            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("NPC"));
            AddMapIcon(a, root.transform, "Icon_Vehicle", 3f, null, false);
            return SavePrefab(root, BTCPaths.Prefabs + "/NPC_Mender.prefab");
        }

        private static GameObject CreateEnergyCellPrefab(BTCAssets a)
        {
            var root = EditorUtil.Box("EnergyCell", null, Vector3.zero, new Vector3(0.35f, 0.5f, 0.35f), a.M("Energy_Cell"));
            EditorUtil.Box("CapTop", root.transform, new Vector3(0f, 0.55f, 0f), new Vector3(1.1f, 0.12f, 1.1f), a.M("DZ_Metal"), false);
            EditorUtil.Box("CapBottom", root.transform, new Vector3(0f, -0.55f, 0f), new Vector3(1.1f, 0.12f, 1.1f), a.M("DZ_Metal"), false);
            var l = EditorUtil.Empty("Glow", root.transform).AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(0.3f, 0.9f, 1f);
            l.range = 4f;
            l.intensity = 2f;
            l.shadows = LightShadows.None;
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 4f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            var t = root.AddComponent<Throwable>();
            EditorUtil.SetString(t, "displayName", "Enerji hücresi");
            EditorUtil.SetFloat(t, "impactNoiseRadius", 10f);
            root.AddComponent<EnergyCell>();
            root.layer = EditorUtil.Layer("Interactable");
            return SavePrefab(root, BTCPaths.Prefabs + "/EnergyCell.prefab");
        }
    }
}
