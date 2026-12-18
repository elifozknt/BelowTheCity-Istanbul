using BelowTheCity.Abilities;
using BelowTheCity.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 10: grenade, supply crates (normal + golden), the crate placement in the city, and the HUD for
    /// abilities, armor, weapon slots and the crate-opening reel.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        private static void CreatePart10Assets(BTCAssets a)
        {
            a.Mat["Crate_Body"] = Lit("Crate_Body", new Color(0.16f, 0.2f, 0.24f), 0.45f, 0.6f, null);
            a.Mat["Crate_Gold"] = Lit("Crate_Gold", new Color(0.85f, 0.62f, 0.12f), 0.75f, 0.9f, new Color(0.5f, 0.32f, 0.02f));
            a.Mat["Crate_Glow"] = Lit("Crate_Glow", new Color(0.2f, 0.45f, 1f), 0.5f, 0f, new Color(0.6f, 1.6f, 5f));
            a.Mat["Crate_GlowGold"] = Lit("Crate_GlowGold", new Color(1f, 0.75f, 0.2f), 0.5f, 0f, new Color(5f, 3.4f, 0.6f));
            a.Mat["Icon_Crate"] = Unlit("Icon_Crate", new Color(0.46f, 0.56f, 1f));
            a.Grenade = CreateGrenadePrefab(a);
            a.Crate = CreateCratePrefab(a, false);
            a.Drone = CreateDronePrefab(a);
            a.GoldenCrate = CreateCratePrefab(a, true);
        }

        /// <summary>PART 10.2: the signal drone of Chapter 2 (original quadcopter from boxes and discs).</summary>
        private static GameObject CreateDronePrefab(BTCAssets a)
        {
            a.Mat["Drone_Rotor"] = Lit("Drone_Rotor", new Color(0.1f, 0.1f, 0.12f, 1f), 0.6f, 0.3f, null);
            var root = new GameObject("Enemy_SignalDrone");
            var col = root.AddComponent<SphereCollider>();
            col.radius = 0.95f;   // generous: it is a flying target
            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.mass = 25f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            var body = EditorUtil.Empty("Body", root.transform);
            EditorUtil.Box("Hull", body.transform, Vector3.zero, new Vector3(0.62f, 0.2f, 0.75f), a.M("Gun_Metal"), false);
            EditorUtil.Box("Dome", body.transform, new Vector3(0f, 0.13f, 0.05f), new Vector3(0.36f, 0.1f, 0.4f), a.M("Signal_Glow"), false);
            var rotors = new System.Collections.Generic.List<Transform>();
            for (int i = 0; i < 4; i++)
            {
                float sx = i % 2 == 0 ? -1f : 1f, sz = i < 2 ? -1f : 1f;
                var end = new Vector3(0.62f * sx, 0.06f, 0.62f * sz);
                var arm = EditorUtil.Box("Arm" + i, body.transform, end * 0.5f, new Vector3(0.08f, 0.06f, 0.9f), a.M("Gun_Metal"), false);
                arm.transform.localRotation = Quaternion.LookRotation(new Vector3(sx, 0f, sz));
                EditorUtil.Cylinder("Motor" + i, body.transform, end - Vector3.up * 0.05f, 0.07f, 0.1f, a.M("Gun_Grip"), false);
                var rotor = EditorUtil.Empty("Rotor" + i, body.transform, end + Vector3.up * 0.06f);
                EditorUtil.Box("BladeA", rotor.transform, Vector3.zero, new Vector3(0.62f, 0.01f, 0.06f), a.M("Drone_Rotor"), false);
                EditorUtil.Box("BladeB", rotor.transform, Vector3.zero, new Vector3(0.06f, 0.01f, 0.62f), a.M("Drone_Rotor"), false);
                rotors.Add(rotor.transform);
                EditorUtil.Box("Led" + i, body.transform, end - Vector3.up * 0.11f, new Vector3(0.07f, 0.03f, 0.07f), i < 2 ? a.M("Pickup_Red") : a.M("Neon_Cyan"), false);
            }
            var gunPoint = EditorUtil.Empty("GunPoint", body.transform, new Vector3(0f, -0.2f, 0.4f));
            EditorUtil.Box("Turret", body.transform, new Vector3(0f, -0.15f, 0.3f), new Vector3(0.1f, 0.1f, 0.3f), a.M("Gun_Metal"), false);

            var alive = EditorUtil.Empty("AliveFx", root.transform);
            EditorUtil.Prim(PrimitiveType.Sphere, "SignalOrb", alive.transform, new Vector3(0f, 0.35f, 0f), Vector3.one * 0.22f, a.M("Signal_Glow"), false);
            EditorUtil.Cylinder("SignalBeam", alive.transform, new Vector3(0f, 0.35f, 0f), 0.03f, 18f, a.M("Signal_Glow"), false);
            var l = EditorUtil.Empty("Light", alive.transform, new Vector3(0f, -0.4f, 0f)).AddComponent<Light>();
            l.type = LightType.Spot;
            l.spotAngle = 70f;
            l.range = 18f;
            l.intensity = 6f;
            l.color = new Color(0.4f, 0.9f, 1f);
            l.shadows = LightShadows.None;
            l.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);   // searchlight on the street
            var smoke = VFXFactory.EngineSmoke("WreckSmoke", root.transform, Vector3.zero);
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (var r in root.GetComponentsInChildren<Renderer>()) if (!(r is ParticleSystemRenderer)) r.shadowCastingMode = ShadowCastingMode.On;

            var health = root.AddComponent<BelowTheCity.Combat.Health>();
            EditorUtil.SetFloat(health, "maxHealth", 120f);
            var d = root.AddComponent<BelowTheCity.Combat.SignalDrone>();
            EditorUtil.SetRef(d, "weapon", a.Rifle);
            EditorUtil.SetRef(d, "gunPoint", gunPoint.transform);
            EditorUtil.SetLayerMask(d, "sightMask", SightMask());
            EditorUtil.SetRefs(d, "rotors", rotors);
            EditorUtil.SetRef(d, "body", body.transform);
            EditorUtil.SetRef(d, "aliveFx", alive);
            EditorUtil.SetRef(d, "wreckSmoke", smoke);
            var target = root.AddComponent<BelowTheCity.Missions.MissionTarget>();
            EditorUtil.SetString(target, "targetId", "signal_drone");
            EditorUtil.SetVector3(target, "markerOffset", new Vector3(0f, 1.4f, 0f));
            EditorUtil.SetLayerRecursive(root, EditorUtil.Layer("Interactable"));   // shootable now, E-able when it is down
            AddMapIcon(a, root.transform, "Icon_Enemy", 7f, a.Arrow, true);
            return SavePrefab(root, $"{PeoplePrefabs}/Enemy_SignalDrone.prefab");
        }

        private static GameObject CreateGrenadePrefab(BTCAssets a)
        {
            var root = new GameObject("Thrown_Grenade");
            var col = root.AddComponent<SphereCollider>();
            col.radius = 0.09f;
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 0.6f;
            rb.linearDamping = 0.1f;
            rb.angularDamping = 0.5f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            EditorUtil.Prim(PrimitiveType.Sphere, "Body", root.transform, Vector3.zero, new Vector3(0.15f, 0.18f, 0.15f), a.M("Pickup_Ammo"), false);
            EditorUtil.Cylinder("Cap", root.transform, new Vector3(0f, 0.08f, 0f), 0.035f, 0.05f, a.M("Gun_Metal"), false);
            var l = EditorUtil.Empty("Blink", root.transform, new Vector3(0f, 0.12f, 0f)).AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 2.5f;
            l.intensity = 3f;
            l.color = new Color(1f, 0.2f, 0.15f);
            l.shadows = LightShadows.None;
            var g = root.AddComponent<Grenade>();
            EditorUtil.SetRef(g, "blink", l);
            foreach (var r in root.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            EditorUtil.EnsureFolder(PeoplePrefabs);
            return SavePrefab(root, $"{PeoplePrefabs}/Thrown_Grenade.prefab");
        }

        private static GameObject CreateCratePrefab(BTCAssets a, bool golden)
        {
            var root = new GameObject(golden ? "Loot_GoldenCrate" : "Loot_SupplyCrate");
            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(1.2f, 0.8f, 0.8f);
            col.center = new Vector3(0f, 0.4f, 0f);
            var body = golden ? a.M("Crate_Gold") : a.M("Crate_Body");
            var glowMat = golden ? a.M("Crate_GlowGold") : a.M("Crate_Glow");
            EditorUtil.Box("Base", root.transform, new Vector3(0f, 0.3f, 0f), new Vector3(1.2f, 0.6f, 0.8f), body, false);
            EditorUtil.Box("Stripe", root.transform, new Vector3(0f, 0.3f, -0.405f), new Vector3(1.0f, 0.08f, 0.01f), glowMat, false);
            EditorUtil.Box("StripeB", root.transform, new Vector3(0f, 0.3f, 0.405f), new Vector3(1.0f, 0.08f, 0.01f), glowMat, false);
            EditorUtil.Box("Inner", root.transform, new Vector3(0f, 0.58f, 0f), new Vector3(1.1f, 0.04f, 0.7f), glowMat, false);
            var hinge = EditorUtil.Empty("LidHinge", root.transform, new Vector3(0f, 0.6f, 0.4f));
            EditorUtil.Box("Lid", hinge.transform, new Vector3(0f, 0.1f, -0.4f), new Vector3(1.22f, 0.2f, 0.82f), body, false);
            EditorUtil.Box("Latch", hinge.transform, new Vector3(0f, 0.08f, -0.82f), new Vector3(0.16f, 0.12f, 0.03f), glowMat, false);
            var beacon = EditorUtil.Empty("Beacon", root.transform);
            EditorUtil.Cylinder("Beam", beacon.transform, new Vector3(0f, 0.6f, 0f), 0.06f, 7f, glowMat, false);
            var gl = EditorUtil.Empty("Glow", root.transform, new Vector3(0f, 1f, 0f)).AddComponent<Light>();
            gl.type = LightType.Point;
            gl.range = 5f;
            gl.intensity = 1.2f;
            gl.color = golden ? new Color(1f, 0.75f, 0.25f) : new Color(0.35f, 0.55f, 1f);
            gl.shadows = LightShadows.None;
            var burst = VFXFactory.Sparks("Burst", root.transform, new Vector3(0f, 0.7f, 0f), golden ? new Color(1f, 0.8f, 0.3f) : new Color(0.4f, 0.7f, 1f), false);
            var em = burst.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 60) });
            foreach (var r in beacon.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;

            var crate = root.AddComponent<SupplyCrate>();
            EditorUtil.SetRef(crate, "lid", hinge.transform);
            EditorUtil.SetRef(crate, "glow", gl);
            EditorUtil.SetRef(crate, "burst", burst);
            EditorUtil.SetRef(crate, "beacon", beacon);
            EditorUtil.SetBool(crate, "golden", golden);
            root.layer = EditorUtil.Layer("Interactable");
            AddMapIcon(a, root.transform, "Icon_Crate", golden ? 6f : 4.5f, null, false);
            return SavePrefab(root, $"{PeoplePrefabs}/{root.name}.prefab");
        }
    }

    /// <summary>PART 10: supply crates around the city (old map coordinates; RealMapScene moves them with their district).</summary>
    internal static class CrateBuilder
    {
        public static void Build(BTCAssets a, Transform gameplay)
        {
            if (a.Crate == null) return;
            var root = EditorUtil.Empty("SupplyCrates (PART 10)", gameplay).transform;
            var normal = new[]
            {
                // garage / start
                new Vector3(-74f, 0.15f, -46f), new Vector3(-104f, 0.15f, -66f),
                // pier
                new Vector3(-44f, 0.2f, 30f), new Vector3(10f, 0.2f, 34f), new Vector3(-30f, 0.2f, 16f),
                // Galata (street + plaza)
                new Vector3(-52f, 0.15f, -32f), new Vector3(-8f, 2.55f, -22f), new Vector3(-42f, 2.55f, 4f),
                // Taksim
                new Vector3(20f, 0.2f, -98f), new Vector3(62f, 0.2f, -48f), new Vector3(44f, 0.2f, -104f),
            };
            var golden = new[] { new Vector3(-25f, 2.55f, -22f), new Vector3(52f, 0.2f, -78f) };
            foreach (var p in normal) IstanbulPopulator.Spawn(a.Crate, root, p, Quaternion.Euler(0f, (p.x * 37f) % 360f, 0f));
            foreach (var p in golden) IstanbulPopulator.Spawn(a.GoldenCrate, root, p, Quaternion.Euler(0f, (p.z * 23f) % 360f, 0f));
        }
    }

    /// <summary>PART 10 HUD: abilities bar, armor bar, weapon slots, focus tint, crate reel.</summary>
    internal static class AbilityHUDBuilder
    {
        public static void Build(Canvas canvas, GameObject player)
        {
            var t = canvas.transform;
            var abilities = player.GetComponent<PlayerAbilities>();
            if (abilities == null) return;

            // full-screen focus tint (bottom of the canvas order so the HUD stays on top of it)
            var tint = UIFactory.Panel("FocusTint", t, new Color(0.35f, 0.75f, 1f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            tint.raycastTarget = false;
            tint.enabled = false;
            tint.transform.SetAsFirstSibling();

            // ability bar: bottom centre
            var bar = UIFactory.Rect("AbilityBar", t, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-210f, 26f), new Vector2(210f, 104f));
            Image Slot(string name, float x, string key, string label, Color c, out TMP_Text value)
            {
                var bg = UIFactory.Panel(name, bar, new Color(0.03f, 0.03f, 0.07f, 0.85f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                    new Vector2(x - 62f, 0f), new Vector2(x + 62f, 78f));
                bg.raycastTarget = false;
                var fill = UIFactory.Panel("Fill", bg.transform, c, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 6f));
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.sprite = Sprite("UI/Skin/UISprite.psd");
                fill.raycastTarget = false;
                var k = UIFactory.Text("Key", bg.transform, key, 17f, new Color(1f, 0.85f, 0.35f), TextAlignmentOptions.TopLeft, FontStyles.Bold);
                k.rectTransform.anchorMin = Vector2.zero; k.rectTransform.anchorMax = Vector2.one;
                k.rectTransform.offsetMin = new Vector2(8f, 0f); k.rectTransform.offsetMax = new Vector2(-6f, -4f);
                k.raycastTarget = false;
                var l = UIFactory.Text("Label", bg.transform, label, 17f, Color.white, TextAlignmentOptions.Bottom, FontStyles.Bold);
                l.rectTransform.anchorMin = Vector2.zero; l.rectTransform.anchorMax = Vector2.one;
                l.rectTransform.offsetMin = new Vector2(4f, 10f); l.rectTransform.offsetMax = new Vector2(-4f, -4f);
                l.raycastTarget = false;
                value = l;
                return fill;
            }
            var dodge = Slot("Dodge", -140f, "C", "KAÇIŞ", new Color(0.35f, 1f, 0.9f), out _);
            var focus = Slot("Focus", 0f, "V", "ODAK", new Color(0.45f, 0.7f, 1f), out _);
            var grenadeFill = Slot("Grenade", 140f, "G", "EL BOMBASI", new Color(1f, 0.6f, 0.25f), out var grenadeLabel);
            grenadeFill.fillAmount = 1f;
            var grenadeCount = UIFactory.Text("Count", grenadeLabel.transform.parent, "×2", 26f, new Color(1f, 0.75f, 0.35f), TextAlignmentOptions.TopRight, FontStyles.Bold);
            grenadeCount.rectTransform.anchorMin = Vector2.zero; grenadeCount.rectTransform.anchorMax = Vector2.one;
            grenadeCount.rectTransform.offsetMin = new Vector2(4f, 0f); grenadeCount.rectTransform.offsetMax = new Vector2(-8f, -2f);
            grenadeCount.raycastTarget = false;

            // armor bar: just above the ability bar
            var armorBg = UIFactory.Panel("Armor", t, new Color(0.03f, 0.03f, 0.07f, 0.85f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-202f, 110f), new Vector2(202f, 124f));
            armorBg.raycastTarget = false;
            var armorFill = UIFactory.Panel("Fill", armorBg.transform, new Color(0.35f, 0.65f, 1f), Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f));
            armorFill.type = Image.Type.Filled;
            armorFill.fillMethod = Image.FillMethod.Horizontal;
            armorFill.sprite = Sprite("UI/Skin/UISprite.psd");
            armorFill.raycastTarget = false;
            var armorLabel = UIFactory.Text("Label", armorBg.transform, "ZIRH", 13f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            armorLabel.rectTransform.anchorMin = Vector2.zero; armorLabel.rectTransform.anchorMax = Vector2.one;
            armorLabel.rectTransform.offsetMin = Vector2.zero; armorLabel.rectTransform.offsetMax = Vector2.zero;
            armorLabel.raycastTarget = false;
            armorBg.gameObject.SetActive(false);

            // weapon slots: above the ammo counter (bottom-right)
            var weaponText = UIFactory.Text("WeaponSlots", t, "", 19f, Color.white, TextAlignmentOptions.BottomRight, FontStyles.Bold);
            weaponText.rectTransform.anchorMin = weaponText.rectTransform.anchorMax = new Vector2(1f, 0f);
            weaponText.rectTransform.offsetMin = new Vector2(-520f, 124f);
            weaponText.rectTransform.offsetMax = new Vector2(-40f, 152f);
            weaponText.raycastTarget = false;

            var hud = canvas.gameObject.AddComponent<AbilityHUD>();
            EditorUtil.SetRef(hud, "abilities", abilities);
            EditorUtil.SetRef(hud, "health", player.GetComponent<BelowTheCity.Player.PlayerHealth>());
            EditorUtil.SetRef(hud, "weapon", player.GetComponent<BelowTheCity.Combat.PlayerWeapon>());
            EditorUtil.SetRef(hud, "barRoot", bar.gameObject);
            EditorUtil.SetRef(hud, "dodgeFill", dodge);
            EditorUtil.SetRef(hud, "focusFill", focus);
            EditorUtil.SetRef(hud, "grenadeText", grenadeCount);
            EditorUtil.SetRef(hud, "armorFill", armorFill);
            EditorUtil.SetRef(hud, "armorRoot", armorBg.gameObject);
            EditorUtil.SetRef(hud, "weaponText", weaponText);
            EditorUtil.SetRef(hud, "focusTint", tint);

            BuildCrateReel(canvas);
        }

        private static void BuildCrateReel(Canvas canvas)
        {
            var t = canvas.transform;
            var root = UIFactory.Panel("CrateReel", t, new Color(0.02f, 0.02f, 0.05f, 0.9f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(-460f, 140f), new Vector2(460f, 330f));
            root.raycastTarget = false;
            var title = UIFactory.Text("Title", root.transform, "ERZAK SANDIĞI", 20f, new Color(1f, 0.85f, 0.35f), TextAlignmentOptions.Top, FontStyles.Bold);
            title.rectTransform.anchorMin = new Vector2(0f, 1f); title.rectTransform.anchorMax = Vector2.one;
            title.rectTransform.offsetMin = new Vector2(0f, -32f); title.rectTransform.offsetMax = new Vector2(0f, -6f);
            title.raycastTarget = false;

            var view = UIFactory.Rect("Viewport", root.transform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(16f, -48f), new Vector2(-16f, 52f));
            view.gameObject.AddComponent<RectMask2D>();
            var strip = UIFactory.Rect("Strip", view, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var card = UIFactory.Panel("Card", strip, new Color(0.2f, 0.2f, 0.25f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-80f, -46f), new Vector2(80f, 46f));
            card.raycastTarget = false;
            var cardBar = UIFactory.Panel("Bar", card.transform, Color.white, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 7f));
            cardBar.raycastTarget = false;
            var cardText = UIFactory.Text("Name", card.transform, "", 18f, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            cardText.rectTransform.anchorMin = Vector2.zero; cardText.rectTransform.anchorMax = Vector2.one;
            cardText.rectTransform.offsetMin = new Vector2(6f, 8f); cardText.rectTransform.offsetMax = new Vector2(-6f, -4f);
            cardText.textWrappingMode = TextWrappingModes.Normal;
            cardText.raycastTarget = false;

            var marker = UIFactory.Panel("Marker", root.transform, new Color(1f, 0.85f, 0.3f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-2f, -58f), new Vector2(2f, 62f));
            marker.raycastTarget = false;
            var result = UIFactory.Text("Result", root.transform, "", 24f, Color.white, TextAlignmentOptions.Bottom, FontStyles.Bold);
            result.rectTransform.anchorMin = Vector2.zero; result.rectTransform.anchorMax = new Vector2(1f, 0f);
            result.rectTransform.offsetMin = new Vector2(0f, 4f); result.rectTransform.offsetMax = new Vector2(0f, 44f);
            result.raycastTarget = false;
            var flash = UIFactory.Panel("Flash", root.transform, new Color(1f, 1f, 1f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            flash.raycastTarget = false;

            var ui = canvas.gameObject.AddComponent<CrateRewardUI>();
            EditorUtil.SetRef(ui, "root", root.gameObject);
            EditorUtil.SetRef(ui, "strip", strip);
            EditorUtil.SetRef(ui, "cardTemplate", card.rectTransform);
            EditorUtil.SetRef(ui, "resultText", result);
            EditorUtil.SetRef(ui, "flash", flash);
            root.gameObject.SetActive(false);
        }

        private static Sprite Sprite(string path) => AssetDatabase.GetBuiltinExtraResource<Sprite>(path);
    }
}
