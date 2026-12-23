using System;
using UnityEngine;

namespace Game.Common
{
    // sfx_genesis_rain은 가운데가 무음이라 주사위도 두 묶음으로 나눠 쏟는다. 첫 묶음의 착지는 그 소리의 타격이다.
    [Serializable]
    public sealed class GenesisRainTimings
    {
        [Tooltip("둘째 묶음이 바닥에 닿는 시점(클립 시작 기준).")]
        [SerializeField, Min(0f)] private float _secondLandingSeconds = 1.17f;
        [Tooltip("첫 묶음이 이어서 들어오는 시간.")]
        [SerializeField, Min(0f)] private float _firstWaveSeconds = 0.35f;
        [Tooltip("둘째 묶음이 이어서 들어오는 시간. 둘째 착지에 더해서 약 2초에 끝나게 한다.")]
        [SerializeField, Min(0f)] private float _secondWaveSeconds = 0.65f;
        [Tooltip("주사위가 하나뿐이라 둘째 묶음이 없으면, 무음 구간에서 소리를 끝낸다.")]
        [SerializeField, Min(0f)] private float _singleWaveFadeStartSeconds = 0.5f;
        [SerializeField, Min(0f)] private float _singleWaveEndSeconds = 0.6f;

        public float SecondLandingSeconds
        {
            get { return _secondLandingSeconds; }
        }

        public float FirstWaveSeconds
        {
            get { return _firstWaveSeconds; }
        }

        public float SecondWaveSeconds
        {
            get { return _secondWaveSeconds; }
        }

        public SfxSpan SingleWaveSpanFrom(float startSeconds)
        {
            return new SfxSpan(startSeconds, _singleWaveFadeStartSeconds, _singleWaveEndSeconds);
        }
    }
}
