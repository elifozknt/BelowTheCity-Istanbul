using BelowTheCity.Core;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>
    /// On-screen objective marker with distance. Sticks to the screen edge when the target
    /// is off-screen or behind the camera. Distance text refreshes 5 times per second.
    /// </summary>
    public sealed class ObjectiveMarkerHUD : MonoBehaviour
    {
        [SerializeField] private RectTransform marker;
        [SerializeField] private TMP_Text distanceLabel;
        [SerializeField] private RectTransform canvasRect;
        [SerializeField, Min(0f)] private float edgePadding = 60f;

        private Camera cachedCamera;
        private float textTimer;

        private void LateUpdate()
        {
            var mm = MissionManager.Instance;
            if (mm == null || !mm.TryGetMarkerPosition(out var target) || !PlayerLocator.Exists)
            {
                if (marker.gameObject.activeSelf) marker.gameObject.SetActive(false);
                return;
            }
            if (!marker.gameObject.activeSelf) marker.gameObject.SetActive(true);
            if (cachedCamera == null) { cachedCamera = Camera.main; if (cachedCamera == null) return; }

            Vector3 sp = cachedCamera.WorldToScreenPoint(target);
            bool behind = sp.z < 0f;
            if (behind) sp = -sp; // mirror so the arrow points the right way

            float scale = canvasRect.rect.width / Screen.width;
            Vector2 half = canvasRect.rect.size * 0.5f;
            Vector2 local = new Vector2(sp.x * scale, sp.y * scale) - half;

            Vector2 limit = half - Vector2.one * edgePadding;
            bool offscreen = behind || Mathf.Abs(local.x) > limit.x || Mathf.Abs(local.y) > limit.y;
            if (offscreen)
            {
                float k = Mathf.Min(limit.x / Mathf.Max(0.001f, Mathf.Abs(local.x)), limit.y / Mathf.Max(0.001f, Mathf.Abs(local.y)));
                local *= Mathf.Min(1f, k);
            }
            marker.anchoredPosition = local;

            textTimer -= Time.unscaledDeltaTime;
            if (textTimer > 0f) return;
            textTimer = 0.2f;
            Vector3 from = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position : PlayerLocator.Position;
            distanceLabel.text = $"{Mathf.RoundToInt(Vector3.Distance(from, target))} m";
        }
    }
}
