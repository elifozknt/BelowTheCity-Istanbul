using System;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Player;
using UnityEngine;

namespace BelowTheCity.Combat
{
    public enum PickupKind { Ammo, Health, Package }

    /// <summary>
    /// PART 8: spinning pickup: ammo box, first-aid kit or a side-job package (counts for "collect" steps).
    /// Ammo/health respawn after a while; packages stay collected until their job restarts.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class Pickup : MonoBehaviour
    {
        [SerializeField] private PickupKind kind = PickupKind.Ammo;
        [SerializeField, Min(0)] private int amount = 24;
        [Tooltip("Packages: the side-job group they count for.")]
        [SerializeField] private string groupId = "";
        [SerializeField, Min(0f)] private float respawnSeconds = 45f;
        [SerializeField] private Transform visual;
        [SerializeField] private float spinSpeed = 90f;

        private float hiddenUntil = -1f;
        private Collider col;
        private Vector3 basePos;

        public static event Action<Pickup> Collected;
        public PickupKind Kind => kind;
        public string GroupId => groupId;
        public bool Available => hiddenUntil < 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Collected = null;

        private void Awake() => EnsureInit();

        private void EnsureInit()
        {
            if (col != null) return;
            col = GetComponent<Collider>();
            col.isTrigger = true;
            if (visual != null) basePos = visual.localPosition;
        }

        private void Update()
        {
            if (hiddenUntil > 0f && kind != PickupKind.Package && Time.time >= hiddenUntil) Show(true);
            if (visual != null && Available)
            {
                visual.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
                visual.localPosition = basePos + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * 0.12f);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!Available || !PlayerLocator.IsPlayerCollider(other, out _)) return;
            var player = PlayerLocator.Player;
            switch (kind)
            {
                case PickupKind.Ammo:
                    var w = player.GetComponent<PlayerWeapon>();
                    if (w == null || w.AddAmmo(amount) <= 0) return;
                    GameNotifications.Toast($"+{amount} mermi");
                    break;
                case PickupKind.Health:
                    var h = player.GetComponent<PlayerHealth>();
                    if (h == null || h.Current >= h.Max) return;
                    h.Heal(amount);
                    GameNotifications.Toast($"+{amount} sağlık");
                    break;
                case PickupKind.Package:
                    break;
            }
            Sfx.Play(SoundId.Pickup, transform.position, 0.8f);
            Show(false);
            Collected?.Invoke(this);
        }

        private void Show(bool on)
        {
            EnsureInit();
            hiddenUntil = on ? -1f : Time.time + respawnSeconds;
            col.enabled = on;
            if (visual != null) visual.gameObject.SetActive(on);
        }

        /// <summary>Side-job restart.</summary>
        public void ResetPickup() => Show(true);
    }
}
