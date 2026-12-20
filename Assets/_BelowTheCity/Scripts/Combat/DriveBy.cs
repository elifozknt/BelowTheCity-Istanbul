using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// Shooting from the driver's seat: the arm goes out of the driver's window; for targets on the passenger side
    /// the driver aims across the cabin and the shot leaves through that window. Points are in seat space (pure, unit-tested).
    /// </summary>
    public static class DriveBy
    {
        public static readonly Vector3 LeftHand = new Vector3(-0.56f, 0.69f, 0.08f);
        public static readonly Vector3 RightHand = new Vector3(0.52f, 0.66f, 0.16f);
        /// <summary>The passenger window, where an aimed-across shot becomes visible.</summary>
        public static readonly Vector3 RightWindow = new Vector3(1.34f, 0.69f, 0.2f);

        /// <summary>Which side to shoot from. The gap between the limits stops the arm from flipping back and forth.</summary>
        public static bool UseRightSide(bool right, Vector3 seatDirection)
        {
            var flat = new Vector2(seatDirection.x, seatDirection.z);
            if (flat.sqrMagnitude < 1e-4f) return right;
            return flat.normalized.x > (right ? 0.3f : 0.45f);
        }
    }
}
