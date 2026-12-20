using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Tall light pillar at the current objective, visible across the city (lighting guides the player).
    /// Also carries the objective's map icon.
    /// </summary>
    public sealed class ObjectiveBeacon : MonoBehaviour
    {
        [SerializeField] private GameObject visual;
        [SerializeField] private Transform pulse;
        [Tooltip("Hidden close by: the pillar is for finding the place, up close it only blinds.")]
        [SerializeField] private GameObject beam;
        [SerializeField] private Light glow;
        [SerializeField, Min(0f)] private float beamMinDistance = 14f;
        [SerializeField] private Vector3 offset = new Vector3(0f, -1f, 0f);
        [SerializeField, Min(0f)] private float pulseSpeed = 2f;

        private void LateUpdate()
        {
            var mm = MissionManager.Instance;
            Vector3 position = default;
            bool has = mm != null && mm.TryGetMarkerPosition(out position);
            if (visual.activeSelf != has) visual.SetActive(has);
            if (!has) return;

            transform.position = position + offset;
            if (beam != null && BelowTheCity.Core.PlayerLocator.Exists)
            {
                Vector3 to = position - BelowTheCity.Core.PlayerLocator.Position;
                to.y = 0f;
                // 2 m of slack so it does not flicker at the edge
                bool far = to.magnitude > beamMinDistance + (beam.activeSelf ? -1f : 1f);
                if (beam.activeSelf != far) beam.SetActive(far);
                if (glow != null && glow.enabled != far) glow.enabled = far;
            }
            if (pulse != null)
            {
                float s = 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.25f;
                pulse.localScale = new Vector3(s, pulse.localScale.y, s);
            }
        }
    }
}
