using System;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 기획서 5-1 흔들기 게이지. 충전 중에만 보이고, 골드 배율이 가장 큰 등급(PERFECT) 구간을 표시한다.
    // 손을 떼면 등급 이름을 등급 색으로 잠깐 띄운다.
    public sealed class ShakeGaugeView : ViewBase
    {
        [SerializeField] private GameObject _gaugeRoot;
        [SerializeField] private RectTransform _fill;
        [SerializeField] private RectTransform _bestGradeZone;
        [SerializeField] private TimedStatusText _gradeText;
        [SerializeField] private ShakeGradeStyle[] _gradeStyles;
        [SerializeField] private Color _unknownGradeColor = Color.white;

        private IChargeRollInput _chargeRollInput;
        private double _maxGaugeValue;

        public void Construct(IChargeRollInput chargeRollInput, GaugeSettings gauge)
        {
            _chargeRollInput = chargeRollInput;
            _maxGaugeValue = gauge.MaxValue;
            PlaceBestGradeZone(gauge);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _chargeRollInput.OnShakeGraded += ShowGrade;
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnShakeGraded -= ShowGrade;
        }

        private void Update()
        {
            bool isCharging = _chargeRollInput != null && _chargeRollInput.Phase == RollPhase.Charging;
            if (_gaugeRoot.activeSelf != isCharging)
            {
                _gaugeRoot.SetActive(isCharging);
            }

            if (isCharging)
            {
                _fill.anchorMax = new Vector2(ToBarPosition(_chargeRollInput.ChargeGaugeValue), 1f);
            }
        }

        private void PlaceBestGradeZone(GaugeSettings gauge)
        {
            GaugeGrade bestGrade = gauge.Grades[0];
            foreach (GaugeGrade grade in gauge.Grades)
            {
                if (grade.GoldMult > bestGrade.GoldMult)
                {
                    bestGrade = grade;
                }
            }

            _bestGradeZone.anchorMin = new Vector2(ToBarPosition(bestGrade.Min), 0f);
            _bestGradeZone.anchorMax = new Vector2(ToBarPosition(bestGrade.Max), 1f);
        }

        private float ToBarPosition(double gaugeValue)
        {
            return Mathf.Clamp01((float)(gaugeValue / _maxGaugeValue));
        }

        private void ShowGrade(RollShake shake)
        {
            ShakeGradeStyle style = FindStyle(shake.Grade.Id);
            string label = style != null ? style.Label : shake.Grade.Id.ToUpperInvariant();
            _gradeText.Show(label, style != null ? style.Color : _unknownGradeColor);
        }

        private ShakeGradeStyle FindStyle(string gradeId)
        {
            foreach (ShakeGradeStyle style in _gradeStyles)
            {
                if (style.GradeId == gradeId)
                {
                    return style;
                }
            }

            return null;
        }

        [Serializable]
        private sealed class ShakeGradeStyle
        {
            public string GradeId;
            public string Label;
            public Color Color = Color.white;
        }
    }
}
