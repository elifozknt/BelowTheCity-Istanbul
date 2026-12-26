using System.Collections.Generic;
using BelowTheCity.Core;
using BelowTheCity.Interaction;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    /// <summary>PART 13: the lost courier side story.</summary>
    public sealed class Part13Tests
    {
        [Test]
        public void EveryRecordingHasItsOwnFlag()
        {
            var flags = new HashSet<string>();
            for (int i = 1; i <= LostCourierRules.TotalLogs; i++) flags.Add(LostCourierRules.FlagOf(i));
            Assert.AreEqual(LostCourierRules.TotalLogs, flags.Count);
        }

        [Test]
        public void SealNeedsAllRecordings()
        {
            var data = new WorldStateData();
            for (int i = 1; i < LostCourierRules.TotalLogs; i++) data.SetFlag(LostCourierRules.FlagOf(i), true);
            Assert.AreEqual(LostCourierRules.TotalLogs - 1, LostCourierRules.FoundCount(data));
            Assert.IsFalse(LostCourierRules.SealReady(data));
            data.SetFlag(LostCourierRules.FlagOf(LostCourierRules.TotalLogs), true);
            Assert.IsTrue(LostCourierRules.SealReady(data));
        }

        [Test]
        public void NoDataMeansNothingFound()
        {
            Assert.AreEqual(0, LostCourierRules.FoundCount(null));
            Assert.IsFalse(LostCourierRules.SealReady(null));
        }
    }
}
