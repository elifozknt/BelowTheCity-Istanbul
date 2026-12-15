using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>PART 8: parked cars keep their headlights off until someone drives them (dozens of spot lights cost a lot).</summary>
    [RequireComponent(typeof(Vehicle))]
    public sealed class HeadlightsWhenDriven : MonoBehaviour
    {
        [SerializeField] private Light[] lights = new Light[0];
        private Vehicle vehicle;

        private void Awake() => vehicle = GetComponent<Vehicle>();

        private void OnEnable()
        {
            vehicle.DriverEntered += OnEntered;
            vehicle.DriverExited += OnExited;
            Set(vehicle.IsOccupied);
        }

        private void OnDisable()
        {
            vehicle.DriverEntered -= OnEntered;
            vehicle.DriverExited -= OnExited;
        }

        private void OnEntered(GameObject driver) => Set(true);
        private void OnExited() => Set(false);

        private void Set(bool on)
        {
            foreach (var l in lights) if (l != null) l.enabled = on;
        }
    }
}
