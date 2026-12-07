using BelowTheCity.Core;
using BelowTheCity.Save;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Main menu: New Game, Continue, Settings, Credits, Quit. Keyboard/gamepad navigable.</summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private SettingsMenuController settingsPanel;
        [SerializeField] private CreditsPanel creditsPanel;
        [SerializeField] private ChapterSelectPanel chapterPanel;
        [SerializeField] private Button chaptersButton;

        [Header("Buttons")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        [Header("Audio (optional)")]
        [SerializeField] private AudioClip menuMusic;

        private void Awake()
        {
            newGameButton.onClick.AddListener(() => GameManager.Instance?.StartNewGame());
            continueButton.onClick.AddListener(() => GameManager.Instance?.ContinueGame());
            settingsButton.onClick.AddListener(OpenSettings);
            creditsButton.onClick.AddListener(OpenCredits);
            if (chaptersButton != null) chaptersButton.onClick.AddListener(OpenChapters);
            quitButton.onClick.AddListener(() => GameManager.Instance?.QuitApplication());

            if (settingsPanel != null) settingsPanel.Closed += ShowMain;
            if (creditsPanel != null) creditsPanel.Closed += ShowMain;
            if (chapterPanel != null) chapterPanel.Closed += ShowMain;
        }

        private void Start()
        {
            if (menuMusic != null) Audio.AudioManager.Instance?.PlayMusic(menuMusic);
            ShowMain();
        }

        private void ShowMain()
        {
            if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
            if (creditsPanel != null) creditsPanel.gameObject.SetActive(false);
            if (chapterPanel != null) chapterPanel.gameObject.SetActive(false);
            mainPanel.SetActive(true);

            bool hasSave = SaveManager.Instance != null && SaveManager.Instance.HasSave;
            continueButton.interactable = hasSave;
            Select(hasSave ? continueButton : newGameButton);
        }

        private void OpenSettings()
        {
            mainPanel.SetActive(false);
            settingsPanel.Open();
        }

        private void OpenChapters()
        {
            if (chapterPanel == null) return;
            mainPanel.SetActive(false);
            chapterPanel.Open();
        }

        private void OpenCredits()
        {
            mainPanel.SetActive(false);
            creditsPanel.Open();
        }

        private static void Select(Selectable s)
        {
            if (EventSystem.current != null && s != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
        }
    }
}
