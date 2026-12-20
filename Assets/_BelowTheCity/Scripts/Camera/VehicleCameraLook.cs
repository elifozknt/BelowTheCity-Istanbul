using BelowTheCity.Core;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.CameraSystem
{
    /// <summary>
    /// Mouse look while driving. The vehicle camera follows a pivot that sits on the car: the pivot turns with the
    /// car (a little late, so bends feel smooth) plus whatever the player adds with the mouse / right stick.
    /// Leave the mouse alone while driving and the view returns behind the car.
    /// </summary>
    [DefaultExecutionOrder(-200)]   // before the CinemachineBrain
    public sealed class VehicleCameraLook : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform pivot;
        [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Min(0f)] private float gamepadSensitivity = 160f;
        [SerializeField] private Vector2 pitchRange = new Vector2(-12f, 38f);
        [Tooltip("Seconds without mouse movement before the view swings back behind the car.")]
        [SerializeField, Min(0f)] private float recenterDelay = 1.5f;
        [SerializeField, Min(0f)] private float recenterSpeed = 110f;
        [Tooltip("Only swings back while the car moves faster than this (m/s): you can look around when parked.")]
        [SerializeField, Min(0f)] private float recenterMinSpeed = 3f;
        [SerializeField, Min(0.01f)] private float followTime = 0.18f;

        private Transform target;
        private float carYaw, carYawVelocity, lookYaw, lookPitch, lastLook = -10f;
        private Vector3 lastPosition;

        public Transform Pivot => pivot;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            lookYaw = lookPitch = carYawVelocity = 0f;
            lastLook = -10f;
            if (target == null || pivot == null) return;
            carYaw = target.eulerAngles.y;
            lastPosition = target.position;
            pivot.SetPositionAndRotation(target.position, Quaternion.Euler(0f, carYaw, 0f));
        }

        /// <summary>Look offset after one step of swinging back behind the car (pure, unit-tested).</summary>
        public static float Recenter(float offset, float secondsSinceLook, float speed, float delay, float minSpeed, float degrees) =>
            secondsSinceLook < delay || speed < minSpeed ? offset : Mathf.MoveTowards(offset, 0f, degrees);

        private void LateUpdate()
        {
            if (target == null || pivot == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            if (input != null)
            {
                float scale = GameSettings.MouseSensitivity;
                Vector2 delta = input.Look * (input.LookIsMouse ? mouseSensitivity * scale : gamepadSensitivity * scale * dt);
                if (delta.sqrMagnitude > 0.0001f || input.DriveFireHeld) lastLook = Time.time;   // never swing away while shooting
                lookYaw = Mathf.DeltaAngle(0f, lookYaw + delta.x);
                lookPitch = Mathf.Clamp(lookPitch + (GameSettings.InvertY ? delta.y : -delta.y), pitchRange.x, pitchRange.y);
            }

            float speed = (target.position - lastPosition).magnitude / dt;
            lastPosition = target.position;
            float idle = Time.time - lastLook;
            lookYaw = Recenter(lookYaw, idle, speed, recenterDelay, recenterMinSpeed, recenterSpeed * dt);
            lookPitch = Recenter(lookPitch, idle, speed, recenterDelay, recenterMinSpeed, recenterSpeed * 0.3f * dt);

            carYaw = Mathf.SmoothDampAngle(carYaw, target.eulerAngles.y, ref carYawVelocity, followTime);
            pivot.SetPositionAndRotation(target.position, Quaternion.Euler(lookPitch, carYaw + lookYaw, 0f));
        }
    }
}
