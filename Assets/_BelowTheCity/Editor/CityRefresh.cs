using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.World;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 14: contemporary facades, realistic cars, real trees, balconies and entrances, people at the stalls,
    /// the cistern riddle and the ghost tram. Called by StreetLifeBuilder; everything new hangs under its root object.
    /// </summary>
    internal static class CityRefresh
    {
        private const string Textures = BTCPaths.Root + "/Art/Textures/";
        private const string Generated = BTCPaths.Root + "/Models/Props/Combined";

        // ================================================================ shared materials (facades, cars)

        public static void Materials()
        {
            Facade("Apt_Cream", "FacadeModern", new Color(1f, 0.96f, 0.89f), 1.7f);
            Facade("Apt_Gray", "FacadeModern", new Color(0.62f, 0.65f, 0.69f), 1.7f);
            Facade("Apt_Sand", "FacadeModern", new Color(0.93f, 0.82f, 0.70f), 1.7f);
            Facade("Apt_Mint", "FacadeModern", new Color(0.80f, 0.87f, 0.84f), 1.7f);
            Facade("Facade_Teal", "FacadeModern", new Color(0.42f, 0.46f, 0.50f), 1.7f);   // anthracite apartments
            Facade("Glass_Tower", "FacadeCurtain", Color.white, 1.5f);

            // Cars: no toy neon under the body, red calipers, softer lamps
            foreach (var glow in new[] { "Car_Underglow", "Car_Underglow_Pink", "Car_Underglow_Gold" }) Tint(glow, new Color(0.01f, 0.01f, 0.012f), Color.black);
            Tint("Car_Brake", new Color(0.45f, 0.02f, 0.02f), Color.black);
            Tint("Car_LED_Head", new Color(0.9f, 0.95f, 1f), new Color(2.6f, 2.8f, 3.1f));
            Tint("Car_LED_Tail", new Color(0.45f, 0f, 0.01f), new Color(2.6f, 0.05f, 0.08f));
            Tint("Car_Interior", new Color(0.09f, 0.075f, 0.065f), Color.black);
            AssetDatabase.SaveAssets();
        }

        private static Material Generic(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{BTCPaths.Materials}/M_{name}.mat");

        private static void Tint(string name, Color colour, Color emission)
        {
            var m = Generic(name);
            if (m == null) return;
            m.SetColor("_BaseColor", colour);
            m.SetColor("_EmissionColor", emission);
            EditorUtility.SetDirty(m);
        }

        private static void Facade(string material, string texture, Color tint, float emission)
        {
            var m = Generic(material);
            var albedo = Texture(texture + "_A", true, false);
            if (m == null || albedo == null) { Debug.LogWarning($"[BTC Extras] Facade {material}: material or texture missing."); return; }
            var tile = new Vector2(1f / BTCAssetFactory.FacadeTileU, 1f / BTCAssetFactory.FacadeTileV);
            m.SetTexture("_BaseMap", albedo);
            m.SetTextureScale("_BaseMap", tile);
            m.SetTextureOffset("_BaseMap", Vector2.zero);
            m.SetColor("_BaseColor", tint);
            m.SetTexture("_BumpMap", Texture(texture + "_N", false, true));
            m.SetFloat("_BumpScale", 1f);
            m.EnableKeyword("_NORMALMAP");
            m.SetTexture("_MetallicGlossMap", Texture(texture + "_M", false, false));   // glass mirrors the sky, walls stay matt
            m.SetFloat("_SmoothnessTextureChannel", 0f);
            m.SetFloat("_Smoothness", 1f);
            m.EnableKeyword("_METALLICSPECGLOSSMAP");
            m.SetTexture("_EmissionMap", Texture(texture + "_E", true, false));
            m.SetColor("_EmissionColor", Color.white * emission);
            m.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(m);
        }

        private static Texture2D Texture(string name, bool colour, bool normal)
        {
            string path = $"{Textures}T_{name}.png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) return null;
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            ti.sRGBTexture = colour;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.mipmapEnabled = true;
            ti.anisoLevel = 8;
            ti.maxTextureSize = 2048;
            ti.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // ================================================================ Istanbul: nature and architecture

        private static readonly float[] RoadEdgesX = { -66f, -54f, 4f, 16f, 64f, 76f }, RoadEdgesZ = { 14f, -34f, -46f };

        public static void Istanbul(Transform root, System.Func<string, string, Vector3, float, GameObject> place)
        {
            var rng = new System.Random(77);
            Palms(root, rng);

            foreach (var (piece, p) in new[]
                     {
                         ("Taksim", new Vector3(22f, 0.15f, -70f)), ("Taksim", new Vector3(22f, 0.15f, -82f)), ("Taksim", new Vector3(58f, 0.15f, -74f)),
                         ("Taksim", new Vector3(58f, 0.15f, -86f)), ("Taksim", new Vector3(34f, 0.15f, -54f)),
                         ("Galata", new Vector3(-39f, 2.5f, -14f)), ("Galata", new Vector3(-11f, 2.5f, -20f)), ("Galata", new Vector3(-11f, 2.5f, 1f)),
                         ("Pier", new Vector3(-48f, 0.15f, 32f)), ("Pier", new Vector3(16f, 0.15f, 32f)), ("Pier", new Vector3(28f, 0.15f, 32f))
                     })
                place("BTC_StreetTree", piece, p, rng.Next(4) * 90f);
            place("BTC_BusStop", "Pier", new Vector3(-56f, 0.15f, 28.2f), 180f);
            place("BTC_BusStop", "Pier", new Vector3(24f, 0.15f, 28.2f), 180f);
            place("BTC_BusStop", "Taksim", new Vector3(37f, 0.15f, -47.8f), 0f);

            Architecture(root, rng);
            ShopWindows(rng);
        }

        /// <summary>The plain glowing shop fronts become real shops: bakery, books, clothes, flowers, cafe ... (T_ShopWindows, 4 x 2 cells).</summary>
        private static void ShopWindows(System.Random rng)
        {
            var interiors = Texture("ShopWindows_E", true, false);
            if (interiors == null) { Debug.LogWarning("[BTC Extras] Shop window texture missing."); return; }
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID).Where(r => r.name == "Shop_Glass"))
            {
                int cells = Mathf.Max(1, Mathf.RoundToInt(r.transform.localScale.x / 3.2f)), first = rng.Next(4), row = rng.Next(2);
                string path = $"{BTCPaths.Root}/Models/Props/Materials/BTCP_Shop_{cells}_{first}_{row}.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null)
                {
                    m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    AssetDatabase.CreateAsset(m, path);
                }
                m.SetTexture("_BaseMap", interiors);
                m.SetTextureScale("_BaseMap", new Vector2(cells * 0.25f, 0.5f));
                m.SetTextureOffset("_BaseMap", new Vector2(first * 0.25f, row * 0.5f));
                m.SetColor("_BaseColor", new Color(0.25f, 0.25f, 0.25f));
                m.SetTexture("_EmissionMap", interiors);
                m.SetColor("_EmissionColor", Color.white * 0.95f);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;   // "None" switches the glow off
                m.SetFloat("_Smoothness", 0.85f);
                EditorUtility.SetDirty(m);
                r.sharedMaterial = m;
                r.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");   // UV 0..1 per face, so the cells fit the window
            }
        }

        /// <summary>The box palms keep their (invisible) trunk collider and get a modelled palm instead.</summary>
        internal static void Palms(Transform root, System.Random rng, string meshName = "Palms")
        {
            var model = Model("BTC_Palm");
            if (model == null) return;
            var group = new Batch();
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID).Where(t => t.name == "Palm_Placeholder"))
            {
                float height = 6f;
                foreach (var r in t.GetComponentsInChildren<Renderer>(true))
                {
                    r.enabled = false;
                    if (r.name == "Trunk") height = r.transform.localScale.y * 2f;
                }
                float s = height / 6.4f;
                group.Add(model, Matrix4x4.TRS(t.position, Quaternion.Euler(0f, rng.Next(360), 0f), new Vector3(s, s, s)), Mathf.FloorToInt(t.position.x / 60f));
            }
            group.Build(root, meshName, true, "Leaf");
        }

        /// <summary>3D glass balconies on the balcony bays of the facade texture, and lit lobby entrances at street level.</summary>
        private static void Architecture(Transform root, System.Random rng)
        {
            var balcony = Model("BTC_Balcony");
            var entrance = Model("BTC_Entrance");
            var balconies = new Batch();
            var entrances = new Batch();
            var awnings = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.InstanceID)
                .Where(r => r.name == "Awning" || r.name == "Backing" || r.name == "Cumba").Select(r => r.bounds).ToList();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.InstanceID).Where(r => r.name == "Building" && r.sharedMaterial != null))
            {
                bool modern = r.sharedMaterial.name.StartsWith("M_Apt_") || r.sharedMaterial.name == "M_Facade_Teal";
                bool tower = r.sharedMaterial.name == "M_Glass_Tower";
                if (!modern && !tower) continue;
                var b = r.bounds;
                foreach (var n in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left })
                {
                    float edge = Vector3.Dot(b.center, n) + Mathf.Abs(Vector3.Dot(b.extents, n));   // signed distance along n
                    if (!FacesRoad(edge * (n.x + n.z), n)) continue;
                    var rot = Quaternion.LookRotation(n);
                    Vector3 toRight = rot * Vector3.left;                                            // as seen from the street
                    float width = Mathf.Abs(Vector3.Dot(b.size, toRight));
                    Vector3 leftFoot = b.center + n * Mathf.Abs(Vector3.Dot(b.extents, n)) - toRight * (width * 0.5f);
                    leftFoot.y = b.min.y;
                    int block = Mathf.FloorToInt(b.center.x / 45f) * 100 + Mathf.FloorToInt(b.center.z / 60f);

                    if (modern && balcony != null)
                        for (int floor = 1; floor < Mathf.Min(9, Mathf.FloorToInt((b.size.y - 0.6f) / 3.2f)); floor++)
                            for (int bay = 0; bay * 3.2f + 3.35f < width; bay++)
                            {
                                if ((bay % 8 * 5 + (3 - floor % 4) * 3) % 8 >= 3) continue;           // same rule as gen_modern_facades.py
                                Vector3 p = leftFoot + toRight * (bay * 3.2f + 1.94f) + Vector3.up * (floor * 3.2f + 0.02f);
                                var space = new Bounds(p + n * 0.7f + Vector3.up * 0.6f, Vector3.one * 1.9f);
                                if (awnings.Any(a => a.Intersects(space))) continue;
                                balconies.Add(balcony, Matrix4x4.TRS(p, rot, new Vector3(0.86f, 1f, 0.95f)), block);
                            }

                    if (entrance == null || width < 8f) continue;
                    foreach (float at in new[] { 0.5f, 0.28f, 0.72f })
                    {
                        Vector3 p = leftFoot + toRight * (width * at) + n * 0.06f;
                        var space = new Bounds(p + n * 0.9f + Vector3.up * 1.5f, rot * new Vector3(3.8f, 3.1f, 1.7f));
                        space.size = new Vector3(Mathf.Abs(space.size.x), space.size.y, Mathf.Abs(space.size.z));
                        if (awnings.Any(a => a.Intersects(space))) continue;
                        entrances.Add(entrance, Matrix4x4.TRS(p, rot, Vector3.one), block);
                        foreach (float side in new[] { -1.85f, 1.85f })
                        {
                            var planter = EditorUtil.Empty("PlanterCollider", root, p + rot * new Vector3(side, 0.5f, 0.55f)).AddComponent<BoxCollider>();
                            planter.size = new Vector3(0.5f, 1f, 0.5f);
                        }
                        break;
                    }
                }
            }
            balconies.Build(root, "Balconies", false);   // hundreds of them: no shadow maps (four cascades each)
            entrances.Build(root, "Entrances", false);
            Debug.Log($"[BTC Extras] {balconies.Count} balconies, {entrances.Count} entrances.");
        }

        private static bool FacesRoad(float edge, Vector3 n)
        {
            float sign = n.x + n.z;
            foreach (float e in n.x != 0f ? RoadEdgesX : RoadEdgesZ)
                if (Mathf.Abs(edge - e) < 4.5f && Mathf.Sign(e - edge) == sign) return true;
            return false;
        }

        // ================================================================ people

        public static void People(Transform root, System.Func<string, Vector3, Vector3> ground)
        {
            const float street = 0.15f;
            Vendor(root, ground, "Pier", new Vector3(-38f, street, 29.9f), 180f, "Male_Adult_06", "Simitçi Hasan", 2,
                "Taze simit! Dedem hep söylerdi: 'Denizin ardından güneş doğar.' Tekerlemenin devamını Galata'daki Nermin bilir.",
                "Al bakalım, susamı bol olanından.", "Simit", 20);
            Vendor(root, ground, "Pier", new Vector3(-31.2f, street, 40.2f), 0f, "Male_Adult_10", "Balıkçı Rıza", 1,
                "Metronun altındaki eski sarnıçta dört taş var. Ninem 'Önce deniz konuşur' derdi. Simitçi Hasan'a da sor.",
                "Rastgele! Bugün istavrit var, buyur.", "Balık ekmek", 30);
            Vendor(root, ground, "Galata", new Vector3(-35.6f, 2.5f, -6.4f), 60f, "Female_Adult_05", "Çaycı Nermin", 3,
                "Otur, çayın geliyor. 'Güneşi kule karşılar.' Son dizeyi Taksim'deki manav Selma'dan duy.",
                "İnce belli, tavşan kanı.", "Çay", 15);
            Vendor(root, ground, "Taksim", new Vector3(35.9f, street, -90.6f), 0f, "Female_Adult_01", "Manav Selma", 4,
                "'Kulenin gölgesinde ağaç uyur.' Dört sembol, dört taş. Sarnıçta bu sırayla dokun, bak ne oluyor.",
                "Portakallar Finike'den, bir tane al.", "Portakal", 20);
            Vendor(root, ground, "Taksim", new Vector3(44f, street, -63.5f), 0f, "Male_Adult_02", "Simitçi Cemal", 0,
                "Elektrik kesilince rayların üstünden boş bir tramvay geçiyor. Durduğu yere bak derim, ben bakamadım.",
                "Çıtır çıtır, buyur.", "Simit", 20);

            Visitor(root, ground, "Pier", new Vector3(-10.2f, street, 40.2f), 0f, "Business_Male_02");
            Visitor(root, ground, "Pier", new Vector3(2.8f, street, 40.2f), 0f, "Male_Adult_02");
            Seated(root, ground, "Pier", new Vector3(-3f, street, 31.5f), 20f, "Male_Adult_10", "Business_Female_01");
            Seated(root, ground, "Pier", new Vector3(1.2f, street, 33f), 75f, "Female_Adult_09", null);
            Seated(root, ground, "Galata", new Vector3(-34f, 2.5f, -5f), 0f, "Male_Adult_06", "Female_Adult_01");
            Seated(root, ground, "Galata", new Vector3(-17f, 2.5f, -15f), 140f, "Business_Male_02", null);
        }

        /// <summary>Only the animated body of an existing civilian prefab (no brain, no NavMeshAgent).</summary>
        internal static GameObject Body(string model, Transform parent, RuntimeAnimatorController pose = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{BTCPaths.Prefabs}/People/NPC_Civilian_{model}.prefab");
            var source = prefab != null ? prefab.GetComponentInChildren<Animator>(true) : null;
            if (source == null) { Debug.LogWarning($"[BTC Extras] Person missing: {model}"); return null; }
            var body = Object.Instantiate(source.gameObject, parent);
            body.name = model;
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = source.transform.localRotation;
            var animator = body.GetComponent<Animator>();
            animator.cullingMode = AnimatorCullingMode.CullCompletely;
            if (pose != null) animator.runtimeAnimatorController = pose;
            var lod = body.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(0.022f, body.GetComponentsInChildren<Renderer>()) });   // about 70 m: further away not drawn or animated
            lod.RecalculateBounds();
            return body;
        }

        private static GameObject Standing(Transform root, System.Func<string, Vector3, Vector3> ground, string piece, Vector3 position, float yaw, string model)
        {
            var go = EditorUtil.Empty(model, root, ground(piece, position));
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Body(model, go.transform);
            var c = go.AddComponent<CapsuleCollider>();
            c.center = new Vector3(0f, 0.9f, 0f);
            c.height = 1.8f;
            c.radius = 0.28f;
            return go;
        }

        private static void Visitor(Transform root, System.Func<string, Vector3, Vector3> ground, string piece, Vector3 p, float yaw, string model) =>
            Standing(root, ground, piece, p, yaw, model).name = "Fisherman";

        private static void Vendor(Transform root, System.Func<string, Vector3, Vector3> ground, string piece, Vector3 position, float yaw, string model,
            string name, int clue, string first, string later, string treat, int heal)
        {
            var go = Standing(root, ground, piece, position, yaw, model);
            go.name = "Vendor_" + name;
            EditorUtil.SetLayerRecursive(go, EditorUtil.Layer("Interactable"));
            var v = go.AddComponent<StreetVendor>();
            EditorUtil.SetString(v, "vendorName", name);
            EditorUtil.SetInt(v, "clueNumber", clue);
            EditorUtil.SetString(v, "firstLine", first);
            EditorUtil.SetString(v, "laterLine", later);
            EditorUtil.SetString(v, "treat", treat);
            EditorUtil.SetInt(v, "heal", heal);
        }

        /// <summary>One or two guests on the stools of a tea table (stool positions of BTC_TeaTable).</summary>
        private static void Seated(Transform root, System.Func<string, Vector3, Vector3> ground, string piece, Vector3 table, float tableYaw, string first, string second)
        {
            var stools = new[] { new Vector3(0.62f, 0f, 0.12f), new Vector3(-0.6f, 0f, 0.2f) };
            var people = new[] { first, second };
            for (int i = 0; i < 2; i++)
            {
                if (people[i] == null) continue;
                bool female = people[i].Contains("Female");
                var pose = SeatedPose(female ? "f" : "m");
                if (pose == null) continue;
                Vector3 offset = Quaternion.Euler(0f, tableYaw, 0f) * stools[i];
                var go = EditorUtil.Empty("Guest_" + people[i], root, ground(piece, table) + offset);
                go.transform.rotation = Quaternion.LookRotation(-new Vector3(offset.x, 0f, offset.z));
                Body(people[i], go.transform, pose);
            }
        }

        private static RuntimeAnimatorController SeatedPose(string gender)
        {
            string path = $"{BTCPaths.Animations}/AC_Seated_{gender.ToUpperInvariant()}.controller";
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (existing != null) return existing;
            string clipPath = $"{BTCPaths.Root}/Art/Animations/Rocketbox/RB_{gender}_sit_chair_idle_neutral_01.fbx";
            var clip = AssetDatabase.LoadAllAssetsAtPath(clipPath).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
            if (clip == null) { Debug.LogWarning("[BTC Extras] Sitting animation missing: " + clipPath); return null; }
            return AnimatorController.CreateAnimatorControllerAtPathWithClip(path, clip);
        }

        // ================================================================ mystery: ghost tram, cistern riddle

        /// <summary>During the blackout an empty glowing tram runs on the rails; a golden crate waits at its last stop.</summary>
        public static void GhostTram(Transform root, Material ghost)
        {
            var tram = GameObject.Find("Tram_Nostalgic");
            var from = GameObject.Find("WP_Taksim");
            var to = GameObject.Find("WP_Karakoy");
            if (tram == null || from == null || to == null) { Debug.LogWarning("[BTC Extras] No hand-made tram line: ghost tram left out."); return; }

            var parent = new GameObject("GhostTram").transform;
            parent.SetParent(root, false);
            var show = EditorUtil.Empty("Show", parent);
            var ghostTram = EditorUtil.Empty("Tram", show.transform, from.transform.position + Vector3.up * 0.02f).transform;
            foreach (var part in tram.GetComponentsInChildren<MeshFilter>())
            {
                var source = part.GetComponent<MeshRenderer>();
                if (source == null || !source.enabled) continue;   // the old box tram is hidden
                var copy = EditorUtil.Empty(part.name, ghostTram, tram.transform.InverseTransformPoint(part.transform.position));
                copy.transform.localRotation = Quaternion.Inverse(tram.transform.rotation) * part.transform.rotation;
                copy.transform.localScale = part.transform.lossyScale * 1.01f;
                copy.AddComponent<MeshFilter>().sharedMesh = part.sharedMesh;
                var r = copy.AddComponent<MeshRenderer>();
                r.sharedMaterials = Enumerable.Repeat(ghost, source.sharedMaterials.Length).ToArray();
                r.shadowCastingMode = ShadowCastingMode.Off;
            }
            var light = EditorUtil.Empty("Glow", ghostTram, new Vector3(0f, 2.5f, 0f)).AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.3f, 0.95f, 0.9f);
            light.range = 13f;
            light.intensity = 5f;
            ghostTram.gameObject.AddComponent<Rigidbody>().isKinematic = true;
            var mover = ghostTram.gameObject.AddComponent<WaypointLoopMover>();
            EditorUtil.SetRefs(mover, "waypoints", new[] { from.transform, to.transform });
            EditorUtil.SetFloat(mover, "speed", 4f);
            EditorUtil.SetBool(mover, "pingPong", true);
            EditorUtil.SetFloat(mover, "waitAtWaypoint", 6f);
            Crate(show.transform, to.transform.position + new Vector3(-7.4f, 0.12f, 1.5f), 90f);
            show.SetActive(false);

            var power = EditorUtil.Empty("BlackoutSwitch", parent).AddComponent<WorldConditionActivator>();
            var so = new SerializedObject(power);
            so.FindProperty("condition.requiredFlag").stringValue = WorldFlags.PackageDelivered;
            so.FindProperty("condition.surfacePower").enumValueIndex = (int)PowerRequirement.PowerOff;
            so.FindProperty("activeWhenTrue").boolValue = true;
            var objects = so.FindProperty("objects");
            objects.arraySize = 1;
            objects.GetArrayElementAtIndex(0).objectReferenceValue = show;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject Crate(Transform parent, Vector3 position, float yaw)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BTCPaths.Prefabs + "/People/Loot_GoldenCrate.prefab");
            if (prefab == null) { Debug.LogWarning("[BTC Extras] Golden crate prefab missing."); return null; }
            var crate = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            crate.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            return crate;
        }

        public static void Riddle(Transform root)
        {
            const float floor = -4f;
            var puzzle = EditorUtil.Empty("CisternRiddle", root).AddComponent<SymbolPuzzle>();
            var stones = new List<SymbolStone>();
            foreach (var (symbol, position, yaw) in new[]
                     {
                         (CisternSymbol.Tower, new Vector3(1.7f, floor, 159f), 90f), (CisternSymbol.Tree, new Vector3(7.5f, floor, 159f), 270f),
                         (CisternSymbol.Sun, new Vector3(1.7f, floor, 169.5f), 90f), (CisternSymbol.Wave, new Vector3(7.5f, floor, 169.5f), 270f)
                     })
            {
                var model = Model("BTC_Symbol_" + symbol);
                if (model == null) return;
                var go = EditorUtil.Empty("SymbolStone_" + symbol, puzzle.transform, position);
                go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                PrefabUtility.InstantiatePrefab(model, go.transform);
                var box = go.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, 1f, 0f);
                box.size = new Vector3(1f, 2f, 0.7f);
                EditorUtil.SetLayerRecursive(go, EditorUtil.Layer("Interactable"));
                var light = EditorUtil.Empty("Glow", go.transform, new Vector3(0f, 1.5f, 0.7f)).AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(0.25f, 0.95f, 0.9f);
                light.range = 4.5f;
                light.intensity = 0.6f;
                var stone = go.AddComponent<SymbolStone>();
                EditorUtil.SetInt(stone, "symbol", (int)symbol);
                EditorUtil.SetRef(stone, "puzzle", puzzle);
                EditorUtil.SetRef(stone, "glow", light);
                stones.Add(stone);
            }
            EditorUtil.SetRefs(puzzle, "stones", stones);
            var treasure = Crate(puzzle.transform, new Vector3(7.6f, floor, 175.2f), 270f);
            if (treasure != null) { EditorUtil.SetRef(puzzle, "treasure", treasure); treasure.SetActive(false); }
        }

        // ================================================================ helpers

        private static GameObject Model(string name)
        {
            var m = AssetDatabase.LoadAssetAtPath<GameObject>($"{BTCPaths.Root}/Models/Props/{name}.fbx");
            if (m == null) Debug.LogError("[BTC Extras] Model missing: " + name);
            return m;
        }

        /// <summary>Merges many copies of a model into one mesh per area (one draw call per material instead of hundreds).</summary>
        private sealed class Batch
        {
            private readonly SortedDictionary<int, Dictionary<Material, List<CombineInstance>>> areas = new SortedDictionary<int, Dictionary<Material, List<CombineInstance>>>();
            public int Count { get; private set; }

            public void Add(GameObject model, Matrix4x4 place, int area)
            {
                Count++;
                if (!areas.TryGetValue(area, out var byMaterial)) areas[area] = byMaterial = new Dictionary<Material, List<CombineInstance>>();
                foreach (var f in model.GetComponentsInChildren<MeshFilter>())
                {
                    var mats = f.GetComponent<MeshRenderer>().sharedMaterials;
                    for (int i = 0; i < f.sharedMesh.subMeshCount; i++)
                    {
                        if (!byMaterial.TryGetValue(mats[i], out var list)) byMaterial[mats[i]] = list = new List<CombineInstance>();
                        list.Add(new CombineInstance { mesh = f.sharedMesh, subMeshIndex = i, transform = place * f.transform.localToWorldMatrix });
                    }
                }
            }

            /// <summary>lightShadow: materials with this word cast no shadow; they go into a renderer of their own.</summary>
            public void Build(Transform root, string name, bool shadows, string lightShadow = null)
            {
                if (lightShadow != null)
                {
                    var light = new Batch();
                    foreach (var area in areas)
                        foreach (var m in area.Value.Keys.Where(m => m.name.Contains(lightShadow)).ToList())
                        {
                            if (!light.areas.TryGetValue(area.Key, out var byMaterial)) light.areas[area.Key] = byMaterial = new Dictionary<Material, List<CombineInstance>>();
                            byMaterial[m] = area.Value[m];
                            area.Value.Remove(m);
                        }
                    light.Build(root, name + "_" + lightShadow, false);
                }
                BuildParts(root, name, shadows);
            }

            private void BuildParts(Transform root, string name, bool shadows)
            {
                EditorUtil.EnsureFolder(Generated);
                foreach (var area in areas)
                {
                    var parts = new List<CombineInstance>();
                    foreach (var m in area.Value)
                    {
                        var part = new Mesh { indexFormat = IndexFormat.UInt32 };
                        part.CombineMeshes(m.Value.ToArray(), true, true);
                        parts.Add(new CombineInstance { mesh = part, transform = Matrix4x4.identity });
                    }
                    var mesh = new Mesh { name = $"{name}_{area.Key}", indexFormat = IndexFormat.UInt32 };
                    mesh.CombineMeshes(parts.ToArray(), false, false);
                    foreach (var p in parts) Object.DestroyImmediate(p.mesh);
                    string path = $"{Generated}/{mesh.name}.asset";
                    var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                    if (existing != null) { EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
                    else AssetDatabase.CreateAsset(mesh, path);

                    var go = EditorUtil.Empty(mesh.name, root);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var r = go.AddComponent<MeshRenderer>();
                    r.sharedMaterials = area.Value.Keys.ToArray();
                    r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                }
            }
        }
    }
}
