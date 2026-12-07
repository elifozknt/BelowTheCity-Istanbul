using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Missions
{
    /// <summary>The story order. Missions start one after another.</summary>
    [CreateAssetMenu(menuName = "Below The City/Missions/Mission Database", fileName = "MS_Database")]
    public sealed class MissionDatabase : ScriptableObject
    {
        public List<MissionDefinition> missions = new List<MissionDefinition>();

        public MissionDefinition Find(string missionId)
        {
            if (string.IsNullOrEmpty(missionId)) return null;
            foreach (var m in missions) if (m != null && m.missionId == missionId) return m;
            return null;
        }
    }
}
