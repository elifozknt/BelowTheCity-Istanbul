using System;
using BelowTheCity.Core;
using BelowTheCity.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BelowTheCity.Missions
{
    /// <summary>
    /// Runs the story missions from a MissionDatabase. Lives on the Bootstrap (survives scenes).
    /// Progress is stored in WorldStateData, so it is saved, loaded and shared between scenes.
    /// </summary>
    public sealed class MissionManager : PersistentSingleton<MissionManager>
    {
        [SerializeField] private MissionDatabase database;
        [Tooltip("Save automatically when a mission is completed.")]
        [SerializeField] private bool autosaveOnMissionComplete = true;

        public MissionDefinition ActiveMission { get; private set; }
        public int ObjectiveIndex { get; private set; }
        public MissionDatabase Database => database;

        public ObjectiveDefinition CurrentObjective =>
            ActiveMission != null && ObjectiveIndex >= 0 && ObjectiveIndex < ActiveMission.objectives.Count
                ? ActiveMission.objectives[ObjectiveIndex] : null;

        public event Action<MissionDefinition> MissionStarted;
        /// <summary>(mission, objective or null, index)</summary>
        public event Action<MissionDefinition, ObjectiveDefinition, int> ObjectiveChanged;
        public event Action<MissionDefinition> MissionCompleted;
        public event Action AllMissionsCompleted;

        private WorldStateManager World => WorldStateManager.Instance;

        private void OnEnable()
        {
            MissionEvents.Reported += OnReported;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            MissionEvents.Reported -= OnReported;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (World != null) World.Restored -= SyncFromWorldState;
        }

        private void Start()
        {
            if (World != null) World.Restored += SyncFromWorldState;
            SyncFromWorldState();
        }

        /// <summary>After New Game / Load: rebuild the active mission from saved progress.</summary>
        private void SyncFromWorldState()
        {
            if (World == null || database == null) return;
            ActiveMission = database.Find(World.Data.activeMissionId);
            ObjectiveIndex = World.Data.activeObjectiveIndex;
            Broadcast();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!SceneIds.IsGameplay(scene.name)) return;
            EnsureMissionRunning();
            Broadcast();
            MissionEvents.Report(ObjectiveType.EnterScene, scene.name);
        }

        private void EnsureMissionRunning()
        {
            if (ActiveMission != null || database == null || World == null) return;
            var next = NextUncompleted();
            if (next != null) StartMission(next);
        }

        private MissionDefinition NextUncompleted()
        {
            foreach (var m in database.missions)
                if (m != null && !World.Data.IsMissionCompleted(m.missionId)) return m;
            return null;
        }

        private void StartMission(MissionDefinition mission)
        {
            ActiveMission = mission;
            ObjectiveIndex = 0;
            World.SetMissionProgress(mission.missionId, 0);
            GameNotifications.Message(mission.giverName, mission.startMessage);
            GameNotifications.Toast($"YENİ GÖREV: {mission.title}");
            MissionStarted?.Invoke(mission);
            AdvanceAndSkipSatisfied();
        }

        private void OnReported(ObjectiveType type, string targetId, bool inVehicle)
        {
            var objective = CurrentObjective;
            if (!MissionLogic.Matches(objective, type, targetId, inVehicle)) return;

            if (!string.IsNullOrEmpty(objective.onCompleteMessage))
                GameNotifications.Message(ActiveMission.giverName, objective.onCompleteMessage);

            ObjectiveIndex++;
            World.SetMissionProgress(ActiveMission.missionId, ObjectiveIndex);

            AdvanceAndSkipSatisfied();
        }

        /// <summary>Moves past objectives already done out of order (energy nodes), then completes or broadcasts.</summary>
        private void AdvanceAndSkipSatisfied()
        {
            while (ActiveMission != null && ObjectiveIndex < ActiveMission.objectives.Count &&
                   MissionLogic.IsAlreadySatisfied(CurrentObjective, World.Data))
            {
                ObjectiveIndex++;
                World.SetMissionProgress(ActiveMission.missionId, ObjectiveIndex);
            }

            if (ActiveMission != null && ObjectiveIndex >= ActiveMission.objectives.Count) CompleteMission();
            else Broadcast();
        }

        private void CompleteMission()
        {
            var done = ActiveMission;
            World.MarkMissionCompleted(done.missionId);
            if (!string.IsNullOrEmpty(done.completionFlag)) World.SetFlag(done.completionFlag);

            ActiveMission = null;
            ObjectiveIndex = 0;
            GameNotifications.Toast($"GÖREV TAMAMLANDI: {done.title}");
            if (!string.IsNullOrEmpty(done.completeMessage)) GameNotifications.Message(done.giverName, done.completeMessage);
            MissionCompleted?.Invoke(done);

            var next = NextUncompleted();
            if (next != null) StartMission(next);
            else { Broadcast(); AllMissionsCompleted?.Invoke(); }

            if (autosaveOnMissionComplete) Autosave(done.missionId);
        }

        private static void Autosave(string reason)
        {
            var save = SaveManager.Instance;
            if (save == null || !PlayerLocator.Exists) return;
            var player = PlayerLocator.Player;
            var data = save.CreateSnapshot(SceneManager.GetActiveScene().name, "auto_" + reason, player.position, player.eulerAngles.y);
            if (save.Save(data)) GameNotifications.Toast("Oyun kaydedildi");
        }

        private void Broadcast() => ObjectiveChanged?.Invoke(ActiveMission, CurrentObjective, ObjectiveIndex);

        /// <summary>GPS / marker position of the current objective, if its target exists in this scene.</summary>
        public bool TryGetMarkerPosition(out Vector3 position)
        {
            position = default;
            var objective = CurrentObjective;
            if (objective == null || !MissionTarget.TryGet(objective.MarkerId, out var target)) return false;
            position = target.MarkerPosition;
            return true;
        }
    }
}
