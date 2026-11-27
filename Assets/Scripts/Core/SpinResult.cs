using System;
using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>A single winning payline produced by one spin.</summary>
    public readonly struct LineWin
    {
        public LineWin(int paylineIndex, SlotSymbol symbol, long amount, bool allWild)
        {
            PaylineIndex = paylineIndex;
            Symbol = symbol;
            Amount = amount;
            AllWild = allWild;
        }

        public int PaylineIndex { get; }
        public SlotSymbol Symbol { get; }
        public long Amount { get; }
        public bool AllWild { get; }
    }

    /// <summary>Immutable outcome of a single spin, produced before any animation plays.</summary>
    public sealed class SpinResult
    {
        public SpinResult(
            SlotSymbol[] grid,
            int rowCount,
            IReadOnlyList<LineWin> lineWins,
            int scatterCount,
            long linePayout,
            long scatterPayout,
            bool wasFreeSpin,
            int multiplier,
            int freeSpinsAwarded,
            long betPaid)
        {
            Grid = grid ?? throw new ArgumentNullException(nameof(grid));
            RowCount = rowCount;
            LineWins = lineWins ?? throw new ArgumentNullException(nameof(lineWins));
            ScatterCount = scatterCount;
            LinePayout = linePayout;
            ScatterPayout = scatterPayout;
            WasFreeSpin = wasFreeSpin;
            Multiplier = multiplier;
            FreeSpinsAwarded = freeSpinsAwarded;
            BetPaid = betPaid;
        }

        /// <summary>Reel-major grid: index = reel * RowCount + row.</summary>
        public SlotSymbol[] Grid { get; }

        public int RowCount { get; }
        public IReadOnlyList<LineWin> LineWins { get; }
        public int ScatterCount { get; }
        public long LinePayout { get; }
        public long ScatterPayout { get; }
        public long TotalPayout => LinePayout + ScatterPayout;
        public long NetAmount => TotalPayout - BetPaid;
        public bool WasFreeSpin { get; }
        public int Multiplier { get; }
        public int FreeSpinsAwarded { get; }
        public long BetPaid { get; }

        public SlotSymbol this[int reel, int row] => Grid[reel * RowCount + row];

        public SlotSymbol[] GetColumn(int reel)
        {
            if (reel < 0 || reel >= Grid.Length / RowCount) throw new ArgumentOutOfRangeException(nameof(reel));

            var column = new SlotSymbol[RowCount];
            for (int row = 0; row < RowCount; row++)
            {
                column[row] = Grid[reel * RowCount + row];
            }

            return column;
        }
    }
}
