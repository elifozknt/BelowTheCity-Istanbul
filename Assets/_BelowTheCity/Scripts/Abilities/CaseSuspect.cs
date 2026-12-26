using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.SideJobs;
using UnityEngine;

namespace BelowTheCity.Abilities
{
    /// <summary>One of the three suspects. Before the case file is complete they tell their alibi, afterwards the player can accuse them.</summary>
    public sealed class CaseSuspect : MonoBehaviour, IInteractable
    {
        [SerializeField] private string suspectName = "Şüpheli";
        [SerializeField, TextArea] private string alibi;
        [SerializeField, TextArea] private string answer;
        [SerializeField] private bool guilty;
        [SerializeField, Min(0)] private int reputationReward = 400;

        private float nextTalk;

        private static WorldStateManager World => WorldStateManager.Instance;

        public string InteractionPrompt => World != null && CaseFile.CanAccuse(World.Data) ? $"Suçla: {suspectName}" : $"{suspectName} ile konuş";
        public bool CanInteract(GameObject interactor) => World != null && Time.time >= nextTalk;

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            nextTalk = Time.time + 4f;
            if (!CaseFile.CanAccuse(World.Data))
            {
                GameNotifications.Message(suspectName, CaseFile.Solved && guilty ? answer : alibi);
                if (!CaseFile.Solved) GameNotifications.Toast(CaseFile.Summary(World.Data));
                return;
            }

            GameNotifications.Message(suspectName, answer);
            if (!guilty)
            {
                Sfx.Play2D(SoundId.JobFail);
                GameNotifications.Toast("Yanlış kişi. " + CaseFile.Summary(World.Data));
                return;
            }
            World.SetFlag(CaseFile.SolvedFlag);
            Reputation.Value += reputationReward;
            CrateRewards.Apply(new CrateReward("Kerem'in anahtarı", RewardKind.FullKit, 1, Rarity.Legendary));
            Sfx.Play2D(SoundId.MissionComplete);
            GameNotifications.Toast($"Dosya kapandı: +{reputationReward} itibar, kancan artık daha uzağa erişiyor");
        }
    }
}
