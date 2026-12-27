using System.Collections;
using BelowTheCity.Missions;
using BelowTheCity.SideJobs;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Top-left mission tracker: one objective at a time.</summary>
    public sealed class MissionHUD : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text objective;
        [SerializeField] private RectTransform punchTarget;

        private Coroutine punch;
        private bool hasObjective, shownNeedsVehicle;
        private string shownGuide;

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
            hasObjective = show;
            root.SetActive(show);
            if (!show) return;

            var db = ChapterDatabase.Instance;
            int chapter = db != null ? db.IndexOfMission(mission.missionId) : -1;
            title.text = (chapter >= 0 ? $"BÖLÜM {chapter + 1}  •  " : "") + TurkishText.Upper(mission.title);
            Refresh();
            if (punch != null) StopCoroutine(punch);
            if (isActiveAndEnabled) punch = StartCoroutine(Punch());
        }

        /// <summary>Only the current step, plus a small counter. The full list is on the phone (Tab). (Pure, unit-tested.)</summary>
        public static string CurrentStep(MissionDefinition mission, int current, bool needsVehicle = false, string guide = null)
        {
            if (mission == null || current < 0 || current >= mission.objectives.Count) return "";
            string text = needsVehicle ? NeedVehicleText : !string.IsNullOrEmpty(guide) ? guide : mission.objectives[current].description;
            return $"<b>{text}</b>\n<color=#AEB4C4><size=70%>Adım {current + 1}/{mission.objectives.Count}{(mission.objectives[current].optional ? "  •  isteğe bağlı" : "")}</size></color>";
        }

        public const string NeedVehicleText = "Bir araca bin (F)";

        // A running side job has its own panel in the same place: never show two objectives at once.
        private void Update()
        {
            var m = MissionManager.Instance;
            if (m == null) return;
            if (m.NeedsVehicle != shownNeedsVehicle || GuideText(m) != shownGuide) Refresh();
            bool show = hasObjective && (SideJobManager.Instance == null || SideJobManager.Instance.Active == null);
            if (root.activeSelf != show) root.SetActive(show);
        }

        private static string GuideText(MissionManager m) =>
            m.CurrentObjective != null && ObjectiveGuide.TryGet(m.CurrentObjective.targetId, out var text, out _) ? text : null;

        private void Refresh()
        {
            var m = MissionManager.Instance;
            shownNeedsVehicle = m.NeedsVehicle;
            shownGuide = GuideText(m);
            objective.text = CurrentStep(m.ActiveMission, m.ObjectiveIndex, shownNeedsVehicle, shownGuide);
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
