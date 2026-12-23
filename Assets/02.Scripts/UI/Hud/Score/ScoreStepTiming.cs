using System;
using UnityEngine;

namespace Game.UI
{
    // 점수 스텝 간격. 굴림마다 처음 간격에서 시작해 점점 빨라지고, 정산까지 합친 연출이 최대 시간을 넘지 않는다.
    [Serializable]
    public sealed class ScoreStepTiming
    {
        [SerializeField, Min(0.01f)] private float _firstIntervalSeconds = 0.18f;
        [Tooltip("스텝마다 간격에 곱하는 비율. 0.92면 8%씩 짧아진다.")]
        [SerializeField, Range(0.5f, 1f)] private float _intervalRatio = 0.92f;
        [SerializeField, Min(0.01f)] private float _minIntervalSeconds = 0.06f;
        [Tooltip("마지막 틱과 최종 점수 사이의 정적.")]
        [SerializeField, Min(0f)] private float _silenceSeconds = 0.15f;
        [Tooltip("점수 시작부터 동전 정산이 끝날 때까지의 최대 시간(x1 배속). 목표 돌파 히트스톱이 이 뒤에 더해지므로 3초보다 조금 짧게 둔다.")]
        [SerializeField, Min(1f)] private float _maxTotalSeconds = 2.9f;

        public float SilenceSeconds
        {
            get { return _silenceSeconds; }
        }

        // reservedSeconds: 스텝 말고 최종 점수·정산이 쓰는 시간.
        public int CountStepsThatFit(float reservedSeconds)
        {
            float remainingSeconds = CalculateStepBudget(reservedSeconds);
            int stepCount = 1;
            while (remainingSeconds >= CalculateInterval(stepCount - 1))
            {
                remainingSeconds -= CalculateInterval(stepCount - 1);
                stepCount++;
            }

            return stepCount;
        }

        // 묶어도 스텝이 넘치면(족보·배수만으로 가득 찬 경우) 간격 전체를 같은 비율로 줄인다.
        public float[] CalculateIntervals(int stepCount, float reservedSeconds)
        {
            var intervals = new float[Math.Max(0, stepCount - 1)];
            float totalSeconds = 0f;
            for (int stepIndex = 0; stepIndex < intervals.Length; stepIndex++)
            {
                intervals[stepIndex] = CalculateInterval(stepIndex);
                totalSeconds += intervals[stepIndex];
            }

            float budgetSeconds = CalculateStepBudget(reservedSeconds);
            if (totalSeconds > budgetSeconds)
            {
                for (int stepIndex = 0; stepIndex < intervals.Length; stepIndex++)
                {
                    intervals[stepIndex] *= budgetSeconds / totalSeconds;
                }
            }

            return intervals;
        }

        private float CalculateStepBudget(float reservedSeconds)
        {
            return Mathf.Max(0f, _maxTotalSeconds - reservedSeconds - _silenceSeconds);
        }

        private float CalculateInterval(int stepIndex)
        {
            return Mathf.Max(_minIntervalSeconds, _firstIntervalSeconds * Mathf.Pow(_intervalRatio, stepIndex));
        }
    }
}
