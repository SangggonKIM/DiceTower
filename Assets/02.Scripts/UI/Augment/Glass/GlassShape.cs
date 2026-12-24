using UnityEngine;

namespace Game.UI
{
    // 술잔 안쪽 모양(술잔 그림의 픽셀 단위). 셰이더가 그리는 술과 얼음 위치가 어긋나지 않도록 머티리얼 값을 읽어 쓴다.
    public sealed class GlassShape
    {
        private static readonly int CenterXId = Shader.PropertyToID("_CenterX");
        private static readonly int FloorYId = Shader.PropertyToID("_FloorY");
        private static readonly int BrimYId = Shader.PropertyToID("_BrimY");
        private static readonly int FloorHalfId = Shader.PropertyToID("_FloorHalf");
        private static readonly int BrimHalfId = Shader.PropertyToID("_BrimHalf");
        private static readonly int SquashId = Shader.PropertyToID("_Squash");
        private static readonly int RippleWavesId = Shader.PropertyToID("_RippleWaves");

        private readonly float _floorHalf;
        private readonly float _brimHalf;
        private readonly float _squash;

        public GlassShape(Material liquor)
        {
            CenterX = liquor.GetFloat(CenterXId);
            FloorY = liquor.GetFloat(FloorYId);
            BrimY = liquor.GetFloat(BrimYId);
            RippleWaves = liquor.GetFloat(RippleWavesId);
            _floorHalf = liquor.GetFloat(FloorHalfId);
            _brimHalf = liquor.GetFloat(BrimHalfId);
            _squash = liquor.GetFloat(SquashId);
        }

        public float CenterX { get; }

        public float FloorY { get; }

        public float BrimY { get; }

        public float RippleWaves { get; }

        public float LevelAt(float fillRatio)
        {
            return Mathf.LerpUnclamped(FloorY, BrimY, fillRatio);
        }

        // 바라보는 쪽 수면 테두리의 높이. 이 아래가 술에 잠겨 보인다.
        public float FrontWaterlineAt(float fromCenter, float surfaceY)
        {
            float halfWidth = Mathf.LerpUnclamped(_floorHalf, _brimHalf, (surfaceY - FloorY) / (BrimY - FloorY));
            return surfaceY - ArcAt(fromCenter, halfWidth);
        }

        public float FloorAt(float fromCenter)
        {
            return FloorY - ArcAt(fromCenter, _floorHalf);
        }

        private float ArcAt(float fromCenter, float halfWidth)
        {
            float ratio = fromCenter / halfWidth;
            return halfWidth * _squash * Mathf.Sqrt(Mathf.Clamp01(1f - (ratio * ratio)));
        }
    }
}
