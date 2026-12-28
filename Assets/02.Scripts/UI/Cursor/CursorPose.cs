using System;
using UnityEngine;

namespace Game.UI
{
    // 가리키는 지점을 축으로 한 커서의 모습. 그림자 거리는 기준 해상도 px.
    public readonly struct CursorPose : IEquatable<CursorPose>
    {
        public CursorPose(float scale, float degrees, Vector2 shadowDistance)
        {
            Scale = scale;
            Degrees = degrees;
            ShadowDistance = shadowDistance;
        }

        public float Scale { get; }

        public float Degrees { get; }

        public Vector2 ShadowDistance { get; }

        public bool Equals(CursorPose other)
        {
            return Scale.Equals(other.Scale) && Degrees.Equals(other.Degrees) && ShadowDistance.Equals(other.ShadowDistance);
        }

        public override bool Equals(object other)
        {
            return other is CursorPose pose && Equals(pose);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Scale, Degrees, ShadowDistance);
        }
    }
}
