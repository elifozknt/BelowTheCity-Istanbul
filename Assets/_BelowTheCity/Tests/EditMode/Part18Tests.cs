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
        [TestCase(2.9f, true)]
        [TestCase(4f, false)]    // rests
        [TestCase(8.5f, true)]   // second call
        [TestCase(12f, false)]
        [TestCase(17f, false)]   // silent for good
        [TestCase(500f, false)]
        public void TheBellRingsTwiceThenStaysSilent(float seconds, bool sounds) => Assert.AreEqual(sounds, PhoneBooth.BellSounds(seconds));
    }
}
