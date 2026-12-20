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

        /// <summary>Seconds left on the current objective, or -1 when it has no time limit.</summary>
        public float RemainingTime { get; private set; } = -1f;
        public bool IsTimed => RemainingTime >= 0f;
        public float TimeLimit => CurrentObjective != null ? CurrentObjective.timeLimit : 0f;

        /// <summary>The current objective has to be done in a vehicle and the player is on foot (e.g. after a restart).</summary>
        public bool NeedsVehicle => CurrentObjective != null && CurrentObjective.requireVehicle && PlayerLocator.Exists && !PlayerLocator.IsDriving;

        private ObjectiveDefinition timedFor;

        /// <summary>PART 8: SideJobManager points the GPS at its own targets while a job runs.</summary>
        public static Func<Vector3?> MarkerOverride;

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
            timedFor = null;   // a load / restart always restarts the clock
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
            MissionStarted?.Invoke(mission);
            AdvanceAndSkipSatisfied();
        }

        private void OnReported(ObjectiveType type, string targetId, bool inVehicle)
        {
            if (ActiveMission == null) return;
            int match = MissionLogic.FindMatch(ActiveMission.objectives, ObjectiveIndex, type, targetId, inVehicle);
            if (match < 0) return;
            var objective = ActiveMission.objectives[match];

            if (!string.IsNullOrEmpty(objective.onCompleteMessage))
                GameNotifications.Message(ActiveMission.giverName, objective.onCompleteMessage);

            ObjectiveIndex = match + 1;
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

        /// <summary>A story fight was won: dying later must not replay it.</summary>
        public void SaveAfterFight(string missionId, string fightId)
        {
            if (ActiveMission == null || ActiveMission.missionId != missionId) return;   // mission over: already saved
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            Autosave(fightId);
        }

        private static void Autosave(string reason)
        {
            var save = SaveManager.Instance;
            if (save == null || !PlayerLocator.Exists) return;
            var player = PlayerLocator.Player;
            var data = save.CreateSnapshot(SceneManager.GetActiveScene().name, "auto_" + reason, player.position, player.eulerAngles.y);
            if (save.Save(data)) GameNotifications.Toast("Oyun kaydedildi");
        }

        private void Broadcast()
        {
            var current = CurrentObjective;
            if (!ReferenceEquals(current, timedFor))
            {
                timedFor = current;
                RemainingTime = ObjectiveTimer.Start(current);
            }
            ObjectiveChanged?.Invoke(ActiveMission, current, ObjectiveIndex);
        }

        private void Update()
        {
            if (!IsTimed || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing) return;
            RemainingTime = ObjectiveTimer.Tick(RemainingTime, Time.deltaTime, out bool expired);
            if (!expired) return;
            string reason = CurrentObjective != null && !string.IsNullOrEmpty(CurrentObjective.timeoutReason)
                ? CurrentObjective.timeoutReason : "Süre doldu.";
            RemainingTime = -1f;
            timedFor = null;
            GameManager.Instance.TriggerGameOver(reason);
        }

        /// <summary>GPS / marker position of the current objective, if its target exists in this scene.</summary>
        public bool TryGetMarkerPosition(out Vector3 position)
        {
            position = default;
            // PART 8: a running side job (Yan İş) owns the GPS, the marker and the beacon
            var over = MarkerOverride != null ? MarkerOverride() : null;
            if (over.HasValue) { position = over.Value; return true; }
            var objective = CurrentObjective;
            if (NeedsVehicle && BelowTheCity.Vehicles.Vehicle.TryFindNearestFree(PlayerLocator.Position, out var vehicle))
            {
                position = vehicle.transform.position + Vector3.up * 2.5f;
                return true;
            }
            if (objective != null && ObjectiveGuide.TryGet(objective.targetId, out _, out position)) return true;
            if (objective == null || !MissionTarget.TryGet(objective.MarkerId, out var target)) return false;
            position = target.MarkerPosition;
            return true;
        }
    }

    /// <summary>Pure countdown rules (unit-tested).</summary>
    public static class ObjectiveTimer
    {
        public static float Start(ObjectiveDefinition objective) =>
            objective != null && objective.timeLimit > 0f ? objective.timeLimit : -1f;

        public static float Tick(float remaining, float dt, out bool expired)
        {
            expired = false;
            if (remaining < 0f) return remaining;
            remaining -= Mathf.Max(0f, dt);
            if (remaining > 0f) return remaining;
            expired = true;
            return 0f;
        }
    }
}
