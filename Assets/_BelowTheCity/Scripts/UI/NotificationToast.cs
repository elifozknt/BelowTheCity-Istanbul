using System.Collections;
using System.Collections.Generic;
using BelowTheCity.Core;
using TMPro;
using UnityEngine;

namespace BelowTheCity.UI
{
    /// <summary>Queued pop-ups for phone messages and short info toasts.</summary>
    public sealed class NotificationToast : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text sender;
        [SerializeField] private TMP_Text body;
        [SerializeField, Min(0.5f)] private float messageTime = 5f;
        [SerializeField, Min(0.5f)] private float toastTime = 2.2f;
        [SerializeField] private AudioClip messageSound;

        private readonly Queue<GameMessage> queue = new Queue<GameMessage>();
        private bool showing;

        private void OnEnable()
        {
            GameNotifications.Posted += OnPosted;
            group.alpha = 0f;
        }

        private void OnDisable()
        {
            GameNotifications.Posted -= OnPosted;
            queue.Clear();
            showing = false;
        }

        private void OnPosted(GameMessage m)
        {
            foreach (var q in queue) if (q.Text == m.Text) return;   // never the same line twice in a row
            queue.Enqueue(m);
            if (!showing && isActiveAndEnabled) StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            showing = true;
            while (queue.Count > 0)
            {
                var m = queue.Dequeue();
                sender.gameObject.SetActive(m.IsPhoneMessage);
                sender.text = m.IsPhoneMessage ? $"MESAJ • {m.Sender}" : "";
                body.text = m.Text;
                if (m.IsPhoneMessage && messageSound != null) Audio.AudioManager.Instance?.PlayUISound(messageSound);

                yield return Fade(0f, 1f, 0.2f);
                float hold = m.IsPhoneMessage ? messageTime : toastTime;
                float t = 0f;
                while (t < (queue.Count > 0 ? hold * 0.6f : hold)) { t += Time.unscaledDeltaTime; yield return null; }
                yield return Fade(1f, 0f, 0.25f);
            }
            showing = false;
        }

        private IEnumerator Fade(float from, float to, float time)
        {
            float t = 0f;
            while (t < time)
            {
                t += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(from, to, t / time);
                yield return null;
            }
            group.alpha = to;
        }
    }
}
