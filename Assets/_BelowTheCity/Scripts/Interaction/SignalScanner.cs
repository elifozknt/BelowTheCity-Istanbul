using System.Collections;
using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// Echo scanner (Q): a blue pulse ring expands, nearby ScanTargets light up,
    /// close ones count for Scan objectives. It makes noise, so Sentinels may come.
    /// </summary>
    public sealed class SignalScanner : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField, Min(1f)] private float revealRadius = 25f;
        [SerializeField, Min(1f)] private float reportRadius = 12f;
        [SerializeField, Min(0f)] private float cooldown = 2f;
        [SerializeField, Min(0f)] private float noiseRadius = 8f;
        [SerializeField] private LineRenderer pulse;
        [SerializeField, Min(0.1f)] private float pulseDuration = 0.9f;
        [SerializeField] private AudioSource sfx;

        private const int Segments = 64;
        private float lastScan = float.NegativeInfinity;

        public float CooldownRemaining => Mathf.Max(0f, lastScan + cooldown - Time.time);

        private void OnEnable()
        {
            if (input != null) input.ScanPressed += OnScan;
            if (pulse != null) { pulse.positionCount = Segments; pulse.loop = true; pulse.enabled = false; }
        }

        private void OnDisable()
        {
            if (input != null) input.ScanPressed -= OnScan;
        }

        private void OnScan()
        {
            if (PlayerLocator.IsDriving) { GameNotifications.Toast("Taramak için araçtan in (F)"); return; }
            if (CooldownRemaining > 0f) return;
            lastScan = Time.time;
            if (sfx != null && sfx.clip != null) sfx.Play();   // otherwise GameAudioDirector plays the scan pulse from the noise event
            if (pulse != null) StartCoroutine(Pulse());
            NoiseSystem.Emit(transform.position, noiseRadius, NoiseType.Scanner, gameObject);

            float nearestUnreported = float.MaxValue;
            int revealed = 0;
            foreach (var target in ScanTarget.All)
            {
                float d = Vector3.Distance(transform.position, target.transform.position);
                if (d > revealRadius) { nearestUnreported = Mathf.Min(nearestUnreported, d); continue; }
                target.Reveal();
                revealed++;
                if (d <= reportRadius) MissionEvents.Report(ObjectiveType.Scan, target.TargetId);
                else nearestUnreported = Mathf.Min(nearestUnreported, d);
            }

            if (revealed == 0)
                GameNotifications.Toast(nearestUnreported < float.MaxValue ? $"Sinyal zayıf… ~{Mathf.RoundToInt(nearestUnreported)} m" : "Sinyal yok");
        }

        private IEnumerator Pulse()
        {
            pulse.enabled = true;
            float t = 0f;
            while (t < pulseDuration)
            {
                t += Time.deltaTime;
                float k = t / pulseDuration;
                float radius = Mathf.Lerp(0.5f, revealRadius, k);
                Vector3 c = transform.position + Vector3.up * 0.3f;
                for (int i = 0; i < Segments; i++)
                {
                    float a = i * Mathf.PI * 2f / Segments;
                    pulse.SetPosition(i, c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius);
                }
                pulse.widthMultiplier = Mathf.Lerp(0.6f, 0.05f, k);
                yield return null;
            }
            pulse.enabled = false;
        }
    }
}
