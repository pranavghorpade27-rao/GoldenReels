using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    public sealed class SpinEngineTests
    {
        [Test]
        public void SameSeedProducesIdenticalGrids()
        {
            var config = SlotConfig.CreateDefault();
            var first = new SpinEngine(config, 12345);
            var second = new SpinEngine(config, 12345);

            for (int spin = 0; spin < 100; spin++)
            {
                CollectionAssert.AreEqual(first.GenerateGrid(), second.GenerateGrid());
            }
        }

        [Test]
        public void GeneratedGridHasCorrectSizeAndValidSymbols()
        {
            var config = SlotConfig.CreateDefault();
            var engine = new SpinEngine(config, 7);

            for (int spin = 0; spin < 500; spin++)
            {
                var grid = engine.GenerateGrid();
                Assert.AreEqual(config.ReelCount * config.RowCount, grid.Length);

                foreach (var symbol in grid)
                {
                    Assert.That((int)symbol, Is.InRange(0, SlotConfig.SymbolCount - 1));
                }
            }
        }

        [Test]
        public void HigherWeightSymbolAppearsMoreOften()
        {
            var config = SlotConfig.CreateDefault();
            var engine = new SpinEngine(config, 99);

            int cherries = 0;
            int wilds = 0;

            for (int i = 0; i < 5000; i++)
            {
                var symbol = engine.NextSymbol();
                if (symbol == SlotSymbol.Cherry) cherries++;
                else if (symbol == SlotSymbol.Wild) wilds++;
            }

            Assert.Greater(cherries, wilds);
        }
    }
}
