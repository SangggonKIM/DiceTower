using System;
using Game.Data;

namespace Game.Core
{
    // 기획서 5-1: 손을 뗀 순간의 게이지로 등급(이번 굴림 골드 배율)과 토스 세기를 정한다.
    public sealed class ShakeGradeCalculator
    {
        private readonly GaugeSettings _gauge;

        public ShakeGradeCalculator(GaugeSettings gauge)
        {
            _gauge = gauge;
        }

        public bool IsCancelled(double gaugeValue)
        {
            return gaugeValue < _gauge.CancelBelow;
        }

        public RollShake GradeShake(double gaugeValue)
        {
            double clampedValue = Math.Min(gaugeValue, _gauge.MaxValue);
            GaugeGrade[] grades = _gauge.Grades;
            for (int gradeIndex = 0; gradeIndex < grades.Length; gradeIndex++)
            {
                GaugeGrade grade = grades[gradeIndex];
                bool isLastGrade = gradeIndex == grades.Length - 1;
                bool isBelowMax = clampedValue < grade.Max || (isLastGrade && clampedValue <= grade.Max);
                if (clampedValue >= grade.Min && isBelowMax)
                {
                    return RollShake.Charged(grade);
                }
            }

            throw new InvalidOperationException($"BalanceTable.Gauge.Grades에 게이지 {gaugeValue}가 들어갈 등급이 없다.");
        }

        public float CalculateTossPower(double gaugeValue)
        {
            return (float)(_gauge.TossPowerBase + _gauge.TossPowerScale * Math.Min(gaugeValue, _gauge.MaxValue));
        }
    }
}
