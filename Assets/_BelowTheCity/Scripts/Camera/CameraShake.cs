using BelowTheCity.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace BelowTheCity.CameraSystem
{
    /// <summary>
    /// Short, readable camera shakes through Cinemachine Impulse (the CM cameras carry a CinemachineImpulseListener).
    /// Strength falls off with distance from the listener; the player can turn shakes off in Settings.
    /// </summary>
    public static class CameraShake
    {
        private static CinemachineImpulseSource source;

        /// <param name="force">0.2 = light thud, 0.5 = hard landing / crash, 1+ = explosion-like event.</param>
        public static void Shake(Vector3 position, float force, float range = 40f)
        {
            if (!GameSettings.CameraShake || force <= 0f) return;
            var cam = Camera.main;
            if (cam != null)
            {
                float d = Vector3.Distance(cam.transform.position, position);
                force *= Mathf.Clamp01(1f - d / Mathf.Max(1f, range));
                if (force <= 0.01f) return;
            }
            var s = Source();
            if (s != null) s.GenerateImpulseWithForce(force);
        }

        private static CinemachineImpulseSource Source()
        {
            if (source != null) return source;
            var go = new GameObject("CameraShake (Impulse Source)");
            source = go.AddComponent<CinemachineImpulseSource>();
            var def = source.ImpulseDefinition;
            def.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump;
            def.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            def.ImpulseDuration = 0.35f;
            source.DefaultVelocity = new Vector3(0.15f, -0.35f, 0f);
            return source; // belongs to the current scene, recreated after a scene change
        }
    }
}
