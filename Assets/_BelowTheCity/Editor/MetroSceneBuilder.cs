using System.Collections.Generic;
using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.Player;
using BelowTheCity.Vehicles;
using BelowTheCity.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// BTC_Metro — "Station Zero": abandoned Taksim platform, stealth level.
    ///
    ///  z -6..0   stairs up (exit to Istanbul)        z 0..20   concourse + turnstiles (spawn)
    ///  z 20..36  service corridor + door             z 36..136 platform (x -2..10), track bed (x -10..-2)
    ///  z 136     hidden maintenance panel            z 136..175 ramp down + cistern teaser (PART 3)
    ///
    /// 3 Sentinels patrol the platform; columns give cover; cans can be thrown as distractions;
    /// metal grates are loud (NoiseSurface).
    /// </summary>
    internal static class MetroSceneBuilder
    {
        private const float CeilingY = 4.5f;

        public static void Build(BTCAssets a)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneCommon.ResetBudgets(neonLights: 6);

            var env = EditorUtil.Empty("--- ENVIRONMENT ---", null).transform;
            var lighting = EditorUtil.Empty("--- LIGHTING ---", null).transform;
            var gameplay = EditorUtil.Empty("--- GAMEPLAY ---", null).transform;
            var cameras = EditorUtil.Empty("--- CAMERAS ---", null).transform;
            var systems = EditorUtil.Empty("--- SYSTEMS ---", null).transform;

            Lighting(a, lighting);
            Concourse(a, env, gameplay);
            Corridor(a, env, gameplay);
            Platform(a, env);
            Teaser(a, env);
            Lamps(a, env);

            EditorUtil.MarkStaticRecursive(env.gameObject);
            NavMeshBaker.Bake(env.gameObject, BTCPaths.Scenes + "/BTC_Metro_NavMesh.asset");

            Sentinels(a, gameplay);
            Gameplay(a, gameplay);
            DistrictGate(a, gameplay);

            // ---- Player
            var spawn = EditorUtil.Empty("Spawn_FromTaksim", gameplay, new Vector3(0f, 0.1f, 3f));
            EditorUtil.SetString(spawn.AddComponent<SpawnPoint>(), "spawnId", "metro_from_taksim");
            var player = (GameObject)PrefabUtility.InstantiatePrefab(a.Player);
            player.transform.SetParent(gameplay, false);
            player.transform.SetPositionAndRotation(spawn.transform.position, Quaternion.identity);

            var cam = SceneCommon.MainCamera(cameras, spawn.transform.position + new Vector3(0f, 2f, -4f), Quaternion.identity, true);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            var switcher = SceneCommon.GameplayCameras(cameras, player.transform.Find("CameraTarget"), player);
            EditorUtil.SetRef(player.GetComponent<DriverModeSwitcher>(), "cameras", switcher);

            GameplayUIBuilder.Build(a, player, new Vector3(0f, 0f, 85f), 95f);

            var spawner = EditorUtil.Empty("PlayerSpawner", systems).AddComponent<PlayerSpawner>();
            EditorUtil.SetRef(spawner, "player", player.GetComponent<PlayerController>());
            EditorUtil.SetRef(spawner, "defaultSpawn", spawn.transform);
            EditorUtil.SetRef(EditorUtil.Empty("DevQuickSave (F5/F9/F3)", systems).AddComponent<BelowTheCity.DevTools.DevQuickSave>(), "player", player.transform);

            ScenePolish.Apply(a);   // PART 4: audio, impulse listeners, loops, water, light budget

            EditorSceneManager.SaveScene(scene, BTCPaths.MetroScene);
            Debug.Log("[BTC Setup] BTC_Metro built.");
        }

        // ================================================================ lighting

        private static void Lighting(BTCAssets a, Transform parent)
        {
            RenderSettings.skybox = null;
            RenderSettings.sun = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.07f, 0.09f, 0.12f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.02f, 0.05f, 0.07f);
            RenderSettings.fogDensity = 0.025f;
            var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(BTCPaths.Rendering + "/LS_Istanbul.lighting");
            if (ls != null) Lightmapping.lightingSettings = ls;

            var v = EditorUtil.Empty("GlobalVolume", parent).AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = a.MetroVolume;
        }

        // ================================================================ geometry helpers

        private static GameObject Ceiling(BTCAssets a, Transform parent, Vector3 center, Vector3 size)
        {
            var c = EditorUtil.Box("Ceiling", parent, center, size, a.M("Metro_Wall"));
            c.layer = EditorUtil.Layer("MapHidden"); // the minimap camera looks through ceilings
            return c;
        }

        private static void Room(BTCAssets a, Transform parent, float x0, float x1, float z0, float z1, float floorY = 0f)
        {
            float cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f, w = x1 - x0, d = z1 - z0;
            EditorUtil.Box("Floor", parent, new Vector3(cx, floorY - 0.25f, cz), new Vector3(w, 0.5f, d), a.M("Metro_Tile"));
            Ceiling(a, parent, new Vector3(cx, floorY + CeilingY + 0.25f, cz), new Vector3(w + 1f, 0.5f, d + 1f));
        }

        private static void Wall(BTCAssets a, Transform parent, Vector3 center, Vector3 size) =>
            EditorUtil.Box("Wall", parent, center, size, a.M("Metro_Wall"));

        // ================================================================ areas

        private static void Concourse(BTCAssets a, Transform env, Transform gameplay)
        {
            var root = EditorUtil.Empty("Concourse", env).transform;
            Room(a, root, -10f, 10f, 0f, 20f);
            Wall(a, root, new Vector3(-10.25f, 2.25f, 10f), new Vector3(0.5f, 4.5f, 20f));
            Wall(a, root, new Vector3(10.25f, 2.25f, 10f), new Vector3(0.5f, 4.5f, 20f));
            Wall(a, root, new Vector3(-6.5f, 2.25f, 20.25f), new Vector3(7f, 4.5f, 0.5f));   // opening x -3..3 to corridor
            Wall(a, root, new Vector3(6.5f, 2.25f, 20.25f), new Vector3(7f, 4.5f, 0.5f));
            Wall(a, root, new Vector3(-6.5f, 2.25f, -0.25f), new Vector3(7f, 4.5f, 0.5f));   // opening x -3..3 to stairs
            Wall(a, root, new Vector3(6.5f, 2.25f, -0.25f), new Vector3(7f, 4.5f, 0.5f));

            // Stairs up to the street (exit)
            for (int i = 0; i < 12; i++)
            {
                float top = 0.25f * (i + 1);
                EditorUtil.Box("Step", root, new Vector3(0f, top * 0.5f, -0.5f - i * 0.5f), new Vector3(6f, top, 0.5f), a.M("Metro_Tile"));
            }
            Wall(a, root, new Vector3(-3.25f, 3f, -3f), new Vector3(0.5f, 6f, 6f));
            Wall(a, root, new Vector3(3.25f, 3f, -3f), new Vector3(0.5f, 6f, 6f));
            var exit = EditorUtil.Invisible("Exit_ToTaksim", gameplay, new Vector3(0f, 3.8f, -5.6f), new Vector3(6f, 2f, 0.8f));
            exit.GetComponent<BoxCollider>().isTrigger = true;
            var travel = exit.AddComponent<SceneTransitionTrigger>();
            EditorUtil.SetString(travel, "targetScene", SceneIds.Istanbul);
            EditorUtil.SetString(travel, "targetSpawnId", "metro_exit_taksim");

            // Turnstiles (broken, gaps between them)
            for (int i = -4; i <= 4; i += 2)
                EditorUtil.Box("Turnstile", root, new Vector3(i * 1.1f, 0.5f, 10f), new Vector3(0.35f, 1f, 1.2f), a.M("Metal_Dark"));
            Wall(a, root, new Vector3(-8.2f, 0.5f, 10f), new Vector3(3.6f, 1f, 0.3f));
            Wall(a, root, new Vector3(8.2f, 0.5f, 10f), new Vector3(3.6f, 1f, 0.3f));
            SceneCommon.NeonSign(a, root, new Vector3(0f, 3.6f, 19.9f), Vector3.back, "M  TAKSİM — PERON 0", 1, 7f, 0.9f);
            SceneCommon.NeonSign(a, root, new Vector3(-9.9f, 2.6f, 6f), Vector3.right, "SERVİS DIŞI", 2, 4f, 0.8f);
        }

        private static void Corridor(BTCAssets a, Transform env, Transform gameplay)
        {
            var root = EditorUtil.Empty("ServiceCorridor", env).transform;
            Room(a, root, -3f, 3f, 20f, 36f);
            Wall(a, root, new Vector3(-3.25f, 2.25f, 28f), new Vector3(0.5f, 4.5f, 16f));
            Wall(a, root, new Vector3(3.25f, 2.25f, 28f), new Vector3(0.5f, 4.5f, 16f));

            // Interactive service door (frame is static, panel slides up)
            Wall(a, root, new Vector3(-2.2f, 2.25f, 28f), new Vector3(1.6f, 4.5f, 0.3f));
            Wall(a, root, new Vector3(2.2f, 2.25f, 28f), new Vector3(1.6f, 4.5f, 0.3f));
            Wall(a, root, new Vector3(0f, 3.75f, 28f), new Vector3(2.8f, 1.5f, 0.3f));
            var doorRoot = EditorUtil.Empty("ServiceDoor", gameplay, new Vector3(0f, 0f, 28f));
            var panel = EditorUtil.Box("Panel", doorRoot.transform, new Vector3(0f, 1.5f, 0f), new Vector3(2.8f, 3f, 0.15f), a.M("Train_Body"));
            panel.layer = EditorUtil.Layer("Interactable");
            var door = doorRoot.AddComponent<SlidingDoor>();
            EditorUtil.SetRef(door, "panel", panel.transform);
            EditorUtil.SetVector3(door, "openOffset", new Vector3(0f, 2.9f, 0f));
            EditorUtil.SetString(door, "openPrompt", "Servis kapısını aç");
        }

        private static void Platform(BTCAssets a, Transform env)
        {
            var root = EditorUtil.Empty("Platform", env).transform;
            Room(a, root, -2f, 10f, 36f, 136f);
            Wall(a, root, new Vector3(10.25f, 2.25f, 86f), new Vector3(0.5f, 4.5f, 100f));
            Wall(a, root, new Vector3(-6.5f, 2.25f, 35.75f), new Vector3(7f, 4.5f, 0.5f)); // corridor opening x -3..3 ... wall beside
            Wall(a, root, new Vector3(6.5f, 2.25f, 35.75f), new Vector3(7f, 4.5f, 0.5f));

            // Track bed (lower), rails, far tunnel wall
            EditorUtil.Box("TrackBed", root, new Vector3(-6f, -1.45f, 86f), new Vector3(8f, 0.5f, 104f), a.M("Concrete"));
            Ceiling(a, root, new Vector3(-6f, CeilingY + 0.25f, 86f), new Vector3(8f, 0.5f, 104f));
            Wall(a, root, new Vector3(-10.25f, 1.5f, 86f), new Vector3(0.5f, 6f, 104f));
            Wall(a, root, new Vector3(-6f, 1.5f, 34f), new Vector3(8f, 6f, 0.5f));
            Wall(a, root, new Vector3(-6f, 1.5f, 138f), new Vector3(8f, 6f, 0.5f));
            foreach (float rx in new[] { -7f, -5f })
                EditorUtil.Box("Rail", root, new Vector3(rx, -1.15f, 86f), new Vector3(0.1f, 0.12f, 104f), a.M("Metal_Dark"));
            EditorUtil.Box("PlatformEdge", root, new Vector3(-1.85f, 0.01f, 86f), new Vector3(0.3f, 0.02f, 100f), a.M("Neon_Gold"), false);

            // Abandoned train (cover from the track side, windows dim)
            var train = EditorUtil.Empty("AbandonedTrain", root, new Vector3(-6f, -1.2f, 62f)).transform;
            for (int car = 0; car < 2; car++)
            {
                float z = car * 19f;
                EditorUtil.Box("Car", train, new Vector3(0f, 1.9f, z), new Vector3(3f, 3.2f, 18f), a.M("Train_Body"));
                EditorUtil.Box("Windows", train, new Vector3(0f, 2.4f, z), new Vector3(3.05f, 0.8f, 16f), a.M("Window_Cool"), false);
            }

            // Columns every 10 m = stealth cover
            for (float z = 44f; z <= 128f; z += 10f)
            {
                EditorUtil.Box("Column", root, new Vector3(4f, 2.25f, z), new Vector3(0.9f, 4.5f, 0.9f), a.M("Metro_Wall"));
                EditorUtil.Box("Bench", root, new Vector3(8.6f, 0.35f, z + 4f), new Vector3(0.7f, 0.45f, 2.4f), a.M("Palm_Trunk"));
            }

            // Crate piles (cover)
            foreach (var p in new[] { new Vector3(1.5f, 0.6f, 58f), new Vector3(7.5f, 0.6f, 82f), new Vector3(2f, 0.6f, 103f), new Vector3(7f, 0.6f, 121f) })
            {
                EditorUtil.Box("Crate", root, p, new Vector3(1.2f, 1.2f, 1.2f), a.M("Palm_Trunk"));
                EditorUtil.Box("Crate", root, p + new Vector3(1.3f, -0.15f, 0.2f), new Vector3(0.9f, 0.9f, 0.9f), a.M("Palm_Trunk"));
            }

            // Loud metal grates
            foreach (float z in new[] { 74f, 110f })
            {
                var grate = EditorUtil.Box("MetalGrate (loud)", root, new Vector3(4f, 0.02f, z), new Vector3(11.5f, 0.04f, 8f), a.M("Metal_Dark"));
                grate.AddComponent<NoiseSurface>();
            }

            // End wall with an opening hidden by the panel (x 3..6)
            Wall(a, root, new Vector3(0.5f, 2.25f, 136.25f), new Vector3(5f, 4.5f, 0.5f));
            Wall(a, root, new Vector3(8f, 2.25f, 136.25f), new Vector3(4f, 4.5f, 0.5f));
            Wall(a, root, new Vector3(4.5f, 3.75f, 136.25f), new Vector3(3f, 1.5f, 0.5f));
            SceneCommon.NeonSign(a, root, new Vector3(4.5f, 3.4f, 135.9f), Vector3.back, "BAKIM", 0, 2.4f, 0.6f);
        }

        private static void Teaser(BTCAssets a, Transform env)
        {
            var root = EditorUtil.Empty("StationZero_Passage", env).transform;
            // Ramp down 4 m from the panel to the cistern
            var low = new Vector3(4.5f, -4f, 150f);
            var high = new Vector3(4.5f, 0f, 136.5f);
            Vector3 dir = low - high;
            var rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            EditorUtil.Box("Ramp", root, (low + high) * 0.5f - rot * Vector3.up * 0.2f, new Vector3(3f, 0.4f, dir.magnitude + 0.6f), a.M("Cistern_Stone"), true, rot);
            Wall(a, root, new Vector3(2.75f, -1f, 143f), new Vector3(0.5f, 7f, 14f));
            Wall(a, root, new Vector3(6.25f, -1f, 143f), new Vector3(0.5f, 7f, 14f));
            Ceiling(a, root, new Vector3(4.5f, 4.75f, 143f), new Vector3(4f, 0.5f, 14f));

            // Cistern hall: columns, water, turquoise + gold light (District Zero preview)
            EditorUtil.Box("CisternFloor", root, new Vector3(4.5f, -4.25f, 166f), new Vector3(30f, 0.5f, 32f), a.M("Cistern_Stone"));
            var water = EditorUtil.Box("CisternWater", root, new Vector3(4.5f, -3.95f, 170f), new Vector3(28f, 0.02f, 22f), a.M("Water"), false);
            water.layer = EditorUtil.Layer("Water");
            EditorUtil.Box("Walkway", root, new Vector3(4.5f, -3.9f, 166f), new Vector3(3f, 0.2f, 30f), a.M("Cistern_Stone"));
            Ceiling(a, root, new Vector3(4.5f, 3.5f, 166f), new Vector3(30f, 0.5f, 32f));
            foreach (float x in new[] { -10.5f, 19.5f }) Wall(a, root, new Vector3(x, -0.5f, 166f), new Vector3(0.5f, 8f, 32f));
            Wall(a, root, new Vector3(4.5f, -0.5f, 182f), new Vector3(30f, 8f, 0.5f));
            Wall(a, root, new Vector3(-3.75f, -0.5f, 150f), new Vector3(13.5f, 8f, 0.5f));   // opening x 3..6 for the ramp
            Wall(a, root, new Vector3(12.75f, -0.5f, 150f), new Vector3(13.5f, 8f, 0.5f));
            for (float x = -6f; x <= 16f; x += 5.5f)
                for (float z = 156f; z <= 178f; z += 5.5f)
                {
                    if (Mathf.Abs(x - 4.5f) < 2f) continue; // keep the walkway clear
                    EditorUtil.Cylinder("Column", root, new Vector3(x, -4f, z), 0.45f, 7.5f, a.M("Cistern_Stone"));
                    EditorUtil.Cylinder("GoldBase", root, new Vector3(x, -4f, z), 0.55f, 0.25f, a.M("Cistern_Gold"), false);
                }
            foreach (var (p, c) in new[] { (new Vector3(4.5f, -2f, 160f), new Color(0.2f, 0.9f, 1f)), (new Vector3(4.5f, -2f, 174f), new Color(1f, 0.7f, 0.3f)) })
            {
                var l = EditorUtil.Empty("CisternLight", root, p).AddComponent<Light>();
                l.type = LightType.Point;
                l.color = c;
                l.range = 18f;
                l.intensity = 5f;
                l.lightmapBakeType = LightmapBakeType.Mixed;
            }
        }

        // PART 3: the sealed gate at the end of the cistern leads down to District Zero.
        private static void DistrictGate(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("DistrictZero_Gate", gameplay).transform;
            EditorUtil.Box("GateFrame_L", root, new Vector3(2.6f, -1.5f, 181.4f), new Vector3(0.4f, 5f, 0.6f), a.M("Cistern_Gold"));
            EditorUtil.Box("GateFrame_R", root, new Vector3(6.4f, -1.5f, 181.4f), new Vector3(0.4f, 5f, 0.6f), a.M("Cistern_Gold"));
            EditorUtil.Box("GateGlow", root, new Vector3(4.5f, -1.8f, 181.6f), new Vector3(3.4f, 4.2f, 0.05f), a.M("Barrier"), false);
            SceneCommon.NeonSign(a, root, new Vector3(4.5f, 1.4f, 181.4f), Vector3.back, "DISTRICT ZERO", 1, 4.2f, 0.7f);

            var trigger = EditorUtil.Invisible("Enter_DistrictZero", root, new Vector3(4.5f, -2.5f, 180.4f), new Vector3(3f, 3f, 1.2f));
            trigger.GetComponent<BoxCollider>().isTrigger = true;
            var t = trigger.AddComponent<SceneTransitionTrigger>();
            EditorUtil.SetString(t, "targetScene", SceneIds.DistrictZero);
            EditorUtil.SetString(t, "targetSpawnId", "dz_arrival");
            EditorUtil.SetString(t, "requiredFlag", WorldFlags.StationZeroFound);
            EditorUtil.SetString(t, "lockedMessage", "Kapı mühürlü. Önce Station Zero'yu bul.");
            IstanbulPopulator.Target(trigger, "district_entrance", new Vector3(0f, 1.5f, 0f));

            var back = EditorUtil.Empty("Spawn_FromDistrict", gameplay, new Vector3(4.5f, -3.75f, 176f));
            back.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            EditorUtil.SetString(back.AddComponent<SpawnPoint>(), "spawnId", "metro_from_dz");
        }

        private static void Lamps(BTCAssets a, Transform env)
        {
            var root = EditorUtil.Empty("Lamps", env).transform;
            var positions = new List<Vector3> { new Vector3(0f, 4.3f, 6f), new Vector3(0f, 4.3f, 15f), new Vector3(0f, 4.3f, 30f) };
            for (float z = 42f; z <= 132f; z += 15f) positions.Add(new Vector3(4f, 4.3f, z));
            for (int i = 0; i < positions.Count; i++)
            {
                var p = positions[i];
                var tube = EditorUtil.Box("Tube", root, p, new Vector3(0.25f, 0.08f, 2.2f), a.M("Lamp_Head"), false);
                var l = EditorUtil.Empty("Light", root, p + Vector3.down * 0.3f).AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 11f;
                l.intensity = 2.4f;
                l.color = i % 3 == 0 ? new Color(0.6f, 0.95f, 1f) : new Color(1f, 0.88f, 0.7f);
                l.shadows = LightShadows.None;
                if (i % 3 != 2) continue;
                // Every third lamp's light flickers (tube keeps its own emission)
                var flicker = tube.AddComponent<NeonFlicker>();
                EditorUtil.SetRef(flicker, "neonLight", l);
            }
        }

        // ================================================================ AI + gameplay

        private static void Sentinels(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("Sentinels", gameplay).transform;
            Sentinel(a, root, "Sentinel_A", new[] { new Vector3(7f, 0f, 48f), new Vector3(7f, 0f, 78f), new Vector3(1f, 0f, 78f), new Vector3(1f, 0f, 48f) });
            Sentinel(a, root, "Sentinel_B", new[] { new Vector3(1f, 0f, 88f), new Vector3(8f, 0f, 100f), new Vector3(1f, 0f, 114f), new Vector3(8f, 0f, 118f) });
            Sentinel(a, root, "Sentinel_C", new[] { new Vector3(2f, 0f, 124f), new Vector3(8f, 0f, 132f) });
        }

        private static void Sentinel(BTCAssets a, Transform parent, string name, Vector3[] route)
        {
            var go = IstanbulPopulator.Spawn(a.Sentinel, parent, route[0], Quaternion.identity);
            go.name = name;
            var pts = new List<Transform>();
            var routeRoot = EditorUtil.Empty(name + "_Route", parent).transform;
            for (int i = 0; i < route.Length; i++) pts.Add(EditorUtil.Empty("P" + i, routeRoot, route[i]).transform);
            EditorUtil.SetRefs(go.GetComponent<SentinelBrain>(), "patrolPoints", pts);
        }

        private static void Gameplay(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("MissionContent", gameplay).transform;
            IstanbulPopulator.Zone(root, "platform_zone", new Vector3(4f, 1.5f, 39f), new Vector3(12f, 3f, 5f));
            IstanbulPopulator.Zone(root, "station_zero_deep", new Vector3(4.5f, -2.5f, 155f), new Vector3(4f, 3f, 4f));

            // Hidden maintenance panel (mission target) - slides down to reveal the passage
            var panelRoot = EditorUtil.Empty("HiddenPanel", gameplay, new Vector3(4.5f, 0f, 136.25f));
            var panel = EditorUtil.Box("Panel", panelRoot.transform, new Vector3(0f, 1.5f, 0f), new Vector3(3f, 3f, 0.4f), a.M("Metro_Wall"));
            panel.layer = EditorUtil.Layer("Interactable");
            var door = panelRoot.AddComponent<SlidingDoor>();
            EditorUtil.SetRef(door, "panel", panel.transform);
            EditorUtil.SetVector3(door, "openOffset", new Vector3(0f, -3.2f, 0f));
            EditorUtil.SetString(door, "openPrompt", "Bakım panelini aç");
            EditorUtil.SetString(door, "missionTargetId", "hidden_panel");
            IstanbulPopulator.Target(panelRoot, "hidden_panel", new Vector3(0f, 1.5f, -0.5f));

            var cps = EditorUtil.Empty("Checkpoints", gameplay).transform;
            IstanbulPopulator.AddCheckpoint(cps, "metro_concourse", new Vector3(0f, 1.5f, 6f), new Vector3(8f, 3f, 2f), 0f);
            IstanbulPopulator.AddCheckpoint(cps, "metro_platform", new Vector3(0f, 1.5f, 34f), new Vector3(6f, 3f, 2f), 0f);
            IstanbulPopulator.AddCheckpoint(cps, "metro_platform_mid", new Vector3(4f, 1.5f, 80f), new Vector3(12f, 3f, 2f), 0f);   // half of the long platform

            var cans = EditorUtil.Empty("Throwables", gameplay).transform;
            foreach (var p in new[]
                     {
                         new Vector3(1f, 0.2f, 40f), new Vector3(1.4f, 0.2f, 40.3f), new Vector3(2.2f, 1.35f, 58f),
                         new Vector3(7.2f, 1.35f, 82f), new Vector3(2.3f, 1.35f, 103f), new Vector3(8.5f, 0.2f, 95f)
                     })
                IstanbulPopulator.Spawn(a.ThrowableCan, cans, p, Quaternion.identity);
        }
    }
}
