using System;
using BelowTheCity.Events;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// WheelCollider driving: throttle, brake, reverse, handbrake, steering, downforce.
    ///
    /// ┌──────────────────────────────────────────────────────────────────────────┐
    /// │ STUDENT-OWNED GAMEPLAY CODE. Plumbing (input read, speed properties,     │
    /// │ HUD event, axle data) is provided. Fill the TODO(STUDENT) methods        │
    /// │ following Docs/STUDENT_GUIDE_PART1.md §2. Until then the van stays put.  │
    /// └──────────────────────────────────────────────────────────────────────────┘
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Serializable]
        public struct Axle
        {
            public WheelCollider left;
            public WheelCollider right;
            [Tooltip("Front axle: steering wheels.")] public bool steering;
            [Tooltip("Receives motor torque.")] public bool motor;
            [Tooltip("Locked by the handbrake (usually rear).")] public bool handbrake;
        }

        [SerializeField] private VehicleSettings settings;
        [SerializeField] private Axle[] axles = Array.Empty<Axle>();
        [Tooltip("HUD speedometer listens to this (km/h).")]
        [SerializeField] private FloatEventChannelSO speedChannel;
        [SerializeField, Min(0.1f)] private float speedBroadcastStep = 0.5f;

        private Rigidbody body;
        private PlayerInputReader driverInput;
        private float currentSteerAngle;
        private float lastBroadcastSpeed = -1f;

        public bool IsDriven { get; private set; }
        public float ThrottleInput { get; private set; }
        public float SteerInput { get; private set; }
        public bool HandbrakeInput { get; private set; }

        public float SpeedKmh => body != null ? body.linearVelocity.magnitude * 3.6f : 0f;
        /// <summary>Signed: positive forward, negative reversing.</summary>
        public float ForwardSpeedKmh => body != null ? Vector3.Dot(body.linearVelocity, transform.forward) * 3.6f : 0f;
        public VehicleSettings Settings => settings;
        public Rigidbody Body => body;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (settings != null) body.centerOfMass += settings.centerOfMassOffset;
        }

        public void SetDriven(bool driven, GameObject driver)
        {
            IsDriven = driven;
            driverInput = driven && driver != null ? driver.GetComponent<PlayerInputReader>() : null;
            if (!driven) BroadcastSpeed(force: true, overrideValue: 0f);
        }

        private void FixedUpdate()
        {
            if (settings == null) return;
            float dt = Time.fixedDeltaTime;

            ReadDriverInput();
            ApplySteering(dt);
            ApplyDriveAndBrakes();
            ApplyHandbrake();
            ApplyDownforce();
            BroadcastSpeed(force: false, overrideValue: SpeedKmh);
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
                ThrottleInput = 0f;
                SteerInput = 0f;
                HandbrakeInput = !IsDriven; // parked = handbrake on
            }
        }

        // =====================================================================
        // TODO(STUDENT) A — Steering (Guide §2.2)
        //   a) speed01 = Mathf.Clamp01(SpeedKmh / settings.maxForwardSpeedKmh);
        //   b) maxAngle = settings.maxSteerAngle * Mathf.Lerp(1f, settings.highSpeedSteerFactor, speed01);
        //   c) target = SteerInput * maxAngle;
        //   d) currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, target, settings.steerSpeed * dt);
        //   e) foreach axle with steering: left.steerAngle = right.steerAngle = currentSteerAngle;
        // =====================================================================
        private void ApplySteering(float dt)
        {
        }

        // =====================================================================
        // TODO(STUDENT) B — Throttle / brake / reverse (Guide §2.3)
        //   fwd = ForwardSpeedKmh;  motor = 0;  brake = 0;
        //   if ThrottleInput > 0.05:
        //        if fwd < -settings.reverseSwitchSpeedKmh  -> brake = settings.brakeTorque   (rolling backwards: brake first)
        //        else if fwd < settings.maxForwardSpeedKmh -> motor = ThrottleInput * settings.motorTorque
        //   else if ThrottleInput < -0.05:
        //        if fwd > settings.reverseSwitchSpeedKmh   -> brake = -ThrottleInput * settings.brakeTorque
        //        else if -fwd < settings.maxReverseSpeedKmh -> motor = ThrottleInput * settings.motorTorque  (negative = reverse)
        //   else brake = settings.idleBrakeTorque;   (engine braking / parked)
        //   Apply: wheel.motorTorque = axle.motor ? motor : 0;  wheel.brakeTorque = brake;  (both wheels)
        //   Expose IsReversing / IsBraking properties if you want brake lights (PART 4).
        // =====================================================================
        private void ApplyDriveAndBrakes()
        {
        }

        // =====================================================================
        // TODO(STUDENT) C — Handbrake (Guide §2.4)
        //   if HandbrakeInput: for axles with handbrake -> brakeTorque = settings.handbrakeTorque,
        //   motorTorque = 0. Optional drift feel: lower sidewaysFriction.stiffness on those
        //   wheels while held (copy the WheelFrictionCurve struct, edit, assign back).
        //   Must run AFTER ApplyDriveAndBrakes so it overrides the brake value.
        // =====================================================================
        private void ApplyHandbrake()
        {
        }

        // =====================================================================
        // TODO(STUDENT) D — Downforce (Guide §2.5)
        //   body.AddForce(-transform.up * settings.downforce * body.linearVelocity.magnitude);
        //   Only while at least one wheel isGrounded (wheel.isGrounded).
        // =====================================================================
        private void ApplyDownforce()
        {
        }

        // ---------------- Plumbing (provided) ----------------

        private void BroadcastSpeed(bool force, float overrideValue)
        {
            if (speedChannel == null || !(IsDriven || force)) return;
            if (!force && Mathf.Abs(overrideValue - lastBroadcastSpeed) < speedBroadcastStep) return;
            lastBroadcastSpeed = overrideValue;
            speedChannel.Raise(overrideValue);
        }

        /// <summary>Helper for your TODOs: iterate every wheel with its axle.</summary>
        private void ForEachWheel(Action<WheelCollider, Axle> action)
        {
            foreach (var axle in axles)
            {
                if (axle.left != null) action(axle.left, axle);
                if (axle.right != null) action(axle.right, axle);
            }
        }

        private void OnDrawGizmosSelected()
        {
            var rb = body != null ? body : GetComponent<Rigidbody>();
            if (rb == null) return;
            Gizmos.color = Color.yellow;
            Vector3 com = Application.isPlaying ? rb.worldCenterOfMass
                : transform.TransformPoint(rb.centerOfMass + (settings != null ? settings.centerOfMassOffset : Vector3.zero));
            Gizmos.DrawSphere(com, 0.12f);
        }
    }
}
