namespace SlotGame.Core
{
    /// <summary>
    /// The nine symbol types used by the slot machine. Values are used as indexes
    /// into the weight and payout tables in <see cref="SlotConfig"/>.
    /// </summary>
    public enum SlotSymbol
    {
        None = -1,
        Cherry = 0,
        Lemon = 1,
        Grape = 2,
        Bell = 3,
        Bar = 4,
        Seven = 5,
        Diamond = 6,
        Wild = 7,
        Scatter = 8,
    }
}
