using System;

namespace SlotGame.Core
{
    /// <summary>
    /// Weighted random symbol generator. A seed can be supplied for deterministic
    /// replays and automated tests; production runs use a time-seeded instance.
    /// </summary>
    public sealed class SpinEngine : ISpinSource
    {
        private readonly SlotConfig _config;
        private readonly Random _random;
        private readonly int[] _cumulativeWeights;
        private readonly int _totalWeight;

        public SpinEngine(SlotConfig config, int? seed = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
            Seed = seed;

            _cumulativeWeights = new int[config.SymbolWeights.Count];
            int running = 0;
            for (int i = 0; i < _cumulativeWeights.Length; i++)
            {
                running += config.SymbolWeights[i];
                _cumulativeWeights[i] = running;
            }

            _totalWeight = running;
        }

        public int? Seed { get; }

        /// <summary>Generates a full reel-major grid (index = reel * RowCount + row).</summary>
        public SlotSymbol[] GenerateGrid()
        {
            var grid = new SlotSymbol[_config.ReelCount * _config.RowCount];
            for (int i = 0; i < grid.Length; i++)
            {
                grid[i] = NextSymbol();
            }

            return grid;
        }

        public SlotSymbol NextSymbol()
        {
            int roll = _random.Next(_totalWeight);
            for (int i = 0; i < _cumulativeWeights.Length; i++)
            {
                if (roll < _cumulativeWeights[i])
                {
                    return (SlotSymbol)i;
                }
            }

            return (SlotSymbol)(_cumulativeWeights.Length - 1);
        }
    }
}
