using BelowTheCity.Audio;
using BelowTheCity.Core;
using BelowTheCity.Save;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    public class GameStateMachineTests
    {
        [Test]
        public void MenuToPlayingMustGoThroughLoading()
        {
            var fsm = new GameStateMachine(GameState.MainMenu);
            Assert.IsFalse(fsm.TryTransition(GameState.Playing));
            Assert.IsTrue(fsm.TryTransition(GameState.Loading));
            Assert.IsTrue(fsm.TryTransition(GameState.Playing));
            Assert.AreEqual(GameState.Playing, fsm.Current);
        }

        [Test]
        public void PauseResumeRoundTrip()
        {
            var fsm = new GameStateMachine(GameState.Playing);
            Assert.IsTrue(fsm.TryTransition(GameState.Paused));
            Assert.IsTrue(fsm.TryTransition(GameState.Playing));
        }

        [Test]
        public void GameOverOnlyLeavesViaLoading()
        {
            var fsm = new GameStateMachine(GameState.Playing);
            Assert.IsTrue(fsm.TryTransition(GameState.GameOver));
            Assert.IsFalse(fsm.TryTransition(GameState.Playing));
            Assert.IsFalse(fsm.TryTransition(GameState.Paused));
            Assert.IsTrue(fsm.TryTransition(GameState.Loading));
        }

        [Test]
        public void ChangedEventReportsPreviousAndNext()
        {
            var fsm = new GameStateMachine(GameState.Playing);
            GameState from = GameState.Boot, to = GameState.Boot;
            fsm.Changed += (a, b) => { from = a; to = b; };
            fsm.TryTransition(GameState.Victory);
            Assert.AreEqual(GameState.Playing, from);
            Assert.AreEqual(GameState.Victory, to);
        }

        [Test]
        public void SameStateTransitionIsRejectedAndSilent()
        {
            var fsm = new GameStateMachine(GameState.Paused);
            int calls = 0;
            fsm.Changed += (_, __) => calls++;
            Assert.IsFalse(fsm.TryTransition(GameState.Paused));
            fsm.Force(GameState.Paused);
            Assert.AreEqual(0, calls);
        }
    }

    public class WorldStateDataTests
    {
        [Test]
        public void FlagsReportOnlyRealChanges()
        {
            var d = new WorldStateData();
            Assert.IsTrue(d.SetFlag(WorldFlags.PackageDelivered, true));
            Assert.IsFalse(d.SetFlag(WorldFlags.PackageDelivered, true));
            Assert.IsTrue(d.HasFlag(WorldFlags.PackageDelivered));
            Assert.IsTrue(d.SetFlag(WorldFlags.PackageDelivered, false));
            Assert.IsFalse(d.HasFlag(WorldFlags.PackageDelivered));
            Assert.IsFalse(d.SetFlag("", true));
        }

        [Test]
        public void EnergyNodesAreUnique()
        {
            var d = new WorldStateData();
            Assert.IsTrue(d.AddRepairedNode("node_A"));
            Assert.IsFalse(d.AddRepairedNode("node_A"));
            Assert.IsFalse(d.AddRepairedNode(null));
            Assert.AreEqual(1, d.repairedEnergyNodes.Count);
        }

        [Test]
        public void CloneIsDeep()
        {
            var d = new WorldStateData();
            d.SetFlag("x", true);
            var c = d.Clone();
            c.SetFlag("y", true);
            Assert.IsFalse(d.HasFlag("y"));
            Assert.IsTrue(c.HasFlag("x"));
        }
    }

    public class SaveSerializerTests
    {
        [Test]
        public void RoundTripPreservesData()
        {
            var data = new SaveData { sceneName = SceneIds.Istanbul, checkpointId = "cp_garage", position = new Vector3(1f, 2f, 3f), yaw = 90f };
            data.worldState.SetFlag(WorldFlags.SignalTraced, true);
            data.worldState.AddRepairedNode("n1");

            Assert.IsTrue(SaveSerializer.TryFromJson(SaveSerializer.ToJson(data), out var loaded));
            Assert.AreEqual(SceneIds.Istanbul, loaded.sceneName);
            Assert.AreEqual("cp_garage", loaded.checkpointId);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), loaded.position);
            Assert.AreEqual(90f, loaded.yaw);
            Assert.IsTrue(loaded.worldState.HasFlag(WorldFlags.SignalTraced));
            Assert.AreEqual(1, loaded.worldState.repairedEnergyNodes.Count);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("{\"version\":1}")]
        [TestCase("{\"version\":99,\"sceneName\":\"BTC_Istanbul\"}")]
        public void InvalidJsonIsRejected(string json)
        {
            Assert.IsFalse(SaveSerializer.TryFromJson(json, out var data));
            Assert.IsNull(data);
        }
    }

    public class AudioMathTests
    {
        [Test]
        public void LinearToDecibels()
        {
            Assert.AreEqual(0f, AudioMath.LinearToDecibels(1f), 0.001f);
            Assert.AreEqual(-6.02f, AudioMath.LinearToDecibels(0.5f), 0.01f);
            Assert.AreEqual(AudioMath.MinDecibels, AudioMath.LinearToDecibels(0f));
            Assert.AreEqual(AudioMath.MinDecibels, AudioMath.LinearToDecibels(-1f));
            Assert.AreEqual(0f, AudioMath.LinearToDecibels(2f), 0.001f);
        }

        [Test]
        public void MixerParameterNamesAreStable()
        {
            Assert.AreEqual("MasterVolume", AudioMath.MixerParameter(VolumeChannel.Master));
            Assert.AreEqual("MusicVolume", AudioMath.MixerParameter(VolumeChannel.Music));
            Assert.AreEqual("SFXVolume", AudioMath.MixerParameter(VolumeChannel.SFX));
            Assert.AreEqual("EnvironmentVolume", AudioMath.MixerParameter(VolumeChannel.Environment));
        }
    }
}
