using System;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    // 기획서 19-3절 POT OF GOLD: IDLE 동안 실제 시간 Seconds마다 최고 굴림 골드 × Ratio를 받는다. 아이템이 없거나 엔딩 중이면 멈춰 있다.
    public sealed class PotOfGoldTimer : IRollTicker, IPotOfGoldEvents
    {
        private const float NoProgress = 0f;

        private readonly IRollFlowEvents _rollEvents;
        private readonly GameState _state;
        private readonly IItemModifierSource _itemModifierSource;
        private readonly IRollGate _endingGate;

        private ItemRow _interestItem;
        private float _idleElapsedSeconds;

        public PotOfGoldTimer(IRollFlowEvents rollEvents, GameState state, IItemModifierSource itemModifierSource, IRollGate endingGate)
        {
            _endingGate = endingGate;
            _rollEvents = rollEvents;
            _state = state;
            _itemModifierSource = itemModifierSource;

            RefreshInterestItem();
            _state.OnItemsChanged += RefreshInterestItem;
        }

        public event Action<ItemRow, double> OnInterestPaid;

        public float Progress
        {
            get { return _interestItem == null ? NoProgress : Math.Min(1f, _idleElapsedSeconds / (float)_interestItem.Seconds); }
        }

        public ItemRow InterestItem
        {
            get { return _interestItem; }
        }

        public void Tick(float gameDeltaTime, float realDeltaTime)
        {
            if (_interestItem == null || _rollEvents.Phase != RollPhase.Idle || _endingGate.IsRollBlocked)
            {
                return;
            }

            _idleElapsedSeconds += realDeltaTime;
            if (_idleElapsedSeconds < _interestItem.Seconds)
            {
                return;
            }

            _idleElapsedSeconds = NoProgress;
            double interest = Math.Floor(_state.BestRollGold * _interestItem.Ratio);
            if (interest > 0)
            {
                _state.GrantGold(interest);
                OnInterestPaid?.Invoke(_interestItem, interest);
            }
        }

        public void Dispose()
        {
            _state.OnItemsChanged -= RefreshInterestItem;
        }

        private void RefreshInterestItem()
        {
            ItemRow interestItem = _itemModifierSource.CalculateModifiers().IdleGoldInterest;
            if (interestItem != _interestItem)
            {
                _idleElapsedSeconds = NoProgress;
            }

            _interestItem = interestItem;
        }
    }
}
