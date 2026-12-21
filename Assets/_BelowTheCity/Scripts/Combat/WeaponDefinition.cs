using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>PART 8: data for one gun (player pistol, guards' pistols, the mercenary's rifle).</summary>
    [CreateAssetMenu(menuName = "Below The City/Combat/Weapon", fileName = "WPN_New")]
    public sealed class WeaponDefinition : ScriptableObject
    {
        public string displayName = "Tabanca";
        [Min(0f)] public float damage = 34f;
        [Tooltip("Seconds between shots.")]
        [Min(0.03f)] public float fireInterval = 0.22f;
        public bool automatic;
        [Min(1)] public int magazine = 12;
        [Min(0)] public int startReserve = 60;
        [Min(0)] public int maxReserve = 120;
        [Min(0.1f)] public float reloadTime = 1.3f;
        [Min(1f)] public float range = 120f;
        [Tooltip("Spread (degrees) when firing from the hip / while aiming.")]
        public float hipSpread = 3.5f, aimSpread = 0.8f;
        [Tooltip("Multiplier on head hits.")]
        [Min(1f)] public float headshotMultiplier = 2.5f;
        [Min(0f)] public float impactForce = 4f;
        [Tooltip("Pellets per shot (shotgun 8). Each pellet does 'damage' and has its own spread.")]
        [Min(1)] public int pellets = 1;
        [Tooltip("One line shown in the weapon bar: what this gun is good at.")]
        public string trait = "";
        [Tooltip("Gunshots are loud: civilians panic and guards come to look.")]
        [Min(0f)] public float noiseRadius = 45f;
    }
}
