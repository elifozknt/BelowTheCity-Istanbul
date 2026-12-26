using System.Collections.Generic;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Abilities
{
    /// <summary>
    /// A ghostly moment of the past. Only visible (and usable with E) while the player's echo vision (H) is on.
    /// Watching it adds one clue to the case file.
    /// </summary>
    public sealed class EchoMemory : MonoBehaviour, IInteractable
    {
        private static readonly List<EchoMemory> All = new List<EchoMemory>();

        [SerializeField, Range(1, CaseFile.Echoes)] private int echoNumber = 1;
        [SerializeField, TextArea] private string memory;
        [SerializeField] private GameObject ghost;

        private static WorldStateManager World => WorldStateManager.Instance;
        private bool Watched => World != null && World.HasFlag(CaseFile.FlagOf(echoNumber));

        public string InteractionPrompt => "Yankıyı izle";
        public bool CanInteract(GameObject interactor) => World != null && ExplorerMoves.EchoVision && !Watched;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => All.Clear();

        private void OnEnable()
        {
            All.Add(this);
            ExplorerMoves.EchoVisionChanged += Show;
            Show(ExplorerMoves.EchoVision);
        }

        private void OnDisable()
        {
            All.Remove(this);
            ExplorerMoves.EchoVisionChanged -= Show;
        }

        private void Show(bool vision)
        {
            if (ghost != null) ghost.SetActive(vision && !Watched);
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            World.SetFlag(CaseFile.FlagOf(echoNumber));
            Sfx.Play(SoundId.NodeRepaired, transform.position, 0.6f);
            GameNotifications.Message($"Yankı {echoNumber}", memory);
            GameNotifications.Toast(CaseFile.Summary(World.Data));
            if (CaseFile.CanAccuse(World.Data))
                GameNotifications.Message("Bilinmeyen numara", "Tüm ipuçları sende. Galata Meydanı'ndaki üç kişiden biri yalan söylüyor. Doğru kişiyi suçla.");
            Show(ExplorerMoves.EchoVision);
        }

        /// <summary>Distance to the closest echo the player has not watched yet (this scene).</summary>
        public static bool Nearest(Vector3 from, out float distance)
        {
            distance = float.MaxValue;
            foreach (var e in All)
                if (!e.Watched) distance = Mathf.Min(distance, Vector3.Distance(from, e.transform.position));
            return distance < float.MaxValue;
        }
    }
}
