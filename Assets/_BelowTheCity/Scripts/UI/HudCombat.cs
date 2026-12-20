using BelowTheCity.Combat;
using BelowTheCity.Missions;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Is the player in a fight? Ammo, weapon slots and abilities are on screen only then (and a few seconds after).</summary>
    public static class HudCombat
    {
        private const float Linger = 5f;
        private static float visibleUntil = float.NegativeInfinity;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => visibleUntil = float.NegativeInfinity;

        /// <summary>Keep the combat HUD up a little longer (a shot, a dodge, a pickup).</summary>
        public static void Poke() => visibleUntil = Time.time + Linger;

        public static bool Evaluate(PlayerWeapon weapon, PlayerHealth health)
        {
            if (StoryEncounter.Current != null ||
                (weapon != null && (weapon.IsAiming || weapon.IsReloading)) ||
                (health != null && Time.time - health.LastDamageTime < Linger)) Poke();
            return Time.time < visibleUntil;
        }
    }
}
