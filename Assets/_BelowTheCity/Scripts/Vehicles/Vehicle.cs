using System;
using System.Collections.Generic;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// IDrivable implementation: seat, camera target, exit points and occupancy.
    /// TryGetExitPose: güvenli çıkış (kapsül + zemin kontrolü).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Vehicle : MonoBehaviour, IDrivable
    {
        [Tooltip("Mission system id, e.g. delivery_van.")]
        [SerializeField] private string vehicleId = "vehicle";
        [SerializeField] private VehicleController controller;
        [SerializeField] private Transform seatPoint;
        [SerializeField] private Transform cameraTarget;
        [Tooltip("Checked in order: driver side first.")]
        [SerializeField] private Transform[] exitPoints = Array.Empty<Transform>();

        [Header("Safe exit")]
        [SerializeField, Min(0f)] private float maxExitSpeedKmh = 8f;
        [Tooltip("Layers that block an exit point (buildings, other cars, props). Exclude Player.")]
        [SerializeField] private LayerMask exitBlockers = ~0;
        [SerializeField, Min(0.1f)] private float exitCapsuleRadius = 0.35f;
        [SerializeField, Min(0.5f)] private float exitCapsuleHeight = 1.8f;
        [Tooltip("Max drop from an exit point down to the ground (no exiting onto water/void).")]
        [SerializeField, Min(0.1f)] private float maxGroundDistance = 2.5f;

        public GameObject Driver { get; private set; }
        public string VehicleId => vehicleId;
        public VehicleController Controller => controller;
        public bool IsOccupied => Driver != null;
        public Transform SeatPoint => seatPoint;
        public Transform CameraTarget => cameraTarget != null ? cameraTarget : transform;
        public float SpeedKmh => controller != null ? controller.SpeedKmh : 0f;
        public bool CanExitNow => SpeedKmh <= maxExitSpeedKmh;

        private static readonly List<Vehicle> all = new List<Vehicle>();

        private UnityEngine.AI.NavMeshObstacle obstacle;

        private void Awake() => obstacle = BelowTheCity.World.RoadNav.AddParkedCar(gameObject);
        private void OnEnable() => all.Add(this);
        private void OnDisable() => all.Remove(this);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => all.Clear();

        /// <summary>Closest empty vehicle (objective marker when the player has to get a car).</summary>
        public static bool TryFindNearestFree(Vector3 from, out Vehicle nearest)
        {
            nearest = null;
            float best = float.MaxValue;
            foreach (var v in all)
            {
                if (v == null || v.IsOccupied) continue;
                float d = (v.transform.position - from).sqrMagnitude;
                if (d < best) { best = d; nearest = v; }
            }
            return nearest != null;
        }

        /// <summary>Closest empty vehicle with this id (a save made while driving).</summary>
        public static Vehicle FindFree(string id, Vector3 from)
        {
            Vehicle result = null;
            float best = float.MaxValue;
            foreach (var v in all)
            {
                if (v == null || v.IsOccupied || v.vehicleId != id) continue;
                float d = (v.transform.position - from).sqrMagnitude;
                if (d < best) { best = d; result = v; }
            }
            return result;
        }

        /// <summary>Puts the parked vehicle somewhere else, standing still (restoring a save).</summary>
        public void Place(Vector3 position, float yaw)
        {
            var body = GetComponent<Rigidbody>();
            var rotation = Quaternion.Euler(0f, yaw, 0f);
            transform.SetPositionAndRotation(position, rotation);
            body.position = position;
            body.rotation = rotation;
            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            Physics.SyncTransforms();
        }

        public event Action<GameObject> DriverEntered;
        public event Action DriverExited;

        public bool TryEnter(GameObject driver)
        {
            if (IsOccupied || driver == null) return false;
            Driver = driver;
            if (obstacle != null) obstacle.enabled = false;   // pursuers drive up to it, the route starts at it
            if (controller != null) controller.SetDriven(true, driver);
            DriverEntered?.Invoke(driver);
            return true;
        }

        public void Exit()
        {
            if (!IsOccupied) return;
            Driver = null;
            if (obstacle != null) obstacle.enabled = true;
            if (controller != null) controller.SetDriven(false, null);
            DriverExited?.Invoke();
        }

        // Kapsülü yerden biraz yukarıda başlatıyoruz; yoksa kaldırım/zemin ile çakışır
        // ve her çıkış noktası "dolu" sanılır.
        private const float GroundClearance = 0.3f;

        // ---------------------------------------------------------------------
        // GÜVENLİ ÇIKIŞ
        // Her çıkış noktasını sırayla dene (önce sürücü tarafı):
        //   1) Orada insan boyunda bir kapsül sığar mı? (duvar, başka araç var mı?)
        //   2) Altında zemin var mı, ve bu zemin su DEĞİL mi?
        // İkisi de tamamsa oraya in. Hiçbiri olmazsa false döner, oyuncu araçta kalır.
        // ---------------------------------------------------------------------
        public bool TryGetExitPose(out Vector3 position, out float yaw)
        {
            int waterLayer = LayerMask.NameToLayer("Water");

            foreach (var point in exitPoints)
            {
                if (point == null) continue;

                // 1) Kapsülün alt ve üst küre merkezleri
                Vector3 bottom = point.position + Vector3.up * (GroundClearance + exitCapsuleRadius);
                Vector3 top = point.position + Vector3.up * (exitCapsuleHeight - exitCapsuleRadius);

                // CheckCapsule: bu hacimde herhangi bir collider var mı? (trigger'ları yok say)
                if (Physics.CheckCapsule(bottom, top, exitCapsuleRadius, exitBlockers, QueryTriggerInteraction.Ignore))
                    continue; // dolu, sıradaki noktayı dene

                // 2) 1 m yukarıdan aşağı ışın at: zemin bul
                Vector3 rayStart = point.position + Vector3.up;
                if (!Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, maxGroundDistance + 1f,
                        exitBlockers, QueryTriggerInteraction.Ignore))
                    continue; // altında boşluk var

                if (hit.collider.gameObject.layer == waterLayer)
                    continue; // denize inme

                // 3) Bulduk
                position = hit.point;
                yaw = transform.eulerAngles.y;   // araçla aynı yöne bak
                return true;
            }

            position = default;
            yaw = 0f;
            return false;
        }

        // Sahne görünümünde aracı seçince çıkış kapsüllerini yeşil çizer (hata ayıklama için)
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 1f, 0.6f, 0.6f);
            foreach (var p in exitPoints)
            {
                if (p == null) continue;
                Gizmos.DrawWireSphere(p.position + Vector3.up * (GroundClearance + exitCapsuleRadius), exitCapsuleRadius);
                Gizmos.DrawWireSphere(p.position + Vector3.up * (exitCapsuleHeight - exitCapsuleRadius), exitCapsuleRadius);
                Gizmos.DrawLine(p.position + Vector3.up, p.position + Vector3.down * maxGroundDistance);
            }
        }
    }
}
