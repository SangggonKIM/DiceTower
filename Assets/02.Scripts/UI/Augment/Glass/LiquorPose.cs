using UnityEngine;

namespace Game.UI
{
    // 한 순간의 수면. 셰이더의 surface 식과 같은 식을 쓴다.
    public readonly struct LiquorPose
    {
        private readonly float _rippleWaves;

        public LiquorPose(float level, float tilt, float ripple, float phase, float rippleWaves)
        {
            Level = level;
            Tilt = tilt;
            Ripple = ripple;
            Phase = phase;
            _rippleWaves = rippleWaves;
        }

        public float Level { get; }

        // 가로 1픽셀마다 높아지는 양.
        public float Tilt { get; }

        public float Ripple { get; }

        public float Phase { get; }

        public float SurfaceAt(float fromCenter)
        {
            return Level + (Tilt * fromCenter) + (Ripple * Mathf.Sin((fromCenter * _rippleWaves) + Phase));
        }

        public float SlopeDegreesAt(float fromCenter)
        {
            float slope = Tilt + (Ripple * _rippleWaves * Mathf.Cos((fromCenter * _rippleWaves) + Phase));
            return Mathf.Atan(slope) * Mathf.Rad2Deg;
        }
    }
}
