using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Runtime
{
    /// <summary>Toggles the procedural audio service from a small UI button.</summary>
    public sealed class SoundToggle : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;

        private AudioService _audio;
        private bool _muted;

        public void Configure(Button targetButton, TMP_Text targetLabel)
        {
            button = targetButton;
            label = targetLabel;
        }

        private void Awake()
        {
            if (button == null) button = GetComponent<Button>();
            if (button != null) button.onClick.AddListener(Toggle);
            if (label != null) label.text = "♪";
        }

        private void Toggle()
        {
            _muted = !_muted;
            if (_audio == null) _audio = FindFirstObjectByType<AudioService>();
            _audio?.SetMuted(_muted);
            if (label != null) label.text = _muted ? "✕" : "♪";
        }
    }
}
