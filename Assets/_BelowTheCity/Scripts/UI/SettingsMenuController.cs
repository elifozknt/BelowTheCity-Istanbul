using System;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BelowTheCity.UI
{
    /// <summary>Volume (Master/Music/SFX/Environment), mouse sensitivity, invert Y, fullscreen.</summary>
    public sealed class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider environmentSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Toggle invertYToggle;
        [SerializeField] private Toggle autoCameraToggle;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button backButton;

        public event Action Closed;

        private void Awake()
        {
            Bind(masterSlider, VolumeChannel.Master);
            Bind(musicSlider, VolumeChannel.Music);
            Bind(sfxSlider, VolumeChannel.SFX);
            Bind(environmentSlider, VolumeChannel.Environment);

            if (sensitivitySlider != null)
            {
                sensitivitySlider.minValue = GameSettings.MinSensitivity;
                sensitivitySlider.maxValue = GameSettings.MaxSensitivity;
                sensitivitySlider.onValueChanged.AddListener(v => GameSettings.MouseSensitivity = v);
            }
            if (invertYToggle != null) invertYToggle.onValueChanged.AddListener(v => GameSettings.InvertY = v);
            if (autoCameraToggle != null) autoCameraToggle.onValueChanged.AddListener(v => GameSettings.AutoCamera = v);
            if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(v => GameSettings.Fullscreen = v);
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            Refresh();
            if (EventSystem.current != null && masterSlider != null)
                EventSystem.current.SetSelectedGameObject(masterSlider.gameObject);
        }

        public void Close()
        {
            PlayerPrefs.Save();
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        private void Refresh()
        {
            var audio = AudioManager.Instance;
            if (audio != null)
            {
                Set(masterSlider, audio.GetVolume(VolumeChannel.Master));
                Set(musicSlider, audio.GetVolume(VolumeChannel.Music));
                Set(sfxSlider, audio.GetVolume(VolumeChannel.SFX));
                Set(environmentSlider, audio.GetVolume(VolumeChannel.Environment));
            }
            Set(sensitivitySlider, GameSettings.MouseSensitivity);
            if (invertYToggle != null) invertYToggle.SetIsOnWithoutNotify(GameSettings.InvertY);
            if (autoCameraToggle != null) autoCameraToggle.SetIsOnWithoutNotify(GameSettings.AutoCamera);
            if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
        }

        private static void Bind(Slider slider, VolumeChannel channel)
        {
            if (slider == null) return;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.onValueChanged.AddListener(v => AudioManager.Instance?.SetVolume(channel, v));
        }

        private static void Set(Slider slider, float value)
        {
            if (slider != null) slider.SetValueWithoutNotify(value);
        }
    }
}
