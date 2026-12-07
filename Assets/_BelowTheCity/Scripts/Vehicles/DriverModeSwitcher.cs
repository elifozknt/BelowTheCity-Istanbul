using BelowTheCity.CameraSystem;
using BelowTheCity.Events;
using BelowTheCity.Input;
using BelowTheCity.Interfaces;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// Plumbing for on-foot &lt;-&gt; driving: components, parenting, input map, camera, HUD event.
    /// Gameplay decisions (when/where) live in VehicleEnterExit.
    /// </summary>
    public sealed class DriverModeSwitcher : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private CameraModeSwitcher cameras;
        [Tooltip("Visual root hidden while driving (mesh, shadow).")]
        [SerializeField] private GameObject visualRoot;
        [SerializeField] private BoolEventChannelSO drivingChannel;

        public bool IsDriving { get; private set; }

        public void EnterDrivingMode(IDrivable vehicle)
        {
            if (vehicle == null || IsDriving) return;
            IsDriving = true;

            player.SetControlEnabled(false);
            characterController.enabled = false;

            Transform seat = vehicle.SeatPoint != null ? vehicle.SeatPoint : (vehicle as Component)?.transform;
            transform.SetParent(seat, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            if (visualRoot != null) visualRoot.SetActive(false);

            input.SetMode(ControlMode.Driving);
            if (cameras != null) cameras.SetVehicle(vehicle.CameraTarget);
            if (drivingChannel != null) drivingChannel.Raise(true);
        }

        public void ExitDrivingMode(Vector3 position, float yaw)
        {
            if (!IsDriving) return;
            IsDriving = false;

            transform.SetParent(null, true);
            if (visualRoot != null) visualRoot.SetActive(true);

            player.Teleport(position, Quaternion.Euler(0f, yaw, 0f));
            characterController.enabled = true;
            player.SetControlEnabled(true);

            input.SetMode(ControlMode.OnFoot);
            if (cameras != null) cameras.SetOnFoot();
            if (drivingChannel != null) drivingChannel.Raise(false);
        }
    }
}
