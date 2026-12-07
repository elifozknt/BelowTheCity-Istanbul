using BelowTheCity.Interaction;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Energy
{
    /// <summary>
    /// Socket of an EnergyCell node. Accepts a cell three ways: the player presses E while holding it,
    /// drops it on the socket, or throws it in (trigger). The cell snaps in and the node is repaired.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class EnergySocket : MonoBehaviour, IInteractable
    {
        [SerializeField] private EnergyNode node;
        [SerializeField] private Transform snapPoint;

        public string InteractionPrompt => "Enerji hücresini yerleştir";

        public bool CanInteract(GameObject interactor)
        {
            if (node == null || node.IsRepaired) return false;
            var hands = interactor.GetComponent<PlayerInteractor>();
            return hands != null && hands.Held != null && hands.Held.GetComponent<EnergyCell>() != null;
        }

        public void Interact(GameObject interactor)
        {
            var hands = interactor.GetComponent<PlayerInteractor>();
            if (hands == null || hands.Held == null) return;
            var cell = hands.Held.GetComponent<EnergyCell>();
            if (cell == null) return;
            hands.ReleaseHeld();
            Insert(cell);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (node == null || node.IsRepaired) return;
            var cell = other.GetComponentInParent<EnergyCell>();
            if (cell != null && !cell.IsLocked) Insert(cell);
        }

        private void Insert(EnergyCell cell)
        {
            cell.LockInto(snapPoint != null ? snapPoint : transform);
            BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.CellInsert, transform.position);
            node.Repair();
        }
    }
}
