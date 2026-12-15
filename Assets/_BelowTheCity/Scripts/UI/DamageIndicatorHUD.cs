using BelowTheCity.Player;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>PART 9: red marks around the crosshair pointing to whoever just shot you (fade in 1.2 s).</summary>
    public sealed class DamageIndicatorHUD : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private RectTransform[] pivots = new RectTransform[0];   // each has one red bar child at +Y
        [SerializeField] private Graphic[] bars = new Graphic[0];
        [SerializeField, Min(0.1f)] private float fadeTime = 1.2f;

        private readonly Vector3[] from = new Vector3[4];
        private readonly float[] until = new float[4];
        private int next;

        private void OnEnable() { if (health != null) health.DamagedFrom += OnDamaged; }
        private void OnDisable() { if (health != null) health.DamagedFrom -= OnDamaged; }

        private void OnDamaged(Vector3 source)
        {
            if (pivots.Length == 0) return;
            int i = next++ % Mathf.Min(pivots.Length, from.Length);
            from[i] = source;
            until[i] = Time.unscaledTime + fadeTime;
        }

        /// <summary>Screen angle (degrees, clockwise from up) of a world point around the camera. Unit-tested.</summary>
        public static float ScreenAngle(Vector3 camForward, Vector3 camPos, Vector3 source)
        {
            Vector3 f = Vector3.ProjectOnPlane(camForward, Vector3.up);
            Vector3 d = Vector3.ProjectOnPlane(source - camPos, Vector3.up);
            if (f.sqrMagnitude < 1e-6f || d.sqrMagnitude < 1e-6f) return 0f;
            return Vector3.SignedAngle(f, d, Vector3.up);
        }

        private void Update()
        {
            var cam = Camera.main;
            for (int i = 0; i < pivots.Length && i < bars.Length && i < from.Length; i++)
            {
                float left = until[i] - Time.unscaledTime;
                bool on = left > 0f && cam != null;
                if (bars[i].enabled != on) bars[i].enabled = on;
                if (!on) continue;
                pivots[i].localRotation = Quaternion.Euler(0f, 0f, -ScreenAngle(cam.transform.forward, cam.transform.position, from[i]));
                var c = bars[i].color;
                c.a = Mathf.Clamp01(left / fadeTime) * 0.85f;
                bars[i].color = c;
            }
        }
    }
}
