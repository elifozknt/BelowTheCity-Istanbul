using BelowTheCity.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace BelowTheCity.Performance
{
    /// <summary>Settings for one quality level. Pure data (unit-tested).</summary>
    public readonly struct QualityPreset
    {
        public readonly string Name;
        public readonly float RenderScale;
        public readonly float ShadowDistance;
        public readonly int ShadowCascades;
        public readonly int AdditionalLights;
        public readonly bool PostProcessing;
        public readonly float LodBias;
        public readonly int ShadowResolution;

        public QualityPreset(string name, float renderScale, float shadowDistance, int cascades, int additionalLights,
            bool post, float lodBias, int shadowResolution)
        {
            Name = name; RenderScale = renderScale; ShadowDistance = shadowDistance; ShadowCascades = cascades;
            AdditionalLights = additionalLights; PostProcessing = post; LodBias = lodBias; ShadowResolution = shadowResolution;
        }

        public static QualityPreset For(int level)
        {
            switch (Mathf.Clamp(level, 0, 2))
            {
                case 0: return new QualityPreset("Düşük", 0.75f, 35f, 1, 2, false, 0.6f, 1024);
                case 1: return new QualityPreset("Orta", 1f, 70f, 2, 4, true, 1f, 2048);
                default: return new QualityPreset("Yüksek", 1f, 110f, 4, 8, true, 1.5f, 2048);
            }
        }
    }

    /// <summary>
    /// Applies GameSettings.Quality: URP render scale, shadows and light limits, camera post-processing, LOD bias,
    /// VSync. URP asset values are changed only in builds, so playing in the Editor never rewrites the project asset.
    /// Lives on the Bootstrap prefab.
    /// </summary>
    public sealed class GraphicsQuality : MonoBehaviour
    {
        [SerializeField] private bool vSync = true;
        [SerializeField, Min(30)] private int frameCapWithoutVSync = 120;

        public static QualityPreset Current { get; private set; } = QualityPreset.For(2);

        private void OnEnable()
        {
            GameSettings.Changed += Apply;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            GameSettings.Changed -= Apply;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start() => Apply();

        private void OnSceneLoaded(Scene s, LoadSceneMode m) => ApplyCamera();

        public void Apply()
        {
            Current = QualityPreset.For(GameSettings.Quality);
            QualitySettings.vSyncCount = vSync ? 1 : 0;
            Application.targetFrameRate = vSync ? -1 : frameCapWithoutVSync;
            QualitySettings.lodBias = Current.LodBias;

            if (!Application.isEditor && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.renderScale = Current.RenderScale;
                urp.shadowDistance = Current.ShadowDistance;
                urp.shadowCascadeCount = Current.ShadowCascades;
                urp.maxAdditionalLightsCount = Current.AdditionalLights;
                urp.mainLightShadowmapResolution = Current.ShadowResolution;
            }
            ApplyCamera();
        }

        private void ApplyCamera()
        {
            var cam = Camera.main;
            if (cam == null) return;
            var data = cam.GetUniversalAdditionalCameraData();
            if (data != null) data.renderPostProcessing = Current.PostProcessing;
        }
    }
}
