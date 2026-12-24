using System;
using UnityEngine;

namespace Game.UI
{
    // 이번 굴림이 지금까지의 최고 굴림을 몇 배로 넘겼는지로 불의 세기(0~1)를 정한다.
    // 금액이 수십 자리까지 자라므로 고정 금액 대신 기록과의 배수로 재야 게임 내내 "엄청 많이 벌었을 때"만 붙는다.
    [Serializable]
    public sealed class ScoreFireHeat
    {
        [Tooltip("최고 굴림의 이 배수를 넘기면 불이 붙는다.")]
        [SerializeField, Min(1f)] private float _igniteRatio = 2f;
        [Tooltip("최고 굴림의 이 배수에서 가장 크게 탄다.")]
        [SerializeField, Min(1.1f)] private float _fullRatio = 50f;
        [Tooltip("이 골드보다 적으면 기록을 넘겨도 붙지 않는다.")]
        [SerializeField, Min(0f)] private float _minGold = 1000f;
        [Tooltip("막 붙었을 때의 세기.")]
        [SerializeField, Range(0.1f, 1f)] private float _igniteHeat = 0.4f;

        public float Calculate(double score, double bestGold)
        {
            if (score < _minGold || score < bestGold * _igniteRatio)
            {
                return 0f;
            }

            double ratio = score / Math.Max(1, bestGold);
            float progress = (float)(Math.Log(ratio / _igniteRatio) / Math.Log(_fullRatio / _igniteRatio));
            return Mathf.Lerp(_igniteHeat, 1f, progress);
        }
    }
}
