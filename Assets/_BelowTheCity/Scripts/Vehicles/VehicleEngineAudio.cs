using UnityEngine;

namespace BelowTheCity.Vehicles
{
    /// <summary>
    /// Looping 3D engine sound: pitch/volume follow speed and throttle.
    /// Assign a seamless engine loop clip (see Docs/ASSET_CREDITS.md, PART 4 audio list).
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class VehicleEngineAudio : MonoBehaviour
    {
        [SerializeField] private VehicleController controller;
        [SerializeField] private Vector2 pitchRange = new Vector2(0.75f, 2.1f);
        [SerializeField] private Vector2 volumeRange = new Vector2(0.25f, 0.9f);
        [SerializeField, Min(0.01f)] private float response = 6f;

        private AudioSource source;
        private float load;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.loop = true;
            source.spatialBlend = 1f;
            source.dopplerLevel = 0.3f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.maxDistance = 60f;
        }

        private void Update()
        {
            if (controller == null || source.clip == null || controller.Settings == null) return;

            if (controller.IsDriven && !source.isPlaying) source.Play();
            else if (!controller.IsDriven && source.isPlaying && controller.SpeedKmh < 1f) source.Stop();

            float speed01 = Mathf.Clamp01(controller.SpeedKmh / controller.Settings.maxForwardSpeedKmh);
            float targetLoad = Mathf.Max(speed01, Mathf.Abs(controller.ThrottleInput) * 0.6f);
            load = Mathf.Lerp(load, targetLoad, 1f - Mathf.Exp(-response * Time.deltaTime));

            source.pitch = Mathf.Lerp(pitchRange.x, pitchRange.y, load);
            source.volume = Mathf.Lerp(volumeRange.x, volumeRange.y, load);
        }
    }
}
