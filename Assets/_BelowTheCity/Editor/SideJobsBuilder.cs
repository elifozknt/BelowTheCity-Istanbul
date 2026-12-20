using System.Collections.Generic;
using System.Linq;
using BelowTheCity.Combat;
using BelowTheCity.Missions;
using BelowTheCity.SideJobs;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 8: six side jobs ("Yan İşler") placed in the hand-made map's coordinates. On the real OSM map
    /// RealMapScene.MoveGameplay carries every object to its set piece (each job is a plain group, so its
    /// children are moved one by one with the module they stand in).
    ///   1 Galata Baskını     - gunfight on the Galata plaza, grab the case, bring it to the pier
    ///   2 İskele Savunması   - hold the pier with Kemal Usta against two waves
    ///   3 Kaçak Kamyonet     - car chase: ram the runaway van 4 times, then fight its crew
    ///   4 Boğaz Yarışı       - timed checkpoint race across the city (vehicle)
    ///   5 Kayıp Kargolar     - collect 8 packages across the city before time runs out
    ///   6 Taksi Ustası       - pick up and drop two passengers with the taxi against the clock
    /// </summary>
    internal static class SideJobsBuilder
    {
        private static BTCAssets A;
        private static Transform Root;
        private static System.Random Rng;

        public static void Build(BTCAssets a, Transform gameplay)
        {
            if (a.EnemyGuardMale == null || a.AmmoPickup == null) { Debug.LogWarning("[BTC Setup] PART 8 prefabs missing - no side jobs."); return; }
            A = a;
            Rng = new System.Random(808);
            Root = EditorUtil.Empty("SideJobs (PART 8)", gameplay).transform;

            var jobs = new List<SideJob>
            {
                GalataRaid(), PierDefence(), RunawayVan(), Race(), LostCargo(), TaxiMaster()
            };

            var systems = EditorUtil.Empty("SideJobSystems", Root, new Vector3(0f, 0.001f, 0f));   // not a plain group: stays put
            var mgr = systems.AddComponent<SideJobManager>();
            EditorUtil.SetRefs(mgr, "jobs", jobs);
            var fx = systems.AddComponent<ShotEffects>();
            EditorUtil.SetRef(fx, "tracerMaterial", a.M("Tracer"));
            var sparks = VFXFactory.Sparks("ImpactSparks", systems.transform, Vector3.zero, new Color(1f, 0.75f, 0.35f), false);
            var em = sparks.emission;
            em.rateOverTime = 0f;   // ShotEffects emits bursts by hand
            EditorUtil.SetRef(fx, "impactSparks", sparks);
            var particleMat = VFXFactory.ParticleMaterial();
            if (particleMat != null) EditorUtil.SetRef(fx, "explosionMaterial", particleMat);   // PART 9
        }

        // ================================================================ jobs

        private static SideJob GalataRaid()
        {
            var g = Group("Job1_GalataRaid");
            var thugs = Container(g, "Thugs");
            Enemy(thugs, "galata_thugs", A.EnemyGuardMale, new Vector3(-38f, 2.6f, -18f), 90f);
            Enemy(thugs, "galata_thugs", A.EnemyGuardFemale, new Vector3(-12f, 2.6f, -18f), -90f);
            Enemy(thugs, "galata_thugs", A.EnemySoldier, new Vector3(-25f, 2.6f, -21f), 0f);
            Enemy(thugs, "galata_thugs", A.EnemyGuardMale, new Vector3(-36f, 2.6f, 2f), 135f);
            Enemy(thugs, "galata_thugs", A.EnemyGuardMale, new Vector3(-14f, 2.6f, 2f), -135f);
            var extras = Container(g, "Pickups");
            Pickup(extras, A.AmmoPickup, new Vector3(-30f, 2.55f, -9f));
            Pickup(extras, A.HealthPickup, new Vector3(-20f, 2.55f, -9f));
            var caseObj = Pickup(g, A.PackagePickup, new Vector3(-25f, 2.55f, -2f), "galata_case");
            caseObj.name = "StolenCase";
            var drop = Zone(g, "job_galata_drop", new Vector3(-20f, 1.2f, 33f), new Vector3(10f, 3f, 8f));

            return Job(g, "galata", "Galata Baskını", new Vector3(-40f, 0.15f, -30f), 250, 0f,
                "Kaçakçılar Galata meydanında bir kurye çantası çaldı. Silahlılar - dikkatli ol. Sağ tık nişan, sol tık ateş, R şarjör.",
                "Çanta yerinde. Galata bu gece biraz daha sessiz uyuyacak.",
                new Object[] { thugs, extras, caseObj, drop },
                Step("Galata meydanındaki 5 kaçakçıyı etkisiz hale getir", JobStepType.KillGroup, "galata_thugs", 5),
                Step("Çalınan çantayı al", JobStepType.Collect, "galata_case", 1, show: new[] { caseObj }),
                Step("Çantayı Karaköy İskelesi'ne götür", JobStepType.GoTo, "job_galata_drop", marker: drop.transform));
        }

        private static SideJob PierDefence()
        {
            var g = Group("Job2_PierDefence");
            var hold = Zone(g, "job_pier_hold", new Vector3(-27f, 1f, 37f), new Vector3(10f, 3f, 8f));
            var wave1 = Container(g, "Wave1");
            foreach (var p in new[] { new Vector3(-40f, 0.2f, 18f), new Vector3(0f, 0.2f, 18f), new Vector3(10f, 0.2f, 22f), new Vector3(-30f, 0.2f, 22f) })
                Enemy(wave1, "pier_wave1", Rng.Next(3) == 0 ? A.EnemyGuardFemale : A.EnemyGuardMale, p, 0f);
            var wave2 = Container(g, "Wave2");
            var w2 = new[] { new Vector3(-44f, 0.2f, 30f), new Vector3(12f, 0.2f, 30f), new Vector3(-10f, 0.2f, 16f), new Vector3(-36f, 0.2f, 16f), new Vector3(4f, 0.2f, 16f) };
            for (int i = 0; i < w2.Length; i++) Enemy(wave2, "pier_wave2", i % 2 == 0 ? A.EnemySoldier : A.EnemyGuardMale, w2[i], 0f);
            var extras = Container(g, "Pickups");
            Pickup(extras, A.AmmoPickup, new Vector3(-20f, 0.2f, 30f));
            Pickup(extras, A.HealthPickup, new Vector3(-34f, 0.2f, 30f));
            Pickup(extras, A.AmmoPickup, new Vector3(-2f, 0.2f, 26f));

            return Job(g, "pier", "İskele Savunması", new Vector3(-8f, 0.15f, 34f), 300, 0f,
                "Kemal Usta'nın dükkânını haraççılar basacak. Yanında ol, iskeleyi koru.",
                "Kemal Usta: \"Evlat, sen olmasan ne yapardım? Çay benden, ömür boyu!\"",
                new Object[] { hold, wave1, wave2, extras },
                Step("Kemal Usta'nın yanına git", JobStepType.GoTo, "job_pier_hold", marker: hold.transform),
                Step("1. dalga: 4 saldırganı durdur", JobStepType.KillGroup, "pier_wave1", 4, show: new[] { wave1.gameObject }),
                Step("2. dalga geliyor! 5 saldırganı durdur", JobStepType.KillGroup, "pier_wave2", 5, show: new[] { wave2.gameObject }));
        }

        private static SideJob RunawayVan()
        {
            var g = Group("Job3_RunawayVan");
            var route = new[]
            {
                new Vector3(60f, 0.2f, -100f), new Vector3(24f, 0.2f, -50f), new Vector3(-40f, 0.2f, -30f),
                new Vector3(-6f, 0.2f, 17f), new Vector3(-48f, 0.2f, -30f), new Vector3(28f, 0.2f, -55f)
            }.Select((p, i) => EditorUtil.Empty("VanRoute_" + i, g, p).transform).ToArray();

            var crew = Container(g, "VanCrew");
            var crewList = new List<EnemyBrain>();
            for (int i = 0; i < 3; i++)
            {
                var e = Enemy(crew, "van_crew", i == 0 ? A.EnemySoldier : A.EnemyGuardMale, new Vector3(30f + i, 0.2f, -58f), 0f);
                e.gameObject.SetActive(false);
                crewList.Add(e);
            }

            var van = BTCAssetFactory.CreateParkedLuxCar(A, g, new Vector3(30f, 0.2f, -55f), 0f, true, A.M("CarPaint_Black"), A.M("Car_Chrome"), A.M("Car_Underglow_Pink"));
            if (van == null)
            {
                van = EditorUtil.Empty("ParkedVan", g, new Vector3(30f, 0.2f, -55f));
                EditorUtil.Box("Body", van.transform, new Vector3(0f, 1.2f, 0f), new Vector3(2f, 2f, 5f), A.M("Vehicle_White"));
                van.AddComponent<Rigidbody>();
            }
            van.name = "RunawayVan";
            var agent = van.AddComponent<NavMeshAgent>();
            agent.radius = 1.1f;
            agent.height = 2.2f;
            agent.baseOffset = 0f;
            agent.speed = 13f;
            agent.enabled = false;   // ChaseTarget enables it on the NavMesh
            var chase = van.AddComponent<ChaseTarget>();
            EditorUtil.SetRefs(chase, "route", route);
            EditorUtil.SetRefs(chase, "crew", crewList);
            var dmg = van.GetComponent<BelowTheCity.Vehicles.VehicleDamage>();
            if (dmg != null) EditorUtil.SetRef(chase, "damage", dmg);
            var label = BTCAssetFactory.Label3D(van.transform, "Label", new Vector3(0f, 3.4f, 0f), 3f, new Color(1f, 0.3f, 0.3f), "KAÇAK");
            label.fontStyle = TMPro.FontStyles.Bold;

            // a car right next to the starter, so the chase can begin at once
            BTCAssetFactory.SpawnParkedCar(A, g, new Vector3(20f, 0.35f, -47f), 90f, Rng, vanOk: false);

            return Job(g, "van", "Kaçak Kamyonet", new Vector3(24f, 0.15f, -50f), 350, 0f,
                "Siyah bir kamyonet çalıntı yükle şehirden kaçıyor. Bir araca bin, peşine düş ve onu sıkıştır!",
                "Kamyonet ve yük polise teslim edildi. Muhteşem sürüş!",
                new Object[] { van, crew },
                Step("Bir araca bin ve kaçak kamyonete 4 kez çarp", JobStepType.Ram, "runaway_van", 4, veh: true),
                Step("Kamyonetten inen 3 kişilik ekibi durdur", JobStepType.KillGroup, "van_crew", 3));
        }

        private static SideJob Race()
        {
            var g = Group("Job4_Race");
            var pts = new[] { new Vector3(-6f, 0.2f, 20f), new Vector3(-40f, 0.2f, -30f), new Vector3(40f, 0.2f, -50f), new Vector3(-86f, 0.2f, -50f) };
            string[] names = { "Karaköy İskelesi", "Galata", "Taksim", "Garaj (bitiş)" };
            var gates = new List<GameObject>();
            for (int i = 0; i < pts.Length; i++) gates.Add(Gate(g, i, pts[i], i == pts.Length - 1));
            var steps = new List<JobStep>();
            for (int i = 0; i < pts.Length; i++)
                steps.Add(Step($"Kapı {i + 1}/{pts.Length}: {names[i]}", JobStepType.GoTo, "job_race_gate_" + i, veh: true,
                    show: new[] { gates[i] }, hide: i > 0 ? new[] { gates[i - 1] } : null, marker: gates[i].transform));

            var job = Job(g, "race", "Boğaz Yarışı", new Vector3(-78f, 0.15f, -52f), 200, 0f,
                "Sokak yarışçıları seni bekliyor. Araçla 4 kapıdan süre bitmeden geç! Süre mesafeye göre hesaplanır.",
                "Şehrin en hızlı kuryesi sensin!",
                gates.ToArray(), steps.ToArray());
            job.autoTime = true;
            job.autoTimeSpeed = 14f;
            job.autoTimeBonus = 30f;
            return job;
        }

        private static SideJob LostCargo()
        {
            var g = Group("Job5_LostCargo");
            var packages = Container(g, "Packages");
            var spots = new[]
            {
                new Vector3(-35f, 0.6f, 30f), new Vector3(8f, 0.6f, 38f), new Vector3(-40f, 3.1f, -20f), new Vector3(-10f, 3.1f, 4f),
                new Vector3(18f, 0.8f, -50f), new Vector3(62f, 0.8f, -90f), new Vector3(-98f, 0.8f, -95f), new Vector3(-68f, 0.8f, -48f)
            };
            foreach (var s in spots) Pickup(packages, A.PackagePickup, s - Vector3.up * 0.5f, "lost_cargo");
            var ret = Zone(g, "job_cargo_return", new Vector3(-86f, 1f, -56f), new Vector3(12f, 4f, 10f));

            return Job(g, "cargo", "Kayıp Kargolar", new Vector3(-70f, 0.15f, -48f), 280, 900f,
                "Kamyonun kapağı açık kalmış, 8 paket şehre dağıldı! Hepsini topla ve garaja getir. 15 dakikan var.",
                "Bütün paketler sağlam. Patron çok memnun!",
                new Object[] { packages, ret },
                Step("Şehre dağılan 8 kargo paketini topla", JobStepType.Collect, "lost_cargo", 8),
                Step("Paketleri garaja getir", JobStepType.GoTo, "job_cargo_return", marker: ret.transform));
        }

        private static SideJob TaxiMaster()
        {
            var g = Group("Job6_Taxi");
            var p1 = BTCAssetFactory.StandingPerson(A, g, "Passenger_1", new Vector3(-48f, 0.15f, -26.5f), 180f, "Business_Female_01");
            var p2 = BTCAssetFactory.StandingPerson(A, g, "Passenger_2", new Vector3(60f, 0.15f, -103.5f), 0f, "Business_Male_02");
            var z1 = Zone(g, "job_taxi_p1", new Vector3(-48f, 1.5f, -30f), new Vector3(9f, 4f, 9f));
            var z2 = Zone(g, "job_taxi_d1", new Vector3(30f, 1.5f, -60f), new Vector3(9f, 4f, 9f));
            var z3 = Zone(g, "job_taxi_p2", new Vector3(60f, 1.5f, -100f), new Vector3(9f, 4f, 9f));
            var z4 = Zone(g, "job_taxi_d2", new Vector3(-10f, 1.5f, 22f), new Vector3(9f, 4f, 9f));

            var job = Job(g, "taxi", "Taksi Ustası", new Vector3(-94f, 0.15f, -52f), 220, 0f,
                "Garajdaki sarı taksiyi al, iki müşteriyi zamanında yerine ulaştır. Sadece taksiyle olur!",
                "İki müşteri de beş yıldız verdi. Bahşişler cebinde!",
                new Object[] { p1, p2, z1, z2, z3, z4 },
                Step("Taksiyle Galata'daki müşteriyi al", JobStepType.GoTo, "job_taxi_p1", veh: true, vid: "taxi", show: new[] { p1 }, marker: z1.transform),
                Step("Müşteriyi Taksim'e bırak", JobStepType.GoTo, "job_taxi_d1", veh: true, vid: "taxi", hide: new[] { p1 }, marker: z2.transform),
                Step("Sıradaki müşteri Taksim'in arka sokağında", JobStepType.GoTo, "job_taxi_p2", veh: true, vid: "taxi", show: new[] { p2 }, marker: z3.transform),
                Step("Müşteriyi Karaköy İskelesi'ne yetiştir", JobStepType.GoTo, "job_taxi_d2", veh: true, vid: "taxi", hide: new[] { p2 }, marker: z4.transform));
            job.autoTime = true;
            job.autoTimeSpeed = 12f;
            job.autoTimeBonus = 45f;
            return job;
        }

        // ================================================================ helpers

        /// <summary>Plain group at the origin with only a Transform: MoveGameplay moves its children one by one.</summary>
        private static Transform Group(string name) => EditorUtil.Empty(name, Root).transform;
        private static Transform Container(Transform parent, string name) => EditorUtil.Empty(name, parent).transform;

        private static EnemyBrain Enemy(Transform parent, string group, GameObject prefab, Vector3 pos, float yaw)
        {
            var go = IstanbulPopulator.Spawn(prefab, parent, pos, Quaternion.Euler(0f, yaw, 0f));
            var brain = go.GetComponent<EnemyBrain>();
            EditorUtil.SetString(brain, "groupId", group);
            return brain;
        }

        private static GameObject Pickup(Transform parent, GameObject prefab, Vector3 pos, string group = null)
        {
            var go = IstanbulPopulator.Spawn(prefab, parent, pos, Quaternion.identity);
            if (group != null) EditorUtil.SetString(go.GetComponent<Pickup>(), "groupId", group);
            return go;
        }

        private static GameObject Zone(Transform parent, string id, Vector3 center, Vector3 size)
        {
            var go = EditorUtil.Invisible("Zone_" + id, parent, center, size);
            go.GetComponent<BoxCollider>().isTrigger = true;
            go.layer = 2;
            EditorUtil.SetString(go.AddComponent<MissionTriggerZone>(), "zoneId", id);
            return go;
        }

        private static GameObject Gate(Transform parent, int i, Vector3 pos, bool finish)
        {
            var gate = EditorUtil.Empty("RaceGate_" + i, parent, pos);
            var mat = finish ? A.M("Job_Beam") : A.M("Gate_Neon");
            EditorUtil.Cylinder("PillarL", gate.transform, new Vector3(-6.5f, 0f, 0f), 0.25f, 6f, mat, false);
            EditorUtil.Cylinder("PillarR", gate.transform, new Vector3(6.5f, 0f, 0f), 0.25f, 6f, mat, false);
            EditorUtil.Box("Top", gate.transform, new Vector3(0f, 6f, 0f), new Vector3(13.5f, 0.4f, 0.4f), mat, false);
            var t = BTCAssetFactory.Label3D(gate.transform, "Label", new Vector3(0f, 7.2f, 0f), 6f, Color.white, finish ? "BİTİŞ" : $"KAPI {i + 1}");
            t.fontStyle = TMPro.FontStyles.Bold;
            var l = EditorUtil.Empty("Light", gate.transform, new Vector3(0f, 5f, 0f)).AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 14f;
            l.intensity = 3f;
            l.color = finish ? new Color(1f, 0.75f, 0.2f) : new Color(0.3f, 0.9f, 1f);
            l.shadows = LightShadows.None;
            var z = Zone(gate.transform, "job_race_gate_" + i, Vector3.zero, new Vector3(14f, 8f, 14f));
            z.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            return gate;
        }

        private static JobStep Step(string text, JobStepType type, string id, int count = 1, bool veh = false, string vid = null,
            GameObject[] show = null, GameObject[] hide = null, Transform marker = null) =>
            new JobStep
            {
                text = text, type = type, targetId = id, count = count, requireVehicle = veh, vehicleId = vid ?? "",
                show = show ?? new GameObject[0], hide = hide ?? new GameObject[0], marker = marker
            };

        private static SideJob Job(Transform group, string id, string title, Vector3 starterPos, int reward, float timeLimit,
            string briefing, string complete, IEnumerable<Object> content, params JobStep[] steps)
        {
            var logic = EditorUtil.Empty("JobLogic_" + id, group, starterPos + Vector3.up * 0.01f);
            var job = logic.AddComponent<SideJob>();
            job.jobId = id;
            job.title = title;
            job.briefing = briefing;
            job.completeText = complete;
            job.reward = reward;
            job.timeLimit = timeLimit;
            job.steps = steps.ToList();
            job.content = content.Select(o => o is Transform t ? t.gameObject : o as GameObject).Where(o => o != null).ToArray();
            job.starter = Starter(group, job, starterPos);
            EditorUtility.SetDirty(job);
            return job;
        }

        private static SideJobStarter Starter(Transform group, SideJob job, Vector3 pos)
        {
            var root = EditorUtil.Empty("JobStarter_" + job.jobId, group, pos);
            var col = root.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.2f, 3f, 2.2f);
            col.center = new Vector3(0f, 1.5f, 0f);
            var visual = EditorUtil.Empty("Visual", root.transform);
            var near = EditorUtil.Empty("Near", visual.transform);   // shown close up; from far away the job is a map icon only
            EditorUtil.Cylinder("Ring", near.transform, Vector3.zero, 1.1f, 0.06f, A.M("Job_Beam"), false);
            var label = BTCAssetFactory.Label3D(near.transform, "Label", new Vector3(0f, 3.2f, 0f), 3.2f, new Color(1f, 0.85f, 0.3f),
                $"YAN İŞ\n<size=70%>{job.title}</size>");
            label.fontStyle = TMPro.FontStyles.Bold;
            var l = EditorUtil.Empty("Light", near.transform, new Vector3(0f, 2f, 0f)).AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 8f;
            l.intensity = 3f;
            l.color = new Color(1f, 0.75f, 0.25f);
            l.shadows = LightShadows.None;
            foreach (var r in visual.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            BTCAssetFactory.AddMapIcon(A, visual.transform, "Icon_Job", 6f, null, false);

            var s = root.AddComponent<SideJobStarter>();
            EditorUtil.SetRef(s, "job", job);
            EditorUtil.SetRef(s, "visual", visual);
            EditorUtil.SetRef(s, "nearVisual", near);
            EditorUtil.SetRef(s, "label", label);
            root.layer = EditorUtil.Layer("Interactable");
            return s;
        }
    }
}
