using UnityEngine;
using UnityEngine.AI;

namespace BelowTheCity.World
{
    /// <summary>
    /// Streets are their own NavMesh area. People ignore it (same cost everywhere); cars and the driving route pay
    /// extra for leaving the street, so they stay on the road instead of cutting over pavements and squares.
    /// </summary>
    public static class RoadNav
    {
        public const int RoadArea = 3;
        public const float OffRoadCost = 4f;

        /// <summary>NavMesh query for a car.</summary>
        public static NavMeshQueryFilter CarFilter()
        {
            var f = new NavMeshQueryFilter { agentTypeID = 0, areaMask = NavMesh.AllAreas };
            f.SetAreaCost(0, OffRoadCost);
            f.SetAreaCost(RoadArea, 1f);
            return f;
        }

        public static void UseRoads(NavMeshAgent car)
        {
            car.SetAreaCost(0, OffRoadCost);
            car.SetAreaCost(RoadArea, 1f);
        }

        /// <summary>A standing car is a hole in the NavMesh: people and other cars go around it.</summary>
        public static NavMeshObstacle AddParkedCar(GameObject car)
        {
            if (car.TryGetComponent<NavMeshObstacle>(out var o)) return o;
            o = car.AddComponent<NavMeshObstacle>();
            o.shape = NavMeshObstacleShape.Box;
            o.center = new Vector3(0f, 0.8f, 0f);
            o.size = new Vector3(2f, 1.6f, 4.8f);
            o.carving = true;
            o.carveOnlyStationary = true;
            o.carvingTimeToStationary = 0.5f;
            o.carvingMoveThreshold = 0.3f;
            return o;
        }
    }
}
