using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>Wall lever (E): sets a world flag (bridge, gate...) and flips its handle.</summary>
    public sealed class Lever : MonoBehaviour, IInteractable
    {
        [SerializeField] private string flag = WorldFlags.BridgeExtended;
        [SerializeField] private string prompt = "Kolu çek";
        [SerializeField] private string missionTargetId;
        [SerializeField] private Transform handle;
        [SerializeField] private Vector3 pulledEuler = new Vector3(-50f, 0f, 0f);
        [SerializeField] private AudioSource sfx;

        private Quaternion rest;

        public string InteractionPrompt => prompt;
        public bool CanInteract(GameObject interactor) =>
            WorldStateManager.Instance != null && !WorldStateManager.Instance.HasFlag(flag);

        private void Awake()
        {
            if (handle != null) rest = handle.localRotation;
        }

        private void Start()
        {
            if (!CanInteract(null) && handle != null) handle.localRotation = rest * Quaternion.Euler(pulledEuler);
        }

        public void Interact(GameObject interactor)
        {
            WorldStateManager.Instance?.SetFlag(flag);
            MissionEvents.Report(ObjectiveType.Interact, missionTargetId);
            if (handle != null) handle.localRotation = rest * Quaternion.Euler(pulledEuler);
            if (sfx != null && sfx.clip != null) sfx.Play(); else BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Lever, transform.position);
        }
    }
}
