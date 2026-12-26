using System;
using System.Collections;
using System.Collections.Generic;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Interfaces;
using BelowTheCity.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.Abilities
{
    /// <summary>
    /// PART 15: free movement for exploring the roofs.
    ///  - ÇİFT ZIPLAMA (Space in the air): one extra jump, comes back on the ground or after the hook.
    ///  - SÜZÜLME (hold Space while falling): slow fall and forward drift.
    ///  - KANCA (Z): pulls the courier to the wall or roof under the crosshair. Space lets go.
    ///  - YERE ÇAKILMA (X in the air): fast drop with a shock wave around the landing point.
    ///  - YANKI GÖRÜŞÜ (H): for some seconds the echoes of the past become visible (EchoMemory listens).
    /// PlayerController stays the only owner of the velocity; this class asks it through Launch / FallLimit.
    /// </summary>
    public sealed class ExplorerMoves : MonoBehaviour
    {
        public const string IntroFlag = "skills.intro";

        [SerializeField] private PlayerInputReader input;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerHealth health;

        [Header("Keys")]
        [SerializeField] private InputAction hookKey = new InputAction("Kanca", InputActionType.Button, "<Keyboard>/z");
        [SerializeField] private InputAction echoKey = new InputAction("Yanki", InputActionType.Button, "<Keyboard>/h");
        [SerializeField] private InputAction glideKey = new InputAction("Suzulme", InputActionType.Button, "<Keyboard>/space");

        [Header("Çift zıplama")]
        [SerializeField, Min(0.1f)] private float airJumpHeight = 1.6f;

        [Header("Süzülme")]
        [SerializeField, Min(0.1f)] private float glideFallSpeed = 2.2f;
        [SerializeField, Min(0f)] private float glideDrift = 5f;
        [SerializeField] private GameObject gliderVisual;

        [Header("Kanca")]
        [SerializeField, Min(5f)] private float hookRange = 35f;
        [SerializeField, Min(5f)] private float hookSpeed = 24f;
        [SerializeField, Min(0f)] private float hookCooldown = 1f;
        [SerializeField] private LineRenderer rope;

        [Header("Yere çakılma")]
        [SerializeField, Min(5f)] private float slamSpeed = 26f;
        [SerializeField, Min(0.5f)] private float slamRadius = 4.5f;
        [SerializeField, Min(0f)] private float slamDamage = 70f;

        [Header("Yankı görüşü")]
        [SerializeField, Min(1f)] private float echoTime = 9f;
        [SerializeField, Min(0f)] private float echoCooldown = 4f;

        /// <summary>True while the echoes are visible.</summary>
        public static bool EchoVision { get; private set; }
        public static event Action<bool> EchoVisionChanged;

        private CharacterController body;
        private float lastGrounded, nextHook, nextEcho, echoEnd;
        private bool airJumpUsed, hooking, slamming, letGo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { EchoVision = false; EchoVisionChanged = null; }

        private static bool Playing => GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;
        private bool OnFoot => !PlayerLocator.IsDriving && body.enabled && (health == null || health.IsAlive);
        private bool Airborne => !controller.IsGrounded && Time.time - lastGrounded > controller.Settings.coyoteTime;

        private void Awake() => body = GetComponent<CharacterController>();

        private void OnEnable()
        {
            input.JumpPressed += OnJump;
            input.CrouchPressed += OnSlam;
            controller.Landed += OnLanded;
            hookKey.performed += OnHook;
            echoKey.performed += OnEcho;
            hookKey.Enable();
            echoKey.Enable();
            glideKey.Enable();
        }

        private void OnDisable()
        {
            input.JumpPressed -= OnJump;
            input.CrouchPressed -= OnSlam;
            controller.Landed -= OnLanded;
            hookKey.performed -= OnHook;
            echoKey.performed -= OnEcho;
            hookKey.Disable();
            echoKey.Disable();
            glideKey.Disable();
            if (hooking) controller.SetControlEnabled(true);
            hooking = false;
            EndSlam();
            SetGlide(false);
            if (rope != null) rope.enabled = false;
            SetEcho(false);
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(6f);
            var world = WorldStateManager.Instance;
            if (world == null || world.HasFlag(IntroFlag)) yield break;
            world.SetFlag(IntroFlag);
            GameNotifications.Message("Bilinmeyen numara", "Artık çatılar da yolun. Z: kanca, havada Space: çift zıplama, basılı tut: süzül, havada X: çakıl.");
            GameNotifications.Message("Bilinmeyen numara", "H tuşu geçmişin yankılarını gösterir. Kerem'in son gecesini bul. Ona biri ihanet etti.");
        }

        private void Update()
        {
            if (controller.IsGrounded) { lastGrounded = Time.time; airJumpUsed = false; }

            bool glide = Playing && OnFoot && !hooking && !slamming && Airborne && controller.Velocity.y < -0.5f && glideKey.IsPressed();
            SetGlide(glide);
            if (glide) body.Move(transform.forward * (glideDrift * Time.deltaTime));

            if (EchoVision && Time.time >= echoEnd) SetEcho(false);
        }

        // ------------------------------------------------------------ jump, glide

        private void OnJump()
        {
            if (hooking) { letGo = true; return; }
            if (!Playing || !OnFoot || !Airborne || airJumpUsed || slamming) return;
            airJumpUsed = true;
            controller.Launch(JumpSpeed(airJumpHeight, controller.Settings.gravity));
            Sfx.Play(SoundId.Jump, transform.position);
        }

        /// <summary>Take-off speed for a height: v = sqrt(2 g h). Unit-tested.</summary>
        public static float JumpSpeed(float height, float gravity) => Mathf.Sqrt(2f * Mathf.Abs(gravity) * Mathf.Max(0f, height));

        private void SetGlide(bool on)
        {
            controller.FallLimit = on ? glideFallSpeed : (float?)null;
            if (gliderVisual != null && gliderVisual.activeSelf != on) gliderVisual.SetActive(on);
        }

        // ------------------------------------------------------------ hook

        private void OnHook(InputAction.CallbackContext _)
        {
            if (!Playing || !OnFoot || hooking || slamming || Time.time < nextHook) return;
            var cam = Camera.main;
            if (cam == null) return;
            float reach = hookRange * (CaseFile.Solved ? 1.5f : 1f);   // Kerem's key makes the rope longer
            if (!FindAnchor(cam.transform, reach, out var hit))
            {
                GameNotifications.Toast($"Kanca tutunacak yer bulamadı (en fazla {reach:0} m).");
                return;
            }
            StartCoroutine(HookRoutine(hit.point, hit.normal));
        }

        private bool FindAnchor(Transform cam, float reach, out RaycastHit best)
        {
            best = default;
            float nearest = float.MaxValue;
            foreach (var hit in Physics.RaycastAll(cam.position, cam.forward, reach + 8f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.transform.IsChildOf(transform) || hit.distance >= nearest) continue;
                if (hit.collider.GetComponent<Renderer>() == null) continue;   // invisible borders are no anchor
                float d = Vector3.Distance(hit.point, transform.position);
                if (d < 3f || d > reach) continue;
                nearest = hit.distance;
                best = hit;
            }
            return nearest < float.MaxValue;
        }

        private IEnumerator HookRoutine(Vector3 point, Vector3 normal)
        {
            hooking = true;
            letGo = false;
            nextHook = Time.time + hookCooldown;
            controller.Launch(1f);                   // leaves the ground: falling pose, no footsteps
            controller.SetControlEnabled(false);
            Sfx.Play(SoundId.Throw, transform.position);
            if (rope != null) rope.enabled = true;

            Vector3 target = point + normal * (body.radius + 0.15f) + Vector3.down * (normal.y > 0.5f ? 0f : 0.9f);
            float stuck = 0f, end = Time.time + 3f;
            while (Time.time < end && !letGo && stuck < 0.15f && OnFoot)
            {
                Vector3 to = target - transform.position;
                if (to.magnitude < 0.6f) break;
                Vector3 before = transform.position;
                float step = Mathf.Min(hookSpeed * Time.deltaTime, to.magnitude);
                body.Move(to.normalized * step);
                stuck = (transform.position - before).magnitude < step * 0.2f ? stuck + Time.deltaTime : 0f;
                if (rope != null)
                {
                    rope.SetPosition(0, transform.position + Vector3.up * 1.3f);
                    rope.SetPosition(1, point);
                }
                yield return null;
            }

            if (rope != null) rope.enabled = false;
            hooking = false;
            airJumpUsed = false;
            if (PlayerLocator.IsDriving) yield break;   // got into a car on the way: the car owns the controls now
            controller.SetControlEnabled(true);
            bool wall = normal.y < 0.5f;
            controller.Launch(wall ? 8.5f : 2f, wall ? -Vector3.ProjectOnPlane(normal, Vector3.up).normalized * 2f : Vector3.zero);   // hop over the edge
        }

        // ------------------------------------------------------------ slam

        private void OnSlam()
        {
            if (!Playing || !OnFoot || hooking || slamming || !Airborne) return;
            slamming = true;
            SetGlide(false);
            controller.Launch(-slamSpeed);
            Sfx.Play(SoundId.Throw, transform.position);
            StartCoroutine(SlamGuard());
        }

        /// <summary>Safety: a slam that never lands (water, abyss) ends by itself.</summary>
        private IEnumerator SlamGuard()
        {
            yield return new WaitForSeconds(3f);
            EndSlam();
        }

        /// <summary>The courier rides the shock wave: PlayerHealth asks this before it applies fall damage.</summary>
        public bool AbsorbsLanding => slamming;

        private void EndSlam() => slamming = false;

        private void OnLanded()
        {
            if (!slamming) return;
            StartCoroutine(SlamImpact());
        }

        private IEnumerator SlamImpact()
        {
            Vector3 centre = transform.position;
            Sfx.Play(SoundId.Explosion, centre, 0.5f);
            var done = new HashSet<IDamageable>();
            foreach (var c in Physics.OverlapSphere(centre, slamRadius, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c.transform.IsChildOf(transform)) continue;
                var target = c.GetComponentInParent<IDamageable>();
                if (target != null && target.IsAlive && done.Add(target))
                    target.TakeDamage(slamDamage * SlamFalloff(Vector3.Distance(centre, c.transform.position), slamRadius), c.transform.position, gameObject);
                if (c.attachedRigidbody != null && !c.attachedRigidbody.isKinematic)
                    c.attachedRigidbody.AddExplosionForce(6f, centre, slamRadius, 0.6f, ForceMode.VelocityChange);
            }
            yield return null;   // every Landed listener has run by now
            EndSlam();
        }

        /// <summary>Full damage in the middle, a third at the rim, nothing outside. Unit-tested.</summary>
        public static float SlamFalloff(float distance, float radius) =>
            distance >= radius ? 0f : Mathf.Lerp(1f, 0.33f, Mathf.Clamp01(distance / Mathf.Max(0.01f, radius)));

        // ------------------------------------------------------------ echo vision

        private void OnEcho(InputAction.CallbackContext _)
        {
            if (!Playing || !OnFoot || EchoVision || Time.time < nextEcho) return;
            echoEnd = Time.time + echoTime;
            nextEcho = echoEnd + echoCooldown;
            Sfx.Play2D(SoundId.ScanPulse);
            SetEcho(true);
            GameNotifications.Toast(EchoMemory.Nearest(transform.position, out float distance)
                ? $"Yankı görüşü: en yakın iz ~{distance:0} m"
                : "Yankı görüşü: burada geçmişten iz kalmamış.");
        }

        private static void SetEcho(bool on)
        {
            if (EchoVision == on) return;
            EchoVision = on;
            EchoVisionChanged?.Invoke(on);
        }
    }
}
