using System;
using BelowTheCity.Events;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>
    /// Health with regeneration, fall damage and a kill height (falling into the Bosphorus).
    /// Death raises EVT_PlayerDied -> GameManager switches to Game Over.
    /// </summary>
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 150f;   // PART 9.1: gunfights need more room
        [SerializeField, Min(0f)] private float regenDelay = 3.5f;
        [Tooltip("0 = no self-healing: health comes back only from first-aid kits and checkpoints.")]
        [SerializeField, Min(0f)] private float regenPerSecond = 0f;
        [SerializeField] private VoidEventChannelSO diedChannel;
        [SerializeField] private PlayerController controller;

        [Header("Falls")]
        [SerializeField] private float killHeight = -4f;
        [Tooltip("Landing faster than this (m/s) hurts.")]
        [SerializeField, Min(0f)] private float fallDamageSpeed = 13f;
        [SerializeField, Min(0f)] private float damagePerExtraSpeed = 8f;
        [Tooltip("PART 15: a ground slam absorbs its own landing.")]
        [SerializeField] private BelowTheCity.Abilities.ExplorerMoves explorer;

        private float current;
        private float lastDamageTime = float.NegativeInfinity;
        private float lowestVerticalSpeed;

        public float Current => current;
        public float Max => maxHealth;
        public bool IsAlive => current > 0f;

        /// <summary>(current, max)</summary>
        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void Awake() => current = maxHealth;

        private void OnEnable()
        {
            if (controller != null) controller.Landed += OnLanded;
        }

        private void OnDisable()
        {
            if (controller != null) controller.Landed -= OnLanded;
        }

        private void Start() => HealthChanged?.Invoke(current, maxHealth);

        private void Update()
        {
            if (!IsAlive) return;

            if (transform.position.y < killHeight) { Invulnerable = false; armor = 0f; TakeDamage(current + 1f, transform.position, null); return; }

            if (controller != null && !controller.IsGrounded)
                lowestVerticalSpeed = Mathf.Min(lowestVerticalSpeed, controller.Velocity.y);

            if (regenPerSecond > 0f && current < maxHealth && Time.time - lastDamageTime > regenDelay)
            {
                current = Mathf.Min(maxHealth, current + regenPerSecond * Time.deltaTime);
                HealthChanged?.Invoke(current, maxHealth);
            }
        }

        private void OnLanded()
        {
            float impact = -lowestVerticalSpeed;
            lowestVerticalSpeed = 0f;
            if (explorer != null && explorer.AbsorbsLanding) return;
            if (impact > fallDamageSpeed)
                TakeDamage((impact - fallDamageSpeed) * damagePerExtraSpeed, transform.position, null);
        }

        public void TakeDamage(float amount, Vector3 hitPoint, GameObject source)
        {
            if (!IsAlive || amount <= 0f) return;
            if (Invulnerable && source != null) return;   // PART 10: dodge roll i-frames (falls still hurt)
            amount = AbsorbWithArmor(amount, ref armor);
            ArmorChanged?.Invoke(armor, MaxArmor);
            if (amount <= 0f) { if (source != null) DamagedFrom?.Invoke(source.transform.position); return; }
            current = Mathf.Max(0f, current - amount);
            lastDamageTime = Time.time;
            HealthChanged?.Invoke(current, maxHealth);
            LastSource = source;
            if (source != null) DamagedFrom?.Invoke(source.transform.position);   // PART 9: damage direction HUD
            if (IsAlive) return;

            Died?.Invoke();
            if (diedChannel != null) diedChannel.Raise();
        }

        /// <summary>PART 9: world position of whoever hurt the player.</summary>
        public event System.Action<Vector3> DamagedFrom;

        /// <summary>PART 9.1: who hurt the player last (end screen: "VURULDUN").</summary>
        public GameObject LastSource { get; private set; }

        // ---------------------------------------------------------------- PART 10: armor + dodge i-frames
        public const float MaxArmor = 100f;
        public const float ArmorShare = 0.7f;
        private float armor;
        public float Armor => armor;
        public bool Invulnerable { get; set; }
        public event System.Action<float, float> ArmorChanged;

        /// <summary>Armor takes 70 % of each hit until it is gone. Returns what reaches health. Unit-tested.</summary>
        public static float AbsorbWithArmor(float damage, ref float armorLeft)
        {
            if (armorLeft <= 0f || damage <= 0f) return damage;
            float absorbed = Mathf.Min(armorLeft, damage * ArmorShare);
            armorLeft -= absorbed;
            return damage - absorbed;
        }

        public void AddArmor(float amount)
        {
            armor = Mathf.Clamp(armor + amount, 0f, MaxArmor);
            ArmorChanged?.Invoke(armor, MaxArmor);
        }

        /// <summary>PART 8: first-aid kit.</summary>
        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            current = Mathf.Min(maxHealth, current + amount);
            HealthChanged?.Invoke(current, maxHealth);
        }

        /// <summary>PART 8: the last damage came from a gun / NPC (for the damage-direction HUD).</summary>
        public float LastDamageTime => lastDamageTime;
    }
}
