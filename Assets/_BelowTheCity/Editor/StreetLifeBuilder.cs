using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 13: street life props (own Blender models) and the "Kayıp Kurye" side story.
    /// Adds ONE root object to the finished scenes and never touches anything else, so it can be
    /// re-run, or undone by deleting that root. Full Setup calls it after the scenes are rebuilt.
    /// </summary>
    internal static class StreetLifeBuilder
    {
        private const string RootName = "--- EXTRAS (PART 13) ---";
        private const string PropFolder = BTCPaths.Root + "/Models/Props";
        private const string MaterialFolder = PropFolder + "/Materials";

        /// <summary>name, linear base colour, roughness, metallic, emission strength (same values as in Blender)</summary>
        private static readonly (string name, Color linear, float rough, float metal, float glow)[] Palette =
        {
            ("Red", new Color(.55f, .03f, .025f), .35f, 0f, 0f), ("Cream", new Color(.85f, .76f, .58f), .6f, 0f, 0f),
            ("Wood", new Color(.24f, .11f, .045f), .65f, 0f, 0f), ("WoodDark", new Color(.09f, .045f, .025f), .7f, 0f, 0f),
            ("Metal", new Color(.35f, .36f, .38f), .3f, .8f, 0f), ("Brass", new Color(.75f, .47f, .14f), .3f, .8f, 0f),
            ("Black", new Color(.02f, .022f, .028f), .5f, 0f, 0f), ("Simit", new Color(.46f, .17f, .035f), .7f, 0f, 0f),
            ("Glass", new Color(.55f, .75f, .8f, .18f), .08f, 0f, 0f), ("Tea", new Color(.42f, .06f, .01f), .15f, 0f, 0f),
            ("White", new Color(.85f, .85f, .83f), .6f, 0f, 0f), ("Grey", new Color(.33f, .35f, .38f), .7f, 0f, 0f),
            ("Ginger", new Color(.62f, .25f, .06f), .85f, 0f, 0f), ("Orange", new Color(.9f, .28f, .02f), .55f, 0f, 0f),
            ("Lemon", new Color(.9f, .68f, .05f), .55f, 0f, 0f), ("Green", new Color(.1f, .3f, .06f), .7f, 0f, 0f),
            ("Blue", new Color(.03f, .16f, .32f), .4f, 0f, 0f), ("Fish", new Color(.45f, .55f, .62f), .25f, .5f, 0f),
            ("Stone", new Color(.23f, .21f, .2f), .9f, 0f, 0f), ("Leather", new Color(.2f, .085f, .035f), .6f, 0f, 0f),
            ("CatEye", new Color(.75f, .55f, .05f), .2f, 0f, 0f),
            ("GlowTurq", new Color(.02f, .8f, .75f), .4f, 0f, 3f), ("GlowGold", new Color(1f, .5f, .12f), .4f, 0f, 3f),
            // PART 14
            ("Bark", new Color(.16f, .10f, .06f), .9f, 0f, 0f), ("PalmBark", new Color(.23f, .16f, .10f), .95f, 0f, 0f),
            ("Leaf", new Color(.07f, .17f, .035f), .6f, 0f, 0f), ("LeafLight", new Color(.13f, .26f, .05f), .6f, 0f, 0f),
            ("PalmLeaf", new Color(.06f, .15f, .04f), .5f, 0f, 0f), ("Concrete", new Color(.42f, .41f, .39f), .8f, 0f, 0f),
            ("Soil", new Color(.05f, .03f, .02f), 1f, 0f, 0f), ("GlowWhite", new Color(.9f, .92f, 1f), .4f, 0f, 1.8f),
            ("Ghost", new Color(.10f, .75f, .70f, .22f), .2f, 0f, .8f),
            // PART 16
            ("DragonA", new Color(.013f, .155f, .165f), .38f, .35f, 0f), ("DragonB", new Color(.016f, .19f, .195f), .34f, .35f, 0f),
            ("DragonC", new Color(.010f, .115f, .135f), .42f, .35f, 0f), ("DragonBelly", new Color(.55f, .33f, .09f), .4f, .35f, 0f),
            ("DragonWing", new Color(.03f, .26f, .27f), .55f, 0f, .12f), ("Horn", new Color(.45f, .36f, .24f), .5f, 0f, 0f),
            // PART 17
            ("RaceRed", new Color(.52f, .012f, .018f), .16f, .1f, 0f), ("RaceYellow", new Color(.95f, .52f, .01f), .18f, 0f, 0f),
            ("Carbon", new Color(.018f, .019f, .022f), .32f, .3f, 0f), ("Tyre", new Color(.012f, .012f, .013f), .75f, 0f, 0f),
            ("Knit", new Color(.6f, .012f, .02f), .95f, 0f, 0f), ("KnitYellow", new Color(.95f, .55f, .015f), .95f, 0f, 0f),
            ("GlowRed", new Color(1f, .02f, .02f), .4f, 0f, 4f)
        };

        [MenuItem("Below The City/Extras/Add Lost Courier + Street Life", priority = 60)]
        private static void AddMenu()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("[BTC Extras] Stop Play mode first."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            AddToAllScenes();
            EditorSceneManager.OpenScene(BTCPaths.IstanbulScene);
        }

        /// <summary>Builds next to the last good build instead of over it.</summary>
        [MenuItem("Below The City/Extras/Build Windows (new folder)", priority = 62)]
        private static void BuildBeside() => BuildTools.Build(BuildTarget.StandaloneWindows64, "Builds/Windows_Yeni/BelowTheCity.exe", interactive: true);

        public static void AddToAllScenes()
        {
            var mats = Materials();
            ImportModels(mats);
            CityRefresh.Materials();   // PART 14: modern facades, car materials
            AdventureBuilder.PlayerPrefab(mats["Red"], mats["Black"]);   // PART 15: explorer moves
            RaceCarBuilder.Install();   // PART 17: race car instead of the delivery van
            Decorate(BTCPaths.MainMenuScene, root => { CityRefresh.Palms(root, new System.Random(5), "MenuPalms"); StoryBuilder.Menu(root, mats); });   // PART 16
            Decorate(BTCPaths.IstanbulScene, root => Istanbul(root, mats));
            Decorate(BTCPaths.MetroScene, root => Metro(root, mats));
            Decorate(BTCPaths.DistrictZeroScene, root => DistrictZero(root, mats));
            AssetDatabase.SaveAssets();
            Debug.Log("[BTC Extras] Lost Courier + street life added to 4 scenes.");
        }

        private static void Decorate(string scenePath, System.Action<Transform> fill)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            foreach (var old in scene.GetRootGameObjects().Where(g => g.name == RootName)) Object.DestroyImmediate(old);
            Physics.SyncTransforms();
            fill(new GameObject(RootName).transform);
            foreach (var card in Object.FindObjectsByType<BelowTheCity.UI.HintFader>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                EditorUtil.SetString(card, "onFootText", GameplayUIBuilder.OnFootKeys);   // PART 15: new keys on the card
                ((RectTransform)card.transform).offsetMax = new Vector2(424f, 610f);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        // ================================================================ scenes

        private static void Istanbul(Transform root, Dictionary<string, Material> mats)
        {
            const float street = 0.15f, plaza = 2.5f;

            // Karaköy waterfront
            Prop(root, "BTC_SimitCart", "Pier", new Vector3(-38f, street, 28.5f), 180f, light: true);
            Prop(root, "BTC_TeaTable", "Pier", new Vector3(-3f, street, 31.5f), 20f);
            Prop(root, "BTC_TeaTable", "Pier", new Vector3(1.2f, street, 33f), 75f);
            foreach (float x in new[] { -38f, -32f, -11f, 2f }) Prop(root, "BTC_FishingSet", "Pier", new Vector3(x, street, 40.6f), 0f);
            foreach (var p in new[] { new Vector3(-36.6f, street, 39.8f), new Vector3(-9.6f, street, 39.9f), new Vector3(3.4f, street, 40.2f) })
                Prop(root, "BTC_Seagull", "Pier", p, p.x * 37f);
            Prop(root, "BTC_Cat_Ginger", "Pier", new Vector3(-36.6f, street, 27.6f), 200f);
            Prop(root, "BTC_Cat_Grey", "Pier", new Vector3(-30.6f, street, 39.6f), 160f);
            Prop(root, "BTC_Cat_Ginger", "Pier", new Vector3(-0.8f, street, 30.4f), 220f);

            // Galata plaza
            Prop(root, "BTC_TeaTable", "Galata", new Vector3(-34f, plaza, -5f), 0f);
            Prop(root, "BTC_TeaTable", "Galata", new Vector3(-17f, plaza, -15f), 140f);
            Prop(root, "BTC_Cat_Grey", "Galata", new Vector3(-32.4f, plaza, -3.8f), 210f);
            StringLights(root, mats, plaza);

            // Taksim
            Prop(root, "BTC_SimitCart", "Taksim", new Vector3(44f, street, -62f), 0f, light: true);
            Prop(root, "BTC_FruitStall", "Taksim", new Vector3(34f, street, -91.3f), 0f, light: true);
            Prop(root, "BTC_Cat_Ginger", "Taksim", new Vector3(45.6f, street, -60.8f), 20f);

            CityRefresh.Istanbul(root, (model, piece, p, yaw) => Prop(root, model, piece, p, yaw));   // PART 14
            CityRefresh.People(root, OnSetPiece);
            StoryBuilder.Tram(root, mats);   // PART 16: before the ghost copies it
            CityRefresh.GhostTram(root, mats["Ghost"]);
            AdventureBuilder.Case(root, OnSetPiece, mats["Ghost"]);   // PART 15

            Log(root, mats, 1, "Pier", new Vector3(12f, street, 39.4f), 180f,
                "Adım Kerem. On yıl önce bu iskeleden adressiz bir paket aldım. Titriyordu. Tıpkı seninki gibi.");
            Log(root, mats, 2, "Galata", new Vector3(-39.5f, plaza, 4.8f), 180f,
                "Sinyal kulenin altından geliyor sandım. Yanıldım: Titreyen şehrin kendisi.");
            Log(root, mats, 3, "Taksim", new Vector3(18.5f, street, -90.5f), 45f,
                "Haritada olmayan bir peron var. Çalışanlar ona 'Sıfır' diyor, sonra hemen susuyorlar.");
            StoryBuilder.Istanbul(root, mats, OnSetPiece);   // PART 16
        }

        private static void Metro(Transform root, Dictionary<string, Material> mats)
        {
            Log(root, mats, 4, null, new Vector3(8.6f, 0f, 17.8f), 225f,
                "Aşağıda koşma. Buradaki makineler seni görmeden önce duyuyor.");
            Log(root, mats, 5, null, new Vector3(9.2f, 0f, 93f), 270f,
                "Paketi gönderen kimse yok. Paket, şehrin yardım çağrısıymış.");
            CityRefresh.Riddle(root);   // PART 14
            StoryBuilder.Metro(root, mats);   // PART 16
        }

        private static void DistrictZero(Transform root, Dictionary<string, Material> mats)
        {
            Log(root, mats, 6, null, new Vector3(58.5f, 0f, 34f), 315f,
                "Çekirdeği tek başıma uyandıramadım. Altı kaydımı bul, varış salonundaki taş seni tanıyacak.");

            var seal = Prop(root, "BTC_CisternSeal", null, new Vector3(-10.6f, 0f, 0f), 90f);
            if (seal == null) return;
            EditorUtil.SetLayerRecursive(seal, EditorUtil.Layer("Interactable"));
            var stone = seal.AddComponent<LostCourier>();
            EditorUtil.SetRef(stone, "glow", Glow(seal.transform, new Vector3(0f, 1.8f, 0.9f), new Color(0.25f, 0.95f, 0.9f), 7f, 1f));
            EditorUtil.SetString(stone, "finalMessage",
                "Buradaysan şehir ikinci kez bir kurye seçmiş. Ben yolu açtım, sen ışığı götür. Kerem");
        }

        // ================================================================ building blocks

        /// <summary>Hand-made map position -> scene position (the real map moves its set pieces).</summary>
        private static Vector3 OnSetPiece(string setPiece, Vector3 position)
        {
            var frame = GameObject.Find($"SetPiece_{setPiece}/OldMapFrame");
            return frame != null ? frame.transform.TransformPoint(position) : position;
        }

        /// <summary>
        /// Places a prop. Positions use the hand-made map; on the real map they follow the set piece ("OldMapFrame").
        /// Moves aside if something already stands there, and is left out if there is no free spot.
        /// </summary>
        internal static GameObject Prop(Transform root, string model, string setPiece, Vector3 position, float yaw, bool light = false)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{model}.fbx");
            if (asset == null) { Debug.LogError($"[BTC Extras] Model missing: {model}"); return null; }

            var go = new GameObject(model);
            var body = (GameObject)PrefabUtility.InstantiatePrefab(asset, go.transform);
            var renderers = body.GetComponentsInChildren<Renderer>();
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            bool small = model.Contains("Cat") || model.Contains("Seagull");
            if (model == "BTC_FishingSet") b = new Bounds(new Vector3(0f, 0.25f, 0f), new Vector3(1.1f, 0.5f, 0.5f));   // not the thin rod
            if (model == "BTC_StreetTree") b = new Bounds(new Vector3(0f, 0.3f, 0f), new Vector3(1.7f, 0.6f, 2.26f));    // planter + benches

            var frameObject = string.IsNullOrEmpty(setPiece) ? null : GameObject.Find($"SetPiece_{setPiece}/OldMapFrame");
            var frame = frameObject != null ? frameObject.transform : null;
            var rotation = (frame != null ? frame.rotation : Quaternion.identity) * Quaternion.Euler(0f, yaw, 0f);
            if (frame != null) position = frame.TransformPoint(position);

            if (!FindFreeSpot(ref position, rotation, b))
            {
                Debug.LogWarning($"[BTC Extras] No free spot for {model} near {position}: left out.");
                Object.DestroyImmediate(go);
                return null;
            }
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(position, rotation);

            if (!small)
            {
                var box = go.AddComponent<BoxCollider>();
                box.center = b.center;
                box.size = b.size;
                var obstacle = go.AddComponent<NavMeshObstacle>();   // NPCs walk around it, no NavMesh re-bake needed
                obstacle.shape = NavMeshObstacleShape.Box;
                obstacle.center = b.center;
                obstacle.size = b.size;
                obstacle.carving = true;
            }
            var lod = go.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(small ? 0.012f : 0.02f, renderers) });   // far away: not drawn
            lod.RecalculateBounds();
            foreach (var r in renderers) GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.BatchingStatic);
            if (light) Glow(go.transform, new Vector3(0f, 1.75f, 0.6f), new Color(1f, 0.72f, 0.4f), 6f, 2.5f);
            Physics.SyncTransforms();
            return go;
        }

        private static bool FindFreeSpot(ref Vector3 position, Quaternion rotation, Bounds b)
        {
            Vector3 half = b.extents * 0.95f;
            half.y = Mathf.Max(0.1f, half.y - 0.1f);
            for (int i = 0; i < 25; i++)
            {
                float angle = i * 2.4f, radius = i == 0 ? 0f : 0.35f + i * 0.09f;
                Vector3 p = position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
                if (!Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var hit, 2.5f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(hit.point.y - position.y) > 0.25f) continue;
                p.y = hit.point.y;
                Vector3 center = p + rotation * b.center + Vector3.up * 0.12f;
                if (Physics.CheckBox(center, half, rotation, ~0, QueryTriggerInteraction.Ignore)) continue;
                position = p;
                return true;
            }
            return false;
        }

        private static void Log(Transform root, Dictionary<string, Material> mats, int number, string setPiece, Vector3 position, float yaw, string message)
        {
            var go = Prop(root, "BTC_LostCourierRecorder", setPiece, position, yaw);
            if (go == null) { Debug.LogError($"[BTC Extras] Recording {number} could not be placed: the side story cannot be finished!"); return; }
            go.name = "LostCourierLog_" + number;

            var beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beam.name = "ScanBeam";
            Object.DestroyImmediate(beam.GetComponent<Collider>());
            beam.transform.SetParent(go.transform, false);
            beam.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            beam.transform.localScale = new Vector3(0.08f, 1.5f, 0.08f);
            beam.GetComponent<Renderer>().sharedMaterial = mats["GlowTurq"];
            EditorUtil.SetLayerRecursive(go, EditorUtil.Layer("Interactable"));

            var scan = go.AddComponent<ScanTarget>();
            EditorUtil.SetString(scan, "targetId", "lost_courier_" + number);
            EditorUtil.SetRef(scan, "revealVisual", beam);
            var log = go.AddComponent<LostCourierLog>();
            EditorUtil.SetInt(log, "logNumber", number);
            EditorUtil.SetString(log, "message", message);
            EditorUtil.SetRef(log, "scanTarget", scan);
            EditorUtil.SetRef(log, "glow", Glow(go.transform, new Vector3(0f, 0.7f, 0.5f), new Color(0.25f, 0.95f, 0.9f), 3.5f, 1.5f));
        }

        private static Light Glow(Transform parent, Vector3 localPosition, Color color, float range, float intensity)
        {
            var l = EditorUtil.Empty("Glow", parent, localPosition).AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            return l;
        }

        /// <summary>Bulb strings from the Galata tower to four posts. One mesh; they go dark in the blackout.</summary>
        private static void StringLights(Transform root, Dictionary<string, Material> mats, float plazaHeight)
        {
            var frameObject = GameObject.Find("SetPiece_Galata/OldMapFrame");
            var group = new GameObject("GalataStringLights").transform;
            group.SetParent(root, false);
            if (frameObject != null) group.SetPositionAndRotation(frameObject.transform.position, frameObject.transform.rotation);

            var tower = new Vector3(-25f, plazaHeight + 9f, -9f);
            var bulb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var cube = bulb.GetComponent<MeshFilter>().sharedMesh;
            var bulbs = new List<CombineInstance>();
            var wires = new List<CombineInstance>();
            foreach (var foot in new[] { new Vector3(-43f, 0f, -23f), new Vector3(-7f, 0f, -23f), new Vector3(-43f, 0f, 5f), new Vector3(-7f, 0f, 5f) })
            {
                EditorUtil.Cylinder("LightPost", group, new Vector3(foot.x, plazaHeight, foot.z), 0.07f, 4.2f, mats["Black"]);
                Vector3 to = new Vector3(foot.x, plazaHeight + 4.1f, foot.z);
                Vector3 from = tower + Vector3.ProjectOnPlane(to - tower, Vector3.up).normalized * 4.4f;
                const int n = 22;
                Vector3 previous = from;
                for (int i = 1; i <= n; i++)
                {
                    float t = i / (float)n;
                    Vector3 p = Vector3.Lerp(from, to, t) + Vector3.down * (4f * 1.3f * t * (1f - t));
                    Vector3 d = p - previous;
                    wires.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS((p + previous) * 0.5f, Quaternion.LookRotation(d), new Vector3(0.02f, 0.02f, d.magnitude)) });
                    if (i < n) bulbs.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(p + Vector3.down * 0.12f, Quaternion.Euler(45f, 45f, 0f), Vector3.one * 0.13f) });
                    previous = p;
                }
            }
            Object.DestroyImmediate(bulb);
            Combined("Wires", group, wires, mats["Black"]);
            var lit = Combined("Bulbs", group, bulbs, mats["GlowGold"]);

            var power = EditorUtil.Empty("BlackoutSwitch", group).AddComponent<WorldConditionActivator>();
            var so = new SerializedObject(power);
            so.FindProperty("condition.requiredFlag").stringValue = WorldFlags.PackageDelivered;
            so.FindProperty("condition.surfacePower").enumValueIndex = (int)PowerRequirement.PowerOff;
            so.FindProperty("activeWhenTrue").boolValue = false;
            var objects = so.FindProperty("objects");
            objects.arraySize = 1;
            objects.GetArrayElementAtIndex(0).objectReferenceValue = lit;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject Combined(string name, Transform parent, List<CombineInstance> parts, Material material)
        {
            string path = $"{PropFolder}/GalataStringLights_{name}.asset";
            var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.CombineMeshes(parts.ToArray(), true, true);
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) { EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
            else AssetDatabase.CreateAsset(mesh, path);
            var go = EditorUtil.Empty(name, parent);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go;
        }

        // ================================================================ assets

        private static Dictionary<string, Material> Materials()
        {
            EditorUtil.EnsureFolder(MaterialFolder);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var result = new Dictionary<string, Material>();
            foreach (var p in Palette)
            {
                string path = $"{MaterialFolder}/BTCP_{p.name}.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
                Color c = p.linear.gamma;   // Blender colours are linear
                c.a = p.linear.a;
                m.SetColor("_BaseColor", c);
                m.SetFloat("_Smoothness", 1f - p.rough);
                m.SetFloat("_Metallic", p.metal);
                m.enableInstancing = true;
                if (p.glow > 0f)
                {
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
                    m.SetColor("_EmissionColor", p.linear.gamma * p.glow);
                }
                if (p.name.Contains("Leaf") || p.name == "DragonWing") m.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);   // seen from both sides
                if (p.linear.a < 1f)
                {
                    m.SetFloat("_Surface", 1f);
                    m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    m.SetFloat("_ZWrite", 0f);
                    m.SetOverrideTag("RenderType", "Transparent");
                    m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                }
                EditorUtility.SetDirty(m);
                result[p.name] = m;
            }
            AssetDatabase.SaveAssets();
            return result;
        }

        private static void ImportModels(Dictionary<string, Material> mats)
        {
            foreach (var file in Directory.GetFiles(PropFolder, "*.fbx"))
            {
                string path = file.Replace('\\', '/');
                if (!(AssetImporter.GetAtPath(path) is ModelImporter importer)) continue;
                importer.importAnimation = false;
                importer.isReadable = true;   // CityRefresh merges copies of these meshes
                importer.importCameras = false;
                importer.importLights = false;
                importer.animationType = ModelImporterAnimationType.None;
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                foreach (var m in mats)
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "BTCP_" + m.Key), m.Value);
                importer.SaveAndReimport();
            }
        }
    }
}
