using Unity.Cinemachine;
using UnityEngine;

namespace BelowTheCity.CameraSystem
{
    public enum CameraMode { OnFoot, Vehicle }

    /// <summary>
    /// Switches between the on-foot and vehicle Cinemachine cameras by activating one GameObject.
    /// The CinemachineBrain blends between them (Default Blend on the Brain, ~0.6 s EaseInOut).
    /// </summary>
    public sealed class CameraModeSwitcher : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera onFootCamera;
        [SerializeField] private CinemachineCamera vehicleCamera;

        public CameraMode Mode { get; private set; }

        private void Awake() => SetOnFoot();

        public void SetOnFoot()
        {
            Mode = CameraMode.OnFoot;
            if (vehicleCamera != null) vehicleCamera.gameObject.SetActive(false);
            if (onFootCamera != null) onFootCamera.gameObject.SetActive(true);
        }

        public void SetVehicle(Transform target)
        {
            if (vehicleCamera == null) return;
            Mode = CameraMode.Vehicle;
            var look = vehicleCamera.GetComponent<VehicleCameraLook>();
            if (look != null && look.Pivot != null)
            {
                look.SetTarget(target);
                target = look.Pivot;   // turns with the car AND the mouse
            }
            vehicleCamera.Follow = target;
            vehicleCamera.LookAt = target;
            if (onFootCamera != null) onFootCamera.gameObject.SetActive(false);
            vehicleCamera.gameObject.SetActive(true);
        }
    }
}
