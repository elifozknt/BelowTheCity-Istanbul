using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>Crash feedback: bump/crash sound (PART 6: car-specific sounds) + camera shake scaled by impact speed.
    /// Visible dents, sparks and smoke are VehicleDamage's job.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleImpactFeedback : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float minImpactSpeed = 3.5f;
        [Tooltip("Below this strength (0..1) a light bump sound plays instead of the full crash.")]
        [SerializeField, Range(0f, 1f)] private float crashThreshold = 0.3f;
        [SerializeField, Min(1f)] private float maxImpactSpeed = 25f;
        [SerializeField, Min(0f)] private float cooldown = 0.4f;

        private VehicleController controller;
        private float lastTime = -10f;

        private void Awake() => controller = GetComponent<VehicleController>();

        private void OnCollisionEnter(Collision collision)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed < minImpactSpeed || Time.time - lastTime < cooldown) return;
            lastTime = Time.time;
            float k = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, speed);
            Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
            Sfx.Play(SoundFor(k, crashThreshold), point, 0.55f + 0.45f * k);
            if (controller == null || controller.IsDriven) CameraShake.Shake(point, 0.2f + 0.8f * k);
        }

        public static SoundId SoundFor(float strength, float crashThreshold) =>
            strength < crashThreshold ? SoundId.CarBump : SoundId.CarCrash;
    }
}
