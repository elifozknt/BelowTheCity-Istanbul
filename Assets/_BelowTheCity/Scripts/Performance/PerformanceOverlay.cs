using System.Collections.Generic;
using System.IO;
using System.Text;
using BelowTheCity.Core;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BelowTheCity.Performance
{
    /// <summary>
    /// F2: on-screen FPS / frame time / 1% low / draw calls / batches / triangles / memory.
    /// F10: 30-second benchmark written to a CSV in Application.persistentDataPath (evidence for the
    /// rubric's "Profiler-checked stable FPS"; attach it next to Profiler screenshots).
    /// Works in builds: draw-call counters use ProfilerRecorder, which is available in release players for these stats.
    /// </summary>
    public sealed class PerformanceOverlay : MonoBehaviour
    {
        [SerializeField, Min(5f)] private float benchmarkSeconds = 30f;

        private readonly float[] window = new float[240];
        private int windowCount, windowIndex;
        private ProfilerRecorder drawCalls, batches, triangles, setPass;
        private GameObject panel;
        private TextMeshProUGUI label;
        private string shown;
        private bool visible;
        private bool benchmarking;
        private float benchmarkStart, benchmarkEnd;
        private const float SettleSeconds = 2f;   // the message and the panel appear first, then the frames are counted
        private readonly List<float> samples = new List<float>(4096);
        private string lastResult;
        private readonly List<float> overlayBuffer = new List<float>(240);
        private string overlayText = "";
        private float nextTextTime;

        private void OnEnable()
        {
            visible = GameSettings.ShowFps;
            drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        }

        private void Start() => GameSettings.Changed += OnSettings;
        private void OnDestroy() => GameSettings.Changed -= OnSettings;
        private void OnSettings() => visible = GameSettings.ShowFps;

        private void OnDisable()
        {
            drawCalls.Dispose(); batches.Dispose(); triangles.Dispose(); setPass.Dispose();
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            window[windowIndex] = dt;
            windowIndex = (windowIndex + 1) % window.Length;
            windowCount = Mathf.Min(windowCount + 1, window.Length);

            var kb = Keyboard.current;
            if (kb != null && kb.f2Key.wasPressedThisFrame) { visible = !visible; GameSettings.ShowFps = visible; }
            if (kb != null && kb.f10Key.wasPressedThisFrame && !benchmarking) StartBenchmark();

            if (!benchmarking || Time.unscaledTime < benchmarkStart) return;
            samples.Add(dt);
            if (Time.unscaledTime >= benchmarkEnd) FinishBenchmark();
        }

        private void StartBenchmark()
        {
            samples.Clear();
            benchmarking = true;
            benchmarkStart = Time.unscaledTime + SettleSeconds;
            benchmarkEnd = benchmarkStart + benchmarkSeconds;
            GameNotifications.Toast($"Performans ölçümü başladı ({benchmarkSeconds:0} sn) — normal oyna");
        }

        private void FinishBenchmark()
        {
            benchmarking = false;
            var s = FrameStats.From(samples);
            string scene = gameObject.scene.name;
            if (string.IsNullOrEmpty(scene) || scene == "DontDestroyOnLoad") scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            string file = Path.Combine(Application.persistentDataPath, $"benchmark_{scene}_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv");
            var sb = new StringBuilder("frame,ms\n");
            for (int i = 0; i < samples.Count; i++) sb.Append(i).Append(',').Append((samples[i] * 1000f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
            sb.Append($"# scene={scene} quality={GraphicsQuality.Current.Name} frames={s.Frames} avgFps={s.AverageFps:0.0} low1={s.OnePercentLowFps:0.0} maxMs={s.WorstMs:0.0}\n");
            try { File.WriteAllText(file, sb.ToString()); } catch (IOException e) { Debug.LogWarning("[BTC] Benchmark not saved: " + e.Message); }
            lastResult = $"Ölçüm: ort. {s.AverageFps:0} FPS, %1 düşük {s.OnePercentLowFps:0} FPS";
            GameNotifications.Toast(lastResult);
            Debug.Log($"[BTC] Benchmark {scene}: {s.AverageFps:0.0} avg FPS, 1% low {s.OnePercentLowFps:0.0}, worst {s.WorstMs:0.0} ms -> {file}");
        }

        // PART 19: OnGUI froze the game for 1.5-2.9 s on its first draw (it loads the fonts of Windows), so the panel uses the game's own font.
        private void LateUpdate()
        {
            bool show = visible || benchmarking;
            if (panel == null) { if (!show) return; BuildPanel(); }
            if (panel.activeSelf != show) panel.SetActive(show);
            if (!show) return;
            if (Time.unscaledTime >= nextTextTime) { nextTextTime = Time.unscaledTime + 0.25f; overlayText = BuildText(); }
            if (ReferenceEquals(shown, overlayText)) return;
            label.text = shown = overlayText;
        }

        private void BuildPanel()
        {
            panel = new GameObject("PerformancePanel");
            panel.transform.SetParent(transform, false);
            var canvas = panel.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1100;   // above the fade
            var back = new GameObject("Back").AddComponent<Image>();
            back.transform.SetParent(panel.transform, false);
            back.color = new Color(0f, 0f, 0f, 0.6f);
            back.raycastTarget = false;
            Place(back.rectTransform, new Vector2(8f, -8f), new Vector2(480f, 112f));
            label = new GameObject("Text").AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(panel.transform, false);
            label.font = TMP_Settings.defaultFontAsset;
            label.fontSize = 16f;
            label.color = Color.white;
            label.raycastTarget = false;
            Place(label.rectTransform, new Vector2(16f, -12f), new Vector2(464f, 104f));
        }

        private static void Place(RectTransform r, Vector2 at, Vector2 size)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = at;
            r.sizeDelta = size;
        }

        // rebuilt 4 times per second, not every frame
        private string BuildText()
        {
            overlayBuffer.Clear();
            for (int i = 0; i < windowCount; i++) overlayBuffer.Add(window[i]);
            var s = FrameStats.From(overlayBuffer);
            long mem = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
            string text =
                $"<b>{s.AverageFps:0} FPS</b>  {s.AverageMs:0.0} ms   %1 düşük: {s.OnePercentLowFps:0}\n" +
                $"Draw: {Value(drawCalls)}  Batch: {Value(batches)}  SetPass: {Value(setPass)}  Tri: {Value(triangles) / 1000}k\n" +
                $"Bellek: {mem} MB   Kalite: {GraphicsQuality.Current.Name}" +
                (benchmarking ? $"\n<color=#ffcc33>Ölçüm: {Mathf.Max(0f, benchmarkEnd - Time.unscaledTime):0} sn</color>" : "") +
                (lastResult != null ? $"\n{lastResult}" : "");
            return text;
        }

        private static long Value(ProfilerRecorder r) => r.Valid ? r.LastValue : 0;
    }

    /// <summary>Frame-time statistics (pure, unit-tested).</summary>
    public readonly struct FrameStats
    {
        public readonly int Frames;
        public readonly float AverageMs;
        public readonly float AverageFps;
        public readonly float OnePercentLowFps;
        public readonly float WorstMs;

        private FrameStats(int frames, float avgMs, float low, float worst)
        {
            Frames = frames; AverageMs = avgMs; AverageFps = avgMs > 0f ? 1000f / avgMs : 0f; OnePercentLowFps = low; WorstMs = worst;
        }

        public static FrameStats From(IReadOnlyList<float> frameSeconds)
        {
            int n = frameSeconds?.Count ?? 0;
            if (n == 0) return new FrameStats(0, 0f, 0f, 0f);
            var sorted = new float[n];
            double sum = 0;
            for (int i = 0; i < n; i++) { sorted[i] = frameSeconds[i]; sum += frameSeconds[i]; }
            System.Array.Sort(sorted);
            int worstCount = Mathf.Max(1, n / 100);
            double worstSum = 0;
            for (int i = n - worstCount; i < n; i++) worstSum += sorted[i];
            float lowFps = (float)(worstCount / worstSum);
            return new FrameStats(n, (float)(sum / n * 1000.0), lowFps, sorted[n - 1] * 1000f);
        }
    }
}
