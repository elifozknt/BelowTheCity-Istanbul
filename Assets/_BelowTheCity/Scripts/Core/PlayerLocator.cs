using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Core
{
    /// <summary>
    /// One place to find the player (and the vehicle being driven) without Find calls.
    /// The player registers itself in OnEnable.
    /// </summary>
    public static class PlayerLocator
    {
        public static Transform Player { get; private set; }
        public static IDrivable Vehicle { get; set; }

        public static bool Exists => Player != null;
        /// <summary>1 = normal; lower while sneaking (robots' view distance is multiplied by it).</summary>
        public static float Visibility { get; set; } = 1f;
        public static bool IsDriving => Vehicle != null && (Vehicle as Component) != null;
        public static Vector3 Position => Player != null ? Player.position : Vector3.zero;
        public static Transform VehicleTransform => IsDriving ? ((Component)Vehicle).transform : null;

        public static void Register(Transform player) => Player = player;

        public static void Unregister(Transform player)
        {
            if (Player != player) return;
            Player = null;
            Vehicle = null;
        }

        /// <summary>True if the collider belongs to the player, or to the vehicle the player is driving.</summary>
        public static bool IsPlayerCollider(Collider c, out bool inVehicle)
        {
            inVehicle = false;
            if (c == null || Player == null) return false;
            if (c.transform == Player || c.transform.IsChildOf(Player)) return true;

            var vehicle = VehicleTransform;
            if (vehicle != null && (c.transform == vehicle || c.transform.IsChildOf(vehicle)))
            {
                inVehicle = true;
                return true;
            }
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Player = null;
            Vehicle = null;
            Visibility = 1f;
        }
    }
}
