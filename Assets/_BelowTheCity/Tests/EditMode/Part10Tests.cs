using BelowTheCity.Abilities;
using BelowTheCity.Player;
using BelowTheCity.UI;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 10: crates, armor, dodge, reel, minimap maths.</summary>
    public class Part10Tests
    {
        [Test]
        public void CrateRoll_RarityBandsAndRifleRules()
        {
            Assert.AreEqual(Rarity.Common, CrateRewards.Roll(0.1f, 0.5f, false, false).rarity);
            Assert.AreEqual(Rarity.Rare, CrateRewards.Roll(0.7f, 0.5f, false, false).rarity);
            Assert.AreEqual(Rarity.Legendary, CrateRewards.Roll(0.95f, 0.5f, false, false).rarity);
            Assert.AreEqual(RewardKind.Rifle, CrateRewards.Roll(0.95f, 0.99f, true, false).kind, "first legendary = rifle");
            for (float i = 0f; i < 1f; i += 0.05f)
                Assert.AreNotEqual(RewardKind.Rifle, CrateRewards.Roll(0.95f, i, true, true).kind, "never a second rifle");
            foreach (var r in CrateRewards.Table) Assert.IsFalse(string.IsNullOrEmpty(r.name));
        }

        [Test]
        public void CrateRoll_EveryRarityHasRewards()
        {
            foreach (Rarity r in System.Enum.GetValues(typeof(Rarity)))
            {
                int n = 0;
                foreach (var c in CrateRewards.Table) if (c.rarity == r) n++;
                Assert.Greater(n, 1, r.ToString());
            }
        }

        [Test]
        public void Armor_Takes70PercentUntilGone()
        {
            float armor = 50f;
            Assert.AreEqual(50f, PlayerHealth.AbsorbWithArmor(100f, ref armor), 1e-3f, "would absorb 70 but only 50 armor is left");
            Assert.AreEqual(0f, armor, 1e-3f);
            armor = 100f;
            Assert.AreEqual(6f, PlayerHealth.AbsorbWithArmor(20f, ref armor), 1e-3f);
            Assert.AreEqual(86f, armor, 1e-3f);
            armor = 0f;
            Assert.AreEqual(20f, PlayerHealth.AbsorbWithArmor(20f, ref armor), 1e-3f);
        }

        [Test]
        public void DodgeCurve_CoversTheFullDistance()
        {
            float sum = 0f;
            const int steps = 1000;
            for (int i = 0; i < steps; i++) sum += PlayerAbilities.DodgeCurve((i + 0.5f) / steps) / steps;
            Assert.AreEqual(1f, sum, 0.01f);
            Assert.Greater(PlayerAbilities.DodgeCurve(0f), PlayerAbilities.DodgeCurve(1f), "fast start, soft end");
        }

        [Test]
        public void ReelEase_MonotoneAndEndsExactly()
        {
            Assert.AreEqual(0f, CrateRewardUI.Ease(0f), 1e-5f);
            Assert.AreEqual(1f, CrateRewardUI.Ease(1f), 1e-5f);
            float prev = 0f;
            for (float u = 0.05f; u <= 1f; u += 0.05f) { float e = CrateRewardUI.Ease(u); Assert.GreaterOrEqual(e, prev); prev = e; }
            Assert.Greater(CrateRewardUI.Ease(0.5f), 0.9f, "most of the travel happens early, the end is slow");
        }

        [Test]
        public void MinimapUv_WindowInsideBakedArea()
        {
            var area = new Rect(-100f, -100f, 200f, 200f);
            var uv = MinimapController.UvFor(area, Vector2.zero, 50f);
            Assert.AreEqual(0.25f, uv.x, 1e-4f);
            Assert.AreEqual(0.25f, uv.y, 1e-4f);
            Assert.AreEqual(0.5f, uv.width, 1e-4f);
            var uv2 = MinimapController.UvFor(area, new Vector2(100f, -100f), 10f);
            Assert.AreEqual(0.95f, uv2.x, 1e-4f);
            Assert.AreEqual(-0.05f, uv2.y, 1e-4f);
        }

        [Test]
        public void DroneChase_WaitsWhenFarRunsWhenClose()
        {
            float Speed(float d) => BelowTheCity.Combat.SignalDrone.ChaseSpeed(d, 28f, 70f, 3f, 11f, 15f);
            Assert.AreEqual(3f, Speed(90f), 1e-4f, "far behind: it waits for you");
            Assert.AreEqual(15f, Speed(10f), 1e-4f, "close: it runs");
            float mid = Speed(40f);
            Assert.Greater(mid, 11f - 1e-3f);
            Assert.Less(mid, 15f);
            Assert.GreaterOrEqual(Speed(30f), Speed(45f), "closer = faster");
        }

        [Test]
        public void Pursuer_MatchesSpeedInsteadOfRamming()
        {
            Assert.AreEqual(16f, BelowTheCity.Combat.PursuerCar.FollowSpeed(60f, 9f, 10f, 16f), 1e-4f, "far away: full speed");
            Assert.AreEqual(10f, BelowTheCity.Combat.PursuerCar.FollowSpeed(9f, 9f, 10f, 16f), 1e-4f, "in place: same speed as the courier");
            Assert.AreEqual(0f, BelowTheCity.Combat.PursuerCar.FollowSpeed(5f, 9f, 0f, 16f), 1e-4f, "too close to a parked courier: stop");
        }

        [Test]
        public void VehicleCamera_SwingsBackOnlyWhenIdleAndMoving()
        {
            Assert.AreEqual(90f, BelowTheCity.CameraSystem.VehicleCameraLook.Recenter(90f, 0.5f, 10f, 1.5f, 3f, 5f), 1e-4f);
            Assert.AreEqual(90f, BelowTheCity.CameraSystem.VehicleCameraLook.Recenter(90f, 5f, 0f, 1.5f, 3f, 5f), 1e-4f);
            Assert.AreEqual(85f, BelowTheCity.CameraSystem.VehicleCameraLook.Recenter(90f, 5f, 10f, 1.5f, 3f, 5f), 1e-4f);
        }

        [Test]
        public void Pursuer_WaitsParkedUntilCourierComes()
        {
            Assert.IsFalse(BelowTheCity.Combat.PursuerCar.ShouldEngage(false, 120f, 65f, true, false));
            Assert.IsTrue(BelowTheCity.Combat.PursuerCar.ShouldEngage(false, 60f, 65f, true, false));
            Assert.IsFalse(BelowTheCity.Combat.PursuerCar.ShouldEngage(false, 40f, 65f, false, false), "on foot it waits until closer");
            Assert.IsTrue(BelowTheCity.Combat.PursuerCar.ShouldEngage(false, 200f, 65f, false, true), "shot at: it comes");
            Assert.IsTrue(BelowTheCity.Combat.PursuerCar.ShouldEngage(true, 999f, 65f, false, false));
        }

        [Test]
        public void MinimapToMap_RotatesWithTheCamera()
        {
            // camera facing +Z: a point ahead is up
            Assert.AreEqual(1f, MinimapController.ToMap(new Vector3(0f, 0f, 50f), 0f, 50f).y, 1e-4f);
            // camera facing +X (yaw 90): a point at +X is up, a point at +Z is left
            Assert.AreEqual(1f, MinimapController.ToMap(new Vector3(50f, 0f, 0f), 90f, 50f).y, 1e-4f);
            Assert.AreEqual(-1f, MinimapController.ToMap(new Vector3(0f, 0f, 50f), 90f, 50f).x, 1e-4f);
        }
    }
}
