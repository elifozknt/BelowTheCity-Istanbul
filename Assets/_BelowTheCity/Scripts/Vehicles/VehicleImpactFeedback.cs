using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>Crash feedback for a driven vehicle: metal impact sound + camera shake scaled by impact speed.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleImpactFeedback : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float minImpactSpeed = 6f;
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
            Sfx.Play(SoundId.Impact, point, 0.5f + 0.5f * k);
            if (controller == null || controller.IsDriven) CameraShake.Shake(point, 0.25f + 0.75f * k);
        }
    }
}
