using System;
using System.Text;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Ingame;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 14절 최소 엔딩: 흰 플래시 + JACKPOT!! 배너 → GAME CLEAR 통계 → KEEP ROLLING으로 계속.
    // 폭죽·히트스톱·화면 흔들림은 3일 차 연출에서 붙인다. 열려 있는 동안 굴림을 막는다.
    public sealed class ClearView : ViewBase, IRollGate
    {
        private const float FlashFadeSeconds = 0.6f;
        private const float BannerPopSeconds = 0.5f;
        private const float BannerStartScale = 0.2f;
        private const float StatsDelaySeconds = 1.2f;

        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private Image _flashImage;
        [SerializeField] private RectTransform _jackpotBanner;
        [SerializeField] private GameObject _clearPanel;
        [SerializeField] private TMP_Text _statsText;
        [SerializeField] private Button _keepRollingButton;

        private readonly StringBuilder _statsBuilder = new StringBuilder();
        private RollService _rollService;
        private IRollFlowEvents _rollEvents;
        private ClearSummary _pendingSummary;
        private Sequence _showSequence;

        public bool IsRollBlocked { get; private set; }

        public void Construct(RollService rollService, IRollFlowEvents rollEvents)
        {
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
        }

        protected override void Unsubscribe()
        {
            _rollService.OnGameCleared -= HoldClearUntilIdle;
            _rollEvents.OnPhaseChanged -= ShowPendingClear;
            _keepRollingButton.onClick.RemoveListener(KeepRolling);
        }

        private static string FormatPlayTime(double playTimeSeconds)
        {
            TimeSpan playTime = TimeSpan.FromSeconds(playTimeSeconds);
            return $"{(int)playTime.TotalHours:D2}:{playTime.Minutes:D2}:{playTime.Seconds:D2}";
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
            IsRollBlocked = true;
            _statsText.text = BuildStats(summary);
            _popupRoot.SetActive(true);
            _clearPanel.SetActive(false);
            _flashImage.color = Color.white;
            _jackpotBanner.localScale = Vector3.one * BannerStartScale;

            _showSequence?.Kill();
            _showSequence = DOTween.Sequence()
                .Append(_flashImage.DOFade(0f, FlashFadeSeconds))
                .Join(_jackpotBanner.DOScale(1f, BannerPopSeconds).SetEase(Ease.OutBack))
                .AppendInterval(StatsDelaySeconds)
                .AppendCallback(ShowStatsPanel);
        }

        private void ShowStatsPanel()
        {
            _clearPanel.SetActive(true);
        }

        private string BuildStats(ClearSummary summary)
        {
            _statsBuilder.Clear();
            _statsBuilder.AppendLine("PLAY TIME  " + FormatPlayTime(summary.PlayTimeSeconds));
            _statsBuilder.AppendLine("ROLLS  " + summary.RollCount);
            _statsBuilder.AppendLine("BEST ROLL  " + NumberFormatter.Format(summary.BestRollGold));
            _statsBuilder.AppendLine("DICE  " + summary.DiceCount);
            _statsBuilder.Append("EARNED  " + NumberFormatter.Format(summary.TotalEarnedGold));
            return _statsBuilder.ToString();
        }

        private void KeepRolling()
        {
            _showSequence?.Kill();
            _popupRoot.SetActive(false);
            IsRollBlocked = false;
        }

        private void OnDestroy()
        {
            _showSequence?.Kill();
        }
    }
}
