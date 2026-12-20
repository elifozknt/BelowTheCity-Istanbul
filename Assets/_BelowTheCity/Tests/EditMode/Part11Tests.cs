using System.Collections.Generic;
using BelowTheCity.Combat;
using BelowTheCity.Energy;
using BelowTheCity.Missions;
using BelowTheCity.UI;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 11: calm start of chapter 1, step guides, growing difficulty.</summary>
    public sealed class Part11Tests
    {
        private static List<ObjectiveDefinition> Chapter1() => new List<ObjectiveDefinition>
        {
            new ObjectiveDefinition { type = ObjectiveType.ReachLocation, targetId = "walk", optional = true },
            new ObjectiveDefinition { type = ObjectiveType.ReachLocation, targetId = "run", optional = true },
            new ObjectiveDefinition { type = ObjectiveType.EnterVehicle, targetId = "van" },
            new ObjectiveDefinition { type = ObjectiveType.ReachLocation, targetId = "calm", requireVehicle = true, optional = true },
            new ObjectiveDefinition { type = ObjectiveType.ReachLocation, targetId = "pier", requireVehicle = true }
        };

        [Test]
        public void WarmUp_IsDoneStepByStepOrSkipped()
        {
            var o = Chapter1();
            Assert.AreEqual(0, MissionLogic.FindMatch(o, 0, ObjectiveType.ReachLocation, "walk", false));
            Assert.AreEqual(2, MissionLogic.FindMatch(o, 0, ObjectiveType.EnterVehicle, "van", true), "straight into the van");
            Assert.AreEqual(4, MissionLogic.FindMatch(o, 3, ObjectiveType.ReachLocation, "pier", true), "another road to the pier");
        }

        [Test]
        public void RequiredObjective_IsNeverSkipped()
        {
            var o = Chapter1();
            Assert.AreEqual(-1, MissionLogic.FindMatch(o, 0, ObjectiveType.ReachLocation, "pier", true));
            Assert.AreEqual(-1, MissionLogic.FindMatch(o, 3, ObjectiveType.ReachLocation, "pier", false), "on foot");
            Assert.AreEqual(-1, MissionLogic.FindMatch(o, 3, ObjectiveType.ReachLocation, "walk", false), "never backwards");
        }

        [Test]
        public void EnergyLineGuide_NamesTheNextStep()
        {
            Assert.AreEqual(EnergyLineGuide.Step.TakeCell, EnergyLineGuide.CellStep(false, false));
            Assert.AreEqual(EnergyLineGuide.Step.PullLever, EnergyLineGuide.CellStep(true, false));
            Assert.AreEqual(EnergyLineGuide.Step.Default, EnergyLineGuide.CellStep(true, true));
            Assert.AreEqual(EnergyLineGuide.Step.CallMender, EnergyLineGuide.MenderStep(true, "Idle"));
            Assert.AreEqual(EnergyLineGuide.Step.LeadMender, EnergyLineGuide.MenderStep(true, "Follow"));
            Assert.AreEqual(EnergyLineGuide.Step.RideLift, EnergyLineGuide.LiftStep(0f, 8f));
            Assert.AreEqual(EnergyLineGuide.Step.Default, EnergyLineGuide.LiftStep(8f, 8f));
        }

        [Test]
        public void MissionHud_ShowsTheGuideInsteadOfTheObjective()
        {
            var m = ScriptableObject.CreateInstance<MissionDefinition>();
            m.objectives.Add(new ObjectiveDefinition { description = "OBJECTIVE" });
            StringAssert.Contains("GUIDE", MissionHUD.CurrentStep(m, 0, false, "GUIDE"));
            StringAssert.DoesNotContain("OBJECTIVE", MissionHUD.CurrentStep(m, 0, false, "GUIDE"));
            StringAssert.Contains("OBJECTIVE", MissionHUD.CurrentStep(m, 0));
            Object.DestroyImmediate(m);
        }

        [Test]
        public void Difficulty_GrowsWithTheChapters()
        {
            Assert.Less(Difficulty.NpcDamage(0), Difficulty.NpcDamage(1));
            Assert.Less(Difficulty.NpcDamage(1), Difficulty.NpcDamage(2));
            Assert.AreEqual(1f, Difficulty.NpcDamage(4));
        }

        [Test]
        public void DroneGuide_DoesNotFlicker()
        {
            Assert.IsFalse(DroneGuide.NeedsCar(false, 45f));
            Assert.IsTrue(DroneGuide.NeedsCar(false, 55f));
            Assert.IsTrue(DroneGuide.NeedsCar(true, 45f));
            Assert.IsFalse(DroneGuide.NeedsCar(true, 30f));
        }
    }
}
