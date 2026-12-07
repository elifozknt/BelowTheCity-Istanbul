using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>Reports ReachLocation when the player (on foot or driving) is inside this trigger.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class MissionTriggerZone : MonoBehaviour
    {
        [SerializeField] private string zoneId;
        [Tooltip("Re-report every N seconds while inside (objective may become active while standing here).")]
        [SerializeField, Min(0.1f)] private float stayInterval = 0.5f;

        private float nextReport;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other) => TryReport(other, force: true);
        private void OnTriggerStay(Collider other) => TryReport(other, force: false);

        private void TryReport(Collider other, bool force)
        {
            if (!force && Time.time < nextReport) return;
            if (!PlayerLocator.IsPlayerCollider(other, out bool inVehicle)) return;
            nextReport = Time.time + stayInterval;
            MissionEvents.Report(ObjectiveType.ReachLocation, zoneId, inVehicle);
        }

        private void OnDrawGizmos()
        {
            var box = GetComponent<BoxCollider>();
            if (box == null) return;
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.25f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
        }
    }
}
