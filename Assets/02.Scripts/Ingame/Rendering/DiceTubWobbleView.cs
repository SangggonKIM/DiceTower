using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.Ingame
{
    // 흔드는 동안 통 전체(구조물·주사위)를 좌우로 떨게 그린다. 물리 좌표는 그대로라 보이기만 한다.
    // 빠른 굴림은 흔들기 시간 동안 줄어들고, 충전은 게이지가 오를수록 빠르고 크게 떨린다.
    public sealed class DiceTubWobbleView : ViewBase
    {
        [SerializeField] private Transform _tubRoot;

        private IChargeRollInput _chargeRollInput;
        private DiceTubSettings _settings;
        private float _quickShakeSeconds;
        private float _phaseElapsedSeconds;
        private Vector3 _restPosition;

        public void Construct(IChargeRollInput chargeRollInput, DiceTubSettings settings, float quickShakeSeconds)
        {
            _chargeRollInput = chargeRollInput;
            _settings = settings;
            _quickShakeSeconds = quickShakeSeconds;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _chargeRollInput.OnPhaseChanged += RestartWobble;
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnPhaseChanged -= RestartWobble;
            _tubRoot.localPosition = _restPosition;
        }

        private void Awake()
        {
            _restPosition = _tubRoot.localPosition;
        }

        private void RestartWobble(RollPhase phase)
        {
            _phaseElapsedSeconds = 0f;
            _tubRoot.localPosition = _restPosition;
        }

        private void Update()
        {
            if (_chargeRollInput == null)
            {
                return;
            }

            RollPhase phase = _chargeRollInput.Phase;
            if (phase != RollPhase.Charging && phase != RollPhase.Shaking)
            {
                return;
            }

            _phaseElapsedSeconds += Time.deltaTime;
            float offset = phase == RollPhase.Charging ? CalculateChargeOffset() : CalculateQuickOffset();
            _tubRoot.localPosition = _restPosition + new Vector3(offset, 0f, 0f);
        }

        private float CalculateQuickOffset()
        {
            float remainingRatio = Mathf.Max(0f, 1f - (_phaseElapsedSeconds / _quickShakeSeconds));
            return Mathf.Sin(_phaseElapsedSeconds * _settings.QuickWobbleFrequency) * _settings.WobbleAmplitude * remainingRatio;
        }

        private float CalculateChargeOffset()
        {
            float gauge = (float)_chargeRollInput.ChargeGaugeValue;
            float frequency = _settings.ChargeWobbleFrequency + (_settings.ChargeWobbleFrequencyPerGauge * gauge);
            float amplitude = _settings.WobbleAmplitude * (_settings.ChargeWobbleAmplitudeScale + gauge);
            return Mathf.Sin(_phaseElapsedSeconds * frequency) * amplitude;
        }
    }
}
