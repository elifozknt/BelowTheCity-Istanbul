using System.Collections;
using BelowTheCity.Interaction;
using BelowTheCity.Save;
using BelowTheCity.Vehicles;
using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>
    /// Places the player when a scene starts. Priority:
    ///   1) a loaded save for this scene, 2) the spawn point requested by a scene transition,
    ///   3) the default spawn (new game).
    /// </summary>
    public sealed class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform defaultSpawn;

        private void Start()
        {
            if (player == null) return;

            var save = SaveManager.Instance;
            if (save != null && save.TryConsumePendingLoad(gameObject.scene.name, out var data))
            {
                player.Teleport(data.position, Quaternion.Euler(0f, data.yaw, 0f));
                if (!string.IsNullOrEmpty(data.vehicleId)) StartCoroutine(ReturnToVehicle(data));
                return;
            }

            if (SpawnPoint.TryConsumePending(out var spawn))
            {
                player.Teleport(spawn.transform.position, spawn.transform.rotation);
                return;
            }

            if (defaultSpawn != null)
                player.Teleport(defaultSpawn.position, defaultSpawn.rotation);
        }

        /// <summary>The save was made while driving: bring the vehicle back and sit the player in it.</summary>
        private IEnumerator ReturnToVehicle(SaveData data)
        {
            var driver = player.GetComponent<VehicleEnterExit>();
            var vehicle = Vehicle.FindFree(data.vehicleId, data.position);
            if (driver == null || vehicle == null) yield break;   // the marker then points at the nearest car
            vehicle.Place(data.position + Vector3.up * 0.2f, data.yaw);
            yield return null;                                    // let every Start() run first
            driver.Enter(vehicle);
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
