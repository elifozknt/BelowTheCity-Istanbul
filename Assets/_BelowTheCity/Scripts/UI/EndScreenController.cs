using BelowTheCity.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Game Over and Victory screen (same layout, different texts).</summary>
    public sealed class EndScreenController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text subtitle;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Texts")]
        [SerializeField] private string gameOverTitle = "YAKALANDIN";
        [SerializeField] private string gameOverSubtitle = "Son kontrol noktasından devam edebilirsin.";
        [SerializeField] private string victoryTitle = "İSTANBUL YENİDEN AYDINLANDI";
        [SerializeField] private string victorySubtitle = "Every city has another city beneath it.";

        private void Awake()
        {
            restartButton.onClick.AddListener(() => GameManager.Instance?.RestartFromCheckpoint());
            mainMenuButton.onClick.AddListener(() => GameManager.Instance?.QuitToMainMenu());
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
            bool over = next == GameState.GameOver;
            bool won = next == GameState.Victory;
            root.SetActive(over || won);
            if (!over && !won) return;

            title.text = over ? gameOverTitle : victoryTitle;
            subtitle.text = over ? gameOverSubtitle : victorySubtitle;
            if (over && !string.IsNullOrEmpty(GameManager.LastDefeatReason)) subtitle.text = GameManager.LastDefeatReason + "\n" + gameOverSubtitle;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
        }
    }
}
