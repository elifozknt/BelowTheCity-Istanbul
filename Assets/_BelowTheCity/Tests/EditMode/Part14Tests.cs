using BelowTheCity.Core;
using BelowTheCity.Interaction;
using NUnit.Framework;

namespace BelowTheCity.Tests
{
    /// <summary>PART 14: the rhyme and the four stones in the cistern.</summary>
    public sealed class Part14Tests
    {
        [Test]
        public void RightOrderSolvesTheRiddle()
        {
            int p = 0;
            foreach (var s in new[] { CisternSymbol.Wave, CisternSymbol.Sun, CisternSymbol.Tower, CisternSymbol.Tree }) p = SymbolRiddle.Next(p, s);
            Assert.AreEqual(SymbolRiddle.Length, p);
        }

        [Test]
        public void WrongStoneStartsOver()
        {
            Assert.AreEqual(0, SymbolRiddle.Next(1, CisternSymbol.Tree));
            Assert.AreEqual(1, SymbolRiddle.Next(2, CisternSymbol.Wave), "the first symbol is a new beginning");
            Assert.AreEqual(0, SymbolRiddle.Next(0, CisternSymbol.Sun));
        }

        [Test]
        public void HintShowsOnlyHeardLines()
        {
            var data = new WorldStateData();
            Assert.AreEqual("Tekerleme: ? > ? > ? > ?", SymbolRiddle.Describe(data));
            data.SetFlag(SymbolRiddle.ClueFlag(2), true);
            Assert.AreEqual("Tekerleme: ? > Güneş > ? > ?", SymbolRiddle.Describe(data));
        }
    }
}
