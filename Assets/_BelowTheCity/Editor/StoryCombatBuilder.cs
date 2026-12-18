using System.Collections.Generic;
using BelowTheCity.Combat;
using BelowTheCity.Missions;
using UnityEditor;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 9: action inside Chapter 1 ("Son Teslimat"), in the hand-made map's coordinates
    /// (RealMapScene moves every object to its set piece, like the side jobs):
    ///   1. two black SUVs chase the delivery van from the garage (shoot from the window or ram them),
    ///   2. ambush at Karaköy pier: 5 gunmen, red barrels,
    ///   3. after the hand-over: reinforcements + a third SUV; protect Kemal Usta.
    /// </summary>
    internal static class StoryCombatBuilder
    {
        private static BTCAssets A;
        private static Transform Root;
        private static System.Random Rng;

        public static void Build(BTCAssets a, Transform gameplay)
        {
            if (a.EnemyGuardMale == null || a.Pursuer == null || a.Barrel == null) { Debug.LogWarning("[BTC Setup] PART 9 prefabs missing - no story gunfights."); return; }
            A = a;
            Rng = new System.Random(1453);
            Root = EditorUtil.Empty("StoryCombat (PART 9)", gameplay).transform;

            // ---- 1. chase: live while driving to the pier and during the ambush there
            var chase = Group("Ch1_Chase");
            var suvs = Container(chase, "PursuitSUVs");
            // PART 10.3: they wait on the Galata street (on the way to the pier), not inside the garage
            Pursuer(suvs, new Vector3(-46f, 0.3f, -30f), 90f);
            Pursuer(suvs, new Vector3(-55f, 0.3f, -30f), 90f);
            Encounter(chase, "chase", new Vector3(-86f, 0.2f, -48f), new[] { "pier_dropoff", "pier_ambush" }, null,
                "Deniz! Galata yolunda iki siyah SUV bekliyor, paketin peşindeler! Yaklaşınca peşine düşecekler. SOL TIK ile camdan ateş et — sunroof'taki adamı vurursan SUV hemen çöker!",
                new GameObject[] { suvs.gameObject });

            // ---- 2. ambush at the pier
            var ambush = Group("Ch1_PierAmbush");
            var gunmen = Container(ambush, "Gunmen");
            Enemy(gunmen, A.EnemyGuardMale, new Vector3(-44f, 0.2f, 24f), 90f);
            Enemy(gunmen, A.EnemyGuardFemale, new Vector3(-2f, 0.2f, 24f), -90f);
            Enemy(gunmen, A.EnemyGuardMale, new Vector3(-34f, 0.2f, 18f), 45f);
            Enemy(gunmen, A.EnemySoldier, new Vector3(8f, 0.2f, 20f), -60f);
            var props = Container(ambush, "Props");
            Barrel(props, new Vector3(-38f, 0.2f, 21f));
            Barrel(props, new Vector3(-37.2f, 0.2f, 21.6f));
            Barrel(props, new Vector3(-12f, 0.2f, 19f));
            Barrel(props, new Vector3(5f, 0.2f, 23f));
            Spawn(props, A.HealthPickup, new Vector3(-20f, 0.2f, 30f));
            Spawn(props, A.HealthPickup, new Vector3(-36f, 0.2f, 30f));
            Spawn(props, A.AmmoPickup, new Vector3(-24f, 0.2f, 30f));
            Encounter(ambush, "ambush", new Vector3(-20f, 0.2f, 28f), new[] { "pier_ambush" }, "pier_ambush",
                "PUSU! İskelede 4 silahlı adam var! Arabadan in, siper al (Sağ tık nişan, Sol tık ateş). Kırmızı varilleri vurursan patlar!",
                new GameObject[] { gunmen.gameObject, props.gameObject }, "Kemal Usta");

            // ---- 3. reinforcements after the hand-over
            var wave = Group("Ch1_Reinforcements");
            var men = Container(wave, "Gunmen");
            Enemy(men, A.EnemyGuardMale, new Vector3(-46f, 0.2f, 18f), 90f);
            Enemy(men, A.EnemySoldier, new Vector3(10f, 0.2f, 17f), -90f);
            Enemy(men, A.EnemyGuardFemale, new Vector3(-24f, 0.2f, 16f), 0f);
            Enemy(men, A.EnemyGuardMale, new Vector3(14f, 0.2f, 28f), -90f);
            var suv3 = Container(wave, "PursuitSUV");
            Pursuer(suv3, new Vector3(14f, 0.3f, 17f), -90f);
            var props2 = Container(wave, "Props");
            Barrel(props2, new Vector3(-40f, 0.2f, 26f));
            Barrel(props2, new Vector3(8f, 0.2f, 26f));
            Barrel(props2, new Vector3(8.8f, 0.2f, 26.5f));
            Spawn(props2, A.AmmoPickup, new Vector3(-16f, 0.2f, 28f));
            Spawn(props2, A.HealthPickup, new Vector3(-6f, 0.2f, 30f));
            Spawn(props2, A.HealthPickup, new Vector3(-30f, 0.2f, 32f));
            Encounter(wave, "reinforcements", new Vector3(-20f, 0.2f, 27f), new[] { "pier_reinforcements" }, "pier_reinforcements",
                "Onlar paketin peşinde! Dükkânın arkasına saklanıyorum, durdur onları evlat!",
                new GameObject[] { men.gameObject, suv3.gameObject, props2.gameObject }, "Kemal Usta");
        }

        // ---------------------------------------------------------------- Chapter 2 (PART 10.2)

        /// <summary>Drone chase through the city, then the siege at Galata Tower.</summary>
        public static void BuildChapter2(BTCAssets a, Transform gameplay)
        {
            if (a.Drone == null || a.EnemyGuardMale == null) return;
            A = a;
            Rng = new System.Random(1923);
            Root = gameplay.Find("StoryCombat (PART 9)");
            if (Root == null) Root = EditorUtil.Empty("StoryCombat (PART 9)", gameplay).transform;

            // ---- drone chase (also live while you take its core)
            var chase = Group("Ch2_DroneChase");
            var route = new[]
            {
                new Vector3(-48f, 0.2f, -30f), new Vector3(24f, 0.2f, -50f), new Vector3(60f, 0.2f, -100f),
                new Vector3(-86f, 0.2f, -50f), new Vector3(-6f, 0.2f, 17f), new Vector3(-40f, 0.2f, -30f)
            };
            var wps = new List<Transform>();
            for (int i = 0; i < route.Length; i++) wps.Add(EditorUtil.Empty("DroneRoute_" + i, chase, route[i]).transform);
            var droneBox = Container(chase, "Drone");
            var drone = IstanbulPopulator.Spawn(A.Drone, droneBox, new Vector3(-38f, 7.2f, 10.5f), Quaternion.Euler(0f, 180f, 0f));
            EditorUtil.SetRefs(drone.GetComponent<SignalDrone>(), "route", wps);
            var escort = Container(chase, "EscortSUV");
            Pursuer(escort, new Vector3(-50f, 0.3f, -32f), 90f);
            var extras = Container(chase, "Pickups");
            Spawn(extras, A.AmmoPickup, new Vector3(-30f, 0.2f, 12.5f));
            Encounter(chase, "drone", new Vector3(-36f, 0.2f, 8f), new[] { "drone_down", "drone_core" }, null,
                "Sinyal bir drondan geliyor ve kaçıyor! Arabaya atla, peşine düş. Yaklaşınca nişan al ya da camdan ateş et (Sol tık). Uzaklaşırsan seni bekler.",
                new GameObject[] { droneBox.gameObject, escort.gameObject, extras.gameObject }, "Bilinmeyen Numara");

            // ---- siege at Galata Tower
            var siege = Group("Ch2_GalataSiege");
            var men = Container(siege, "Gunmen");
            Enemy(men, A.EnemySoldier, new Vector3(-25f, 2.6f, -6f), 180f);
            Enemy(men, A.EnemyGuardMale, new Vector3(-38f, 2.6f, -14f), 90f);
            Enemy(men, A.EnemyGuardFemale, new Vector3(-12f, 2.6f, -14f), -90f);
            Enemy(men, A.EnemyGuardMale, new Vector3(-34f, 2.6f, 2f), 135f);
            Enemy(men, A.EnemySoldier, new Vector3(-16f, 2.6f, 2f), -135f);
            var props = Container(siege, "Props");
            Barrel(props, new Vector3(-30f, 2.55f, -10f));
            Barrel(props, new Vector3(-30.8f, 2.55f, -10.6f));
            Barrel(props, new Vector3(-19f, 2.55f, -4f));
            Barrel(props, new Vector3(-40f, 2.55f, -4f));
            Spawn(props, A.HealthPickup, new Vector3(-44f, 2.55f, -22f));
            Spawn(props, A.AmmoPickup, new Vector3(-8f, 2.55f, -22f));
            Spawn(props, A.AmmoPickup, new Vector3(-42f, 2.55f, 4f));
            Spawn(props, A.AmmoPickup, new Vector3(-10f, 2.55f, 4f));
            Spawn(props, A.HealthPickup, new Vector3(-25f, 2.55f, -22f));
            Encounter(siege, "siege", new Vector3(-25f, 2.6f, -18f), new[] { "galata_siege" }, "galata_siege",
                "Kulenin önü dolu! 5 silahlı var. Variller meydanın ortasında — iyi kullan. El bombası: G.",
                new GameObject[] { men.gameObject, props.gameObject }, "Bilinmeyen Numara", "m2_unknown_signal");
        }

        // ---------------------------------------------------------------- side-job extras (barrels + a chase SUV)

        public static void DecorateSideJobs(BTCAssets a, Transform sideJobsRoot)
        {
            if (a.Barrel == null || sideJobsRoot == null) return;
            A = a;
            void AddTo(string jobGroup, string container, Vector3[] barrels, Vector3? suv = null)
            {
                var g = sideJobsRoot.Find(jobGroup);
                if (g == null) return;
                var logic = g.GetComponentInChildren<BelowTheCity.SideJobs.SideJob>(true);
                var c = Container(g, container);
                foreach (var p in barrels) Barrel(c, p);
                if (suv.HasValue) Pursuer(c, suv.Value, 0f);
                if (logic != null)
                {
                    var list = new List<GameObject>(logic.content) { c.gameObject };
                    logic.content = list.ToArray();
                    EditorUtility.SetDirty(logic);
                }
            }
            AddTo("Job1_GalataRaid", "Barrels", new[] { new Vector3(-31f, 2.55f, -16f), new Vector3(-17f, 2.55f, -5f), new Vector3(-33f, 2.55f, 0f) });
            AddTo("Job2_PierDefence", "Barrels", new[] { new Vector3(-38f, 0.2f, 20f), new Vector3(2f, 0.2f, 21f) });
            AddTo("Job3_RunawayVan", "Escort", new[] { new Vector3(26f, 0.2f, -60f) }, new Vector3(36f, 0.3f, -58f));
        }

        // ---------------------------------------------------------------- helpers

        private static Transform Group(string name) => EditorUtil.Empty(name, Root).transform;
        private static Transform Container(Transform parent, string name) => EditorUtil.Empty(name, parent).transform;

        private static void Enemy(Transform parent, GameObject prefab, Vector3 pos, float yaw)
        {
            var go = IstanbulPopulator.Spawn(prefab, parent, pos, Quaternion.Euler(0f, yaw, 0f));
            EditorUtil.SetString(go.GetComponent<EnemyBrain>(), "groupId", "story");
        }

        private static void Pursuer(Transform parent, Vector3 pos, float yaw) =>
            IstanbulPopulator.Spawn(A.Pursuer, parent, pos, Quaternion.Euler(0f, yaw, 0f));

        private static void Barrel(Transform parent, Vector3 pos) =>
            IstanbulPopulator.Spawn(A.Barrel, parent, pos, Quaternion.Euler(0f, Rng != null ? Rng.Next(360) : 0f, 0f));

        private static void Spawn(Transform parent, GameObject prefab, Vector3 pos) =>
            IstanbulPopulator.Spawn(prefab, parent, pos, Quaternion.identity);

        private static void Encounter(Transform group, string name, Vector3 pos, string[] during, string defeatId, string message,
            GameObject[] content, string sender = "Karaköy Kargo — Şef", string missionId = "m1_last_delivery")
        {
            var go = EditorUtil.Empty("Encounter_" + name, group, pos);   // not at the origin: MoveGameplay moves it like any object
            var e = go.AddComponent<StoryEncounter>();
            if (name == "drone") missionId = "m2_unknown_signal";
            EditorUtil.SetString(e, "missionId", missionId);
            EditorUtil.SetStrings(e, "activeDuring", during);
            EditorUtil.SetString(e, "defeatId", defeatId ?? "");
            EditorUtil.SetRefs(e, "content", content);
            EditorUtil.SetString(e, "messageSender", sender);
            EditorUtil.SetString(e, "startMessage", message);
        }
    }
}
