using BelowTheCity.Core;
using BelowTheCity.Save;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>Saves the game (position + world/mission state) when the player passes. Restart loads it.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class Checkpoint : MonoBehaviour
    {
        [SerializeField] private string checkpointId = "checkpoint";
        [Tooltip("Where the player reappears (default: this transform).")]
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private bool onlyOncePerVisit = true;

        private bool used;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if ((onlyOncePerVisit && used) || !PlayerLocator.IsPlayerCollider(other, out _)) return;
            var save = SaveManager.Instance;
            if (save == null) return;

            used = true;
            var point = respawnPoint != null ? respawnPoint : transform;
            var data = save.CreateSnapshot(gameObject.scene.name, checkpointId, point.position, point.eulerAngles.y);
            if (save.Save(data)) { GameNotifications.Toast("Kontrol noktası kaydedildi"); BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Checkpoint, point.position); }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 1f, 0.5f, 0.5f);
            var p = respawnPoint != null ? respawnPoint.position : transform.position;
            Gizmos.DrawWireCube(p + Vector3.up, new Vector3(1f, 2f, 1f));
        }
    }
}
