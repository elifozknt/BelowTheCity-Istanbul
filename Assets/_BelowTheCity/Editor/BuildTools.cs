using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// PART 4: project validation and standalone builds (menu + command line).
    ///
    /// Command line (Windows, from the project folder):
    ///   "C:\Program Files\Unity\Hub\Editor\6000.3.xf1\Editor\Unity.exe" -batchmode -quit -projectPath . ^
    ///     -executeMethod BelowTheCity.EditorTools.BuildTools.BuildWindowsBatch -logFile Builds\unity_build.log
    /// Exit code 0 = build succeeded and validation passed.
    /// </summary>
    public static class BuildTools
    {
        private const string Menu = "Below The City/Build/";
        public static readonly string[] Scenes =
        {
            BTCPaths.MainMenuScene, BTCPaths.IstanbulScene, BTCPaths.MetroScene, BTCPaths.DistrictZeroScene
        };

        [MenuItem(Menu + "Validate Project", priority = 100)]
        public static void ValidateMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var report = Validate(openScenes: true);
            EditorUtility.DisplayDialog("Below The City - Validation", report.Summary(25), "OK");
        }

        [MenuItem(Menu + "Windows (64-bit)", priority = 110)]
        public static void BuildWindowsMenu() => BuildInteractive(BuildTarget.StandaloneWindows64, "Builds/Windows/BelowTheCity.exe");

        [MenuItem(Menu + "macOS", priority = 111)]
        public static void BuildMacMenu() => BuildInteractive(BuildTarget.StandaloneOSX, "Builds/macOS/BelowTheCity.app");

        [MenuItem(Menu + "Linux (64-bit)", priority = 112)]
        public static void BuildLinuxMenu() => BuildInteractive(BuildTarget.StandaloneLinux64, "Builds/Linux/BelowTheCity.x86_64");

        // ---------------------------------------------------------------- command line

        public static void BuildWindowsBatch() => BuildBatch(BuildTarget.StandaloneWindows64, "Builds/Windows/BelowTheCity.exe");
        public static void BuildMacBatch() => BuildBatch(BuildTarget.StandaloneOSX, "Builds/macOS/BelowTheCity.app");
        public static void BuildLinuxBatch() => BuildBatch(BuildTarget.StandaloneLinux64, "Builds/Linux/BelowTheCity.x86_64");

        /// <summary>Validation only, for CI: -executeMethod BelowTheCity.EditorTools.BuildTools.ValidateBatch</summary>
        public static void ValidateBatch()
        {
            var r = Validate(openScenes: true);
            Debug.Log(r.Summary(int.MaxValue));
            EditorApplication.Exit(r.Errors.Count == 0 ? 0 : 1);
        }

        private static void BuildBatch(BuildTarget target, string path)
        {
            bool ok = Build(target, path, interactive: false);
            EditorApplication.Exit(ok ? 0 : 1);
        }

        private static void BuildInteractive(BuildTarget target, string path)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            bool ok = Build(target, path, interactive: true);
            if (ok) EditorUtility.RevealInFinder(path);
        }

        // ---------------------------------------------------------------- build

        public static bool Build(BuildTarget target, string locationPath, bool interactive)
        {
            var validation = Validate(openScenes: true);
            if (validation.Errors.Count > 0)
            {
                Debug.LogError("[BTC Build] Validation failed:\n" + validation.Summary(int.MaxValue));
                if (interactive) EditorUtility.DisplayDialog("Build cancelled", validation.Summary(20), "OK");
                return false;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(locationPath)) ?? ".");
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = locationPath,
                target = target,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            string text = DescribeBuild(report, validation);
            string reportPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(locationPath)) ?? ".", "build_report.txt");
            File.WriteAllText(reportPath, text);
            Debug.Log("[BTC Build]\n" + text);

            bool ok = s.result == BuildResult.Succeeded;
            if (interactive)
                EditorUtility.DisplayDialog(ok ? "Build succeeded" : "Build failed",
                    $"{s.result}: {s.totalErrors} errors, {s.totalWarnings} warnings, {s.totalSize / (1024f * 1024f):0.0} MB, {s.totalTime.TotalSeconds:0} s\n\nReport: {reportPath}", "OK");
            return ok;
        }

        private static string DescribeBuild(BuildReport report, ValidationReport validation)
        {
            var s = report.summary;
            var sb = new StringBuilder();
            sb.AppendLine("Below The City: Istanbul - build report");
            sb.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}   Unity: {Application.unityVersion}");
            sb.AppendLine($"Target: {s.platform}   Output: {s.outputPath}");
            sb.AppendLine($"Result: {s.result}   Errors: {s.totalErrors}   Warnings: {s.totalWarnings}");
            sb.AppendLine($"Size: {s.totalSize / (1024f * 1024f):0.0} MB   Time: {s.totalTime.TotalSeconds:0} s");
            sb.AppendLine();
            sb.AppendLine("Steps:");
            foreach (var step in report.steps)
                sb.AppendLine($"  {new string(' ', step.depth * 2)}{step.name} ({step.duration.TotalSeconds:0.0} s)");
            var messages = report.steps.SelectMany(st => st.messages).Where(m => m.type == LogType.Error || m.type == LogType.Exception || m.type == LogType.Warning).ToList();
            if (messages.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Messages:");
                foreach (var m in messages.Take(100)) sb.AppendLine($"  [{m.type}] {m.content}");
            }
            sb.AppendLine();
            sb.AppendLine(validation.Summary(int.MaxValue));
            return sb.ToString();
        }

        // ---------------------------------------------------------------- validation

        public sealed class ValidationReport
        {
            public readonly List<string> Errors = new List<string>();
            public readonly List<string> Warnings = new List<string>();
            public readonly List<string> Passed = new List<string>();

            public string Summary(int maxLines)
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Validation: {Errors.Count} errors, {Warnings.Count} warnings, {Passed.Count} checks passed");
                foreach (var e in Errors.Take(maxLines)) sb.AppendLine("  ERROR  " + e);
                foreach (var w in Warnings.Take(maxLines)) sb.AppendLine("  warn   " + w);
                if (maxLines == int.MaxValue) foreach (var p in Passed) sb.AppendLine("  ok     " + p);
                return sb.ToString();
            }
        }

        public static ValidationReport Validate(bool openScenes)
        {
            var r = new ValidationReport();
            void Check(bool ok, string what, bool errorIfFalse = true)
            {
                if (ok) r.Passed.Add(what);
                else if (errorIfFalse) r.Errors.Add(what);
                else r.Warnings.Add(what);
            }

            // project-wide
            foreach (var scene in Scenes) Check(File.Exists(scene), $"scene exists: {scene}");
            var inBuild = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
            Check(Scenes.All(inBuild.Contains), "all 4 scenes enabled in Build Settings");
            Check(inBuild.Count > 0 && inBuild[0] == BTCPaths.MainMenuScene, "BTC_MainMenu is build index 0");
            Check(GraphicsSettings.defaultRenderPipeline != null, "URP asset assigned in Graphics settings");
            Check(TMP_Settings.defaultFontAsset != null, "TextMeshPro essentials imported (default font)");
            Check(Resources.Load<GameObject>(GameBootstrap.PrefabResourcePath) != null, "Bootstrap prefab in Resources");
            var lib = Resources.Load<AudioLibrary>(AudioLibrary.ResourcePath);
            Check(lib != null, "Audio library in Resources");
            if (lib != null)
            {
                int missing = lib.sounds.Count(s => s.clips == null || s.clips.Length == 0 || s.clips.Any(c => c == null));
                Check(missing == 0, $"audio library: every sound has clips ({missing} missing)", false);
                Check(lib.music.All(m => m.clip != null), "audio library: all music loops assigned", false);
            }
            foreach (var layer in new[] { "Player", "Vehicle", "Interactable", "NPC", "Water", "MinimapIcon", "MapHidden" })
                Check(LayerMask.NameToLayer(layer) >= 0, $"layer '{layer}' exists");

            if (!openScenes) return r;

            // per scene
            var previous = EditorSceneManager.GetActiveScene().path;
            foreach (var path in Scenes.Where(File.Exists))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                string n = scene.name;
                int missingScripts = 0;
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                        missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                Check(missingScripts == 0, $"{n}: no missing scripts ({missingScripts})");

                var cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(c => c.CompareTag("MainCamera"));
                Check(cams == 1, $"{n}: exactly one MainCamera ({cams})");
                var listeners = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
                Check(listeners == 1, $"{n}: exactly one AudioListener ({listeners})", false);

                if (n != "BTC_MainMenu")
                {
                    var surfaces = UnityEngine.Object.FindObjectsByType<NavMeshSurface>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                    Check(surfaces.Length > 0 && surfaces.All(s => s.navMeshData != null), $"{n}: NavMesh baked and saved", false);
                    Check(UnityEngine.Object.FindFirstObjectByType<BelowTheCity.Player.PlayerSpawner>() != null, $"{n}: PlayerSpawner present");
                    Check(UnityEngine.Object.FindFirstObjectByType<SceneAudio>() != null, $"{n}: SceneAudio present", false);
                }
                int lights = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(l => l.type != LightType.Directional && l.shadows != LightShadows.None);
                Check(lights <= 4, $"{n}: shadowed point/spot lights <= 4 ({lights})", false);
            }
            if (!string.IsNullOrEmpty(previous) && File.Exists(previous)) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            return r;
        }
    }
}
