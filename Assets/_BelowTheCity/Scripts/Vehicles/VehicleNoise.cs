using BelowTheCity.AI;
using BelowTheCity.Input;
using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>Engine noise while driving + horn (H). Civilians jump aside when you honk.</summary>
    [RequireComponent(typeof(Vehicle))]
    public sealed class VehicleNoise : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float baseRadius = 6f;
        [SerializeField, Min(0f)] private float radiusPerKmh = 0.2f;
        [SerializeField, Min(0.1f)] private float interval = 0.5f;
        [SerializeField, Min(0f)] private float hornRadius = 22f;
        [SerializeField] private AudioSource hornSource;

        private Vehicle vehicle;
        private PlayerInputReader driverInput;
        private float timer;

        private void Awake() => vehicle = GetComponent<Vehicle>();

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
            if (driverInput != null) driverInput.HornPressed += Honk;
        }

        private void OnExited()
        {
            if (driverInput != null) driverInput.HornPressed -= Honk;
            driverInput = null;
        }

        private void Honk()
        {
            if (hornSource != null) hornSource.Play();
            NoiseSystem.Emit(transform.position, hornRadius, NoiseType.Horn, gameObject);
        }

        private void Update()
        {
            if (!vehicle.IsOccupied) return;
            timer += Time.deltaTime;
            if (timer < interval) return;
            timer = 0f;
            float kmh = vehicle.SpeedKmh;
            if (kmh > 3f) NoiseSystem.Emit(transform.position, baseRadius + kmh * radiusPerKmh, NoiseType.Vehicle, gameObject);
        }
    }
}
