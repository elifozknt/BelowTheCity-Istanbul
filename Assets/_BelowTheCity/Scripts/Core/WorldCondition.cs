using System;

namespace BelowTheCity.Core
{
    public enum PowerRequirement { Any, PowerOn, PowerOff }

    /// <summary>
    /// A small rule on the Dual World state, e.g. "package delivered AND surface power off" = blackout.
    /// Pure data + logic (unit-tested). Used by WorldConditionActivator.
    /// </summary>
    [Serializable]
    public struct WorldCondition
    {
        public string requiredFlag;
        public string forbiddenFlag;
        public PowerRequirement surfacePower;
        public int minEnergyNodes;

        public bool Evaluate(WorldStateData data)
        {
            if (data == null) return false;
            if (!string.IsNullOrEmpty(requiredFlag) && !data.HasFlag(requiredFlag)) return false;
            if (!string.IsNullOrEmpty(forbiddenFlag) && data.HasFlag(forbiddenFlag)) return false;
            if (surfacePower == PowerRequirement.PowerOn && !data.surfacePowerRestored) return false;
            if (surfacePower == PowerRequirement.PowerOff && data.surfacePowerRestored) return false;
            return data.repairedEnergyNodes.Count >= minEnergyNodes;
        }

        // Presets used by the scene builders
        public static WorldCondition Blackout => new WorldCondition
        {
            requiredFlag = WorldFlags.PackageDelivered, surfacePower = PowerRequirement.PowerOff
        };

        public static WorldCondition CityAwake => new WorldCondition { requiredFlag = WorldFlags.CoreActivated };
    }
}
