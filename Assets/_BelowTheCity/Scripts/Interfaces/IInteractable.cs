using UnityEngine;

namespace BelowTheCity.Interfaces
{
    /// <summary>Anything the player can use with the Interact key (raycast target). PART 2: doors, terminals, packages.</summary>
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        bool CanInteract(GameObject interactor);
        void Interact(GameObject interactor);
    }

    /// <summary>Health owners: player, robots, breakable props.</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(float amount, Vector3 hitPoint, GameObject source);
    }

    /// <summary>Contract between the on-foot player and any drivable vehicle.</summary>
    public interface IDrivable
    {
        string VehicleId { get; }
        Transform SeatPoint { get; }
        Transform CameraTarget { get; }
        bool IsOccupied { get; }
        float SpeedKmh { get; }
        bool CanExitNow { get; }
        bool TryEnter(GameObject driver);
        void Exit();
        bool TryGetExitPose(out Vector3 position, out float yaw);
    }
}
