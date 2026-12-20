using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using TMPro;
using UnityEngine;

namespace BelowTheCity.SideJobs
{
    /// <summary>PART 8: where a side job starts (E to accept). Far away it is only a map icon;
    /// the ring and the label appear when the player is close, so the story objective stays the only light in the city.</summary>
    public sealed class SideJobStarter : MonoBehaviour, IInteractable
    {
        [SerializeField] private SideJob job;
        [SerializeField] private GameObject visual;
        [Tooltip("Ring, light and label: shown only near the player.")]
        [SerializeField] private GameObject nearVisual;
        [SerializeField] private TMP_Text label;
        [SerializeField, Min(1f)] private float nearDistance = 22f;

        public SideJob Job => job;
        public string InteractionPrompt => job != null ? $"İŞ: {job.title}" : "İş";

        public bool CanInteract(GameObject interactor) =>
            job != null && SideJobManager.Instance != null && SideJobManager.Instance.Active == null;

        public void Interact(GameObject interactor)
        {
            var m = SideJobManager.Instance;
            if (m != null) m.StartJob(job);
        }

        public void SetVisible(bool on)
        {
            if (visual != null) visual.SetActive(on);
            foreach (var c in GetComponents<Collider>()) c.enabled = on;
        }

        private void LateUpdate()
        {
            bool near = PlayerLocator.Exists && (PlayerLocator.Position - transform.position).sqrMagnitude < nearDistance * nearDistance;
            if (nearVisual != null && nearVisual.activeSelf != near) nearVisual.SetActive(near);
            if (!near || label == null || Camera.main == null) return;
            label.transform.rotation = Quaternion.LookRotation(label.transform.position - Camera.main.transform.position);
        }
    }
}
