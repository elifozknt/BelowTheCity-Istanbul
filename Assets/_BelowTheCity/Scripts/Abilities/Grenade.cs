using BelowTheCity.Audio;
using BelowTheCity.Combat;
using UnityEngine;

namespace BelowTheCity.Abilities
{
    /// <summary>PART 10: thrown grenade: bounces, ticks, blows up after the fuse.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Grenade : MonoBehaviour
    {
        [SerializeField, Min(0.2f)] private float fuse = 2.2f;
        [SerializeField, Min(1f)] private float radius = 7.5f;
        [SerializeField, Min(0f)] private float damage = 220f;
        [SerializeField, Min(0f)] private float force = 16f;
        [SerializeField] private Light blink;

        public GameObject Thrower { get; set; }
        private float born;

        private void Start() => born = Time.time;

        private void Update()
        {
            float age = Time.time - born;
            if (blink != null) blink.enabled = Mathf.Repeat(age * (2f + age * 4f), 1f) < 0.5f;   // blinks faster near the end
            if (age < fuse) return;
            Explosion.Explode(transform.position + Vector3.up * 0.2f, radius, damage, force, Thrower != null ? Thrower : gameObject);
            Destroy(gameObject);
        }

        private void OnCollisionEnter(Collision c)
        {
            if (c.relativeVelocity.magnitude > 2f) Sfx.Play(SoundId.EmptyClick, transform.position, 0.5f);
        }
    }
}
