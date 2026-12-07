using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>Named arrival point used by scene transitions (metro stairs etc.).</summary>
    public sealed class SpawnPoint : MonoBehaviour
    {
        private static readonly Dictionary<string, SpawnPoint> Registry = new Dictionary<string, SpawnPoint>();

        /// <summary>Set by SceneTransitionTrigger before loading; consumed by PlayerSpawner.</summary>
        public static string PendingId;

        [SerializeField] private string spawnId;
        public string SpawnId => spawnId;

        private void OnEnable()
        {
            if (!string.IsNullOrEmpty(spawnId)) Registry[spawnId] = this;
        }

        private void OnDisable()
        {
            if (!string.IsNullOrEmpty(spawnId) && Registry.TryGetValue(spawnId, out var s) && s == this) Registry.Remove(spawnId);
        }

        public static bool TryConsumePending(out SpawnPoint spawn)
        {
            spawn = null;
            if (string.IsNullOrEmpty(PendingId)) return false;
            bool found = Registry.TryGetValue(PendingId, out spawn) && spawn != null;
            PendingId = null;
            return found;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 1f, 0.9f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.9f, 0.45f);
            Gizmos.DrawRay(transform.position + Vector3.up * 0.9f, transform.forward);
        }
    }
}
