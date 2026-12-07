using System.Text;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Phone-like mission terminal (Tab): current mission, objective checklist, message history.</summary>
    public sealed class PhoneUI : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text missionText;
        [SerializeField] private TMP_Text messagesText;
        [SerializeField, Min(1)] private int messagesShown = 6;

        private readonly StringBuilder sb = new StringBuilder(512);

        private void OnEnable()
        {
            if (input != null) input.PhonePressed += Toggle;
            GameNotifications.Posted += OnPosted;
            if (MissionManager.Instance != null) MissionManager.Instance.ObjectiveChanged += OnObjective;
            root.SetActive(false);
        }

        private void OnDisable()
        {
            if (input != null) input.PhonePressed -= Toggle;
            GameNotifications.Posted -= OnPosted;
            if (MissionManager.Instance != null) MissionManager.Instance.ObjectiveChanged -= OnObjective;
        }

        private void Toggle()
        {
            root.SetActive(!root.activeSelf);
            if (root.activeSelf) Refresh();
        }

        private void OnPosted(GameMessage m) { if (root.activeSelf) Refresh(); }
        private void OnObjective(MissionDefinition m, ObjectiveDefinition o, int i) { if (root.activeSelf) Refresh(); }

        private void Refresh()
        {
            sb.Clear();
            var mm = MissionManager.Instance;
            var mission = mm != null ? mm.ActiveMission : null;
            if (mission == null)
            {
                sb.Append("<b>Aktif görev yok</b>");
            }
            else
            {
                sb.Append("<b><color=#FF7AA8>").Append(mission.title).Append("</color></b>\n");
                if (!string.IsNullOrEmpty(mission.summary)) sb.Append("<size=80%>").Append(mission.summary).Append("</size>\n\n");
                for (int i = 0; i < mission.objectives.Count; i++)
                {
                    bool done = i < mm.ObjectiveIndex;
                    bool current = i == mm.ObjectiveIndex;
                    // Done = struck through, current = highlighted, future = dimmed
                    sb.Append(done ? "<color=#5FF0A0>•</color> <alpha=#88><s>" : current ? "<color=#5FF0F5>›</color> " : "<alpha=#55>• ");
                    sb.Append(mission.objectives[i].description).Append(done ? "</s>" : "").Append("<alpha=#FF>\n");
                }
            }
            missionText.text = sb.ToString();

            sb.Clear();
            var history = GameNotifications.History;
            int start = Mathf.Max(0, history.Count - messagesShown);
            for (int i = history.Count - 1; i >= start; i--)
                sb.Append("<b><color=#FFC870>").Append(history[i].Sender).Append("</color></b>\n").Append(history[i].Text).Append("\n\n");
            messagesText.text = sb.Length > 0 ? sb.ToString() : "<alpha=#66>Mesaj yok";
        }
    }
}
