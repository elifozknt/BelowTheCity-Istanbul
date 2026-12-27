using System.Collections;
using BelowTheCity.Audio;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Cinematic chapter card ("BÖLÜM 4 — MAKİNELERİN ALTINDA") when a chapter's mission starts.</summary>
    public sealed class ChapterTitleCard : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text number;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text tagline;
        [SerializeField, Min(0.5f)] private float hold = 3.2f;

        private Coroutine routine;
        private string lastShown;

        private void Awake() { if (group != null) group.alpha = 0f; }

        private void OnEnable()
        {
            var m = MissionManager.Instance;
            if (m == null) return;
            m.MissionStarted += Show;
            if (m.ActiveMission != null && m.ObjectiveIndex == 0) Show(m.ActiveMission);   // chapter started by loading this scene
        }

        private void OnDisable()
        {
            if (MissionManager.Instance != null) MissionManager.Instance.MissionStarted -= Show;
        }

        private void Show(MissionDefinition mission)
        {
            var db = ChapterDatabase.Instance;
            if (mission == null || db == null || lastShown == mission.missionId) return;
            int i = db.IndexOfMission(mission.missionId);
            if (i < 0) return;
            lastShown = mission.missionId;
            number.text = $"BÖLÜM {i + 1}";
            title.text = TurkishText.Upper(db.chapters[i].title);
            tagline.text = db.chapters[i].tagline;
            if (routine != null) StopCoroutine(routine);
            if (isActiveAndEnabled) routine = StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            Sfx.Play2D(SoundId.MissionComplete, 0.7f);
            yield return Fade(0f, 1f, 0.6f);
            yield return new WaitForSecondsRealtime(hold);
            yield return Fade(1f, 0f, 0.8f);
        }

        private IEnumerator Fade(float from, float to, float time)
        {
            for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, t / time);
                yield return null;
            }
            group.alpha = to;
        }
    }
}
