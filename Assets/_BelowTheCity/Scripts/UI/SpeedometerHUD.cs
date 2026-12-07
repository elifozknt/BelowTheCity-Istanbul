using BelowTheCity.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Event-driven speedometer: updates only when the vehicle broadcasts a new speed.</summary>
    public sealed class SpeedometerHUD : MonoBehaviour
    {
        [SerializeField] private FloatEventChannelSO speedChannel;
        [SerializeField] private BoolEventChannelSO drivingChannel;
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text speedLabel;
        [SerializeField] private Image speedFill;
        [SerializeField, Min(1f)] private float maxDisplayKmh = 140f;

        private void OnEnable()
        {
            if (speedChannel != null) speedChannel.OnRaised += OnSpeed;
            if (drivingChannel != null) drivingChannel.OnRaised += OnDriving;
            OnDriving(drivingChannel != null && drivingChannel.LastValue);
        }

        private void OnDisable()
        {
            if (speedChannel != null) speedChannel.OnRaised -= OnSpeed;
            if (drivingChannel != null) drivingChannel.OnRaised -= OnDriving;
        }

        private void OnDriving(bool driving)
        {
            if (root != null) root.SetActive(driving);
            if (driving) OnSpeed(0f);
        }

        private void OnSpeed(float kmh)
        {
            if (speedLabel != null) speedLabel.text = Mathf.RoundToInt(kmh).ToString();
            if (speedFill != null) speedFill.fillAmount = Mathf.Clamp01(kmh / maxDisplayKmh);
        }
    }
}
