using BelowTheCity.Core;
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
        [Tooltip("Only runs while this condition holds (empty = always).")]
        [SerializeField] private WorldCondition runCondition;
        [Tooltip("Optional looping motor hum, playing only while the platform moves.")]
        [SerializeField] private AudioSource motorAudio;

        private Vector3 start;
        private float t;          // 0 = start, 1 = end
        private int direction = 1;
        private float waitTimer;
        private CharacterController rider;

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
            bool moving = CanRun && waitTimer <= 0f;
            if (motorAudio != null && motorAudio.clip != null && moving != motorAudio.isPlaying)
            {
                if (moving) motorAudio.Play(); else motorAudio.Stop();
            }
            if (!CanRun) return;
            if (waitTimer > 0f) { waitTimer -= Time.deltaTime; return; }

            Vector3 before = transform.position;
            float length = Mathf.Max(0.01f, travel.magnitude);
            t = Mathf.Clamp01(t + direction * speed * Time.deltaTime / length);
            transform.position = start + travel * Mathf.SmoothStep(0f, 1f, t);

            if (rider != null && rider.enabled) rider.Move(transform.position - before);

            if ((direction > 0 && t >= 1f) || (direction < 0 && t <= 0f))
            {
                direction = -direction;
                waitTimer = waitAtEnds;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            var cc = other.GetComponent<CharacterController>();
            if (cc != null) rider = cc;
        }

        private void OnTriggerExit(Collider other)
        {
            if (rider != null && other.GetComponent<CharacterController>() == rider) rider = null;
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
