using System;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 기획서 5-1 흔들기 게이지. 간판 룰렛 자리에 겹쳐 뜨는 잭팟 룰렛이다.
    // 밝힐 칸을 실제 판정과 같은 계산기에 물어서, 보이는 칸과 받는 등급이 어긋나지 않는다.
    public sealed class JackpotGaugeView : ViewBase
    {
        [SerializeField] private GameObject _gaugeRoot;
        [SerializeField] private JackpotDialView _dial;
        [SerializeField] private GaugePlateView _plate;
        [SerializeField] private GaugeGradeLook[] _gradeLooks = Array.Empty<GaugeGradeLook>();
        [SerializeField] private GaugeShowMotion _showMotion;
        [SerializeField] private GaugeResultEffects _resultEffects;
        [SerializeField] private GaugeSfx _sfx;
        [Tooltip("TOO HARD에서 바늘이 떨리는 각도. 판정에는 쓰지 않는다.")]
        [SerializeField, Min(0f)] private float _trembleDegrees = 2f;
        [SerializeField, Min(0f)] private float _tremblesPerSecond = 14f;

        private IChargeRollInput _chargeRollInput;
        private ShakeGradeCalculator _gradeCalculator;
        private GaugeSettings _gauge;
        private double _shortestChargeValue;
        private bool _isDismissed;
        private bool _isShowingResult;
        private GaugeGrade _shownGrade;

        public void Construct(IChargeRollInput chargeRollInput, ShakeGradeCalculator gradeCalculator, GaugeSettings gauge, ISfxPlayer sfxPlayer, IGameFeel gameFeel)
        {
            _chargeRollInput = chargeRollInput;
            _gradeCalculator = gradeCalculator;
            _gauge = gauge;
            _shortestChargeValue = gauge.TapSeconds / gauge.FillSeconds;
            _sfx.Construct(sfxPlayer);
            _resultEffects.Construct(gameFeel);
            _dial.PlaceSectors(gauge, FindLook, WriteSectorMark);
            Hide();
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _chargeRollInput.OnPhaseChanged += RestartOnCharge;
            _chargeRollInput.OnShakeGraded += ShowResult;
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnPhaseChanged -= RestartOnCharge;
            _chargeRollInput.OnShakeGraded -= ShowResult;
            Hide();
        }

        // 굴림 상태 머신이 이번 프레임의 게이지를 올린 뒤에 그린다.
        private void LateUpdate()
        {
            if (_chargeRollInput == null)
            {
                return;
            }

            if (_isShowingResult)
            {
                return;
            }

            double gaugeValue = _chargeRollInput.ChargeGaugeValue;
            // 이보다 짧게 떼면 빠른 굴림이 되므로, 충전이 확실해진 뒤에 띄운다.
            bool isCharging = _chargeRollInput.Phase == RollPhase.Charging && gaugeValue >= _shortestChargeValue;
            if (!isCharging || _isDismissed)
            {
                Hide();
                return;
            }

            GaugeGrade grade = _gradeCalculator.IsCancelled(gaugeValue) ? _gauge.Grades[0] : _gradeCalculator.GradeShake(gaugeValue).Grade;
            PlaySectorChange(grade);
            Render(gaugeValue, grade);
            TrembleWhenTooHard(gaugeValue, grade);
        }

        // 창이 가려진 동안에는 손을 뗀 것을 알 수 없어서, 다음 충전 때까지 숨긴다.
        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                _isDismissed = true;
                Hide();
            }
        }

        private void RestartOnCharge(RollPhase phase)
        {
            if (phase == RollPhase.Charging)
            {
                _isDismissed = false;
                Hide();
            }
        }

        private void ShowResult(RollShake shake)
        {
            if (_isDismissed)
            {
                return;
            }

            double gaugeValue = _chargeRollInput.ChargeGaugeValue;
            Render(gaugeValue, shake.Grade);
            _showMotion.Cancel();
            _dial.LightBulbsUpTo(_dial.ToTurn(gaugeValue));
            _isShowingResult = true;
            _resultEffects.Play(FindLook(shake.Grade), _dial.ToTurn(gaugeValue), () => _showMotion.PlayExit(Hide));
        }

        private void Render(double gaugeValue, GaugeGrade grade)
        {
            if (!_gaugeRoot.activeSelf)
            {
                _gaugeRoot.SetActive(true);
                _showMotion.PlayEntrance();
            }

            float turn = _dial.ToTurn(gaugeValue);
            _dial.PointNeedle(turn);
            if (!_showMotion.IsEntering)
            {
                _dial.LightBulbsUpTo(turn);
            }

            if (_shownGrade == grade)
            {
                return;
            }

            _shownGrade = grade;
            GaugeGradeLook look = FindLook(grade);
            _dial.LightGrade(grade, look);
            _plate.ShowGrade(look, look.HasMultiplier ? WriteMultiplier(grade) : string.Empty);
        }

        private void PlaySectorChange(GaugeGrade grade)
        {
            if (_shownGrade != null && _shownGrade != grade)
            {
                _sfx.PlaySectorChange(Array.IndexOf(_gauge.Grades, grade));
            }
        }

        private void TrembleWhenTooHard(double gaugeValue, GaugeGrade grade)
        {
            if (FindLook(grade).ResultMotion == GaugeResultMotion.SlamNeedle)
            {
                float swing = Mathf.Sin(Time.unscaledTime * _tremblesPerSecond * 2f * Mathf.PI);
                _dial.PointNeedle(_dial.ToTurn(gaugeValue) + (swing * _trembleDegrees));
            }
        }

        private void Hide()
        {
            _showMotion.Cancel();
            _resultEffects.Cancel();
            _isShowingResult = false;
            _shownGrade = null;
            _gaugeRoot.SetActive(false);
        }

        private GaugeGradeLook FindLook(GaugeGrade grade)
        {
            foreach (GaugeGradeLook look in _gradeLooks)
            {
                if (look.GradeId == grade.Id)
                {
                    return look;
                }
            }

            throw new InvalidOperationException($"게이지에 등급 {grade.Id}의 모양이 없다.");
        }

        private string WriteSectorMark(GaugeGrade grade)
        {
            GaugeGradeLook look = FindLook(grade);
            return look.HasMultiplier ? WriteMultiplier(grade) : look.SectorMark;
        }

        private static string WriteMultiplier(GaugeGrade grade)
        {
            return "x" + NumberFormatter.FormatMultiplier(grade.GoldMult);
        }
    }
}
