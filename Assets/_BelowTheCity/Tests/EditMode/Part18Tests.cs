using BelowTheCity.Story;
using BelowTheCity.UI;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    public class TurkishTextTests
    {
        [TestCase("Makinelerin Altında", "MAKİNELERİN ALTINDA")]
        [TestCase("Şehri Uyandır", "ŞEHRİ UYANDIR")]
        [TestCase("Station Zero", "STATION ZERO")]
        [TestCase("", "")]
        public void CapitalLettersAreTurkish(string text, string expected) => Assert.AreEqual(expected, TurkishText.Upper(text));
    }

    public class PhoneBellTests
    {
        [TestCase(-1f, false)]   // nobody calls
        [TestCase(0f, true)]
        [TestCase(5f, true)]
        [TestCase(7f, false)]    // rests
        [TestCase(14f, true)]    // second call
        [TestCase(45f, false)]   // after three calls the long rest
        [TestCase(68f, true)]
        public void TheBellRestsBetweenCalls(float seconds, bool sounds) => Assert.AreEqual(sounds, PhoneBooth.BellSounds(seconds));
    }
}
