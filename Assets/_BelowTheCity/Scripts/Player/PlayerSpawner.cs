using BelowTheCity.Save;
using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>Places the player at the loaded save position, or at the default spawn for a new game.</summary>
    public sealed class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform defaultSpawn;

        private void Start()
        {
            if (player == null) return;

            var save = SaveManager.Instance;
            if (save != null && save.TryConsumePendingLoad(gameObject.scene.name, out var data))
                player.Teleport(data.position, Quaternion.Euler(0f, data.yaw, 0f));
            else if (defaultSpawn != null)
                player.Teleport(defaultSpawn.position, defaultSpawn.rotation);
        }

        private void OnDrawGizmos()
        {
            if (defaultSpawn == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(defaultSpawn.position + Vector3.up * 0.9f, 0.5f);
            Gizmos.DrawRay(defaultSpawn.position + Vector3.up * 0.9f, defaultSpawn.forward * 1.5f);
        }
    }
}
