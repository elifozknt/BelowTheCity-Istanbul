using System.Collections;
using BelowTheCity.Core;
using BelowTheCity.Interfaces;
using BelowTheCity.Missions;
using BelowTheCity.World;
using UnityEngine;

namespace BelowTheCity.Energy
{
    /// <summary>
    /// The heart of District Zero. Its barrier opens when all energy nodes are repaired;
    /// the console (E) wakes the city: rings spin up, light turns gold, the city light wave starts,
    /// and the CoreActivated flag lights the surface celebration in Istanbul.
    /// </summary>
    public sealed class EnergyCore : MonoBehaviour, IInteractable
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private GameObject barrier;
        [SerializeField] private Spinner[] rings = new Spinner[0];
        [SerializeField] private Renderer[] coreRenderers = new Renderer[0];
        [SerializeField] private Light coreLight;
        [SerializeField] private ParticleSystem activationBurst;
        [SerializeField] private CityLightWave cityLights;
        [SerializeField] private string consoleTargetId = "core_console";
        [ColorUsage(false, true)] [SerializeField] private Color dormantColor = new Color(0.2f, 1.2f, 1.6f);
        [ColorUsage(false, true)] [SerializeField] private Color awakeColor = new Color(6f, 4f, 1.2f);

        private MaterialPropertyBlock block;
        private bool activated;

        private WorldStateManager World => WorldStateManager.Instance;
        private bool AllNodesOnline => World != null && World.EnergyNodesRepaired >= World.EnergyNodesRequired;

        public string InteractionPrompt => AllNodesOnline ? "Çekirdeği uyandır" : "Çekirdek: enerji hatları kapalı";
        public bool CanInteract(GameObject interactor) => !activated;

        private void Awake() => block = new MaterialPropertyBlock();

        private void OnEnable()
        {
            if (World != null) World.EnergyChanged += OnEnergy;
        }

        private void OnDisable()
        {
            if (World != null) World.EnergyChanged -= OnEnergy;
        }

        private void Start()
        {
            activated = World != null && World.HasFlag(WorldFlags.CoreActivated);
            OnEnergy(0, 0);
            SetCore(activated ? awakeColor : dormantColor, activated ? 4f : 1f);
            if (activated && cityLights != null) cityLights.ShowAllInstant();
        }

        private void OnEnergy(int repaired, int required)
        {
            if (barrier != null) barrier.SetActive(!AllNodesOnline);
        }

        public void Interact(GameObject interactor)
        {
            if (activated) return;
            if (!AllNodesOnline)
            {
                GameNotifications.Toast($"Önce enerji hatlarını onar ({World?.EnergyNodesRepaired ?? 0}/{World?.EnergyNodesRequired ?? 3})");
                return;
            }
            activated = true;
            World.SetFlag(WorldFlags.CoreActivated);
            MissionEvents.Report(ObjectiveType.Interact, consoleTargetId);
            StartCoroutine(ActivationSequence());
        }

        private IEnumerator ActivationSequence()
        {
            if (activationBurst != null) activationBurst.Play();
            float t = 0f;
            const float duration = 4f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = t / duration;
                SetCore(Color.Lerp(dormantColor, awakeColor, k), Mathf.Lerp(1f, 4f, k));
                yield return null;
            }
            if (cityLights != null) cityLights.Play();
        }

        private void SetCore(Color emission, float ringSpeedMultiplier)
        {
            foreach (var r in coreRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(EmissionId, emission);
                r.SetPropertyBlock(block);
            }
            foreach (var ring in rings) if (ring != null) ring.SpeedMultiplier = ringSpeedMultiplier;
            if (coreLight != null)
            {
                coreLight.color = Color.Lerp(new Color(0.3f, 0.9f, 1f), new Color(1f, 0.75f, 0.35f), ringSpeedMultiplier / 4f);
                coreLight.intensity = 3f + ringSpeedMultiplier * 2f;
            }
        }
    }
}
