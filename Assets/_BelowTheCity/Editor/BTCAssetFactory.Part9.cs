using BelowTheCity.Combat;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 9 assets: explosive barrels and the black pursuit SUV with a gunman in the sunroof.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        private static void CreatePart9Prefabs(BTCAssets a)
        {
            a.Mat["Barrel_Red"] = Lit("Barrel_Red", new Color(0.62f, 0.06f, 0.04f), 0.45f, 0.5f, null);
            a.Mat["Barrel_Band"] = Lit("Barrel_Band", new Color(0.95f, 0.75f, 0.1f), 0.4f, 0.2f, new Color(0.6f, 0.45f, 0.05f));
            a.Mat["Barrel_Burnt"] = Lit("Barrel_Burnt", new Color(0.05f, 0.04f, 0.04f), 0.1f, 0.3f, null);
            a.Barrel = CreateBarrelPrefab(a);
            a.Pursuer = CreatePursuerPrefab(a);
        }

        private static GameObject CreateBarrelPrefab(BTCAssets a)
        {
            var root = new GameObject("Hazard_ExplosiveBarrel");
            var col = root.AddComponent<CapsuleCollider>();
            col.radius = 0.32f;
            col.height = 0.95f;
            col.center = new Vector3(0f, 0.475f, 0f);
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 60f;
            rb.linearDamping = 0.2f;
            rb.angularDamping = 0.6f;

            var intact = EditorUtil.Empty("Intact", root.transform);
            EditorUtil.Cylinder("Drum", intact.transform, Vector3.zero, 0.3f, 0.92f, a.M("Barrel_Red"), false);
            EditorUtil.Cylinder("BandTop", intact.transform, new Vector3(0f, 0.68f, 0f), 0.305f, 0.06f, a.M("Barrel_Band"), false);
            EditorUtil.Cylinder("BandLow", intact.transform, new Vector3(0f, 0.2f, 0f), 0.305f, 0.06f, a.M("Barrel_Band"), false);
            EditorUtil.Cylinder("Lid", intact.transform, new Vector3(0f, 0.92f, 0f), 0.27f, 0.02f, a.M("Metal_Dark"), false);
            var wreck = EditorUtil.Empty("Wreck", root.transform);
            EditorUtil.Cylinder("Burnt", wreck.transform, Vector3.zero, 0.34f, 0.35f, a.M("Barrel_Burnt"), false);
            wreck.SetActive(false);
            var fire = VFXFactory.Sparks("LeakFire", root.transform, new Vector3(0f, 0.95f, 0f), new Color(1f, 0.55f, 0.15f), false);
            var em = fire.emission;
            em.rateOverTime = 70f;
            foreach (var r in root.GetComponentsInChildren<Renderer>()) if (!(r is ParticleSystemRenderer)) r.shadowCastingMode = ShadowCastingMode.On;

            var health = root.AddComponent<Health>();
            EditorUtil.SetFloat(health, "maxHealth", 60f);   // one bullet: it leaks and burns; two: boom
            var barrel = root.AddComponent<ExplosiveBarrel>();
            EditorUtil.SetRef(barrel, "intact", intact);
            EditorUtil.SetRef(barrel, "wreck", wreck);
            EditorUtil.SetRef(barrel, "leakFire", fire);
            return SavePrefab(root, $"{PeoplePrefabs}/Hazard_ExplosiveBarrel.prefab");
        }

        private static GameObject CreatePursuerPrefab(BTCAssets a)
        {
            var root = CreateParkedLuxCar(a, null, Vector3.zero, 0f, false, a.M("CarPaint_Black"), a.M("Car_Chrome"), a.M("Car_Underglow_Pink"));
            if (root == null)
            {
                root = new GameObject("ParkedCar");
                EditorUtil.Box("Body", root.transform, new Vector3(0f, 0.9f, 0f), new Vector3(1.9f, 1.2f, 4.6f), a.M("Metal_Dark"));
                var rb = root.AddComponent<Rigidbody>();
                rb.mass = 1800f;
            }
            root.name = "Enemy_PursuitSUV";
            root.GetComponent<Rigidbody>().isKinematic = true;   // NavMesh-driven until it is wrecked

            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = 1.1f;
            agent.height = 1.8f;
            agent.baseOffset = 0f;
            agent.speed = 16f;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
            agent.enabled = false;   // PursuerCar enables it on the NavMesh

            var health = root.AddComponent<Health>();
            EditorUtil.SetFloat(health, "maxHealth", 180f);

            // gunman leaning out of the sunroof
            var gunPoint = EditorUtil.Empty("GunPoint", root.transform, new Vector3(0f, 2.05f, -0.1f));
            var model = ImportPerson("Security_Male_01");
            if (model != null)
            {
                var seat = EditorUtil.Empty("Gunman", root.transform, new Vector3(0f, 0.55f, -0.25f));
                var anim = InstallPerson(model, "Security_Male_01", seat.transform, a.CourierController);
                anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                var bones = ArmBones(anim);
                if (bones != null)
                {
                    var gun = BuildGun(a, anim.transform, true, out var muzzle);
                    var arms = anim.gameObject.AddComponent<ArmAim>();
                    ConfigureArms(arms, bones, gun.transform);
                    root.AddComponent<PursuerGunmanAim>().Configure(arms);
                    gunPoint = muzzle.gameObject;
                }
                // PART 10.3: the gunman can be shot: hitting him does 4x damage to the SUV (2 pistol hits wreck it)
                var hitbox = EditorUtil.Empty("GunmanHitbox", root.transform, new Vector3(0f, 1.95f, -0.25f));
                var cap = hitbox.AddComponent<CapsuleCollider>();
                cap.radius = 0.38f;
                cap.height = 1.1f;
                EditorUtil.SetFloat(hitbox.AddComponent<DamageZone>(), "multiplier", 4f);
            }

            var p = root.AddComponent<PursuerCar>();
            EditorUtil.SetRef(p, "weapon", a.Rifle);
            EditorUtil.SetFloat(p, "accuracy", 0.25f);
            EditorUtil.SetRef(p, "gunPoint", gunPoint.transform);
            EditorUtil.SetLayerMask(p, "sightMask", SightMask());
            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("Vehicle"));
            AddMapIcon(a, root.transform, "Icon_Enemy", 6f, a.Arrow, true);
            return SavePrefab(root, $"{PeoplePrefabs}/Enemy_PursuitSUV.prefab");
        }
    }
}
