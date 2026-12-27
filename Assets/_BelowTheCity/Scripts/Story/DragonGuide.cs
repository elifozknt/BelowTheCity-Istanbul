using System.Linq;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 20, chapter 3: "wake the stone dragon" and "ride it" are mission steps now. This guide names the next generator
    /// (the nearest one that does not run) and where to go; the marker, the GPS and the minimap follow it.
    /// Both steps are optional: walking into the metro skips them.
    /// </summary>
    public sealed class DragonGuide : ObjectiveGuide
    {
        private BackupGenerator[] generators;
        private GeneratorPart battery, valve;
        private DragonMount dragon;
        private BackupGenerator chosen;

        private void Awake()
        {
            generators = FindObjectsByType<BackupGenerator>(FindObjectsSortMode.None);
            var parts = FindObjectsByType<GeneratorPart>(FindObjectsSortMode.None);
            battery = parts.FirstOrDefault(p => p.IsBattery);
            valve = parts.FirstOrDefault(p => !p.IsBattery);
            dragon = FindFirstObjectByType<DragonMount>();
        }

        protected override bool TryGetStep(string objectiveId, out string text, out Vector3 marker)
        {
            text = null;
            marker = default;
            var w = WorldStateManager.Instance;
            if (w == null || dragon == null) return false;
            if (objectiveId == DragonMount.RiddenFlag)
            {
                text = StepText(GeneratorTask.Roof, false, false, true, PlayerLocator.IsDriving && dragon.IsRidden, 0);
                marker = dragon.transform.position + Vector3.up * 4f;
                return true;
            }
            if (objectiveId != DragonMount.AwakeFlag) return false;

            var next = generators.FirstOrDefault(g => g != null && g.ValveOpen) ?? Next();
            if (next == null) return false;
            bool hasBattery = w.HasFlag(BackupGenerator.BatteryFlag);
            text = StepText(next.Task, hasBattery, next.ValveOpen, false, false, CityDistricts.Running(w.Data) + 1);
            Transform at = next.ValveOpen && valve != null ? valve.transform
                : next.Task == GeneratorTask.Battery && !hasBattery && battery != null ? battery.transform : next.transform;
            marker = at.position + Vector3.up * 2f;
            return true;
        }

        /// <summary>The nearest one, and it stays the goal until it runs: a goal that jumps around is no goal.</summary>
        private BackupGenerator Next()
        {
            var w = WorldStateManager.Instance;
            if (w.HasFlag(BackupGenerator.BatteryFlag))   // the battery is in the hand already
                foreach (var g in generators) if (g != null && g.Task == GeneratorTask.Battery && !g.Running) return chosen = g;
            if (chosen != null && !chosen.Running) return chosen;
            Vector3 from = PlayerLocator.Exists ? PlayerLocator.Position : transform.position;
            return chosen = generators.Where(g => g != null && !g.Running).OrderBy(g => (g.transform.position - from).sqrMagnitude).FirstOrDefault();
        }

        /// <summary>The line in the mission panel. Pure, unit-tested.</summary>
        public static string StepText(GeneratorTask task, bool hasBattery, bool valveOpen, bool awake, bool riding, int number)
        {
            if (awake) return riding ? "Space ile havalan" : "Taksim'de uyanan ejderhaya bin (F)";
            string what = valveOpen ? "altın ışıklı vanaya koş, aç (E)"
                : task == GeneratorTask.Battery ? (hasBattery ? "Karaköy: bataryayı jeneratöre tak (E)" : "Karaköy: iskelenin ucundaki bataryayı al (E)")
                : task == GeneratorTask.Roof ? "Galata: çatıya çık (Z), jeneratörü çalıştır (E)"
                : "Taksim: jeneratörü çalıştır (E)";
            return $"Jeneratör {number}/{CityDistricts.Count}  •  {what}";
        }
    }
}
