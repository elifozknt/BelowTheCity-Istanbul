using System.Collections.Generic;
using System.Linq;
using BelowTheCity.Character;
using BelowTheCity.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 5: the realistic courier (Microsoft Rocketbox Male_Adult_04, MIT) as player and driver.
    /// Import settings (Generic rig, root node Bip01), URP materials remapped onto the FBX, an Animator
    /// Controller built from the Rocketbox clips, and the concept-art accessories (red lanyard + badge, sunglasses).
    /// If the model files are missing the old placeholder capsule stays, so the setup never breaks.
    /// </summary>
    internal static partial class BTCAssetFactory
    {
        private const string CourierFolder = BTCPaths.Root + "/Art/Characters/Courier";
        private const string CourierModel = CourierFolder + "/Courier_Rocketbox_M04.fbx";
        private const string RocketboxAnimFolder = BTCPaths.Root + "/Art/Animations/Rocketbox";
        private const string RootBone = "Bip01";

        // clip file (without RB_ prefix) -> loop
        private static readonly (string file, bool loop)[] CourierClips =
        {
            ("m_idle_neutral_01", true), ("m_idle_look_around_01", true), ("m_walk_neutral_01", true), ("m_walk_fast_01", true),
            ("m_run_slow_01", true), ("m_run_fast_01", true), ("m_sit_chair_idle_neutral_01", true),
            ("m_cell_phone_textmessage", true), ("m_cheer_01", true), ("m_crouch_in", false),
            // PART 8: female set for the women civilians / guards
            ("f_idle_neutral_01", true), ("f_walk_neutral_01", true), ("f_walk_fast_01", true), ("f_run_slow_01", true),
            ("f_run_fast_01", true), ("f_sit_chair_idle_neutral_01", true), ("f_cell_phone_textmessage", true), ("f_cheer_01", true),
        };

        // ---------------------------------------------------------------- import

        private static GameObject ImportCourier(BTCAssets a)
        {
            carGlass = null;
            var importer = AssetImporter.GetAtPath(CourierModel) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[BTC Setup] Courier model not found at {CourierModel} - keeping the placeholder player.");
                return null;
            }

            var body = CourierMaterial("Courier_Body", "Courier_Body_Albedo.jpg", "Courier_Body_Normal.png", 0.32f, false);
            var head = CourierMaterial("Courier_Head", "Courier_Head_Albedo.jpg", "Courier_Head_Normal.png", 0.42f, false);
            var hair = CourierMaterial("Courier_Hair", "Courier_Hair_Opacity.png", null, 0.25f, true);

            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.motionNodeName = RootBone;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "m006_body"), body);
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "m006_head"), head);
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "m006_opacity"), hair);
            importer.SaveAndReimport();

            foreach (var (file, loop) in CourierClips) ConfigureClipImport($"{RocketboxAnimFolder}/RB_{file}.fbx", loop);

            a.CourierController = CreateCourierController();
            return AssetDatabase.LoadAssetAtPath<GameObject>(CourierModel);
        }

        private static Material CourierMaterial(string name, string albedo, string normal, float smoothness, bool cutout)
        {
            var m = Lit(name, Color.white, smoothness, 0f, null);
            var tex = LoadCharacterTexture(albedo, false);
            if (tex != null) m.SetTexture("_BaseMap", tex);
            if (normal != null)
            {
                var n = LoadCharacterTexture(normal, true);
                if (n != null) { m.SetTexture("_BumpMap", n); m.SetFloat("_BumpScale", 1f); m.EnableKeyword("_NORMALMAP"); }
            }
            if (cutout)
            {
                m.SetFloat("_AlphaClip", 1f);
                m.SetFloat("_Cutoff", 0.35f);
                m.EnableKeyword("_ALPHATEST_ON");
                m.SetFloat("_Cull", (float)CullMode.Off);   // hair cards are single planes
                m.renderQueue = (int)RenderQueue.AlphaTest;
                m.SetOverrideTag("RenderType", "TransparentCutout");
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Texture2D LoadCharacterTexture(string file, bool normalMap)
        {
            string path = $"{CourierFolder}/Textures/{file}";
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return null;
            var want = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (ti.textureType != want || ti.maxTextureSize != 2048)
            {
                ti.textureType = want;
                ti.maxTextureSize = 2048;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void ConfigureClipImport(string path, bool loop)
        {
            var mi = AssetImporter.GetAtPath(path) as ModelImporter;
            if (mi == null) { Debug.LogWarning("[BTC Setup] Missing animation " + path); return; }
            mi.animationType = ModelImporterAnimationType.Generic;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.motionNodeName = RootBone;
            mi.importAnimation = true;
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
            mi.importBlendShapes = false;
            mi.SaveAndReimport();   // creates the default take list

            var clips = mi.defaultClipAnimations;
            string clipName = System.IO.Path.GetFileNameWithoutExtension(path).Replace("RB_", "");
            foreach (var c in clips)
            {
                c.name = clipName;
                c.loopTime = loop;
                c.loopPose = false;
                // forward travel stays in Bip01 and is discarded (applyRootMotion off + RootBonePin);
                // rotation and height are baked into the pose so the body never turns or sinks
                c.lockRootRotation = true;
                c.keepOriginalOrientation = true;
                c.lockRootHeightY = true;
                c.keepOriginalPositionY = true;
                c.lockRootPositionXZ = false;
            }
            mi.clipAnimations = clips;
            mi.SaveAndReimport();
        }

        private static AnimationClip Clip(string file) =>
            AssetDatabase.LoadAllAssetsAtPath($"{RocketboxAnimFolder}/RB_{file}.fbx")
                .OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));

        // ---------------------------------------------------------------- animator

        private static AnimatorController CreateCourierController() => CreateRocketboxController(BTCPaths.Animations + "/AC_Courier.controller", "m");

        /// <summary>PART 8: same graph for male ("m_") and female ("f_") Rocketbox clips.</summary>
        internal static AnimatorController CreateRocketboxController(string path, string g)
        {
            AssetDatabase.DeleteAsset(path);   // generated: rebuilt every setup run
            var ac = AnimatorController.CreateAnimatorControllerAtPath(path);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ac.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            ac.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Driving", AnimatorControllerParameterType.Bool);
            ac.AddParameter("Phone", AnimatorControllerParameterType.Bool);
            ac.AddParameter("Cheer", AnimatorControllerParameterType.Trigger);

            var sm = ac.layers[0].stateMachine;
            var loco = ac.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            // thresholds = the clips' natural travel speed (m/s, measured from the root bone),
            // so the feet match the CharacterController speed with almost no sliding
            void Child(string clip, float threshold, float timeScale)
            {
                var c = Clip(clip);
                if (c == null) return;
                tree.AddChild(c, threshold);
                var children = tree.children;
                children[children.Length - 1].timeScale = timeScale;
                tree.children = children;
            }
            Child(g + "_idle_neutral_01", 0f, 1f);
            Child(g + "_walk_neutral_01", 1.0f, 1f);
            Child(g + "_walk_fast_01", 1.5f, 1f);
            Child(g + "_walk_fast_01", 1.9f, 1.9f / 1.5f);    // player walk speed: a brisk WALK, never a jog
            Child(g + "_run_slow_01", 3.2f, 3.2f / 2.41f);
            Child(g + "_run_fast_01", 6.2f, 6.2f / 5.84f);    // player run speed (Shift)
            sm.defaultState = loco;

            var air = sm.AddState("Airborne", new Vector3(320f, 60f, 0f));
            air.motion = Clip(g + "_run_fast_01");
            air.speed = 0.25f;
            var toAir = sm.AddAnyStateTransition(air);
            toAir.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
            toAir.duration = 0.1f;
            toAir.canTransitionToSelf = false;
            var land = air.AddTransition(loco);
            land.hasExitTime = false;
            land.duration = 0.15f;
            land.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");

            var drive = sm.AddState("Driving", new Vector3(320f, 160f, 0f));
            drive.motion = Clip(g + "_sit_chair_idle_neutral_01");
            var toDrive = sm.AddAnyStateTransition(drive);
            toDrive.AddCondition(AnimatorConditionMode.If, 0f, "Driving");
            toDrive.duration = 0.25f;
            toDrive.canTransitionToSelf = false;
            var leave = drive.AddTransition(loco);
            leave.AddCondition(AnimatorConditionMode.IfNot, 0f, "Driving");
            leave.duration = 0.2f;

            var phone = sm.AddState("Phone", new Vector3(320f, 260f, 0f));
            phone.motion = Clip(g + "_cell_phone_textmessage");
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

            var cheer = sm.AddState("Cheer", new Vector3(320f, 360f, 0f));
            cheer.motion = Clip(g + "_cheer_01");
            var toCheer = sm.AddAnyStateTransition(cheer);
            toCheer.AddCondition(AnimatorConditionMode.If, 0f, "Cheer");
            toCheer.duration = 0.3f;
            toCheer.canTransitionToSelf = false;
            var endCheer = cheer.AddTransition(loco);
            endCheer.AddCondition(AnimatorConditionMode.Greater, 0.5f, "Speed");
            endCheer.duration = 0.25f;

            EditorUtility.SetDirty(ac);
            return ac;
        }

        // ---------------------------------------------------------------- player visual

        /// <summary>Replaces the capsule under "Visual" with the courier. Returns false when the model is missing.</summary>
        private static bool InstallCourierVisual(BTCAssets a, GameObject visual, PlayerAnimatorBridge bridge, DriverModeSwitchSettings seat)
        {
            if (a.CourierModel == null || a.CourierController == null) return false;

            // remove placeholder parts and the placeholder Animator
            for (int i = visual.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(visual.transform.GetChild(i).gameObject);
            var oldAnimator = visual.GetComponent<Animator>();
            if (oldAnimator != null) Object.DestroyImmediate(oldAnimator);

            var model = (GameObject)PrefabUtility.InstantiatePrefab(a.CourierModel);
            model.name = "Courier";
            model.transform.SetParent(visual.transform, false);
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);

            // face +Z: compare toe and heel in the bind pose
            var foot = FindDeep(model.transform, "Bip01 L Foot");
            var toe = FindDeep(model.transform, "Bip01 L Toe0");
            if (foot != null && toe != null && (toe.position - foot.position).z < 0f)
                model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.runtimeAnimatorController = a.CourierController;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            var root = FindDeep(model.transform, RootBone);
            if (root != null)
            {
                var pin = model.AddComponent<RootBonePin>();
                EditorUtil.SetRef(pin, "rootBone", root);
                EditorUtil.SetRef(pin, "space", model.transform);
            }

            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                r.updateWhenOffscreen = false;
                r.shadowCastingMode = ShadowCastingMode.On;
                if (r.sharedMesh != null && r.sharedMesh.vertexCount < 10) r.enabled = false;   // stray helper line from 3ds Max
            }

            AddCourierAccessories(a, model.transform);
            EditorUtil.SetRef(bridge, "animator", animator);
            seat.Apply();
            return true;
        }

        /// <summary>Settings for DriverModeSwitcher once a seated character exists.</summary>
        private readonly struct DriverModeSwitchSettings
        {
            private readonly Object switcher; private readonly PlayerAnimatorBridge bridge;
            public DriverModeSwitchSettings(Object switcher, PlayerAnimatorBridge bridge) { this.switcher = switcher; this.bridge = bridge; }
            public void Apply()
            {
                EditorUtil.SetRef(switcher, "animatorBridge", bridge);
                var so = new SerializedObject(switcher);
                so.FindProperty("showDriverInVehicle").boolValue = true;
                so.FindProperty("seatedVisualOffset").vector3Value = new Vector3(0f, -0.55f, -0.05f);
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        /// <summary>Red lanyard + ID badge and sunglasses pushed up on the hair, attached to bones in the bind pose.</summary>
        private static void AddCourierAccessories(BTCAssets a, Transform model)
        {
            var spine2 = FindDeep(model, "Bip01 Spine2");
            var neck = FindDeep(model, "Bip01 Neck");
            var head = FindDeep(model, "Bip01 Head");
            if (spine2 == null || neck == null || head == null) return;
            AddAccessories(a, model, spine2, neck, head);
        }

        /// <summary>PART 6: shared by the courier (Rocketbox bones) and the teacher (Humanoid bones).</summary>
        private static void AddAccessories(BTCAssets a, Transform model, Transform spine2, Transform neck, Transform head, bool sunglasses = true)
        {

            Vector3 fwd = model.forward, right = model.right, up = model.up;
            var red = Lit("Courier_Lanyard", new Color(0.62f, 0.06f, 0.07f), 0.25f, 0f, null);
            var card = Lit("Courier_Badge", new Color(0.93f, 0.93f, 0.92f), 0.55f, 0f, null);
            var lens = Lit("Courier_Sunglasses", new Color(0.03f, 0.03f, 0.035f), 0.92f, 0.2f, null);
            var frame = Lit("Courier_Frame", new Color(0.12f, 0.07f, 0.04f), 0.6f, 0.1f, null);

            GameObject Part(string name, Transform bone, Vector3 worldPos, Vector3 size, Material m, Quaternion rot)
            {
                var go = EditorUtil.Box(name, model, Vector3.zero, size, m, false);
                go.transform.position = worldPos;
                go.transform.rotation = rot;
                go.transform.SetParent(bone, true);
                go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                return go;
            }

            // lanyard: two straps from the sides of the neck down to the badge on the chest
            Vector3 n = neck.position, s = spine2.position;
            Vector3 badge = new Vector3(n.x, s.y + (n.y - s.y) * 0.05f, n.z) + fwd * 0.155f + right * 0.03f;
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 top = n + right * (0.065f * side) + fwd * 0.07f + up * 0.02f;
                Vector3 bottom = badge + up * 0.06f + right * (0.012f * side);
                Vector3 mid = (top + bottom) * 0.5f;
                var dir = bottom - top;
                Part("Lanyard_" + (side < 0 ? "L" : "R"), spine2, mid, new Vector3(0.018f, dir.magnitude, 0.004f), red,
                    Quaternion.LookRotation(fwd, -dir.normalized));
            }
            Part("Badge", spine2, badge, new Vector3(0.065f, 0.09f, 0.006f), card, Quaternion.LookRotation(fwd, up));
            Part("Badge_Stripe", spine2, badge + up * 0.032f + fwd * 0.004f, new Vector3(0.066f, 0.022f, 0.002f), red, Quaternion.LookRotation(fwd, up));

            if (!sunglasses) return;
            // sunglasses resting on the hair above the forehead
            Vector3 h = head.position;
            Vector3 c = h + up * 0.15f + fwd * 0.115f;   // measured: forehead/hairline surface ~0.11 m in front of the head bone at +0.15 m
            var tilt = Quaternion.LookRotation(fwd, up) * Quaternion.Euler(-35f, 0f, 0f);
            Part("Sunglasses_L", head, c - right * 0.034f, new Vector3(0.055f, 0.038f, 0.006f), lens, tilt);
            Part("Sunglasses_R", head, c + right * 0.034f, new Vector3(0.055f, 0.038f, 0.006f), lens, tilt);
            Part("Sunglasses_Bridge", head, c + up * 0.012f, new Vector3(0.13f, 0.007f, 0.007f), frame, tilt);
        }

        private static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t)
            {
                var r = FindDeep(c, name);
                if (r != null) return r;
            }
            return null;
        }

        // ---------------------------------------------------------------- vehicles

        /// <summary>See-through cabin glass, an opaque roof, a seat and a steering wheel so the driver is visible.</summary>
        private static void AddVisibleCabin(BTCAssets a, Transform shell, bool van, Material body)
        {
            var glass = CarGlass();
            foreach (var r in shell.GetComponentsInChildren<Renderer>(true))
                if (r.name == "Cabin") r.sharedMaterial = glass;
            var cabin = shell.Find("Cabin");
            if (cabin != null)
            {
                var top = cabin.localPosition + Vector3.up * (cabin.localScale.y * 0.5f + 0.03f);
                EditorUtil.Box("Roof", shell, top, new Vector3(cabin.localScale.x + 0.02f, 0.06f, cabin.localScale.z + 0.02f), body, false);
            }
            float z = van ? 1.3f : 0.2f;
            EditorUtil.Box("DriverSeat", shell, new Vector3(-0.4f, 0.82f, z - 0.05f), new Vector3(0.5f, 0.14f, 0.5f), a.M("Metal_Dark"), false);
            EditorUtil.Box("DriverSeatBack", shell, new Vector3(-0.4f, 1.15f, z - 0.32f), new Vector3(0.5f, 0.6f, 0.1f), a.M("Metal_Dark"), false);
            var wheel = EditorUtil.Cylinder("SteeringWheel", shell, new Vector3(-0.4f, 1.4f, z + 0.42f), 0.19f, 0.03f, a.M("Metal_Dark"), false);
            wheel.transform.localRotation = Quaternion.Euler(-65f, 0f, 0f);
        }

        private static Material carGlass;

        private static Material CarGlass()
        {
            if (carGlass != null) return carGlass;
            var m = Lit("Car_Glass", new Color(0.05f, 0.07f, 0.09f, 0.38f), 0.95f, 0f, null);
            m.SetFloat("_Surface", 1f);            // transparent
            m.SetFloat("_Blend", 0f);              // alpha
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(m);
            carGlass = m;
            return m;
        }
    }
}
