using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 골드는 굴림 직후 GameState에 바로 들어가지만, 화면에는 PAYOUT 동전이 들어올 때마다 그만큼씩 차오르게 보인다.
    public sealed class GoldView : ViewBase
    {
        [SerializeField] private TMP_Text _goldText;
        [SerializeField] private TMP_Text _diceCountText;
        [Tooltip("동전 한 무리가 들어올 때 숫자가 굴러 올라가는 시간.")]
        [SerializeField, Min(0.01f)] private float _rollUpSeconds = 0.16f;

        private GameState _state;
        private RollService _rollService;
        private IPayoutEvents _payoutEvents;
        private double _unpaidGold;
        private double _unpaidBeforePayout;
        private double _payoutGold;
        private int _maxDiceCount;
        private Tween _payoutTween;

        public void Construct(GameState state, RollService rollService, IPayoutEvents payoutEvents, int maxDiceCount)
        {
            _maxDiceCount = maxDiceCount;
            _state = state;
            _rollService = rollService;
            _payoutEvents = payoutEvents;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnGoldChanged += RenderGold;
            _state.OnDiceCountChanged += RenderDiceCount;
            _rollService.OnRollCompleted += HoldRollGold;
            _payoutEvents.OnPayoutStarted += BeginPayout;
            _payoutEvents.OnCoinWaveArrived += PayArrivedCoins;
            _payoutEvents.OnPayoutSkipped += PayAllAtOnce;
            RenderGold(_state.Gold);
            RenderDiceCount(_state.TotalDiceCount);
        }

        protected override void Unsubscribe()
        {
            _state.OnGoldChanged -= RenderGold;
            _state.OnDiceCountChanged -= RenderDiceCount;
            _rollService.OnRollCompleted -= HoldRollGold;
            _payoutEvents.OnPayoutStarted -= BeginPayout;
            _payoutEvents.OnCoinWaveArrived -= PayArrivedCoins;
            _payoutEvents.OnPayoutSkipped -= PayAllAtOnce;
            _payoutTween?.Kill();
            _unpaidGold = 0;
        }

        private void HoldRollGold(RollResult result)
        {
            _unpaidGold += result.Gold;
            RenderGold(_state.Gold);
        }

        private void BeginPayout(Payout payout)
        {
            _unpaidBeforePayout = _unpaidGold;
            _payoutGold = payout.Gold;
        }

        private void PayArrivedCoins(int arrivedWaveCount, int waveCount)
        {
            double shownUnpaidGold = _unpaidGold;
            double leftUnpaidGold = Math.Max(0, _unpaidBeforePayout - (_payoutGold * arrivedWaveCount / waveCount));
            _payoutTween?.Kill();
            _payoutTween = DOTween.To(() => 0f, progress => ShowUnpaidGold(shownUnpaidGold + ((leftUnpaidGold - shownUnpaidGold) * progress)), 1f, _rollUpSeconds)
                .SetEase(Ease.OutCubic)
                .OnComplete(() => ShowUnpaidGold(leftUnpaidGold));
        }

        private void PayAllAtOnce()
        {
            _payoutTween?.Kill();
            ShowUnpaidGold(0);
        }

        private void ShowUnpaidGold(double unpaidGold)
        {
            _unpaidGold = unpaidGold;
            RenderGold(_state.Gold);
        }

        private void RenderDiceCount(int totalDiceCount)
        {
            _diceCountText.text = totalDiceCount + "/" + _maxDiceCount;
        }

        // 연출 중 상점에서 골드를 쓰면 미지급분보다 잔액이 작아질 수 있어 0 아래로 내리지 않는다.
        private void RenderGold(double gold)
        {
            _goldText.text = NumberFormatter.Format(Math.Max(0, gold - _unpaidGold));
        }

        private void OnDestroy()
        {
            _payoutTween?.Kill();
        }
    }
}
