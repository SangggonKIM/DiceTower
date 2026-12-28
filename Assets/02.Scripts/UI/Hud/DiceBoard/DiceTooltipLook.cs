using System;
using UnityEngine;

namespace Game.UI
{
    // 희귀도 하나의 말풍선 연출. 희귀할수록 값을 크게 잡는다.
    [Serializable]
    public sealed class DiceTooltipLook
    {
        [Tooltip("DiceTable의 Rarity.")]
        [SerializeField] private string _rarity;

        [Header("글자 빛과 CRT")]
        [SerializeField] private Material _nameMaterial;
        [SerializeField] private Material _descriptionMaterial;

        [Header("나타날 때")]
        [Tooltip("말풍선이 커졌다 돌아오는 크기.")]
        [SerializeField, Min(1f)] private float _popScale = 1.03f;
        [SerializeField, Range(0f, 10f)] private float _tiltDegrees;
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.4f;
        [Tooltip("이름 글자가 튀어 오르는 높이.")]
        [SerializeField, Min(0f)] private float _hopHeight = 4f;

        [Header("떠 있는 동안")]
        [SerializeField, Min(0f)] private float _nameWaveHeight = 0.6f;
        [Tooltip("읽는 글이라 이름보다 작게 움직인다.")]
        [SerializeField, Min(0f)] private float _descriptionWaveHeight = 0.4f;
        [SerializeField, Min(0.1f)] private float _waveSeconds = 2.4f;

        public string Rarity
        {
            get { return _rarity; }
        }

        public Material NameMaterial
        {
            get { return _nameMaterial; }
        }

        public Material DescriptionMaterial
        {
            get { return _descriptionMaterial; }
        }

        public float PopScale
        {
            get { return _popScale; }
        }

        public float TiltDegrees
        {
            get { return _tiltDegrees; }
        }

        public float PopSeconds
        {
            get { return _popSeconds; }
        }

        public float HopHeight
        {
            get { return _hopHeight; }
        }

        public float NameWaveHeight
        {
            get { return _nameWaveHeight; }
        }

        public float DescriptionWaveHeight
        {
            get { return _descriptionWaveHeight; }
        }

        public float WaveSeconds
        {
            get { return _waveSeconds; }
        }
    }
}
