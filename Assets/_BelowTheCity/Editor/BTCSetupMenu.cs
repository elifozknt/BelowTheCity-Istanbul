using System.Linq;
using BelowTheCity.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// One-click, repeatable PART 1 setup. Safe to re-run: assets are refreshed, scenes rebuilt.
    /// Hand-made scene edits are overwritten on rebuild - put custom work in separate prefabs.
    /// </summary>
    internal static class BTCSetupMenu
    {
        private const string Menu = "Below The City/";

        [MenuItem(Menu + "Run Full Setup (All Parts)", priority = 0)]
        private static void RunAll()
        {
            if (!EditorUtility.DisplayDialog("Below The City - Full Setup",
                    "Creates/refreshes folders, layers, materials, ScriptableObjects, missions, prefabs, bakes NavMeshes and rebuilds BTC_MainMenu, BTC_Istanbul, BTC_Metro and BTC_DistrictZero.\n\nScenes are overwritten.",
                    "Build", "Cancel")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() || !UIFactory.TmpReady()) return;

            try
            {
                EditorUtility.DisplayProgressBar("Below The City", "Assets & prefabs...", 0.1f);
                var assets = BTCAssetFactory.CreateAll();
                EditorUtility.DisplayProgressBar("Below The City", "Main menu scene...", 0.4f);
                MainMenuSceneBuilder.Build(assets);
                EditorUtility.DisplayProgressBar("Below The City", "Istanbul scene...", 0.6f);
                IstanbulSceneBuilder.Build(assets);
                EditorUtility.DisplayProgressBar("Below The City", "Metro scene...", 0.75f);
                MetroSceneBuilder.Build(assets);
                EditorUtility.DisplayProgressBar("Below The City", "District Zero scene...", 0.88f);
                DistrictZeroSceneBuilder.Build(assets);
                StreetLifeBuilder.AddToAllScenes();   // PART 13: props + lost courier side story
                EditorUtility.DisplayProgressBar("Below The City", "Build settings...", 0.95f);
                ConfigureBuildSettings();
                AssetDatabase.SaveAssets();   // box meshes created while building scenes
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            EditorSceneManager.OpenScene(BTCPaths.IstanbulScene);
            Debug.Log("[BTC Setup] Full setup (PART 1-4) complete. Press Play in BTC_Istanbul, or open BTC_MainMenu.");
        }

        [MenuItem(Menu + "Part 1/1 - Assets & Prefabs Only", priority = 20)]
        private static void AssetsOnly()
        {
            if (!UIFactory.TmpReady()) return;
            BTCAssetFactory.CreateAll();
        }

        [MenuItem(Menu + "Part 1/2 - Rebuild Main Menu Scene", priority = 21)]
        private static void MenuOnly()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() || !UIFactory.TmpReady()) return;
            MainMenuSceneBuilder.Build(BTCAssetFactory.CreateAll());
            AssetDatabase.SaveAssets();
        }

        [MenuItem(Menu + "Part 1/3 - Rebuild Istanbul Scene", priority = 22)]
        private static void IstanbulOnly()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() || !UIFactory.TmpReady()) return;
            IstanbulSceneBuilder.Build(BTCAssetFactory.CreateAll());
            AssetDatabase.SaveAssets();
        }

        [MenuItem(Menu + "Part 2/Rebuild Metro Scene", priority = 30)]
        private static void MetroOnly()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() || !UIFactory.TmpReady()) return;
            MetroSceneBuilder.Build(BTCAssetFactory.CreateAll());
            AssetDatabase.SaveAssets();
        }

        [MenuItem(Menu + "Part 3/Rebuild District Zero Scene", priority = 31)]
        private static void DistrictOnly()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() || !UIFactory.TmpReady()) return;
            DistrictZeroSceneBuilder.Build(BTCAssetFactory.CreateAll());
            AssetDatabase.SaveAssets();
        }

        [MenuItem(Menu + "Part 1/4 - Configure Build Settings", priority = 23)]
        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BTCPaths.MainMenuScene, true),
                new EditorBuildSettingsScene(BTCPaths.IstanbulScene, true),
                new EditorBuildSettingsScene(BTCPaths.MetroScene, true),
                new EditorBuildSettingsScene(BTCPaths.DistrictZeroScene, true)
            };
            PlayerSettings.productName = "Below The City: Istanbul";
            PlayerSettings.companyName = "BelowTheCity Team";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;
            Debug.Log("[BTC Setup] Build Settings: BTC_MainMenu (0), BTC_Istanbul (1), BTC_Metro (2), BTC_DistrictZero (3); player 1920x1080 borderless.");
        }

        [MenuItem(Menu + "Animation/Assign Locomotion Clips (Mixamo)", priority = 40)]
        private static void AssignClips()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(BTCPaths.Animations + "/AC_Player.controller");
            if (ac == null) { Debug.LogError("[BTC] Run the Part 1 setup first."); return; }
            MixamoClipAssigner.TryAssign(ac, quiet: false);
        }
    }

    /// <summary>
    /// Finds Idle / Walk / Run / Jump clips (by name) under Animations/ and Models/ and plugs them into
    /// AC_Player's Locomotion blend tree. Thresholds come from SO_PlayerMotor (walk/run speed).
    /// </summary>
    internal static class MixamoClipAssigner
    {
        public static bool TryAssign(AnimatorController ac, bool quiet)
        {
            string[] folders = { BTCPaths.Animations, BTCPaths.Root + "/Models" };
            var paths = AssetDatabase.FindAssets("t:AnimationClip", folders)
                .Concat(AssetDatabase.FindAssets("t:Model", folders))
                .Select(AssetDatabase.GUIDToAssetPath).Distinct();
            var clips = paths.SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>())
                .Where(c => !c.name.StartsWith("__preview__")).ToList();

            AnimationClip Find(string key, string exclude = null) => clips.FirstOrDefault(c =>
                c.name.ToLowerInvariant().Contains(key) && (exclude == null || !c.name.ToLowerInvariant().Contains(exclude)));

            var idle = Find("idle");
            var walk = Find("walk");
            var run = Find("run", "jump");
            var jump = Find("jump");

            if (idle == null || walk == null || run == null)
            {
                if (!quiet)
                    EditorUtility.DisplayDialog("Mixamo clips",
                        "Need clips whose names contain 'idle', 'walk' and 'run' under Animations/ or Models/.\n" +
                        "See Docs/STUDENT_GUIDE_PART1.md §4 (Mixamo import: Rig = Humanoid, Loop Time on).", "OK");
                return false;
            }

            var motor = AssetDatabase.LoadAssetAtPath<PlayerMotorSettings>(BTCPaths.ScriptableObjects + "/SO_PlayerMotor.asset");
            float walkSpeed = motor != null ? motor.walkSpeed : 2.2f;
            float runSpeed = motor != null ? motor.runSpeed : 5.5f;

            var sm = ac.layers[0].stateMachine;
            var loco = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == "Locomotion");
            if (loco == null || !(loco.motion is BlendTree tree)) { Debug.LogError("[BTC] Locomotion blend tree missing."); return false; }

            tree.children = new ChildMotion[0];
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, walkSpeed);
            tree.AddChild(run, runSpeed);

            var jumpState = sm.states.Select(s => s.state).FirstOrDefault(s => s.name == "Jump");
            if (jumpState != null && jump != null) jumpState.motion = jump;

            EditorUtility.SetDirty(tree);
            EditorUtility.SetDirty(ac);
            AssetDatabase.SaveAssets();
            Debug.Log($"[BTC] Locomotion: {idle.name} / {walk.name} / {run.name}" + (jump != null ? $", Jump: {jump.name}" : " (no jump clip)"));
            return true;
        }
    }
}
