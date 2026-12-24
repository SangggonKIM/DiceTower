using System;
using UnityEngine;

namespace Game.UI
{
    // 점수 스텝 간격. 주사위는 빠르게 쌓고 보너스 줄은 하나씩 읽히게 천천히 붙는다. 정산까지 합친 연출이 최대 시간을 넘지 않는다.
    [Serializable]
    public sealed class ScoreStepTiming
    {
        [SerializeField] private StepCadence _diceCadence = new StepCadence(0.12f, 0.9f, 0.05f);
        [Tooltip("보너스 줄(족보·배수)이 하나씩 나오는 박자. 줄마다 소리가 반음씩 올라 세 박이 짧아지는 만큼(0.944배) 간격도 줄인다.")]
        [SerializeField] private StepCadence _bonusCadence = new StepCadence(0.39f, 0.944f, 0.1f);
        [Tooltip("주사위 점수를 쌓는 데 쓰는 최대 시간. 주사위가 많으면 이 안에 들어오게 묶는다.")]
        [SerializeField, Min(0.05f)] private float _maxDiceSeconds = 0.55f;
        [Tooltip("마지막 보너스 줄부터 최종 점수까지. 세 박을 다 때리고 잠깐 조용해진 뒤, 넷째 박 자리에 최종 점수가 온다.")]
        [SerializeField, Min(0f)] private float _lastBonusHoldSeconds = 0.37f;
        [Tooltip("보너스 줄이 없을 때 마지막 주사위와 최종 점수 사이의 정적.")]
        [SerializeField, Min(0f)] private float _silenceSeconds = 0.15f;
        [Tooltip("점수 시작부터 동전 정산이 끝날 때까지의 최대 시간(x1 배속). 목표 돌파 히트스톱이 이 뒤에 더해지므로 3초보다 조금 짧게 둔다.")]
        [SerializeField, Min(1f)] private float _maxTotalSeconds = 2.9f;

        public int CountDiceStepsThatFit()
        {
            return _diceCadence.CountStepsThatFit(_maxDiceSeconds);
        }

        // 스텝마다 다음 스텝까지 기다리는 시간. 마지막 스텝은 최종 점수까지 기다린다.
        // reservedSeconds: 스텝 말고 최종 점수·정산이 쓰는 시간. 보너스 줄이 많아 넘치면 보너스 간격만 같은 비율로 줄인다.
        public float[] CalculateIntervals(int diceStepCount, int bonusStepCount, float reservedSeconds)
        {
            var intervals = new float[diceStepCount + bonusStepCount];
            float diceSeconds = 0f;
            for (int stepIndex = 0; stepIndex < diceStepCount - 1; stepIndex++)
            {
                intervals[stepIndex] = _diceCadence.CalculateInterval(stepIndex);
                diceSeconds += intervals[stepIndex];
            }

            float finalWaitSeconds = bonusStepCount > 0 ? _lastBonusHoldSeconds : _silenceSeconds;
            float bonusBudget = Mathf.Max(0f, _maxTotalSeconds - reservedSeconds - finalWaitSeconds - diceSeconds);
            float bonusScale = Mathf.Min(1f, bonusBudget / Mathf.Max(bonusBudget, SumBonusSeconds(bonusStepCount)));
            for (int bonusIndex = 0; bonusIndex < bonusStepCount; bonusIndex++)
            {
                intervals[diceStepCount - 1 + bonusIndex] = _bonusCadence.CalculateInterval(bonusIndex) * bonusScale;
            }

            intervals[intervals.Length - 1] = finalWaitSeconds;
            return intervals;
        }

        private float SumBonusSeconds(int bonusStepCount)
        {
            float totalSeconds = 0f;
            for (int bonusIndex = 0; bonusIndex < bonusStepCount; bonusIndex++)
            {
                totalSeconds += _bonusCadence.CalculateInterval(bonusIndex);
            }

            return totalSeconds;
        }
    }
}
