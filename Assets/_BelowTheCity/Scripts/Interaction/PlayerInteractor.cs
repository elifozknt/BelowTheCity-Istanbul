using System;
using BelowTheCity.Core;
using BelowTheCity.Input;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Interaction
{
    /// <summary>
    /// Finds what the player can use (E): first a raycast from the camera centre (aim at it),
    /// then the best object in a small sphere around the player (touchpad friendly - no aiming needed).
    /// Also holds / throws Throwable objects (Left click / RT).
    /// </summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField, Min(0.5f)] private float interactRange = 2.6f;
        [SerializeField] private LayerMask interactMask = ~0;
        [SerializeField] private Transform holdPoint;
        [SerializeField, Min(0f)] private float throwSpeed = 13f;
        [SerializeField, Min(0f)] private float throwUpward = 3f;

        private readonly Collider[] overlap = new Collider[24];
        private Camera cachedCamera;
        private IInteractable focused;
        private Component focusedComponent;

        public IInteractable Focused => focused;
        public Throwable Held { get; private set; }

        /// <summary>(interactable or null, its transform)</summary>
        public event Action<IInteractable, Transform> FocusChanged;

        private void OnEnable()
        {
            if (input == null) return;
            input.InteractPressed += OnInteract;
            input.ThrowPressed += OnThrow;
        }

        private void OnDisable()
        {
            if (input == null) return;
            input.InteractPressed -= OnInteract;
            input.ThrowPressed -= OnThrow;
        }

        private void Update()
        {
            if (PlayerLocator.IsDriving) { SetFocus(null, null); return; }
            var candidate = FindCandidate(out var component);
            SetFocus(candidate, component);
        }

        private IInteractable FindCandidate(out Component component)
        {
            component = null;
            if (cachedCamera == null) cachedCamera = Camera.main;
            Vector3 origin = transform.position + Vector3.up * 1.2f;

            // 1) Aimed at (camera centre)
            if (cachedCamera != null)
            {
                var camT = cachedCamera.transform;
                float maxDistance = Vector3.Distance(camT.position, origin) + interactRange;
                if (Physics.Raycast(camT.position, camT.forward, out var hit, maxDistance, interactMask, QueryTriggerInteraction.Collide))
                {
                    var i = hit.collider.GetComponentInParent<IInteractable>();
                    if (IsUsable(i) && Vector3.Distance(hit.point, origin) <= interactRange + 0.4f)
                    {
                        component = (Component)i;
                        return i;
                    }
                }
            }

            // 2) Nearby, preferring what the character faces
            int count = Physics.OverlapSphereNonAlloc(origin, interactRange, overlap, interactMask, QueryTriggerInteraction.Collide);
            IInteractable best = null;
            float bestScore = float.MinValue;
            for (int k = 0; k < count; k++)
            {
                var i = overlap[k].GetComponentInParent<IInteractable>();
                if (!IsUsable(i)) continue;
                var c = (Component)i;
                Vector3 to = c.transform.position - transform.position;
                to.y = 0f;
                float score = Vector3.Dot(transform.forward, to.normalized) - to.magnitude * 0.2f;
                if (score > bestScore) { bestScore = score; best = i; component = c; }
            }
            return best;
        }

        private bool IsUsable(IInteractable i) =>
            i != null && !ReferenceEquals(i, Held) && (i as Component) != null && i.CanInteract(gameObject);

        private void SetFocus(IInteractable next, Component component)
        {
            if (ReferenceEquals(next, focused)) return;
            focused = next;
            focusedComponent = component;
            FocusChanged?.Invoke(focused, focusedComponent != null ? focusedComponent.transform : null);
        }

        private void OnInteract()
        {
            // Something usable in focus wins (e.g. an energy socket while holding a cell); otherwise E drops.
            if (focused != null && (focused as Component) != null && focused.CanInteract(gameObject))
            {
                focused.Interact(gameObject);
                return;
            }
            if (Held != null) Drop();
        }

        /// <summary>Hands the held item over to someone else (socket) without dropping it.</summary>
        public Throwable ReleaseHeld()
        {
            var t = Held;
            Held = null;
            return t;
        }

        private void OnThrow()
        {
            if (Held == null || PlayerLocator.IsDriving) return;
            if (cachedCamera == null) cachedCamera = Camera.main;
            Vector3 dir = cachedCamera != null ? cachedCamera.transform.forward : transform.forward;
            var t = Held;
            Held = null;
            t.Release(dir * throwSpeed + Vector3.up * throwUpward, thrown: true);
            BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Throw, transform.position);
        }

        private void Drop()
        {
            var t = Held;
            Held = null;
            t.Release(transform.forward * 1.5f, thrown: false);
        }

        /// <summary>Called by Throwable.Interact.</summary>
        public bool TryHold(Throwable item)
        {
            if (Held != null || item == null || holdPoint == null) return false;
            Held = item;
            item.AttachTo(holdPoint);
            BelowTheCity.Audio.Sfx.Play(BelowTheCity.Audio.SoundId.Pickup, holdPoint.position);
            return true;
        }
    }
}
