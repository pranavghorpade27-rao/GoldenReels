using System;

namespace SlotGame.Core
{
    /// <summary>
    /// High-level game session. Owns the wallet, the RNG engine and the free spin
    /// state, and applies the complete rule set in a single <see cref="Spin"/> call.
    /// </summary>
    public sealed class SlotSession
    {
        public SlotSession(SlotConfig config, ISpinSource engine, Wallet wallet, int betIndex)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            Engine = engine ?? throw new ArgumentNullException(nameof(engine));
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));

            if (betIndex < 0 || betIndex >= config.BetLevels.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(betIndex));
            }

            BetIndex = betIndex;
            FreeSpins = new FreeSpinsBonus();
        }

        public SlotConfig Config { get; }
        public ISpinSource Engine { get; }
        public Wallet Wallet { get; }
        public FreeSpinsBonus FreeSpins { get; }

        public int BetIndex { get; private set; }
        public long BetPerLine => Config.BetLevels[BetIndex];
        public long TotalBet => BetPerLine * Config.Paylines.Count;
        public long LastWin { get; private set; }
        public int SpinCount { get; private set; }
        public bool IsBonusRound => FreeSpins.IsActive;

        public bool CanSpin => FreeSpins.IsActive || Wallet.CanAfford(TotalBet);

        public static SlotSession CreateDefault(int? seed = null)
        {
            var config = SlotConfig.CreateDefault();
            return new SlotSession(
                config,
                new SpinEngine(config, seed),
                new Wallet(config.StartingBalance),
                config.DefaultBetIndex);
        }

        public bool IncreaseBet()
        {
            if (BetIndex >= Config.BetLevels.Count - 1) return false;
            BetIndex++;
            return true;
        }

        public bool DecreaseBet()
        {
            if (BetIndex <= 0) return false;
            BetIndex--;
            return true;
        }

        /// <summary>
        /// Generates the outcome, debits the bet (unless this is a free spin),
        /// evaluates all paylines and scatters, awards free spins and credits winnings.
        /// </summary>
        public SpinResult Spin()
        {
            if (!CanSpin)
            {
                throw new InvalidOperationException("Not enough credits for the current bet.");
            }

            bool wasFreeSpin = FreeSpins.TryConsume();
            long betPaid = 0;

            if (!wasFreeSpin)
            {
                if (!Wallet.TryDebit(TotalBet))
                {
                    throw new InvalidOperationException("Not enough credits for the current bet.");
                }

                betPaid = TotalBet;
            }

            int multiplier = wasFreeSpin ? Config.FreeSpinMultiplier : 1;
            var grid = Engine.GenerateGrid();

            var lineWins = PaylineEvaluator.Evaluate(grid, Config, BetPerLine, multiplier);
            long linePayout = 0;
            for (int i = 0; i < lineWins.Count; i++)
            {
                linePayout += lineWins[i].Amount;
            }

            int scatterCount = PaylineEvaluator.CountScatters(grid);
            long scatterPayout = 0;
            int freeSpinsAwarded = 0;

            if (scatterCount >= Config.MinScattersForFreeSpins)
            {
                int payoutIndex = Math.Min(scatterCount, Config.ScatterPayouts.Count - 1);
                scatterPayout = Config.ScatterPayouts[payoutIndex] * TotalBet * multiplier;
                freeSpinsAwarded = wasFreeSpin ? Config.FreeSpinsRetriggered : Config.FreeSpinsAwarded;
                FreeSpins.Add(freeSpinsAwarded);
            }

            long totalPayout = linePayout + scatterPayout;
            if (totalPayout > 0)
            {
                Wallet.Credit(totalPayout);
            }

            Wallet.RegisterSpin();
            LastWin = totalPayout;
            SpinCount++;

            return new SpinResult(
                grid,
                Config.RowCount,
                lineWins,
                scatterCount,
                linePayout,
                scatterPayout,
                wasFreeSpin,
                multiplier,
                freeSpinsAwarded,
                betPaid);
        }
    }
}
