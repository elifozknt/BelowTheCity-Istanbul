using System;
using System.Collections;
using System.Collections.Generic;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BelowTheCity.Abilities
{
    /// <summary>
    /// PART 10: the "kutu açılımı" reel. A strip of reward cards scrolls under a centre marker, slows down,
    /// stops on the prize, flashes in its rarity colour and the reward is applied. Runs on unscaled time.
    /// </summary>
    public sealed class CrateRewardUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private RectTransform strip;
        [SerializeField] private RectTransform cardTemplate;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private Image flash;
        [SerializeField, Min(10f)] private float cardWidth = 170f;
        [SerializeField, Min(0.5f)] private float spinTime = 2.8f;

        public static CrateRewardUI Instance { get; private set; }
        public bool Busy { get; private set; }

        private readonly List<GameObject> cards = new List<GameObject>();
        private const int Count = 34, PrizeIndex = 29;

        private void Awake()
        {
            Instance = this;
            if (root != null) root.SetActive(false);
            if (cardTemplate != null) cardTemplate.gameObject.SetActive(false);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void Spin(CrateReward prize, Action onDone)
        {
            if (Busy) { onDone?.Invoke(); return; }
            StartCoroutine(Run(prize, onDone));
        }

        /// <summary>Reel ease-out: fast start, long slow finish (0..1 -> 0..1). Unit-tested.</summary>
        public static float Ease(float u)
        {
            u = Mathf.Clamp01(u);
            return 1f - Mathf.Pow(1f - u, 4f);
        }

        private IEnumerator Run(CrateReward prize, Action onDone)
        {
            Busy = true;
            root.SetActive(true);
            foreach (var c in cards) Destroy(c);
            cards.Clear();
            for (int i = 0; i < Count; i++)
            {
                var r = i == PrizeIndex ? prize : CrateRewards.Roll(UnityEngine.Random.value, UnityEngine.Random.value, false, false);
                var card = Instantiate(cardTemplate, strip);
                card.gameObject.SetActive(true);
                card.anchoredPosition = new Vector2(i * cardWidth, 0f);
                var bg = card.GetComponent<Image>();
                if (bg != null) bg.color = CrateRewards.ColorOf(r.rarity) * new Color(0.45f, 0.45f, 0.45f, 1f) + new Color(0f, 0f, 0f, 0.9f);
                var bar = card.Find("Bar") != null ? card.Find("Bar").GetComponent<Image>() : null;
                if (bar != null) bar.color = CrateRewards.ColorOf(r.rarity);
                var txt = card.GetComponentInChildren<TMP_Text>();
                if (txt != null) txt.text = r.name;
                cards.Add(card.gameObject);
            }
            if (resultText != null) resultText.text = "";
            if (flash != null) flash.color = new Color(1f, 1f, 1f, 0f);

            // land a little off the card centre so it feels like a real wheel
            float jitter = UnityEngine.Random.Range(-cardWidth * 0.3f, cardWidth * 0.3f);
            float endX = -(PrizeIndex * cardWidth) + jitter;
            float t = 0f;
            int lastTick = 0;
            while (t < spinTime)
            {
                t += Time.unscaledDeltaTime;
                float x = Mathf.Lerp(0f, endX, Ease(t / spinTime));
                strip.anchoredPosition = new Vector2(x, 0f);
                int tick = Mathf.FloorToInt(-x / cardWidth);
                if (tick != lastTick) { lastTick = tick; Sfx.Play2D(SoundId.ReelTick, 0.35f); }
                yield return null;
            }
            strip.anchoredPosition = new Vector2(endX, 0f);

            Sfx.Play2D(prize.rarity == Rarity.Legendary ? SoundId.JobComplete : SoundId.Pickup, 1f);
            if (resultText != null)
            {
                resultText.text = $"<size=60%>{CrateRewards.NameOf(prize.rarity)}</size>\n{prize.name}";
                resultText.color = CrateRewards.ColorOf(prize.rarity);
            }
            onDone?.Invoke();
            GameNotifications.Toast($"Sandıktan: {prize.name}");
            if (prize.rarity == Rarity.Legendary && BelowTheCity.Combat.SlowMotion.Active == false) BelowTheCity.Combat.SlowMotion.Trigger(0.5f, 0.6f);

            float f = 0f;
            while (f < 0.5f)
            {
                f += Time.unscaledDeltaTime;
                if (flash != null) { var c = CrateRewards.ColorOf(prize.rarity); c.a = (1f - f / 0.5f) * 0.45f; flash.color = c; }
                yield return null;
            }
            yield return new WaitForSecondsRealtime(1.4f);
            root.SetActive(false);
            Busy = false;
        }
    }
}
