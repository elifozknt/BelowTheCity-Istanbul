using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// Heavy glowing battery (Rigidbody). Picked up / thrown via its Throwable component,
    /// locked into an EnergySocket when delivered.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Throwable))]
    public sealed class EnergyCell : MonoBehaviour
    {
        public bool IsLocked { get; private set; }

        public void LockInto(Transform socket)
        {
            IsLocked = true;
            var body = GetComponent<Rigidbody>();
            if (!body.isKinematic) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; }   // still in the hand: already kinematic
            body.isKinematic = true;
            GetComponent<Throwable>().enabled = false;   // cannot be picked up again
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            transform.SetParent(socket, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }
    }
}
