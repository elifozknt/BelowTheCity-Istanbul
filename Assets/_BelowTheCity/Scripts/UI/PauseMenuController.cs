using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Reacts to GameManager.StateChanged (event-driven, no polling).</summary>
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private SettingsMenuController settingsPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        private void Awake()
        {
            resumeButton.onClick.AddListener(() => GameManager.Instance?.Resume());
            settingsButton.onClick.AddListener(OpenSettings);
            restartButton.onClick.AddListener(() => GameManager.Instance?.RestartFromCheckpoint());
            mainMenuButton.onClick.AddListener(() => GameManager.Instance?.QuitToMainMenu());
            quitButton.onClick.AddListener(() => GameManager.Instance?.QuitApplication());
            if (settingsPanel != null) settingsPanel.Closed += ShowRoot;
            root.SetActive(false);
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null) GameManager.Instance.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(GameState previous, GameState next)
        {
            if (next == GameState.Paused) ShowRoot();
            else
            {
                root.SetActive(false);
                if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
            }
        }

        private void ShowRoot()
        {
            root.SetActive(true);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }

        private void OpenSettings()
        {
            root.SetActive(false);
            settingsPanel.Open();
        }
    }
}
