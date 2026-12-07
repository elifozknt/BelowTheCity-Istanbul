using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>Copies a WheelCollider's pose (suspension travel, spin, steer) to the wheel mesh.</summary>
    public sealed class WheelVisual : MonoBehaviour
    {
        [SerializeField] private WheelCollider wheel;
        [Tooltip("Extra local rotation if the mesh's axis is not aligned (e.g. Unity cylinder = (0,0,90)).")]
        [SerializeField] private Vector3 meshRotationOffset = new Vector3(0f, 0f, 90f);

        private Quaternion offset;

        private void Awake() => offset = Quaternion.Euler(meshRotationOffset);

        private void LateUpdate()
        {
            if (wheel == null) return;
            wheel.GetWorldPose(out Vector3 pos, out Quaternion rot);
            transform.SetPositionAndRotation(pos, rot * offset);
        }
    }
}
