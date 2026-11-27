using System;
using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    public sealed class SlotSessionTests
    {
        private static SlotSession CreateSession(ISpinSource source, long startingBalance = 1000, int betIndex = 2)
        {
            var config = SlotConfig.CreateDefault();
            return new SlotSession(config, source, new Wallet(startingBalance), betIndex);
        }

        [Test]
        public void DefaultSessionUsesConfiguredBet()
        {
            var session = CreateSession(new ScriptedSpinSource());

            Assert.AreEqual(5, session.BetPerLine);
            Assert.AreEqual(25, session.TotalBet);
            Assert.AreEqual(1000, session.Wallet.Balance);
            Assert.IsTrue(session.CanSpin);
        }

        [Test]
        public void PaidSpinDebitsTotalBetAndRegistersSpin()
        {
            var session = CreateSession(new ScriptedSpinSource(Grids.Empty()));

            var result = session.Spin();

            Assert.IsFalse(result.WasFreeSpin);
            Assert.AreEqual(25, result.BetPaid);
            Assert.AreEqual(0, result.TotalPayout);
            Assert.AreEqual(975, session.Wallet.Balance);
            Assert.AreEqual(1, session.SpinCount);
            Assert.AreEqual(25, session.Wallet.TotalWagered);
        }

        [Test]
        public void LineWinIsCreditedToWallet()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Cherry),
                (1, 0, SlotSymbol.Cherry),
                (2, 0, SlotSymbol.Cherry));

            var session = CreateSession(new ScriptedSpinSource(grid));
            var result = session.Spin();

            Assert.AreEqual(25, result.LinePayout);
            Assert.AreEqual(1000, session.Wallet.Balance); // -25 bet +25 win
            Assert.AreEqual(1, result.LineWins.Count);
        }

        [Test]
        public void ThreeScattersAwardFreeSpinsAndScatterPayout()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Scatter),
                (1, 1, SlotSymbol.Scatter),
                (2, 2, SlotSymbol.Scatter));

            var session = CreateSession(new ScriptedSpinSource(grid));
            var result = session.Spin();

            Assert.AreEqual(3, result.ScatterCount);
            Assert.AreEqual(10, result.FreeSpinsAwarded);
            Assert.AreEqual(2 * 25, result.ScatterPayout);
            Assert.AreEqual(10, session.FreeSpins.Remaining);
            Assert.AreEqual(1025, session.Wallet.Balance); // -25 bet +50 scatter
        }

        [Test]
        public void FreeSpinDoesNotDebitAndAppliesMultiplier()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Cherry),
                (1, 0, SlotSymbol.Cherry),
                (2, 0, SlotSymbol.Cherry));

            var session = CreateSession(new ScriptedSpinSource(grid));
            session.FreeSpins.Add(2);

            var result = session.Spin();

            Assert.IsTrue(result.WasFreeSpin);
            Assert.AreEqual(2, result.Multiplier);
            Assert.AreEqual(0, result.BetPaid);
            Assert.AreEqual(5 * 5 * 2, result.LinePayout);
            Assert.AreEqual(1000 + 50, session.Wallet.Balance);
            Assert.AreEqual(1, session.FreeSpins.Remaining);
            Assert.AreEqual(0, session.Wallet.TotalWagered);
        }

        [Test]
        public void ScattersDuringFreeSpinsRetriggerBonus()
        {
            var grid = Grids.With(
                (0, 0, SlotSymbol.Scatter),
                (1, 1, SlotSymbol.Scatter),
                (2, 2, SlotSymbol.Scatter));

            var session = CreateSession(new ScriptedSpinSource(grid));
            session.FreeSpins.Add(1);

            var result = session.Spin();

            Assert.IsTrue(result.WasFreeSpin);
            Assert.AreEqual(5, result.FreeSpinsAwarded);
            Assert.AreEqual(5, session.FreeSpins.Remaining);
        }

        [Test]
        public void SpinThrowsWhenBalanceIsTooLow()
        {
            var session = CreateSession(new ScriptedSpinSource(Grids.Empty()), startingBalance: 10);

            Assert.IsFalse(session.CanSpin);
            Assert.Throws<InvalidOperationException>(() => session.Spin());
        }

        [Test]
        public void BetLevelsClampAtBounds()
        {
            var session = CreateSession(new ScriptedSpinSource(), betIndex: 0);

            Assert.IsFalse(session.DecreaseBet());
            Assert.AreEqual(1, session.BetPerLine);

            for (int i = 0; i < 20; i++) session.IncreaseBet();

            Assert.AreEqual(session.Config.BetLevels.Count - 1, session.BetIndex);
            Assert.AreEqual(100, session.BetPerLine);
            Assert.AreEqual(500, session.TotalBet);
        }

        [Test]
        public void BonusRoundStaysPlayableWithoutCredits()
        {
            var session = CreateSession(new ScriptedSpinSource(Grids.Empty()), startingBalance: 0);
            session.FreeSpins.Add(1);

            Assert.IsTrue(session.CanSpin);

            var result = session.Spin();

            Assert.IsTrue(result.WasFreeSpin);
            Assert.AreEqual(0, session.Wallet.Balance);
            Assert.IsFalse(session.FreeSpins.IsActive);
        }
    }
}
