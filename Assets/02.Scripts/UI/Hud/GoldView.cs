using System;
using DG.Tweening;
using Game.Common;
using Game.Core;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 골드는 굴림 직후 GameState에 바로 들어가지만, 화면에는 PAYOUT 동전이 날아오는 동안 차오르게 보인다.
    public sealed class GoldView : ViewBase
    {
        [SerializeField] private TMP_Text _goldText;
        [SerializeField] private TMP_Text _diceCountText;

        private GameState _state;
        private RollService _rollService;
        private IPayoutEvents _payoutEvents;
        private double _unpaidGold;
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
            _payoutEvents.OnPayoutStarted += PayOutGold;
            RenderGold(_state.Gold);
            RenderDiceCount(_state.TotalDiceCount);
        }

        protected override void Unsubscribe()
        {
            _state.OnGoldChanged -= RenderGold;
            _state.OnDiceCountChanged -= RenderDiceCount;
            _rollService.OnRollCompleted -= HoldRollGold;
            _payoutEvents.OnPayoutStarted -= PayOutGold;
            _payoutTween?.Kill();
            _unpaidGold = 0;
        }

        private void HoldRollGold(RollResult result)
        {
            _unpaidGold += result.Gold;
            RenderGold(_state.Gold);
        }

        private void PayOutGold(double gold, float durationSeconds)
        {
            double unpaidBeforePayout = _unpaidGold;
            double unpaidAfterPayout = Math.Max(0, unpaidBeforePayout - gold);
            _payoutTween?.Kill();
            _payoutTween = DOTween.To(() => 0f, progress => ShowUnpaidGold(unpaidBeforePayout + ((unpaidAfterPayout - unpaidBeforePayout) * progress)), 1f, durationSeconds)
                .OnComplete(() => ShowUnpaidGold(unpaidAfterPayout));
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
