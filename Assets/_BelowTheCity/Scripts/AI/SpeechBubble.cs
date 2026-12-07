using TMPro;
using UnityEngine;

namespace BelowTheCity.AI
{
    /// <summary>World-space speech text above an NPC (faces the camera, fades out).</summary>
    public sealed class SpeechBubble : MonoBehaviour
    {
        [SerializeField] private TextMeshPro text;
        [SerializeField, Min(0.05f)] private float fade = 0.3f;

        private float hideAt;
        private float shownAt;
        private Camera cachedCamera;

        private void Awake()
        {
            if (text != null) text.enabled = false;
        }

        public void Show(string line, float seconds)
        {
            if (text == null) return;
            text.text = line;
            text.enabled = true;
            shownAt = Time.time;
            hideAt = Time.time + seconds;
        }

        private void LateUpdate()
        {
            if (text == null || !text.enabled) return;
            if (Time.time >= hideAt) { text.enabled = false; return; }

            float a = Mathf.Min(Mathf.Clamp01((Time.time - shownAt) / fade), Mathf.Clamp01((hideAt - Time.time) / fade));
            var c = text.color;
            c.a = a;
            text.color = c;

            if (cachedCamera == null) cachedCamera = Camera.main;
            if (cachedCamera != null) text.transform.rotation = cachedCamera.transform.rotation;
        }
    }
}
