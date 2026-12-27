using System.Collections.Generic;
using System.Linq;
using BelowTheCity.Core;
using BelowTheCity.Story;
using BelowTheCity.World;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 16: "Kerem nerede?" - the dark city, ringing phones, three generators, the dragon of Taksim and the finale.
    /// Called by StreetLifeBuilder, so everything lives under the same EXTRAS root and can be rebuilt.
    /// </summary>
    internal static class StoryBuilder
    {
        private const float Street = 0.15f;
        private static readonly Color Turquoise = new Color(0.25f, 0.95f, 0.9f), Warm = new Color(1f, 0.72f, 0.4f);
        private static Dictionary<string, Material> mats;

        // ================================================================ scenes

        public static void Istanbul(Transform extras, Dictionary<string, Material> materials, System.Func<string, Vector3, Vector3> ground)
        {
            mats = materials;
            var root = EditorUtil.Empty("Story (PART 16)", extras).transform;
            Blackout(root, extras);
            Phones(root);
            Generators(root, ground);
            Writings(root);
            var dragon = Dragon(root);
            Quest(root, dragon);
            EditorUtil.Empty("DragonGuide", root).AddComponent<DragonGuide>();   // PART 20: steps of chapter 3
            Music(root, dragon);
            Finale(root, dragon);
            Panel();
            EndingTime();
        }

        /// <summary>The dragon flies over the city behind the main menu.</summary>
        public static void Menu(Transform extras, Dictionary<string, Material> materials)
        {
            mats = materials;
            var root = EditorUtil.Empty("Story (PART 16)", extras).transform;
            var dragon = Dragon(root);
            Object.DestroyImmediate(root.Find("DragonPlinth").gameObject);
            EditorUtil.SetRef(EditorUtil.Empty("MenuDragon", root).AddComponent<MenuDragon>(), "dragon", dragon);

            // the title stays on one line
            foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (t.name != "Title" || t.text != "BELOW THE CITY") continue;
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.enableAutoSizing = true;
                t.fontSizeMin = 40f;
                t.fontSizeMax = 78f;
            }
        }

        public static void Metro(Transform extras, Dictionary<string, Material> materials)
        {
            mats = materials;
            var root = EditorUtil.Empty("Story (PART 16)", extras).transform;
            Phone(root, 4, null, new Vector3(8.2f, 0f, 41.5f), 270f, Condition(WorldFlags.SignalTraced, PowerRequirement.Any), 0,
                "Yaklaştın. Adımlarını duyuyorum.",
                "Çekirdek uyanmadan kapım açılmaz. Üç hattı onar, gerisini şehir halleder.",
                "Seni bekliyorum, kurye. On yıldır bekliyorum.");
            Panel();
        }

        // ================================================================ darkness

        private static WorldCondition Condition(string required, PowerRequirement power, string forbidden = "") =>
            new WorldCondition { requiredFlag = required, forbiddenFlag = forbidden, surfacePower = power };

        private static void SetCondition(Object target, WorldCondition c)
        {
            var so = new SerializedObject(target);
            so.FindProperty("condition.requiredFlag").stringValue = c.requiredFlag;
            so.FindProperty("condition.forbiddenFlag").stringValue = c.forbiddenFlag;
            so.FindProperty("condition.surfacePower").enumValueIndex = (int)c.surfacePower;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Blackout(Transform root, Transform extras)
        {
            var sky = EditorUtil.Empty("CityBlackout", root).AddComponent<CityBlackout>();
            EditorUtil.SetRef(sky, "thump", Sound(sky.transform, "Thump", "story_blackout", 1f, false, 0f, 500f));

            // the lamps, signs, windows and shops that already went dark: now in a wave, and district by district
            foreach (var a in Object.FindObjectsByType<WorldConditionActivator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (a.name.StartsWith("Blackout_")) { EditorUtil.SetFloat(a, "waveSpeed", 42f); EditorUtil.SetBool(a, "districtAware", true); }
            // light strips, far bridge, Galata rings and the monument used to stay lit: they need electricity too
            var city = CityRoot();
            if (city != null)
            {
                foreach (var part in new[] { "Cafe", "Windows", "SlitRing", "WindowRing", "ArchWindow", "DeckLights", "Cable", "Monument_Cap" })
                    Dark(root, city, part, "__none__", true);
                // the glowing strips of the oldest buildings do not fit the real window facades around the square
                foreach (var r in city.GetComponentsInChildren<Renderer>(true))
                {
                    Vector3 p = r.transform.position;
                    if (r.name == "Windows" && Mathf.Abs(p.x) < 125f && p.z > -125f && p.z < 45f) r.enabled = false;
                }
            }
            Dark(root, extras, "Entrances", "__none__", true);
            Dark(root, extras, "BusStop", "__none__", true);
        }

        /// <summary>The environment root, read from the building blackout that was set up with the city.</summary>
        private static Transform CityRoot()
        {
            foreach (var a in Object.FindObjectsByType<WorldConditionActivator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (a.name != "Blackout_Building") continue;
                var roots = new SerializedObject(a).FindProperty("roots");
                if (roots.arraySize > 0) return roots.GetArrayElementAtIndex(0).objectReferenceValue as Transform;
            }
            return null;
        }

        private static void Dark(Transform root, Transform roots, string rendererName, string lightName, bool district)
        {
            var dark = EditorUtil.Empty("Dark_" + rendererName, root).AddComponent<WorldConditionActivator>();
            SetCondition(dark, WorldCondition.Blackout);
            EditorUtil.SetBool(dark, "activeWhenTrue", false);
            EditorUtil.SetRefs(dark, "roots", new[] { roots });
            EditorUtil.SetString(dark, "lightNameFilter", lightName);
            EditorUtil.SetString(dark, "rendererNameFilter", rendererName);
            EditorUtil.SetFloat(dark, "waveSpeed", 42f);
            EditorUtil.SetBool(dark, "districtAware", district);
        }

        // ================================================================ tram

        /// <summary>Hides the box tram and puts the modelled one in its place. Movement, route and collider stay as they were.</summary>
        public static void Tram(Transform extras, Dictionary<string, Material> materials)
        {
            mats = materials;
            var tram = GameObject.Find("Tram_Nostalgic");
            var model = Model("BTC_Tram");
            if (tram == null || model == null) return;
            foreach (var old in tram.transform.Cast<Transform>().Where(t => t.name == "TramModel").ToList()) Object.DestroyImmediate(old.gameObject);
            foreach (var r in tram.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
            var body = EditorUtil.Empty("TramModel", tram.transform);
            PrefabUtility.InstantiatePrefab(model, body.transform);
            foreach (float z in new[] { -2.4f, 2.4f }) Lamp(body.transform, "TramLight", new Vector3(0f, 2.4f, z), Warm, 4.5f, 2f);
            var bell = tram.GetComponent<TramBell>();
            if (bell == null) bell = tram.AddComponent<TramBell>();
            EditorUtil.SetRef(bell, "bell", Sound(body.transform, "Bell", "story_tram_bell", 0.7f, false, 1f, 45f));
            Dark(EditorUtil.Empty("TramPower", extras).transform, body.transform, "BTC_Tram", "TramLight", false);
        }

        // ================================================================ phones

        private static void Phones(Transform root)
        {
            Phone(root, 1, null, new Vector3(-69f, Street, -53f), 90f, Condition("", PowerRequirement.Any, WorldFlags.PackageDelivered), 0,
                "Alo? Sakın kapatma. Adım Kerem.",
                "On yıl önce o paketi ben taşıyordum. Titriyorsa, şehir uyanmak istiyor demektir.",
                "Peşine düşecekler. Paketi bırakma. Işıklar sönerse korkma, telefonu aç.");
            Phone(root, 2, "Pier", new Vector3(-26f, Street, 28.5f), 180f, WorldCondition.Blackout, 0,
                "Işıklar söndü, değil mi? Şehrin kalbi zayıflıyor. Ben de aşağıda, onun yanında mahsurum.",
                "Üç eski jeneratör var: Karaköy, Galata, Taksim. Fenerini yak, duvarlara yazdıklarımı oku.",
                "Üçü birden çalışırsa Taksim'deki taş ejderha seni duyar.");
            Phone(root, 3, "Taksim", new Vector3(20f, Street, -66f), 45f, WorldCondition.Blackout, CityDistricts.Count,
                "Duydun mu? Kanat sesiydi o!",
                "O ejderha şehrin bekçisi. Meydanda seni bekliyor. F ile bin, Space ile havalan.",
                "Sonra metroya in ve beni bul. Artık çok yakınsın.");
        }

        private static void Phone(Transform root, int number, string piece, Vector3 position, float yaw, WorldCondition condition, int generators, params string[] lines)
        {
            var go = StreetLifeBuilder.Prop(root, "BTC_PhoneBooth", piece, position, yaw);
            if (go == null) return;
            go.name = "PhoneBooth_" + number;
            EditorUtil.SetLayerRecursive(go, EditorUtil.Layer("Interactable"));
            var phone = go.AddComponent<PhoneBooth>();
            EditorUtil.SetInt(phone, "callNumber", number);
            EditorUtil.SetInt(phone, "generatorsNeeded", generators);
            SetCondition(phone, condition);
            EditorUtil.SetStrings(phone, "lines", lines);
            EditorUtil.SetRef(phone, "bell", Sound(go.transform, "Bell", "story_phone_ring", 0.5f, true, 1f, 60f));
            EditorUtil.SetRef(phone, "voice", Sound(go.transform, "Voice", "story_phone_line", 0.6f, false, 0.4f, 30f));
            EditorUtil.SetRef(phone, "lamp", Lamp(go.transform, "RingLamp", new Vector3(0f, 2.05f, 0.1f), new Color(1f, 0.6f, 0.25f), 7f, 5f));
            EditorUtil.SetRef(phone, "beam", Beam(go.transform, "GlowGold"));
        }

        // ================================================================ generators

        private static void Generators(Transform root, System.Func<string, Vector3, Vector3> ground)
        {
            Generator(root, CityDistrict.Karakoy, GeneratorTask.Battery, "Pier", new Vector3(-48f, Street, 33f), 90f);

            var roofs = new List<Vector3>();
            for (int i = 0; i < 4; i++) roofs.Add(Roof(ground("Galata", new Vector3(-46f + i * 12f, Street, 10f))));
            Generator(root, CityDistrict.Galata, GeneratorTask.Roof, null, roofs[3] + new Vector3(1.6f, 0f, -0.6f), 270f, true);
            Trace(root, roofs);

            var timed = Generator(root, CityDistrict.Taksim, GeneratorTask.Valve, "Taksim", new Vector3(23f, Street, -57f), 0f);

            var battery = EditorUtil.Empty("Battery", root, ground("Pier", new Vector3(-22.2f, Street, 60.6f)));
            var look = EditorUtil.Empty("Visual", battery.transform);
            Place("BTC_Battery", look.transform);
            Beam(look.transform, "GlowTurq");
            Lamp(look.transform, "BatteryLight", new Vector3(0f, 0.7f, 0.4f), Turquoise, 5f, 3f);
            Part(battery, look, null, new Vector3(0f, 0.4f, 0f), new Vector3(0.9f, 0.9f, 0.8f));

            var valve = StreetLifeBuilder.Prop(root, "BTC_Valve", "Taksim", new Vector3(56f, Street, -88f), 315f);
            if (valve != null && timed != null)
            {
                var beam = Beam(valve.transform, "GlowGold");
                EditorUtil.SetLayerRecursive(valve, EditorUtil.Layer("Interactable"));
                var part = valve.AddComponent<GeneratorPart>();
                EditorUtil.SetRef(part, "valveOf", timed);
                EditorUtil.SetRef(part, "visual", beam);
            }
        }

        private static void Part(GameObject go, GameObject visual, BackupGenerator valveOf, Vector3 centre, Vector3 size)
        {
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = centre;
            box.size = size;
            go.layer = EditorUtil.Layer("Interactable");
            var part = go.AddComponent<GeneratorPart>();
            EditorUtil.SetRef(part, "valveOf", valveOf);
            EditorUtil.SetRef(part, "visual", visual);
            visual.SetActive(false);
        }

        private static BackupGenerator Generator(Transform root, CityDistrict district, GeneratorTask task, string piece, Vector3 position, float yaw, bool onRoof = false)
        {
            GameObject go;
            if (onRoof)
            {
                go = EditorUtil.Empty("Generator", root, position);
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                Place("BTC_Generator", go.transform);
                var box = go.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, 0.75f, 0f);
                box.size = new Vector3(2.4f, 1.5f, 1.1f);
            }
            else go = StreetLifeBuilder.Prop(root, "BTC_Generator", piece, position, yaw);
            if (go == null) return null;
            go.name = "Generator_" + district;
            EditorUtil.SetLayerRecursive(go, EditorUtil.Layer("Interactable"));
            var g = go.AddComponent<BackupGenerator>();
            EditorUtil.SetEnumByName(g, "district", district.ToString());
            EditorUtil.SetEnumByName(g, "task", task.ToString());
            EditorUtil.SetRef(g, "motor", Sound(go.transform, "Motor", "story_generator_loop", 0.45f, true, 1f, 24f));
            EditorUtil.SetRef(g, "lamp", Lamp(go.transform, "StateLamp", new Vector3(0.6f, 1.8f, 0.5f), new Color(1f, 0.35f, 0.15f), 6f, 3f));
            EditorUtil.SetRef(g, "beam", Beam(go.transform, "GlowTurq"));
            return g;
        }

        private static void Trace(Transform root, List<Vector3> roofs)
        {
            var go = EditorUtil.Empty("KeremTrace", root);
            var points = new List<Transform>();
            for (int i = 0; i < roofs.Count; i++) points.Add(EditorUtil.Empty("Roof_" + i, go.transform, roofs[i] + new Vector3(i == roofs.Count - 1 ? -1.8f : 0f, 0f, 0f)).transform);
            var ghost = Ghost(go.transform, roofs[0]);
            Lamp(ghost.transform, "TraceLight", new Vector3(0f, 1.5f, 0f), Turquoise, 9f, 4f);
            var trace = go.AddComponent<KeremTrace>();
            EditorUtil.SetRef(trace, "ghost", ghost.transform);
            EditorUtil.SetRefs(trace, "points", points);
        }

        private static GameObject Ghost(Transform parent, Vector3 position)
        {
            var ghost = EditorUtil.Empty("Ghost", parent, position);
            var person = CityRefresh.Body("Male_Adult_02", ghost.transform);
            if (person == null) return ghost;
            foreach (var r in person.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterials = Enumerable.Repeat(mats["Ghost"], r.sharedMaterials.Length).ToArray();
                r.shadowCastingMode = ShadowCastingMode.Off;
            }
            return ghost;
        }

        private static Vector3 Roof(Vector3 p) =>
            Physics.Raycast(p + Vector3.up * 40f, Vector3.down, out var hit, 60f, ~0, QueryTriggerInteraction.Ignore) ? hit.point : p;

        // ================================================================ writings

        private static void Writings(Transform root)
        {
            Writing(root, new Vector3(-34f, 1.9f, 17.5f), Vector3.back, "← BATARYA\nİSKELENİN UCUNDA\n<size=60%>Kerem</size>");
            Writing(root, new Vector3(-46f, 1.9f, 17.5f), Vector3.back, "ÇATILARA BAK\nHÂLÂ KOŞUYORUM\n<size=60%>Kerem</size>");
            Writing(root, new Vector3(-10f, 1.9f, 17.5f), Vector3.back, "KARANLIK KORKUTMASIN\nŞEHİR UYUYOR\n<size=60%>Kerem</size>");
            Writing(root, new Vector3(30f, 2f, -88f), Vector3.back, "← VANA ÖBÜR KÖŞEDE\nKOŞ!\n<size=60%>Kerem</size>");
            Writing(root, new Vector3(50f, 2f, -88f), Vector3.back, "TAŞ, IŞIĞI GÖRÜNCE\nUÇAR\n<size=60%>Kerem</size>");
        }

        private static void Writing(Transform root, Vector3 from, Vector3 direction, string text)
        {
            if (!Physics.Raycast(from, direction, out var hit, 14f, ~0, QueryTriggerInteraction.Ignore)) { Debug.LogWarning("[BTC Extras] No wall for a writing near " + from); return; }
            var label = BTCAssetFactory.Label3D(root, "HiddenWriting", hit.point + hit.normal * 0.2f, 3.4f, new Color(0.35f, 1f, 0.92f), text);
            label.transform.rotation = Quaternion.LookRotation(-hit.normal);
            label.rectTransform.sizeDelta = new Vector2(7f, 3f);
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            var w = label.gameObject.AddComponent<HiddenWriting>();
            EditorUtil.SetRef(w, "text", label);
        }

        // ================================================================ dragon

        private static DragonMount Dragon(Transform root)
        {
            var at = new Vector3(25f, Street, -77f);
            const float yaw = -21f, plinth = 0.22f;
            foreach (var c in Physics.OverlapBox(at + Vector3.up * 1.6f, new Vector3(2.2f, 1.2f, 3.6f), Quaternion.Euler(0f, yaw, 0f), ~0, QueryTriggerInteraction.Ignore))
                Debug.LogWarning("[BTC Extras] The dragon stands in " + c.name);
            var stand = EditorUtil.Cylinder("DragonPlinth", root, at, 3.1f, plinth, mats["Stone"]);
            // Unity gives a cylinder a capsule collider: on a flat disc that is an invisible ball of 3 m, and the rider camera got stuck in it.
            Object.DestroyImmediate(stand.GetComponent<Collider>());
            stand.AddComponent<MeshCollider>().sharedMesh = stand.GetComponent<MeshFilter>().sharedMesh;

            var go = EditorUtil.Empty("TaksimDragon", root, at + Vector3.up * plinth);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var model = EditorUtil.Empty("Model", go.transform).transform;
            var body = Joint("Dragon_Body", model, new Vector3(0f, 1.75f, 0f));
            var neck = Joint("Dragon_Neck", body, new Vector3(0f, 0.38f, 1.8f));
            var jaw = Joint("Dragon_Jaw", neck, new Vector3(0f, 1.24f, 1.5f));
            Transform wingR = Joint("Dragon_WingR", body, new Vector3(0.5f, 0.55f, 0.95f)), wingL = Joint("Dragon_WingL", body, new Vector3(-0.5f, 0.55f, 0.95f));
            Transform tipR = Joint("Dragon_TipR", wingR, new Vector3(2.1f, 0.1f, 0.15f)), tipL = Joint("Dragon_TipL", wingL, new Vector3(-2.1f, 0.1f, 0.15f));
            var tail1 = Joint("Dragon_Tail1", body, new Vector3(0f, -0.05f, -1.88f));
            var tail2 = Joint("Dragon_Tail2", tail1, new Vector3(0f, 0f, -1.5f));
            var tail3 = Joint("Dragon_Tail3", tail2, new Vector3(0f, 0f, -1.5f));

            var rig = go.AddComponent<DragonRig>();
            foreach (var (field, joint) in new[] { ("body", body), ("neck", neck), ("jaw", jaw), ("wingRight", wingR), ("wingLeft", wingL), ("tipRight", tipR), ("tipLeft", tipL) })
                EditorUtil.SetRef(rig, field, joint);
            EditorUtil.SetRefs(rig, "tail", new[] { tail1, tail2, tail3 });
            EditorUtil.SetRef(rig, "stone", mats["Stone"]);
            EditorUtil.SetRef(rig, "flap", Sound(body, "Flap", "story_wing", 0.5f, false, 1f, 45f));

            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            var box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 1.5f, 0.2f);
            box.size = new Vector3(1.7f, 2.4f, 4.2f);
            go.layer = EditorUtil.Layer("Vehicle");
            var obstacle = go.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.center = box.center;
            obstacle.size = box.size;
            obstacle.carving = true;

            var mouth = EditorUtil.Empty("Mouth", neck, new Vector3(0f, 1.25f, 2.75f)).transform;
            var mount = go.AddComponent<DragonMount>();
            EditorUtil.SetRef(mount, "rig", rig);
            EditorUtil.SetRef(mount, "model", model);
            EditorUtil.SetRef(mount, "seat", EditorUtil.Empty("Seat", body, new Vector3(0f, 1.04f, 0.02f)).transform);
            EditorUtil.SetRef(mount, "cameraTarget", EditorUtil.Empty("CameraTarget", go.transform, new Vector3(0f, 1.3f, 1.4f)).transform);   // PART 19: about 7 m behind the rider, so that he can be seen
            EditorUtil.SetRef(mount, "mouth", mouth);
            EditorUtil.SetRef(mount, "breath", Breath(mouth));
            EditorUtil.SetRef(mount, "roar", Sound(neck, "Roar", "story_dragon_roar", 1f, false, 0.6f, 220f));
            EditorUtil.SetRef(mount, "heart", Lamp(body, "HeartLight", new Vector3(0f, -0.6f, 2.1f), Turquoise, 8f, 4f));
            EditorUtil.SetRefs(mount, "riderLights", new[]
            {
                Lamp(body, "RiderLight", new Vector3(0f, 2.75f, -1.5f), new Color(1f, 0.87f, 0.68f), 5.5f, 2.6f),
                Lamp(body, "RiderLightFront", new Vector3(0.7f, 2.9f, 1.5f), new Color(1f, 0.87f, 0.68f), 4.5f, 3.4f)
            });
            EditorUtil.SetRef(mount, "speedChannel", AssetDatabase.LoadAssetAtPath<Object>(BTCPaths.Events + "/EVT_VehicleSpeedKmh.asset"));

            var touch = EditorUtil.Empty("Touch", go.transform);
            var area = touch.AddComponent<BoxCollider>();
            area.isTrigger = true;
            area.center = new Vector3(0f, 1.5f, 0.3f);
            area.size = new Vector3(2.4f, 2.6f, 5f);
            touch.layer = EditorUtil.Layer("Interactable");
            EditorUtil.SetRef(touch.AddComponent<DragonStatue>(), "dragon", mount);
            return mount;
        }

        private static Transform Joint(string part, Transform parent, Vector3 position)
        {
            var joint = EditorUtil.Empty(part.Substring(7), parent, position).transform;
            Place(part, joint);
            return joint;
        }

        private static ParticleSystem Breath(Transform mouth)
        {
            var ps = VFXFactory.Burst("Breath", mouth, Vector3.zero, new Color(0.3f, 1f, 0.95f), new Color(1f, 0.8f, 0.35f), 1);
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 1.1f;
            main.startLifetime = 0.75f;
            main.startSpeed = 21f;
            main.startSize = 0.8f;
            main.gravityModifier = 0f;
            main.maxParticles = 300;
            var emission = ps.emission;
            emission.rateOverTime = 170f;
            emission.SetBursts(new ParticleSystem.Burst[0]);
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 9f;
            shape.radius = 0.12f;
            ps.transform.localRotation = Quaternion.identity;
            return ps;
        }

        /// <summary>PART 17: own tune while flying.</summary>
        private static void Music(Transform root, DragonMount dragon)
        {
            string path = BTCPaths.Root + "/Audio/Music/music_dragon.ogg";
            if (AssetImporter.GetAtPath(path) is AudioImporter importer)
            {
                var s = importer.defaultSampleSettings;
                s.loadType = AudioClipLoadType.Streaming;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.6f;
                importer.defaultSampleSettings = s;
                importer.SaveAndReimport();
            }
            var tune = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (tune == null) { Debug.LogError("[BTC Extras] Sound missing: music_dragon"); return; }
            var music = EditorUtil.Empty("DragonMusic", root).AddComponent<DragonMusic>();
            EditorUtil.SetRef(music, "dragon", dragon);
            EditorUtil.SetRef(music, "tune", tune);
        }

        private static void Quest(Transform root, DragonMount dragon)
        {
            var model = Model("BTC_LightRing");
            if (model == null) return;
            var go = EditorUtil.Empty("DragonQuest", root);
            // over the square, round the tower, along the water, under the bridge and over its tower, back home
            var at = new[]
            {
                new Vector3(10f, 17f, -38f), new Vector3(-48f, 30f, -20f), new Vector3(-25f, 48f, -9f), new Vector3(-20f, 14f, 85f),
                new Vector3(45f, 9f, 190f), new Vector3(90f, 7.4f, 300f), new Vector3(120f, 30f, 235f), new Vector3(90f, 86f, 230f),
                new Vector3(35f, 30f, 60f), new Vector3(40f, 21f, -60f)
            };
            var rings = new List<Transform>();
            for (int i = 0; i < at.Length; i++)
            {
                var ring = EditorUtil.Empty("Ring_" + (i + 1), go.transform, at[i]).transform;
                Vector3 d = (i + 1 < at.Length ? at[i + 1] : at[i]) - (i > 0 ? at[i - 1] : dragon.transform.position);
                d.y *= 0.35f;
                ring.rotation = Quaternion.LookRotation(i == 5 ? Vector3.right : d);   // the ring under the deck looks along the water
                PrefabUtility.InstantiatePrefab(model, ring);
                foreach (var r in ring.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
                Lamp(ring, "RingLight", Vector3.zero, Warm, 16f, 5f);
                rings.Add(ring);
            }
            var quest = go.AddComponent<DragonQuest>();
            EditorUtil.SetRef(quest, "dragon", dragon);
            EditorUtil.SetRefs(quest, "rings", rings);
            EditorUtil.SetRef(quest, "chime", Sound(go.transform, "Chime", "story_ring", 0.9f, false, 0.2f, 200f));
            EditorUtil.SetStrings(quest, "startLines", new[] { "Sıkı tutun! Bu halkalar onun eski yolu.", "Işığı yeniden taşımayı hatırlaması lazım. Hepsinin içinden geç!" });
            EditorUtil.SetStrings(quest, "endLines", new[] { "Başardın! Artık seni tanıyor.", "Gökyüzü senin. İstediğin yere uç, sonra beni bul." });
        }

        // ================================================================ finale

        private static void Finale(Transform root, DragonMount dragon)
        {
            var go = EditorUtil.Empty("Finale", root);
            var kerem = EditorUtil.Empty("Kerem", go.transform, new Vector3(-27.4f, 2.5f, -14.4f));
            kerem.transform.rotation = Quaternion.Euler(0f, 145f, 0f);
            CityRefresh.Body("Male_Adult_02", kerem.transform);
            Lamp(kerem.transform, "KeremLight", new Vector3(0f, 2.6f, 1.2f), Warm, 6f, 3f);
            var tower = EditorUtil.Empty("Circle", go.transform, new Vector3(-25f, 21f, -9f));
            var finale = go.AddComponent<StoryFinale>();
            EditorUtil.SetRef(finale, "kerem", kerem);
            EditorUtil.SetRef(finale, "dragon", dragon);
            EditorUtil.SetRef(finale, "tower", tower.transform);
            EditorUtil.SetStrings(finale, "lines", new[] { "Kapı açıldı. On yıl sonra ilk kez gökyüzünü görüyorum.", "Teslimat tamamlandı, kurye." });
        }

        /// <summary>The last scene needs some seconds more before the victory screen.</summary>
        private static void EndingTime()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { BTCPaths.Root }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var ending = prefab != null ? prefab.GetComponentInChildren<CampaignEnding>(true) : null;
                if (ending == null) continue;
                EditorUtil.SetFloat(ending, "delay", 13f);
                EditorUtility.SetDirty(prefab);
                return;
            }
            Debug.LogWarning("[BTC Extras] CampaignEnding not found: the last scene stays short.");
        }

        // ================================================================ screen text

        private static void Panel()
        {
            var canvas = GameObject.Find("--- UI --- GameplayCanvas");
            if (canvas == null) { Debug.LogError("[BTC Extras] Gameplay canvas missing: no phone subtitles."); return; }
            foreach (var old in canvas.transform.Cast<Transform>().Where(t => t.name == "StoryPanel").ToList()) Object.DestroyImmediate(old.gameObject);
            var root = UIFactory.FullScreen("StoryPanel", canvas.transform);
            root.SetSiblingIndex(0);   // menus stay on top
            var call = UIFactory.Panel("Call", root, new Color(0.02f, 0.05f, 0.08f, 0.78f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-480f, 170f), new Vector2(480f, 320f));
            call.raycastTarget = false;
            var group = call.gameObject.AddComponent<CanvasGroup>();
            group.interactable = group.blocksRaycasts = false;
            var bar = UIFactory.Panel("Bar", call.transform, UIFactory.Accent2, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(5f, 0f));
            bar.raycastTarget = false;
            var who = UIFactory.Text("Speaker", call.transform, "", 22f, UIFactory.Accent2, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            Stretch(who.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(28f, -44f), new Vector2(-20f, -12f));
            var line = UIFactory.Text("Line", call.transform, "", 29f, UIFactory.TextMain, TextAlignmentOptions.TopLeft);
            Stretch(line.rectTransform, Vector2.zero, Vector2.one, new Vector2(28f, 10f), new Vector2(-24f, -46f));
            var status = UIFactory.Text("Status", root, "", 34f, new Color(1f, 0.82f, 0.35f), TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(status.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-460f, -250f), new Vector2(460f, -200f));
            var keys = UIFactory.Panel("DragonKeys", root, new Color(0.02f, 0.05f, 0.08f, 0.6f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-520f, -288f), new Vector2(520f, -254f));
            keys.raycastTarget = false;
            var row = UIFactory.Text("Row", keys.transform, DragonMount.KeysRow, 19f, UIFactory.TextMain, TextAlignmentOptions.Center);
            Stretch(row.rectTransform, Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));
            row.textWrappingMode = TextWrappingModes.NoWrap;
            row.raycastTarget = false;
            who.raycastTarget = line.raycastTarget = status.raycastTarget = false;
            var panel = root.gameObject.AddComponent<StoryPanel>();
            EditorUtil.SetRef(panel, "call", group);
            EditorUtil.SetRef(panel, "speaker", who);
            EditorUtil.SetRef(panel, "line", line);
            EditorUtil.SetRef(panel, "status", status);
            EditorUtil.SetRef(panel, "keys", keys.gameObject);
        }

        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = offMin;
            rt.offsetMax = offMax;
        }

        // ================================================================ helpers

        private static GameObject Model(string name)
        {
            var m = AssetDatabase.LoadAssetAtPath<GameObject>($"{BTCPaths.Root}/Models/Props/{name}.fbx");
            if (m == null) Debug.LogError("[BTC Extras] Model missing: " + name);
            return m;
        }

        private static void Place(string name, Transform parent)
        {
            var m = Model(name);
            if (m != null) PrefabUtility.InstantiatePrefab(m, parent);
        }

        internal static Light Lamp(Transform parent, string name, Vector3 at, Color color, float range, float intensity)
        {
            var l = EditorUtil.Empty(name, parent, at).AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            return l;
        }

        /// <summary>A thin pillar of light over something the player should find in the dark.</summary>
        private static GameObject Beam(Transform parent, string material)
        {
            var beam = EditorUtil.Cylinder("Beam", parent, new Vector3(0f, 3f, 0f), 0.05f, 16f, mats[material], false);
            beam.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            beam.SetActive(false);
            return beam;
        }

        private static AudioSource Sound(Transform parent, string name, string clip, float volume, bool loop, float spatial, float range)
        {
            var s = EditorUtil.Empty(name, parent).AddComponent<AudioSource>();
            s.clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{BTCPaths.Root}/Audio/SFX/{clip}.wav");
            if (s.clip == null) Debug.LogError("[BTC Extras] Sound missing: " + clip);
            s.playOnAwake = false;
            s.loop = loop;
            s.volume = volume;
            s.spatialBlend = spatial;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = 3f;
            s.maxDistance = range;
            s.dopplerLevel = 0f;
            return s;
        }
    }
}
