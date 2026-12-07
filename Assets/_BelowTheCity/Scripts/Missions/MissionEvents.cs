using System;
using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>
    /// Gameplay objects only REPORT what happened ("player entered zone X", "talked to Y").
    /// MissionManager decides if that completes the current objective. No direct references.
    /// </summary>
    public static class MissionEvents
    {
        /// <summary>(type, targetId, inVehicle)</summary>
        public static event Action<ObjectiveType, string, bool> Reported;

        public static void Report(ObjectiveType type, string targetId, bool inVehicle = false)
        {
            if (string.IsNullOrEmpty(targetId)) return;
            Reported?.Invoke(type, targetId, inVehicle);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Reported = null;
    }
}
