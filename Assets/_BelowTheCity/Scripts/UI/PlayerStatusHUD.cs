using BelowTheCity.Player;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Health bar + noise meter. Both update from player events (not polled).</summary>
    public sealed class PlayerStatusHUD : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerNoiseEmitter noise;
        [SerializeField] private Image healthFill;
        [SerializeField] private Image damageFlash;
        [SerializeField] private Image noiseFill;
        [SerializeField, Min(1f)] private float noiseMeterMax = 12f;
        [SerializeField, Min(0.1f)] private float noiseDecay = 1.2f;

        private float noiseLevel;
        private float lastHealth = -1f;
        private float flash;

        private void OnEnable()
        {
            if (health != null) health.HealthChanged += OnHealth;
            if (noise != null) noise.NoiseMade += OnNoise;
        }

        private void OnDisable()
        {
            if (health != null) health.HealthChanged -= OnHealth;
            if (noise != null) noise.NoiseMade -= OnNoise;
        }

        private void OnHealth(float current, float max)
        {
            if (healthFill != null) healthFill.fillAmount = current / max;
            if (lastHealth >= 0f && current < lastHealth - 0.5f)
            {
                flash = 1f;
                float severity = Mathf.Clamp01((lastHealth - current) / max * 3f);
                BelowTheCity.Audio.Sfx.Play2D(BelowTheCity.Audio.SoundId.Damage, 0.5f + severity * 0.5f);
                if (health != null) BelowTheCity.CameraSystem.CameraShake.Shake(health.transform.position, 0.2f + severity * 0.5f);
            }
            lastHealth = current;
        }

        private void OnNoise(float radius) => noiseLevel = Mathf.Max(noiseLevel, Mathf.Clamp01(radius / noiseMeterMax));

        // Only the two decaying effects animate per frame; values come from events.
        private void Update()
        {
            if (noiseLevel > 0f)
            {
                noiseLevel = Mathf.Max(0f, noiseLevel - noiseDecay * Time.deltaTime);
                if (noiseFill != null) noiseFill.fillAmount = noiseLevel;
            }
            if (flash > 0f && damageFlash != null)
            {
                flash = Mathf.Max(0f, flash - Time.unscaledDeltaTime * 2f);
                var c = damageFlash.color;
                c.a = flash * 0.45f;
                damageFlash.color = c;
            }
        }
    }
}
