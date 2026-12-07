using System;
using UnityEngine;

namespace BelowTheCity.Audio
{
    /// <summary>
    /// Data-only list of the game's clips (rubric: ScriptableObjects). Lives in Resources so systems can
    /// find it without scene references: Resources/BTC_AudioLibrary.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Below The City/Audio Library", fileName = "BTC_AudioLibrary")]
    public sealed class AudioLibrary : ScriptableObject
    {
        public const string ResourcePath = "BTC_AudioLibrary";

        [Serializable]
        public sealed class Sound
        {
            public SoundId id;
            public AudioClip[] clips = Array.Empty<AudioClip>();
            [Range(0f, 1f)] public float volume = 1f;
            public Vector2 pitch = new Vector2(0.95f, 1.05f);
            [Tooltip("0 = 2D (UI, stings), 1 = 3D at the given position.")]
            [Range(0f, 1f)] public float spatial = 1f;
            [Min(2f)] public float maxDistance = 30f;
            [Tooltip("Ignore new requests for this long after the last one (stops machine-gun repeats).")]
            [Min(0f)] public float cooldown = 0.04f;
        }

        [Serializable] public sealed class MusicLoop { public MusicId id; public AudioClip clip; }
        [Serializable] public sealed class AmbienceLoop { public AmbienceId id; public AudioClip clip; }

        public Sound[] sounds = Array.Empty<Sound>();
        public MusicLoop[] music = Array.Empty<MusicLoop>();
        public AmbienceLoop[] ambience = Array.Empty<AmbienceLoop>();
        public AudioClip engineLoop;
        public AudioClip sparkLoop;
        public AudioClip elevatorLoop;

        private static AudioLibrary cached;
        private static bool searched;

        /// <summary>The library in Resources (null if the setup has not created it yet).</summary>
        public static AudioLibrary Instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<AudioLibrary>(ResourcePath);
                }
                return cached;
            }
        }

        public Sound Find(SoundId id)
        {
            foreach (var s in sounds) if (s != null && s.id == id) return s;
            return null;
        }

        public AudioClip Music(MusicId id)
        {
            foreach (var m in music) if (m != null && m.id == id) return m.clip;
            return null;
        }

        public AudioClip Ambience(AmbienceId id)
        {
            foreach (var a in ambience) if (a != null && a.id == id) return a.clip;
            return null;
        }
    }
}
