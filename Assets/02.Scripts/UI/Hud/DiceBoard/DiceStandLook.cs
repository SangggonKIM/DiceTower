using System;
using UnityEngine;

namespace Game.UI
{
    // 희귀도 하나의 전시 연출. 희귀할수록 값을 크게 잡아 화려하게 만든다.
    [Serializable]
    public sealed class DiceStandLook
    {
        [Tooltip("DiceTable의 Rarity.")]
        [SerializeField] private string _rarity;

        [Header("떠다니는 주사위")]
        [SerializeField] private Material _diceMaterial;
        [SerializeField, Min(0f)] private float _floatHeight = 3f;
        [SerializeField, Min(0.1f)] private float _floatSeconds = 2.4f;
        [SerializeField, Min(0f)] private float _swayDegrees = 4f;

        [Header("조명")]
        [Tooltip("유리 바닥에서 올라오는 빛의 밝기.")]
        [SerializeField, Range(0f, 1f)] private float _lightAlpha = 0.5f;
        [Tooltip("주사위 뒤 후광의 밝기.")]
        [SerializeField, Range(0f, 1f)] private float _haloAlpha = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _raysAlpha;
        [Tooltip("조명이 한 번 밝아졌다 어두워지는 시간.")]
        [SerializeField, Min(0.1f)] private float _pulseSeconds = 2f;
        [Tooltip("유리에 빛이 스치고 다음까지 쉬는 시간.")]
        [SerializeField, Min(0f)] private float _sheenRestSeconds = 4f;
        [Tooltip("반짝이는 별이 번갈아 나오는 간격. 0이면 나오지 않는다.")]
        [SerializeField, Min(0f)] private float _sparkleGapSeconds;

        [Header("글자")]
        [Tooltip("글자가 한 자씩 일렁이는 높이.")]
        [SerializeField, Min(0f)] private float _letterWaveHeight;
        [Tooltip("글자 위로 하얀 빛이 지나가는 세기.")]
        [SerializeField, Range(0f, 1f)] private float _glitterStrength;
        [Tooltip("글자 색이 무지개처럼 도는 폭.")]
        [SerializeField, Range(0f, 1f)] private float _hueRange;

        [Header("주사위가 들어올 때")]
        [Tooltip("들어온 개수의 세기에 곱한다.")]
        [SerializeField, Min(0f)] private float _arrivalPower = 1f;

        public string Rarity
        {
            get { return _rarity; }
        }

        public Material DiceMaterial
        {
            get { return _diceMaterial; }
        }

        public float FloatHeight
        {
            get { return _floatHeight; }
        }

        public float FloatSeconds
        {
            get { return _floatSeconds; }
        }

        public float SwayDegrees
        {
            get { return _swayDegrees; }
        }

        public float LightAlpha
        {
            get { return _lightAlpha; }
        }

        public float HaloAlpha
        {
            get { return _haloAlpha; }
        }

        public float RaysAlpha
        {
            get { return _raysAlpha; }
        }

        public float PulseSeconds
        {
            get { return _pulseSeconds; }
        }

        public float SheenRestSeconds
        {
            get { return _sheenRestSeconds; }
        }

        public float SparkleGapSeconds
        {
            get { return _sparkleGapSeconds; }
        }

        public float LetterWaveHeight
        {
            get { return _letterWaveHeight; }
        }

        public float GlitterStrength
        {
            get { return _glitterStrength; }
        }

        public float HueRange
        {
            get { return _hueRange; }
        }

        public float ArrivalPower
        {
            get { return _arrivalPower; }
        }
    }
}
