using BelowTheCity.Core;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Kinematic platform moving between its start and start + travel (lift, ferry deck...).
    /// A CharacterController standing in its rider trigger is carried with it (Move by the same delta).
    /// Can require a world flag / power to run.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private Vector3 travel = new Vector3(0f, 8f, 0f);
        [SerializeField, Min(0.1f)] private float speed = 2f;
        [SerializeField, Min(0f)] private float waitAtEnds = 2.5f;
        [Tooltip("Lift: stays at its end until someone steps on, or comes when the player is at the other end.")]
        [SerializeField] private bool waitForRider;
        [Tooltip("Only runs while this condition holds (empty = always).")]
        [SerializeField] private WorldCondition runCondition;
        [Tooltip("Optional looping motor hum, playing only while the platform moves.")]
        [SerializeField] private AudioSource motorAudio;

        private Vector3 start;
        private float t;          // 0 = start, 1 = end
        private int direction = 1;
        private float waitTimer;
        private CharacterController rider;
        private PlayerController riderPlayer;
        private bool boarded;     // stepped on since the last stop

        private void Awake()
        {
            start = transform.position;
            var body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.None; // moved in Update together with the rider
        }

        private bool CanRun => WorldStateManager.Instance == null || runCondition.Evaluate(WorldStateManager.Instance.Data);

        private void Update()
        {
            bool atEnd = t <= 0f || t >= 1f;
            bool hold = waitForRider && atEnd && !ShouldLeave(boarded, OtherEndIsCloser());
            bool moving = CanRun && waitTimer <= 0f && !hold;
            if (motorAudio != null && motorAudio.clip != null && moving != motorAudio.isPlaying)
            {
                if (moving) motorAudio.Play(); else motorAudio.Stop();
            }
            if (!CanRun) return;
            if (waitTimer > 0f) { waitTimer -= Time.deltaTime; return; }
            if (hold) return;

            Vector3 before = transform.position;
            float length = Mathf.Max(0.01f, travel.magnitude);
            t = Mathf.Clamp01(t + direction * speed * Time.deltaTime / length);
            transform.position = start + travel * Mathf.SmoothStep(0f, 1f, t);

            Physics.SyncTransforms();   // the rider must collide with the floor where it is now
            if (rider != null && rider.enabled)
            {
                if (riderPlayer != null) riderPlayer.Carry(transform.position - before);
                else rider.Move(transform.position - before);
            }

            if ((direction > 0 && t >= 1f) || (direction < 0 && t <= 0f))
            {
                direction = -direction;
                waitTimer = waitAtEnds;
                boarded = false;
            }
        }

        /// <summary>Pure rule (unit-tested): leave with a new rider, or when the player waits at the other end.</summary>
        public static bool ShouldLeave(bool newRider, bool playerAtOtherEnd) => newRider || playerAtOtherEnd;

        private bool OtherEndIsCloser()
        {
            if (rider != null || !PlayerLocator.Exists) return false;
            float here = Mathf.Abs(PlayerLocator.Position.y - transform.position.y);
            Vector3 other = t <= 0f ? start + travel : start;
            return Mathf.Abs(PlayerLocator.Position.y - other.y) < here;
        }

        private void OnTriggerEnter(Collider other)
        {
            var cc = other.GetComponent<CharacterController>();
            if (cc == null) return;
            rider = cc;
            riderPlayer = cc.GetComponent<PlayerController>();
            boarded = true;
            waitTimer = Mathf.Min(waitTimer, 1f);
        }

        private void OnTriggerExit(Collider other)
        {
            if (rider != null && other.GetComponent<CharacterController>() == rider) { rider = null; riderPlayer = null; boarded = false; }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 s = Application.isPlaying ? start : transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(s, s + travel);
            Gizmos.DrawWireCube(s + travel, Vector3.one * 0.5f);
        }
    }
}
