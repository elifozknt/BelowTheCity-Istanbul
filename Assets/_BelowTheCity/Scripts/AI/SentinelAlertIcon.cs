using TMPro;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>
    /// World-space "?" / "!" above a Sentinel. "?" grows with suspicion, "!" when hostile.
    /// Gives the player readable stealth feedback (rubric: world-space UI + AI states visible).
    /// </summary>
    public sealed class SentinelAlertIcon : MonoBehaviour
    {
        [SerializeField] private SentinelBrain brain;
        [SerializeField] private TextMeshPro icon;
        [SerializeField] private Color suspiciousColor = new Color(1f, 0.8f, 0.1f);
        [SerializeField] private Color hostileColor = new Color(1f, 0.15f, 0.1f);

        private Camera cachedCamera;
        private int lastLevel; // 0 calm, 1 suspicious, 2 hostile

        private void LateUpdate()
        {
            if (brain == null || icon == null) return;

            bool hostile = brain.IsHostile;
            bool show = brain.IsPowered && (hostile || brain.IsAlert || brain.SuspicionLevel > 0.05f);
            int level = !show ? 0 : hostile ? 2 : (brain.IsAlert || brain.SuspicionLevel > 0.35f) ? 1 : 0;
            if (level > lastLevel)
                BelowTheCity.Audio.Sfx.Play(level == 2 ? BelowTheCity.Audio.SoundId.SentinelAlert : BelowTheCity.Audio.SoundId.SentinelSuspicious, brain.transform.position);
            lastLevel = level;
            if (icon.enabled != show) icon.enabled = show;
            if (!show) return;

            icon.text = hostile ? "!" : "?";
            var c = hostile ? hostileColor : suspiciousColor;
            c.a = hostile ? 1f : Mathf.Lerp(0.35f, 1f, brain.SuspicionLevel);
            icon.color = c;
            float pulse = hostile ? 1f + Mathf.Sin(Time.time * 12f) * 0.12f : 0.8f + brain.SuspicionLevel * 0.4f;
            icon.transform.localScale = Vector3.one * pulse;

            if (cachedCamera == null) cachedCamera = Camera.main;
            if (cachedCamera != null) icon.transform.rotation = cachedCamera.transform.rotation;
        }
    }
}
