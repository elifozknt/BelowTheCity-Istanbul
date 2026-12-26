using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: the courier's torch (N). Points where the camera looks and switches itself on when the city goes dark.</summary>
    public sealed class Flashlight : MonoBehaviour
    {
        [SerializeField] private Light beam;
        [SerializeField] private InputAction key = new InputAction("Fener", InputActionType.Button, "<Keyboard>/n");
        [SerializeField, Min(1f)] private float readDistance = 11f;

        private static Flashlight current;
        private bool on, wasDark;
        private float fullIntensity;

        public static bool IsOn => current != null && current.on && current.beam.enabled;

        private void OnEnable()
        {
            current = this;
            if (fullIntensity <= 0f) fullIntensity = beam.intensity;
            key.performed += Toggle;
            key.Enable();
            beam.enabled = false;
        }

        private void OnDisable()
        {
            key.performed -= Toggle;
            key.Disable();
            if (current == this) current = null;
        }

        private void Toggle(InputAction.CallbackContext _)
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            on = !on;
            Sfx.Play2D(SoundId.UIClick);
        }

        private void LateUpdate()
        {
            if (CityBlackout.Active != wasDark) { wasDark = CityBlackout.Active; on = wasDark; }
            beam.enabled = on && !PlayerLocator.IsDriving;
            var cam = Camera.main;
            if (!beam.enabled || cam == null) return;
            Vector3 aim = cam.transform.forward;
            // held in front of the body on the side the camera looks at, so it never lights the courier's own back
            Vector3 ahead = Vector3.ProjectOnPlane(aim, Vector3.up).normalized;
            Vector3 hand = transform.position + Vector3.up * 1.5f;
            beam.transform.SetPositionAndRotation(hand + ahead * 0.55f, cam.transform.rotation);
            // weaker on something close (no white blinding spot), full power into the distance
            float distance = Physics.Raycast(hand, aim, out var hit, 10f, ~0, QueryTriggerInteraction.Ignore) && hit.transform.root != transform.root ? hit.distance : 10f;
            beam.intensity = Mathf.Lerp(beam.intensity, fullIntensity * Dim(distance), 10f * Time.deltaTime);
        }

        /// <summary>Share of the full brightness for a surface this far away. Pure, unit-tested.</summary>
        public static float Dim(float distance) => Mathf.Lerp(0.03f, 1f, Mathf.Pow(Mathf.Clamp01(distance / 10f), 2f));

        /// <summary>Does the torch shine on this point?</summary>
        public static bool Shows(Vector3 point) =>
            IsOn && InCone(current.beam.transform.position, current.beam.transform.forward, point, current.readDistance, current.beam.spotAngle * 0.5f);

        /// <summary>Pure cone test, unit-tested.</summary>
        public static bool InCone(Vector3 from, Vector3 forward, Vector3 point, float range, float halfAngle)
        {
            Vector3 to = point - from;
            return to.sqrMagnitude <= range * range && Vector3.Angle(forward, to) <= halfAngle;
        }
    }
}
