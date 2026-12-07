using UnityEngine;

namespace BelowTheCity.Audio
{
    /// <summary>Keeps a looping 3D sound (sparks, steam...) playing exactly while a particle system emits.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class LoopWhileParticles : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particles;
        private AudioSource source;

        private void Awake() => source = GetComponent<AudioSource>();

        private void Update()
        {
            if (particles == null || source.clip == null) return;
            bool on = particles.isEmitting;
            if (on && !source.isPlaying) source.Play();
            else if (!on && source.isPlaying) source.Stop();
            source.volume = (AudioManager.Instance != null ? AudioManager.Instance.ChannelGain(VolumeChannel.SFX) : 1f) * 0.6f;
        }
    }
}
