using System;
using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>
    /// A payline describes which row is evaluated on each reel.
    /// For a 3x3 machine a payline holds three row indexes (0 = top).
    /// </summary>
    public sealed class Payline
    {
        private readonly int[] _rows;

        public Payline(params int[] rows)
        {
            if (rows == null || rows.Length == 0)
            {
                throw new ArgumentException("A payline must contain at least one row.", nameof(rows));
            }

            _rows = (int[])rows.Clone();
            for (int i = 0; i < _rows.Length; i++)
            {
                if (_rows[i] < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(rows), "Payline rows cannot be negative.");
                }
            }
        }

        public int ReelCount => _rows.Length;

        public int this[int reel] => _rows[reel];

        public IReadOnlyList<int> Rows => _rows;

        public override string ToString() => string.Join("-", _rows);
    }
}
