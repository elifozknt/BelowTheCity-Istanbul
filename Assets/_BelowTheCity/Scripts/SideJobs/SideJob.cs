using System;
using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.SideJobs
{
    public enum JobStepType
    {
        GoTo,       // MissionTriggerZone with this id (optionally in a vehicle / a specific vehicle)
        Interact,   // talk to / use the object with this id
        KillGroup,  // defeat <count> enemies of this group
        Collect,    // pick up <count> packages of this group
        Ram         // ram the fleeing vehicle with this id <count> times
    }

    [Serializable]
    public sealed class JobStep
    {
        [TextArea] public string text;
        public JobStepType type;
        public string targetId;
        [Min(1)] public int count = 1;
        public bool requireVehicle;
        [Tooltip("Optional: only this vehicle counts (e.g. taxi).")]
        public string vehicleId;
        [Tooltip("Shown when the step starts (enemies, gates, passengers, the case...).")]
        public GameObject[] show = new GameObject[0];
        [Tooltip("Hidden when the step starts.")]
        public GameObject[] hide = new GameObject[0];
        [Tooltip("Where the GPS points (empty: the nearest enemy / package / the fleeing van).")]
        public Transform marker;
    }

    /// <summary>
    /// PART 8: a "Yan İş" (side job) - started at its glowing marker in the city, independent of the story.
    /// Data lives on this component so the scene builder can wire the objects of the job directly.
    /// </summary>
    public sealed class SideJob : MonoBehaviour
    {
        public string jobId = "job";
        public string title = "Yan İş";
        [TextArea] public string briefing;
        [TextArea] public string completeText;
        [Tooltip("Reputation (★) earned.")]
        [Min(0)] public int reward = 100;
        [Tooltip("Seconds for the whole job (0 = no limit).")]
        [Min(0f)] public float timeLimit;
        [Tooltip("Compute the limit from the route length (races, deliveries): distance / speed + bonus.")]
        public bool autoTime;
        [Min(1f)] public float autoTimeSpeed = 11f;
        [Min(0f)] public float autoTimeBonus = 25f;
        public List<JobStep> steps = new List<JobStep>();
        [Tooltip("Everything that belongs to the job (hidden while the job is not running).")]
        public GameObject[] content = new GameObject[0];
        public SideJobStarter starter;
    }

    /// <summary>Pure rules (EditMode-tested).</summary>
    public static class SideJobLogic
    {
        /// <summary>Route length through the markers from the start position, as a time limit.</summary>
        public static float AutoTime(Vector3 start, IList<Vector3> route, float speed, float bonus)
        {
            float d = 0f;
            Vector3 p = start;
            foreach (var r in route) { d += Vector3.Distance(p, r); p = r; }
            return d / Mathf.Max(0.1f, speed) + bonus;
        }

        /// <summary>Does a reported event advance the step? (vehicle rules included)</summary>
        public static bool Matches(JobStep step, JobStepType type, string id, bool inVehicle, string vehicleId)
        {
            if (step == null || step.type != type || !string.Equals(step.targetId, id, StringComparison.Ordinal)) return false;
            if (step.requireVehicle && !inVehicle) return false;
            if (!string.IsNullOrEmpty(step.vehicleId) && !string.Equals(step.vehicleId, vehicleId, StringComparison.Ordinal)) return false;
            return true;
        }

        /// <summary>Five-dot rating (● ○: LiberationSans has these, not the ★ star).</summary>
        public static string Stars(int reputation) =>
            reputation >= 1500 ? "●●●●●" : reputation >= 900 ? "●●●●○" : reputation >= 450 ? "●●●○○" : reputation >= 150 ? "●●○○○" : "●○○○○";
    }

    /// <summary>Total reputation from side jobs (per machine).</summary>
    public static class Reputation
    {
        private const string Key = "btc.reputation";
        public static int Value
        {
            get => PlayerPrefs.GetInt(Key, 0);
            set { PlayerPrefs.SetInt(Key, Mathf.Max(0, value)); PlayerPrefs.Save(); }
        }
    }
}
