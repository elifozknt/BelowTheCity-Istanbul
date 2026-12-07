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

            title.text = mission.title.ToUpperInvariant();
            objective.text = $"<color=#5FF0F5>›</color> {current.description}  <alpha=#88>({index + 1}/{mission.objectives.Count})";
            if (punch != null) StopCoroutine(punch);
            if (isActiveAndEnabled) punch = StartCoroutine(Punch());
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
