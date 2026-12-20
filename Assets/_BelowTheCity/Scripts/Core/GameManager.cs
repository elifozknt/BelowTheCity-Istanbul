using System;
using BelowTheCity.Events;
using BelowTheCity.Save;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BelowTheCity.Core
{
    /// <summary>
    /// Central game-state manager (rubric: Core loop and game state).
    /// Owns the GameStateMachine and applies side effects: time scale, cursor, scene flow.
    /// Other systems listen to StateChanged instead of polling.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class GameManager : PersistentSingleton<GameManager>
    {
        [Header("Scenes")]
        [SerializeField] private string mainMenuScene = SceneIds.MainMenu;
        [SerializeField] private string firstGameplayScene = SceneIds.Istanbul;

        [Header("Input")]
        [Tooltip("BTC_Controls.inputactions. The 'Global' map stays enabled for Pause.")]
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string pauseActionPath = "Global/Pause";

        [Header("Event channels (optional)")]
        [SerializeField] private VoidEventChannelSO playerDiedChannel;
        [SerializeField] private VoidEventChannelSO victoryChannel;

        private readonly GameStateMachine fsm = new GameStateMachine();
        private InputAction pauseAction;

        public GameState State => fsm.Current;

        /// <summary>(previous, next)</summary>
        public event Action<GameState, GameState> StateChanged;

        protected override void Awake()
        {
            base.Awake();
            if (!IsPrimaryInstance) return;
            fsm.Changed += OnFsmChanged;
            if (inputActions != null) pauseAction = inputActions.FindAction(pauseActionPath, false);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            if (playerDiedChannel != null) playerDiedChannel.OnRaised += TriggerGameOver;
            if (victoryChannel != null) victoryChannel.OnRaised += TriggerVictory;
            if (pauseAction != null)
            {
                pauseAction.performed += OnPausePerformed;
                pauseAction.actionMap.Enable();
            }
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (playerDiedChannel != null) playerDiedChannel.OnRaised -= TriggerGameOver;
            if (victoryChannel != null) victoryChannel.OnRaised -= TriggerVictory;
            if (pauseAction != null) pauseAction.performed -= OnPausePerformed;
        }

        // Note: no LoadSceneMode check - in the Editor the first scene of Play mode is not always
        // reported as Single, which left the game stuck in Boot (no input, cursor visible).
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ResolveStateFor(scene);

        // Safety net: if the first sceneLoaded was missed, fix the state on the first frame.
        private void Start()
        {
            if (State == GameState.Boot) ResolveStateFor(SceneManager.GetActiveScene());
        }

        private void ResolveStateFor(Scene scene)
        {
            if (scene.name == mainMenuScene) fsm.Force(GameState.MainMenu);
            else if (SceneIds.IsGameplay(scene.name)) fsm.Force(GameState.Playing);
        }

        private void OnPausePerformed(InputAction.CallbackContext _) => TogglePause();

        // ---------- Public API (called by menus / gameplay events) ----------

        private int runChapter = -1;   // chapter this run was started from (-1 = New Game)

        public void StartNewGame()
        {
            runChapter = -1;
            GameNotifications.ClearHistory();
            WorldStateManager.Instance?.ResetState();
            SaveManager.Instance?.BeginNewRun();
            LoadScene(firstGameplayScene);
        }

        /// <summary>
        /// Start chapter <paramref name="index"/> (0-based) from the chapter menu: world state as if the
        /// earlier chapters were played, then load its scene at its spawn point.
        /// </summary>
        public void StartChapter(int index)
        {
            var db = BelowTheCity.Missions.ChapterDatabase.Instance;
            if (db == null || index < 0 || index >= db.chapters.Count) { StartNewGame(); return; }
            var chapter = db.chapters[index];
            runChapter = index;
            GameNotifications.ClearHistory();
            SaveManager.Instance?.BeginNewRun();
            WorldStateManager.Instance?.Restore(BelowTheCity.Missions.ChapterLogic.BuildWorldState(chapter, db.chapters, index));
            BelowTheCity.Interaction.SpawnPoint.PendingId = string.IsNullOrEmpty(chapter.spawnId) ? null : chapter.spawnId;
            LoadScene(string.IsNullOrEmpty(chapter.scene) ? firstGameplayScene : chapter.scene);
        }

        /// <summary>Why the last Game Over happened (shown on the end screen). Cleared on restart.</summary>
        public static string LastDefeatReason { get; private set; }

        public void TriggerGameOver(string reason)
        {
            LastDefeatReason = reason;
            TriggerGameOver();
        }

        public void ContinueGame()
        {
            var save = SaveManager.Instance;
            if (save != null && save.TryLoad(out var data))
            {
                WorldStateManager.Instance?.Restore(data.worldState);
                save.SetPendingLoad(data);
                LoadScene(data.sceneName);
            }
            else
            {
                StartNewGame();
            }
        }

        /// <summary>Restart button on Pause / Game Over: last checkpoint of this run, otherwise the start of this run.</summary>
        public void RestartFromCheckpoint()
        {
            if (SaveManager.Instance != null && SaveManager.Instance.SavedThisRun && SaveManager.Instance.HasSave) ContinueGame();
            else if (runChapter >= 0) StartChapter(runChapter);
            else StartNewGame();
        }

        public void QuitToMainMenu() => LoadScene(mainMenuScene);

        /// <summary>Gameplay-to-gameplay travel (metro entrance etc.). World state is kept in memory.</summary>
        public void TravelTo(string sceneName)
        {
            SaveManager.Instance?.ClearPendingLoad();
            LoadScene(sceneName);
        }

        public void TogglePause()
        {
            if (State == GameState.Playing) fsm.TryTransition(GameState.Paused);
            else if (State == GameState.Paused) fsm.TryTransition(GameState.Playing);
        }

        public void Resume()
        {
            if (State == GameState.Paused) fsm.TryTransition(GameState.Playing);
        }

        public void TriggerGameOver() => fsm.TryTransition(GameState.GameOver);
        public void TriggerVictory() => fsm.TryTransition(GameState.Victory);

        public void QuitApplication()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------- Internals ----------

        private void LoadScene(string sceneName)
        {
            if (!fsm.TryTransition(GameState.Loading)) fsm.Force(GameState.Loading);

            if (SceneTransitionManager.Instance != null) SceneTransitionManager.Instance.LoadScene(sceneName);
            else SceneManager.LoadScene(sceneName);
        }

        private void OnFsmChanged(GameState previous, GameState next)
        {
            if (next == GameState.Playing && previous != GameState.Paused) LastDefeatReason = null;
            ApplySideEffects(next);
            Debug.Log($"[BTC] GameState {previous} -> {next}");
            StateChanged?.Invoke(previous, next);
        }

        private static void ApplySideEffects(GameState state)
        {
            bool frozen = state == GameState.Paused || state == GameState.GameOver || state == GameState.Victory;
            Time.timeScale = frozen ? 0f : 1f;

            bool lockCursor = state == GameState.Playing;
            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;
        }
    }
}
