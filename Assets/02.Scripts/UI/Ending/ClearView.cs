using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Ingame;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 14절 엔딩: 흰 플래시 + JACKPOT!! 배너(큰 폭죽마다 튄다) → 주사위 폭죽과 절정 → GAME CLEAR 통계 → KEEP ROLLING으로 계속.
    // 열려 있는 동안 굴림을 막는다.
    public sealed class ClearView : ViewBase, IEndingScreen
    {
        private const float FlashFadeSeconds = 0.6f;
        private const float BannerPopSeconds = 0.5f;
        private const float BannerHideSeconds = 0.25f;
        private const float BannerStartScale = 0.2f;
        private const float DimFadeSeconds = 0.3f;
        private const float BannerBeatScale = 1.12f;
        private const float BannerBeatSeconds = 0.3f;
        private const float JackpotHitstopSeconds = 0.35f;
        private const float JackpotScreenShake = 0.24f;

        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private Image _dimImage;
        [SerializeField] private Image _flashImage;
        [SerializeField] private RectTransform _jackpotBanner;
        [SerializeField] private ClearStatsView _clearStats;
        [SerializeField] private Button _keepRollingButton;

        private RollService _rollService;
        private IRollFlowEvents _rollEvents;
        private IGameFeel _gameFeel;
        private IEndingFireworks _endingFireworks;
        private IFireworkLauncher _fireworkLauncher;
        private float _dimAlpha;
        private ClearSummary _pendingSummary;
        private Sequence _showSequence;
        private Tween _bannerBeat;
        private bool _isBannerBeating;

        public event Action OnEndingOpened;

        public event Action OnClearStatsShown;

        public event Action OnClosed;

        public bool IsRollBlocked { get; private set; }

        public void Construct(RollService rollService, IRollFlowEvents rollEvents, IGameFeel gameFeel, IEndingFireworks endingFireworks, IFireworkLauncher fireworkLauncher)
        {
            _fireworkLauncher = fireworkLauncher;
            _endingFireworks = endingFireworks;
            _dimAlpha = _dimImage.color.a;
            _gameFeel = gameFeel;
            _rollService = rollService;
            _rollEvents = rollEvents;
            _popupRoot.SetActive(false);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollService.OnGameCleared += HoldClearUntilIdle;
            _rollEvents.OnPhaseChanged += ShowPendingClear;
            _keepRollingButton.onClick.AddListener(KeepRolling);
            _fireworkLauncher.OnBurst += BeatBanner;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnGameCleared -= HoldClearUntilIdle;
            _rollEvents.OnPhaseChanged -= ShowPendingClear;
            _keepRollingButton.onClick.RemoveListener(KeepRolling);
            _fireworkLauncher.OnBurst -= BeatBanner;
        }

        private static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        // 점수·PAYOUT 연출이 끝나 IDLE로 돌아온 뒤에 띄운다. 그 사이 다음 굴림이 시작되지 않게 바로 막는다.
        private void HoldClearUntilIdle(ClearSummary summary)
        {
            IsRollBlocked = true;
            _pendingSummary = summary;
            ShowPendingClear(_rollEvents.Phase);
        }

        private void ShowPendingClear(RollPhase phase)
        {
            if (_pendingSummary == null || phase != RollPhase.Idle)
            {
                return;
            }

            ClearSummary summary = _pendingSummary;
            _pendingSummary = null;
            ShowClear(summary);
        }

        private void ShowClear(ClearSummary summary)
        {
            _gameFeel.Hitstop(JackpotHitstopSeconds);
            _gameFeel.AddScreenShake(JackpotScreenShake);
            IsRollBlocked = true;
            _popupRoot.SetActive(true);
            _clearStats.Hide();
            _flashImage.color = Color.white;
            _jackpotBanner.localScale = Vector3.one * BannerStartScale;
            _dimImage.color = WithAlpha(_dimImage.color, 0f);
            EndingFireworkTimes fireworks = _endingFireworks.PlayEndingFireworks();
            OnEndingOpened?.Invoke();

            _showSequence?.Kill();
            _showSequence = DOTween.Sequence()
                .Append(_flashImage.DOFade(0f, FlashFadeSeconds))
                .Join(_jackpotBanner.DOScale(1f, BannerPopSeconds).SetEase(Ease.OutBack))
                .InsertCallback(BannerPopSeconds, () => _isBannerBeating = true)
                .InsertCallback(fireworks.LightsOutSeconds, StopBannerBeat)
                .Insert(fireworks.PanelSeconds, _dimImage.DOFade(_dimAlpha, DimFadeSeconds))
                .Insert(fireworks.LightsOutSeconds, _jackpotBanner.DOScale(0f, BannerHideSeconds).SetEase(Ease.InBack))
                .InsertCallback(fireworks.PanelSeconds, () => ShowStatsPanel(summary));
        }

        private void BeatBanner(FireworkSize size)
        {
            if (!_isBannerBeating || size != FireworkSize.Big)
            {
                return;
            }

            _bannerBeat?.Kill();
            _jackpotBanner.localScale = Vector3.one * BannerBeatScale;
            _bannerBeat = _jackpotBanner.DOScale(1f, BannerBeatSeconds).SetEase(Ease.OutBack);
        }

        private void StopBannerBeat()
        {
            _isBannerBeating = false;
            _bannerBeat?.Kill();
        }

        private void ShowStatsPanel(ClearSummary summary)
        {
            _clearStats.Show(summary);
            OnClearStatsShown?.Invoke();
        }

        private void KeepRolling()
        {
            _showSequence?.Kill();
            StopBannerBeat();
            _popupRoot.SetActive(false);
            _endingFireworks.RestoreLaunchedDice();
            IsRollBlocked = false;
            OnClosed?.Invoke();
        }

        private void OnDestroy()
        {
            _bannerBeat?.Kill();
            _showSequence?.Kill();
        }
    }
}
