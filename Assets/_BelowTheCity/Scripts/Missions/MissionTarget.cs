using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>Named world position for GPS / markers (the van, a zone, an NPC, a door).</summary>
    public sealed class MissionTarget : MonoBehaviour
    {
        private static readonly Dictionary<string, MissionTarget> Registry = new Dictionary<string, MissionTarget>();

        [SerializeField] private string targetId;
        [SerializeField] private Vector3 markerOffset = new Vector3(0f, 1f, 0f);

        public string TargetId => targetId;
        public Vector3 MarkerPosition => transform.position + markerOffset;

        private void OnEnable()
        {
            if (!string.IsNullOrEmpty(targetId)) Registry[targetId] = this;
        }

        private void OnDisable()
        {
            if (!string.IsNullOrEmpty(targetId) && Registry.TryGetValue(targetId, out var t) && t == this)
                Registry.Remove(targetId);
        }

        public static bool TryGet(string id, out MissionTarget target)
        {
            target = null;
            return !string.IsNullOrEmpty(id) && Registry.TryGetValue(id, out target) && target != null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.1f);
            Gizmos.DrawWireSphere(MarkerPosition, 0.6f);
        }
    }
}
