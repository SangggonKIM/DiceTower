using System;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 희귀한 주사위의 점수가 붙는 순간의 타격. 희귀할수록 크다.
    [Serializable]
    public sealed class RarityScoreHit
    {
        [SerializeField] private string _rarity;
        [Tooltip("+값 글자 크기와 주사위가 튀는 세기에 곱한다.")]
        [SerializeField, Min(1f)] private float _emphasis = 1f;
        [Tooltip("점수가 붙을 때마다 나온다(흔들림, 파티클).")]
        [SerializeField] private FeelPulse _hitPulse;
        [Tooltip("희귀한 주사위가 이어지면 화면이 계속 깜빡여서, 최소 간격을 두고 나온다(플래시, 히트스톱).")]
        [SerializeField] private FeelPulse _flashPulse;

        public RarityScoreHit(string rarity, float emphasis, FeelPulse hitPulse, FeelPulse flashPulse)
        {
            _rarity = rarity;
            _emphasis = emphasis;
            _hitPulse = hitPulse;
            _flashPulse = flashPulse;
        }

        public string Rarity
        {
            get { return _rarity; }
        }

        public float Emphasis
        {
            get { return _emphasis; }
        }

        public FeelPulse HitPulse
        {
            get { return _hitPulse; }
        }

        public FeelPulse FlashPulse
        {
            get { return _flashPulse; }
        }
    }
}
