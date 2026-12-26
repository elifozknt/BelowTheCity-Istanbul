using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>One of the four stones in the cistern (E). Only reports the touch; SymbolPuzzle knows the order.</summary>
    public sealed class SymbolStone : MonoBehaviour, IInteractable
    {
        [SerializeField] private CisternSymbol symbol;
        [SerializeField] private SymbolPuzzle puzzle;
        [SerializeField] private Light glow;

        public CisternSymbol Symbol => symbol;
        public string InteractionPrompt => $"Taşa dokun: {SymbolRiddle.NameOf(symbol)}";
        public bool CanInteract(GameObject interactor) => puzzle != null && !puzzle.Solved;

        public void Interact(GameObject interactor)
        {
            if (CanInteract(interactor)) puzzle.Touch(this);
        }

        public void SetLit(bool lit)
        {
            if (glow != null) glow.intensity = lit ? 4f : 0.6f;
        }
    }
}
