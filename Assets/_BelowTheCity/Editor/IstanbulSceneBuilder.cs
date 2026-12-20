using System.Collections.Generic;
using BelowTheCity.DevTools;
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
    /// Builds BTC_Istanbul: a ~210 x 150 m playable district (Karaköy waterfront, Galata hill,
    /// Taksim square, garage, metro entrance) + distant skyline. Deterministic (seeded) so the
    /// scene can be rebuilt identically. All geometry is PLACEHOLDER greybox with PBR colours.
    ///
    /// Layout (top view, +Z = north = Bosphorus):
    ///   z 42..62   ferry pier            | z > 42 water
    ///   z 26..42   promenade (Karaköy)
    ///   z 14..26   coastal road
    ///   z -34..14  blocks | GALATA HILL | neon block | modern block
    ///   z -46..-34 road
    ///   z -105..-46 GARAGE | blocks | TAKSIM SQUARE + METRO | modern block
    ///   N-S avenues at x = -60, 10 (tram), 70
    /// </summary>
    internal static class IstanbulSceneBuilder
    {
        private const float RoadWidth = 12f;
        private static readonly float[] AvenueX = { -60f, 10f, 70f };
        private static readonly float[] StreetZ = { 20f, -40f };
        private static readonly float[] RoadEdgesX = { -66f, -54f, 4f, 16f, 64f, 76f };
        private static readonly float[] RoadEdgesZ = { 14f, -34f, -46f };

        internal enum Style { Historic, Mixed, Modern }

        public static void Build(BTCAssets a)
        {
            if (RealMap.RealMapScene.TryBuild(a)) return;   // PART 7: real OpenStreetMap Istanbul when Map/istanbul.osm exists
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var rng = new System.Random(1453);
            SceneCommon.ResetBudgets(neonLights: 22);

            var env = EditorUtil.Empty("--- ENVIRONMENT ---", null).transform;
            var lighting = EditorUtil.Empty("--- LIGHTING ---", null).transform;
            var gameplay = EditorUtil.Empty("--- GAMEPLAY ---", null).transform;
            var cameras = EditorUtil.Empty("--- CAMERAS ---", null).transform;
            var systems = EditorUtil.Empty("--- SYSTEMS ---", null).transform;

            SceneCommon.SunsetLighting(a, lighting);
            SceneCommon.GlobalVolume(a, lighting);

            GroundAndRoads(a, env);
            Waterfront(a, env, rng);
            GalataHill(a, env, rng);
            TaksimSquare(a, env, rng);
            var (playerSpawn, vanPose, taxiPose) = Garage(a, env, gameplay);

            Block(a, env, rng, -54f, 4f, -105f, -46f, Style.Mixed);
            Block(a, env, rng, 76f, 105f, -105f, -46f, Style.Modern);
            Block(a, env, rng, -105f, -66f, -34f, 14f, Style.Historic);
            Block(a, env, rng, 16f, 64f, -34f, 14f, Style.Mixed);
            Block(a, env, rng, 76f, 105f, -34f, 14f, Style.Modern);

            StreetLamps(a, env);
            ParkedCars(a, env, gameplay, rng);   // PART 8: real drivable cars (PART 6: luxury, physics-enabled)
            SceneCommon.Backdrop(a, env, 7, true, distantBridge: false, keepClearX0: 10f, keepClearX1: 190f);
            // PART 6: drivable bridge to the Asian shore, landmarks
            var dynamicWorld = EditorUtil.Empty("--- WORLD (dynamic, PART 6) ---", null).transform;
            IstanbulScenery.Bridge(a, env, dynamicWorld);
            IstanbulScenery.AsianShore(a, env, gameplay, rng);
            IstanbulScenery.Landmarks(a, env, rng);
            IstanbulScenery.WaterRescueZone(gameplay);
            Boundaries(env);
            Tram(a, gameplay);
            Ferry(a, gameplay);
            Probes(lighting);

            EditorUtil.MarkStaticRecursive(env.gameObject);

            // ---- Player & vehicles (prefab instances)
            var player = (GameObject)PrefabUtility.InstantiatePrefab(a.Player);
            player.transform.SetParent(gameplay, false);
            player.transform.SetPositionAndRotation(playerSpawn.position, playerSpawn.rotation);

            var van = (GameObject)PrefabUtility.InstantiatePrefab(a.Van);
            van.transform.SetParent(gameplay, false);
            van.transform.SetPositionAndRotation(vanPose.pos, vanPose.rot);

            var taxi = (GameObject)PrefabUtility.InstantiatePrefab(a.Taxi);
            taxi.transform.SetParent(gameplay, false);
            taxi.transform.SetPositionAndRotation(taxiPose.pos, taxiPose.rot);

            if (a.Executive != null)   // PART 6: black luxury sedan on the coastal road, free to drive (e.g. to the bridge)
            {
                var exec = (GameObject)PrefabUtility.InstantiatePrefab(a.Executive);
                exec.transform.SetParent(gameplay, false);
                exec.transform.SetPositionAndRotation(new Vector3(-6f, 0.15f, 17.2f), Quaternion.Euler(0f, 90f, 0f));
            }

            // ---- PART 2: NavMesh, civilians, missions, checkpoints
            IstanbulPopulator.Populate(a, env, gameplay, van);

            // ---- Cameras
            var playerCamTarget = player.transform.Find("CameraTarget");
            SceneCommon.MainCamera(cameras, playerSpawn.position + new Vector3(0f, 2f, -4f), playerSpawn.rotation, true);
            var switcher = SceneCommon.GameplayCameras(cameras, playerCamTarget, player);
            EditorUtil.SetRef(player.GetComponent<DriverModeSwitcher>(), "cameras", switcher);

            // ---- UI
            GameplayUIBuilder.Build(a, player, new Vector3(0f, 0f, -30f), 115f);

            // ---- Systems
            var spawner = EditorUtil.Empty("PlayerSpawner", systems).AddComponent<PlayerSpawner>();
            EditorUtil.SetRef(spawner, "player", player.GetComponent<PlayerController>());
            EditorUtil.SetRef(spawner, "defaultSpawn", playerSpawn);
            var dev = EditorUtil.Empty("DevQuickSave (F5/F9)", systems).AddComponent<DevQuickSave>();
            EditorUtil.SetRef(dev, "player", player.transform);

            ScenePolish.Apply(a);   // PART 4: audio, impulse listeners, loops, water, light budget
            MinimapBaker.BakeActiveScene("Minimap_Istanbul");   // PART 10: readable street map

            EditorSceneManager.SaveScene(scene, BTCPaths.IstanbulScene);
            Debug.Log("[BTC Setup] BTC_Istanbul built. Next: bake lighting (Window > Rendering > Lighting > Generate Lighting).");
        }

        // ================================================================ ground, roads

        private static void GroundAndRoads(BTCAssets a, Transform env)
        {
            var root = EditorUtil.Empty("Ground_Roads", env).transform;
            var ground = EditorUtil.Box("Ground", root, new Vector3(0f, -0.5f, -31.5f), new Vector3(220f, 1f, 147f), a.M("Sidewalk"));
            ground.layer = EditorUtil.Layer("Ground");

            foreach (float z in StreetZ)
            {
                EditorUtil.Box("Road_EW", root, new Vector3(0f, 0.01f, z), new Vector3(212f, 0.02f, RoadWidth), a.M("Asphalt_Wet"), false);
                for (float x = -102f; x < 102f; x += 7f)
                    EditorUtil.Box("Marking", root, new Vector3(x, 0.025f, z), new Vector3(3f, 0.01f, 0.18f), a.M("Road_Marking"), false);
            }
            foreach (float x in AvenueX)
            {
                EditorUtil.Box("Road_NS", root, new Vector3(x, 0.012f, -45.5f), new Vector3(RoadWidth, 0.02f, 119f), a.M("Asphalt_Wet"), false);
                for (float z = -102f; z < 12f; z += 7f)
                {
                    if (Mathf.Abs(z + 40f) < 7f) continue; // keep intersection clear
                    EditorUtil.Box("Marking", root, new Vector3(x, 0.027f, z), new Vector3(0.18f, 0.01f, 3f), a.M("Road_Marking"), false);
                }
            }
            // Streets as a NavMesh area of their own: cars and the driving route prefer them
            EditorUtil.EnsureNavArea(BelowTheCity.World.RoadNav.RoadArea, "Road");
            foreach (float z in StreetZ) RoadArea(root, new Vector3(0f, 0f, z), new Vector3(212f, 1.2f, RoadWidth));
            foreach (float x in AvenueX) RoadArea(root, new Vector3(x, 0f, -45.5f), new Vector3(RoadWidth, 1.2f, 119f));
            // Tram rails on the middle avenue
            foreach (float rx in new[] { 9.3f, 10.7f })
                EditorUtil.Box("TramRail", root, new Vector3(rx, 0.03f, -44f), new Vector3(0.08f, 0.03f, 116f), a.M("Metal_Dark"), false);
        }

        private static void RoadArea(Transform parent, Vector3 center, Vector3 size)
        {
            var volume = EditorUtil.Empty("RoadArea", parent, center).AddComponent<Unity.AI.Navigation.NavMeshModifierVolume>();
            volume.center = Vector3.zero;
            volume.size = size;
            volume.area = BelowTheCity.World.RoadNav.RoadArea;
        }

        internal static void Slab(BTCAssets a, Transform parent, float x0, float x1, float z0, float z1, string mat = "Sidewalk")
        {
            EditorUtil.Box("Slab", parent, new Vector3((x0 + x1) * 0.5f, 0.075f, (z0 + z1) * 0.5f),
                new Vector3(x1 - x0, 0.15f, z1 - z0), a.M(mat));
        }

        // ================================================================ waterfront

        private static void Waterfront(BTCAssets a, Transform env, System.Random rng)
        {
            var root = EditorUtil.Empty("Karakoy_Waterfront", env).transform;
            Slab(a, root, -105f, 105f, 26f, 42f, "Quay_Stone");
            EditorUtil.Box("QuayWall", root, new Vector3(0f, -0.8f, 42.5f), new Vector3(212f, 1.7f, 1f), a.M("Quay_Stone"));

            // Sea wall with a gap for the pier (x -24..-16)
            // PART 6: second gap where the bridge ramp leaves the promenade
            foreach (var (x0, x1) in new[] { (-105f, -24f), (-16f, IstanbulScenery.SeaWallGapX0), (IstanbulScenery.SeaWallGapX1, 105f) })
            {
                float cx = (x0 + x1) * 0.5f, w = x1 - x0;
                EditorUtil.Box("SeaWall", root, new Vector3(cx, 0.55f, 41.8f), new Vector3(w, 0.8f, 0.4f), a.M("Quay_Stone"));
                EditorUtil.Box("Railing", root, new Vector3(cx, 1.05f, 41.8f), new Vector3(w, 0.06f, 0.06f), a.M("Metal_Dark"), false);
                EditorUtil.Invisible("SeaWall_Blocker", root, new Vector3(cx, 2.5f, 42f), new Vector3(w, 5f, 0.6f));
            }

            // Ferry pier
            EditorUtil.Box("FerryPier", root, new Vector3(-20f, -0.05f, 52f), new Vector3(8f, 0.4f, 20f), a.M("Quay_Stone"));
            foreach (float px in new[] { -24f, -16f })
            {
                EditorUtil.Box("PierRail", root, new Vector3(px, 0.65f, 52f), new Vector3(0.1f, 1f, 20f), a.M("Metal_Dark"));
                EditorUtil.Invisible("PierBlocker", root, new Vector3(px, 2.5f, 52f), new Vector3(0.5f, 5f, 20f));
            }
            EditorUtil.Box("PierEndRail", root, new Vector3(-20f, 0.65f, 62f), new Vector3(8f, 1f, 0.1f), a.M("Metal_Dark"));
            EditorUtil.Invisible("PierEndBlocker", root, new Vector3(-20f, 2.5f, 62.2f), new Vector3(8f, 5f, 0.5f));

            // Iskele arch facing the city
            foreach (float px in new[] { -24.2f, -15.8f })
                EditorUtil.Box("ArchPost", root, new Vector3(px, 2.6f, 42.6f), new Vector3(0.5f, 5f, 0.5f), a.M("Metal_Dark"));
            SceneCommon.NeonSign(a, root, new Vector3(-20f, 5.4f, 42.4f), Vector3.back, "KARAKÖY İSKELESİ", 1, 8.6f, 1.3f);

            // Palms, benches
            for (float x = -96f; x <= 96f; x += 12f)
            {
                if (Mathf.Abs(x + 20f) < 8f || Mathf.Abs(x + 6f - IstanbulScenery.BridgeX) < 10f || Mathf.Abs(x - IstanbulScenery.BridgeX) < 10f) continue;
                SceneCommon.Palm(a, root, new Vector3(x, 0.15f, 35.5f), rng);
                EditorUtil.Box("Bench", root, new Vector3(x + 6f, 0.4f, 39.5f), new Vector3(2f, 0.5f, 0.6f), a.M("Palm_Trunk"));
            }

            // Balık ekmek boat (static set dressing)
            var boat = EditorUtil.Empty("BalikEkmek_Boat", root, new Vector3(42f, 0f, 47f)).transform;
            EditorUtil.Box("Hull", boat, new Vector3(0f, -1.0f, 0f), new Vector3(4.5f, 1.4f, 12f), a.M("Awning_Red"));
            EditorUtil.Box("Cabin", boat, new Vector3(0f, 0.6f, 0f), new Vector3(4f, 1.8f, 6f), a.M("Ferry_White"));
            SceneCommon.NeonSign(a, boat, new Vector3(0f, 2.0f, -3.1f), Vector3.back, "BALIK EKMEK", 2, 3.8f, 0.9f);
        }

        // ================================================================ Galata hill (slopes + steps)

        internal static void GalataHill(BTCAssets a, Transform env, System.Random rng)
        {
            var root = EditorUtil.Empty("Galata_Hill", env).transform;
            Slab(a, root, -54f, 4f, -34f, 14f);

            const float h = 2.5f;
            EditorUtil.Box("Plaza", root, new Vector3(-25f, h * 0.5f, -9f), new Vector3(38f, h, 30f), a.M("Cobblestone"));
            Ramp(a, root, "Ramp_South", new Vector3(-25f, 0.15f, -34f), new Vector3(-25f, h, -24f), 10f);
            Ramp(a, root, "Ramp_East", new Vector3(4f, 0.15f, -9f), new Vector3(-6f, h, -9f), 10f);

            // West stairs: 10 steps x 0.25 m (CharacterController stepOffset = 0.35)
            for (int i = 0; i < 10; i++)
            {
                float top = 0.25f * (i + 1);
                float x0 = -54f + i, x1 = -44f;
                EditorUtil.Box("Step", root, new Vector3((x0 + x1) * 0.5f, top * 0.5f, -9f), new Vector3(x1 - x0, top, 10f), a.M("Quay_Stone"));
            }

            SceneCommon.GalataTower(a, root, new Vector3(-25f, h, -9f));
            SceneCommon.NeonSign(a, root, new Vector3(-25f, 1.3f, 6.1f), Vector3.forward, "GALATA", 3, 6f, 1.2f);

            // Small cafés between the plaza and the coastal road
            for (int i = 0; i < 4; i++)
            {
                float cx = -46f + i * 12f;
                var size = new Vector3(9f, 4f + (float)rng.NextDouble() * 3f, 6f);
                var b = EditorUtil.Box("Cafe", root, new Vector3(cx, 0.15f + size.y * 0.5f, 10f), size, a.M(i % 2 == 0 ? "Facade_Cream" : "Facade_Pink"));
                EditorUtil.Box("Awning", root, new Vector3(cx, 2.9f, 13.4f), new Vector3(size.x - 1f, 0.1f, 1.6f), a.M(i % 2 == 0 ? "Awning_Red" : "Awning_Green"), false)
                    .transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);
                SceneCommon.NeonSign(a, root, new Vector3(cx, 3.6f, 13.05f), Vector3.forward, SceneCommon.NeonTexts[(i * 5) % SceneCommon.NeonTexts.Length], i, 4f, 0.8f);
                _ = b;
            }
        }

        private static void Ramp(BTCAssets a, Transform parent, string name, Vector3 low, Vector3 high, float width)
        {
            const float thickness = 0.4f;
            Vector3 dir = high - low;
            var rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            Vector3 center = (low + high) * 0.5f - rot * Vector3.up * (thickness * 0.5f);
            EditorUtil.Box(name, parent, center, new Vector3(width, thickness, dir.magnitude + 0.6f), a.M("Cobblestone"), true, rot);
        }

        // ================================================================ Taksim

        internal static void TaksimSquare(BTCAssets a, Transform env, System.Random rng)
        {
            var root = EditorUtil.Empty("Taksim_Square", env).transform;
            Slab(a, root, 16f, 64f, -105f, -46f, "Cobblestone");

            // Generic monument (original design)
            EditorUtil.Box("Monument_Plinth", root, new Vector3(40f, 0.75f, -76f), new Vector3(8f, 1.2f, 8f), a.M("Quay_Stone"));
            EditorUtil.Box("Monument_Column", root, new Vector3(40f, 5.85f, -76f), new Vector3(2.2f, 9f, 2.2f), a.M("Galata_Stone"));
            EditorUtil.Box("Monument_Cap", root, new Vector3(40f, 10.5f, -76f), new Vector3(2.6f, 0.3f, 2.6f), a.M("Neon_Gold"), false);

            foreach (var p in new[] { new Vector3(28f, 0f, -64f), new Vector3(52f, 0f, -64f), new Vector3(28f, 0f, -88f), new Vector3(52f, 0f, -88f) })
            {
                EditorUtil.Box("Planter", root, p + new Vector3(0f, 0.45f, 0f), new Vector3(3f, 0.6f, 3f), a.M("Concrete"));
                SceneCommon.Palm(a, root, p + new Vector3(0f, 0.75f, 0f), rng);
            }

            // Back row of tall buildings facing the square
            for (int i = 0; i < 4; i++)
            {
                float cx = 22f + i * 12f;
                var size = new Vector3(11f, 22f + (float)rng.NextDouble() * 14f, 11f);
                EditorUtil.Box("Building", root, new Vector3(cx, 0.15f + size.y * 0.5f, -98.5f), size, a.M(i % 2 == 0 ? "Facade_Stone" : "Facade_Teal"));
                SceneCommon.WindowBands(a, root, new Vector3(cx, 0.15f, -98.5f), size, rng, 0.6f);
            }
            SceneCommon.NeonSign(a, root, new Vector3(40f, 12f, -92.9f), Vector3.forward, "TAKSİM MEYDANI", 0, 12f, 1.8f);

            // Metro entrance (PART 2 trigger lives on MetroEntrance_Trigger)
            var metro = EditorUtil.Empty("MetroEntrance_Taksim", root, new Vector3(57f, 0.15f, -55f)).transform;
            EditorUtil.Box("Pit_Dark", metro, new Vector3(0f, 0.01f, 0f), new Vector3(4f, 0.02f, 6f), a.M("Backdrop_Silhouette"), false);
            EditorUtil.Box("Wall_L", metro, new Vector3(-2.2f, 0.55f, 0f), new Vector3(0.3f, 1.1f, 6.4f), a.M("Concrete"));
            EditorUtil.Box("Wall_R", metro, new Vector3(2.2f, 0.55f, 0f), new Vector3(0.3f, 1.1f, 6.4f), a.M("Concrete"));
            EditorUtil.Box("Wall_Back", metro, new Vector3(0f, 0.55f, -3.1f), new Vector3(4.7f, 1.1f, 0.3f), a.M("Concrete"));
            foreach (var p in new[] { new Vector3(-2.2f, 0f, -3f), new Vector3(2.2f, 0f, -3f), new Vector3(-2.2f, 0f, 3f), new Vector3(2.2f, 0f, 3f) })
                EditorUtil.Cylinder("Post", metro, p, 0.08f, 3f, a.M("Metal_Dark"));
            EditorUtil.Box("Canopy", metro, new Vector3(0f, 3.05f, 0f), new Vector3(5f, 0.15f, 7f), a.M("Glass_Dark"));
            EditorUtil.Cylinder("SignPost", metro, new Vector3(3.2f, 0f, 3.2f), 0.07f, 3.5f, a.M("Metal_Dark"));
            SceneCommon.NeonSign(a, metro, new Vector3(3.2f, 3.9f, 3.2f), Vector3.forward, "M  METRO", 1, 2.6f, 0.9f);
            var trigger = EditorUtil.Invisible("MetroEntrance_Trigger", metro, new Vector3(0f, 1f, 0f), new Vector3(3.6f, 2f, 5.4f));
            trigger.GetComponent<BoxCollider>().isTrigger = true;
        }

        // ================================================================ garage (spawn)

        internal static (Transform spawn, (Vector3 pos, Quaternion rot) van, (Vector3 pos, Quaternion rot) taxi)
            Garage(BTCAssets a, Transform env, Transform gameplay)
        {
            var root = EditorUtil.Empty("Karakoy_Garage", env).transform;
            Slab(a, root, -105f, -66f, -105f, -46f);

            var m = a.M("Concrete");
            EditorUtil.Box("Floor", root, new Vector3(-86f, 0.2f, -81f), new Vector3(28f, 0.1f, 38f), a.M("Asphalt_Wet"), false);
            EditorUtil.Box("Wall_Back", root, new Vector3(-86f, 2.65f, -100f), new Vector3(28f, 5f, 0.5f), m);
            EditorUtil.Box("Wall_West", root, new Vector3(-100f, 2.65f, -81f), new Vector3(0.5f, 5f, 38f), m);
            EditorUtil.Box("Wall_East", root, new Vector3(-72f, 2.65f, -81f), new Vector3(0.5f, 5f, 38f), m);
            EditorUtil.Box("Lintel", root, new Vector3(-86f, 4.55f, -62f), new Vector3(28f, 1.2f, 0.5f), m);
            EditorUtil.Box("Roof", root, new Vector3(-86f, 5.35f, -81f), new Vector3(29f, 0.4f, 39f), a.M("Roof_Dark"));
            SceneCommon.NeonSign(a, root, new Vector3(-86f, 4.55f, -61.7f), Vector3.forward, "KARAKÖY GARAJ", 2, 9f, 1.1f);

            for (int i = 0; i < 3; i++)
            {
                var lgo = EditorUtil.Empty("GarageLight", root, new Vector3(-86f, 4.8f, -70f - i * 11f));
                var l = lgo.AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 14f;
                l.intensity = 2.2f;
                l.color = i == 1 ? new Color(0.6f, 0.9f, 1f) : new Color(1f, 0.85f, 0.65f);
                l.lightmapBakeType = LightmapBakeType.Mixed;
                EditorUtil.Box("Tube", root, new Vector3(-86f, 5.1f, -70f - i * 11f), new Vector3(3f, 0.08f, 0.2f), a.M("Lamp_Head"), false);
            }
            // Workbench props (physics props come in PART 3)
            EditorUtil.Box("Workbench", root, new Vector3(-98.5f, 0.7f, -88f), new Vector3(1.6f, 1f, 6f), a.M("Palm_Trunk"));
            EditorUtil.Box("Shelf", root, new Vector3(-98.8f, 1.5f, -76f), new Vector3(1f, 2.6f, 5f), a.M("Metal_Dark"));

            var spawn = EditorUtil.Empty("PlayerSpawn_Garage", gameplay, new Vector3(-80f, 0.3f, -66f));
            spawn.transform.rotation = Quaternion.Euler(0f, 200f, 0f); // looking at the van

            return (spawn.transform,
                (new Vector3(-84f, 0.35f, -78f), Quaternion.identity),
                (new Vector3(-93f, 0.35f, -78f), Quaternion.identity));
        }

        // ================================================================ generic city blocks

        internal static void Block(BTCAssets a, Transform env, System.Random rng, float x0, float x1, float z0, float z1, Style style)
        {
            var root = EditorUtil.Empty($"Block_{style}_{x0:0}_{z0:0}", env).transform;
            Slab(a, root, x0, x1, z0, z1);
            const float margin = 2.5f, alley = 2.5f;

            for (float x = x0 + margin; x < x1 - margin - 6f;)
            {
                float lw = Mathf.Min(10f + (float)rng.NextDouble() * 7f, x1 - margin - x);
                if (lw < 6f) break;
                for (float z = z0 + margin; z < z1 - margin - 6f;)
                {
                    float ld = Mathf.Min(11f + (float)rng.NextDouble() * 8f, z1 - margin - z);
                    if (ld < 6f) break;
                    Building(a, root, rng, new Vector3(x + lw * 0.5f, 0.15f, z + ld * 0.5f), lw, ld, style);
                    z += ld + alley;
                }
                x += lw + alley;
            }
        }

        private static void Building(BTCAssets a, Transform parent, System.Random rng, Vector3 basePos, float w, float d, Style style)
        {
            float r = (float)rng.NextDouble();
            float h;
            string mat;
            bool facades = BTCAssetFactory.HasFacades;   // PART 6: realistic textured facades
            switch (style)
            {
                case Style.Historic:
                    h = 9f + r * 13f;
                    mat = new[] { "Facade_Stone", "Facade_Pink", "Facade_Cream", "Facade_Brick" }[rng.Next(4)];
                    break;
                case Style.Modern:
                    h = 26f + r * 46f;
                    mat = rng.NextDouble() < 0.6 ? "Glass_Tower" : facades ? "Apt_Gray" : "Facade_Teal";
                    break;
                default:
                    h = 13f + r * 22f;
                    mat = facades && rng.NextDouble() < 0.6
                        ? new[] { "Apt_Cream", "Apt_Gray", "Apt_Sand", "Apt_Mint" }[rng.Next(4)]
                        : new[] { "Facade_Stone", "Facade_Pink", "Facade_Cream", "Facade_Teal", "Facade_Brick" }[rng.Next(5)];
                    break;
            }
            // Whole floors (+ a parapet) so the top row of windows is never cut in half.
            if (facades) h = Mathf.Max(2, Mathf.Round(h / BTCAssetFactory.FloorHeight)) * BTCAssetFactory.FloorHeight + 0.6f;

            var size = new Vector3(w, h, d);
            var b = EditorUtil.Box("Building", parent, basePos + Vector3.up * (h * 0.5f), size, a.M(mat));
            EditorUtil.Box("RoofCap", b.transform.parent, basePos + Vector3.up * (h + 0.2f), new Vector3(w + 0.4f, 0.4f, d + 0.4f), a.M("Roof_Dark"), false);
            if (!facades) SceneCommon.WindowBands(a, parent, basePos, size, rng, style == Style.Modern ? 0.75f : 0.5f);
            if (rng.NextDouble() < 0.35)
                EditorUtil.Box("RoofUnit", parent, basePos + new Vector3(((float)rng.NextDouble() - 0.5f) * w * 0.5f, h + 0.9f, 0f), new Vector3(2f, 1.4f, 2f), a.M("Metal_Dark"), false);

            // Shop fronts on faces that look at a road
            var faces = new List<(Vector3 normal, float edge, float half)>
            {
                (Vector3.forward, basePos.z + d * 0.5f, w * 0.5f),
                (Vector3.back, basePos.z - d * 0.5f, w * 0.5f),
                (Vector3.right, basePos.x + w * 0.5f, d * 0.5f),
                (Vector3.left, basePos.x - w * 0.5f, d * 0.5f)
            };
            var roadFaces = new List<(Vector3 normal, Vector3 point, float halfWidth)>();
            foreach (var (n, edge, half) in faces)
            {
                if (!NearRoad(edge, n)) continue;
                Vector3 facePoint = new Vector3(n.x != 0 ? edge : basePos.x, basePos.y, n.z != 0 ? edge : basePos.z);
                roadFaces.Add((n, facePoint, half));
                facePoint.y = 0f;
                if (rng.NextDouble() < 0.55)
                {
                    var awningMat = rng.NextDouble() < 0.5 ? "Awning_Red" : "Awning_Green";
                    var aw = EditorUtil.Box("Awning", parent, facePoint + n * 0.8f + Vector3.up * 3.0f,
                        new Vector3(Mathf.Min(half * 2f - 1f, 8f), 0.1f, 1.6f), a.M(awningMat), false,
                        Quaternion.LookRotation(n) * Quaternion.Euler(-12f, 0f, 0f));
                    _ = aw;
                }
                if (rng.NextDouble() < 0.4)
                {
                    string text = SceneCommon.NeonTexts[rng.Next(SceneCommon.NeonTexts.Length)];
                    float sw = Mathf.Min(half * 2f - 1.5f, 5f);
                    if (sw > 2.5f)
                        SceneCommon.NeonSign(a, parent, facePoint + n * 0.12f + Vector3.up * (4.2f + (float)rng.NextDouble() * 2f), n, text, rng.Next(4), sw, 1f);
                }
            }
            if (facades) IstanbulScenery.DressBuilding(a, parent, rng, basePos, size, a.M(mat), style, roadFaces);   // PART 6
        }

        /// <summary>True if a road edge lies just in front of a building face (within 4.5 m along its normal).</summary>
        private static bool NearRoad(float edgeCoord, Vector3 normal)
        {
            float[] edges = normal.x != 0f ? RoadEdgesX : RoadEdgesZ;
            float sign = normal.x + normal.z;
            foreach (float e in edges)
                if (Mathf.Abs(edgeCoord - e) < 4.5f && Mathf.Sign(e - edgeCoord) == Mathf.Sign(sign)) return true;
            return false;
        }

        // ================================================================ lamps, cars, boundaries

        private static void StreetLamps(BTCAssets a, Transform env)
        {
            var root = EditorUtil.Empty("StreetLamps", env).transform;
            for (float x = -96f; x <= 96f; x += 16f) SceneCommon.StreetLamp(a, root, new Vector3(x, 0.15f, 26.8f), Vector3.back);
            for (float x = -88f; x <= 96f; x += 32f) SceneCommon.StreetLamp(a, root, new Vector3(x, 0.15f, 13.2f), Vector3.forward);
            for (float z = -96f; z <= 8f; z += 20f) SceneCommon.StreetLamp(a, root, new Vector3(16.8f, 0.15f, z), Vector3.left);
        }

        private static void ParkedCars(BTCAssets a, Transform env, Transform gameplay, System.Random rng)
        {
            var spots = new[]
            {
                new Vector3(-64.5f, 0f, -20f), new Vector3(-64.5f, 0f, -8f), new Vector3(-55.5f, 0f, -70f),
                new Vector3(74.5f, 0f, -15f), new Vector3(65.5f, 0f, -80f), new Vector3(30f, 0f, 16.5f),
                new Vector3(55f, 0f, 16.5f), new Vector3(-35f, 0f, -43.5f), new Vector3(-40f, 0f, 16.5f),
                new Vector3(-55.5f, 0f, -90f), new Vector3(74.5f, 0f, 2f)
            };
            if (a.ParkedCars != null && a.ParkedCars.Length > 0)
            {
                // PART 8: every parked car is a real vehicle - walk up, press F, drive away
                var drivable = EditorUtil.Empty("ParkedCars_Drivable", gameplay).transform;
                foreach (var s in spots)
                {
                    bool alongX = Mathf.Abs(s.z - 16.5f) < 0.1f || Mathf.Abs(s.z + 43.5f) < 0.1f;
                    float yaw = (alongX ? 90f : 0f) + (rng.Next(2) == 0 ? 0f : 180f);
                    BTCAssetFactory.SpawnParkedCar(a, drivable, s + Vector3.up * 0.15f, yaw, rng);
                }
                return;
            }
            if (BTCAssetFactory.HasLuxCars)
            {
                // Not under env: env gets marked static, these get pushed around and dented.
                var dyn = EditorUtil.Empty("ParkedCars_Physics", null).transform;
                int i = 0;
                foreach (var s in spots)
                {
                    bool alongX = Mathf.Abs(s.z - 16.5f) < 0.1f || Mathf.Abs(s.z + 43.5f) < 0.1f;
                    float yaw = (alongX ? 90f : 0f) + (rng.Next(2) == 0 ? 0f : 180f);
                    bool van = i++ % 4 == 3;
                    var parked = BTCAssetFactory.CreateParkedLuxCar(a, dyn, s + Vector3.up * 0.02f, yaw, van, BTCAssetFactory.RandomLuxPaint(a, rng),
                        a.M("Car_Chrome"), BTCAssetFactory.RandomUnderglow(a, rng));
                    if (parked != null) BelowTheCity.World.RoadNav.AddParkedCar(parked);
                }
                return;
            }

            var root = EditorUtil.Empty("ParkedCars_Static", env).transform;
            string[] mats = { "Vehicle_Red", "Vehicle_Blue", "Vehicle_White", "Vehicle_Taxi" };
            foreach (var s in spots)
            {
                bool alongX = Mathf.Abs(s.z - 16.5f) < 0.1f || Mathf.Abs(s.z + 43.5f) < 0.1f;
                var car = EditorUtil.Empty("ParkedCar", root, s).transform;
                car.rotation = Quaternion.Euler(0f, alongX ? 90f : 0f, 0f);
                var mat = a.M(mats[rng.Next(mats.Length)]);
                EditorUtil.Box("Body", car, new Vector3(0f, 0.75f, 0f), new Vector3(1.8f, 0.9f, 4.2f), mat);
                EditorUtil.Box("Cabin", car, new Vector3(0f, 1.45f, -0.2f), new Vector3(1.6f, 0.55f, 2.2f), a.M("Glass_Dark"), false);
            }
        }

        private static void Boundaries(Transform env)
        {
            var root = EditorUtil.Empty("Boundaries_Invisible", env).transform;
            EditorUtil.Invisible("West", root, new Vector3(-106f, 6f, -31f), new Vector3(1f, 14f, 150f));
            EditorUtil.Invisible("East", root, new Vector3(106f, 6f, -31f), new Vector3(1f, 14f, 150f));
            EditorUtil.Invisible("South", root, new Vector3(0f, 6f, -106f), new Vector3(214f, 14f, 1f));
        }

        // ================================================================ moving ambience (not static)

        private static void Tram(BTCAssets a, Transform gameplay)
        {
            var route = EditorUtil.Empty("TramRoute", gameplay).transform;
            var wpA = EditorUtil.Empty("WP_Taksim", route, new Vector3(10f, 0.05f, -96f)).transform;
            var wpB = EditorUtil.Empty("WP_Karakoy", route, new Vector3(10f, 0.05f, 6f)).transform;

            var tram = EditorUtil.Empty("Tram_Nostalgic", gameplay, wpA.position).transform;
            EditorUtil.Box("Body", tram, new Vector3(0f, 1.9f, 0f), new Vector3(2.5f, 2.9f, 11f), a.M("Tram_Red"));
            EditorUtil.Box("WindowBand", tram, new Vector3(0f, 2.3f, 0f), new Vector3(2.56f, 0.8f, 10f), a.M("Window_Warm"), false);
            EditorUtil.Box("Roof", tram, new Vector3(0f, 3.45f, 0f), new Vector3(2.3f, 0.2f, 10.6f), a.M("Ferry_White"), false);
            EditorUtil.Cylinder("Pantograph", tram, new Vector3(0f, 3.5f, 0f), 0.05f, 1.2f, a.M("Metal_Dark"), false);
            var mover = tram.gameObject.AddComponent<WaypointLoopMover>();
            EditorUtil.SetRefs(mover, "waypoints", new[] { wpA, wpB });
            EditorUtil.SetFloat(mover, "speed", 5f);
            EditorUtil.SetBool(mover, "pingPong", true);
            EditorUtil.SetFloat(mover, "waitAtWaypoint", 5f);
        }

        private static void Ferry(BTCAssets a, Transform gameplay)
        {
            var route = EditorUtil.Empty("FerryRoute", gameplay).transform;
            var points = new[]
            {
                // PART 6: passes under the bridge's main span (deck 14 m), clear of the ramp piers
                new Vector3(-20f, -1.3f, 72f), new Vector3(-20f, -1.3f, 150f), new Vector3(40f, -1.3f, 300f),
                new Vector3(170f, -1.3f, 330f), new Vector3(60f, -1.3f, 250f)
            };
            var wps = new List<Transform>();
            for (int i = 0; i < points.Length; i++) wps.Add(EditorUtil.Empty("WP_" + i, route, points[i]).transform);

            var ferry = EditorUtil.Empty("Ferry_Vapur", gameplay, points[0]).transform;
            EditorUtil.Box("Hull", ferry, new Vector3(0f, 0.3f, 0f), new Vector3(6f, 1.6f, 18f), a.M("Ferry_Hull"));
            EditorUtil.Box("Deck1", ferry, new Vector3(0f, 2.1f, 0f), new Vector3(5.6f, 2f, 14f), a.M("Ferry_White"));
            EditorUtil.Box("Deck1_Windows", ferry, new Vector3(0f, 2.3f, 0f), new Vector3(5.66f, 0.7f, 13f), a.M("Window_Warm"), false);
            EditorUtil.Box("Deck2", ferry, new Vector3(0f, 3.7f, 1f), new Vector3(4.6f, 1.2f, 7f), a.M("Ferry_White"));
            EditorUtil.Cylinder("Funnel", ferry, new Vector3(0f, 4.3f, -1.5f), 0.6f, 2.2f, a.M("Ferry_Hull"), false);
            var mover = ferry.gameObject.AddComponent<WaypointLoopMover>();
            EditorUtil.SetRefs(mover, "waypoints", wps);
            EditorUtil.SetFloat(mover, "speed", 6f);
            EditorUtil.SetFloat(mover, "turnSpeed", 20f);
            EditorUtil.SetFloat(mover, "waitAtWaypoint", 0.5f);
        }

        // ================================================================ probes

        private static void Probes(Transform lighting)
        {
            foreach (var (name, center, size) in new[]
                     {
                         ("ReflectionProbe_Waterfront", new Vector3(0f, 8f, 26f), new Vector3(220f, 40f, 60f)),
                         ("ReflectionProbe_Inland", new Vector3(0f, 12f, -50f), new Vector3(220f, 60f, 115f))
                     })
            {
                var go = EditorUtil.Empty(name, lighting, center);
                var p = go.AddComponent<ReflectionProbe>();
                p.mode = ReflectionProbeMode.Baked;
                p.size = size;
                p.boxProjection = true;
                p.resolution = 256;
            }

            var lpGo = EditorUtil.Empty("LightProbes", lighting);
            var group = lpGo.AddComponent<LightProbeGroup>();
            var positions = new List<Vector3>();
            for (float x = -100f; x <= 100f; x += 20f)
                for (float z = -100f; z <= 40f; z += 20f)
                {
                    positions.Add(new Vector3(x, 1.2f, z));
                    positions.Add(new Vector3(x, 6f, z));
                }
            group.probePositions = positions.ToArray();
        }
    }
}
