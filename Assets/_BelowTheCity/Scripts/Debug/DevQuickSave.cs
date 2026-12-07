using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Save;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.DevTools
{
    /// <summary>
    /// Developer-only F5 save / F9 load / F3 AI labels for testing PART 1 before checkpoints exist (PART 2).
    /// Compiled out of release builds.
    /// </summary>
    public sealed class DevQuickSave : MonoBehaviour
    {
        [SerializeField] private Transform player;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || player == null || SaveManager.Instance == null) return;

            if (kb.f5Key.wasPressedThisFrame)
            {
                var data = SaveManager.Instance.CreateSnapshot(gameObject.scene.name, "dev_quicksave",
                    player.position, player.eulerAngles.y);
                if (SaveManager.Instance.Save(data)) UnityEngine.Debug.Log($"[BTC] Quick-saved to {SaveManager.Instance.FilePath}");
            }

            if (kb.f9Key.wasPressedThisFrame) GameManager.Instance?.ContinueGame();

            // F3: show / hide AI state labels above every NPC
            if (kb.f3Key.wasPressedThisFrame) NPCDebugLabel.GlobalVisible = !NPCDebugLabel.GlobalVisible;
        }
#endif
    }
}
