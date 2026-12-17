using System.Collections;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Top-left mission tracker. Updates only on mission events.</summary>
    public sealed class MissionHUD : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text objective;
        [SerializeField] private RectTransform punchTarget;

        private Coroutine punch;

        private void OnEnable()
        {
            var m = MissionManager.Instance;
            if (m == null) { root.SetActive(false); return; }
            m.ObjectiveChanged += OnObjectiveChanged;
            OnObjectiveChanged(m.ActiveMission, m.CurrentObjective, m.ObjectiveIndex);
        }

        private void OnDisable()
        {
            if (MissionManager.Instance != null) MissionManager.Instance.ObjectiveChanged -= OnObjectiveChanged;
        }

        private void OnObjectiveChanged(MissionDefinition mission, ObjectiveDefinition current, int index)
        {
            bool show = mission != null && current != null;
            root.SetActive(show);
            if (!show) return;

            var db = ChapterDatabase.Instance;
            int chapter = db != null ? db.IndexOfMission(mission.missionId) : -1;
            title.text = (chapter >= 0 ? $"BÖLÜM {chapter + 1}  •  " : "") + mission.title.ToUpperInvariant();
            objective.text = Checklist(mission, index);
            if (punch != null) StopCoroutine(punch);
            if (isActiveAndEnabled) punch = StartCoroutine(Punch());
        }

        /// <summary>Step-by-step list, built for readability (PART 10): finished steps in soft green, the current one large,
        /// bright and bold, the next ones light grey (no faint alpha, no strike-through). Long missions show a window
        /// around the current step. (Pure, unit-tested.)</summary>
        public static string Checklist(MissionDefinition mission, int current, int window = 3)
        {
            if (mission == null || mission.objectives.Count == 0) return "";
            var sb = new System.Text.StringBuilder();
            int n = mission.objectives.Count;
            int start = Mathf.Clamp(current - 1, 0, Mathf.Max(0, n - window));
            int end = Mathf.Min(n, start + window);
            if (start > 0) sb.Append($"<color=#7CF29A><size=85%>{start} adım tamam</size></color>\n");
            for (int i = start; i < end; i++)
            {
                string d = mission.objectives[i].description;
                if (i < current) sb.Append($"<color=#7CF29A>• </color><color=#9FB3A6><size=88%>{d}</size></color>");
                else if (i == current) sb.Append($"<color=#5FF0F5><b>›</b></color> <color=#FFFFFF><b><size=108%>{d}</size></b></color>");
                else sb.Append($"<color=#C3C8D6><size=90%>• {d}</size></color>");
                if (i < end - 1) sb.Append('\n');
            }
            sb.Append($"\n<color=#8F96AB><size=78%>ADIM {Mathf.Min(current + 1, n)}/{n}</size></color>");
            return sb.ToString();
        }

        private IEnumerator Punch()
        {
            if (punchTarget == null) yield break;
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.unscaledDeltaTime;
                punchTarget.localScale = Vector3.one * (1f + Mathf.Sin(t / 0.35f * Mathf.PI) * 0.08f);
                yield return null;
            }
            punchTarget.localScale = Vector3.one;
        }
    }
}
