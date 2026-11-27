using System;
using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    public sealed class WalletTests
    {
        [Test]
        public void StartsAtStartingBalance()
        {
            var wallet = new Wallet(1000);
            Assert.AreEqual(1000, wallet.Balance);
            Assert.AreEqual(0, wallet.TotalWagered);
            Assert.AreEqual(0, wallet.TotalWon);
        }

        [Test]
        public void DebitReducesBalanceAndTracksWagered()
        {
            var wallet = new Wallet(1000);

            Assert.IsTrue(wallet.TryDebit(25));
            Assert.AreEqual(975, wallet.Balance);
            Assert.AreEqual(25, wallet.TotalWagered);
        }

        [Test]
        public void DebitFailsWhenInsufficient()
        {
            var wallet = new Wallet(10);

            Assert.IsFalse(wallet.TryDebit(25));
            Assert.AreEqual(10, wallet.Balance);
            Assert.AreEqual(0, wallet.TotalWagered);
        }

        [Test]
        public void CreditAddsToBalanceAndWinnings()
        {
            var wallet = new Wallet(100);
            wallet.Credit(40);

            Assert.AreEqual(140, wallet.Balance);
            Assert.AreEqual(40, wallet.TotalWon);
        }

        [Test]
        public void CanAffordChecksBalance()
        {
            var wallet = new Wallet(50);

            Assert.IsTrue(wallet.CanAfford(50));
            Assert.IsFalse(wallet.CanAfford(51));
            Assert.IsFalse(wallet.CanAfford(-1));
        }

        [Test]
        public void NegativeAmountsThrow()
        {
            var wallet = new Wallet(100);

            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TryDebit(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Credit(-1));
        }
    }
}
