using BelowTheCity.Audio;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Big countdown for timed objectives (late delivery, core meltdown). Pulses red under 30 s, ticks under 10 s.</summary>
    public sealed class ObjectiveTimerHUD : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text caption;
        [SerializeField] private Color calm = new Color(1f, 0.85f, 0.35f);
        [SerializeField] private Color danger = new Color(1f, 0.2f, 0.18f);

        private int lastSecond = -1;

        private void Update()
        {
            var m = MissionManager.Instance;
            bool show = m != null && m.IsTimed;
            if (root.activeSelf != show) root.SetActive(show);
            if (!show) { lastSecond = -1; return; }

            float t = m.RemainingTime;
            int s = Mathf.CeilToInt(t);
            if (s != lastSecond)
            {
                label.text = Format(t);
                if (s <= 10 && s > 0) Sfx.Play2D(SoundId.UIClick, 0.8f);
                lastSecond = s;
            }
            bool urgent = t <= 30f;
            float pulse = urgent ? 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f) : 0f;
            label.color = Color.Lerp(calm, danger, urgent ? 0.6f + 0.4f * pulse : 0f);
            label.transform.localScale = Vector3.one * (1f + (urgent ? 0.06f * pulse : 0f));
            if (caption != null && m.CurrentObjective != null && caption.text != m.CurrentObjective.description)
                caption.text = m.CurrentObjective.description;
        }

        /// <summary>m:ss (unit-tested).</summary>
        public static string Format(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds));
            return $"{s / 60}:{s % 60:00}";
        }
    }
}
