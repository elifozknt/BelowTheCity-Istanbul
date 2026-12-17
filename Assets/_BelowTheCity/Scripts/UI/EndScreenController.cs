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

        /// <summary>PART 9.1: shot -> VURULDUN, other injuries -> AĞIR YARALANDIN, caught -> YAKALANDIN.</summary>
        private string DefeatTitle()
        {
            var ph = BelowTheCity.Core.PlayerLocator.Player != null ? BelowTheCity.Core.PlayerLocator.Player.GetComponent<BelowTheCity.Player.PlayerHealth>() : null;
            if (ph == null || ph.IsAlive) return gameOverTitle;
            var src = ph.LastSource;
            bool gunfire = src != null && (src.GetComponentInParent<BelowTheCity.Combat.EnemyBrain>() != null ||
                                           src.GetComponentInParent<BelowTheCity.Combat.PursuerCar>() != null ||
                                           src.GetComponentInParent<BelowTheCity.Combat.ExplosiveBarrel>() != null);
            return gunfire ? "VURULDUN" : "AĞIR YARALANDIN";
        }

        private void OnStateChanged(GameState previous, GameState next)
        {
            bool over = next == GameState.GameOver;
            bool won = next == GameState.Victory;
            root.SetActive(over || won);
            if (!over && !won) return;

            title.text = over ? DefeatTitle() : victoryTitle;
            subtitle.text = over ? gameOverSubtitle : victorySubtitle;
            if (over && !string.IsNullOrEmpty(GameManager.LastDefeatReason)) subtitle.text = GameManager.LastDefeatReason + "\n" + gameOverSubtitle;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
        }
    }
}
