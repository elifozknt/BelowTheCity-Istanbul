using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace BelowTheCity.World
{
    /// <summary>
    /// Five looks for the surface (Settings → GÖRÜNÜM): sunset (the scene as built), day, night, neon, foggy morning.
    /// Changes the sun, ambient light, fog, skybox and a little post-processing; the choice is saved (PlayerPrefs)
    /// and applied to every scene that has a sun. Underground scenes (Metro, District Zero) keep their own light.
    /// The guns' light strips take the look's accent colour (GunAccent listens to <see cref="Changed"/>).
    /// </summary>
    public static class WorldLook
    {
        public const string PrefKey = "btc.look";

        public struct Preset
        {
            public string name;
            public Color sunColor;
            public float sunIntensity;
            public Vector3 sunEuler;
            public Color sky, equator, ground;
            public Color fogColor;
            public float fogDensity;
            public float skyExposure;
            public Color skyTint;
            public float bloom, saturation;
            public Color filter;
            public Color accent;   // gun light strips
        }

        /// <summary>Index 0 = the scene's own sunset values (only the accent and post are used).</summary>
        public static readonly Preset[] Presets =
        {
            new Preset { name = "Gün batımı", accent = new Color(1f, 0.55f, 0.15f), bloom = 0f, saturation = 0f, filter = Color.white },
            new Preset
            {
                name = "Gündüz", sunColor = new Color(1f, 0.96f, 0.9f), sunIntensity = 1.9f, sunEuler = new Vector3(52f, 140f, 0f),
                sky = new Color(0.62f, 0.72f, 0.9f), equator = new Color(0.62f, 0.63f, 0.62f), ground = new Color(0.3f, 0.3f, 0.29f),
                fogColor = new Color(0.72f, 0.8f, 0.9f), fogDensity = 0.0018f, skyExposure = 1.5f, skyTint = new Color(0.45f, 0.55f, 0.7f),
                bloom = 0f, saturation = 5f, filter = Color.white, accent = new Color(1f, 0.8f, 0.25f)
            },
            new Preset
            {
                name = "Gece", sunColor = new Color(0.55f, 0.65f, 1f), sunIntensity = 0.22f, sunEuler = new Vector3(38f, 210f, 0f),
                sky = new Color(0.07f, 0.09f, 0.18f), equator = new Color(0.06f, 0.06f, 0.09f), ground = new Color(0.02f, 0.02f, 0.03f),
                fogColor = new Color(0.03f, 0.045f, 0.09f), fogDensity = 0.005f, skyExposure = 0.12f, skyTint = new Color(0.2f, 0.25f, 0.5f),
                bloom = 0.6f, saturation = -5f, filter = new Color(0.85f, 0.9f, 1f), accent = new Color(0.25f, 0.6f, 1f)
            },
            new Preset
            {
                name = "Neon", sunColor = new Color(0.7f, 0.35f, 1f), sunIntensity = 0.35f, sunEuler = new Vector3(35f, 230f, 0f),
                sky = new Color(0.28f, 0.06f, 0.38f), equator = new Color(0.05f, 0.22f, 0.32f), ground = new Color(0.05f, 0.01f, 0.08f),
                fogColor = new Color(0.16f, 0.04f, 0.22f), fogDensity = 0.006f, skyExposure = 0.25f, skyTint = new Color(0.8f, 0.2f, 0.9f),
                bloom = 2.2f, saturation = 35f, filter = new Color(1f, 0.85f, 1f), accent = new Color(1f, 0.2f, 0.75f)
            },
            new Preset
            {
                name = "Sisli sabah", sunColor = new Color(1f, 0.92f, 0.82f), sunIntensity = 0.9f, sunEuler = new Vector3(12f, 60f, 0f),
                sky = new Color(0.56f, 0.58f, 0.62f), equator = new Color(0.55f, 0.56f, 0.58f), ground = new Color(0.3f, 0.3f, 0.31f),
                fogColor = new Color(0.7f, 0.72f, 0.75f), fogDensity = 0.012f, skyExposure = 0.9f, skyTint = new Color(0.55f, 0.55f, 0.58f),
                bloom = 0f, saturation = -20f, filter = Color.white, accent = new Color(0.35f, 1f, 0.8f)
            },
        };

        public static int Count => Presets.Length;
        public static int Current => Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 0), 0, Presets.Length - 1);
        public static string CurrentName => Presets[Current].name;
        public static Color Accent => Presets[Current].accent;

        /// <summary>(index) after a new look is applied.</summary>
        public static event Action<int> Changed;

        // the scene's own values, captured once per loaded scene, so "Gün batımı" can put them back
        private static int capturedScene = -1;
        private static Color sunColor0, sky0, eq0, ground0, fog0;
        private static float sunIntensity0, fogDensity0;
        private static Quaternion sunRot0;
        private static Material skybox0, skyboxInstance;
        private static GameObject postGo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Init()
        {
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            Apply(Current);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Changed = null;
            capturedScene = -1;
            skyboxInstance = null;
            postGo = null;
        }

        private static void OnActiveSceneChanged(Scene previous, Scene next)
        {
            Apply(Current);
        }

        /// <summary>Saves and applies a look (called by the Settings slider).</summary>
        public static void Select(int index)
        {
            index = Mathf.Clamp(index, 0, Presets.Length - 1);
            PlayerPrefs.SetInt(PrefKey, index);
            Apply(index);
        }

        public static void Apply(int index)
        {
            var p = Presets[Mathf.Clamp(index, 0, Presets.Length - 1)];
            var sun = RenderSettings.sun;
            if (sun != null && sun.type == LightType.Directional)
            {
                Capture(sun);
                bool original = index == 0;
                sun.color = original ? sunColor0 : p.sunColor;
                sun.intensity = original ? sunIntensity0 : p.sunIntensity;
                sun.transform.rotation = original ? sunRot0 : Quaternion.Euler(p.sunEuler);
                RenderSettings.ambientSkyColor = original ? sky0 : p.sky;
                RenderSettings.ambientEquatorColor = original ? eq0 : p.equator;
                RenderSettings.ambientGroundColor = original ? ground0 : p.ground;
                RenderSettings.fogColor = original ? fog0 : p.fogColor;
                RenderSettings.fogDensity = original ? fogDensity0 : p.fogDensity;
                if (skybox0 != null)
                {
                    if (original) RenderSettings.skybox = skybox0;
                    else
                    {
                        if (skyboxInstance == null) skyboxInstance = new Material(skybox0) { name = skybox0.name + " (look)" };
                        if (skyboxInstance.HasProperty("_Exposure")) skyboxInstance.SetFloat("_Exposure", p.skyExposure);
                        if (skyboxInstance.HasProperty("_SkyTint")) skyboxInstance.SetColor("_SkyTint", p.skyTint);
                        RenderSettings.skybox = skyboxInstance;
                    }
                }
                DynamicGI.UpdateEnvironment();
                SetPost(p);
            }
            Changed?.Invoke(index);
        }

        private static void Capture(Light sun)
        {
            int handle = SceneManager.GetActiveScene().handle;
            if (capturedScene == handle) return;
            capturedScene = handle;
            sunColor0 = sun.color;
            sunIntensity0 = sun.intensity;
            sunRot0 = sun.transform.rotation;
            sky0 = RenderSettings.ambientSkyColor;
            eq0 = RenderSettings.ambientEquatorColor;
            ground0 = RenderSettings.ambientGroundColor;
            fog0 = RenderSettings.fogColor;
            fogDensity0 = RenderSettings.fogDensity;
            skybox0 = RenderSettings.skybox;
            skyboxInstance = null;
            postGo = null;
        }

        /// <summary>A second global Volume on top of the scene's: extra bloom, saturation and a colour filter.</summary>
        private static void SetPost(Preset p)
        {
            bool needed = p.bloom > 0f || Mathf.Abs(p.saturation) > 0.01f || p.filter != Color.white;
            if (postGo == null)
            {
                if (!needed) return;
                postGo = new GameObject("WorldLook Post");
                var volume = postGo.AddComponent<Volume>();
                volume.isGlobal = true;
                volume.priority = 50f;
                var profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.Add<Bloom>(true);
                profile.Add<ColorAdjustments>(true);
                volume.sharedProfile = profile;
            }
            var v = postGo.GetComponent<Volume>();
            v.weight = needed ? 1f : 0f;
            if (v.sharedProfile.TryGet(out Bloom bloom))
            {
                bloom.active = p.bloom > 0f;
                bloom.intensity.Override(p.bloom);
                bloom.threshold.Override(0.8f);
            }
            if (v.sharedProfile.TryGet(out ColorAdjustments color))
            {
                color.saturation.Override(p.saturation);
                color.colorFilter.Override(p.filter);
            }
        }
    }
}
