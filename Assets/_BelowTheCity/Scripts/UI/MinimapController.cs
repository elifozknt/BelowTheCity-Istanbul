using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// Top-down orthographic camera -> RenderTexture -> round minimap (top-right) and full map (M).
    /// Map icons and the GPS line live on the "MinimapIcon" layer that only this camera sees.
    /// Fog is switched off while this camera renders so the map stays crisp.
    /// </summary>
    public sealed class MinimapController : MonoBehaviour
    {
        [SerializeField] private Camera mapCamera;
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private GameObject minimapRoot;
        [SerializeField] private GameObject fullMapRoot;
        [SerializeField, Min(5f)] private float minimapSize = 45f;
        [SerializeField, Min(5f)] private float fullMapSize = 115f;
        [Tooltip("Centre of the full map (whole district).")]
        [SerializeField] private Vector3 fullMapCenter = new Vector3(0f, 0f, -30f);
        [SerializeField] private bool rotateWithPlayer = true;
        [SerializeField, Min(10f)] private float height = 150f;

        [Header("PART 10: baked street map (MinimapBaker) + readability")]
        [SerializeField] private Texture2D bakedMap;
        [SerializeField] private Rect bakedArea;
        [SerializeField] private RawImage bakedMini;      // under the icon layer, 1.42x the mask so rotation never shows corners
        [SerializeField] private RawImage bakedFull;
        [SerializeField] private RectTransform northMarker;
        [SerializeField] private RectTransform edgeArrow;  // objective direction when it is off the minimap
        [SerializeField] private TMP_Text distanceText;
        [SerializeField, Min(5f)] private float drivingMinimapSize = 95f;

        private float currentSize;
        private const float Cover = 1.42f;

        public bool HasBakedMap => bakedMap != null;

        private bool fullMap;
        private bool fogWas;

        public bool IsFullMap => fullMap;

        private void OnEnable()
        {
            if (input != null) input.MapPressed += ToggleFullMap;
            RenderPipelineManager.beginCameraRendering += BeginCamera;
            RenderPipelineManager.endCameraRendering += EndCamera;
            if (bakedMap != null && mapCamera != null)
            {
                // the street picture comes from the bake: the camera only draws icons and the GPS line
                mapCamera.cullingMask = 1 << LayerMask.NameToLayer("MinimapIcon");
                mapCamera.clearFlags = CameraClearFlags.SolidColor;
                mapCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                mapCamera.allowHDR = false;   // an HDR buffer would drop the alpha channel
            }
            if (bakedMini != null) { bakedMini.texture = bakedMap; bakedMini.enabled = bakedMap != null; }
            if (bakedFull != null) { bakedFull.texture = bakedMap; bakedFull.enabled = bakedMap != null; }
            currentSize = minimapSize;
            Apply();
        }

        private void OnDisable()
        {
            if (input != null) input.MapPressed -= ToggleFullMap;
            RenderPipelineManager.beginCameraRendering -= BeginCamera;
            RenderPipelineManager.endCameraRendering -= EndCamera;
        }

        public void ToggleFullMap()
        {
            fullMap = !fullMap;
            Apply();
        }

        private void Apply()
        {
            if (minimapRoot != null) minimapRoot.SetActive(!fullMap);
            if (fullMapRoot != null) fullMapRoot.SetActive(fullMap);
            if (mapCamera != null) mapCamera.orthographicSize = fullMap ? fullMapSize : currentSize > 0f ? currentSize : minimapSize;
        }

        /// <summary>uvRect of a square world window (centre, half size) inside the baked area. Unit-tested.</summary>
        public static Rect UvFor(Rect area, Vector2 centerXZ, float half)
        {
            if (area.width <= 0f || area.height <= 0f) return new Rect(0f, 0f, 1f, 1f);
            return new Rect((centerXZ.x - half - area.xMin) / area.width, (centerXZ.y - half - area.yMin) / area.height,
                half * 2f / area.width, half * 2f / area.height);
        }

        /// <summary>World offset -> minimap position in units of the map radius (camera-up = +y). Unit-tested.</summary>
        public static Vector2 ToMap(Vector3 offset, float yawDeg, float orthoSize)
        {
            float r = yawDeg * Mathf.Deg2Rad;
            Vector2 fwd = new Vector2(Mathf.Sin(r), Mathf.Cos(r));
            Vector2 right = new Vector2(Mathf.Cos(r), -Mathf.Sin(r));
            Vector2 d = new Vector2(offset.x, offset.z);
            return new Vector2(Vector2.Dot(d, right), Vector2.Dot(d, fwd)) / Mathf.Max(0.01f, orthoSize);
        }

        private void LateUpdate()
        {
            if (mapCamera == null) return;
            mapCamera.enabled = fullMap || Time.frameCount % 2 == 0;   // PART 19: icons every second frame are enough, saves a whole camera pass
            Vector3 focus = fullMap || !PlayerLocator.Exists ? fullMapCenter : PlayerLocator.Position;
            mapCamera.transform.position = new Vector3(focus.x, height, focus.z);

            float yaw = 0f;
            if (!fullMap && rotateWithPlayer)
            {
                var cam = Camera.main;
                if (cam != null) yaw = cam.transform.eulerAngles.y;
            }
            mapCamera.transform.rotation = Quaternion.Euler(90f, yaw, 0f);

            // driving: zoom out smoothly so the next turns are visible
            if (!fullMap)
            {
                float want = PlayerLocator.IsDriving ? drivingMinimapSize : minimapSize;
                currentSize = Mathf.MoveTowards(currentSize, want, Time.unscaledDeltaTime * 40f);
                mapCamera.orthographicSize = currentSize;
            }

            if (bakedMap != null)
            {
                if (!fullMap && bakedMini != null)
                {
                    bakedMini.uvRect = UvFor(bakedArea, new Vector2(focus.x, focus.z), mapCamera.orthographicSize * Cover);
                    bakedMini.rectTransform.localEulerAngles = new Vector3(0f, 0f, yaw);
                }
                if (fullMap && bakedFull != null)
                    bakedFull.uvRect = UvFor(bakedArea, new Vector2(focus.x, focus.z), fullMapSize);
            }

            if (northMarker != null && !fullMap)
            {
                float r = yaw * Mathf.Deg2Rad;
                var parent = northMarker.parent as RectTransform;
                float radius = parent != null ? parent.rect.width * 0.5f - 4f : 140f;
                northMarker.anchoredPosition = new Vector2(-Mathf.Sin(r), Mathf.Cos(r)) * radius;
            }
            EdgeArrow(focus, yaw);
        }

        private void EdgeArrow(Vector3 focus, float yaw)
        {
            var mm = MissionManager.Instance;
            bool has = !fullMap && mm != null && mm.TryGetMarkerPosition(out var target) && SetArrow(focus, yaw, target);
            if (!has)
            {
                if (edgeArrow != null && edgeArrow.gameObject.activeSelf) edgeArrow.gameObject.SetActive(false);
                if (distanceText != null && !fullMap && mm != null && !mm.TryGetMarkerPosition(out _)) distanceText.text = "";
            }
        }

        private bool SetArrow(Vector3 focus, float yaw, Vector3 target)
        {
            Vector2 p = ToMap(target - focus, yaw, mapCamera.orthographicSize);
            float dist = Vector3.Distance(new Vector3(focus.x, 0f, focus.z), new Vector3(target.x, 0f, target.z));
            if (distanceText != null)
                distanceText.text = dist >= 1000f ? $"HEDEF  {dist / 1000f:0.0} km" : $"HEDEF  {Mathf.RoundToInt(dist / 5f) * 5} m";
            if (edgeArrow == null) return true;
            bool outside = p.magnitude > 0.86f;
            if (edgeArrow.gameObject.activeSelf != outside) edgeArrow.gameObject.SetActive(outside);
            if (!outside) return true;
            var parent = edgeArrow.parent as RectTransform;
            float radius = parent != null ? parent.rect.width * 0.5f - 18f : 130f;
            Vector2 dir = p.normalized;
            edgeArrow.anchoredPosition = dir * radius;
            edgeArrow.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
            return true;
        }

        private void BeginCamera(ScriptableRenderContext ctx, Camera cam)
        {
            if (cam != mapCamera) return;
            fogWas = RenderSettings.fog;
            RenderSettings.fog = false;
        }

        private void EndCamera(ScriptableRenderContext ctx, Camera cam)
        {
            if (cam != mapCamera) return;
            RenderSettings.fog = fogWas;
        }
    }
}
