using System;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Main menu chapter list. Chapters open as you finish them (ChapterProgress).</summary>
    public sealed class ChapterSelectPanel : MonoBehaviour
    {
        [SerializeField] private Button[] chapterButtons = Array.Empty<Button>();
        [SerializeField] private TMP_Text[] chapterLabels = Array.Empty<TMP_Text>();
        [SerializeField] private TMP_Text detail;
        [SerializeField] private Button backButton;

        public event Action Closed;

        private void Awake()
        {
            for (int i = 0; i < chapterButtons.Length; i++)
            {
                int index = i;
                chapterButtons[i].onClick.AddListener(() => Play(index));
            }
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            Refresh();
            if (EventSystem.current != null && chapterButtons.Length > 0) EventSystem.current.SetSelectedGameObject(chapterButtons[0].gameObject);
        }

        private void Refresh()
        {
            var db = ChapterDatabase.Instance;
            int unlocked = ChapterProgress.Unlocked;
            for (int i = 0; i < chapterButtons.Length; i++)
            {
                bool exists = db != null && i < db.chapters.Count;
                bool open = exists && ChapterLogic.IsUnlocked(i, unlocked);
                chapterButtons[i].gameObject.SetActive(exists);
                chapterButtons[i].interactable = open;
                if (exists && i < chapterLabels.Length)
                    chapterLabels[i].text = open ? $"{i + 1}.  {db.chapters[i].title.ToUpperInvariant()}" : $"{i + 1}.  KİLİTLİ";
            }
            if (detail != null)
                detail.text = db == null ? "" : $"{Mathf.Min(unlocked, db.chapters.Count)} / {db.chapters.Count} bölüm açık. Bir bölümü bitirince sonraki açılır.";
        }

        private void Play(int index)
        {
            if (!ChapterLogic.IsUnlocked(index, ChapterProgress.Unlocked)) return;
            GameManager.Instance?.StartChapter(index);
        }

        private void Close()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }
    }
}
