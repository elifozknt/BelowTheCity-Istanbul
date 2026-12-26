using BelowTheCity.Abilities;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// A street seller or fisherman (E). The first talk gives one line of the old rhyme (clue for the four stones
    /// in the cistern); after that a small treat that heals, once in a while. No AI: the person stands at the stall.
    /// </summary>
    public sealed class StreetVendor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string vendorName = "Simitçi";
        [Tooltip("1-4: which line of the rhyme this person knows. 0: just a tip.")]
        [SerializeField, Range(0, SymbolRiddle.Length)] private int clueNumber;
        [SerializeField, TextArea] private string firstLine;
        [SerializeField, TextArea] private string laterLine;
        [SerializeField] private string treat = "Simit";
        [SerializeField, Min(0f)] private int heal = 20;
        [SerializeField, Min(1f)] private float cooldown = 45f;

        private bool talked;
        private float nextTreat;

        private static WorldStateManager World => WorldStateManager.Instance;
        private bool KnowsClue => clueNumber > 0;
        private bool ClueGiven => KnowsClue && World != null && World.HasFlag(SymbolRiddle.ClueFlag(clueNumber));
        private bool FirstTime => KnowsClue ? !ClueGiven : !talked;

        public string InteractionPrompt => FirstTime ? $"{vendorName} ile konuş" : $"{treat} al (+{heal} can)";
        public bool CanInteract(GameObject interactor) => World != null && (FirstTime || Time.time >= nextTreat);

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            if (FirstTime)
            {
                talked = true;
                GameNotifications.Message(vendorName, firstLine);
                if (KnowsClue)
                {
                    World.SetFlag(SymbolRiddle.ClueFlag(clueNumber));
                    GameNotifications.Toast(SymbolRiddle.Describe(World.Data));
                }
                Sfx.Play(SoundId.Notify, transform.position);
                return;
            }
            nextTreat = Time.time + cooldown;
            CrateRewards.Apply(new CrateReward(treat, RewardKind.Heal, heal, Rarity.Common));
            if (!string.IsNullOrEmpty(laterLine)) GameNotifications.Message(vendorName, laterLine);
            GameNotifications.Toast($"{treat}: +{heal} can");
            Sfx.Play(SoundId.Pickup, transform.position);
        }
    }
}
