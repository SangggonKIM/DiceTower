using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    // 한 턴의 흐름: IDLE → (CHARGING) → SHAKING 또는 토스 → SETTLING → SCORING → IDLE
    public sealed class RollFlow : IQuickRollInput, IChargeRollInput, IRollFlowEvents, IRollTicker
    {
        private const float QuickRollTossPower = 1f;

        private readonly IDiceTub _tub;
        private readonly RollService _rollService;
        private readonly GameState _state;
        private readonly ShakeGauge _shakeGauge;
        private readonly ShakeGradeCalculator _shakeGradeCalculator;
        private readonly float _quickShakeSeconds;
        private readonly float _settleTimeoutSeconds;

        private IReadOnlyList<RolledDie> _rolledDice;
        private float _phaseElapsedSeconds;
        private bool _isLineupDirty = true;

        public RollFlow(
            IDiceTub tub,
            RollService rollService,
            GameState state,
            BalanceTable balance,
            ShakeGauge shakeGauge,
            ShakeGradeCalculator shakeGradeCalculator)
        {
            _tub = tub;
            _rollService = rollService;
            _state = state;
            _shakeGauge = shakeGauge;
            _shakeGradeCalculator = shakeGradeCalculator;
            _quickShakeSeconds = (float)balance.QuickShakeSeconds;
            _settleTimeoutSeconds = (float)balance.SettleTimeoutSeconds;

            _state.OnDiceCountChanged += MarkLineupDirty;
            _tub.OnDieSettled += RevealDie;
            _tub.OnAllSettled += ScoreRoll;
        }

        public event Action<RollPhase> OnPhaseChanged;

        public event Action<IReadOnlyList<DiceRow>> OnDiceLineupChanged;

        public event Action<int, RolledDie> OnDieRevealed;

        public event Action<RollShake> OnShakeGraded;

        public RollPhase Phase { get; private set; } = RollPhase.Idle;

        public double ChargeGaugeValue
        {
            get { return _shakeGauge.Value; }
        }

        public bool TryStartQuickRoll()
        {
            if (Phase != RollPhase.Idle)
            {
                return false;
            }

            SyncLineupIfDirty();
            _tub.StartShake();
            BeginQuickShake();
            return true;
        }

        public bool TryBeginCharge()
        {
            if (Phase != RollPhase.Idle)
            {
                return false;
            }

            SyncLineupIfDirty();
            _shakeGauge.Restart();
            _tub.StartShake();
            ChangePhase(RollPhase.Charging);
            return true;
        }

        public void ReleaseCharge()
        {
            if (Phase != RollPhase.Charging)
            {
                return;
            }

            if (_shakeGauge.IsTap)
            {
                BeginQuickShake();
                return;
            }

            double gaugeValue = _shakeGauge.Value;
            if (_shakeGradeCalculator.IsCancelled(gaugeValue))
            {
                _tub.StopShake();
                ChangePhase(RollPhase.Idle);
                return;
            }

            RollShake shake = _shakeGradeCalculator.GradeShake(gaugeValue);
            _rolledDice = _rollService.BeginRoll(shake);
            OnShakeGraded?.Invoke(shake);
            Toss(_shakeGradeCalculator.CalculateTossPower(gaugeValue));
        }

        public void Tick(float deltaTime)
        {
            _phaseElapsedSeconds += deltaTime;
            switch (Phase)
            {
                case RollPhase.Idle:
                    SyncLineupIfDirty();
                    break;
                case RollPhase.Charging:
                    _shakeGauge.Advance(deltaTime);
                    break;
                case RollPhase.Shaking when _phaseElapsedSeconds >= _quickShakeSeconds:
                    Toss(QuickRollTossPower);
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

        private void BeginQuickShake()
        {
            _rolledDice = _rollService.BeginRoll(RollShake.Quick);
            ChangePhase(RollPhase.Shaking);
        }

        private void Toss(float tossPower)
        {
            ChangePhase(RollPhase.Settling);
            _tub.Toss(tossPower);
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
