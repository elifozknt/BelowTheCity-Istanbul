using System;
using BelowTheCity.AI;
using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>
    /// Footsteps and landings become noise events. Sprinting is loud, walking quiet,
    /// metal floors (NoiseSurface) louder. The HUD noise meter listens to NoiseMade.
    /// </summary>
    public sealed class PlayerNoiseEmitter : MonoBehaviour
    {
        [SerializeField] private PlayerController controller;
        [SerializeField, Min(0f)] private float walkRadius = 2.5f;
        [SerializeField, Min(0f)] private float sprintRadius = 9f;
        [SerializeField, Min(0f)] private float landingRadius = 7f;
        [SerializeField, Min(0.1f)] private float stepLength = 1.6f;
        [SerializeField] private LayerMask groundMask = ~0;

        private float travelled;

        /// <summary>Radius of the last noise (for a HUD meter).</summary>
        public event Action<float> NoiseMade;

        private void OnEnable()
        {
            if (controller != null) { controller.Landed += OnLanded; controller.Jumped += OnJumped; }
        }

        private void OnDisable()
        {
            if (controller != null) { controller.Landed -= OnLanded; controller.Jumped -= OnJumped; }
        }

        private void Update()
        {
            if (controller == null || !controller.IsGrounded) return;
            float speed = controller.PlanarSpeed;
            if (speed < 0.4f) { travelled = 0f; return; }

            travelled += speed * Time.deltaTime;
            if (travelled < stepLength) return;
            travelled = 0f;

            float radius = (controller.IsSprinting ? sprintRadius : walkRadius) * SurfaceLoudness();
            if (controller.IsCrouching && controller.Settings != null) radius *= controller.Settings.crouchNoise;
            Emit(radius, NoiseType.Footstep);
        }

        private void OnJumped() => BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Jump, transform.position);

        private void OnLanded() => Emit(landingRadius * SurfaceLoudness(), NoiseType.Landing);

        private void Emit(float radius, NoiseType type)
        {
            NoiseSystem.Emit(transform.position, radius, type, gameObject);
            NoiseMade?.Invoke(radius);
        }

        private float SurfaceLoudness()
        {
            if (!Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, out var hit, 1f, groundMask, QueryTriggerInteraction.Ignore))
                return 1f;
            var surface = hit.collider.GetComponentInParent<NoiseSurface>();
            return surface != null ? surface.Loudness : 1f;
        }
    }
}
