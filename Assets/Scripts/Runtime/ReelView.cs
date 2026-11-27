using System.Collections;
using System.Collections.Generic;
using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Runtime
{
    /// <summary>
    /// Displays one reel column and plays a "spinning" animation by rapidly
    /// cycling symbols before landing on the pre-computed result.
    /// </summary>
    public sealed class ReelView : MonoBehaviour
    {
        [SerializeField] private Image[] cells = new Image[3];

        private RectTransform _content;
        private Vector2 _restPosition;
        private bool _hasRestPosition;

        public int RowCount => cells != null ? cells.Length : 0;
        public IReadOnlyList<Image> Cells => cells;

        public void Configure(Image[] cellImages)
        {
            cells = cellImages;
            _content = transform as RectTransform;
        }

        private void Awake()
        {
            if (_content == null) _content = transform as RectTransform;
            if (_content != null && !_hasRestPosition)
            {
                _restPosition = _content.anchoredPosition;
                _hasRestPosition = true;
            }
        }

        public void SetColumn(IReadOnlyList<SlotSymbol> column)
        {
            if (cells == null) return;

            for (int row = 0; row < cells.Length; row++)
            {
                var symbol = column != null && row < column.Count ? column[row] : SlotSymbol.None;
                if (cells[row] != null) cells[row].sprite = SymbolLibrary.Get(symbol);
            }
        }

        public IEnumerator Spin(IReadOnlyList<SlotSymbol> finalColumn, float duration, float symbolInterval = 0.045f)
        {
            if (cells == null || cells.Length == 0) yield break;
            if (duration < 0f) duration = 0f;

            if (_content == null) _content = transform as RectTransform;
            if (_content != null && !_hasRestPosition)
            {
                _restPosition = _content.anchoredPosition;
                _hasRestPosition = true;
            }

            float elapsed = 0f;
            float swapTimer = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                swapTimer += Time.deltaTime;

                if (swapTimer >= symbolInterval)
                {
                    swapTimer = 0f;
                    for (int row = 0; row < cells.Length; row++)
                    {
                        if (cells[row] == null) continue;
                        cells[row].sprite = SymbolLibrary.Get(RandomSymbol());
                    }
                }

                if (_content != null)
                {
                    float bob = Mathf.Sin(elapsed * 58f) * 5f;
                    _content.anchoredPosition = _restPosition + new Vector2(0f, bob);
                }

                yield return null;
            }

            SetColumn(finalColumn);
            if (_content != null) _content.anchoredPosition = _restPosition;

            yield return Pop();
        }

        private IEnumerator Pop()
        {
            if (_content == null) yield break;

            const float duration = 0.18f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * Mathf.PI);
                _content.localScale = Vector3.one * (1f + 0.055f * k);
                yield return null;
            }

            _content.localScale = Vector3.one;
        }

        private static SlotSymbol RandomSymbol()
        {
            int count = SlotConfig.SymbolCount;
            return (SlotSymbol)UnityEngine.Random.Range(0, count);
        }
    }
}
