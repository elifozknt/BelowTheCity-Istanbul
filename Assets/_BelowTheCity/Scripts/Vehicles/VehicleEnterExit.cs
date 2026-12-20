using System;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Missions;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// Oyuncunun üzerinde durur: yakındaki aracı bulur, F tuşuyla biner ve iner.
    /// Kamera değişimi, input haritası değişimi, oyuncuyu gizleme gibi işleri
    /// DriverModeSwitcher yapar; bu sınıf yalnızca "ne zaman, hangi araca" kararını verir.
    ///
    /// IDrivable bir ARAYÜZ (interface): "binilebilir her şey şu metotlara sahiptir" der.
    /// Bu sayede kamyonet, taksi, ileride tekne... hepsi bu kodla çalışır.
    /// </summary>
    public sealed class VehicleEnterExit : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private DriverModeSwitcher modeSwitcher;
        [SerializeField, Min(0.5f)] private float searchRadius = 3f;
        [SerializeField] private LayerMask vehicleLayers;

        // Her karede yeni dizi oluşturmamak için bir kez ayırıyoruz (çöp üretmez).
        // Bir araçta 7-8 collider olabiliyor (gövde + 4 tekerlek...), o yüzden 16.
        private readonly Collider[] overlapBuffer = new Collider[16];
        private IDrivable nearest;

        public IDrivable CurrentVehicle { get; private set; }
        public IDrivable NearestVehicle => nearest;
        /// <summary>İleride "F - Sür" yazısını göstermek için.</summary>
        public event Action<IDrivable> NearestVehicleChanged;

        private void OnEnable()
        {
            if (input == null) return;
            // Tuşa her basıldığında bu metotlar çağrılır (polling değil, event)
            input.EnterVehiclePressed += TryEnter;
            input.ExitVehiclePressed += TryExit;
        }

        private void OnDisable()
        {
            if (input == null) return;
            input.EnterVehiclePressed -= TryEnter;
            input.ExitVehiclePressed -= TryExit;
        }

        private void Update()
        {
            // Araçtayken etrafa bakmaya gerek yok
            var found = CurrentVehicle == null ? FindNearestVehicle() : null;
            if (!ReferenceEquals(found, nearest))
            {
                nearest = found;
                NearestVehicleChanged?.Invoke(nearest);
            }
        }

        // ---------------------------------------------------------------------
        // EN YAKIN BOŞ ARACI BUL
        // ---------------------------------------------------------------------
        private IDrivable FindNearestVehicle()
        {
            // Oyuncunun etrafında searchRadius yarıçaplı bir küre içindeki,
            // sadece "Vehicle" katmanındaki collider'ları bul.
            int count = Physics.OverlapSphereNonAlloc(transform.position, searchRadius,
                overlapBuffer, vehicleLayers, QueryTriggerInteraction.Ignore);

            IDrivable best = null;
            float bestSqrDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                // Çarptığımız collider aracın bir parçası (ör. tekerlek). IDrivable,
                // aracın kök objesinde; GetComponentInParent yukarı doğru arar.
                var drivable = overlapBuffer[i].GetComponentInParent<IDrivable>();
                if (drivable == null || drivable.IsOccupied) continue;

                // Uzaklığın karesini kullanıyoruz: karekök hesaplamaya gerek yok, karşılaştırma aynı.
                var vehicleTransform = ((Component)drivable).transform;
                float sqr = (vehicleTransform.position - transform.position).sqrMagnitude;
                if (sqr < bestSqrDistance)
                {
                    bestSqrDistance = sqr;
                    best = drivable;
                }
            }
            return best;
        }

        // ---------------------------------------------------------------------
        // BİN (F)
        // ---------------------------------------------------------------------
        private void TryEnter()
        {
            if (nearest != null) Enter(nearest);   // yakında araç yoksa bir şey yapma
        }

        /// <summary>Verilen araca doğrudan bin (F tuşu ve araçta alınmış kayıttan devam ederken).</summary>
        public void Enter(IDrivable vehicle)
        {
            if (CurrentVehicle != null || vehicle == null) return;  // zaten araçtayım
            if (!vehicle.TryEnter(gameObject)) return;              // araç dolu olabilir

            CurrentVehicle = vehicle;
            PlayerLocator.Vehicle = CurrentVehicle;
            modeSwitcher.EnterDrivingMode(CurrentVehicle);           // kamera, input, gizleme
            MissionEvents.Report(ObjectiveType.EnterVehicle, CurrentVehicle.VehicleId, true);
        }

        // ---------------------------------------------------------------------
        // İN (F)
        // ---------------------------------------------------------------------
        private void TryExit()
        {
            if (CurrentVehicle == null) return;
            if (!CurrentVehicle.CanExitNow) return;   // 8 km/s üstünde inilmez

            // Boş ve güvenli bir çıkış noktası yoksa araçta kal
            if (!CurrentVehicle.TryGetExitPose(out Vector3 position, out float yaw)) return;

            CurrentVehicle.Exit();
            modeSwitcher.ExitDrivingMode(position, yaw);
            CurrentVehicle = null;
            PlayerLocator.Vehicle = null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, searchRadius); // arama küresi
        }
    }
}
