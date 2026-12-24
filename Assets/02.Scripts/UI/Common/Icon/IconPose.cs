using UnityEngine;

namespace Game.UI
{
    // 한 순간의 아이콘 자세. 위치는 아이콘 픽셀 단위다.
    public readonly struct IconPose
    {
        public IconPose(Vector2 offsetTexels, float angle, Vector2 scale)
        {
            OffsetTexels = offsetTexels;
            Angle = angle;
            Scale = scale;
        }

        public Vector2 OffsetTexels { get; }

        public float Angle { get; }

        public Vector2 Scale { get; }
    }
}
