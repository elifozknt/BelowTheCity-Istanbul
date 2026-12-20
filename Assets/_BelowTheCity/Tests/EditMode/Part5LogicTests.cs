using System.Collections.Generic;
using BelowTheCity.Character;
using BelowTheCity.Core;
using BelowTheCity.Missions;
using BelowTheCity.UI;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 5: chapters, timed objectives, sat-nav directions, step list, root pin.</summary>
    public class ChapterLogicTests
    {
        private static List<ChapterDatabase.Chapter> Chapters() => new List<ChapterDatabase.Chapter>
        {
            new ChapterDatabase.Chapter { missionId = "m1" },
            new ChapterDatabase.Chapter { missionId = "m2", flags = new List<string> { WorldFlags.PackageDelivered } },
            new ChapterDatabase.Chapter { missionId = "m3", flags = new List<string> { WorldFlags.PackageDelivered, WorldFlags.SignalTraced },
                repairedNodes = new List<string> { "node_A", "node_A" }, surfacePowerRestored = true },
        };

        [Test]
        public void WorldStateCompletesEarlierMissionsOnly()
        {
            var all = Chapters();
            var d = ChapterLogic.BuildWorldState(all[2], all, 2);
            Assert.IsTrue(d.IsMissionCompleted("m1"));
            Assert.IsTrue(d.IsMissionCompleted("m2"));
            Assert.IsFalse(d.IsMissionCompleted("m3"));
            Assert.IsTrue(d.HasFlag(WorldFlags.SignalTraced));
            Assert.AreEqual(1, d.repairedEnergyNodes.Count, "duplicate node ids are ignored");
            Assert.IsTrue(d.surfacePowerRestored);
            Assert.AreEqual("", d.activeMissionId, "the chapter's mission is started fresh by MissionManager");
        }

        [Test]
        public void FirstChapterIsAFreshGame()
        {
            var all = Chapters();
            var d = ChapterLogic.BuildWorldState(all[0], all, 0);
            Assert.AreEqual(0, d.completedMissions.Count);
            Assert.AreEqual(0, d.flags.Count);
        }

        [Test]
        public void UnlockRules()
        {
            Assert.IsTrue(ChapterLogic.IsUnlocked(0, 0), "chapter 1 is always open");
            Assert.IsFalse(ChapterLogic.IsUnlocked(1, 1));
            Assert.IsTrue(ChapterLogic.IsUnlocked(1, 2));
            Assert.IsFalse(ChapterLogic.IsUnlocked(-1, 5));
            Assert.AreEqual(2, ChapterLogic.AfterFinishing(0, 1, 5));
            Assert.AreEqual(4, ChapterLogic.AfterFinishing(1, 4, 5), "replaying an early chapter never locks later ones");
            Assert.AreEqual(5, ChapterLogic.AfterFinishing(4, 5, 5), "clamped to the chapter count");
        }
    }

    public class ObjectiveTimerTests
    {
        [Test]
        public void StartsOnlyForTimedObjectives()
        {
            Assert.AreEqual(-1f, ObjectiveTimer.Start(null));
            Assert.AreEqual(-1f, ObjectiveTimer.Start(new ObjectiveDefinition()));
            Assert.AreEqual(90f, ObjectiveTimer.Start(new ObjectiveDefinition { timeLimit = 90f }));
        }

        [Test]
        public void TicksDownAndExpiresOnce()
        {
            float t = ObjectiveTimer.Tick(1.0f, 0.4f, out bool expired);
            Assert.AreEqual(0.6f, t, 1e-4f);
            Assert.IsFalse(expired);
            t = ObjectiveTimer.Tick(t, 1f, out expired);
            Assert.IsTrue(expired);
            Assert.AreEqual(0f, t);
            t = ObjectiveTimer.Tick(-1f, 5f, out expired);
            Assert.IsFalse(expired, "untimed objectives never expire");
            Assert.AreEqual(-1f, t);
        }

        [Test]
        public void CountdownFormat()
        {
            Assert.AreEqual("5:00", ObjectiveTimerHUD.Format(300f));
            Assert.AreEqual("0:10", ObjectiveTimerHUD.Format(9.2f));
            Assert.AreEqual("0:00", ObjectiveTimerHUD.Format(-3f));
        }
    }

    public class RouteGuideTests
    {
        [Test]
        public void RightTurnAheadOnAnLShapedRoute()
        {
            // north 100 m, then east 80 m (a right turn when heading north)
            var path = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 100f), new Vector3(80f, 0f, 100f) };
            var i = RouteGuide.Next(path, Vector3.forward);
            Assert.AreEqual(TurnDirection.Right, i.Turn);
            Assert.AreEqual(100f, i.DistanceToTurn, 0.01f);
            Assert.AreEqual(180f, i.DistanceToGoal, 0.01f);
            StringAssert.Contains("SAĞA", i.ToTurkish());
        }

        [Test]
        public void LeftTurnAndGentleBendsIgnored()
        {
            var path = new List<Vector3> { Vector3.zero, new Vector3(5f, 0f, 60f), new Vector3(8f, 0f, 120f), new Vector3(-60f, 0f, 125f) };
            var i = RouteGuide.Next(path, Vector3.forward);
            Assert.AreEqual(TurnDirection.Left, i.Turn, "the first two corners bend by only a few degrees");
            Assert.Greater(i.DistanceToTurn, 100f);
        }

        [Test]
        public void ArriveStraightAndUTurn()
        {
            var near = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 10f) };
            Assert.AreEqual(TurnDirection.Arrive, RouteGuide.Next(near, Vector3.forward).Turn);
            var straight = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 300f) };
            Assert.AreEqual(TurnDirection.Straight, RouteGuide.Next(straight, Vector3.forward).Turn);
            Assert.AreEqual(TurnDirection.UTurn, RouteGuide.Next(straight, Vector3.back).Turn);
            Assert.AreEqual(TurnDirection.Straight, RouteGuide.Next(null, Vector3.forward).Turn);
        }
    }

    public class ChecklistTests
    {
        [Test]
        public void ShowsOnlyTheCurrentStep()
        {
            var m = ScriptableObject.CreateInstance<MissionDefinition>();
            foreach (var d in new[] { "FIRST", "SECOND", "THIRD" }) m.objectives.Add(new ObjectiveDefinition { description = d });
            string s = MissionHUD.CurrentStep(m, 1);
            StringAssert.Contains("<b>SECOND</b>", s);
            StringAssert.Contains("Adım 2/3", s);
            StringAssert.DoesNotContain("FIRST", s);
            StringAssert.DoesNotContain("THIRD", s);
            Assert.AreEqual("", MissionHUD.CurrentStep(m, 3));
            Assert.AreEqual("", MissionHUD.CurrentStep(null, 0));
            Object.DestroyImmediate(m);
        }

        [Test]
        public void TellsThePlayerToGetACarFirst()
        {
            var m = ScriptableObject.CreateInstance<MissionDefinition>();
            m.objectives.Add(new ObjectiveDefinition { description = "DRIVE", requireVehicle = true });
            StringAssert.Contains(MissionHUD.NeedVehicleText, MissionHUD.CurrentStep(m, 0, needsVehicle: true));
            StringAssert.Contains("DRIVE", MissionHUD.CurrentStep(m, 0));
            Object.DestroyImmediate(m);
        }
    }

    public class HealthHudTests
    {
        [Test]
        public void FlashGrowsWithDamageButNeverBlinds()
        {
            Assert.AreEqual(0f, PlayerStatusHUD.FlashStrength(0f, 150f));
            Assert.Less(PlayerStatusHUD.FlashStrength(2f, 150f), 0.06f);
            Assert.Greater(PlayerStatusHUD.FlashStrength(25f, 150f), PlayerStatusHUD.FlashStrength(8f, 150f));
            Assert.LessOrEqual(PlayerStatusHUD.FlashStrength(1000f, 150f), 0.3f);
        }

        [Test]
        public void ColorWarnsAtHalfAndAtAQuarter()
        {
            Assert.AreNotEqual(PlayerStatusHUD.HealthColor(1f), PlayerStatusHUD.HealthColor(0.4f));
            Assert.AreNotEqual(PlayerStatusHUD.HealthColor(0.4f), PlayerStatusHUD.HealthColor(0.1f));
        }
    }

    public class RootBonePinTests
    {
        [Test]
        public void KeepsHeightRestoresHorizontal()
        {
            var p = RootBonePin.Pin(new Vector3(0.3f, 0.85f, 1.2f), new Vector3(0f, 0.9f, 0f));
            Assert.AreEqual(new Vector3(0f, 0.85f, 0f), p);
        }
    }
}
