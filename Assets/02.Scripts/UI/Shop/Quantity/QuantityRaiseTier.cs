using System;
using UnityEngine;

namespace Game.UI
{
    // 한 번에 올린 개수가 많을수록 커지는 연출 한 단계.
    [Serializable]
    public sealed class QuantityRaiseTier
    {
        [Tooltip("한 번에 이만큼 이상 올리면 이 단계를 쓴다.")]
        [SerializeField, Min(1)] private int _minAddedCount = 1;

        [Header("도미노")]
        [SerializeField, Min(0.05f)] private float _shakeSeconds = 0.32f;
        [SerializeField] private float _tiltDegrees = 7f;
        [SerializeField] private float _hopHeight = 6f;
        [SerializeField, Min(1f)] private float _peakScale = 1.06f;
        [Tooltip("흔들리는 동안 왔다 갔다 하는 횟수.")]
        [SerializeField, Min(1)] private int _swings = 5;
        [SerializeField, Range(0f, 1f)] private float _flashAlpha;
        [Tooltip("숫자가 차르륵 올라가는 시간. 0이면 바로 바뀐다.")]
        [SerializeField, Min(0f)] private float _countUpSeconds;

        [Header("주변")]
        [Tooltip("뒤에서 튀어나오는 주사위와 별빛의 개수.")]
        [SerializeField, Min(0)] private int _burstPieceCount;
        [SerializeField, Min(0f)] private float _burstDistance = 90f;
        [SerializeField, Min(0f)] private float _panelShakePixels;

        [Header("찰랑이는 소리")]
        [Tooltip("볼륨과 음높이를 정하는 세기.")]
        [SerializeField, Range(0f, 1f)] private float _rattleIntensity;
        [SerializeField, Min(1)] private int _rattleCount = 1;
        [SerializeField, Min(0f)] private float _rattleGapSeconds = 0.1f;
        [Tooltip("클립에서 들려줄 길이. 끝부분은 줄이며 끝낸다.")]
        [SerializeField, Min(0.05f)] private float _rattleSeconds = 0.2f;

        public int MinAddedCount
        {
            get { return _minAddedCount; }
        }

        public float ShakeSeconds
        {
            get { return _shakeSeconds; }
        }

        public float TiltDegrees
        {
            get { return _tiltDegrees; }
        }

        public float HopHeight
        {
            get { return _hopHeight; }
        }

        public float PeakScale
        {
            get { return _peakScale; }
        }

        public int Swings
        {
            get { return _swings; }
        }

        public float FlashAlpha
        {
            get { return _flashAlpha; }
        }

        public float CountUpSeconds
        {
            get { return _countUpSeconds; }
        }

        public int BurstPieceCount
        {
            get { return _burstPieceCount; }
        }

        public float BurstDistance
        {
            get { return _burstDistance; }
        }

        public float PanelShakePixels
        {
            get { return _panelShakePixels; }
        }

        public float RattleIntensity
        {
            get { return _rattleIntensity; }
        }

        public int RattleCount
        {
            get { return _rattleCount; }
        }

        public float RattleGapSeconds
        {
            get { return _rattleGapSeconds; }
        }

        public float RattleSeconds
        {
            get { return _rattleSeconds; }
        }
    }
}
