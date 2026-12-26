using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// One old recording of the lost courier. The scanner (Q) shows a light beam over it (ScanTarget),
    /// E plays it: the text goes to the phone, a world flag remembers that it was found.
    /// </summary>
    public sealed class LostCourierLog : MonoBehaviour, IInteractable
    {
        [SerializeField, Range(1, LostCourierRules.TotalLogs)] private int logNumber = 1;
        [SerializeField, TextArea] private string message;
        [SerializeField] private ScanTarget scanTarget;
        [SerializeField] private Light glow;

        private WorldStateManager world;

        public string InteractionPrompt => "Eski kaydı dinle";
        public bool CanInteract(GameObject interactor) => world != null && !world.HasFlag(LostCourierRules.FlagOf(logNumber));

        private void Start()
        {
            world = WorldStateManager.Instance;
            if (world != null) world.Restored += Refresh;   // a checkpoint reload can bring the recording back
            Refresh();
        }

        private void OnDestroy()
        {
            if (world != null) world.Restored -= Refresh;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            world.SetFlag(LostCourierRules.FlagOf(logNumber));
            int found = LostCourierRules.FoundCount(world.Data);
            Sfx.Play(SoundId.Pickup, transform.position);
            GameNotifications.Message("Kayıp Kurye", message);
            GameNotifications.Toast(found < LostCourierRules.TotalLogs
                ? $"Kayıp Kurye: {found}/{LostCourierRules.TotalLogs} kayıt"
                : "Tüm kayıtlar tamam. District Zero'daki taşa dön.");
            Refresh();
        }

        /// <summary>A played recording goes dark and no longer answers the scanner.</summary>
        private void Refresh()
        {
            bool available = CanInteract(null);
            if (scanTarget != null) scanTarget.enabled = available;
            if (glow != null) glow.enabled = available;
        }
    }
}
