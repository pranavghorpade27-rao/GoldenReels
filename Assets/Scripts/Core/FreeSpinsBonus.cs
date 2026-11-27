using System;

namespace SlotGame.Core
{
    /// <summary>Tracks the remaining free spins in the current bonus round.</summary>
    public sealed class FreeSpinsBonus
    {
        public int Remaining { get; private set; }
        public int TotalAwarded { get; private set; }
        public bool IsActive => Remaining > 0;

        public void Add(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            Remaining += count;
            TotalAwarded += count;
        }

        public bool TryConsume()
        {
            if (Remaining <= 0) return false;
            Remaining--;
            return true;
        }

        public void Clear() => Remaining = 0;
    }
}
