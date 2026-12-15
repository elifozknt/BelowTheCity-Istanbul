using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>Collider part with a damage multiplier (head = 2.5x).</summary>
    public sealed class DamageZone : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float multiplier = 2.5f;
        public float Multiplier => multiplier;
        public bool IsHead => multiplier > 1.5f;
    }
}
