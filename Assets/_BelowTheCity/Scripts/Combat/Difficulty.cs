using BelowTheCity.Core;

namespace BelowTheCity.Combat
{
    /// <summary>The story gets harder step by step: gunshots hurt less in the first chapters.</summary>
    public static class Difficulty
    {
        /// <summary>Damage multiplier of NPC guns after this many finished chapters (pure, unit-tested).</summary>
        public static float NpcDamage(int finishedChapters) => finishedChapters <= 0 ? 0.6f : finishedChapters == 1 ? 0.8f : 1f;

        public static float CurrentNpcDamage =>
            NpcDamage(WorldStateManager.Instance != null ? WorldStateManager.Instance.Data.completedMissions.Count : 0);
    }
}
