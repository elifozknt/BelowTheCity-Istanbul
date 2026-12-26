using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>
    /// PART 16: an old phone box that rings by itself. The lamp blinks and the bell calls the player; E lifts the receiver
    /// and Kerem talks. Which call rings depends on the story flags, so nobody hears them in the wrong order.
    /// </summary>
    public sealed class PhoneBooth : MonoBehaviour, IInteractable
    {
        [SerializeField, Min(1)] private int callNumber = 1;
        [SerializeField] private WorldCondition condition;
        [SerializeField, Range(0, CityDistricts.Count)] private int generatorsNeeded;
        [SerializeField, TextArea] private string[] lines = new string[0];
        [SerializeField] private AudioSource bell, voice;
        [SerializeField] private Light lamp;
        [SerializeField] private GameObject beam;
        [SerializeField, Min(5f)] private float ringDistance = 60f;

        private static WorldStateManager World => WorldStateManager.Instance;
        public static string FlagOf(int call) => "phone." + call;

        private bool Answered => World != null && World.HasFlag(FlagOf(callNumber));

        /// <summary>Pure rule, unit-tested.</summary>
        public static bool ShouldRing(WorldStateData data, WorldCondition condition, int generators, int call) =>
            data != null && !data.HasFlag(FlagOf(call)) && condition.Evaluate(data) && CityDistricts.Running(data) >= generators;

        private bool Ringing => World != null && ShouldRing(World.Data, condition, generatorsNeeded, callNumber);

        public string InteractionPrompt => Answered ? "Tekrar dinle" : "Telefonu aç";
        public bool CanInteract(GameObject interactor) => (Ringing || Answered) && (StoryPanel.Instance == null || !StoryPanel.Instance.Talking);

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            World.SetFlag(FlagOf(callNumber));
            if (bell != null) bell.Stop();
            if (voice != null) voice.Play();
            StoryPanel.Say("KEREM  •  telefonda", lines);
        }

        private void Update()
        {
            bool ring = Ringing && PlayerLocator.Exists && (PlayerLocator.Position - transform.position).sqrMagnitude < ringDistance * ringDistance;
            if (bell != null && bell.isPlaying != ring) { if (ring) bell.Play(); else bell.Stop(); }
            if (beam != null && beam.activeSelf != ring) beam.SetActive(ring);
            if (lamp != null) lamp.enabled = ring && Mathf.Repeat(Time.time, 0.8f) < 0.45f;
        }
    }
}
