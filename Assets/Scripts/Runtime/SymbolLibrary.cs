using System.Collections.Generic;
using SlotGame.Core;
using UnityEngine;

namespace SlotGame.Runtime
{
    /// <summary>Resolves symbol sprites from <c>Resources/Art</c> and caches them.</summary>
    public static class SymbolLibrary
    {
        private static readonly Dictionary<SlotSymbol, Sprite> Cache = new Dictionary<SlotSymbol, Sprite>();

        private static readonly Dictionary<SlotSymbol, string> FileNames = new Dictionary<SlotSymbol, string>
        {
            { SlotSymbol.Cherry, "symbol_cherry" },
            { SlotSymbol.Lemon, "symbol_lemon" },
            { SlotSymbol.Grape, "symbol_grape" },
            { SlotSymbol.Bell, "symbol_bell" },
            { SlotSymbol.Bar, "symbol_bar" },
            { SlotSymbol.Seven, "symbol_seven" },
            { SlotSymbol.Diamond, "symbol_diamond" },
            { SlotSymbol.Wild, "symbol_wild" },
            { SlotSymbol.Scatter, "symbol_scatter" },
        };

        public static Sprite Get(SlotSymbol symbol)
        {
            if (Cache.TryGetValue(symbol, out var cached) && cached != null)
            {
                return cached;
            }

            if (!FileNames.TryGetValue(symbol, out var fileName))
            {
                return null;
            }

            var sprite = Resources.Load<Sprite>("Art/" + fileName);
            if (sprite == null)
            {
                Debug.LogWarning($"[SlotGame] Missing symbol sprite at Resources/Art/{fileName}");
            }

            Cache[symbol] = sprite;
            return sprite;
        }

        public static void ClearCache() => Cache.Clear();
    }
}
