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
    /// Volume settings (persisted), music + ambience crossfades, pooled 2D/3D sound effects.
    /// Works with or without BTC_Mixer: without a mixer, each channel's volume is applied directly
    /// to the sources it owns (Master via AudioListener.volume).
    /// </summary>
    public sealed class AudioManager : PersistentSingleton<AudioManager>
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup sfxGroup;
        [SerializeField] private AudioMixerGroup environmentGroup;
        [SerializeField, Range(0f, 1f)] private float defaultVolume = 0.8f;
        [SerializeField, Min(0f)] private float musicCrossfade = 1.5f;
        [SerializeField, Range(1, 32)] private int sfxVoices = 16;
        [SerializeField, Range(0f, 1f)] private float musicLevel = 0.55f;
        [SerializeField, Range(0f, 1f)] private float ambienceLevel = 0.5f;

        private AudioSource[] musicSources;
        private AudioSource[] ambienceSources;
        private AudioSource uiSource;
        private AudioSource[] voices;
        private int activeMusic, activeAmbience, nextVoice;
        private Coroutine musicFade, ambienceFade;
        private float musicFadeLevel = 1f, ambienceFadeLevel = 1f;

        public event Action<VolumeChannel, float> VolumeChanged;

        public AudioClip CurrentMusic => musicSources != null ? musicSources[activeMusic].clip : null;

        protected override void Awake()
        {
            base.Awake();
            if (!IsPrimaryInstance) return;

            musicSources = new[] { CreateSource("Music A", musicGroup, true), CreateSource("Music B", musicGroup, true) };
            ambienceSources = new[] { CreateSource("Ambience A", environmentGroup, true), CreateSource("Ambience B", environmentGroup, true) };
            uiSource = CreateSource("UI SFX", sfxGroup, false);
            voices = new AudioSource[sfxVoices];
            for (int i = 0; i < voices.Length; i++)
            {
                voices[i] = CreateSource("SFX Voice " + i, sfxGroup, false);
                voices[i].ignoreListenerPause = false;
            }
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

        /// <summary>Linear gain a source of this channel should use (1 when the mixer does the job).</summary>
        public float ChannelGain(VolumeChannel channel) =>
            mixer != null || channel == VolumeChannel.Master ? 1f : GetVolume(channel);

        // ---------------------------------------------------------------- music & ambience

        /// <summary>fadeSeconds below 0 = the normal crossfade. A song that starts with a voice needs a short one.</summary>
        public void PlayMusic(AudioClip clip, float fadeSeconds = -1f)
        {
            if (clip == null || musicSources == null || musicSources[activeMusic].clip == clip && musicSources[activeMusic].isPlaying) return;
            if (musicFade != null) StopCoroutine(musicFade);
            musicFade = StartCoroutine(Crossfade(musicSources, true, clip, fadeSeconds < 0f ? musicCrossfade : fadeSeconds));
        }

        public void StopMusic()
        {
            if (musicSources == null) return;
            if (musicFade != null) StopCoroutine(musicFade);
            musicFade = StartCoroutine(Crossfade(musicSources, true, null, musicCrossfade));
        }

        public void PlayAmbience(AudioClip clip)
        {
            if (ambienceSources == null || ambienceSources[activeAmbience].clip == clip && (clip == null || ambienceSources[activeAmbience].isPlaying)) return;
            if (ambienceFade != null) StopCoroutine(ambienceFade);
            ambienceFade = StartCoroutine(Crossfade(ambienceSources, false, clip, musicCrossfade));
        }

        public void PlayUISound(AudioClip clip, float volume = 1f)
        {
            if (clip != null && uiSource != null) uiSource.PlayOneShot(clip, volume * ChannelGain(VolumeChannel.SFX));
        }

        // ---------------------------------------------------------------- sound effects

        /// <summary>Plays a one-shot from the voice pool. spatial 0 = 2D, 1 = fully 3D at <paramref name="position"/>.</summary>
        public AudioSource PlaySfx(AudioClip clip, Vector3 position, float volume, float pitch, float spatial, float maxDistance)
        {
            if (clip == null || voices == null) return null;
            var v = NextVoice();
            v.transform.position = position;
            v.clip = clip;
            v.volume = Mathf.Clamp01(volume) * ChannelGain(VolumeChannel.SFX);
            v.pitch = pitch;
            v.spatialBlend = spatial;
            v.minDistance = 1.5f;
            v.maxDistance = Mathf.Max(2f, maxDistance);
            v.rolloffMode = AudioRolloffMode.Linear;
            v.dopplerLevel = 0f;
            v.Play();
            return v;
        }

        private AudioSource NextVoice()
        {
            // prefer a free voice; otherwise steal the oldest (round robin)
            for (int i = 0; i < voices.Length; i++)
            {
                var v = voices[(nextVoice + i) % voices.Length];
                if (!v.isPlaying) { nextVoice = (nextVoice + i + 1) % voices.Length; return v; }
            }
            var stolen = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            stolen.Stop();
            return stolen;
        }

        private void Apply(VolumeChannel channel, float linear01)
        {
            if (mixer != null)
            {
                if (!mixer.SetFloat(AudioMath.MixerParameter(channel), AudioMath.LinearToDecibels(linear01)))
                    Debug.LogWarning($"[BTC] Mixer parameter '{AudioMath.MixerParameter(channel)}' is not exposed.");
                return;
            }
            if (channel == VolumeChannel.Master) AudioListener.volume = linear01;
            RefreshLoopVolumes();
        }

        private void RefreshLoopVolumes()
        {
            if (musicSources != null)
            {
                musicSources[activeMusic].volume = musicLevel * musicFadeLevel * ChannelGain(VolumeChannel.Music);
                musicSources[1 - activeMusic].volume = musicLevel * (1f - musicFadeLevel) * ChannelGain(VolumeChannel.Music);
            }
            if (ambienceSources != null)
            {
                ambienceSources[activeAmbience].volume = ambienceLevel * ambienceFadeLevel * ChannelGain(VolumeChannel.Environment);
                ambienceSources[1 - activeAmbience].volume = ambienceLevel * (1f - ambienceFadeLevel) * ChannelGain(VolumeChannel.Environment);
            }
        }

        private IEnumerator Crossfade(AudioSource[] pair, bool isMusic, AudioClip next, float seconds)
        {
            int from = isMusic ? activeMusic : activeAmbience;
            int to = 1 - from;
            if (isMusic) activeMusic = to; else activeAmbience = to;

            pair[to].clip = next;
            if (next != null) pair[to].Play(); else pair[to].Stop();

            float t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                float k = seconds > 0f ? Mathf.Clamp01(t / seconds) : 1f;
                if (isMusic) musicFadeLevel = k; else ambienceFadeLevel = k;
                RefreshLoopVolumes();
                yield return null;
            }
            if (isMusic) musicFadeLevel = 1f; else ambienceFadeLevel = 1f;
            RefreshLoopVolumes();
            pair[from].Stop();
            pair[from].clip = null;
            if (isMusic) musicFade = null; else ambienceFade = null;
        }

        private AudioSource CreateSource(string sourceName, AudioMixerGroup group, bool loop)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = loop;
            src.spatialBlend = 0f;
            src.outputAudioMixerGroup = group != null ? group : sfxGroup;
            src.ignoreListenerPause = true;
            return src;
        }
    }
}
