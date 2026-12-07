using BelowTheCity.AI;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// Physics object the player can pick up (E) and throw (Left click / RT).
    /// The impact makes a noise: Sentinels go to investigate it -> distraction tactic.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Throwable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayName = "Teneke kutu";
        [SerializeField, Min(0f)] private float impactNoiseRadius = 14f;
        [SerializeField, Min(0f)] private float minImpactSpeed = 2.5f;
        [SerializeField] private AudioClip impactClip;

        private Rigidbody body;
        private Collider[] colliders;
        private bool held;
        private bool armed; // makes noise on the next hard impact

        public string InteractionPrompt => $"{displayName} al";
        public bool CanInteract(GameObject interactor) => !held;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            colliders = GetComponentsInChildren<Collider>();
        }

        public void Interact(GameObject interactor)
        {
            var hands = interactor.GetComponent<PlayerInteractor>();
            if (hands != null) hands.TryHold(this);
        }

        internal void AttachTo(Transform hold)
        {
            held = true;
            armed = false;
            body.isKinematic = true;
            foreach (var c in colliders) c.enabled = false;
            transform.SetParent(hold, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        internal void Release(Vector3 velocity, bool thrown)
        {
            transform.SetParent(null, true);
            foreach (var c in colliders) c.enabled = true;
            body.isKinematic = false;
            body.linearVelocity = velocity;
            body.angularVelocity = Random.insideUnitSphere * (thrown ? 8f : 1f);
            held = false;
            armed = thrown;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!armed || collision.relativeVelocity.magnitude < minImpactSpeed) return;
            armed = false;
            NoiseSystem.Emit(transform.position, impactNoiseRadius, NoiseType.Distraction, gameObject);
            if (impactClip != null) AudioSource.PlayClipAtPoint(impactClip, transform.position, 0.8f); // else: GameAudioDirector plays Impact for the noise
        }
    }
}
