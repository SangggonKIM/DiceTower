using System;
using UnityEngine;

namespace Game.UI
{
    // 한꺼번에 들어온 주사위가 많을수록 커지는 연출 한 단계.
    [Serializable]
    public sealed class DiceArrivalTier
    {
        [Tooltip("한꺼번에 이만큼 이상 들어오면 이 단계를 쓴다.")]
        [SerializeField, Min(1)] private int _minAddedCount = 1;

        [Header("점수판")]
        [Tooltip("숫자가 바뀌는 동안 카드가 넘어가는 횟수. 실제로 늘어난 개수보다 많이 넘기지는 않는다.")]
        [SerializeField, Min(1)] private int _flipCount = 1;
        [Tooltip("카드 한 장이 넘어가는 시간.")]
        [SerializeField, Min(0.02f)] private float _flipSeconds = 0.22f;
        [Tooltip("마지막 숫자가 띠용 하고 커지는 크기.")]
        [SerializeField, Min(1f)] private float _peakScale = 1.12f;
        [SerializeField, Min(0.05f)] private float _bounceSeconds = 0.55f;
        [SerializeField, Range(0f, 1f)] private float _flashAlpha = 0.35f;
        [SerializeField, Min(0f)] private float _boardShakePixels;
        [Tooltip("띠용 하고 튕기는 소리의 세기. 0이면 내지 않는다.")]
        [SerializeField, Range(0f, 1f)] private float _bounceSfxIntensity;

        [Header("조각과 화면")]
        [SerializeField, Min(0)] private int _pieceCount;
        [SerializeField, Min(0f)] private float _pieceDistance = 70f;
        [SerializeField, Min(0f)] private float _screenShake;

        [Header("전시대")]
        [Tooltip("들어온 종류의 전시대가 반응하는 세기.")]
        [SerializeField, Range(0f, 1f)] private float _standPower = 0.3f;

        public int MinAddedCount
        {
            get { return _minAddedCount; }
        }

        public int FlipCount
        {
            get { return _flipCount; }
        }

        public float FlipSeconds
        {
            get { return _flipSeconds; }
        }

        public float PeakScale
        {
            get { return _peakScale; }
        }

        public float BounceSeconds
        {
            get { return _bounceSeconds; }
        }

        public float FlashAlpha
        {
            get { return _flashAlpha; }
        }

        public float BoardShakePixels
        {
            get { return _boardShakePixels; }
        }

        public float BounceSfxIntensity
        {
            get { return _bounceSfxIntensity; }
        }

        public int PieceCount
        {
            get { return _pieceCount; }
        }

        public float PieceDistance
        {
            get { return _pieceDistance; }
        }

        public float ScreenShake
        {
            get { return _screenShake; }
        }

        public float StandPower
        {
            get { return _standPower; }
        }
    }
}
