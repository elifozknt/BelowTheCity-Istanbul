using System.Collections;
using BelowTheCity.Events;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Core
{
    /// <summary>
    /// When the last mission is done, lets the player enjoy the lit-up city for a few seconds,
    /// then raises EVT_Victory (GameManager shows the Victory screen). Lives on the Bootstrap.
    /// </summary>
    public sealed class CampaignEnding : MonoBehaviour
    {
        [SerializeField] private VoidEventChannelSO victoryChannel;
        [SerializeField, Min(0f)] private float delay = 6f;
        [TextArea, SerializeField] private string finalMessage =
            "Şehir uyandı. Yer altındaki enerji artık İstanbul'u besliyor. Every city has another city beneath it.";

        private void Start()
        {
            if (MissionManager.Instance != null) MissionManager.Instance.AllMissionsCompleted += OnAllDone;
        }

        private void OnDestroy()
        {
            if (MissionManager.Instance != null) MissionManager.Instance.AllMissionsCompleted -= OnAllDone;
        }

        private void OnAllDone() => StartCoroutine(Finish());

        private IEnumerator Finish()
        {
            GameNotifications.Message("Bilinmeyen Numara", finalMessage);
            yield return new WaitForSecondsRealtime(delay);
            if (victoryChannel != null) victoryChannel.Raise();
        }
    }
}
