using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Common
{
    // 발사음의 피치 흔들림(±10%)과 동시 재생 수는 각 SfxData에 있다.
    [Serializable]
    public sealed class FireworkTimings
    {
        [SerializeField, Min(0f)] private float _minLaunchGapSeconds = 0.08f;
        [SerializeField, Min(0f)] private float _maxLaunchGapSeconds = 0.15f;
        [Tooltip("폭발마다 이 재생 속도 가운데 하나를 고른다.")]
        [SerializeField] private float[] _burstPitches = { 0.749f, 1f, 1.498f };

        public float PickLaunchGapSeconds()
        {
            return Random.Range(_minLaunchGapSeconds, _maxLaunchGapSeconds);
        }

        public SfxShape PickBurstShape()
        {
            return new SfxShape(1f, _burstPitches[Random.Range(0, _burstPitches.Length)]);
        }
    }
}
