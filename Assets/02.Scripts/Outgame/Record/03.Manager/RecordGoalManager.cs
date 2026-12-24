using System;
using Game.Core;
using Game.Data;

namespace Game.Outgame.Record
{
    // 클리어 뒤 무한 모드의 기록 목표: 한 번의 굴림으로 ClearGold × RecordGoalStep^k를 넘기는 것.
    // 저장하지 않고 최고 굴림 골드에서 계산한다. 첫 클리어 굴림은 엔딩이 따로 축하하므로 알리지 않는다.
    public sealed class RecordGoalManager : IDisposable
    {
        private readonly GameState _state;
        private readonly RollService _rollService;
        private readonly double _clearGold;
        private readonly double _recordGoalStep;

        private int _reachedTier;
        private bool _wasCleared;

        public RecordGoalManager(GameState state, RollService rollService, BalanceTable balance)
        {
            _state = state;
            _rollService = rollService;
            _clearGold = balance.ClearGold;
            _recordGoalStep = balance.RecordGoalStep;
            _reachedTier = CalculateReachedTier();
            _wasCleared = state.IsCleared;

            _rollService.OnRollCompleted += CheckRecordGoal;
        }

        // 넘은 기록 목표 금액.
        public event Action<double> OnRecordGoalReached;

        public double NextGoal
        {
            get { return EconomyCalculator.CalculateRecordGoal(_reachedTier + 1, _clearGold, _recordGoalStep); }
        }

        public double BestRollGold
        {
            get { return _state.BestRollGold; }
        }

        public bool IsCleared
        {
            get { return _state.IsCleared; }
        }

        public void Dispose()
        {
            _rollService.OnRollCompleted -= CheckRecordGoal;
        }

        private int CalculateReachedTier()
        {
            return EconomyCalculator.CalculateReachedRecordTier(_state.BestRollGold, _clearGold, _recordGoalStep);
        }

        private void CheckRecordGoal(RollResult result)
        {
            bool isFirstClearRoll = !_wasCleared && _state.IsCleared;
            _wasCleared = _state.IsCleared;
            int reachedTier = CalculateReachedTier();
            if (reachedTier <= _reachedTier)
            {
                return;
            }

            _reachedTier = reachedTier;
            if (!isFirstClearRoll)
            {
                OnRecordGoalReached?.Invoke(EconomyCalculator.CalculateRecordGoal(reachedTier, _clearGold, _recordGoalStep));
            }
        }
    }
}
