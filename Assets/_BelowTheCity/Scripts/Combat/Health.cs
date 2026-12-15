using System;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>PART 8: hit points for enemies and breakables (the player keeps PlayerHealth).</summary>
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        public float Current { get; private set; }
        public float Max => maxHealth;
        public bool IsAlive => Current > 0f;
        public GameObject LastAttacker { get; private set; }

        /// <summary>(amount, hit point, source)</summary>
        public event Action<float, Vector3, GameObject> Damaged;
        public event Action<Health> Died;

        private void Awake() => Current = maxHealth;

        public void TakeDamage(float amount, Vector3 hitPoint, GameObject source)
        {
            if (!IsAlive || amount <= 0f) return;
            LastAttacker = source;
            Current = Apply(Current, amount);
            Damaged?.Invoke(amount, hitPoint, source);
            if (!IsAlive) Died?.Invoke(this);
        }

        public void ResetHealth() => Current = maxHealth;

        public static float Apply(float current, float amount) => Mathf.Max(0f, current - Mathf.Max(0f, amount));
    }
}
