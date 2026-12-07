using UnityEngine;

namespace BelowTheCity.Core
{
    /// <summary>
    /// Spawns Resources/BTC_Bootstrap before the first scene loads, so every scene
    /// (MainMenu or a gameplay scene opened directly in the Editor) has the core services.
    /// </summary>
    public static class GameBootstrap
    {
        public const string PrefabResourcePath = "BTC_Bootstrap";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (GameManager.Instance != null) return;

            var prefab = Resources.Load<GameObject>(PrefabResourcePath);
            if (prefab == null)
            {
                Debug.LogWarning("[BTC] Resources/BTC_Bootstrap not found. Run 'Below The City > Part 1 > Run Full Setup'.");
                return;
            }

            var root = Object.Instantiate(prefab);
            root.name = "[BTC Bootstrap]";
            Object.DontDestroyOnLoad(root);
        }
    }
}
