using System;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 손을 놓은 순간의 등급이 좋을수록 커지는 슬롯머신 연출 한 단계.
    [Serializable]
    public sealed class SlotGradeTier
    {
        [Tooltip("BalanceTable의 게이지 등급 Id. 비워 두면 등급이 없는 굴림(짧게 누르기, 자동 굴림)에 쓴다.")]
        [SerializeField] private string _gradeId;
        [Tooltip("릴이 멈췄을 때 ROLL 글자와 후광의 색. 게이지 등급 글자와 같은 색을 쓴다.")]
        [SerializeField] private Color _color = Color.white;
        [Tooltip("등급 색을 보여 주는 시간. 지나면 평소 모습으로 돌아간다.")]
        [SerializeField, Min(0f)] private float _holdSeconds = 0.4f;

        [Header("손을 놓을 때 튀는 정도")]
        [SerializeField, Min(0.05f)] private float _popSeconds = 0.35f;
        [SerializeField, Min(1f)] private float _peakScale = 1.05f;
        [SerializeField] private float _tiltDegrees;
        [SerializeField] private float _hopHeight;
        [SerializeField, Min(1)] private int _swings = 5;

        [Header("릴이 다 멈췄을 때")]
        [SerializeField, Range(0f, 1f)] private float _flashAlpha;
        [SerializeField, Range(0f, 1f)] private float _haloAlpha;
        [Tooltip("글자가 왼쪽부터 튀며 번쩍이는 횟수.")]
        [SerializeField, Min(0)] private int _letterWaveCount;
        [Tooltip("글자가 튀는 높이. 1이면 릴 한 칸.")]
        [SerializeField, Range(0f, 0.5f)] private float _letterHopSlots = 0.12f;
        [SerializeField, Min(0)] private int _coinCount;
        [SerializeField, Min(0f)] private float _coinDistance = 140f;
        [Tooltip("릴이 다 멈춘 순간의 당첨 소리. 비워 두면 내지 않는다.")]
        [SerializeField] private SfxData _payoutSfx;

        public string GradeId
        {
            get { return _gradeId; }
        }

        public Color Color
        {
            get { return _color; }
        }

        public float HoldSeconds
        {
            get { return _holdSeconds; }
        }

        public float PopSeconds
        {
            get { return _popSeconds; }
        }

        public float PeakScale
        {
            get { return _peakScale; }
        }

        public float TiltDegrees
        {
            get { return _tiltDegrees; }
        }

        public float HopHeight
        {
            get { return _hopHeight; }
        }

        public int Swings
        {
            get { return _swings; }
        }

        public float FlashAlpha
        {
            get { return _flashAlpha; }
        }

        public float HaloAlpha
        {
            get { return _haloAlpha; }
        }

        public int LetterWaveCount
        {
            get { return _letterWaveCount; }
        }

        public float LetterHopSlots
        {
            get { return _letterHopSlots; }
        }

        public int CoinCount
        {
            get { return _coinCount; }
        }

        public float CoinDistance
        {
            get { return _coinDistance; }
        }

        public SfxData PayoutSfx
        {
            get { return _payoutSfx; }
        }
    }
}
