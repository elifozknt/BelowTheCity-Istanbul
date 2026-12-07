using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BelowTheCity.Core
{
    /// <summary>Async scene loading with a screen fade. Runs on unscaled time so it works while paused.</summary>
    public sealed class SceneTransitionManager : PersistentSingleton<SceneTransitionManager>
    {
        [SerializeField, Min(0f)] private float fadeDuration = 0.6f;
        [SerializeField] private Color fadeColor = Color.black;

        private CanvasGroup fadeGroup;

        public bool IsLoading { get; private set; }
        public event Action<string> LoadStarted;
        public event Action<string> LoadCompleted;

        protected override void Awake()
        {
            base.Awake();
            if (!IsPrimaryInstance) return;
            BuildFadeCanvas();
        }

        public void LoadScene(string sceneName)
        {
            if (IsLoading) return;
            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;
            LoadStarted?.Invoke(sceneName);
            fadeGroup.blocksRaycasts = true;
            yield return Fade(0f, 1f);

            var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (op == null)
            {
                Debug.LogError($"[BTC] Scene '{sceneName}' is not in Build Settings.");
            }
            else
            {
                while (!op.isDone) yield return null;
                yield return null; // let Start() run in the new scene
                LoadCompleted?.Invoke(sceneName);
            }

            yield return Fade(1f, 0f);
            fadeGroup.blocksRaycasts = false;
            IsLoading = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            if (fadeDuration <= 0f) { fadeGroup.alpha = to; yield break; }
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                fadeGroup.alpha = Mathf.Lerp(from, to, t / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = to;
        }

        private void BuildFadeCanvas()
        {
            var canvasGo = new GameObject("FadeCanvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            fadeGroup = canvasGo.AddComponent<CanvasGroup>();
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;

            var imageGo = new GameObject("Fade");
            imageGo.transform.SetParent(canvasGo.transform, false);
            var image = imageGo.AddComponent<Image>();
            image.color = fadeColor;
            var rt = image.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
