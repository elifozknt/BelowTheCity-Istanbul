using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;

namespace BelowTheCity.EditorTools
{
    /// <summary>
    /// Reads the Profiler recordings of the measuring exe (Builds/Film/profile_chapterN.raw) and writes a table of the
    /// most expensive markers on the main and render thread to Builds/Film/profiler_report.txt.
    /// </summary>
    internal static class ProfilerReport
    {
        [MenuItem("Below The City/Film/Write Profiler report", priority = 54)]
        private static void Write()
        {
            var text = new StringBuilder();
            foreach (var file in Directory.GetFiles("Builds/Film", "profile_chapter*.raw").OrderBy(f => f))
            {
                ProfilerDriver.LoadProfile(Path.GetFullPath(file), false);
                int first = ProfilerDriver.firstFrameIndex + 1, last = ProfilerDriver.lastFrameIndex - 1, frames = 0;
                var ms = new List<float>();
                var self = new Dictionary<string, float>();
                float gc = 0f;
                for (int f = first; f <= last; f++)
                {
                    using (var view = ProfilerDriver.GetRawFrameDataView(f, 0)) { if (view.valid) ms.Add(view.frameTimeMs); }
                    for (int thread = 0; thread < 2; thread++)
                        using (var h = ProfilerDriver.GetHierarchyFrameDataView(f, thread, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnSelfTime, false))
                        {
                            if (h == null || !h.valid) continue;
                            if (thread == 0) { frames++; gc += h.GetItemColumnDataAsFloat(h.GetRootItemID(), HierarchyFrameDataView.columnGcMemory); }
                            Add(h, h.GetRootItemID(), h.threadName, self);
                        }
                }
                ms.Sort();
                text.AppendLine($"== {Path.GetFileName(file)}: {frames} frames, average {ms.Average():0.00} ms, median {ms[ms.Count / 2]:0.00} ms, 99 % {ms[(int)(ms.Count * 0.99f)]:0.00} ms, GC {gc / frames / 1024f:0.00} KB a frame");
                foreach (var m in self.OrderByDescending(m => m.Value).Take(38)) text.AppendLine($"{m.Value / frames,8:0.000} ms  {m.Key}");
            }
            File.WriteAllText("Builds/Film/profiler_report.txt", text.ToString());
            Debug.Log("[BTC Film] Profiler report written");
        }

        private static void Add(HierarchyFrameDataView h, int id, string thread, Dictionary<string, float> self)
        {
            string key = thread + " / " + h.GetItemName(id);
            self.TryGetValue(key, out float sum);
            self[key] = sum + h.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnSelfTime);
            var children = new List<int>();
            h.GetItemChildren(id, children);
            foreach (int c in children) Add(h, c, thread, self);
        }
    }
}
