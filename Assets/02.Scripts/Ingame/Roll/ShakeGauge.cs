using System;
using Game.Data;

namespace Game.Ingame
{
    // 기획서 5-1: 누르고 있는 동안 FillSeconds에 100%까지 차오르고 MaxValue에서 멈춘다.
    public sealed class ShakeGauge
    {
        private readonly double _fillSeconds;
        private readonly double _tapSeconds;
        private readonly double _maxValue;

        private double _heldSeconds;

        public ShakeGauge(GaugeSettings gauge)
        {
            _fillSeconds = gauge.FillSeconds;
            _tapSeconds = gauge.TapSeconds;
            _maxValue = gauge.MaxValue;
        }

        public double Value
        {
            get { return Math.Min(_maxValue, _heldSeconds / _fillSeconds); }
        }

        // 이보다 짧게 누르면 충전이 아니라 빠른 굴림이다.
        public bool IsTap
        {
            get { return _heldSeconds < _tapSeconds; }
        }

        public void Restart()
        {
            _heldSeconds = 0;
        }

        public void Advance(float deltaTime)
        {
            _heldSeconds += deltaTime;
        }
    }
}
