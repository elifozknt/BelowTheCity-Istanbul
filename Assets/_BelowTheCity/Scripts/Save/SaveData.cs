using System;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Save
{
    [Serializable]
    public sealed class SaveData
    {
        public int version = SaveSerializer.CurrentVersion;
        public string sceneName;
        public string checkpointId;
        public Vector3 position;
        public float yaw;
        /// <summary>Vehicle driven when saving (empty = on foot). position/yaw are then the vehicle's.</summary>
        public string vehicleId = "";
        public WorldStateData worldState = new WorldStateData();
        public string savedAtUtc;
    }

    /// <summary>Pure JSON (de)serialization with validation. Unit-tested.</summary>
    public static class SaveSerializer
    {
        public const int CurrentVersion = 1;

        public static string ToJson(SaveData data, bool pretty = true) => JsonUtility.ToJson(data, pretty);

        public static bool TryFromJson(string json, out SaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json)) return false;

            try { data = JsonUtility.FromJson<SaveData>(json); }
            catch (ArgumentException) { data = null; return false; }

            if (data == null || data.version <= 0 || data.version > CurrentVersion || string.IsNullOrEmpty(data.sceneName))
            {
                data = null;
                return false;
            }

            if (data.worldState == null) data.worldState = new WorldStateData();
            return true;
        }
    }
}
