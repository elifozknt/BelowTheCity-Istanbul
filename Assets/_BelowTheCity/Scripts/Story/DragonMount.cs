using System;
using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Events;
using BelowTheCity.Input;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using BelowTheCity.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 16: the dragon of Taksim. A stone statue until all three backup generators run, then it wakes up.
    /// It is an IDrivable like the cars, so F, the vehicle camera and the driving keys work without extra code:
    ///   W faster, S brake/hover, A/D turn, Space up, C or Ctrl down, Shift sprint, E breath of light, F get off (on the ground).
    /// Movement is by hand: forward speed + vertical speed, a sphere cast ahead so it slides along houses.
    /// </summary>
    public sealed class DragonMount : MonoBehaviour, IDrivable
    {
        public const string AwakeFlag = "dragon.awake", RiddenFlag = "dragon.ridden", Id = "dragon";

        [SerializeField] private DragonRig rig;
        [SerializeField] private Transform model, seat, cameraTarget, mouth;
        [SerializeField] private ParticleSystem breath;
        [SerializeField] private AudioSource roar;
        [SerializeField] private Light heart;
        [Tooltip("PART 19: warm lights behind and in front of the saddle, only while somebody rides.")]
        [SerializeField] private Light[] riderLights = new Light[0];
        [SerializeField] private FloatEventChannelSO speedChannel;

        [Header("Flight")]
        [SerializeField, Min(1f)] private float cruise = 15f;
        [SerializeField, Min(1f)] private float fast = 27f;
        [SerializeField, Min(1f)] private float sprint = 40f;
        [SerializeField, Min(1f)] private float acceleration = 15f;
        [SerializeField, Min(1f)] private float climb = 11f;
        [SerializeField, Min(1f)] private float turn = 72f;
        [SerializeField, Min(0.5f)] private float bodyRadius = 1.5f;
        [SerializeField] private Vector3 areaMin = new Vector3(-210f, 0f, -150f), areaMax = new Vector3(230f, 115f, 640f);

        [Header("Keys")]
        [SerializeField] private InputAction upKey = new InputAction("Yuksel", InputActionType.Button, "<Keyboard>/space");
        [SerializeField] private InputAction downKey = new InputAction("Alcal", InputActionType.Button, "<Keyboard>/c");
        [SerializeField] private InputAction sprintKey = new InputAction("Hizlan", InputActionType.Button, "<Keyboard>/shift");
        [SerializeField] private InputAction breathKey = new InputAction("Nefes", InputActionType.Button, "<Keyboard>/e");

        public const string KeysText = "<size=85%><color=#FF739E><b>EJDERHADA</b></color></size>\n<b>Space</b><pos=34%>Havalan, yüksel\n<b>C</b><pos=34%>Alçal\n<b>W / S</b><pos=34%>Hızlan / yavaşla\n<b>A / D</b><pos=34%>Dön\n<b>Shift</b><pos=34%>Rüzgâr gibi uç\n<b>E</b><pos=34%>Işık nefesi\n<b>F</b><pos=34%>Yere konunca in";

        /// <summary>The same keys in one row, at the top of the screen for the whole flight.</summary>
        public const string KeysRow = "<b>Space</b> yüksel   •   <b>C</b> alçal   •   <b>W</b> hızlan   •   <b>S</b> yavaşla   •   <b>A D</b> dön   •   <b>Shift</b> çok hızlı   •   <b>E</b> ışık nefesi   •   <b>F</b> in (yerde)";

        private const float SeaLevel = 2.5f;

        public event Action TookOff;
        public bool IsAwake { get; private set; }
        public bool IsRidden => occupied;
        public bool Grounded { get; private set; } = true;
        public float Speed { get; private set; }

        private readonly RaycastHit[] hits = new RaycastHit[24];
        private readonly Collider[] touched = new Collider[24];
        private PlayerInputReader input;
        private float vertical, bank, tilt, nextBreath, breathEnd, orbitAngle;
        private bool occupied;
        private Vector3? orbitCentre;
        private float orbitRadius;

        // ---- IDrivable
        public string VehicleId => Id;
        public Transform SeatPoint => seat;
        public Transform CameraTarget => cameraTarget;
        public bool IsOccupied => occupied || !IsAwake || orbitCentre.HasValue;   // a statue offers no "F"
        public float SpeedKmh => Speed * 3.6f;
        public bool CanExitNow => Grounded && Speed < 3f;

        private static bool Playing => GameManager.Instance == null || GameManager.Instance.State == GameState.Playing;

        private void Start()
        {
            var w = WorldStateManager.Instance;
            IsAwake = w != null && w.HasFlag(AwakeFlag);
            bool alive = IsAwake || orbitCentre.HasValue;   // the menu may have started the flight already
            rig.SetAsleep(!alive);
            if (heart != null) heart.enabled = alive;
            LightRider();
            if (w != null) w.FlagChanged += OnFlag;
            if (!IsAwake && w != null && CityDistricts.Running(w.Data) >= CityDistricts.Count) Wake();
        }

        private void OnDestroy()
        {
            if (WorldStateManager.Instance != null) WorldStateManager.Instance.FlagChanged -= OnFlag;
            SetKeys(false);
        }

        private void OnFlag(string id, bool value)
        {
            if (!IsAwake && CityDistricts.Running(WorldStateManager.Instance.Data) >= CityDistricts.Count) Wake();
        }

        public void Wake()
        {
            if (IsAwake) return;
            IsAwake = true;
            if (WorldStateManager.Instance != null) WorldStateManager.Instance.SetFlag(AwakeFlag);
            rig.SetAsleep(false);
            if (heart != null) heart.enabled = true;
            if (roar != null) roar.Play();
            CameraShake.Shake(transform.position, 0.8f, 150f);
            MissionEvents.Report(ObjectiveType.Interact, AwakeFlag);   // PART 20: a step of chapter 3
        }

        /// <summary>The finale: circles a place by itself. A fixed ring, no AI.</summary>
        public void Orbit(Vector3 centre, float radius)
        {
            Wake();
            Circle(centre, radius);
        }

        /// <summary>Only the flight, without waking the dragon in the save (main menu).</summary>
        public void Circle(Vector3 centre, float radius)
        {
            rig.SetAsleep(false);
            if (heart != null) heart.enabled = true;
            orbitCentre = centre;
            orbitRadius = radius;
            Grounded = false;
        }

        public bool TryEnter(GameObject driver)
        {
            if (IsOccupied) return false;
            input = driver.GetComponentInChildren<PlayerInputReader>();
            occupied = true;
            LightRider();
            SetKeys(true);
            StoryPanel.Keys(true);
            return true;
        }

        public void Exit()
        {
            occupied = false;
            LightRider();
            input = null;
            SetKeys(false);
            StoryPanel.Keys(false);
            Speed = 0f;
            if (speedChannel != null) speedChannel.Raise(0f);
        }

        private void LightRider()
        {
            foreach (var l in riderLights) if (l != null) l.enabled = occupied;
        }

        private void SetKeys(bool on)
        {
            foreach (var k in new[] { upKey, downKey, sprintKey, breathKey }) if (on) k.Enable(); else k.Disable();
        }

        public bool TryGetExitPose(out Vector3 position, out float yaw)
        {
            yaw = transform.eulerAngles.y;
            foreach (float side in new[] { 3f, -3f })
            {
                position = transform.position + transform.right * side;
                if (!Ground(position + Vector3.up * 1.5f, out float y) || Mathf.Abs(y - transform.position.y) > 1.2f) continue;
                position.y = y + 0.05f;
                if (!Physics.CheckCapsule(position + Vector3.up * 0.5f, position + Vector3.up * 1.5f, 0.35f, ~0, QueryTriggerInteraction.Ignore)) return true;
            }
            position = transform.position + transform.right * 3f + Vector3.up * 0.3f;
            return Ground(position + Vector3.up, out _);
        }

        // ------------------------------------------------------------ every frame

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (orbitCentre.HasValue) { FlyRing(dt); return; }
            if (occupied && Playing && input != null) Fly(dt);
            rig.Spread = Grounded ? 0f : 1f;
            rig.BeatRate = vertical > 2f ? 1.7f : Speed > fast + 2f ? 1.4f : 0.75f;
            rig.JawOpen = Time.time < breathEnd ? 1f : 0f;
            model.localRotation = Quaternion.Euler(tilt, 0f, bank);
        }

        private void Fly(float dt)
        {
            bool up = upKey.IsPressed(), down = downKey.IsPressed();
            if (breathKey.WasPressedThisFrame() && Time.time >= nextBreath) Breathe();

            float throttle = input.Throttle, steer = input.Steer;
            float want = Grounded ? Mathf.Clamp(throttle, -0.4f, 1f) * 5f : TargetSpeed(throttle, sprintKey.IsPressed(), cruise, fast, sprint);
            Speed = Mathf.MoveTowards(Speed, want, acceleration * (Grounded ? 1f : throttle < 0f ? 1.6f : 1f) * dt);
            transform.Rotate(0f, steer * turn * (Grounded ? 0.9f : 1f) * dt, 0f);

            if (Grounded && up)
            {
                Grounded = false;
                vertical = climb;
                Sfx.Play(SoundId.SlowMoWhoosh, transform.position);
                TookOff?.Invoke();
                if (WorldStateManager.Instance != null) WorldStateManager.Instance.SetFlag(RiddenFlag);
                MissionEvents.Report(ObjectiveType.Interact, RiddenFlag);
            }
            float wantVertical = Grounded ? 0f : up ? climb : down ? -climb * 1.25f : 0f;
            vertical = Mathf.MoveTowards(vertical, wantVertical, climb * 2.6f * dt);
            bank = Mathf.Lerp(bank, Grounded ? 0f : -steer * 30f, 1f - Mathf.Exp(-4f * dt));
            tilt = Mathf.Lerp(tilt, Grounded ? 0f : -vertical * 1.7f, 1f - Mathf.Exp(-4f * dt));

            Move((transform.forward * Speed + Vector3.up * vertical) * dt);
            if (speedChannel != null) speedChannel.Raise(SpeedKmh);
        }

        /// <summary>W: fast (Shift: sprint), nothing: cruise, S: hover. Unit-tested.</summary>
        public static float TargetSpeed(float throttle, bool sprinting, float cruise, float fast, float sprint) =>
            throttle < -0.1f ? 0f : throttle > 0.1f ? (sprinting ? sprint : fast) : cruise;

        private void Move(Vector3 delta)
        {
            delta = Slide(Slide(delta));
            Vector3 p = transform.position + delta;
            p.x = Mathf.Clamp(p.x, areaMin.x, areaMax.x);
            p.z = Mathf.Clamp(p.z, areaMin.z, areaMax.z);
            p.y = Mathf.Min(p.y, areaMax.y);

            bool land = Ground(p + Vector3.up * 2f, out float y) && y > -0.5f;
            if (Grounded)
            {
                if (land && Mathf.Abs(y - p.y) < 0.9f) p.y = y;
                else { p = transform.position; Speed = 0f; }          // no step over edges on foot: take off instead
            }
            else if (land && p.y <= y + 0.05f)
            {
                p.y = y;
                if (vertical <= 0f && Speed < cruise + 2f) { Grounded = true; Sfx.Play(SoundId.Land, p); CameraShake.Shake(p, 0.25f); }
                vertical = Mathf.Max(0f, vertical);
            }
            else if (!land && p.y < SeaLevel) { p.y = SeaLevel; vertical = Mathf.Max(0f, vertical); }
            transform.position = p;
        }

        /// <summary>Removes the part of the step that would go into a wall.</summary>
        private Vector3 Slide(Vector3 delta)
        {
            float length = delta.magnitude;
            if (length < 0.0001f) return delta;
            Vector3 centre = transform.position + Vector3.up * (bodyRadius + 0.6f);
            int n = Physics.SphereCastNonAlloc(centre, bodyRadius, delta / length, hits, length + 0.4f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                if (!Solid(hits[i].collider) || hits[i].distance <= 0f) continue;
                if (Grounded && hits[i].normal.y > 0.6f) continue;
                if (Vector3.Dot(delta, hits[i].normal) < 0f) delta = Vector3.ProjectOnPlane(delta, hits[i].normal);
            }
            return delta;
        }

        /// <summary>Own parts, people and the invisible borders of the walking area do not stop the dragon.</summary>
        private bool Solid(Collider c) =>
            c != null && !c.transform.IsChildOf(transform) && c.GetComponent<Renderer>() != null && c.GetComponentInParent<IDamageable>() == null;

        private bool Ground(Vector3 from, out float y)
        {
            y = float.MinValue;
            int n = Physics.RaycastNonAlloc(from, Vector3.down, hits, 200f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (Solid(hits[i].collider)) y = Mathf.Max(y, hits[i].point.y);
            return y > float.MinValue;
        }

        private void Breathe()
        {
            nextBreath = Time.time + 2.2f;
            breathEnd = Time.time + 1.3f;
            if (breath != null) breath.Play();
            if (roar != null) roar.Play();
            Vector3 centre = mouth.position + transform.forward * 9f;
            int n = Physics.OverlapSphereNonAlloc(centre, 7f, touched, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                if (touched[i].transform.IsChildOf(transform)) continue;
                var target = touched[i].GetComponentInParent<IDamageable>();
                if (target != null && target.IsAlive) target.TakeDamage(120f, touched[i].transform.position, gameObject);
            }
        }

        private void FlyRing(float dt)
        {
            orbitAngle += cruise * 1.2f / orbitRadius * dt;
            Vector3 c = orbitCentre.Value;
            Vector3 p = c + new Vector3(Mathf.Cos(orbitAngle), 0f, Mathf.Sin(orbitAngle)) * orbitRadius + Vector3.up * Mathf.Sin(orbitAngle * 0.7f) * 3f;
            Vector3 d = p - transform.position;
            transform.position = p;
            d.y = 0f;
            if (d.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(d);
            model.localRotation = Quaternion.Euler(0f, 0f, 24f);
            rig.Spread = 1f;
            rig.BeatRate = 0.9f;
            if (Time.time >= nextBreath && Mathf.Repeat(orbitAngle, Mathf.PI) < 0.1f) { nextBreath = Time.time + 4f; breathEnd = Time.time + 1.3f; if (breath != null) breath.Play(); }
            rig.JawOpen = Time.time < breathEnd ? 1f : 0f;
        }
    }
}
