using System;
using System.IO;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Save
{
    /// <summary>
    /// Single-slot JSON save in Application.persistentDataPath.
    /// A loaded save becomes "pending" until the target scene's PlayerSpawner consumes it.
    /// </summary>
    public sealed class SaveManager : PersistentSingleton<SaveManager>
    {
        [SerializeField] private string fileName = "btc_save_0.json";

        private SaveData pendingLoad;

        public string FilePath => Path.Combine(Application.persistentDataPath, fileName);
        public bool HasSave => File.Exists(FilePath);

        /// <summary>The save on disk belongs to the run being played. False after New Game until its first checkpoint,
        /// so dying early never loads a save from an older game.</summary>
        public bool SavedThisRun { get; private set; }

        public event Action<SaveData> Saved;

        /// <summary>New Game / chapter start. The old save stays on disk until this run reaches a checkpoint.</summary>
        public void BeginNewRun()
        {
            pendingLoad = null;
            SavedThisRun = false;
        }

        public SaveData CreateSnapshot(string sceneName, string checkpointId, Vector3 position, float yaw)
        {
            // While driving, the vehicle comes back too - on foot the player could be stranded at a "drive there" objective.
            string vehicleId = "";
            if (PlayerLocator.IsDriving && PlayerLocator.Vehicle is BelowTheCity.Vehicles.Vehicle)   // the dragon waits at its own place
            {
                vehicleId = PlayerLocator.Vehicle.VehicleId;
                position = PlayerLocator.VehicleTransform.position;
                yaw = PlayerLocator.VehicleTransform.eulerAngles.y;
            }
            return new SaveData
            {
                vehicleId = vehicleId,
                sceneName = sceneName,
                checkpointId = checkpointId,
                position = position,
                yaw = yaw,
                worldState = WorldStateManager.Instance != null ? WorldStateManager.Instance.Data.Clone() : new WorldStateData(),
                savedAtUtc = DateTime.UtcNow.ToString("o")
            };
        }

        public bool Save(SaveData data)
        {
            if (data == null) return false;
            string tmp = FilePath + ".tmp";
            try
            {
                File.WriteAllText(tmp, SaveSerializer.ToJson(data));
                if (File.Exists(FilePath)) File.Delete(FilePath);
                File.Move(tmp, FilePath);
                SavedThisRun = true;
                Saved?.Invoke(data);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"[BTC] Save failed: {e.Message}");
                return false;
            }
        }

        public bool TryLoad(out SaveData data)
        {
            data = null;
            if (!HasSave) return false;
            try
            {
                return SaveSerializer.TryFromJson(File.ReadAllText(FilePath), out data);
            }
            catch (Exception e)
            {
                Debug.LogError($"[BTC] Load failed: {e.Message}");
                return false;
            }
        }

        public void DeleteSave()
        {
            if (HasSave) File.Delete(FilePath);
        }

        public void SetPendingLoad(SaveData data)
        {
            pendingLoad = data;
            SavedThisRun = data != null;
        }

        public void ClearPendingLoad() => pendingLoad = null;

        /// <summary>Returns the pending save once, only if it belongs to <paramref name="sceneName"/>.</summary>
        public bool TryConsumePendingLoad(string sceneName, out SaveData data)
        {
            data = null;
            if (pendingLoad == null || pendingLoad.sceneName != sceneName) return false;
            data = pendingLoad;
            pendingLoad = null;
            return true;
        }
    }
}
