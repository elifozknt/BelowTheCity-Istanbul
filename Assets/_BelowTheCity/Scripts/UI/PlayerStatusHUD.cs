using BelowTheCity.Core;
using BelowTheCity.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Health bar with number + noise meter (underground only). Both update from player events (not polled).</summary>
    public sealed class PlayerStatusHUD : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerNoiseEmitter noise;
        [SerializeField] private Image healthFill;
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private Image damageFlash;
        [Tooltip("Noise only matters where Sentinels listen, so the meter is hidden in Istanbul.")]
        [SerializeField] private GameObject noiseRoot;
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
            if (noiseRoot != null) noiseRoot.SetActive(gameObject.scene.name != SceneIds.Istanbul);
        }

        private void OnDisable()
        {
            if (health != null) health.HealthChanged -= OnHealth;
            if (noise != null) noise.NoiseMade -= OnNoise;
        }

        private void OnHealth(float current, float max)
        {
            float ratio = max > 0f ? current / max : 0f;
            if (healthFill != null)
            {
                healthFill.fillAmount = ratio;
                healthFill.color = HealthColor(ratio);
            }
            if (healthText != null) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.RoundToInt(max)}";
            if (lastHealth >= 0f && current < lastHealth - 0.5f)
            {
                flash = Mathf.Max(flash, FlashStrength(lastHealth - current, max));
                float severity = Mathf.Clamp01((lastHealth - current) / max * 3f);
                BelowTheCity.Audio.Sfx.Play2D(BelowTheCity.Audio.SoundId.Damage, 0.5f + severity * 0.5f);
                if (health != null) BelowTheCity.CameraSystem.CameraShake.Shake(health.transform.position, 0.2f + severity * 0.5f);
            }
            lastHealth = current;
        }

        /// <summary>Opacity of the red flash: a scratch is barely visible, a heavy hit is clear but never blinds. Unit-tested.</summary>
        public static float FlashStrength(float damage, float max) =>
            damage <= 0f || max <= 0f ? 0f : Mathf.Clamp(damage / max * 1.5f, 0.04f, 0.3f);

        /// <summary>Green, then amber under half, then red under a quarter. Unit-tested.</summary>
        public static Color HealthColor(float ratio) =>
            ratio > 0.5f ? new Color(0.3f, 0.85f, 0.45f) : ratio > 0.25f ? new Color(1f, 0.72f, 0.2f) : new Color(0.95f, 0.25f, 0.22f);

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
                flash = Mathf.Max(0f, flash - Time.unscaledDeltaTime * 0.6f);
                var c = damageFlash.color;
                c.a = flash;
                damageFlash.color = c;
            }
        }
    }
}
