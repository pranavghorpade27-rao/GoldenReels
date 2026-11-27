using System;
using System.Collections.Generic;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    /// <summary>Deterministic spin source used to script exact grids in tests.</summary>
    public sealed class ScriptedSpinSource : ISpinSource
    {
        private readonly Queue<SlotSymbol[]> _grids = new Queue<SlotSymbol[]>();

        public ScriptedSpinSource(params SlotSymbol[][] grids)
        {
            foreach (var grid in grids) _grids.Enqueue(grid);
        }

        public int Remaining => _grids.Count;

        public SlotSymbol[] GenerateGrid()
        {
            if (_grids.Count == 0) throw new InvalidOperationException("No scripted grids left.");
            return _grids.Dequeue();
        }
    }

    public static class Grids
    {
        public const int Rows = 3;

        public static SlotSymbol[] Empty()
        {
            var grid = new SlotSymbol[9];
            for (int i = 0; i < grid.Length; i++) grid[i] = SlotSymbol.None;
            return grid;
        }

        public static SlotSymbol[] With(params (int reel, int row, SlotSymbol symbol)[] cells)
        {
            var grid = Empty();
            foreach (var (reel, row, symbol) in cells) grid[reel * Rows + row] = symbol;
            return grid;
        }
    }
}
