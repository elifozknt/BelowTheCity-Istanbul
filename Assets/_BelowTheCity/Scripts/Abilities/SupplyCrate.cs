using System.Collections;
using BelowTheCity.Audio;
using BelowTheCity.Interfaces;
using UnityEngine;

namespace BelowTheCity.Abilities
{
    /// <summary>
    /// PART 10: "Erzak Sandığı". E opens it: the lid flies up, light bursts out and the reward reel spins on the HUD.
    /// Refills after <see cref="refillMinutes"/>.
    /// </summary>
    public sealed class SupplyCrate : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform lid;
        [SerializeField] private Light glow;
        [SerializeField] private ParticleSystem burst;
        [SerializeField] private GameObject beacon;
        [SerializeField, Min(0.5f)] private float refillMinutes = 5f;
        [Tooltip("Golden crate: never common.")]
        [SerializeField] private bool golden;

        private bool open;
        private float refillAt = -1f;
        private Quaternion lidClosed;

        private static int opened;   // the first legendary of a session is the rifle

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => opened = 0;

        public string InteractionPrompt => golden ? "ALTIN SANDIĞI AÇ" : "Erzak sandığını aç";
        public bool CanInteract(GameObject interactor) => !open && (CrateRewardUI.Instance == null || !CrateRewardUI.Instance.Busy);

        private void Awake() { if (lid != null) lidClosed = lid.localRotation; }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            open = true;
            refillAt = Time.time + refillMinutes * 60f;
            opened++;
            var w = interactor != null ? interactor.GetComponentInParent<BelowTheCity.Combat.PlayerWeapon>() : null;
            bool hasRifle = w != null && w.HasSecondary;
            float rarity = Random.value;
            if (golden) rarity = 0.6f + rarity * 0.4f;                 // rare or legendary
            if (opened == 2 && !hasRifle) rarity = 0.95f;               // the 2nd crate of a session hands over the rifle
            var reward = CrateRewards.Roll(rarity, Random.value, true, hasRifle);
            StartCoroutine(OpenRoutine(reward));
        }

        private IEnumerator OpenRoutine(CrateReward reward)
        {
            Sfx.Play(SoundId.CrateOpen, transform.position, 1f);
            if (beacon != null) beacon.SetActive(false);
            if (burst != null) burst.Play();
            float t = 0f;
            Quaternion openRot = lidClosed * Quaternion.Euler(-115f, 0f, 0f);
            while (t < 0.35f)
            {
                t += Time.deltaTime;
                if (lid != null) lid.localRotation = Quaternion.Slerp(lidClosed, openRot, Mathf.SmoothStep(0f, 1f, t / 0.35f));
                if (glow != null) glow.intensity = Mathf.Lerp(0f, 6f, t / 0.35f);
                yield return null;
            }
            if (CrateRewardUI.Instance != null) CrateRewardUI.Instance.Spin(reward, () => CrateRewards.Apply(reward));
            else CrateRewards.Apply(reward);
            t = 0f;
            while (t < 1.2f) { t += Time.deltaTime; if (glow != null) glow.intensity = Mathf.Lerp(6f, 0.6f, t / 1.2f); yield return null; }
        }

        private void Update()
        {
            if (!open || refillAt < 0f || Time.time < refillAt) return;
            open = false;
            refillAt = -1f;
            if (lid != null) lid.localRotation = lidClosed;
            if (glow != null) glow.intensity = 1.2f;
            if (beacon != null) beacon.SetActive(true);
        }
    }
}
