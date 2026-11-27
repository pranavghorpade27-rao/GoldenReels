namespace SlotGame.Core
{
    /// <summary>Produces a reel-major grid of symbols for one spin.</summary>
    public interface ISpinSource
    {
        SlotSymbol[] GenerateGrid();
    }
}
