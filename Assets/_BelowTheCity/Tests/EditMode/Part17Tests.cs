using BelowTheCity.Story;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    public sealed class Part17Tests
    {
        [Test]
        public void DragonTuneStartsInTheAirOnly()
        {
            Assert.IsFalse(DragonMusic.ShouldPlay(false, true, true, 0f, 1.5f), "sitting on the ground");
            Assert.IsTrue(DragonMusic.ShouldPlay(false, true, false, 0f, 1.5f), "in the air");
            Assert.IsFalse(DragonMusic.ShouldPlay(true, false, false, 0f, 1.5f), "not riding");
        }

        [Test]
        public void DragonTuneSurvivesAShortTouchDown()
        {
            Assert.IsTrue(DragonMusic.ShouldPlay(true, true, true, 0.5f, 1.5f));
            Assert.IsFalse(DragonMusic.ShouldPlay(true, true, true, 2f, 1.5f));
        }
    }
}
