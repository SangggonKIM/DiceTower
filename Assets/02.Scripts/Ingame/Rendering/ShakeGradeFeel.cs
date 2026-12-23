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

        public ShakeGradeFeel(string gradeId, Color color, FeelPulse pulse)
        {
            _gradeId = gradeId;
            _color = color;
            _pulse = pulse;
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
    }
}
