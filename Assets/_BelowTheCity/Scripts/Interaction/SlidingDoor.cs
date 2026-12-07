using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// Door / hidden panel that slides open with E. Can be locked behind a world flag,
    /// can report a mission Interact and set a flag when opened.
    /// </summary>
    public sealed class SlidingDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform panel;
        [SerializeField] private Vector3 openOffset = new Vector3(0f, 0f, 2.2f);
        [SerializeField, Min(0.1f)] private float speed = 1.6f;
        [SerializeField] private string openPrompt = "Kapıyı aç";
        [SerializeField] private string lockedPrompt = "Kilitli";
        [Tooltip("World flag needed to open (empty = always unlocked).")]
        [SerializeField] private string requiredFlag;
        [SerializeField] private string missionTargetId;
        [SerializeField] private string setFlagWhenOpened;
        [SerializeField] private bool stayOpen = true;
        [SerializeField] private AudioSource sfx;

        private Vector3 closedLocal;
        private bool open;

        public bool IsOpen => open;
        private bool Unlocked => string.IsNullOrEmpty(requiredFlag) ||
                                 (WorldStateManager.Instance != null && WorldStateManager.Instance.HasFlag(requiredFlag));

        public string InteractionPrompt => Unlocked ? (open ? "Kapat" : openPrompt) : lockedPrompt;
        public bool CanInteract(GameObject interactor) => !(open && stayOpen);

        private void Awake()
        {
            if (panel == null) panel = transform;
            closedLocal = panel.localPosition;
        }

        public void Interact(GameObject interactor)
        {
            if (!Unlocked)
            {
                GameNotifications.Toast(lockedPrompt);
                return;
            }
            open = !open;
            if (sfx != null && sfx.clip != null) sfx.Play(); else BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.DoorSlide, transform.position);
            if (!open) return;

            MissionEvents.Report(ObjectiveType.Interact, missionTargetId);
            if (!string.IsNullOrEmpty(setFlagWhenOpened)) WorldStateManager.Instance?.SetFlag(setFlagWhenOpened);
        }

        private void Update()
        {
            Vector3 target = open ? closedLocal + openOffset : closedLocal;
            panel.localPosition = Vector3.MoveTowards(panel.localPosition, target, speed * Time.deltaTime);
        }
    }
}
