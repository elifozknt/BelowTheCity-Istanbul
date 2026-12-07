using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>Per-vehicle tuning (rubric: data in ScriptableObjects, tunable from the Inspector).</summary>
    [CreateAssetMenu(menuName = "Below The City/Vehicles/Vehicle Settings", fileName = "SO_Vehicle")]
    public sealed class VehicleSettings : ScriptableObject
    {
        [Header("Engine & brakes (N·m per driven wheel)")]
        [Min(0f)] public float motorTorque = 1200f;
        [Min(0f)] public float brakeTorque = 3000f;
        [Min(0f)] public float handbrakeTorque = 6000f;
        [Tooltip("Brake applied automatically when nobody is driving or throttle is released.")]
        [Min(0f)] public float idleBrakeTorque = 150f;

        [Header("Speed limits (km/h)")]
        [Min(1f)] public float maxForwardSpeedKmh = 110f;
        [Min(1f)] public float maxReverseSpeedKmh = 25f;
        [Tooltip("Below this speed, pressing back switches from braking to reversing.")]
        [Min(0f)] public float reverseSwitchSpeedKmh = 3f;

        [Header("Steering")]
        [Range(5f, 45f)] public float maxSteerAngle = 32f;
        [Tooltip("Steer angle at top speed = maxSteerAngle * this (stability).")]
        [Range(0.1f, 1f)] public float highSpeedSteerFactor = 0.4f;
        [Tooltip("Degrees per second the wheels turn toward the target angle.")]
        [Min(1f)] public float steerSpeed = 120f;

        [Header("Stability")]
        [Tooltip("Added to Rigidbody.centerOfMass. Lower = harder to roll.")]
        public Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0.1f);
        [Tooltip("Downforce N per (m/s). Keeps the car planted at speed.")]
        [Min(0f)] public float downforce = 40f;
    }
}
