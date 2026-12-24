using System;
using Game.Core;

namespace Game.Ingame
{
    // 기획서 12절: IDLE 상태에서만 간격 타이머가 흐르고, 다 차면 빠른 굴림을 시작한다(흔들기 보너스 없음).
    // 해금되면 바로 켜진 상태로 시작한다. 켬/끔은 저장하지 않는다.
    public sealed class AutoRollTimer : IAutoRollToggle, IRollTicker
    {
        private readonly IQuickRollInput _quickRollInput;
        private readonly GameState _state;
        private readonly IUpgradeModifierSource _upgradeModifierSource;

        private float _idleElapsedSeconds;

        public AutoRollTimer(IQuickRollInput quickRollInput, GameState state, IUpgradeModifierSource upgradeModifierSource)
        {
            _quickRollInput = quickRollInput;
            _state = state;
            _upgradeModifierSource = upgradeModifierSource;

            RefreshUnlock();
            IsEnabled = IsUnlocked;

            _state.OnUpgradeLevelChanged += RefreshUnlockByUpgrade;
            _quickRollInput.OnPhaseChanged += ResetTimerOnRollStart;
        }

        public event Action OnAutoRollChanged;

        public bool IsUnlocked { get; private set; }

        public bool IsEnabled { get; private set; }

        public float IntervalSeconds { get; private set; }

        public float RemainingSeconds
        {
            get { return Math.Max(0f, IntervalSeconds - _idleElapsedSeconds); }
        }

        public bool IsCountingDown
        {
            get { return IsEnabled && _quickRollInput.Phase == RollPhase.Idle; }
        }

        public void ToggleEnabled()
        {
            if (!IsUnlocked)
            {
                return;
            }

            IsEnabled = !IsEnabled;
            _idleElapsedSeconds = 0f;
            OnAutoRollChanged?.Invoke();
        }

        public void Tick(float gameDeltaTime, float realDeltaTime)
        {
            if (!IsCountingDown)
            {
                return;
            }

            _idleElapsedSeconds += realDeltaTime;
            if (_idleElapsedSeconds >= IntervalSeconds)
            {
                _quickRollInput.TryStartAutoRoll();
            }
        }

        public void Dispose()
        {
            _state.OnUpgradeLevelChanged -= RefreshUnlockByUpgrade;
            _quickRollInput.OnPhaseChanged -= ResetTimerOnRollStart;
        }

        private void RefreshUnlockByUpgrade(string upgradeId, int level)
        {
            bool wasUnlocked = IsUnlocked;
            RefreshUnlock();
            if (!wasUnlocked && IsUnlocked)
            {
                IsEnabled = true;
            }

            // AUTO LEVER를 버려서 다시 잠길 수 있다.
            IsEnabled &= IsUnlocked;
            OnAutoRollChanged?.Invoke();
        }

        private void RefreshUnlock()
        {
            UpgradeModifiers modifiers = _upgradeModifierSource.CalculateModifiers();
            IsUnlocked = modifiers.IsAutoRollUnlocked;
            IntervalSeconds = (float)modifiers.AutoRollIntervalSeconds;
        }

        // 손으로 굴려도 다음 자동 굴림까지 간격을 처음부터 다시 센다.
        private void ResetTimerOnRollStart(RollPhase phase)
        {
            if (phase != RollPhase.Idle)
            {
                _idleElapsedSeconds = 0f;
            }
        }
    }
}
