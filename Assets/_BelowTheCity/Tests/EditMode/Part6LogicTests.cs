using BelowTheCity.Audio;
using BelowTheCity.Vehicles;
using BelowTheCity.World;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 6: crash damage, flip recovery, crash sounds, bridge geometry, bridge light show.</summary>
    public class VehicleDamageTests
    {
        [Test]
        public void ImpactStrength_IsZeroAtMinAndOneAtMax()
        {
            Assert.AreEqual(0f, VehicleDamage.ImpactStrength(3.5f, 3.5f, 24f), 1e-5f);
            Assert.AreEqual(1f, VehicleDamage.ImpactStrength(24f, 3.5f, 24f), 1e-5f);
            Assert.AreEqual(1f, VehicleDamage.ImpactStrength(60f, 3.5f, 24f), 1e-5f);
            Assert.AreEqual(0f, VehicleDamage.ImpactStrength(1f, 3.5f, 24f), 1e-5f);
            Assert.AreEqual(0.5f, VehicleDamage.ImpactStrength(13.75f, 3.5f, 24f), 1e-4f);
        }

        [Test]
        public void Health_DropsMoreForHarderHits_AndNeverBelowZero()
        {
            float soft = VehicleDamage.HealthAfter(1f, 0.1f, 0.3f);
            float hard = VehicleDamage.HealthAfter(1f, 1f, 0.3f);
            Assert.Less(hard, soft);
            Assert.AreEqual(0.7f, hard, 1e-5f);
            float h = 1f;
            for (int i = 0; i < 20; i++) h = VehicleDamage.HealthAfter(h, 1f, 0.3f);
            Assert.AreEqual(0f, h, 1e-6f);
        }

        [Test]
        public void PowerScale_FullWhenHealthy_ReducedWhenWrecked()
        {
            Assert.AreEqual(1f, VehicleDamage.PowerScaleFor(1f, 0.55f), 1e-5f);
            Assert.AreEqual(0.55f, VehicleDamage.PowerScaleFor(0f, 0.55f), 1e-5f);
        }

        [Test]
        public void Dent_MovesOnlyNearbyVertices_InwardAndCapped()
        {
            var original = new[] { new Vector3(1f, 0.5f, 2f), new Vector3(1f, 0.5f, 2.3f), new Vector3(-1f, 0.5f, -2f) };
            var verts = (Vector3[])original.Clone();
            Vector3 hit = new Vector3(1f, 0.5f, 2f);
            Vector3 dir = VehicleDamage.InwardDirection(hit, Vector3.zero);
            Assert.Less(dir.x, 0f);
            Assert.Less(dir.z, 0f);

            int moved = VehicleDamage.Dent(verts, original, hit, dir, 0.75f, 0.14f, 0.22f);
            Assert.AreEqual(2, moved);
            Assert.AreEqual(original[2], verts[2]);                      // far vertex untouched
            Assert.Less(verts[0].x, original[0].x);                        // pushed inward
            Assert.Greater((verts[0] - original[0]).magnitude, (verts[1] - original[1]).magnitude); // falloff

            for (int i = 0; i < 50; i++) VehicleDamage.Dent(verts, original, hit, dir, 0.75f, 0.14f, 0.22f);
            Assert.LessOrEqual((verts[0] - original[0]).magnitude, 0.22f + 1e-4f);   // never crushed further than the cap
        }

        [Test]
        public void Dent_SplitVerticesAtTheSamePosition_StayTogether()
        {
            var original = new[] { new Vector3(0.9f, 0.6f, 2.1f), new Vector3(0.9f, 0.6f, 2.1f) };   // hard-edge duplicate
            var verts = (Vector3[])original.Clone();
            VehicleDamage.Dent(verts, original, new Vector3(1f, 0.6f, 2.2f), Vector3.left, 0.75f, 0.14f, 0.22f);
            Assert.AreEqual(verts[0], verts[1]);
        }

        [Test]
        public void CrashSound_LightBumpOrFullCrash()
        {
            Assert.AreEqual(SoundId.CarBump, VehicleImpactFeedback.SoundFor(0.1f, 0.3f));
            Assert.AreEqual(SoundId.CarCrash, VehicleImpactFeedback.SoundFor(0.8f, 0.3f));
        }
    }

    public class FlipRecoveryTests
    {
        [Test]
        public void Tipped_WhenOnTheSideOrRoof()
        {
            Assert.IsFalse(VehicleFlipRecovery.IsTipped(1f, 0.35f));
            Assert.IsTrue(VehicleFlipRecovery.IsTipped(0f, 0.35f));     // on its side
            Assert.IsTrue(VehicleFlipRecovery.IsTipped(-1f, 0.35f));    // on its roof
        }

        [Test]
        public void StuckTimer_AccumulatesAndResets()
        {
            float t = 0f;
            for (int i = 0; i < 10; i++) t = VehicleFlipRecovery.NextStuckTime(t, true, 0.02f);
            Assert.AreEqual(0.2f, t, 1e-4f);
            Assert.AreEqual(0f, VehicleFlipRecovery.NextStuckTime(t, false, 0.02f));
        }

        [Test]
        public void ManualReset_NotAllowedWhileDrivingFastOnTheWheels()
        {
            Assert.IsFalse(VehicleFlipRecovery.CanManualReset(1f, 20f, 0.35f, 4f));
            Assert.IsTrue(VehicleFlipRecovery.CanManualReset(-0.9f, 3f, 0.35f, 4f));   // upside down
            Assert.IsTrue(VehicleFlipRecovery.CanManualReset(0.99f, 0.1f, 0.35f, 4f)); // wedged, not moving
            Assert.IsTrue(VehicleFlipRecovery.CanManualReset(0.8f, 2f, 0.35f, 4f));    // tilted on a kerb, crawling
        }

        [Test]
        public void Upright_KeepsHeading_RemovesRollAndPitch()
        {
            var upsideDown = Quaternion.Euler(0f, 90f, 180f);
            var fixedRot = VehicleFlipRecovery.UprightRotation(upsideDown);
            Vector3 up = fixedRot * Vector3.up, fwd = fixedRot * Vector3.forward;
            Assert.AreEqual(1f, up.y, 1e-4f);
            Assert.AreEqual(1f, fwd.x, 1e-3f);                            // still heading east

            var noseDown = Quaternion.Euler(90f, 0f, 0f);                    // standing on its bumper
            var r2 = VehicleFlipRecovery.UprightRotation(noseDown);
            Assert.AreEqual(1f, (r2 * Vector3.up).y, 1e-4f);
        }
    }

    public class BridgeTests
    {
        [Test]
        public void Deck_StartsAtThePromenade_ReachesTheSpan_AndLandsInAsia()
        {
            Assert.AreEqual(0.15f, BridgeGeometry.DeckY(BridgeGeometry.RampStartZ), 1e-4f);
            Assert.AreEqual(BridgeGeometry.DeckHeight, BridgeGeometry.DeckY(375f), 1e-4f);
            Assert.AreEqual(0.02f, BridgeGeometry.DeckY(BridgeGeometry.RampEndZ), 1e-4f);
        }

        [Test]
        public void Ramps_AreDrivable_NoStepAndGradeUnder15Percent()
        {
            float prev = BridgeGeometry.DeckY(0f);
            for (float z = 0.5f; z <= 760f; z += 0.5f)
            {
                float y = BridgeGeometry.DeckY(z);
                Assert.LessOrEqual(Mathf.Abs(y - prev) / 0.5f, 0.15f, $"grade at z={z}");
                prev = y;
            }
        }

        [Test]
        public void Cable_HangsAboveTheDeck_AndMeetsTheTowerTops()
        {
            for (float z = 160f; z <= 590f; z += 5f)
                Assert.Greater(BridgeGeometry.CableY(z), BridgeGeometry.DeckY(z), $"z={z}");
            Assert.AreEqual(BridgeGeometry.TowerTop - 1f, BridgeGeometry.CableY(BridgeGeometry.TowerZA), 1e-3f);
            Assert.AreEqual(BridgeGeometry.TowerTop - 1f, BridgeGeometry.CableY(BridgeGeometry.TowerZB), 1e-3f);
            float mid = (BridgeGeometry.TowerZA + BridgeGeometry.TowerZB) * 0.5f;
            Assert.Greater(BridgeGeometry.CableY(mid), BridgeGeometry.DeckHeight + 2f);   // clears trucks and the courier
        }

        [Test]
        public void LightShow_UsesIntensityAndBreathes()
        {
            Color a = BridgeLightShow.Evaluate(null, 0f, 24f, 3f, 0f);
            Assert.AreEqual(3f, a.r, 1e-4f);                                 // no pulse: full intensity (white without a gradient)
            float lo = float.MaxValue, hi = 0f;
            for (float t = 0f; t < 5f; t += 0.05f)
            {
                float v = BridgeLightShow.Evaluate(null, t, 24f, 3f, 0.4f).r;
                lo = Mathf.Min(lo, v); hi = Mathf.Max(hi, v);
            }
            Assert.Greater(hi - lo, 0.5f);
            Assert.LessOrEqual(hi, 3f + 1e-4f);
        }
    }
}
