using System;
using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Missions
{
    public enum ObjectiveType
    {
        ReachLocation,   // MissionTriggerZone
        Interact,        // talk / use (CivilianBrain, SlidingDoor...)
        EnterVehicle,    // VehicleEnterExit
        Scan,            // SignalScanner + ScanTarget
        EnterScene,      // MissionManager on scene load
        PowerNode,       // EnergyNode repaired (District Zero)
        Defeat           // PART 9: StoryEncounter reports when every enemy of its group is down
    }

    [Serializable]
    public sealed class ObjectiveDefinition
    {
        [TextArea] public string description;
        public ObjectiveType type;
        [Tooltip("Id reported by the gameplay object (zone id, NPC id, vehicle id, scene name...).")]
        public string targetId;
        [Tooltip("Where the GPS / marker points. Empty = same as targetId.")]
        public string markerTargetId;
        [Tooltip("Must be inside a vehicle when reaching the location.")]
        public bool requireVehicle;
        [Tooltip("Practice / detour: doing the next required objective skips it.")]
        public bool optional;
        [Tooltip("Optional phone message when this objective is done.")]
        [TextArea] public string onCompleteMessage;
        [Tooltip("Seconds to finish this objective (0 = no limit). Running out = Game Over.")]
        [Min(0f)] public float timeLimit;
        [Tooltip("Shown on the Game Over screen when the time runs out.")]
        public string timeoutReason;

        public string MarkerId => string.IsNullOrEmpty(markerTargetId) ? targetId : markerTargetId;
    }

    /// <summary>Pure matching rule (unit-tested).</summary>
    public static class MissionLogic
    {
        public static bool Matches(ObjectiveDefinition objective, ObjectiveType type, string targetId, bool inVehicle) =>
            objective != null &&
            objective.type == type &&
            string.Equals(objective.targetId, targetId, StringComparison.Ordinal) &&
            (!objective.requireVehicle || inVehicle);

        /// <summary>
        /// Index of the objective this report completes, or -1. Looks past optional ones, so a player who gets straight
        /// into the van skips the warm-up.
        /// </summary>
        public static int FindMatch(System.Collections.Generic.IReadOnlyList<ObjectiveDefinition> objectives, int current,
            ObjectiveType type, string targetId, bool inVehicle)
        {
            if (objectives == null || current < 0) return -1;
            for (int i = current; i < objectives.Count; i++)
            {
                if (Matches(objectives[i], type, targetId, inVehicle)) return i;
                if (objectives[i] == null || !objectives[i].optional) return -1;
            }
            return -1;
        }

        /// <summary>
        /// Objectives that can be completed before they become current (e.g. repairing energy nodes out of order).
        /// </summary>
        public static bool IsAlreadySatisfied(ObjectiveDefinition objective, BelowTheCity.Core.WorldStateData world) =>
            objective != null && world != null &&
            (objective.type == ObjectiveType.PowerNode ? world.repairedEnergyNodes.Contains(objective.targetId)
                : objective.type == ObjectiveType.Interact && world.HasFlag(objective.targetId));   // PART 20: the dragon may be awake already
    }

    /// <summary>One mission = ordered objectives + messages. Data only (rubric: ScriptableObjects).</summary>
    [CreateAssetMenu(menuName = "Below The City/Missions/Mission", fileName = "MS_New")]
    public sealed class MissionDefinition : ScriptableObject
    {
        public string missionId = "mission";
        public string title = "Görev";
        [TextArea] public string summary;
        public string giverName = "Bilinmeyen Numara";
        [TextArea] public string startMessage;
        [TextArea] public string completeMessage;
        [Tooltip("WorldFlags id set when the mission completes (Dual World hooks).")]
        public string completionFlag;
        public List<ObjectiveDefinition> objectives = new List<ObjectiveDefinition>();
    }
}
