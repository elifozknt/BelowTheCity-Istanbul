using System;
using BelowTheCity.Core;
using UnityEngine;

namespace BelowTheCity.Audio
{
    /// <summary>
    /// Per-scene music and ambience. Rules are checked in order and the first whose WorldCondition holds wins,
    /// so the soundtrack follows the Dual World state (e.g. District Zero switches to the finale theme once the core wakes).
    /// </summary>
    public sealed class SceneAudio : MonoBehaviour
    {
        [Serializable]
        public sealed class Rule
        {
            public WorldCondition when;
            public MusicId music = MusicId.None;
            public AmbienceId ambience = AmbienceId.None;
        }

        [SerializeField] private Rule[] rules = Array.Empty<Rule>();
        [Tooltip("Used when no rule matches.")]
        [SerializeField] private MusicId defaultMusic = MusicId.Istanbul;
        [SerializeField] private AmbienceId defaultAmbience = AmbienceId.City;

        private void OnEnable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.FlagChanged += OnFlag;
            w.SurfacePowerChanged += OnPower;
            w.EnergyChanged += OnEnergy;
        }

        private void OnDisable()
        {
            var w = WorldStateManager.Instance;
            if (w == null) return;
            w.FlagChanged -= OnFlag;
            w.SurfacePowerChanged -= OnPower;
            w.EnergyChanged -= OnEnergy;
        }

        private void Start() => Refresh();
        private void OnFlag(string id, bool v) => Refresh();
        private void OnPower(bool on) => Refresh();
        private void OnEnergy(int a, int b) => Refresh();

        public void Refresh()
        {
            var audio = AudioManager.Instance;
            var lib = AudioLibrary.Instance;
            if (audio == null || lib == null) return;

            var (music, ambience) = Resolve(WorldStateManager.Instance != null ? WorldStateManager.Instance.Data : null);
            var clip = lib.Music(music);
            if (clip != null) audio.PlayMusic(clip); else audio.StopMusic();
            audio.PlayAmbience(lib.Ambience(ambience));
        }

        public (MusicId, AmbienceId) Resolve(WorldStateData data) => Resolve(rules, defaultMusic, defaultAmbience, data);

        /// <summary>Pure rule evaluation (unit-tested).</summary>
        public static (MusicId, AmbienceId) Resolve(Rule[] rules, MusicId fallbackMusic, AmbienceId fallbackAmbience, WorldStateData data)
        {
            if (data != null && rules != null)
                foreach (var r in rules)
                    if (r != null && r.when.Evaluate(data)) return (r.music, r.ambience);
            return (fallbackMusic, fallbackAmbience);
        }
    }
}
