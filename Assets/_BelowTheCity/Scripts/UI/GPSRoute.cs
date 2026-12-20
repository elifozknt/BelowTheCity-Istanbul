using BelowTheCity.Core;
using BelowTheCity.Missions;
using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.UI
{
    /// <summary>
    /// GPS: NavMesh path from the player to the current objective, drawn as a line on the map layer.
    /// Recalculated a few times per second (not every frame).
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class GPSRoute : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float refreshInterval = 0.5f;
        [SerializeField] private float lineHeight = 115f;

        private LineRenderer line;
        private NavMeshPath path;
        private NavMeshQueryFilter carFilter;
        private float timer;

        public float RemainingDistance { get; private set; }
        /// <summary>Route corners in world space (empty when there is no objective in this scene).</summary>
        public System.Collections.Generic.IReadOnlyList<Vector3> Corners => corners;
        /// <summary>True when the route is a real NavMesh path (false = straight hint line).</summary>
        public bool HasPath { get; private set; }
        public static GPSRoute Active { get; private set; }

        private readonly System.Collections.Generic.List<Vector3> corners = new System.Collections.Generic.List<Vector3>();

        private void OnEnable() => Active = this;
        private void OnDisable() { if (Active == this) Active = null; }

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            path = new NavMeshPath();
            carFilter = BelowTheCity.World.RoadNav.CarFilter();
            line.positionCount = 0;
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = refreshInterval;
            Recalculate();
        }

        private void Recalculate()
        {
            var mm = MissionManager.Instance;
            if (mm == null || !PlayerLocator.Exists || !mm.TryGetMarkerPosition(out var target)) { Hide(); return; }

            Vector3 from = PlayerLocator.IsDriving ? PlayerLocator.VehicleTransform.position : PlayerLocator.Position;
            if (!NavMesh.SamplePosition(from, out var a, 6f, NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(target, out var b, 6f, NavMesh.AllAreas) ||
                !(PlayerLocator.IsDriving ? NavMesh.CalculatePath(a.position, b.position, carFilter, path)      // along the streets
                                          : NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path)) ||
                path.corners.Length < 2)
            {
                // No path (other floor, other scene): draw a straight hint line.
                HasPath = false;
                SetLine(new[] { from, target });
                return;
            }
            HasPath = true;
            SetLine(path.corners);
        }

        private void SetLine(Vector3[] points)
        {
            line.positionCount = points.Length;
            corners.Clear();
            corners.AddRange(points);
            float total = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                line.SetPosition(i, new Vector3(points[i].x, lineHeight, points[i].z));
                if (i > 0) total += Vector3.Distance(points[i - 1], points[i]);
            }
            RemainingDistance = total;
        }

        private void Hide()
        {
            line.positionCount = 0;
            RemainingDistance = 0f;
            corners.Clear();
            HasPath = false;
        }
    }
}
