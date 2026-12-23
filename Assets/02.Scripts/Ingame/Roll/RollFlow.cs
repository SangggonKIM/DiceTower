using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    // 한 턴의 흐름: IDLE → (CHARGING) → SHAKING 또는 토스 → SETTLING → SCORING(점수·정산 연출이 끝날 때까지) → IDLE
    // 모든 주사위가 정착해도 착지 PERFECT 판정 창이 남아 있으면 창이 닫힐 때까지 점수를 미룬다.
    public sealed class RollFlow : IQuickRollInput, IChargeRollInput, IRollFlowEvents, IRollTicker
    {
        private const float QuickRollTossPower = 1f;

        private readonly IDiceTub _tub;
        private readonly RollService _rollService;
        private readonly GameState _state;
        private readonly ShakeGauge _shakeGauge;
        private readonly ShakeGradeCalculator _shakeGradeCalculator;
        private readonly IPerfectCatchWindows _perfectCatchWindows;
        private readonly IRollGate _rollGate;
        private readonly NearestDiceFinder _nearestDiceFinder;
        private readonly IRollPresentation _rollPresentation;
        private readonly float _quickShakeSeconds;
        private readonly float _settleTimeoutSeconds;

        private IReadOnlyList<RolledDie> _rolledDice;
        private bool[] _isRevealedByDie;
        private float _phaseElapsedSeconds;
        private bool _isLineupDirty = true;
        private bool _isAllSettled;

        public RollFlow(
            IDiceTub tub,
            RollService rollService,
            GameState state,
            BalanceTable balance,
            ShakeGauge shakeGauge,
            ShakeGradeCalculator shakeGradeCalculator,
            IPerfectCatchWindows perfectCatchWindows,
            IRollGate rollGate,
            NearestDiceFinder nearestDiceFinder,
            IRollPresentation rollPresentation)
        {
            _tub = tub;
            _rollService = rollService;
            _state = state;
            _shakeGauge = shakeGauge;
            _shakeGradeCalculator = shakeGradeCalculator;
            _perfectCatchWindows = perfectCatchWindows;
            _rollGate = rollGate;
            _nearestDiceFinder = nearestDiceFinder;
            _rollPresentation = rollPresentation;
            _quickShakeSeconds = (float)balance.QuickShakeSeconds;
            _settleTimeoutSeconds = (float)balance.SettleTimeoutSeconds;

            _state.OnDiceCountChanged += MarkLineupDirty;
            _tub.OnDieSettled += RevealDie;
            _tub.OnAllSettled += MarkAllSettled;
        }

        public event Action<RollPhase> OnPhaseChanged;

        public event Action<IReadOnlyList<DiceRow>> OnDiceLineupChanged;

        public event Action<int, RolledDie> OnDieRevealed;

        public event Action<DieFaceChange> OnDieFaceRaised;

        public event Action<RollShake> OnShakeGraded;

        public RollPhase Phase { get; private set; } = RollPhase.Idle;

        public double ChargeGaugeValue
        {
            get { return _shakeGauge.Value; }
        }

        public bool TryStartQuickRoll()
        {
            if (!CanStartRoll())
            {
                return false;
            }

            SyncLineupIfDirty();
            BeginQuickShake();
            return true;
        }

        public bool TryBeginCharge()
        {
            if (!CanStartRoll())
            {
                return false;
            }

            SyncLineupIfDirty();
            _shakeGauge.Restart();
            _tub.StartChargeShake();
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
            BeginRoll(shake);
            OnShakeGraded?.Invoke(shake);
            Toss(_shakeGradeCalculator.CalculateTossPower(gaugeValue));
        }

        public void Tick(float deltaTime)
        {
            _phaseElapsedSeconds += deltaTime;
            _perfectCatchWindows.Advance(deltaTime);
            switch (Phase)
            {
                case RollPhase.Idle:
                    SyncLineupIfDirty();
                    break;
                case RollPhase.Charging:
                    _shakeGauge.Advance(deltaTime);
                    _tub.SetShakeGauge((float)_shakeGauge.Value);
                    break;
                case RollPhase.Shaking when _phaseElapsedSeconds >= _quickShakeSeconds:
                    Toss(QuickRollTossPower);
                    break;
                case RollPhase.Settling when _isAllSettled && !_perfectCatchWindows.HasOpenWindow:
                    ScoreRoll();
                    break;
                case RollPhase.Settling when !_isAllSettled && _phaseElapsedSeconds >= _settleTimeoutSeconds:
                    _tub.ForceSettleAll();
                    break;
                case RollPhase.Scoring when !_rollPresentation.IsPresenting:
                    ChangePhase(RollPhase.Idle);
                    break;
            }
        }

        public void Dispose()
        {
            _state.OnDiceCountChanged -= MarkLineupDirty;
            _tub.OnDieSettled -= RevealDie;
            _tub.OnAllSettled -= MarkAllSettled;
        }

        private bool CanStartRoll()
        {
            return Phase == RollPhase.Idle && !_rollGate.IsRollBlocked;
        }

        private void BeginQuickShake()
        {
            _tub.StartShake();
            BeginRoll(RollShake.Quick);
            ChangePhase(RollPhase.Shaking);
        }

        private void BeginRoll(RollShake shake)
        {
            _rolledDice = _rollService.BeginRoll(shake);
            _isRevealedByDie = new bool[_rolledDice.Count];
            _isAllSettled = false;
            _perfectCatchWindows.BeginRoll(_rolledDice.Count);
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
            _isRevealedByDie[dieIndex] = true;
            IReadOnlyList<DieFaceRaise> raises = ApplySettleEffect(dieIndex);
            OnDieRevealed?.Invoke(dieIndex, _rolledDice[dieIndex]);
            foreach (DieFaceRaise raise in raises)
            {
                var change = new DieFaceChange(raise.DieIndex, _rolledDice[raise.DieIndex], raise.RaisedAmount, _isRevealedByDie[raise.DieIndex]);
                OnDieFaceRaised?.Invoke(change);
            }

            _perfectCatchWindows.OpenWindow(dieIndex);
        }

        private IReadOnlyList<DieFaceRaise> ApplySettleEffect(int dieIndex)
        {
            int targetCount = _rollService.CountSettleTargets(dieIndex);
            if (targetCount == 0)
            {
                return Array.Empty<DieFaceRaise>();
            }

            return _rollService.SettleDie(dieIndex, _nearestDiceFinder.FindNearestDice(dieIndex, targetCount));
        }

        private void MarkAllSettled()
        {
            _isAllSettled = true;
        }

        private void ScoreRoll()
        {
            ChangePhase(RollPhase.Scoring);
            _perfectCatchWindows.EndRoll();
            _rollService.CompleteRoll();
            _rolledDice = null;
        }

        private void ChangePhase(RollPhase phase)
        {
            Phase = phase;
            _phaseElapsedSeconds = 0f;
            OnPhaseChanged?.Invoke(phase);
        }
    }
}
