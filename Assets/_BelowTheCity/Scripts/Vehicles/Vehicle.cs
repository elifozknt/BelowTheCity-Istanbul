using System;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// IDrivable implementation: seat, camera target, exit points and occupancy.
    /// TryGetExitPose is student-owned (safe exit). Everything else is plumbing.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Vehicle : MonoBehaviour, IDrivable
    {
        [SerializeField] private VehicleController controller;
        [SerializeField] private Transform seatPoint;
        [SerializeField] private Transform cameraTarget;
        [Tooltip("Checked in order: driver side first.")]
        [SerializeField] private Transform[] exitPoints = Array.Empty<Transform>();

        [Header("Safe exit")]
        [SerializeField, Min(0f)] private float maxExitSpeedKmh = 8f;
        [Tooltip("Layers that block an exit point (buildings, other cars, props). Exclude Player.")]
        [SerializeField] private LayerMask exitBlockers = ~0;
        [SerializeField, Min(0.1f)] private float exitCapsuleRadius = 0.35f;
        [SerializeField, Min(0.5f)] private float exitCapsuleHeight = 1.8f;
        [Tooltip("Max drop from an exit point down to the ground (no exiting onto water/void).")]
        [SerializeField, Min(0.1f)] private float maxGroundDistance = 2.5f;

        public GameObject Driver { get; private set; }
        public bool IsOccupied => Driver != null;
        public Transform SeatPoint => seatPoint;
        public Transform CameraTarget => cameraTarget != null ? cameraTarget : transform;
        public float SpeedKmh => controller != null ? controller.SpeedKmh : 0f;
        public bool CanExitNow => SpeedKmh <= maxExitSpeedKmh;

        public event Action<GameObject> DriverEntered;
        public event Action DriverExited;

        public bool TryEnter(GameObject driver)
        {
            if (IsOccupied || driver == null) return false;
            Driver = driver;
            if (controller != null) controller.SetDriven(true, driver);
            DriverEntered?.Invoke(driver);
            return true;
        }

        public void Exit()
        {
            if (!IsOccupied) return;
            Driver = null;
            if (controller != null) controller.SetDriven(false, null);
            DriverExited?.Invoke();
        }

        // =====================================================================
        // TODO(STUDENT) E — Safe exit (Guide §3.3)
        // For each exit point in order:
        //   1) bottom = p.position + Vector3.up * exitCapsuleRadius;
        //      top    = p.position + Vector3.up * (exitCapsuleHeight - exitCapsuleRadius);
        //      if Physics.CheckCapsule(bottom, top, exitCapsuleRadius, exitBlockers,
        //                              QueryTriggerInteraction.Ignore) -> blocked, continue
        //   2) Physics.Raycast(p.position + Vector3.up, Vector3.down, out hit,
        //                      maxGroundDistance + 1f, exitBlockers, Ignore) must hit,
        //      and hit.collider must NOT be on the "Water" layer -> else continue
        //   3) position = hit.point; yaw = transform.eulerAngles.y; return true;
        // If none is free: return false (the player stays in the car, show a HUD hint in PART 2).
        // The placeholder below ignores obstacles: replace it.
        // =====================================================================
        public bool TryGetExitPose(out Vector3 position, out float yaw)
        {
            yaw = transform.eulerAngles.y;
            if (exitPoints.Length > 0 && exitPoints[0] != null)
            {
                position = exitPoints[0].position;
                return true;
            }
            position = transform.position + transform.right * -2f;
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 1f, 0.6f, 0.6f);
            foreach (var p in exitPoints)
            {
                if (p == null) continue;
                Gizmos.DrawWireSphere(p.position + Vector3.up * exitCapsuleRadius, exitCapsuleRadius);
                Gizmos.DrawWireSphere(p.position + Vector3.up * (exitCapsuleHeight - exitCapsuleRadius), exitCapsuleRadius);
                Gizmos.DrawLine(p.position + Vector3.up, p.position + Vector3.down * maxGroundDistance);
            }
        }
    }
}
