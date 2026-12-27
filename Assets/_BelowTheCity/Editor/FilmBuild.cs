using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using Debug = UnityEngine.Debug;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// The demo video is filmed from a standalone build. "Build film exe" makes the same game plus the film tool (BTC_FILM);
    /// the other items start it and play one take or all of them. The game to hand in (Builds/Windows_Yeni) has no film code.
    /// </summary>
    internal static class FilmBuild
    {
        private const string Menu = "Below The City/Film/", Exe = "Builds/Film_Oyun/BelowTheCity.exe", DevExe = "Builds/Film_Olcum/BelowTheCity.exe", Folder = "Builds/Film";

        // Keeps the screen and the PC awake while this Unity window is open. Windows forgets it when Unity closes.
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern uint SetThreadExecutionState(uint flags);

        [MenuItem(Menu + "Keep the screen awake", priority = 80)]
        private static void Awake() => Debug.Log("[BTC Film] screen stays awake: " + (SetThreadExecutionState(0x80000003) != 0));

        [MenuItem(Menu + "Let the screen sleep again", priority = 81)]
        private static void Sleep() => Debug.Log("[BTC Film] normal sleep: " + (SetThreadExecutionState(0x80000000) != 0));

        [MenuItem(Menu + "Build film exe", priority = 0)]
        private static void BuildFilm() => Build(Exe, BuildOptions.None);

        [MenuItem(Menu + "Build measuring exe (Profiler)", priority = 1)]
        private static void BuildDev() => Build(DevExe, BuildOptions.Development);

        private static void Build(string exe, BuildOptions options)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(exe));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = BuildTools.Scenes, locationPathName = exe, options = options, target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone, extraScriptingDefines = new[] { "BTC_FILM" }
            });
            var s = report.summary;
            Debug.Log($"[BTC Film] film build: {s.result}, {s.totalErrors} errors, {s.totalWarnings} warnings, {s.totalTime.TotalSeconds:0} s");
            if (s.result == BuildResult.Succeeded) File.WriteAllText(Folder + (exe == Exe ? "_build.txt" : "_build_olcum.txt"), s.result + " " + System.DateTime.Now);
        }

        [MenuItem(Menu + "All takes", priority = 20)] private static void All() => Play(string.Join(",", Enumerable.Range(1, 10).Append(12)));
        [MenuItem(Menu + "Take 01 menu", priority = 21)] private static void T1() => Play("1");
        [MenuItem(Menu + "Take 02 garage", priority = 22)] private static void T2() => Play("2");
        [MenuItem(Menu + "Take 03 drive", priority = 23)] private static void T3() => Play("3");
        [MenuItem(Menu + "Take 04 fight", priority = 24)] private static void T4() => Play("4");
        [MenuItem(Menu + "Take 05 people", priority = 25)] private static void T5() => Play("5");
        [MenuItem(Menu + "Take 06 blackout", priority = 26)] private static void T6() => Play("6");
        [MenuItem(Menu + "Take 07 dragon", priority = 27)] private static void T7() => Play("7");
        [MenuItem(Menu + "Take 08 metro", priority = 28)] private static void T8() => Play("8");
        [MenuItem(Menu + "Take 09 district", priority = 29)] private static void T9() => Play("9");
        [MenuItem(Menu + "Take 10 finale", priority = 30)] private static void T10() => Play("10");
        [MenuItem(Menu + "Take 12 caught", priority = 31)] private static void T12() => Play("12");
        [MenuItem(Menu + "Features (13-17)", priority = 40)] private static void Features() => Play("13,14,15,16,17");
        [MenuItem(Menu + "Trailer shots (18-26)", priority = 41)] private static void Trailer() => Play("18,19,20,21,22,23,24,25,26");
        [MenuItem(Menu + "Take list from file", priority = 42)] private static void Listed() => Play(File.ReadAllText(Folder + "/takes.txt").Trim());
        [MenuItem(Menu + "Trace pipelines", priority = 48)] private static void Trace() => Play("1,2,3,4,6,7,8,9,10,14,15,16,17", DevExe, "-trace");
        [MenuItem(Menu + "Record Profiler", priority = 49)] private static void Record() => Play("27", DevExe);

        [MenuItem(Menu + "Show Profiler recording 1", priority = 55)] private static void Show1() => Show(1);
        [MenuItem(Menu + "Show Profiler recording 3", priority = 56)] private static void Show3() => Show(3);
        [MenuItem(Menu + "Show Profiler recording 4", priority = 57)] private static void Show4() => Show(4);

        private static void Show(int chapter)
        {
            EditorWindow.GetWindow<ProfilerWindow>().Show();
            Debug.Log("[BTC Film] profile loaded: " + UnityEditorInternal.ProfilerDriver.LoadProfile(Path.GetFullPath($"{Folder}/profile_chapter{chapter}.raw"), false));
        }

        /// <summary>The traced list becomes an asset that the game warms up in the main menu (ShaderWarmup).</summary>
        [MenuItem(Menu + "Use traced pipelines", priority = 47)]
        private static void UseTrace()
        {
            const string to = "Assets/_BelowTheCity/Resources/BTC_Pipelines.graphicsstate";
            File.Copy(Folder + "/BTC_Pipelines.graphicsstate", to, true);
            AssetDatabase.ImportAsset(to);
            var list = AssetDatabase.LoadAssetAtPath<UnityEngine.Experimental.Rendering.GraphicsStateCollection>(to);
            Debug.Log("[BTC Film] pipeline list: " + (list != null ? list.totalGraphicsStateCount.ToString() : "NOT LOADED"));
        }

        [MenuItem(Menu + "Measure frame rate (no film)", priority = 50)] private static void Bench() => Play("11");
        [MenuItem(Menu + "Start the real game exe", priority = 60)]
        private static void Real() => Process.Start(new ProcessStartInfo(Path.GetFullPath("Builds/Windows_Yeni/BelowTheCity.exe")) { UseShellExecute = false });

        private static void Play(string takes, string exe = Exe, string more = "")
        {
            if (!File.Exists(exe)) { Debug.LogWarning("[BTC Film] Build the film exe first."); return; }
            Directory.CreateDirectory(Folder);
            string to = Path.GetFullPath(Folder);
            Process.Start(new ProcessStartInfo(Path.GetFullPath(exe),
                $"-film {takes} {more} -filmdir \"{to}\" -logFile \"{to}/log_{takes.Replace(',', '_')}.txt\" -popupwindow -screen-fullscreen 0 -screen-width 1920 -screen-height 1080") { UseShellExecute = false });
            Debug.Log("[BTC Film] started takes " + takes);
        }
    }
}
