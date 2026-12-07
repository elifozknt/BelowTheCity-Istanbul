using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>Constant rotation (core rings, floating machinery). SpeedMultiplier is driven by the core.</summary>
    public sealed class Spinner : MonoBehaviour
    {
        [SerializeField] private Vector3 degreesPerSecond = new Vector3(0f, 20f, 0f);
        [SerializeField] private Space space = Space.Self;

        public float SpeedMultiplier { get; set; } = 1f;

        private void Update() => transform.Rotate(degreesPerSecond * (SpeedMultiplier * Time.deltaTime), space);
    }
}
