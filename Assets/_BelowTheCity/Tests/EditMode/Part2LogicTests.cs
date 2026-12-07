using System.Collections.Generic;
using BelowTheCity.AI;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    public class StateMachineTests
    {
        private sealed class FakeState : IState
        {
            public readonly List<string> Log;
            public FakeState(string name, List<string> log) { Name = name; Log = log; }
            public string Name { get; }
            public void Enter() => Log.Add("enter " + Name);
            public void Tick(float dt) => Log.Add("tick " + Name);
            public void Exit() => Log.Add("exit " + Name);
        }

        [Test]
        public void ChangeStateCallsExitThenEnterAndResetsTimer()
        {
            var log = new List<string>();
            var a = new FakeState("A", log);
            var b = new FakeState("B", log);
            var fsm = new StateMachine();

            fsm.ChangeState(a);
            fsm.Tick(0.5f);
            Assert.AreEqual(0.5f, fsm.TimeInState, 1e-5f);

            fsm.ChangeState(b);
            CollectionAssert.AreEqual(new[] { "enter A", "tick A", "exit A", "enter B" }, log);
            Assert.AreEqual(0f, fsm.TimeInState);
            Assert.AreSame(a, fsm.Previous);
        }

        [Test]
        public void SameStateIgnoredUnlessReenterAllowed()
        {
            var log = new List<string>();
            var a = new FakeState("A", log);
            var fsm = new StateMachine();
            fsm.ChangeState(a);
            Assert.IsFalse(fsm.ChangeState(a));
            Assert.IsTrue(fsm.ChangeState(a, allowReenter: true));
            CollectionAssert.AreEqual(new[] { "enter A", "exit A", "enter A" }, log);
        }

        [Test]
        public void NullStateRejected()
        {
            Assert.IsFalse(new StateMachine().ChangeState(null));
        }
    }

    public class MissionLogicTests
    {
        private static ObjectiveDefinition Obj(ObjectiveType t, string id, bool vehicle = false) =>
            new ObjectiveDefinition { type = t, targetId = id, requireVehicle = vehicle };

        [Test]
        public void MatchesTypeAndId()
        {
            var o = Obj(ObjectiveType.Interact, "receiver");
            Assert.IsTrue(MissionLogic.Matches(o, ObjectiveType.Interact, "receiver", false));
            Assert.IsFalse(MissionLogic.Matches(o, ObjectiveType.Scan, "receiver", false));
            Assert.IsFalse(MissionLogic.Matches(o, ObjectiveType.Interact, "Receiver", false)); // ordinal
            Assert.IsFalse(MissionLogic.Matches(null, ObjectiveType.Interact, "receiver", false));
        }

        [Test]
        public void VehicleRequirement()
        {
            var o = Obj(ObjectiveType.ReachLocation, "pier_dropoff", vehicle: true);
            Assert.IsFalse(MissionLogic.Matches(o, ObjectiveType.ReachLocation, "pier_dropoff", false));
            Assert.IsTrue(MissionLogic.Matches(o, ObjectiveType.ReachLocation, "pier_dropoff", true));
            var onFootOk = Obj(ObjectiveType.ReachLocation, "galata_core");
            Assert.IsTrue(MissionLogic.Matches(onFootOk, ObjectiveType.ReachLocation, "galata_core", true));
        }

        [Test]
        public void MarkerFallsBackToTarget()
        {
            Assert.AreEqual("a", new ObjectiveDefinition { targetId = "a" }.MarkerId);
            Assert.AreEqual("b", new ObjectiveDefinition { targetId = "a", markerTargetId = "b" }.MarkerId);
        }
    }

    public class NoiseSystemTests
    {
        [Test]
        public void HearingUsesRadiusTimesMultiplier()
        {
            var n = new NoiseEvent(Vector3.zero, 10f, NoiseType.Footstep, null);
            Assert.IsTrue(NoiseSystem.CanHear(new Vector3(9.9f, 0f, 0f), n, 1f));
            Assert.IsFalse(NoiseSystem.CanHear(new Vector3(10.1f, 0f, 0f), n, 1f));
            Assert.IsTrue(NoiseSystem.CanHear(new Vector3(14f, 0f, 0f), n, 1.5f));
            Assert.IsFalse(NoiseSystem.CanHear(new Vector3(1f, 0f, 0f), n, 0f));
        }

        [Test]
        public void AlarmingTypes()
        {
            Assert.IsTrue(new NoiseEvent(Vector3.zero, 1f, NoiseType.Horn, null).IsAlarming);
            Assert.IsTrue(new NoiseEvent(Vector3.zero, 1f, NoiseType.Distraction, null).IsAlarming);
            Assert.IsFalse(new NoiseEvent(Vector3.zero, 1f, NoiseType.Footstep, null).IsAlarming);
        }

        [Test]
        public void EmitReachesSubscribersAndIgnoresZeroRadius()
        {
            int count = 0;
            System.Action<NoiseEvent> h = _ => count++;
            NoiseSystem.NoiseEmitted += h;
            try
            {
                NoiseSystem.Emit(Vector3.zero, 5f, NoiseType.Scanner);
                NoiseSystem.Emit(Vector3.zero, 0f, NoiseType.Scanner);
            }
            finally { NoiseSystem.NoiseEmitted -= h; }
            Assert.AreEqual(1, count);
        }
    }

    public class WorldStateMissionTests
    {
        [Test]
        public void MissionProgressSurvivesClone()
        {
            var d = new WorldStateData { activeMissionId = "m2", activeObjectiveIndex = 2 };
            d.completedMissions.Add("m1");
            var c = d.Clone();
            Assert.AreEqual("m2", c.activeMissionId);
            Assert.AreEqual(2, c.activeObjectiveIndex);
            Assert.IsTrue(c.IsMissionCompleted("m1"));
            Assert.IsFalse(c.IsMissionCompleted("m3"));
            Assert.IsFalse(c.IsMissionCompleted(null));
        }
    }
}
