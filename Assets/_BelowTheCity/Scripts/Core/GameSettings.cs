using System;
using UnityEngine;

namespace BelowTheCity.Core
{
    /// <summary>Player-facing options stored in PlayerPrefs (volume lives in AudioManager).</summary>
    public static class GameSettings
    {
        private const string SensitivityKey = "btc.sensitivity";
        private const string InvertYKey = "btc.invertY";
        private const string AutoCameraKey = "btc.autoCamera";

        public const float MinSensitivity = 0.1f;
        public const float MaxSensitivity = 3f;

        public static event Action Changed;

        public static float MouseSensitivity
        {
            get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
            set { PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp(value, MinSensitivity, MaxSensitivity)); Changed?.Invoke(); }
        }

        public static bool InvertY
        {
            get => PlayerPrefs.GetInt(InvertYKey, 0) == 1;
            set { PlayerPrefs.SetInt(InvertYKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        /// <summary>Camera slowly swings behind the player while walking (touchpad friendly).</summary>
        public static bool AutoCamera
        {
            get => PlayerPrefs.GetInt(AutoCameraKey, 1) == 1;
            set { PlayerPrefs.SetInt(AutoCameraKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        public static bool Fullscreen
        {
            get => Screen.fullScreen;
            set { Screen.fullScreen = value; Changed?.Invoke(); }
        }
    }
}
