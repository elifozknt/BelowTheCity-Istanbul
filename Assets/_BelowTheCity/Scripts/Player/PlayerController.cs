using System;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.Player
{
    /// <summary>
    /// Üçüncü şahıs karakter hareketi (CharacterController tabanlı).
    ///
    /// NASIL ÇALIŞIR? Her karede (Update) sırasıyla:
    ///   1) Yerde miyim?                         -> UpdateGrounding
    ///   2) Nereye, ne hızla gitmek istiyorum?    -> ComputeDesiredPlanarVelocity
    ///   3) Mevcut hızı o hedefe yavaşça yaklaştır -> Accelerate
    ///   4) Karakteri gittiği yöne çevir          -> RotateTowards
    ///   5) Zıplama + yerçekimi                   -> HandleJumpAndGravity
    ///   6) Hepsini tek seferde uygula            -> controller.Move
    ///
    /// Yatay hız (planarVelocity) ve dikey hız (verticalVelocity) AYRI tutulur.
    /// Böylece zıplarken yürüme hızın bozulmaz, yürürken yerçekimi bozulmaz.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerMotorSettings settings;   // tüm ayarlar burada (SO_PlayerMotor)
        [SerializeField] private PlayerInputReader input;        // klavye/gamepad değerleri
        [SerializeField] private CameraLookController cameraLook; // kameranın yatay açısı (yaw)

        private CharacterController controller;

        // --- Anlık durum ---
        private Vector3 planarVelocity;      // dünya uzayında XZ hızı (m/s)
        private float verticalVelocity;      // Y hızı (m/s) - zıplama artı, düşme eksi
        private bool isGrounded;
        private float lastGroundedTime = float.NegativeInfinity;    // en son ne zaman yerdeydim
        private float lastJumpPressedTime = float.NegativeInfinity; // en son ne zaman Space'e bastım
        private float turnVelocity;          // SmoothDampAngle'ın kendi iç hafızası
        private bool controlEnabled = true;

        public Vector3 Velocity => planarVelocity + Vector3.up * verticalVelocity;
        public float PlanarSpeed => planarVelocity.magnitude;
        public bool IsGrounded => isGrounded;
        public bool IsSprinting { get; private set; }
        /// <summary>X toggles sneaking: slow, quiet, harder for robots to see.</summary>
        public bool IsCrouching { get; private set; }
        /// <summary>PART 8: while aiming, the body faces the camera (strafe) instead of the walking direction.</summary>
        public float? AimYaw { get; set; }
        public PlayerMotorSettings Settings => settings;

        /// <summary>Zıplama başladığında (animasyon/ses dinler).</summary>
        public event Action Jumped;
        /// <summary>Havadan yere değdiği karede.</summary>
        public event Action Landed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            if (input != null) { input.JumpPressed += OnJumpPressed; input.CrouchPressed += ToggleCrouch; }
            PlayerLocator.Register(transform);   // NPC'ler, GPS, görevler oyuncuyu buradan bulur
        }

        private void OnDisable()
        {
            if (input != null) { input.JumpPressed -= OnJumpPressed; input.CrouchPressed -= ToggleCrouch; }
            SetCrouch(false);
            PlayerLocator.Unregister(transform);
        }

        // Space'e basıldığı ANI kaydediyoruz; zıplamayı hemen yapmıyoruz.
        // Böylece "jump buffer" yapabiliyoruz (aşağıda 5. adım).
        private void OnJumpPressed() { lastJumpPressedTime = Time.time; SetCrouch(false); }

        private void ToggleCrouch() => SetCrouch(!IsCrouching && controlEnabled && isGrounded);

        private void SetCrouch(bool on)
        {
            IsCrouching = on;
            PlayerLocator.Visibility = on && settings != null ? settings.crouchVisibility : 1f;
        }

        private void Update()
        {
            if (!controlEnabled || settings == null || input == null || !controller.enabled) return;

            float dt = Time.deltaTime;

            UpdateGrounding();
            Vector3 desired = ComputeDesiredPlanarVelocity();
            planarVelocity = Accelerate(planarVelocity, desired, dt);
            RotateTowards(desired);
            HandleJumpAndGravity(dt);

            // Hız (m/s) x süre (s) = bu karedeki yer değiştirme (m)
            controller.Move(Velocity * dt);
        }

        // ---------------------------------------------------------------------
        // 1) YERDE MİYİM?
        // controller.isGrounded, bir ÖNCEKİ Move çağrısının sonucudur:
        // "aşağı doğru hareket ederken bir şeye çarptım mı?"
        // ---------------------------------------------------------------------
        private void UpdateGrounding()
        {
            bool wasGrounded = isGrounded;
            isGrounded = controller.isGrounded || carriedOnGround;
            carriedOnGround = false;

            if (isGrounded) lastGroundedTime = Time.time;

            // Önceki karede havadaydım, şimdi yerdeyim => iniş anı
            if (!wasGrounded && isGrounded) Landed?.Invoke();
        }

        // ---------------------------------------------------------------------
        // 2) HEDEF HIZ (kameraya göre)
        // W tuşu dünyanın kuzeyine değil, KAMERANIN baktığı yöne götürmeli.
        // ---------------------------------------------------------------------
        private Vector3 ComputeDesiredPlanarVelocity()
        {
            // Klavyede çapraz (W+D) basınca vektör uzunluğu 1.41 olur;
            // ClampMagnitude ile 1'e sınırlıyoruz ki çapraz gidiş daha hızlı olmasın.
            Vector2 move = Vector2.ClampMagnitude(input.Move, 1f);

            // Sadece kameranın YATAY açısını kullanıyoruz (pitch değil).
            // Pitch'i de kullansaydık yukarı bakınca karakter yavaşlardı.
            float yaw = cameraLook != null ? cameraLook.Yaw : transform.eulerAngles.y;
            Quaternion cameraYaw = Quaternion.Euler(0f, yaw, 0f);

            // Girdi (x = sağ/sol, y = ileri/geri) -> 3D yön (x, 0, z), sonra kameraya göre döndür
            Vector3 direction = cameraYaw * new Vector3(move.x, 0f, move.y);

            IsSprinting = input.SprintHeld && move.sqrMagnitude > 0.01f;
            if (IsSprinting && IsCrouching) SetCrouch(false);   // Shift stands up and runs
            float speed = IsSprinting ? settings.runSpeed : IsCrouching ? settings.crouchSpeed : settings.walkSpeed;

            // direction'ın uzunluğu = çubuğa ne kadar bastığın (0..1).
            // Gamepad çubuğunu yarım itersen yarım hızla yürürsün.
            return direction * speed;
        }

        // ---------------------------------------------------------------------
        // 3) İVME
        // Hız bir anda hedefe zıplamasın; saniyede "accel" m/s kadar yaklaşsın.
        // MoveTowards sabit ivme verir ve kare hızından bağımsızdır (dt ile çarpıyoruz).
        // ---------------------------------------------------------------------
        private Vector3 Accelerate(Vector3 current, Vector3 target, float dt)
        {
            // Havada daha az kontrol: düşük ivme
            float accel = isGrounded ? settings.groundAcceleration : settings.airAcceleration;
            return Vector3.MoveTowards(current, target, accel * dt);
        }

        // ---------------------------------------------------------------------
        // 4) GİTTİĞİ YÖNE DÖN
        // ---------------------------------------------------------------------
        private void RotateTowards(Vector3 desired)
        {
            if (AimYaw.HasValue)
            {
                float aimed = Mathf.SmoothDampAngle(transform.eulerAngles.y, AimYaw.Value, ref turnVelocity, 0.04f);
                transform.rotation = Quaternion.Euler(0f, aimed, 0f);
                return;
            }
            // Hareket yoksa dönme (yoksa karakter durunca kuzeye döner)
            if (desired.sqrMagnitude < 0.01f) return;

            // Atan2(x, z): XZ düzlemindeki bir yönün açısını derece cinsinden verir
            float targetYaw = Mathf.Atan2(desired.x, desired.z) * Mathf.Rad2Deg;

            // SmoothDampAngle, 350° -> 10° geçişinde kısa yoldan (20°) döner.
            // Lerp kullansaydık 340° geri dönerdi.
            float yaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetYaw,
                ref turnVelocity, settings.rotationSmoothTime);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        // ---------------------------------------------------------------------
        // 5) ZIPLAMA + YERÇEKİMİ
        // Coyote time: kenardan düştükten sonra 0.12 sn boyunca hâlâ zıplayabilirsin.
        // Jump buffer: yere inmeden 0.12 sn önce bastıysan, inince zıplar.
        // İkisi de oyunu "affedici" ve akıcı hissettirir.
        // ---------------------------------------------------------------------
        private void HandleJumpAndGravity(float dt)
        {
            bool jumpBuffered = Time.time - lastJumpPressedTime <= settings.jumpBufferTime;
            bool coyoteOk = Time.time - lastGroundedTime <= settings.coyoteTime;

            if (jumpBuffered && coyoteOk)
            {
                // Fizik: h yüksekliğe çıkmak için gereken ilk hız v = sqrt(2 * g * h)
                // gravity negatif (-20) olduğu için -2 ile çarpıyoruz.
                verticalVelocity = Mathf.Sqrt(settings.jumpHeight * -2f * settings.gravity);

                // Zıplamayı "harca": aynı basışla ikinci kez zıplamasın
                lastJumpPressedTime = float.NegativeInfinity;
                lastGroundedTime = float.NegativeInfinity;
                isGrounded = false;

                Jumped?.Invoke();
                return;
            }

            if (isGrounded && verticalVelocity < 0f)
            {
                // Yerdeyken hızı 0 değil küçük bir eksi değer yapıyoruz:
                // karakter rampadan inerken zemine yapışık kalır, sekmez.
                verticalVelocity = settings.groundedStickVelocity;
            }
            else
            {
                // Havada: her saniye hız "gravity" kadar azalır (aşağı doğru artar)
                verticalVelocity += settings.gravity * dt;
            }

            // Çok yüksekten düşünce hız sonsuza gitmesin
            // (süzülürken FallLimit bu sınırı daha da düşürür)
            verticalVelocity = Mathf.Max(verticalVelocity, -(FallLimit ?? settings.maxFallSpeed));
        }

        // ---------------- Yardımcılar ----------------

        /// <summary>PART 15: süzülürken en yüksek düşme hızı (m/s). null = normal düşüş.</summary>
        public float? FallLimit { get; set; }

        /// <summary>PART 15: karakteri havaya fırlatır ya da (eksi değerle) aşağı iter: çift zıplama, kanca, çakılma.</summary>
        public void Launch(float vertical, Vector3 planar = default)
        {
            verticalVelocity = vertical;
            planarVelocity += planar;
            isGrounded = false;
            lastGroundedTime = float.NegativeInfinity;      // coyote ile bir daha zıplamasın
            lastJumpPressedTime = float.NegativeInfinity;
        }

        private bool carriedOnGround;

        /// <summary>
        /// Asansör gibi bir platform oyuncuyu taşırken çağırır. Yukarı doğru Move, isGrounded'ı false yapar;
        /// bunu saklamazsak oyuncu "düşüyor" sayılır, hız birikir ve asansör durunca düşme hasarıyla ölür.
        /// </summary>
        public void Carry(Vector3 delta)
        {
            if (!controller.enabled) return;
            carriedOnGround |= controller.isGrounded;
            controller.Move(delta);
        }

        /// <summary>Güvenli ışınlama: CharacterController açıkken transform'u değiştirirsen geri çeker.</summary>
        public void Teleport(Vector3 position, Quaternion rotation)
        {
            bool wasEnabled = controller.enabled;
            controller.enabled = false;
            transform.SetPositionAndRotation(position, rotation);
            controller.enabled = wasEnabled;
            planarVelocity = Vector3.zero;
            verticalVelocity = 0f;
            if (cameraLook != null) cameraLook.SetYaw(rotation.eulerAngles.y);
        }

        /// <summary>Araca binince kontrolü kapatmak için.</summary>
        public void SetControlEnabled(bool value)
        {
            controlEnabled = value;
            if (!value)
            {
                planarVelocity = Vector3.zero;
                verticalVelocity = 0f;
                IsSprinting = false;
                SetCrouch(false);
            }
        }
    }
}
