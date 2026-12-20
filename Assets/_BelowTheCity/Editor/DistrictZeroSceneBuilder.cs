using System.Collections.Generic;
using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Energy;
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
    /// BTC_DistrictZero — the hidden machine city under Istanbul (missions 4-5).
    ///
    ///                    NORTH DECK (y 8)  node_C console
    ///                         ▲ lift
    ///   WEST ISLAND ══bridge══ CENTRAL PLAZA (core + barrier) ══walkway══ EAST ISLAND
    ///   node_A socket         cell rack, charger, surface lift              node_B (Mender) + 2 Sentinels
    ///                         ▲ walkway
    ///                    ARRIVAL HALL (from the cistern)   — void below: falling = death
    /// </summary>
    internal static class DistrictZeroSceneBuilder
    {
        private static readonly Vector3 CorePos = new Vector3(0f, 0f, 48f);

        public static void Build(BTCAssets a)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneCommon.ResetBudgets(neonLights: 4);
            var rng = new System.Random(2042);

            var env = EditorUtil.Empty("--- ENVIRONMENT ---", null).transform;
            var lighting = EditorUtil.Empty("--- LIGHTING ---", null).transform;
            var gameplay = EditorUtil.Empty("--- GAMEPLAY ---", null).transform;
            var cameras = EditorUtil.Empty("--- CAMERAS ---", null).transform;
            var systems = EditorUtil.Empty("--- SYSTEMS ---", null).transform;

            Lighting(a, lighting);
            Islands(a, env);
            Skyline(a, env, rng);
            EditorUtil.MarkStaticRecursive(env.gameObject);
            NavMeshBaker.Bake(env.gameObject, BTCPaths.Scenes + "/BTC_DistrictZero_NavMesh.asset");

            var cityLights = CityLights(a, gameplay, rng);
            Core(a, gameplay, cityLights);
            var nodes = Nodes(a, gameplay);
            Mechanisms(a, gameplay);
            Robots(a, gameplay);
            LineGuides(gameplay, nodes);
            Transitions(gameplay);

            // ---- Player
            var spawn = EditorUtil.Empty("Spawn_Arrival", gameplay, new Vector3(0f, 0.1f, -6f));
            EditorUtil.SetString(spawn.AddComponent<SpawnPoint>(), "spawnId", "dz_arrival");
            var player = (GameObject)PrefabUtility.InstantiatePrefab(a.Player);
            player.transform.SetParent(gameplay, false);
            player.transform.SetPositionAndRotation(spawn.transform.position, Quaternion.identity);

            var cam = SceneCommon.MainCamera(cameras, spawn.transform.position + new Vector3(0f, 2f, -4f), Quaternion.identity, true);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.01f, 0.02f, 0.03f);
            var switcher = SceneCommon.GameplayCameras(cameras, player.transform.Find("CameraTarget"), player);
            EditorUtil.SetRef(player.GetComponent<DriverModeSwitcher>(), "cameras", switcher);

            GameplayUIBuilder.Build(a, player, new Vector3(0f, 0f, 45f), 75f);

            var spawner = EditorUtil.Empty("PlayerSpawner", systems).AddComponent<PlayerSpawner>();
            EditorUtil.SetRef(spawner, "player", player.GetComponent<PlayerController>());
            EditorUtil.SetRef(spawner, "defaultSpawn", spawn.transform);
            EditorUtil.SetRef(EditorUtil.Empty("DevQuickSave (F5/F9/F3)", systems).AddComponent<BelowTheCity.DevTools.DevQuickSave>(), "player", player.transform);
            _ = nodes;

            ScenePolish.Apply(a);   // PART 4: audio, impulse listeners, loops, water, light budget

            EditorSceneManager.SaveScene(scene, BTCPaths.DistrictZeroScene);
            Debug.Log("[BTC Setup] BTC_DistrictZero built.");
        }

        // ================================================================ lighting

        private static void Lighting(BTCAssets a, Transform parent)
        {
            RenderSettings.skybox = null;
            RenderSettings.sun = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.05f, 0.12f, 0.16f);
            RenderSettings.ambientEquatorColor = new Color(0.08f, 0.07f, 0.06f);
            RenderSettings.ambientGroundColor = new Color(0.02f, 0.02f, 0.03f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.02f, 0.07f, 0.09f);
            RenderSettings.fogDensity = 0.012f;
            var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(BTCPaths.Rendering + "/LS_Istanbul.lighting");
            if (ls != null) Lightmapping.lightingSettings = ls;

            var v = EditorUtil.Empty("GlobalVolume", parent).AddComponent<Volume>();
            v.isGlobal = true;
            v.sharedProfile = a.DistrictVolume;

            // Soft key light from above (the "cavern sky")
            var keyGo = EditorUtil.Empty("CavernKey", parent);
            keyGo.transform.rotation = Quaternion.Euler(60f, 30f, 0f);
            var key = keyGo.AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = new Color(0.35f, 0.7f, 0.8f);
            key.intensity = 0.35f;
            key.shadows = LightShadows.Soft;

            foreach (var (p, c, r) in new[]
                     {
                         (new Vector3(0f, 6f, -2f), new Color(0.3f, 0.9f, 1f), 18f), (new Vector3(-12f, 6f, 30f), new Color(1f, 0.7f, 0.3f), 20f),
                         (new Vector3(12f, 6f, 64f), new Color(0.3f, 0.9f, 1f), 20f), (new Vector3(-46f, 6f, 48f), new Color(1f, 0.6f, 0.25f), 22f),
                         (new Vector3(46f, 6f, 48f), new Color(0.3f, 0.9f, 1f), 22f), (new Vector3(0f, 14f, 86f), new Color(1f, 0.75f, 0.35f), 20f)
                     })
            {
                var l = EditorUtil.Empty("AreaLight", parent, p).AddComponent<Light>();
                l.type = LightType.Point;
                l.color = c;
                l.range = r;
                l.intensity = 3f;
                l.lightmapBakeType = LightmapBakeType.Mixed;
            }
        }

        // ================================================================ walkable geometry (static, NavMesh)

        private static GameObject Slab(BTCAssets a, Transform parent, string name, float x0, float x1, float z0, float z1, float top = 0f, float thickness = 3f)
        {
            return EditorUtil.Box(name, parent, new Vector3((x0 + x1) * 0.5f, top - thickness * 0.5f, (z0 + z1) * 0.5f),
                new Vector3(x1 - x0, thickness, z1 - z0), a.M("DZ_Floor"));
        }

        private static void Rail(BTCAssets a, Transform parent, Vector3 from, Vector3 to)
        {
            Vector3 mid = (from + to) * 0.5f + Vector3.up * 0.55f;
            Vector3 d = to - from;
            var rail = EditorUtil.Box("Railing", parent, mid, new Vector3(0.12f, 1.1f, d.magnitude), a.M("DZ_Metal"), true,
                Quaternion.LookRotation(d.normalized, Vector3.up));
            _ = rail;
            EditorUtil.Box("RailLight", parent, mid + Vector3.up * 0.56f, new Vector3(0.06f, 0.04f, d.magnitude), a.M("Barrier"), false,
                Quaternion.LookRotation(d.normalized, Vector3.up));
        }

        private static void Islands(BTCAssets a, Transform env)
        {
            var root = EditorUtil.Empty("Islands", env).transform;

            // Arrival hall + walkway to the plaza
            Slab(a, root, "Arrival", -12f, 12f, -12f, 12f);
            Slab(a, root, "Walkway_South", -4f, 4f, 12f, 22f);
            Rail(a, root, new Vector3(-4f, 0f, 12f), new Vector3(-4f, 0f, 22f));
            Rail(a, root, new Vector3(4f, 0f, 12f), new Vector3(4f, 0f, 22f));
            for (float x = -9f; x <= 9f; x += 6f)
                foreach (float z in new[] { -9f, 9f })
                    EditorUtil.Cylinder("CisternColumn", root, new Vector3(x, 0f, z), 0.45f, 7f, a.M("Cistern_Stone"));
            EditorUtil.Box("ArrivalBackWall", root, new Vector3(0f, 3.5f, -12.3f), new Vector3(24f, 7f, 0.6f), a.M("Cistern_Stone"));

            // Central plaza
            Slab(a, root, "Plaza", -22f, 22f, 22f, 70f);
            EditorUtil.Cylinder("CoreFloorRing", root, CorePos + Vector3.down * 0.02f, 11f, 0.05f, a.M("DZ_Metal"), false);

            // West island (node_A) across a chasm x -30..-22, crossed by the retractable bridge (gameplay)
            Slab(a, root, "West", -62f, -30f, 30f, 66f);
            Rail(a, root, new Vector3(-22f, 0f, 22f), new Vector3(-22f, 0f, 44f));
            Rail(a, root, new Vector3(-22f, 0f, 52f), new Vector3(-22f, 0f, 70f));
            Rail(a, root, new Vector3(-30f, 0f, 30f), new Vector3(-30f, 0f, 44f));
            Rail(a, root, new Vector3(-30f, 0f, 52f), new Vector3(-30f, 0f, 66f));

            // East island (node_B) via a fixed walkway
            Slab(a, root, "Walkway_East", 22f, 30f, 42f, 50f);
            Slab(a, root, "East", 30f, 62f, 30f, 66f);
            foreach (var p in new[] { new Vector3(38f, 0f, 38f), new Vector3(54f, 0f, 58f), new Vector3(46f, 0f, 36f), new Vector3(36f, 0f, 58f) })
            {
                EditorUtil.Box("MachineBlock", root, p + new Vector3(0f, 1.5f, 0f), new Vector3(3f, 3f, 3f), a.M("DZ_Metal"));
                EditorUtil.Box("MachineStripe", root, p + new Vector3(0f, 2.2f, 0f), new Vector3(3.05f, 0.15f, 3.05f), a.M("DZ_Window_Teal"), false);
            }

            // North deck (y 8) on pillars, reached by the lift at (16, 0, 72.5)
            Slab(a, root, "NorthDeck", -14f, 20f, 76f, 96f, 8f, 1f);
            foreach (var p in new[] { new Vector3(-12f, 0f, 78f), new Vector3(18f, 0f, 78f), new Vector3(-12f, 0f, 94f), new Vector3(18f, 0f, 94f) })
                EditorUtil.Cylinder("Pillar", root, p + Vector3.down * 30f, 0.9f, 37.5f, a.M("DZ_Metal"));
            Rail(a, root, new Vector3(-14f, 8f, 96f), new Vector3(20f, 8f, 96f));
            Rail(a, root, new Vector3(-14f, 8f, 76f), new Vector3(12f, 8f, 76f));
            Rail(a, root, new Vector3(-14f, 8f, 76f), new Vector3(-14f, 8f, 96f));

            // Cavern walls far away + abyss plane (visual only, no collider)
            EditorUtil.Box("Abyss", root, new Vector3(0f, -45f, 40f), new Vector3(500f, 1f, 500f), a.M("DZ_Rock"), false);
            foreach (var (p, s) in new[]
                     {
                         (new Vector3(0f, 20f, 190f), new Vector3(400f, 120f, 10f)), (new Vector3(0f, 20f, -110f), new Vector3(400f, 120f, 10f)),
                         (new Vector3(-180f, 20f, 40f), new Vector3(10f, 120f, 320f)), (new Vector3(180f, 20f, 40f), new Vector3(10f, 120f, 320f)),
                         (new Vector3(0f, 80f, 40f), new Vector3(400f, 4f, 320f))
                     })
            {
                var wall = EditorUtil.Box("CavernWall", root, p, s, a.M("DZ_Rock"), false);
                wall.layer = EditorUtil.Layer("MapHidden");
            }

            // Invisible guard rails at open island edges so players don't fall by accident (except chasm side)
            EditorUtil.Invisible("Edge_South", root, new Vector3(0f, 1.5f, -12.6f), new Vector3(24f, 3f, 0.4f));
        }

        private static void Skyline(BTCAssets a, Transform env, System.Random rng)
        {
            var root = EditorUtil.Empty("DistrictSkyline", env).transform;
            for (int i = 0; i < 70; i++)
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                float radius = 85f + (float)rng.NextDouble() * 70f;
                var pos = CorePos + new Vector3(Mathf.Cos(angle) * radius, -40f, Mathf.Sin(angle) * radius);
                var size = new Vector3(6f + (float)rng.NextDouble() * 10f, 40f + (float)rng.NextDouble() * 70f, 6f + (float)rng.NextDouble() * 10f);
                EditorUtil.Box("Tower", root, pos + Vector3.up * (size.y * 0.5f), size, a.M("DZ_Tower"), false);
            }
            // Floating machinery rings (move in gameplay - see CityLights)
        }

        // ================================================================ city light wave (finale)

        private static CityLightWave CityLights(BTCAssets a, Transform gameplay, System.Random rng)
        {
            var root = EditorUtil.Empty("CityLights (wave on core activation)", gameplay);
            var wave = root.AddComponent<CityLightWave>();
            var origin = EditorUtil.Empty("WaveOrigin", gameplay, CorePos);
            EditorUtil.SetRef(wave, "origin", origin.transform);

            // Window bands placed on the skyline towers' positions (regenerate with the same seed)
            var skyRng = new System.Random(2042);
            for (int i = 0; i < 70; i++)
            {
                float angle = (float)skyRng.NextDouble() * Mathf.PI * 2f;
                float radius = 85f + (float)skyRng.NextDouble() * 70f;
                var pos = CorePos + new Vector3(Mathf.Cos(angle) * radius, -40f, Mathf.Sin(angle) * radius);
                var size = new Vector3(6f + (float)skyRng.NextDouble() * 10f, 40f + (float)skyRng.NextDouble() * 70f, 6f + (float)skyRng.NextDouble() * 10f);
                var group = EditorUtil.Empty("Tower_" + i, root.transform, pos);
                for (float y = 6f; y < size.y - 2f; y += 5f)
                {
                    if (rng.NextDouble() < 0.35) continue;
                    var mat = rng.NextDouble() < 0.6 ? a.M("DZ_Window_Teal") : a.M("DZ_Window_Gold");
                    EditorUtil.Box("Band", group.transform, new Vector3(0f, y, 0f), new Vector3(size.x + 0.1f, 0.8f, size.z + 0.1f), mat, false);
                }
                group.SetActive(false);
            }
            // A few big lights that come on with the wave
            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI / 3f;
                var g = EditorUtil.Empty("WaveLight_" + i, root.transform, CorePos + new Vector3(Mathf.Cos(angle) * 40f, 12f, Mathf.Sin(angle) * 40f));
                var l = g.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = i % 2 == 0 ? new Color(1f, 0.75f, 0.35f) : new Color(0.3f, 0.9f, 1f);
                l.range = 35f;
                l.intensity = 4f;
                l.shadows = LightShadows.None;
                g.SetActive(false);
            }
            return wave;
        }

        // ================================================================ core

        private static void Core(BTCAssets a, Transform gameplay, CityLightWave wave)
        {
            var root = EditorUtil.Empty("EnergyCore", gameplay, CorePos);
            EditorUtil.Cylinder("Base", root.transform, Vector3.zero, 5f, 1.5f, a.M("DZ_Metal"));
            var column = EditorUtil.Cylinder("Column", root.transform, new Vector3(0f, 1.5f, 0f), 1.6f, 22f, a.M("Core_Glow"));
            var rings = new List<Spinner>();
            for (int i = 0; i < 3; i++)
            {
                var pivot = EditorUtil.Empty("RingPivot_" + i, root.transform, new Vector3(0f, 5f + i * 6f, 0f));
                pivot.transform.localRotation = Quaternion.Euler(i * 25f, 0f, i * 15f);
                EditorUtil.Cylinder("Ring", pivot.transform, Vector3.zero, 4.5f - i * 0.6f, 0.35f, a.M("DZ_Window_Gold"), false);
                var sp = pivot.AddComponent<Spinner>();
                EditorUtil.SetVector3(sp, "degreesPerSecond", new Vector3(0f, 25f + i * 15f, 0f));
                rings.Add(sp);
            }
            var lightGo = EditorUtil.Empty("CoreLight", root.transform, new Vector3(0f, 10f, 0f));
            var coreLight = lightGo.AddComponent<Light>();
            coreLight.type = LightType.Point;
            coreLight.range = 40f;
            coreLight.intensity = 5f;
            coreLight.color = new Color(0.3f, 0.9f, 1f);

            // Barrier (gone when all 3 nodes are repaired)
            var barrier = EditorUtil.Empty("Barrier", root.transform);
            for (int i = 0; i < 20; i++)
            {
                float ang = i * Mathf.PI * 2f / 20f;
                var p = new Vector3(Mathf.Cos(ang) * 8.5f, 0f, Mathf.Sin(ang) * 8.5f);
                EditorUtil.Cylinder("Post", barrier.transform, p, 0.15f, 3.5f, a.M("Barrier"), false);
                var seg = EditorUtil.Box("Field", barrier.transform, p + Vector3.up * 1.75f, new Vector3(2.8f, 3.5f, 0.1f), a.M("Barrier"));
                seg.transform.localRotation = Quaternion.Euler(0f, -ang * Mathf.Rad2Deg + 90f, 0f);
                seg.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }

            // Console (inside the ring, facing the arrival)
            var console = EditorUtil.Empty("CoreConsole", root.transform, new Vector3(0f, 0f, -6.5f));
            EditorUtil.Box("Desk", console.transform, new Vector3(0f, 0.6f, 0f), new Vector3(2.2f, 1.2f, 0.8f), a.M("DZ_Metal"));
            EditorUtil.Box("Screen", console.transform, new Vector3(0f, 1.35f, 0.1f), new Vector3(1.8f, 0.6f, 0.08f), a.M("DZ_Window_Gold"), false);
            console.layer = EditorUtil.Layer("Interactable");
            foreach (Transform c in console.transform) c.gameObject.layer = EditorUtil.Layer("Interactable");

            var burst = VFXFactory.Burst("ActivationBurst", root.transform, new Vector3(0f, 12f, 0f), new Color(1f, 0.8f, 0.3f), new Color(0.3f, 1f, 1f), 260);

            var core = console.AddComponent<EnergyCore>();
            EditorUtil.SetRef(core, "barrier", barrier);
            EditorUtil.SetRefs(core, "rings", rings);
            EditorUtil.SetRefs(core, "coreRenderers", new[] { column.GetComponent<Renderer>() });
            EditorUtil.SetRef(core, "coreLight", coreLight);
            EditorUtil.SetRef(core, "activationBurst", burst);
            EditorUtil.SetRef(core, "cityLights", wave);
            IstanbulPopulator.Target(console, "core_console", new Vector3(0f, 1.8f, 0f));
            BTCAssetFactory.AddMapIcon(a, root.transform, "Icon_Objective", 6f, null, false);
        }

        // ================================================================ energy nodes

        private static EnergyNode Node(BTCAssets a, Transform parent, string id, string label, Vector3 pos, NodeRepairMode mode)
        {
            var root = EditorUtil.Empty("EnergyNode_" + id, parent, pos);
            EditorUtil.Box("Pedestal", root.transform, new Vector3(0f, 0.5f, 0f), new Vector3(2.4f, 1f, 2.4f), a.M("DZ_Metal"));
            var core = EditorUtil.Box("NodeCore", root.transform, new Vector3(0f, 2f, 0f), new Vector3(0.9f, 2f, 0.9f), a.M("Node_Core"));
            var l = EditorUtil.Empty("NodeLight", root.transform, new Vector3(0f, 3.2f, 0f)).AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 10f;
            l.intensity = 3.5f;
            l.shadows = LightShadows.None;
            var sparks = VFXFactory.Sparks("FaultSparks", root.transform, new Vector3(0f, 3f, 0f), new Color(1f, 0.55f, 0.15f), true);

            // Power line to the core (visible once repaired)
            var lineGo = EditorUtil.Empty("PowerLine", root.transform);
            var line = lineGo.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 3;
            line.SetPosition(0, pos + Vector3.up * 3f);
            line.SetPosition(1, Vector3.Lerp(pos, CorePos, 0.5f) + Vector3.up * 9f);
            line.SetPosition(2, CorePos + Vector3.up * 12f);
            line.widthMultiplier = 0.25f;
            line.sharedMaterial = a.M("Power_Line");
            line.shadowCastingMode = ShadowCastingMode.Off;

            var repairPoint = EditorUtil.Empty("RepairPoint", root.transform, new Vector3(0f, 0f, -2.2f));

            var node = root.AddComponent<EnergyNode>();
            EditorUtil.SetString(node, "nodeId", id);
            EditorUtil.SetEnumByName(node, "mode", mode.ToString());
            EditorUtil.SetString(node, "displayName", label);
            EditorUtil.SetRef(node, "repairPoint", repairPoint.transform);
            EditorUtil.SetRefs(node, "coreRenderers", new[] { core.GetComponent<Renderer>() });
            EditorUtil.SetRef(node, "nodeLight", l);
            EditorUtil.SetRef(node, "faultSparks", sparks);
            EditorUtil.SetRef(node, "powerLine", line);
            if (mode == NodeRepairMode.Console)
            {
                root.layer = EditorUtil.Layer("Interactable");
                core.layer = EditorUtil.Layer("Interactable");
            }
            IstanbulPopulator.Target(root, id, new Vector3(0f, 3.5f, 0f));
            SceneCommon.NeonSign(a, root.transform, new Vector3(0f, 4.6f, 0f), Vector3.back, label, 1, 3.4f, 0.7f);
            return node;
        }

        private static List<EnergyNode> Nodes(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("EnergyNodes", gameplay).transform;
            var list = new List<EnergyNode>();

            // node_A: cell socket on the west island
            var nodeA = Node(a, root, "node_A", "BATI HATTI", new Vector3(-48f, 0f, 48f), NodeRepairMode.EnergyCell);
            var socketGo = EditorUtil.Box("Socket", nodeA.transform, new Vector3(0f, 1.15f, -1.3f), new Vector3(0.9f, 0.3f, 0.9f), a.M("DZ_Metal"));
            socketGo.layer = EditorUtil.Layer("Interactable");
            var trigger = socketGo.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.6f, 4f, 1.6f);
            trigger.center = new Vector3(0f, 1.5f, 0f);
            var snap = EditorUtil.Empty("Snap", socketGo.transform, new Vector3(0f, 1.5f, 0f));
            var socket = socketGo.AddComponent<EnergySocket>();
            EditorUtil.SetRef(socket, "node", nodeA);
            EditorUtil.SetRef(socket, "snapPoint", snap.transform);
            list.Add(nodeA);

            // node_B: Mender repair on the east island
            list.Add(Node(a, root, "node_B", "DOĞU HATTI", new Vector3(48f, 0f, 48f), NodeRepairMode.Mender));

            // node_C: console on the north deck
            list.Add(Node(a, root, "node_C", "KUZEY HATTI", new Vector3(0f, 8f, 88f), NodeRepairMode.Console));
            return list;
        }

        // ================================================================ bridge, lift, cells, charger

        private static void Mechanisms(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("Mechanisms", gameplay).transform;

            // Retractable bridge over the west chasm (x -30..-22, z 44..52). Retracted = hidden under the plaza edge.
            var bridgeRoot = EditorUtil.Empty("Bridge", root, new Vector3(-26f, 0f, 48f));
            var deck = EditorUtil.Box("Deck", bridgeRoot.transform, new Vector3(0f, -0.27f, 0f), new Vector3(9f, 0.5f, 7f), a.M("DZ_Metal"));
            EditorUtil.Box("Glow", deck.transform, new Vector3(0f, 0.52f, 0f), new Vector3(1f, 0.02f, 0.2f), a.M("Barrier"), false);
            bridgeRoot.transform.localPosition = new Vector3(-17f, 0f, 48f); // retracted position (inside plaza)
            var mover = bridgeRoot.AddComponent<FlagMover>();
            EditorUtil.SetString(mover, "flag", WorldFlags.BridgeExtended);
            EditorUtil.SetVector3(mover, "offsetWhenSet", new Vector3(-9f, 0f, 0f));
            EditorUtil.SetFloat(mover, "speed", 2.5f);

            var leverRoot = EditorUtil.Empty("BridgeLever", root, new Vector3(-19f, 0f, 41f));
            EditorUtil.Box("Post", leverRoot.transform, new Vector3(0f, 0.6f, 0f), new Vector3(0.4f, 1.2f, 0.4f), a.M("DZ_Metal"));
            var handlePivot = EditorUtil.Empty("Handle", leverRoot.transform, new Vector3(0f, 1.2f, 0f));
            EditorUtil.Box("Grip", handlePivot.transform, new Vector3(0f, 0.4f, 0f), new Vector3(0.12f, 0.8f, 0.12f), a.M("Neon_Gold"), false);
            leverRoot.layer = EditorUtil.Layer("Interactable");
            foreach (Transform c in leverRoot.transform) c.gameObject.layer = EditorUtil.Layer("Interactable");
            var lever = leverRoot.AddComponent<Lever>();
            EditorUtil.SetString(lever, "flag", WorldFlags.BridgeExtended);
            EditorUtil.SetString(lever, "prompt", "Köprü kolunu çek");
            EditorUtil.SetRef(lever, "handle", handlePivot.transform);
            SceneCommon.NeonSign(a, leverRoot.transform, new Vector3(0f, 2.6f, 0f), Vector3.back, "KÖPRÜ", 2, 1.8f, 0.5f);

            // Lift to the north deck
            var lift = EditorUtil.Empty("Lift", root, new Vector3(16f, 0f, 73f));
            EditorUtil.Box("Platform", lift.transform, new Vector3(0f, -0.15f, 0f), new Vector3(5.8f, 0.3f, 5.8f), a.M("DZ_Metal"));
            EditorUtil.Box("Stripe", lift.transform, new Vector3(0f, 0.01f, 0f), new Vector3(5f, 0.02f, 0.3f), a.M("DZ_Window_Gold"), false);
            var riderZone = lift.AddComponent<BoxCollider>();
            riderZone.isTrigger = true;
            riderZone.size = new Vector3(5.6f, 2.5f, 5.6f);
            riderZone.center = new Vector3(0f, 1.3f, 0f);
            var platform = lift.AddComponent<MovingPlatform>();
            EditorUtil.SetVector3(platform, "travel", new Vector3(0f, 8f, 0f));
            EditorUtil.SetFloat(platform, "speed", 2f);
            EditorUtil.SetFloat(platform, "waitAtEnds", 1f);
            EditorUtil.SetBool(platform, "waitForRider", true);   // no open shaft while the player walks up to it

            // Energy cells on a rack near the arrival walkway (one spare)
            var rack = EditorUtil.Empty("CellRack", root, new Vector3(-14f, 0f, 26f));
            EditorUtil.Box("Shelf", rack.transform, new Vector3(0f, 0.6f, 0f), new Vector3(3f, 1.2f, 1f), a.M("DZ_Metal"));
            foreach (float x in new[] { -0.7f, 0.7f })
                IstanbulPopulator.Spawn(a.EnergyCellPrefab, rack.transform, rack.transform.position + new Vector3(x, 1.5f, 0f), Quaternion.identity);

            // Mender charging station
            var charger = EditorUtil.Empty("MenderCharger", root, new Vector3(-10f, 0f, 30f));
            EditorUtil.Cylinder("Pad", charger.transform, Vector3.zero, 1.2f, 0.15f, a.M("Barrier"), false);
            EditorUtil.Box("Pylon", charger.transform, new Vector3(0f, 1.25f, 1.4f), new Vector3(0.5f, 2.5f, 0.5f), a.M("DZ_Metal"));

            // Throwable debris (distractions)
            foreach (var p in new[] { new Vector3(28f, 0.2f, 45f), new Vector3(33f, 0.2f, 40f), new Vector3(-8f, 0.2f, 66f) })
                IstanbulPopulator.Spawn(a.ThrowableCan, root, p, Quaternion.identity);

            // Floating machinery (decor, moving)
            for (int i = 0; i < 4; i++)
            {
                var ring = EditorUtil.Empty("FloatingRing_" + i, root, CorePos + new Vector3(Mathf.Cos(i * 1.57f) * 30f, 20f + i * 3f, Mathf.Sin(i * 1.57f) * 30f));
                EditorUtil.Cylinder("Ring", ring.transform, Vector3.zero, 5f, 0.4f, a.M("DZ_Window_Teal"), false);
                var sp = ring.AddComponent<Spinner>();
                EditorUtil.SetVector3(sp, "degreesPerSecond", new Vector3(10f + i * 5f, 0f, 6f));
            }
        }

        // ================================================================ robots

        private static void Robots(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("Robots", gameplay).transform;

            var mender = IstanbulPopulator.Spawn(a.Mender, root, new Vector3(6f, 0f, 4f), Quaternion.Euler(0f, 200f, 0f));
            mender.name = "Mender_M7";
            EditorUtil.SetRef(mender.GetComponent<MenderBrain>(), "chargeStation", root.parent.Find("Mechanisms/MenderCharger"));
            IstanbulPopulator.Target(mender, "mender_wake", new Vector3(0f, 1.8f, 0f));

            // East island guards (always powered)
            var east1 = Sentinel(a, root, "Sentinel_East_1", new[] { new Vector3(34f, 0f, 34f), new Vector3(58f, 0f, 34f), new Vector3(58f, 0f, 44f) }, true);
            var east2 = Sentinel(a, root, "Sentinel_East_2", new[] { new Vector3(58f, 0f, 62f), new Vector3(34f, 0f, 62f), new Vector3(40f, 0f, 52f) }, true);
            _ = east1; _ = east2;

            // Core guards: Offline until 2 energy lines are back ("security reboots")
            var g1 = Sentinel(a, root, "Sentinel_Core_1", new[] { new Vector3(-14f, 0f, 36f), new Vector3(14f, 0f, 36f) }, false);
            var g2 = Sentinel(a, root, "Sentinel_Core_2", new[] { new Vector3(14f, 0f, 62f), new Vector3(-14f, 0f, 62f) }, false);
            var link = EditorUtil.Empty("SecuritySystem (core guards)", root).AddComponent<SentinelPowerLink>();
            EditorUtil.SetRefs(link, "sentinels", new[] { g1, g2 });
            var so = new SerializedObject(link);
            so.FindProperty("poweredWhen.minEnergyNodes").intValue = 2;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SentinelBrain Sentinel(BTCAssets a, Transform parent, string name, Vector3[] route, bool powered)
        {
            var go = IstanbulPopulator.Spawn(a.Sentinel, parent, route[0], Quaternion.identity);
            go.name = name;
            var brain = go.GetComponent<SentinelBrain>();
            var pts = new List<Transform>();
            var r = EditorUtil.Empty(name + "_Route", parent).transform;
            for (int i = 0; i < route.Length; i++) pts.Add(EditorUtil.Empty("P" + i, r, route[i]).transform);
            EditorUtil.SetRefs(brain, "patrolPoints", pts);
            EditorUtil.SetBool(brain, "startPowered", powered);
            EditorUtil.SetBool(brain, "stunnable", true);   // Mender opens their armour code: gunfire shuts them down for a while
            return brain;
        }

        /// <summary>The HUD names the next small step of each energy line (cell, lever, Mender, lift).</summary>
        private static void LineGuides(Transform gameplay, List<EnergyNode> nodes)
        {
            var lever = gameplay.Find("Mechanisms/BridgeLever");
            var lift = gameplay.Find("Mechanisms/Lift");
            var mender = gameplay.Find("Robots/Mender_M7");
            if (lever == null || lift == null || mender == null) Debug.LogWarning("[BTC Setup] District Zero guides: lever, lift or Mender not found.");
            foreach (var node in nodes)
            {
                var guide = node.gameObject.AddComponent<EnergyLineGuide>();
                EditorUtil.SetRef(guide, "lever", lever);
                EditorUtil.SetRef(guide, "lift", lift);
                EditorUtil.SetRef(guide, "mender", mender != null ? mender.GetComponent<MenderBrain>() : null);
            }
        }

        // ================================================================ transitions, checkpoints, zones

        private static void Transitions(Transform gameplay)
        {
            var root = EditorUtil.Empty("Transitions", gameplay).transform;

            // Back to the metro cistern
            var back = EditorUtil.Invisible("Exit_ToMetro", root, new Vector3(0f, 1.5f, -11.3f), new Vector3(6f, 3f, 1f));
            back.GetComponent<BoxCollider>().isTrigger = true;
            var bt = back.AddComponent<SceneTransitionTrigger>();
            EditorUtil.SetString(bt, "targetScene", SceneIds.Metro);
            EditorUtil.SetString(bt, "targetSpawnId", "metro_from_dz");

            // Surface lift (opens after the core wakes)
            var liftPos = new Vector3(14f, 0f, 26f);
            var cage = EditorUtil.Empty("SurfaceLift", root, liftPos);
            var up = EditorUtil.Invisible("Trigger", cage.transform, liftPos + new Vector3(0f, 1.5f, 0f), new Vector3(3f, 3f, 3f));
            up.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            up.GetComponent<BoxCollider>().isTrigger = true;
            var ut = up.AddComponent<SceneTransitionTrigger>();
            EditorUtil.SetString(ut, "targetScene", SceneIds.Istanbul);
            EditorUtil.SetString(ut, "targetSpawnId", "surface_return");
            EditorUtil.SetString(ut, "requiredFlag", WorldFlags.CoreActivated);
            EditorUtil.SetString(ut, "lockedMessage", "Yüzey asansörü kapalı. (Önce çekirdeği uyandır.)");
            IstanbulPopulator.Target(cage, "surface_lift", new Vector3(0f, 2f, 0f));

            var cps = EditorUtil.Empty("Checkpoints", gameplay).transform;
            IstanbulPopulator.AddCheckpoint(cps, "dz_arrival", new Vector3(0f, 1.5f, 4f), new Vector3(8f, 3f, 2f), 0f);
            IstanbulPopulator.AddCheckpoint(cps, "dz_plaza", new Vector3(0f, 1.5f, 24f), new Vector3(8f, 3f, 2f), 0f);
            IstanbulPopulator.AddCheckpoint(cps, "dz_east", new Vector3(25f, 1.5f, 46f), new Vector3(2f, 3f, 8f), 90f);
            IstanbulPopulator.AddCheckpoint(cps, "dz_north", new Vector3(0f, 9.5f, 80f), new Vector3(8f, 3f, 2f), 180f);

            // PART 5: chapter 5 start (in front of the core console) + meltdown escape
            var ch5 = EditorUtil.Empty("Spawn_Chapter5_Plaza", gameplay, new Vector3(0f, 0.1f, 33f));
            EditorUtil.SetString(ch5.AddComponent<SpawnPoint>(), "spawnId", "dz_core_plaza");
            var escape = EditorUtil.Empty("EscapeSequence (core meltdown)", gameplay);
            var alarms = new System.Collections.Generic.List<Light>();
            foreach (var p in new[] { new Vector3(0f, 9f, 48f), new Vector3(-16f, 6f, 30f), new Vector3(16f, 6f, 30f), new Vector3(0f, 6f, 10f), new Vector3(14f, 5f, 26f) })
            {
                var l = EditorUtil.Empty("AlarmLight", escape.transform, p).AddComponent<Light>();
                l.type = LightType.Point; l.color = new Color(1f, 0.08f, 0.05f); l.range = 26f; l.intensity = 6f; l.shadows = LightShadows.None;
                l.enabled = false;
                alarms.Add(l);
            }
            var es = escape.AddComponent<EscapeSequence>();
            EditorUtil.SetRefs(es, "alarmLights", alarms);
        }
    }
}
