using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    // 한 턴의 흐름: IDLE → SHAKING → (토스) → SETTLING → SCORING → IDLE
    public sealed class RollFlow : IQuickRollInput, IRollFlowEvents, IRollTicker
    {
        private const float QuickRollTossPower = 1f;

        private readonly IDiceTub _tub;
        private readonly RollService _rollService;
        private readonly GameState _state;
        private readonly float _quickShakeSeconds;
        private readonly float _settleTimeoutSeconds;

        private IReadOnlyList<RolledDie> _rolledDice;
        private float _phaseElapsedSeconds;
        private bool _isLineupDirty = true;

        public RollFlow(IDiceTub tub, RollService rollService, GameState state, BalanceTable balance)
        {
            _tub = tub;
            _rollService = rollService;
            _state = state;
            _quickShakeSeconds = (float)balance.QuickShakeSeconds;
            _settleTimeoutSeconds = (float)balance.SettleTimeoutSeconds;

            _state.OnDiceCountChanged += MarkLineupDirty;
            _tub.OnDieSettled += RevealDie;
            _tub.OnAllSettled += ScoreRoll;
        }

        public event Action<RollPhase> OnPhaseChanged;

        public event Action<IReadOnlyList<DiceRow>> OnDiceLineupChanged;

        public event Action<int, RolledDie> OnDieRevealed;

        public RollPhase Phase { get; private set; } = RollPhase.Idle;

        public bool TryStartQuickRoll()
        {
            if (Phase != RollPhase.Idle)
            {
                return false;
            }

            SyncLineupIfDirty();
            _rolledDice = _rollService.BeginRoll();
            _tub.StartShake();
            ChangePhase(RollPhase.Shaking);
            return true;
        }

        public void Tick(float deltaTime)
        {
            _phaseElapsedSeconds += deltaTime;
            switch (Phase)
            {
                case RollPhase.Idle:
                    SyncLineupIfDirty();
                    break;
                case RollPhase.Shaking when _phaseElapsedSeconds >= _quickShakeSeconds:
                    ChangePhase(RollPhase.Settling);
                    _tub.Toss(QuickRollTossPower);
                    break;
                case RollPhase.Settling when _phaseElapsedSeconds >= _settleTimeoutSeconds:
                    _tub.ForceSettleAll();
                    break;
            }
        }

        public void Dispose()
        {
            _state.OnDiceCountChanged -= MarkLineupDirty;
            _tub.OnDieSettled -= RevealDie;
            _tub.OnAllSettled -= ScoreRoll;
        }

        private void MarkLineupDirty(int totalDiceCount)
        {
            _isLineupDirty = true;
        }

        // 굴리는 도중에 늘어난 주사위는 이번 굴림이 끝난 뒤(IDLE) 통에 넣는다.
        private void SyncLineupIfDirty()
        {
            if (!_isLineupDirty)
            {
                return;
            }

            _isLineupDirty = false;
            List<DiceRow> lineup = _rollService.ListOwnedDice();
            _tub.SetDieCount(lineup.Count);
            OnDiceLineupChanged?.Invoke(lineup);
        }

        private void RevealDie(int dieIndex)
        {
            OnDieRevealed?.Invoke(dieIndex, _rolledDice[dieIndex]);
        }

        private void ScoreRoll()
        {
            ChangePhase(RollPhase.Scoring);
            _rollService.CompleteRoll();
            _rolledDice = null;
            ChangePhase(RollPhase.Idle);
        }

        private void ChangePhase(RollPhase phase)
        {
            Phase = phase;
            _phaseElapsedSeconds = 0f;
            OnPhaseChanged?.Invoke(phase);
        }
    }
}
