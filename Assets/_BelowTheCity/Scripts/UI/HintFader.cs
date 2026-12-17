using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BelowTheCity.UI
{
    /// <summary>PART 10: the long controls line fades out after a while (it sat under the ability bar); F1 shows it again.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class HintFader : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float showSeconds = 35f;
        [SerializeField, Min(1f)] private float againSeconds = 12f;
        private TMP_Text text;
        private float hideAt, baseAlpha;

        private void Awake()
        {
            text = GetComponent<TMP_Text>();
            baseAlpha = text.color.a;
            hideAt = Time.unscaledTime + showSeconds;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.f1Key.wasPressedThisFrame) hideAt = Time.unscaledTime + againSeconds;
            float target = Time.unscaledTime < hideAt ? baseAlpha : 0f;
            var c = text.color;
            c.a = Mathf.MoveTowards(c.a, target, Time.unscaledDeltaTime * 0.8f);
            text.color = c;
        }
    }
}
