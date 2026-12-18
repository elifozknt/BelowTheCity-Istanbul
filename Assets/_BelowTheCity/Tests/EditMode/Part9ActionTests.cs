using BelowTheCity.Combat;
using BelowTheCity.Missions;
using BelowTheCity.UI;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 9: explosions, story encounters, damage direction, enum safety.</summary>
    public class Part9ActionTests
    {
        [Test]
        public void Explosion_FullInsideCoreZeroAtEdge()
        {
            Assert.AreEqual(160f, Explosion.DamageAt(160f, 0f, 7f), 1e-3f);
            Assert.AreEqual(160f, Explosion.DamageAt(160f, 2.1f, 7f), 1e-3f, "inner 30 %");
            Assert.AreEqual(0f, Explosion.DamageAt(160f, 7f, 7f), 1e-3f);
            Assert.AreEqual(0f, Explosion.DamageAt(160f, 20f, 7f), 1e-3f);
            float mid = Explosion.DamageAt(160f, 4.5f, 7f);
            Assert.Greater(mid, 0f);
            Assert.Less(mid, 160f);
            Assert.Greater(Explosion.DamageAt(160f, 3f, 7f), Explosion.DamageAt(160f, 5f, 7f), "falls off with distance");
            Assert.AreEqual(0f, Explosion.DamageAt(160f, 1f, 0f), 1e-3f);
        }

        [Test]
        public void StoryEncounter_LiveOnlyAtItsObjectives()
        {
            var during = new[] { "pier_dropoff", "pier_ambush" };
            Assert.IsTrue(StoryEncounter.ShouldBeLive("m1_last_delivery", "pier_dropoff", "m1_last_delivery", during));
            Assert.IsTrue(StoryEncounter.ShouldBeLive("m1_last_delivery", "pier_ambush", "m1_last_delivery", during));
            Assert.IsFalse(StoryEncounter.ShouldBeLive("m1_last_delivery", "delivery_van", "m1_last_delivery", during));
            Assert.IsFalse(StoryEncounter.ShouldBeLive("m2_unknown_signal", "pier_dropoff", "m1_last_delivery", during));
            Assert.IsFalse(StoryEncounter.ShouldBeLive(null, null, "m1_last_delivery", during));
        }

        [Test]
        public void Straggler_UnreachableWhenNoPathOrOnARoof()
        {
            Assert.IsTrue(StoryEncounter.Reachable(true, 1f));
            Assert.IsFalse(StoryEncounter.Reachable(false, 0f), "no path");
            Assert.IsFalse(StoryEncounter.Reachable(true, 8f), "on a roof above you");
            Assert.IsFalse(StoryEncounter.Reachable(true, -6f), "far below you");
        }

        [Test]
        public void DefeatObjective_MatchesItsGroup()
        {
            var o = new ObjectiveDefinition { type = ObjectiveType.Defeat, targetId = "pier_ambush" };
            Assert.IsTrue(MissionLogic.Matches(o, ObjectiveType.Defeat, "pier_ambush", false));
            Assert.IsFalse(MissionLogic.Matches(o, ObjectiveType.Defeat, "pier_reinforcements", false));
            Assert.IsFalse(MissionLogic.Matches(o, ObjectiveType.ReachLocation, "pier_ambush", false));
            Assert.AreEqual((int)ObjectiveType.PowerNode + 1, (int)ObjectiveType.Defeat, "appended: saved missions keep their values");
        }

        [Test]
        public void DamageIndicator_AnglePointsToTheShooter()
        {
            var cam = Vector3.zero;
            Assert.AreEqual(0f, DamageIndicatorHUD.ScreenAngle(Vector3.forward, cam, new Vector3(0f, 0f, 10f)), 0.5f, "in front");
            Assert.AreEqual(90f, DamageIndicatorHUD.ScreenAngle(Vector3.forward, cam, new Vector3(10f, 0f, 0f)), 0.5f, "right");
            Assert.AreEqual(-90f, DamageIndicatorHUD.ScreenAngle(Vector3.forward, cam, new Vector3(-10f, 3f, 0f)), 0.5f, "left, height ignored");
            Assert.AreEqual(180f, Mathf.Abs(DamageIndicatorHUD.ScreenAngle(Vector3.forward, cam, new Vector3(0f, 0f, -10f))), 0.5f, "behind");
        }

        [Test]
        public void AttackTokens_OnlyTwoShootersAtOnce()
        {
            var owners = new object[NpcGun.MaxShooters];
            var until = new float[NpcGun.MaxShooters];
            object a = "a", b = "b", c = "c";
            Assert.IsTrue(NpcGun.RequestBurst(a, 1f, 0f, owners, until));
            Assert.IsTrue(NpcGun.RequestBurst(b, 1f, 0f, owners, until));
            Assert.IsFalse(NpcGun.RequestBurst(c, 1f, 0.5f, owners, until), "third gunman waits");
            Assert.IsTrue(NpcGun.RequestBurst(a, 1f, 0.5f, owners, until), "a holder may extend its burst");
            Assert.IsTrue(NpcGun.RequestBurst(c, 1f, 1.2f, owners, until), "b's slot expired at t=1");
        }

        [Test]
        public void SoundIds_Part9AppendedAfterPart8()
        {
            Assert.AreEqual((int)BelowTheCity.Audio.SoundId.BulletWhiz + 1, (int)BelowTheCity.Audio.SoundId.Explosion);
        }
    }
}
