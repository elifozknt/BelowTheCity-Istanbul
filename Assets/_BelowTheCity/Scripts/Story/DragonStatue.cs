using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Story
{
    /// <summary>PART 16: touching the sleeping stone dragon tells what is still missing.</summary>
    public sealed class DragonStatue : MonoBehaviour, IInteractable
    {
        [SerializeField] private DragonMount dragon;

        public string InteractionPrompt => "Taş ejderhaya dokun";
        public bool CanInteract(GameObject interactor) => !dragon.IsAwake;

        public void Interact(GameObject interactor)
        {
            var w = WorldStateManager.Instance;
            Sfx.Play(SoundId.ScanPulse, transform.position);
            GameNotifications.Toast(CityBlackout.Active
                ? $"Taşın altında bir kalp atıyor. Uyanması için ışık lazım: jeneratör {CityDistricts.Running(w != null ? w.Data : null)}/{CityDistricts.Count}"
                : "Eski bir heykel. Kulağını dayayınca çok derinden bir kalp atışı duyuyorsun...");
        }
    }
}
