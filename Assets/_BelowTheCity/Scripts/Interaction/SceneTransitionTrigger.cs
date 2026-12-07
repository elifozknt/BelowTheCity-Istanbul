using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>Walk into it to travel to another gameplay scene (Istanbul ⇄ Metro). World state is kept.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class SceneTransitionTrigger : MonoBehaviour
    {
        [SerializeField] private string targetScene = SceneIds.Metro;
        [SerializeField] private string targetSpawnId;
        [Tooltip("World flag required (empty = always open).")]
        [SerializeField] private string requiredFlag;
        [SerializeField] private string lockedMessage = "Burası şimdilik kapalı.";
        [SerializeField] private string vehicleMessage = "Araçtan inmelisin.";
        [SerializeField, Min(0f)] private float messageCooldown = 3f;

        private float nextMessage;
        private bool travelling;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (travelling || !PlayerLocator.IsPlayerCollider(other, out bool inVehicle)) return;

            if (inVehicle) { Say(vehicleMessage); return; }

            bool locked = !string.IsNullOrEmpty(requiredFlag) &&
                          (WorldStateManager.Instance == null || !WorldStateManager.Instance.HasFlag(requiredFlag));
            if (locked) { Say(lockedMessage); return; }

            travelling = true;
            SpawnPoint.PendingId = targetSpawnId;
            if (GameManager.Instance != null) GameManager.Instance.TravelTo(targetScene);
            else UnityEngine.SceneManagement.SceneManager.LoadScene(targetScene);
        }

        private void Say(string text)
        {
            if (Time.time < nextMessage) return;
            nextMessage = Time.time + messageCooldown;
            GameNotifications.Toast(text);
        }
    }
}
