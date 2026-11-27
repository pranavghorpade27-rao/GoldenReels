using TMPro;
using UnityEngine;

namespace SlotGame.Runtime
{
    /// <summary>Binds the on-screen text fields to game state.</summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text balanceText;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private TMP_Text betDetailText;
        [SerializeField] private TMP_Text winText;
        [SerializeField] private TMP_Text freeSpinsText;
        [SerializeField] private TMP_Text multiplierText;
        [SerializeField] private TMP_Text messageText;

        public void Configure(
            TMP_Text balance,
            TMP_Text bet,
            TMP_Text betDetail,
            TMP_Text win,
            TMP_Text freeSpins,
            TMP_Text multiplier,
            TMP_Text message)
        {
            balanceText = balance;
            betText = bet;
            betDetailText = betDetail;
            winText = win;
            freeSpinsText = freeSpins;
            multiplierText = multiplier;
            messageText = message;
        }

        public void SetBalance(long value)
        {
            if (balanceText != null) balanceText.text = value.ToString("N0");
        }

        public void SetBet(long total, long perLine)
        {
            if (betText != null) betText.text = total.ToString("N0");
            if (betDetailText != null) betDetailText.text = perLine.ToString("N0") + " / line";
        }

        public void SetWin(long value)
        {
            if (winText != null) winText.text = value.ToString("N0");
        }

        public void SetFreeSpins(int remaining)
        {
            if (freeSpinsText == null) return;
            freeSpinsText.text = remaining > 0 ? remaining.ToString() : "—";
            freeSpinsText.color = remaining > 0
                ? new Color(1f, 0.83f, 0.35f)
                : new Color(0.72f, 0.75f, 0.85f);
        }

        public void SetMultiplier(int multiplier)
        {
            if (multiplierText != null) multiplierText.text = "x" + multiplier;
        }

        public void SetMessage(string message)
        {
            if (messageText != null) messageText.text = message;
        }
    }
}
