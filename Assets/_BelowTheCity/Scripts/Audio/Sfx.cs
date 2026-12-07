using System.Collections.Generic;
using UnityEngine;

namespace BelowTheCity.Audio
{
    /// <summary>
    /// One-line sound calls for gameplay code: <c>Sfx.Play(SoundId.Lever, transform.position)</c>.
    /// Picks a random variation and pitch from the AudioLibrary and plays it on the AudioManager voice pool.
    /// Silently does nothing when the library or the AudioManager is missing (e.g. in tests).
    /// </summary>
    public static class Sfx
    {
        private static readonly Dictionary<SoundId, float> lastPlayed = new Dictionary<SoundId, float>();

        public static AudioSource Play(SoundId id, Vector3 position, float volumeScale = 1f)
        {
            var lib = AudioLibrary.Instance;
            var manager = AudioManager.Instance;
            if (lib == null || manager == null || id == SoundId.None) return null;
            var s = lib.Find(id);
            if (s == null || s.clips == null || s.clips.Length == 0) return null;

            float now = Time.unscaledTime;
            if (lastPlayed.TryGetValue(id, out float last) && now - last < s.cooldown) return null;
            lastPlayed[id] = now;

            var clip = s.clips[Random.Range(0, s.clips.Length)];
            float pitch = Random.Range(s.pitch.x, s.pitch.y);
            return manager.PlaySfx(clip, position, s.volume * volumeScale, pitch, s.spatial, s.maxDistance);
        }

        /// <summary>2D (no position): UI, stings, phone.</summary>
        public static AudioSource Play2D(SoundId id, float volumeScale = 1f)
        {
            var listener = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            return Play(id, listener, volumeScale);
        }

        /// <summary>Test hook: forget cooldown timestamps.</summary>
        public static void ResetCooldowns() => lastPlayed.Clear();
    }
}
