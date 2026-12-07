using System;
using System.Collections;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace BelowTheCity.Audio
{
    public enum VolumeChannel { Master, Music, SFX, Environment }

    /// <summary>Pure helpers, unit-tested.</summary>
    public static class AudioMath
    {
        public const float MinDecibels = -80f;

        public static float LinearToDecibels(float linear)
        {
            linear = Mathf.Clamp01(linear);
            return linear <= 0.0001f ? MinDecibels : Mathf.Log10(linear) * 20f;
        }

        /// <summary>Exposed parameter names in BTC_Mixer (create them exactly like this).</summary>
        public static string MixerParameter(VolumeChannel channel)
        {
            switch (channel)
            {
                case VolumeChannel.Master: return "MasterVolume";
                case VolumeChannel.Music: return "MusicVolume";
                case VolumeChannel.SFX: return "SFXVolume";
                default: return "EnvironmentVolume";
            }
        }

        public static string PrefKey(VolumeChannel channel) => "btc.volume." + channel;
    }

    /// <summary>
    /// Volume settings (persisted), music crossfade and 2D UI one-shots.
    /// 3D sounds (engine, NPCs) use their own spatial AudioSources routed to the mixer groups.
    /// </summary>
    public sealed class AudioManager : PersistentSingleton<AudioManager>
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField, Range(0f, 1f)] private float defaultVolume = 0.8f;
        [SerializeField, Min(0f)] private float musicCrossfade = 1.5f;

        private AudioSource[] musicSources;
        private AudioSource uiSource;
        private int activeMusic;
        private Coroutine crossfade;

        public event Action<VolumeChannel, float> VolumeChanged;

        protected override void Awake()
        {
            base.Awake();
            if (!IsPrimaryInstance) return;

            musicSources = new[] { CreateSource("Music A", musicGroup, true), CreateSource("Music B", musicGroup, true) };
            uiSource = CreateSource("UI SFX", sfxGroup, false);
        }

        // AudioMixer.SetFloat is ignored in Awake; apply saved volumes in Start.
        private void Start()
        {
            foreach (VolumeChannel channel in Enum.GetValues(typeof(VolumeChannel)))
                Apply(channel, GetVolume(channel));
        }

        public float GetVolume(VolumeChannel channel) =>
            PlayerPrefs.GetFloat(AudioMath.PrefKey(channel), defaultVolume);

        public void SetVolume(VolumeChannel channel, float linear01)
        {
            linear01 = Mathf.Clamp01(linear01);
            PlayerPrefs.SetFloat(AudioMath.PrefKey(channel), linear01);
            Apply(channel, linear01);
            VolumeChanged?.Invoke(channel, linear01);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSources[activeMusic].clip == clip) return;
            if (crossfade != null) StopCoroutine(crossfade);
            crossfade = StartCoroutine(Crossfade(clip));
        }

        public void PlayUISound(AudioClip clip, float volume = 1f)
        {
            if (clip != null) uiSource.PlayOneShot(clip, volume);
        }

        private void Apply(VolumeChannel channel, float linear01)
        {
            if (mixer != null)
            {
                if (!mixer.SetFloat(AudioMath.MixerParameter(channel), AudioMath.LinearToDecibels(linear01)))
                    Debug.LogWarning($"[BTC] Mixer parameter '{AudioMath.MixerParameter(channel)}' is not exposed.");
            }
            else if (channel == VolumeChannel.Master)
            {
                AudioListener.volume = linear01; // fallback until BTC_Mixer exists
            }
        }

        private IEnumerator Crossfade(AudioClip next)
        {
            var from = musicSources[activeMusic];
            activeMusic = 1 - activeMusic;
            var to = musicSources[activeMusic];
            to.clip = next;
            to.volume = 0f;
            to.Play();

            float t = 0f;
            while (t < musicCrossfade)
            {
                t += Time.unscaledDeltaTime;
                float k = musicCrossfade > 0f ? t / musicCrossfade : 1f;
                to.volume = k;
                from.volume = 1f - k;
                yield return null;
            }
            to.volume = 1f;
            from.Stop();
            crossfade = null;
        }

        private AudioSource CreateSource(string sourceName, AudioMixerGroup group, bool loop)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            src.outputAudioMixerGroup = group;
            src.ignoreListenerPause = true;
            return src;
        }
    }
}
