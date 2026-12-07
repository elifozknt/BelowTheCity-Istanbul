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

        public event Action<SaveData> Saved;

        public SaveData CreateSnapshot(string sceneName, string checkpointId, Vector3 position, float yaw)
        {
            return new SaveData
            {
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

        public void SetPendingLoad(SaveData data) => pendingLoad = data;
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
