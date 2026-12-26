using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: the battery on the pier or the valve across the square (see BackupGenerator).</summary>
    public sealed class GeneratorPart : MonoBehaviour, IInteractable
    {
        [Tooltip("Empty: this part is the battery. Set: this part is that generator's valve.")]
        [SerializeField] private BackupGenerator valveOf;
        [SerializeField] private GameObject visual;

        private static WorldStateManager World => WorldStateManager.Instance;
        private bool IsBattery => valveOf == null;
        private bool Taken => World != null && World.HasFlag(BackupGenerator.BatteryFlag);

        public string InteractionPrompt => IsBattery ? "Bataryayı al" : "Vanayı aç";
        public bool CanInteract(GameObject interactor) => IsBattery ? CityBlackout.Active && !Taken : valveOf.ValveOpen;

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            if (IsBattery)
            {
                World.SetFlag(BackupGenerator.BatteryFlag);
                Sfx.Play(SoundId.Pickup, transform.position);
                GameNotifications.Toast("Batarya sende. Karaköy jeneratörüne götür.");
                return;
            }
            Sfx.Play(SoundId.Lever, transform.position);
            valveOf.OpenValve();
        }

        private void Update()
        {
            bool show = IsBattery ? CityBlackout.Active && !Taken : valveOf.ValveOpen;
            if (visual != null && visual.activeSelf != show) visual.SetActive(show);
        }
    }
}
