using BelowTheCity.Core;
using BelowTheCity.Missions;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    /// <summary>PART 3: Dual World conditions and out-of-order energy-node objectives.</summary>
    public class WorldConditionTests
    {
        [Test]
        public void EmptyConditionIsAlwaysTrue()
        {
            Assert.IsTrue(new WorldCondition().Evaluate(new WorldStateData()));
        }

        [Test]
        public void NullDataIsFalse()
        {
            Assert.IsFalse(new WorldCondition().Evaluate(null));
        }

        [Test]
        public void BlackoutOnlyBetweenDeliveryAndPowerRestore()
        {
            var d = new WorldStateData();
            Assert.IsFalse(WorldCondition.Blackout.Evaluate(d), "before the delivery the city is lit");

            d.SetFlag(WorldFlags.PackageDelivered, true);
            Assert.IsTrue(WorldCondition.Blackout.Evaluate(d), "delivery triggers the blackout");

            d.surfacePowerRestored = true;
            Assert.IsFalse(WorldCondition.Blackout.Evaluate(d), "District Zero nodes restore the grid");
        }

        [Test]
        public void CityAwakeNeedsCoreFlag()
        {
            var d = new WorldStateData();
            Assert.IsFalse(WorldCondition.CityAwake.Evaluate(d));
            d.SetFlag(WorldFlags.CoreActivated, true);
            Assert.IsTrue(WorldCondition.CityAwake.Evaluate(d));
        }

        [Test]
        public void ForbiddenFlagAndNodeCount()
        {
            var c = new WorldCondition { forbiddenFlag = WorldFlags.CoreActivated, minEnergyNodes = 2 };
            var d = new WorldStateData();
            d.AddRepairedNode("node_A");
            Assert.IsFalse(c.Evaluate(d), "only one node");
            d.AddRepairedNode("node_B");
            Assert.IsTrue(c.Evaluate(d), "two nodes, core asleep");
            d.SetFlag(WorldFlags.CoreActivated, true);
            Assert.IsFalse(c.Evaluate(d), "forbidden flag set");
        }

        [Test]
        public void PowerOnRequirement()
        {
            var c = new WorldCondition { surfacePower = PowerRequirement.PowerOn };
            var d = new WorldStateData();
            Assert.IsFalse(c.Evaluate(d));
            d.surfacePowerRestored = true;
            Assert.IsTrue(c.Evaluate(d));
        }
    }

    public class PowerNodeObjectiveTests
    {
        private static ObjectiveDefinition Node(string id) =>
            new ObjectiveDefinition { type = ObjectiveType.PowerNode, targetId = id };

        [Test]
        public void RepairedNodeObjectiveIsAlreadySatisfied()
        {
            var d = new WorldStateData();
            d.AddRepairedNode("node_C");
            Assert.IsTrue(MissionLogic.IsAlreadySatisfied(Node("node_C"), d));
            Assert.IsFalse(MissionLogic.IsAlreadySatisfied(Node("node_A"), d));
        }

        [Test]
        public void OtherObjectiveTypesAreNeverPreSatisfied()
        {
            var d = new WorldStateData();
            d.AddRepairedNode("node_A");
            var interact = new ObjectiveDefinition { type = ObjectiveType.Interact, targetId = "node_A" };
            Assert.IsFalse(MissionLogic.IsAlreadySatisfied(interact, d));
            Assert.IsFalse(MissionLogic.IsAlreadySatisfied(null, d));
            Assert.IsFalse(MissionLogic.IsAlreadySatisfied(Node("node_A"), null));
        }

        [Test]
        public void PowerNodeReportMatches()
        {
            Assert.IsTrue(MissionLogic.Matches(Node("node_B"), ObjectiveType.PowerNode, "node_B", false));
            Assert.IsFalse(MissionLogic.Matches(Node("node_B"), ObjectiveType.Interact, "node_B", false));
        }

        [Test]
        public void RepairedNodeIsSavedOnce()
        {
            var d = new WorldStateData();
            Assert.IsTrue(d.AddRepairedNode("node_A"));
            Assert.IsFalse(d.AddRepairedNode("node_A"));
            Assert.AreEqual(1, d.Clone().repairedEnergyNodes.Count);
        }
    }
}
