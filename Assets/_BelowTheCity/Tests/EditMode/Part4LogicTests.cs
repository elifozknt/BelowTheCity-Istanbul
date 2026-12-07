using System.Collections.Generic;
using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Performance;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 4: quality presets, frame statistics, soundtrack rules and the audio library.</summary>
    public class QualityPresetTests
    {
        [Test]
        public void LevelsAreClampedAndOrdered()
        {
            var low = QualityPreset.For(-5);
            var mid = QualityPreset.For(1);
            var high = QualityPreset.For(99);
            Assert.AreEqual(QualityPreset.For(0).Name, low.Name);
            Assert.AreEqual(QualityPreset.For(2).Name, high.Name);
            Assert.Less(low.ShadowDistance, mid.ShadowDistance);
            Assert.Less(mid.ShadowDistance, high.ShadowDistance);
            Assert.LessOrEqual(low.AdditionalLights, mid.AdditionalLights);
            Assert.LessOrEqual(mid.AdditionalLights, high.AdditionalLights);
            Assert.Less(low.RenderScale, high.RenderScale + 0.001f);
            Assert.IsFalse(low.PostProcessing);
            Assert.IsTrue(high.PostProcessing);
        }
    }

    public class FrameStatsTests
    {
        [Test]
        public void SteadySixtyFps()
        {
            var frames = new List<float>();
            for (int i = 0; i < 600; i++) frames.Add(1f / 60f);
            var s = FrameStats.From(frames);
            Assert.AreEqual(600, s.Frames);
            Assert.AreEqual(60f, s.AverageFps, 0.01f);
            Assert.AreEqual(60f, s.OnePercentLowFps, 0.01f);
            Assert.AreEqual(16.67f, s.WorstMs, 0.01f);
        }

        [Test]
        public void SpikesPullDownOnePercentLowOnly()
        {
            var frames = new List<float>();
            for (int i = 0; i < 990; i++) frames.Add(0.010f);   // 100 fps
            for (int i = 0; i < 10; i++) frames.Add(0.050f);    // 20 fps hitches (1%)
            var s = FrameStats.From(frames);
            Assert.AreEqual(20f, s.OnePercentLowFps, 0.01f);
            Assert.AreEqual(50f, s.WorstMs, 0.01f);
            Assert.Greater(s.AverageFps, 90f);
        }

        [Test]
        public void EmptyInputIsZero()
        {
            var s = FrameStats.From(new List<float>());
            Assert.AreEqual(0, s.Frames);
            Assert.AreEqual(0f, s.AverageFps);
        }
    }

    public class SceneAudioRuleTests
    {
        private static SceneAudio.Rule Rule(WorldCondition c, MusicId m, AmbienceId a) => new SceneAudio.Rule { when = c, music = m, ambience = a };

        [Test]
        public void FirstMatchingRuleWinsAndFallbackOtherwise()
        {
            var rules = new[]
            {
                Rule(WorldCondition.CityAwake, MusicId.Finale, AmbienceId.Sea),
                Rule(WorldCondition.Blackout, MusicId.Metro, AmbienceId.Sea)
            };
            var d = new WorldStateData();
            Assert.AreEqual((MusicId.Istanbul, AmbienceId.City), SceneAudio.Resolve(rules, MusicId.Istanbul, AmbienceId.City, d));

            d.SetFlag(WorldFlags.PackageDelivered, true);                       // blackout
            Assert.AreEqual((MusicId.Metro, AmbienceId.Sea), SceneAudio.Resolve(rules, MusicId.Istanbul, AmbienceId.City, d));

            d.surfacePowerRestored = true;                                     // power back, core still asleep
            Assert.AreEqual((MusicId.Istanbul, AmbienceId.City), SceneAudio.Resolve(rules, MusicId.Istanbul, AmbienceId.City, d));

            d.SetFlag(WorldFlags.CoreActivated, true);                         // finale
            Assert.AreEqual((MusicId.Finale, AmbienceId.Sea), SceneAudio.Resolve(rules, MusicId.Istanbul, AmbienceId.City, d));
        }

        [Test]
        public void NullDataUsesFallback()
        {
            Assert.AreEqual((MusicId.Metro, AmbienceId.Metro), SceneAudio.Resolve(null, MusicId.Metro, AmbienceId.Metro, null));
        }
    }

    public class AudioLibraryTests
    {
        [Test]
        public void FindsSoundsMusicAndAmbienceById()
        {
            var lib = ScriptableObject.CreateInstance<AudioLibrary>();
            lib.sounds = new[] { new AudioLibrary.Sound { id = SoundId.Lever }, new AudioLibrary.Sound { id = SoundId.Horn } };
            lib.music = new[] { new AudioLibrary.MusicLoop { id = MusicId.Metro } };
            Assert.AreEqual(SoundId.Horn, lib.Find(SoundId.Horn).id);
            Assert.IsNull(lib.Find(SoundId.Victory));
            Assert.IsNull(lib.Music(MusicId.Finale));
            Assert.IsNull(lib.Ambience(AmbienceId.City));
            Object.DestroyImmediate(lib);
        }

        [Test]
        public void SfxIsSafeWithoutAudioManager()
        {
            Sfx.ResetCooldowns();
            Assert.IsNull(Sfx.Play(SoundId.Footstep, Vector3.zero));   // no AudioManager in EditMode tests: no exception, nothing played
            Assert.IsNull(Sfx.Play(SoundId.None, Vector3.zero));
        }
    }
}
