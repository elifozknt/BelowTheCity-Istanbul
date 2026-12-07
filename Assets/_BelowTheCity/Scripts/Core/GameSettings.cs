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
        private const string CameraShakeKey = "btc.cameraShake";
        private const string QualityKey = "btc.quality";
        private const string ShowFpsKey = "btc.showFps";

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

        /// <summary>Accessibility: camera shakes on impacts and big events.</summary>
        public static bool CameraShake
        {
            get => PlayerPrefs.GetInt(CameraShakeKey, 1) == 1;
            set { PlayerPrefs.SetInt(CameraShakeKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        /// <summary>0 = Low, 1 = Medium, 2 = High (see GraphicsQuality).</summary>
        public static int Quality
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, 2), 0, 2);
            set { PlayerPrefs.SetInt(QualityKey, Mathf.Clamp(value, 0, 2)); Changed?.Invoke(); }
        }

        public static bool ShowFps
        {
            get => PlayerPrefs.GetInt(ShowFpsKey, 0) == 1;
            set { PlayerPrefs.SetInt(ShowFpsKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        public static bool Fullscreen
        {
            get => Screen.fullScreen;
            set { Screen.fullScreen = value; Changed?.Invoke(); }
        }
    }
}
