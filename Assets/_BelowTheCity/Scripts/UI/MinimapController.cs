using BelowTheCity.Core;
using BelowTheCity.Input;
using UnityEngine;
using UnityEngine.Rendering;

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

        private bool fullMap;
        private bool fogWas;

        public bool IsFullMap => fullMap;

        private void OnEnable()
        {
            if (input != null) input.MapPressed += ToggleFullMap;
            RenderPipelineManager.beginCameraRendering += BeginCamera;
            RenderPipelineManager.endCameraRendering += EndCamera;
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
            if (mapCamera != null) mapCamera.orthographicSize = fullMap ? fullMapSize : minimapSize;
        }

        private void LateUpdate()
        {
            if (mapCamera == null) return;
            Vector3 focus = fullMap || !PlayerLocator.Exists ? fullMapCenter : PlayerLocator.Position;
            mapCamera.transform.position = new Vector3(focus.x, height, focus.z);

            float yaw = 0f;
            if (!fullMap && rotateWithPlayer)
            {
                var cam = Camera.main;
                if (cam != null) yaw = cam.transform.eulerAngles.y;
            }
            mapCamera.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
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
