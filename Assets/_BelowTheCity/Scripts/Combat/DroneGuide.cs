using BelowTheCity.Core;
using BelowTheCity.Missions;
using BelowTheCity.Vehicles;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>Chapter 2: far from the drone on foot -> take a car; close or driving -> shoot it.</summary>
    [RequireComponent(typeof(SignalDrone))]
    public sealed class DroneGuide : ObjectiveGuide
    {
        private const float NearOnFoot = 35f, FarOnFoot = 50f;
        private SignalDrone drone;
        private bool far;

        private void Awake() => drone = GetComponent<SignalDrone>();

        /// <summary>With hysteresis, so the text does not flicker at the border (pure, unit-tested).</summary>
        public static bool NeedsCar(bool needed, float distance) => needed ? distance > NearOnFoot : distance > FarOnFoot;

        protected override bool TryGetStep(string objectiveId, out string text, out Vector3 marker)
        {
            text = null;
            marker = transform.position;
            // "drone_core" after a restart: the drone flies again
            if ((objectiveId != "drone_down" && objectiveId != "drone_core") || drone == null || drone.Down || !PlayerLocator.Exists) return false;
            if (PlayerLocator.IsDriving) { text = "Dronu kovala, sol tıkla vur"; return true; }

            far = NeedsCar(far, Vector3.Distance(PlayerLocator.Position, transform.position));
            if (far && Vehicle.TryFindNearestFree(PlayerLocator.Position, out var car))
            {
                text = "Dron uzaklaşıyor: bir araca bin (F)";
                marker = car.transform.position + Vector3.up * 2.5f;
                return true;
            }
            text = "Dronu vur (sağ tık: nişan, sol tık: ateş)";
            return true;
        }
    }
}
