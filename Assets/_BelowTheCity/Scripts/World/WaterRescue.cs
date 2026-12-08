using BelowTheCity.Core;
using BelowTheCity.Player;
using BelowTheCity.Vehicles;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// PART 6: a thin trigger just under the sea surface. A car (or the courier) that ends up in the Bosphorus
    /// is put back at the nearest rescue point on land instead of being stuck in the water.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class WaterRescue : MonoBehaviour
    {
        [SerializeField] private Transform[] rescuePoints = new Transform[0];

        public int Rescues { get; private set; }

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            var target = Nearest(rescuePoints, other.transform.position);
            if (target == null) return;

            var rb = other.attachedRigidbody;
            if (rb != null && rb.TryGetComponent<Vehicle>(out _))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.position = target.position + Vector3.up * 0.6f;
                rb.rotation = target.rotation;
                rb.transform.SetPositionAndRotation(rb.position, rb.rotation);
                if (rb.TryGetComponent<VehicleDamage>(out var damage)) damage.ApplyHit(rb.position + rb.transform.forward * 2f, 0.3f);
                Rescues++;
                GameNotifications.Toast("Araç Boğaz'dan çıkarıldı!");
                return;
            }

            var player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.Teleport(target.position, target.rotation);
                Rescues++;
                GameNotifications.Toast("Sudan çıkarıldın!");
            }
        }

        /// <summary>Closest point (pure, EditMode-testable). Null when the list is empty.</summary>
        public static Transform Nearest(Transform[] points, Vector3 from)
        {
            Transform best = null;
            float bestD = float.MaxValue;
            foreach (var p in points)
            {
                if (p == null) continue;
                float d = (p.position - from).sqrMagnitude;
                if (d < bestD) { bestD = d; best = p; }
            }
            return best;
        }
    }
}
