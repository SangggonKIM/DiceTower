using System;
using UnityEngine;

namespace Game.Ingame
{
    // 부딪힌 주사위가 찌그러지는 정도. 속도는 초당 주사위 몇 개 길이를 움직이는지로 잰다.
    [Serializable]
    public sealed class DiceJellySettings
    {
        [Tooltip("속도가 이보다 적게 바뀌면 부딪힌 것으로 보지 않는다.")]
        [SerializeField, Min(0f)] private float _weakestImpact = 5f;
        [Tooltip("속도가 이만큼 바뀌면 가장 크게 찌그러진다.")]
        [SerializeField, Min(0.1f)] private float _strongestImpact = 26f;
        [SerializeField, Range(0f, 0.5f)] private float _maxSquash = 0.26f;
        [SerializeField, Min(0.1f)] private float _wobblesPerSecond = 4.5f;
        [Tooltip("클수록 출렁임이 빨리 가라앉는다.")]
        [SerializeField, Min(0.1f)] private float _damping = 8f;

        public float MaxSquash
        {
            get { return _maxSquash; }
        }

        public float WobblesPerSecond
        {
            get { return _wobblesPerSecond; }
        }

        public float Damping
        {
            get { return _damping; }
        }

        public float StrengthOf(float speedChange)
        {
            return Mathf.InverseLerp(_weakestImpact, _strongestImpact, speedChange);
        }
    }
}
