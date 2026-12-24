using DG.Tweening;
using Game.Common;
using Game.Core;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // ROLL 버튼 슬롯머신. 흔드는 동안 레버가 당겨지고 릴이 돌다가, 놓으면 R·O·L·L이 등급 색으로 차례로 선다.
    public sealed class RollSlotPresenter : ViewBase
    {
        [SerializeField] private SlotReelsView _reels;
        [SerializeField] private SlotLeverView _lever;
        [SerializeField] private SlotMachineFeel _machineFeel;
        [SerializeField] private SlotSfx _slotSfx;
        [Tooltip("첫 단계는 등급이 없는 굴림(짧게 누르기, 자동 굴림)에 쓴다.")]
        [SerializeField] private SlotGradeTier[] _tiers;
        [Tooltip("짧게 누르기·자동 굴림은 게이지가 없어서 이 세기로 돈다.")]
        [SerializeField, Range(0f, 1f)] private float _quickSpinIntensity = 0.35f;

        private IChargeRollInput _chargeRollInput;
        private IDiceTubEntrance _entrance;
        private double _maxGaugeValue;
        private bool _isSpinning;
        private SlotGradeTier _gradedTier;
        private Sequence _stopping;

        public void Construct(IChargeRollInput chargeRollInput, IDiceTubEntrance entrance, ISfxPlayer sfxPlayer, double maxGaugeValue)
        {
            _chargeRollInput = chargeRollInput;
            _entrance = entrance;
            _maxGaugeValue = maxGaugeValue;
            _slotSfx.Construct(sfxPlayer);
            CompleteBinding();
        }

        private float SpinIntensity
        {
            get
            {
                return _chargeRollInput.Phase == RollPhase.Charging
                    ? Mathf.Clamp01((float)(_chargeRollInput.ChargeGaugeValue / _maxGaugeValue))
                    : _quickSpinIntensity;
            }
        }

        protected override void Subscribe()
        {
            _chargeRollInput.OnPhaseChanged += MoveMachine;
            _chargeRollInput.OnShakeGraded += RememberGrade;
            _entrance.OnEntranceOpenChanged += ShowRestAfterEntrance;
            ShowRest();
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnPhaseChanged -= MoveMachine;
            _chargeRollInput.OnShakeGraded -= RememberGrade;
            _entrance.OnEntranceOpenChanged -= ShowRestAfterEntrance;
            _stopping?.Kill();
            _isSpinning = false;
        }

        private void Update()
        {
            if (!_isSpinning)
            {
                return;
            }

            float intensity = SpinIntensity;
            _reels.Spin(intensity);
            _slotSfx.TickWhileSpinning(intensity);
            if (_chargeRollInput.Phase == RollPhase.Charging)
            {
                _machineFeel.Rumble(intensity);
            }
        }

        private void MoveMachine(RollPhase phase)
        {
            switch (phase)
            {
                case RollPhase.Charging:
                    StartSpin();
                    _machineFeel.Squeeze();
                    break;
                case RollPhase.Shaking:
                    ShakeQuickly();
                    break;
                case RollPhase.Settling when _isSpinning:
                    StopSpin(_gradedTier ?? _tiers[0]);
                    break;
                case RollPhase.Idle when _isSpinning:
                    CancelSpin();
                    break;
                default:
                    ShowRestUnlessStopping();
                    break;
            }
        }

        // 자동 굴림은 누르는 과정이 없어서 레버부터 당긴다.
        private void ShakeQuickly()
        {
            if (!_isSpinning)
            {
                StartSpin();
            }

            _machineFeel.Pop(_tiers[0]);
        }

        private void StartSpin()
        {
            _stopping?.Kill();
            _gradedTier = null;
            _isSpinning = true;
            _reels.Spin(0f);
            _lever.Pull();
            _slotSfx.PlayLever();
        }

        private void RememberGrade(RollShake shake)
        {
            _gradedTier = FindTier(shake.Grade.Id);
        }

        private SlotGradeTier FindTier(string gradeId)
        {
            foreach (SlotGradeTier tier in _tiers)
            {
                if (tier.GradeId == gradeId)
                {
                    return tier;
                }
            }

            return _tiers[0];
        }

        private void StopSpin(SlotGradeTier tier)
        {
            _isSpinning = false;
            _lever.LetGo();
            _machineFeel.Pop(tier);
            _reels.ShowGrade(tier.Color);
            _stopping = DOTween.Sequence().SetUpdate(true)
                .Append(_reels.CreateStop(_slotSfx.PlayReelStop))
                .AppendCallback(() => Celebrate(tier));
            AppendLetterWaves(tier);
            _stopping.OnComplete(ShowRest);
        }

        private void Celebrate(SlotGradeTier tier)
        {
            _machineFeel.Celebrate(tier);
            _slotSfx.PlayPayout(tier);
        }

        private void AppendLetterWaves(SlotGradeTier tier)
        {
            float celebrationStart = _stopping.Duration();
            for (int waveIndex = 0; waveIndex < tier.LetterWaveCount; waveIndex++)
            {
                int startedWaveIndex = waveIndex;
                float waveStart = celebrationStart + (waveIndex * _reels.WaveSeconds);
                _stopping.Insert(waveStart, _reels.CreateLetterWave(tier.LetterHopSlots));
                _stopping.InsertCallback(waveStart, () => _slotSfx.PlayLetterWave(startedWaveIndex));
            }

            float restSeconds = celebrationStart + tier.HoldSeconds - _stopping.Duration();
            _stopping.AppendInterval(Mathf.Max(0f, restSeconds));
        }

        private void CancelSpin()
        {
            _isSpinning = false;
            _lever.LetGo();
            _machineFeel.Pop(_tiers[0]);
            ShowRest();
            _stopping = _reels.CreateStop(_slotSfx.PlayReelStop).SetUpdate(true);
        }

        private void ShowRestAfterEntrance(bool isEntranceOpen)
        {
            ShowRestUnlessStopping();
        }

        private void ShowRestUnlessStopping()
        {
            if (!_isSpinning && !_stopping.IsActive())
            {
                ShowRest();
            }
        }

        private void ShowRest()
        {
            bool isIdle = _chargeRollInput.Phase == RollPhase.Idle;
            if (isIdle && !_entrance.IsEntranceOpen)
            {
                _reels.ShowReady();
            }
            else
            {
                _reels.ShowLocked(isLoading: isIdle);
            }
        }
    }
}
