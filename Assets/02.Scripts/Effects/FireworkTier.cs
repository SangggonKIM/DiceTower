using System;
using Game.Common;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Effects
{
    [Serializable]
    public sealed class FireworkTier
    {
        [SerializeField] private FireworkSize _size;
        [SerializeField] private FireworkStyleData[] _styles;
        [Header("솟는 불씨")]
        [SerializeField] private float _minRiseSeconds = 0.6f;
        [SerializeField] private float _maxRiseSeconds = 0.95f;
        [SerializeField] private float _rocketScale = 1f;
        [Header("터지는 순간")]
        [SerializeField] private float _screenShake;
        [SerializeField, Range(0f, 1f)] private float _flashAlpha;
        [SerializeField, Min(0)] private int _whiteBlinkFrames;
        [SerializeField, Min(0f)] private float _hitstopSeconds;
        [SerializeField, Min(0f)] private float _zoomKick;
        [SerializeField, Min(0f)] private float _maxRollDegrees;
        [Header("소리")]
        [SerializeField, Range(0f, 1f)] private float _volumeScale = 1f;
        [SerializeField, Range(0.1f, 3f)] private float _pitchScale = 1f;
        [Tooltip("이 크기만의 터지는 소리. 비워 두면 공통 소리를 낸다.")]
        [SerializeField] private SfxData _ownBurstSfx;

        public FireworkSize Size
        {
            get { return _size; }
        }

        public float RocketScale
        {
            get { return _rocketScale; }
        }

        public float ScreenShake
        {
            get { return _screenShake; }
        }

        public float FlashAlpha
        {
            get { return _flashAlpha; }
        }

        public int WhiteBlinkFrames
        {
            get { return _whiteBlinkFrames; }
        }

        public float HitstopSeconds
        {
            get { return _hitstopSeconds; }
        }

        public float ZoomKick
        {
            get { return _zoomKick; }
        }

        public SfxData OwnBurstSfx
        {
            get { return _ownBurstSfx; }
        }

        public FireworkStyleData PickStyle()
        {
            return _styles[Random.Range(0, _styles.Length)];
        }

        public float PickRiseSeconds()
        {
            return Random.Range(_minRiseSeconds, _maxRiseSeconds);
        }

        public float PickRollDegrees()
        {
            return Random.value < 0.5f ? -_maxRollDegrees : _maxRollDegrees;
        }

        public SfxShape ShapeSfx(SfxShape shape)
        {
            return new SfxShape(shape.VolumeScale * _volumeScale, shape.PitchScale * _pitchScale);
        }
    }
}
