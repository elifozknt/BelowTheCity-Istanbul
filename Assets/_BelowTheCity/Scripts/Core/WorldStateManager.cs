using System;
using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Core
{
    /// <summary>Serializable snapshot of the Dual World state. Survives scene changes and is saved to disk.</summary>
    [Serializable]
    public sealed class WorldStateData
    {
        public List<string> flags = new List<string>();
        public List<string> repairedEnergyNodes = new List<string>();
        public bool surfacePowerRestored;
        public string activeMissionId = "";
        public int activeObjectiveIndex;
        public List<string> completedMissions = new List<string>();
        public float playerHealth = 100f;

        public bool HasFlag(string id) => !string.IsNullOrEmpty(id) && flags.Contains(id);

        /// <returns>true if the value actually changed.</returns>
        public bool SetFlag(string id, bool value)
        {
            if (string.IsNullOrEmpty(id)) return false;
            bool has = flags.Contains(id);
            if (has == value) return false;
            if (value) flags.Add(id); else flags.Remove(id);
            return true;
        }

        /// <returns>true if the node was newly added.</returns>
        public bool AddRepairedNode(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId) || repairedEnergyNodes.Contains(nodeId)) return false;
            repairedEnergyNodes.Add(nodeId);
            return true;
        }

        public bool IsMissionCompleted(string missionId) =>
            !string.IsNullOrEmpty(missionId) && completedMissions.Contains(missionId);

        public WorldStateData Clone() => JsonUtility.FromJson<WorldStateData>(JsonUtility.ToJson(this));
    }

    public static class WorldFlags
    {
        public const string PackageDelivered = "mission.delivery.done";
        public const string SignalTraced     = "mission.signal.done";
        public const string StationZeroFound = "mission.station.found";
        public const string CoreActivated    = "mission.core.active";
        public const string MachinesDone     = "mission.machines.done";
        public const string MenderAwake      = "dz.mender.awake";
        public const string BridgeExtended   = "dz.bridge.extended";
    }

    /// <summary>
    /// Dual World Energy System - state owner. District Zero repairs call RepairEnergyNode;
    /// surface objects listen to SurfacePowerChanged / FlagChanged (see SurfacePowerReactor).
    /// </summary>
    public sealed class WorldStateManager : PersistentSingleton<WorldStateManager>
    {
        [SerializeField, Min(1)] private int energyNodesRequired = 3;

        public WorldStateData Data { get; private set; } = new WorldStateData();
        public int EnergyNodesRequired => energyNodesRequired;
        public int EnergyNodesRepaired => Data.repairedEnergyNodes.Count;
        public bool SurfacePowerRestored => Data.surfacePowerRestored;

        public event Action<string, bool> FlagChanged;
        /// <summary>(repaired, required)</summary>
        public event Action<int, int> EnergyChanged;
        public event Action<bool> SurfacePowerChanged;
        /// <summary>Raised after New Game / Load replaced the whole state.</summary>
        public event Action Restored;

        public bool HasFlag(string id) => Data.HasFlag(id);
        public bool IsNodeRepaired(string nodeId) => Data.repairedEnergyNodes.Contains(nodeId);

        public void SetFlag(string id, bool value = true)
        {
            if (Data.SetFlag(id, value)) FlagChanged?.Invoke(id, value);
        }

        public void RepairEnergyNode(string nodeId)
        {
            if (!Data.AddRepairedNode(nodeId)) return;
            EnergyChanged?.Invoke(EnergyNodesRepaired, energyNodesRequired);

            if (!Data.surfacePowerRestored && EnergyNodesRepaired >= energyNodesRequired)
            {
                Data.surfacePowerRestored = true;
                SurfacePowerChanged?.Invoke(true);
            }
        }

        public void ResetState() => Restore(new WorldStateData());

        public void Restore(WorldStateData data)
        {
            Data = data != null ? data.Clone() : new WorldStateData();
            EnergyChanged?.Invoke(EnergyNodesRepaired, energyNodesRequired);
            SurfacePowerChanged?.Invoke(Data.surfacePowerRestored);
            Restored?.Invoke();
        }

        public void SetMissionProgress(string missionId, int objectiveIndex)
        {
            Data.activeMissionId = missionId ?? "";
            Data.activeObjectiveIndex = objectiveIndex;
        }

        public void MarkMissionCompleted(string missionId)
        {
            if (!Data.IsMissionCompleted(missionId)) Data.completedMissions.Add(missionId);
            SetMissionProgress("", 0);
        }
    }
}
