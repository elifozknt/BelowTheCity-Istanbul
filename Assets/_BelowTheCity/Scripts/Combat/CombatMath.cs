using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>PART 8: pure combat rules (EditMode-tested).</summary>
    public static class CombatMath
    {
        /// <summary>Random direction inside a cone of <paramref name="spreadDeg"/> around <paramref name="dir"/>.</summary>
        public static Vector3 Spread(Vector3 dir, float spreadDeg, float u, float v)
        {
            float angle = spreadDeg * Mathf.Sqrt(Mathf.Clamp01(u));
            float roll = v * 360f;
            var rot = Quaternion.AngleAxis(roll, dir) * Quaternion.AngleAxis(angle, Perpendicular(dir));
            return (rot * dir).normalized;
        }

        public static Vector3 Perpendicular(Vector3 v)
        {
            var p = Vector3.Cross(v, Vector3.up);
            if (p.sqrMagnitude < 1e-4f) p = Vector3.Cross(v, Vector3.right);
            return p.normalized;
        }

        /// <summary>Damage after distance falloff (full up to 60 % of range, 50 % at max range).</summary>
        public static float Falloff(float damage, float distance, float range)
        {
            float t = Mathf.InverseLerp(range * 0.6f, range, distance);
            return damage * Mathf.Lerp(1f, 0.5f, t);
        }

        /// <summary>
        /// Chance that an NPC shot hits the player: good up close, worse far away, worse if the player sprints,
        /// worse while the shooter has just started shooting (first shots warn).
        /// </summary>
        public static float NpcHitChance(float distance, float playerSpeed, float accuracy, int shotsThisBurst)
        {
            float d = Mathf.Lerp(1f, 0.25f, Mathf.InverseLerp(5f, 40f, distance));
            float move = Mathf.Lerp(1f, 0.55f, Mathf.InverseLerp(1.5f, 6f, playerSpeed));
            float warm = shotsThisBurst <= 1 ? 0.35f : 1f;
            return Mathf.Clamp01(accuracy * d * move * warm);
        }

        /// <summary>Ammo after a reload: (magazine, reserve).</summary>
        public static (int mag, int reserve) Reload(int mag, int reserve, int magazineSize)
        {
            int need = Mathf.Max(0, magazineSize - mag);
            int take = Mathf.Min(need, Mathf.Max(0, reserve));
            return (mag + take, reserve - take);
        }

        /// <summary>Two-bone IK: elbow position for a shoulder S, target T, bone lengths a, b and a bend hint.</summary>
        public static Vector3 Elbow(Vector3 s, Vector3 t, float a, float b, Vector3 hint)
        {
            Vector3 st = t - s;
            float d = Mathf.Clamp(st.magnitude, Mathf.Abs(a - b) + 1e-3f, a + b - 1e-3f);
            Vector3 dir = st.sqrMagnitude > 1e-8f ? st.normalized : Vector3.forward;
            float cosA = Mathf.Clamp((a * a + d * d - b * b) / (2f * a * d), -1f, 1f);
            float along = a * cosA, up = a * Mathf.Sqrt(Mathf.Max(0f, 1f - cosA * cosA));
            Vector3 bend = Vector3.ProjectOnPlane(hint, dir);
            if (bend.sqrMagnitude < 1e-6f) bend = Perpendicular(dir);
            return s + dir * along + bend.normalized * up;
        }
    }
}
