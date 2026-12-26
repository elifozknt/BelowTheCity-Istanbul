using System.Collections;
using BelowTheCity.Abilities;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.SideJobs;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// Rules of the "Kayıp Kurye" (lost courier) side story. Pure data + logic, EditMode-tested.
    /// Progress lives in the world flags, so it is saved with the game and survives scene changes.
    /// </summary>
    public static class LostCourierRules
    {
        public const int TotalLogs = 6;
        public const string SealOpenedFlag = "lostcourier.seal.open";

        public static string FlagOf(int logNumber) => "lostcourier.log." + logNumber;

        public static int FoundCount(WorldStateData data)
        {
            if (data == null) return 0;
            int found = 0;
            for (int i = 1; i <= TotalLogs; i++)
                if (data.HasFlag(FlagOf(i))) found++;
            return found;
        }

        public static bool SealReady(WorldStateData data) => FoundCount(data) >= TotalLogs;
    }

    /// <summary>The stone in the arrival hall of District Zero. It opens (E) once all six recordings were found.</summary>
    public sealed class LostCourier : MonoBehaviour, IInteractable
    {
        [SerializeField, TextArea] private string finalMessage;
        [SerializeField, Min(0)] private int reputationReward = 300;
        [SerializeField] private Light glow;
        [SerializeField, Min(0f)] private float openIntensity = 6f;

        private static WorldStateManager World => WorldStateManager.Instance;
        private static bool Opened => World != null && World.HasFlag(LostCourierRules.SealOpenedFlag);

        public string InteractionPrompt => World != null && LostCourierRules.SealReady(World.Data)
            ? "Taşı uyandır"
            : $"Taşı incele ({(World != null ? LostCourierRules.FoundCount(World.Data) : 0)}/{LostCourierRules.TotalLogs} kayıt)";

        public bool CanInteract(GameObject interactor) => World != null && !Opened;

        private void Start()
        {
            if (glow != null) glow.intensity = Opened ? openIntensity : 1f;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            if (!LostCourierRules.SealReady(World.Data))
            {
                int missing = LostCourierRules.TotalLogs - LostCourierRules.FoundCount(World.Data);
                GameNotifications.Toast($"Taş sessiz. {missing} kayıt eksik. Tarayıcıyla (Q) ara.");
                return;
            }

            World.SetFlag(LostCourierRules.SealOpenedFlag);
            Reputation.Value += reputationReward;
            CrateRewards.Apply(new CrateReward("Kuryenin mirası", RewardKind.FullKit, 1, Rarity.Legendary));
            Sfx.Play(SoundId.MissionComplete, transform.position);
            GameNotifications.Message("Kayıp Kurye", finalMessage);
            GameNotifications.Toast($"Kuryenin mirası: tam donanım, +{reputationReward} itibar");
            StartCoroutine(Awaken());
        }

        private IEnumerator Awaken()
        {
            if (glow == null) yield break;
            float from = glow.intensity;
            for (float t = 0f; t < 1.5f; t += Time.deltaTime)
            {
                glow.intensity = Mathf.Lerp(from, openIntensity, t / 1.5f);
                yield return null;
            }
            glow.intensity = openIntensity;
        }
    }
}
