using Game.Common;
using Game.Core;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 굴리는 동안 통에서 나는 소리: 흔드는 덜그럭 → 던지는 휘익 → 부딪힘 → 눈 공개 틱.
    public sealed class RollSfxPresenter : ViewBase
    {
        private const int LowestFace = 1;

        [SerializeField] private SfxData _shakeRattleSfx;
        [SerializeField] private SfxIntensityData _shakeIntensity;
        [Tooltip("빠른 굴림·자동 굴림은 게이지가 없어서 이 세기로 낸다.")]
        [SerializeField, Range(0f, 1f)] private float _quickShakeIntensity = 0.4f;
        [SerializeField] private SfxData _tossSfx;
        [SerializeField] private SfxData _landSfx;
        [SerializeField] private SfxIntensityData _landIntensity;
        [SerializeField] private SfxData _revealTickSfx;
        [SerializeField] private PitchLadderData _faceLadder;

        private ISfxPlayer _sfxPlayer;
        private ISfxLoopPlayer _sfxLoopPlayer;
        private IRollFlowEvents _rollEvents;
        private IChargeRollInput _chargeRollInput;
        private IDiceImpactEvents _impactEvents;
        private IDiceTubEntrance _entrance;
        private double _maxGaugeValue;

        public void Construct(
            ISfxPlayer sfxPlayer,
            ISfxLoopPlayer sfxLoopPlayer,
            IRollFlowEvents rollEvents,
            IChargeRollInput chargeRollInput,
            IDiceImpactEvents impactEvents,
            IDiceTubEntrance entrance,
            double maxGaugeValue)
        {
            _entrance = entrance;
            _sfxPlayer = sfxPlayer;
            _sfxLoopPlayer = sfxLoopPlayer;
            _rollEvents = rollEvents;
            _chargeRollInput = chargeRollInput;
            _impactEvents = impactEvents;
            _maxGaugeValue = maxGaugeValue;
            CompleteBinding();
        }

        private bool IsShaking
        {
            get { return _rollEvents.Phase == RollPhase.Charging || _rollEvents.Phase == RollPhase.Shaking; }
        }

        protected override void Subscribe()
        {
            _rollEvents.OnPhaseChanged += PlayByPhase;
            _rollEvents.OnDieRevealed += PlayRevealTick;
            _impactEvents.OnDiceImpact += PlayLanding;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnPhaseChanged -= PlayByPhase;
            _rollEvents.OnDieRevealed -= PlayRevealTick;
            _impactEvents.OnDiceImpact -= PlayLanding;
            _sfxLoopPlayer.StopSfxLoop();
        }

        private void Update()
        {
            if (_rollEvents != null && _rollEvents.Phase == RollPhase.Charging)
            {
                ShapeRattle(Mathf.Clamp01((float)(_chargeRollInput.ChargeGaugeValue / _maxGaugeValue)));
            }
        }

        private void PlayByPhase(RollPhase phase)
        {
            if (IsShaking)
            {
                _sfxLoopPlayer.PlaySfxLoop(_shakeRattleSfx);
                ShapeRattle(phase == RollPhase.Shaking ? _quickShakeIntensity : 0f);
                return;
            }

            _sfxLoopPlayer.StopSfxLoop();
            if (phase == RollPhase.Settling)
            {
                _sfxPlayer.PlaySfx(_tossSfx);
            }
        }

        private void ShapeRattle(float intensity)
        {
            _sfxLoopPlayer.ShapeSfxLoop(_shakeIntensity.ShapeAtIntensity(intensity));
        }

        // 흔드는 동안의 부딪힘은 덜그럭 루프가, 공짜 주사위의 부딪힘은 쏟아지는 소리가 이미 들려준다.
        private void PlayLanding(float strength)
        {
            if (!IsShaking && !_entrance.IsFreeDiceEntering)
            {
                _sfxPlayer.PlaySfx(_landSfx, _landIntensity.ShapeAtIntensity(strength));
            }
        }

        private void PlayRevealTick(int dieIndex, RolledDie rolledDie)
        {
            _sfxPlayer.PlaySfx(_revealTickSfx, _faceLadder.ShapeAtStep(rolledDie.Face - LowestFace));
        }
    }
}
