using System.Collections.Generic;
using System.Linq;
using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.Missions;
using BelowTheCity.World;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 2 content for BTC_Istanbul: NavMesh, civilians + wander network, mission targets
    /// (van, pier, receiver, Galata signals, metro entrance), checkpoints, throwables.
    /// </summary>
    internal static class IstanbulPopulator
    {
        public static void Populate(BTCAssets a, Transform env, Transform gameplay, GameObject van)
        {
            NavMeshBaker.Bake(env.gameObject, BTCPaths.Scenes + "/BTC_Istanbul_NavMesh.asset");

            var rng = new System.Random(1923);
            var points = WanderPoints(gameplay);
            Civilians(a, gameplay, points, rng);
            MissionContent(a, env, gameplay, van);
            Checkpoints(gameplay);
            Throwables(a, gameplay);
            DualWorld(a, env, gameplay);
            SideJobsBuilder.Build(a, gameplay);   // PART 8: side jobs, gunfights, chases, races, deliveries
            StoryCombatBuilder.Build(a, gameplay);   // PART 9: chase + ambush + reinforcements in Chapter 1
            StoryCombatBuilder.BuildChapter2(a, gameplay);   // PART 10.2: drone chase + Galata siege in Chapter 2
            StoryCombatBuilder.DecorateSideJobs(a, gameplay.Find("SideJobs (PART 8)"));
            CrateBuilder.Build(a, gameplay);         // PART 10: supply crates ("kutu açılımı")
        }

        // ================================================================ PART 3: Dual World reactions on the surface

        /// <summary>
        /// Blackout after the delivery (lamps + neon + tram off) until District Zero's nodes restore the grid;
        /// fireworks and festival lights once the core is awake. Also the spawn used by the surface lift.
        /// </summary>
        private static void DualWorld(BTCAssets a, Transform env, Transform gameplay)
        {
            var root = EditorUtil.Empty("DualWorld (PART 3)", gameplay).transform;

            var lamps = EditorUtil.Empty("Blackout_StreetLamps", root).AddComponent<WorldConditionActivator>();
            var lampSo = new SerializedObject(lamps);
            lampSo.FindProperty("condition.requiredFlag").stringValue = WorldFlags.PackageDelivered;
            lampSo.FindProperty("condition.surfacePower").enumValueIndex = (int)PowerRequirement.PowerOff;
            lampSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtil.SetBool(lamps, "activeWhenTrue", false);
            EditorUtil.SetRefs(lamps, "roots", new[] { env.Find("StreetLamps") });
            EditorUtil.SetString(lamps, "lightNameFilter", "Light");
            EditorUtil.SetString(lamps, "rendererNameFilter", "Head");

            var neon = EditorUtil.Empty("Blackout_Neon", root).AddComponent<WorldConditionActivator>();
            var neonSo = new SerializedObject(neon);
            neonSo.FindProperty("condition.requiredFlag").stringValue = WorldFlags.PackageDelivered;
            neonSo.FindProperty("condition.surfacePower").enumValueIndex = (int)PowerRequirement.PowerOff;
            neonSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtil.SetBool(neon, "activeWhenTrue", false);
            EditorUtil.SetRefs(neon, "roots", new[] { env });
            EditorUtil.SetString(neon, "lightNameFilter", "NeonLight");
            EditorUtil.SetString(neon, "rendererNameFilter", "Tube_");
            var tram = gameplay.Find("Tram_Nostalgic");
            if (tram != null && tram.TryGetComponent<WaypointLoopMover>(out var tramMover))
                EditorUtil.SetRefs(neon, "behaviours", new Behaviour[] { tramMover });

            // PART 6: the lit windows and shop fronts of the textured facades go dark in the blackout too.
            foreach (var filter in new[] { "Building", "Shop_Glass" })
            {
                var dark = EditorUtil.Empty("Blackout_" + filter, root).AddComponent<WorldConditionActivator>();
                var darkSo = new SerializedObject(dark);
                darkSo.FindProperty("condition.requiredFlag").stringValue = WorldFlags.PackageDelivered;
                darkSo.FindProperty("condition.surfacePower").enumValueIndex = (int)PowerRequirement.PowerOff;
                darkSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtil.SetBool(dark, "activeWhenTrue", false);
                EditorUtil.SetRefs(dark, "roots", new[] { env });
                EditorUtil.SetString(dark, "lightNameFilter", "__no_lights__");   // "" would match every light
                EditorUtil.SetString(dark, "rendererNameFilter", filter);
            }

            // Celebration: fireworks over the Bosphorus + warm festival lights on the quay
            var party = EditorUtil.Empty("CityAwake_Celebration", root);
            VFXFactory.Fireworks("Fireworks_West", party.transform, new Vector3(-40f, 18f, 75f), new Color(1f, 0.75f, 0.3f), new Color(0.3f, 0.9f, 1f), 1.4f);
            VFXFactory.Fireworks("Fireworks_East", party.transform, new Vector3(30f, 22f, 85f), new Color(1f, 0.3f, 0.4f), new Color(1f, 0.9f, 0.5f), 1.9f);
            for (int i = 0; i < 5; i++)
            {
                var l = EditorUtil.Empty("FestivalLight_" + i, party.transform, new Vector3(-80f + i * 40f, 6f, 38f)).AddComponent<Light>();
                l.type = LightType.Point;
                l.color = i % 2 == 0 ? new Color(1f, 0.7f, 0.3f) : new Color(0.3f, 0.9f, 1f);
                l.range = 22f;
                l.intensity = 4f;
                l.shadows = LightShadows.None;
            }
            party.SetActive(false);
            var awake = EditorUtil.Empty("CityAwake_Activator", root).AddComponent<WorldConditionActivator>();
            var awakeSo = new SerializedObject(awake);
            awakeSo.FindProperty("condition.requiredFlag").stringValue = WorldFlags.CoreActivated;
            awakeSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtil.SetBool(awake, "activeWhenTrue", true);
            EditorUtil.SetRefs(awake, "objects", new[] { party });

            var ret = EditorUtil.Empty("Spawn_SurfaceReturn", gameplay, new Vector3(-25f, 2.6f, -18f));
            EditorUtil.SetString(ret.AddComponent<SpawnPoint>(), "spawnId", "surface_return");

            // PART 5: chapter 2 starts at Karaköy pier after the delivery, facing Galata
            var ch2 = EditorUtil.Empty("Spawn_Chapter2_Karakoy", gameplay, new Vector3(-14f, 0.3f, 24f));
            ch2.transform.rotation = Quaternion.Euler(0f, 200f, 0f);
            EditorUtil.SetString(ch2.AddComponent<SpawnPoint>(), "spawnId", "ch2_karakoy");
        }

        // ---------------------------------------------------------------- civilians

        private static List<Vector3> WanderPoints(Transform gameplay)
        {
            var list = new List<Vector3>();
            for (float x = -90f; x <= 90f; x += 15f)
            {
                if (Mathf.Abs(x + 20f) < 6f) continue;
                list.Add(new Vector3(x, 0.15f, 31f));
                list.Add(new Vector3(x + 7f, 0.15f, 38f));
            }
            list.AddRange(new[]
            {
                new Vector3(-35f, 2.5f, -15f), new Vector3(-15f, 2.5f, -15f), new Vector3(-35f, 2.5f, 1f),
                new Vector3(-15f, 2.5f, 1f), new Vector3(-26f, 2.5f, 4f),
                new Vector3(25f, 0.15f, -55f), new Vector3(55f, 0.15f, -58f), new Vector3(25f, 0.15f, -80f),
                new Vector3(55f, 0.15f, -82f), new Vector3(40f, 0.15f, -66f), new Vector3(40f, 0.15f, -88f),
                new Vector3(32f, 0.15f, -70f), new Vector3(48f, 0.15f, -84f)
            });
            foreach (float z in new[] { -30f, -15f, 0f, 10f })
            {
                list.Add(new Vector3(-67.3f, 0.15f, z));
                list.Add(new Vector3(17.3f, 0.15f, z));
                list.Add(new Vector3(62.7f, 0.15f, z));
            }
            foreach (float x in new[] { -100f, -85f, 25f, 45f, 85f, 98f })
                list.Add(new Vector3(x, 0.15f, 12.9f));

            var root = EditorUtil.Empty("WanderPoints", gameplay).transform;
            for (int i = 0; i < list.Count; i++)
                EditorUtil.Empty("WP_" + i, root, list[i]).AddComponent<WanderPoint>();
            return list;
        }

        private static void Civilians(BTCAssets a, Transform gameplay, List<Vector3> points, System.Random rng)
        {
            var root = EditorUtil.Empty("Civilians", gameplay).transform;
            // PART 10.1: the name follows the model (no more "Zeynep" on a man)
            string[] female = { "Ayşe", "Zeynep", "Elif", "Selin", "Derya", "Nur", "Ece", "Sena", "Melis", "Buse" };
            string[] male = { "Mehmet", "Can", "Burak", "Emre", "Kerem", "Ali", "Mert", "Okan", "Serkan", "Tolga" };
            int fi = 0, mi = 0;
            for (int i = 0; i < 16; i++)
            {
                var p = points[rng.Next(points.Count)];
                var prefab = a.CivilianVariants != null && a.CivilianVariants.Length > 0
                    ? a.CivilianVariants[i % a.CivilianVariants.Length]   // PART 8: real people, every model in turn
                    : a.Civilian;
                var npc = Spawn(prefab, root, p + new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f),
                    Quaternion.Euler(0f, rng.Next(360), 0f));
                bool isFemale = prefab != null && prefab.name.Contains("Female");
                string name = isFemale ? female[fi++ % female.Length] : male[mi++ % male.Length];
                npc.name = "Civilian_" + name;
                var brain = npc.GetComponent<CivilianBrain>();
                EditorUtil.SetString(brain, "displayName", name);
                var body = npc.transform.Find("Visual/Body");
                if (body != null) body.GetComponent<Renderer>().sharedMaterial = a.M("Civ_" + (1 + rng.Next(6)));
                npc.GetComponent<UnityEngine.AI.NavMeshAgent>().avoidancePriority = 40 + rng.Next(30);
            }

            // Mission NPC: Kemal Usta waits at the pier
            var kemalPrefab = a.CivilianVariants != null ? a.CivilianVariants.FirstOrDefault(v => v != null && v.name.EndsWith("Male_Adult_10")) : null;   // PART 8: older man
            if (kemalPrefab == null) kemalPrefab = a.Civilian;
            var kemal = Spawn(kemalPrefab, root, new Vector3(-27f, 0.15f, 39.2f), Quaternion.Euler(0f, 90f, 0f));
            kemal.name = "Civilian_KemalUsta (receiver)";
            var kb = kemal.GetComponent<CivilianBrain>();
            EditorUtil.SetRef(kb, "profile", a.ShopkeeperProfile);
            EditorUtil.SetString(kb, "displayName", "Kemal Usta");
            EditorUtil.SetString(kb, "missionTargetId", "receiver");
            EditorUtil.SetStrings(kb, "customLines", new[]
            {
                "Paket mi? Bana mı? Hmm… Bu kutu titriyor evlat.",
                "Gençliğimde bu iskeleden her sabah vapura binerdim.",
                "Taksim metrosu? Yıllardır bir peronu kapalı, kimse nedenini bilmez."
            });
            var kBody = kemal.transform.Find("Visual/Body");
            if (kBody != null) kBody.GetComponent<Renderer>().sharedMaterial = a.M("Civ_6");
            Target(kemal, "receiver", new Vector3(0f, 2.2f, 0f));
        }

        // ---------------------------------------------------------------- missions

        private static void MissionContent(BTCAssets a, Transform env, Transform gameplay, GameObject van)
        {
            var root = EditorUtil.Empty("MissionContent", gameplay).transform;

            // M1: van + pier
            Target(van, "delivery_van", new Vector3(0f, 2.5f, 0f));
            Zone(root, "pier_dropoff", new Vector3(-20f, 1.2f, 33f), new Vector3(16f, 3f, 12f));

            // a short warm-up in the garage, then a calm drive around by the eastern avenue
            Zone(root, "warmup_walk", new Vector3(-88.5f, 1.5f, -70f), new Vector3(4f, 3f, 4f));
            Zone(root, "warmup_run", new Vector3(-92f, 1.5f, -94f), new Vector3(7f, 3f, 5f));
            Zone(root, "calm_drive", new Vector3(70f, 1.2f, -18f), new Vector3(12f, 3f, 6f));

            // M2: Galata signals + core
            Signal(a, root, "signal_1", new Vector3(-40f, 0.2f, 13.4f));
            // PART 10.2: signals 2 and 3 became a drone chase and the Galata siege (StoryCombatBuilder)
            Zone(root, "galata_core", new Vector3(-25f, 3.8f, -2.8f), new Vector3(7f, 3f, 3f));

            // M3: metro entrance (built by the PART 1 Taksim block)
            var entrance = GameObject.Find("MetroEntrance_Trigger");
            if (entrance != null)
            {
                var travel = entrance.AddComponent<SceneTransitionTrigger>();
                EditorUtil.SetString(travel, "targetScene", SceneIds.Metro);
                EditorUtil.SetString(travel, "targetSpawnId", "metro_from_taksim");
                EditorUtil.SetString(travel, "requiredFlag", WorldFlags.SignalTraced);
                EditorUtil.SetString(travel, "lockedMessage", "Metro girişi kapalı. (Önce sinyalin izini sür.)");
                Target(entrance, "metro_entrance", Vector3.up);
            }
            else Debug.LogWarning("[BTC Setup] MetroEntrance_Trigger not found.");

            var exit = EditorUtil.Empty("Spawn_MetroExit", gameplay, new Vector3(57f, 0.3f, -62f));
            exit.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            EditorUtil.SetString(exit.AddComponent<SpawnPoint>(), "spawnId", "metro_exit_taksim");
        }

        internal static void Target(GameObject go, string id, Vector3 offset)
        {
            var t = EditorUtil.GetOrAdd<MissionTarget>(go);
            EditorUtil.SetString(t, "targetId", id);
            EditorUtil.SetVector3(t, "markerOffset", offset);
        }

        internal static GameObject Zone(Transform parent, string id, Vector3 center, Vector3 size)
        {
            var go = EditorUtil.Invisible("Zone_" + id, parent, center, size);
            go.GetComponent<BoxCollider>().isTrigger = true;
            go.layer = 2; // Ignore Raycast
            EditorUtil.SetString(go.AddComponent<MissionTriggerZone>(), "zoneId", id);
            Target(go, id, Vector3.zero);
            return go;
        }

        private static void Signal(BTCAssets a, Transform parent, string id, Vector3 pos)
        {
            var root = EditorUtil.Empty("Signal_" + id, parent, pos);
            // Always-visible antenna (subtle) + hidden glow revealed by the scanner pulse
            EditorUtil.Cylinder("Antenna", root.transform, Vector3.zero, 0.04f, 1.4f, a.M("Metal_Dark"), false);
            EditorUtil.Box("Box", root.transform, new Vector3(0f, 0.2f, 0f), new Vector3(0.35f, 0.4f, 0.25f), a.M("Metal_Dark"));
            var glow = EditorUtil.Empty("RevealGlow", root.transform);
            EditorUtil.Prim(PrimitiveType.Sphere, "Orb", glow.transform, new Vector3(0f, 1.6f, 0f), Vector3.one * 0.6f, a.M("Signal_Glow"), false);
            var l = EditorUtil.Empty("Light", glow.transform, new Vector3(0f, 1.6f, 0f)).AddComponent<Light>();
            l.type = LightType.Point;
            l.color = new Color(0.3f, 0.85f, 1f);
            l.range = 8f;
            l.intensity = 4f;
            l.shadows = LightShadows.None;
            var st = root.AddComponent<ScanTarget>();
            EditorUtil.SetString(st, "targetId", id);
            EditorUtil.SetRef(st, "revealVisual", glow);
            Target(root, id, new Vector3(0f, 1.5f, 0f));
        }

        // ---------------------------------------------------------------- checkpoints / props

        internal static void AddCheckpoint(Transform parent, string id, Vector3 center, Vector3 size, float yaw)
        {
            var go = EditorUtil.Invisible("Checkpoint_" + id, parent, center, size);
            go.GetComponent<BoxCollider>().isTrigger = true;
            go.layer = 2;
            var respawn = EditorUtil.Empty("Respawn", go.transform);
            respawn.transform.position = new Vector3(center.x, center.y - size.y * 0.5f + 0.2f, center.z);
            respawn.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var cp = go.AddComponent<Checkpoint>();
            EditorUtil.SetString(cp, "checkpointId", id);
            EditorUtil.SetRef(cp, "respawnPoint", respawn.transform);
        }

        private static void Checkpoints(Transform gameplay)
        {
            var root = EditorUtil.Empty("Checkpoints", gameplay).transform;
            AddCheckpoint(root, "garage", new Vector3(-86f, 1.65f, -57f), new Vector3(24f, 3f, 3f), 0f);
            AddCheckpoint(root, "calm_drive", new Vector3(70f, 1.65f, -27f), new Vector3(12f, 3f, 3f), 0f);   // just before the chase
            AddCheckpoint(root, "pier", new Vector3(-20f, 1.65f, 28.5f), new Vector3(14f, 3f, 3f), 0f);
            AddCheckpoint(root, "galata", new Vector3(-25f, 4f, -20f), new Vector3(12f, 3f, 3f), 0f);
            AddCheckpoint(root, "taksim_metro", new Vector3(57f, 1.65f, -64f), new Vector3(8f, 3f, 3f), 180f);
        }

        private static void Throwables(BTCAssets a, Transform gameplay)
        {
            var root = EditorUtil.Empty("Throwables", gameplay).transform;
            foreach (var p in new[] { new Vector3(-98.3f, 1.35f, -88.6f), new Vector3(-98.3f, 1.35f, -88f), new Vector3(-98.5f, 1.35f, -87.4f) })
                Spawn(a.ThrowableCan, root, p, Quaternion.identity);
        }

        internal static GameObject Spawn(GameObject prefab, Transform parent, Vector3 pos, Quaternion rot)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            return go;
        }
    }
}
