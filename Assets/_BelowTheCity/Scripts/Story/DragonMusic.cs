using BelowTheCity.Audio;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 17: a carefree tune while the player flies the dragon. On the ground the music of the scene comes back.</summary>
    public sealed class DragonMusic : MonoBehaviour
    {
        [SerializeField] private DragonMount dragon;
        [SerializeField] private AudioClip tune;
        [Tooltip("Seconds on the ground before the tune stops (a short touch-down does not cut it).")]
        [SerializeField, Min(0f)] private float landedSeconds = 1.5f;

        private float grounded;
        private bool playing;

        private void Update()
        {
            bool riding = PlayerLocator.IsDriving && ReferenceEquals(PlayerLocator.Vehicle, dragon);
            grounded = riding && !dragon.Grounded ? 0f : grounded + Time.deltaTime;
            Set(ShouldPlay(playing, riding, dragon.Grounded, grounded, landedSeconds));
        }

        private void Set(bool on)
        {
            var audio = AudioManager.Instance;
            if (audio == null) return;
            if (on) audio.PlayMusic(tune);   // does nothing if it already plays; wins against a change of the scene music in the air
            else if (playing)
            {
                var scene = FindFirstObjectByType<SceneAudio>();
                if (scene != null) scene.Refresh();
            }
            playing = on;
        }

        /// <summary>Starts in the air, stops after getting off or after standing for a moment. Pure, unit-tested.</summary>
        public static bool ShouldPlay(bool playing, bool riding, bool onGround, float groundedFor, float limit) =>
            riding && (!onGround || (playing && groundedFor < limit));
    }
}
