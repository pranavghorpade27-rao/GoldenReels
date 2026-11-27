using System;

namespace SlotGame.Core
{
    /// <summary>Tracks the player's credits and lifetime wagering statistics.</summary>
    public sealed class Wallet
    {
        public Wallet(long startingBalance)
        {
            if (startingBalance < 0) throw new ArgumentOutOfRangeException(nameof(startingBalance));
            Balance = startingBalance;
        }

        public long Balance { get; private set; }
        public long TotalWagered { get; private set; }
        public long TotalWon { get; private set; }
        public long SpinCount { get; private set; }

        public bool CanAfford(long amount) => amount >= 0 && Balance >= amount;

        public bool TryDebit(long amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (Balance < amount) return false;

            Balance -= amount;
            TotalWagered += amount;
            return true;
        }

        public void Credit(long amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
            TotalWon += amount;
        }

        public void RegisterSpin() => SpinCount++;

        public void TopUp(long amount) => Credit(amount);
    }
}
