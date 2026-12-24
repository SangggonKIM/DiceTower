using System;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 굴리지 않는 동안 쌓인 주사위 위로 물결이 가끔 왼쪽에서 오른쪽으로 지나간다.
    [Serializable]
    public sealed class DiceIdleWave
    {
        [SerializeField, Min(0f)] private float _restSeconds = 3.2f;
        [SerializeField, Min(0.1f)] private float _crossSeconds = 0.9f;
        [Tooltip("물결이 닿은 주사위가 튀는 세기. 점수가 붙을 때(0.8~1.6)보다 약해야 한다.")]
        [SerializeField, Min(0f)] private float _popStrength = 0.45f;

        private float _elapsedSeconds;

        public void Restart()
        {
            _elapsedSeconds = 0f;
        }

        public void Advance(float deltaTime, IDiceTubPoses poses, IDiePopper diePopper)
        {
            float previousProgress = ProgressAt(_elapsedSeconds);
            _elapsedSeconds += deltaTime;
            float progress = ProgressAt(_elapsedSeconds);
            if (progress > 0f)
            {
                PopDiceBetween(previousProgress, progress, poses, diePopper);
            }

            if (progress >= 1f)
            {
                Restart();
            }
        }

        private float ProgressAt(float elapsedSeconds)
        {
            return Mathf.Clamp01((elapsedSeconds - _restSeconds) / _crossSeconds);
        }

        private void PopDiceBetween(float fromProgress, float toProgress, IDiceTubPoses poses, IDiePopper diePopper)
        {
            float left = float.MaxValue;
            float right = float.MinValue;
            for (int dieIndex = 0; dieIndex < poses.DieCount; dieIndex++)
            {
                float x = poses.GetDiePose(dieIndex).Position.x;
                left = Mathf.Min(left, x);
                right = Mathf.Max(right, x);
            }

            for (int dieIndex = 0; dieIndex < poses.DieCount; dieIndex++)
            {
                float place = Mathf.InverseLerp(left, right, poses.GetDiePose(dieIndex).Position.x);
                bool isLeftmost = fromProgress <= 0f && place <= 0f;
                if (isLeftmost || (place > fromProgress && place <= toProgress))
                {
                    diePopper.PopDie(dieIndex, _popStrength);
                }
            }
        }
    }
}
