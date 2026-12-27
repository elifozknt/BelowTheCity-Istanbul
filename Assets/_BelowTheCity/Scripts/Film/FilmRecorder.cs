#if UNITY_EDITOR || BTC_FILM
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEngine;

namespace BelowTheCity.Film
{
    /// <summary>
    /// Saves the picture and the sound of the running game while a film take plays: name_N.mjpg (JPEG frames) + name.f32 (stereo float).
    /// The game is stepped at exactly 30 frames a second while recording, so the film never stutters.
    /// Only in the special film build (BTC_FILM); the game that is handed in does not contain it.
    /// </summary>
    internal sealed class FilmRecorder
    {
        public const int Fps = 30;
        private const long PartBytes = 250L * 1024 * 1024;

        private RenderTexture screen, upright;
        private Texture2D frame;
        private FileStream picture, sound;
        private bool running;
        private int oldTarget, oldSync, part;
        private string file;
        private byte[] soundBytes = new byte[0];

        public bool Running => running;
        public float Seconds => frames / (float)Fps;
        private int frames;

        public void Start(MonoBehaviour host, string path)
        {
            if (running) return;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            file = path;
            part = 0;
            frames = 0;
            int w = Screen.width & ~1, h = Screen.height & ~1;
            foreach (var old in Directory.GetFiles(Path.GetDirectoryName(path), Path.GetFileName(path) + "_*.mjpg")) File.Delete(old);
            picture = File.Create($"{file}_0.mjpg");
            sound = File.Create(file + ".f32");
            screen = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32);
            upright = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32);
            frame = new Texture2D(w, h, TextureFormat.RGB24, false);
            oldTarget = Application.targetFrameRate;
            oldSync = QualitySettings.vSyncCount;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Time.captureFramerate = Fps;
            AudioRenderer.Start();
            running = true;
            host.StartCoroutine(Loop());
            Debug.Log($"[BTC Film] recording {w}x{h} sound {AudioSettings.outputSampleRate} Hz -> {file}");
        }

        private IEnumerator Loop()
        {
            var end = new WaitForEndOfFrame();
            while (running)
            {
                yield return end;
                if (!running) yield break;
                ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
                if (SystemInfo.graphicsUVStartsAtTop) Graphics.Blit(screen, upright, new Vector2(1f, -1f), new Vector2(0f, 1f));
                else Graphics.Blit(screen, upright);
                var old = RenderTexture.active;
                RenderTexture.active = upright;
                frame.ReadPixels(new Rect(0, 0, frame.width, frame.height), 0, 0, false);
                RenderTexture.active = old;
                byte[] jpg = frame.EncodeToJPG(88);
                if (picture.Length > PartBytes) { picture.Dispose(); picture = File.Create($"{file}_{++part}.mjpg"); }
                picture.Write(jpg, 0, jpg.Length);
                frames++;

                int samples = AudioRenderer.GetSampleCountForCaptureFrame();
                using (var buffer = new NativeArray<float>(samples * 2, Allocator.Temp))
                {
                    AudioRenderer.Render(buffer);
                    var floats = buffer.ToArray();
                    if (soundBytes.Length < floats.Length * 4) soundBytes = new byte[floats.Length * 4];
                    System.Buffer.BlockCopy(floats, 0, soundBytes, 0, floats.Length * 4);
                    sound.Write(soundBytes, 0, floats.Length * 4);
                }
            }
        }

        public void Stop()
        {
            if (!running) return;
            running = false;
            AudioRenderer.Stop();
            Time.captureFramerate = 0;
            Application.targetFrameRate = oldTarget;
            QualitySettings.vSyncCount = oldSync;
            picture.Dispose();
            sound.Dispose();
            Object.Destroy(screen);
            Object.Destroy(upright);
            Object.Destroy(frame);
            Debug.Log("[BTC Film] saved " + file);
        }
    }
}
#endif
