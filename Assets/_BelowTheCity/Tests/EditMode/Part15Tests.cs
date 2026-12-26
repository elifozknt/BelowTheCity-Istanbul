using BelowTheCity.Abilities;
using BelowTheCity.Core;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    /// <summary>PART 15: explorer moves and the case of the last night.</summary>
    public sealed class Part15Tests
    {
        [Test]
        public void AirJumpReachesItsHeight()
        {
            float v = ExplorerMoves.JumpSpeed(1.6f, -20f);
            Assert.AreEqual(1.6f, v * v / (2f * 20f), 0.001f);
        }

        [Test]
        public void SlamIsStrongestInTheMiddle()
        {
            Assert.AreEqual(1f, ExplorerMoves.SlamFalloff(0f, 4.5f), 0.001f);
            Assert.Greater(ExplorerMoves.SlamFalloff(1f, 4.5f), ExplorerMoves.SlamFalloff(3f, 4.5f));
            Assert.AreEqual(0f, ExplorerMoves.SlamFalloff(4.5f, 4.5f), 0.001f);
        }

        [Test]
        public void AccusingNeedsEveryClue()
        {
            var data = new WorldStateData();
            for (int i = 1; i < CaseFile.Echoes; i++) data.SetFlag(CaseFile.FlagOf(i), true);
            Assert.IsFalse(CaseFile.CanAccuse(data));
            data.SetFlag(CaseFile.FlagOf(CaseFile.Echoes), true);
            Assert.IsTrue(CaseFile.CanAccuse(data));
            data.SetFlag(CaseFile.SolvedFlag, true);
            Assert.IsFalse(CaseFile.CanAccuse(data), "a closed case cannot be solved twice");
        }

        [Test]
        public void SummaryListsOnlyFoundClues()
        {
            var data = new WorldStateData();
            data.SetFlag(CaseFile.FlagOf(2), true);
            Assert.AreEqual("Dosya 1/5: cep saati", CaseFile.Summary(data));
        }
    }
}
