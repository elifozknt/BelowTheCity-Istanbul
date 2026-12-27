using System.Collections;
using TMPro;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: subtitles of a phone call (typed letter by letter) and one status line (timers, rings).</summary>
    public sealed class StoryPanel : MonoBehaviour
    {
        [SerializeField] private CanvasGroup call;
        [SerializeField] private TMP_Text speaker, line, status;
        [Tooltip("PART 20: one small row with the keys, while the player rides the dragon.")]
        [SerializeField] private GameObject keys;
        [SerializeField, Min(1f)] private float lettersPerSecond = 34f;
        [SerializeField, Min(0f)] private float pause = 1.7f;

        public static StoryPanel Instance { get; private set; }
        public bool Talking { get; private set; }

        private void Awake()
        {
            Instance = this;
            call.alpha = 0f;
            status.text = "";
            if (keys != null) keys.SetActive(false);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public static void Say(string who, string[] lines)
        {
            if (Instance == null || lines == null || lines.Length == 0) return;
            Instance.StopAllCoroutines();
            Instance.StartCoroutine(Instance.Type(who, lines));
        }

        public static void Status(string text)
        {
            if (Instance != null && Instance.status.text != text) Instance.status.text = text;
        }

        public static void Keys(bool on)
        {
            if (Instance != null && Instance.keys != null) Instance.keys.SetActive(on);
        }

        private IEnumerator Type(string who, string[] lines)
        {
            Talking = true;
            speaker.text = who;
            call.alpha = 1f;
            foreach (var l in lines)
            {
                line.text = l;
                for (float n = 0f; n < l.Length; n += lettersPerSecond * Time.deltaTime)
                {
                    line.maxVisibleCharacters = (int)n;
                    yield return null;
                }
                line.maxVisibleCharacters = int.MaxValue;
                yield return new WaitForSeconds(pause + l.Length * 0.02f);
            }
            for (float a = 1f; a > 0f; a -= Time.deltaTime * 2f) { call.alpha = a; yield return null; }
            call.alpha = 0f;
            Talking = false;
        }
    }
}
