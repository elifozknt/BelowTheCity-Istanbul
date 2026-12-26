using BelowTheCity.Core;
using BelowTheCity.Interaction;
using BelowTheCity.Interfaces;
using BelowTheCity.Vehicles;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>
    /// World-space interaction prompt ("E  Kemal Usta ile konuş", "F  Sür") floating above
    /// the focused object and facing the camera. Driven by interactor / vehicle events.
    /// </summary>
    public sealed class WorldPrompt : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private VehicleEnterExit vehicleEnterExit;
        [SerializeField] private Canvas worldCanvas;
        [SerializeField] private TMP_Text label;
        [SerializeField] private float heightOffset = 0.6f;

        [Tooltip("The text keeps the size it has at this distance from the camera.")]
        [SerializeField, Min(1f)] private float referenceDistance = 9f;

        private Vector3 baseScale;
        private Transform target;
        private float targetTop;
        private string text;
        private Camera cachedCamera;

        private IInteractable focused;
        private Transform focusedTransform;
        private IDrivable nearVehicle;

        private void Awake() => baseScale = worldCanvas.transform.localScale;

        private void OnEnable()
        {
            if (interactor != null) interactor.FocusChanged += OnFocus;
            if (vehicleEnterExit != null) vehicleEnterExit.NearestVehicleChanged += OnVehicle;
            Refresh();
        }

        private void OnDisable()
        {
            if (interactor != null) interactor.FocusChanged -= OnFocus;
            if (vehicleEnterExit != null) vehicleEnterExit.NearestVehicleChanged -= OnVehicle;
        }

        private void OnFocus(IInteractable i, Transform t) { focused = i; focusedTransform = t; Refresh(); }
        private void OnVehicle(IDrivable v) { nearVehicle = v; Refresh(); }

        private void Refresh()
        {
            if (focused != null && focusedTransform != null)
            {
                SetTarget(focusedTransform, $"<color=#5FF0F5>E</color>  {focused.InteractionPrompt}");
            }
            else if (nearVehicle != null && (nearVehicle as Component) != null)
            {
                SetTarget(((Component)nearVehicle).transform, nearVehicle is BelowTheCity.Story.DragonMount ? "<color=#FFC870>F</color>  Ejderhaya bin" : "<color=#FFC870>F</color>  Sür");
            }
            else
            {
                SetTarget(null, null);
            }
        }

        private void SetTarget(Transform t, string newText)
        {
            target = t;
            text = newText;
            worldCanvas.enabled = t != null;
            if (t == null) return;
            label.text = text;
            targetTop = TopOf(t);
        }

        private static float TopOf(Transform t)
        {
            var r = t.GetComponentInChildren<Renderer>();
            return r != null ? r.bounds.max.y - t.position.y : 1.8f;
        }

        private void LateUpdate()
        {
            if (target == null || PlayerLocator.IsDriving) { if (worldCanvas.enabled) worldCanvas.enabled = false; return; }
            if (!worldCanvas.enabled) worldCanvas.enabled = true;
            if (cachedCamera == null) cachedCamera = Camera.main;

            worldCanvas.transform.position = target.position + Vector3.up * (targetTop + heightOffset);
            if (cachedCamera == null) return;
            worldCanvas.transform.rotation = cachedCamera.transform.rotation;
            float depth = Vector3.Dot(worldCanvas.transform.position - cachedCamera.transform.position, cachedCamera.transform.forward);
            worldCanvas.transform.localScale = baseScale * Mathf.Clamp(depth / referenceDistance, 0.08f, 1.5f);
        }
    }
}
