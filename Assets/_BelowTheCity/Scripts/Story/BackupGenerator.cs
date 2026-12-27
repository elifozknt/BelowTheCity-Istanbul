using BelowTheCity.Audio;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.SideJobs;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Story
{
    public enum GeneratorTask { Battery, Roof, Valve }

    /// <summary>
    /// PART 16: one of three old generators. Each has its own small task:
    ///   Battery - bring the battery from the end of the pier.
    ///   Roof    - follow Kerem's trace over the roofs, the lever is up there.
    ///   Valve   - after the lever, open the valve on the other side of the square before the time is over.
    /// A running generator lights its district (WorldConditionActivator, districtAware).
    /// </summary>
    public sealed class BackupGenerator : MonoBehaviour, IInteractable
    {
        public const string BatteryFlag = "generator.battery";

        [SerializeField] private CityDistrict district;
        [SerializeField] private GeneratorTask task;
        [SerializeField, Min(3f)] private float valveTime = 16f;
        [SerializeField] private AudioSource motor;
        [SerializeField] private Light lamp;
        [SerializeField] private GameObject beam;
        [SerializeField] private int reputation = 100;

        private float deadline = -1f;

        private static WorldStateManager World => WorldStateManager.Instance;
        private string Flag => CityDistricts.FlagOf(district);
        public GeneratorTask Task => task;
        public bool Running => World != null && World.HasFlag(Flag);
        public bool ValveOpen => deadline > 0f;

        public string InteractionPrompt =>
            task == GeneratorTask.Battery && !World.HasFlag(BatteryFlag) ? "Jeneratöre bak" : $"{CityDistricts.NameOf(district)} jeneratörünü çalıştır";

        public bool CanInteract(GameObject interactor) => CityBlackout.Active && !Running && !ValveOpen;

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor)) return;
            if (task == GeneratorTask.Battery && !World.HasFlag(BatteryFlag))
            {
                GameNotifications.Toast("Bataryası sökülmüş. İskelenin ucunda parlayan bataryayı getir.");
                Sfx.Play(SoundId.EmptyClick, transform.position);
                return;
            }
            Sfx.Play(SoundId.Lever, transform.position);
            if (task == GeneratorTask.Valve)
            {
                deadline = Time.time + valveTime;
                GameNotifications.Toast("Basınç yükseliyor! Meydanın öbür ucundaki vanaya koş!");
                return;
            }
            StartMotor();
        }

        /// <summary>Called by the valve (GeneratorPart).</summary>
        public void OpenValve()
        {
            if (!ValveOpen) return;
            deadline = -1f;
            StoryPanel.Status("");
            StartMotor();
        }

        private void StartMotor()
        {
            World.SetFlag(Flag);
            Sfx.Play(SoundId.NodeRepaired, transform.position);
            CameraShake.Shake(transform.position, 0.35f);
            Reputation.Value += reputation;
            int n = CityDistricts.Running(World.Data);
            GameNotifications.Toast(n < CityDistricts.Count
                ? $"{CityDistricts.NameOf(district)} aydınlandı  •  jeneratör {n}/{CityDistricts.Count}"
                : "Üç jeneratör de çalışıyor! Taksim'de bir şey uyanıyor...");
        }

        private void Update()
        {
            bool running = Running;
            if (motor != null && motor.isPlaying != running) { if (running) motor.Play(); else motor.Stop(); }
            if (lamp != null) lamp.color = running ? new Color(0.3f, 1f, 0.45f) : new Color(1f, 0.35f, 0.15f);
            bool call = CityBlackout.Active && !running;
            if (beam != null && beam.activeSelf != call) beam.SetActive(call);

            if (!ValveOpen) return;
            float left = deadline - Time.time;
            StoryPanel.Status($"VANAYI AÇ  •  {Mathf.Max(0f, left):0.0} sn");
            if (left > 0f) return;
            deadline = -1f;
            StoryPanel.Status("");
            GameNotifications.Toast("Basınç düştü. Jeneratörü yeniden kur.");
        }
    }
}
