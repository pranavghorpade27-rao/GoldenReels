using System;
using System.Collections.Generic;

namespace SlotGame.Core
{
    /// <summary>
    /// Pure evaluation rules for paylines and scatters.
    /// Wild substitutes for any regular symbol; Scatter never forms a line win.
    /// </summary>
    public static class PaylineEvaluator
    {
        /// <summary>
        /// Resolves a sequence of symbols into a single paying symbol.
        /// Returns false for scatter lines or mixed symbols.
        /// </summary>
        public static bool TryResolveLine(IReadOnlyList<SlotSymbol> symbols, out SlotSymbol symbol, out bool allWild)
        {
            symbol = SlotSymbol.None;
            allWild = false;
            if (symbols == null || symbols.Count == 0) return false;

            SlotSymbol target = SlotSymbol.None;
            for (int i = 0; i < symbols.Count; i++)
            {
                var candidate = symbols[i];
                if (candidate == SlotSymbol.None || candidate == SlotSymbol.Scatter) return false;
                if (candidate != SlotSymbol.Wild)
                {
                    target = candidate;
                    break;
                }
            }

            if (target == SlotSymbol.None)
            {
                symbol = SlotSymbol.Wild;
                allWild = true;
                return true;
            }

            for (int i = 0; i < symbols.Count; i++)
            {
                var candidate = symbols[i];
                if (candidate != SlotSymbol.Wild && candidate != target) return false;
            }

            symbol = target;
            return true;
        }

        /// <summary>Evaluates every configured payline and returns the winning lines.</summary>
        public static IReadOnlyList<LineWin> Evaluate(SlotSymbol[] grid, SlotConfig config, long betPerLine, int multiplier)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (betPerLine < 0) throw new ArgumentOutOfRangeException(nameof(betPerLine));
            if (multiplier < 0) throw new ArgumentOutOfRangeException(nameof(multiplier));

            int expected = config.ReelCount * config.RowCount;
            if (grid.Length != expected)
            {
                throw new ArgumentException($"Grid must contain {expected} symbols but contained {grid.Length}.", nameof(grid));
            }

            var wins = new List<LineWin>();
            var lineSymbols = new SlotSymbol[config.ReelCount];

            for (int lineIndex = 0; lineIndex < config.Paylines.Count; lineIndex++)
            {
                var line = config.Paylines[lineIndex];
                for (int reel = 0; reel < config.ReelCount; reel++)
                {
                    lineSymbols[reel] = grid[reel * config.RowCount + line[reel]];
                }

                if (!TryResolveLine(lineSymbols, out var symbol, out var allWild)) continue;

                long pay = config.LinePayouts[(int)symbol];
                if (pay <= 0) continue;

                wins.Add(new LineWin(lineIndex, symbol, pay * betPerLine * multiplier, allWild));
            }

            return wins;
        }

        public static int CountScatters(SlotSymbol[] grid)
        {
            if (grid == null) throw new ArgumentNullException(nameof(grid));

            int count = 0;
            for (int i = 0; i < grid.Length; i++)
            {
                if (grid[i] == SlotSymbol.Scatter) count++;
            }

            return count;
        }
    }
}
