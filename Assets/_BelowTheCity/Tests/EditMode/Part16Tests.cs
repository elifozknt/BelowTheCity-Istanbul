using BelowTheCity.Core;
using BelowTheCity.Story;
using BelowTheCity.World;
using NUnit.Framework;
using UnityEngine;

namespace BelowTheCity.Tests
{
    /// <summary>PART 16: districts, phones, torch, dragon.</summary>
    public sealed class Part16Tests
    {
        private static WorldStateData Dark()
        {
            var d = new WorldStateData();
            d.SetFlag(WorldFlags.PackageDelivered, true);
            return d;
        }

        [Test]
        public void RingHintSaysWhereToFly()
        {
            Assert.AreEqual("ÖNÜNDE", DragonQuest.Side(new Vector3(2f, 0f, 50f)));
            Assert.AreEqual("SAĞDA", DragonQuest.Side(new Vector3(50f, 0f, 20f)));
            Assert.AreEqual("SOLDA", DragonQuest.Side(new Vector3(-50f, 0f, 20f)));
            Assert.AreEqual("ARKANDA", DragonQuest.Side(new Vector3(0f, 0f, -50f)));
            Assert.AreEqual("YUKARIDA", DragonQuest.Side(new Vector3(0f, 20f, 40f)));
        }

        [Test]
        public void TorchIsWeakOnNearWallsAndFullInTheDistance()
        {
            Assert.Less(Flashlight.Dim(1f), 0.1f);
            Assert.Less(Flashlight.Dim(3f), Flashlight.Dim(6f));
            Assert.AreEqual(1f, Flashlight.Dim(30f), 0.001f);
        }

        [Test]
        public void PlacesBelongToTheRightDistrict()
        {
            Assert.AreEqual(CityDistrict.Taksim, CityDistricts.Of(new Vector3(40f, 0f, -76f)));
            Assert.AreEqual(CityDistrict.Galata, CityDistricts.Of(new Vector3(-25f, 0f, -9f)));
            Assert.AreEqual(CityDistrict.Karakoy, CityDistricts.Of(new Vector3(-20f, 0f, 35f)));
        }

        [Test]
        public void GeneratorLightsOnlyItsDistrict()
        {
            var d = Dark();
            d.SetFlag(CityDistricts.FlagOf(CityDistrict.Galata), true);
            Assert.IsTrue(CityDistricts.IsPowered(d, new Vector3(-25f, 0f, -9f)));
            Assert.IsFalse(CityDistricts.IsPowered(d, new Vector3(40f, 0f, -76f)));
            Assert.AreEqual(1, CityDistricts.Running(d));
        }

        [Test]
        public void PhoneRingsOnceAndOnlyWhenItsTimeHasCome()
        {
            var light = new WorldStateData();
            var dark = Dark();
            Assert.IsFalse(PhoneBooth.ShouldRing(light, WorldCondition.Blackout, 0, 2));
            Assert.IsTrue(PhoneBooth.ShouldRing(dark, WorldCondition.Blackout, 0, 2));
            Assert.IsFalse(PhoneBooth.ShouldRing(dark, WorldCondition.Blackout, 3, 3), "needs the generators");
            dark.SetFlag(PhoneBooth.FlagOf(2), true);
            Assert.IsFalse(PhoneBooth.ShouldRing(dark, WorldCondition.Blackout, 0, 2), "answered");
        }

        [Test]
        public void TorchReadsOnlyInsideItsCone()
        {
            Assert.IsTrue(Flashlight.InCone(Vector3.zero, Vector3.forward, new Vector3(0.5f, 0f, 5f), 10f, 25f));
            Assert.IsFalse(Flashlight.InCone(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 12f), 10f, 25f), "too far");
            Assert.IsFalse(Flashlight.InCone(Vector3.zero, Vector3.forward, new Vector3(5f, 0f, 1f), 10f, 25f), "beside the beam");
        }

        [Test]
        public void FastDragonNeverSkipsARing()
        {
            Assert.IsTrue(DragonQuest.Passes(new Vector3(0f, 0f, -20f), new Vector3(2f, 0f, 20f), Vector3.zero, 5f));
            Assert.IsFalse(DragonQuest.Passes(new Vector3(9f, 0f, -20f), new Vector3(9f, 0f, 20f), Vector3.zero, 5f));
            Assert.IsFalse(DragonQuest.Passes(new Vector3(0f, 0f, -20f), new Vector3(0f, 0f, -10f), Vector3.zero, 5f), "not there yet");
        }

        [Test]
        public void DragonSpeedFollowsTheKeys()
        {
            Assert.AreEqual(15f, DragonMount.TargetSpeed(0f, false, 15f, 27f, 40f));
            Assert.AreEqual(27f, DragonMount.TargetSpeed(1f, false, 15f, 27f, 40f));
            Assert.AreEqual(40f, DragonMount.TargetSpeed(1f, true, 15f, 27f, 40f));
            Assert.AreEqual(0f, DragonMount.TargetSpeed(-1f, true, 15f, 27f, 40f));
        }

        [Test]
        public void TraceJumpStartsAndEndsOnTheRoofs()
        {
            Vector3 a = new Vector3(0f, 5f, 0f), b = new Vector3(12f, 7f, 0f);
            Assert.AreEqual(5f, KeremTrace.Arc(a, b, 0f, 2f).y, 0.001f);
            Assert.AreEqual(8f, KeremTrace.Arc(a, b, 0.5f, 2f).y, 0.001f);
            Assert.AreEqual(7f, KeremTrace.Arc(a, b, 1f, 2f).y, 0.001f);
        }
    }
}
