using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Ingame
{
    // 한 턴의 흐름: IDLE → (CHARGING) → SHAKING 또는 토스 → SETTLING → SCORING(점수·정산 연출이 끝날 때까지) → IDLE
    public sealed class RollFlow : IQuickRollInput, IChargeRollInput, IRollFlowEvents, IRollTicker
    {
        private const float QuickRollTossPower = 1f;

        private readonly IDiceTub _tub;
        private readonly RollService _rollService;
        private readonly GameState _state;
        private readonly ShakeGauge _shakeGauge;
        private readonly ShakeGradeCalculator _shakeGradeCalculator;
        private readonly IRollGate _rollGate;
        private readonly IRollGate _endingGate;
        private readonly NearestDiceFinder _nearestDiceFinder;
        private readonly IRollPresentation _rollPresentation;
        private readonly IGiftBoxOpener _giftBoxOpener;
        private readonly DiceLineup _lineup;
        private readonly float _quickShakeSeconds;
        private readonly float _settleTimeoutSeconds;

        private IReadOnlyList<RolledDie> _rolledDice;
        private bool[] _isRevealedByDie;
        private bool[] _isTossedAgainByDie;
        private float _phaseElapsedSeconds;
        private bool _isLineupDirty = true;
        private DiceArrival _nextArrival = DiceArrival.Purchase;
        private bool _isAllSettled;
        private bool _isSettleTimedOut;

        public RollFlow(
            IDiceTub tub,
            RollService rollService,
            GameState state,
            BalanceTable balance,
            ShakeGauge shakeGauge,
            ShakeGradeCalculator shakeGradeCalculator,
            IRollGate rollGate,
            IRollGate endingGate,
            NearestDiceFinder nearestDiceFinder,
            IRollPresentation rollPresentation,
            IGiftBoxOpener giftBoxOpener,
            DiceLineup lineup)
        {
            _lineup = lineup;
            _giftBoxOpener = giftBoxOpener;
            _tub = tub;
            _rollService = rollService;
            _state = state;
            _shakeGauge = shakeGauge;
            _shakeGradeCalculator = shakeGradeCalculator;
            _rollGate = rollGate;
            _endingGate = endingGate;
            _nearestDiceFinder = nearestDiceFinder;
            _rollPresentation = rollPresentation;
            _quickShakeSeconds = (float)balance.QuickShakeSeconds;
            _settleTimeoutSeconds = (float)balance.SettleTimeoutSeconds;

            _state.OnDiceCountChanged += MarkLineupDirty;
            _state.OnFreeDiceAdded += MarkFreeDiceArriving;
            _tub.OnDieSettled += SettleDie;
            _tub.OnDieTossedAgain += AnnounceLuckySixToss;
            _tub.OnAllSettled += MarkAllSettled;
        }

        public event Action<RollPhase> OnPhaseChanged;

        public event Action<IReadOnlyList<DiceRow>> OnDiceLineupChanged;

        public event Action<int, RolledDie> OnDieRevealed;

        public event Action<int, RolledDie> OnLuckySixLanded;

        public event Action<int> OnLuckySixTossed;

        public event Action<DieFaceChange> OnDieFaceRaised;

        public event Action<int, DiceRow> OnDieRankedUp;

        public event Action<RollShake> OnShakeGraded;

        public RollPhase Phase { get; private set; } = RollPhase.Idle;

        public double ChargeGaugeValue
        {
            get { return _shakeGauge.Value; }
        }

        public bool TryStartAutoRoll()
        {
            return TryStartQuickShake(isAutoRoll: true);
        }

        public bool TryBeginCharge()
        {
            if (!TryPrepareRoll())
            {
                return false;
            }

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
                BeginQuickShake(isAutoRoll: false);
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
            BeginRoll(shake, isAutoRoll: false);
            OnShakeGraded?.Invoke(shake);
            Toss(_shakeGradeCalculator.CalculateTossPower(gaugeValue));
        }

        public void Tick(float gameDeltaTime, float realDeltaTime)
        {
            _phaseElapsedSeconds += gameDeltaTime;
            switch (Phase)
            {
                case RollPhase.Idle:
                    SyncLineupIfDirty();
                    break;
                case RollPhase.Charging:
                    _shakeGauge.Advance(realDeltaTime);
                    _tub.SetShakeGauge((float)_shakeGauge.Value);
                    break;
                case RollPhase.Shaking when _phaseElapsedSeconds >= _quickShakeSeconds:
                    Toss(QuickRollTossPower);
                    break;
                case RollPhase.Settling when _isAllSettled:
                    ScoreRoll();
                    break;
                case RollPhase.Settling when !_isAllSettled && _phaseElapsedSeconds >= _settleTimeoutSeconds:
                    _isSettleTimedOut = true;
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
            _state.OnFreeDiceAdded -= MarkFreeDiceArriving;
            _tub.OnDieSettled -= SettleDie;
            _tub.OnDieTossedAgain -= AnnounceLuckySixToss;
            _tub.OnAllSettled -= MarkAllSettled;
        }

        // 기다리던 주사위를 먼저 넣어야 입구가 열려 굴림이 막힌다. 순서가 바뀌면 입장 연출이 통째로 건너뛰어진다.
        private bool TryPrepareRoll()
        {
            if (Phase != RollPhase.Idle)
            {
                return false;
            }

            SyncLineupIfDirty();
            return !_rollGate.IsRollBlocked;
        }

        private bool TryStartQuickShake(bool isAutoRoll)
        {
            if (!TryPrepareRoll())
            {
                return false;
            }

            BeginQuickShake(isAutoRoll);
            return true;
        }

        private void BeginQuickShake(bool isAutoRoll)
        {
            _tub.StartShake();
            BeginRoll(RollShake.Quick, isAutoRoll);
            ChangePhase(RollPhase.Shaking);
        }

        private void BeginRoll(RollShake shake, bool isAutoRoll)
        {
            _rolledDice = _rollService.BeginRoll(shake, _lineup.Dice, isAutoRoll);
            _isRevealedByDie = new bool[_rolledDice.Count];
            _isTossedAgainByDie = new bool[_rolledDice.Count];
            _isAllSettled = false;
            _isSettleTimedOut = false;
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

        private void MarkFreeDiceArriving()
        {
            _nextArrival = DiceArrival.FreeDiceRain;
        }

        // 굴리는 도중에 늘어난 주사위는 이번 굴림이 끝난 뒤(IDLE) 통에 넣는다. 엔딩 중에는 폭죽과 빈 통 위로 쏟아지지 않게 닫힐 때까지 미룬다.
        private void SyncLineupIfDirty()
        {
            if (!_isLineupDirty || _endingGate.IsRollBlocked)
            {
                return;
            }

            _isLineupDirty = false;
            _lineup.Apply(_rollService.ListOwnedDice());
            _tub.SetDieCount(_lineup.Dice.Count, _nextArrival);
            _nextArrival = DiceArrival.Purchase;
            OnDiceLineupChanged?.Invoke(new List<DiceRow>(_lineup.Dice));
            foreach (int dieIndex in _lineup.RankedUpIndices)
            {
                OnDieRankedUp?.Invoke(dieIndex, _lineup.Dice[dieIndex]);
            }
        }

        private void SettleDie(int dieIndex)
        {
            _giftBoxOpener.TryOpenGift(dieIndex);
            bool isFirstLuckySix = _rolledDice[dieIndex].IsLuckySixRerolled && !_isTossedAgainByDie[dieIndex];
            if (!isFirstLuckySix)
            {
                RevealDie(dieIndex);
                return;
            }

            _isTossedAgainByDie[dieIndex] = true;
            OnLuckySixLanded?.Invoke(dieIndex, _rolledDice[dieIndex]);
            if (_isSettleTimedOut)
            {
                RevealDie(dieIndex);
                return;
            }

            _tub.TossDieAgain(dieIndex);
        }

        private void AnnounceLuckySixToss(int dieIndex)
        {
            OnLuckySixTossed?.Invoke(dieIndex);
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
