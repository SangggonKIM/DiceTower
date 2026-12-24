using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 주사위 패널 맨 위 점수판: 보유 주사위 | 다음 마일스톤까지 남은 수 | 통에 담을 수 있는 최대 수.
    public sealed class DiceScoreboardView : ViewBase, IMilestoneCountdown
    {
        private const int ShakeVibrato = 16;

        [SerializeField] private FlipCounterView _ownedCounter;
        [SerializeField] private FlipCounterView _remainingCounter;
        [SerializeField] private FlipCounterView _capacityCounter;
        [SerializeField] private RectTransform _board;
        [SerializeField] private PieceBurstView _pieces;
        [SerializeField] private DiceArrivalTierTable _arrivalTiers;
        [Tooltip("카드가 넘어갈 때마다 한 음씩 올라간다.")]
        [SerializeField] private SfxData _flipSfx;
        [SerializeField] private PitchLadderData _flipLadder;
        [Tooltip("마지막 숫자가 드러나며 튕길 때. 세기는 도착 단계표가 정한다.")]
        [SerializeField] private SfxData _bounceSfx;
        [SerializeField] private SfxIntensityData _bounceIntensity;

        private GameState _state;
        private MilestoneSettings _milestone;
        private int _maxDiceCount;
        private ISfxPlayer _sfxPlayer;
        private IGameFeel _gameFeel;
        private Vector2 _boardRestPosition;
        private Sequence _counting;
        private Tween _boardShaking;
        private int _shownDiceCount;
        private bool _isMilestoneUncounted;

        public event Action<int> OnCountedDown;

        public void Construct(GameState state, MilestoneSettings milestone, int maxDiceCount, ISfxPlayer sfxPlayer, IGameFeel gameFeel)
        {
            _state = state;
            _milestone = milestone;
            _maxDiceCount = maxDiceCount;
            _sfxPlayer = sfxPlayer;
            _gameFeel = gameFeel;
            _boardRestPosition = _board.anchoredPosition;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnDiceCountChanged += CountDice;
            _capacityCounter.ShowNumber(_maxDiceCount);
            ShowDiceCount(_state.TotalDiceCount);
        }

        protected override void Unsubscribe()
        {
            _state.OnDiceCountChanged -= CountDice;
            StopCounting();
        }

        private void CountDice(int totalDiceCount)
        {
            int addedCount = totalDiceCount - _shownDiceCount;
            if (addedCount == 0)
            {
                return;
            }

            StopCounting();
            if (addedCount < 0)
            {
                ShowDiceCount(totalDiceCount);
                return;
            }

            DiceArrivalTier tier = _arrivalTiers.FindTier(addedCount);
            int previousDiceCount = _shownDiceCount;
            float bounceTime = _ownedCounter.CountSecondsTo(totalDiceCount, tier);
            _shownDiceCount = totalDiceCount;
            _counting = DOTween.Sequence()
                .SetUpdate(true)
                .Join(_ownedCounter.CreateCount(totalDiceCount, tier, PlayFlipSfx));
            InsertRemainingCount(previousDiceCount, totalDiceCount, tier);
            InsertBounceSfx(bounceTime, tier);
            ShakeBoard(tier);
            _pieces.Burst(Mathf.Min(tier.PieceCount, _pieces.PieceCapacity), tier.PieceDistance);
            _gameFeel.AddScreenShake(tier.ScreenShake);
        }

        private void InsertRemainingCount(int previousDiceCount, int totalDiceCount, DiceArrivalTier tier)
        {
            _isMilestoneUncounted = totalDiceCount / _milestone.Interval > previousDiceCount / _milestone.Interval;
            if (!_isMilestoneUncounted)
            {
                _counting.Join(_remainingCounter.CreateCount(RemainingDiceCountAt(totalDiceCount), tier));
                return;
            }

            // 0이 드러나는 순간 빛이 떠나고, 0이 출렁임을 마친 뒤에 다음 목표를 넘긴다.
            float countdownSeconds = _remainingCounter.CountSecondsTo(0, tier);
            Sequence countdown = _remainingCounter.CreateCount(0, tier);
            _counting.Insert(0f, countdown);
            _counting.InsertCallback(countdownSeconds, ReportCountedDown);
            _counting.Insert(countdown.Duration(), _remainingCounter.CreateCount(RemainingDiceCountAt(totalDiceCount), tier));
        }

        private void InsertBounceSfx(float bounceTime, DiceArrivalTier tier)
        {
            if (tier.BounceSfxIntensity > 0f)
            {
                _counting.InsertSfx(bounceTime, _sfxPlayer, _bounceSfx, _bounceIntensity.ShapeAtIntensity(tier.BounceSfxIntensity));
            }
        }

        private void ReportCountedDown()
        {
            _isMilestoneUncounted = false;
            OnCountedDown?.Invoke(_shownDiceCount);
        }

        // 통이 꽉 차기 전에 닿을 마일스톤이 더 없으면 0으로 둔다.
        private int RemainingDiceCountAt(int totalDiceCount)
        {
            int nextDiceCount = EconomyCalculator.CalculateNextMilestoneDiceCount(totalDiceCount, _milestone);
            return nextDiceCount > _maxDiceCount ? 0 : nextDiceCount - totalDiceCount;
        }

        private void PlayFlipSfx(int flipOrder, int flipCount)
        {
            _sfxPlayer.PlaySfxFromHit(_flipSfx, _flipLadder.ShapeAtStep(flipOrder, flipCount));
        }

        private void ShakeBoard(DiceArrivalTier tier)
        {
            if (tier.BoardShakePixels > 0f)
            {
                _boardShaking = _board.DOShakeAnchorPos(tier.FlipSeconds + tier.BounceSeconds, tier.BoardShakePixels, ShakeVibrato).SetUpdate(true);
            }
        }

        // 넘어가는 도중에 주사위가 또 들어오면 남은 넘김을 건너뛴다. 아직 알리지 못한 마일스톤은 지금 알린다.
        private void StopCounting()
        {
            _counting?.Kill();
            _boardShaking?.Kill();
            _board.anchoredPosition = _boardRestPosition;
            ShowDiceCount(_shownDiceCount);
            if (_isMilestoneUncounted)
            {
                ReportCountedDown();
            }
        }

        private void ShowDiceCount(int totalDiceCount)
        {
            _shownDiceCount = totalDiceCount;
            _ownedCounter.ShowNumber(totalDiceCount);
            _remainingCounter.ShowNumber(RemainingDiceCountAt(totalDiceCount));
        }
    }
}
