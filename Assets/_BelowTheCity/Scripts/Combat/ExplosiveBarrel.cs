using BelowTheCity.Audio;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 9: red fuel barrel / gas canister. A few bullets (or another blast) set it off.
    /// Shot once it leaks and burns for a moment before going up, so a hit is a warning, not instant.
    /// Side jobs and story encounters reset it.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class ExplosiveBarrel : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float radius = 7f;
        [SerializeField, Min(0f)] private float damage = 160f;
        [SerializeField, Min(0f)] private float force = 14f;
        [SerializeField, Min(0f)] private float fuse = 0.9f;
        [SerializeField] private GameObject intact;
        [SerializeField] private GameObject wreck;
        [SerializeField] private ParticleSystem leakFire;

        private Health health;
        private float fuseAt = -1f;
        private GameObject lastAttacker;
        private bool exploded;
        private Vector3 startPos;
        private Quaternion startRot;
        private bool init;

        private void Awake() => EnsureInit();

        private void EnsureInit()
        {
            if (init) return;
            init = true;
            health = GetComponent<Health>();
            startPos = transform.position;
            startRot = transform.rotation;
        }

        private void OnEnable() { EnsureInit(); health.Damaged += OnDamaged; }
        private void OnDisable() { if (health != null) health.Damaged -= OnDamaged; }

        private void OnDamaged(float amount, Vector3 point, GameObject source)
        {
            if (exploded) return;
            lastAttacker = source;
            // a blast nearby: go up almost at once (chain reaction); a bullet: leak, burn, then boom
            float delay = health.IsAlive ? fuse : 0.12f;
            if (fuseAt < 0f || Time.time + delay < fuseAt) fuseAt = Time.time + delay;
            if (leakFire != null && !leakFire.isPlaying) leakFire.Play();
        }

        private void Update()
        {
            if (exploded || fuseAt < 0f || Time.time < fuseAt) return;
            Blow();
        }

        private void Blow()
        {
            exploded = true;
            fuseAt = -1f;
            if (leakFire != null) leakFire.Stop();
            if (intact != null) intact.SetActive(false);
            if (wreck != null) wreck.SetActive(true);
            foreach (var c in GetComponents<Collider>()) c.enabled = false;
            Explosion.Explode(transform.position + Vector3.up * 0.6f, radius, damage, force, lastAttacker != null ? lastAttacker : gameObject);
        }

        public void ResetBarrel()
        {
            EnsureInit();
            exploded = false;
            fuseAt = -1f;
            health.ResetHealth();
            transform.SetPositionAndRotation(startPos, startRot);
            var rb = GetComponent<Rigidbody>();
            if (rb != null && !rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            if (intact != null) intact.SetActive(true);
            if (wreck != null) wreck.SetActive(false);
            foreach (var c in GetComponents<Collider>()) c.enabled = true;
            if (leakFire != null) leakFire.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
