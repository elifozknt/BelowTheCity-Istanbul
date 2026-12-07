using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// District Zero finale: once the core is awake and the escape countdown runs, the cavern goes into
    /// meltdown - red alarm lights pulse, sirens sound and the ground shakes until the player reaches the surface lift.
    /// </summary>
    public sealed class EscapeSequence : MonoBehaviour
    {
        [SerializeField] private Light[] alarmLights = System.Array.Empty<Light>();
        [SerializeField] private GameObject[] enableDuringEscape = System.Array.Empty<GameObject>();
        [SerializeField, Min(0.5f)] private float sirenInterval = 2.6f;
        [SerializeField] private Vector2 quakeInterval = new Vector2(3.5f, 7f);
        [SerializeField, Min(0f)] private float alarmIntensity = 6f;

        private bool active;
        private float nextSiren, nextQuake;

        private void Start() => SetActive(false);

        private void Update()
        {
            var w = WorldStateManager.Instance;
            var m = MissionManager.Instance;
            bool shouldRun = w != null && m != null && w.HasFlag(WorldFlags.CoreActivated) && m.IsTimed;
            if (shouldRun != active) SetActive(shouldRun);
            if (!active) return;

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);
            foreach (var l in alarmLights) if (l != null) l.intensity = alarmIntensity * (0.25f + 0.75f * pulse);

            if (Time.time >= nextSiren)
            {
                nextSiren = Time.time + sirenInterval;
                Sfx.Play2D(SoundId.SentinelAlert, 0.45f);
            }
            if (Time.time >= nextQuake)
            {
                nextQuake = Time.time + Random.Range(quakeInterval.x, quakeInterval.y);
                CameraShake.Shake(PlayerLocator.Position, Random.Range(0.35f, 0.7f));
                Sfx.Play(SoundId.Impact, PlayerLocator.Position + Random.insideUnitSphere * 8f, 0.8f);
            }
        }

        private void SetActive(bool on)
        {
            active = on;
            foreach (var l in alarmLights) if (l != null) l.enabled = on;
            foreach (var g in enableDuringEscape) if (g != null) g.SetActive(on);
            if (on)
            {
                nextSiren = Time.time + 0.5f;
                nextQuake = Time.time + 1.5f;
                GameNotifications.Toast("ÇEKİRDEK KARARSIZ! Yüzey asansörüne koş!");
            }
        }
    }
}
