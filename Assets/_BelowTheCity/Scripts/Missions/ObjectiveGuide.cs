using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>
    /// Some objectives need several small actions (take the cell, pull the lever, plug it in). A guide names the next
    /// one and where it is; the objective itself does not change. HUD text and marker both come from here.
    /// </summary>
    public abstract class ObjectiveGuide : MonoBehaviour
    {
        private static readonly List<ObjectiveGuide> All = new List<ObjectiveGuide>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => All.Clear();

        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        /// <summary>False = use the objective's own text and marker.</summary>
        protected abstract bool TryGetStep(string objectiveId, out string text, out Vector3 marker);

        public static bool TryGet(string objectiveId, out string text, out Vector3 marker)
        {
            foreach (var g in All)
                if (g.TryGetStep(objectiveId, out text, out marker)) return true;
            text = null;
            marker = default;
            return false;
        }
    }
}
