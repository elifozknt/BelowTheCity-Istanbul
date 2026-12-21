using System;
using System.Collections;
using BelowTheCity.Audio;
using BelowTheCity.Combat;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.Abilities
{
    /// <summary>
    /// PART 10: the courier's special moves.
    ///  - KAÇIŞ (C / Ctrl): a quick dash with a moment of invulnerability (cooldown).
    ///  - ODAK (V): bullet time while the meter lasts; kills and headshots refill it.
    ///  - EL BOMBASI (G): throw a grenade along the camera; 2.2 s fuse, big blast.
    ///  - ADRENALİN (passive): every kill gives back a little health.
    /// </summary>
    public sealed class PlayerAbilities : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerWeapon weapon;
        [SerializeField] private Transform visual;

        [Header("Kaçış (dodge)")]
        [SerializeField, Min(0.5f)] private float dodgeDistance = 5.5f;
        [SerializeField, Min(0.05f)] private float dodgeTime = 0.28f;
        [SerializeField, Min(0f)] private float dodgeCooldown = 2.2f;

        [Header("Odak (focus)")]
        [SerializeField, Range(0.1f, 1f)] private float focusScale = 0.35f;
        [SerializeField, Min(1f)] private float focusDrainPerSecond = 22f;   // real seconds: a full meter lasts ~4.5 s
        [SerializeField, Min(0f)] private float focusRegenPerSecond = 3f;
        [SerializeField, Min(0f)] private float focusPerKill = 30f;

        [Header("El bombası (grenade)")]
        [SerializeField] private GameObject grenadePrefab;
        [SerializeField, Min(0)] private int startGrenades = 2;
        [SerializeField, Min(1)] private int maxGrenades = 6;
        [SerializeField, Min(1f)] private float throwSpeed = 17f;

        [Header("Adrenalin")]
        [SerializeField, Min(0f)] private float healPerKill = 12f;

        public const float FocusMax = 100f;
        public float Focus { get; private set; } = 60f;
        public bool Focusing { get; private set; }
        public int Grenades { get; private set; }
        public float DodgeReady01 => dodgeCooldown <= 0f ? 1f : Mathf.Clamp01((Time.time - lastDodge) / dodgeCooldown);
        public bool Dodging { get; private set; }

        public event Action Changed;

        private CharacterController cc;
        private float lastDodge = -100f, nextGrenade;

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            Grenades = startGrenades;
        }

        private void OnEnable()
        {
            if (input != null)
            {
                input.DodgePressed += Dodge;
                input.FocusPressed += ToggleFocus;
                input.GrenadePressed += ThrowGrenade;
            }
            if (weapon != null) weapon.HitConfirmed += OnHit;
            EnemyBrain.Killed += OnEnemyKilled;
        }

        private void OnDisable()
        {
            if (input != null)
            {
                input.DodgePressed -= Dodge;
                input.FocusPressed -= ToggleFocus;
                input.GrenadePressed -= ThrowGrenade;
            }
            if (weapon != null) weapon.HitConfirmed -= OnHit;
            EnemyBrain.Killed -= OnEnemyKilled;
            if (Focusing) EndFocus();
        }

        private static bool Playing => GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;
        private bool OnFoot => !PlayerLocator.IsDriving && (controller == null || controller.enabled) && (health == null || health.IsAlive);

        // ------------------------------------------------------------ dodge

        private void Dodge()
        {
            if (!Playing || !OnFoot || Dodging || DodgeReady01 < 1f || cc == null) return;
            Vector2 m = input != null ? input.Move : Vector2.zero;
            var cam = Camera.main;
            Vector3 fwd = cam != null ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : transform.forward;
            Vector3 right = Vector3.Cross(Vector3.up, fwd);
            Vector3 dir = m.sqrMagnitude > 0.04f ? (fwd * m.y + right * m.x).normalized : -fwd;   // no input: hop back
            StartCoroutine(DodgeRoutine(dir));
        }

        private IEnumerator DodgeRoutine(Vector3 dir)
        {
            Dodging = true;
            lastDodge = Time.time;
            if (health != null) health.Invulnerable = true;
            Sfx.Play2D(SoundId.SlowMoWhoosh, 0.45f);
            Changed?.Invoke();
            var bridge = GetComponentInChildren<PlayerAnimatorBridge>();
            bool rolled = bridge != null && bridge.PlayRoll();   // Mixamo roll clip if there is one
            Quaternion baseRot = visual != null ? visual.localRotation : Quaternion.identity;
            Vector3 localDir = transform.InverseTransformDirection(dir);
            float t = 0f;
            while (t < dodgeTime)
            {
                float dt = Time.deltaTime;
                t += dt;
                float k = DodgeCurve(t / dodgeTime);
                cc.Move(dir * (dodgeDistance / dodgeTime) * k * dt);
                if (visual != null && !rolled)   // no roll clip: lean into the dash, then come back up
                    visual.localRotation = baseRot * Quaternion.AngleAxis(Mathf.Sin(Mathf.Clamp01(t / dodgeTime) * Mathf.PI) * 28f,
                        Vector3.Cross(Vector3.up, localDir).normalized);
                yield return null;
            }
            if (visual != null) visual.localRotation = baseRot;
            if (health != null) health.Invulnerable = false;
            Dodging = false;
            Changed?.Invoke();
        }

        /// <summary>Speed profile of the dash (fast start, soft end); averages ~1 so the distance holds. Unit-tested.</summary>
        public static float DodgeCurve(float u)
        {
            u = Mathf.Clamp01(u);
            return 1.2f * (1f - u * u) + 0.4f * u;   // integral over [0,1] = 0.8 + 0.2 = 1
        }

        // ------------------------------------------------------------ focus

        private void ToggleFocus()
        {
            if (Focusing) { EndFocus(); return; }
            if (!Playing || Focus < 15f) { if (Focus < 15f) GameNotifications.Toast("Odak dolmadı — düşman indir."); return; }
            if (!SlowMotion.Hold(focusScale)) return;
            Focusing = true;
            Sfx.Play2D(SoundId.SlowMoWhoosh, 0.9f);
            Changed?.Invoke();
        }

        private void EndFocus()
        {
            Focusing = false;
            SlowMotion.Release();
            Changed?.Invoke();
        }

        public void AddFocus(float amount)
        {
            Focus = Mathf.Clamp(Focus + amount, 0f, FocusMax);
            Changed?.Invoke();
        }

        // ------------------------------------------------------------ grenades

        public void AddGrenades(int n)
        {
            Grenades = Mathf.Clamp(Grenades + n, 0, maxGrenades);
            Changed?.Invoke();
        }

        private void ThrowGrenade()
        {
            if (!Playing || !OnFoot || Grenades <= 0 || grenadePrefab == null || Time.time < nextGrenade)
            {
                if (Grenades <= 0 && Playing) GameNotifications.Toast("El bombası kalmadı.");
                return;
            }
            var cam = Camera.main;
            Vector3 dir = cam != null ? cam.transform.forward : transform.forward;
            dir = (dir + Vector3.up * 0.35f).normalized;
            Vector3 from = transform.position + Vector3.up * 1.6f + Vector3.ProjectOnPlane(dir, Vector3.up).normalized * 0.6f;
            var g = Instantiate(grenadePrefab, from, Quaternion.LookRotation(dir));
            var rb = g.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = dir * throwSpeed + (controller != null ? controller.Velocity * 0.5f : Vector3.zero);
                rb.angularVelocity = UnityEngine.Random.insideUnitSphere * 8f;
            }
            var gr = g.GetComponent<Grenade>();
            if (gr != null) gr.Thrower = gameObject;
            Grenades--;
            nextGrenade = Time.time + 0.6f;
            Sfx.Play2D(SoundId.Pickup, 0.5f);
            Changed?.Invoke();
        }

        // ------------------------------------------------------------ passives

        private void OnHit(bool killed, bool headshot)
        {
            if (headshot) AddFocus(8f);
        }

        private void OnEnemyKilled(EnemyBrain e)
        {
            AddFocus(focusPerKill);
            if (health != null && healPerKill > 0f) health.Heal(healPerKill);
        }

        private void Update()
        {
            if (Focusing)
            {
                SlowMotion.KeepHolding();
                if (Playing) Focus -= focusDrainPerSecond * Time.unscaledDeltaTime;
                if (Focus <= 0f || !Playing && GameManager.Instance != null && GameManager.Instance.State == GameState.GameOver)
                {
                    Focus = Mathf.Max(0f, Focus);
                    EndFocus();
                }
            }
            else if (Focus < FocusMax && Playing)
            {
                Focus = Mathf.Min(FocusMax, Focus + focusRegenPerSecond * Time.deltaTime);
            }
        }
    }
}
