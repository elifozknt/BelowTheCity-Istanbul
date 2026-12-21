using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.AI;
using BelowTheCity.Character;
using BelowTheCity.Combat;
using BelowTheCity.Interaction;
using BelowTheCity.Player;
using BelowTheCity.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 8 assets:
    ///  - 8 real people (Microsoft Rocketbox, MIT) as civilians instead of capsules, with male / female animation sets,
    ///  - 3 armed enemies (security guards, a mercenary) with Health, head hitbox, procedural gun + arm IK,
    ///  - weapons (player pistol, guard pistol, rifle), pickups (ammo, first aid, package),
    ///  - drivable parked cars (every car in the city can be entered),
    ///  - the player's pistol (PlayerWeapon + ArmAim on the courier / the teacher).
    /// Every step falls back to the old placeholder when a model file is missing, so the setup never breaks.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        private const string PeopleFolder = BTCPaths.Root + "/Art/Characters/People";
        private const string CombatFolder = BTCPaths.ScriptableObjects + "/Combat";
        private const string PeoplePrefabs = BTCPaths.Prefabs + "/People";

        /// <summary>Civilian models (folder = file name). Male_Adult_10 is Kemal Usta.</summary>
        internal static readonly string[] CivilianModels =
        {
            "Male_Adult_02", "Male_Adult_06", "Male_Adult_10", "Female_Adult_01",
            "Female_Adult_05", "Female_Adult_09", "Business_Male_02", "Business_Female_01"
        };

        private static bool IsFemale(string model) => model.StartsWith("Female") || model.Contains("_Female_");

        // ================================================================ weapons (before the player prefab)

        private static void CreateWeapons(BTCAssets a)
        {
            EditorUtil.EnsureFolder(CombatFolder);
            a.PlayerPistol = Weapon("WPN_Pistol", "Tabanca", 34f, 0.22f, false, 12, 60, 180, 1.3f, 120f, 1.6f, 0.35f, 45f);
            a.GuardPistol = Weapon("WPN_Guard", "Güvenlik tabancası", 6f, 0.32f, false, 12, 999, 999, 1.6f, 60f, 4f, 2f, 40f);
            a.PlayerRifle = Weapon("WPN_PlayerRifle", "Tüfek", 24f, 0.11f, true, 30, 90, 240, 1.8f, 140f, 2.2f, 0.6f, 60f);   // PART 10
            a.Rifle = Weapon("WPN_Rifle", "Tüfek", 5f, 0.14f, true, 30, 999, 999, 2f, 90f, 5f, 2f, 60f);
            // Key 3: 150 damage > every enemy's health (guards 90-100, mercenary 140) = one shot. The pistol (34) needs 3 for a guard.
            Weapon("WPN_PlayerSniper", "Keskin nişancı tüfeği", 150f, 1.1f, false, 5, 15, 30, 2.4f, 250f, 4f, 0.05f, 80f);
            // Key 4: 8 pellets x 16 = 128 up close (a guard in one shot), weak far away (range 32 m, falloff).
            var shotgun = Weapon("WPN_PlayerShotgun", "Pompalı", 16f, 0.85f, false, 6, 24, 48, 2.2f, 32f, 6.5f, 4.5f, 55f);
            shotgun.pellets = 8;
            // Key 5: 13 damage, 14 shots a second: empties 30 rounds in ~2 s; good on the move.
            var smg = Weapon("WPN_PlayerSMG", "Hafif makineli", 13f, 0.07f, true, 30, 120, 300, 1.5f, 70f, 4f, 1.8f, 40f);
            Trait(a.PlayerPistol, "Dengeli • 3 atışta düşürür");
            Trait(a.PlayerRifle, "Otomatik • orta mesafe");
            Trait(a.PlayerSniper, "Tek atış • çok uzak");
            Trait(shotgun, "Yakın mesafede yıkıcı • 8 saçma");
            Trait(smg, "Çok hızlı • hareket ederken iyi");

            a.Mat["Tracer"] = Unlit("Tracer", new Color(1f, 0.85f, 0.55f));
            a.Mat["Gun_Metal"] = Lit("Gun_Metal", new Color(0.2f, 0.21f, 0.23f), 0.6f, 0.85f, null);
            a.Mat["Gun_Grip"] = Lit("Gun_Grip", new Color(0.05f, 0.05f, 0.05f), 0.2f, 0f, null);
            a.Mat["Gun_Polymer"] = Lit("Gun_Polymer", new Color(0.46f, 0.39f, 0.28f), 0.3f, 0f, null);   // tan furniture
            a.Mat["Gun_Wood"] = Lit("Gun_Wood", new Color(0.36f, 0.2f, 0.1f), 0.55f, 0f, null);
            a.Mat["Gun_Steel"] = Lit("Gun_Steel", new Color(0.32f, 0.33f, 0.35f), 0.75f, 1f, null);
            a.Mat["Gun_Accent"] = Lit("Gun_Accent", new Color(1f, 0.55f, 0.15f), 0.6f, 0f, new Color(4f, 2.2f, 0.6f));
            a.Mat["Pickup_Ammo"] = Lit("Pickup_Ammo", new Color(0.18f, 0.24f, 0.14f), 0.35f, 0.3f, null);
            a.Mat["Pickup_White"] = Lit("Pickup_White", new Color(0.92f, 0.92f, 0.9f), 0.5f, 0f, null);
            a.Mat["Pickup_Red"] = Lit("Pickup_Red", new Color(0.8f, 0.05f, 0.05f), 0.5f, 0f, new Color(2.5f, 0.1f, 0.1f));
            a.Mat["Cardboard"] = Lit("Cardboard", new Color(0.55f, 0.4f, 0.24f), 0.15f, 0f, null);
            a.Mat["Job_Beam"] = Lit("Job_Beam", new Color(1f, 0.75f, 0.1f), 0.5f, 0f, new Color(5f, 3.2f, 0.4f));
            a.Mat["Gate_Neon"] = Lit("Gate_Neon", new Color(0.1f, 0.9f, 1f), 0.5f, 0f, new Color(0.4f, 4f, 5f));
            a.Mat["Icon_Job"] = Unlit("Icon_Job", new Color(1f, 0.78f, 0.1f));
            a.Mat["Icon_Enemy"] = Unlit("Icon_Enemy", new Color(1f, 0.15f, 0.12f));
            CreatePart10Assets(a);   // grenade, supply crates (need the materials above)
        }

        private static void Trait(WeaponDefinition w, string text)
        {
            if (w == null) return;
            w.trait = text;
            EditorUtility.SetDirty(w);
        }

        private static WeaponDefinition Weapon(string file, string display, float damage, float interval, bool auto, int mag, int reserve,
            int maxReserve, float reload, float range, float hip, float aim, float noise)
        {
            var w = EditorUtil.GetOrCreateSO<WeaponDefinition>($"{CombatFolder}/{file}.asset");
            w.displayName = display;
            w.damage = damage;
            w.fireInterval = interval;
            w.automatic = auto;
            w.magazine = mag;
            w.startReserve = reserve;
            w.maxReserve = maxReserve;
            w.reloadTime = reload;
            w.range = range;
            w.hipSpread = hip;
            w.aimSpread = aim;
            w.noiseRadius = noise;
            w.pellets = 1;
            EditorUtility.SetDirty(w);
            return w;
        }

        /// <summary>
        /// Original pistol / rifle from boxes and cylinders: two-tone metal, slide serrations, rails, a holo sight
        /// and light strips ("Accent...") that glow in the chosen look's colour (GunAccent). Muzzle at the +Z tip.
        /// </summary>
        private static GameObject BuildGun(BTCAssets a, Transform parent, bool rifle, out Transform muzzle)
        {
            var gun = EditorUtil.Empty(rifle ? "Rifle" : "Pistol", parent);
            var metal = a.M("Gun_Metal");
            var steel = a.M("Gun_Steel");
            var grip = a.M("Gun_Grip");
            var accent = a.M("Gun_Accent");
            var t = gun.transform;
            GameObject Tube(string n, Vector3 c, float diameter, float length, Material m) =>
                EditorUtil.Prim(PrimitiveType.Cylinder, n, t, c, new Vector3(diameter, length * 0.5f, diameter), m, false, Quaternion.Euler(90f, 0f, 0f));
            if (rifle)
            {
                EditorUtil.Box("Receiver", t, new Vector3(0f, 0.02f, 0.12f), new Vector3(0.05f, 0.08f, 0.34f), metal, false);
                EditorUtil.Box("Ejection", t, new Vector3(0.026f, 0.035f, 0.14f), new Vector3(0.004f, 0.025f, 0.07f), steel, false);
                Tube("Barrel", new Vector3(0f, 0.04f, 0.45f), 0.022f, 0.32f, steel);
                Tube("MuzzleBrake", new Vector3(0f, 0.04f, 0.6f), 0.034f, 0.05f, metal);
                EditorUtil.Box("Handguard", t, new Vector3(0f, 0.03f, 0.35f), new Vector3(0.05f, 0.06f, 0.22f), a.M("Gun_Polymer"), false);
                for (int i = 0; i < 4; i++)   // vent slots
                    EditorUtil.Box("Vent" + i, t, new Vector3(0.026f, 0.03f, 0.27f + i * 0.05f), new Vector3(0.003f, 0.02f, 0.025f), metal, false);
                EditorUtil.Box("TopRail", t, new Vector3(0f, 0.067f, 0.2f), new Vector3(0.024f, 0.012f, 0.42f), steel, false);
                for (int i = 0; i < 8; i++)
                    EditorUtil.Box("RailTooth" + i, t, new Vector3(0f, 0.076f, 0.02f + i * 0.05f), new Vector3(0.026f, 0.006f, 0.012f), metal, false);
                // holographic sight: frame + glowing lens
                EditorUtil.Box("SightBase", t, new Vector3(0f, 0.085f, 0.12f), new Vector3(0.03f, 0.015f, 0.07f), metal, false);
                EditorUtil.Box("SightFrame", t, new Vector3(0f, 0.115f, 0.14f), new Vector3(0.036f, 0.045f, 0.012f), metal, false);
                EditorUtil.Box("AccentLens", t, new Vector3(0f, 0.115f, 0.14f), new Vector3(0.026f, 0.032f, 0.004f), accent, false);
                EditorUtil.Box("Magazine", t, new Vector3(0f, -0.07f, 0.17f), new Vector3(0.03f, 0.13f, 0.06f), metal, false,
                    Quaternion.Euler(14f, 0f, 0f));
                EditorUtil.Box("MagBase", t, new Vector3(0f, -0.135f, 0.19f), new Vector3(0.034f, 0.015f, 0.066f), steel, false,
                    Quaternion.Euler(14f, 0f, 0f));
                EditorUtil.Box("Grip", t, new Vector3(0f, -0.05f, 0.02f), new Vector3(0.03f, 0.1f, 0.04f), grip, false,
                    Quaternion.Euler(-15f, 0f, 0f));
                EditorUtil.Box("TriggerGuard", t, new Vector3(0f, -0.035f, 0.07f), new Vector3(0.008f, 0.008f, 0.06f), metal, false);
                EditorUtil.Box("Stock", t, new Vector3(0f, 0f, -0.14f), new Vector3(0.04f, 0.08f, 0.2f), a.M("Gun_Polymer"), false);
                EditorUtil.Box("ButtPad", t, new Vector3(0f, -0.005f, -0.245f), new Vector3(0.044f, 0.1f, 0.015f), metal, false);
                EditorUtil.Box("AccentL", t, new Vector3(-0.026f, 0.03f, 0.35f), new Vector3(0.003f, 0.008f, 0.2f), accent, false);
                EditorUtil.Box("AccentR", t, new Vector3(0.026f, 0.03f, 0.35f), new Vector3(0.003f, 0.008f, 0.2f), accent, false);
                EditorUtil.Box("AccentStock", t, new Vector3(0.021f, 0.02f, -0.14f), new Vector3(0.003f, 0.006f, 0.16f), accent, false);
            }
            else
            {
                EditorUtil.Box("Slide", t, new Vector3(0f, 0.035f, 0.07f), new Vector3(0.03f, 0.035f, 0.18f), metal, false);
                for (int i = 0; i < 5; i++)   // rear slide serrations
                    EditorUtil.Box("Serration" + i, t, new Vector3(0f, 0.04f, 0.0f + i * 0.011f), new Vector3(0.032f, 0.022f, 0.004f), steel, false);
                Tube("BarrelTip", new Vector3(0f, 0.035f, 0.163f), 0.014f, 0.012f, steel);
                EditorUtil.Box("Frame", t, new Vector3(0f, 0.008f, 0.06f), new Vector3(0.028f, 0.02f, 0.15f), grip, false);
                EditorUtil.Box("Rail", t, new Vector3(0f, -0.004f, 0.11f), new Vector3(0.024f, 0.008f, 0.05f), steel, false);
                EditorUtil.Box("Grip", t, new Vector3(0f, -0.045f, 0.0f), new Vector3(0.03f, 0.1f, 0.045f), grip, false,
                    Quaternion.Euler(-14f, 0f, 0f));
                EditorUtil.Box("GripPanel", t, new Vector3(0.016f, -0.045f, 0.0f), new Vector3(0.003f, 0.07f, 0.03f), steel, false,
                    Quaternion.Euler(-14f, 0f, 0f));
                EditorUtil.Box("Trigger", t, new Vector3(0f, -0.012f, 0.035f), new Vector3(0.008f, 0.02f, 0.03f), metal, false);
                EditorUtil.Box("TriggerGuard", t, new Vector3(0f, -0.024f, 0.045f), new Vector3(0.006f, 0.006f, 0.045f), metal, false);
                EditorUtil.Box("FrontSight", t, new Vector3(0f, 0.056f, 0.15f), new Vector3(0.006f, 0.008f, 0.008f), accent, false);
                EditorUtil.Box("AccentL", t, new Vector3(-0.016f, 0.035f, 0.09f), new Vector3(0.002f, 0.006f, 0.1f), accent, false);
                EditorUtil.Box("AccentR", t, new Vector3(0.016f, 0.035f, 0.09f), new Vector3(0.002f, 0.006f, 0.1f), accent, false);
            }
            foreach (var r in gun.GetComponentsInChildren<Renderer>()) if (r.name == "FrontSight") r.name = "AccentFrontSight";
            muzzle = EditorUtil.Empty("Muzzle", t, new Vector3(0f, rifle ? 0.04f : 0.035f, rifle ? 0.63f : 0.17f)).transform;
            foreach (var r in gun.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            gun.AddComponent<GunAccent>();
            return gun;
        }

        /// <summary>Sniper rifle: the rifle body with a long fluted barrel, a big scope with glowing lenses and a bipod.</summary>
        private static GameObject BuildSniper(BTCAssets a, Transform parent, out Transform muzzle)
        {
            var gun = BuildGun(a, parent, true, out muzzle);
            gun.name = "Sniper";
            var t = gun.transform;
            var metal = a.M("Gun_Metal");
            var steel = a.M("Gun_Steel");
            var accent = a.M("Gun_Accent");
            foreach (var n in new[] { "SightBase", "SightFrame", "AccentLens", "MuzzleBrake" })
            {
                var c = t.Find(n);
                if (c != null) Object.DestroyImmediate(c.gameObject);
            }
            var mag = t.Find("Magazine");
            if (mag != null) mag.localScale = new Vector3(mag.localScale.x, mag.localScale.y * 0.5f, mag.localScale.z);
            GameObject Tube(string n, Vector3 c, float d, float l, Material m) =>
                EditorUtil.Prim(PrimitiveType.Cylinder, n, t, c, new Vector3(d, l * 0.5f, d), m, false, Quaternion.Euler(90f, 0f, 0f));
            Tube("LongBarrel", new Vector3(0f, 0.04f, 0.74f), 0.02f, 0.32f, steel);
            Tube("Suppressor", new Vector3(0f, 0.04f, 0.93f), 0.036f, 0.1f, metal);
            Tube("ScopeTube", new Vector3(0f, 0.125f, 0.12f), 0.034f, 0.26f, metal);
            Tube("ScopeFront", new Vector3(0f, 0.125f, 0.265f), 0.05f, 0.04f, metal);
            Tube("ScopeRear", new Vector3(0f, 0.125f, -0.02f), 0.042f, 0.03f, metal);
            Tube("AccentLensFront", new Vector3(0f, 0.125f, 0.287f), 0.042f, 0.004f, accent);
            Tube("AccentLensRear", new Vector3(0f, 0.125f, -0.037f), 0.034f, 0.004f, accent);
            EditorUtil.Box("ScopeRingA", t, new Vector3(0f, 0.095f, 0.05f), new Vector3(0.02f, 0.03f, 0.02f), steel, false);
            EditorUtil.Box("ScopeRingB", t, new Vector3(0f, 0.095f, 0.2f), new Vector3(0.02f, 0.03f, 0.02f), steel, false);
            EditorUtil.Box("Turret", t, new Vector3(0f, 0.152f, 0.12f), new Vector3(0.018f, 0.02f, 0.018f), steel, false);
            EditorUtil.Box("BipodL", t, new Vector3(-0.025f, -0.04f, 0.5f), new Vector3(0.008f, 0.12f, 0.008f), metal, false, Quaternion.Euler(-20f, 0f, 12f));
            EditorUtil.Box("BipodR", t, new Vector3(0.025f, -0.04f, 0.5f), new Vector3(0.008f, 0.12f, 0.008f), metal, false, Quaternion.Euler(-20f, 0f, -12f));
            foreach (var r in gun.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            muzzle.localPosition = new Vector3(0f, 0.04f, 0.99f);
            Object.DestroyImmediate(gun.GetComponent<GunAccent>());
            gun.AddComponent<GunAccent>();   // collect the new strips too
            return gun;
        }

        /// <summary>Pump shotgun: long barrel over a magazine tube, ribbed wooden pump and stock, bead sight.</summary>
        private static GameObject BuildShotgun(BTCAssets a, Transform parent, out Transform muzzle)
        {
            var gun = EditorUtil.Empty("Shotgun", parent);
            var t = gun.transform;
            var metal = a.M("Gun_Metal");
            var steel = a.M("Gun_Steel");
            var wood = a.M("Gun_Wood");
            var accent = a.M("Gun_Accent");
            GameObject Tube(string n, Vector3 c, float d, float l, Material m) =>
                EditorUtil.Prim(PrimitiveType.Cylinder, n, t, c, new Vector3(d, l * 0.5f, d), m, false, Quaternion.Euler(90f, 0f, 0f));
            EditorUtil.Box("Receiver", t, new Vector3(0f, 0.02f, 0.1f), new Vector3(0.052f, 0.075f, 0.26f), metal, false);
            Tube("Barrel", new Vector3(0f, 0.045f, 0.5f), 0.028f, 0.56f, steel);
            Tube("MagTube", new Vector3(0f, 0.005f, 0.44f), 0.026f, 0.44f, metal);
            EditorUtil.Box("Pump", t, new Vector3(0f, 0.005f, 0.36f), new Vector3(0.05f, 0.05f, 0.16f), wood, false);
            for (int i = 0; i < 5; i++)
                EditorUtil.Box("PumpRib" + i, t, new Vector3(0f, 0.005f, 0.3f + i * 0.03f), new Vector3(0.054f, 0.054f, 0.008f), metal, false);
            EditorUtil.Box("Rib", t, new Vector3(0f, 0.062f, 0.5f), new Vector3(0.01f, 0.006f, 0.54f), metal, false);
            EditorUtil.Box("AccentBead", t, new Vector3(0f, 0.068f, 0.76f), new Vector3(0.008f, 0.008f, 0.008f), accent, false);
            EditorUtil.Box("Grip", t, new Vector3(0f, -0.05f, -0.02f), new Vector3(0.034f, 0.1f, 0.05f), wood, false, Quaternion.Euler(-18f, 0f, 0f));
            EditorUtil.Box("TriggerGuard", t, new Vector3(0f, -0.03f, 0.05f), new Vector3(0.008f, 0.008f, 0.06f), metal, false);
            EditorUtil.Box("Stock", t, new Vector3(0f, -0.02f, -0.2f), new Vector3(0.045f, 0.09f, 0.28f), wood, false, Quaternion.Euler(-6f, 0f, 0f));
            EditorUtil.Box("ButtPad", t, new Vector3(0f, -0.035f, -0.345f), new Vector3(0.048f, 0.11f, 0.02f), a.M("Gun_Grip"), false, Quaternion.Euler(-6f, 0f, 0f));
            for (int i = 0; i < 4; i++)   // shells on the side saddle
                EditorUtil.Prim(PrimitiveType.Cylinder, "Shell" + i, t, new Vector3(0.03f, 0.03f, 0.04f + i * 0.024f), new Vector3(0.018f, 0.03f, 0.018f),
                    a.M("Pickup_Ammo"), false);
            EditorUtil.Box("AccentL", t, new Vector3(-0.027f, 0.03f, 0.1f), new Vector3(0.003f, 0.008f, 0.18f), accent, false);
            EditorUtil.Box("AccentR", t, new Vector3(0.027f, 0.03f, 0.1f), new Vector3(0.003f, 0.008f, 0.18f), accent, false);
            muzzle = EditorUtil.Empty("Muzzle", t, new Vector3(0f, 0.045f, 0.79f)).transform;
            foreach (var r in gun.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            gun.AddComponent<GunAccent>();
            return gun;
        }

        /// <summary>Compact SMG: short receiver, vented shroud, long straight magazine, folding stock, red-dot.</summary>
        private static GameObject BuildSMG(BTCAssets a, Transform parent, out Transform muzzle)
        {
            var gun = EditorUtil.Empty("SMG", parent);
            var t = gun.transform;
            var metal = a.M("Gun_Metal");
            var steel = a.M("Gun_Steel");
            var poly = a.M("Gun_Polymer");
            var accent = a.M("Gun_Accent");
            GameObject Tube(string n, Vector3 c, float d, float l, Material m) =>
                EditorUtil.Prim(PrimitiveType.Cylinder, n, t, c, new Vector3(d, l * 0.5f, d), m, false, Quaternion.Euler(90f, 0f, 0f));
            EditorUtil.Box("Receiver", t, new Vector3(0f, 0.025f, 0.1f), new Vector3(0.046f, 0.07f, 0.24f), metal, false);
            EditorUtil.Box("Shroud", t, new Vector3(0f, 0.03f, 0.27f), new Vector3(0.04f, 0.045f, 0.1f), poly, false);
            for (int i = 0; i < 3; i++)
                EditorUtil.Box("Vent" + i, t, new Vector3(0.021f, 0.03f, 0.24f + i * 0.03f), new Vector3(0.003f, 0.02f, 0.015f), metal, false);
            Tube("Barrel", new Vector3(0f, 0.03f, 0.35f), 0.02f, 0.08f, steel);
            Tube("Suppressor", new Vector3(0f, 0.03f, 0.43f), 0.032f, 0.12f, metal);
            EditorUtil.Box("Magazine", t, new Vector3(0f, -0.1f, 0.17f), new Vector3(0.026f, 0.2f, 0.045f), metal, false, Quaternion.Euler(4f, 0f, 0f));
            EditorUtil.Box("Grip", t, new Vector3(0f, -0.05f, 0.02f), new Vector3(0.03f, 0.1f, 0.04f), poly, false, Quaternion.Euler(-12f, 0f, 0f));
            EditorUtil.Box("ForeGrip", t, new Vector3(0f, -0.04f, 0.27f), new Vector3(0.025f, 0.07f, 0.03f), poly, false);
            EditorUtil.Box("StockArmL", t, new Vector3(-0.018f, 0.01f, -0.1f), new Vector3(0.006f, 0.012f, 0.2f), steel, false);
            EditorUtil.Box("StockArmR", t, new Vector3(0.018f, 0.01f, -0.1f), new Vector3(0.006f, 0.012f, 0.2f), steel, false);
            EditorUtil.Box("StockPad", t, new Vector3(0f, -0.005f, -0.205f), new Vector3(0.044f, 0.07f, 0.015f), poly, false);
            EditorUtil.Box("Rail", t, new Vector3(0f, 0.064f, 0.1f), new Vector3(0.022f, 0.008f, 0.2f), steel, false);
            EditorUtil.Box("DotBody", t, new Vector3(0f, 0.085f, 0.08f), new Vector3(0.028f, 0.03f, 0.05f), metal, false);
            EditorUtil.Box("AccentDot", t, new Vector3(0f, 0.088f, 0.106f), new Vector3(0.02f, 0.02f, 0.003f), accent, false);
            EditorUtil.Box("AccentL", t, new Vector3(-0.024f, 0.025f, 0.12f), new Vector3(0.003f, 0.007f, 0.16f), accent, false);
            EditorUtil.Box("AccentR", t, new Vector3(0.024f, 0.025f, 0.12f), new Vector3(0.003f, 0.007f, 0.16f), accent, false);
            muzzle = EditorUtil.Empty("Muzzle", t, new Vector3(0f, 0.03f, 0.5f)).transform;
            foreach (var r in gun.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            gun.AddComponent<GunAccent>();
            return gun;
        }

        // ================================================================ player pistol

        /// <summary>PlayerWeapon + ArmAim on the installed character (Rocketbox Generic or Humanoid teacher).</summary>
        private static void AddPlayerWeapon(BTCAssets a, GameObject root, PlayerController pc, BelowTheCity.Input.PlayerInputReader input, GameObject visual)
        {
            if (a.PlayerPistol == null) return;
            var animator = visual.GetComponentInChildren<Animator>();
            var bones = ArmBones(animator);
            Transform muzzle, rifleMuzzle, sniperMuzzle, shotgunMuzzle, smgMuzzle;
            GameObject gun, rifle, sniper, shotgunGun, smgGun;
            ArmAim arms = null;
            if (bones != null)
            {
                gun = BuildGun(a, animator.transform, false, out muzzle);
                gun.SetActive(false);   // shown while aiming
                rifle = BuildGun(a, animator.transform, true, out rifleMuzzle);   // PART 10: second weapon (crates)
                rifle.SetActive(false);
                sniper = BuildSniper(a, animator.transform, out sniperMuzzle);
                sniper.SetActive(false);
                shotgunGun = BuildShotgun(a, animator.transform, out shotgunMuzzle);
                shotgunGun.SetActive(false);
                smgGun = BuildSMG(a, animator.transform, out smgMuzzle);
                smgGun.SetActive(false);
                arms = animator.gameObject.AddComponent<ArmAim>();
                ConfigureArms(arms, bones, gun.transform);
                var seated = animator.GetComponent<BelowTheCity.Character.SeatedPose>();
                if (seated != null) EditorUtil.SetRef(seated, "arms", arms);
            }
            else
            {
                // placeholder capsule: a gun that simply sits in front of the chest
                gun = BuildGun(a, visual.transform, false, out muzzle);
                gun.transform.localPosition = new Vector3(0.22f, 1.25f, 0.35f);
                rifle = BuildGun(a, visual.transform, true, out rifleMuzzle);
                rifle.transform.localPosition = new Vector3(0.22f, 1.25f, 0.35f);
                rifle.SetActive(false);
                sniper = BuildSniper(a, visual.transform, out sniperMuzzle);
                sniper.transform.localPosition = new Vector3(0.22f, 1.25f, 0.35f);
                sniper.SetActive(false);
                shotgunGun = BuildShotgun(a, visual.transform, out shotgunMuzzle);
                shotgunGun.transform.localPosition = new Vector3(0.22f, 1.25f, 0.35f);
                shotgunGun.SetActive(false);
                smgGun = BuildSMG(a, visual.transform, out smgMuzzle);
                smgGun.transform.localPosition = new Vector3(0.22f, 1.25f, 0.35f);
                smgGun.SetActive(false);
            }

            var w = root.AddComponent<PlayerWeapon>();
            EditorUtil.SetRef(w, "weapon", a.PlayerPistol);
            EditorUtil.SetRef(w, "input", input);
            EditorUtil.SetRef(w, "controller", pc);
            EditorUtil.SetRef(w, "interactor", root.GetComponent<PlayerInteractor>());
            if (arms != null) EditorUtil.SetRef(w, "arms", arms);
            EditorUtil.SetRef(w, "muzzle", muzzle);
            EditorUtil.SetRef(w, "primaryGun", gun.transform);
            EditorUtil.SetRef(w, "secondaryGun", rifle.transform);
            EditorUtil.SetRef(w, "secondaryMuzzle", rifleMuzzle);
            if (a.PlayerRifle != null) EditorUtil.SetRef(w, "secondary", a.PlayerRifle);
            if (a.PlayerSniper != null)
            {
                EditorUtil.SetRef(w, "tertiary", a.PlayerSniper);
                EditorUtil.SetRef(w, "tertiaryGun", sniper.transform);
                EditorUtil.SetRef(w, "tertiaryMuzzle", sniperMuzzle);
            }
            EditorUtil.SetBool(w, "secondaryUnlocked", true);   // all five guns are yours from the start (1-5)
            if (a.PlayerShotgun != null && a.PlayerSMG != null)
            {
                EditorUtil.SetRefs(w, "extraWeapons", new[] { a.PlayerShotgun, a.PlayerSMG });
                EditorUtil.SetRefs(w, "extraGuns", new[] { shotgunGun.transform, smgGun.transform });
                EditorUtil.SetRefs(w, "extraMuzzles", new[] { shotgunMuzzle, smgMuzzle });
            }

            // PART 10: abilities (dodge, focus, grenades, adrenaline)
            var ab = root.AddComponent<BelowTheCity.Abilities.PlayerAbilities>();
            EditorUtil.SetRef(ab, "input", input);
            EditorUtil.SetRef(ab, "controller", pc);
            EditorUtil.SetRef(ab, "health", root.GetComponent<PlayerHealth>());
            EditorUtil.SetRef(ab, "weapon", w);
            EditorUtil.SetRef(ab, "visual", visual.transform);
            if (a.Grenade != null) EditorUtil.SetRef(ab, "grenadePrefab", a.Grenade);
            EditorUtil.SetLayerMask(w, "hitMask",
                ~((1 << EditorUtil.Layer("Player")) | (1 << 2) | (1 << EditorUtil.Layer("MinimapIcon")) | (1 << EditorUtil.Layer("Water"))));
        }

        private sealed class Bones { public Transform Spine, RU, RL, RH, LU, LL, LH, Head; }

        private static Bones ArmBones(Animator animator)
        {
            if (animator == null) return null;
            Bones b;
            if (animator.isHuman)
            {
                b = new Bones
                {
                    Spine = animator.GetBoneTransform(HumanBodyBones.Chest) != null ? animator.GetBoneTransform(HumanBodyBones.Chest) : animator.GetBoneTransform(HumanBodyBones.Spine),
                    RU = animator.GetBoneTransform(HumanBodyBones.RightUpperArm),
                    RL = animator.GetBoneTransform(HumanBodyBones.RightLowerArm),
                    RH = animator.GetBoneTransform(HumanBodyBones.RightHand),
                    LU = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm),
                    LL = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm),
                    LH = animator.GetBoneTransform(HumanBodyBones.LeftHand),
                    Head = animator.GetBoneTransform(HumanBodyBones.Head),
                };
            }
            else
            {
                var t = animator.transform;
                b = new Bones
                {
                    Spine = FindDeep(t, "Bip01 Spine2"),
                    RU = FindDeep(t, "Bip01 R UpperArm"), RL = FindDeep(t, "Bip01 R Forearm"), RH = FindDeep(t, "Bip01 R Hand"),
                    LU = FindDeep(t, "Bip01 L UpperArm"), LL = FindDeep(t, "Bip01 L Forearm"), LH = FindDeep(t, "Bip01 L Hand"),
                    Head = FindDeep(t, "Bip01 Head"),
                };
            }
            return b.RU != null && b.RL != null && b.RH != null ? b : null;
        }

        private static void ConfigureArms(ArmAim arms, Bones b, Transform gun)
        {
            EditorUtil.SetRef(arms, "spine", b.Spine);
            EditorUtil.SetRef(arms, "rightUpper", b.RU);
            EditorUtil.SetRef(arms, "rightLower", b.RL);
            EditorUtil.SetRef(arms, "rightHand", b.RH);
            EditorUtil.SetRef(arms, "leftUpper", b.LU);
            EditorUtil.SetRef(arms, "leftLower", b.LL);
            EditorUtil.SetRef(arms, "leftHand", b.LH);
            EditorUtil.SetRef(arms, "gun", gun);
        }

        // ================================================================ people import

        private static GameObject ImportPerson(string model)
        {
            string path = $"{PeopleFolder}/{model}/{model}.fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) return null;
            var mats = PersonMaterials(model);
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.motionNodeName = RootBone;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            foreach (var kv in mats) importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
            importer.SaveAndReimport();
            personMaterials[model] = mats;
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        private static readonly Dictionary<string, Dictionary<string, Material>> personMaterials = new Dictionary<string, Dictionary<string, Material>>();

        /// <summary>"m003_body.jpg" -> URP material for FBX material "m003_body"; "_opacity" textures are hair cards (cutout, two-sided).</summary>
        private static Dictionary<string, Material> PersonMaterials(string model)
        {
            var result = new Dictionary<string, Material>();
            string folder = $"{PeopleFolder}/{model}/Textures";
            if (!Directory.Exists(folder)) return result;
            foreach (var file in Directory.GetFiles(folder).Where(f => f.EndsWith(".jpg") || f.EndsWith(".png")).OrderBy(f => f))
            {
                string part = Path.GetFileNameWithoutExtension(file);
                string assetPath = $"{folder}/{Path.GetFileName(file)}";
                var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (ti != null && (ti.maxTextureSize != 1024 || ti.textureType != TextureImporterType.Default))
                {
                    ti.textureType = TextureImporterType.Default;
                    ti.maxTextureSize = 1024;
                    ti.alphaIsTransparency = part.EndsWith("opacity");
                    ti.SaveAndReimport();
                }
                bool cutout = part.EndsWith("opacity");
                bool metal = part.Contains("pistol") || part.Contains("knife");
                var m = Lit("P_" + part, Color.white, part.EndsWith("head") ? 0.38f : metal ? 0.6f : 0.28f, metal ? 0.7f : 0f, null);
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                if (tex != null) m.SetTexture("_BaseMap", tex);
                if (cutout)
                {
                    m.SetFloat("_AlphaClip", 1f);
                    m.SetFloat("_Cutoff", 0.35f);
                    m.EnableKeyword("_ALPHATEST_ON");
                    m.SetFloat("_Cull", (float)CullMode.Off);
                    m.renderQueue = (int)RenderQueue.AlphaTest;
                    m.SetOverrideTag("RenderType", "TransparentCutout");
                }
                EditorUtility.SetDirty(m);
                result[part] = m;
            }
            return result;
        }

        /// <summary>Instantiates a person under <paramref name="parent"/>, facing +Z, animated, root bone pinned. Returns its Animator.</summary>
        private static Animator InstallPerson(GameObject modelAsset, string model, Transform parent, RuntimeAnimatorController controller)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            go.name = model;
            go.transform.SetParent(parent, false);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);

            var foot = FindDeep(go.transform, "Bip01 L Foot");
            var toe = FindDeep(go.transform, "Bip01 L Toe0");
            if (foot != null && toe != null && (toe.position - foot.position).z < 0f)
                go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            var animator = go.GetComponent<Animator>();
            if (animator == null) animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullCompletely;   // crowds: no bone work off screen

            var root = FindDeep(go.transform, RootBone);
            if (root != null)
            {
                var pin = go.AddComponent<RootBonePin>();
                EditorUtil.SetRef(pin, "rootBone", root);
                EditorUtil.SetRef(pin, "space", go.transform);
            }

            personMaterials.TryGetValue(model, out var mats);
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                r.updateWhenOffscreen = false;
                r.shadowCastingMode = ShadowCastingMode.On;
                if (r.sharedMesh != null && r.sharedMesh.vertexCount < 10) { r.enabled = false; continue; }
                if (mats == null) continue;
                // safety net when the importer remap did not apply (e.g. material names with suffixes)
                var shared = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < shared.Length; i++)
                {
                    if (shared[i] == null) continue;
                    string n = shared[i].name.Replace(" (Instance)", "");
                    var hit = mats.FirstOrDefault(kv => n == kv.Key || n.StartsWith(kv.Key));
                    if (hit.Value != null && shared[i] != hit.Value) { shared[i] = hit.Value; changed = true; }
                }
                if (changed) r.sharedMaterials = shared;
            }
            return animator;
        }

        // ================================================================ prefabs

        private static void CreatePart8Prefabs(BTCAssets a)
        {
            EditorUtil.EnsureFolder(PeoplePrefabs);

            // animator controllers: male (= courier's) and female
            if (a.CourierController == null)
            {
                foreach (var (file, loop) in CourierClips) ConfigureClipImport($"{RocketboxAnimFolder}/RB_{file}.fbx", loop);
                a.CourierController = CreateCourierController();
            }
            else
            {
                foreach (var (file, loop) in CourierClips.Where(c => c.file.StartsWith("f_")))
                    ConfigureClipImport($"{RocketboxAnimFolder}/RB_{file}.fbx", loop);
            }
            a.FemaleController = CreateRocketboxController(BTCPaths.Animations + "/AC_PersonFemale.controller", "f");

            // pickups first: enemies drop ammo
            a.AmmoPickup = CreatePickupPrefab(a, PickupKind.Ammo);
            a.HealthPickup = CreatePickupPrefab(a, PickupKind.Health);
            a.PackagePickup = CreatePickupPrefab(a, PickupKind.Package);

            var civs = new List<GameObject>();
            foreach (var model in CivilianModels)
            {
                var asset = ImportPerson(model);
                if (asset == null) { Debug.LogWarning($"[BTC Setup] PART 8: {model} not found - civilians keep the old body."); continue; }
                a.PeopleModels[model] = asset;
                civs.Add(CreatePersonCivilian(a, model, asset));
            }
            a.CivilianVariants = civs.ToArray();

            a.EnemyGuardMale = CreateEnemyPrefab(a, "Security_Male_01", "Enemy_Guard_M", a.GuardPistol, false, 100f, 0.32f);
            a.EnemyGuardFemale = CreateEnemyPrefab(a, "Security_Female_01", "Enemy_Guard_F", a.GuardPistol, false, 90f, 0.36f);
            a.EnemySoldier = CreateEnemyPrefab(a, "Military_Male_01", "Enemy_Mercenary", a.Rifle, true, 140f, 0.28f);

            a.ParkedCars = CreateParkedDrivableCars(a);
        }

        private static GameObject CreatePersonCivilian(BTCAssets a, string model, GameObject asset)
        {
            var root = new GameObject("NPC_Civilian_" + model);
            AddAgent(root, 0.3f, 1.8f, 1.3f);
            var visual = EditorUtil.Empty("Visual", root.transform);
            var animator = InstallPerson(asset, model, visual.transform, IsFemale(model) ? (RuntimeAnimatorController)a.FemaleController : a.CourierController);
            var eye = EditorUtil.Empty("Eye", root.transform, new Vector3(0f, 1.62f, 0.12f));

            var motor = root.AddComponent<NPCMotor>();
            EditorUtil.SetRef(motor, "animator", animator);
            EditorUtil.SetRef(motor, "bobTarget", visual.transform);
            EditorUtil.SetFloat(motor, "bobAmplitude", 0f);   // the walk cycle moves the body now
            var perception = root.AddComponent<NPCPerception>();
            EditorUtil.SetRef(perception, "eye", eye.transform);
            EditorUtil.SetLayerMask(perception, "obstacleMask", SightMask());

            var speech = root.AddComponent<SpeechBubble>();
            EditorUtil.SetRef(speech, "text", WorldText(root.transform, "Speech", new Vector3(0f, 2.25f, 0f), 2.2f, Color.white));
            var brain = root.AddComponent<CivilianBrain>();
            EditorUtil.SetRef(brain, "profile", a.CivilianProfile);
            EditorUtil.SetRef(brain, "speech", speech);
            var label = root.AddComponent<NPCDebugLabel>();
            EditorUtil.SetRef(label, "source", brain);
            EditorUtil.SetRef(label, "label", WorldText(root.transform, "StateLabel", new Vector3(0f, 2.6f, 0f), 2f, new Color(0.6f, 1f, 1f)));

            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("NPC"));
            AddMapIcon(a, root.transform, "Icon_Civilian", 2.2f, null, false);
            return SavePrefab(root, $"{PeoplePrefabs}/NPC_Civilian_{model}.prefab");
        }

        /// <summary>Armed enemy: NavMeshAgent + Health + EnemyBrain, head hitbox (x2.5), gun with arm IK.</summary>
        private static GameObject CreateEnemyPrefab(BTCAssets a, string model, string prefabName, WeaponDefinition weapon, bool rifle,
            float hp, float accuracy)
        {
            var root = new GameObject(prefabName);
            var agent = AddAgent(root, 0.32f, 1.8f, 3.5f);
            var capsule = root.GetComponent<CapsuleCollider>();
            capsule.height = 1.5f;                      // the head has its own hitbox above it
            capsule.center = new Vector3(0f, 0.75f, 0f);
            capsule.radius = 0.45f;                     // PART 10.1: the body is easier to hit (the agent keeps 0.32)
            agent.stoppingDistance = 0.6f;
            agent.avoidancePriority = 30;

            var health = root.AddComponent<Health>();
            EditorUtil.SetFloat(health, "maxHealth", hp);

            var visual = EditorUtil.Empty("Visual", root.transform);
            Animator animator = null;
            var asset = ImportPerson(model);
            if (asset != null)
                animator = InstallPerson(asset, model, visual.transform, IsFemale(model) ? (RuntimeAnimatorController)a.FemaleController : a.CourierController);
            else
            {
                EditorUtil.Prim(PrimitiveType.Capsule, "Body", visual.transform, new Vector3(0f, 0.82f, 0f), new Vector3(0.55f, 0.8f, 0.5f), a.M("Metal_Dark"), false);
                EditorUtil.Prim(PrimitiveType.Sphere, "Head", visual.transform, new Vector3(0f, 1.6f, 0f), Vector3.one * 0.32f, a.M("Skin"), false);
            }
            var bones = ArmBones(animator);

            // head hitbox: follows the head bone (or a fixed spot on the placeholder)
            Transform headParent = bones?.Head != null ? bones.Head : visual.transform;
            var headBox = EditorUtil.Empty("HeadHitbox", headParent);
            headBox.transform.position = (bones?.Head != null ? bones.Head.position : root.transform.position + Vector3.up * 1.6f) + Vector3.up * 0.06f;
            headBox.AddComponent<SphereCollider>().radius = 0.14f;
            EditorUtil.SetFloat(headBox.AddComponent<DamageZone>(), "multiplier", 2.5f);

            Transform muzzle;
            ArmAim arms = null;
            if (bones != null)
            {
                var gun = BuildGun(a, animator.transform, rifle, out muzzle);
                gun.SetActive(false);
                arms = animator.gameObject.AddComponent<ArmAim>();
                ConfigureArms(arms, bones, gun.transform);
            }
            else
            {
                var gun = BuildGun(a, visual.transform, rifle, out muzzle);
                gun.transform.localPosition = new Vector3(0.22f, 1.25f, 0.35f);
            }
            var eye = EditorUtil.Empty("Eye", root.transform, new Vector3(0f, 1.62f, 0.12f));

            // PART 10.1: health bar over the head (shows the hits land)
            if (!a.Mat.ContainsKey("HP_Back")) a.Mat["HP_Back"] = Unlit("HP_Back", new Color(0.05f, 0.05f, 0.05f));
            if (!a.Mat.ContainsKey("HP_Fill")) a.Mat["HP_Fill"] = Unlit("HP_Fill", new Color(1f, 0.15f, 0.12f));
            var hpRoot = EditorUtil.Empty("HealthBar", root.transform, new Vector3(0f, 2.25f, 0f));
            var hpBar = EditorUtil.Empty("Bar", hpRoot.transform);
            EditorUtil.Prim(PrimitiveType.Quad, "Back", hpBar.transform, new Vector3(0f, 0f, 0.002f), new Vector3(0.72f, 0.1f, 1f), a.M("HP_Back"), false);
            var hpFill = EditorUtil.Prim(PrimitiveType.Quad, "Fill", hpBar.transform, Vector3.zero, new Vector3(0.68f, 0.07f, 1f), a.M("HP_Fill"), false);
            foreach (var r in hpRoot.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            var hb = hpRoot.AddComponent<EnemyHealthBar>();
            EditorUtil.SetRef(hb, "health", health);
            EditorUtil.SetRef(hb, "fill", hpFill.transform);
            EditorUtil.SetRef(hb, "bar", hpBar);

            var brain = root.AddComponent<EnemyBrain>();
            EditorUtil.SetRef(brain, "weapon", weapon);
            EditorUtil.SetFloat(brain, "accuracy", accuracy);
            if (animator != null) EditorUtil.SetRef(brain, "animator", animator);
            if (arms != null) EditorUtil.SetRef(brain, "arms", arms);
            EditorUtil.SetRef(brain, "muzzle", muzzle);
            EditorUtil.SetRef(brain, "eye", eye.transform);
            EditorUtil.SetRef(brain, "visualRoot", visual.transform);
            EditorUtil.SetLayerMask(brain, "sightMask", SightMask());
            EditorUtil.SetRef(brain, "dropOnDeath", a.AmmoPickup);
            if (rifle) EditorUtil.SetFloat(brain, "viewDistance", 40f);

            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("NPC"));
            AddMapIcon(a, root.transform, "Icon_Enemy", 2.6f, null, false);
            return SavePrefab(root, $"{PeoplePrefabs}/{prefabName}.prefab");
        }

        private static GameObject CreatePickupPrefab(BTCAssets a, PickupKind kind)
        {
            var root = new GameObject("Pickup_" + kind);
            var col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = kind == PickupKind.Package ? 1.3f : 0.9f;
            col.center = new Vector3(0f, 0.6f, 0f);
            var visual = EditorUtil.Empty("Visual", root.transform, new Vector3(0f, 0.6f, 0f));
            Color glow;
            switch (kind)
            {
                case PickupKind.Ammo:
                    EditorUtil.Box("Box", visual.transform, Vector3.zero, new Vector3(0.45f, 0.26f, 0.3f), a.M("Pickup_Ammo"), false);
                    EditorUtil.Box("Band", visual.transform, new Vector3(0f, 0.06f, 0f), new Vector3(0.46f, 0.05f, 0.31f), a.M("Neon_Gold"), false);
                    glow = new Color(1f, 0.8f, 0.3f);
                    break;
                case PickupKind.Health:
                    EditorUtil.Box("Box", visual.transform, Vector3.zero, new Vector3(0.42f, 0.3f, 0.2f), a.M("Pickup_White"), false);
                    EditorUtil.Box("CrossH", visual.transform, new Vector3(0f, 0f, -0.105f), new Vector3(0.24f, 0.07f, 0.01f), a.M("Pickup_Red"), false);
                    EditorUtil.Box("CrossV", visual.transform, new Vector3(0f, 0f, -0.105f), new Vector3(0.07f, 0.24f, 0.01f), a.M("Pickup_Red"), false);
                    glow = new Color(1f, 0.3f, 0.3f);
                    break;
                default:
                    EditorUtil.Box("Box", visual.transform, Vector3.zero, new Vector3(0.6f, 0.45f, 0.45f), a.M("Cardboard"), false);
                    EditorUtil.Box("Tape", visual.transform, new Vector3(0f, 0.226f, 0f), new Vector3(0.12f, 0.01f, 0.46f), a.M("Neon_Cyan"), false);
                    EditorUtil.Cylinder("Beam", visual.transform, new Vector3(0f, -0.6f, 0f), 0.04f, 6f, a.M("Gate_Neon"), false);
                    glow = new Color(0.3f, 0.9f, 1f);
                    break;
            }
            var l = EditorUtil.Empty("Glow", visual.transform, new Vector3(0f, 0.3f, 0f)).AddComponent<Light>();   // hidden with the visual
            l.type = LightType.Point;
            l.range = 3.5f;
            l.intensity = 2f;
            l.color = glow;
            l.shadows = LightShadows.None;
            foreach (var r in root.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;

            var p = root.AddComponent<Pickup>();
            EditorUtil.SetEnumByName(p, "kind", kind.ToString());
            EditorUtil.SetInt(p, "amount", kind == PickupKind.Ammo ? 24 : kind == PickupKind.Health ? 40 : 1);
            EditorUtil.SetFloat(p, "respawnSeconds", kind == PickupKind.Health ? 60f : 45f);
            EditorUtil.SetRef(p, "visual", visual.transform);
            EditorUtil.SetLayerRecursive(root, 2);   // Ignore Raycast: bullets and the camera pass through
            return SavePrefab(root, $"{PeoplePrefabs}/Pickup_{kind}.prefab");
        }

        /// <summary>PART 8: parked cars are real vehicles now: walk up, press F, drive.</summary>
        private static GameObject[] CreateParkedDrivableCars(BTCAssets a)
        {
            bool lux = HasLuxCars;
            var list = new List<GameObject>();
            string[] paints = lux
                ? new[] { "CarPaint_Wine", "CarPaint_Navy", "CarPaint_Silver", "CarPaint_Emerald", "CarPaint_Pearl", "CarPaint_Black" }
                : new[] { "Vehicle_Red", "Vehicle_Blue", "Vehicle_White", "Vehicle_Red", "Vehicle_Blue", "Vehicle_White" };
            string[] glows = { "Car_Underglow", "Car_Underglow_Pink", "Car_Underglow_Gold" };
            for (int i = 0; i < paints.Length; i++)
                list.Add(CreateCarPrefab(a, "Vehicle_Parked_" + (i + 1), a.ExecutiveSettings != null ? a.ExecutiveSettings : a.TaxiSettings,
                    a.M(paints[i]), lux ? a.M("Car_Chrome") : a.M("Metal_Dark"), false, "car", a.M(glows[i % glows.Length]), mapIcon: false));
            for (int i = 0; i < 2; i++)
                list.Add(CreateCarPrefab(a, "Vehicle_ParkedVan_" + (i + 1), a.VanSettings,
                    a.M(i == 0 ? (lux ? "CarPaint_Silver" : "Vehicle_White") : (lux ? "CarPaint_Navy" : "Vehicle_Blue")),
                    a.M("Vehicle_Orange"), true, "van", null, mapIcon: false));
            return list.Where(g => g != null).ToArray();
        }

        /// <summary>Spawns drivable parked cars (scene builders).</summary>
        internal static GameObject SpawnParkedCar(BTCAssets a, Transform parent, Vector3 pos, float yaw, System.Random rng, bool vanOk = true)
        {
            if (a.ParkedCars == null || a.ParkedCars.Length == 0) return null;
            var pool = vanOk ? a.ParkedCars : a.ParkedCars.Where(p => !p.name.Contains("Van")).ToArray();
            var prefab = pool[rng.Next(pool.Length)];
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            return go;
        }

        /// <summary>A person standing still (taxi passengers): model + idle animation, no AI.</summary>
        internal static GameObject StandingPerson(BTCAssets a, Transform parent, string name, Vector3 pos, float yaw, string model)
        {
            var root = EditorUtil.Empty(name, parent, pos);
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            if (a.PeopleModels.TryGetValue(model, out var asset))
            {
                var anim = InstallPerson(asset, model, root.transform, IsFemale(model) ? (RuntimeAnimatorController)a.FemaleController : a.CourierController);
                anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            }
            else
            {
                EditorUtil.Prim(PrimitiveType.Capsule, "Body", root.transform, new Vector3(0f, 0.82f, 0f), new Vector3(0.55f, 0.8f, 0.5f), a.M("Civ_3"), false);
                EditorUtil.Prim(PrimitiveType.Sphere, "Head", root.transform, new Vector3(0f, 1.6f, 0f), Vector3.one * 0.32f, a.M("Skin"), false);
            }
            var wave = EditorUtil.Empty("Waving", root.transform, new Vector3(0f, 2.3f, 0f));
            var t = WorldText(wave.transform, "Label", Vector3.zero, 2.4f, new Color(1f, 0.85f, 0.2f), "TAKSİ!");
            t.fontStyle = TMPro.FontStyles.Bold;
            return root;
        }

        internal static TMPro.TextMeshPro Label3D(Transform parent, string name, Vector3 localPos, float size, Color color, string text) =>
            WorldText(parent, name, localPos, size, color, text);
    }
}
