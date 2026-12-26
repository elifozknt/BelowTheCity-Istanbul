using BelowTheCity.Core;
using BelowTheCity.Missions;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.UI
{
    /// <summary>
    /// Small controls card. Shows only the keys that matter now - on foot, in a car or in a fight - the first time
    /// each situation comes up, then fades out. F1 shows it again.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HintFader : MonoBehaviour
    {
        private enum Context { OnFoot, Driving, Fight }

        [SerializeField] private TMP_Text label;
        [SerializeField, TextArea] private string onFootText;
        [SerializeField, TextArea] private string drivingText;
        [SerializeField, TextArea] private string fightText;
        [SerializeField, Min(1f)] private float firstSeconds = 20f;
        [SerializeField, Min(1f)] private float againSeconds = 12f;

        private static readonly bool[] seen = new bool[3];   // once per session, not after every restart
        private CanvasGroup group;
        private float hideAt;
        private bool rodeBefore;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => System.Array.Clear(seen, 0, seen.Length);

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
        }

        private void Update()
        {
            var now = PlayerLocator.IsDriving ? Context.Driving : StoryEncounter.Current != null ? Context.Fight : Context.OnFoot;
            bool riding = PlayerLocator.Vehicle is BelowTheCity.Story.DragonMount;   // PART 16: the dragon has its own keys
            if (riding && !rodeBefore) Show(BelowTheCity.Story.DragonMount.KeysText, firstSeconds);
            rodeBefore = riding;
            var kb = Keyboard.current;
            if (riding) { if (kb != null && kb.f1Key.wasPressedThisFrame) Show(BelowTheCity.Story.DragonMount.KeysText, againSeconds); }
            else if (!seen[(int)now]) { seen[(int)now] = true; Show(now, firstSeconds); }
            else if (kb != null && kb.f1Key.wasPressedThisFrame) Show(now, againSeconds);

            group.alpha = Mathf.MoveTowards(group.alpha, Time.time < hideAt ? 1f : 0f, Time.unscaledDeltaTime * 2f);
        }

        private void Show(Context context, float seconds) =>
            Show(context == Context.Driving ? drivingText : context == Context.Fight ? fightText : onFootText, seconds);

        private void Show(string text, float seconds)
        {
            label.text = text;
            hideAt = Time.time + seconds;
        }
    }
}
