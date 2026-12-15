using System.Collections.Generic;
using BelowTheCity.Combat;
using BelowTheCity.SideJobs;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 8: gunfight rules (ammo, hit chance, falloff, arm IK) and side-job rules.</summary>
    public class Part8CombatTests
    {
        [Test]
        public void Reload_TakesOnlyWhatTheMagazineNeeds()
        {
            Assert.AreEqual((12, 55), CombatMath.Reload(7, 60, 12));
            Assert.AreEqual((10, 0), CombatMath.Reload(7, 3, 12), "reserve runs dry");
            Assert.AreEqual((12, 20), CombatMath.Reload(12, 20, 12), "full magazine: nothing moves");
            Assert.AreEqual((0, 0), CombatMath.Reload(0, 0, 12));
        }

        [Test]
        public void NpcHitChance_FallsWithDistanceSprintAndFirstShot()
        {
            float close = CombatMath.NpcHitChance(6f, 0f, 0.5f, 3);
            float far = CombatMath.NpcHitChance(35f, 0f, 0.5f, 3);
            float sprint = CombatMath.NpcHitChance(6f, 6f, 0.5f, 3);
            float first = CombatMath.NpcHitChance(6f, 0f, 0.5f, 1);
            Assert.Greater(close, far);
            Assert.Greater(close, sprint);
            Assert.Greater(close, first, "the first shot of a burst is a warning");
            Assert.LessOrEqual(CombatMath.NpcHitChance(1f, 0f, 1f, 5), 1f);
            Assert.GreaterOrEqual(CombatMath.NpcHitChance(200f, 20f, 0f, 1), 0f);
        }

        [Test]
        public void Falloff_FullDamageUpTo60PercentThenHalfAtRange()
        {
            Assert.AreEqual(34f, CombatMath.Falloff(34f, 10f, 120f), 1e-4f);
            Assert.AreEqual(34f, CombatMath.Falloff(34f, 72f, 120f), 1e-4f);
            Assert.AreEqual(17f, CombatMath.Falloff(34f, 120f, 120f), 1e-4f);
            Assert.AreEqual(17f, CombatMath.Falloff(34f, 500f, 120f), 1e-4f, "never below half");
        }

        [Test]
        public void Elbow_KeepsBoneLengthsAndBendsTowardsHint()
        {
            var s = new Vector3(0f, 1.4f, 0f);
            var t = new Vector3(0f, 1.4f, 0.45f);
            var e = CombatMath.Elbow(s, t, 0.3f, 0.28f, Vector3.down);
            Assert.AreEqual(0.3f, Vector3.Distance(s, e), 1e-3f);
            Assert.AreEqual(0.28f, Vector3.Distance(e, t), 1e-3f);
            Assert.Less(e.y, 1.4f, "elbow hangs down");

            var reach = CombatMath.Elbow(s, new Vector3(0f, 1.4f, 5f), 0.3f, 0.28f, Vector3.down);   // out of reach: arm straight
            Assert.AreEqual(0.3f, Vector3.Distance(s, reach), 1e-3f);
            Assert.AreEqual(1.4f, reach.y, 0.02f);
        }

        [Test]
        public void Perpendicular_IsUnitAndOrthogonalEvenForUp()
        {
            foreach (var v in new[] { Vector3.forward, Vector3.up, new Vector3(1f, 2f, 3f).normalized })
            {
                var p = CombatMath.Perpendicular(v);
                Assert.AreEqual(1f, p.magnitude, 1e-4f);
                Assert.AreEqual(0f, Vector3.Dot(p, v), 1e-4f);
            }
        }

        [Test]
        public void HealthApply_NeverBelowZeroIgnoresNegative()
        {
            Assert.AreEqual(66f, Health.Apply(100f, 34f), 1e-4f);
            Assert.AreEqual(0f, Health.Apply(20f, 34f), 1e-4f);
            Assert.AreEqual(50f, Health.Apply(50f, -10f), 1e-4f);
        }

        [Test]
        public void SideJob_StepMatchingHonoursVehicleRules()
        {
            var walk = new JobStep { type = JobStepType.GoTo, targetId = "z" };
            var car = new JobStep { type = JobStepType.GoTo, targetId = "z", requireVehicle = true };
            var taxi = new JobStep { type = JobStepType.GoTo, targetId = "z", requireVehicle = true, vehicleId = "taxi" };
            Assert.IsTrue(SideJobLogic.Matches(walk, JobStepType.GoTo, "z", false, null));
            Assert.IsFalse(SideJobLogic.Matches(walk, JobStepType.GoTo, "other", false, null));
            Assert.IsFalse(SideJobLogic.Matches(walk, JobStepType.Interact, "z", false, null));
            Assert.IsFalse(SideJobLogic.Matches(car, JobStepType.GoTo, "z", false, null), "on foot");
            Assert.IsTrue(SideJobLogic.Matches(car, JobStepType.GoTo, "z", true, "car"));
            Assert.IsFalse(SideJobLogic.Matches(taxi, JobStepType.GoTo, "z", true, "car"), "wrong car");
            Assert.IsTrue(SideJobLogic.Matches(taxi, JobStepType.GoTo, "z", true, "taxi"));
            Assert.IsFalse(SideJobLogic.Matches(null, JobStepType.GoTo, "z", true, "taxi"));
        }

        [Test]
        public void SideJob_AutoTimeFollowsTheRoute()
        {
            var route = new List<Vector3> { new Vector3(100f, 0f, 0f), new Vector3(100f, 0f, 100f) };
            Assert.AreEqual(200f / 10f + 30f, SideJobLogic.AutoTime(Vector3.zero, route, 10f, 30f), 1e-3f);
            Assert.AreEqual(30f, SideJobLogic.AutoTime(Vector3.zero, new List<Vector3>(), 10f, 30f), 1e-3f);
        }

        [Test]
        public void Reputation_StarsGrowWithScore()
        {
            Assert.AreEqual("★☆☆☆☆", SideJobLogic.Stars(0));
            Assert.AreEqual("★★☆☆☆", SideJobLogic.Stars(150));
            Assert.AreEqual("★★★☆☆", SideJobLogic.Stars(600));
            Assert.AreEqual("★★★★★", SideJobLogic.Stars(1600));
        }

        [Test]
        public void SoundIds_Part8AppendedAfterPart6()
        {
            // serialized as ints: older ids must keep their values
            Assert.Less((int)BelowTheCity.Audio.SoundId.CarScrape, (int)BelowTheCity.Audio.SoundId.Gunshot);
            Assert.AreEqual((int)BelowTheCity.Audio.SoundId.CarScrape + 1, (int)BelowTheCity.Audio.SoundId.Gunshot);
        }
    }
}
