using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>Hand-placed spots civilians like to walk to (sidewalks, promenade, plazas).</summary>
    public sealed class WanderPoint : MonoBehaviour
    {
        private static readonly List<WanderPoint> All = new List<WanderPoint>();

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        /// <summary>Random point within radius of center; false if none registered nearby.</summary>
        public static bool TryPickNear(Vector3 center, float radius, Vector3 exclude, out Vector3 point)
        {
            point = center;
            float r2 = radius * radius;
            int count = 0;
            // Reservoir sampling: uniform pick without allocating a temporary list.
            foreach (var wp in All)
            {
                Vector3 p = wp.transform.position;
                if ((p - center).sqrMagnitude > r2 || (p - exclude).sqrMagnitude < 4f) continue;
                count++;
                if (Random.Range(0, count) == 0) point = p;
            }
            return count > 0;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.6f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.1f, new Vector3(0.6f, 0.2f, 0.6f));
        }
    }
}
