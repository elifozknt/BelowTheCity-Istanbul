using BelowTheCity.Core;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 16: the trace of light Kerem left on the roofs. It runs a fixed row of points and waits at each one until the
    /// player is close, so it always leads the way. A scripted path, no AI.
    /// </summary>
    public sealed class KeremTrace : MonoBehaviour
    {
        [SerializeField] private Transform ghost;
        [SerializeField] private Transform[] points = new Transform[0];
        [SerializeField, Min(0.1f)] private float speed = 7f;
        [SerializeField, Min(1f)] private float followDistance = 11f;
        [SerializeField, Min(1f)] private float startDistance = 28f;
        [SerializeField, Min(0f)] private float jumpHeight = 2.2f;

        private static readonly int Speed = Animator.StringToHash("Speed");
        private Animator animator;
        private int index;
        private float step = 1f;
        private bool started;

        private bool Needed => CityBlackout.Active && !WorldStateManager.Instance.HasFlag(CityDistricts.FlagOf(CityDistrict.Galata));

        private void Awake()
        {
            animator = ghost.GetComponentInChildren<Animator>(true);
            ghost.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (WorldStateManager.Instance == null || points.Length < 2 || !PlayerLocator.Exists) return;
            bool show = Needed;
            if (ghost.gameObject.activeSelf != show) { ghost.gameObject.SetActive(show); index = 0; step = 1f; started = false; ghost.position = points[0].position; }
            if (!show) return;

            Vector3 player = PlayerLocator.Position;
            if (!started)
            {
                Vector3 flat = player - points[0].position;
                flat.y = 0f;
                if (flat.magnitude > startDistance) return;
                started = true;
                GameNotifications.Toast("Çatıda bir ışık koşuyor... Kancayla (Z) çık ve onu izle.");
            }

            bool moving = step < 1f;
            if (moving)
            {
                Vector3 a = points[index - 1].position, b = points[index].position;
                step = Mathf.Min(1f, step + speed * Time.deltaTime / Mathf.Max(0.1f, Vector3.Distance(a, b)));
                ghost.position = Arc(a, b, step, jumpHeight);
                Vector3 d = b - a;
                d.y = 0f;
                if (d.sqrMagnitude > 0.01f) ghost.rotation = Quaternion.LookRotation(d);
            }
            else if (index < points.Length - 1 && Vector3.Distance(player, ghost.position) < followDistance) { index++; step = 0f; }
            if (animator != null && animator.isActiveAndEnabled) animator.SetFloat(Speed, moving ? speed : 0f);
        }

        /// <summary>A jump between two points: straight line plus a parabola. Unit-tested.</summary>
        public static Vector3 Arc(Vector3 a, Vector3 b, float t, float height) =>
            Vector3.Lerp(a, b, t) + Vector3.up * (4f * height * t * (1f - t));
    }
}
