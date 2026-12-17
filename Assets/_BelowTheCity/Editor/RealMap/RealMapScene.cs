using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.DevTools;
using BelowTheCity.Interaction;
using BelowTheCity.Player;
using BelowTheCity.Vehicles;
using BelowTheCity.World;
using BelowTheCity.World.RealMap;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BelowTheCity.EditorTools.RealMap
{
    /// <summary>
    /// PART 7: builds BTC_Istanbul on the REAL map (OpenStreetMap) when Map/istanbul.osm exists.
    /// The hand-made set pieces of PART 1-6 (garage, Karaköy pier, Galata plaza + tower, Taksim square + metro)
    /// are moved to their real places, rotated to face the sea, and every mission object, spawn, checkpoint and
    /// NPC that belonged to them moves with them - so all five chapters keep working on the real city.
    /// </summary>
    internal static class RealMapScene
    {
        public const string MapFolder = BTCPaths.Root + "/Map";
        public const string SettingsPath = MapFolder + "/RealMapSettings.asset";

        // Real places (lat, lon).
        public static readonly (double lat, double lon) KarakoyPier = (41.0218, 28.9763);
        public static readonly (double lat, double lon) GalataTower = (41.02562, 28.97418);
        public static readonly (double lat, double lon) TaksimSquare = (41.03690, 28.98510);
        public static readonly (double lat, double lon) GaragePlace = (41.02560, 28.98020);   // Tophane, behind the coast road
        public static readonly (double lat, double lon) UskudarPier = (41.02680, 29.01410);
        public static readonly (double lat, double lon) KizKulesi = (41.02106, 29.00413);
        public static readonly (double lat, double lon) KabatasPier = (41.03370, 28.99500);
        public static readonly (double lat, double lon) EminonuPier = (41.01780, 28.97320);

        /// <summary>A hand-made set piece placed on the real map: old coordinates -> real position + yaw.</summary>
        private sealed class Module
        {
            public string Name;
            public Vector3 OldAnchor;
            public Rect OldRect;          // xz area that belongs to it in the old map
            public Vector3 NewAnchor;
            public float Yaw;
            public Transform Inner;

            public bool Contains(Vector3 old) => OldRect.Contains(new Vector2(old.x, old.z));
            public Vector3 Map(Vector3 old) => NewAnchor + Quaternion.Euler(0f, Yaw, 0f) * (old - OldAnchor);
            public Quaternion Map(Quaternion old) => Quaternion.Euler(0f, Yaw, 0f) * old;
        }

        public static RealMapSettings LoadSettings(bool create)
        {
            var s = AssetDatabase.LoadAssetAtPath<RealMapSettings>(SettingsPath);
            if (s == null && create)
            {
                EditorUtil.EnsureFolder(MapFolder);
                s = ScriptableObject.CreateInstance<RealMapSettings>();
                AssetDatabase.CreateAsset(s, SettingsPath);
                AssetDatabase.SaveAssets();
            }
            return s;
        }

        /// <summary>The OSM file to use: the configured path, its .gz twin, or the first .osm in the Map folder.</summary>
        public static string FindOsmFile(RealMapSettings s)
        {
            string p = s != null ? s.osmFile : MapFolder + "/istanbul.osm";
            if (File.Exists(p)) return p;
            if (File.Exists(p + ".gz")) return p + ".gz";
            if (!Directory.Exists(MapFolder)) return null;
            return Directory.GetFiles(MapFolder).Select(f => f.Replace('\\', '/'))
                .FirstOrDefault(f => f.EndsWith(".osm") || f.EndsWith(".osm.gz") || f.EndsWith(".xml"));
        }

        /// <summary>Called by IstanbulSceneBuilder.Build. Returns false to build the hand-made map instead.</summary>
        public static bool TryBuild(BTCAssets a)
        {
            var settings = LoadSettings(false);
            if (settings != null && !settings.useRealMap) return false;
            string file = FindOsmFile(settings);
            if (file == null) return false;
            if (settings == null) settings = LoadSettings(true);
            try
            {
                Build(a, settings, file);
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogError("[BTC Map] Gerçek harita kurulamadı, el yapımı haritaya dönülüyor: " + e);
                return false;
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static void Build(BTCAssets a, RealMapSettings settings, string file)
        {
            EditorUtility.DisplayProgressBar("Below The City - Gerçek İstanbul", "OSM dosyası okunuyor...", 0.05f);
            var osm = OsmData.Load(file);
            EditorUtility.DisplayProgressBar("Below The City - Gerçek İstanbul", "Kıyı, deniz ve tepeler hesaplanıyor...", 0.2f);
            var world = new RealMapWorld(osm, settings);
            if (world.WaterFraction < 0.01f) Debug.LogWarning("[BTC Map] Deniz bulunamadı: dosyada Boğaz kıyısı var mı? (Map > Check OSM File)");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var rng = new System.Random(1453);
            SceneCommon.ResetBudgets(neonLights: 30);

            var env = EditorUtil.Empty("--- ENVIRONMENT ---", null).transform;
            var lighting = EditorUtil.Empty("--- LIGHTING ---", null).transform;
            var gameplay = EditorUtil.Empty("--- GAMEPLAY ---", null).transform;
            var cameras = EditorUtil.Empty("--- CAMERAS ---", null).transform;
            var systems = EditorUtil.Empty("--- SYSTEMS ---", null).transform;
            var dynamicWorld = EditorUtil.Empty("--- WORLD (dynamic) ---", null).transform;
            SceneCommon.SunsetLighting(a, lighting);
            SceneCommon.GlobalVolume(a, lighting);

            // ---- set pieces: where they go on the real map
            var modules = PlaceModules(world);

            EditorUtility.DisplayProgressBar("Below The City - Gerçek İstanbul", "Sokaklar, binalar, köprüler kuruluyor...", 0.35f);
            var res = RealMapBuilder.Build(a, world, env, dynamicWorld);

            EditorUtility.DisplayProgressBar("Below The City - Gerçek İstanbul", "Görev mekânları yerleştiriliyor...", 0.7f);
            (Transform spawn, (Vector3 pos, Quaternion rot) van, (Vector3 pos, Quaternion rot) taxi) garage = default;
            foreach (var m in modules)
            {
                var outer = EditorUtil.Empty("SetPiece_" + m.Name, env, m.NewAnchor).transform;
                outer.rotation = Quaternion.Euler(0f, m.Yaw, 0f);
                m.Inner = EditorUtil.Empty("OldMapFrame", outer).transform;
                m.Inner.localPosition = -m.OldAnchor;
                switch (m.Name)
                {
                    case "Garage": garage = IstanbulSceneBuilder.Garage(a, m.Inner, gameplay); break;
                    case "Galata": IstanbulSceneBuilder.GalataHill(a, m.Inner, rng); break;
                    case "Taksim": IstanbulSceneBuilder.TaksimSquare(a, m.Inner, rng); break;
                    case "Pier": PierSetPiece(a, m.Inner, rng); break;
                }
            }
            var kiz = world.Local(KizKulesi.lat, KizKulesi.lon);
            if (world.InBounds(kiz)) IstanbulScenery.IsletTower(a, env, new Vector3(kiz.x, Mathf.Max(RealMapWorld.SeaLevel + 1f, world.HeightAt(kiz)), kiz.y));

            // ---- gameplay in OLD coordinates, then moved with its set piece
            var player = (GameObject)PrefabUtility.InstantiatePrefab(a.Player);
            player.transform.SetParent(gameplay, false);
            player.transform.SetPositionAndRotation(garage.spawn.position, garage.spawn.rotation);
            var van = Spawn(a.Van, gameplay, garage.van.pos, garage.van.rot);
            Spawn(a.Taxi, gameplay, garage.taxi.pos, garage.taxi.rot);
            if (a.Executive != null) Spawn(a.Executive, gameplay, new Vector3(-6f, 0.15f, 17.2f), Quaternion.Euler(0f, 90f, 0f));

            // the tram exists before Populate so the blackout can stop it
            var tram = RealTram(a, gameplay, res);

            NavMeshBaker.VolumeOverride = NavVolume(modules);
            IstanbulPopulator.Populate(a, env, gameplay, van);
            NavMeshBaker.VolumeOverride = null;

            var skip = new HashSet<Transform> { tram, gameplay.Find("TramRoute_T1") };
            MoveGameplay(gameplay, modules, skip, res, world);

            // ---- real-map only gameplay
            RealParkedCars(a, gameplay, res, modules);   // PART 8: drivable cars along the real kerbs
            RealFerry(a, gameplay, world, modules.First(m => m.Name == "Pier"));
            var usk = world.Local(UskudarPier.lat, UskudarPier.lon);
            if (world.NearestShore(usk, 400f, out var uskShore, out var uskSea))
            {
                var sp = EditorUtil.Empty("Spawn_Uskudar", gameplay, world.Ground(uskShore - uskSea * 12f, 0.3f));
                sp.transform.rotation = Quaternion.LookRotation(new Vector3(uskSea.x, 0f, uskSea.y));
                EditorUtil.SetString(sp.AddComponent<SpawnPoint>(), "spawnId", "uskudar");
            }
            WaterRescue(gameplay, world);
            Probes(lighting, modules);

            // ---- cameras, UI, systems (same as the hand-made map)
            EditorUtil.MarkStaticRecursive(env.gameObject);
            var playerCamTarget = player.transform.Find("CameraTarget");
            var cam = SceneCommon.MainCamera(cameras, player.transform.position + new Vector3(0f, 2f, -4f), player.transform.rotation, true);
            cam.farClipPlane = 2600f;
            var switcher = SceneCommon.GameplayCameras(cameras, playerCamTarget, player);
            EditorUtil.SetRef(player.GetComponent<DriverModeSwitcher>(), "cameras", switcher);

            var center = modules.Aggregate(Vector3.zero, (s, m) => s + m.NewAnchor) / modules.Count;
            float extent = modules.Max(m => Vector3.Distance(m.NewAnchor, center)) + 250f;
            GameplayUIBuilder.Build(a, player, new Vector3(center.x, 0f, center.z), extent);

            var spawner = EditorUtil.Empty("PlayerSpawner", systems).AddComponent<PlayerSpawner>();
            EditorUtil.SetRef(spawner, "player", player.GetComponent<PlayerController>());
            EditorUtil.SetRef(spawner, "defaultSpawn", garage.spawn);
            var dev = EditorUtil.Empty("DevQuickSave (F5/F9)", systems).AddComponent<DevQuickSave>();
            EditorUtil.SetRef(dev, "player", player.transform);

            ScenePolish.Apply(a);
            MinimapBaker.BakeActiveScene("Minimap_RealIstanbul");   // PART 10: readable street map
            EditorSceneManager.SaveScene(scene, BTCPaths.IstanbulScene);

            world.Log.Insert(0, $"Dosya: {file}  •  Alan: {(world.Max - world.Min).x / 1000f:F1} × {(world.Max - world.Min).y / 1000f:F1} km  •  Ölçek: {settings.scale:P0}");
            foreach (var m in modules) world.Log.Add($"{m.Name}: ({m.NewAnchor.x:F0}, {m.NewAnchor.y:F1}, {m.NewAnchor.z:F0}) yön {m.Yaw:F0}°");
            File.WriteAllText(RealMapBuilder.GeneratedFolder + "/import_report.txt", string.Join("\n", world.Log));
            Debug.Log("[BTC Map] Gerçek İstanbul kuruldu.\n" + string.Join("\n", world.Log));
        }

        private static GameObject Spawn(GameObject prefab, Transform parent, Vector3 pos, Quaternion rot)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            return go;
        }

        // ---------------------------------------------------------------- set pieces

        private static List<Module> PlaceModules(RealMapWorld w)
        {
            var list = new List<Module>();
            Vector2 pier = w.Local(KarakoyPier.lat, KarakoyPier.lon);
            Vector2 toSea = Vector2.up;
            if (w.NearestShore(pier, 500f, out var shore, out var sea)) { pier = shore; toSea = sea; }
            else Debug.LogWarning("[BTC Map] Karaköy kıyısı bulunamadı; iskele haritanın merkezine kondu.");
            float pierYaw = Mathf.Atan2(toSea.x, toSea.y) * Mathf.Rad2Deg;
            // the pier's land part is 28 m deep behind the quay edge
            AddModule(w, list, "Pier", new Vector3(-20f, 0f, 42f), Rect.MinMaxRect(-48f, 12f, 16f, 90f), pier - toSea * 0.8f, pierYaw,
                new Vector2(32f, 15f), new Vector2(-15f, 27f));

            Vector2 galata = FindNamed(w, "Galata Kulesi") ?? w.Local(GalataTower.lat, GalataTower.lon);
            float galataYaw = YawToSea(w, galata);
            AddModule(w, list, "Galata", new Vector3(-25f, 0f, -9f), Rect.MinMaxRect(-56f, -36f, 6f, 15f), galata, galataYaw,
                new Vector2(30f, 25f), new Vector2(-25f, -10f));

            Vector2 taksim = w.Local(TaksimSquare.lat, TaksimSquare.lon);
            AddModule(w, list, "Taksim", new Vector3(40f, 0f, -75.5f), Rect.MinMaxRect(14f, -107f, 66f, -44f), taksim, 0f,
                new Vector2(25f, 30.5f), new Vector2(40f, -75.5f));

            // Kız Kulesi: the islet is a closed coastline in OSM; keep its OSM building out (the tower model goes there)
            var kiz = w.Local(KizKulesi.lat, KizKulesi.lon);
            if (w.InBounds(kiz)) w.Flatten(kiz, 0f, new Vector2(30f, 30f), Elevation.ShoreHeight, 4f);

            Vector2 garage = w.Local(GaragePlace.lat, GaragePlace.lon);
            Vector2 toPier = (pier - garage).normalized;
            float garageYaw = Mathf.Atan2(toPier.x, toPier.y) * Mathf.Rad2Deg;   // the door (old +z) faces the pier
            AddModule(w, list, "Garage", new Vector3(-85.5f, 0f, -75.5f), Rect.MinMaxRect(-107f, -107f, -64f, -44f), garage, garageYaw,
                new Vector2(20.5f, 30.5f), new Vector2(-85.5f, -75.5f));
            return list;
        }

        private static void AddModule(RealMapWorld w, List<Module> list, string name, Vector3 oldAnchor, Rect oldRect, Vector2 newAnchor,
            float yaw, Vector2 halfFlat, Vector2 oldFlatCenter)
        {
            float h = Mathf.Max(Elevation.ShoreHeight, w.HeightAt(newAnchor));
            var m = new Module { Name = name, OldAnchor = oldAnchor, OldRect = oldRect, NewAnchor = new Vector3(newAnchor.x, h, newAnchor.y), Yaw = yaw };
            Vector3 flatCenter = m.Map(new Vector3(oldFlatCenter.x, 0f, oldFlatCenter.y));
            w.Flatten(new Vector2(flatCenter.x, flatCenter.z), yaw, halfFlat, h, 14f);
            list.Add(m);
        }

        private static float YawToSea(RealMapWorld w, Vector2 p)
        {
            if (!w.NearestShore(p, 1500f, out var shore, out _)) return 0f;
            Vector2 d = (shore - p).normalized;
            return Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        }

        private static Vector2? FindNamed(RealMapWorld w, string name)
        {
            foreach (var way in w.Osm.Ways.Values)
                if (way.Tag("name") == name && way.Nodes.Count > 2) return Poly.Centroid(w.Line(way));
            foreach (var p in w.Osm.Pois)
                if (p.Tag("name") == name) return w.Local(p.Pos);
            return null;
        }

        /// <summary>Karaköy pier of the hand-made map (old coordinates, quay edge at z = 42, sea towards +z).</summary>
        private static void PierSetPiece(BTCAssets a, Transform root, System.Random rng)
        {
            IstanbulSceneBuilder.Slab(a, root, -46f, 14f, 26f, 42f, "Quay_Stone");
            IstanbulSceneBuilder.Slab(a, root, -46f, 14f, 14f, 26f, "Asphalt_Wet");
            foreach (var (x0, x1) in new[] { (-46f, -24f), (-16f, 14f) })
            {
                float cx = (x0 + x1) * 0.5f, wdt = x1 - x0;
                EditorUtil.Box("SeaWall", root, new Vector3(cx, 0.55f, 41.8f), new Vector3(wdt, 0.8f, 0.4f), a.M("Quay_Stone"));
                EditorUtil.Box("Railing", root, new Vector3(cx, 1.05f, 41.8f), new Vector3(wdt, 0.06f, 0.06f), a.M("Metal_Dark"), false);
                EditorUtil.Invisible("SeaWall_Blocker", root, new Vector3(cx, 2.5f, 42f), new Vector3(wdt, 5f, 0.6f));
            }
            EditorUtil.Box("QuayWall", root, new Vector3(-16f, -2.5f, 42.5f), new Vector3(60f, 6f, 1f), a.M("Quay_Stone"));
            EditorUtil.Box("FerryPier", root, new Vector3(-20f, -0.05f, 52f), new Vector3(8f, 0.4f, 20f), a.M("Quay_Stone"));
            EditorUtil.Box("PierLegs", root, new Vector3(-20f, -4f, 52f), new Vector3(6f, 7f, 18f), a.M("Concrete"), false);
            foreach (float px in new[] { -24f, -16f })
            {
                EditorUtil.Box("PierRail", root, new Vector3(px, 0.65f, 52f), new Vector3(0.1f, 1f, 20f), a.M("Metal_Dark"));
                EditorUtil.Invisible("PierBlocker", root, new Vector3(px, 2.5f, 52f), new Vector3(0.5f, 5f, 20f));
            }
            EditorUtil.Box("PierEndRail", root, new Vector3(-20f, 0.65f, 62f), new Vector3(8f, 1f, 0.1f), a.M("Metal_Dark"));
            EditorUtil.Invisible("PierEndBlocker", root, new Vector3(-20f, 2.5f, 62.2f), new Vector3(8f, 5f, 0.5f));
            foreach (float px in new[] { -24.2f, -15.8f })
                EditorUtil.Box("ArchPost", root, new Vector3(px, 2.6f, 42.6f), new Vector3(0.5f, 5f, 0.5f), a.M("Metal_Dark"));
            SceneCommon.NeonSign(a, root, new Vector3(-20f, 5.4f, 42.4f), Vector3.back, "KARAKÖY İSKELESİ", 1, 8.6f, 1.3f);
            for (float x = -42f; x <= 12f; x += 12f)
            {
                if (Mathf.Abs(x + 20f) < 8f) continue;
                SceneCommon.Palm(a, root, new Vector3(x, 0.15f, 35.5f), rng);
                EditorUtil.Box("Bench", root, new Vector3(x + 6f, 0.4f, 39.5f), new Vector3(2f, 0.5f, 0.6f), a.M("Palm_Trunk"));
            }
            var boat = EditorUtil.Empty("BalikEkmek_Boat", root, new Vector3(4f, 0f, 47f)).transform;
            EditorUtil.Box("Hull", boat, new Vector3(0f, -1.0f, 0f), new Vector3(4.5f, 1.4f, 12f), a.M("Awning_Red"));
            EditorUtil.Box("Cabin", boat, new Vector3(0f, 0.6f, 0f), new Vector3(4f, 1.8f, 6f), a.M("Ferry_White"));
            SceneCommon.NeonSign(a, boat, new Vector3(0f, 2.0f, -3.1f), Vector3.back, "BALIK EKMEK", 2, 3.8f, 0.9f);
        }

        // ---------------------------------------------------------------- moving the gameplay

        private static void MoveGameplay(Transform gameplay, List<Module> modules, HashSet<Transform> skip, RealMapBuilder.Result res, RealMapWorld w)
        {
            var pier = modules.First(m => m.Name == "Pier");
            var leftovers = new List<Transform>();
            void Visit(Transform t)
            {
                if (skip.Contains(t)) return;
                bool group = t.childCount > 0 && t.position == Vector3.zero && t.GetComponents<Component>().Length == 1;
                if (group) { foreach (Transform c in t.Cast<Transform>().ToList()) Visit(c); return; }
                var m = modules.FirstOrDefault(x => x.Contains(t.position));
                bool civilian = t.name.StartsWith("Civilian");
                if (m == null && civilian) { leftovers.Add(t); return; }
                m ??= pier;   // fireworks, festival lights: relative to the pier, over the water
                t.SetPositionAndRotation(m.Map(t.position), m.Map(t.rotation));
            }
            foreach (Transform t in gameplay.Cast<Transform>().ToList()) Visit(t);

            // civilians from the old side streets: real pavements near the set pieces
            var spots = res.SidewalkPoints.Where(p => modules.Any(m => Vector3.Distance(p, m.NewAnchor) < 260f)).ToList();
            var rng = new System.Random(5);
            foreach (var t in leftovers)
            {
                if (spots.Count == 0) { t.SetPositionAndRotation(pier.Map(t.position), pier.Map(t.rotation)); continue; }
                var p = spots[rng.Next(spots.Count)];
                t.SetPositionAndRotation(p, Quaternion.Euler(0f, rng.Next(360), 0f));
            }
        }

        /// <summary>PART 8: drivable parked cars on real streets near the set pieces (spaced out, capped for performance).</summary>
        private static void RealParkedCars(BTCAssets a, Transform gameplay, RealMapBuilder.Result res, List<Module> modules)
        {
            if (a.ParkedCars == null || a.ParkedCars.Length == 0 || res.ParkingSpots.Count == 0) return;
            var root = EditorUtil.Empty("ParkedCars_Drivable", gameplay, new Vector3(0f, 0.001f, 0f)).transform;
            var rng = new System.Random(34);
            var placed = new List<Vector3>();
            const int Max = 32;
            Physics.SyncTransforms();   // freshly built colliders must be visible to the overlap test
            // nearest to the set pieces first, so every module gets cars around it
            var spots = res.ParkingSpots
                .Select(s => (s.pos, s.yaw, d: modules.Min(m => Vector3.Distance(s.pos, m.NewAnchor))))
                .Where(s => s.d < 420f && s.d > 18f)
                .OrderBy(s => s.d)
                .ToList();
            foreach (var s in spots)
            {
                if (placed.Count >= Max) break;
                if (placed.Any(p => (p - s.pos).sqrMagnitude < 28f * 28f)) continue;
                // keep clear of buildings: a car-sized box must be free (static env colliders)
                var rot = Quaternion.Euler(0f, s.yaw, 0f);
                if (Physics.CheckBox(s.pos + Vector3.up * 1.1f, new Vector3(1.1f, 0.7f, 2.6f), rot, ~((1 << EditorUtil.Layer("Ground")) | (1 << EditorUtil.Layer("Water")) | (1 << 2)), QueryTriggerInteraction.Ignore))
                    continue;
                BTCAssetFactory.SpawnParkedCar(a, root, s.pos + Vector3.up * 0.15f, s.yaw + (rng.Next(2) == 0 ? 0f : 180f), rng);
                placed.Add(s.pos);
            }
            Debug.Log($"[BTC Map] PART 8: {placed.Count} sürülebilir park hâlinde araç yerleştirildi.");
        }

        private static Bounds? NavVolume(List<Module> modules)
        {
            var b = new Bounds(modules[0].NewAnchor, Vector3.zero);
            foreach (var m in modules) b.Encapsulate(m.NewAnchor);
            b.Expand(new Vector3(500f, 0f, 500f));
            b.center = new Vector3(b.center.x, 40f, b.center.z);
            b.size = new Vector3(b.size.x, 160f, b.size.z);
            return b;
        }

        // ---------------------------------------------------------------- tram, ferry, rescue, probes

        private static Transform RealTram(BTCAssets a, Transform gameplay, RealMapBuilder.Result res)
        {
            if (res.TramLines.Count == 0 || res.TramLines[0].Count < 2) return null;
            var line = res.TramLines[0];
            var route = EditorUtil.Empty("TramRoute_T1", gameplay).transform;
            route.position = Vector3.up * 0.0001f;   // not a plain group: MoveGameplay must leave it alone
            var wps = new List<Transform>();
            for (int i = 0; i < line.Count; i++) wps.Add(EditorUtil.Empty("WP_" + i, route, line[i]).transform);
            var tram = EditorUtil.Empty("Tram_Nostalgic", gameplay, line[0]).transform;
            EditorUtil.Box("Body", tram, new Vector3(0f, 1.9f, 0f), new Vector3(2.5f, 2.9f, 11f), a.M("Tram_Red"));
            EditorUtil.Box("WindowBand", tram, new Vector3(0f, 2.3f, 0f), new Vector3(2.56f, 0.8f, 10f), a.M("Window_Warm"), false);
            EditorUtil.Box("Roof", tram, new Vector3(0f, 3.45f, 0f), new Vector3(2.3f, 0.2f, 10.6f), a.M("Ferry_White"), false);
            EditorUtil.Cylinder("Pantograph", tram, new Vector3(0f, 3.5f, 0f), 0.05f, 1.2f, a.M("Metal_Dark"), false);
            var mover = tram.gameObject.AddComponent<WaypointLoopMover>();
            EditorUtil.SetRefs(mover, "waypoints", wps);
            EditorUtil.SetFloat(mover, "speed", 8f);
            EditorUtil.SetFloat(mover, "turnSpeed", 60f);
            EditorUtil.SetBool(mover, "pingPong", true);
            EditorUtil.SetFloat(mover, "waitAtWaypoint", 0f);
            route.SetAsLastSibling();
            return tram;
        }

        private static void RealFerry(BTCAssets a, Transform gameplay, RealMapWorld w, Module pier)
        {
            Vector3 start = pier.Map(new Vector3(-20f, 0f, 75f));
            var usk = w.Local(UskudarPier.lat, UskudarPier.lon);
            if (!w.NearestShore(usk, 500f, out var shore, out var sea)) return;
            var a0 = new Vector2(start.x, start.z);
            var b0 = shore + sea * 60f;
            var pts = new List<Vector2> { a0 };
            // bend the route out into the strait if the straight line crosses land
            Vector2 mid = (a0 + b0) * 0.5f;
            Vector2 n = new Vector2(-(b0 - a0).y, (b0 - a0).x).normalized;
            for (int k = 0; k < 12; k++)
            {
                bool ok = true;
                Vector2 m = mid + n * (k % 2 == 0 ? k * 60f : -k * 60f);
                for (float t = 0f; t <= 1f && ok; t += 0.02f)
                    ok = w.IsWater(t < 0.5f ? Vector2.Lerp(a0, m, t * 2f) : Vector2.Lerp(m, b0, t * 2f - 1f));
                if (ok) { pts.Add(m); break; }
            }
            pts.Add(b0);
            var route = EditorUtil.Empty("FerryRoute_Karakoy_Uskudar", gameplay).transform;
            route.position = Vector3.up * 0.0001f;
            var wps = new List<Transform>();
            for (int i = 0; i < pts.Count; i++) wps.Add(EditorUtil.Empty("WP_" + i, route, new Vector3(pts[i].x, -0.8f, pts[i].y)).transform);
            var ferry = EditorUtil.Empty("Ferry_Vapur", gameplay, wps[0].position).transform;
            EditorUtil.Box("Hull", ferry, new Vector3(0f, 0.3f, 0f), new Vector3(6f, 1.6f, 18f), a.M("Ferry_Hull"));
            EditorUtil.Box("Deck1", ferry, new Vector3(0f, 2.1f, 0f), new Vector3(5.6f, 2f, 14f), a.M("Ferry_White"));
            EditorUtil.Box("Deck1_Windows", ferry, new Vector3(0f, 2.3f, 0f), new Vector3(5.66f, 0.7f, 13f), a.M("Window_Warm"), false);
            EditorUtil.Box("Deck2", ferry, new Vector3(0f, 3.7f, 1f), new Vector3(4.6f, 1.2f, 7f), a.M("Ferry_White"));
            EditorUtil.Cylinder("Funnel", ferry, new Vector3(0f, 4.3f, -1.5f), 0.6f, 2.2f, a.M("Ferry_Hull"), false);
            var mover = ferry.gameObject.AddComponent<WaypointLoopMover>();
            EditorUtil.SetRefs(mover, "waypoints", wps);
            EditorUtil.SetFloat(mover, "speed", 7f);
            EditorUtil.SetFloat(mover, "turnSpeed", 15f);
            EditorUtil.SetBool(mover, "pingPong", true);
            EditorUtil.SetFloat(mover, "waitAtWaypoint", 12f);
        }

        private static void WaterRescue(Transform gameplay, RealMapWorld w)
        {
            Vector2 c = (w.Min + w.Max) * 0.5f, s = w.Max - w.Min;
            var go = EditorUtil.Empty("WaterRescue (PART 7)", gameplay, new Vector3(c.x, RealMapWorld.SeaLevel - 0.6f, c.y));
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(s.x + 400f, 0.5f, s.y + 400f);
            var rescue = go.AddComponent<WaterRescue>();
            var points = new List<Transform>();
            foreach (var (name, p) in new[] { ("Karakoy", KarakoyPier), ("Uskudar", UskudarPier), ("Kabatas", KabatasPier), ("Eminonu", EminonuPier) })
            {
                var local = w.Local(p.lat, p.lon);
                if (!w.InBounds(local) || !w.NearestShore(local, 600f, out var shore, out var sea)) continue;
                var t = EditorUtil.Empty("RescuePoint_" + name, go.transform).transform;
                t.SetPositionAndRotation(w.Ground(shore - sea * 15f, 0.3f), Quaternion.LookRotation(new Vector3(-sea.x, 0f, -sea.y)));
                points.Add(t);
            }
            EditorUtil.SetRefs(rescue, "rescuePoints", points);
        }

        private static void Probes(Transform lighting, List<Module> modules)
        {
            foreach (var m in modules)
            {
                var go = EditorUtil.Empty("ReflectionProbe_" + m.Name, lighting, m.NewAnchor + Vector3.up * 10f);
                var p = go.AddComponent<ReflectionProbe>();
                p.mode = UnityEngine.Rendering.ReflectionProbeMode.Baked;
                p.size = new Vector3(260f, 80f, 260f);
                p.boxProjection = false;
                p.resolution = 128;
            }
        }
    }
}
