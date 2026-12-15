using BelowTheCity.Interfaces;
using TMPro;
using UnityEngine;

namespace BelowTheCity.SideJobs
{
    /// <summary>PART 8: the glowing column where a side job starts (E to accept).</summary>
    public sealed class SideJobStarter : MonoBehaviour, IInteractable
    {
        [SerializeField] private SideJob job;
        [SerializeField] private GameObject visual;
        [SerializeField] private TMP_Text label;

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
            if (label == null || Camera.main == null) return;
            label.transform.rotation = Quaternion.LookRotation(label.transform.position - Camera.main.transform.position);
        }
    }
}
