using System.Collections.Generic;
using System.IO;
using System.Linq;
using BelowTheCity.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 6: "Hoca" - a player character made from the teacher's own photos (with his consent).
    ///
    /// The face likeness cannot be built from stock assets, so the pipeline is:
    ///   1. MetaPerson Creator (browser, first avatar free) turns a front photo into a rigged full-body avatar
    ///      -> export FBX -> put the FBX (+ its textures) in Art/Characters/Teacher/.
    ///   2. Mixamo animations (FBX for Unity, Without Skin, In Place) -> Art/Animations/Mixamo/.
    ///   3. Below The City -> Run Full Setup. The teacher replaces the Rocketbox courier automatically
    ///      (Humanoid rig, AC_Teacher controller, driving pose, lanyard). Without the files, the courier stays.
    /// Steps in Turkish: Docs/SETUP_PART6.md.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        public const string TeacherFolder = BTCPaths.Root + "/Art/Characters/Teacher";
        public const string MixamoFolder = BTCPaths.Root + "/Art/Animations/Mixamo";
        private const string TeacherAccessoriesPref = "BTC.TeacherAccessories";

        internal static bool TeacherAccessories
        {
            get => EditorPrefs.GetBool(TeacherAccessoriesPref, true);
            set => EditorPrefs.SetBool(TeacherAccessoriesPref, value);
        }

        /// <summary>Role -> keywords in the Mixamo file / clip name (first match wins, lower case).</summary>
        internal static readonly (string role, string[] keys, bool loop)[] TeacherClipRoles =
        {
            ("idle", new[] { "idle" }, true),
            ("walk", new[] { "walk" }, true),
            ("run", new[] { "run", "jog" }, true),
            ("jump", new[] { "jump", "fall" }, false),
            ("drive", new[] { "driv", "sit" }, true),
            ("phone", new[] { "text", "phone" }, true),
            ("cheer", new[] { "cheer", "victory", "celebrat" }, true),
        };

        /// <summary>Which role a Mixamo file belongs to (pure, EditMode-testable). Null when none.</summary>
        internal static string TeacherRoleFor(string fileName)
        {
            string n = Path.GetFileNameWithoutExtension(fileName ?? "").ToLowerInvariant();
            foreach (var (role, keys, _) in TeacherClipRoles)
            {
                if (role == "run" && n.Contains("jump")) continue;     // "Running Jump" is a jump
                if (keys.Any(n.Contains)) return role;
            }
            return null;
        }

        internal static string FindTeacherModelPath()
        {
            if (!AssetDatabase.IsValidFolder(TeacherFolder)) return null;
            return AssetDatabase.FindAssets("t:Model", new[] { TeacherFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p)
                .FirstOrDefault();
        }

        // ---------------------------------------------------------------- import

        private static GameObject ImportTeacher(BTCAssets a)
        {
            string path = FindTeacherModelPath();
            if (path == null) return null;
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) return null;

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = false;
            importer.importBlendShapes = true;           // MetaPerson has facial blend shapes
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            // Remaps from another computer point to materials this project does not have (pink model):
            // drop every old remap so the FBX's own materials come back, then rebuild ours below.
            foreach (var id in importer.GetExternalObjectMap().Keys.ToList())
                if (id.type == typeof(Material)) importer.RemoveRemap(id);
            importer.SaveAndReimport();

            // Own URP materials: the FBX import would lose the normal / smoothness maps and make hair opaque.
            // Build every material first: reimporting a texture in between would drop the remaps that are not saved yet.
            var remaps = new List<(string name, Material mat)>();
            foreach (var m in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().ToArray())
            {
                string sourceName = m.name;
                var fixedMat = TeacherMaterial(m);
                if (fixedMat != null) remaps.Add((sourceName, fixedMat));
            }
            if (remaps.Count > 0)
            {
                AssetDatabase.SaveAssets();
                importer = (ModelImporter)AssetImporter.GetAtPath(path);
                foreach (var (sourceName, mat) in remaps)
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), sourceName), mat);
                importer.SaveAndReimport();
            }

            var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            if (avatar == null || !avatar.isValid || !avatar.isHuman)
            {
                Debug.LogWarning($"[BTC Setup] {path}: Humanoid avatar could not be created (check the rig in the Inspector). Keeping the courier.");
                return null;
            }

            var clips = ImportMixamoClips();
            if (!clips.ContainsKey("idle") || !clips.ContainsKey("walk") || !clips.ContainsKey("run"))
            {
                Debug.LogWarning("[BTC Setup] Teacher model found, but Mixamo Idle / Walking / Running clips are missing in " +
                                 MixamoFolder + ". Keeping the courier. See Docs/SETUP_PART6.md.");
                return null;
            }
            a.TeacherController = CreateTeacherController(clips);
            Debug.Log($"[BTC Setup] Teacher character: {Path.GetFileName(path)} with clips: {string.Join(", ", clips.Keys)}");
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        /// <summary>MetaPerson material name -> first part of its texture file names (pure).</summary>
        internal static string TeacherTexturePrefix(string material)
        {
            string n = (material ?? "").ToLowerInvariant();
            if (n.Contains("eyeball")) return "AvatarEyes_";
            if (n.Contains("teeth")) return "AvatarTeeth_";
            if (n.Contains("lash") || n.Contains("cornea")) return null;
            if (n.Contains("head")) return "AvatarHead";
            if (n.Contains("body")) return "AvatarBody";
            if (n.Contains("glasses")) return "glasses_";
            return n.Contains("outfit") ? "KARI_" : null;
        }

        private static Material TeacherMaterial(Material source)
        {
            string n = source.name.ToLowerInvariant();
            if (n.Contains("lash")) return Lit("Teacher_" + source.name, new Color(0.03f, 0.02f, 0.02f), 0.2f, 0f, null);

            string prefix = TeacherTexturePrefix(source.name);
            Texture2D Map(string kind) => prefix == null ? null : AssetDatabase.FindAssets("t:Texture2D", new[] { TeacherFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => Path.GetFileName(p).StartsWith(prefix) && Path.GetFileName(p).Contains(kind))
                .OrderBy(p => p.Contains(".fbm") ? 1 : 0)
                .Select(AssetDatabase.LoadAssetAtPath<Texture2D>).FirstOrDefault();

            var color = Map("_Color");
            bool hair = n.Contains("hair") || n.Contains("brow");
            if (color == null && hair) color = (source.HasProperty("_BaseMap") ? source.GetTexture("_BaseMap") : source.mainTexture) as Texture2D;
            if (color == null) return null;

            var mat = Lit("Teacher_" + source.name, Color.white, hair ? 0.3f : 0.85f, 0f, null);
            mat.SetTexture("_BaseMap", color);
            var normal = Map("_Normal");
            if (normal != null)
            {
                string np = AssetDatabase.GetAssetPath(normal);
                if (AssetImporter.GetAtPath(np) is TextureImporter ti && ti.textureType != TextureImporterType.NormalMap)
                {
                    ti.textureType = TextureImporterType.NormalMap;
                    ti.SaveAndReimport();
                    normal = AssetDatabase.LoadAssetAtPath<Texture2D>(np);
                }
                mat.SetTexture("_BumpMap", normal);
                mat.EnableKeyword("_NORMALMAP");
            }
            var gloss = Map("_UnityMetallicSmoothness");
            if (gloss != null)
            {
                string gp = AssetDatabase.GetAssetPath(gloss);
                if (AssetImporter.GetAtPath(gp) is TextureImporter gi && gi.sRGBTexture)
                {
                    gi.sRGBTexture = false;
                    gi.SaveAndReimport();
                    gloss = AssetDatabase.LoadAssetAtPath<Texture2D>(gp);
                }
                mat.SetTexture("_MetallicGlossMap", gloss);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else mat.SetFloat("_Smoothness", 0.3f);
            if (hair)
            {
                mat.SetFloat("_AlphaClip", 1f);
                mat.SetFloat("_Cutoff", 0.4f);
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetFloat("_Cull", (float)CullMode.Off);
                mat.renderQueue = (int)RenderQueue.AlphaTest;
                mat.SetOverrideTag("RenderType", "TransparentCutout");
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Dictionary<string, AnimationClip> ImportMixamoClips()
        {
            var result = new Dictionary<string, AnimationClip>();
            if (!AssetDatabase.IsValidFolder(MixamoFolder)) return result;
            var files = AssetDatabase.FindAssets("t:Model", new[] { MixamoFolder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p);
            foreach (var path in files)
            {
                string role = TeacherRoleFor(path);
                if (role == null || result.ContainsKey(role)) continue;
                bool loop = TeacherClipRoles.First(r => r.role == role).loop;
                var mi = AssetImporter.GetAtPath(path) as ModelImporter;
                if (mi == null) continue;
                mi.animationType = ModelImporterAnimationType.Human;
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                mi.importAnimation = true;
                mi.materialImportMode = ModelImporterMaterialImportMode.None;
                mi.SaveAndReimport();
                var takes = mi.defaultClipAnimations;
                foreach (var c in takes)
                {
                    c.name = "Teacher_" + role;
                    c.loopTime = loop;
                    c.lockRootRotation = true;          // bake root motion into the pose: the controller moves the player
                    c.keepOriginalOrientation = true;
                    c.lockRootHeightY = true;
                    c.keepOriginalPositionY = true;
                    c.lockRootPositionXZ = true;
                    c.keepOriginalPositionXZ = false;
                }
                mi.clipAnimations = takes;
                mi.SaveAndReimport();
                var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
                if (clip != null) result[role] = clip;
            }
            return result;
        }

        // ---------------------------------------------------------------- animator

        private static AnimatorController CreateTeacherController(Dictionary<string, AnimationClip> clips)
        {
            string path = BTCPaths.Animations + "/AC_Teacher.controller";
            AssetDatabase.DeleteAsset(path);
            var ac = AnimatorController.CreateAnimatorControllerAtPath(path);
            foreach (var (n, t) in new[]
                     {
                         ("Speed", AnimatorControllerParameterType.Float), ("Grounded", AnimatorControllerParameterType.Bool),
                         ("Jump", AnimatorControllerParameterType.Trigger), ("Driving", AnimatorControllerParameterType.Bool),
                         ("Phone", AnimatorControllerParameterType.Bool), ("Cheer", AnimatorControllerParameterType.Trigger)
                     })
                ac.AddParameter(n, t);

            var sm = ac.layers[0].stateMachine;
            var loco = ac.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            void Child(AnimationClip c, float threshold, float timeScale)
            {
                tree.AddChild(c, threshold);
                var ch = tree.children;
                ch[ch.Length - 1].timeScale = timeScale;
                tree.children = ch;
            }
            // Mixamo in-place clips: Walking ≈ 1.5 m/s, Running ≈ 3.6 m/s natural pace
            Child(clips["idle"], 0f, 1f);
            Child(clips["walk"], 1.5f, 1f);
            Child(clips["walk"], 1.9f, 1.25f);
            Child(clips["run"], 3.6f, 1f);
            Child(clips["run"], 6.2f, 1.5f);
            sm.defaultState = loco;

            var air = sm.AddState("Airborne", new Vector3(320f, 60f, 0f));
            air.motion = clips.TryGetValue("jump", out var jump) ? jump : clips["run"];
            if (jump == null) air.speed = 0.25f;
            var toAir = sm.AddAnyStateTransition(air);
            toAir.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
            toAir.duration = 0.1f;
            toAir.canTransitionToSelf = false;
            var land = air.AddTransition(loco);
            land.hasExitTime = false;
            land.duration = 0.15f;
            land.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");

            var drive = sm.AddState("Driving", new Vector3(320f, 160f, 0f));
            drive.motion = clips.TryGetValue("drive", out var d) ? d : clips["idle"];
            var toDrive = sm.AddAnyStateTransition(drive);
            toDrive.AddCondition(AnimatorConditionMode.If, 0f, "Driving");
            toDrive.duration = 0.25f;
            toDrive.canTransitionToSelf = false;
            var leave = drive.AddTransition(loco);
            leave.AddCondition(AnimatorConditionMode.IfNot, 0f, "Driving");
            leave.duration = 0.2f;

            if (clips.TryGetValue("phone", out var phoneClip))
            {
                var phone = sm.AddState("Phone", new Vector3(320f, 260f, 0f));
                phone.motion = phoneClip;
                var toPhone = loco.AddTransition(phone);
                toPhone.AddCondition(AnimatorConditionMode.If, 0f, "Phone");
                toPhone.AddCondition(AnimatorConditionMode.Less, 0.2f, "Speed");
                toPhone.duration = 0.3f;
                var endPhone = phone.AddTransition(loco);
                endPhone.AddCondition(AnimatorConditionMode.IfNot, 0f, "Phone");
                endPhone.duration = 0.25f;
                var walkAway = phone.AddTransition(loco);
                walkAway.AddCondition(AnimatorConditionMode.Greater, 0.5f, "Speed");
                walkAway.duration = 0.2f;
            }
            if (clips.TryGetValue("cheer", out var cheerClip))
            {
                var cheer = sm.AddState("Cheer", new Vector3(320f, 360f, 0f));
                cheer.motion = cheerClip;
                var toCheer = sm.AddAnyStateTransition(cheer);
                toCheer.AddCondition(AnimatorConditionMode.If, 0f, "Cheer");
                toCheer.duration = 0.3f;
                toCheer.canTransitionToSelf = false;
                var endCheer = cheer.AddTransition(loco);
                endCheer.AddCondition(AnimatorConditionMode.Greater, 0.5f, "Speed");
                endCheer.duration = 0.25f;
            }
            EditorUtility.SetDirty(ac);
            return ac;
        }

        // ---------------------------------------------------------------- player visual

        /// <summary>Puts the teacher under "Visual". Returns false (courier is used) when the files are missing.</summary>
        private static bool InstallTeacherVisual(BTCAssets a, GameObject visual, PlayerAnimatorBridge bridge, DriverModeSwitchSettings seat)
        {
            if (a.TeacherModel == null || a.TeacherController == null) return false;

            for (int i = visual.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(visual.transform.GetChild(i).gameObject);
            var oldAnimator = visual.GetComponent<Animator>();
            if (oldAnimator != null) Object.DestroyImmediate(oldAnimator);

            var model = (GameObject)PrefabUtility.InstantiatePrefab(a.TeacherModel);
            model.name = "Teacher";
            model.transform.SetParent(visual.transform, false);
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);

            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.runtimeAnimatorController = a.TeacherController;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            // Face +Z (toes in front of the foot) and stand about 1.78 m tall if the file came in with odd units.
            var foot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            var toes = animator.GetBoneTransform(HumanBodyBones.LeftToes);
            if (foot != null && toes != null && (toes.position - foot.position).z < 0f)
                model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var head = animator.GetBoneTransform(HumanBodyBones.Head);
            if (head != null)
            {
                float height = head.position.y - model.transform.position.y + 0.12f;
                float k = TeacherScaleFix(height);
                if (!Mathf.Approximately(k, 1f)) model.transform.localScale *= k;
            }

            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.name.Contains("Cornea")) { r.enabled = false; continue; }   // clear shell over the eye: opaque it would hide the iris
                r.updateWhenOffscreen = false;
                r.shadowCastingMode = ShadowCastingMode.On;
            }

            // Match the teacher's reference sheet: open black denim jacket, curly hair volume (white tee, black jeans and
            // white sneakers come from the recoloured outfit texture).
            TeacherLook.Apply(model);

            // Red lanyard with the badge and a wristwatch; no second pair of glasses when the avatar wears its own.
            bool ownGlasses = model.GetComponentsInChildren<Renderer>(true).Any(r => r.name.ToLowerInvariant().Contains("glasses"));
            if (TeacherAccessories)
            {
                var chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
                if (chest == null) chest = animator.GetBoneTransform(HumanBodyBones.Chest);
                var neck = animator.GetBoneTransform(HumanBodyBones.Neck);
                if (chest != null && neck != null && head != null) AddAccessories(a, model.transform, chest, neck, head, !ownGlasses);
                AddWatch(model.transform, animator);
            }

            var seated = model.AddComponent<BelowTheCity.Character.SeatedPose>();   // sits behind the wheel without a driving clip
            EditorUtil.SetRef(seated, "animator", animator);
            EditorUtil.SetRef(seated, "seat", visual.transform.parent);

            EditorUtil.SetRef(bridge, "animator", animator);
            seat.Apply();
            return true;
        }

        internal static Material LitMaterial(string name, Color color, float smoothness, float metallic) => Lit(name, color, smoothness, metallic, null);

        /// <summary>Black wristwatch with a steel face on the left wrist.</summary>
        private static void AddWatch(Transform model, Animator animator)
        {
            var hand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            var fore = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            if (hand == null || fore == null) return;
            Vector3 dir = (hand.position - fore.position).normalized;
            Vector3 at = hand.position - dir * 0.045f;
            var strap = LitMaterial("Teacher_WatchStrap", new Color(0.05f, 0.05f, 0.05f), 0.3f, 0f);
            var face = LitMaterial("Teacher_WatchFace", new Color(0.55f, 0.56f, 0.58f), 0.85f, 0.9f);
            var rot = Quaternion.LookRotation(dir, model.up);
            var band = EditorUtil.Box("Watch_Strap", model, Vector3.zero, new Vector3(0.062f, 0.062f, 0.022f), strap, false);
            band.transform.SetPositionAndRotation(at, rot);
            band.transform.SetParent(fore, true);
            var dial = EditorUtil.Cylinder("Watch_Face", model, Vector3.zero, 0.019f, 0.008f, face, false);
            dial.transform.SetPositionAndRotation(at + model.up * 0.032f, rot * Quaternion.Euler(90f, 0f, 0f));
            dial.transform.SetParent(fore, true);
            foreach (var r in new[] { band.GetComponent<Renderer>(), dial.GetComponentInChildren<Renderer>() })
                if (r != null) r.shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <summary>Scale that brings a character to ~1.78 m when its measured height is clearly wrong (cm/inch exports).</summary>
        internal static float TeacherScaleFix(float measuredHeight)
        {
            if (measuredHeight <= 0.01f) return 1f;
            if (measuredHeight > 1.3f && measuredHeight < 2.3f) return 1f;   // plausible human: keep the real height
            return 1.78f / measuredHeight;
        }
    }
}
