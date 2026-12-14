using System.Collections.Generic;
using BelowTheCity.Interaction;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 6 scenery for BTC_Istanbul:
    ///  • a DRIVABLE suspension bridge (original design) from the east end of the Karaköy promenade
    ///    (x = 90, z = 30) across the Bosphorus to a small Asian-shore district ("Üsküdar") at z ≈ 650..840,
    ///    with colour-cycling LED cables, lamp posts, railings and invisible safety walls;
    ///  • the Asian shore: viewpoint promenade, a mosque with lit minarets, streets and blocks;
    ///  • landmarks in the water and on the skyline (an islet tower, mosque silhouettes);
    ///  • realistic building dressing: ground-floor shop windows, bay windows (cumba), roof tanks,
    ///    antennas, dishes, and neon LED crowns / billboards so the neon mood stays.
    /// Layout constants are shared with IstanbulSceneBuilder (sea-wall gap, ferry route).
    /// </summary>
    internal static class IstanbulScenery
    {
        public const float BridgeX = BridgeGeometry.BridgeX;
        public const float DeckHalfWidth = BridgeGeometry.DeckHalfWidth;
        public const float RoadHalfWidth = BridgeGeometry.RoadHalfWidth;
        public const float RampStartZ = BridgeGeometry.RampStartZ, MainStartZ = BridgeGeometry.MainStartZ;
        public const float MainEndZ = BridgeGeometry.MainEndZ, RampEndZ = BridgeGeometry.RampEndZ;
        public const float DeckHeight = BridgeGeometry.DeckHeight;
        public const float TowerZA = BridgeGeometry.TowerZA, TowerZB = BridgeGeometry.TowerZB, TowerTop = BridgeGeometry.TowerTop;
        public const float AsiaShoreZ = 652f, AsiaNorthZ = 842f, AsiaWestX = 20f, AsiaEastX = 180f;
        public const float SeaWallGapX0 = BridgeX - DeckHalfWidth - 0.5f, SeaWallGapX1 = BridgeX + DeckHalfWidth + 0.5f;

        public static float DeckY(float z) => BridgeGeometry.DeckY(z);
        public static float CableY(float z) => BridgeGeometry.CableY(z);

        // ================================================================ bridge

        public static void Bridge(BTCAssets a, Transform staticRoot, Transform dynamicRoot)
        {
            var root = EditorUtil.Empty("Bosphorus_Bridge (PART 6)", staticRoot).transform;
            var ledRoot = EditorUtil.Empty("Bridge_LEDs", dynamicRoot).transform;   // not static: the light show swaps their material
            var leds = new List<Renderer>();

            // Deck: segmented on the ramps, one piece on the flat main span.
            var stations = new List<float>();
            for (float z = RampStartZ; z < MainStartZ; z += 6f) stations.Add(z);
            stations.Add(MainStartZ);
            stations.Add(MainEndZ);
            for (float z = MainEndZ + 6f; z < RampEndZ; z += 6f) stations.Add(z);
            stations.Add(RampEndZ);
            for (int i = 0; i < stations.Count - 1; i++) DeckSegment(a, root, ledRoot, leds, stations[i], stations[i + 1]);

            // Lane markings on the main span.
            for (float z = MainStartZ + 3f; z < MainEndZ - 3f; z += 9f)
                EditorUtil.Box("LaneDash", root, new Vector3(BridgeX, DeckHeight + 0.09f, z), new Vector3(0.18f, 0.02f, 3f), a.M("Road_Marking"), false);

            // Piers under the ramps.
            for (float z = 54f; z < MainStartZ; z += 24f) Pier(a, root, z);
            for (float z = MainEndZ + 20f; z < RampEndZ - 20f; z += 24f) Pier(a, root, z);

            // Towers.
            foreach (float tz in new[] { TowerZA, TowerZB })
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    float lx = BridgeX + side * (DeckHalfWidth + 3.5f);
                    EditorUtil.Box("TowerLeg", root, new Vector3(lx, (TowerTop - 2f) * 0.5f, tz), new Vector3(3.2f, TowerTop + 2f, 4f), a.M("Bridge_Steel"));
                    var strip = EditorUtil.Box("Tube_TowerLED", ledRoot, new Vector3(lx - side * 1.65f, TowerTop * 0.5f + 8f, tz - 2.05f),
                        new Vector3(0.25f, TowerTop - 16f, 0.12f), a.M("Bridge_LED"), false);
                    leds.Add(strip.GetComponent<Renderer>());
                    var strip2 = EditorUtil.Box("Tube_TowerLED", ledRoot, new Vector3(lx - side * 1.65f, TowerTop * 0.5f + 8f, tz + 2.05f),
                        new Vector3(0.25f, TowerTop - 16f, 0.12f), a.M("Bridge_LED"), false);
                    leds.Add(strip2.GetComponent<Renderer>());
                    var beacon = EditorUtil.Box("AviationLight", root, new Vector3(lx, TowerTop + 0.5f, tz), new Vector3(0.6f, 0.6f, 0.6f), a.M("Bridge_Red"), false);
                    _ = beacon;
                }
                float span = 2f * (DeckHalfWidth + 3.5f) + 3.2f;
                EditorUtil.Box("TowerBeam_Top", root, new Vector3(BridgeX, TowerTop - 3f, tz), new Vector3(span, 3f, 3.6f), a.M("Bridge_Steel"));
                EditorUtil.Box("TowerBeam_Mid", root, new Vector3(BridgeX, 46f, tz), new Vector3(span, 2.2f, 3.2f), a.M("Bridge_Steel"));
                EditorUtil.Box("TowerBeam_Deck", root, new Vector3(BridgeX, DeckHeight - 2.6f, tz), new Vector3(span, 2f, 3.2f), a.M("Bridge_Steel"));
                SceneCommon.NeonSign(a, root, new Vector3(BridgeX, TowerTop - 3f, tz - 1.9f), Vector3.back, "İSTANBUL", 1, 14f, 2.2f);
            }

            // Main cables (LED) + hangers.
            foreach (float side in new[] { -1f, 1f })
            {
                float cx = BridgeX + side * (DeckHalfWidth + 3.5f);
                for (float z = 150f; z < 600f; z += 10f)
                {
                    var p0 = new Vector3(cx, CableY(z), z);
                    var p1 = new Vector3(cx, CableY(Mathf.Min(z + 10f, 600f)), Mathf.Min(z + 10f, 600f));
                    leds.Add(Beam("Tube_Cable", ledRoot, p0, p1, 0.7f, a.M("Bridge_LED")).GetComponent<Renderer>());
                }
                for (float z = 160f; z < 600f; z += 10f)
                {
                    if (Mathf.Abs(z - TowerZA) < 3f || Mathf.Abs(z - TowerZB) < 3f) continue;
                    var top = new Vector3(cx, CableY(z) - 0.3f, z);
                    var bottom = new Vector3(BridgeX + side * (DeckHalfWidth + 0.1f), DeckY(z) + 0.2f, z);
                    if (top.y - bottom.y < 1f) continue;
                    Beam("Hanger", root, bottom, top, 0.12f, a.M("Bridge_Steel"));
                }
            }

            // Lamp posts (emissive heads; a few real lights within the light budget).
            int lightCount = 0;
            for (float z = 40f; z < RampEndZ; z += 36f)
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    float x = BridgeX + side * (RoadHalfWidth + 0.9f);
                    float y = DeckY(z) + 0.2f;
                    EditorUtil.Box("LampPost", root, new Vector3(x, y + 3.5f, z), new Vector3(0.18f, 7f, 0.18f), a.M("Metal_Dark"), false);
                    EditorUtil.Box("LampArm", root, new Vector3(x - side * 0.9f, y + 7f, z), new Vector3(1.9f, 0.12f, 0.25f), a.M("Metal_Dark"), false);
                    EditorUtil.Box("Lamp_Head", root, new Vector3(x - side * 1.7f, y + 6.9f, z), new Vector3(0.7f, 0.12f, 0.35f), a.M("Lamp_Head"), false);
                    if (side > 0f && lightCount < 10 && ((int)(z / 36f)) % 2 == 0)
                    {
                        var l = EditorUtil.Empty("BridgeLampLight", root, new Vector3(BridgeX, y + 6.5f, z)).AddComponent<Light>();
                        l.type = LightType.Point;
                        l.range = 24f;
                        l.intensity = 3f;
                        l.color = new Color(1f, 0.8f, 0.55f);
                        l.shadows = LightShadows.None;
                        lightCount++;
                    }
                }
            }

            // Gantry signs.
            Gantry(a, root, 44f, Vector3.back, "ÜSKÜDAR  •  ASYA");
            Gantry(a, root, RampEndZ - 30f, Vector3.forward, "KARAKÖY  •  AVRUPA");

            var show = ledRoot.gameObject.AddComponent<BridgeLightShow>();
            EditorUtil.SetRefs(show, "targets", leds);
        }

        private static void DeckSegment(BTCAssets a, Transform root, Transform ledRoot, List<Renderer> leds, float z0, float z1)
        {
            var p0 = new Vector3(BridgeX, DeckY(z0), z0);
            var p1 = new Vector3(BridgeX, DeckY(z1), z1);
            Vector3 dir = p1 - p0;
            var rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            Vector3 up = rot * Vector3.up;
            float len = dir.magnitude + 0.12f;
            Vector3 mid = (p0 + p1) * 0.5f;

            EditorUtil.Box("Deck", root, mid - up * 1.0f, new Vector3(DeckHalfWidth * 2f, 2f, len), a.M("Concrete"), true, rot);
            EditorUtil.Box("Road", root, mid + up * 0.03f, new Vector3(RoadHalfWidth * 2f, 0.06f, len), a.M("Asphalt_Wet"), true, rot);
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 off = rot * new Vector3(side * (RoadHalfWidth + 1f), 0f, 0f);
                EditorUtil.Box("Walkway", root, mid + off + up * 0.12f, new Vector3(2f, 0.24f, len), a.M("Sidewalk"), true, rot);
                Vector3 edge = rot * new Vector3(side * (DeckHalfWidth - 0.1f), 0f, 0f);
                EditorUtil.Box("Railing", root, mid + edge + up * 0.8f, new Vector3(0.08f, 1.1f, len), a.M("Metal_Dark"), true, rot);
                EditorUtil.Box("RailTop", root, mid + edge + up * 1.35f, new Vector3(0.14f, 0.08f, len), a.M("Bridge_Steel"), false, rot);
                EditorUtil.Invisible("SafetyWall", root, mid + edge + up * 2.5f, new Vector3(0.4f, 5f, len)).transform.rotation = rot;
                var led = EditorUtil.Box("Tube_DeckLED", ledRoot, mid + rot * new Vector3(side * (DeckHalfWidth + 0.03f), 0f, 0f) - up * 0.5f,
                    new Vector3(0.06f, 0.18f, len), a.M("Bridge_Lights"), false, rot);
                _ = led;
            }
        }

        private static void Pier(BTCAssets a, Transform root, float z)
        {
            float top = DeckY(z) - 2f;
            if (top < 1f) return;
            foreach (float side in new[] { -1f, 1f })
            {
                float bottom = -3f;
                EditorUtil.Box("Pier", root, new Vector3(BridgeX + side * 5f, (top + bottom) * 0.5f, z), new Vector3(1.8f, top - bottom, 2.2f), a.M("Concrete"));
            }
            EditorUtil.Box("PierCap", root, new Vector3(BridgeX, top - 0.4f, z), new Vector3(DeckHalfWidth * 2f - 1f, 0.8f, 2.4f), a.M("Concrete"), false);
        }

        private static void Gantry(BTCAssets a, Transform root, float z, Vector3 facing, string text)
        {
            float y = DeckY(z) + 0.2f;
            foreach (float side in new[] { -1f, 1f })
                EditorUtil.Box("GantryPost", root, new Vector3(BridgeX + side * (RoadHalfWidth + 0.6f), y + 3.4f, z), new Vector3(0.3f, 6.8f, 0.3f), a.M("Metal_Dark"));
            EditorUtil.Box("GantryBeam", root, new Vector3(BridgeX, y + 6.6f, z), new Vector3(RoadHalfWidth * 2f + 1.6f, 0.4f, 0.4f), a.M("Metal_Dark"), false);
            SceneCommon.NeonSign(a, root, new Vector3(BridgeX, y + 5.6f, z + facing.z * 0.3f), facing, text, 1, 9f, 1.4f);
        }

        /// <summary>Box stretched between two points (cable, hanger).</summary>
        private static GameObject Beam(string name, Transform parent, Vector3 p0, Vector3 p1, float thickness, Material mat)
        {
            Vector3 d = p1 - p0;
            var rot = Quaternion.LookRotation(d.normalized, Mathf.Abs(d.normalized.y) > 0.95f ? Vector3.forward : Vector3.up);
            return EditorUtil.Box(name, parent, (p0 + p1) * 0.5f, new Vector3(thickness, thickness, d.magnitude + thickness * 0.5f), mat, false, rot);
        }

        // ================================================================ Asian shore

        public static void AsianShore(BTCAssets a, Transform staticRoot, Transform gameplay, System.Random rng)
        {
            var root = EditorUtil.Empty("Asian_Shore_Uskudar (PART 6)", staticRoot).transform;
            float cx = (AsiaWestX + AsiaEastX) * 0.5f, cz = (AsiaShoreZ + AsiaNorthZ) * 0.5f;
            float w = AsiaEastX - AsiaWestX, d = AsiaNorthZ - AsiaShoreZ;
            var ground = EditorUtil.Box("Ground_Asia", root, new Vector3(cx, -0.5f, cz), new Vector3(w, 1f, d), a.M("Sidewalk"));
            ground.layer = EditorUtil.Layer("Ground");
            EditorUtil.Box("QuayWall_Asia", root, new Vector3(cx, -1.2f, AsiaShoreZ - 0.4f), new Vector3(w, 2.4f, 0.8f), a.M("Quay_Stone"));

            // Viewpoint promenade along the water.
            Slab(a, root, AsiaWestX, AsiaEastX, AsiaShoreZ, AsiaShoreZ + 20f, "Quay_Stone");
            EditorUtil.Box("SeaWall_Asia", root, new Vector3(cx, 0.55f, AsiaShoreZ + 0.3f), new Vector3(w, 0.8f, 0.4f), a.M("Quay_Stone"));
            EditorUtil.Box("Railing_Asia", root, new Vector3(cx, 1.05f, AsiaShoreZ + 0.3f), new Vector3(w, 0.06f, 0.06f), a.M("Metal_Dark"), false);
            EditorUtil.Invisible("SeaWall_Blocker_Asia", root, new Vector3(cx, 2.5f, AsiaShoreZ), new Vector3(w, 5f, 0.6f));
            for (float x = AsiaWestX + 8f; x < AsiaEastX - 4f; x += 12f)
            {
                if (Mathf.Abs(x - BridgeX) < 10f) continue;
                SceneCommon.Palm(a, root, new Vector3(x, 0.15f, AsiaShoreZ + 9f), rng);
                EditorUtil.Box("Bench", root, new Vector3(x + 5f, 0.4f, AsiaShoreZ + 2.5f), new Vector3(2f, 0.5f, 0.6f), a.M("Palm_Trunk"));
            }
            SceneCommon.NeonSign(a, root, new Vector3(52f, 3.2f, AsiaShoreZ + 1.2f), Vector3.back, "ÜSKÜDAR", 0, 10f, 1.8f);
            SceneCommon.NeonSign(a, root, new Vector3(140f, 3.2f, AsiaShoreZ + 1.2f), Vector3.back, "SEYİR TERASI", 2, 8f, 1.3f);

            // Roads: the bridge lands on a N-S street that meets an E-W street.
            Road(a, root, new Vector3(BridgeX, 0.01f, (RampEndZ + 806f) * 0.5f), new Vector3(12f, 0.02f, 806f - RampEndZ + 2f));
            Road(a, root, new Vector3(cx, 0.01f, 800f), new Vector3(w - 2f, 0.02f, 12f));

            // Mosque by the water (original design, Ottoman-inspired massing).
            Slab(a, root, 24f, 78f, AsiaShoreZ + 22f, 738f, "Cobblestone");
            Mosque(a, root, new Vector3(50f, 0.15f, 706f), 1f, rng);

            // City blocks.
            IstanbulSceneBuilder.Block(a, root, rng, 100f, 178f, AsiaShoreZ + 24f, 792f, IstanbulSceneBuilder.Style.Historic);
            IstanbulSceneBuilder.Block(a, root, rng, 22f, 82f, 742f, 792f, IstanbulSceneBuilder.Style.Mixed);
            IstanbulSceneBuilder.Block(a, root, rng, 22f, 178f, 808f, 840f, IstanbulSceneBuilder.Style.Mixed);

            // Street lamps.
            for (float z = 730f; z < 800f; z += 22f) SceneCommon.StreetLamp(a, root, new Vector3(BridgeX + 6.8f, 0.15f, z), Vector3.left);
            for (float x = 30f; x < 175f; x += 30f) SceneCommon.StreetLamp(a, root, new Vector3(x, 0.15f, 793.2f), Vector3.forward);

            // Boundaries.
            EditorUtil.Invisible("West_Asia", root, new Vector3(AsiaWestX + 0.5f, 6f, cz), new Vector3(1f, 14f, d));
            EditorUtil.Invisible("East_Asia", root, new Vector3(AsiaEastX - 0.5f, 6f, cz), new Vector3(1f, 14f, d));
            EditorUtil.Invisible("North_Asia", root, new Vector3(cx, 6f, AsiaNorthZ - 0.5f), new Vector3(w, 14f, 1f));

            // Rescue / spawn point at the bridge foot.
            var spawn = EditorUtil.Empty("Spawn_Uskudar", gameplay, new Vector3(BridgeX - 3f, 0.3f, 760f));
            spawn.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            EditorUtil.SetString(spawn.AddComponent<SpawnPoint>(), "spawnId", "uskudar");
        }

        private static void Slab(BTCAssets a, Transform parent, float x0, float x1, float z0, float z1, string mat = "Sidewalk") =>
            EditorUtil.Box("Slab", parent, new Vector3((x0 + x1) * 0.5f, 0.075f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.15f, z1 - z0), a.M(mat));

        private static void Road(BTCAssets a, Transform parent, Vector3 center, Vector3 size) =>
            EditorUtil.Box("Road_Asia", parent, center, size, a.M("Asphalt_Wet"), false);

        /// <summary>Square prayer hall, central dome on a drum, four half domes, a portico and minarets with lit balconies.</summary>
        public static void Mosque(BTCAssets a, Transform parent, Vector3 basePos, float scale, System.Random rng, bool colliders = true, int minarets = 4)
        {
            var root = EditorUtil.Empty("Mosque", parent, basePos).transform;
            root.localScale = Vector3.one * scale;
            var stone = a.M("Mosque_Stone");
            var dome = a.M("Mosque_Dome");
            EditorUtil.Box("Hall", root, new Vector3(0f, 6f, 0f), new Vector3(26f, 12f, 26f), stone, colliders);
            EditorUtil.Box("Cornice", root, new Vector3(0f, 12.2f, 0f), new Vector3(27f, 0.5f, 27f), stone, false);
            EditorUtil.Cylinder("Drum", root, new Vector3(0f, 12f, 0f), 9f, 4f, stone, false);
            EditorUtil.Prim(PrimitiveType.Sphere, "Dome", root, new Vector3(0f, 16f, 0f), new Vector3(18f, 14f, 18f), dome, false);
            EditorUtil.Cylinder("Finial", root, new Vector3(0f, 22.8f, 0f), 0.15f, 2.2f, a.M("Neon_Gold"), false);
            foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            {
                EditorUtil.Prim(PrimitiveType.Sphere, "HalfDome", root, dir * 10f + Vector3.up * 12f, new Vector3(11f, 8f, 11f), dome, false);
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector3 side = Vector3.Cross(Vector3.up, dir) * (k * 9f);
                    EditorUtil.Prim(PrimitiveType.Sphere, "SmallDome", root, dir * 12.5f + side + Vector3.up * 12.2f, new Vector3(4.5f, 3.5f, 4.5f), dome, false);
                }
            }
            // Arched windows (warm light) along the walls.
            for (int i = -2; i <= 2; i++)
            {
                foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
                {
                    Vector3 side = Vector3.Cross(Vector3.up, dir) * (i * 4.5f);
                    var win = EditorUtil.Box("ArchWindow", root, dir * 13.03f + side + Vector3.up * 7f, new Vector3(1.4f, 3.2f, 0.06f), a.M("Window_Warm"), false,
                        Quaternion.LookRotation(dir));
                    _ = win;
                }
            }
            // Portico (courtyard side, facing the water = -Z).
            EditorUtil.Box("Portico", root, new Vector3(0f, 4f, -16f), new Vector3(24f, 0.6f, 6f), stone, false);
            for (int i = 0; i < 6; i++)
                EditorUtil.Cylinder("Column", root, new Vector3(-10f + i * 4f, 0f, -18.6f), 0.4f, 4f, stone, colliders);
            for (int i = 0; i < 6; i++)
                EditorUtil.Prim(PrimitiveType.Sphere, "PorticoDome", root, new Vector3(-10f + i * 4f, 4.3f, -16f), new Vector3(3.6f, 2.4f, 3.6f), dome, false);

            // Minarets.
            var corners = new[] { new Vector3(-14.5f, 0f, -14.5f), new Vector3(14.5f, 0f, -14.5f), new Vector3(-14.5f, 0f, 14.5f), new Vector3(14.5f, 0f, 14.5f) };
            for (int m = 0; m < Mathf.Min(minarets, 4); m++)
            {
                Vector3 c = corners[m];
                EditorUtil.Cylinder("Minaret", root, c, 1.1f, 34f, stone, colliders);
                foreach (float by in new[] { 20f, 28f })
                {
                    EditorUtil.Cylinder("Balcony", root, c + Vector3.up * by, 1.7f, 0.5f, stone, false);
                    EditorUtil.Cylinder("BalconyLight", root, c + Vector3.up * (by + 0.5f), 1.45f, 0.35f, a.M("Minaret_Light"), false);
                }
                var cap = EditorUtil.Prim(PrimitiveType.Capsule, "MinaretCone", root, c + Vector3.up * 36f, new Vector3(1.6f, 3.2f, 1.6f), dome, false);
                _ = cap;
                EditorUtil.Cylinder("MinaretFinial", root, c + Vector3.up * 39f, 0.08f, 1.6f, a.M("Neon_Gold"), false);
            }
            var glow = EditorUtil.Empty("MosqueLight", root, new Vector3(0f, 8f, -20f)).AddComponent<Light>();
            glow.type = LightType.Spot;
            glow.range = 45f;
            glow.spotAngle = 80f;
            glow.intensity = 6f;
            glow.color = new Color(1f, 0.78f, 0.5f);
            glow.transform.rotation = Quaternion.Euler(-30f, 0f, 0f) * Quaternion.LookRotation(Vector3.forward);
            glow.shadows = LightShadows.None;
            _ = rng;
        }

        // ================================================================ landmarks in the water / skyline

        public static void Landmarks(BTCAssets a, Transform staticRoot, System.Random rng)
        {
            var root = EditorUtil.Empty("Landmarks (PART 6)", staticRoot).transform;

            IsletTower(a, root, new Vector3(-150f, 0f, 380f));

            // Mosque silhouettes on the skyline (no colliders, far away).
            Mosque(a, root, new Vector3(-320f, 0f, 700f), 1.5f, rng, false, 4);
            Mosque(a, root, new Vector3(-80f, 6f, 760f), 1.2f, rng, false, 2);
            Mosque(a, root, new Vector3(-260f, 4f, -260f), 1.6f, rng, false, 4);
            Mosque(a, root, new Vector3(250f, 0f, -230f), 1.3f, rng, false, 2);
        }

        /// <summary>Islet with a small tower and lantern (original design inspired by the city's sea-tower silhouette).</summary>
        public static void IsletTower(BTCAssets a, Transform parent, Vector3 pos)
        {
            // Islet tower in the strait (original design inspired by the city's sea-tower silhouettes).
            var islet = EditorUtil.Empty("IsletTower", parent, pos).transform;
            EditorUtil.Prim(PrimitiveType.Sphere, "Rock", islet, new Vector3(0f, -2.2f, 0f), new Vector3(30f, 4f, 22f), a.M("Hill_Dark"), false);
            EditorUtil.Box("Base", islet, new Vector3(0f, 1.5f, 0f), new Vector3(18f, 3f, 12f), a.M("Facade_Stone"), false);
            EditorUtil.Box("Wing", islet, new Vector3(-4f, 4.5f, 0f), new Vector3(9f, 3f, 8f), a.M("Facade_Cream"), false);
            EditorUtil.Cylinder("Tower", islet, new Vector3(4f, 3f, 0f), 2.6f, 12f, a.M("Facade_Cream"), false);
            EditorUtil.Cylinder("Lantern", islet, new Vector3(4f, 15f, 0f), 1.8f, 2.2f, a.M("Window_Warm"), false);
            EditorUtil.Prim(PrimitiveType.Capsule, "Roof", islet, new Vector3(4f, 18f, 0f), new Vector3(3.8f, 2.6f, 3.8f), a.M("Galata_Roof"), false);
            var beam = EditorUtil.Empty("Light", islet, new Vector3(4f, 16f, 0f)).AddComponent<Light>();
            beam.type = LightType.Point;
            beam.range = 40f;
            beam.intensity = 4f;
            beam.color = new Color(1f, 0.75f, 0.45f);
            beam.shadows = LightShadows.None;

        }

        // ================================================================ building dressing

        /// <summary>
        /// Shop windows on road faces, bay windows on historic buildings, rooftop clutter, and neon accents.
        /// Called by IstanbulSceneBuilder.Building for each building (faces: outward normal, centre point on the wall).
        /// </summary>
        public static void DressBuilding(BTCAssets a, Transform parent, System.Random rng, Vector3 basePos, Vector3 size, Material facade,
            IstanbulSceneBuilder.Style style, IList<(Vector3 normal, Vector3 point, float halfWidth)> roadFaces)
        {
            float h = size.y;
            foreach (var (n, p, half) in roadFaces)
            {
                Quaternion rot = Quaternion.LookRotation(n);
                float width = half * 2f - 0.8f;
                if (width < 3f) continue;
                // Ground floor shop window (lit interior) with a dark frame.
                if (style != IstanbulSceneBuilder.Style.Modern || rng.NextDouble() < 0.6)
                {
                    EditorUtil.Box("ShopFrame", parent, p + n * 0.05f + Vector3.up * 1.55f, new Vector3(width, 2.7f, 0.1f), a.M("Metal_Dark"), false, rot);
                    EditorUtil.Box("Shop_Glass", parent, p + n * 0.11f + Vector3.up * 1.45f, new Vector3(width - 0.4f, 2.3f, 0.04f), a.M("Shop_Glass"), false, rot);
                }
                // Bay window (cumba) on historic buildings.
                if (style == IstanbulSceneBuilder.Style.Historic && h > 9f && rng.NextDouble() < 0.55)
                {
                    float bottom = BTCAssetFactory.FloorHeight;                        // starts on a floor line: windows stay aligned
                    float floors = Mathf.Floor((h - 0.6f - bottom) / BTCAssetFactory.FloorHeight);
                    if (floors < 1f) continue;
                    float top = bottom + floors * BTCAssetFactory.FloorHeight;
                    float bw = Mathf.Min(4.2f, width * 0.5f);
                    var bay = EditorUtil.Box("Cumba", parent, p + n * 0.55f + Vector3.up * ((top + bottom) * 0.5f), new Vector3(bw, top - bottom, 1.1f), facade, false, rot);
                    _ = bay;
                    EditorUtil.Box("CumbaCap", parent, p + n * 0.6f + Vector3.up * (top + 0.12f), new Vector3(bw + 0.3f, 0.25f, 1.3f), a.M("Roof_Dark"), false, rot);
                    EditorUtil.Box("CumbaBase", parent, p + n * 0.6f + Vector3.up * (bottom - 0.12f), new Vector3(bw + 0.2f, 0.25f, 1.25f), a.M("Roof_Dark"), false, rot);
                }
            }

            // Roof clutter.
            Vector3 roof = basePos + Vector3.up * (h + 0.4f);
            double r = rng.NextDouble();
            if (r < 0.55)
            {
                var tankPos = roof + new Vector3(((float)rng.NextDouble() - 0.5f) * size.x * 0.5f, 0f, ((float)rng.NextDouble() - 0.5f) * size.z * 0.5f);
                EditorUtil.Cylinder("WaterTank", parent, tankPos, 0.8f, 1.8f, a.M("Water_Tank"), false);
            }
            if (rng.NextDouble() < 0.5)
            {
                var antPos = roof + new Vector3(((float)rng.NextDouble() - 0.5f) * size.x * 0.6f, 0f, ((float)rng.NextDouble() - 0.5f) * size.z * 0.6f);
                EditorUtil.Box("Antenna", parent, antPos + Vector3.up * 1.8f, new Vector3(0.06f, 3.6f, 0.06f), a.M("Metal_Dark"), false);
                EditorUtil.Box("AntennaBar", parent, antPos + Vector3.up * 3f, new Vector3(1.2f, 0.04f, 0.04f), a.M("Metal_Dark"), false);
            }
            if (rng.NextDouble() < 0.4)
            {
                var dishPos = roof + new Vector3(((float)rng.NextDouble() - 0.5f) * size.x * 0.6f, 0.5f, ((float)rng.NextDouble() - 0.5f) * size.z * 0.6f);
                EditorUtil.Prim(PrimitiveType.Sphere, "Dish", parent, dishPos, new Vector3(0.9f, 0.9f, 0.25f), a.M("Water_Tank"), false,
                    Quaternion.Euler(-30f, (float)rng.NextDouble() * 360f, 0f));
            }

            // Neon: LED crown on modern towers, rooftop billboard on some mid-rise buildings.
            if (style == IstanbulSceneBuilder.Style.Modern)
            {
                var neon = rng.NextDouble() < 0.5 ? a.M("Neon_Cyan") : a.M("Neon_Pink");
                foreach (var (off, sz) in new[]
                         {
                             (new Vector3(0f, 0f, size.z * 0.5f + 0.25f), new Vector3(size.x + 0.5f, 0.12f, 0.12f)),
                             (new Vector3(0f, 0f, -size.z * 0.5f - 0.25f), new Vector3(size.x + 0.5f, 0.12f, 0.12f)),
                             (new Vector3(size.x * 0.5f + 0.25f, 0f, 0f), new Vector3(0.12f, 0.12f, size.z + 0.5f)),
                             (new Vector3(-size.x * 0.5f - 0.25f, 0f, 0f), new Vector3(0.12f, 0.12f, size.z + 0.5f)),
                         })
                    EditorUtil.Box("Tube_LEDCrown", parent, basePos + Vector3.up * (h + 0.45f) + off, sz, neon, false);
                if (rng.NextDouble() < 0.45)
                {
                    var corner = basePos + new Vector3(size.x * 0.5f + 0.08f, h * 0.5f, size.z * 0.5f + 0.08f);
                    EditorUtil.Box("Tube_LEDCorner", parent, corner, new Vector3(0.1f, h - 2f, 0.1f), neon, false);
                }
            }
            else if (h > 12f && roadFaces.Count > 0 && rng.NextDouble() < 0.22)
            {
                var (n, p, half) = roadFaces[0];
                float bw = Mathf.Min(half * 2f - 2f, 7f);
                if (bw > 3f)
                {
                    var pos = new Vector3(p.x, basePos.y + h + 2.2f, p.z) - n * 1.2f;
                    EditorUtil.Box("BillboardFrame", parent, pos - n * 0.3f + Vector3.down * 1.4f, new Vector3(0.15f, 1.6f, 0.15f), a.M("Metal_Dark"), false);
                    SceneCommon.NeonSign(a, parent, pos, n, SceneCommon.NeonTexts[rng.Next(SceneCommon.NeonTexts.Length)], rng.Next(4), bw, 1.6f);
                }
            }
        }

        // ================================================================ water rescue

        public static void WaterRescueZone(Transform gameplay)
        {
            var go = EditorUtil.Empty("WaterRescue (PART 6)", gameplay, new Vector3(0f, -1.2f, 350f));
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1600f, 0.5f, 600f);
            var rescue = go.AddComponent<WaterRescue>();
            var p1 = EditorUtil.Empty("RescuePoint_Karakoy", go.transform);
            p1.transform.SetPositionAndRotation(new Vector3(BridgeX, 0.3f, 24f), Quaternion.identity);
            var p2 = EditorUtil.Empty("RescuePoint_Pier", go.transform);
            p2.transform.SetPositionAndRotation(new Vector3(-20f, 0.3f, 30f), Quaternion.Euler(0f, 180f, 0f));
            var p3 = EditorUtil.Empty("RescuePoint_Uskudar", go.transform);
            p3.transform.SetPositionAndRotation(new Vector3(BridgeX - 3f, 0.3f, 760f), Quaternion.Euler(0f, 180f, 0f));
            EditorUtil.SetRefs(rescue, "rescuePoints", new[] { p1.transform, p2.transform, p3.transform });
        }
    }
}
