using System;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    [Serializable]
    public sealed class ShakeGradeFeel
    {
        [SerializeField] private string _gradeId;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private FeelPulse _pulse;
        [Tooltip("켜면 소리·히트스톱·흔들림·플래시를 퍼펙트 타격 연출이 맡고, 위 값에는 파티클만 남긴다.")]
        [SerializeField] private bool _isPerfectHit;
        [Tooltip("비워 두면 소리를 내지 않는다.")]
        [SerializeField] private SfxData _sfx;

        public ShakeGradeFeel(string gradeId, Color color, FeelPulse pulse, bool isPerfectHit)
        {
            _gradeId = gradeId;
            _color = color;
            _pulse = pulse;
            _isPerfectHit = isPerfectHit;
        }

        public string GradeId
        {
            get { return _gradeId; }
        }

        public Color Color
        {
            get { return _color; }
        }

        public FeelPulse Pulse
        {
            get { return _pulse; }
        }

        public bool IsPerfectHit
        {
            get { return _isPerfectHit; }
        }

        public SfxData Sfx
        {
            get { return _sfx; }
        }
    }
}
