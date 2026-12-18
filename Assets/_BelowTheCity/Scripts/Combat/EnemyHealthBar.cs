using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>PART 10.1: small red bar over an armed enemy: shows that the hits land and how many are needed.</summary>
    public sealed class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] private Health health;
        [SerializeField] private Transform fill;
        [SerializeField] private GameObject bar;
        [SerializeField, Min(1f)] private float showDistance = 30f;

        private Vector3 fullScale;
        private float lastSeenDamage = -100f;

        private void Awake() { if (fill != null) fullScale = fill.localScale; }
        private void OnEnable() { if (health != null) health.Damaged += OnDamaged; }
        private void OnDisable() { if (health != null) health.Damaged -= OnDamaged; }
        private void OnDamaged(float a, Vector3 p, GameObject s) => lastSeenDamage = Time.time;

        private void LateUpdate()
        {
            var cam = Camera.main;
            bool alive = health != null && health.IsAlive;
            bool near = cam != null && (cam.transform.position - transform.position).sqrMagnitude < showDistance * showDistance;
            bool show = alive && cam != null && (near || Time.time - lastSeenDamage < 3f);
            if (bar != null && bar.activeSelf != show) bar.SetActive(show);
            if (!show) return;
            transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
            float k = Mathf.Clamp01(health.Current / health.Max);
            if (fill != null)
            {
                fill.localScale = new Vector3(fullScale.x * k, fullScale.y, fullScale.z);
                fill.localPosition = new Vector3(-(1f - k) * fullScale.x * 0.5f, fill.localPosition.y, fill.localPosition.z);
            }
        }
    }
}
