using System;
using System.Collections;
using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Runtime
{
    /// <summary>
    /// Scene entry point. Owns the session, drives the reel animation sequence,
    /// reacts to the spin / bet buttons and keeps the HUD in sync.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        [Header("Views")]
        [SerializeField] private ReelView[] reels = new ReelView[3];
        [SerializeField] private HudView hud;

        [Header("Controls")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betUpButton;
        [SerializeField] private Button betDownButton;

        [Header("Tuning")]
        [SerializeField] private float firstReelDuration = 0.85f;
        [SerializeField] private float reelStopDelay = 0.28f;
        [SerializeField] private float autoFreeSpinDelay = 0.9f;
        [SerializeField] private int randomSeed = 0;

        private SlotSession _session;
        private AudioService _audio;
        private bool _spinning;

        public SlotSession Session => _session;
        public bool IsSpinning => _spinning;
        public ReelView[] Reels => reels;
        public HudView Hud => hud;

        public bool HasValidSetup =>
            reels != null && reels.Length == 3 &&
            reels[0] != null && reels[1] != null && reels[2] != null &&
            hud != null && spinButton != null && betUpButton != null && betDownButton != null;

        public void Configure(ReelView[] reelViews, HudView hudView, Button spin, Button betUp, Button betDown)
        {
            reels = reelViews;
            hud = hudView;
            spinButton = spin;
            betUpButton = betUp;
            betDownButton = betDown;
        }

        /// <summary>Shortens the animation timings; used by automated PlayMode tests.</summary>
        public void ConfigureTiming(float firstReel, float reelDelay, float freeSpinDelay)
        {
            firstReelDuration = Mathf.Max(0f, firstReel);
            reelStopDelay = Mathf.Max(0f, reelDelay);
            autoFreeSpinDelay = Mathf.Max(0f, freeSpinDelay);
        }

        private void Awake()
        {
            _audio = GetComponent<AudioService>();
            if (_audio == null) _audio = gameObject.AddComponent<AudioService>();

            _session = SlotSession.CreateDefault(randomSeed == 0 ? (int?)null : randomSeed);

            if (spinButton != null) spinButton.onClick.AddListener(OnSpinPressed);
            if (betUpButton != null) betUpButton.onClick.AddListener(OnBetUp);
            if (betDownButton != null) betDownButton.onClick.AddListener(OnBetDown);

            RefreshHud();
            hud?.SetMessage("Press SPIN to play");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) OnSpinPressed();
        }

        public void OnSpinPressed()
        {
            if (_spinning || _session == null) return;

            if (!_session.CanSpin)
            {
                // Demo-friendly bankruptcy protection so the machine never dead-ends.
                _session.Wallet.TopUp(500);
                RefreshHud();
                hud?.SetMessage("Out of credits — 500 bonus credits added");
                _audio?.PlayDenied();
                return;
            }

            StartCoroutine(SpinRoutine());
        }

        private void OnBetUp()
        {
            if (_spinning) return;
            if (_session.IncreaseBet())
            {
                _audio?.PlayClick();
                RefreshHud();
            }
        }

        private void OnBetDown()
        {
            if (_spinning) return;
            if (_session.DecreaseBet())
            {
                _audio?.PlayClick();
                RefreshHud();
            }
        }

        private IEnumerator SpinRoutine()
        {
            _spinning = true;
            SetControlsInteractable(false);

            while (true)
            {
                SpinResult result;
                try
                {
                    result = _session.Spin();
                }
                catch (InvalidOperationException ex)
                {
                    hud?.SetMessage(ex.Message);
                    break;
                }

                hud?.SetWin(0);
                hud?.SetBet(_session.TotalBet, _session.BetPerLine);
                hud?.SetMultiplier(result.Multiplier);
                hud?.SetFreeSpins(_session.FreeSpins.Remaining);
                hud?.SetMessage(result.WasFreeSpin
                    ? "FREE SPIN — x" + result.Multiplier + " multiplier"
                    : "Spinning…");
                _audio?.PlaySpin();

                float lastStop = 0f;
                for (int i = 0; i < reels.Length; i++)
                {
                    if (reels[i] == null) continue;
                    float duration = firstReelDuration + reelStopDelay * i;
                    lastStop = Mathf.Max(lastStop, duration);
                    StartCoroutine(reels[i].Spin(result.GetColumn(i), duration));
                    StartCoroutine(PlayReelStopAfter(duration));
                }

                yield return new WaitForSeconds(lastStop + 0.15f);

                hud?.SetBalance(_session.Wallet.Balance);
                hud?.SetWin(result.TotalPayout);
                hud?.SetFreeSpins(_session.FreeSpins.Remaining);

                if (result.FreeSpinsAwarded > 0)
                {
                    hud?.SetMessage(result.ScatterCount + " SCATTERS! +" + result.FreeSpinsAwarded + " free spins");
                    _audio?.PlayScatter();
                }
                else if (result.TotalPayout > 0)
                {
                    hud?.SetMessage(result.LineWins.Count > 1
                        ? "WIN — " + result.LineWins.Count + " lines!"
                        : "WIN!");
                    _audio?.PlayWin(result.TotalPayout >= _session.TotalBet * 10);
                }
                else
                {
                    hud?.SetMessage("No win — spin again");
                }

                if (!_session.FreeSpins.IsActive) break;

                hud?.SetMessage("FREE SPIN in " + autoFreeSpinDelay.ToString("0.0") + "s — "
                                + _session.FreeSpins.Remaining + " left");
                yield return new WaitForSeconds(autoFreeSpinDelay);
            }

            _spinning = false;
            RefreshHud();
            SetControlsInteractable(true);
        }

        private IEnumerator PlayReelStopAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            _audio?.PlayReelStop();
        }

        private void RefreshHud()
        {
            if (_session == null) return;

            hud?.SetBalance(_session.Wallet.Balance);
            hud?.SetBet(_session.TotalBet, _session.BetPerLine);
            hud?.SetWin(_session.LastWin);
            hud?.SetFreeSpins(_session.FreeSpins.Remaining);
            hud?.SetMultiplier(_session.IsBonusRound ? _session.Config.FreeSpinMultiplier : 1);
            UpdateBetButtons();
        }

        private void SetControlsInteractable(bool interactable)
        {
            if (spinButton != null) spinButton.interactable = interactable;

            if (interactable)
            {
                UpdateBetButtons();
            }
            else
            {
                if (betUpButton != null) betUpButton.interactable = false;
                if (betDownButton != null) betDownButton.interactable = false;
            }
        }

        private void UpdateBetButtons()
        {
            if (_session == null) return;
            if (betUpButton != null) betUpButton.interactable = !_spinning && _session.BetIndex < _session.Config.BetLevels.Count - 1;
            if (betDownButton != null) betDownButton.interactable = !_spinning && _session.BetIndex > 0;
        }
    }
}
