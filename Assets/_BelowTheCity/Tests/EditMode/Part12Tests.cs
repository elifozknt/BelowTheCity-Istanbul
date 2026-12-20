using BelowTheCity.Combat;
using BelowTheCity.Energy;
using BelowTheCity.World;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 12: shooting from the driver's seat, Mender progress text.</summary>
    public sealed class Part12Tests
    {
        [Test]
        public void DriveBy_UsesTheWindowFacingTheTarget()
        {
            Assert.IsTrue(DriveBy.UseRightSide(false, new Vector3(10f, 0f, 1f)));
            Assert.IsFalse(DriveBy.UseRightSide(true, new Vector3(-10f, 0f, 1f)));
            Assert.IsFalse(DriveBy.UseRightSide(false, new Vector3(0f, 0f, 20f)), "straight ahead: driver's window");
        }

        [Test]
        public void DriveBy_ArmDoesNotFlipAtTheBorder()
        {
            var border = Quaternion.Euler(0f, 22f, 0f) * Vector3.forward * 20f;
            Assert.IsFalse(DriveBy.UseRightSide(false, border));
            Assert.IsTrue(DriveBy.UseRightSide(true, border));
        }

        [Test]
        public void Lift_WaitsForThePlayer()
        {
            Assert.IsFalse(MovingPlatform.ShouldLeave(false, false));
            Assert.IsTrue(MovingPlatform.ShouldLeave(true, false));
            Assert.IsTrue(MovingPlatform.ShouldLeave(false, true));
        }

        [Test]
        public void RepairText_ChangesInTenPercentSteps()
        {
            Assert.AreEqual(EnergyLineGuide.RepairText(0.41f), EnergyLineGuide.RepairText(0.49f));
            StringAssert.Contains("%40", EnergyLineGuide.RepairText(0.45f));
        }
    }
}
