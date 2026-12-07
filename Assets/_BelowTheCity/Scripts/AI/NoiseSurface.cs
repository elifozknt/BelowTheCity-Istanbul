using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>Floor material loudness (metal grates are loud, carpet quiet). Read by footstep noise.</summary>
    public sealed class NoiseSurface : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float loudness = 1.6f;
        public float Loudness => loudness;
    }
}
