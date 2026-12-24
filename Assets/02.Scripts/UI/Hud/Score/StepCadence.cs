using System;
using UnityEngine;

namespace Game.UI
{
    // 처음 간격에서 시작해 스텝마다 짧아지는 박자.
    [Serializable]
    public sealed class StepCadence
    {
        [SerializeField, Min(0.01f)] private float _firstIntervalSeconds;
        [Tooltip("스텝마다 간격에 곱하는 비율. 0.92면 8%씩 짧아진다.")]
        [SerializeField, Range(0.5f, 1f)] private float _intervalRatio;
        [SerializeField, Min(0.01f)] private float _minIntervalSeconds;

        public StepCadence(float firstIntervalSeconds, float intervalRatio, float minIntervalSeconds)
        {
            _firstIntervalSeconds = firstIntervalSeconds;
            _intervalRatio = intervalRatio;
            _minIntervalSeconds = minIntervalSeconds;
        }

        public float CalculateInterval(int stepIndex)
        {
            return Mathf.Max(_minIntervalSeconds, _firstIntervalSeconds * Mathf.Pow(_intervalRatio, stepIndex));
        }

        public int CountStepsThatFit(float budgetSeconds)
        {
            float remainingSeconds = budgetSeconds;
            int stepCount = 1;
            while (remainingSeconds >= CalculateInterval(stepCount - 1))
            {
                remainingSeconds -= CalculateInterval(stepCount - 1);
                stepCount++;
            }

            return stepCount;
        }
    }
}
