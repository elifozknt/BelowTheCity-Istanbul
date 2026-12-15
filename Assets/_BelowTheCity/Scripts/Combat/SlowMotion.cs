using System.Collections;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Combat
{
    /// <summary>
    /// PART 9: short slow-motion for big moments (last enemy of an encounter, double kills from a blast).
    /// Never fights the pause menu: it only slows a running game and only restores the speed it set itself.
    /// </summary>
    public sealed class SlowMotion : MonoBehaviour
    {
        private static SlowMotion runner;
        private static float baseFixed = -1f;
        private static float slowScale = -1f;

        public static bool Active => slowScale > 0f;

        public static void Trigger(float scale, float realSeconds)
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;
            if (Active || !Mathf.Approximately(Time.timeScale, 1f)) return;
            if (runner == null) runner = new GameObject("SlowMotion (auto)").AddComponent<SlowMotion>();
            runner.StartCoroutine(runner.Run(Mathf.Clamp(scale, 0.05f, 1f), realSeconds));
        }

        private IEnumerator Run(float scale, float seconds)
        {
            if (baseFixed < 0f) baseFixed = Time.fixedDeltaTime;
            slowScale = scale;
            Time.timeScale = scale;
            Time.fixedDeltaTime = baseFixed * scale;
            Sfx.Play2D(SoundId.SlowMoWhoosh, 0.7f);
            yield return new WaitForSecondsRealtime(seconds);
            if (Mathf.Approximately(Time.timeScale, slowScale)) Time.timeScale = 1f;   // the pause menu may own it now
            Time.fixedDeltaTime = baseFixed;
            slowScale = -1f;
        }

        private void OnDestroy()
        {
            if (runner != this) return;
            if (Active && Mathf.Approximately(Time.timeScale, slowScale)) Time.timeScale = 1f;
            if (baseFixed > 0f) Time.fixedDeltaTime = baseFixed;
            slowScale = -1f;
            runner = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { runner = null; slowScale = -1f; baseFixed = -1f; }
    }
}
