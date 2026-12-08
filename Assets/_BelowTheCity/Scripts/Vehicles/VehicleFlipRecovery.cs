using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// PART 6 - takla atan araç artık "ters dönüp kalmıyor".
    ///  • Otomatik: araç yan/ters yatıp ~2.5 sn neredeyse durursa kendi kendine tekerleklerinin üstüne döner.
    ///  • Elle: sürücü R'ye (gamepad: D-pad aşağı) basarsa araç hemen doğrultulur (sıkışınca da işe yarar).
    /// Doğrultma: aracı biraz kaldırır, sadece yön (yaw) açısını korur, hızları sıfırlar, zemine yerleştirir.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Vehicle))]
    public sealed class VehicleFlipRecovery : MonoBehaviour
    {
        [Tooltip("transform.up · world up below this counts as tipped over (0.35 ≈ 70°).")]
        [SerializeField, Range(-1f, 1f)] private float tippedUpDot = 0.35f;
        [SerializeField, Min(0f)] private float maxStuckSpeed = 2f;
        [SerializeField, Min(0.2f)] private float autoRecoverDelay = 2.5f;
        [Tooltip("Manual reset is allowed when tipped, or when crawling slower than this (wedged).")]
        [SerializeField, Min(0f)] private float manualMaxSpeed = 4f;
        [SerializeField, Min(0f)] private float cooldown = 1.5f;
        [SerializeField, Min(0f)] private float liftHeight = 0.6f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody body;
        private Vehicle vehicle;
        private PlayerInputReader driverInput;
        private float stuckTime;
        private float lastRecover = -10f;
        private bool hintShown;

        public int RecoveryCount { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            vehicle = GetComponent<Vehicle>();
        }

        private void OnEnable()
        {
            vehicle.DriverEntered += OnEntered;
            vehicle.DriverExited += OnExited;
        }

        private void OnDisable()
        {
            vehicle.DriverEntered -= OnEntered;
            vehicle.DriverExited -= OnExited;
            OnExited();
        }

        private void OnEntered(GameObject driver)
        {
            driverInput = driver.GetComponent<PlayerInputReader>();
            if (driverInput != null) driverInput.ResetVehiclePressed += OnResetPressed;
        }

        private void OnExited()
        {
            if (driverInput != null) driverInput.ResetVehiclePressed -= OnResetPressed;
            driverInput = null;
        }

        private void OnResetPressed()
        {
            float upDot = Vector3.Dot(transform.up, Vector3.up);
            if (CanManualReset(upDot, body.linearVelocity.magnitude, tippedUpDot, manualMaxSpeed)) Recover();
        }

        private void FixedUpdate()
        {
            float upDot = Vector3.Dot(transform.up, Vector3.up);
            bool stuck = IsTipped(upDot, tippedUpDot) && body.linearVelocity.magnitude < maxStuckSpeed;
            stuckTime = NextStuckTime(stuckTime, stuck, Time.fixedDeltaTime);

            if (stuck && vehicle.IsOccupied && !hintShown && stuckTime > 0.6f)
            {
                hintShown = true;
                GameNotifications.Toast("Araç devrildi! Düzeltmek için R (gamepad: D-pad ↓) — ya da birkaç saniye bekle.");
            }
            if (stuckTime >= autoRecoverDelay) Recover();
        }

        /// <summary>Put the vehicle back on its wheels where it is, facing the same way.</summary>
        public void Recover()
        {
            if (Time.time - lastRecover < cooldown) return;
            lastRecover = Time.time;
            stuckTime = 0f;
            hintShown = false;
            RecoveryCount++;

            Quaternion upright = UprightRotation(transform.rotation);
            Vector3 pos = body.position;
            // Find the ground under the car (ignore the car itself by starting above it).
            Vector3 probe = pos + Vector3.up * 4f;
            float groundY = pos.y;
            var hits = Physics.RaycastAll(probe, Vector3.down, 12f, groundMask, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            foreach (var h in hits)
            {
                if (h.rigidbody == body || h.collider.transform.IsChildOf(transform)) continue;
                if (h.distance < best) { best = h.distance; groundY = h.point.y; }
            }
            pos.y = Mathf.Max(pos.y, groundY) + liftHeight;

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = pos;
            body.rotation = upright;
            transform.SetPositionAndRotation(pos, upright);
            Physics.SyncTransforms();
            Sfx.Play(SoundId.Checkpoint, pos, 0.5f);
        }

        // ------------------------------------------------------------------ pure logic (EditMode tests)

        public static bool IsTipped(float upDot, float threshold) => upDot < threshold;

        public static bool CanManualReset(float upDot, float speed, float tippedThreshold, float maxSpeed) =>
            IsTipped(upDot, tippedThreshold) || (speed < maxSpeed && upDot < 0.95f) || speed < 0.5f;

        public static float NextStuckTime(float current, bool stuck, float dt) => stuck ? current + dt : 0f;

        /// <summary>Keeps only the heading (yaw). Uses the car's up/back axis when its nose points straight up or down.</summary>
        public static Quaternion UprightRotation(Quaternion rotation)
        {
            Vector3 fwd = rotation * Vector3.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 0.01f)
            {
                fwd = rotation * Vector3.up;                 // nose vertical: the roof direction gives the heading
                fwd.y = 0f;
                if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
            }
            return Quaternion.LookRotation(fwd.normalized, Vector3.up);
        }
    }
}
