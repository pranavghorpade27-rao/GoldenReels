using System;
using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    public sealed class SlotConfigTests
    {
        [Test]
        public void DefaultConfigMatchesDesign()
        {
            var config = SlotConfig.CreateDefault();

            Assert.AreEqual(3, config.ReelCount);
            Assert.AreEqual(3, config.RowCount);
            Assert.AreEqual(5, config.Paylines.Count);
            Assert.AreEqual(SlotConfig.SymbolCount, config.SymbolWeights.Count);
            Assert.AreEqual(SlotConfig.SymbolCount, config.LinePayouts.Count);
            Assert.AreEqual(10, config.FreeSpinsAwarded);
            Assert.AreEqual(2, config.FreeSpinMultiplier);
            Assert.AreEqual(3, config.MinScattersForFreeSpins);
        }

        [Test]
        public void PaylinesFitInsideGrid()
        {
            var config = SlotConfig.CreateDefault();

            foreach (var line in config.Paylines)
            {
                Assert.AreEqual(config.ReelCount, line.ReelCount);
                for (int reel = 0; reel < line.ReelCount; reel++)
                {
                    Assert.That(line[reel], Is.InRange(0, config.RowCount - 1));
                }
            }
        }

        [Test]
        public void BetLevelsAreStrictlyIncreasing()
        {
            var config = SlotConfig.CreateDefault();

            for (int i = 1; i < config.BetLevels.Count; i++)
            {
                Assert.Greater(config.BetLevels[i], config.BetLevels[i - 1]);
            }
        }

        [Test]
        public void RejectsPaylineOutsideGrid()
        {
            Assert.Throws<ArgumentException>(() => Build(new[] { new Payline(0, 0, 3) }));
        }

        [Test]
        public void RejectsPaylineWithWrongReelCount()
        {
            Assert.Throws<ArgumentException>(() => Build(new[] { new Payline(0, 0) }));
        }

        [Test]
        public void RejectsInvalidBetIndex()
        {
            var config = SlotConfig.CreateDefault();
            Assert.Throws<ArgumentOutOfRangeException>(() => new SlotSession(
                config, new SpinEngine(config, 1), new Wallet(100), config.BetLevels.Count));
        }

        private static SlotConfig Build(Payline[] paylines)
        {
            return new SlotConfig(
                3,
                3,
                paylines,
                new[] { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
                new long[] { 1, 1, 1, 1, 1, 1, 1, 1, 0 },
                new long[] { 0, 0, 0, 1 },
                new long[] { 1, 2 },
                100,
                0,
                10,
                5,
                2,
                3);
        }
    }
}
