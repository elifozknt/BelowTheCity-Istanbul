using System;
using System.Collections.Generic;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>
    /// The game's five chapters. Each one starts a mission in a given scene/spawn with the world state
    /// that the previous chapters would have produced (flags, repaired energy lines, completed missions).
    /// Lives in Resources so the main menu and the GameManager can find it.
    /// </summary>
    [CreateAssetMenu(menuName = "Below The City/Missions/Chapter Database", fileName = "BTC_Chapters")]
    public sealed class ChapterDatabase : ScriptableObject
    {
        public const string ResourcePath = "BTC_Chapters";

        [Serializable]
        public sealed class Chapter
        {
            public string title = "Bölüm";
            [TextArea] public string tagline;
            public string missionId;
            public string scene;
            [Tooltip("SpawnPoint id in that scene (empty = the scene's default spawn).")]
            public string spawnId;
            [Tooltip("World flags already true when this chapter starts.")]
            public List<string> flags = new List<string>();
            [Tooltip("Energy lines already repaired when this chapter starts.")]
            public List<string> repairedNodes = new List<string>();
            public bool surfacePowerRestored;
        }

        public MissionDatabase missions;
        public List<Chapter> chapters = new List<Chapter>();

        private static ChapterDatabase cached;
        public static ChapterDatabase Instance => cached != null ? cached : cached = Resources.Load<ChapterDatabase>(ResourcePath);

        public int IndexOfMission(string missionId) => chapters.FindIndex(c => c != null && c.missionId == missionId);
    }

    /// <summary>Pure chapter rules (unit-tested).</summary>
    public static class ChapterLogic
    {
        /// <summary>World state at the start of chapter <paramref name="index"/>: every earlier mission completed.</summary>
        public static WorldStateData BuildWorldState(ChapterDatabase.Chapter chapter, IReadOnlyList<ChapterDatabase.Chapter> all, int index)
        {
            var data = new WorldStateData();
            if (chapter == null) return data;
            for (int i = 0; i < index && i < all.Count; i++)
                if (all[i] != null && !string.IsNullOrEmpty(all[i].missionId) && !data.IsMissionCompleted(all[i].missionId)) data.completedMissions.Add(all[i].missionId);
            foreach (var f in chapter.flags) if (!string.IsNullOrEmpty(f)) data.SetFlag(f, true);
            foreach (var n in chapter.repairedNodes) data.AddRepairedNode(n);
            data.surfacePowerRestored = chapter.surfacePowerRestored;
            data.activeMissionId = "";            // MissionManager starts the chapter's mission (with its intro message)
            data.activeObjectiveIndex = 0;
            return data;
        }

        /// <summary>Is chapter <paramref name="index"/> playable when <paramref name="unlocked"/> chapters are open?</summary>
        public static bool IsUnlocked(int index, int unlocked) => index >= 0 && index < Mathf.Max(1, unlocked);

        /// <summary>Unlocked count after finishing the chapter at <paramref name="finishedIndex"/>.</summary>
        public static int AfterFinishing(int finishedIndex, int unlocked, int total) =>
            Mathf.Clamp(Mathf.Max(unlocked, finishedIndex + 2), 1, Mathf.Max(1, total));
    }

    /// <summary>How many chapters are open (persisted per machine, survives New Game).</summary>
    public static class ChapterProgress
    {
        private const string Key = "btc.chapters.unlocked";
        public static int Unlocked
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(Key, 1));
            set { PlayerPrefs.SetInt(Key, Mathf.Max(1, value)); PlayerPrefs.Save(); }
        }
    }
}
