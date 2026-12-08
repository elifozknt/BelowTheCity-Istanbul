using System;
using BelowTheCity.Events;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// WheelCollider ile araç sürüşü: gaz, fren, geri vites, el freni, direksiyon, downforce.
    ///
    /// WheelCollider NEDİR? Gerçek bir silindir değil; tekerlek merkezinden aşağı atılan
    /// bir ışın + yay/amortisör + lastik sürtünme modelidir. Biz ona sadece üç şey söyleriz:
    ///   motorTorque  : tekerleği döndüren kuvvet (N·m). Eksi = geri.
    ///   brakeTorque  : frenleme kuvveti (N·m). Her zaman artı.
    ///   steerAngle   : direksiyon açısı (derece).
    /// Gerisini (kayma, tutunma, süspansiyon) Unity'nin fizik motoru hesaplar.
    ///
    /// Fizik işleri FixedUpdate'te yapılır: Update kare hızına bağlıdır (60/144 fps),
    /// FixedUpdate ise sabit aralıklarla (varsayılan 50 kez/sn) çalışır.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Serializable]
        public struct Axle
        {
            public WheelCollider left;
            public WheelCollider right;
            [Tooltip("Ön aks: direksiyon tekerlekleri.")] public bool steering;
            [Tooltip("Motor gücü alır.")] public bool motor;
            [Tooltip("El freni kilitler (genelde arka).")] public bool handbrake;
        }

        [SerializeField] private VehicleSettings settings;
        [SerializeField] private Axle[] axles = Array.Empty<Axle>();
        [Tooltip("HUD hız göstergesi bunu dinler (km/s).")]
        [SerializeField] private FloatEventChannelSO speedChannel;
        [SerializeField, Min(0.1f)] private float speedBroadcastStep = 0.5f;

        [Header("El freni kayması (drift)")]
        [Tooltip("El freni çekilince arka lastiklerin yanal tutuşu bu oranla çarpılır.")]
        [SerializeField, Range(0.2f, 1f)] private float handbrakeGripMultiplier = 0.55f;

        private Rigidbody body;
        private PlayerInputReader driverInput;
        private float currentSteerAngle;
        private float lastBroadcastSpeed = -1f;
        private float baseSidewaysStiffness = 1f;

        public bool IsDriven { get; private set; }
        /// <summary>PART 6: 1 = full engine power; VehicleDamage lowers it after hard crashes.</summary>
        public float PowerScale { get; set; } = 1f;
        public float ThrottleInput { get; private set; }
        public float SteerInput { get; private set; }
        public bool HandbrakeInput { get; private set; }
        public bool IsBraking { get; private set; }     // fren lambaları için (ileride)
        public bool IsReversing { get; private set; }   // geri vites lambası için (ileride)

        // m/s -> km/s : 3.6 ile çarp
        public float SpeedKmh => body != null ? body.linearVelocity.magnitude * 3.6f : 0f;
        /// <summary>İşaretli hız: ileri artı, geri eksi. Dot ürünü, hızın aracın ön yönündeki payını verir.</summary>
        public float ForwardSpeedKmh => body != null ? Vector3.Dot(body.linearVelocity, transform.forward) * 3.6f : 0f;
        public VehicleSettings Settings => settings;
        public Rigidbody Body => body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();

            // Ağırlık merkezini aşağı çekiyoruz. Yoksa virajda araç kolayca devrilir.
            if (settings != null) body.centerOfMass += settings.centerOfMassOffset;

            // El freni bırakılınca geri döneceğimiz normal yanal tutuş değeri
            foreach (var axle in axles)
            {
                if (axle.handbrake && axle.left != null)
                {
                    baseSidewaysStiffness = axle.left.sidewaysFriction.stiffness;
                    break;
                }
            }

            // Düşük hızda WheelCollider titremesini azaltır (alt adım sayısı)
            if (axles.Length > 0 && axles[0].left != null)
                axles[0].left.ConfigureVehicleSubsteps(5f, 12, 15);
        }

        public void SetDriven(bool driven, GameObject driver)
        {
            IsDriven = driven;
            driverInput = driven && driver != null ? driver.GetComponent<PlayerInputReader>() : null;
            if (!driven) BroadcastSpeed(force: true, value: 0f);
        }

        private void FixedUpdate()
        {
            if (settings == null) return;
            float dt = Time.fixedDeltaTime;

            ReadDriverInput();
            ApplySteering(dt);
            ApplyDriveAndBrakes();
            ApplyHandbrake();       // fren değerinin ÜSTÜNE yazdığı için sonra çalışmalı
            ApplyDownforce();
            BroadcastSpeed(force: false, value: SpeedKmh);
        }

        private void ReadDriverInput()
        {
            if (IsDriven && driverInput != null)
            {
                ThrottleInput = Mathf.Clamp(driverInput.Throttle, -1f, 1f);
                SteerInput = Mathf.Clamp(driverInput.Steer, -1f, 1f);
                HandbrakeInput = driverInput.HandbrakeHeld;
            }
            else
            {
                // Kimse sürmüyorsa: park halinde, el freni çekili
                ThrottleInput = 0f;
                SteerInput = 0f;
                HandbrakeInput = true;
            }
        }

        // ---------------------------------------------------------------------
        // A) DİREKSİYON
        // Hız arttıkça maksimum açı küçülür. 100 km/s'te 32° kırarsan araç takla atar.
        // ---------------------------------------------------------------------
        private void ApplySteering(float dt)
        {
            // 0 = duruyor, 1 = azami hız
            float speed01 = Mathf.Clamp01(SpeedKmh / settings.maxForwardSpeedKmh);

            // Lerp(a, b, t): t=0'da a, t=1'de b. Yavaşta tam açı, hızlıda %40'ı.
            float maxAngle = settings.maxSteerAngle * Mathf.Lerp(1f, settings.highSpeedSteerFactor, speed01);
            float targetAngle = SteerInput * maxAngle;

            // Direksiyon bir anda değil, saniyede steerSpeed derece döner (daha gerçekçi)
            currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, targetAngle, settings.steerSpeed * dt);

            foreach (var axle in axles)
            {
                if (!axle.steering) continue;
                if (axle.left != null) axle.left.steerAngle = currentSteerAngle;
                if (axle.right != null) axle.right.steerAngle = currentSteerAngle;
            }
        }

        // ---------------------------------------------------------------------
        // B) GAZ / FREN / GERİ VİTES
        // Tek tuşlu (W/S) mantık, gerçek arabalardaki gibi:
        //
        //  Tuş  | İleri gidiyorsan | Duruyorsan | Geri gidiyorsan
        //  W    | gaz              | gaz        | FREN
        //  S    | FREN             | geri vites | geri gaz
        //  yok  | motor freni      | motor freni| motor freni
        // ---------------------------------------------------------------------
        private void ApplyDriveAndBrakes()
        {
            float forwardKmh = ForwardSpeedKmh;
            float motor = 0f;
            float brake = 0f;

            if (ThrottleInput > 0.05f)                     // W basılı
            {
                if (forwardKmh < -settings.reverseSwitchSpeedKmh)
                    brake = settings.brakeTorque;          // geri kayıyorken W = önce dur
                else if (forwardKmh < settings.maxForwardSpeedKmh)
                    motor = ThrottleInput * settings.motorTorque * PowerScale; // hız sınırının altındaysa gaz
            }
            else if (ThrottleInput < -0.05f)               // S basılı
            {
                if (forwardKmh > settings.reverseSwitchSpeedKmh)
                    brake = -ThrottleInput * settings.brakeTorque; // ileri gidiyorken S = fren
                else if (-forwardKmh < settings.maxReverseSpeedKmh)
                    motor = ThrottleInput * settings.motorTorque * PowerScale;  // neredeyse durduysa S = geri vites (eksi tork)
            }
            else
            {
                brake = settings.idleBrakeTorque;          // tuş yok: araç yavaşça dursun
            }

            IsBraking = brake > settings.idleBrakeTorque;
            IsReversing = motor < 0f;

            foreach (var axle in axles)
            {
                float axleMotor = axle.motor ? motor : 0f;  // sadece çekiş aksı (arka) motor alır
                SetWheel(axle.left, axleMotor, brake);
                SetWheel(axle.right, axleMotor, brake);
            }
        }

        private static void SetWheel(WheelCollider wheel, float motor, float brake)
        {
            if (wheel == null) return;
            wheel.motorTorque = motor;
            wheel.brakeTorque = brake;
        }

        // ---------------------------------------------------------------------
        // C) EL FRENİ
        // Arka tekerlekleri kilitler; yanal tutuşu da azaltarak kaydırır (drift).
        // ---------------------------------------------------------------------
        private void ApplyHandbrake()
        {
            float stiffness = HandbrakeInput && IsDriven
                ? baseSidewaysStiffness * handbrakeGripMultiplier
                : baseSidewaysStiffness;

            foreach (var axle in axles)
            {
                if (!axle.handbrake) continue;
                ApplyHandbrakeToWheel(axle.left, stiffness);
                ApplyHandbrakeToWheel(axle.right, stiffness);
            }
        }

        private void ApplyHandbrakeToWheel(WheelCollider wheel, float stiffness)
        {
            if (wheel == null) return;

            if (HandbrakeInput)
            {
                wheel.motorTorque = 0f;
                wheel.brakeTorque = settings.handbrakeTorque;
            }

            // WheelFrictionCurve bir STRUCT (değer tipi). wheel.sidewaysFriction.stiffness = x
            // yazarsak bir KOPYAYI değiştirmiş oluruz ve hiçbir şey olmaz. Bu yüzden:
            // kopyala -> değiştir -> geri ata.
            WheelFrictionCurve friction = wheel.sidewaysFriction;
            friction.stiffness = stiffness;
            wheel.sidewaysFriction = friction;
        }

        // ---------------------------------------------------------------------
        // D) DOWNFORCE
        // Hıza orantılı aşağı kuvvet: yüksek hızda araç yola "yapışır".
        // ---------------------------------------------------------------------
        private void ApplyDownforce()
        {
            bool anyWheelGrounded = false;
            foreach (var axle in axles)
            {
                if ((axle.left != null && axle.left.isGrounded) || (axle.right != null && axle.right.isGrounded))
                {
                    anyWheelGrounded = true;
                    break;
                }
            }

            // Havadaysa (rampadan uçtuysa) itmiyoruz, yoksa taş gibi düşer
            if (!anyWheelGrounded) return;

            body.AddForce(-transform.up * (settings.downforce * body.linearVelocity.magnitude));
        }

        // ---------------- HUD ----------------

        // Hızı her karede değil, 0.5 km/s'ten fazla değişince yayınlıyoruz (event tabanlı HUD).
        private void BroadcastSpeed(bool force, float value)
        {
            if (speedChannel == null || !(IsDriven || force)) return;
            if (!force && Mathf.Abs(value - lastBroadcastSpeed) < speedBroadcastStep) return;
            lastBroadcastSpeed = value;
            speedChannel.Raise(value);
        }

        private void OnDrawGizmosSelected()
        {
            var rb = body != null ? body : GetComponent<Rigidbody>();
            if (rb == null) return;
            Gizmos.color = Color.yellow;
            Vector3 com = Application.isPlaying ? rb.worldCenterOfMass
                : transform.TransformPoint(rb.centerOfMass + (settings != null ? settings.centerOfMassOffset : Vector3.zero));
            Gizmos.DrawSphere(com, 0.12f); // sarı küre = ağırlık merkezi
        }
    }
}
