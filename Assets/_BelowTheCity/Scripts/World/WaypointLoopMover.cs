using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// Ambient traffic (ferry, tram): kinematic Rigidbody moving along waypoints.
    /// Not AI - a scripted path. Kinematic so the player/vehicle can collide with it.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class WaypointLoopMover : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints = new Transform[0];
        [SerializeField, Min(0f)] private float speed = 6f;
        [SerializeField, Min(0f)] private float turnSpeed = 45f;
        [SerializeField, Min(0f)] private float waitAtWaypoint = 3f;
        [Tooltip("true: A-B-C-B-A (tram). false: A-B-C-A (ferry loop).")]
        [SerializeField] private bool pingPong;

        private Rigidbody body;
        private int index;
        private int direction = 1;
        private float waitTimer;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (waypoints.Length < 2) return;
            if (waitTimer > 0f) { waitTimer -= Time.fixedDeltaTime; return; }

            Vector3 target = waypoints[index].position;
            Vector3 next = Vector3.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
            Vector3 dir = target - body.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
            {
                var look = Quaternion.LookRotation(dir.normalized, Vector3.up);
                body.MoveRotation(Quaternion.RotateTowards(body.rotation, look, turnSpeed * Time.fixedDeltaTime));
            }
            body.MovePosition(next);

            if ((next - target).sqrMagnitude < 0.04f) Advance();
        }

        private void Advance()
        {
            waitTimer = waitAtWaypoint;
            if (pingPong)
            {
                if (index + direction >= waypoints.Length || index + direction < 0) direction = -direction;
                index += direction;
            }
            else
            {
                index = (index + 1) % waypoints.Length;
            }
        }

        private void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Length < 2) return;
            Gizmos.color = Color.magenta;
            for (int i = 0; i < waypoints.Length - 1; i++)
                if (waypoints[i] && waypoints[i + 1]) Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            if (!pingPong && waypoints[0] && waypoints[waypoints.Length - 1])
                Gizmos.DrawLine(waypoints[waypoints.Length - 1].position, waypoints[0].position);
        }
    }
}
