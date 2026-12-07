using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>Opens the next chapter in the chapter menu whenever a chapter's mission is completed. On the Bootstrap.</summary>
    public sealed class ChapterTracker : MonoBehaviour
    {
        private void Start()
        {
            var m = MissionManager.Instance;
            if (m != null) m.MissionCompleted += OnMissionCompleted;
        }

        private void OnDestroy()
        {
            if (MissionManager.Instance != null) MissionManager.Instance.MissionCompleted -= OnMissionCompleted;
        }

        private static void OnMissionCompleted(MissionDefinition mission)
        {
            var db = ChapterDatabase.Instance;
            if (db == null || mission == null) return;
            int i = db.IndexOfMission(mission.missionId);
            if (i < 0) return;
            int before = ChapterProgress.Unlocked;
            int after = ChapterLogic.AfterFinishing(i, before, db.chapters.Count);
            if (after <= before) return;
            ChapterProgress.Unlocked = after;
            if (after - 1 < db.chapters.Count)
                Core.GameNotifications.Toast($"YENİ BÖLÜM AÇILDI: {db.chapters[after - 1].title}");
        }
    }
}
