using BelowTheCity.Core;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Sat-nav style line under the minimap: "120 m sonra SAĞA dön". Updates 4 times per second.</summary>
    public sealed class RouteGuideHUD : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text label;
        [Tooltip("Graphic pointing RIGHT at 0 degrees (the '›' glyph).")]
        [SerializeField] private RectTransform arrow;
        [SerializeField, Min(0.1f)] private float interval = 0.25f;

        private float timer;
        private string lastText;

        private void Update()
        {
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f) return;
            timer = interval;

            var gps = GPSRoute.Active;
            bool show = gps != null && gps.HasPath && gps.Corners.Count >= 2 && PlayerLocator.IsDriving;   // turn-by-turn only helps in a car
            if (root.activeSelf != show) root.SetActive(show);
            if (!show) return;

            Transform mover = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform : PlayerLocator.Player;
            var instruction = RouteGuide.Next(gps.Corners, mover != null ? mover.forward : Vector3.forward);
            string text = instruction.ToTurkish();
            if (text != lastText) { label.text = text; lastText = text; }
            if (arrow != null)
            {
                float z = instruction.Turn == TurnDirection.Left ? 180f : instruction.Turn == TurnDirection.Right ? 0f :
                          instruction.Turn == TurnDirection.UTurn ? -90f : 90f;
                arrow.localRotation = Quaternion.Euler(0f, 0f, z);
            }
        }
    }
}
