using UnityEngine;

namespace BelowTheCity.Audio
{
    /// <summary>Random firework bangs around this object while it is active (the celebration over the Bosphorus).</summary>
    public sealed class FireworkAudio : MonoBehaviour
    {
        [SerializeField] private Vector2 interval = new Vector2(0.6f, 1.8f);
        [SerializeField] private Vector3 spread = new Vector3(60f, 15f, 20f);
        private float next;

        private void OnEnable() => next = Time.time + 0.5f;

        private void Update()
        {
            if (Time.time < next) return;
            next = Time.time + Random.Range(interval.x, interval.y);
            var p = transform.position + Vector3.Scale(Random.insideUnitSphere, spread);
            Sfx.Play(SoundId.Firework, p);
        }
    }
}
