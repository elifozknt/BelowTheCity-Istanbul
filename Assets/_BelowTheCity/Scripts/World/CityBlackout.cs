using System.Collections;
using BelowTheCity.CameraSystem;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.World
{
    /// <summary>
    /// PART 16: the power cut you can feel. When the package is delivered the sky goes from sunset to moonlight,
    /// a deep thump rolls over the city and the lamps go out in a wave (WorldConditionActivator). The day comes back with the power.
    /// </summary>
    public sealed class CityBlackout : MonoBehaviour
    {
        [SerializeField] private AudioSource thump;
        [SerializeField, Min(0.1f)] private float fadeTime = 4.5f;
        [Tooltip("Baked reflections of the lit city are turned down in the dark.")]
        [SerializeField, Range(0f, 1f)] private float darkReflections = 0.25f;

        /// <summary>True while the city has no electricity.</summary>
        public static bool Active { get; private set; }

        private ReflectionProbe[] probes;
        private float[] probeIntensity;
        private Coroutine fade;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Active = false;

        private void Awake()
        {
            probes = FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None);
            probeIntensity = new float[probes.Length];
            for (int i = 0; i < probes.Length; i++) probeIntensity[i] = probes[i].intensity;
        }

        private void Start()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.FlagChanged += OnFlag;
            w.SurfacePowerChanged += OnPower;
            w.Restored += Snap;
            Snap();
        }

        private void OnDestroy()
        {
            var w = WorldStateManager.Instance;
            if (w != null)
            {
                w.FlagChanged -= OnFlag;
                w.SurfacePowerChanged -= OnPower;
                w.Restored -= Snap;
            }
            Active = false;
            WorldLook.SetDarkness(0f, false);
        }

        private static bool Dark => WorldStateManager.Instance != null && WorldCondition.Blackout.Evaluate(WorldStateManager.Instance.Data);

        private void OnFlag(string id, bool value) => Change();
        private void OnPower(bool on) => Change();

        /// <summary>Scene start or loaded save: no show, just the right light.</summary>
        private void Snap()
        {
            if (fade != null) StopCoroutine(fade);
            Active = Dark;
            Set(Active ? 1f : 0f, true);
        }

        private void Change()
        {
            if (Active == Dark) return;
            Active = Dark;
            if (Active)
            {
                if (thump != null) thump.Play();
                CameraShake.Shake(PlayerLocator.Position, 0.6f);
                GameNotifications.Toast("ŞEHİR KARARDI  •  N: el feneri");
            }
            if (fade != null) StopCoroutine(fade);
            fade = StartCoroutine(Fade(Active ? 1f : 0f));
        }

        private IEnumerator Fade(float to)
        {
            float from = WorldLook.Darkness;
            for (float t = 0f; t < fadeTime; t += Time.deltaTime)
            {
                Set(Mathf.Lerp(from, to, t / fadeTime), false);
                yield return null;
            }
            Set(to, true);
            fade = null;
        }

        private void Set(float darkness, bool final)
        {
            WorldLook.SetDarkness(darkness, final);
            for (int i = 0; i < probes.Length; i++)
                if (probes[i] != null) probes[i].intensity = Mathf.Lerp(probeIntensity[i], probeIntensity[i] * darkReflections, darkness);
        }
    }
}
