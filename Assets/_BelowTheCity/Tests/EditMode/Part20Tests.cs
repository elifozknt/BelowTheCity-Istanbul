using System.Collections.Generic;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using BelowTheCity.Story;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    /// <summary>PART 20: the dragon as two optional steps of chapter 3.</summary>
    public class DragonStepTests
    {
        private static ObjectiveDefinition O(ObjectiveType type, string id, bool optional = false) =>
            new ObjectiveDefinition { type = type, targetId = id, optional = optional };

        private static List<ObjectiveDefinition> Chapter3() => new List<ObjectiveDefinition>
        {
            O(ObjectiveType.Interact, DragonMount.AwakeFlag, true), O(ObjectiveType.Interact, DragonMount.RiddenFlag, true),
            O(ObjectiveType.EnterScene, SceneIds.Metro), O(ObjectiveType.ReachLocation, "platform_zone")
        };

        [Test] public void TheMetroSkipsTheDragon() =>
            Assert.AreEqual(2, MissionLogic.FindMatch(Chapter3(), 0, ObjectiveType.EnterScene, SceneIds.Metro, false));

        [Test] public void NothingBehindTheMetroIsSkipped() =>
            Assert.AreEqual(-1, MissionLogic.FindMatch(Chapter3(), 0, ObjectiveType.ReachLocation, "platform_zone", false));

        [Test]
        public void ADragonWokenEarlierCounts()
        {
            var d = new WorldStateData();
            Assert.IsFalse(MissionLogic.IsAlreadySatisfied(Chapter3()[0], d));
            d.SetFlag(DragonMount.AwakeFlag, true);
            Assert.IsTrue(MissionLogic.IsAlreadySatisfied(Chapter3()[0], d));
            Assert.IsFalse(MissionLogic.IsAlreadySatisfied(Chapter3()[1], d));
        }

        [TestCase(GeneratorTask.Battery, false, false, "batarya")]
        [TestCase(GeneratorTask.Battery, true, false, "tak")]
        [TestCase(GeneratorTask.Roof, false, false, "çatı")]
        [TestCase(GeneratorTask.Valve, false, false, "Taksim")]
        [TestCase(GeneratorTask.Valve, false, true, "vana")]
        public void EveryStepSaysWhatToDo(GeneratorTask task, bool battery, bool valve, string word) =>
            StringAssert.Contains(word, DragonGuide.StepText(task, battery, valve, false, false, 1));
    }
}
