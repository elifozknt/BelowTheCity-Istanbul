using UnityEngine;

namespace BelowTheCity.Core
{
    /// <summary>
    /// Base for the few cross-scene services living on the Bootstrap prefab.
    /// Lifetime (DontDestroyOnLoad) is owned by GameBootstrap, not by this class.
    /// </summary>
    public abstract class PersistentSingleton<T> : MonoBehaviour where T : PersistentSingleton<T>
    {
        public static T Instance { get; private set; }

        protected bool IsPrimaryInstance => Instance == this;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"[BTC] Duplicate {typeof(T).Name} on '{name}' removed.");
                Destroy(this);
                return;
            }
            Instance = (T)this;
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
