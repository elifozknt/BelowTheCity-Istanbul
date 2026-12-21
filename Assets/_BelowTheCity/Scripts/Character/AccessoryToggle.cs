using System;
using UnityEngine;

namespace BelowTheCity.Character
{
    /// <summary>
    /// Optional sunglasses on the hero's eyes. Off by default; STİL panel → GÖZLÜK puts them on or takes them off.
    /// The choice is saved (PlayerPrefs) and every hero model in the scene follows it at once.
    /// </summary>
    public sealed class AccessoryToggle : MonoBehaviour
    {
        public const string GlassesKey = "btc.glasses";

        [SerializeField] private GameObject glasses;

        public static bool GlassesOn
        {
            get => PlayerPrefs.GetInt(GlassesKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(GlassesKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static event Action Changed;

        private void OnEnable()
        {
            Changed += Apply;
            Apply();
        }

        private void OnDisable() => Changed -= Apply;

        private void Apply()
        {
            if (glasses != null) glasses.SetActive(GlassesOn);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Changed = null;
    }
}
