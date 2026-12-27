using System;
using System.Collections;
using System.IO;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace BelowTheCity.Story
{
    /// <summary>PART 17: a carefree tune while the player flies the dragon. On the ground the music of the scene comes back.
    /// PART 19: a player can use a song of his own: a file "ejderha.mp3" (or .ogg / .wav) in the folder "Muzik" next to the game.</summary>
    public sealed class DragonMusic : MonoBehaviour
    {
        [SerializeField] private DragonMount dragon;
        [SerializeField] private AudioClip tune;
        [Tooltip("Seconds on the ground before the tune stops (a short touch-down does not cut it).")]
        [SerializeField, Min(0f)] private float landedSeconds = 1.5f;

        private AudioClip own;
        private float grounded;
        private bool playing;

        public const string OwnFolder = "Muzik", OwnFile = "ejderha";

        private IEnumerator Start()
        {
            string folder = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? "", OwnFolder);
#if UNITY_EDITOR
            if (!Directory.Exists(folder)) folder = Path.Combine("Builds", "Windows_Yeni", OwnFolder);   // Play mode: the song of the finished game
#endif
            folder = Path.GetFullPath(folder);
            foreach (var (ending, type) in new[] { (".mp3", AudioType.MPEG), (".ogg", AudioType.OGGVORBIS), (".wav", AudioType.WAV) })
            {
                string file = Path.Combine(folder, OwnFile + ending);
                if (!File.Exists(file)) continue;
                using (var request = UnityWebRequestMultimedia.GetAudioClip(new Uri(file).AbsoluteUri, type))
                {
                    yield return request.SendWebRequest();
                    if (request.result == UnityWebRequest.Result.Success) own = DownloadHandlerAudioClip.GetContent(request);
                    else Debug.LogWarning($"[BTC] {OwnFile}{ending} could not be read: {request.error}");
                }
                if (own == null) continue;
                own.name = OwnFile;
                tune = own;
                Debug.Log($"[BTC] dragon song: {file} ({own.length:0} s)");
                yield break;
            }
        }

        private void OnDestroy() { if (own != null) Destroy(own); }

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
            if (on) audio.PlayMusic(tune, own != null ? 0.05f : -1f);   // does nothing if it already plays; wins against a change of the scene music in the air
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
