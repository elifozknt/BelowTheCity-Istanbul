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
        [Header("Visible driver")]
        [Tooltip("Keep the character visible in the seat (seated animation) instead of hiding it.")]
        [SerializeField] private bool showDriverInVehicle = true;
        [SerializeField] private PlayerAnimatorBridge animatorBridge;
        [Tooltip("Local offset of the visual while seated, so the pelvis rests on the seat point.")]
        [SerializeField] private Vector3 seatedVisualOffset = new Vector3(0f, -0.55f, -0.05f);

        private Vector3 visualRestPosition;

        public bool IsDriving { get; private set; }

        /// <summary>A new scene starts on foot. The channel keeps its last value, so restarting while driving left the speedometer on screen.</summary>
        private void Awake()
        {
            if (drivingChannel != null) drivingChannel.Raise(false);
        }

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
            if (visualRoot != null)
            {
                if (showDriverInVehicle)
                {
                    visualRestPosition = visualRoot.transform.localPosition;
                    visualRoot.transform.localPosition = seatedVisualOffset;
                    if (animatorBridge != null) animatorBridge.SetDriving(true);
                }
                else visualRoot.SetActive(false);
            }

            input.SetMode(ControlMode.Driving);
            if (cameras != null) cameras.SetVehicle(vehicle.CameraTarget);
            if (drivingChannel != null) drivingChannel.Raise(true);
        }

        public void ExitDrivingMode(Vector3 position, float yaw)
        {
            if (!IsDriving) return;
            IsDriving = false;

            transform.SetParent(null, true);
            if (visualRoot != null)
            {
                visualRoot.SetActive(true);
                if (showDriverInVehicle)
                {
                    visualRoot.transform.localPosition = visualRestPosition;
                    if (animatorBridge != null) animatorBridge.SetDriving(false);
                }
            }

            player.Teleport(position, Quaternion.Euler(0f, yaw, 0f));
            characterController.enabled = true;
            player.SetControlEnabled(true);

            input.SetMode(ControlMode.OnFoot);
            if (cameras != null) cameras.SetOnFoot();
            if (drivingChannel != null) drivingChannel.Raise(false);
        }
    }
}
