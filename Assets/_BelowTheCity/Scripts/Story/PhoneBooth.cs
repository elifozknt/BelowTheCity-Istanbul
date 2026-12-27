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

        /// <summary>PART 19: two short calls when the player comes near, then only the lamp and the beam of light call him.</summary>
        private const float RingFor = 3f, RestFor = 5f, BellDistance = 22f;
        private const int Calls = 2;
        private float ringingSince = -1f;

        private static WorldStateManager World => WorldStateManager.Instance;
        public static string FlagOf(int call) => "phone." + call;

        private bool Answered => World != null && World.HasFlag(FlagOf(callNumber));

        /// <summary>Pure rule, unit-tested.</summary>
        public static bool ShouldRing(WorldStateData data, WorldCondition condition, int generators, int call) =>
            data != null && !data.HasFlag(FlagOf(call)) && condition.Evaluate(data) && CityDistricts.Running(data) >= generators;

        /// <summary>Pure rule, unit-tested: does the bell sound this many seconds after the phone started to call?</summary>
        public static bool BellSounds(float seconds)
        {
            return seconds >= 0f && seconds < Calls * (RingFor + RestFor) && seconds % (RingFor + RestFor) < RingFor;
        }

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
            float away = PlayerLocator.Exists ? (PlayerLocator.Position - transform.position).sqrMagnitude : float.MaxValue;
            bool ring = Ringing && away < ringDistance * ringDistance;
            if (ring && ringingSince < 0f && away < BellDistance * BellDistance) ringingSince = Time.time;
            bool sound = ring && ringingSince >= 0f && BellSounds(Time.time - ringingSince);
            if (bell != null && bell.isPlaying != sound) { if (sound) bell.Play(); else bell.Stop(); }
            if (beam != null && beam.activeSelf != ring) beam.SetActive(ring);
            if (lamp != null) lamp.enabled = ring && Mathf.Repeat(Time.time, 0.8f) < 0.45f;
        }
    }
}
