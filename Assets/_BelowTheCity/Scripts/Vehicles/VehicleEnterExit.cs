using System;
using BelowTheCity.Input;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// On the player: finds the nearest vehicle and handles the Enter/Exit buttons.
    ///
    /// STUDENT-OWNED GAMEPLAY CODE — Docs/STUDENT_GUIDE_PART1.md §3.
    /// Mode switching (camera, input map, hiding the player) is already done by DriverModeSwitcher.
    /// </summary>
    public sealed class VehicleEnterExit : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private DriverModeSwitcher modeSwitcher;
        [SerializeField, Min(0.5f)] private float searchRadius = 3f;
        [SerializeField] private LayerMask vehicleLayers;

        private readonly Collider[] overlapBuffer = new Collider[8];
        private IDrivable nearest;

        /// <summary>The vehicle currently driven, or null.</summary>
        public IDrivable CurrentVehicle { get; private set; }

        /// <summary>For the PART 2 world-space "F - Sür" prompt.</summary>
        public IDrivable NearestVehicle => nearest;
        public event Action<IDrivable> NearestVehicleChanged;

        private void OnEnable()
        {
            if (input == null) return;
            input.EnterVehiclePressed += TryEnter;
            input.ExitVehiclePressed += TryExit;
        }

        private void OnDisable()
        {
            if (input == null) return;
            input.EnterVehiclePressed -= TryEnter;
            input.ExitVehiclePressed -= TryExit;
        }

        private void Update()
        {
            var found = CurrentVehicle == null ? FindNearestVehicle() : null;
            if (!ReferenceEquals(found, nearest))
            {
                nearest = found;
                NearestVehicleChanged?.Invoke(nearest);
            }
        }

        // =====================================================================
        // TODO(STUDENT) F — Find the nearest free vehicle (Guide §3.1)
        //   int count = Physics.OverlapSphereNonAlloc(transform.position, searchRadius,
        //                   overlapBuffer, vehicleLayers, QueryTriggerInteraction.Ignore);
        //   for i < count: var d = overlapBuffer[i].GetComponentInParent<IDrivable>();
        //       skip null / d.IsOccupied; keep the one with the smallest sqr distance
        //       to (d as Component).transform.position.
        //   return best (or null).
        // =====================================================================
        private IDrivable FindNearestVehicle()
        {
            return null;
        }

        // =====================================================================
        // TODO(STUDENT) G — Enter (Guide §3.2)
        //   if CurrentVehicle != null || nearest == null -> return
        //   if !nearest.TryEnter(gameObject) -> return
        //   CurrentVehicle = nearest;  modeSwitcher.EnterDrivingMode(CurrentVehicle);
        // =====================================================================
        private void TryEnter()
        {
        }

        // =====================================================================
        // TODO(STUDENT) H — Exit (Guide §3.3)
        //   if CurrentVehicle == null -> return
        //   if !CurrentVehicle.CanExitNow -> return          (too fast: PART 2 shows a hint)
        //   if !CurrentVehicle.TryGetExitPose(out pos, out yaw) -> return
        //   CurrentVehicle.Exit();  modeSwitcher.ExitDrivingMode(pos, yaw);  CurrentVehicle = null;
        // =====================================================================
        private void TryExit()
        {
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, searchRadius);
        }
    }
}
