using System;
using System.Collections.Generic;
using System.Linq;

namespace SlotGame.Core
{
    /// <summary>
    /// Immutable rule set for the machine: grid size, paylines, symbol weights,
    /// paytable, bet levels and bonus rules. Contains no Unity dependencies so it
    /// can be unit tested headlessly.
    /// </summary>
    public sealed class SlotConfig
    {
        /// <summary>Number of distinct symbol types (indexed by <see cref="SlotSymbol"/>).</summary>
        public const int SymbolCount = 9;

        public int ReelCount { get; }
        public int RowCount { get; }
        public IReadOnlyList<Payline> Paylines { get; }
        public IReadOnlyList<int> SymbolWeights { get; }
        public IReadOnlyList<long> LinePayouts { get; }
        public IReadOnlyList<long> ScatterPayouts { get; }
        public IReadOnlyList<long> BetLevels { get; }
        public long StartingBalance { get; }
        public int DefaultBetIndex { get; }
        public int FreeSpinsAwarded { get; }
        public int FreeSpinsRetriggered { get; }
        public int FreeSpinMultiplier { get; }
        public int MinScattersForFreeSpins { get; }

        public SlotConfig(
            int reelCount,
            int rowCount,
            IEnumerable<Payline> paylines,
            IEnumerable<int> symbolWeights,
            IEnumerable<long> linePayouts,
            IEnumerable<long> scatterPayouts,
            IEnumerable<long> betLevels,
            long startingBalance,
            int defaultBetIndex,
            int freeSpinsAwarded,
            int freeSpinsRetriggered,
            int freeSpinMultiplier,
            int minScattersForFreeSpins)
        {
            if (reelCount < 1) throw new ArgumentOutOfRangeException(nameof(reelCount));
            if (rowCount < 1) throw new ArgumentOutOfRangeException(nameof(rowCount));
            if (startingBalance < 0) throw new ArgumentOutOfRangeException(nameof(startingBalance));
            if (freeSpinsAwarded < 0) throw new ArgumentOutOfRangeException(nameof(freeSpinsAwarded));
            if (freeSpinsRetriggered < 0) throw new ArgumentOutOfRangeException(nameof(freeSpinsRetriggered));
            if (freeSpinMultiplier < 1) throw new ArgumentOutOfRangeException(nameof(freeSpinMultiplier));
            if (minScattersForFreeSpins < 1) throw new ArgumentOutOfRangeException(nameof(minScattersForFreeSpins));

            Paylines = (paylines ?? throw new ArgumentNullException(nameof(paylines))).ToList();
            if (Paylines.Count == 0) throw new ArgumentException("At least one payline is required.", nameof(paylines));

            foreach (var line in Paylines)
            {
                if (line == null) throw new ArgumentException("Paylines cannot contain null.", nameof(paylines));
                if (line.ReelCount != reelCount)
                {
                    throw new ArgumentException($"Payline {line} must have {reelCount} entries.", nameof(paylines));
                }

                for (int reel = 0; reel < reelCount; reel++)
                {
                    if (line[reel] >= rowCount)
                    {
                        throw new ArgumentException($"Payline {line} references row {line[reel]} but only {rowCount} rows exist.", nameof(paylines));
                    }
                }
            }

            SymbolWeights = RequireTable(symbolWeights, SymbolCount, nameof(symbolWeights));
            LinePayouts = RequireTable(linePayouts, SymbolCount, nameof(linePayouts));
            ScatterPayouts = RequireTable(scatterPayouts, 1, nameof(scatterPayouts));

            if (SymbolWeights.Any(w => w <= 0)) throw new ArgumentException("Symbol weights must be positive.", nameof(symbolWeights));
            if (LinePayouts.Any(p => p < 0)) throw new ArgumentException("Line payouts cannot be negative.", nameof(linePayouts));
            if (ScatterPayouts.Any(p => p < 0)) throw new ArgumentException("Scatter payouts cannot be negative.", nameof(scatterPayouts));

            BetLevels = (betLevels ?? throw new ArgumentNullException(nameof(betLevels))).ToList();
            if (BetLevels.Count == 0) throw new ArgumentException("At least one bet level is required.", nameof(betLevels));
            if (BetLevels.Any(b => b <= 0)) throw new ArgumentException("Bet levels must be positive.", nameof(betLevels));
            for (int i = 1; i < BetLevels.Count; i++)
            {
                if (BetLevels[i] <= BetLevels[i - 1])
                {
                    throw new ArgumentException("Bet levels must be strictly increasing.", nameof(betLevels));
                }
            }

            if (defaultBetIndex < 0 || defaultBetIndex >= BetLevels.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(defaultBetIndex));
            }

            ReelCount = reelCount;
            RowCount = rowCount;
            StartingBalance = startingBalance;
            DefaultBetIndex = defaultBetIndex;
            FreeSpinsAwarded = freeSpinsAwarded;
            FreeSpinsRetriggered = freeSpinsRetriggered;
            FreeSpinMultiplier = freeSpinMultiplier;
            MinScattersForFreeSpins = minScattersForFreeSpins;
        }

        /// <summary>The production rule set: 3x3 grid, 5 lines, Wild + Scatter, 10 free spins at x2.</summary>
        public static SlotConfig CreateDefault()
        {
            var paylines = new[]
            {
                new Payline(0, 0, 0), // top row
                new Payline(1, 1, 1), // middle row
                new Payline(2, 2, 2), // bottom row
                new Payline(0, 1, 2), // V shape
                new Payline(2, 1, 0), // inverted V
            };

            // Indexed by SlotSymbol: Cherry, Lemon, Grape, Bell, Bar, Seven, Diamond, Wild, Scatter.
            var weights = new[] { 22, 20, 18, 12, 9, 6, 4, 6, 3 };
            var linePayouts = new long[] { 5, 8, 12, 20, 40, 75, 150, 250, 0 };

            // Indexed by scatter count (0..9), paid as a multiple of the total bet.
            var scatterPayouts = new long[] { 0, 0, 0, 2, 5, 20, 50, 100, 250, 500 };

            var betLevels = new long[] { 1, 2, 5, 10, 20, 50, 100 };

            return new SlotConfig(
                reelCount: 3,
                rowCount: 3,
                paylines: paylines,
                symbolWeights: weights,
                linePayouts: linePayouts,
                scatterPayouts: scatterPayouts,
                betLevels: betLevels,
                startingBalance: 1000,
                defaultBetIndex: 2,
                freeSpinsAwarded: 10,
                freeSpinsRetriggered: 5,
                freeSpinMultiplier: 2,
                minScattersForFreeSpins: 3);
        }

        private static IReadOnlyList<T> RequireTable<T>(IEnumerable<T> values, int minimumLength, string name)
        {
            if (values == null) throw new ArgumentNullException(name);
            var list = values.ToList();
            if (list.Count < minimumLength)
            {
                throw new ArgumentException($"Expected at least {minimumLength} entries.", name);
            }

            return list;
        }
    }
}
