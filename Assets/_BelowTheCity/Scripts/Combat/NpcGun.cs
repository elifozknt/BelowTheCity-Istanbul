using BelowTheCity.AI;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>PART 8/9: one NPC shot at the player (gunmen on foot and in pursuit cars).</summary>
    public static class NpcGun
    {
        private static readonly RaycastHit[] Buffer = new RaycastHit[16];

        public static void Fire(GameObject shooter, Vector3 from, Vector3 target, float dist, float accuracy, int shotsThisBurst,
            WeaponDefinition weapon, LayerMask sightMask)
        {
            float speed = 0f;
            var pc = PlayerLocator.Player != null ? PlayerLocator.Player.GetComponent<PlayerController>() : null;
            if (pc != null) speed = PlayerLocator.IsDriving ? 3f : pc.PlanarSpeed;
            bool hit = Random.value < CombatMath.NpcHitChance(dist, speed, accuracy, shotsThisBurst);
            Vector3 end = target + (hit ? Vector3.zero : Random.insideUnitSphere * 1.4f + Vector3.up * 0.3f);

            // something in the way? the bullet stops there (the shooter's own colliders do not count)
            Vector3 dir = end - from;
            if (FirstBlocker(shooter, from, dir, sightMask, out var block))
            {
                end = block.point;
                hit = false;
            }
            ShotEffects.Instance.Shot(from, end, !hit, -dir.normalized, new Color(1f, 0.45f, 0.35f));
            Sfx.Play(SoundId.GunshotEnemy, from, 0.9f);
            NoiseSystem.Emit(from, weapon != null ? weapon.noiseRadius : 40f, NoiseType.Gunshot, shooter);

            if (hit && weapon != null)
            {
                float dmg = CombatMath.Falloff(weapon.damage, dist, weapon.range);
                if (PlayerLocator.IsDriving)
                {
                    var car = PlayerLocator.VehicleTransform.GetComponent<BelowTheCity.Vehicles.VehicleDamage>();
                    if (car != null) car.ApplyHit(end, 0.05f);
                    dmg *= 0.35f;   // the car body stops most of it
                }
                var ph = PlayerLocator.Player.GetComponent<PlayerHealth>();
                if (ph != null) ph.TakeDamage(dmg, end, shooter);
            }
            else if ((end - PlayerLocator.Position).sqrMagnitude < 9f) Sfx.Play(SoundId.BulletWhiz, end, 0.6f);
        }

        /// <summary>Nearest collider on the line that is neither the shooter nor the player.</summary>
        public static bool FirstBlocker(GameObject shooter, Vector3 from, Vector3 dir, LayerMask mask, out RaycastHit block)
        {
            block = default;
            float len = dir.magnitude;
            if (len < 1e-3f) return false;
            int n = Physics.RaycastNonAlloc(from, dir / len, Buffer, len, mask, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                var h = Buffer[i];
                if (h.distance >= best) continue;
                if (shooter != null && h.collider.transform.IsChildOf(shooter.transform)) continue;
                if (PlayerLocator.IsPlayerCollider(h.collider, out _)) continue;
                best = h.distance;
                block = h;
                found = true;
            }
            return found;
        }
    }
}
