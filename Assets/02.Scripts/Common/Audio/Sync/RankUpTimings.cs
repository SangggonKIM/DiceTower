using System;
using UnityEngine;

namespace Game.Common
{
    [Serializable]
    public sealed class RankUpTimings
    {
        [Tooltip("주사위 하나가 승급하고 다음 주사위가 승급할 때까지.")]
        [SerializeField, Min(0.01f)] private float _stepSeconds = 0.1f;
        [Tooltip("주사위 모습이 바뀌는 시점(클립 시작 기준). 클립의 두 번째 타격이라 피치가 오르면 그만큼 앞당겨진다.")]
        [SerializeField, Min(0f)] private float _lookChangeSeconds = 0.13f;
        [Tooltip("한 번에 더 많이 승급하면 이 단계 수에 나눠 담아 함께 승급한다.")]
        [SerializeField, Min(1)] private int _maxSteps = 10;
        [SerializeField] private PitchLadderData _pitchLadder;

        public float StepSeconds
        {
            get { return _stepSeconds; }
        }

        public float LookChangeSeconds
        {
            get { return _lookChangeSeconds; }
        }

        public int MaxSteps
        {
            get { return _maxSteps; }
        }

        public SfxShape ShapeAtStep(int step)
        {
            return _pitchLadder == null ? SfxShape.Original : _pitchLadder.ShapeAtStep(step);
        }
    }
}
