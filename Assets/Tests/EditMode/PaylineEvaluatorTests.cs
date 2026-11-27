using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    public sealed class PaylineEvaluatorTests
    {
        private SlotConfig _config;

        [SetUp]
        public void SetUp() => _config = SlotConfig.CreateDefault();

        [Test]
        public void ResolvesThreeMatchingSymbols()
        {
            bool resolved = PaylineEvaluator.TryResolveLine(
                new[] { SlotSymbol.Cherry, SlotSymbol.Cherry, SlotSymbol.Cherry },
                out var symbol, out bool allWild);

            Assert.IsTrue(resolved);
            Assert.AreEqual(SlotSymbol.Cherry, symbol);
            Assert.IsFalse(allWild);
        }

        [Test]
        public void WildSubstitutesForRegularSymbol()
        {
            bool resolved = PaylineEvaluator.TryResolveLine(
                new[] { SlotSymbol.Wild, SlotSymbol.Seven, SlotSymbol.Wild },
                out var symbol, out bool allWild);

            Assert.IsTrue(resolved);
            Assert.AreEqual(SlotSymbol.Seven, symbol);
            Assert.IsFalse(allWild);
        }

        [Test]
        public void AllWildLinePaysWild()
        {
            bool resolved = PaylineEvaluator.TryResolveLine(
                new[] { SlotSymbol.Wild, SlotSymbol.Wild, SlotSymbol.Wild },
                out var symbol, out bool allWild);

            Assert.IsTrue(resolved);
            Assert.AreEqual(SlotSymbol.Wild, symbol);
            Assert.IsTrue(allWild);
        }

        [Test]
        public void MixedSymbolsDoNotWin()
        {
            bool resolved = PaylineEvaluator.TryResolveLine(
                new[] { SlotSymbol.Cherry, SlotSymbol.Lemon, SlotSymbol.Cherry },
                out _, out _);

            Assert.IsFalse(resolved);
        }

        [Test]
        public void ScatterNeverFormsALineWin()
        {
            bool resolved = PaylineEvaluator.TryResolveLine(
                new[] { SlotSymbol.Scatter, SlotSymbol.Wild, SlotSymbol.Wild },
                out _, out _);

            Assert.IsFalse(resolved);
        }

        [Test]
        public void EvaluatesTopPayline()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Cherry),
                (1, 0, SlotSymbol.Cherry),
                (2, 0, SlotSymbol.Cherry));

            var wins = PaylineEvaluator.Evaluate(grid, _config, betPerLine: 5, multiplier: 1);

            Assert.AreEqual(1, wins.Count);
            Assert.AreEqual(0, wins[0].PaylineIndex);
            Assert.AreEqual(SlotSymbol.Cherry, wins[0].Symbol);
            Assert.AreEqual(5 * 5, wins[0].Amount);
        }

        [Test]
        public void EvaluatesWildLineAtWildPayout()
        {
            var grid = Grids.With(
                (0, 1, SlotSymbol.Wild),
                (1, 1, SlotSymbol.Wild),
                (2, 1, SlotSymbol.Wild));

            var wins = PaylineEvaluator.Evaluate(grid, _config, betPerLine: 5, multiplier: 1);

            Assert.AreEqual(1, wins.Count);
            Assert.AreEqual(1, wins[0].PaylineIndex);
            Assert.AreEqual(250 * 5, wins[0].Amount);
            Assert.IsTrue(wins[0].AllWild);
        }

        [Test]
        public void MultiplierScalesLinePayout()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Seven),
                (1, 0, SlotSymbol.Seven),
                (2, 0, SlotSymbol.Seven));

            var wins = PaylineEvaluator.Evaluate(grid, _config, betPerLine: 2, multiplier: 2);

            Assert.AreEqual(1, wins.Count);
            Assert.AreEqual(75 * 2 * 2, wins[0].Amount);
        }

        [Test]
        public void CountsScattersAnywhere()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Scatter),
                (1, 1, SlotSymbol.Scatter),
                (2, 2, SlotSymbol.Scatter),
                (2, 0, SlotSymbol.Cherry));

            Assert.AreEqual(3, PaylineEvaluator.CountScatters(grid));
        }

        [Test]
        public void GridSizeMismatchThrows()
        {
            Assert.Throws<System.ArgumentException>(() =>
                PaylineEvaluator.Evaluate(new SlotSymbol[8], _config, 1, 1));
        }
    }
}
