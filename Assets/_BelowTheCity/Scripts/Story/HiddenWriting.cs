using TMPro;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: Kerem's notes on the walls. They only glow while the torch shines on them.</summary>
    public sealed class HiddenWriting : MonoBehaviour
    {
        [SerializeField] private TMP_Text text;
        [SerializeField, Min(0.1f)] private float fadeSpeed = 2.5f;

        private float shown;

        private void Awake() => text.alpha = 0f;

        private void Update()
        {
            float next = Mathf.MoveTowards(shown, Flashlight.Shows(transform.position) ? 1f : 0f, fadeSpeed * Time.deltaTime);
            if (Mathf.Approximately(next, shown)) return;
            shown = next;
            text.alpha = shown;
        }
    }
}
